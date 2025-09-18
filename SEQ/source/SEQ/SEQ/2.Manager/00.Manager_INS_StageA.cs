using System;
using System.Collections.Generic;
using System.Threading;
using EF.Factory;
using EF.Utility;
using IO_INFO;



namespace SEQ
{
	class Manager_INS_StageA : iSequence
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
				m_log._Write("************************************************************ Manager_INS_StageA START ************************************************************");

				m_io = piFactory._Get_Handle_IO();
				m_alarm = piFactory._Get_Handle_Alarm();

				xCommon.Set_Start(piFactory);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "Manager_INS_StageA._Object_Start({0}) Fail", strObject_Name);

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
				xUtility_Ex_Log._Write(m_log, ex, "Manager_INS_StageA._Object_End() Fail");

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
				xUtility_Ex_Log._Write(m_log, ex, "Manager_INS_StageA._Object_Version() Fail");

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
				xUtility_Ex_Log._Write(m_log, ex, "Manager_INS_StageA._Object_Async_Thread({0}) Fail", nThread_Number);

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
					case gd.me.dMNG_INS_StageA_Mode.MoveWait:								nresult = Manager_MoveWait(strMode);							break;
					case gd.me.dMNG_INS_StageA_Mode.ManualInit:								nresult = Manager_ManualInit(strMode);							break;
					case gd.me.dMNG_INS_StageA_Mode.MoveLongDisplacementA:					nresult = Manager_MoveLongDisplacementA(strMode);				break;
					case gd.me.dMNG_INS_StageA_Mode.MeasurementLongDisplacementA:			nresult = Manager_MeasurementLongDisplacementA(strMode);		break;
					case gd.me.dMNG_INS_StageA_Mode.MeasurementLongDisplacementAHeight:	nresult = Manager_MeasurementLongDisplacementA_Height(strMode);	break;
					case gd.me.dMNG_INS_StageA_Mode.MoveShortDisplacementA:					nresult = Manager_MoveShortDisplacementA(strMode);				break;
					case gd.me.dMNG_INS_StageA_Mode.MeasurementShortDisplacementA:			nresult = Manager_MeasurementShortDisplacementA(strMode);		break;
					case gd.me.dMNG_INS_StageA_Mode.MeasurementShortDisplacementAHeight:		nresult = Manager_MeasurementShortDisplacement_Height(strMode); break;						
					case gd.me.dMNG_INS_StageA_Mode.MoveOpeningRadiusA:						nresult = Manager_Move_OpeningRadiusA(strMode);					break;
					case gd.me.dMNG_INS_StageA_Mode.InspectionOpeningRadiusA:				nresult = Manager_Inspection_OpeningRadiusA(strMode);			break;
					case gd.me.dMNG_INS_StageA_Mode.MoveOpeningRadiusB:						nresult = Manager_Move_OpeningRadiusB(strMode);					break;
					case gd.me.dMNG_INS_StageA_Mode.InspectionOpeningRadiusB:				nresult = Manager_Inspection_OpeningRadiusB(strMode);			break;
					case gd.me.dMNG_INS_StageA_Mode.MoveTelecentric:						nresult = Manager_Move_Telecentric(strMode);					break;
					case gd.me.dMNG_INS_StageA_Mode.InspectionTelecentric:					nresult = Manager_Inspection_Telecentric(strMode);				break;
					case gd.me.dMNG_INS_StageA_Mode.MoveLongDisplacementB:					nresult = Manager_MoveLongDisplacementB(strMode);				break;
					case gd.me.dMNG_INS_StageA_Mode.MeasurementLongDisplacementBHeight:	nresult = Manager_MeasurementLongDisplacementB_Height(strMode); break;
					case gd.me.dMNG_INS_StageA_Mode.MoveUnloadPos:							nresult = Manager_Move_UnloadPos(strMode); break;
				}

				m_io._Set(gi.me.dMNG_INS_StageA_Status, nresult > 0 ? gd.me.dMNG_INS_StageA_Status.Idle : gd.me.dMNG_INS_StageA_Status.Aborted);
			}
			catch (Exception ex)
			{
				Call_Recovery(strMode);

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Manager_Manager_INS_StageA._Object_Main()");

				xUtility_Ex_Log._Write(m_log, ex, "Manager_Manager_INS_StageA._Object_Main({0}) Fail", strMode);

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
				m_log._Write("Manager_INS_StageA.Manager_ManualInit() Start");

				if (Check_Condition(strMode) < 0) return -1;				

				m_xtime._Set_Start(m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageA_Action_TimeOut) * 1000);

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
							m_io._Set(gi.me.doIO_INS_StageA_Align_BWD, gd.me.doIO_INS_StageA_Align_BWD.Off);
							m_io._Set(gi.me.doIO_INS_StageA_Align_FWD, gd.me.doIO_INS_StageA_Align_FWD.On);

							nstep += 10;
							break;

						case 10:
							if (m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_1, gd.me.diIO_INS_StageA_Align_FWD_1.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_1, gd.me.diIO_INS_StageA_Align_BWD_1.Off) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_2, gd.me.diIO_INS_StageA_Align_FWD_2.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_2, gd.me.diIO_INS_StageA_Align_BWD_2.Off) > 0)
                            {
								ndelay_time = m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageA_Align_OK_Delay_Time);
								if (ndelay_time > 0) Thread.Sleep(ndelay_time);

								Create_Can_Data();
								nstep += xDefine.tsSEQ_STEP.OK;
							}
								break;
					}

					if (nstep >= xDefine.tsSEQ_STEP.END) break;

					Thread.Sleep(m_nsleep_main);
				}

				m_log._Write("Manager_INS_StageA.Manager_ManualInit() End");
			}
			catch (Exception ex)
			{
				Call_Recovery(strMode);

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Manager_INS_StageA.Manager_ManualInit()");

				xUtility_Ex_Log._Write(m_log, ex, "Manager_INS_StageA.Manager_ManualInit(Step[{0}]) Fail", nstep);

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
				m_log._Write("Manager_INS_StageA.Manager_MoveWait() Start");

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


				m_xtime._Set_Start(m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageA_Action_TimeOut) * 1000);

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

							m_io._Set(gi.me.doIO_INS_StageA_Align_BWD, gd.me.doIO_INS_StageA_Align_BWD.Off);
							m_io._Set(gi.me.doIO_INS_StageA_Align_FWD, gd.me.doIO_INS_StageA_Align_FWD.On);


							nstep += 10;
							break;
						case 10:
							if (m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_1, gd.me.diIO_INS_StageA_Align_FWD_1.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_1, gd.me.diIO_INS_StageA_Align_BWD_1.Off) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_2, gd.me.diIO_INS_StageA_Align_FWD_2.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_2, gd.me.diIO_INS_StageA_Align_BWD_2.Off) > 0)
							{
								ndelay_time = m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageA_Align_OK_Delay_Time);
								if (ndelay_time > 0) Thread.Sleep(ndelay_time);

								for (nsvm_no = (int)xDefine.teAxis_NO.INS_Stage_X; nsvm_no <= (int)xDefine.teAxis_NO.INS_Stage_Z; nsvm_no++)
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

										m_log._Write("Manager_INS_StageA.Manager_MoveWait() Fail. Step[{0}]", nstep);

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

										m_log._Write("Manager_INS_StageA.Manager_MoveWait() Fail. Step[{0}]", nstep);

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

										m_log._Write("Manager_INS_StageA.Manager_MoveWait() Fail. Step[{0}]", nstep);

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

										m_log._Write("Manager_INS_StageA.Manager_MoveWait() Fail. Step[{0}]", nstep);

										return -1;
									}
								}
							}

							if (ltsvmcheck.Contains(true) != true)
							{
								m_io._Set(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.Wait);

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Wait_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);

								nstep += 10;
							}

							break;
						case 60:
							strstatus1 = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));
							if (strstatus1 == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Wait_Target_X));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_X));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Status_X.Run);


								nstep += 10;
							}
							else if (strstatus1 == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageA.Manager_MoveWait() Fail. Step[{0}]", nstep);

								return -1;
							}

							break;
						case 70:
							strstatus2 = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X));

							if (strstatus2 == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								m_io._Set(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.Wait);
								nstep += xDefine.tsSEQ_STEP.OK;
							}
							else if (strstatus2 == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageA.Manager_MoveWait() Fail. Step[{0}]", nstep);

								return -1;
							}

							break;
					}

					if (nstep >= xDefine.tsSEQ_STEP.END) break;

					Thread.Sleep(m_nsleep_main);
				}			

				m_log._Write("Manager_INS_StageA.Manager_MoveWait() End");
			}
			catch (Exception ex)
			{
				Call_Recovery(strMode);

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Manager_INS_StageA.Manager_MoveWait()");

				xUtility_Ex_Log._Write(m_log, ex, "Manager_INS_StageA.Manager_MoveWait(Step[{0}]) Fail", nstep);

				return -1;
			}

			return nstep >= xDefine.tsSEQ_STEP.OK ? 1 : -1;
		}

		private int			Manager_MoveLongDisplacementA(string strMode)
		{
			int nstep = 0;
			int ndelay_time = 0;
			m_xtime_tact._Set_Start();

			try
			{
				m_log._Write("Manager_INS_StageA.Manager_MoveLongDisplacementA() Start");

				if (Check_Condition(strMode) < 0) return -1;

				string strstatusz, strstatusx;
				string strinspection_pos = m_io._Get(gi.me.dMNG_INS_StageA_Long_DisplacementA_Position);
				m_xtime._Set_Start(m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageA_Action_TimeOut) * 1000);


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
							m_io._Set(gi.me.doIO_INS_StageA_Align_BWD, gd.me.doIO_INS_StageA_Align_BWD.Off);
							m_io._Set(gi.me.doIO_INS_StageA_Align_FWD, gd.me.doIO_INS_StageA_Align_FWD.On);


							nstep += 10;

							break;
						case 10:
							if (m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_1, gd.me.diIO_INS_StageA_Align_FWD_1.On)  > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_1, gd.me.diIO_INS_StageA_Align_BWD_1.Off) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_2, gd.me.diIO_INS_StageA_Align_FWD_2.On)  > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_2, gd.me.diIO_INS_StageA_Align_BWD_2.Off) > 0)
							{
								ndelay_time = m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageA_Align_OK_Delay_Time);
								if (ndelay_time > 0) Thread.Sleep(ndelay_time);

								m_io._Set(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.Moving);

								string strinspection_posz = string.Format("aCFG_MNG_INS_StageA_{0}_Target_Z", strinspection_pos);
								
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(strinspection_posz));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);


								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageA_L1_Target_X));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Status_X.Run);


								nstep += 10;
							}
							
							break;
						case 20:
							strstatusz = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));
							strstatusx = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X));
							m_log._Write("Manager_INS_StageA.Manager_MoveLongDisplacementA() status z[{0}], status z[{1}]", strstatusz, strstatusx);

							if (strstatusz == gd.me.dSEQ_SVM_Status_X.Idle && strstatusx == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								m_io._Set(gi.me.dMNG_INS_StageA_Current_Position, strinspection_pos);

								nstep += xDefine.tsSEQ_STEP.OK;
							}
							else if (strstatusz == gd.me.dSEQ_SVM_Status_X.Aborted || strstatusx == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageA.Manager_MoveLongDisplacementA() Fail. Step[{0}]", nstep);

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

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Manager_INS_StageA.Manager_MoveLongDisplacementA()");

				xUtility_Ex_Log._Write(m_log, ex, "Manager_INS_StageA.Manager_MoveLongDisplacementA(Step[{0}]) Fail", nstep);

				return -1;
			}

			return nstep >= xDefine.tsSEQ_STEP.OK ? 1 : -1;
		}

		private int			Manager_MeasurementLongDisplacementA(string strMode)
		{
			int nstep = 0;

			m_xtime_tact._Set_Start();

			try
			{
				m_log._Write("Manager_INS_StageA.Manager_MeasurementLongtDisplacementA() Start");

				if (Check_Condition(strMode) < 0) return -1;

				m_xtime._Set_Start(m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageA_Action_TimeOut) * 1000);

				double dl1 = 0.0, dl2 = 0.0, dl3 = 0.0, dl4 = 0.0;
				string strstatus;
				string strjudge= "";

				int ndelay_time = 0;

				string strcan_info = m_io._Get(gi.me.sSCH_CAN_Info_INS_StageA);

				xInspection_Data.tsDATA tsdata = new xInspection_Data.tsDATA();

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
							m_io._Set(gi.me.doIO_INS_StageA_Align_BWD, gd.me.doIO_INS_StageA_Align_BWD.Off);
							m_io._Set(gi.me.doIO_INS_StageA_Align_FWD, gd.me.doIO_INS_StageA_Align_FWD.On);

							nstep += 10;
							break;


						case 10:
							if (m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_1, gd.me.diIO_INS_StageA_Align_FWD_1.On)  > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_1, gd.me.diIO_INS_StageA_Align_BWD_1.Off) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_2, gd.me.diIO_INS_StageA_Align_FWD_2.On)  > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_2, gd.me.diIO_INS_StageA_Align_BWD_2.Off) > 0)
							{
								ndelay_time = m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageA_Align_OK_Delay_Time);
								if (ndelay_time > 0) Thread.Sleep(ndelay_time);


								m_io._Set(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.Moving);

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Wait_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);
							}
							nstep += 10;
							break;

						case 20:
							strstatus = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));

							if (strstatus == gd.me.dSEQ_SVM_Status_X.Idle)
							{								
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageA_L4_Target_X));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_X));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Status_X.Run);
								

								nstep += 10;
							}
							else if (strstatus == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageA.Manager_MeasurementLongtDisplacementA() Fail. Step[{0}]", nstep);

								return -1;
							}

							break;

						case 30:
							strstatus = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X));							

							if (strstatus == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								m_io._Set(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.L4);

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_L4_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);

								nstep += 10;
							}
							else if (strstatus == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageA.Manager_MeasurementLongtDisplacementA() Fail. Step[{0}]", nstep);

								return -1;
							}

							break;
						
						case 40:

							strstatus = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));

							if (strstatus == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								dl4 = m_io._Get_Analog_Double(gi.me.aiIO_Long_DisplacementA_MeasureValue);
								m_io._Set(dl4.ToString(), m_io._Get(gi.me.aCFG_MNG_INS_StageA_L4_Value));

								if (Math.Abs(m_io._Get_Analog_Double(gi.me.aCFG_MNG_Long_DisplacementA_Target_Value) - dl4) <= m_io._Get_Analog_Double(gi.me.aCFG_MNG_Long_DisplacementA_Tolerance))
								{
									strjudge += "1";
								}
								else
								{
									strjudge += "0";
								}
								nstep += 10;

							}
							else if (strstatus == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageA.Manager_MeasurementLongtDisplacementA() Fail. Step[{0}]", nstep);

								return -1;
							}
							break;
						case 50:
							if (dl4 != 0.0)
							{
								m_io._Set(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.L3);
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_L3_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);

								nstep += 10;
							}							
							break;
						case 60:
							strstatus = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));

							if (strstatus == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								dl3 = m_io._Get_Analog_Double(gi.me.aiIO_Long_DisplacementA_MeasureValue);
								m_io._Set(dl3.ToString(), m_io._Get(gi.me.aCFG_MNG_INS_StageA_L3_Value));

								if (Math.Abs(m_io._Get_Analog_Double(gi.me.aCFG_MNG_Long_DisplacementA_Target_Value) - dl3) <= m_io._Get_Analog_Double(gi.me.aCFG_MNG_Long_DisplacementA_Tolerance))
								{
									strjudge += "1";
								}
								else
								{
									strjudge += "0";
								}
								nstep += 10;

							}
							else if (strstatus == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageA.Manager_MeasurementLongtDisplacementA() Fail. Step[{0}]", nstep);

								return -1;
							}
							break;
						case 70:
							if (dl3 != 0.0)
							{
								m_io._Set(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.L2);

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_L2_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);

								nstep += 10;
							}
							break;
						
						case 80:
							strstatus = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));

							if (strstatus == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								dl2 = m_io._Get_Analog_Double(gi.me.aiIO_Long_DisplacementA_MeasureValue);
								m_io._Set(dl2.ToString(), m_io._Get(gi.me.aCFG_MNG_INS_StageA_L2_Value));

								if (Math.Abs(m_io._Get_Analog_Double(gi.me.aCFG_MNG_Long_DisplacementA_Target_Value) - dl2) <= m_io._Get_Analog_Double(gi.me.aCFG_MNG_Long_DisplacementA_Tolerance))
								{
									strjudge += "1";
								}
								else
								{
									strjudge += "0";
								}
								nstep += 10;
							}
							else if (strstatus == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageA.Manager_MeasurementLongtDisplacementA() Fail. Step[{0}]", nstep);

								return -1;
							}
							break;
						case 90:
							if (dl2 != 0.0)
							{
								m_io._Set(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.L1);

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_L1_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);

								nstep += 10;
							}
							break;

						case 100:
							strstatus = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));

							if (strstatus == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								dl1 = m_io._Get_Analog_Double(gi.me.aiIO_Long_DisplacementA_MeasureValue);
								m_io._Set(dl1.ToString(), m_io._Get(gi.me.aCFG_MNG_INS_StageA_L1_Value));

								if (Math.Abs(m_io._Get_Analog_Double(gi.me.aCFG_MNG_Long_DisplacementA_Target_Value) - dl1) <= m_io._Get_Analog_Double(gi.me.aCFG_MNG_Long_DisplacementA_Tolerance))
								{
									strjudge += "1";
								}
								else
								{
									strjudge += "0";
								}
								nstep += 10;
							}
							else if (strstatus == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageA.Manager_MeasurementLongtDisplacementA() Fail. Step[{0}]", nstep);

								return -1;
							}
							break;
						case 110:
							if (dl1 != 0.0)
							{
								m_io._Set(gi.me.dSCH_Complete_Long_DisplacementA, gd.me.dSCH_Complete_Long_DisplacementA.Yes);

								if(strjudge == xDefine.cLONG_DISPLACEMENTA_JUDGE_OK)
                                {
									tsdata = xInspection_Data.Data_Get_ID(strcan_info);
									xDB.Queue_Enqueue_Update(tsdata.strtable, strcan_info, new List<xDB.teDB_FIELD> { xDB.teDB_FIELD.LONG_DISPLACEMENTA_JUDGE, xDB.teDB_FIELD.L1, xDB.teDB_FIELD.L2, xDB.teDB_FIELD.L3, xDB.teDB_FIELD.L4 }, 
										new List<string> { "OK", dl1.ToString("F2"), dl2.ToString("F2"), dl3.ToString("F2"), dl4.ToString("F2") });
								}
								else
                                {
									tsdata = xInspection_Data.Data_Get_ID(strcan_info);
									xDB.Queue_Enqueue_Update(tsdata.strtable, strcan_info, new List<xDB.teDB_FIELD> { xDB.teDB_FIELD.LONG_DISPLACEMENTA_JUDGE, xDB.teDB_FIELD.L1, xDB.teDB_FIELD.L2, xDB.teDB_FIELD.L3, xDB.teDB_FIELD.L4 },
										new List<string> { "NG", dl1.ToString("F2"), dl2.ToString("F2"), dl3.ToString("F2"), dl4.ToString("F2") });
								}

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

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Manager_INS_StageA.Manager_InspectionLongtDisplacementA()");

				xUtility_Ex_Log._Write(m_log, ex, "Manager_INS_StageA.Manager_InspectionLongtDisplacementA(Step[{0}]) Fail", nstep);

				return -1;
			}

			return nstep >= xDefine.tsSEQ_STEP.OK ? 1 : -1;
		}

		private int			Manager_MeasurementLongDisplacementA_Height(string strMode)
		{
			int nstep = 0;
			m_log._Write("Manager_INS_StageA.Manager_MeasurementLongDisplacementA_Height() Start");

			try
			{
				string strStatus_XX, strstatus_z = "";
				double dstart_displacement = 0.0;
				string strcan_info = m_io._Get(gi.me.sSCH_CAN_Info_INS_StageA);

				xInspection_Data.tsDATA tsdata = new xInspection_Data.tsDATA();

				if (Check_Condition(strMode) < 0) return -1;

				m_xtime._Set_Start(m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageA_Action_TimeOut) * 1000);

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
							m_io._Set(gi.me.doIO_INS_StageA_Align_BWD, gd.me.doIO_INS_StageA_Align_BWD.Off);
							m_io._Set(gi.me.doIO_INS_StageA_Align_FWD, gd.me.doIO_INS_StageA_Align_FWD.On);

							nstep += 10;
							break;

						case 10:
							if (m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_1, gd.me.diIO_INS_StageA_Align_FWD_1.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_1, gd.me.diIO_INS_StageA_Align_BWD_1.Off) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_2, gd.me.diIO_INS_StageA_Align_FWD_2.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_2, gd.me.diIO_INS_StageA_Align_BWD_2.Off) > 0)
							{
								int ndelay_time = m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageA_Align_OK_Delay_Time);
								if (ndelay_time > 0) Thread.Sleep(ndelay_time);

								nstep += 10;
							}
							break;

						case 20:

							if (m_io._Equal(m_io._Get(gi.me.aCFG_MNG_INS_StageA_L1_Target_X), m_io._Get(string.Format(gi.me.aiSVM_Position_X, (int)xDefine.teAxis_NO.INS_Stage_X))) > 0 &&
							    m_io._Equal(m_io._Get(gi.me.aCFG_MNG_INS_StageA_L1_Target_Z), m_io._Get(string.Format(gi.me.aiSVM_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z))) > 0)

							{
								m_log._Write("Already at L1 position. Skipping move wait sequence.");
								nstep += 30;
							}
							else
							{
								m_log._Write("Not at L1 position. Starting move wait sequence.");
								nstep += 10;
							}
							break;

						case 30:
							m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Wait_Target_Z));
							m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
							m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
							m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);

							nstep += 10;
							break;

						case 40:
							strstatus_z = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));
							if (strstatus_z == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageA_L1_Target_X));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_X));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Status_X.Run);


								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_L1_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);
								nstep += 10;
							}
							else if (m_io._Equal(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Aborted) > 0)
							{
								Call_Recovery(strMode);
								m_log._Write("Manager_INS_StageA.Manager_MeasurementLongDisplacementA_Height() Fail. Step[{0}]", nstep);
								return -1;
							}
							break;

						case 50:
							strStatus_XX = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X));
							strstatus_z = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));
							if (strStatus_XX == gd.me.dSEQ_SVM_Status_X.Idle && strstatus_z == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								dstart_displacement = m_io._Get_Analog_Double(gi.me.aiIO_Long_DisplacementA_MeasureValue);
								double dcurrent_z = m_io._Get_Analog_Double(string.Format(gi.me.aiSVM_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z));

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), (dcurrent_z + m_io._Get_Analog_Double(gi.me.aCFG_MNG_Long_DisplacementA_Height_Up_Offset)).ToString());
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_INS_StageA_Long_DisplacementA_Speed_Slow_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);


								nstep += 10;
							}
							else if (strStatus_XX == gd.me.dSEQ_SVM_Status_X.Aborted || strstatus_z == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);
								m_log._Write("Manager_INS_StageA.Manager_MeasurementLongDisplacementA_Height() Fail. Step[{0}]", nstep);
								return -1;
							}
							break;
						case 60:
							double dcurrent_displacement = m_io._Get_Analog_Double(gi.me.aiIO_Long_DisplacementA_MeasureValue);

							if (Math.Abs(dcurrent_displacement - dstart_displacement) > 0.01)
							{
								xCommon.SEQ_Run(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.Stop);
								nstep += 10;
							}
							else if (m_io._Equal(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Aborted) > 0)
							{
								Call_Recovery(strMode);
								m_log._Write("Manager_INS_StageA.Manager_MeasurementLongDisplacementA_Height() Fail. Step[{0}]", nstep);
								return -1;
							}
							break;
						case 70:
							if (m_io._Equal(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Idle) > 0)
							{
								double dcurrent_z = m_io._Get_Analog_Double(string.Format(gi.me.aiSVM_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z));

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), (dcurrent_z - m_io._Get_Analog_Double(gi.me.aCFG_MNG_Long_DisplacementA_Height_Down_Offset)).ToString());
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_INS_StageA_Long_DisplacementA_Speed_Slow_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);

								nstep += 10;
							}
							else if (m_io._Equal(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Aborted) > 0)
							{
								Call_Recovery(strMode);
								m_log._Write("Manager_INS_StageA.Manager_MeasurementLongDisplacementA_Height() Fail. Step[{0}]", nstep);
								return -1;
							}
							break;
						case 80:						
							if (m_io._Equal(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Idle) > 0)
							{
								m_io._Set(gi.me.dSCH_Complete_Long_DisplacementA_Height, gd.me.dSCH_Complete_Long_DisplacementA_Height.Yes);

								string strfinal_displacementa = m_io._Get(gi.me.aiIO_Long_DisplacementA_MeasureValue);

								double ddisplacement_height_target	  = m_io._Get_Analog_Double(gi.me.aCFG_MNG_Long_DisplacementA_Height_Target_Value);
								double ddisplacement_height_tolerance = m_io._Get_Analog_Double(gi.me.aCFG_MNG_Long_DisplacementA_Height_Tolerance);

								if (Math.Abs(ddisplacement_height_target - double.Parse(strfinal_displacementa)) <= ddisplacement_height_tolerance)
								{
									tsdata = xInspection_Data.Data_Get_ID(strcan_info);
									xDB.Queue_Enqueue_Update(tsdata.strtable, strcan_info, new List<xDB.teDB_FIELD> { xDB.teDB_FIELD.LONG_DISPLACEMENTA_HEIGHT_JUDGE, xDB.teDB_FIELD.LONG_DISPLACEMENTA_HEIGHT},
										new List<string> { "OK", strfinal_displacementa });
								}
								else
								{
									tsdata = xInspection_Data.Data_Get_ID(strcan_info);
									xDB.Queue_Enqueue_Update(tsdata.strtable, strcan_info, new List<xDB.teDB_FIELD> { xDB.teDB_FIELD.LONG_DISPLACEMENTA_HEIGHT_JUDGE, xDB.teDB_FIELD.LONG_DISPLACEMENTA_HEIGHT },
										new List<string> { "NG", strfinal_displacementa });
								}

								nstep += xDefine.tsSEQ_STEP.OK;
							}
							else if (m_io._Equal(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Aborted) > 0)
							{
								Call_Recovery(strMode);
								m_log._Write("Manager_INS_StageA.Manager_MeasurementLongDisplacementA_Height() Fail. Step[{0}]", nstep);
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
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Manager_INS_StageA.Manager_MeasurementLongDisplacementA_Height()");
				xUtility_Ex_Log._Write(m_log, ex, "Manager_INS_StageA.Manager_MeasurementLongDisplacementA_Height(Step[{0}]) Fail", nstep);
				return -1;
			}

			return nstep >= xDefine.tsSEQ_STEP.OK ? 1 : -1;
		}

		private int			Manager_MoveShortDisplacementA(string strMode)
		{
			int nstep = 0;
			int ndelay_time = 0;
			m_xtime_tact._Set_Start();

			try
			{
				m_log._Write("Manager_INS_StageA.Manager_MoveShortDisplacementA() Start");

				if (Check_Condition(strMode) < 0) return -1;

				string strstatusz, strstatusx;
				string strinspection_pos = m_io._Get(gi.me.dMNG_INS_StageA_Short_DisplacementA_Position);
				m_xtime._Set_Start(m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageA_Action_TimeOut) * 1000);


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
							m_io._Set(gi.me.doIO_INS_StageA_Align_BWD, gd.me.doIO_INS_StageA_Align_BWD.Off);
							m_io._Set(gi.me.doIO_INS_StageA_Align_FWD, gd.me.doIO_INS_StageA_Align_FWD.On);

							nstep += 10;

							break;
						case 10:
							if (m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_1, gd.me.diIO_INS_StageA_Align_FWD_1.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_1, gd.me.diIO_INS_StageA_Align_BWD_1.Off) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_2, gd.me.diIO_INS_StageA_Align_FWD_2.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_2, gd.me.diIO_INS_StageA_Align_BWD_2.Off) > 0)
							{
								ndelay_time = m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageA_Align_OK_Delay_Time);
								if (ndelay_time > 0) Thread.Sleep(ndelay_time);

								m_io._Set(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.Moving);

								string strinspection_posx = string.Format("aCFG_MNG_INS_StageA_{0}_Target_X", strinspection_pos);
								string strinspection_posz = string.Format("aCFG_MNG_INS_StageA_{0}_Target_Z", strinspection_pos);

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(strinspection_posz));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);


								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(strinspection_posx));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Status_X.Run);

								nstep += 10;
							}

							break;
						case 20:
							strstatusz = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));
							strstatusx = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X));

							if (strstatusz == gd.me.dSEQ_SVM_Status_X.Idle && strstatusx == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								m_io._Set(gi.me.dMNG_INS_StageA_Current_Position, strinspection_pos);

								nstep += xDefine.tsSEQ_STEP.OK;
							}
							else if (strstatusz == gd.me.dSEQ_SVM_Status_X.Aborted || strstatusx == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageA.Manager_MoveShortDisplacementA() Step[{0}] Fail.", nstep);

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

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Manager_INS_StageA.Manager_MoveLongDisplacementA()");

				xUtility_Ex_Log._Write(m_log, ex, "Manager_INS_StageA.Manager_MoveLongDisplacementA(Step[{0}]) Fail", nstep);

				return -1;
			}

			return nstep >= xDefine.tsSEQ_STEP.OK ? 1 : -1;
		}

		private int			Manager_MeasurementShortDisplacementA(string strMode)
		{
			int nstep = 0;

			m_xtime_tact._Set_Start();

			try
			{
				m_log._Write("Manager_INS_StageA.Manager_MeasurementShortDisplacementA() Start");

				if (Check_Condition(strMode) < 0) return -1;

				m_xtime._Set_Start(m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageA_Action_TimeOut) * 1000);

				double dt1 = 0.0, dt2 = 0.0, dt3 = 0.0, dt4 = 0.0, dt5 = 0.0;
				string strStatus_XX, strstatus_z;
				string strjudge = "";

				int ndelay_time = 0;

				string strcan_info = m_io._Get(gi.me.sSCH_CAN_Info_INS_StageA);

				xInspection_Data.tsDATA tsdata = new xInspection_Data.tsDATA();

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
							m_io._Set(gi.me.doIO_INS_StageA_Align_BWD, gd.me.doIO_INS_StageA_Align_BWD.Off);
							m_io._Set(gi.me.doIO_INS_StageA_Align_FWD, gd.me.doIO_INS_StageA_Align_FWD.On);

							nstep += 10;
							break;

							// Z : Wait
						case 10:
							if (m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_1, gd.me.diIO_INS_StageA_Align_FWD_1.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_1, gd.me.diIO_INS_StageA_Align_BWD_1.Off) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_2, gd.me.diIO_INS_StageA_Align_FWD_2.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_2, gd.me.diIO_INS_StageA_Align_BWD_2.Off) > 0)
							{
								ndelay_time = m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageA_Align_OK_Delay_Time);
								if (ndelay_time > 0) Thread.Sleep(ndelay_time);


								m_io._Set(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.Moving);

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Wait_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);
							}
							nstep += 10;
							break;
							// X : T1
						case 20:
							strstatus_z = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));

							if (strstatus_z == gd.me.dSEQ_SVM_Status_X.Idle)
							{

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageA_T1_Target_X));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Status_X.Run);


								nstep += 10;
							}
							else if (strstatus_z == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageA.Manager_MeasurementShortDisplacementA() Fail. Step[{0}]", nstep);

								return -1;
							}
							break;
							// Z : T1
						case 30:
							strStatus_XX = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X));
							
							if (strStatus_XX == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								m_io._Set(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.T1);

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageA_T1_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Status_X.Run);
							
								nstep += 10;
							}
							else if (strStatus_XX == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageA.Manager_MeasurementShortDisplacementA() Fail. Step[{0}]", nstep);

								return -1;
							}

							break;
							// T1 검출
						case 40:
							strstatus_z = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));							
							if (strstatus_z == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								dt1 = m_io._Get_Analog_Double(gi.me.aiIO_Short_DisplacementA_MeasureValue);

								if (Math.Abs(m_io._Get_Analog_Double(gi.me.aCFG_MNG_Short_DisplacementA_Target_Value) - dt1) <= m_io._Get_Analog_Double(gi.me.aCFG_MNG_Short_DisplacementA_Tolerance))
								{
									strjudge += "1";
								}
								else
								{
									strjudge += "0";
								}
								nstep += 10;

							}
							else if (strstatus_z == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageA.Manager_MeasurementShortDisplacementA() Fail. Step[{0}]", nstep);

								return -1;
							}
							break;
							// X,Z : T5
						case 50:
							if (dt1 != 0.0)
							{
								m_io._Set(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.T5);
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_T5_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_T5_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);


								nstep += 10;
							}
							break;
							// T5 검출
						case 60:
							strstatus_z = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));
							strStatus_XX = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X));

							if (strStatus_XX == gd.me.dSEQ_SVM_Status_X.Idle && strstatus_z == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								dt5 = m_io._Get_Analog_Double(gi.me.aiIO_Short_DisplacementA_MeasureValue);

								if (Math.Abs(m_io._Get_Analog_Double(gi.me.aCFG_MNG_Short_DisplacementA_Target_Value) - dt5) <= m_io._Get_Analog_Double(gi.me.aCFG_MNG_Short_DisplacementA_Tolerance))
								{
									strjudge += "1";
								}
								else
								{
									strjudge += "0";
								}
								nstep += 10;
							}
							else if (strStatus_XX == gd.me.dSEQ_SVM_Status_X.Aborted && strstatus_z == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageA.Manager_MeasurementShortDisplacementA() Fail. Step[{0}]", nstep);

								return -1;
							}
							break;
							// X,Z : T2
						case 70:
							if (dt5 != 0.0)
							{
								m_io._Set(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.T2);

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_T2_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_T2_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);

								nstep += 10;
							}
							break;
							// T2 검출
						case 80:
							strstatus_z = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));
							strStatus_XX = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X));

							if (strStatus_XX == gd.me.dSEQ_SVM_Status_X.Idle && strstatus_z == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								dt2 = m_io._Get_Analog_Double(gi.me.aiIO_Short_DisplacementA_MeasureValue);

								if (Math.Abs(m_io._Get_Analog_Double(gi.me.aCFG_MNG_Short_DisplacementA_Target_Value) - dt2) <= m_io._Get_Analog_Double(gi.me.aCFG_MNG_Short_DisplacementA_Tolerance))
								{
									strjudge += "1";
								}
								else
								{
									strjudge += "0";
								}
								nstep += 10;
							}
							else if (strStatus_XX == gd.me.dSEQ_SVM_Status_X.Aborted && strstatus_z == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageA.Manager_MeasurementShortDisplacementA() Fail. Step[{0}]", nstep);

								return -1;
							}
							break;
							// X,Z : T4
						case 90:
							if (dt2 != 0.0)
							{
								m_io._Set(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.T4);

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_T4_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_T4_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);

								nstep += 10;
							}
							break;
							// T4 검출
						case 100:
							strstatus_z = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));
							strStatus_XX = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X));

							if (strStatus_XX == gd.me.dSEQ_SVM_Status_X.Idle && strstatus_z == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								dt4 = m_io._Get_Analog_Double(gi.me.aiIO_Short_DisplacementA_MeasureValue);

								if (Math.Abs(m_io._Get_Analog_Double(gi.me.aCFG_MNG_Short_DisplacementA_Target_Value) - dt4) <= m_io._Get_Analog_Double(gi.me.aCFG_MNG_Short_DisplacementA_Tolerance))
								{
									strjudge += "1";
								}
								else
								{
									strjudge += "0";
								}
								nstep += 10;
							}
							else if (strStatus_XX == gd.me.dSEQ_SVM_Status_X.Aborted && strstatus_z == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageA.Manager_MeasurementShortDisplacementA() Fail. Step[{0}]", nstep);

								return -1;
							}
							break;
							// X,Z : T3
						case 110:
							if (dt4 != 0.0)
							{
								m_io._Set(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.T3);

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_T3_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_T3_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);

								nstep += 10;
							}
							break;
							//T3 검출
						case 120:
							strstatus_z = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));
							strStatus_XX = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X));

							if (strStatus_XX == gd.me.dSEQ_SVM_Status_X.Idle && strstatus_z == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								dt3 = m_io._Get_Analog_Double(gi.me.aiIO_Short_DisplacementA_MeasureValue);

								if (Math.Abs(m_io._Get_Analog_Double(gi.me.aCFG_MNG_Short_DisplacementA_Target_Value) - dt4) <= m_io._Get_Analog_Double(gi.me.aCFG_MNG_Short_DisplacementA_Tolerance))
								{
									strjudge += "1";
								}
								else
								{
									strjudge += "0";
								}
								nstep += 10;
							}
							else if (strStatus_XX == gd.me.dSEQ_SVM_Status_X.Aborted && strstatus_z == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageA.Manager_MeasurementShortDisplacementA() Fail. Step[{0}]", nstep);

								return -1;
							}
							break;
						case 130:
							if (dt3 != 0.0)
							{
								m_io._Set(gi.me.dSCH_Complete_Short_DisplacementA, gd.me.dSCH_Complete_Short_DisplacementA.Yes);

								if (strjudge == xDefine.cSHORT_DISPLACEMENTA_JUDGE_OK)
								{
									tsdata = xInspection_Data.Data_Get_ID(strcan_info);
									xDB.Queue_Enqueue_Update(tsdata.strtable, strcan_info, new List<xDB.teDB_FIELD> { xDB.teDB_FIELD.SHORT_DISPLACEMENTA_JUDGE, xDB.teDB_FIELD.T1, xDB.teDB_FIELD.T2, xDB.teDB_FIELD.T3, xDB.teDB_FIELD.T4, xDB.teDB_FIELD.T5 },
										new List<string> { "OK", dt1.ToString("F2"), dt2.ToString("F2"), dt3.ToString("F2"), dt4.ToString("F2"), dt5.ToString("F2") });
								}
								else
								{
									tsdata = xInspection_Data.Data_Get_ID(strcan_info);
									xDB.Queue_Enqueue_Update(tsdata.strtable, strcan_info, new List<xDB.teDB_FIELD> { xDB.teDB_FIELD.SHORT_DISPLACEMENTA_JUDGE, xDB.teDB_FIELD.T1, xDB.teDB_FIELD.T2, xDB.teDB_FIELD.T3, xDB.teDB_FIELD.T4, xDB.teDB_FIELD.T5 },
										new List<string> { "OK", dt1.ToString("F2"), dt2.ToString("F2"), dt3.ToString("F2"), dt4.ToString("F2"), dt5.ToString("F2") });
								}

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

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Manager_INS_StageA.Manager_MeasurementShortDisplacementA()");

				xUtility_Ex_Log._Write(m_log, ex, "Manager_INS_StageA.Manager_MeasurementShortDisplacementA(Step[{0}]) Fail", nstep);

				return -1;
			}

			return nstep >= xDefine.tsSEQ_STEP.OK ? 1 : -1;
		}

		private int			Manager_MeasurementShortDisplacement_Height(string strMode)
		{
			int nstep = 0;
			m_log._Write("Manager_INS_StageA.Manager_MeasurementShortDisplacement_Height() Start");

			try
			{
				string strStatus_XX, strstatus_z = "";
				double dstart_displacementa = 0.0;
				double dstart_displacementb = 0.0;
				string strcan_info = m_io._Get(gi.me.sSCH_CAN_Info_INS_StageA);

				xInspection_Data.tsDATA tsdata = new xInspection_Data.tsDATA();

				if (Check_Condition(strMode) < 0) return -1;

				m_xtime._Set_Start(m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageA_Action_TimeOut) * 1000);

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
							m_io._Set(gi.me.doIO_INS_StageA_Align_BWD, gd.me.doIO_INS_StageA_Align_BWD.Off);
							m_io._Set(gi.me.doIO_INS_StageA_Align_FWD, gd.me.doIO_INS_StageA_Align_FWD.On);

							nstep += 10;
							break;

						case 10:
							if (m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_1, gd.me.diIO_INS_StageA_Align_FWD_1.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_1, gd.me.diIO_INS_StageA_Align_BWD_1.Off) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_2, gd.me.diIO_INS_StageA_Align_FWD_2.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_2, gd.me.diIO_INS_StageA_Align_BWD_2.Off) > 0)
							{
								int ndelay_time = m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageA_Align_OK_Delay_Time);
								if (ndelay_time > 0) Thread.Sleep(ndelay_time);

								nstep += 10;
							}
							break;

						case 20:

							if (m_io._Equal(m_io._Get(gi.me.aCFG_MNG_INS_StageA_T3_Target_X), m_io._Get(string.Format(gi.me.aiSVM_Position_X, (int)xDefine.teAxis_NO.INS_Stage_X))) > 0 &&
								m_io._Equal(m_io._Get(gi.me.aCFG_MNG_INS_StageA_T3_Target_Z), m_io._Get(string.Format(gi.me.aiSVM_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z))) > 0)

							{
								m_log._Write("Already at T3 position. Skipping move wait sequence.");
								nstep = 50;
							}
							else
							{
								m_log._Write("Not at T3 position. Starting move wait sequence.");
								nstep += 10;
							}
							break;

						case 30:
							m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Wait_Target_Z));
							m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
							m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
							m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);
							nstep += 10;
							break;

						case 40:
							strstatus_z = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));
							if (strstatus_z == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageA_T3_Target_X));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_X));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Status_X.Run);


								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_T3_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);
								nstep += 10;
							}
							else if (m_io._Equal(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Aborted) > 0)
							{
								Call_Recovery(strMode);
								m_log._Write("Manager_INS_StageA.Manager_MeasurementShortDisplacement_Height() Fail. Step[{0}]", nstep);
								return -1;
							}
							break;

						case 50:
							strStatus_XX = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X));
							strstatus_z = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));
							if (strStatus_XX == gd.me.dSEQ_SVM_Status_X.Idle && strstatus_z == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								dstart_displacementa = m_io._Get_Analog_Double(gi.me.aiIO_Short_DisplacementA_MeasureValue);
								dstart_displacementb = m_io._Get_Analog_Double(gi.me.aiIO_Short_DisplacementB_MeasureValue);
								
								double dcurrent_z = m_io._Get_Analog_Double(string.Format(gi.me.aiSVM_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z));

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), (dcurrent_z + m_io._Get_Analog_Double(gi.me.aCFG_MNG_Short_Displacement_Height_Up_Offset)).ToString());
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_Short_Displacement_Speed_Slow_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);

								nstep += 10;
							}
							else if (strStatus_XX == gd.me.dSEQ_SVM_Status_X.Aborted || strstatus_z == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);
								m_log._Write("Manager_INS_StageA.Manager_MeasurementShortDisplacement_Height() Fail. Step[{0}]", nstep);
								return -1;
							}
							break;
						case 60:
							double dcurrent_displacementa = m_io._Get_Analog_Double(gi.me.aiIO_Short_DisplacementA_MeasureValue);
							double dcurrent_displacementb = m_io._Get_Analog_Double(gi.me.aiIO_Short_DisplacementB_MeasureValue);

							if (Math.Abs(dcurrent_displacementa - dstart_displacementa) > 0.01 || 
								Math.Abs(dcurrent_displacementb - dstart_displacementb) > 0.01)
							{
								xCommon.SEQ_Run(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.Stop);
								nstep += 10;
							}
							else if (m_io._Equal(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Aborted) > 0)
							{
								Call_Recovery(strMode);
								m_log._Write("Manager_INS_StageA.Manager_MeasurementShortDisplacement_Height() Fail. Step[{0}] Failed", nstep);
								return -1;
							}
							break;
						case 70:
							if (m_io._Equal(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Idle) > 0)
							{
								double dcurrent_z = m_io._Get_Analog_Double(string.Format(gi.me.aiSVM_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z));

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), (dcurrent_z - m_io._Get_Analog_Double(gi.me.aCFG_MNG_Short_Displacement_Height_Down_Offset)).ToString());
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_INS_StageA_Long_DisplacementA_Speed_Slow_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);

								nstep += 10;
							}
							else if (m_io._Equal(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Aborted) > 0)
							{
								Call_Recovery(strMode);
								m_log._Write("Manager_INS_StageA.Manager_MeasurementShortDisplacement_Height() Fail. Step[{0}]", nstep);
								return -1;
							}
							break;
						case 80:
							if (m_io._Equal(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Idle) > 0)
							{
								m_io._Set(gi.me.dSCH_Complete_Short_DisplacementA_Height, gd.me.dSCH_Complete_Short_DisplacementA_Height.Yes);

								string strfinal_displacementa = m_io._Get(gi.me.aiIO_Short_DisplacementA_MeasureValue);
								string strfinal_displacementb = m_io._Get(gi.me.aiIO_Short_DisplacementB_MeasureValue);

								double dshort_displacement_height_target	 = m_io._Get_Analog_Double(gi.me.aCFG_MNG_Short_DisplacementA_Height_Target_Value);
								double dshort_displacement_height_tolerance = m_io._Get_Analog_Double(gi.me.aCFG_MNG_Short_DisplacementA_Height_Tolerance);

								
								if (Math.Abs(dshort_displacement_height_target - double.Parse(strfinal_displacementa)) <= dshort_displacement_height_tolerance &&
									Math.Abs(dshort_displacement_height_target - double.Parse(strfinal_displacementb)) <= dshort_displacement_height_tolerance)
								{
									tsdata = xInspection_Data.Data_Get_ID(strcan_info);
									xDB.Queue_Enqueue_Update(tsdata.strtable, strcan_info, new List<xDB.teDB_FIELD> { xDB.teDB_FIELD.SHORT_DISPLACEMENTA_HEIGHT_JUDGE, xDB.teDB_FIELD.SHORT_DISPLACEMENTA_HEIGHT, xDB.teDB_FIELD.SHORT_DISPLACEMENTB_HEIGHT },
										new List<string> { "OK", strfinal_displacementa, strfinal_displacementb });
								}
								else
								{
									tsdata = xInspection_Data.Data_Get_ID(strcan_info);
									xDB.Queue_Enqueue_Update(tsdata.strtable, strcan_info, new List<xDB.teDB_FIELD> { xDB.teDB_FIELD.SHORT_DISPLACEMENTA_HEIGHT_JUDGE, xDB.teDB_FIELD.SHORT_DISPLACEMENTA_HEIGHT, xDB.teDB_FIELD.SHORT_DISPLACEMENTB_HEIGHT },
										new List<string> { "NG", strfinal_displacementa, strfinal_displacementb });
								}

								nstep += xDefine.tsSEQ_STEP.OK;
							}
							else if (m_io._Equal(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Aborted) > 0)
							{
								Call_Recovery(strMode);
								m_log._Write("Manager_INS_StageA.Manager_MeasurementShortDisplacement_Height() Fail. Step[{0}]", nstep);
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
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Manager_INS_StageA.Manager_MeasurementShortDisplacement_Height()");
				xUtility_Ex_Log._Write(m_log, ex, "Manager_INS_StageA.Manager_MeasurementShortDisplacement_Height(Step[{0}]) Fail", nstep);
				return -1;
			}

			return nstep >= xDefine.tsSEQ_STEP.OK ? 1 : -1;
		}

		private int			Manager_MoveLongDisplacementB(string strMode)
		{
			int nstep = 0;
			
			m_xtime_tact._Set_Start();

			try
			{
				m_log._Write("Manager_INS_StageA.Manager_MoveLongDisplacementB() Start");

				if (Check_Condition(strMode) < 0) return -1;

				int ndelay_time = 0;
				string strstatusz, strstatusx;
				m_xtime._Set_Start(m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageA_Action_TimeOut) * 1000);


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
							m_io._Set(gi.me.doIO_INS_StageA_Align_BWD, gd.me.doIO_INS_StageA_Align_BWD.Off);
							m_io._Set(gi.me.doIO_INS_StageA_Align_FWD, gd.me.doIO_INS_StageA_Align_FWD.On);

							nstep += 10;
							break;

						case 10:
							if (m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_1, gd.me.diIO_INS_StageA_Align_FWD_1.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_1, gd.me.diIO_INS_StageA_Align_BWD_1.Off) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_2, gd.me.diIO_INS_StageA_Align_FWD_2.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_2, gd.me.diIO_INS_StageA_Align_BWD_2.Off) > 0)
							{
								ndelay_time = m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageA_Align_OK_Delay_Time);
								if (ndelay_time > 0) Thread.Sleep(ndelay_time);

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Wait_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);

								nstep += 10;
							}
							break;

						case 20:
							strstatusz = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));
							if (strstatusz == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_Long_DisplacementB_Height_X));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_X));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Status_X.Run);


								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_Long_DisplacementB_Height_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);
								nstep += 10;
							}
							else if (m_io._Equal(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Aborted) > 0)
							{
								Call_Recovery(strMode);
								m_log._Write("Manager_INS_StageA.Manager_MeasurementLongDisplacementB_Height() Fail. Step[{0}]", nstep);
								return -1;
							}
							break;
						case 30:
							strstatusz = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));
							strstatusx = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X));

							if (strstatusz == gd.me.dSEQ_SVM_Status_X.Idle && strstatusx == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								m_io._Set(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.TargetLongDisplacementB);

								nstep += xDefine.tsSEQ_STEP.OK;
							}
							else if (strstatusz == gd.me.dSEQ_SVM_Status_X.Aborted || strstatusx == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageA.Manager_MoveLongDisplacementB() Fail. Step[{0}]", nstep);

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

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Manager_INS_StageA.Manager_MoveLongDisplacementB()");

				xUtility_Ex_Log._Write(m_log, ex, "Manager_INS_StageA.Manager_MoveLongDisplacementB(Step[{0}]) Fail", nstep);

				return -1;
			}

			return nstep >= xDefine.tsSEQ_STEP.OK ? 1 : -1;
		}

		private int			Manager_MeasurementLongDisplacementB_Height(string strMode)
		{
			int nstep = 0;
			m_log._Write("Manager_INS_StageA.Manager_MeasurementLongDisplacementB_Height() Start");

			try
			{
				string strstatusx, strstatusz;
				double dstart_displacement = 0.0;
				string strcan_info = m_io._Get(gi.me.sSCH_CAN_Info_INS_StageA);

				xInspection_Data.tsDATA tsdata = new xInspection_Data.tsDATA();

				if (Check_Condition(strMode) < 0) return -1;

				m_xtime._Set_Start(m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageA_Action_TimeOut) * 1000);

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
							m_io._Set(gi.me.doIO_INS_StageA_Align_BWD, gd.me.doIO_INS_StageA_Align_BWD.Off);
							m_io._Set(gi.me.doIO_INS_StageA_Align_FWD, gd.me.doIO_INS_StageA_Align_FWD.On);

							nstep += 10;
							break;

						case 10:
							if (m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_1, gd.me.diIO_INS_StageA_Align_FWD_1.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_1, gd.me.diIO_INS_StageA_Align_BWD_1.Off) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_2, gd.me.diIO_INS_StageA_Align_FWD_2.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_2, gd.me.diIO_INS_StageA_Align_BWD_2.Off) > 0)
							{
								int ndelay_time = m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageA_Align_OK_Delay_Time);
								if (ndelay_time > 0) Thread.Sleep(ndelay_time);

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Wait_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);

								nstep += 10;
							}
							break;

						case 20:
							strstatusz = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));
							if (strstatusz == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_Long_DisplacementB_Height_X));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_X));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Status_X.Run);


								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_Long_DisplacementB_Height_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);
								nstep += 10;
							}
							else if (m_io._Equal(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Aborted) > 0)
							{
								Call_Recovery(strMode);
								m_log._Write("Manager_INS_StageA.Manager_MeasurementLongDisplacementB_Height() Fail. Step[{0}]", nstep);
								return -1;
							}
							break;

						case 30:
							strstatusx = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X));
							strstatusz = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));
							if (strstatusx == gd.me.dSEQ_SVM_Status_X.Idle && strstatusz == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								dstart_displacement = m_io._Get_Analog_Double(gi.me.aiIO_Long_DisplacementB_MeasureValue);
								double dcurrent_z = m_io._Get_Analog_Double(string.Format(gi.me.aiSVM_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z));

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), (dcurrent_z + m_io._Get_Analog_Double(gi.me.aCFG_MNG_Long_DisplacementB_Height_Up_Offset)).ToString());
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_INS_StageA_Long_DisplacementA_Speed_Slow_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);


								nstep += 10;
							}
							else if (strstatusx == gd.me.dSEQ_SVM_Status_X.Aborted || strstatusz == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);
								m_log._Write("Manager_INS_StageA.Manager_MeasurementLongDisplacementB_Height() Fail. Step[{0}]", nstep);
								return -1;
							}
							break;
						case 40:
							double dcurrent_displacement = m_io._Get_Analog_Double(gi.me.aiIO_Long_DisplacementB_MeasureValue);

							if (Math.Abs(dcurrent_displacement - dstart_displacement) > 0.01)
							{
								xCommon.SEQ_Run(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.Stop);
								nstep += 10;
							}
							else if (m_io._Equal(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Aborted) > 0)
							{
								Call_Recovery(strMode);
								m_log._Write("Manager_INS_StageA.Manager_MeasurementLongDisplacementB_Height() Fail. Step[{0}]", nstep);
								return -1;
							}
							break;
						case 50:
							if (m_io._Equal(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Idle) > 0)
							{
								double dcurrent_z = m_io._Get_Analog_Double(string.Format(gi.me.aiSVM_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z));

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), (dcurrent_z - m_io._Get_Analog_Double(gi.me.aCFG_MNG_Long_DisplacementA_Height_Down_Offset)).ToString());
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_INS_StageA_Long_DisplacementA_Speed_Slow_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);

								nstep += 10;
							}
							else if (m_io._Equal(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Aborted) > 0)
							{
								Call_Recovery(strMode);
								m_log._Write("Manager_INS_StageA.Manager_MeasurementLongDisplacementB_Height() Fail. Step[{0}]", nstep);
								return -1;
							}
							break;
						case 60:
							if (m_io._Equal(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Idle) > 0)
							{
								m_io._Set(gi.me.dSCH_Complete_Long_DisplacementB_Height, gd.me.dSCH_Complete_Long_DisplacementB_Height.Yes);

								string strfinal_displacementb = m_io._Get(gi.me.aiIO_Long_DisplacementB_MeasureValue);

								double ddisplacement_height_target = m_io._Get_Analog_Double(gi.me.aCFG_MNG_Long_DisplacementB_Height_Target_Value);
								double ddisplacement_height_tolerance = m_io._Get_Analog_Double(gi.me.aCFG_MNG_Long_DisplacementB_Height_Tolerance);

								if (Math.Abs(ddisplacement_height_target - double.Parse(strfinal_displacementb)) <= ddisplacement_height_tolerance)
								{
									tsdata = xInspection_Data.Data_Get_ID(strcan_info);
									xDB.Queue_Enqueue_Update(tsdata.strtable, strcan_info, new List<xDB.teDB_FIELD> { xDB.teDB_FIELD.LONG_DISPLACEMENTB_HEIGHT_JUDGE, xDB.teDB_FIELD.LONG_DISPLACEMENTB_HEIGHT },
										new List<string> { "OK", strfinal_displacementb });
								}
								else
								{
									tsdata = xInspection_Data.Data_Get_ID(strcan_info);
									xDB.Queue_Enqueue_Update(tsdata.strtable, strcan_info, new List<xDB.teDB_FIELD> { xDB.teDB_FIELD.LONG_DISPLACEMENTB_HEIGHT_JUDGE, xDB.teDB_FIELD.LONG_DISPLACEMENTB_HEIGHT },
										new List<string> { "NG", strfinal_displacementb });
								}

								nstep += xDefine.tsSEQ_STEP.OK;
							}
							else if (m_io._Equal(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Aborted) > 0)
							{
								Call_Recovery(strMode);
								m_log._Write("Manager_INS_StageA.Manager_MeasurementLongDisplacementB_Height() Fail. Step[{0}]", nstep);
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
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Manager_INS_StageA.Manager_MeasurementLongDisplacementB_Height()");
				xUtility_Ex_Log._Write(m_log, ex, "Manager_INS_StageA.Manager_MeasurementLongDisplacementB_Height(Step[{0}]) Fail", nstep);
				return -1;
			}

			return nstep >= xDefine.tsSEQ_STEP.OK ? 1 : -1;
		}

		private int			Manager_Move_OpeningRadiusA(string strMode)
		{
			int nstep = 0;
			int ndelay_time = 0;
			m_xtime_tact._Set_Start();

			try
			{
				m_log._Write("Manager_INS_StageA.Manager_Move_OpeningRadiusA() Start");

				if (Check_Condition(strMode) < 0) return -1;

				string strstatusz, strstatusx;
				m_xtime._Set_Start(m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageA_Action_TimeOut) * 1000);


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
							m_io._Set(gi.me.doIO_INS_StageA_Align_BWD, gd.me.doIO_INS_StageA_Align_BWD.Off);
							m_io._Set(gi.me.doIO_INS_StageA_Align_FWD, gd.me.doIO_INS_StageA_Align_FWD.On);

							nstep += 10;

							break;
						case 10:
							if (m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_1, gd.me.diIO_INS_StageA_Align_FWD_1.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_1, gd.me.diIO_INS_StageA_Align_BWD_1.Off) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_2, gd.me.diIO_INS_StageA_Align_FWD_2.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_2, gd.me.diIO_INS_StageA_Align_BWD_2.Off) > 0)
							{
								ndelay_time = m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageA_Align_OK_Delay_Time);
								if (ndelay_time > 0) Thread.Sleep(ndelay_time);

								m_io._Set(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.Moving);								

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Wait_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);

								nstep += 10;
							}

							break;
						case 20:
							strstatusz = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));
							if (strstatusz == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Opening_RadiusA_Target_X));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_X));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Status_X.Run);

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Opening_RadiusA_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);


								nstep += 10;
							}
							else if (strstatusz == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageA.Manager_Move_OpeningRadiusA() Fail. Step[{0}]", nstep);

								return -1;
							}

							break;
						case 30:
							strstatusz = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));
							strstatusx = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X));

							if (strstatusz == gd.me.dSEQ_SVM_Status_X.Idle && strstatusx == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								m_io._Set(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.TargetOpeningRadiusA);

								nstep += xDefine.tsSEQ_STEP.OK;
							}
							else if (strstatusz == gd.me.dSEQ_SVM_Status_X.Aborted || strstatusx == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageA.Manager_Move_OpeningRadiusA() Fail. Step[{0}]", nstep);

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

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Manager_INS_StageA.Manager_Move_OpeningRadiusA()");

				xUtility_Ex_Log._Write(m_log, ex, "Manager_INS_StageA.Manager_Move_OpeningRadiusA(Step[{0}]) Fail", nstep);

				return -1;
			}

			return nstep >= xDefine.tsSEQ_STEP.OK ? 1 : -1;
		}
		
		private int			Manager_Inspection_OpeningRadiusA(string strMode)
		{
			
			m_log._Write("Manager_INS_StageA.Manager_Inspection_OpeningRadiusA() Start");
			
			int nstep = 0;
			try
			{
				if (Check_Condition(strMode) < 0) return -1;

				m_xtime._Set_Start(m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageA_Action_TimeOut) * 1000);

				uint unseq_no = 0; 
				string strstatusx, strstatusz;
				int ndelay_time = 0;

				string strcan_info = m_io._Get(gi.me.sSCH_CAN_Info_INS_StageA);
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
							m_io._Set(gi.me.doIO_INS_StageA_Align_BWD, gd.me.doIO_INS_StageA_Align_BWD.Off);
							m_io._Set(gi.me.doIO_INS_StageA_Align_FWD, gd.me.doIO_INS_StageA_Align_FWD.On);
							nstep += 10;
							break;
						case 10:
							if (m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_1, gd.me.diIO_INS_StageA_Align_FWD_1.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_1, gd.me.diIO_INS_StageA_Align_BWD_1.Off) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_2, gd.me.diIO_INS_StageA_Align_FWD_2.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_2, gd.me.diIO_INS_StageA_Align_BWD_2.Off) > 0)
							{
								ndelay_time = m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageA_Align_OK_Delay_Time);
								if (ndelay_time > 0) Thread.Sleep(ndelay_time);

								m_io._Set(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.Moving);

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Wait_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);

								nstep += 10;
							}
							break;

						case 20:
							strstatusz = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));
							if (strstatusz == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Opening_RadiusA_Target_X));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_X));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Status_X.Run);

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Opening_RadiusA_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);


								nstep += 10;
							}
							else if (strstatusz == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageA.Manager_Inspection_OpeningRadiusA() Fail. Step[{0}]", nstep);

								return -1;
							}
							break;

						case 30:
							strstatusz = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));
							strstatusx = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X));

							if (strstatusz == gd.me.dSEQ_SVM_Status_X.Idle && strstatusx == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								m_io._Set(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.TargetOpeningRadiusA);
						
								nstep += 10;
							}
							else if (strstatusz == gd.me.dSEQ_SVM_Status_X.Aborted || strstatusx == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);
								m_log._Write("Manager_INS_StageA.Manager_Inspection_OpeningRadiusA() Fail. Step[{0}]", nstep);
								return -1;
							}
                            break;

                        case 40:
							if (int.Parse(strcan_info) < 1)
                            {
								m_log._Write("Manager_INS_StageA.Manager_Inspection_OpeningRadiusA : Skip Not Can");								
								unseq_no = 0;
								nstep = 50;								

								Thread.Sleep(10);
								continue;
							}
							else
							{
								tsdata = xInspection_Data.Data_Get_ID(strcan_info);

								if (string.IsNullOrWhiteSpace(tsdata.strjudge_opening_radiusa) != true)
								{
									m_log._Write("Manager_INS_StageA.Manager_Inspection_OpeningRadiusA : Already Done");
									nstep += xDefine.tsSEQ_STEP.OK;

									break;									
								}
							}

							unseq_no = 0;

							if (xCommon.m_tsrecipe.bskip_opening_radiusa == false)
							{
								unseq_no = xInspection.Send_Grab(xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSA, strcan_info, 1, tsdata);
							}

							m_log._Write("Manager_INS_StageA.Manager_Inspection_OpeningRadiusA() Step[{0}] , [unseq_no : {1}, can_info : {2}]", nstep, unseq_no, strcan_info);

							nstep += 10;
							break;
							
						case 50:
							if (unseq_no == 0 || xInspection.Check_Grab_Done_Complete(xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSA, unseq_no) > 0)
							{
								m_io._Set(gi.me.dSCH_Complete_OpeningRadiusA, gd.me.dSCH_Complete_OpeningRadiusA.Yes);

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
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Manager_INS_StageA.Manager_Inspection_OpeningRadiusA()");
				xUtility_Ex_Log._Write(m_log, ex, "Manager_INS_StageA.Manager_Inspection_OpeningRadiusA(Step[{0}]) Fail", nstep);
				return -1;
			}

			return nstep >= xDefine.tsSEQ_STEP.OK ? 1 : -1;
		}

		private int			Manager_Move_OpeningRadiusB(string strMode)
		{
			int nstep = 0;
			int ndelay_time = 0;
			m_xtime_tact._Set_Start();

			try
			{
				m_log._Write("Manager_INS_StageA.Manager_Move_OpeningRadiusB() Start");

				if (Check_Condition(strMode) < 0) return -1;

				string strstatusz, strstatusx;
				m_xtime._Set_Start(m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageA_Action_TimeOut) * 1000);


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
							m_io._Set(gi.me.doIO_INS_StageA_Align_BWD, gd.me.doIO_INS_StageA_Align_BWD.Off);
							m_io._Set(gi.me.doIO_INS_StageA_Align_FWD, gd.me.doIO_INS_StageA_Align_FWD.On);

							nstep += 10;
							break;
						case 10:
							if (m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_1, gd.me.diIO_INS_StageA_Align_FWD_1.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_1, gd.me.diIO_INS_StageA_Align_BWD_1.Off) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_2, gd.me.diIO_INS_StageA_Align_FWD_2.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_2, gd.me.diIO_INS_StageA_Align_BWD_2.Off) > 0)
							{
								ndelay_time = m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageA_Align_OK_Delay_Time);
								if (ndelay_time > 0) Thread.Sleep(ndelay_time);

								m_io._Set(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.Moving);

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Wait_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);

								nstep += 10;
							}

							break;
						case 20:
							strstatusz = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));
							if (strstatusz == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Opening_RadiusB_Target_X));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_X));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Status_X.Run);

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Opening_RadiusB_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);


								nstep += 10;
							}
							else if (strstatusz == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageA.Manager_Move_OpeningRadiusB() Fail. Step[{0}]", nstep);

								return -1;
							}

							break;
						case 30:
							strstatusz = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));
							strstatusx = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X));

							if (strstatusz == gd.me.dSEQ_SVM_Status_X.Idle && strstatusx == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								m_io._Set(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.TargetOpeningRadiusB);

								nstep += xDefine.tsSEQ_STEP.OK;
							}
							else if (strstatusz == gd.me.dSEQ_SVM_Status_X.Aborted || strstatusx == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageA.Manager_Move_OpeningRadiusB() Fail. Step[{0}]", nstep);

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

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Manager_INS_StageA.Manager_Move_OpeningRadiusB()");

				xUtility_Ex_Log._Write(m_log, ex, "Manager_INS_StageA.Manager_Move_OpeningRadiusB(Step[{0}]) Fail", nstep);

				return -1;
			}

			return nstep >= xDefine.tsSEQ_STEP.OK ? 1 : -1;
		}

		private int			Manager_Inspection_OpeningRadiusB(string strMode)
		{

			m_log._Write("Manager_INS_StageA.Manager_Inspection_OpeningRadiusB() Start");

			int nstep = 0;
			try
			{
				if (Check_Condition(strMode) < 0) return -1;

				m_xtime._Set_Start(m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageA_Action_TimeOut) * 1000);

				uint unseq_no = 0;
				string strstatusx, strstatusz;
				int ndelay_time = 0;

				string strcan_info = m_io._Get(gi.me.sSCH_CAN_Info_INS_StageA);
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
							m_io._Set(gi.me.doIO_INS_StageA_Align_BWD, gd.me.doIO_INS_StageA_Align_BWD.Off);
							m_io._Set(gi.me.doIO_INS_StageA_Align_FWD, gd.me.doIO_INS_StageA_Align_FWD.On);
							nstep += 10;
							break;
						case 10:
							if (m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_1, gd.me.diIO_INS_StageA_Align_FWD_1.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_1, gd.me.diIO_INS_StageA_Align_BWD_1.Off) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_2, gd.me.diIO_INS_StageA_Align_FWD_2.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_2, gd.me.diIO_INS_StageA_Align_BWD_2.Off) > 0)
							{
								ndelay_time = m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageA_Align_OK_Delay_Time);
								if (ndelay_time > 0) Thread.Sleep(ndelay_time);

								m_io._Set(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.Moving);

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Wait_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);

								nstep += 10;
							}
							break;

						case 20:
							strstatusz = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));
							if (strstatusz == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Opening_RadiusB_Target_X));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_X));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Status_X.Run);

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Opening_RadiusB_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);


								nstep += 10;
							}
							else if (strstatusz == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageA.Manager_Inspection_OpeningRadiusB() Fail. Step[{0}]", nstep);

								return -1;
							}
							break;

						case 30:
							strstatusz = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));
							strstatusx = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X));

							if (strstatusz == gd.me.dSEQ_SVM_Status_X.Idle && strstatusx == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								m_io._Set(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.TargetOpeningRadiusB);

								nstep += 10;
							}
							else if (strstatusz == gd.me.dSEQ_SVM_Status_X.Aborted || strstatusx == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);
								m_log._Write("Manager_INS_StageA.Manager_Inspection_OpeningRadiusB() Fail. Step[{0}]", nstep);
								return -1;
							}
							break;

						case 40:
							if (int.Parse(strcan_info) < 1)
							{
								m_log._Write("Manager_INS_StageA.Manager_Inspection_OpeningRadiusB : Skip Not Can");
								unseq_no = 0;
								nstep = 50;

								Thread.Sleep(10);
								continue;
							}
							else
							{
								tsdata = xInspection_Data.Data_Get_ID(strcan_info);

								if (string.IsNullOrWhiteSpace(tsdata.strjudge_opening_radiusb) != true)
								{
									m_log._Write("Manager_INS_StageA.Manager_Inspection_OpeningRadiusB : Already Done");
									nstep += xDefine.tsSEQ_STEP.OK;

									break;
								}
							}

							unseq_no = 0;

							if (xCommon.m_tsrecipe.bskip_opening_radiusb == false)
							{
								unseq_no = xInspection.Send_Grab(xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSB, strcan_info, 1, tsdata);
							}

							m_log._Write("Manager_INS_StageA.Manager_Inspection_OpeningRadiusB() Step[{0}] , [unseq_no : {1}, can_info : {2}]", nstep, unseq_no, strcan_info);

							nstep += 10;
							break;

						case 50:
							if (unseq_no == 0 || xInspection.Check_Grab_Done_Complete(xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSB, unseq_no) > 0)
							{
								m_io._Set(gi.me.dSCH_Complete_OpeningRadiusB, gd.me.dSCH_Complete_OpeningRadiusB.Yes);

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
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Manager_INS_StageA.Manager_Inspection_OpeningRadiusB()");
				xUtility_Ex_Log._Write(m_log, ex, "Manager_INS_StageA.Manager_Inspection_OpeningRadiusB(Step[{0}]) Fail", nstep);
				return -1;
			}

			return nstep >= xDefine.tsSEQ_STEP.OK ? 1 : -1;
		}

		private int			Manager_Move_Telecentric (string strMode)
		{
			int nstep = 0;
			int ndelay_time = 0;
			m_xtime_tact._Set_Start();

			try
			{
				m_log._Write("Manager_INS_StageA.Manager_Move_Telecentric() Start");

				if (Check_Condition(strMode) < 0) return -1;

				string strstatusz, strstatusx;
				m_xtime._Set_Start(m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageA_Action_TimeOut) * 1000);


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
							m_io._Set(gi.me.doIO_INS_StageA_Align_BWD, gd.me.doIO_INS_StageA_Align_BWD.Off);
							m_io._Set(gi.me.doIO_INS_StageA_Align_FWD, gd.me.doIO_INS_StageA_Align_FWD.On);

							nstep += 10;

							break;
						case 10:
							if (m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_1, gd.me.diIO_INS_StageA_Align_FWD_1.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_1, gd.me.diIO_INS_StageA_Align_BWD_1.Off) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_2, gd.me.diIO_INS_StageA_Align_FWD_2.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_2, gd.me.diIO_INS_StageA_Align_BWD_2.Off) > 0)
							{
								ndelay_time = m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageA_Align_OK_Delay_Time);
								if (ndelay_time > 0) Thread.Sleep(ndelay_time);

								m_io._Set(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.Moving);

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Wait_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);

								nstep += 10;
							}

							break;
						case 20:
							strstatusz = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));
							if (strstatusz == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Telecentric_Target_X));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_X));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Status_X.Run);

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Telecentric_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);


								nstep += 10;
							}
							else if (strstatusz == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageA.Manager_Move_Telecentric() Fail. Step[{0}]", nstep);

								return -1;
							}

							break;
						case 30:
							strstatusz = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));
							strstatusx = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X));

							if (strstatusz == gd.me.dSEQ_SVM_Status_X.Idle && strstatusx == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								m_io._Set(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.TargetTelecentric);

								nstep += xDefine.tsSEQ_STEP.OK;
							}
							else if (strstatusz == gd.me.dSEQ_SVM_Status_X.Aborted || strstatusx == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageA.Manager_Move_Telecentric() Fail. Step[{0}]", nstep);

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

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Manager_INS_StageA.Manager_Move_Telecentric()");

				xUtility_Ex_Log._Write(m_log, ex, "Manager_INS_StageA.Manager_Move_Telecentric(Step[{0}]) Fail", nstep);

				return -1;
			}

			return nstep >= xDefine.tsSEQ_STEP.OK ? 1 : -1;
		}

		private int			Manager_Inspection_Telecentric(string strMode)
		{

			m_log._Write("Manager_INS_StageA.Manager_Inspection_Telecentric() Start");

			int nstep = 0;
			try
			{
				if (Check_Condition(strMode) < 0) return -1;

				m_xtime._Set_Start(m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageA_Action_TimeOut) * 1000);

				uint unseq_no = 0;
				string strstatusx, strstatusz;
				int ndelay_time = 0;

				string strcan_info = m_io._Get(gi.me.sSCH_CAN_Info_INS_StageA);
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
							m_io._Set(gi.me.doIO_INS_StageA_Align_BWD, gd.me.doIO_INS_StageA_Align_BWD.Off);
							m_io._Set(gi.me.doIO_INS_StageA_Align_FWD, gd.me.doIO_INS_StageA_Align_FWD.On);
							nstep += 10;
							break;
						case 10:
							if (m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_1, gd.me.diIO_INS_StageA_Align_FWD_1.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_1, gd.me.diIO_INS_StageA_Align_BWD_1.Off) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_2, gd.me.diIO_INS_StageA_Align_FWD_2.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_2, gd.me.diIO_INS_StageA_Align_BWD_2.Off) > 0)
							{
								ndelay_time = m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageA_Align_OK_Delay_Time);
								if (ndelay_time > 0) Thread.Sleep(ndelay_time);

								m_io._Set(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.Moving);

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Wait_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);

								nstep += 10;
							}
							break;

						case 20:
							strstatusz = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));
							if (strstatusz == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Telecentric_Target_X));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_X));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Status_X.Run);

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Telecentric_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);


								nstep += 10;
							}
							else if (strstatusz == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageA.Manager_Inspection_Telecentric() Fail. Step[{0}]", nstep);

								return -1;
							}
							break;

						case 30:
							strstatusz = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));
							strstatusx = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X));

							if (strstatusz == gd.me.dSEQ_SVM_Status_X.Idle && strstatusx == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								m_io._Set(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.TargetTelecentric);

								nstep += 10;
							}
							else if (strstatusz == gd.me.dSEQ_SVM_Status_X.Aborted || strstatusx == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);
								m_log._Write("Manager_INS_StageA.Manager_Inspection_Telecentric() Fail. Step[{0}]", nstep);
								return -1;
							}
							break;

						case 40:
							if (int.Parse(strcan_info) < 1)
							{
								m_log._Write("Manager_INS_StageA.Manager_Inspection_Telecentric : Skip Not Can");
								unseq_no = 0;
								nstep = 50;

								Thread.Sleep(10);
								continue;
							}
							else
							{
								tsdata = xInspection_Data.Data_Get_ID(strcan_info);

								if (string.IsNullOrWhiteSpace(tsdata.strjudge_telecentric) != true)
								{
									m_log._Write("Manager_INS_StageA.Manager_Inspection_Telecentric : Already Done");
									nstep += xDefine.tsSEQ_STEP.OK;

									break;
								}
							}

							unseq_no = 0;

							if (xCommon.m_tsrecipe.bskip_telecentric == false)
							{
								unseq_no = xInspection.Send_Grab(xInspection_Data.teINSPECTION_MODULE.TELECENTRIC, strcan_info, 1, tsdata);
							}

							m_log._Write("Manager_INS_StageA.Manager_Inspection_Telecentric() Step[{0}] , [unseq_no : {1}, can_info : {2}]", nstep, unseq_no, strcan_info);

							nstep += 10;
							break;

						case 50:
							if (unseq_no == 0 || xInspection.Check_Grab_Done_Complete(xInspection_Data.teINSPECTION_MODULE.TELECENTRIC, unseq_no) > 0)
							{
								m_io._Set(gi.me.dSCH_Complete_Telecentric, gd.me.dSCH_Complete_Telecentric.Yes);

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
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Manager_INS_StageA.Manager_Inspection_Telecentric()");
				xUtility_Ex_Log._Write(m_log, ex, "Manager_INS_StageA.Manager_Inspection_Telecentric(Step[{0}]) Fail", nstep);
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
				m_log._Write("Manager_INS_StageA.Manager_Move_UnloadPos() Start");

				if (Check_Condition(strMode) < 0) return -1;

				string strstatusz, strstatusx;
				m_xtime._Set_Start(m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageA_Action_TimeOut) * 1000);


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
							m_io._Set(gi.me.doIO_INS_StageA_Align_BWD, gd.me.doIO_INS_StageA_Align_BWD.Off);
							m_io._Set(gi.me.doIO_INS_StageA_Align_FWD, gd.me.doIO_INS_StageA_Align_FWD.On);

							nstep += 10;

							break;
						case 10:
							if (m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_1, gd.me.diIO_INS_StageA_Align_FWD_1.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_1, gd.me.diIO_INS_StageA_Align_BWD_1.Off) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_2, gd.me.diIO_INS_StageA_Align_FWD_2.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_2, gd.me.diIO_INS_StageA_Align_BWD_2.Off) > 0)
							{
								ndelay_time = m_io._Get_Analog_Integer(gi.me.aCFG_MNG_INS_StageA_Align_OK_Delay_Time);
								if (ndelay_time > 0) Thread.Sleep(ndelay_time);

								m_io._Set(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.Moving);

								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Wait_Target_Z));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_Z), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.dSEQ_SVM_Status_X.Run);

								nstep += 10;
							}

							break;
						case 20:
							strstatusz = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_Z));
							if (strstatusz == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Wait_Target_X));
								m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, (int)xDefine.teAxis_NO.INS_Stage_X), m_io._Get(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_X));
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Mode_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Mode_X.MoveAbs);
								m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.dSEQ_SVM_Status_X.Run);


								nstep += 10;
							}
							else if (strstatusz == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageA.Manager_Move_UnloadPos() Fail. Step[{0}]", nstep);

								return -1;
							}

							break;
						case 30:
							strstatusx = m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_X, (int)xDefine.teAxis_NO.INS_Stage_X));
							if (strstatusx == gd.me.dSEQ_SVM_Status_X.Idle)
							{
								m_io._Set(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.Waiting);

								m_io._Set(gi.me.doIO_INS_StageA_Align_FWD, gd.me.doIO_INS_StageA_Align_FWD.Off);
								m_io._Set(gi.me.doIO_INS_StageA_Align_BWD, gd.me.doIO_INS_StageA_Align_BWD.On);

								nstep += 10;
							}
							else if (strstatusx == gd.me.dSEQ_SVM_Status_X.Aborted)
							{
								Call_Recovery(strMode);

								m_log._Write("Manager_INS_StageA.Manager_Move_UnloadPos() Fail. Step[{0}]", nstep);

								return -1;
							}
							break;
						case 40:
							if (m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_1, gd.me.diIO_INS_StageA_Align_FWD_1.Off) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_1, gd.me.diIO_INS_StageA_Align_BWD_1.On) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_FWD_2, gd.me.diIO_INS_StageA_Align_FWD_2.Off) > 0 &&
								m_io._Equal(gi.me.diIO_INS_StageA_Align_BWD_2, gd.me.diIO_INS_StageA_Align_BWD_2.On) > 0)
							{
								m_io._Set(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.Wait);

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

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Manager_INS_StageA.Manager_Move_UnloadPos()");

				xUtility_Ex_Log._Write(m_log, ex, "Manager_INS_StageA.Manager_Move_UnloadPos(Step[{0}]) Fail", nstep);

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
					case gd.me.dMNG_INS_StageA_Mode.ManualInit:
						if (xCommon.Current_Position_Unknown(gi.me.dMNG_INS_StageA_Current_Position) > 0) xCommon.Check_Condition("[INS StageA] 상태 Unknown, 대기 위치 이동 후 재 진행", ref strerror_msg);
						if (xCommon.CAN_Exist(gi.me.sSCH_CAN_Info_INS_StageA) > 0) xCommon.Check_Condition("[INS StageA] 검사 할 자재(DB) 존재", ref strerror_msg);
						if (m_io._Equal(gi.me.diIO_INS_StageA_Mat_Detect, gd.me.diIO_INS_StageA_Mat_Detect.On) > 0 && xCommon.CAN_Exist(gi.me.sSCH_CAN_Info_INS_StageA) < 0 ||
							m_io._Equal(gi.me.diIO_INS_StageA_Mat_Detect, gd.me.diIO_INS_StageA_Mat_Detect.Off) > 0 && xCommon.CAN_Exist(gi.me.sSCH_CAN_Info_INS_StageA) > 0)
							xCommon.Check_Condition("[INS StageA] 자재(DB) 센서 불일치", ref strerror_msg);
						break;
					case gd.me.dMNG_INS_StageA_Mode.MoveWait:									break;
					case gd.me.dMNG_INS_StageA_Mode.MoveLongDisplacementA:
					case gd.me.dMNG_INS_StageA_Mode.MoveShortDisplacementA:
					case gd.me.dMNG_INS_StageA_Mode.MoveOpeningRadiusA:
					case gd.me.dMNG_INS_StageA_Mode.MoveOpeningRadiusB:
					case gd.me.dMNG_INS_StageA_Mode.MoveTelecentric:
					case gd.me.dMNG_INS_StageA_Mode.MoveLongDisplacementB:
						if (xCommon.Current_Position_Unknown(gi.me.dMNG_INS_StageA_Current_Position) > 0) xCommon.Check_Condition("[INS StageA] 상태 Unknown, 대기 위치 이동 후 재 진행", ref strerror_msg);	break;
					
					case gd.me.dMNG_INS_StageA_Mode.MeasurementLongDisplacementA:
					case gd.me.dMNG_INS_StageA_Mode.MeasurementLongDisplacementAHeight:
					case gd.me.dMNG_INS_StageA_Mode.MeasurementShortDisplacementA:
					case gd.me.dMNG_INS_StageA_Mode.MeasurementShortDisplacementAHeight:
					case gd.me.dMNG_INS_StageA_Mode.InspectionOpeningRadiusA:
					case gd.me.dMNG_INS_StageA_Mode.InspectionOpeningRadiusB:
					case gd.me.dMNG_INS_StageA_Mode.InspectionTelecentric:
					case gd.me.dMNG_INS_StageA_Mode.MeasurementLongDisplacementBHeight:
						if (xCommon.Current_Position_Unknown(gi.me.dMNG_INS_StageA_Current_Position) > 0) xCommon.Check_Condition("[INS StageA] 상태 Unknown, 대기 위치 이동 후 재 진행", ref strerror_msg);
						if (xCommon.CAN_Exist(gi.me.sSCH_CAN_Info_INS_StageA) < 0) xCommon.Check_Condition("[INS StageA] 검사 할 자재(DB) 없음", ref strerror_msg);
						if (xCommon.ptSYSTEM_OPERATION_MODE != xCommon.teOPERATION_MODE.DRY_RUN)
						{
							if (m_io._Equal(gi.me.diIO_INS_StageA_Mat_Detect, gd.me.diIO_INS_StageA_Mat_Detect.Off) > 0) 
								xCommon.Check_Condition("[INS StageA] 검사 할 자재[Sensor] 없음", ref strerror_msg);
						}
						if (m_io._Equal(gi.me.diIO_INS_StageA_Mat_Detect, gd.me.diIO_INS_StageA_Mat_Detect.On) > 0 && xCommon.CAN_Exist(gi.me.sSCH_CAN_Info_INS_StageA) < 0 ||
							m_io._Equal(gi.me.diIO_INS_StageA_Mat_Detect, gd.me.diIO_INS_StageA_Mat_Detect.Off) > 0 && xCommon.CAN_Exist(gi.me.sSCH_CAN_Info_INS_StageA) > 0)
							xCommon.Check_Condition("[INS StageA] 자재(DB) 센서 불일치", ref strerror_msg);
						break;
						

				}

				if (string.IsNullOrWhiteSpace(strerror_msg) == true) return 1;

				m_alarm._Set_Post((int)xDefine.teALARM_NO.MNG_INS_STAGE_CONDITION_FAIL, string.Format("{0} : {1}", strMode, strerror_msg));

				m_log._Write("Manager_INS_StageA.Manager_{0}() Condition Fail. Msg[{1}]", strMode, strerror_msg);
			}
			catch (Exception ex)
			{
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Manager_Loader.Check_Condition()");

				xUtility_Ex_Log._Write(m_log, ex, "Manager_INS_StageA.Check_Condition({0}) Fail", strMode);
			}

			return -1;
		}

		private int			Check_Interlock(string strMode, int nStep, bool bCheck_Timeout)
		{
			try
			{
				if (m_io._Equal(gi.me.dMNG_INS_StageA_Status, gd.me.dMNG_INS_StageA_Status.Abort) > 0)
				{
					Call_Recovery(strMode);

					m_log._Write("Manager_INS_StageA.Manager_{0}() Abort. Step[{1}]", strMode, nStep);

					return -1;
				}
				else if (bCheck_Timeout == true &&
						 m_xtime._Get_Time_Out() > 0)
				{
					Call_Recovery(strMode);

					string strdata = "";

					if (strMode == gd.me.dMNG_INS_StageA_Mode.ManualInit)
					{
						switch (nStep)
						{
							case 10:
								strdata = "\n얼라인 전진 상태 및 센서 확인";
								break;
								
						}
					}
					else if (strMode == gd.me.dMNG_INS_StageA_Mode.MoveLongDisplacementA)
                    {
						switch (nStep)
						{
							case 10:
								strdata = "\n얼라인 전진 상태 및 센서 확인";
								break;
							
						}
					}
					else if (strMode == gd.me.dMNG_INS_StageA_Mode.MeasurementLongDisplacementA)
					{
						switch (nStep)
						{
							case 10:
								strdata = "\n얼라인 전진 상태 및 센서 확인";
								break;							
						}
					}
					else if (strMode == gd.me.dMNG_INS_StageA_Mode.MeasurementLongDisplacementAHeight)
					{
						switch (nStep)
						{
							case 10:
								strdata = "\n얼라인 전진 상태 및 센서 확인";
								break;
						}
					}
					else if (strMode == gd.me.dMNG_INS_StageA_Mode.MoveShortDisplacementA)
					{
						switch (nStep)
						{
							case 10:
								strdata = "\n얼라인 전진 상태 및 센서 확인";
								break;
						}
					}
					else if (strMode == gd.me.dMNG_INS_StageA_Mode.MeasurementShortDisplacementA)
					{
						switch (nStep)
						{
							case 10:
								strdata = "\n얼라인 전진 상태 및 센서 확인";
								break;
						}
					}
					else if (strMode == gd.me.dMNG_INS_StageA_Mode.MeasurementShortDisplacementAHeight)
					{
						switch (nStep)
						{
							case 10:
								strdata = "\n얼라인 전진 상태 및 센서 확인";
								break;
						}
					}
					else if (strMode == gd.me.dMNG_INS_StageA_Mode.MoveOpeningRadiusA)
					{
						switch (nStep)
						{
							case 10:
								strdata = "\n얼라인 전진 상태 및 센서 확인";
								break;
						}
					}
					else if (strMode == gd.me.dMNG_INS_StageA_Mode.InspectionOpeningRadiusA)
					{
						switch (nStep)
						{
							case 10:
								strdata = "\n얼라인 전진 상태 및 센서 확인";
								break;
						}
					}
					else if (strMode == gd.me.dMNG_INS_StageA_Mode.MoveOpeningRadiusB)
					{
						switch (nStep)
						{
							case 10:
								strdata = "\n얼라인 전진 상태 및 센서 확인";
								break;
						}
					}
					else if (strMode == gd.me.dMNG_INS_StageA_Mode.InspectionOpeningRadiusB)
					{
						switch (nStep)
						{
							case 10:
								strdata = "\n얼라인 전진 상태 및 센서 확인";
								break;
						}
					}
					else if (strMode == gd.me.dMNG_INS_StageA_Mode.MoveTelecentric)
					{
						switch (nStep)
						{
							case 10:
								strdata = "\n얼라인 전진 상태 및 센서 확인";
								break;
						}
					}
					else if (strMode == gd.me.dMNG_INS_StageA_Mode.InspectionTelecentric)
					{
						switch (nStep)
						{
							case 10:
								strdata = "\n얼라인 전진 상태 및 센서 확인";
								break;
						}
					}
					else if (strMode == gd.me.dMNG_INS_StageA_Mode.MoveLongDisplacementB)
					{
						switch (nStep)
						{
							case 10:
								strdata = "\n얼라인 전진 상태 및 센서 확인";
								break;
						}
					}
					else if (strMode == gd.me.dMNG_INS_StageA_Mode.MeasurementLongDisplacementBHeight)
					{
						switch (nStep)
						{
							case 10:
								strdata = "\n얼라인 전진 상태 및 센서 확인";
								break;
						}
					}

					m_log._Write("Manager_INS_StageA.Manager_{0}() TimeOut. Step[{1}]{2}", strMode, nStep, strdata);
					m_alarm._Set_Post((int)xDefine.teALARM_NO.MNG_INS_STAGE_ACTION_TIMEOUT, string.Format("{0} TimeOut. Step[{1}]{2}", strMode, nStep, strdata));

					return -1;
				}
			}
			catch (Exception ex)
			{
				Call_Recovery(strMode);

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Manager_INS_StageA.Check_Interlock()");

				xUtility_Ex_Log._Write(m_log, ex, "Manager_INS_StageA.Check_Interlock({0}, {1}, {2}) Fail", strMode, nStep, bCheck_Timeout);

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

				m_io._Set(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.Unknown);
			}
			catch (Exception ex)
			{
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Manager_INS_StageA.Call_Recovery()");

				xUtility_Ex_Log._Write(m_log, ex, "Manager_INS_StageA.Call_Recovery({0}) Fail", strMode);

				return -1;
			}

			return 1;
		}

		public int			Create_Can_Data()
		{
			try
			{
				DateTime dt = DateTime.Now;

				string strinner_id_date_and_time = dt.ToString("yyyyMMddHHmmss");
				string strtray_id = string.Format("TRAY_{0}", strinner_id_date_and_time);

				m_io._Set(gi.me.sLOT_TrayID, strtray_id);

				string strtablename = string.Format("TB_{0}", dt.ToString("yyyyMMdd"));
				string strlot_id = string.Format("TB_{0}", dt.ToString("yyyyMMdd"));
				string strrecipe = m_io._Get(gi.me.sLOT_Recipe);

				if (m_io._Equal(gi.me.sSCH_Lot_Start_Date, dt.ToString("yyyyMMdd")) < 0)
				{
					m_io._Set(gi.me.sSCH_Lot_Start_Date, dt.ToString("yyyyMMdd"));
					m_io._Set(gi.me.aSCH_CAN_ID, "0");
				}

				int ncan_id = m_io._Get_Analog_Integer(gi.me.aSCH_CAN_ID);

				List<string> ltlotid = new List<string>();

				ltlotid.Add(strlot_id);

				int unit_no = 1;				
				xInspection_Data.tsDATA tsdata = new xInspection_Data.tsDATA();

				tsdata.strtable = strtablename;
				tsdata.strcan_id = ncan_id.ToString();
				tsdata.strunique_id = string.Format("{0}_{1:000}", strinner_id_date_and_time, unit_no);
				tsdata.strrecipe_id = strrecipe;
				tsdata.strlot_id = strlot_id;
				tsdata.strtray_id = strtray_id;
				tsdata.strunit_no = unit_no.ToString();

				tsdata.nreason_opening_radiusa = 0;
				tsdata.nreason_opening_radiusb = 0;
				tsdata.nreason_telecentric = 0;
				tsdata.nreason_3d_line_scan = 0;
				tsdata.nfinal_reason = 0;
				tsdata.strfinal_type = "";


				m_io._Set(gi.me.sSCH_CAN_Info_INS_StageA, strlot_id);

				xDB.Queue_Enqueue_Insert(strtablename, dt.ToString("yyyy-MM-dd HH:mm:ss"), ncan_id + 1, xDefine.cCAN_HANDLING_COUNT_IN, strinner_id_date_and_time, strlot_id, strtray_id, strrecipe, "Auto");

				if (xInspection_Data.Data_Insert(strtablename, ncan_id.ToString(),tsdata.strunique_id,strlot_id,strtray_id, unit_no.ToString()) < 0)
					throw new Exception(string.Format("xInspection_Data.Data_Insert(LotID : {0}, CANID Start No : {1}) Fail", strlot_id, ncan_id.ToString()));

				m_io._Set(gi.me.aSCH_CAN_ID, (ncan_id + xDefine.cCAN_HANDLING_COUNT_IN).ToString());


			}
			catch (Exception ex)
			{
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "xCommon.Create_Manual_Can_Data()");
				xUtility_Ex_Log._Write(m_log, ex, "xCommon.Create_Manual_Can_Data() Fail");
				return -1;
			}
			return 1;
		}

	}
}
