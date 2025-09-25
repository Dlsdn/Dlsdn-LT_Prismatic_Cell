using System;
using System.Collections.Generic;
using System.Threading;
using EF.Factory;
using EF.Utility;
using IO_INFO;



namespace SEQ
{
	class Simulation : iSequence
	{
		private iIO m_io				= null;
		private iCommon_Log m_log		= null;

		private	const	int	VAC_Delay	= 50;

		Random rnd = new Random();
		
		public override int _Object_Start(string strObject_Name, iFactory piFactory, iThread piThread, List<string> ltOption)
		{
			m_log			= piFactory._Get_Handle_Common_Log("sequence");

			try
			{
				if (piFactory._Get_Handle_Start()._Get_Module_Simulation_Mode() == true)
				{
					m_log._Write("************************************************************ Simulation START ************************************************************");

					m_io	= piFactory._Get_Handle_IO();

					xCommon.Set_Start(piFactory);

					#region SVM
					piThread._Register(01, 1000);   //Simulation_SEQ_SVM_00
					piThread._Register(02, 1000);   //Simulation_SEQ_SVM_01
					#endregion

					
					piThread._Register(10, 1000);   //Simulation_INS_StageA
					piThread._Register(11, 1000);   //Simulation_INS_StageA
					
					

					

				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "Simulation._Object_Start({0}) Fail", strObject_Name);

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
				xUtility_Ex_Log._Write(m_log, ex, "Simulation._Object_End() Fail");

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
				xUtility_Ex_Log._Write(m_log, ex, "Simulation._Object_Version() Fail");

				return -1;
			}

			return 1;
		}

		public override int _Object_Async_Thread(int nThread_Number)
		{
			try
			{
				switch (nThread_Number)
				{
					case 01:
					case 02:
					case 03:	Simulation_SVM(nThread_Number - 1);		break;
					case 04:	

					case 10:	Simulation_INS_StageA();				break;
					case 11:	Simulation_INS_StageB();				break;
					case 12:
					case 13:
					case 14:
					case 15: 
					case 16:
					case 17:
					case 18:
					case 19:
					case 20: Simulation_ETC();							break;

				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "Simulation._Object_Async_Thread({0}) Fail", nThread_Number);

				return -1;
			}

			return 1;
		}

		public override int _Object_Main(string strMode = "")
		{
			try
			{

			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "Simulation._Object_Main({0}) Fail", strMode);
			}

			return -1;
		}

		private void		Simulation_ETC()
		{
			try
			{
				m_io._Set(gi.me.diIO_Main_Air_Check, gd.me.diIO_Main_Air_Check.On);
				m_io._Set(gi.me.diIO_MC_On_1, gd.me.diIO_MC_On_1.On);
				m_io._Set(gi.me.diIO_Servo_Motor_EMG_NotDetect, gd.me.diIO_Servo_Motor_EMG_NotDetect.On);

				
				for (int nindex = 1; nindex <= xDefine.cIO_DOOR_COUNT; nindex++)
				{
					m_io._Set(string.Format(gi.me.diIO_Main_Door_Open_XX, nindex), gd.me.diIO_Main_Door_Open_XX.Off);
					m_io._Set(string.Format(gi.me.diIO_Main_Door_Lock_XX, nindex), gd.me.diIO_Main_Door_Lock_XX.On);
				}

				for (int nindex = 1; nindex <= xDefine.cIO_FAN_COUNT; nindex++)
				{
					m_io._Set(string.Format(gi.me.diIO_EC1_Fan_Alarm_X, nindex), gd.me.diIO_EC1_Fan_Alarm_X.Off);
					m_io._Set(string.Format(gi.me.diIO_EC2_Fan_Alarm_X, nindex), gd.me.diIO_EC2_Fan_Alarm_X.Off);
					m_io._Set(string.Format(gi.me.diIO_EC3_Fan_Alarm_X, nindex), gd.me.diIO_EC3_Fan_Alarm_X.Off);
				}

				m_io._Set(gi.me.diIO_EC1_Temp_Alarm, gd.me.diIO_EC1_Temp_Alarm.Off);
				m_io._Set(gi.me.diIO_EC2_Temp_Alarm, gd.me.diIO_EC1_Temp_Alarm.Off);
				m_io._Set(gi.me.diIO_EC3_Temp_Alarm, gd.me.diIO_EC1_Temp_Alarm.Off);

			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "Simulation.Simulation_ETC() Fail");
			}
		}


		private void		Simulation_SVM(int nAxis_No)
		{
			string strmode, strcontrol;
			bool bdirection_cw = false;
			double dpos_current = 0, dpos_move = 0, dmove_amount = m_io._Get_Analog_Double(string.Format(gi.me.aSIM_Move_Amount_SVM_XX, nAxis_No));

			m_io._Set(string.Format(gi.me.aiSVM_Vel_X, nAxis_No), "0");
			m_io._Set(string.Format(gi.me.diSVM_ServoOn_X, nAxis_No), gd.me.diSVM_ServoOn_X.Yes);
			m_io._Set(string.Format(gi.me.diSVM_Limit_Positive_X, nAxis_No), gd.me.diSVM_Limit_Positive_X.NotDetect);
			m_io._Set(string.Format(gi.me.diSVM_Limit_Negative_X, nAxis_No), gd.me.diSVM_Limit_Negative_X.NotDetect);
			m_io._Set(string.Format(gi.me.diSVM_Home_X, nAxis_No), gd.me.diSVM_Home_X.Yes);
			m_io._Set(string.Format(gi.me.diSVM_Alarm_X, nAxis_No), gd.me.diSVM_Alarm_X.NotAlarm);
			m_io._Set(string.Format(gi.me.diSVM_Inposition_X, nAxis_No), gd.me.diSVM_Inposition_X.Yes);
			m_io._Set(string.Format(gi.me.aiSVM_Position_X, nAxis_No), "0");

			while (true)
			{
				Thread.Sleep(100);

				try
				{
					strcontrol = m_io._Get(string.Format(gi.me.doSVM_Control_X, nAxis_No));
					dmove_amount = m_io._Get_Analog_Double(string.Format(gi.me.aSIM_Move_Amount_SVM_XX, nAxis_No));

					strmode = m_io._Get(string.Format(gi.me.dSEQ_SVM_Mode_X, nAxis_No));

					if (m_io._Equal(string.Format(gi.me.dSEQ_SVM_Status_X, nAxis_No), gd.me.dSEQ_SVM_Status_X.Run) < 0)
					{
						switch (m_io._Get(string.Format(gi.me.doSVM_Control_Jog_X, nAxis_No)))
						{
							case gd.me.doSVM_Control_Jog_X.Plus:
								dpos_current = m_io._Get_Analog_Double(string.Format(gi.me.aiSVM_Position_X, nAxis_No));
								dpos_move = dpos_current + dmove_amount;
								m_io._Set(string.Format(gi.me.diSVM_Inposition_X, nAxis_No), gd.me.diSVM_Inposition_X.No);

								m_io._Set(string.Format(gi.me.aiSVM_Position_X, nAxis_No), dpos_move.ToString());
								m_io._Set(string.Format(gi.me.aiSVM_Vel_X, nAxis_No), m_io._Get(string.Format(gi.me.aSVM_Set_Move_Vel_X, nAxis_No)));

								break;
							case gd.me.doSVM_Control_Jog_X.Minus:
								dpos_current = m_io._Get_Analog_Double(string.Format(gi.me.aiSVM_Position_X, nAxis_No));
								dpos_move = dpos_current - dmove_amount;
								m_io._Set(string.Format(gi.me.diSVM_Inposition_X, nAxis_No), gd.me.diSVM_Inposition_X.No);

								m_io._Set(string.Format(gi.me.aiSVM_Position_X, nAxis_No), dpos_move.ToString());
								m_io._Set(string.Format(gi.me.aiSVM_Vel_X, nAxis_No), m_io._Get(string.Format(gi.me.aSVM_Set_Move_Vel_X, nAxis_No)));

								break;
							case gd.me.doSVM_Control_Jog_X.Stop:
								m_io._Set(string.Format(gi.me.aiSVM_Vel_X, nAxis_No), "0");
								m_io._Set(string.Format(gi.me.diSVM_Inposition_X, nAxis_No), gd.me.diSVM_Inposition_X.Yes);

								break;
						}
						continue;
					}

					strcontrol = m_io._Get(string.Format(gi.me.doSVM_Control_X, nAxis_No));

					switch (strcontrol)
					{
						case gd.me.doSVM_Control_X.ServoOn:
							m_io._Set(string.Format(gi.me.diSVM_ServoOn_X, nAxis_No), gd.me.diSVM_ServoOn_X.Yes);

							break;
						case gd.me.doSVM_Control_X.ServoOff:
							m_io._Set(string.Format(gi.me.diSVM_ServoOn_X, nAxis_No), gd.me.diSVM_ServoOn_X.No);

							break;
						case gd.me.doSVM_Control_X.Home:
						case gd.me.doSVM_Control_X.MoveAbs:
						case gd.me.doSVM_Control_X.MoveRel:

							string test = string.Format(gi.me.aSVM_Set_Move_Position_X, nAxis_No);


							double dpos_target_set_pos = m_io._Get_Analog_Double(string.Format(gi.me.aSVM_Set_Move_Position_X, nAxis_No));
							dpos_current = m_io._Get_Analog_Double(string.Format(gi.me.aiSVM_Position_X, nAxis_No));

							if (strcontrol == gd.me.doSVM_Control_X.Home)
							{
								dpos_target_set_pos = 0;
							}

							bdirection_cw = dpos_current <= dpos_target_set_pos;

							if (bdirection_cw == true)
							{
								dpos_move = dpos_current + dmove_amount;

								if (dpos_move >= dpos_target_set_pos)
								{
									m_io._Set(string.Format(gi.me.diSVM_Inposition_X, nAxis_No), gd.me.diSVM_Inposition_X.Yes);
									m_io._Set(string.Format(gi.me.aiSVM_Position_X, nAxis_No), dpos_target_set_pos.ToString());
									m_io._Set(string.Format(gi.me.aiSVM_Vel_X, nAxis_No), "0");

									if (strcontrol == gd.me.doSVM_Control_X.Home) m_io._Set(string.Format(gi.me.diSVM_Home_X, nAxis_No), gd.me.diSVM_Home_X.Yes);

								}
								else
								{
									m_io._Set(string.Format(gi.me.diSVM_Inposition_X, nAxis_No), gd.me.diSVM_Inposition_X.No);
									m_io._Set(string.Format(gi.me.aiSVM_Position_X, nAxis_No), dpos_move.ToString());
									m_io._Set(string.Format(gi.me.aiSVM_Vel_X, nAxis_No), m_io._Get(string.Format(gi.me.aSVM_Set_Move_Vel_X, nAxis_No)));
								}
							}
							else
							{
								dpos_move = dpos_current - dmove_amount;

								if (dpos_move <= dpos_target_set_pos)
								{
									m_io._Set(string.Format(gi.me.diSVM_Inposition_X, nAxis_No), gd.me.diSVM_Inposition_X.Yes);
									m_io._Set(string.Format(gi.me.aiSVM_Position_X, nAxis_No), dpos_target_set_pos.ToString());
									m_io._Set(string.Format(gi.me.aiSVM_Vel_X, nAxis_No), "0");

									if (strcontrol == gd.me.doSVM_Control_X.Home) m_io._Set(string.Format(gi.me.diSVM_Home_X, nAxis_No), gd.me.diSVM_Home_X.Yes);

								}
								else
								{
									m_io._Set(string.Format(gi.me.diSVM_Inposition_X, nAxis_No), gd.me.diSVM_Inposition_X.No);
									m_io._Set(string.Format(gi.me.aiSVM_Position_X, nAxis_No), dpos_move.ToString());
									m_io._Set(string.Format(gi.me.aiSVM_Vel_X, nAxis_No), m_io._Get(string.Format(gi.me.aSVM_Set_Move_Vel_X, nAxis_No)));
								}
							}

							break;
						case gd.me.doSVM_Control_X.Stop:
							m_io._Set(string.Format(gi.me.aiSVM_Vel_X, nAxis_No), "0");
							m_io._Set(string.Format(gi.me.diSVM_Inposition_X, nAxis_No), gd.me.diSVM_Inposition_X.Yes);
							break;
						case gd.me.doSVM_Control_X.EStop:
							m_io._Set(string.Format(gi.me.aiSVM_Vel_X, nAxis_No), "0");
							m_io._Set(string.Format(gi.me.diSVM_Inposition_X, nAxis_No), gd.me.diSVM_Inposition_X.No);
							break;
						case gd.me.doSVM_Control_X.AlarmReset:
							m_io._Set(string.Format(gi.me.diSVM_Alarm_X, nAxis_No), gd.me.diSVM_Alarm_X.NotAlarm);

							break;
						case gd.me.doSVM_Control_X.ClearPos:
							m_io._Set(string.Format(gi.me.aiSVM_Position_X, nAxis_No), "0");

							break;
					}
				}
				catch (Exception ex)
				{
					xUtility_Ex_Log._Write(m_log, ex, "Simulation.Simulation_SVM({0}) Fail", nAxis_No);

					Thread.Sleep(1000);
				}
			}
		}

		private void		Simulation_INS_StageA()
		{
			m_io._Set(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.Wait);

			m_io._Set(gi.me.diIO_INS_StageA_Align_FWD_1, gd.me.diIO_INS_StageA_Align_FWD_1.Off);
			m_io._Set(gi.me.diIO_INS_StageA_Align_BWD_1, gd.me.diIO_INS_StageA_Align_BWD_1.On);
			m_io._Set(gi.me.diIO_INS_StageA_Align_FWD_2, gd.me.diIO_INS_StageA_Align_FWD_2.Off);
			m_io._Set(gi.me.diIO_INS_StageA_Align_BWD_2, gd.me.diIO_INS_StageA_Align_BWD_2.On);

			m_io._Set(gi.me.diIO_INS_StageA_Vacuum_1, gd.me.diIO_INS_StageA_Vacuum_1.Off);
			m_io._Set(gi.me.diIO_INS_StageA_Vacuum_2, gd.me.diIO_INS_StageA_Vacuum_2.Off);
			m_io._Set(gi.me.diIO_INS_StageB_Vacuum_1, gd.me.diIO_INS_StageB_Vacuum_1.Off);
			m_io._Set(gi.me.diIO_INS_StageB_Vacuum_2, gd.me.diIO_INS_StageB_Vacuum_2.Off);

			string strlonga_value = "110", strlongb_value = "180", strshorta_value = "130", strshortb_value = "150";

			m_io._Set(gi.me.aiMeasurement_Long_a_Value, strlonga_value);
			m_io._Set(gi.me.aiMeasurement_Long_b_Value, strlongb_value);
			m_io._Set(gi.me.aiMeasurement_Short_a_Value, strshorta_value);
			m_io._Set(gi.me.aiMeasurement_Short_b_Value, strshortb_value);

			while (true)
			{
				Thread.Sleep(100);

				try
				{
					if(m_io._Equal(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.Loading) > 0)
                    {
						m_io._Set(gi.me.diIO_INS_StageA_Mat_Detect, gd.me.diIO_INS_StageA_Mat_Detect.On);
					}
					else
                    {
						if (xCommon.CAN_Exist(gi.me.sSCH_CAN_Info_INS_StageA) > 0)
						{
							m_io._Set(gi.me.diIO_INS_StageA_Mat_Detect, gd.me.diIO_INS_StageA_Mat_Detect.On);
						}
						else m_io._Set(gi.me.diIO_INS_StageA_Mat_Detect, gd.me.diIO_INS_StageA_Mat_Detect.Off);
					}

					switch (m_io._Get(gi.me.doIO_INS_StageA_Align_FWD) + m_io._Get(gi.me.doIO_INS_StageA_Align_BWD))
					{
						case gd.me.doIO_INS_StageA_Align_FWD.On + gd.me.doIO_INS_StageA_Align_BWD.Off:

							m_io._Set(gi.me.diIO_INS_StageA_Align_FWD_1, gd.me.diIO_INS_StageA_Align_FWD_1.On);
							m_io._Set(gi.me.diIO_INS_StageA_Align_BWD_1, gd.me.diIO_INS_StageA_Align_BWD_1.Off);
							m_io._Set(gi.me.diIO_INS_StageA_Align_FWD_2, gd.me.diIO_INS_StageA_Align_FWD_2.On);
							m_io._Set(gi.me.diIO_INS_StageA_Align_BWD_2, gd.me.diIO_INS_StageA_Align_BWD_2.Off);

							break;
						case gd.me.doIO_INS_StageA_Align_FWD.Off + gd.me.doIO_INS_StageA_Align_BWD.On:

							m_io._Set(gi.me.diIO_INS_StageA_Align_FWD_1, gd.me.diIO_INS_StageA_Align_FWD_1.Off);
							m_io._Set(gi.me.diIO_INS_StageA_Align_BWD_1, gd.me.diIO_INS_StageA_Align_BWD_1.On);
							m_io._Set(gi.me.diIO_INS_StageA_Align_FWD_2, gd.me.diIO_INS_StageA_Align_FWD_2.Off);
							m_io._Set(gi.me.diIO_INS_StageA_Align_BWD_2, gd.me.diIO_INS_StageA_Align_BWD_2.On);

							break;
					}

					switch (m_io._Get(gi.me.doIO_INS_StageA_Vacuum_1) + m_io._Get(gi.me.doIO_INS_StageA_Vacuum_2))
					{
						case gd.me.doIO_INS_StageA_Vacuum_1.On + gd.me.doIO_INS_StageA_Vacuum_2.On:
							m_io._Set(gi.me.diIO_INS_StageA_Vacuum_1, gd.me.diIO_INS_StageA_Vacuum_1.On);
							m_io._Set(gi.me.diIO_INS_StageA_Vacuum_2, gd.me.diIO_INS_StageA_Vacuum_2.On);

							break;
						case gd.me.doIO_INS_StageA_Vacuum_1.Off + gd.me.doIO_INS_StageA_Vacuum_2.Off:

							m_io._Set(gi.me.diIO_INS_StageA_Vacuum_1, gd.me.diIO_INS_StageA_Vacuum_1.Off);
							m_io._Set(gi.me.diIO_INS_StageA_Vacuum_2, gd.me.diIO_INS_StageA_Vacuum_2.Off);

							break;
					}

				


				}
				catch (Exception ex)
				{
					xUtility_Ex_Log._Write(m_log, ex, "Simulation.Simulation_INS_StageA() Fail");

					Thread.Sleep(1000);
				}
			}
		}

		private void		Simulation_INS_StageB()
		{
			m_io._Set(gi.me.dMNG_INS_StageB_Current_Position, gd.me.dMNG_INS_StageB_Current_Position.Wait);

			string strcan_info = m_io._Get(gi.me.sSCH_CAN_Info_INS_StageB);


			while (true)
			{
				Thread.Sleep(100);

				strcan_info = m_io._Get(gi.me.sSCH_CAN_Info_INS_StageB);

				try
				{
					switch (m_io._Get(gi.me.doIO_INS_StageB_Vacuum_1) + m_io._Get(gi.me.doIO_INS_StageB_Vacuum_2))
					{
						case gd.me.doIO_INS_StageB_Vacuum_1.On + gd.me.doIO_INS_StageB_Vacuum_2.On:
							m_io._Set(gi.me.diIO_INS_StageB_Vacuum_1, gd.me.diIO_INS_StageB_Vacuum_1.On);
							m_io._Set(gi.me.diIO_INS_StageB_Vacuum_2, gd.me.diIO_INS_StageB_Vacuum_2.On);

							break;
						case gd.me.doIO_INS_StageB_Vacuum_1.Off + gd.me.doIO_INS_StageB_Vacuum_2.Off:

							m_io._Set(gi.me.diIO_INS_StageB_Vacuum_1, gd.me.diIO_INS_StageB_Vacuum_1.Off);
							m_io._Set(gi.me.diIO_INS_StageB_Vacuum_2, gd.me.diIO_INS_StageB_Vacuum_2.Off);

							break;
					}

				}
				catch (Exception ex)
				{
					xUtility_Ex_Log._Write(m_log, ex, "Simulation.Simulation_INS_StageB() Fail");

					Thread.Sleep(1000);
				}
			}
		}
						
	}
}