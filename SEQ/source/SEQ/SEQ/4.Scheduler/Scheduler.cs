using EF.Factory;
using EF.Utility;
using IO_INFO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;



namespace SEQ
{
	class Scheduler : iSequence
	{
		private const string cFILE_DATA_SPLIT_CHAR	= "@";

		private enum teLOT_CONTROL
		{
			END = 0,
			START,
			PAUSE,
			RESUME,
			LOT_END,
		}

        private enum teSTAGEA_CONTROL
        {
            START_INS_STAGEA = 10,
            
            START_MEASUREMENT_LONG_A = 11,
            START_MEASUREMENT_LONG_A_HEIGHT,
            START_INSPECTION_OPEN_RA,
            START_INSPECTION_TELECENTRIC,
            START_MEASUREMENT_SHORT,
            START_MEASUREMENT_SHORT_HEIGHT,
            START_INSPECTION_OPEN_RB,
            START_MEASUREMENT_LONG_B_HEIGHT,

            START_MOVE_UNLOAD_POS = 200,

            END = 500,
        }

        private iIO m_io										= null;
		private iAlarm m_alarm									= null;
		private iCommon_Log m_log								= null;
		private iInternal_Variable m_iv							= null;
		private xUtility_Split m_xsplit							= new xUtility_Split();
		private xUtility_Path m_xpath							= new xUtility_Path();
        private xUtility_Time m_xtime							= new xUtility_Time();
        private readonly object m_lock_property					= new object();
		private readonly object m_lock_sch_sort			        = new object();
        private readonly object m_lock_stage_a                  = new object();

        private teLOT_CONTROL m_telot_control					= teLOT_CONTROL.END;
		private teLOT_CONTROL m_telot_control_old				= teLOT_CONTROL.END;

        private teSTAGEA_CONTROL m_testagea_control             = teSTAGEA_CONTROL.END;

        private int m_nsleep_main = 10;

        private int				ptSLEEP_SCH
		{
			get
			{
				lock (m_lock_property)
				{
					return m_nsleep_main;
				}
			}
			set
			{
				lock (m_lock_property)
				{
					m_nsleep_main = value;
				}
			}
		}

		private teLOT_CONTROL	ptLOT_CONTROL
		{
			get
			{
				lock (m_lock_property)
				{
					return m_telot_control;
				}
			}
			set
			{
				lock (m_lock_property)
				{
					m_telot_control = value;
				}
			}
		}

        private teSTAGEA_CONTROL ptSTAGEA_CONTROL
        {
            get
            {
                lock (m_lock_stage_a)
                {
                    return m_testagea_control;
                }
            }
            set
            {
                lock (m_lock_stage_a)
                {
                    m_testagea_control = value;
                }
            }
        }

        public override int     _Object_Main(string strMode = "")
        {
            try
            {
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "Scheduler._Object_Main({0}) Fail", strMode);
            }

            return -1;
        }

        public override int     _Object_Start(string strObject_Name, iFactory piFactory, iThread piThread, List<string> ltOption)
        {
            m_log = piFactory._Get_Handle_Common_Log("sequence");

            try
            {
                m_log._Write("************************************************************ Scheduler START ************************************************************");

                if (ltOption.Count != 1) throw new Exception(string.Format("ltOption Count Fail : {0}", ltOption.Count));

                m_io = piFactory._Get_Handle_IO();
                m_alarm = piFactory._Get_Handle_Alarm();
                m_iv = piFactory._Get_Handle_Internal_Variable();

                //m_iv._Set(xCommon.tsIV.MAIN_TACT, xCommon.tsIV.SUB_TACT_INSPECTION_END_COUNT, "0");
                //m_iv._Set(xCommon.tsIV.MAIN_TACT, xCommon.tsIV.SUB_TACT_PICK_END_COUNT, "0");


                switch (m_io._Get(gi.me.dLOT_Control))
                {
                    case gd.me.dLOT_Control.Start:
                        m_telot_control_old = teLOT_CONTROL.START;

                        m_io._Set(gi.me.dLOT_Control, gd.me.dLOT_Control.Pause);

                        break;
                    case gd.me.dLOT_Control.LotEnd:
                        m_telot_control_old = teLOT_CONTROL.LOT_END;

                        m_io._Set(gi.me.dLOT_Control, gd.me.dLOT_Control.Pause);

                        break;
                }

                xCommon.Set_Start(piFactory);
                xInspection_Data.Set_Start(piFactory);
                xInspection.Set_Start(piFactory);

                piThread._Register(01, 3000);   //LOT_Control

                piThread._Register(11, 1000);   //Scheduler_INS_StageA

                piThread._Register(21, 1000);   //Scheduler_INS_StageB

                piThread._Register(99, 1000);   //Scheduler_Recipe

            }
            catch (Exception ex)
            {
                xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "Scheduler._Object_Start({0}) Fail", strObject_Name);

                return -1;
            }

            return 1;
        }

        public override int		_Object_End()
		{
			try
			{
				xInspection.Set_Stop();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "Scheduler._Object_End() Fail");

				return -1;
			}

			return 1;
		}

		public override int		_Object_Version(out List<string> ltData)
		{
			ltData = new List<string>();

			try
			{
				
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "Scheduler._Object_Version() Fail");

				return -1;
			}

			return 1;
		}

		public override int		_Object_Async_Thread(int nThread_Number)
		{
			try
			{
				switch (nThread_Number)
				{
					case 01: LOT_Control();                     break;

                    case 11: Scheduler_INS_StageA();            break;
                    case 21: Scheduler_INS_StageB();            break;

                    case 99: Scheduler_Recipe();                break;
                }
            }
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "Scheduler._Object_Async_Thread({0}) Fail", nThread_Number);

				return -1;
			}

			return 1;
		}

        private void            LOT_Control()
        {
            int ncount_lot_control_end_change_check = 0;

            while (true)
            {
                Thread.Sleep(100);

                try
                {
                    ptSLEEP_SCH = m_io._Get_Analog_Integer(gi.me.aOEM_Sleep_SCH);

                    switch (m_io._Get(gi.me.dSYS_Operation_Mode))
                    {
                        case gd.me.dSYS_Operation_Mode.Normal: xCommon.ptSYSTEM_OPERATION_MODE = xCommon.teOPERATION_MODE.NORMAL; break;
                        case gd.me.dSYS_Operation_Mode.DryRun: xCommon.ptSYSTEM_OPERATION_MODE = xCommon.teOPERATION_MODE.DRY_RUN; break;
                        case gd.me.dSYS_Operation_Mode.Manual: xCommon.ptSYSTEM_OPERATION_MODE = xCommon.teOPERATION_MODE.MANUAL; break;
                    }

                    #region Module CAN Exist Check
                    xCommon.ptCAN_EXIST_ALL = xCommon.CAN_Exist(gi.me.sSCH_CAN_Info_INS_StageA) > 0 ||
                                              xCommon.CAN_Exist(gi.me.sSCH_CAN_Info_INS_StageB) > 0;
                    #endregion


                    switch (m_io._Get(gi.me.dLOT_Control))
                    {
                        case gd.me.dLOT_Control.End:
                            if (ptLOT_CONTROL != teLOT_CONTROL.END)
                            {
                                m_log._Write("!!!!!!!!!!!!!!! LOT Control Status Change : {0} → {1}", ptLOT_CONTROL, teLOT_CONTROL.END);

                                ptLOT_CONTROL = teLOT_CONTROL.END;

                            }
                            break;
                        case gd.me.dLOT_Control.Start:
                            if (ptLOT_CONTROL != teLOT_CONTROL.START)
                            {
                                m_log._Write("!!!!!!!!!!!!!!! LOT Control Status Change : {0} → {1}", ptLOT_CONTROL, teLOT_CONTROL.START);

                                if (Inspection_Use_Read() > 0)
                                {
                                    if (ptLOT_CONTROL == teLOT_CONTROL.END)
                                    {
                                        m_iv._Set(xCommon.tsIV.MAIN_TACT, xCommon.tsIV.SUB_TACT_INSPECTION_END_COUNT, "0");
                                        m_iv._Set(xCommon.tsIV.MAIN_TACT, xCommon.tsIV.SUB_TACT_PICK_END_COUNT, "0");
                                    }

                                    m_telot_control_old = teLOT_CONTROL.START;
                                    ptLOT_CONTROL = teLOT_CONTROL.START;

                                    #region Reset 진행 시 Alarm Area 초기화
                                    m_io._Set(gi.me.dMON_Alarm_Occur_INS_StageA,            gd.me.dMON_Alarm_Occur_INS_StageA.No);
                                    m_io._Set(gi.me.dMON_Alarm_Occur_INS_StageB,            gd.me.dMON_Alarm_Occur_INS_StageB.No);
                                    #endregion

                                    #region Start시 Lamp Off 진행 
                                    m_io._Set(gi.me.doIO_Lamp_Inside, gd.me.doIO_Lamp_Inside.Off);
                                    #endregion                                   
                                }
                                else
                                {
                                    ptLOT_CONTROL = teLOT_CONTROL.PAUSE;
                                    m_io._Set(gi.me.dLOT_Control, gd.me.dLOT_Control.Pause);
                                }
                            }

                            break;
                        case gd.me.dLOT_Control.Pause:
                            if (ptLOT_CONTROL != teLOT_CONTROL.PAUSE)
                            {
                                m_io._Set(gi.me.dSCH_Pause_Popup_Show, gd.me.dSCH_Pause_Popup_Show.Show);

                                m_io._Set(gi.me.dCTL_Mode_EQP_Initialize_OK, gd.me.dCTL_Mode_EQP_Initialize_OK.No);

                                m_log._Write("!!!!!!!!!!!!!!!  LOT Control Status Change : {0} → {1}", ptLOT_CONTROL, teLOT_CONTROL.PAUSE);

                                ptLOT_CONTROL = teLOT_CONTROL.PAUSE;
                            }


                            break;
                        case gd.me.dLOT_Control.Resume:
                            m_log._Write("!!!!!!!!!!!!!!!  LOT Control Status Change : {0} → {1}", ptLOT_CONTROL, "RESUME");

                            ptLOT_CONTROL = teLOT_CONTROL.RESUME;

                            m_io._Set(gi.me.dLOT_Control, m_telot_control_old == teLOT_CONTROL.LOT_END ? gd.me.dLOT_Control.LotEnd : gd.me.dLOT_Control.Start);

                            break;
                        case gd.me.dLOT_Control.LotEnd:
                            if (ptLOT_CONTROL != teLOT_CONTROL.LOT_END)
                            {
                                m_log._Write("!!!!!!!!!!!!!!!  LOT Control Status Change : {0} → {1}", ptLOT_CONTROL, teLOT_CONTROL.LOT_END);

                                if (Inspection_Use_Read() > 0)
                                {
                                    m_telot_control_old = teLOT_CONTROL.LOT_END;
                                    ptLOT_CONTROL = teLOT_CONTROL.LOT_END;
                                }
                                else
                                {
                                    ptLOT_CONTROL = teLOT_CONTROL.PAUSE;
                                    m_io._Set(gi.me.dLOT_Control, gd.me.dLOT_Control.Pause);
                                }
                            }
                            else
                            {
                                if (xCommon.ptCAN_EXIST_ALL != true)
                                {
                                    ncount_lot_control_end_change_check++;
                                    if (ncount_lot_control_end_change_check >= 10)
                                    {
                                        m_io._Set(gi.me.dLOT_Control, gd.me.dLOT_Control.End);

                                        m_log._Write("!!!!!!!!!!!!!!! Scheduler.LOT_Control() LOT Control Status Change : LOT_END → END");
                                    }
                                }
                                else ncount_lot_control_end_change_check = 0;
                            }

                            break;
                    }
                }
                catch (Exception ex)
                {
                    xUtility_Ex_Log._Write(m_log, ex, "Scheduler.LOT_Control() Fail");

                    Thread.Sleep(1000);
                }
            }
        }

        private void            Scheduler_INS_StageA()
        {
            int ncheck_interlock;
            string strstatus;

            while (true)
            {
                Thread.Sleep(ptSLEEP_SCH);

                try
                {
                    if (xCommon.ptSYSTEM_OPERATION_MODE == xCommon.teOPERATION_MODE.MANUAL)
                    {
                        Thread.Sleep(1000);
                        continue;
                    }

                    ncheck_interlock = Check_Interlock();
                    switch (ncheck_interlock)
                    {
                        case 0:
                            if (ptSTAGEA_CONTROL == teSTAGEA_CONTROL.START_INS_STAGEA)
                            {
                                Thread.Sleep(1000);

                                continue;
                            }

                            break;
                        case -1:
                            ptSTAGEA_CONTROL = teSTAGEA_CONTROL.START_INS_STAGEA;

                            Thread.Sleep(1000);

                            continue;
                    }

                    strstatus = m_io._Get(gi.me.dMNG_INS_StageA_Status);
                    if (strstatus == gd.me.dMNG_INS_StageA_Status.Aborted)
                    {
                        m_log._Write("$$$ Scheduler_INS_StageA() Pause. Aborted from Manager.");                        
                        m_io._Set(gi.me.dLOT_Control, gd.me.dLOT_Control.Pause);
                        continue;
                    }

                    switch(ptSTAGEA_CONTROL)
                    {
                        case teSTAGEA_CONTROL.START_INS_STAGEA:
                            if (xCommon.Check_Status_Run(gi.me.dMNG_INS_StageA_Status) < 0 &&
                                xCommon.CAN_Exist(gi.me.sSCH_CAN_Info_INS_StageA) < 0 &&
                                xCommon.Current_Position_Unknown(gi.me.sSCH_CAN_Info_INS_StageA) > 0) break;
                           
                            if (xCommon.CAN_Exist(gi.me.sSCH_CAN_Info_INS_StageA) > 0)
                            {                                                                
                                if (m_io._Equal(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.Load) > 0)
                                {
                                    m_io._Set(gi.me.dSCH_Complete_Long_DisplacementA, gd.me.dSCH_Complete_Long_DisplacementA.No);
                                    m_io._Set(gi.me.dSCH_Complete_Long_DisplacementA_Height, gd.me.dSCH_Complete_Long_DisplacementA_Height.No);
                                    m_io._Set(gi.me.dSCH_Complete_OpeningRadiusA, gd.me.dSCH_Complete_OpeningRadiusA.No);
                                    m_io._Set(gi.me.dSCH_Complete_Telecentric, gd.me.dSCH_Complete_Telecentric.No);
                                    m_io._Set(gi.me.dSCH_Complete_Short_DisplacementA, gd.me.dSCH_Complete_Short_DisplacementA.No);
                                    m_io._Set(gi.me.dSCH_Complete_Short_DisplacementA_Height, gd.me.dSCH_Complete_Short_DisplacementA_Height.No);
                                    m_io._Set(gi.me.dSCH_Complete_OpeningRadiusB, gd.me.dSCH_Complete_OpeningRadiusB.No);
                                    m_io._Set(gi.me.dSCH_Complete_Long_DisplacementB_Height, gd.me.dSCH_Complete_Long_DisplacementB_Height.No);

                                    Thread.Sleep(2000);
                                    xCommon.SEQ_Run(gi.me.dMNG_INS_StageA_Status, gi.me.dMNG_INS_StageA_Mode, gd.me.dMNG_INS_StageA_Mode.MeasurementLongDisplacementA);
                                    m_log._Write("$$$ Scheduler_INS_StageA() : MeasurementLongDisplacementA Start");

                                    ptSTAGEA_CONTROL = teSTAGEA_CONTROL.START_MEASUREMENT_LONG_A;
                                }
                                else if (strstatus == gd.me.dMNG_INS_StageA_Status.Aborted)
                                {
                                    m_log._Write("$$$ Scheduler_INS_StageA() Pause. Step[{0}], Abort[Scheduler_INS_StageA]", ptSTAGEA_CONTROL);

                                    ptSTAGEA_CONTROL = teSTAGEA_CONTROL.END;

                                    m_io._Set(gi.me.dLOT_Control, gd.me.dLOT_Control.Pause);
                                }                                                                                    
                            }
                            break;
                        case teSTAGEA_CONTROL.START_MEASUREMENT_LONG_A :
                            strstatus = m_io._Get(gi.me.dMNG_INS_StageA_Status);
                            if (strstatus == gd.me.dMNG_INS_StageA_Status.Idle)
                            {
                                xCommon.SEQ_Run(gi.me.dMNG_INS_StageA_Status, gi.me.dMNG_INS_StageA_Mode, gd.me.dMNG_INS_StageA_Mode.MeasurementLongDisplacementAHeight);
                                m_log._Write("$$$ Scheduler_INS_StageA() : MeasurementLongDisplacementAHeight Start");

                                ptSTAGEA_CONTROL = teSTAGEA_CONTROL.START_MEASUREMENT_LONG_A_HEIGHT;
                            }
                            else if (strstatus == gd.me.dMNG_INS_StageA_Status.Aborted)
                            {
                                m_log._Write("$$$ Scheduler_INS_StageA() Pause. Step[{0}], Abort[Scheduler_INS_StageA]", ptSTAGEA_CONTROL);

                                ptSTAGEA_CONTROL = teSTAGEA_CONTROL.END;

                                m_io._Set(gi.me.dLOT_Control, gd.me.dLOT_Control.Pause);
                            }
                            break;
                        case teSTAGEA_CONTROL.START_MEASUREMENT_LONG_A_HEIGHT:
                            strstatus = m_io._Get(gi.me.dMNG_INS_StageA_Status);
                            if (strstatus == gd.me.dMNG_INS_StageA_Status.Idle)
                            {
                                xCommon.SEQ_Run(gi.me.dMNG_INS_StageA_Status, gi.me.dMNG_INS_StageA_Mode, gd.me.dMNG_INS_StageA_Mode.InspectionOpeningRadiusA);
                                m_log._Write("$$$ Scheduler_INS_StageA() : InspectionOpeningRadiusA Start");

                                ptSTAGEA_CONTROL = teSTAGEA_CONTROL.START_INSPECTION_OPEN_RA;
                            }
                            else if (strstatus == gd.me.dMNG_INS_StageA_Status.Aborted)
                            {
                                m_log._Write("$$$ Scheduler_INS_StageA() Pause. Step[{0}], Abort[Scheduler_INS_StageA]", ptSTAGEA_CONTROL);

                                ptSTAGEA_CONTROL = teSTAGEA_CONTROL.END;

                                m_io._Set(gi.me.dLOT_Control, gd.me.dLOT_Control.Pause);
                            }
                            break;
                        case teSTAGEA_CONTROL.START_INSPECTION_OPEN_RA:
                            strstatus = m_io._Get(gi.me.dMNG_INS_StageA_Status);
                            if (strstatus == gd.me.dMNG_INS_StageA_Status.Idle)
                            {
                                xCommon.SEQ_Run(gi.me.dMNG_INS_StageA_Status, gi.me.dMNG_INS_StageA_Mode, gd.me.dMNG_INS_StageA_Mode.InspectionTelecentric);
                                m_log._Write("$$$ Scheduler_INS_StageA() : InspectionTelecentric Start");

                                ptSTAGEA_CONTROL = teSTAGEA_CONTROL.START_INSPECTION_TELECENTRIC;
                            }
                            else if (strstatus == gd.me.dMNG_INS_StageA_Status.Aborted)
                            {
                                m_log._Write("$$$ Scheduler_INS_StageA() Pause. Step[{0}], Abort[Scheduler_INS_StageA]", ptSTAGEA_CONTROL);

                                ptSTAGEA_CONTROL = teSTAGEA_CONTROL.END;

                                m_io._Set(gi.me.dLOT_Control, gd.me.dLOT_Control.Pause);
                            }
                            break;
                        case teSTAGEA_CONTROL.START_INSPECTION_TELECENTRIC:
                            strstatus = m_io._Get(gi.me.dMNG_INS_StageA_Status);
                            if (strstatus == gd.me.dMNG_INS_StageA_Status.Idle)
                            {
                                xCommon.SEQ_Run(gi.me.dMNG_INS_StageA_Status, gi.me.dMNG_INS_StageA_Mode, gd.me.dMNG_INS_StageA_Mode.MeasurementShortDisplacementA);
                                m_log._Write("$$$ Scheduler_INS_StageA() : MeasurementShortDisplacementA Start");

                                ptSTAGEA_CONTROL = teSTAGEA_CONTROL.START_MEASUREMENT_SHORT;
                            }
                            else if (strstatus == gd.me.dMNG_INS_StageA_Status.Aborted)
                            {
                                m_log._Write("$$$ Scheduler_INS_StageA() Pause. Step[{0}], Abort[Scheduler_INS_StageA]", ptSTAGEA_CONTROL);

                                ptSTAGEA_CONTROL = teSTAGEA_CONTROL.END;

                                m_io._Set(gi.me.dLOT_Control, gd.me.dLOT_Control.Pause);
                            }
                            break;
                        case teSTAGEA_CONTROL.START_MEASUREMENT_SHORT:
                            strstatus = m_io._Get(gi.me.dMNG_INS_StageA_Status);
                            if (strstatus == gd.me.dMNG_INS_StageA_Status.Idle)
                            {
                                xCommon.SEQ_Run(gi.me.dMNG_INS_StageA_Status, gi.me.dMNG_INS_StageA_Mode, gd.me.dMNG_INS_StageA_Mode.MeasurementShortDisplacementAHeight);
                                m_log._Write("$$$ Scheduler_INS_StageA() : MeasurementShortDisplacementAHeight Start");

                                ptSTAGEA_CONTROL = teSTAGEA_CONTROL.START_MEASUREMENT_SHORT_HEIGHT;
                            }
                            else if (strstatus == gd.me.dMNG_INS_StageA_Status.Aborted)
                            {
                                m_log._Write("$$$ Scheduler_INS_StageA() Pause. Step[{0}], Abort[Scheduler_INS_StageA]", ptSTAGEA_CONTROL);

                                ptSTAGEA_CONTROL = teSTAGEA_CONTROL.END;

                                m_io._Set(gi.me.dLOT_Control, gd.me.dLOT_Control.Pause);
                            }
                            break;
                        case teSTAGEA_CONTROL.START_MEASUREMENT_SHORT_HEIGHT:
                            strstatus = m_io._Get(gi.me.dMNG_INS_StageA_Status);
                            if (strstatus == gd.me.dMNG_INS_StageA_Status.Idle)
                            {
                                xCommon.SEQ_Run(gi.me.dMNG_INS_StageA_Status, gi.me.dMNG_INS_StageA_Mode, gd.me.dMNG_INS_StageA_Mode.InspectionOpeningRadiusB);
                                m_log._Write("$$$ Scheduler_INS_StageA() : InspectionOpeningRadiusB Start");

                                ptSTAGEA_CONTROL = teSTAGEA_CONTROL.START_INSPECTION_OPEN_RB;
                            }
                            else if (strstatus == gd.me.dMNG_INS_StageA_Status.Aborted)
                            {
                                m_log._Write("$$$ Scheduler_INS_StageA() Pause. Step[{0}], Abort[Scheduler_INS_StageA]", ptSTAGEA_CONTROL);

                                ptSTAGEA_CONTROL = teSTAGEA_CONTROL.END;

                                m_io._Set(gi.me.dLOT_Control, gd.me.dLOT_Control.Pause);
                            }
                            break;
                        case teSTAGEA_CONTROL.START_INSPECTION_OPEN_RB:
                            strstatus = m_io._Get(gi.me.dMNG_INS_StageA_Status);
                            if (strstatus == gd.me.dMNG_INS_StageA_Status.Idle)
                            {
                                xCommon.SEQ_Run(gi.me.dMNG_INS_StageA_Status, gi.me.dMNG_INS_StageA_Mode, gd.me.dMNG_INS_StageA_Mode.MeasurementLongDisplacementBHeight);
                                m_log._Write("$$$ Scheduler_INS_StageA() : MeasurementLongDisplacementBHeight Start");

                                ptSTAGEA_CONTROL = teSTAGEA_CONTROL.START_MEASUREMENT_LONG_B_HEIGHT;
                            }
                            else if (strstatus == gd.me.dMNG_INS_StageA_Status.Aborted)
                            {
                                m_log._Write("$$$ Scheduler_INS_StageA() Pause. Step[{0}], Abort[Scheduler_INS_StageA]", ptSTAGEA_CONTROL);

                                ptSTAGEA_CONTROL = teSTAGEA_CONTROL.END;

                                m_io._Set(gi.me.dLOT_Control, gd.me.dLOT_Control.Pause);
                            }
                            break;
                        case teSTAGEA_CONTROL.START_MEASUREMENT_LONG_B_HEIGHT:
                            strstatus = m_io._Get(gi.me.dMNG_INS_StageA_Status);
                            if (strstatus == gd.me.dMNG_INS_StageA_Status.Idle)
                            {                               
                                ptSTAGEA_CONTROL = teSTAGEA_CONTROL.START_MOVE_UNLOAD_POS;
                            }
                            else if (strstatus == gd.me.dMNG_INS_StageA_Status.Aborted)
                            {
                                m_log._Write("$$$ Scheduler_INS_StageA() Pause. Step[{0}], Abort[Scheduler_INS_StageA]", ptSTAGEA_CONTROL);

                                ptSTAGEA_CONTROL = teSTAGEA_CONTROL.END;

                                m_io._Set(gi.me.dLOT_Control, gd.me.dLOT_Control.Pause);
                            }
                            break;
                        case teSTAGEA_CONTROL.START_MOVE_UNLOAD_POS:
                            strstatus = m_io._Get(gi.me.dMNG_INS_StageA_Status);
                            if (strstatus == gd.me.dMNG_INS_StageA_Status.Idle)
                            {
                                if (m_io._Equal(gi.me.dSCH_Complete_Long_DisplacementA, gd.me.dSCH_Complete_Long_DisplacementA.Yes) > 0 &&
                                        m_io._Equal(gi.me.dSCH_Complete_Long_DisplacementA_Height, gd.me.dSCH_Complete_Long_DisplacementA_Height.Yes) > 0 &&
                                        m_io._Equal(gi.me.dSCH_Complete_OpeningRadiusA, gd.me.dSCH_Complete_OpeningRadiusA.Yes) > 0 &&
                                        m_io._Equal(gi.me.dSCH_Complete_Telecentric, gd.me.dSCH_Complete_Telecentric.Yes) > 0 &&
                                        m_io._Equal(gi.me.dSCH_Complete_Short_DisplacementA, gd.me.dSCH_Complete_Short_DisplacementA.Yes) > 0 &&
                                        m_io._Equal(gi.me.dSCH_Complete_Short_DisplacementA_Height, gd.me.dSCH_Complete_Short_DisplacementA_Height.Yes) > 0 &&
                                        m_io._Equal(gi.me.dSCH_Complete_OpeningRadiusB, gd.me.dSCH_Complete_OpeningRadiusB.Yes) > 0 &&
                                        m_io._Equal(gi.me.dSCH_Complete_Long_DisplacementB_Height, gd.me.dSCH_Complete_Long_DisplacementB_Height.Yes) > 0)
                                {
                                    if (m_io._Equal(gi.me.dMNG_INS_StageA_Current_Position, gd.me.dMNG_INS_StageA_Current_Position.Unload) < 0)
                                    {
                                        xCommon.SEQ_Run(gi.me.dMNG_INS_StageA_Status, gi.me.dMNG_INS_StageA_Mode, gd.me.dMNG_INS_StageA_Mode.MoveUnloadPos);
                                        m_log._Write("$$$ Scheduler_INS_StageA() : MoveUnloadPos Start");
                                        ptSTAGEA_CONTROL = teSTAGEA_CONTROL.END;
                                    }
                                }
                            }
                            else if (strstatus == gd.me.dMNG_INS_StageA_Status.Aborted)
                            {
                                m_log._Write("$$$ Scheduler_INS_StageA() Pause. Step[{0}], Abort[Scheduler_INS_StageA]", ptSTAGEA_CONTROL);

                                ptSTAGEA_CONTROL = teSTAGEA_CONTROL.END;

                                m_io._Set(gi.me.dLOT_Control, gd.me.dLOT_Control.Pause);
                            }
                            break;
                        case teSTAGEA_CONTROL.END:
                            strstatus = m_io._Get(gi.me.dMNG_INS_StageA_Status);
                            if (strstatus == gd.me.dMNG_INS_StageA_Status.Idle)
                            {
                                // TODO : 택타임
                                ptSTAGEA_CONTROL = teSTAGEA_CONTROL.START_INS_STAGEA;
                            }
                            else if (strstatus == gd.me.dMNG_INS_StageA_Status.Aborted)
                            {
                                m_log._Write("$$$ Scheduler_INS_StageA() Pause. Step[{0}], Abort[Scheduler_INS_StageA]", ptSTAGEA_CONTROL);

                                ptSTAGEA_CONTROL = teSTAGEA_CONTROL.END;

                                m_io._Set(gi.me.dLOT_Control, gd.me.dLOT_Control.Pause);
                            }
                            break;
                    }
                }
                catch (Exception ex)
                {
                    xUtility_Ex_Log._Write(m_log, ex, "$$$ Scheduler_INS_StageA() Fail");
                    Thread.Sleep(1000);
                }
            }
        }


        private void            Scheduler_INS_StageB()
        {
            int nstep = 0, ncheck_interlock;
            string strstatus, strcurrent_position;

            while (true)
            {
                Thread.Sleep(ptSLEEP_SCH);

                try
                {
                    if (xCommon.ptSYSTEM_OPERATION_MODE == xCommon.teOPERATION_MODE.MANUAL)
                    {
                        Thread.Sleep(1000);
                        continue;
                    }

                    ncheck_interlock = Check_Interlock();
                    switch (ncheck_interlock)
                    {
                        case 0:
                            if (nstep == 0)
                            {
                                Thread.Sleep(1000);

                                continue;
                            }

                            break;
                        case -1:
                            nstep = 0;

                            Thread.Sleep(1000);

                            continue;
                    }

                    strstatus = m_io._Get(gi.me.dMNG_INS_StageB_Status);
                    if (strstatus == gd.me.dMNG_INS_StageB_Status.Aborted)
                    {
                        m_log._Write("$$$ Scheduler_INS_StageB() Pause. Aborted from Manager.");
                        m_io._Set(gi.me.dLOT_Control, gd.me.dLOT_Control.Pause);
                        continue;
                    }

                    switch (nstep)
                    {
                        case 0:
                            if (xCommon.Check_Status_Run(gi.me.dMNG_INS_StageB_Status) < 0 &&
                                xCommon.CAN_Exist(gi.me.sSCH_CAN_Info_INS_StageB) < 0 &&
                                xCommon.Current_Position_Unknown(gi.me.sSCH_CAN_Info_INS_StageB) > 0) break;

                            strcurrent_position = m_io._Get(gi.me.dMNG_INS_StageB_Current_Position);

                            if (xCommon.CAN_Exist(gi.me.sSCH_CAN_Info_INS_StageB) > 0)
                            {
                                if (m_io._Equal(gi.me.diIO_INS_StageA_Mat_Detect, gd.me.diIO_INS_StageA_Mat_Detect.Off) > 0)
                                {       
                                    if (strcurrent_position == gd.me.dMNG_INS_StageB_Current_Position.Load)
                                    {
                                        m_io._Set(gi.me.dSCH_Complete_3D_Scan, gd.me.dSCH_Complete_3D_Scan.No);
                                      
                                        xCommon.SEQ_Run(gi.me.dMNG_INS_StageB_Status, gi.me.dMNG_INS_StageB_Mode, gd.me.dMNG_INS_StageB_Mode.Inspection3DScan);
                                        m_log._Write("$$$ Scheduler_INS_StageB() : Inspection3DScan Start");
                                        nstep = 100;
                                    }
                                    else if (m_io._Equal(gi.me.dSCH_Complete_3D_Scan, gd.me.dSCH_Complete_3D_Scan.Yes) > 0)
                                    {
                                        if (strcurrent_position != gd.me.dMNG_INS_StageB_Current_Position.Unload)
                                        {
                                            xCommon.SEQ_Run(gi.me.dMNG_INS_StageB_Status, gi.me.dMNG_INS_StageB_Mode, gd.me.dMNG_INS_StageB_Mode.MoveUnloadPos);
                                            m_log._Write("$$$ Scheduler_INS_StageB() : MoveUnloadPos Start-1");
                                            nstep = 200;
                                        }
                                    }
                                }
                            }
                            break;
                        case 100:
                            strstatus = m_io._Get(gi.me.dMNG_INS_StageB_Status);
                            if (strstatus == gd.me.dMNG_INS_StageB_Status.Idle)
                            {
                                nstep = 0;
                            }
                            else if (strstatus == gd.me.dMNG_INS_StageB_Status.Aborted)
                            {
                                m_log._Write("$$$ Scheduler_INS_StageB() Pause. Step[{0}], Abort[Scheduler_INS_StageB]", nstep);

                                nstep = 0;

                                m_io._Set(gi.me.dLOT_Control, gd.me.dLOT_Control.Pause);
                            }
                            break;

                        case 200:
                            strstatus = m_io._Get(gi.me.dMNG_INS_StageB_Status);
                            if (strstatus == gd.me.dMNG_INS_StageB_Status.Idle)
                            {
                                // TODO : 싸이클 넣기 STAGEA도 각각 다 넣어야 함
                                // UPDATE CAN INFO JUDGE 
                                nstep = 0;
                            }
                            else if (strstatus == gd.me.dMNG_INS_StageB_Status.Aborted)
                            {
                                m_log._Write("$$$ Scheduler_INS_StageB() Pause. Step[{0}], Abort[Scheduler_INS_StageB]", nstep);

                                nstep = 0;

                                m_io._Set(gi.me.dLOT_Control, gd.me.dLOT_Control.Pause);
                            }
                            break;

                    }
                }
                catch (Exception ex)
                {
                    xUtility_Ex_Log._Write(m_log, ex, "$$$ Scheduler_INS_StageB() Fail");
                    Thread.Sleep(1000);
                }
            }
        }


        private int             Check_Interlock(bool bLot_Control_IO_Check = false)
        {
            try
            {
                if (bLot_Control_IO_Check == true)
                {
                    if (m_io._Equal(gi.me.dLOT_Control, gd.me.dLOT_Control.End) > 0 ||
                        m_io._Equal(gi.me.dSYS_Mode, gd.me.dSYS_Mode.Auto) < 0) return -1;
                    if (ptLOT_CONTROL == teLOT_CONTROL.PAUSE ||
                        m_io._Equal(gi.me.dLOT_Control, gd.me.dLOT_Control.Pause) > 0) return 0;
                }
                else
                {
                    if (ptLOT_CONTROL == teLOT_CONTROL.END ||
                        m_io._Equal(gi.me.dSYS_Mode, gd.me.dSYS_Mode.Auto) < 0) return -1;
                    if (ptLOT_CONTROL == teLOT_CONTROL.PAUSE ||
                        m_io._Equal(gi.me.dLOT_Control, gd.me.dLOT_Control.Pause) > 0) return 0;
                }
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "Scheduler.Check_Interlock({0}) Fail", bLot_Control_IO_Check);

                return -1;
            }

            return 1;
        }


        private int             Inspection_Use_Read()
        {
            int nstep = 0;
            string strbcruse;

            try
            {
                uint unseq_no_opening_radiusa = 0, unseq_no_opening_radiusb = 0, unseq_no_telecentric = 0, unseq_no_3d_line_scan = 0;
                strbcruse = m_io._Get(gi.me.dCFG_SCH_BCR_Scan);

                while (true)
                {
                    switch (nstep)
                    {
                        case 0:
                            xCommon.m_tsrecipe.strname                  = m_io._Get(gi.me.sLOT_Recipe);
                            xCommon.m_tsrecipe.bskip_opening_radiusa    = m_io._Equal(gi.me.dCFG_SCH_Recipe_OpeningRadiusA_Use,    gd.me.dCFG_SCH_Recipe_OpeningRadiusA_Use.Disable) > 0 ?    true : false;
                            xCommon.m_tsrecipe.bskip_opening_radiusb    = m_io._Equal(gi.me.dCFG_SCH_Recipe_OpeningRadiusB_Use,    gd.me.dCFG_SCH_Recipe_OpeningRadiusB_Use.Disable) > 0 ? true : false;
                            xCommon.m_tsrecipe.bskip_telecentric        = m_io._Equal(gi.me.dCFG_SCH_Recipe_Telecentric_Use,       gd.me.dCFG_SCH_Recipe_Telecentric_Use.Disable) > 0 ?   true : false;
                            xCommon.m_tsrecipe.bskip_3d_line_scan       = m_io._Equal(gi.me.dCFG_SCH_Recipe_3D_Line_Scan_Use,      gd.me.dCFG_SCH_Recipe_3D_Line_Scan_Use.Disable) > 0 ? true : false;
                            
                            nstep += 10;

                            break;
                        case 10:
                            if (xCommon.ptSYSTEM_OPERATION_MODE != xCommon.teOPERATION_MODE.MANUAL)
                            {
                                if (xCommon.m_tsrecipe.bskip_opening_radiusa != true) unseq_no_opening_radiusa = xInspection.Send_Recipe(xCommon.m_tsrecipe.strname, xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSA1, strbcruse);
                                if (xCommon.m_tsrecipe.bskip_opening_radiusb != true) unseq_no_opening_radiusb = xInspection.Send_Recipe(xCommon.m_tsrecipe.strname, xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSB1, strbcruse);
                                if (xCommon.m_tsrecipe.bskip_telecentric     != true) unseq_no_telecentric     = xInspection.Send_Recipe(xCommon.m_tsrecipe.strname, xInspection_Data.teINSPECTION_MODULE.TELECENTRIC1,    strbcruse);
                                if (xCommon.m_tsrecipe.bskip_3d_line_scan    != true) unseq_no_3d_line_scan    = xInspection.Send_Recipe(xCommon.m_tsrecipe.strname, xInspection_Data.teINSPECTION_MODULE.TD_SCAN1, strbcruse);
                            }

                            m_xtime._Set_Start(m_io._Get_Analog_Integer(gi.me.aCFG_SCH_Inspection_Recipe_Ack_Timeout) * 1000);

                            nstep += 10;

                            break;
                        case 20:
                            if (unseq_no_opening_radiusa == 0   || xInspection.Check_Receip_Ack_Complete(xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSA1, unseq_no_opening_radiusa) > 0 &&
                                unseq_no_opening_radiusb == 0   || xInspection.Check_Receip_Ack_Complete(xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSB1, unseq_no_opening_radiusb) > 0 &&
                                unseq_no_telecentric == 0       || xInspection.Check_Receip_Ack_Complete(xInspection_Data.teINSPECTION_MODULE.TELECENTRIC1,     unseq_no_telecentric) > 0 &&
                                unseq_no_3d_line_scan == 0      || xInspection.Check_Receip_Ack_Complete(xInspection_Data.teINSPECTION_MODULE.TD_SCAN1,    unseq_no_3d_line_scan) > 0)
                            {
                                nstep += xDefine.tsSEQ_STEP.OK;
                            }
                            else if (m_xtime._Get_Time_Out() > 0)
                            {
                                nstep += xDefine.tsSEQ_STEP.NG;
                            }

                            break;
                    }

                    if (nstep >= xDefine.tsSEQ_STEP.END) break;

                    Thread.Sleep(ptSLEEP_SCH);
                }
            }
            catch (Exception ex)
            {
                xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "Scheduler.Inspection_Skip_Read() Fail");

                return -1;
            }

            return nstep >= xDefine.tsSEQ_STEP.OK ? 1 : -1;
        }

        private void            Scheduler_Recipe()
        {
            int ncount = 0;
            bool bchange_file = false;
            DateTime dtfile_write_time_info_old = DateTime.Now, dtfile_write_time_info_new = dtfile_write_time_info_old;
            string strrecipe_new = "", strrecipe_old = "", strpath_file = "";
            while (true)
            {
                Thread.Sleep(100);

                try
                {
                    strrecipe_new = m_io._Get(gi.me.sLOT_Recipe);

                    if (strrecipe_new == strrecipe_old)
                    {
                        ncount++;
                        bchange_file = false;
                        if (ncount >= 10)
                        {
                            ncount = 0;
                            if (string.IsNullOrWhiteSpace(strpath_file) != true)
                            {
                                if (m_xpath._Get_Directory_Last_Write_Time(strpath_file, out dtfile_write_time_info_new) > 0)
                                {
                                    if (dtfile_write_time_info_new.ToString("yyyyMMddHHmmss") != dtfile_write_time_info_old.ToString("yyyyMMddHHmmss")) bchange_file = true;
                                }
                                else throw new Exception("Recipe File Last_Write_Time Error");

                            }
                        }

                        if (bchange_file != true) continue;
                    }

                    m_log._Write("Scheduler_Recipe() Recipe File Change[{0}->{1}]", strrecipe_old, strrecipe_new);
                    strrecipe_old = strrecipe_new;

                    strpath_file = string.Format(".\\recipe\\{0}.rcp", strrecipe_old);


                    if (m_xpath._Is_File(strpath_file) > 0)
                    {
                        m_xpath._Get_Directory_Last_Write_Time(strpath_file, out dtfile_write_time_info_old);

                        xCommon.Set_Read_Recipe_Item(strpath_file);
                    }
                    else throw new Exception("Recipe File Is Not Exist");

                }
                catch (Exception ex)
                {
                    xUtility_Ex_Log._Write(m_log, ex, "Scheduler.Scheduler_Recipe() Fail");

                    m_alarm._Set_Post((int)xDefine.teALARM_NO.SCH_RECIPE_OPEN_ERROR, ex.Message);

                    Thread.Sleep(1000);
                }
            }

        }


    }
}
