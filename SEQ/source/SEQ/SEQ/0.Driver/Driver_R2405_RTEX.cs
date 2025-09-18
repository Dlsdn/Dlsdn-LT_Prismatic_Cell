using System;
using System.Text;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using EF.Factory;
using EF.Log;
using EF.Utility;
using IO_INFO;



namespace SEQ
{
	class Driver_R2405_RTEX : iDriver_Device
	{

		private iIO m_io					= null;
		private iAlarm m_alarm				= null;
		private xLog m_xlog					= new xLog();
		private object m_lock				= new object();
		private List<uint> m_ltstatus		= new List<uint>();
		private List<bool> m_ltalarm_status = new List<bool>();
		private List<int> m_ltalarm_code	= new List<int>();
		private int m_naxis_count			= 0;
		private string m_strmot_file		= "";

		private bool m_bload = false, m_bdeivce_open = false;
		private List<bool> m_bstatus_fail = new List<bool>();

		public override int _Object_Start(string strObject_Name, iFactory piFactory, iThread piThread, List<string> ltOption)
		{
			m_xlog._Set_Start(string.Format("log\\driver\\{0}\\", strObject_Name), xLog.teINTERVAL.HOUR, xLog.teHEADER.TIME);

			try
			{
				if (ltOption.Count != 2)	throw new Exception(string.Format("ltOption Count Fail : {0}", ltOption.Count));

				m_xlog._Write("************************************************************ Driver_R2405_RTEX START ************************************************************");



				m_io	= piFactory._Get_Handle_IO();
				m_alarm = piFactory._Get_Handle_Alarm();
				m_bload = piFactory._Get_Handle_Start()._Is_Driver_Run(strObject_Name) > 0;

				if (m_bload == true)
				{
					for (int nindex = 0; nindex < int.Parse(ltOption[0]); nindex++)	m_ltstatus.Add(9999);

					m_naxis_count = int.Parse(ltOption[0]);
					m_strmot_file = ltOption[1];
					if (Open(m_naxis_count, m_strmot_file) < 0)	throw new Exception("Open() Fail");

					piThread._Register(1, 1000);
					piThread._Register(2, 1000);

					for (int nindex = 0; nindex < m_naxis_count; nindex++)
					{
						m_ltalarm_status.Add(false);
						m_ltalarm_code.Add(0);
						m_bstatus_fail.Add(false);
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_xlog, ex, "[SEQ]Driver_R2405_RTEX._Object_Start({0}, {1}) Fail", strObject_Name, ltOption.Count);

				return -1;
			}

			return 1;
		}

		public override int _Object_End()
		{
			try
			{
				if (m_bload == true)	Close();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_R2405_RTEX._Object_End() Fail");

				return -1;
			}

			return 1;
		}

		public override int _Object_Version(out List<string> ltData)
		{
			ltData = new List<string>();

			try
			{
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_R2405_RTEX._Object_Version() Fail");

				return -1;
			}

			return 1;
		}

		public override int _Object_Async_Thread(int nThread_Number)
		{
			try
			{
				if (nThread_Number == 1)
				{


					uint unresult;
					int naxis_no, nloop_count = 0, nnode;
					string strfile_path_home, strwrite_home_info_new = "", strwrite_home_info_old = "";
					bool bhome_info_set_ok = false;
					xUtility_Path xpath = new xUtility_Path();
					xpath._Make_Path("file\\cfg\\home_info.cfg", out strfile_path_home);
					List<uint> ltnode_connection = new List<uint>();
					for (nnode = 0; nnode < m_naxis_count; nnode++) ltnode_connection.Add(0);

					while (true)
					{
						nloop_count++;

						if (nloop_count >= 3)
						{
							nloop_count = 0;

							if (bhome_info_set_ok == true)
							{
								strwrite_home_info_new = "";
								for (naxis_no = 0; naxis_no < xDefine.cSVM_COUNT; naxis_no++) strwrite_home_info_new += m_io._Equal(string.Format(gi.me.diSVM_Home_X, naxis_no), gd.me.diSVM_Home_X.Yes) > 0 ? "1" : "0";

								if (strwrite_home_info_new != strwrite_home_info_old)
								{
									strwrite_home_info_old = strwrite_home_info_new;

									using (StreamWriter sw = new StreamWriter(strfile_path_home, false, Encoding.Default)) sw.Write(strwrite_home_info_new);
								}
							}
							else
							{
								bhome_info_set_ok = true;

								if (xpath._Is_File(strfile_path_home) > 0)
								{
									using (StreamReader sr = new StreamReader(strfile_path_home, Encoding.Default))
									{
										uint unvalue1 = 0, unvalue2 = 0;
										string strget = sr.ReadLine();
										List<int> lthome_axis = new List<int>();
										if (strget != null &&
											strget.Length == xDefine.cSVM_COUNT)
										{
											for (int nindex = 0; nindex < xDefine.cSVM_COUNT; nindex++)
											{
												if (strget[nindex] == '1') lthome_axis.Add(nindex);
											}

											foreach (int naxis in lthome_axis)
											{
												if (CAXM.AxmSignalIsServoOn(naxis, ref unvalue1) != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS || unvalue1 != 1) continue;
												if (CAXM.AxmSignalReadLimit(naxis, ref unvalue1, ref unvalue2) != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS || unvalue1 == 1 || unvalue2 == 1) continue;
												if (CAXM.AxmSignalReadServoAlarm(naxis, ref unvalue1) != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS || unvalue1 == 1) continue;
												if (CAXM.AxmSignalReadStop(naxis, ref unvalue1) != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS || unvalue1 == 1) continue;
												if (CAXM.AxmSignalReadInpos(naxis, ref unvalue1) != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS || unvalue1 != 1) continue;

												CAXM.AxmHomeSetResult(naxis, 1);

												m_xlog._Write("Driver_R2405_RTEX._Home Set OK({0})", naxis);
											}
										}
									}
								}
							}
						}

						for (nnode = 0; nnode < m_naxis_count; nnode++)
						{
							unresult = CAXL.AxlGetModuleNodeStatus(0, nnode);

							if (ltnode_connection[nnode] != unresult)
							{
								ltnode_connection[nnode] = unresult;

								m_io._Set(string.Format(gi.me.dSVM_Node_Connection_X, nnode), unresult == (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS ? gd.me.dSVM_Node_Connection_X.Online : gd.me.dSVM_Node_Connection_X.Offline);
							}
						}

						Thread.Sleep(1000 * 3);
					}
				}
				else if (nThread_Number == 2)
				{
					uint unresult, unalarm_code = 0;
					bool balarm_exist;

					for (int nindex = 0; nindex < m_naxis_count; nindex++) m_io._Set(string.Format(gi.me.siSVM_Alarm_No_X, nindex), "0");
					while (true)
					{
						for (int nindex = 0; nindex < m_naxis_count; nindex++)
						{
							lock (m_lock)
							{
								balarm_exist = m_ltalarm_status[nindex];
							}

							if (balarm_exist == true)
							{
								if (m_ltalarm_code[nindex] == 0)
								{
									unresult = CAXM.AxmStatusRequestServoAlarm(nindex);
									if (unresult == (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
									{
										Thread.Sleep(1000);
										unresult = CAXM.AxmStatusReadServoAlarm(nindex, 0, ref unalarm_code);
										if (unresult == (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
										{
											m_ltalarm_code[nindex] = (int)unalarm_code;
											m_io._Set(string.Format(gi.me.siSVM_Alarm_No_X, nindex), unalarm_code.ToString());
										}
									}
								}
							}
							else
							{
								lock (m_lock)
								{
									if (m_ltalarm_code[nindex] != 0)
									{
										m_ltalarm_code[nindex] = 0;
										m_io._Set(string.Format(gi.me.siSVM_Alarm_No_X, nindex), "0");
									}
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_R2405_RTEX._Object_Async_Thread({0}) Fail", nThread_Number);

				return -1;
			}

			return 1;
		}

		public override int _Online_Check(string strIdentifier)
		{
			try
			{
				if (m_bdeivce_open == true)	return 1;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_R2405_RTEX._Online_Check({0}) Fail", strIdentifier);

				return -1;
			}

			return 1;
		}

		public override int _Digital_Input(string strName, List<string> ltDescriptor, string strUnit, List<string> ltOption, out string strValue)
		{
			strValue = "";

			try
			{
				if		(m_bdeivce_open != true)	throw new Exception("Device Not Open");
				else if (ltOption.Count != 2)		throw new Exception(string.Format("Option Count Fail : {0}", ltOption.Count));

				int nio_no		= int.Parse(ltOption[0]);
				int naxis_no	= int.Parse(ltOption[1]);
				switch (nio_no)
				{
					case 0:	return Get_Status(naxis_no, out strValue);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_R2405_RTEX._Digital_Input({0}, {1}, {2}, {3}) Fail", strName, ltDescriptor.Count, strUnit, ltOption.Count);

				return -1;
			}

			return 1;
		}

		public override int _Digital_Output(string strName, List<string> ltDescriptor, string strUnit, List<string> ltOption, string strValue)
		{
			try
			{
				if		(m_bdeivce_open != true)	throw new Exception("Device Not Open");
				else if (ltOption.Count != 2)		throw new Exception(string.Format("Option Count Fail : {0}", ltOption.Count));

				int nio_no		= int.Parse(ltOption[0]);
				int naxis_no	= int.Parse(ltOption[1]);
				switch (nio_no)
				{
					case 0:
						return Set_Control(naxis_no, strValue);
					case 1:
						return Set_Control_Jog(naxis_no, strValue);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_R2405_RTEX._Digital_Output({0}, {1}, {2}, {3}) Fail", strName, ltDescriptor.Count, strUnit, ltOption.Count);

				return -1;
			}

			return 1;
		}

		public override int _Analog_Input(string strName, double dMin, double dMax, int nDecimal, string strUnit, List<string> ltOption, out string strValue)
		{
			strValue = "";

			try
			{

			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_R2405_RTEX._Analog_Input({0}, {1}, {2}, {3}, {4}) Fail", strName, dMin, dMax, nDecimal, strUnit, ltOption);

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
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_R2405_RTEX._Analog_Output({0}, {1}, {2}, {3}, {4}) Fail", strName, dMin, dMax, nDecimal, strUnit, ltOption);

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
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_R2405_RTEX._String_Input({0}, {1}, {2}) Fail", strName, strUnit, ltOption.Count);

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
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_R2405_RTEX._String_Output({0}, {1}, {2}) Fail", strName, strUnit, ltOption.Count);

				return -1;
			}

			return 1;
		}



		private int			Open(int nAxis_Count, string strMot_File)
		{
			try
			{
				m_xlog._Write("Driver_R2405_RTEX.Open() Start");

				#region CHECK OPEN
				uint unresult = 0;

				if (CAXL.AxlIsOpened() != (int)AXT_BOOLEAN.TRUE)
				{
					unresult = CAXL.AxlOpen(7);

					if (unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)	throw new Exception(string.Format("CAXL.AxlOpen(7) Fail\nReturn Code : {0}", unresult));

					m_xlog._Write("CAXL.AxlOpen(7) Success");
				}
				#endregion

				#region CAXM.AxmInfoGetAxisCount()
				int naxis_count = 0;
				unresult = CAXM.AxmInfoGetAxisCount(ref naxis_count);

				if		(unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)	throw new Exception(string.Format("CAXM.AxmInfoGetAxisCount() Fail\nReturn Code : {0}", unresult));
				else if (naxis_count != nAxis_Count)						throw new Exception(string.Format("CAXM.AxmInfoGetAxisCount() Check Fail\nReal vs Read[{0} != {1}]", nAxis_Count, naxis_count));

				m_xlog._Write("CAXM.AxmInfoGetAxisCount() Success");
				#endregion

				#region CAXM.AxmMotLoadParaAll()
				string strfile;
				xUtility_Path xpath = new xUtility_Path();
				xpath._Make_Path(strMot_File, out strfile);
				if (xpath._Is_File(strfile) < 0)	throw new Exception("File Not Exist");

				unresult = CAXM.AxmMotLoadParaAll(strfile);
				if (unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)	throw new Exception(string.Format("CAXM.AxmMotLoadParaAll() Fail\nReturn Code : {0}", unresult));

				m_xlog._Write("CAXM.AxmMotLoadParaAll() Success");
				#endregion

				m_bdeivce_open = true;

				m_io._Set(gi.me.dSVM_Communication, gd.me.dSVM_Communication.Online);

				m_xlog._Write("Driver_R2405_RTEX.Open() End");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_R2405_RTEX.Open({0}, {1}) Fail", nAxis_Count, strMot_File);

				return -1;
			}

			return 1;
		}

		private int			Close()
		{
			try
			{
				m_xlog._Write("Driver_RTEX_R32IO_LCM.Close() Start");

				if (CAXL.AxlIsOpened() == (int)AXT_BOOLEAN.TRUE)	CAXL.AxlClose();

				m_bdeivce_open = false;

				m_io._Set(gi.me.dSVM_Communication, gd.me.dSVM_Communication.Offline);

				m_xlog._Write("Driver_RTEX_R32IO_LCM.Close() End");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_R2405_RTEX.Close() Fail");

				return -1;
			}

			return 1;
		}

		private void		Exception_Log(xLog pLog, Exception Ex, string strFormat, int naxis)
		{
			try
			{
				if (m_bstatus_fail[naxis] == false)
				{
					m_bstatus_fail[naxis] = true;
					xUtility_Ex_Log._Write(pLog, Ex, strFormat, naxis);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(pLog, Ex, strFormat, naxis);				
			}
		}


		private int			Get_Status(int nAxis_No, out string strValue)
		{
			strValue = "";

			try
			{
				bool balarm_exist = false;
				uint unstatus = 0, unresult = 0, unvalue1 = 0, unvalue2 = 0;

				unresult = CAXM.AxmSignalIsServoOn(nAxis_No, ref unvalue1);
				if (unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)	throw new Exception(string.Format("CAXM.AxmSignalIsServoOn({0}) Fail : Return Code[{1}]", nAxis_No, unresult));
				unstatus += (uint)(unvalue1 == 1 ? 0x00000001: 0x00000000);		//ServoOn

				unresult = CAXM.AxmSignalReadLimit(nAxis_No, ref unvalue1, ref unvalue2);
				if (unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)	throw new Exception(string.Format("CAXM.AxmSignalReadLimit({0}) Fail : Return Code[{1}]", nAxis_No, unresult));
				unstatus += (uint)(unvalue1 == 1 ? 0x00000010 : 0x00000000);	//Limit Positive
				unstatus += (uint)(unvalue2 == 1 ? 0x00000100 : 0x00000000);    //Limit Negative

				unresult = CAXM.AxmHomeGetResult(nAxis_No, ref unvalue1);
				if (unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)	throw new Exception(string.Format("CAXM.AxmSignalReadInputBit({0}, 0) Fail : Return Code[{1}]", nAxis_No, unresult));
				unstatus += (uint)(unvalue1 == 1 ? 0x00001000 : 0x00000000);    //Home
				
				unresult = CAXM.AxmSignalReadServoAlarm(nAxis_No, ref unvalue1);
				if (unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)	throw new Exception(string.Format("CAXM.AxmSignalReadServoAlarm({0}, 0) Fail : Return Code[{1}]", nAxis_No, unresult));
				unstatus += (uint)(unvalue1 == 1 ? 0x00010000 : 0x00000000);    //Alarm
				balarm_exist = unvalue1 == 1;

				unresult = CAXM.AxmSignalReadStop(nAxis_No, ref unvalue1);
				if (unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)	throw new Exception(string.Format("CAXM.AxmSignalReadStop({0}, 0) Fail : Return Code[{1}]", nAxis_No, unresult));
				unstatus += (uint)(unvalue1 == 1 ? 0x00100000 : 0x00000000);    //EStop

				if (m_ltstatus[nAxis_No] != unstatus)
				{
					m_ltstatus[nAxis_No] = unstatus;

					m_io._Set(string.Format(gi.me.diSVM_ServoOn_X, nAxis_No),			(unstatus & 0x00000001) > 0 ? gd.me.diSVM_ServoOn_X.Yes			: gd.me.diSVM_ServoOn_X.No);
					m_io._Set(string.Format(gi.me.diSVM_Limit_Positive_X, nAxis_No),	(unstatus & 0x00000010) > 0 ? gd.me.diSVM_Limit_Positive_X.Detect	: gd.me.diSVM_Limit_Positive_X.NotDetect);
					m_io._Set(string.Format(gi.me.diSVM_Limit_Negative_X, nAxis_No),	(unstatus & 0x00000100) > 0 ? gd.me.diSVM_Limit_Negative_X.Detect	: gd.me.diSVM_Limit_Negative_X.NotDetect);
					m_io._Set(string.Format(gi.me.diSVM_Home_X, nAxis_No),				(unstatus & 0x00001000) > 0 ? gd.me.diSVM_Home_X.Yes				: gd.me.diSVM_Home_X.No);
					m_io._Set(string.Format(gi.me.diSVM_Alarm_X, nAxis_No),			(unstatus & 0x00010000) > 0 ? gd.me.diSVM_Alarm_X.Alarm			: gd.me.diSVM_Alarm_X.NotAlarm);
					m_io._Set(string.Format(gi.me.diSVM_EStop_X, nAxis_No),			(unstatus & 0x00100000) > 0 ? gd.me.diSVM_EStop_X.Yes				: gd.me.diSVM_EStop_X.No);
				}
				


				double dpos = 0, dspeed = 0;
				unresult = CAXM.AxmStatusGetActPos(nAxis_No, ref dpos);
				if (unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)	throw new Exception(string.Format("CAXM.AxmSignalReadInputBit({0}, 0) Fail : Return Code[{1}]", nAxis_No, unresult));
				m_xlog._Write("nAxis_No : {0}, dpos : {1}", nAxis_No, dpos.ToString());
				m_io._Set(string.Format(gi.me.aiSVM_Position_X, nAxis_No), dpos.ToString());


				unresult = CAXM.AxmStatusReadVel(nAxis_No, ref dspeed);
				if (unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)	throw new Exception(string.Format("CAXM.AxmStatusReadVel({0}, 0) Fail : Return Code[{1}]", nAxis_No, unresult));
				m_io._Set(string.Format(gi.me.aiSVM_Vel_X, nAxis_No), dspeed.ToString());


				unresult = CAXM.AxmSignalReadInpos(nAxis_No, ref unvalue1);     //Inposition
				if (unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS) throw new Exception(string.Format("CAXM.AxmStatusReadInMotion({0}, 0) Fail : Return Code[{1}]", nAxis_No, unresult));
				strValue = unvalue1 == 1 ? gd.me.diSVM_Inposition_X.Yes : gd.me.diSVM_Inposition_X.No;

			
				unresult = CAXM.AxmSignalReadServoAlarm(nAxis_No, ref unvalue1);
				if (unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS) throw new Exception(string.Format("CAXM.AxmSignalReadServoAlarm({0}, 0) Fail : Return Code[{1}]", nAxis_No, unresult));
				unstatus += (uint)(unvalue1 == 1 ? 0x00010000 : 0x00000000);    //Alarm
				balarm_exist = unvalue1 == 1;

				lock (m_lock)
				{
					m_ltalarm_status[nAxis_No] = balarm_exist;
				}
			}
			catch (Exception ex)
			{
				Exception_Log(m_xlog, ex, "[SEQ]Driver_R2405_RTEX.Get_Status() Fail", nAxis_No);				
				return -1;
			}

			m_bstatus_fail[nAxis_No] = false;
			return 1;
		}

		private int			Set_Control(int nAxis_No, string strValue)
		{
			try
			{
				uint unresult = 0;

				switch (strValue)
				{
					case gd.me.doSVM_Control_X.ServoOn:
						unresult = CAXM.AxmSignalServoOn(nAxis_No, (uint)AXT_BOOLEAN.TRUE);
						if (unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)	throw new Exception(string.Format("CAXM.AxmSignalServoOn({0}, TRUE) Fail : Return Code[{1}]", nAxis_No, unresult));

						break;
					case gd.me.doSVM_Control_X.ServoOff:
						unresult = CAXM.AxmSignalServoOn(nAxis_No, (uint)AXT_BOOLEAN.FALSE);
						if (unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)	throw new Exception(string.Format("CAXM.AxmSignalServoOn({0}, FALSE) Fail : Return Code[{1}]", nAxis_No, unresult));

						break;
					case gd.me.doSVM_Control_X.Home:
						if (m_io._Equal(gi.me.dSVM_Control_Lock, gd.me.dSVM_Control_Lock.No) < 0)	throw new Exception("SVM Lock Status");
						
						unresult = CAXM.AxmHomeSetStart(nAxis_No);
						if (unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)	throw new Exception(string.Format("CAXM.AxmHomeSetStart({0}) Fail : Return Code[{1}]", nAxis_No, unresult));

						break;
					case gd.me.doSVM_Control_X.MoveAbs:
					case gd.me.doSVM_Control_X.MoveRel:
						{
							if (m_io._Equal(gi.me.dSVM_Control_Lock, gd.me.dSVM_Control_Lock.No) < 0)	throw new Exception("SVM Lock Status");
							
							unresult = CAXM.AxmMotSetAbsRelMode(nAxis_No, (uint)(strValue == gd.me.doSVM_Control_X.MoveAbs ? AXT_MOTION_ABSREL.POS_ABS_MODE : AXT_MOTION_ABSREL.POS_REL_MODE));
							if (unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)	throw new Exception(string.Format("CAXM.AxmMotSetAbsRelMode({0}, {1}) Fail : Return Code[{2}]", nAxis_No, strValue, unresult));

							double dpos		= m_io._Get_Analog_Double(string.Format(gi.me.aSVM_Set_Move_Position_X,	nAxis_No));
							double dspeed	= m_io._Get_Analog_Double(string.Format(gi.me.aSVM_Set_Move_Vel_X,		    nAxis_No));
							double dacc		= m_io._Get_Analog_Double(string.Format(gi.me.aSVM_Set_Move_Acc_X,			nAxis_No));
							double ddec		= m_io._Get_Analog_Double(string.Format(gi.me.aSVM_Set_Move_Dec_X,			nAxis_No));

							unresult = CAXM.AxmMoveStartPos(nAxis_No, dpos, dspeed, dacc, ddec);
							if (unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)	throw new Exception(string.Format("CAXM.AxmMoveStartPos({0}, {1}, {2}, {3}, {4}) Fail : Return Code[{5}]", nAxis_No, dpos, dspeed, dacc, ddec, unresult));
						}

						break;
					
					case gd.me.doSVM_Control_X.Stop:
						unresult = CAXM.AxmMoveSStop(nAxis_No);
						if (unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)	throw new Exception(string.Format("CAXM.AxmMoveSStop({0}) Fail : Return Code[{1}]", nAxis_No, unresult));

						break;
					case gd.me.doSVM_Control_X.EStop:
						unresult = CAXM.AxmMoveEStop(nAxis_No);
						if (unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)	throw new Exception(string.Format("CAXM.AxmMoveEStop({0}) Fail : Return Code[{1}]", nAxis_No, unresult));

						break;
					case gd.me.doSVM_Control_X.AlarmReset:
						unresult = CAXM.AxmSignalServoAlarmReset(nAxis_No, (uint)AXT_USE.ENABLE);
						if (unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)	throw new Exception(string.Format("CAXM.AxmSignalServoAlarmReset({0}) Fail : Return Code[{1}]", nAxis_No, unresult));

						break;
					case gd.me.doSVM_Control_X.ClearPos:
						unresult = CAXM.AxmStatusSetActPos(nAxis_No, 0);
						if (unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)	throw new Exception(string.Format("CAXM.AxmStatusSetActPos({0}) Fail : Return Code[{1}]", nAxis_No, unresult));

						unresult = CAXM.AxmStatusSetCmdPos(nAxis_No, 0);
						if (unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)	throw new Exception(string.Format("CAXM.AxmStatusSetCmdPos({0}) Fail : Return Code[{1}]", nAxis_No, unresult));

						break;
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_R2405_RTEX.Set_Control({0}, {1}) Fail", nAxis_No, strValue);

				return -1;
			}

			return 1;
		}

		private int			Set_Control_Jog(int nAxis_No, string strValue)
		{
			try
			{
				if (m_io._Equal(gi.me.dSVM_Control_Lock, gd.me.dSVM_Control_Lock.No) < 0)	throw new Exception(string.Format("SVM Lock Status", nAxis_No));

				uint unresult = 0;

				switch (strValue)
				{
					case gd.me.doSVM_Control_Jog_X.Plus:
						{
							double dspeed	= m_io._Get_Analog_Double(string.Format(gi.me.aSVM_Set_Move_Vel_X,   nAxis_No));
							double dacc		= m_io._Get_Analog_Double(string.Format(gi.me.aSVM_Set_Move_Acc_X,	  nAxis_No));
							double ddec		= m_io._Get_Analog_Double(string.Format(gi.me.aSVM_Set_Move_Dec_X,	  nAxis_No));

							unresult = CAXM.AxmMoveVel(nAxis_No, dspeed, dacc, ddec);
							if (unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)	throw new Exception(string.Format("CAXM.AxmMoveVel({0}, {1}, {2}, {3}) Fail : Return Code[{4}]", nAxis_No, dspeed, dacc, ddec, unresult));
						}

						break;
					case gd.me.doSVM_Control_Jog_X.Minus:
						{
							double dspeed	= m_io._Get_Analog_Double(string.Format(gi.me.aSVM_Set_Move_Vel_X,   nAxis_No));
							double dacc		= m_io._Get_Analog_Double(string.Format(gi.me.aSVM_Set_Move_Acc_X,   nAxis_No));
							double ddec		= m_io._Get_Analog_Double(string.Format(gi.me.aSVM_Set_Move_Dec_X,   nAxis_No));

							unresult = CAXM.AxmMoveVel(nAxis_No, dspeed * -1, dacc, ddec);
							if (unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)	throw new Exception(string.Format("CAXM.AxmMoveVel({0}, {1}, {2}, {3}) Fail : Return Code[{4]", nAxis_No, dspeed, dacc, ddec, unresult));
						}

						break;
					case gd.me.doSVM_Control_Jog_X.Stop:
						unresult = CAXM.AxmMoveSStop(nAxis_No);
						if (unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)	throw new Exception(string.Format("CAXM.AxmMoveSStop({0}) Fail : Return Code[{1}]", nAxis_No, unresult));

						break;
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_R2405_RTEX.Set_Control_Jog({0}, {1}) Fail", nAxis_No, strValue);

				return -1;
			}

			return 1;
		}
	}
}
