using System;
using System.Collections.Generic;
using System.Threading;
using EF.Factory;
using EF.Utility;
using EF.Part;
using IO_INFO;



namespace SEQ
{
	class Control_Mode : iSequence
	{
		private iIO m_io			= null;
		private iCommon_Log m_log	= null;
		private iAlarm m_alarm		= null;

		private int m_nsleep_main	= 10;
		
		public override int _Object_Start(string strObject_Name, iFactory piFactory, iThread piThread, List<string> ltOption)
		{
			m_log		= piFactory._Get_Handle_Common_Log("sequence");
			
			try
			{
				m_log._Write("************************************************************ Control_Mode START ************************************************************");

				m_io	= piFactory._Get_Handle_IO();
				m_alarm	= piFactory._Get_Handle_Alarm();

				xCommon.Set_Start(piFactory);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "Control_Mode._Object_Start({0}) Fail", strObject_Name);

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
				xUtility_Ex_Log._Write(m_log, ex, "Control_Mode._Object_End() Fail");

				return -1;
			}

			return 1;
		}

		public override int _Object_Version(out List<string> ltData)
		{
			ltData = new List<string>();

			try
			{
				ltData.Add("2023-03-13 : 개발 Start");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "Control_Mode._Object_Version() Fail");

				return -1;
			}

			return 1;
		}

		public override int _Object_Async_Thread(int nThread_Number)
		{
			try
			{
				
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "Control_Mode._Object_Async_Thread({0}) Fail", nThread_Number);

				return -1;
			}

			return 1;
		}

		public override int _Object_Main(string strMode = "")
		{
			try
			{
				m_nsleep_main	= m_io._Get_Analog_Integer(gi.me.aOEM_Sleep_CTL_Mode);
				
				int nresult		= -1;
				switch (strMode)
				{
					case gd.me.dCTL_Mode_Mode.Maint:	nresult = Control_Maint(strMode);	break;
					case gd.me.dCTL_Mode_Mode.Ready:	nresult = Control_Ready(strMode);	break;
				}

				m_io._Set(gi.me.dCTL_Mode_Status, nresult > 0 ? gd.me.dCTL_Mode_Status.Idle : gd.me.dCTL_Mode_Status.Aborted);
			}
			catch (Exception ex)
			{
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Control_Mode._Object_Main()");

				xUtility_Ex_Log._Write(m_log, ex, "Control_Mode._Object_Main({0}) Fail", strMode);

				return -1;
			}

			return 1;
		}

		

		private int			Control_Maint(string strMode)
		{
			try
			{
				m_log._Write("Control_Mode.Control_Maint() Start");

				if (Check_Condition(strMode) < 0)	return -1;

				Call_Recovery(strMode);

				m_io._Set(gi.me.dSYS_Mode, gd.me.dSYS_Mode.Maint);

				m_log._Write("Control_Mode.Control_Maint() End");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "Control_Mode.Control_Maint() Fail");

				return -1;
			}

			return 1;
		}

		private int			Control_Ready(string strMode)
		{
			int nstep = 0;
				
			try
			{
				m_log._Write("Control_Mode.Control_Ready() Start");

				m_io._Set(gi.me.dCTL_Mode_EQP_Initialize_OK,	gd.me.dCTL_Mode_EQP_Initialize_OK.No);
				
				if (Check_Condition(strMode) < 0)	return -1;

				m_io._Set(gi.me.dCTL_Mode_Auto_Item_All_SEQ_Stop,					gd.me.dCTL_Mode_Auto_Item_All_SEQ_Stop.Wait);
				m_io._Set(gi.me.dCTL_Mode_Auto_Item_INS_StageA_MoveWait,			gd.me.dCTL_Mode_Auto_Item_INS_StageA_MoveWait.Wait);
				m_io._Set(gi.me.dCTL_Mode_Auto_Item_INS_StageB_MoveWait,			gd.me.dCTL_Mode_Auto_Item_INS_StageB_MoveWait.Wait);

				m_io._Set(gi.me.dCTL_Mode_Auto_Item_Sensor_Check,					gd.me.dCTL_Mode_Auto_Item_Sensor_Check.Wait);

				m_io._Set(gi.me.dCTL_Mode_Popup_Show, gd.me.dCTL_Mode_Popup_Show.Show);

				Thread.Sleep(100);


				bool bmng_ins_stagea = false;
				bool bmng_ins_stageb = false;

				while (true)
				{
					switch (Check_Interlock(strMode, nstep))
					{
						case 0: continue;
						case -1: return -1;
					}

					switch (nstep)
					{
						case 0:
							m_io._Set(gi.me.dCTL_Mode_Popup_Show, gd.me.dCTL_Mode_Popup_Show.Show);

							m_io._Set(gi.me.dCTL_Mode_Auto_Item_All_SEQ_Stop, gd.me.dCTL_Mode_Auto_Item_All_SEQ_Stop.Start);

							m_io._Set(gi.me.dSVM_Control_Lock, gd.me.dSVM_Control_Lock.No); 

							xCommon.SEQ_Abort(gi.me.dMNG_INS_StageA_Status,			true);
							xCommon.SEQ_Abort(gi.me.dMNG_INS_StageB_Status,			true);


							m_io._Set(gi.me.dCTL_Mode_Auto_Item_All_SEQ_Stop, gd.me.dCTL_Mode_Auto_Item_All_SEQ_Stop.OK);

							
							m_io._Set(gi.me.dCTL_Mode_Auto_Item_INS_StageA_MoveWait,		 gd.me.dCTL_Mode_Auto_Item_INS_StageA_MoveWait.Start);
							
							xCommon.SEQ_Run(gi.me.dMNG_INS_StageA_Status,	gi.me.dMNG_INS_StageA_Mode,	gd.me.dMNG_INS_StageA_Mode.MoveWait);
							xCommon.SEQ_Run(gi.me.dMNG_INS_StageB_Status,	gi.me.dMNG_INS_StageB_Mode,	gd.me.dMNG_INS_StageB_Mode.MoveWait);

							nstep += 10;

							break;

						case 10:
							if (Check_Initialize(ref bmng_ins_stagea,		  gi.me.dCTL_Mode_Auto_Item_INS_StageA_MoveWait,		 gi.me.dMNG_INS_StageA_Status) < 0)		    return -1;
							if (Check_Initialize(ref bmng_ins_stageb,		  gi.me.dCTL_Mode_Auto_Item_INS_StageB_MoveWait,		 gi.me.dMNG_INS_StageB_Status) < 0)		    return -1;
							
							if (bmng_ins_stagea == true && bmng_ins_stageb == true)
							{
								m_io._Set(gi.me.dCTL_Mode_Auto_Item_Sensor_Check, gd.me.dCTL_Mode_Auto_Item_Sensor_Check.Start);
								nstep += 10;
							}
							break;
						case 20:
							//Sensor Check Mode							
							if (xCommon.CAN_Exist(gi.me.sSCH_CAN_Info_INS_StageA) > 0)
							{
								string strsensor = "";

								if (m_io._Equal(string.Format(gi.me.diIO_INS_StageA_Mat_Detect), gd.me.diIO_INS_StageA_Mat_Detect.On) > 0) strsensor += "1";
								else strsensor += "0";

								if (strsensor.Contains("1") == false && xCommon.ptSYSTEM_OPERATION_MODE == xCommon.teOPERATION_MODE.NORMAL)
								{
									string strrecovery;
									m_alarm._Set_Message_Post_Recovery(" 검사 StageA에 CAN 정보 있으나 실제 센서 미 감지 상태입니다.!\r\n실제 캔 및 정보 확인 후 진행 필요!", "확인", out strrecovery);
									m_io._Set(gi.me.dCTL_Mode_Auto_Item_Sensor_Check, gd.me.dCTL_Mode_Auto_Item_Sensor_Check.NG);
									return -1;
								}
							}
							else if(xCommon.CAN_Exist(gi.me.sSCH_CAN_Info_INS_StageB) > 0)
							{
								string strsensor = "";

								if (m_io._Equal(string.Format(gi.me.diIO_INS_StageA_Mat_Detect), gd.me.diIO_INS_StageA_Mat_Detect.On) > 0) strsensor += "1";
								else strsensor += "0";

								if (strsensor.Contains("1") == true && xCommon.ptSYSTEM_OPERATION_MODE == xCommon.teOPERATION_MODE.NORMAL)
								{
									string strrecovery;
									m_alarm._Set_Message_Post_Recovery(" 검사 StageB에 CAN 정보 있으나 검사 StageA의 실제 센서 상태입니다.!\r\n실제 캔 및 정보 확인 후 진행 필요!", "확인", out strrecovery);
									m_io._Set(gi.me.dCTL_Mode_Auto_Item_Sensor_Check, gd.me.dCTL_Mode_Auto_Item_Sensor_Check.NG);
									return -1;
								}
							}							

							m_io._Set(gi.me.dCTL_Mode_Auto_Item_Sensor_Check, gd.me.dCTL_Mode_Auto_Item_Sensor_Check.OK);


							#region Reset 진행 시 Alarm Area 초기화
							m_io._Set(gi.me.dMON_Alarm_Occur_INS_StageA,		 gd.me.dMON_Alarm_Occur_INS_StageA.No);
							#endregion


							m_io._Set(gi.me.dCTL_Mode_EQP_Initialize_OK, gd.me.dCTL_Mode_EQP_Initialize_OK.Yes);

							nstep += xDefine.tsSEQ_STEP.OK;
							
							
							break;
					}

					if (nstep >= xDefine.tsSEQ_STEP.END) break;

					Thread.Sleep(m_nsleep_main);
				}

				Thread.Sleep(100);

				if (nstep >= xDefine.tsSEQ_STEP.OK)	m_io._Set(gi.me.dSYS_Mode, gd.me.dSYS_Mode.Auto);

				m_log._Write("Control_Mode.Control_Ready() End");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "Control_Mode.Control_Ready() Fail");
			}

			return nstep >= xDefine.tsSEQ_STEP.OK ? 1 : -1;
		}



		private int			Check_Condition(string strMode)
		{
			string strerror_msg = "";
			
			List<int> ltheavy, ltlight;

			try
			{
				switch (strMode)
				{
					case gd.me.dCTL_Mode_Mode.Maint:
						break;
					case gd.me.dCTL_Mode_Mode.Ready:
						{
							m_alarm._Get_Post_List(out ltheavy, out ltlight);

							if (ltheavy.Count > 0) xCommon.Check_Condition("장비 내 헤비 알람 존재\n알람 클리어 후 이니셜 재 진행", ref strerror_msg);
						}

						break;
				}

				if (string.IsNullOrWhiteSpace(strerror_msg) == true)	return 1;
				
				m_alarm._Set_Post((int)xDefine.teALARM_NO.CTL_MODE_CONDITION_FAIL, string.Format("{0} : {1}", strMode, strerror_msg));

				m_log._Write("Control_Mode.Control_{0}() Condition Fail. Msg[{1}]", strMode, strerror_msg);
			}
			catch (Exception ex)
			{
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Control_NG_Picker11.Check_Condition()");

				xUtility_Ex_Log._Write(m_log, ex, "Control_Mode.Check_Condition({0}) Fail", strMode);
			}

			return -1;
		}

		private int			Check_Interlock(string strMode, int nStep)
		{
			try
			{
				if (m_io._Equal(gi.me.dCTL_Mode_Status, gd.me.dCTL_Mode_Status.Abort) > 0)
				{
					Call_Recovery(strMode);

					m_log._Write("Control_Mode.Control_{0}() Abort. Step[{1}]", strMode, nStep);

					return -1;
				}
			}
			catch (Exception ex)
			{
				Call_Recovery(strMode);

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Control_Mode.Check_Interlock()");

				xUtility_Ex_Log._Write(m_log, ex, "Control_Mode.Check_Interlock({0}, {1}) Fail", strMode, nStep);

				return -1;
			}

			return 1;
		}

		private int			Call_Recovery(string strMode)
		{
			try
			{
				xCommon.SEQ_Abort(gi.me.dMNG_INS_StageA_Status);
				xCommon.SEQ_Abort(gi.me.dMNG_INS_StageB_Status);

			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "Control_Mode.Call_Recovery({0}) Fail", strMode);

				return -1;
			}

			return 1;
		}

		private int			Check_Initialize(ref bool bFlag, string strIO_Name_Action_Item, string strIO_Name_Statue)
		{
			try
			{
				if (bFlag == false)
				{
					string strstatus = m_io._Get(strIO_Name_Statue);
					if		(strstatus == "Idle")	
					{
						bFlag = true;

						m_io._Set(strIO_Name_Action_Item, "OK");
					}
					else if (strstatus == "Aborted")
					{
						bFlag = true;

						m_io._Set(strIO_Name_Action_Item, "NG");

						Call_Recovery(gd.me.dCTL_Mode_Mode.Ready);

						return -1;
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "Control_Mode.Check_Initialize({0}, {1}, {2}) Fail", bFlag, strIO_Name_Action_Item, strIO_Name_Statue);

				return -1;
			}

			return 1;
		}
	}
}
