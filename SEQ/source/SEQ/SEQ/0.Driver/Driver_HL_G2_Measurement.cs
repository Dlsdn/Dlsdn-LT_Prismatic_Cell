using System;
using System.Collections.Generic;
using System.Text;
using Modbus.Device; // NModbus4 라이브러리
using System.Net.Sockets;
using EF.Driver;
using EF.Factory;
using EF.Log;
using EF.Utility;
using IO_INFO;

namespace SEQ
{
	class Driver_HL_G2_Measurement : iDriver_TCPIP
	{
		private iIO m_io = null;
		private iThread m_thread = null;
		private xLog m_xlog = new xLog();
		private xUtility_Split m_xsplit = new xUtility_Split();
		private TcpClient m_xtcp = new TcpClient();

		private int m_ntimeout = 1000;
		private bool m_bload = false, m_bconnection = false;

		private static IModbusMaster m_modbus;

		private static string m_strObject_Name;

		public override int _Object_Start(string strObject_Name, iFactory piFactory, iThread piThread, string strIP, string strPort, List<string> ltOption)
		{
			m_xlog._Set_Start(string.Format("log\\driver\\{0}\\", strObject_Name), xLog.teINTERVAL.HOUR, xLog.teHEADER.TIME);

			try
			{
				if (ltOption.Count != 1) throw new Exception(string.Format("ltOption Count Fail : {0}", ltOption.Count));

				m_xlog._Write("************************************************************ Driver_HL_G2_Measurement START : {0} ************************************************************", ltOption[0]);

				m_io = piFactory._Get_Handle_IO();
				m_thread = piThread;
				m_bload = piFactory._Get_Handle_Start()._Is_Driver_Run(strObject_Name) > 0;
				m_ntimeout = int.Parse(ltOption[0]);
				m_strObject_Name = strObject_Name;
				if (m_bload == true)
				{
					m_xtcp.Connect(strIP, int.Parse(strPort));

					if (m_xtcp.Connected)
					{
						m_bconnection = true;
						m_modbus = ModbusIpMaster.CreateIp(m_xtcp);
					}
					else
						m_bconnection = false;

					piThread._Register(01, 1000);   //Online Check
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_xlog, ex, "[SEQ]Driver_Rayxion_Laser._Object_Start({0}, {1}, {2}, {3}) Fail", strObject_Name, strIP, strPort, ltOption.Count);

				return -1;
			}

			return 1;
		}

		public override int _Object_End()
		{
			try
			{
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_Rayxion_Laser._Object_End() Fail");

				return -1;
			}

			return 1;
		}

		public override int _Object_Version(out List<string> ltData)
		{
			ltData = new List<string>();

			try
			{
				ltData.Add("2025-01-01 : 개발 Start");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_Rayxion_Laser._Object_Version() Fail");

				return -1;
			}

			return 1;
		}

		public override int _Object_Parameter_Change(string strIP, string strPort, List<string> ltOption)
		{
			try
			{

			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_Rayxion_Laser._Object_Parameter_Change({0}, {1}, {2}) Fail", strIP, strPort, ltOption.Count);

				return -1;
			}

			return 1;
		}

		public override int _Object_Async_Thread(int nThread_Number)
		{
			try
			{
				if (m_xtcp.Connected)
				{
					m_bconnection = true;

					if (m_strObject_Name == "Driver_Measurement_Long_a")		m_io._Set(gi.me.dmeasurement_Communication_long_a, gd.me.dmeasurement_Communication_long_a.Online);
					else if (m_strObject_Name == "Driver_Measurement_Long_b")	m_io._Set(gi.me.dmeasurement_Communication_long_b, gd.me.dmeasurement_Communication_long_b.Online);
					else if (m_strObject_Name == "Driver_Measurement_Short_a")	m_io._Set(gi.me.dmeasurement_Communication_short_a, gd.me.dmeasurement_Communication_short_a.Online);
					else if (m_strObject_Name == "Driver_Measurement_Short_b")	m_io._Set(gi.me.dmeasurement_Communication_short_b, gd.me.dmeasurement_Communication_short_b.Online);
				}
				else
				{
					m_bconnection = false;

					if (m_strObject_Name == "Driver_Measurement_Long_a")		m_io._Set(gi.me.dmeasurement_Communication_long_a, gd.me.dmeasurement_Communication_long_a.Offline);
					else if (m_strObject_Name == "Driver_Measurement_Long_b")	m_io._Set(gi.me.dmeasurement_Communication_long_b, gd.me.dmeasurement_Communication_long_b.Offline);
					else if (m_strObject_Name == "Driver_Measurement_Short_a")	m_io._Set(gi.me.dmeasurement_Communication_short_a, gd.me.dmeasurement_Communication_short_a.Offline);
					else if (m_strObject_Name == "Driver_Measurement_Short_b")	m_io._Set(gi.me.dmeasurement_Communication_short_b, gd.me.dmeasurement_Communication_short_b.Offline);
				}

			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_Rayxion_Laser._Object_Async_Thread({0}) Fail", nThread_Number);

				return -1;
			}

			return 1;
		}

		public override int _Online_Check(string strIdentifier)
		{
			try
			{

			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_Rayxion_Laser._Online_Check({0}) Fail", strIdentifier);

				return -1;
			}

			return 1;
		}

		public override int _Digital_Input(string strName, List<string> ltDescriptor, string strUnit, List<string> ltOption, out string strValue)
		{
			strValue = "";

			try
			{

			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_Rayxion_Laser._Digital_Input({0}, {1}, {2}, {3}) Fail", strName, ltDescriptor.Count, strUnit, ltOption.Count);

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
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_Rayxion_Laser._Digital_Output({0}, {1}, {2}, {3}) Fail", strName, ltDescriptor.Count, strUnit, ltOption.Count);

				return -1;
			}

			return 1;
		}

		public override int _Analog_Input(string strName, double dMin, double dMax, int nDecimal, string strUnit, List<string> ltOption, out string strValue)
		{
			strValue = "";

			try
			{
				if (m_bconnection != true) throw new Exception("Disconnection");

				switch (int.Parse(ltOption[0]))
				{
					case 0: return Get_Measurement(out strValue);

					default: throw new Exception("IO number NG");
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_Rayxion_Laser._Analog_Input({0}, {1}, {2}, {3}, {4}) Fail", strName, dMin, dMax, nDecimal, strUnit, ltOption);

				return -1;
			}
		}

		public override int _Analog_Output(string strName, double dMin, double dMax, int nDecimal, string strUnit, List<string> ltOption, string strValue)
		{
			try
			{

			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_Rayxion_Laser._Analog_Output({0}, {1}, {2}, {3}, {4}) Fail", strName, dMin, dMax, nDecimal, strUnit, ltOption);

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
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_Rayxion_Laser._String_Input({0}, {1}, {2}) Fail", strName, strUnit, ltOption.Count);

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
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_Rayxion_Laser._String_Output({0}, {1}, {2}) Fail", strName, strUnit, ltOption.Count);

				return -1;
			}

			return 1;
		}


		private int			Get_Measurement(out string strvalue)
		{
			strvalue = "";
			try
			{
				byte slaveId = 1;           // 공장 출고 '1' 고정
				ushort startAddress = 19;   // 측정값 주소 : 400020 - 400001 = 19
				ushort numRegisters = 2;    // return : 2

				ushort[] registers;
				byte[] bytes = new byte[4];


				registers = m_modbus.ReadHoldingRegisters(slaveId, startAddress, numRegisters);

				bytes[0] = (byte)(registers[0] & 0xFF);
				bytes[1] = (byte)(registers[0] >> 8);
				bytes[2] = (byte)(registers[1] & 0xFF);
				bytes[3] = (byte)(registers[1] >> 8);

				// signed 32bit int 변환
				int rawValue = BitConverter.ToInt32(bytes, 0);

				// 센서 스케일 적용
				float sensorValue = rawValue / 10000.0f;

				strvalue = sensorValue.ToString();

				m_xlog._Write(strvalue);

			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_HL_G2_Measurement.Get_Measurement() Fail");
				strvalue = "-9999";
				
			}

			return 1;
		}
	}
}

