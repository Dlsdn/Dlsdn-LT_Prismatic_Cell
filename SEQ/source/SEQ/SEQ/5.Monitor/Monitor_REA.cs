using System;
using System.Collections.Generic;
using System.Threading;
using EF.Factory;
using EF.Utility;
using IO_INFO;



namespace SEQ
{
	class Monitor_REA : iSequence
	{
		private iIO m_io			= null;
		private iAlarm m_alarm		= null;
		private iCommon_Log m_log	= null;



		public override int _Object_Start(string strObject_Name, iFactory piFactory, iThread piThread, List<string> ltOption)
		{
			m_log			= piFactory._Get_Handle_Common_Log("sequence");

			try
			{
				m_log._Write("************************************************************ Monitor_REA START ************************************************************");

				if (ltOption.Count != 2) throw new Exception(string.Format("Option Count[{0}] != 2", ltOption.Count));

				xCommon.Set_Start(piFactory);
				xInspection.Set_Start(piFactory);
				xInspection.Set_File_Link_Reason_Register(ltOption[0].Trim());
				xInspection_Data.Set_Start(piFactory);
				xInspection_Data.Set_File_Link_Reason_Priority(ltOption[1].Trim());

				m_io	= piFactory._Get_Handle_IO();
				m_alarm	= piFactory._Get_Handle_Alarm();

				piThread._Register(01, 1000);   // Reason
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "Monitor_REA._Object_Start({0}) Fail", strObject_Name);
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
				xUtility_Ex_Log._Write(m_log, ex, "Monitor_REA._Object_End() Fail");
				return -1;
			}
			return 1;
		}

		public override int _Object_Version(out List<string> ltData)
		{
			ltData = new List<string>();
			try
			{
				ltData.Add("2023-12-19: 개발 Start");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "Monitor_REA._Object_Version() Fail");
				return -1;
			}
			return 1;
		}

		public override int _Object_Async_Thread(int nThread_Number)
		{
			string strlot_control;
			try
			{
				while (true)
				{
					Thread.Sleep(100);
					try
					{
						strlot_control	= m_io._Get(gi.me.dLOT_Control);
						if (strlot_control == gd.me.dLOT_Control.End ||
							xCommon.ptCAN_EXIST_ALL != true)	
							m_io._Set(gi.me.dMON_REA_Change_Possible, gd.me.dMON_REA_Change_Possible.Yes);
						else									m_io._Set(gi.me.dMON_REA_Change_Possible, gd.me.dMON_REA_Change_Possible.No);
						
						if (m_io._Equal(gi.me.dMON_REA_Change_Event_Register, gd.me.dMON_REA_Change_Event_Register.Yes) > 0) 
						{
							xCommon.m_mutex_reason.WaitOne();
							xInspection.File_Read_Reason_Register();
							xCommon.m_mutex_reason.ReleaseMutex();
						}
						if (m_io._Equal(gi.me.dMON_REA_Change_Event_Priority, gd.me.dMON_REA_Change_Event_Priority.Yes) > 0) 
						{
							xCommon.m_mutex_reason.WaitOne();
							xInspection_Data.File_Read_Reason_Priority();
							xCommon.m_mutex_reason.ReleaseMutex();
						}
					}
					catch (Exception ex)
					{
						xCommon.m_mutex_reason.ReleaseMutex();
						xUtility_Ex_Log._Write(m_log, ex, "Monitor_REA.Thread_Reason() Fail");
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "Monitor_REA._Object_Async_Thread({0}) Fail", nThread_Number);
				return -1;
			}
		}

		public override int _Object_Main(string strMode = "")
		{
			try
			{
			}
			catch (Exception ex)
			{
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Monitor_REA._Object_Main()");
				xUtility_Ex_Log._Write(m_log, ex, "Monitor_REA._Object_Main({0}) Fail", strMode);
			}
			return -1;
		}
	}
}
