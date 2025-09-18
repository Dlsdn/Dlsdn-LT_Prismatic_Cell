using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Threading;
using EF.Factory;
using EF.Log;
using EF.Utility;
using IO_INFO;
using NModbus;

namespace SEQ
{

    class Driver_Modbus_HLG2 : iDriver_Device
    {
        private const ushort cADDR_STATUS           = 10;       // 상태 정보
        private const ushort cADDR_MEASURE_VALUE    = 19;       // 변위값 저장 장소 19, 20

        private const ushort cMASK_ALARM            = 0x0001;   // 알람
        private const ushort cMASK_DATA_INVALID     = 0x0002;   // 데이터 무효 상태 확인
        private const ushort cMASK_JUDGE_HI         = 0x0004;   // 3번째 비트가 상한 판정인지 확인, 측정값이 허용 범위보다 클 때 'On'이 되는 신호
        private const ushort cMASK_JUDGE_GO         = 0x0008;   // 4번째 비트가 양품 판정인지 확인, 측정값이 허용 범위보다 작을 때 'On'이 되는 신호
        private const ushort cMASK_JUDGE_LO         = 0x0010;   // 5번째 비트가 하한 판정인지 확인, 측정값이 허용 범위 안에 정확히 들어왔을 때 'On'이 되는 신호

        private const double cSCALING_FACTOR_TO_MM  = 0.0001;   // 변환 계수 센서 측정값 마이크로미터 -> 밀리미터(mm)

        private TcpClient m_tcp_client;
        private IModbusMaster m_modbus_master;
        private iIO m_io;
        private xLog m_xlog = new xLog();
        private bool m_bdeivce_open = false;
        private string m_strip = "", m_strport = "";
        private bool m_bstatus_fail = false;

     

        public override int _Object_Start(string strObject_Name, iFactory piFactory, iThread piThread, List<string> ltOption)
        {
            m_xlog._Set_Start(string.Format("log\\driver\\{0}\\", strObject_Name), xLog.teINTERVAL.HOUR, xLog.teHEADER.TIME);

            try
            {
                if (ltOption.Count != 2) throw new Exception(string.Format("ltOption Count Fail : {0}", ltOption.Count));  

                m_io = piFactory._Get_Handle_IO();
                m_strip = ltOption[0];
                m_strport = ltOption[1];

                if (Open(m_strip, int.Parse(m_strport)) < 0) throw new Exception("Open() Fail");

                piThread._Register(1, 100);
            }
            catch (Exception ex)
            {
                xUtility_Ex_Msg_Box_And_Log._Error(m_xlog, ex, "[SEQ]Driver_Modbus_HLG2._Object_Start Fail");
                return -1;

            }
            return 1;
        }

        public override int _Object_End()
        {
            Close();
            return 1;
        }

        public override int _Object_Version(out List<string> ltData)
        {
            ltData = new List<string>
            {
                "Driver_Modbus_HLG2 v1.0.0"
            };
            return 1;
        }

        public override int _Object_Async_Thread(int nThread_Number)
        {
            try
            {
                if (m_tcp_client == null || !m_tcp_client.Connected)
                {
                    m_io._Set(gi.me.dDisplacement_Communication, gd.me.dDisplacement_Communication.Offline);
                    AutoReconnect();
                    return -1;
                }

                m_io._Set(gi.me.dDisplacement_Communication, gd.me.dDisplacement_Communication.Online);

                // 상태 레지스터
                ushort[] status_reg = m_modbus_master.ReadHoldingRegisters(1, cADDR_STATUS, 1);
                if (status_reg?.Length > 0)
                {
                    ushort status = status_reg[0];
                    m_io._Set(gi.me.dDisplacement_Alarm,        (status & cMASK_ALARM)          > 0 ? "On" : "Off");
                    m_io._Set(gi.me.dDisplacement_DataInvalid,  (status & cMASK_DATA_INVALID)   > 0 ? "On" : "Off");
                    m_io._Set(gi.me.dDisplacement_Judge_HI,     (status & cMASK_JUDGE_HI)       > 0 ? "On" : "Off");
                    m_io._Set(gi.me.dDisplacement_Judge_GO,     (status & cMASK_JUDGE_GO)       > 0 ? "On" : "Off");
                    m_io._Set(gi.me.dDisplacement_Judge_LO,     (status & cMASK_JUDGE_LO)       > 0 ? "On" : "Off");
                }

                // 측정값 읽기
                ushort[] measure_regs = m_modbus_master.ReadHoldingRegisters(1, cADDR_MEASURE_VALUE, 2);
                if (measure_regs?.Length > 1)
                {
                    int rawValue = (int)((measure_regs[0] << 16) | measure_regs[1]);
                    double finalValue = (double)rawValue * cSCALING_FACTOR_TO_MM;
                    m_io._Set(gi.me.aiDisplacement_MeasureValue, finalValue.ToString("F4"));
                }

              

                m_bstatus_fail = false;
            }
            catch (Exception ex)
            {
                Exception_Log(ex, "[SEQ]Driver_Modbus_HLG2._Object_Async_Thread() Fail");
                if (m_tcp_client != null && m_tcp_client.Connected) m_tcp_client.Close();
            }
            return 1;
        }

        public override int _Online_Check(string strIdentifier)
        {
            try
            {
                if (m_bdeivce_open == true) return 1;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_Modbus_HLG2._Online_Check({0}) Fail", strIdentifier);

                return -1;
            }

            return 1;
        }

        public override int _Digital_Input(string strName, List<string> ltDescriptor, string strUnit, List<string> ltOption, out string strValue)
        {
            strValue = "Off";
            try
            {
                if (ltOption.Count < 1) throw new Exception("");
                strValue = m_io._Get(ltOption[0]);
                m_bstatus_fail = false;
            }
            catch (Exception ex)
            {
                Exception_Log(ex, "[SEQ]Driver_Modbus_HLG2._Digital_Input() Fail");
                return -1;
            }
            return 1;
        }

        public override int _Digital_Output(string strName, List<string> ltDescriptor, string strUnit, List<string> ltOption, string strValue)
        {
            try
            {
                
            }
            catch (Exception ex)
            {
                Exception_Log(ex, "[SEQ]Driver_Modbus_HLG2._Digital_Output() Fail");
                return -1;
            }
            return 1;
        }

        public override int _Analog_Input(string strName, double dMin, double dMax, int nDecimal, string strUnit, List<string> ltOption, out string strValue)
        {
            strValue = "0.0";
            try
            {
                if (ltOption.Count < 1) throw new Exception("");
                strValue = m_io._Get(ltOption[0]);
                m_bstatus_fail = false;
            }
            catch (Exception ex)
            {
                Exception_Log(ex, "[SEQ]Driver_Modbus_HLG2._Analog_Input() Fail");
                return -1;
            }
            return 1;
        }

        public override int _Analog_Output(string strName, double dMin, double dMax, int nDecimal, string strUnit, List<string> ltOption, string strValue)
        {
            try
            {

            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_Modbus_HLG2._Analog_Output({0}, {1}, {2}, {3}, {4}) Fail", strName, dMin, dMax, nDecimal, strUnit, ltOption);

                return -1;
            }

            return 1;
        }

        public override int _String_Input(string strName, string strUnit, List<string> ltOption, out string strValue)
        {
            strValue = "";
            try
            {
                
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_Modbus_HLG2._String_Input({0}, {1}) Fail", strName, ltOption.Count);

                return -1;
            }

            return 1;
        }

        public override int _String_Output(string strName, string strUnit, List<string> ltOption, string strValue)
        {
            try
            {
               
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_Modbus_HLG2._String_Output({0}, {1}, {2}) Fail", strName, strUnit, ltOption.Count);

                return -1;
            }

            return 1;
        }




        private void Exception_Log(Exception ex, string strFormat)
        {
            try
            {
                if (m_bstatus_fail == false)
                {
                    m_bstatus_fail = true;
                    xUtility_Ex_Log._Write(m_xlog, ex, $"[SEQ]Driver_Modbus_HLG2.{strFormat}");
                }
            }
            catch (Exception) { }
        }

        private int Open(string ip, int port)
        {
            try
            {
                m_tcp_client = new TcpClient();
                var result = m_tcp_client.BeginConnect(ip, port, null, null);
                if (!result.AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(5)))
                {
                    throw new Exception("Connection timed out.");
                }
                m_tcp_client.EndConnect(result);

                var factory = new ModbusFactory();
                m_modbus_master = factory.CreateMaster(m_tcp_client);
                m_bdeivce_open = true;
                m_xlog._Write($"Sensor Connected. IP: {ip}, Port: {port}");
            }
            catch (Exception ex)
            {
                m_xlog._Write($"[ERROR] Sensor connection failed: {ex.Message}");
                m_bdeivce_open = false;
                return -1;
            }
            return 1;
        }

        private void Close()
        {
            m_bdeivce_open = false;
            m_modbus_master?.Dispose();
            m_modbus_master = null;
            m_tcp_client?.Close();
            m_tcp_client = null;
            m_xlog._Write("Sensor Disconnected.");
        }

        private void AutoReconnect()
        {
            try
            {
                m_xlog._Write("Attempting to reconnect...");
                Close();
                Thread.Sleep(2000);
                Open(m_strip, int.Parse(m_strport));
            }
            catch (Exception ex)
            {
                m_xlog._Write("AutoReconnect failed: " + ex.Message);
            }
        }


    }
}