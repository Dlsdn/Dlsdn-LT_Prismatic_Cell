using System;
using System.Collections.Generic;
using System.Threading;
using EF.Factory;
using EF.Utility;
using IO_INFO;



namespace SEQ
{
	class Sequence_SVM : iSequence
	{
		private iIO m_io				= null;
		private iAlarm m_alarm			= null;
		private iCommon_Log m_log		= null;
		private iInternal_Variable m_iv	= null;
		private xUtility_Time m_xtime	= new xUtility_Time();

		private int m_naxis_no = 1, m_nsleep_main = 10, m_nsleep_done = 10;



		public override int _Object_Start(string strObject_Name, iFactory piFactory, iThread piThread, List<string> ltOption)
		{
			m_log			= piFactory._Get_Handle_Common_Log("sequence");

			try
			{
				m_io		= piFactory._Get_Handle_IO();
				m_alarm		= piFactory._Get_Handle_Alarm();
				m_iv		= piFactory._Get_Handle_Internal_Variable();

				string[] astrdata = strObject_Name.Split('_');
				m_naxis_no = int.Parse(astrdata[astrdata.Length - 1]);

				m_log._Write("************************************************************ Sequence_SVM START : {0} ************************************************************", m_naxis_no);

				xCommon.Set_Start(piFactory);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "Sequence_SVM._Object_Start({0}) Fail", strObject_Name);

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
				xUtility_Ex_Log._Write(m_log, ex, "Sequence_SVM._Object_End() Fail");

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
				xUtility_Ex_Log._Write(m_log, ex, "Sequence_SVM._Object_Version() Fail");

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
				xUtility_Ex_Log._Write(m_log, ex, "Sequence_SVM._Object_Async_Thread({0}) Fail", nThread_Number);

				return -1;
			}

			return 1;
		}

		public override int _Object_Main(string strMode = "")
		{
			try
			{
				m_nsleep_main	= m_io._Get_Analog_Integer(string.Format(gi.me.aOEM_Sleep_SEQ_SVM_XX, m_naxis_no));
				m_nsleep_done	= m_io._Get_Analog_Integer(string.Format(gi.me.aOEM_Sleep_SEQ_SVM_Done_XX, m_naxis_no));
				
				int nresult		= -1;
				switch (strMode)
				{
					case gd.me.dSEQ_SVM_Mode_X.ServoOn:			nresult = Sequence_ServoOn(strMode);		break;
					case gd.me.dSEQ_SVM_Mode_X.ServoOff:		nresult = Sequence_ServoOff(strMode);		break;
					case gd.me.dSEQ_SVM_Mode_X.Home:			nresult = Sequence_Home(strMode);			break;
					case gd.me.dSEQ_SVM_Mode_X.MoveAbs:			nresult = Sequence_MoveAbs(strMode);		break;
					case gd.me.dSEQ_SVM_Mode_X.MoveAbsManual:	nresult = Sequence_MoveAbsManual(strMode);	break;
					case gd.me.dSEQ_SVM_Mode_X.MoveRel:			nresult = Sequence_MoveRel(strMode);		break;
					case gd.me.dSEQ_SVM_Mode_X.MoveRelManual:	nresult = Sequence_MoveRelManual(strMode);	break;
					case gd.me.dSEQ_SVM_Mode_X.Stop:			nresult = Sequence_Stop(strMode);			break;
					case gd.me.dSEQ_SVM_Mode_X.EStop:			nresult = Sequence_EStop(strMode);			break;
					case gd.me.dSEQ_SVM_Mode_X.AlarmReset:		nresult = Sequence_AlarmReset(strMode);		break;
					case gd.me.dSEQ_SVM_Mode_X.ClearPos:		nresult = Sequence_ClearPos(strMode);		break;
				}

				m_io._Set(string.Format(gi.me.dSEQ_SVM_Status_X, m_naxis_no), nresult > 0 ? gd.me.dSEQ_SVM_Status_X.Idle : gd.me.dSEQ_SVM_Status_X.Aborted);
			}
			catch (Exception ex)
			{
				Call_Recovery(strMode);

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, string.Format("Sequence_SVM._Object_Main({0})", m_naxis_no));

				xUtility_Ex_Log._Write(m_log, ex, "Sequence_SVM._Object_Main({0}, {1}) Fail", m_naxis_no, strMode);

				return -1;
			}

			return 1;
		}



		private int			Sequence_ServoOn(string strMode)
		{
			int nstep = 0;

			try
			{
				m_log._Write("Sequence_SVM.Sequence_ServoOn({0}) Start", m_naxis_no);

				if		(m_io._Equal(string.Format(gi.me.diSVM_ServoOn_X, m_naxis_no), gd.me.diSVM_ServoOn_X.Yes) > 0)
				{
					m_log._Write("Sequence_SVM.Sequence_ServoOn({0}) End : Already Done", m_naxis_no);

					return 1;
				}
				else if (Check_Condition(strMode) < 0)	return -1;



				m_xtime._Set_Start(m_io._Get_Analog_Integer(string.Format(gi.me.aCFG_SEQ_SVM_Move_TimeOut_X, m_naxis_no)) * 1000);

				while (true)
				{
					switch (Check_Interlock(strMode, nstep, true))
					{
						case 0:		continue;
						case -1:	return -1;
					}

					switch (nstep)
					{
						case 0:
							m_io._Set(string.Format(gi.me.doSVM_Control_X, m_naxis_no), gd.me.doSVM_Control_X.ServoOn);

							nstep += 10;

							break;
						case 10:
							if (m_io._Equal(string.Format(gi.me.diSVM_ServoOn_X, m_naxis_no), gd.me.diSVM_ServoOn_X.Yes) > 0)	nstep += xDefine.tsSEQ_STEP.OK;

							break;
					}

					if (nstep >= xDefine.tsSEQ_STEP.END)	break;

					Thread.Sleep(m_nsleep_main);
				}

				m_log._Write("Sequence_SVM.Sequence_ServoOn({0}) End", m_naxis_no);
			}
			catch (Exception ex)
			{
				Call_Recovery(strMode);

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, string.Format("Sequence_SVM.Sequence_ServoOn({0})", m_naxis_no));

				xUtility_Ex_Log._Write(m_log, ex, "Sequence_SVM.Sequence_ServoOn({0}, Step[{1}]) Fail", m_naxis_no, nstep);

				return -1;
			}

			return nstep >= xDefine.tsSEQ_STEP.OK ? 1 : -1;
		}

		private int			Sequence_ServoOff(string strMode)
		{
			int nstep = 0;

			try
			{
				m_log._Write("Sequence_SVM.Sequence_ServoOff({0}) Start", m_naxis_no);

				if		(m_io._Equal(string.Format(gi.me.diSVM_ServoOn_X, m_naxis_no), gd.me.diSVM_ServoOn_X.No) > 0)
				{
					m_log._Write("Sequence_SVM.Sequence_ServoOff({0}) End : Already Done", m_naxis_no);

					return 1;
				}
				else if (Check_Condition(strMode) < 0)	return -1;



				m_xtime._Set_Start(m_io._Get_Analog_Integer(string.Format(gi.me.aCFG_SEQ_SVM_Move_TimeOut_X, m_naxis_no)) * 1000);

				while (true)
				{
					switch (Check_Interlock(strMode, nstep, true))
					{
						case 0:		continue;
						case -1:	return -1;
					}

					switch (nstep)
					{
						case 0:
							m_io._Set(string.Format(gi.me.doSVM_Control_X, m_naxis_no), gd.me.doSVM_Control_X.ServoOff);

							nstep += 10;

							break;
						case 10:
							if (m_io._Equal(string.Format(gi.me.diSVM_ServoOn_X, m_naxis_no), gd.me.diSVM_ServoOn_X.No) > 0)	nstep += xDefine.tsSEQ_STEP.OK;

							break;
					}

					if (nstep >= xDefine.tsSEQ_STEP.END)	break;

					Thread.Sleep(m_nsleep_main);
				}

				m_log._Write("Sequence_SVM.Sequence_ServoOff({0}) End", m_naxis_no);
			}
			catch (Exception ex)
			{
				Call_Recovery(strMode);

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, string.Format("Sequence_SVM.Sequence_ServoOff({0})", m_naxis_no));

				xUtility_Ex_Log._Write(m_log, ex, "Sequence_SVM.Sequence_ServoOff({0}, Step[{1}]) Fail", m_naxis_no, nstep);

				return -1;
			}

			return nstep >= xDefine.tsSEQ_STEP.OK ? 1 : -1;
		}

		private int			Sequence_Home(string strMode)
		{
			int nstep = 0;

			try
			{
				m_log._Write("Sequence_SVM.Sequence_Home({0}) Start", m_naxis_no);

				if (Check_Condition(strMode) < 0)	return -1;


				
				m_xtime._Set_Start(m_io._Get_Analog_Integer(string.Format(gi.me.aCFG_SEQ_SVM_Home_TimeOut_X, m_naxis_no)) * 1000);

				while (true)
				{
					switch (Check_Interlock(strMode, nstep, true))
					{
						case 0:		continue;
						case -1:	return -1;
					}

					switch (nstep)
					{
						case 0:
							m_io._Set(string.Format(gi.me.doSVM_Control_X, m_naxis_no), gd.me.doSVM_Control_X.Home);

							nstep += 10;

							break;
						case 10:
							if (Check_Move_Position_Done(0) > 0	&&
								m_io._Equal(string.Format(gi.me.diSVM_Home_X, m_naxis_no), gd.me.diSVM_Home_X.Yes) > 0)
							{
								nstep += xDefine.tsSEQ_STEP.OK;
							}

							break;
					}

					if (nstep >= xDefine.tsSEQ_STEP.END)
					{
						if (m_nsleep_done > 0)	Thread.Sleep(m_nsleep_done);

						break;
					}

					Thread.Sleep(m_nsleep_main);
				}

				m_log._Write("Sequence_SVM.Sequence_Home({0}) End", m_naxis_no);
			}
			catch (Exception ex)
			{
				Call_Recovery(strMode);

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, string.Format("Sequence_SVM.Sequence_Home({0})", m_naxis_no));

				xUtility_Ex_Log._Write(m_log, ex, "Sequence_SVM.Sequence_Home({0}, Step[{1}]) Fail", m_naxis_no, nstep);

				return -1;
			}

			return nstep >= xDefine.tsSEQ_STEP.OK ? 1 : -1;
		}

		private int			Sequence_MoveAbs(string strMode)
		{
			int nstep = 0;

			try
			{
				//m_log._Write("Sequence_SVM.Sequence_MoveAbs({0}) Start", m_naxis_no);


				string strmove_position = m_io._Get(string.Format(gi.me.aSEQ_SVM_Move_Position_X, m_naxis_no));
				
				int nTestMovePosition = (Check_Move_Position_Done(double.Parse(strmove_position), true));
				m_log._Write("Sequence_SVM.Sequence_MoveAbs({0}) Check_Move_Position_Done = ({0})", nTestMovePosition);

				if ((Check_Move_Position_Done(double.Parse(strmove_position), true) > 0))
				{
					
					m_log._Write("Sequence_SVM.Sequence_MoveAbs({0}) End : Already Done", m_naxis_no);

					return 1;
				}

				if (Check_Condition(strMode) < 0)	return -1;



				m_xtime._Set_Start(m_io._Get_Analog_Integer(string.Format(gi.me.aCFG_SEQ_SVM_Move_TimeOut_X, m_naxis_no)) * 1000);

				while (true)
				{
					switch (Check_Interlock(strMode, nstep, true))
					{
						case 0:		continue;
						case -1:	return -1;
					}
					 
					switch (nstep)
					{
						case 0:
							string strvel		= m_io._Get(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, m_naxis_no));
							string stracc		= m_io._Get(string.Format(gi.me.aSEQ_SVM_Move_Acc_X, m_naxis_no));
							string strdec		= m_io._Get(string.Format(gi.me.aSEQ_SVM_Move_Dec_X, m_naxis_no));
							
							m_io._Set(string.Format(gi.me.aSVM_Set_Move_Position_X, m_naxis_no), strmove_position);
                            m_io._Set(string.Format(gi.me.aSVM_Set_Move_Vel_X,		 m_naxis_no), strvel);
                            m_io._Set(string.Format(gi.me.aSVM_Set_Move_Acc_X,		 m_naxis_no), stracc);
                            m_io._Set(string.Format(gi.me.aSVM_Set_Move_Dec_X,		 m_naxis_no), strdec);
                            m_io._Set(string.Format(gi.me.doSVM_Control_X,			 m_naxis_no), gd.me.doSVM_Control_X.MoveAbs);

							Thread.Sleep(50); // Motor Update Delay 반영

							nstep += 10;
							
							break;
						case 10:
							switch (Check_Move_Position_Done(double.Parse(strmove_position)))
							{
								case 0:
									Call_Recovery(strMode);

									m_alarm._Set_Post(Get_Alarm(xDefine.teALARM_NO.SEQ_SVM_FOLLOW_ERROR_00));

									nstep += xDefine.tsSEQ_STEP.NG;

									break;
								case 1:
									nstep += xDefine.tsSEQ_STEP.OK;

									break;
							}

							break;
					}

					if (nstep >= xDefine.tsSEQ_STEP.END)
					{
						if (m_nsleep_done > 0)	Thread.Sleep(m_nsleep_done);
						
						break;
					}

					Thread.Sleep(m_nsleep_main);
				}

				//m_log._Write("Sequence_SVM.Sequence_MoveAbs({0}) End", m_naxis_no);
			}
			catch (Exception ex)
			{
				Call_Recovery(strMode);

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, string.Format("Sequence_SVM.Sequence_MoveAbs({0})", m_naxis_no));

				xUtility_Ex_Log._Write(m_log, ex, "Sequence_SVM.Sequence_MoveAbs({0}, Step[{1}]) Fail", m_naxis_no, nstep);

				return -1;
			}

			return nstep >= xDefine.tsSEQ_STEP.OK ? 1 : -1;
		}

		private int			Sequence_MoveAbsManual(string strMode)
		{
			int nstep = 0;

			try
			{
				m_log._Write("Sequence_SVM.Sequence_MoveAbsManual({0}) Start", m_naxis_no);

				string strmove_position = m_io._Get(string.Format(gi.me.aSEQ_SVM_Move_Position_X, m_naxis_no));
				if (Check_Move_Position_Done(double.Parse(strmove_position), true) > 0)
				{
					m_log._Write("Sequence_SVM.Sequence_MoveAbsManual({0}) End : Already Done", m_naxis_no);

					return 1;
				}

				if (Check_Condition(strMode) < 0)	return -1;



				m_xtime._Set_Start(m_io._Get_Analog_Integer(string.Format(gi.me.aCFG_SEQ_SVM_Move_TimeOut_X, m_naxis_no)) * 1000);

				while (true)
				{
					switch (Check_Interlock(strMode, nstep, true))
					{
						case 0:		continue;
						case -1:	return -1;
					}

					switch (nstep)
					{
						case 0:
							string strvel = m_io._Get(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, m_naxis_no));
							string stracc = m_io._Get(string.Format(gi.me.aSEQ_SVM_Move_Acc_X, m_naxis_no));
							string strdec = m_io._Get(string.Format(gi.me.aSEQ_SVM_Move_Dec_X, m_naxis_no));

							m_io._Set(string.Format(gi.me.aSVM_Set_Move_Position_X, m_naxis_no), strmove_position);
                            m_io._Set(string.Format(gi.me.aSVM_Set_Move_Vel_X,		 m_naxis_no), strvel);
                            m_io._Set(string.Format(gi.me.aSVM_Set_Move_Acc_X,		 m_naxis_no), stracc);
                            m_io._Set(string.Format(gi.me.aSVM_Set_Move_Dec_X,		 m_naxis_no), strdec);
                            m_io._Set(string.Format(gi.me.doSVM_Control_X,			 m_naxis_no), gd.me.doSVM_Control_X.MoveAbs);
							
							nstep += 10;

							break;
						case 10:
							switch (Check_Move_Position_Done(double.Parse(strmove_position)))
							{
								case 0:
									Call_Recovery(strMode);

									m_alarm._Set_Post(Get_Alarm(xDefine.teALARM_NO.SEQ_SVM_FOLLOW_ERROR_00));

									nstep += xDefine.tsSEQ_STEP.NG;

									break;
								case 1:
									nstep += xDefine.tsSEQ_STEP.OK;

									break;
							}

							break;
					}

					if (nstep >= xDefine.tsSEQ_STEP.END)
					{
						if (m_nsleep_done > 0)	Thread.Sleep(m_nsleep_done);
						
						break;
					}

					Thread.Sleep(m_nsleep_main);
				}

				m_log._Write("Sequence_SVM.Sequence_MoveAbsManual({0}) End", m_naxis_no);
			}
			catch (Exception ex)
			{
				Call_Recovery(strMode);

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, string.Format("Sequence_SVM.Sequence_MoveAbsManual({0})", m_naxis_no));

				xUtility_Ex_Log._Write(m_log, ex, "Sequence_SVM.Sequence_MoveAbsManual({0}, Step[{1}]) Fail", m_naxis_no, nstep);

				return -1;
			}

			return nstep >= xDefine.tsSEQ_STEP.OK ? 1 : -1;
		}

		private int			Sequence_MoveRel(string strMode)
		{
			int nstep = 0;

			try
			{
				m_log._Write("Sequence_SVM.Sequence_MoveRel({0}) Start", m_naxis_no);

				double dpos_current = m_io._Get_Analog_Double(string.Format(gi.me.aiSVM_Position_X, m_naxis_no));
				double dpos_move = m_io._Get_Analog_Double(string.Format(gi.me.aSEQ_SVM_Move_Position_X, m_naxis_no));

				if (Check_Condition(strMode) < 0)	return -1;


				
				m_xtime._Set_Start(m_io._Get_Analog_Integer(string.Format(gi.me.aCFG_SEQ_SVM_Move_TimeOut_X, m_naxis_no)) * 1000);

				while (true)
				{
					switch (Check_Interlock(strMode, nstep, true))
					{
						case 0:		continue;
						case -1:	return -1;
					}

					switch (nstep)
					{
						case 0:
							
							string strvel		= m_io._Get(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, m_naxis_no));
							string stracc		= m_io._Get(string.Format(gi.me.aSEQ_SVM_Move_Acc_X, m_naxis_no));
							string strdec		= m_io._Get(string.Format(gi.me.aSEQ_SVM_Move_Dec_X, m_naxis_no));

							m_io._Set(string.Format(gi.me.aSVM_Set_Move_Position_X, m_naxis_no), dpos_move.ToString());
							m_io._Set(string.Format(gi.me.aSVM_Set_Move_Vel_X,		 m_naxis_no), strvel);
							m_io._Set(string.Format(gi.me.aSVM_Set_Move_Acc_X,		 m_naxis_no), stracc);
							m_io._Set(string.Format(gi.me.aSVM_Set_Move_Dec_X,		 m_naxis_no), strdec);
							m_io._Set(string.Format(gi.me.doSVM_Control_X,			 m_naxis_no), gd.me.doSVM_Control_X.MoveRel);
	
							nstep += 10;

							break;
						case 10:
							switch (Check_Move_Position_Done(dpos_current + dpos_move))
							{
								case 0:
									Call_Recovery(strMode);

									m_alarm._Set_Post(Get_Alarm(xDefine.teALARM_NO.SEQ_SVM_FOLLOW_ERROR_00));

									nstep += xDefine.tsSEQ_STEP.NG;

									break;
								case 1:
									nstep += xDefine.tsSEQ_STEP.OK;

									break;
							}

							break;
					}

					if (nstep >= xDefine.tsSEQ_STEP.END)
					{
						if (m_nsleep_done > 0)	Thread.Sleep(m_nsleep_done);

						break;
					}

					Thread.Sleep(m_nsleep_main);
				}

				m_log._Write("Sequence_SVM.Sequence_MoveRel({0}) End", m_naxis_no);
			}
			catch (Exception ex)
			{
				Call_Recovery(strMode);

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, string.Format("Sequence_SVM.Sequence_MoveRel({0})", m_naxis_no));

				xUtility_Ex_Log._Write(m_log, ex, "Sequence_SVM.Sequence_MoveRel({0}, Step[{1}]) Fail", m_naxis_no, nstep);

				return -1;
			}

			return nstep >= xDefine.tsSEQ_STEP.OK ? 1 : -1;
		}

		private int			Sequence_MoveRelManual(string strMode)
		{
			int nstep = 0;

			try
			{
				m_log._Write("Sequence_SVM.Sequence_MoveRelManual({0}) Start", m_naxis_no);

				double dpos_current = m_io._Get_Analog_Double(string.Format(gi.me.aiSVM_Position_X, m_naxis_no));
				double dpos_move	= m_io._Get_Analog_Double(string.Format(gi.me.aSEQ_SVM_Move_Position_X, m_naxis_no));
				
				if (Check_Condition(strMode) < 0)	return -1;

				m_xtime._Set_Start(m_io._Get_Analog_Integer(string.Format(gi.me.aCFG_SEQ_SVM_Move_TimeOut_X, m_naxis_no)) * 1000);

				while (true)
				{
					switch (Check_Interlock(strMode, nstep, true))
					{
						case 0:		continue;
						case -1:	return -1;
					}

					switch (nstep)
					{
						case 0:
							string strvel = m_io._Get(string.Format(gi.me.aSEQ_SVM_Move_Vel_X, m_naxis_no));
							string stracc = m_io._Get(string.Format(gi.me.aSEQ_SVM_Move_Acc_X, m_naxis_no));
							string strdec = m_io._Get(string.Format(gi.me.aSEQ_SVM_Move_Dec_X, m_naxis_no));

							m_io._Set(string.Format(gi.me.aSVM_Set_Move_Position_X, m_naxis_no), dpos_move.ToString());
							m_io._Set(string.Format(gi.me.aSVM_Set_Move_Vel_X,		 m_naxis_no), strvel);
							m_io._Set(string.Format(gi.me.aSVM_Set_Move_Acc_X,		 m_naxis_no), stracc);
							m_io._Set(string.Format(gi.me.aSVM_Set_Move_Dec_X,		 m_naxis_no), strdec);
							m_io._Set(string.Format(gi.me.doSVM_Control_X,			 m_naxis_no), gd.me.doSVM_Control_X.MoveRel);

							nstep += 10;

							break;
						case 10:
							switch (Check_Move_Position_Done(dpos_current + dpos_move))
							{
								case 0:
									Call_Recovery(strMode);

									m_alarm._Set_Post(Get_Alarm(xDefine.teALARM_NO.SEQ_SVM_FOLLOW_ERROR_00));

									nstep += xDefine.tsSEQ_STEP.NG;

									break;
								case 1:
									nstep += xDefine.tsSEQ_STEP.OK;

									break;
							}

							break;
					}

					if (nstep >= xDefine.tsSEQ_STEP.END)
					{
						if (m_nsleep_done > 0)	Thread.Sleep(m_nsleep_done);

						break;
					}

					Thread.Sleep(m_nsleep_main);
				}

				m_log._Write("Sequence_SVM.Sequence_MoveRelManual({0}) End", m_naxis_no);
			}
			catch (Exception ex)
			{
				Call_Recovery(strMode);

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, string.Format("Sequence_SVM.Sequence_MoveRelManual({0})", m_naxis_no));

				xUtility_Ex_Log._Write(m_log, ex, "Sequence_SVM.Sequence_MoveRelManual({0}, Step[{1}]) Fail", m_naxis_no, nstep);

				return -1;
			}

			return nstep >= xDefine.tsSEQ_STEP.OK ? 1 : -1;
		}

		private int			Sequence_Stop(string strMode)
		{
			int nstep = 0;

			try
			{
				m_log._Write("Sequence_SVM.Sequence_Stop({0}) Start", m_naxis_no);

				m_xtime._Set_Start(m_io._Get_Analog_Integer(string.Format(gi.me.aCFG_SEQ_SVM_Move_TimeOut_X, m_naxis_no)) * 1000);

				while (true)
				{
					switch (Check_Interlock(strMode, nstep, true))
					{
						case 0:		continue;
						case -1:	return -1;
					}

					switch (nstep)
					{
						case 0:
							m_io._Set(string.Format(gi.me.doSVM_Control_X,		m_naxis_no), gd.me.doSVM_Control_X.Stop);
							m_io._Set(string.Format(gi.me.doSVM_Control_Jog_X, m_naxis_no), gd.me.doSVM_Control_Jog_X.Stop);
							
							nstep += 10;
							
							break;
						case 10:
							if (m_io._Equal(string.Format(gi.me.diSVM_Inposition_X, m_naxis_no), gd.me.diSVM_Inposition_X.Yes) > 0)	nstep += xDefine.tsSEQ_STEP.OK;

							break;
					}

					if (nstep >= xDefine.tsSEQ_STEP.END)	break;
					
					Thread.Sleep(m_nsleep_main);
				}

				m_log._Write("Sequence_SVM.Sequence_Stop({0}) End", m_naxis_no);
			}
			catch (Exception ex)
			{
				Call_Recovery(strMode);

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, string.Format("Sequence_SVM.Sequence_Stop({0})", m_naxis_no));

				xUtility_Ex_Log._Write(m_log, ex, "Sequence_SVM.Sequence_Stop({0}, Step[{1}]) Fail", m_naxis_no, nstep);

				return -1;
			}

			return nstep >= xDefine.tsSEQ_STEP.OK ? 1 : -1;
		}

		private int			Sequence_EStop(string strMode)
		{
			int nstep = 0;

			try
			{
				m_log._Write("Sequence_SVM.Sequence_EStop({0}) Start", m_naxis_no);

				if (m_io._Equal(string.Format(gi.me.diSVM_Inposition_X, m_naxis_no), gd.me.diSVM_Inposition_X.Yes) > 0)
				{
					m_log._Write("Sequence_SVM.Sequence_EStop({0}) End : Already Done", m_naxis_no);

					return 1;
				}



				m_io._Set(string.Format(gi.me.doSVM_Control_X, m_naxis_no), gd.me.doSVM_Control_X.EStop);

				nstep += xDefine.tsSEQ_STEP.OK;

				m_log._Write("Sequence_SVM.Sequence_EStop({0}) End", m_naxis_no);
			}
			catch (Exception ex)
			{
				Call_Recovery(strMode);

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, string.Format("Sequence_SVM.Sequence_EStop({0})", m_naxis_no));

				xUtility_Ex_Log._Write(m_log, ex, "Sequence_SVM.Sequence_EStop({0}, Step[{1}]) Fail", m_naxis_no, nstep);

				return -1;
			}

			return nstep >= xDefine.tsSEQ_STEP.OK ? 1 : -1;
		}

		private int			Sequence_AlarmReset(string strMode)
		{
			int nstep = 0;

			try
			{
				m_log._Write("Sequence_SVM.Sequence_AlarmReset({0}) Start", m_naxis_no);

				if (m_io._Equal(string.Format(gi.me.diSVM_Alarm_X, m_naxis_no), gd.me.diSVM_Alarm_X.NotAlarm) > 0)
				{
					m_log._Write("Sequence_SVM.Sequence_AlarmReset({0}) End : Already Done", m_naxis_no);

					return 1;
				}



				m_xtime._Set_Start(m_io._Get_Analog_Integer(string.Format(gi.me.aCFG_SEQ_SVM_Move_TimeOut_X, m_naxis_no)) * 1000);

				while (true)
				{
					switch (Check_Interlock(strMode, nstep, true))
					{
						case 0:		continue;
						case -1:	return -1;
					}

					switch (nstep)
					{
						case 0:
							m_io._Set(string.Format(gi.me.doSVM_Control_X, m_naxis_no), gd.me.doSVM_Control_X.AlarmReset);

							nstep += 10;

							break;
						case 10:
							if (m_io._Equal(string.Format(gi.me.diSVM_Alarm_X, m_naxis_no), gd.me.diSVM_Alarm_X.NotAlarm) > 0)	nstep += xDefine.tsSEQ_STEP.OK;

							break;
					}

					if (nstep >= xDefine.tsSEQ_STEP.END)	break;

					Thread.Sleep(m_nsleep_main);
				}

				m_log._Write("Sequence_SVM.Sequence_AlarmReset({0}) End", m_naxis_no);
			}
			catch (Exception ex)
			{
				Call_Recovery(strMode);

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, string.Format("Sequence_SVM.Sequence_AlarmReset({0})", m_naxis_no));

				xUtility_Ex_Log._Write(m_log, ex, "Sequence_SVM.Sequence_AlarmReset({0}, Step[{1}]) Fail", m_naxis_no, nstep);

				return -1;
			}

			return nstep >= xDefine.tsSEQ_STEP.OK ? 1 : -1;
		}

		private int			Sequence_ClearPos(string strMode)
		{
			int nstep = 0;

			try
			{
				m_log._Write("Sequence_SVM.Sequence_ClearPos({0}) Start", m_naxis_no);

				if (m_io._Equal(string.Format(gi.me.aiSVM_Position_X, m_naxis_no), "0.000") > 0)
				{
					m_log._Write("Sequence_SVM.Sequence_ClearPos({0}) End : Already Done", m_naxis_no);

					return 1;
				}



				m_xtime._Set_Start(m_io._Get_Analog_Integer(string.Format(gi.me.aCFG_SEQ_SVM_Move_TimeOut_X, m_naxis_no)) * 1000);

				while (true)
				{
					switch (Check_Interlock(strMode, nstep, true))
					{
						case 0:		continue;
						case -1:	return -1;
					}

					switch (nstep)
					{
						case 0:
							m_io._Set(string.Format(gi.me.doSVM_Control_X, m_naxis_no), gd.me.doSVM_Control_X.ClearPos);

							nstep += 10;

							break;
						case 10:
							if (m_io._Equal(string.Format(gi.me.aiSVM_Position_X, m_naxis_no), "0.000") > 0)	nstep += xDefine.tsSEQ_STEP.OK;

							break;
					}

					if (nstep >= xDefine.tsSEQ_STEP.END)	break;

					Thread.Sleep(m_nsleep_main);
				}

				m_log._Write("Sequence_SVM.Sequence_ClearPos({0}) End", m_naxis_no);
			}
			catch (Exception ex)
			{
				Call_Recovery(strMode);

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, string.Format("Sequence_SVM.Sequence_ClearPos({0})", m_naxis_no));

				xUtility_Ex_Log._Write(m_log, ex, "Sequence_SVM.Sequence_ClearPos({0}, Step[{1}]) Fail", m_naxis_no, nstep);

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
					case gd.me.dSEQ_SVM_Mode_X.ServoOn:
						xCommon.Check_Condition(string.Format(gi.me.diSVM_Alarm_X,				m_naxis_no), gd.me.diSVM_Alarm_X.Alarm,			"모터 내부 알람 발생",	ref strerror_msg);

						break;
					case gd.me.dSEQ_SVM_Mode_X.ServoOff:
						break;
					case gd.me.dSEQ_SVM_Mode_X.Home:
					case gd.me.dSEQ_SVM_Mode_X.MoveAbs:
					case gd.me.dSEQ_SVM_Mode_X.MoveAbsManual:
					case gd.me.dSEQ_SVM_Mode_X.MoveRel:
					case gd.me.dSEQ_SVM_Mode_X.MoveRelManual:

						xCommon.Check_Condition(string.Format(gi.me.diSVM_Alarm_X, m_naxis_no), gd.me.diSVM_Alarm_X.Alarm, "모터 내부 알람 발생", ref strerror_msg);
						xCommon.Check_Condition(string.Format(gi.me.diSVM_ServoOn_X, m_naxis_no), gd.me.diSVM_ServoOn_X.No, "모터 서버 전원 Off", ref strerror_msg);

						xCommon.Check_Condition(string.Format(gi.me.diSVM_Limit_Positive_X, m_naxis_no), gd.me.diSVM_Limit_Positive_X.Detect, "Limit + 센서 감지", ref strerror_msg);
						xCommon.Check_Condition(string.Format(gi.me.diSVM_Limit_Negative_X, m_naxis_no), gd.me.diSVM_Limit_Negative_X.Detect, "Limit - 센서 감지", ref strerror_msg);

						break;	
					case gd.me.dSEQ_SVM_Mode_X.Stop:
						break;
					case gd.me.dSEQ_SVM_Mode_X.EStop:
						break;
					case gd.me.dSEQ_SVM_Mode_X.AlarmReset:
						break;
					case gd.me.dSEQ_SVM_Mode_X.ClearPos:
						break;
				}

				if (string.IsNullOrWhiteSpace(strerror_msg) == true)	return 1;
				
				m_alarm._Set_Post(Get_Alarm(xDefine.teALARM_NO.SEQ_SVM_CONDITION_FAIL_00), string.Format("{0} : {1}", strMode, strerror_msg));

				m_log._Write("Sequence_SVM.Sequence_{0}({1}) Condition Fail. Msg[{2}]", strMode, m_naxis_no, strerror_msg);
			}
			catch (Exception ex)
			{
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, string.Format("Sequence_SVM.Check_Condition({0})", m_naxis_no));

				xUtility_Ex_Log._Write(m_log, ex, "Sequence_SVM.Check_Condition({0}, {1}) Fail", m_naxis_no, strMode);
			}

			return -1;
		}

		private int			Check_Interlock(string strMode, int nStep, bool bCheck_Timeout)
		{
			try
			{
				if		(m_io._Equal(string.Format(gi.me.dSEQ_SVM_Status_X, m_naxis_no), gd.me.dSEQ_SVM_Status_X.Abort) > 0)
				{
					Call_Recovery(strMode);

					m_log._Write("Sequence_SVM.Sequence_{0}({1}) Abort. Step[{2}]", strMode, m_naxis_no, nStep);

					return -1;
				}
				else if (bCheck_Timeout == true &&
						 m_xtime._Get_Time_Out() > 0)
				{
					Call_Recovery(strMode);

					m_log._Write("Sequence_SVM.Sequence_{0}({1}) TimeOut. Step[{2}]", strMode, m_naxis_no, nStep);

					m_alarm._Set_Post(Get_Alarm(xDefine.teALARM_NO.SEQ_SVM_ACTION_TIMEOUT_00), string.Format("{0} TimeOut. Step[{1}]", strMode, nStep));
					
					return -1;
				}
			}
			catch (Exception ex)
			{
				Call_Recovery(strMode);

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, string.Format("Sequence_SVM.Check_Interlock({0})", m_naxis_no));

				xUtility_Ex_Log._Write(m_log, ex, "Sequence_SVM.Check_Interlock({0}, {1}, {2}, {3}) Fail", m_naxis_no, strMode, nStep, bCheck_Timeout);

				return -1;
			}

			return 1;
		}

		private int			Call_Recovery(string strMode)
		{
			try
			{
				switch (strMode)
				{
					case gd.me.dSEQ_SVM_Mode_X.ServoOn:
						m_io._Set(string.Format(gi.me.doSVM_Control_X, m_naxis_no), gd.me.doSVM_Control_X.ServoOff);

						break;
					case gd.me.dSEQ_SVM_Mode_X.ServoOff:
						break;
					case gd.me.dSEQ_SVM_Mode_X.Home:
						m_io._Set(string.Format(gi.me.doSVM_Control_X, m_naxis_no), gd.me.doSVM_Control_X.Stop);

						break;
					case gd.me.dSEQ_SVM_Mode_X.MoveAbs:
					case gd.me.dSEQ_SVM_Mode_X.MoveAbsManual:
						m_io._Set(string.Format(gi.me.doSVM_Control_X, m_naxis_no), gd.me.doSVM_Control_X.Stop);

						break;
					case gd.me.dSEQ_SVM_Mode_X.MoveRel:
					case gd.me.dSEQ_SVM_Mode_X.MoveRelManual:
						m_io._Set(string.Format(gi.me.doSVM_Control_X, m_naxis_no), gd.me.doSVM_Control_X.Stop);

						break;
					case gd.me.dSEQ_SVM_Mode_X.Stop:
						break;
					case gd.me.dSEQ_SVM_Mode_X.EStop:
						break;
					case gd.me.dSEQ_SVM_Mode_X.AlarmReset:
						break;
					case gd.me.dSEQ_SVM_Mode_X.ClearPos:
						break;
				}
			}
			catch (Exception ex)
			{
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, string.Format("Sequence_SVM.Call_Recovery({0})", m_naxis_no));

				xUtility_Ex_Log._Write(m_log, ex, "Sequence_SVM.Call_Recovery({0}, {1}) Fail", m_naxis_no, strMode);

				return -1;
			}

			return 1;
		}



		private int			Get_Alarm(xDefine.teALARM_NO teAlarm_No)
		{
			try
			{
				return (int)teAlarm_No + ((int)xDefine.teALARM_NO.SEQ_SVM_INTERNAL * m_naxis_no);
			}
			catch (Exception ex)
			{
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, string.Format("Sequence_SVM.Get_Alarm({0})", m_naxis_no));

				xUtility_Ex_Log._Write(m_log, ex, "Sequence_SVM.Get_Alarm({0}, {1}) Fail", m_naxis_no, teAlarm_No);
			}

			return -1;
		}

		private int			Check_Move_Position_Done(double dTarget_Position, bool bCheck_Already = false)
		{
			try
			{
				double ddone_offset				= 0.01; // 0.001 -> 0.01 변경
				double dcurrent_pos				= m_io._Get_Analog_Double(string.Format(gi.me.aiSVM_Position_X, m_naxis_no));
				string strinposition			= m_io._Get(string.Format(gi.me.diSVM_Inposition_X, m_naxis_no));
				if (bCheck_Already == true)
				{
					if ((dTarget_Position - ddone_offset) <= dcurrent_pos &&
						(dTarget_Position + ddone_offset) >= dcurrent_pos &&
						strinposition == gd.me.diSVM_Inposition_X.Yes)	return 1;

					m_log._Write("Sequence_SVM, Check Move Position Done,move offset");
					return -1;
				}

				ddone_offset = m_io._Get_Analog_Double(string.Format(gi.me.aOEM_Move_Done_Offset_SEQ_SVM_XX, m_naxis_no));
				
				
				
					bool bcheck_inposition_signal	= m_io._Equal(string.Format(gi.me.dOEM_Move_Done_Check_Inposition_SEQ_SVM_XX, m_naxis_no), gd.me.dOEM_Move_Done_Check_Inposition_SEQ_SVM_XX.Yes) > 0;
					bool bdone_offset_use			= m_io._Equal(string.Format(gi.me.dOEM_Move_Done_Offset_Use_SEQ_SVM_XX, m_naxis_no), gd.me.dOEM_Move_Done_Offset_Use_SEQ_SVM_XX.Yes) > 0;
				if (ddone_offset <= 0)
				{
					if (bcheck_inposition_signal == true)
					{
						if (bdone_offset_use == true)
						{
							if (dcurrent_pos == dTarget_Position &&
								strinposition == gd.me.diSVM_Inposition_X.Yes) return 1;
						}
						else
						{
							if (strinposition == gd.me.diSVM_Inposition_X.Yes) return 1;
						}
					}
					else
					{
						if (bdone_offset_use == true)
						{
							if (dcurrent_pos == dTarget_Position) return 1;
						}
						else return 0;
					}
				}
				else
				{
					if (bcheck_inposition_signal == true)
					{
						if (bdone_offset_use == true)
						{
							if ((dTarget_Position - ddone_offset) <= dcurrent_pos &&
								(dTarget_Position + ddone_offset) >= dcurrent_pos &&
								strinposition == gd.me.diSVM_Inposition_X.Yes) return 1;
						}
						else
						{
							if (strinposition == gd.me.diSVM_Inposition_X.Yes) return 1;
						}
					}
					else
					{
						if (bdone_offset_use == true)
						{
							if ((dTarget_Position - ddone_offset) <= dcurrent_pos &&
								(dTarget_Position + ddone_offset) >= dcurrent_pos) return 1;
						}
						else return 0;
					}
				}
				
			}
			catch (Exception ex)
			{
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, string.Format("Sequence_SVM.Check_Move_Position_Done({0})", m_naxis_no));

				xUtility_Ex_Log._Write(m_log, ex, "Sequence_SVM.Check_Move_Position_Done({0}, {1}, {2}) Fail", m_naxis_no, dTarget_Position, bCheck_Already);
			}

			return -1;
		}

	}
}
