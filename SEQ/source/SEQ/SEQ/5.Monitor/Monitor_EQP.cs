using System;
using System.Text;
using System.Collections.Generic;
using System.Threading;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using EF.Factory;
using EF.Utility;
using IO_INFO;
using EF.Computer;



namespace SEQ
{
	class Monitor_EQP : iSequence
	{
		private struct tsRECOVERY
		{
			public const UInt64 NONE					= 0x0000000000000000;
			public const UInt64 MODULE_ALL				= 0xFFFFFFFFFFFFFFFF;

            public const UInt64 MNG_INS_STAGEA          = 0x0000000000000001;
            public const UInt64 MNG_INS_STAGEB          = 0x0000000000000002;
            
        }

        private iIO m_io							= null;
		private iAlarm m_alarm						= null;
		private iCommon_Log m_log					= null;
        private xProcess_Control m_xprocess_control = new xProcess_Control();

        private int m_nalarm_count					= 0;
		private string m_stralarm_delimiter_heavy	= "";

        public override int _Object_Start(string strObject_Name, iFactory piFactory, iThread piThread, List<string> ltOption)
		{
			m_log		= piFactory._Get_Handle_Common_Log("sequence");

			try
			{
				m_log._Write("************************************************************ Monitor START ************************************************************");

				m_io	= piFactory._Get_Handle_IO();
				m_alarm	= piFactory._Get_Handle_Alarm();

				xCommon.Set_Start(piFactory);
                xInspection.Set_Start(piFactory);

                string stralarm_delimiter_light;
				m_alarm._Get_Both_Alarm_Delimiter_Char(out stralarm_delimiter_light, out m_stralarm_delimiter_heavy);


                piThread._Register(01, 1000);   // IO Monitoring
                piThread._Register(02, 1000);   // DB Connect Check 
                piThread._Register(03, 1000);   // Auto Log Out
                piThread._Register(04, 1000);   // Log File Delete
                piThread._Register(05, 1000);   // Alarm Position 
                piThread._Register(06, 1000);   // Signal Tower
                piThread._Register(07, 5000);   // DeadLock
                piThread._Register(08, 10000);  // Safety_Interlock                
                piThread._Register(09, 1000);   // Vision Interface Test
                piThread._Register(10, 5000);   // Thread_Vision_Parameter_Update
                

                

                m_alarm._Register_Event_Alarm_Change(OnAlarm_Change);
            }
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "Monitor._Object_Start({0}) Fail", strObject_Name);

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
				xUtility_Ex_Log._Write(m_log, ex, "Monitor._Object_End() Fail");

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
				xUtility_Ex_Log._Write(m_log, ex, "Monitor._Object_Version() Fail");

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
                    case 01: Thread_IO_DeviceNet();                 break;
                    case 02: Thread_DB_Connect_Check();             break;
                    case 03: Thread_Auto_Logout();                  break;
                    case 04: Thread_Log_File_Delete();              break;
                    case 05: Thread_Alarm_Position_Inform();        break;
                    case 06: Thread_Signal_Tower();                 break;
                    case 07: Thread_Deadlock_Check();               break;
                    case 08: Thread_Safety_Interlock();             break;
                    case 09: Thread_Vision_Interface_Test();        break;                    
                    case 10: Thread_Vision_Enable_Disable_Update(); break;
                    

                }
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "Monitor._Object_Async_Thread({0}) Fail", nThread_Number);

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
				xUtility_Ex_Log._Write(m_log, ex, "Monitor._Object_Main({0}) Fail", strMode);
			}

			return -1;
		}


        private void        Thread_IO_DeviceNet()
        {
            Thread.Sleep(5000);

            int nnode, nindex_motor_limit;
            string strlot_control, strnode_offline, strsvm_info = "";

            bool[] abcheck = new bool[xDefine.cSVM_COUNT];

            List<int> ltsvm_node_offline = new List<int>();

            while (true)
            {
                Thread.Sleep(100);

                try
                {
                    strlot_control = m_io._Get(gi.me.dLOT_Control);

                    Check_Alarm(gi.me.diIO_Main_Air_Check, gd.me.diIO_Main_Air_Check.Off, xDefine.teALARM_NO.MON_MAIN_AIR_PRESSURE_LOW, tsRECOVERY.MODULE_ALL);
                    
                    #region IO Module Offline
                    Check_Alarm(gi.me.dIO_Communication, gd.me.dIO_Communication.Offline, xDefine.teALARM_NO.MON_DEVICENET_OFFLINE, tsRECOVERY.MODULE_ALL, tsRECOVERY.MODULE_ALL);

                    strnode_offline = "";
                    for (nnode = 1; nnode < xDefine.cIO_COUNT; nnode++)
                    {
                        if (m_io._Equal(string.Format(gi.me.dIO_Node_Connection_XX, nnode), gd.me.dIO_Node_Connection_XX.Offline) > 0)
                        {
                            if (string.IsNullOrWhiteSpace(strnode_offline) != true) strnode_offline += ",";
                            strnode_offline += nnode.ToString();
                        }
                    }
                    if (string.IsNullOrWhiteSpace(strnode_offline) != true)
                    {
                        Call_Recovery(tsRECOVERY.MODULE_ALL);

                        if (m_alarm._Is_Alarm((int)xDefine.teALARM_NO.MON_DEVICENET_NODE_OFFLINE) < 0) m_alarm._Set_Post((int)xDefine.teALARM_NO.MON_DEVICENET_NODE_OFFLINE, "IO Module No : " + strnode_offline);
                    }
                    #endregion

                    #region Servo Motor Offline
                    strnode_offline = "";
                    ltsvm_node_offline.Clear();

                    for (nnode = 0; nnode < xDefine.cSVM_COUNT; nnode++) abcheck[nnode] = false;
                    for (nnode = 0; nnode < xDefine.cSVM_COUNT; nnode++)
                    {
                        if (m_io._Equal(string.Format(gi.me.dSVM_Node_Connection_X, nnode), gd.me.dSVM_Node_Connection_X.Offline) > 0)
                        {
                            if (string.IsNullOrWhiteSpace(strnode_offline) != true) strnode_offline += ",";
                            strnode_offline += nnode.ToString();

                            abcheck[nnode] = true;

                            if (ltsvm_node_offline.Contains(nnode) != true) ltsvm_node_offline.Add(nnode);
                        }
                    }

                    if (string.IsNullOrWhiteSpace(strnode_offline) != true)
                    {
                        SVM_Stop_Control(abcheck, xDefine.teALARM_NO.MON_SERVO_MOTOR_NODE_OFFLINE, strnode_offline);

                        foreach (int nsvm_node in ltsvm_node_offline)
                        {
                            if (m_io._Equal(string.Format(gi.me.diSVM_Home_X, nsvm_node), gd.me.diSVM_Home_X.Yes) > 0)
                            {
                                m_log._Write("*** Monitoring SVM_Stop_Control {0} AxmHomeSetResult OXFF", nsvm_node);
                                CAXM.AxmHomeSetResult(nsvm_node, 0xFF);
                            }
                        }

                    }
                    #endregion

                    #region Servo Motor Alarm 
                    strsvm_info = "";
                    for (nnode = 0; nnode < xDefine.cSVM_COUNT; nnode++) abcheck[nnode] = false;
                    for (nnode = 0; nnode < xDefine.cSVM_COUNT; nnode++)
                    {
                        if (m_io._Equal(string.Format(gi.me.diSVM_Alarm_X, nnode), gd.me.diSVM_Alarm_X.Alarm) > 0)
                        {
                            if (string.IsNullOrWhiteSpace(strsvm_info) != true) strsvm_info += ",";
                            {
                                strsvm_info += nnode.ToString();
                                abcheck[nnode] = true;
                            }
                        }
                    }
                    if (string.IsNullOrWhiteSpace(strsvm_info) != true) SVM_Stop_Control(abcheck, xDefine.teALARM_NO.MON_SVM_INTERNAL_ALARM_EXIST, "RTEX Motor No" + strsvm_info);
                    #endregion

                    #region Servo Motor Positive/Negative
                    for (nindex_motor_limit = 0; nindex_motor_limit <= 1; nindex_motor_limit++)
                    {
                        strsvm_info = "";
                        for (nnode = 0; nnode < xDefine.cSVM_COUNT; nnode++) abcheck[nnode] = false;
                        for (nnode = 0; nnode < xDefine.cSVM_COUNT; nnode++)
                        {
                            if (nindex_motor_limit == 0)
                            {
                                if (m_io._Equal(string.Format(gi.me.diSVM_Limit_Negative_X, nnode), gd.me.diSVM_Limit_Negative_X.Detect) < 0) continue;
                            }
                            else
                            {
                                if (m_io._Equal(string.Format(gi.me.diSVM_Limit_Positive_X, nnode), gd.me.diSVM_Limit_Positive_X.Detect) < 0) continue;
                            }

                            strsvm_info += nnode.ToString();

                            abcheck[nnode] = true;
                        }
                        if (string.IsNullOrWhiteSpace(strsvm_info) != true) SVM_Stop_Control(abcheck, nindex_motor_limit == 0 ? xDefine.teALARM_NO.MON_SVM_LIMIT_MINUS_DETECT : xDefine.teALARM_NO.MON_SVM_LIMIT_PLUS_DETECT, "Motor No : " + strsvm_info);
                    }
                    #endregion

                    #region HLG2 Sensor Status

                    Check_Alarm(gi.me.dmeasurement_Communication_long_a, gd.me.dmeasurement_Communication_long_a.Offline,
                                xDefine.teALARM_NO.MON_LONGA_SENSOR_OFFLINE, tsRECOVERY.MODULE_ALL);

                    Check_Alarm(gi.me.dmeasurement_Communication_long_b, gd.me.dmeasurement_Communication_long_b.Offline,
                                xDefine.teALARM_NO.MON_LONGB_SENSOR_OFFLINE, tsRECOVERY.MODULE_ALL);
                    
                    Check_Alarm(gi.me.dmeasurement_Communication_short_a, gd.me.dmeasurement_Communication_short_a.Offline,
                                xDefine.teALARM_NO.MON_SHORTA_SENSOR_OFFLINE, tsRECOVERY.MODULE_ALL);
                    
                    Check_Alarm(gi.me.dmeasurement_Communication_short_b, gd.me.dmeasurement_Communication_short_b.Offline,
                                xDefine.teALARM_NO.MON_SHORTB_SENSOR_OFFLINE, tsRECOVERY.MODULE_ALL);
                    #endregion





                }
                catch (Exception ex)
                {
                    xUtility_Ex_Log._Write(m_log, ex, "Monitor.Thread_IO_DeviceNet() Fail");
                }
            }
        }

        private void        Thread_Safety_Interlock()
        {
            Thread.Sleep(5000);

            bool[] abcheck = new bool[xDefine.cSVM_COUNT];

            List<int> ltsvm_node_offline = new List<int>();

            bool bdoor_emo_popup_show = false, bdoor_emo_popup_show_old = false;
            bool bdoor_lock = false;

            while (true)
            {
                Thread.Sleep(100);

                try
                {
                    #region MC
                    Check_Alarm(gi.me.diIO_Servo_Motor_EMG_NotDetect, gd.me.diIO_Servo_Motor_EMG_NotDetect.Off, xDefine.teALARM_NO.MON_SERVO_MC_OFF_STATUS, tsRECOVERY.MODULE_ALL, tsRECOVERY.MODULE_ALL);
                    #endregion 

                    bdoor_emo_popup_show = false;

                    for (int nindex = 1; nindex <= 2; nindex++)
                    {
                        if (m_alarm._Is_Alarm((int)xDefine.teALARM_NO.MON_MC_OFF_STATUS) < 0)
                        {
                            if (Check_Alarm(string.Format(gi.me.diIO_MC_On_1, nindex), gd.me.diIO_MC_On_1.Off, xDefine.teALARM_NO.MON_MC_OFF_STATUS, tsRECOVERY.MODULE_ALL) > 0) bdoor_emo_popup_show = true;
                        }

                    }


                    for (int nindex = 1; nindex <= xDefine.cIO_EMO_COUNT; nindex++)
                    {
                        if (m_alarm._Is_Alarm((int)xDefine.teALARM_NO.MON_EMS) < 0)
                        {
                            if (Check_Alarm(string.Format(gi.me.diIO_EMO_XX, nindex), gd.me.diIO_EMO_XX.On, xDefine.teALARM_NO.MON_EMS, tsRECOVERY.MODULE_ALL) > 0) bdoor_emo_popup_show = true;
                        }

                    }

                    if (m_io._Equal(gi.me.dOEM_Door_Interlock, gd.me.dOEM_Door_Interlock.Enable) > 0)
                    {
                        for (int nindex = 1; nindex <= xDefine.cIO_DOOR_COUNT; nindex++)
                        {
                            if (m_alarm._Is_Alarm((int)xDefine.teALARM_NO.MON_DOOR_OPEN) < 0)
                            {
                                if (Check_Alarm(string.Format(gi.me.diIO_Main_Door_Open_XX, nindex), gd.me.diIO_Main_Door_Open_XX.On, xDefine.teALARM_NO.MON_DOOR_OPEN, tsRECOVERY.MODULE_ALL) > 0)
                                {
                                    Check_Alarm(gi.me.dSVM_Control_Lock, gd.me.dSVM_Control_Lock.Yes, xDefine.teALARM_NO.MON_SERVO_MOTOR_LOCK, tsRECOVERY.MODULE_ALL); // 2022.12.13 CSJ SVM Lock Alarm Add

                                    bdoor_emo_popup_show = true;
                                }
                            }
                        }

                        for (int nindex = 1; nindex <= xDefine.cIO_DOOR_COUNT; nindex++)
                        {
                            if (m_io._Equal(string.Format(gi.me.diIO_Main_Door_Lock_XX, nindex), gd.me.diIO_Main_Door_Lock_XX.Off) > 0)
                            {
                                bdoor_lock = true;
                                break;
                            }
                        }

                    }
                    else
                    {
                        Check_Alarm(gi.me.dSVM_Control_Lock, gd.me.dSVM_Control_Lock.Yes, xDefine.teALARM_NO.MON_SERVO_MOTOR_LOCK, tsRECOVERY.MODULE_ALL); // 2022.12.13 CSJ SVM Lock Alarm Add
                    }

                    if (bdoor_emo_popup_show == true || bdoor_lock == true)
                    {                     	
                        m_io._Set(gi.me.doIO_Safety_Key_Control_Enable, gd.me.doIO_Safety_Key_Control_Enable.Off);
                    }
                    else
                    {
                        m_io._Set(gi.me.doIO_Safety_Key_Control_Enable, gd.me.doIO_Safety_Key_Control_Enable.On);
                    }

                    if (bdoor_emo_popup_show == true)
                    {
                        if (bdoor_emo_popup_show != bdoor_emo_popup_show_old)
                        {
                            bdoor_emo_popup_show_old = bdoor_emo_popup_show;
                            m_io._Set(gi.me.dMON_Popup_Door_Show, gd.me.dMON_Popup_Door_Show.Show);
                        }
                    }
                    else
                    {
                        bdoor_emo_popup_show_old = false;
                    }
                }
                catch (Exception ex)
                {
                    xUtility_Ex_Log._Write(m_log, ex, "Monitor.Thread_IO_DeviceNet() Fail");
                }
            }
        }

        private void        Thread_DB_Connect_Check()
        {
            Thread.Sleep(8000);

            iAlarm.tsINFO tsalarm_info;

            while (true)
            {
                Thread.Sleep(3000);

                try
                {
                    if (m_io._Equal(gi.me.dOEM_DB_Connect_Interlock, gd.me.dOEM_DB_Connect_Interlock.Disable) < 0)
                    {
                        if (xDB.Ping() < 0)
                        {
                            m_alarm._Get_Info((int)xDefine.teALARM_NO.SCH_DB_DISCONNECT, out tsalarm_info);
                            if (tsRECOVERY.MODULE_ALL > 0)
                            {
                                switch (tsalarm_info.strtype)
                                {
                                    case iAlarm.cALARM_TYPE_BOTH:
                                        if (m_io._Equal(tsalarm_info.strboth_confirm_io, m_stralarm_delimiter_heavy) > 0) Call_Recovery(tsRECOVERY.MODULE_ALL);

                                        break;
                                    case iAlarm.cALARM_TYPE_HEAVY:
                                        Call_Recovery(tsRECOVERY.MODULE_ALL);

                                        break;
                                }
                            }

                            if (m_alarm._Is_Alarm((int)xDefine.teALARM_NO.SCH_DB_DISCONNECT) < 0) m_alarm._Set_Post((int)xDefine.teALARM_NO.SCH_DB_DISCONNECT);
                        }
                    }
                }
                catch (Exception ex)
                {
                    xUtility_Ex_Log._Write(m_log, ex, "Monitor.Thread_DB_Connect_Check() Fail");
                }
            }
        }

        private void        Thread_Auto_Logout()
        {
            string strlot_control = "";
            List<int> ltheavy = new List<int>();
            List<int> ltlight = new List<int>();
            List<string> ltsvm_move_position = new List<string>();
            xUtility_Time xtime_auto_logout = new xUtility_Time();
            xUtility_Time xtime_deadlock = new xUtility_Time();
            xUtility_Time xtime_rc_cst_ld = new xUtility_Time();
            xUtility_Time xtime_rc_cst_ud = new xUtility_Time();
            int nstep_auto_logout = 0;
            Point ptcursor = Cursor.Position;

            while (true)
            {
                Thread.Sleep(1000);

                try
                {
                    strlot_control = m_io._Get(gi.me.dLOT_Control);

                    m_alarm._Get_Post_List(out ltheavy, out ltlight);


                    if (m_io._Equal(gi.me.dMON_Auto_Logout_Execute, gd.me.dMON_Auto_Logout_Execute.No) > 0) continue;

                    #region Auto Logout
                    if (m_io._Equal(gi.me.sMON_Auto_Logout_User_Name, "") > 0) nstep_auto_logout = 0;
                    else
                    {
                        switch (nstep_auto_logout)
                        {
                            case 0:
                                xtime_auto_logout._Set_Start(m_io._Get_Analog_Integer(gi.me.aMON_Auto_Logout_Time) * 60 * 1000);

                                ptcursor = Cursor.Position;

                                nstep_auto_logout += 10;

                                break;
                            case 10:
                                if (ptcursor == Cursor.Position)
                                {
                                    if (xtime_auto_logout._Get_Time_Out() > 0)
                                    {
                                        m_io._Set(gi.me.dMON_Auto_Logout_Execute, gd.me.dMON_Auto_Logout_Execute.Yes);

                                        nstep_auto_logout = 0;
                                    }
                                }
                                else nstep_auto_logout = 0;

                                break;
                        }
                    }
                    #endregion
                }
                catch (Exception ex)
                {
                    xUtility_Ex_Log._Write(m_log, ex, "Monitor.Thread_Auto_Logout() Fail");
                }
            }
        }

        private void        Thread_Deadlock_Check()
        {
            string strlot_control = "";
            List<int> ltheavy = new List<int>();
            List<int> ltlight = new List<int>();
            List<string> ltsvm_move_position = new List<string>();
            xUtility_Time xtime_auto_logout = new xUtility_Time();
            xUtility_Time xtime_deadlock = new xUtility_Time();
            xUtility_Time xtime_rc_cst_ld = new xUtility_Time();
            xUtility_Time xtime_rc_cst_ud = new xUtility_Time();
            int nstep_deadlock = 0, nsvm_no = 0;
            Point ptcursor = Cursor.Position;

            while (true)
            {
                Thread.Sleep(1000);

                try
                {
                    strlot_control = m_io._Get(gi.me.dLOT_Control);

                    #region SYSTEM DEADLOCK
                    if (xCommon.ptCAN_EXIST_ALL == true &&
                       (strlot_control == gd.me.dLOT_Control.Start ||
                        strlot_control == gd.me.dLOT_Control.LotEnd) &&
                        m_io._Equal(gi.me.dSYS_Mode, gd.me.dSYS_Mode.Auto) > 0)
                    {
                        if (strlot_control == gd.me.dLOT_Control.Start)
                        {
                            if (xCommon.ptCAN_EXIST_ALL != true )
                            {
                                nstep_deadlock = 0;
                            }
                        }

                        switch (nstep_deadlock)
                        {
                            case 0:
                                if (m_alarm._Is_Alarm((int)xDefine.teALARM_NO.SCH_DEADLOCK_OCCUR) < 0)
                                {
                                    ltsvm_move_position.Clear();
                                    for (nsvm_no = 0; nsvm_no < xDefine.cSVM_COUNT; nsvm_no++) ltsvm_move_position.Add(m_io._Get(string.Format(gi.me.aSEQ_SVM_Move_Position_X, nsvm_no)));

                                    xtime_deadlock._Set_Start(m_io._Get_Analog_Integer(gi.me.aCFG_SCH_Deadlock_Check_Time) * 1000);

                                    nstep_deadlock += 10;
                                }

                                break;
                            case 10:
                                for (nsvm_no = 0; nsvm_no < xDefine.cSVM_COUNT; nsvm_no++)
                                {
                                    if (m_io._Equal(string.Format(gi.me.aSEQ_SVM_Move_Position_X, nsvm_no), ltsvm_move_position[nsvm_no]) < 0)
                                    {
                                        nstep_deadlock = 0;

                                        break;
                                    }
                                }

                                if (nstep_deadlock == 10 &&
                                    xtime_deadlock._Get_Time_Out() > 0)
                                {
                                    m_alarm._Set_Post((int)xDefine.teALARM_NO.SCH_DEADLOCK_OCCUR);

                                    m_log._Write("＠＠＠＠＠＠＠＠＠＠ DEADLOCK OCCUR  ＠＠＠＠＠＠＠＠＠＠");

                                    nstep_deadlock = 0;
                                }

                                break;
                        }
                    }
                    else nstep_deadlock = 0;
                    #endregion
                }
                catch (Exception ex)
                {
                    xUtility_Ex_Log._Write(m_log, ex, "Monitor.Thread_Deadlock_Check() Fail");
                }
            }
        }

        private void        Thread_Log_File_Delete()
        {
            string strconfig_file;
            xUtility_Path xpath = new xUtility_Path();
            xpath._Make_Path("file\\cfg\\log_file_delete.cfg", out strconfig_file);
            if (xpath._Is_File(strconfig_file) < 0) return;

            List<List<string>> ltmonitoring_image = new List<List<string>>();
            List<List<string>> ltmonitoring_item = new List<List<string>>();
            using (StreamReader sr = new StreamReader(strconfig_file, Encoding.Default))
            {
                string strget;
                List<string> ltsplit;
                xUtility_Split xsplit = new xUtility_Split();

                while ((strget = sr.ReadLine()) != null)
                {
                    if (xsplit._Set_Split(strget, ",", StringSplitOptions.RemoveEmptyEntries, out ltsplit) == 3)
                    {
                        if (ltsplit[0].Equals("INSPECTION_IMAGE", StringComparison.CurrentCultureIgnoreCase) == true) ltmonitoring_image.Add(ltsplit);
                        else ltmonitoring_item.Add(ltsplit);
                    }
                }
            }

            long lhdd_total, lhdd_free;
            int nday = 0, nstandard = 0;
            xUtility_Data_Confirm xdata_confirm = new xUtility_Data_Confirm();
            List<string> ltsort_db = new List<string>();
            Dictionary<string, string> dtdb_folder = new Dictionary<string, string>();
            EF.Computer.xPC_Device_Info xdevice = new EF.Computer.xPC_Device_Info();

            while (true)
            {
                Thread.Sleep(1000 * 60);

                try
                {
                    dtdb_folder.Clear();
                    foreach (List<string> ltitem in ltmonitoring_image)
                    {
                        if (xpath._Is_Directory(ltitem[2]) > 0)
                        {
                            xdevice._Get_HDD_Space(ltitem[2].Substring(0, 1), out lhdd_total, out lhdd_free);
                            if (lhdd_free > long.Parse(ltitem[1])) continue;

                            DirectoryInfo di = new DirectoryInfo(ltitem[2]);
                            foreach (DirectoryInfo di_recipe in di.GetDirectories())
                            {
                                foreach (DirectoryInfo di_year in di_recipe.GetDirectories())
                                {
                                    if (xdata_confirm._Is_Numeric_Integer(di_year.Name) < 0) continue;

                                    foreach (DirectoryInfo di_month in di_year.GetDirectories())
                                    {
                                        if (xdata_confirm._Is_Numeric_Integer(di_month.Name) < 0) continue;

                                        if (di_month.GetDirectories().Length == 0) xpath._Delete_Directory(di_month.FullName);
                                        else
                                        {
                                            foreach (DirectoryInfo di_day in di_month.GetDirectories())
                                            {
                                                if (xdata_confirm._Is_Numeric_Integer(di_day.Name) < 0) continue;

                                                dtdb_folder[string.Format("{0:0000}{1:00}{2:00}", int.Parse(di_year.Name), int.Parse(di_month.Name), int.Parse(di_day.Name))] = di_day.FullName;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }

                    if (dtdb_folder.Count > 0)
                    {
                        ltsort_db.Clear();
                        foreach (KeyValuePair<string, string> key_value in dtdb_folder) ltsort_db.Add(key_value.Key);

                        ltsort_db.Sort();

                        m_log._Write("Monitor.Thread_Log_File_Delete() Image : {0}", dtdb_folder[ltsort_db[0]]);
                        xpath._Delete_Directory(dtdb_folder[ltsort_db[0]]);

                        Thread.Sleep(1000 * 10);
                    }



                    if (nday == DateTime.Now.Day) continue;
                    nday = DateTime.Now.Day;

                    foreach (List<string> ltitem in ltmonitoring_item)
                    {
                        switch (ltitem[0].ToUpper())
                        {
                            case "DAY_CHANGE":
                                if (xpath._Is_Directory(ltitem[2]) > 0) xpath._Delete_Directory(ltitem[2]);

                                break;
                            case "FILE":
                                if (xpath._Is_Directory(ltitem[2]) > 0)
                                {
                                    nstandard = int.Parse(DateTime.Now.AddDays(-1 * int.Parse(ltitem[1])).ToString("yyyyMMdd"));
                                    DirectoryInfo di = new DirectoryInfo(ltitem[2]);
                                    foreach (FileInfo fi in di.GetFiles())
                                    {
                                        if (fi.Extension.Equals(".log", StringComparison.CurrentCultureIgnoreCase) == true)
                                        {
                                            if (fi.Name.Length >= 10 &&
                                                nstandard > int.Parse(fi.Name.Substring(0, 10).Replace("-", ""))) xpath._Delete_File(fi.FullName);
                                        }
                                    }
                                }

                                break;
                            case "FOLDER":
                                if (xpath._Is_Directory(ltitem[2]) > 0)
                                {
                                    nstandard = int.Parse(DateTime.Now.AddDays(-1 * int.Parse(ltitem[1])).ToString("yyyyMMdd"));
                                    DirectoryInfo di = new DirectoryInfo(ltitem[2]);
                                    foreach (DirectoryInfo di_sub in di.GetDirectories())
                                    {
                                        if (di_sub.Name.Length == 10 &&
                                            nstandard > int.Parse(di_sub.Name.Replace("-", ""))) xpath._Delete_Directory(di_sub.FullName);
                                    }
                                }

                                break;
                        }

                        Thread.Sleep(1000 * 10);
                    }
                }
                catch (Exception ex)
                {
                    xUtility_Ex_Log._Write(m_log, ex, "Monitor.Thread_Log_File_Delete() Fail");
                }
            }
        }

        private void        Thread_Signal_Tower()
        {
            Thread.Sleep(5000);

            List<int> ltheavy = new List<int>();
            List<int> ltlight = new List<int>();
            string strlot_control = "";

            while (true)
            {
                Thread.Sleep(500);

                try
                {
                    strlot_control = m_io._Get(gi.me.dLOT_Control);
                    m_alarm._Get_Post_List(out ltheavy, out ltlight);

                    #region Signal Tower

                    if (m_io._Equal(gi.me.dSYS_Mode, gd.me.dSYS_Mode.Auto) > 0)
                    {
                        if (strlot_control == gd.me.dLOT_Control.Start)
                        {
                            m_io._Set(gi.me.doIO_Signal_Tower_Green, gd.me.doIO_Signal_Tower_Green.On);
                        }
                        else
                        {
                            if (m_io._Equal(gi.me.doIO_Signal_Tower_Green, gd.me.doIO_Signal_Tower_Green.On) > 0)
                            {
                                m_io._Set(gi.me.doIO_Signal_Tower_Green, gd.me.doIO_Signal_Tower_Green.Off);
                            }
                            else
                            {
                                m_io._Set(gi.me.doIO_Signal_Tower_Green, gd.me.doIO_Signal_Tower_Green.On);
                            }
                        }

                        if (ltlight.Count > 0)
                        {
                            if (m_io._Equal(gi.me.doIO_Signal_Tower_Yellow, gd.me.doIO_Signal_Tower_Yellow.On) > 0)
                            {
                                m_io._Set(gi.me.doIO_Signal_Tower_Yellow, gd.me.doIO_Signal_Tower_Yellow.Off);
                            }
                            else
                            {
                                m_io._Set(gi.me.doIO_Signal_Tower_Yellow, gd.me.doIO_Signal_Tower_Yellow.On);
                            }
                        }
                        else
                        {
                            m_io._Set(gi.me.doIO_Signal_Tower_Yellow, gd.me.doIO_Signal_Tower_Yellow.Off);
                        }

                        if (ltheavy.Count > 0)
                        {
                            if (m_io._Equal(gi.me.doIO_Signal_Tower_Red, gd.me.doIO_Signal_Tower_Red.On) > 0)
                            {
                                m_io._Set(gi.me.doIO_Signal_Tower_Red, gd.me.doIO_Signal_Tower_Red.Off);
                            }
                            else
                            {
                                m_io._Set(gi.me.doIO_Signal_Tower_Red, gd.me.doIO_Signal_Tower_Red.On);
                            }
                        }
                        else
                        {
                            m_io._Set(gi.me.doIO_Signal_Tower_Red, gd.me.doIO_Signal_Tower_Red.Off);
                        }
                    }
                    else
                    {
                        m_io._Set(gi.me.doIO_Signal_Tower_Red, gd.me.doIO_Signal_Tower_Red.On);
                        m_io._Set(gi.me.doIO_Signal_Tower_Yellow, gd.me.doIO_Signal_Tower_Yellow.On);
                        m_io._Set(gi.me.doIO_Signal_Tower_Green, gd.me.doIO_Signal_Tower_Green.Off);
                    }



                    #endregion
                }
                catch (Exception ex)
                {
                    xUtility_Ex_Log._Write(m_log, ex, "Monitor.Thread_Signal_Tower() Fail");
                }
            }
        }

        #region vision interface
        private void        Thread_Vision_Interface_Test()
        {
            string strcmd;


            while (true)
            {
                Thread.Sleep(100);

                try
                {
                    if (m_io._Equal(gi.me.dOEM_Vision_Interface_Make_CAN_Info, gd.me.dOEM_Vision_Interface_Make_CAN_Info.Yes) > 0)
                    {
                        m_io._Set(gi.me.dOEM_Vision_Interface_Make_CAN_Info, gd.me.dOEM_Vision_Interface_Make_CAN_Info.No);

                        Make_Vision_Interface_Test_Data();
                    }

                    string strcan_info = "";

                    switch (m_io._Get(gi.me.dOEM_Vision_Interface_Make_Pos))
                    {
                        case gd.me.dOEM_Vision_Interface_Make_Pos.INS_StageA: strcan_info = m_io._Get(gi.me.sSCH_CAN_Info_INS_StageA); break;
                        case gd.me.dOEM_Vision_Interface_Make_Pos.INS_StageB: strcan_info = m_io._Get(gi.me.sSCH_CAN_Info_INS_StageB); break;
                    }

                    #region Openr_a
                    strcmd = m_io._Get(gi.me.dOEM_Vision_Interface_Opening_RadiusA);
                    if (strcmd != gd.me.dOEM_Vision_Interface_Opening_RadiusA.None)
                    {
                        m_io._Set(gi.me.dOEM_Vision_Interface_Opening_RadiusA, gd.me.dOEM_Vision_Interface_Opening_RadiusA.None);

                        switch (strcmd)
                        {
                            case gd.me.dOEM_Vision_Interface_Opening_RadiusA.HeartBeat: xInspection.Send_HeartBeat(xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSA1); break;
                            case gd.me.dOEM_Vision_Interface_Opening_RadiusA.Recipe:    xInspection.Send_Recipe(m_io._Get(gi.me.sOEM_Vision_Interface_Recipe), xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSA1, "No"); break;
                            case gd.me.dOEM_Vision_Interface_Opening_RadiusA.Grab:      xInspection.Send_Grab(xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSA1, strcan_info, 1, xInspection_Data.Data_Get_ID(strcan_info));                                
                                break;
                        }
                    }
                    #endregion

                    #region Openr_b
                    strcmd = m_io._Get(gi.me.dOEM_Vision_Interface_Opening_RadiusB);
                    if (strcmd != gd.me.dOEM_Vision_Interface_Opening_RadiusB.None)
                    {
                        m_io._Set(gi.me.dOEM_Vision_Interface_Opening_RadiusB, gd.me.dOEM_Vision_Interface_Opening_RadiusB.None);

                        switch (strcmd)
                        {
                            case gd.me.dOEM_Vision_Interface_Opening_RadiusB.HeartBeat: xInspection.Send_HeartBeat(xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSB1); break;
                            case gd.me.dOEM_Vision_Interface_Opening_RadiusB.Recipe:    xInspection.Send_Recipe(m_io._Get(gi.me.sOEM_Vision_Interface_Recipe), xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSB1, "No"); break;
                            case gd.me.dOEM_Vision_Interface_Opening_RadiusA.Grab:      xInspection.Send_Grab(xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSB1, strcan_info, 1, xInspection_Data.Data_Get_ID(strcan_info));
                                break;
                        }
                    }
                    #endregion

                    #region Telecentric
                    strcmd = m_io._Get(gi.me.dOEM_Vision_Interface_Telecentric);
                    if (strcmd != gd.me.dOEM_Vision_Interface_Telecentric.None)
                    {
                        m_io._Set(gi.me.dOEM_Vision_Interface_Telecentric, gd.me.dOEM_Vision_Interface_Telecentric.None);

                        switch (strcmd)
                        {
                            case gd.me.dOEM_Vision_Interface_Telecentric.HeartBeat: xInspection.Send_HeartBeat(xInspection_Data.teINSPECTION_MODULE.TELECENTRIC1); break;
                            case gd.me.dOEM_Vision_Interface_Telecentric.Recipe:    xInspection.Send_Recipe(m_io._Get(gi.me.sOEM_Vision_Interface_Recipe), xInspection_Data.teINSPECTION_MODULE.TELECENTRIC1, "No"); break;
                            case gd.me.dOEM_Vision_Interface_Opening_RadiusA.Grab:  xInspection.Send_Grab(xInspection_Data.teINSPECTION_MODULE.TELECENTRIC1, strcan_info, 1, xInspection_Data.Data_Get_ID(strcan_info));                               
                                break;
                        }
                    }
                    #endregion

                    #region 3D Line Scan
                    strcmd = m_io._Get(gi.me.dOEM_Vision_Interface_3D_Line_Scan);
                    if (strcmd != gd.me.dOEM_Vision_Interface_3D_Line_Scan.None)
                    {
                        m_io._Set(gi.me.dOEM_Vision_Interface_3D_Line_Scan, gd.me.dOEM_Vision_Interface_3D_Line_Scan.None);

                        switch (strcmd)
                        {
                            case gd.me.dOEM_Vision_Interface_3D_Line_Scan.HeartBeat: xInspection.Send_HeartBeat(xInspection_Data.teINSPECTION_MODULE.TD_SCAN1); break;
                            case gd.me.dOEM_Vision_Interface_3D_Line_Scan.Recipe:    xInspection.Send_Recipe(m_io._Get(gi.me.sOEM_Vision_Interface_Recipe), xInspection_Data.teINSPECTION_MODULE.TD_SCAN1, "No"); break;
                            case gd.me.dOEM_Vision_Interface_3D_Line_Scan.Grab:      xInspection.Send_Grab(xInspection_Data.teINSPECTION_MODULE.TD_SCAN1, strcan_info, 1, xInspection_Data.Data_Get_ID(strcan_info));

                                break;
                        }
                    }
                    #endregion

                    

                }
                catch (Exception ex)
                {
                    xUtility_Ex_Log._Write(m_log, ex, "Monitor.Thread_Vision_Interface_Test() Fail");
                }
            }
        }
        #endregion
        private void        Thread_Vision_Enable_Disable_Update()
        {

            while (true)
            {
                Thread.Sleep(1000);

                try
                {
                    if (m_io._Equal(gi.me.dLOT_Control, gd.me.dLOT_Control.End) > 0 ||
                       m_io._Equal(gi.me.dLOT_Control, gd.me.dLOT_Control.Pause) > 0)
                    {
                        xCommon.m_tsrecipe.bskip_opening_radiusa    = m_io._Equal(gi.me.dCFG_SCH_Recipe_OpeningRadiusA_Use,    gd.me.dCFG_SCH_Recipe_OpeningRadiusA_Use.Disable) > 0 ?    true : false;
                        xCommon.m_tsrecipe.bskip_opening_radiusb    = m_io._Equal(gi.me.dCFG_SCH_Recipe_OpeningRadiusB_Use,    gd.me.dCFG_SCH_Recipe_OpeningRadiusB_Use.Disable) > 0 ?    true : false;
                        xCommon.m_tsrecipe.bskip_telecentric        = m_io._Equal(gi.me.dCFG_SCH_Recipe_Telecentric_Use,       gd.me.dCFG_SCH_Recipe_Telecentric_Use.Disable)    > 0 ?    true : false;
                        xCommon.m_tsrecipe.bskip_3d_line_scan       = m_io._Equal(gi.me.dCFG_SCH_Recipe_3D_Line_Scan_Use,      gd.me.dCFG_SCH_Recipe_3D_Line_Scan_Use.Disable)   > 0 ?    true : false;

                        xInspection.Config_Parameter_Update();
                    }

                }
                catch (Exception ex)
                {
                    xUtility_Ex_Log._Write(m_log, ex, "Monitor.Thread_Vision_Parameter_Update() Fail");
                }
            }
        }
        

        private void        Thread_Alarm_Position_Inform()
        {
            try
            {
                List<int> ltheavy, ltlight;
                iAlarm.tsINFO tsalarm_info;

                while (true)
                {
                    Thread.Sleep(1000);

                    m_alarm._Get_Post_List(out ltheavy, out ltlight);

                    if (ltheavy.Count > 0)
                    {
                        for (int nindex = 0; nindex < ltheavy.Count; nindex++)
                        {
                            m_alarm._Get_Info(ltheavy[nindex], out tsalarm_info);
                            if (tsalarm_info.ltoption.Count > 0)
                            {
                                foreach (string strzone in tsalarm_info.ltoption)
                                {
                                    switch (strzone)
                                    {
                                        case xDefine.tsModule_List.INS_STAGEA:          m_io._Set(gi.me.dMON_Alarm_Occur_INS_StageA,         gd.me.dMON_Alarm_Occur_INS_StageA.Yes);            break;
                                        case xDefine.tsModule_List.INS_STAGEB:           m_io._Set(gi.me.dMON_Alarm_Occur_INS_StageB,          gd.me.dMON_Alarm_Occur_INS_StageB.Yes);          break;                                        
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "Monitor.Thread_Buzzer_Continue_Time() Fail");
            }
        }

        
        private void        Make_Vision_Interface_Test_Data()
        {
            try
            {
                DateTime dt = DateTime.Now;

                int ncan_id = m_io._Get_Analog_Integer(gi.me.aSCH_CAN_ID);

                string strinner_id_date_and_time = dt.ToString("yyyyMMddHHmmss");
                string strtrayid = m_io._Get(gi.me.sOEM_Vision_Interface_TrayID);
                string strrecipe = m_io._Get(gi.me.sOEM_Vision_Interface_Recipe);
                string strlotid = m_io._Get(gi.me.sOEM_Vision_Interface_LotID);

                int unit_no;
                List<string> ltid = new List<string>();
                List<xInspection_Data.tsDATA> ltinspection_data = new List<xInspection_Data.tsDATA>();


                List<string> ltlotid = new List<string>();
                for (int nindex = 0; nindex < xDefine.cCAN_HANDLING_COUNT_IN; nindex++)
                {
                    string strlotid_New = string.Format("TB_{0}", dt.ToString("yyyyMMdd"));

                    ltlotid.Add(strlotid_New);
                }
                m_io._Set(gi.me.sLOT_LotID, ltlotid[0]);

                string strtablename = string.Format("TB_{0}", dt.ToString("yyyyMMdd"));


                 for (int nindex = ncan_id; nindex < xDefine.cCAN_HANDLING_COUNT_IN; nindex++)
                 {
                    unit_no = nindex - ncan_id + 1;

                    xInspection_Data.tsDATA tsdata = new xInspection_Data.tsDATA();
                    tsdata.strtable     = strtablename;
                    tsdata.strcan_id    = (nindex + 1).ToString();

                    tsdata.strunique_id = string.Format("{0}_{1:000}", strinner_id_date_and_time, unit_no);
                    tsdata.strrecipe_id = strrecipe;
                    tsdata.strlot_id    = ltlotid[nindex];
                    tsdata.strtray_id   = strtrayid;
                    tsdata.strunit_no   = unit_no.ToString();
            
                    tsdata.nfinal_reason = 0;
                    tsdata.strfinal_type = "";
                    tsdata.strcell_id = "";

                    ltinspection_data.Add(tsdata);
                    ltid.Add(tsdata.strcan_id);
                 }

                for (int nindex = ncan_id; nindex < (ncan_id + xDefine.cCAN_HANDLING_COUNT_IN); nindex++)
                {
                    xInspection_Data.tsDATA tsdata = new xInspection_Data.tsDATA();
                    ltinspection_data.Add(tsdata);
                    ltid.Add("0");
                }

                switch (m_io._Get(gi.me.dOEM_Vision_Interface_Make_Pos))
                {
                    case gd.me.dOEM_Vision_Interface_Make_Pos.INS_StageA: m_io._Set_List(gi.me.sSCH_CAN_Info_INS_StageA, ltid); break;
                    case gd.me.dOEM_Vision_Interface_Make_Pos.INS_StageB: m_io._Set_List(gi.me.sSCH_CAN_Info_INS_StageB, ltid); break;                    
                }

                m_io._Set_List(gi.me.sSCH_CAN_Info_INS_StageA, ltid);
                
                xDB.Queue_Enqueue_Insert(strtablename, ltlotid, dt.ToString("yyyy-MM-dd HH:mm:ss"), ncan_id + 1, xDefine.cCAN_HANDLING_COUNT_IN, strinner_id_date_and_time, strtrayid, strrecipe, "Manual");

                xInspection_Data.Data_Insert(ltid, ltinspection_data);

                m_io._Set(gi.me.aSCH_CAN_ID, (ncan_id + xDefine.cCAN_HANDLING_COUNT_IN).ToString());
            }
            catch (Exception ex)
            {
                m_alarm._Set_Post((int)xDefine.teALARM_NO.SOFTWARE_EXCEPTION_OCCUR, "Monitor.Make_Vision_Interface_Test_Data()");

                xUtility_Ex_Log._Write(m_log, ex, "Monitor.Make_Vision_Interface_Test_Data() Fail");
            }
        }

        public void         OnAlarm_Change(int nAlarm_No, iAlarm.tsINFO tsAlarm_Info, bool bAlarm_Occur)
        {
            try
            {
                if (nAlarm_No < 0) return;

                if (bAlarm_Occur == true)
                {
                    m_nalarm_count++;

                    int nbuzzer_no = m_io._Get_Analog_Integer(gi.me.aCFG_SYS_Buzzer_Select);
                    if (nbuzzer_no > 0) m_io._Set(string.Format(gi.me.doIO_Buzzer_X, nbuzzer_no), gd.me.doIO_Buzzer_X.On);

                    string strlot_control = m_io._Get(gi.me.dLOT_Control);
                    if (tsAlarm_Info.tetype == iAlarm.teALARM_TYPE.HEAVY)
                    {
                        if (strlot_control == gd.me.dLOT_Control.Start ||
                            strlot_control == gd.me.dLOT_Control.LotEnd) m_io._Set(gi.me.dLOT_Control, gd.me.dLOT_Control.Pause);
                    }
                    else if (tsAlarm_Info.tetype == iAlarm.teALARM_TYPE.BOTH)
                    {
                        if (m_io._Equal(tsAlarm_Info.strboth_confirm_io, m_stralarm_delimiter_heavy) > 0)
                        {
                            if (strlot_control == gd.me.dLOT_Control.Start ||
                                strlot_control == gd.me.dLOT_Control.LotEnd) m_io._Set(gi.me.dLOT_Control, gd.me.dLOT_Control.Pause);
                        }
                    }
                }
                else
                {
                    m_nalarm_count--;

                    if (m_nalarm_count <= 0)
                    {
                        m_nalarm_count = 0;

                        m_io._Set(gi.me.doIO_Buzzer_1, gd.me.doIO_Buzzer_1.Off);
                        m_io._Set(gi.me.doIO_Buzzer_2, gd.me.doIO_Buzzer_2.Off);
                        m_io._Set(gi.me.doIO_Buzzer_3, gd.me.doIO_Buzzer_3.Off);
                    }
                }
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "Monitor.OnAlarm_Change({0}, {1}) Fail", nAlarm_No, bAlarm_Occur);
            }
        }

        private int         Check_Alarm(string strIO, string strValue, xDefine.teALARM_NO teAlarm_No, UInt64 unAutoRecovery = 0, UInt64 unMaintRecovery = 0, bool bCompare_Equal = true)
        {
            try
            {
                if (bCompare_Equal == true)
                {
                    if (m_io._Equal(strIO, strValue) < 0) return -1;
                }
                else
                {
                    if (m_io._Equal(strIO, strValue) > 0) return -1;
                }

                iAlarm.tsINFO tsalarm_info;
                int nalarm_no = (int)teAlarm_No;
                m_alarm._Get_Info(nalarm_no, out tsalarm_info);
                if (unAutoRecovery > 0 || unMaintRecovery > 0)
                {
                    switch (tsalarm_info.strtype)
                    {
                        case iAlarm.cALARM_TYPE_BOTH:
                            if (m_io._Equal(tsalarm_info.strboth_confirm_io, m_stralarm_delimiter_heavy) > 0)
                            {
                                if (m_io._Equal(gi.me.dSYS_Mode, gd.me.dSYS_Mode.Auto) > 0) Call_Recovery(unAutoRecovery);
                                else Call_Recovery(unMaintRecovery);
                            }

                            break;
                        case iAlarm.cALARM_TYPE_HEAVY:
                            if (m_io._Equal(gi.me.dSYS_Mode, gd.me.dSYS_Mode.Auto) > 0) Call_Recovery(unAutoRecovery);
                            else Call_Recovery(unMaintRecovery);

                            break;
                    }
                }

                if (m_alarm._Is_Alarm(nalarm_no) < 0) m_alarm._Set_Post(nalarm_no);

                return 1;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "Monitor.Check_Alarm() Fail");
            }

            return -1;
        }

        private void        Call_Recovery(UInt64 unRecovery)
        {
            try
            {
                if ((unRecovery & tsRECOVERY.MNG_INS_STAGEA) > 0)           xCommon.SEQ_Abort(gi.me.dMNG_INS_StageA_Status);
                if ((unRecovery & tsRECOVERY.MNG_INS_STAGEB) > 0)           xCommon.SEQ_Abort(gi.me.dMNG_INS_StageB_Status);                

            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "Monitor.Call_Recovery({0}) Fail", unRecovery);
            }
        }

        private void        SVM_Stop_Control(bool[] abSVM_Value, xDefine.teALARM_NO teAlarm_No, string strAlarm_Sub_Info)
        {
            try
            {
                if (abSVM_Value[00] == true || abSVM_Value[05] == true)
                {
                    Call_Recovery(tsRECOVERY.MNG_INS_STAGEA);
                    Call_Recovery(tsRECOVERY.MNG_INS_STAGEB);
                }
                
                if (teAlarm_No == xDefine.teALARM_NO.MON_SVM_INTERNAL_ALARM_EXIST)
                {
                    Thread.Sleep(50);

                   
                    if (abSVM_Value[00] == true || abSVM_Value[01] == true)
                    {
                        if (abSVM_Value[00] != true) m_io._Set(string.Format(gi.me.doSVM_Control_X, (int)xDefine.teAxis_NO.INS_Stage_X), gd.me.doSVM_Control_X.ServoOff);
                        if (abSVM_Value[01] != true) m_io._Set(string.Format(gi.me.doSVM_Control_X, (int)xDefine.teAxis_NO.INS_Stage_Z), gd.me.doSVM_Control_X.ServoOff);
                    }                    

                }

                if (m_alarm._Is_Alarm((int)teAlarm_No) < 0) m_alarm._Set_Post((int)teAlarm_No, strAlarm_Sub_Info);
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "Monitor.SVM_Stop_Control() Fail");
            }
        }


    }
}
