using System;
using System.Collections.Generic;
using System.Threading;
using EF.Factory;
using EF.Utility;
using IO_INFO;



namespace SEQ
{
	class Manager_INS_StageB : iSequence
	{
		private iIO m_io						= null;
		private iAlarm m_alarm					= null;
		private iCommon_Log m_log				= null;
		private xUtility_Time m_xtime			= new xUtility_Time();
		private xUtility_Time m_xinterfacetime	= new xUtility_Time();
		private xUtility_Time m_xtime_tact		= new xUtility_Time();
		private int m_nsleep_main = 10;

		public override int _Object_Start(string strObject_Name, iFactory piFactory, iThread piThread, List<string> ltOption)
		{
			m_log = piFactory._Get_Handle_Common_Log("sequence");

			try
			{
				m_log._Write("************************************************************ Manager_INS_StageB START ************************************************************");

				m_io = piFactory._Get_Handle_IO();
				m_alarm = piFactory._Get_Handle_Alarm();

				xCommon.Set_Start(piFactory);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "Manager_INS_StageB._Object_Start({0}) Fail", strObject_Name);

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
				xUtility_Ex_Log._Write(m_log, ex, "Manager_INS_StageB._Object_End() Fail");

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
				xUtility_Ex_Log._Write(m_log, ex, "Manager_INS_StageB._Object_Version() Fail");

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
				xUtility_Ex_Log._Write(m_log, ex, "Manager_INS_StageB._Object_Async_Thread({0}) Fail", nThread_Number);

				return -1;
			}

			return 1;
		}

		public override int _Object_Main(string strMode = "")
		{
			try
			{
				m_nsleep_main = m_io._Get_Analog_Integer(gi.me.aOEM_Sleep_MNG_INS_Stage);

				int nresult = -1;

				switch (strMode)
				{
					case gd.me.dMNG_INS_StageB_Mode.MoveWait:								nresult = Manager_MoveWait(strMode);							break;
					case gd.me.dMNG_INS_StageB_Mode.ManualInit:								nresult = Manager_ManualInit(strMode);							break;
					case gd.me.dMNG_INS_StageB_Mode.Move3DScan:								nresult = Manager_Move_3D_Scan(strMode);						break;
					case gd.me.dMNG_INS_StageB_Mode.Inspection3DScan:						nresult = Manager_Inspection_3D_Scan(strMode);					break;
					case gd.me.dMNG_INS_StageB_Mode.MoveUnloadPos:							nresult = Manager_Move_UnloadPos(strMode);						break;
					
				}

				m_io._Set(gi.me.dMNG_INS_StageB_Status, nresult > 0 ? gd.me.dMNG_INS_StageB_Status.Idle : gd.me.dMNG_INS_StageB_Status.Aborted);
			}
			catch (Exception ex)
			{
				Call_Recovery(strMode);

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Manager_Manager_INS_StageB._Object_Main()");

				xUtility_Ex_Log._Write(m_log, ex, "Manager_Manager_INS_StageB._Object_Main({0}) Fail", strMode);

				return -1;
			}

			return 1;
		}


		private int			Manager_ManualInit(string strMode) 
		{
			// 수동으로 자재 얹고 DB 생성
			int nstep = 0;
			int ndelay_time = 0;
			try
			{
				m_log._Write("Manager_INS_StageB.Manager_ManualInit() Start");

				if (Check_Condition(strMode) < 0) return -1;				

				m_xtime._Set_Start(m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageB_Action_TimeOut) * 1000);

				while (true)
				{
					switch (Check_Interlock(strMode, nstep, true))
					{
						case 0: continue;
						case -1: return -1;
					}

					switch (nstep)
					{
						case 0:
							m_io._Set(gi.me.doIO_INS_StageB_Align_BWD, gd.me.doIO_INS_StageB_Align_BWD.Off);
							m_io._Set(gi.me.doIO_INS_StageB_Align_FWD, gd.me.doIO_INS_StageB_Align_FWD.On);							

							nstep += 10;
							break;

						case 10:
							if (m_io._Equal(gi.me.diIO_INS_StageB_Align_FWD_1, gd.me.diIO_INS_StageB_Align_FWD_1.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageB_Align_BWD_1, gd.me.diIO_INS_StageB_Align_BWD_1.Off) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageB_Align_FWD_2, gd.me.diIO_INS_StageB_Align_FWD_2.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageB_Align_BWD_2, gd.me.diIO_INS_StageB_Align_BWD_2.Off) > 0)
                            {
								ndelay_time = m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageB_Align_OK_Delay_Time);
								if (ndelay_time > 0) Thread.Sleep(ndelay_time);

								// DB_MAKE
								// nstep += 10;
								nstep += xDefine.tsSEQ_STEP.OK;
                            }
								break;
					}

					if (nstep >= xDefine.tsSEQ_STEP.END) break;

					Thread.Sleep(m_nsleep_main);
				}

				m_log._Write("Manager_INS_StageB.Manager_MoveWait() End");
			}
			catch (Exception ex)
			{
				Call_Recovery(strMode);

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Manager_INS_StageB.Manager_ManualInit()");

				xUtility_Ex_Log._Write(m_log, ex, "Manager_INS_StageB.Manager_ManualInit(Step[{0}]) Fail", nstep);

				return -1;
			}

			return nstep >= xDefine.tsSEQ_STEP.OK ? 1 : -1;
		}

		private int			Manager_MoveWait(string strMode)
		{
			
			int nstep = 0;
			int ndelay_time = 0;

			try
			{
				m_log._Write("Manager_INS_StageB.Manager_MoveWait() Start");

				if (Check_Condition(strMode) < 0) return -1;

				string strstatus, strstatus1, strstatus2;
				int nsvm_no;
				List<bool> ltsvmcheck = new List<bool>();
				List<bool> ltsvmhome  = new List<bool>();

				for (nsvm_no = 0; nsvm_no <= xDefine.cSVM_COUNT; nsvm_no++)
				{
					ltsvmcheck.Add(false);
					ltsvmhome.Add(false);
				}


				m_xtime._Set_Start(m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageB_Action_TimeOut) * 1000);

				while (true)
				{
					switch (Check_Interlock(strMode, nstep, true))
					{
						case 0: continue;
						case -1: return -1;
					}

					switch (nstep)
					{
						case 0:

							m_io._Set(gi.me.doIO_INS_StageB_Align_BWD, gd.me.doIO_INS_StageB_Align_BWD.Off);
							m_io._Set(gi.me.doIO_INS_StageB_Align_FWD, gd.me.doIO_INS_StageB_Align_FWD.On);
                            

							nstep += 10;
							break;
						case 10:
							if (m_io._Equal(gi.me.diIO_INS_StageB_Align_FWD_1, gd.me.diIO_INS_StageB_Align_FWD_1.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageB_Align_BWD_1, gd.me.diIO_INS_StageB_Align_BWD_1.Off) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageB_Align_FWD_2, gd.me.diIO_INS_StageB_Align_FWD_2.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageB_Align_BWD_2, gd.me.diIO_INS_StageB_Align_BWD_2.Off) > 0)
							{
								ndelay_time = m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageB_Align_OK_Delay_Time);
								if (ndelay_time > 0) Thread.Sleep(ndelay_time);		  

								for(nsvm_no = (int)xDefine.teAxis_NO.INS_Stage_X; nsvm_no <= (int)xDefine.teAxis_NO.INS_Stage_Z; nsvm_no++)
                                {
									if (m_io._Equal(string.Format(gi.me.diSVM_Alarm_X, nsvm_no), gd.me.diSVM_Alarm_X.Alarm) > 0)
									{
										ltsvmcheck[nsvm_no] = true;
										ltsvmhome[nsvm_no]  = true;

										xCommon.SEQ_Run(string.Format(gi.me.dSEQ_SVM_Status_X, nsvm_no), string.Format(gi.me.dSEQ_SVM_Mode_X, nsvm_no), gd.me.dSEQ_SVM_Mode_X.AlarmReset);
									}
								}																	
								nstep += 10;
							}

							break;
						case 20:
							for (nsvm_no = (int)xDefine.teAxis_NO.INS_Stage_X; nsvm_no <= (int)xDefine.teAxis_NO.INS_Stage_Z; nsvm_no++)
							{
								if (ltsvmcheck[nsvm_no] == true)
								{
									strstatus = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, nsvm_no));
									if (strstatus == gd.me.dSEQ_SVM_Status_X.Idle) ltsvmcheck[nsvm_no] = false;
									else if (strstatus == gd.me.dSEQ_SVM_Status_X.Aborted)
									{
										Call_Recovery(strMode);

										m_log._Write("Manager_INS_StageB.Manager_MoveWait() Fail. Step[{0}]", nstep);

										return -1;
									}
								}
							}

							if (ltsvmcheck.Contains(true) != true)
							{
								for (nsvm_no = (int)xDefine.teAxis_NO.INS_Stage_X; nsvm_no <= (int)xDefine.teAxis_NO.INS_Stage_Z; nsvm_no++)
								{
									if (m_io._Equal(string.Format(gi.me.diSVM_ServoOn_X, nsvm_no), gd.me.diSVM_ServoOn_X.No) > 0)
									{
										ltsvmcheck[nsvm_no] = true;

										for (int nindex = (int)xDefine.teAxis_NO.INS_Stage_X; nindex <= (int)xDefine.teAxis_NO.INS_Stage_Z; nindex++) ltsvmhome[nsvm_no] = true;

										xCommon.SEQ_Run(string.Format(gi.me.dSEQ_SVM_Status_X, nsvm_no), string.Format(gi.me.dSEQ_SVM_Mode_X, nsvm_no), gd.me.dSEQ_SVM_Mode_X.ServoOn);
									}
								}

								nstep += 10;
							}


							break;
						case 30:
							for (nsvm_no = (int)xDefine.teAxis_NO.INS_Stage_X; nsvm_no <= (int)xDefine.teAxis_NO.INS_Stage_Z; nsvm_no++)
							{
								if (ltsvmcheck[nsvm_no] == true)
								{
									strstatus = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, nsvm_no));
									if (strstatus == gd.me.dSEQ_SVM_Status_X.Idle) ltsvmcheck[nsvm_no] = false;
									else if (strstatus == gd.me.dSEQ_SVM_Status_X.Aborted)
									{
										Call_Recovery(strMode);

										m_log._Write("Manager_INS_StageB.Manager_MoveWait() Fail. Step[{0}]", nstep);

										return -1;
									}
								}
							}

							if (ltsvmcheck.Contains(true) != true)
							{
								for (nsvm_no = (int)xDefine.teAxis_NO.INS_Stage_Z; nsvm_no <= (int)xDefine.teAxis_NO.INS_Stage_Z; nsvm_no++)
								{
									if (ltsvmhome[nsvm_no] == true ||
										m_io._Equal(string.Format(gi.me.diSVM_Home_X, nsvm_no), gd.me.diSVM_Home_X.No) > 0)
									{
										ltsvmcheck[nsvm_no] = true;

										xCommon.SEQ_Run(string.Format(gi.me.dSEQ_SVM_Status_X, nsvm_no), string.Format(gi.me.dSEQ_SVM_Mode_X, nsvm_no), gd.me.dSEQ_SVM_Mode_X.Home);
									}
								}

								nstep += 10;
							}

							break;
						case 40:
							for (nsvm_no = (int)xDefine.teAxis_NO.INS_Stage_Z; nsvm_no <= (int)xDefine.teAxis_NO.INS_Stage_Z; nsvm_no++)
							{
								if (ltsvmcheck[nsvm_no] == true)
								{
									strstatus = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, nsvm_no));
									if (strstatus == gd.me.dSEQ_SVM_Status_X.Idle) ltsvmcheck[nsvm_no] = false;
									else if (strstatus == gd.me.dSEQ_SVM_Status_X.Aborted)
									{
										Call_Recovery(strMode);

										m_log._Write("Manager_INS_StageB.Manager_MoveWait() Fail. Step[{0}]", nstep);

										return -1;
									}
								}
							}

							if (ltsvmcheck.Contains(true) != true)
							{
								for (nsvm_no = (int)xDefine.teAxis_NO.INS_Stage_X; nsvm_no <= (int)xDefine.teAxis_NO.INS_Stage_X; nsvm_no++)
								{
									if (ltsvmhome[nsvm_no] == true ||
										m_io._Equal(string.Format(gi.me.diSVM_Home_X, nsvm_no), gd.me.diSVM_Home_X.No) > 0)
									{
										ltsvmcheck[nsvm_no] = true;

										xCommon.SEQ_Run(string.Format(gi.me.dSEQ_SVM_Status_X, nsvm_no), string.Format(gi.me.dSEQ_SVM_Mode_X, nsvm_no), gd.me.dSEQ_SVM_Mode_X.Home);
									}
								}

								nstep += 10;
							}

							break;
						case 50:
							for (nsvm_no = (int)xDefine.teAxis_NO.INS_Stage_X; nsvm_no <= (int)xDefine.teAxis_NO.INS_Stage_X; nsvm_no++)
							{
								if (ltsvmcheck[nsvm_no] == true)
								{
									strstatus = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, nsvm_no));
									if (strstatus == gd.me.dSEQ_SVM_Status_X.Idle) ltsvmcheck[nsvm_no] = false;
									else if (strstatus == gd.me.dSEQ_SVM_Status_X.Aborted)
									{
										Call_Recovery(strMode);

										m_log._Write("Manager_INS_StageB.Manager_MoveWait() Fail. Step[{0}]", nstep);

										return -1;
									}
								}
							}

							if (ltsvmcheck.Contains(true) != true)
							{
								m_io._Set(gi.me.dMNG_INS_StageB_Current_Position, gd.me.dMNG_INS_StageB_Current_Position.Wait);

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageB_Wait_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageB_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);

								nstep += 10;
							}

							break;
						case 60:
							strstatus1 = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));
							if (strstatus1 == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageB_Wait_Target_X));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageB_Speed_Fast_X));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Status_X.Run);


								nstep += 10;
							}
							else if (strstatus1 == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageB.Manager_MoveWait() Fail. Step[{0}]", nstep);

								return -1;
							}

							break;
						case 70:
							strstatus2 = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X));

							if (strstatus2 == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								m_io._Set(gi.me.dMNG_INS_StageB_Current_Position, gd.me.dMNG_INS_StageB_Current_Position.Wait);
								nstep += xDefine.tsSEQ_STEP.OK;
							}
							else if (strstatus2 == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageB.Manager_MoveWait() Fail. Step[{0}]", nstep);

								return -1;
							}

							break;
					}

					if (nstep >= xDefine.tsSEQ_STEP.END) break;

					Thread.Sleep(m_nsleep_main);
				}			

				m_log._Write("Manager_INS_StageB.Manager_MoveWait() End");
			}
			catch (Exception ex)
			{
				Call_Recovery(strMode);

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Manager_INS_StageB.Manager_MoveWait()");

				xUtility_Ex_Log._Write(m_log, ex, "Manager_INS_StageB.Manager_MoveWait(Step[{0}]) Fail", nstep);

				return -1;
			}

			return nstep >= xDefine.tsSEQ_STEP.OK ? 1 : -1;
		}
		private int			Manager_Move_3D_Scan(string strMode)
		{
			int nstep = 0;
			int ndelay_time = 0;
			m_xtime_tact._Set_Start();

			try
			{
				m_log._Write("Manager_INS_StageB.Manager_Move_3D_Scan() Start");

				if (Check_Condition(strMode) < 0) return -1;

				string strstatusz, strstatusx;
				m_xtime._Set_Start(m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageB_Action_TimeOut) * 1000);


				while (true)
				{
					switch (Check_Interlock(strMode, nstep, false))
					{
						case 0: continue;
						case -1: return -1;
					}

					switch (nstep)
					{
						case 0:
							m_io._Set(gi.me.doIO_INS_StageB_Align_BWD, gd.me.doIO_INS_StageB_Align_BWD.Off);
							m_io._Set(gi.me.doIO_INS_StageB_Align_FWD, gd.me.doIO_INS_StageB_Align_FWD.On);

							nstep += 10;

							break;
						case 10:
							if (m_io._Equal(gi.me.diIO_INS_StageB_Align_FWD_1, gd.me.diIO_INS_StageB_Align_FWD_1.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageB_Align_BWD_1, gd.me.diIO_INS_StageB_Align_BWD_1.Off) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageB_Align_FWD_2, gd.me.diIO_INS_StageB_Align_FWD_2.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageB_Align_BWD_2, gd.me.diIO_INS_StageB_Align_BWD_2.Off) > 0)
							{
								ndelay_time = m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageB_Align_OK_Delay_Time);
								if (ndelay_time > 0) Thread.Sleep(ndelay_time);

								m_io._Set(gi.me.dMNG_INS_StageB_Current_Position, gd.me.dMNG_INS_StageB_Current_Position.Moving);

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageB_Wait_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageB_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);

								nstep += 10;
							}

							break;
						case 20:
							strstatusz = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));
							if (strstatusz == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageB_3D_Scan_Target_X));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageB_3D_Scan_Target_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Status_X.Run);

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageB_3D_Scan_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageB_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);


								nstep += 10;
							}
							else if (strstatusz == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageB.Manager_Move_3D_Scan() Fail. Step[{0}]", nstep);

								return -1;
							}

							break;
						case 30:
							strstatusz = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));
							strstatusx = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X));

							if (strstatusz == gd.me.dSEQ_SVM_Status_X.Idle && strstatusx == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								m_io._Set(gi.me.dMNG_INS_StageB_Current_Position, gd.me.dMNG_INS_StageB_Current_Position.Target);

								nstep += xDefine.tsSEQ_STEP.OK;
							}
							else if (strstatusz == gd.me.dSEQ_SVM_Status_X.Aborted || strstatusx == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageB.Manager_Move_3D_Scan() Fail. Step[{0}]", nstep);

								return -1;
							}

							break;

					}

					if (nstep >= xDefine.tsSEQ_STEP.END) break;

					Thread.Sleep(m_nsleep_main);
				}

			}
			catch (Exception ex)
			{
				Call_Recovery(strMode);

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Manager_INS_StageB.Manager_Move_3D_Scan()");

				xUtility_Ex_Log._Write(m_log, ex, "Manager_INS_StageB.Manager_Move_3D_Scan(Step[{0}]) Fail", nstep);

				return -1;
			}

			return nstep >= xDefine.tsSEQ_STEP.OK ? 1 : -1;
		}

		private int			Manager_Inspection_3D_Scan(string strMode)
		{

			m_log._Write("Manager_INS_StageB.Manager_Inspection_3D_Scan() Start");

			int nstep = 0;
			try
			{
				if (Check_Condition(strMode) < 0) return -1;

				m_xtime._Set_Start(m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageB_Action_TimeOut) * 1000);

				uint unseq_no = 0;
				string strstatusx, strstatusz;
				int ndelay_time = 0;

				string strcan_info = m_io._Get(gi.me.sSCH_CAN_Info_INS_StageB);
				xInspection_Data.tsDATA tsdata = xInspection_Data.Data_Get_ID(strcan_info);

				while (true)
				{
					switch (Check_Interlock(strMode, nstep, true))
					{
						case 0: continue;
						case -1: return -1;
					}

					switch (nstep)
					{
						case 0:
							m_io._Set(gi.me.doIO_INS_StageB_Align_BWD, gd.me.doIO_INS_StageB_Align_BWD.Off);
							m_io._Set(gi.me.doIO_INS_StageB_Align_FWD, gd.me.doIO_INS_StageB_Align_FWD.On);
							nstep += 10;
							break;
						case 10:
							if (m_io._Equal(gi.me.diIO_INS_StageB_Align_FWD_1, gd.me.diIO_INS_StageB_Align_FWD_1.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageB_Align_BWD_1, gd.me.diIO_INS_StageB_Align_BWD_1.Off) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageB_Align_FWD_2, gd.me.diIO_INS_StageB_Align_FWD_2.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageB_Align_BWD_2, gd.me.diIO_INS_StageB_Align_BWD_2.Off) > 0)
							{
								ndelay_time = m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageB_Align_OK_Delay_Time);
								if (ndelay_time > 0) Thread.Sleep(ndelay_time);

								m_io._Set(gi.me.dMNG_INS_StageB_Current_Position, gd.me.dMNG_INS_StageB_Current_Position.Moving);

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageB_Wait_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageB_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);

								nstep += 10;
							}
							break;

						case 20:
							strstatusz = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));
							if (strstatusz == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageB_3D_Scan_Target_X));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageB_Speed_Fast_X));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Status_X.Run);

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageB_3D_Scan_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageB_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);


								nstep += 10;
							}
							else if (strstatusz == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageB.Manager_Inspection_3D_Scan() Fail. Step[{0}]", nstep);

								return -1;
							}
							break;

						case 30:
							strstatusz = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));
							strstatusx = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X));

							if (strstatusz == gd.me.dSEQ_SVM_Status_X.Idle && strstatusx == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								m_io._Set(gi.me.dMNG_INS_StageB_Current_Position, gd.me.dMNG_INS_StageB_Current_Position.Target);

								nstep += 10;
							}
							else if (strstatusz == gd.me.dSEQ_SVM_Status_X.Aborted || strstatusx == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);
								m_log._Write("Manager_INS_StageB.Manager_Inspection_3D_Scan() Fail. Step[{0}]", nstep);
								return -1;
							}
							break;

						case 40:
							if (int.Parse(strcan_info) < 1)
							{
								m_log._Write("Manager_INS_StageB.Manager_Inspection_3D_Scan : Skip Not Can");
								unseq_no = 0;
								nstep = 50;

								Thread.Sleep(10);
								continue;
							}
							else
							{
								tsdata = xInspection_Data.Data_Get_ID(strcan_info);

								if (string.IsNullOrWhiteSpace(tsdata.strjudge_3d_line_scan) != true)
								{
									m_log._Write("Manager_INS_StageB.Manager_Inspection_3D_Scan : Already Done");
									nstep += xDefine.tsSEQ_STEP.OK;

									break;
								}
							}

							unseq_no = 0;

							if (xCommon.m_tsrecipe.bskip_telecentric == false)
							{
								unseq_no = xInspection.Send_Grab(xInspection_Data.teINSPECTION_MODULE.TD_LINE_SCAN, strcan_info, 1, tsdata);
							}

							m_log._Write("Manager_INS_StageB.Manager_Inspection_3D_Scan() Step[{0}] , [unseq_no : {1}, can_info : {2}]", nstep, unseq_no, strcan_info);

							nstep += 10;
							break;

						case 50:
							if (unseq_no == 0 || xInspection.Check_Grab_Done_Complete(xInspection_Data.teINSPECTION_MODULE.TD_LINE_SCAN, unseq_no) > 0)
							{
								m_io._Set(gi.me.dSCH_Complete_3D_Scan, gd.me.dSCH_Complete_3D_Scan.Yes);

								nstep += xDefine.tsSEQ_STEP.OK;
							}
							break;
					}

					if (nstep >= xDefine.tsSEQ_STEP.END) break;
					Thread.Sleep(m_nsleep_main);
				}
			}
			catch (Exception ex)
			{
				Call_Recovery(strMode);
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Manager_INS_StageB.Manager_Inspection_3D_Scan()");
				xUtility_Ex_Log._Write(m_log, ex, "Manager_INS_StageB.Manager_Inspection_3D_Scan(Step[{0}]) Fail", nstep);
				return -1;
			}

			return nstep >= xDefine.tsSEQ_STEP.OK ? 1 : -1;
		}

		private int			Manager_Move_UnloadPos(string strMode)
		{
			int nstep = 0;
			int ndelay_time = 0;
			m_xtime_tact._Set_Start();

			try
			{
				m_log._Write("Manager_INS_StageB.Manager_Move_UnloadPos() Start");

				if (Check_Condition(strMode) < 0) return -1;

				string strstatusz, strstatusx;
				m_xtime._Set_Start(m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageB_Action_TimeOut) * 1000);


				while (true)
				{
					switch (Check_Interlock(strMode, nstep, false))
					{
						case 0: continue;
						case -1: return -1;
					}

					switch (nstep)
					{
						case 0:
							m_io._Set(gi.me.doIO_INS_StageB_Align_BWD, gd.me.doIO_INS_StageB_Align_BWD.Off);
							m_io._Set(gi.me.doIO_INS_StageB_Align_FWD, gd.me.doIO_INS_StageB_Align_FWD.On);

							nstep += 10;

							break;
						case 10:
							if (m_io._Equal(gi.me.diIO_INS_StageB_Align_FWD_1, gd.me.diIO_INS_StageB_Align_FWD_1.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageB_Align_BWD_1, gd.me.diIO_INS_StageB_Align_BWD_1.Off) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageB_Align_FWD_2, gd.me.diIO_INS_StageB_Align_FWD_2.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageB_Align_BWD_2, gd.me.diIO_INS_StageB_Align_BWD_2.Off) > 0)
							{
								ndelay_time = m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageB_Align_OK_Delay_Time);
								if (ndelay_time > 0) Thread.Sleep(ndelay_time);

								m_io._Set(gi.me.dMNG_INS_StageB_Current_Position, gd.me.dMNG_INS_StageB_Current_Position.Moving);

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageB_Wait_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageB_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);

								nstep += 10;
							}

							break;
						case 20:
							strstatusz = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));
							if (strstatusz == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageB_Wait_Target_X));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageB_Speed_Fast_X));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Status_X.Run);


								nstep += 10;
							}
							else if (strstatusz == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageB.Manager_Move_UnloadPos() Fail. Step[{0}]", nstep);

								return -1;
							}

							break;
						case 30:
							strstatusx = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X));
							if (strstatusx == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								m_io._Set(gi.me.dMNG_INS_StageB_Current_Position, gd.me.dMNG_INS_StageB_Current_Position.Waiting);

								m_io._Set(gi.me.doIO_INS_StageB_Align_FWD, gd.me.doIO_INS_StageB_Align_FWD.Off);
								m_io._Set(gi.me.doIO_INS_StageB_Align_BWD, gd.me.doIO_INS_StageB_Align_BWD.On);

								nstep += 10;
							}
							else if (strstatusx == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageB.Manager_Move_UnloadPos() Fail. Step[{0}]", nstep);

								return -1;
							}
							break;
						case 40:
							if (m_io._Equal(gi.me.diIO_INS_StageB_Align_FWD_1, gd.me.diIO_INS_StageB_Align_FWD_1.Off) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageB_Align_BWD_1, gd.me.diIO_INS_StageB_Align_BWD_1.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageB_Align_FWD_2, gd.me.diIO_INS_StageB_Align_FWD_2.Off) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageB_Align_BWD_2, gd.me.diIO_INS_StageB_Align_BWD_2.On) > 0)
							{
								m_io._Set(gi.me.dMNG_INS_StageB_Current_Position, gd.me.dMNG_INS_StageB_Current_Position.Wait);

								nstep += xDefine.tsSEQ_STEP.OK;
							}
							


							break;

					}

					if (nstep >= xDefine.tsSEQ_STEP.END) break;

					Thread.Sleep(m_nsleep_main);
				}

			}
			catch (Exception ex)
			{
				Call_Recovery(strMode);

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Manager_INS_StageB.Manager_Move_UnloadPos()");

				xUtility_Ex_Log._Write(m_log, ex, "Manager_INS_StageB.Manager_Move_UnloadPos(Step[{0}]) Fail", nstep);

				return -1;
			}

			return nstep >= xDefine.tsSEQ_STEP.OK ? 1 : -1;
		}

		private int			Check_Condition(string strMode)
		{
			string strerror_msg = "";

			try
			{
				
				switch (strMode)
				{
					case gd.me.dMNG_INS_StageB_Mode.ManualInit:									break;
					case gd.me.dMNG_INS_StageB_Mode.MoveWait:									break;
					case gd.me.dMNG_INS_StageB_Mode.MoveUnloadPos:								break;
					case gd.me.dMNG_INS_StageB_Mode.Move3DScan:
					case gd.me.dMNG_INS_StageB_Mode.Inspection3DScan:

						if (xCommon.Current_Position_Unknown(gi.me.dMNG_INS_StageB_Current_Position) > 0) xCommon.Check_Condition("[INS StageB] 상태 Unknown, 대기 위치 이동 후 재 진행", ref strerror_msg);
						if (xCommon.CAN_Exist(gi.me.sSCH_CAN_Info_INS_StageB) < 0) xCommon.Check_Condition("[INS StageB] 검사 할 자재(DB) 없음", ref strerror_msg);

						if (xCommon.ptSYSTEM_OPERATION_MODE != xCommon.teOPERATION_MODE.DRY_RUN)
						{
							if (m_io._Equal(gi.me.diIO_INS_StageB_Mat_Detect, gd.me.diIO_INS_StageB_Mat_Detect.Off) > 0) 
								xCommon.Check_Condition("[INS StageB] 검사 할 자재[Sensor] 없음", ref strerror_msg);
						}
						break;
						

				}

				if (string.IsNullOrWhiteSpace(strerror_msg) == true) return 1;

				m_alarm._Set_Post((int)xDefine.teALARM_NO.MNG_INS_STAGE_CONDITION_FAIL, string.Format("{0} : {1}", strMode, strerror_msg));

				m_log._Write("Manager_Loader.Manager_{0}() Condition Fail. Msg[{1}]", strMode, strerror_msg);
			}
			catch (Exception ex)
			{
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Manager_Loader.Check_Condition()");

				xUtility_Ex_Log._Write(m_log, ex, "Manager_Loader.Check_Condition({0}) Fail", strMode);
			}

			return -1;
		}

		private int			Check_Interlock(string strMode, int nStep, bool bCheck_Timeout)
		{
			try
			{
				if (m_io._Equal(gi.me.dMNG_INS_StageB_Status, gd.me.dMNG_INS_StageB_Status.Abort) > 0)
				{
					Call_Recovery(strMode);

					m_log._Write("Manager_INS_StageB.Manager_{0}() Abort. Step[{1}]", strMode, nStep);

					return -1;
				}
				else if (bCheck_Timeout == true &&
						 m_xtime._Get_Time_Out() > 0)
				{
					Call_Recovery(strMode);

					string strdata = "";

					if (strMode == gd.me.dMNG_INS_StageB_Mode.ManualInit)
					{
						switch (nStep)
						{
							case 10:
								strdata = "\n얼라인 전진 상태 및 센서 확인";
								break;
								
						}
					}
					else if (strMode == gd.me.dMNG_INS_StageB_Mode.Move3DScan)
                    {
						switch (nStep)
						{
							case 10:
								strdata = "\n얼라인 전진 상태 및 센서 확인";
								break;
							
						}
					}
					else if (strMode == gd.me.dMNG_INS_StageB_Mode.MoveUnloadPos)
					{
						switch (nStep)
						{
							case 10:
								strdata = "\n얼라인 전진 상태 및 센서 확인";
								break;							
						}
					}
					else if (strMode == gd.me.dMNG_INS_StageB_Mode.Inspection3DScan)
					{
						switch (nStep)
						{
							case 10:
								strdata = "\n얼라인 전진 상태 및 센서 확인";
								break;
						}
					}					

					m_log._Write("Manager_INS_StageB.Manager_{0}() TimeOut. Step[{1}]{2}", strMode, nStep, strdata);
					m_alarm._Set_Post((int)xDefine.teALARM_NO.MNG_INS_STAGE_ACTION_TIMEOUT, string.Format("{0} TimeOut. Step[{1}]{2}", strMode, nStep, strdata));

					return -1;
				}
			}
			catch (Exception ex)
			{
				Call_Recovery(strMode);

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Manager_INS_StageB.Check_Interlock()");

				xUtility_Ex_Log._Write(m_log, ex, "Manager_INS_StageB.Check_Interlock({0}, {1}, {2}) Fail", strMode, nStep, bCheck_Timeout);

				return -1;
			} 

			return 1;
		}

		private int			Call_Recovery(string strMode)
		{

			try
			{
				xCommon.SEQ_Abort(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X));
				xCommon.SEQ_Abort(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));

				m_io._Set(gi.me.dMNG_INS_StageB_Current_Position, gd.me.dMNG_INS_StageB_Current_Position.Unknown);
			}
			catch (Exception ex)
			{
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Manager_INS_StageB.Call_Recovery()");

				xUtility_Ex_Log._Write(m_log, ex, "Manager_INS_StageB.Call_Recovery({0}) Fail", strMode);

				return -1;
			}

			return 1;
		}

		/*private int			Create_Single_Can_Data()
		{
			try
			{
				DateTime dt = DateTime.Now;
				
				string strLotID = m_io._Get(gi.me.sLOT_LotID);
				string strRecipe = m_io._Get(gi.me.sLOT_Recipe);

				string strInnerIdDateTime = dt.ToString("yyyyMMddHHmmss");
				
				if (m_io._Equal(gi.me.sSCH_Lot_Start_Date, dt.ToString("yyyyMMdd")) < 0)
				{
					m_io._Set(gi.me.sSCH_Lot_Start_Date, dt.ToString("yyyyMMdd"));
					m_io._Set(gi.me.aSCH_CAN_ID, "0");
				}
				int nCanID = m_io._Get_Analog_Integer(gi.me.aSCH_CAN_ID) + 1;

				xInspection_Data.tsDATA tsdata = new xInspection_Data.tsDATA();

				tsdata.strtable = string.Format("CELL_{0}", dt.ToString("yyyyMMdd"));
				tsdata.strcan_id = nCanID.ToString();
				tsdata.strunique_id = string.Format("{0}_{1:000}", strInnerIdDateTime, 1); 
				tsdata.strrecipe_id = strRecipe;
				tsdata.strlot_id = strLotID;
				tsdata.strtray_id = "MANUAL"; 
				tsdata.strunit_no = "1";
				
				tsdata.strjudge_opening_radiusa = null;
				tsdata.nreason_opening_radiusa = 0;

				tsdata.strjudge_opening_radiusb = null;
				tsdata.nreason_opening_radiusb = 0;

				tsdata.strjudge_telecentric = null;
				tsdata.nreason_telecentric = 0;

				tsdata.strjudge_3d_line_scan = null;
				tsdata.nreason_3d_line_scan = 0;

				tsdata.nfinal_reason = 0;
				tsdata.strfinal_type = "";

				xInspection_Data.Data_Insert(tsdata.strcan_id, tsdata);

				xDB.Queue_Enqueue_Insert(tsdata.strtable, tsdata.strlot_id, dt.ToString("yyyy-MM-dd HH:mm:ss"), nCanID, 1, strInnerIdDateTime, tsdata.strtray_id, strRecipe, "Manual");

				m_io._Set(gi.me.sSCH_CAN_Info_Stage1_CANID, tsdata.strcan_id);
				m_io._Set(gi.me.sSCH_CAN_Info_Stage1_UniqueID, tsdata.strunique_id);
				
				m_io._Set(gi.me.aSCH_CAN_ID, nCanID.ToString());

				m_log._Write($"New Can Data Created. CAN ID: {nCanID}, Unique ID: {tsdata.strunique_id}");
			}
			catch (Exception ex)
			{
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Create_Single_Can_Data()");
				xUtility_Ex_Log._Write(m_log, ex, "Create_Single_Can_Data() Fail");
				return -1;
			}
			return 1;
		}*/

	}
}
