using System;
using System.Text;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using EF.Factory;
using EF.Utility;
using IO_INFO;
using System.Linq;



namespace SEQ
{
	class xCommon
	{
      
        public enum teOPERATION_MODE
        {
            NORMAL = 0,
            DRY_RUN,
            MANUAL,
        }

        public struct tsIV
		{
			public const string MAIN_DB									= "DB";
			public const string SUB_DB_QUEUE_SIZE						= "QUEUE_SIZE_DB";
            
            public const string MAIN_TACT								= "TACT";
            public const string SUB_TACT_INSPECTION_END_COUNT           = "INSPECTION_END_COUNT";
            public const string SUB_TACT_PICK_END_COUNT                 = "PICK_END_COUNT";
        }

        public struct tsRECIPE
        {
            public string strname;
            public bool bskip_opening_radiusa;
            public bool bskip_opening_radiusb;
            public bool bskip_telecentric;
            public bool bskip_3d_line_scan;
        }

        #region Recipe Control 
        public enum teMOTOR_TYPE
        {
            SERVO = 0,
            
        }

        public enum teVEL_SET_TYPE
        {
            SEPARATE = 0,
            GROUP,
        }

        public enum teRECIPE_SECTION
        {
            UNKNOWN = 0,
            BODY,
            MOTOR_POS,
            MOTOR_VEL,
        }

        public enum teRCP_MT_ITEM
        {
            MOTOR_NAME = 0,
            TYPE,
            MOTOR_NO,
            POS_NAME,
            POS_KEY,
            POS,

            MAX,
        }

        public enum teRCP_MT_VEL_ITEM
        {
            MOTOR_NAME = 0,
            TYPE,
            MOTOR_NO,
            VEL_NAME,
            VEL_KEY,
            VEL,
            ACC,
            DEC,

            MAX,
        }

        public struct tsVEL
        {
            public double dvel;
            public double dacc;
            public double ddec;

            public tsVEL(double dVel, double dAcc, double dDec)
            {
                dvel = dVel;
                dacc = dAcc;
                ddec = dDec;
            }

            public tsVEL Set(double dVel, double dAcc, double dDec)
            {
                dvel = dVel;
                dacc = dAcc;
                ddec = dDec;

                return this;
            }

            public tsVEL Clear()
            {
                dvel = 0;
                dacc = 0;
                ddec = 0;

                return this;
            }
        }

        public struct tsMOTOR
        {
            public teMOTOR_TYPE motor_type;
            public string strmotor_no;

            public ConcurrentDictionary<string, double> dtpos;
            public ConcurrentDictionary<string, tsVEL> dtvel;


        }
        public struct tsRecipe_Body
        {
            public const string INSPECTION_OPENING_RADIUS_A  = "Inspection_Open_RA";
            public const string INSPECTION_OPENING_RADIUS_B  = "Inspection_Open_RB";
            public const string INSPECTION_TELECENTRIC       = "Inspection_Telecentric";
            public const string INSPECTION_3D_LINE_SCAN      = "Inspection_3D_Scan";
            

        }


        public static ConcurrentDictionary<string, string> m_dtbody = new ConcurrentDictionary<string, string>();
        public static ConcurrentDictionary<string, tsMOTOR> m_dtmotor_axis = new ConcurrentDictionary<string, tsMOTOR>();  // 축 이름으로 Pos,Vel 모든 정보 획득
        public static ConcurrentDictionary<string, double> m_dtmotor_pos_key = new ConcurrentDictionary<string, double>();   // Motor_Pos 이름으로 Pos 정보만 획득
        public static ConcurrentDictionary<string, tsVEL> m_dtmotor_vel_key = new ConcurrentDictionary<string, tsVEL>();    // Motor_Vel 이름으로 Vel 정보만 획득  

        private const string cRECIPE_FILE_DATA_SPLIT_CHAR = "@";
        #endregion

        private static iIO m_io								= null;
        private static iAlarm m_alarm						= null;
        private static iCommon_Log m_log					= null;
        private static xUtility_Path m_xpath				= new xUtility_Path();
        private static xUtility_Split m_xsplit				= new xUtility_Split();
        public static iCommon_Log m_log_error               = null;
        public static tsRECIPE m_tsrecipe                   = new tsRECIPE();

        public static object m_lock_pc = new object();
        public static object m_lock_yield_final = new object();
        public static object m_lock_inspection_count = new object();

        public static object m_lock_judge                   = new object();
        private static object m_lock						= new object();

        private static teOPERATION_MODE m_teoperation_mode	= teOPERATION_MODE.MANUAL;
        
        internal static Mutex m_mutex_reason = null;

        private static bool m_bcan_exist_all = false;

        public static           teOPERATION_MODE ptSYSTEM_OPERATION_MODE
        {
            get
            {
                lock (m_lock)
                {
                    return m_teoperation_mode;
                }
            }
            set
            {
                lock (m_lock)
                {
                    m_teoperation_mode = value;
                }
            }
        }
                        
        public static bool      ptCAN_EXIST_ALL
        {
            get
            {
                lock (m_lock)
                {
                    return m_bcan_exist_all;
                }
            }
            set
            {
                lock (m_lock)
                {
                    m_bcan_exist_all = value;
                }
            }
        }



        public static int       Set_Start(iFactory piFactory)
        {
            try
            {
                if (m_io == null)
                {
                    m_mutex_reason  = new Mutex(false, "MUTEX_TITLE_REASON");

                    m_io            = piFactory._Get_Handle_IO();
                    m_alarm         = piFactory._Get_Handle_Alarm();
                    m_log           = piFactory._Get_Handle_Common_Log("sequence");
                    m_log_error     = piFactory._Get_Handle_Common_Log("error");

                    m_tsrecipe.bskip_opening_radiusa    = false;
                    m_tsrecipe.bskip_opening_radiusb    = false;
                    m_tsrecipe.bskip_telecentric        = false;
                    m_tsrecipe.bskip_3d_line_scan       = false;
                }
            }
            catch (Exception ex)
            {
                xUtility_Ex_Console._Write(ex, "xCommon.Set_Start() Fail");
            }

            return -1;
        }

        public static int       Check_Condition(string strIO, string strValue, string strAdd_Msg, ref string strError_Msg, bool bEqual = true)
        {
            try
            {
                if (bEqual == true)
                {
                    if (m_io._Equal(strIO, strValue) > 0)
                    {
                        if (string.IsNullOrWhiteSpace(strError_Msg) != true) strError_Msg += ", ";
                        strError_Msg += strAdd_Msg;
                    }
                }
                else
                {
                    if (m_io._Equal(strIO, strValue) < 0)
                    {
                        if (string.IsNullOrWhiteSpace(strError_Msg) != true) strError_Msg += ", ";
                        strError_Msg += strAdd_Msg;
                    }
                }
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Check_Condition({0}, {1}, {2}, {3}, {4}) Fail", strIO, strValue, strAdd_Msg, strError_Msg, bEqual);

                return -1;
            }

            return 1;
        }

        public static int       Check_Condition(string strIO, string strValue, int nCheck_Count, string strAdd_Msg, ref string strError_Msg, bool bEqual = true)
        {
            try
            {
                int ncheck = 0;

                while (true)
                {
                    Thread.Sleep(10);

                    if (bEqual == true)
                    {
                        if (m_io._Equal(strIO, strValue) > 0)
                        {
                            if (ncheck < nCheck_Count)
                            {
                                ncheck++;

                                continue;
                            }

                            if (string.IsNullOrWhiteSpace(strError_Msg) != true) strError_Msg += ", ";
                            strError_Msg += strAdd_Msg;
                        }
                    }
                    else
                    {
                        if (m_io._Equal(strIO, strValue) < 0)
                        {
                            if (ncheck < nCheck_Count)
                            {
                                ncheck++;

                                continue;
                            }

                            if (string.IsNullOrWhiteSpace(strError_Msg) != true) strError_Msg += ", ";
                            strError_Msg += strAdd_Msg;
                        }
                    }

                    break;
                }

            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Check_Condition({0}, {1}, {2}, {3}, {4}) Fail", strIO, strValue, strAdd_Msg, strError_Msg, bEqual);

                return -1;
            }

            return 1;
        }

        public static int       Check_Condition(List<string> ltIO, List<string> ltValue, string strAdd_Msg, ref string strError_Msg, bool bEqual = true)
        {
            try
            {
                if (bEqual == true)
                {
                    for (int nindex = 0; nindex < ltIO.Count; nindex++)
                    {
                        if (m_io._Equal(ltIO[nindex], ltValue[nindex]) > 0)
                        {
                            if (string.IsNullOrWhiteSpace(strError_Msg) != true) strError_Msg += ", ";
                            strError_Msg += strAdd_Msg;

                            break;
                        }
                    }
                }
                else
                {
                    for (int nindex = 0; nindex < ltIO.Count; nindex++)
                    {
                        if (m_io._Equal(ltIO[nindex], ltValue[nindex]) < 0)
                        {
                            if (string.IsNullOrWhiteSpace(strError_Msg) != true) strError_Msg += ", ";
                            strError_Msg += strAdd_Msg;

                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Check_Condition({0}, {1}, {2}, {3}, {4}) Fail", ltIO.Count, ltValue.Count, strAdd_Msg, strError_Msg, bEqual);

                return -1;
            }

            return 1;
        }

        public static int       Check_Condition(string strAdd_Msg, ref string strError_Msg)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(strError_Msg) != true) strError_Msg += ", ";
                strError_Msg += strAdd_Msg;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Check_Condition({0}, {1}) Fail", strAdd_Msg, strError_Msg);

                return -1;
            }

            return 1;
        }
        
        public static int       SEQ_Run(string strIO_Name_Status, string strIO_Name_Mode, string strIO_Value_Mode)
        {
            try
            {
                m_io._Set(strIO_Name_Mode, strIO_Value_Mode);
                m_io._Set(strIO_Name_Status, "Run");
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.SEQ_Run({0}, {1}, {2}) Fail", strIO_Name_Status, strIO_Name_Mode, strIO_Value_Mode);

                return -1;
            }

            return 1;
        }

        public static int       SEQ_Abort(string strIO_Name_Status, bool bCheck_Abort = false)
        {
            try
            {
                m_io._Set_Equal_Change(strIO_Name_Status, "Run", "Abort");

                if (bCheck_Abort == true)
                {
                    while (m_io._Equal(strIO_Name_Status, "Abort") > 0) Thread.Sleep(10);
                }
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.SEQ_Abort({0}, {1}) Fail", strIO_Name_Status, bCheck_Abort);

                return -1;
            }

            return 1;
        }

        public static int       Check_Status_Run(string strIO_Name_Status)
        {
            try
            {
                if (m_io._Equal(strIO_Name_Status, "Run") > 0) return 1;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Check_Status_Run({0}) Fail", strIO_Name_Status);
            }

            return -1;
        }

        public static int       Check_Status_Run(string strIO_Name_Status, string strIO_Name_Mode, string strIO_Value_Mode)
        {
            try
            {
                if (m_io._Equal(strIO_Name_Status, "Run") > 0 &&
                    m_io._Equal(strIO_Name_Mode, strIO_Value_Mode) > 0) return 1;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Check_Status_Run({0}, {1}, {2}) Fail", strIO_Name_Status, strIO_Name_Mode, strIO_Value_Mode);
            }

            return -1;
        }

        public static int       Check_Status_Idle_Aborted(string strIO_Name_Status)
        {
            try
            {
                string strstatus = m_io._Get(strIO_Name_Status);
                if (strstatus == "Idle" ||
                    strstatus == "Aborted") return 1;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Check_Status_Idle_Aborted({0}) Fail", strIO_Name_Status);
            }

            return -1;
        }

        public static int       Check_Status_Idle(string strIO_Name_Status)
        {
            try
            {
                if (m_io._Equal(strIO_Name_Status, "Idle") > 0) return 1;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Check_Status_Idle({0}) Fail", strIO_Name_Status);
            }

            return -1;
        }

        public static int       CAN_All_Exist(string strIO)
        {
            try
            {
                int nlist_size = m_io._Get_List_Size(strIO);
                List<string> ltcan_info = m_io._Get_List(strIO);

                if (nlist_size == (xDefine.cCAN_HANDLING_COUNT_IN * 2))
                {
                    for (int nindex = 0; nindex < xDefine.cCAN_HANDLING_COUNT_IN; nindex++)
                    {
                        if (int.Parse(ltcan_info[nindex]) < 1) return -1;
                    }
                }
                else if (nlist_size == (xDefine.cCAN_HANDLING_COUNT_OUT * 2))
                {
                    for (int nindex = 0; nindex < xDefine.cCAN_HANDLING_COUNT_OUT; nindex++)
                    {
                        if (int.Parse(ltcan_info[nindex]) < 1) return -1;
                    }
                }
                else
                {
                    foreach (string strcan_info in ltcan_info)
                    {
                        if (int.Parse(strcan_info) < 1) return -1;
                    }
                }
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.CAN_All_Exist({0}) Fail", strIO);

                return -1;
            }

            return 1;
        }

        /*public static int       CAN_Exist(string strIO)
        {
            try
            {
                int nlist_size = m_io._Get_List_Size(strIO);
                List<string> ltcan_info = m_io._Get_List(strIO);

                if (nlist_size == (xDefine.cCAN_HANDLING_COUNT_IN * 2))
                {
                    for (int nindex = 0; nindex < xDefine.cCAN_HANDLING_COUNT_IN; nindex++)
                    {
                        if (int.Parse(ltcan_info[nindex]) > 0) return 1;
                    }
                }
                else if (nlist_size == (xDefine.cCAN_HANDLING_COUNT_OUT * 2))
                {
                    for (int nindex = 0; nindex < xDefine.cCAN_HANDLING_COUNT_OUT; nindex++)
                    {
                        if (int.Parse(ltcan_info[nindex]) > 0) return 1;
                    }
                }
                else
                {
                    foreach (string strcan_info in ltcan_info)
                    {
                        if (int.Parse(strcan_info) > 0) return 1;
                    }
                }
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.CAN_Exist({0}) Fail", strIO);
            }

            return -1;
        }*/

        public static int CAN_Exist(string strIO)
        {
            try
            {
                string strcan_info = m_io._Get(strIO);

                if(string.IsNullOrWhiteSpace(strcan_info))
                {

                    return -1;
                }
                else
                {
                    if (int.Parse(strcan_info) > 0) return 1;
                }

            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.CAN_Exist({0}) Fail", strIO);
            }

            return -1;
        }

        public static int       CAN_Exist(List<string> ltCAN_Info)
        {
            try
            {
                if (ltCAN_Info.Count == (xDefine.cCAN_HANDLING_COUNT_IN * 2))
                {
                    for (int nindex = 0; nindex < xDefine.cCAN_HANDLING_COUNT_IN; nindex++)
                    {
                        if (int.Parse(ltCAN_Info[nindex]) > 0) return 1;
                    }
                }
                else if (ltCAN_Info.Count == (xDefine.cCAN_HANDLING_COUNT_OUT * 2))
                {
                    for (int nindex = 0; nindex < xDefine.cCAN_HANDLING_COUNT_OUT; nindex++)
                    {
                        if (int.Parse(ltCAN_Info[nindex]) > 0) return 1;
                    }
                }
                else
                {
                    foreach (string strcan_info in ltCAN_Info)
                    {
                        if (int.Parse(strcan_info) > 0) return 1;
                    }
                }
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.CAN_Exist({0}) Fail", ltCAN_Info.Count);
            }

            return -1;
        }

        public static int       CAN_Exist_Count(string strIO, out int nCount)
        {
            nCount = 0;

            try
            {
                int nlist_size = m_io._Get_List_Size(strIO);
                List<string> ltcan_info = m_io._Get_List(strIO);
                if (nlist_size == (xDefine.cCAN_HANDLING_COUNT_IN * 2))
                {
                    for (int nindex = 0; nindex < xDefine.cCAN_HANDLING_COUNT_IN; nindex++)
                    {
                        if (int.Parse(ltcan_info[nindex]) > 0) nCount++;
                    }
                }
                else if (nlist_size == (xDefine.cCAN_HANDLING_COUNT_OUT * 2))
                {
                    for (int nindex = 0; nindex < xDefine.cCAN_HANDLING_COUNT_OUT; nindex++)
                    {
                        if (int.Parse(ltcan_info[nindex]) > 0) nCount++;
                    }
                }
                else
                {
                    foreach (string strcan_info in ltcan_info)
                    {
                        if (int.Parse(strcan_info) > 0) nCount++;
                    }
                }
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.CAN_Exist_Count({0}) Fail", strIO);

                return -1;
            }

            return nCount > 0 ? 1 : -1;
        }

        public static int       CAN_Exist_Position(string strIO, out int nCAN_Exist_No)
        {
            nCAN_Exist_No = 0;

            try
            {
                int nlist_size = m_io._Get_List_Size(strIO);
                List<string> ltcan_info = m_io._Get_List(strIO);

                if (nlist_size == (xDefine.cCAN_HANDLING_COUNT_IN * 2))
                {
                    for (int nindex = 0; nindex < xDefine.cCAN_HANDLING_COUNT_IN; nindex++)
                    {
                        if (int.Parse(ltcan_info[nindex]) > 0)
                        {
                            nCAN_Exist_No = nindex;

                            return 1;
                        }
                    }
                }
                else if (nlist_size == (xDefine.cCAN_HANDLING_COUNT_OUT * 2))
                {
                    for (int nindex = 0; nindex < xDefine.cCAN_HANDLING_COUNT_OUT; nindex++)
                    {
                        if (int.Parse(ltcan_info[nindex]) > 0)
                        {
                            nCAN_Exist_No = nindex;

                            return 1;
                        }
                    }
                }
                else
                {
                    for (int nindex = 0; nindex < nlist_size; nindex++)
                    {
                        if (int.Parse(ltcan_info[nindex]) > 0)
                        {
                            nCAN_Exist_No = nindex;

                            return 1;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.CAN_Exist_Position({0}) Fail", strIO);
            }

            return -1;
        }

        public static int       CAN_Exist_CST_Position(string strIO, out int nrow, out int ncol)
        {
            nrow = 0;
            ncol = 0;

            try
            {
                int nlist_size = m_io._Get_List_Size(strIO);
                List<string> ltcan_info = m_io._Get_List(strIO);

                for (int nindex = 0; nindex < nlist_size; nindex++)
                {
                    if (int.Parse(ltcan_info[nindex]) > 0)
                    {
                        nrow = (nindex) / 12 + 1;
                        ncol = (nindex) % 12 + 1;

                             if (ncol == 2 || ncol == 3 || ncol == 4)       ncol = 1;
                        else if (ncol == 6 || ncol == 7 || ncol == 8)       ncol = 5;
                        else if (ncol == 10 || ncol == 11 || ncol == 12)    ncol = 9;

                        return 1;
                    }
                }
                
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.CAN_Exist_Position({0}) Fail", strIO);
            }

            return -1;
        }

        public static int       CAN_OK_Exist(string strIO)
        {
            try
            {
                int nlist_size = m_io._Get_List_Size(strIO);
                List<string> ltcan_info = m_io._Get_List(strIO);
                if (nlist_size == (xDefine.cCAN_HANDLING_COUNT_IN * 2))
                {
                    for (int nindex = 0; nindex < xDefine.cCAN_HANDLING_COUNT_IN; nindex++)
                    {
                        if (int.Parse(ltcan_info[nindex]) > 0 &&
                            int.Parse(ltcan_info[nindex + xDefine.cCAN_HANDLING_COUNT_IN]) == 0) return 1;
                    }
                }
                else if (nlist_size == (xDefine.cCAN_HANDLING_COUNT_OUT * 2))
                {
                    for (int nindex = 0; nindex < xDefine.cCAN_HANDLING_COUNT_OUT; nindex++)
                    {
                        if (int.Parse(ltcan_info[nindex]) > 0 &&
                            int.Parse(ltcan_info[nindex + xDefine.cCAN_HANDLING_COUNT_OUT]) == 0) return 1;
                    }
                }
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.CAN_OK_Exist({0}) Fail", strIO);
            }

            return -1;
        }

        public static int       CAN_OK_Exist(List<string> ltCAN_Info)
        {
            try
            {
                if (ltCAN_Info.Count == (xDefine.cCAN_HANDLING_COUNT_IN * 2))
                {
                    for (int nindex = 0; nindex < xDefine.cCAN_HANDLING_COUNT_IN; nindex++)
                    {
                        if (int.Parse(ltCAN_Info[nindex]) > 0 &&
                            int.Parse(ltCAN_Info[nindex + xDefine.cCAN_HANDLING_COUNT_IN]) == 0) return 1;
                    }
                }
                else if (ltCAN_Info.Count == (xDefine.cCAN_HANDLING_COUNT_OUT * 2))
                {
                    for (int nindex = 0; nindex < xDefine.cCAN_HANDLING_COUNT_OUT; nindex++)
                    {
                        if (int.Parse(ltCAN_Info[nindex]) > 0 &&
                            int.Parse(ltCAN_Info[nindex + xDefine.cCAN_HANDLING_COUNT_OUT]) == 0) return 1;
                    }
                }
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.CAN_OK_Exist({0}) Fail", ltCAN_Info.Count);
            }

            return 1;
        }

        public static int       CAN_Not_Exist_In_System()
        {
            try
            {
                if (xCommon.CAN_Exist(gi.me.sSCH_CAN_Info_INS_StageA) < 0 &&
                    xCommon.CAN_Exist(gi.me.sSCH_CAN_Info_INS_StageB) < 0)
                {
                    return 1;
                }
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.CAN_OK_Exist() Fail"); ;
            }
            return -1;
        }

        public static int       CAN_ID_Exist_in_System_high(out int nmax, out int nmin)
        {
            nmax = 99999;
            nmin = 0;
            try
            {
                List<int> ltcan_info_system_count = new List<int>();
                List<string> ltcan_info_name = new List<string>();

                ltcan_info_name.Add(gi.me.sSCH_CAN_Info_INS_StageA);

                foreach (string strname in ltcan_info_name)
                {
                    List<string> ltcan_info = m_io._Get_List(strname);

                    for (int nindex = 0; nindex < xDefine.cCAN_HANDLING_COUNT_IN; nindex++)
                    {
                        if (int.Parse(ltcan_info[nindex]) > 0)
                        {
                            ltcan_info_system_count.Add(int.Parse(ltcan_info[nindex]));
                        }
                    }
                }
                if (ltcan_info_system_count.Count() > 0)
                {
                    int ncan_id = m_io._Get_Analog_Integer(gi.me.aSCH_CAN_ID);

                    nmax = ltcan_info_system_count.Max();
                    nmin = ltcan_info_system_count.Min();

                    if (nmax < ncan_id)
                    {
                        nmax = ncan_id;
                    }
                    return 1;
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.CAN_OK_Exist() Fail"); ;
            }

            return -1;

        }




        public static int       CAN_Not_Exist_Position_Tray(string strIO, out int nCAN_Exist_No, out int nTray_Row)
        {
            nCAN_Exist_No = -1;
            nTray_Row = -1;

            try
            {
                int nlist_size = m_io._Get_List_Size(strIO);
                List<string> ltcan_info = m_io._Get_List(strIO);

                for (int nindex = 0; nindex < (nlist_size / 2); nindex++)
                {
                    if (int.Parse(ltcan_info[nindex]) <= 0)
                    {
                        nCAN_Exist_No = nindex;
                        nTray_Row = (nindex / 6) + 1;
                        return 1;
                    }
                }

            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.CAN_Not_Exist_Position({0}) Fail", strIO);
            }

            return -1;
        }

        public static int       CAN_Not_Exist_Tray(string strIO)
        {
            try
            {
                int nlist_size = m_io._Get_List_Size(strIO);
                List<string> ltcan_info = m_io._Get_List(strIO);

                for (int nindex = 0; nindex < (nlist_size / 2); nindex++)
                {
                    if (int.Parse(ltcan_info[nindex]) <= 0)
                    {
                        return 1;
                    }
                }

            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.CAN_Not_Exist_Position({0}) Fail", strIO);
            }

            return -1;
        }

        public static int       CAN_NG_Exist(string strIO)
        {
            try
            {
                int nlist_size = m_io._Get_List_Size(strIO);
                List<string> ltcan_info = m_io._Get_List(strIO);

                if (nlist_size == (xDefine.cCAN_HANDLING_COUNT_IN * 2))
                {
                    for (int nindex = 0; nindex < xDefine.cCAN_HANDLING_COUNT_IN; nindex++)
                    {
                        if (int.Parse(ltcan_info[nindex]) > 0 &&
                            int.Parse(ltcan_info[nindex + xDefine.cCAN_HANDLING_COUNT_IN]) > 0) return 1;
                    }
                }
                else if (nlist_size == (xDefine.cCAN_HANDLING_COUNT_OUT * 2))
                {
                    for (int nindex = 0; nindex < xDefine.cCAN_HANDLING_COUNT_OUT; nindex++)
                    {
                        if (int.Parse(ltcan_info[nindex]) > 0 &&
                            int.Parse(ltcan_info[nindex + xDefine.cCAN_HANDLING_COUNT_OUT]) > 0) return 1;
                    }
                }               
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.CAN_NG_Exist({0}) Fail", strIO);
                return -1;
            }

            return -1;
        }



        public static int       Current_Position_Wait(string strIO)
        {
            try
            {
                if (m_io._Equal(strIO, "Wait") > 0) return 1;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Current_Position_Wait({0}) Fail", strIO);
            }

            return -1;
        }     

        public static int       Current_Position_Wait_TargetStandBy(string strIO)
        {
            try
            {
                string strposition = m_io._Get(strIO);
                if (strposition == "Wait" ||
                    strposition == "TargetStandBy") return 1;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Current_Position_Wait_TargetStandBy({0}) Fail", strIO);
            }

            return -1;
        }

        public static int       Current_Position_Wait_SourceStandBy(string strIO)
        {
            try
            {
                string strposition = m_io._Get(strIO);
                if (strposition == "Wait" ||
                    strposition == "SourceStandBy") return 1;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Current_Position_Wait_TargetStandBy({0}) Fail", strIO);
            }

            return -1;
        }

        public static int       Current_Position_Wait_Up(string strIO)
        {
            try
            {
                string strposition = m_io._Get(strIO);
                if (strposition == "Wait" ||
                    strposition == "Up") return 1;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Current_Position_Wait_Up({0}) Fail", strIO);
            }

            return -1;
        }

        public static int       Current_Position_Wait_Target(string strIO)
        {
            try
            {
                string strposition = m_io._Get(strIO);
                if (strposition == "Wait" ||
                    strposition == "Target") return 1;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Current_Position_Wait_Target({0}) Fail", strIO);
            }

            return -1;
        }

        public static int       Current_Position_Source(string strIO)
        {
            try
            {
                if (m_io._Equal(strIO, "Source") > 0) return 1;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Current_Position_Source({0}) Fail", strIO);
            }

            return -1;
        }

        public static int       Current_Position_Target(string strIO)
        {
            try
            {
                if (m_io._Equal(strIO, "Target") > 0) return 1;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Current_Position_Target({0}) Fail", strIO);
            }

            return -1;
        }

        public static int       Current_Position_Load(string strIO)
        {
            try
            {
                if (m_io._Equal(strIO, "Load") > 0) return 1;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Current_Position_Source({0}) Fail", strIO);
            }

            return -1;
        }

        public static int       Current_Position_Unload(string strIO)
        {
            try
            {
                if (m_io._Equal(strIO, "Unload") > 0) return 1;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Current_Position_Target({0}) Fail", strIO);
            }

            return -1;
        }

        public static int       Current_Position_Unknown(string strIO)
        {
            try
            {
                if (m_io._Equal(strIO, "Unknown") > 0) return 1;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Current_Position_Unknown({0}) Fail", strIO);
            }

            return -1;
        }

        public static int       Current_Position_Wait_Unknown(string strIO)
        {
            try
            {
                string strposition = m_io._Get(strIO);
                if (strposition == "Wait" ||
                    strposition == "Unknown") return 1;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Current_Position_Wait_Unknown({0}) Fail", strIO);
            }

            return -1;
        }

        public static int       Current_Position_Home_Unknown(string strIO)
        {
            try
            {
                string strposition = m_io._Get(strIO);
                if (strposition == "Home" ||
                    strposition == "Unknown") return 1;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Current_Position_Home_Unknown({0}) Fail", strIO);
            }

            return -1;
        }

        public static int       Current_Position_Source_Unknown(string strIO)
        {
            try
            {
                string strposition = m_io._Get(strIO);
                if (strposition == "Source" ||
                    strposition == "Unknown") return 1;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Current_Position_Source_Unknown({0}) Fail", strIO);
            }

            return -1;
        }

        public static int       Current_Position_Source_Wait_Unknown(string strIO)
        {
            try
            {
                string strposition = m_io._Get(strIO);
                if (strposition == "Source" ||
                    strposition == "Wait" ||
                    strposition == "Unknown") return 1;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Current_Position_Source_Wait_Unknown({0}) Fail", strIO);
            }

            return -1;
        }

        public static int       Current_Position_Source_Wait(string strIO)
        {
            try
            {
                string strposition = m_io._Get(strIO);
                if (strposition == "Source" ||
                    strposition == "Wait") return 1;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Current_Position_Source_Wait({0}) Fail", strIO);
            }

            return -1;
        }

        public static int       Current_Position_Target_Unknown(string strIO)
        {
            try
            {
                string strposition = m_io._Get(strIO);
                if (strposition == "Target" ||
                    strposition == "Unknown") return 1;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Current_Position_Target_Unknown({0}) Fail", strIO);
            }

            return -1;
        }

        public static int       Current_Position_BWD(string strIO)
        {
            try
            {
                string strposition = m_io._Get(strIO);
                if (strposition == "BWD" ) return 1;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Current_Position_BWD({0}) Fail", strIO);
            }

            return -1;
        }

        public static int       Current_Position_TargetNGBox(string strIO)
        {
            try
            {
                if (m_io._Equal(strIO, "TargetNGBox") > 0) return 1;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Current_Position_TargetNGBox({0}) Fail", strIO);
            }

            return -1;
        }

        public static int       Current_Position_TargetNGBox_Unknown(string strIO)
        {
            try
            {
                string strposition = m_io._Get(strIO);
                if (strposition == "TargetNGBox" ||
                    strposition == "Unknown") return 1;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Current_Position_TargetNGBox_Unknown({0}) Fail", strIO);
            }

            return -1;
        }

        public static int       Current_Position_TargetTray(string strIO)
        {
            try
            {
                if (m_io._Equal(strIO, "TargetTray") > 0) return 1;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Current_Position_TargetTray({0}) Fail", strIO);
            }

            return -1;
        }

        public static int       Current_Position_TargetTray_Unknown(string strIO)
        {
            try
            {
                string strposition = m_io._Get(strIO);
                if (strposition == "TargetTray" ||
                    strposition == "Unknown") return 1;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Current_Position_TargetTray_Unknown({0}) Fail", strIO);
            }

            return -1;
        }

        public static int       Current_Position_Wait_TargetTrayStandBy(string strIO)
        {
            try
            {
                string strposition = m_io._Get(strIO);
                if (strposition == "Wait" ||
                    strposition == "TargetTrayStandBy") return 1;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Current_Position_Wait_TargetTrayStandBy({0}) Fail", strIO);
            }

            return -1;
        }




        public static int       Current_Position_TrayLoad_Unknown(string strIO)
        {
            try
            {
                string strposition = m_io._Get(strIO);
                if (strposition == "TrayLoad" ||
                    strposition == "Unknown") return 1;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Current_Position_TrayLoad_Unknown({0}) Fail", strIO);
            }

            return -1;
        }

        public static int       Current_Position_Wait_TrayIn(string strIO)
        {
            try
            {
                string strposition = m_io._Get(strIO);
                if (strposition == "Wait" ||
                    strposition == "TrayIn") return 1;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Current_Position_Wait_TrayIn({0}) Fail", strIO);
            }

            return -1;
        }

        public static int       Current_Position_TrayLoad(string strIO)
        {
            try
            {
                string strposition = m_io._Get(strIO);
                if (strposition == "TrayLoad") return 1;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Current_Position_TrayLoad({0}) Fail", strIO);
            }

            return -1;
        }

        public static int       Current_Position_TrayWait(string strIO)
        {
            try
            {
                string strposition = m_io._Get(strIO);
                if (strposition == "TrayWait") return 1;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Current_Position_TrayWait({0}) Fail", strIO);
            }

            return -1;
        }



        public static int       Check_SCH_Run()
        {
            try
            {
                if (m_io._Equal(gi.me.dSYS_Mode, gd.me.dSYS_Mode.Maint) > 0) return -1;

                string strlot_control = m_io._Get(gi.me.dLOT_Control);
                if (strlot_control == gd.me.dLOT_Control.Start ||
					strlot_control == gd.me.dLOT_Control.LotEnd)	return 1;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Check_SCH_Run() Fail");
            }

            return -1;
        }

        public static int       Update_CAN_Info_Judge(string strupdatedbio)
        {
            try
            {
                lock (m_lock_judge)
                {
                    int nindex, nfinal_judge;
                    bool bchange_exist = false;
                    List<string> ltcan_info = new List<string>();          

                    ltcan_info = m_io._Get_List(strupdatedbio);
                    if (CAN_Exist(ltcan_info) < 0)
                    {
                        return 1;
                    }

                    bchange_exist = false;
                    for (nindex = 0; nindex < xDefine.cCAN_HANDLING_COUNT_IN; nindex++)
                    {
                        if (int.Parse(ltcan_info[nindex]) > 0)
                        {
                            nfinal_judge = xInspection_Data.Data_Get_Final_Judge(ltcan_info[nindex]);
                            if (int.Parse(ltcan_info[nindex + xDefine.cCAN_HANDLING_COUNT_IN]) != nfinal_judge)
                            {
                                bchange_exist = true;
                                ltcan_info[nindex + xDefine.cCAN_HANDLING_COUNT_IN] = nfinal_judge.ToString();
                            }
                        }
                    }

                    if (bchange_exist == true)
                    {
                        m_io._Set_List(strupdatedbio, ltcan_info);
                    }
                } 
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Update_CAN_Info_Judge({0}) Fail", strupdatedbio);

                return -1;
            }

            return 1;
        }


        public static int       Set_Read_Recipe_Item(string strfile)
        {
            try
            {
                m_log._Write("*** Set_Read_Recipe_Item Start ***");

                using (StreamReader sr = new StreamReader(strfile, Encoding.Default))
                {
                    teRECIPE_SECTION tesection = teRECIPE_SECTION.BODY;
                    string strget;

                    List<string> ltsplit;

                    m_dtbody.Clear();
                    m_dtmotor_axis.Clear();
                    m_dtmotor_pos_key.Clear();
                    m_dtmotor_vel_key.Clear();

                    bool bmotor_add = m_dtmotor_axis.Count == 0;

                    foreach (var motor in m_dtmotor_axis)
                    {
                        foreach (var pos in motor.Value.dtpos)
                        {
                            motor.Value.dtpos[pos.Key] = motor.Value.dtpos[pos.Key];
                        }

                        foreach (var vel in motor.Value.dtvel)
                        {
                            motor.Value.dtvel[vel.Key] = motor.Value.dtvel[vel.Key].Clear();
                        }
                    }

                    m_log._Write("*** Set_Read_Recipe_Item : Internal DB Clear ***");

                    while ((strget = sr.ReadLine()) != null)
                    {
                        m_log._Write("*** Set_Read_Recipe_Item : {0} ***", strget);

                        if (strget.Length < 1) continue;

                        if (strget.Contains("[Body]") == true) { tesection = teRECIPE_SECTION.BODY; continue; }
                        else if (strget.Contains("[MotorPos]") == true) { tesection = teRECIPE_SECTION.MOTOR_POS; continue; }
                        else if (strget.Contains("[MotorVel]") == true) { tesection = teRECIPE_SECTION.MOTOR_VEL; continue; }

                        switch (tesection)
                        {
                            case teRECIPE_SECTION.BODY:
                                {
                                    if (m_xsplit._Set_Split(strget.Trim(), cRECIPE_FILE_DATA_SPLIT_CHAR, StringSplitOptions.RemoveEmptyEntries, out ltsplit) != 2) throw new Exception(string.Format("Recipe file body read text : {0}\nSyntax error", strget));

                                    m_dtbody[ltsplit[0].Trim()] = ltsplit[1].Trim();
                                }
                                break;

                            case teRECIPE_SECTION.MOTOR_POS:
                                {
                                    if (m_xsplit._Set_Split(strget.Trim(), cRECIPE_FILE_DATA_SPLIT_CHAR, StringSplitOptions.RemoveEmptyEntries, out ltsplit) < (int)teRCP_MT_ITEM.MAX) throw new Exception(string.Format("Recipe file motor read text : {0}\nSyntax error", strget));

                                    tsMOTOR tsmotor;

                                    string strmotor_name = ltsplit[(int)teRCP_MT_ITEM.MOTOR_NAME].Trim();
                                    string strpos_name = ltsplit[(int)teRCP_MT_ITEM.POS_NAME].Trim();

                                    if (m_dtmotor_axis.ContainsKey(ltsplit[(int)teRCP_MT_ITEM.MOTOR_NAME]) == false)
                                    {
                                        if (bmotor_add == false) continue;

                                        tsmotor = new tsMOTOR();
                                        tsmotor.dtpos = new ConcurrentDictionary<string, double>();
                                        tsmotor.dtvel = new ConcurrentDictionary<string, tsVEL>();
                                    }
                                    else
                                    {
                                        if (bmotor_add == false && m_dtmotor_axis[strmotor_name].dtpos.ContainsKey(strpos_name) == false) continue;

                                        tsmotor = m_dtmotor_axis[strmotor_name];
                                    }

                                    tsmotor.motor_type  = teMOTOR_TYPE.SERVO;
                                    tsmotor.strmotor_no = ltsplit[(int)teRCP_MT_ITEM.MOTOR_NO].Trim();

                                    tsmotor.dtpos[strpos_name] = double.Parse(ltsplit[(int)teRCP_MT_ITEM.POS]);
                                    m_dtmotor_axis[strmotor_name] = tsmotor;

                                    m_dtmotor_pos_key[ltsplit[(int)teRCP_MT_ITEM.POS_KEY].Trim()] = double.Parse(ltsplit[(int)teRCP_MT_ITEM.POS]);
                                }
                                break;
                            case teRECIPE_SECTION.MOTOR_VEL:
                                {
                                    if (m_xsplit._Set_Split(strget.Trim(), cRECIPE_FILE_DATA_SPLIT_CHAR, StringSplitOptions.RemoveEmptyEntries, out ltsplit) < (int)teRCP_MT_VEL_ITEM.MAX)
                                    {
                                        throw new Exception(string.Format("Recipe file read text : {0}\nSyntax error", strget));
                                    }

                                    tsMOTOR tsmotor;
                                    string strmotor_name = ltsplit[(int)teRCP_MT_VEL_ITEM.MOTOR_NAME].Trim();
                                    string strvel_name = ltsplit[(int)teRCP_MT_VEL_ITEM.VEL_NAME].Trim();

                                    if (m_dtmotor_axis.ContainsKey(ltsplit[(int)teRCP_MT_VEL_ITEM.MOTOR_NAME]) == false)
                                    {
                                        if (bmotor_add == false) continue;

                                        tsmotor = new tsMOTOR();
                                        tsmotor.dtpos = new ConcurrentDictionary<string, double>();
                                        tsmotor.dtvel = new ConcurrentDictionary<string, tsVEL>();
                                    }
                                    else
                                    {
                                        if (bmotor_add == false && m_dtmotor_axis[strmotor_name].dtvel.ContainsKey(strvel_name) == false) continue;

                                        tsmotor = m_dtmotor_axis[strmotor_name];
                                    }

                                    tsmotor.motor_type  = teMOTOR_TYPE.SERVO;
                                    tsmotor.strmotor_no = ltsplit[(int)teRCP_MT_VEL_ITEM.MOTOR_NO].Trim();

                                    tsVEL vel = new tsVEL(double.Parse(ltsplit[(int)teRCP_MT_VEL_ITEM.VEL]),
                                                                       double.Parse(ltsplit[(int)teRCP_MT_VEL_ITEM.ACC]),
                                                                       double.Parse(ltsplit[(int)teRCP_MT_VEL_ITEM.DEC]));

                                    tsmotor.dtvel[strvel_name] = vel;
                                    m_dtmotor_axis[strmotor_name] = tsmotor;

                                    m_dtmotor_vel_key[ltsplit[(int)teRCP_MT_VEL_ITEM.VEL_KEY].Trim()] = vel;
                                }
                                break;
                            default: m_alarm._Set_Post((int)xDefine.teALARM_NO.SCH_RECIPE_OPEN_ERROR, "Recipe Item Systax Error"); break;
                        }
                    }
                }

                Set_Recipe_Update();

                return 1;

            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Set_Read_Recipe_Item() Fail");

                m_alarm._Set_Post((int)xDefine.teALARM_NO.SCH_RECIPE_OPEN_ERROR, ex.Message);

                return -1;
            }
        }

        public static void      Set_Recipe_Update()
        {
            try
            {
                m_log._Write("*** Set_Recipe_Update Start ***");

                //BODY
                m_io._Set(gi.me.dCFG_SCH_Recipe_OpeningRadiusA_Use,     m_dtbody[tsRecipe_Body.INSPECTION_OPENING_RADIUS_A]);
                m_io._Set(gi.me.dCFG_SCH_Recipe_OpeningRadiusB_Use,     m_dtbody[tsRecipe_Body.INSPECTION_OPENING_RADIUS_B]);
                m_io._Set(gi.me.dCFG_SCH_Recipe_Telecentric_Use,        m_dtbody[tsRecipe_Body.INSPECTION_TELECENTRIC]);
                m_io._Set(gi.me.dCFG_SCH_Recipe_3D_Line_Scan_Use,       m_dtbody[tsRecipe_Body.INSPECTION_3D_LINE_SCAN]);                
                
                
                tsMOTOR ts_sv_motor_x = new tsMOTOR();   // Servo                
                tsMOTOR ts_sv_motor_z = new tsMOTOR();   // Servo              


                #region INS Stage 
                ts_sv_motor_x = m_dtmotor_axis[xDefine.teAxis_NO.INS_Stage_X.ToString()];                                                             // Ini에 등록한 축 이름 ( xdefine에 추가한 이름과 동일하게 관리하는게 좋음 )                
                ts_sv_motor_z = m_dtmotor_axis[xDefine.teAxis_NO.INS_Stage_Z.ToString()];

                m_io._Set(gi.me.aCFG_MNG_INS_StageA_Wait_Target_X, ts_sv_motor_x.dtpos["WAIT"].ToString());                                            // Ini에 등록한 Action 이름 (Recipe 저장 파일과 매칭)
                m_io._Set(gi.me.aCFG_MNG_INS_StageA_Wait_Target_Z, ts_sv_motor_z.dtpos["WAIT"].ToString());

                m_io._Set(gi.me.aCFG_MNG_INS_StageA_Load_Target_X, ts_sv_motor_x.dtpos["LOAD"].ToString());                                            
                m_io._Set(gi.me.aCFG_MNG_INS_StageA_Load_Target_Z, ts_sv_motor_z.dtpos["LOAD"].ToString());

                m_io._Set(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_X, ts_sv_motor_x.dtvel["FAST"].dvel.ToString());
                m_io._Set(gi.me.aCFG_MNG_INS_StageA_Speed_Fast_Z, ts_sv_motor_z.dtvel["FAST"].dvel.ToString());

                m_io._Set(gi.me.aCFG_MNG_INS_StageA_Speed_Slow_Z, ts_sv_motor_z.dtvel["SLOW"].dvel.ToString());
                
                m_io._Set(string.Format(gi.me.aCFG_SEQ_SVM_Move_Acc_X, (int)xDefine.teAxis_NO.INS_Stage_X), ts_sv_motor_x.dtvel["FAST"].dacc.ToString());
                m_io._Set(string.Format(gi.me.aCFG_SEQ_SVM_Move_Dec_X, (int)xDefine.teAxis_NO.INS_Stage_X), ts_sv_motor_x.dtvel["FAST"].ddec.ToString());

                m_io._Set(string.Format(gi.me.aCFG_SEQ_SVM_Move_Acc_X, (int)xDefine.teAxis_NO.INS_Stage_Z), ts_sv_motor_z.dtvel["FAST"].dacc.ToString());
                m_io._Set(string.Format(gi.me.aCFG_SEQ_SVM_Move_Dec_X, (int)xDefine.teAxis_NO.INS_Stage_Z), ts_sv_motor_z.dtvel["FAST"].ddec.ToString());

    

                m_log._Write("*** INS Stage Load Complete ***");
                #endregion

                #region Long Displacement A                               
                m_io._Set(gi.me.aCFG_MNG_INS_StageA_L1_Target_X, ts_sv_motor_x.dtpos["L1"].ToString());                                          
                m_io._Set(gi.me.aCFG_MNG_INS_StageA_L2_Target_X, ts_sv_motor_x.dtpos["L2"].ToString());
                m_io._Set(gi.me.aCFG_MNG_INS_StageA_L3_Target_X, ts_sv_motor_x.dtpos["L3"].ToString());
                m_io._Set(gi.me.aCFG_MNG_INS_StageA_L4_Target_X, ts_sv_motor_x.dtpos["L4"].ToString());

                m_io._Set(gi.me.aCFG_MNG_INS_StageA_L1_Target_Z, ts_sv_motor_z.dtpos["L1"].ToString());
                m_io._Set(gi.me.aCFG_MNG_INS_StageA_L2_Target_Z, ts_sv_motor_z.dtpos["L2"].ToString());
                m_io._Set(gi.me.aCFG_MNG_INS_StageA_L3_Target_Z, ts_sv_motor_z.dtpos["L3"].ToString());
                m_io._Set(gi.me.aCFG_MNG_INS_StageA_L4_Target_Z, ts_sv_motor_z.dtpos["L4"].ToString());

                m_io._Set(gi.me.aCFG_MNG_Long_DisplacementA_Target_Value, ts_sv_motor_z.dtpos["LongA_Value"].ToString());
                m_io._Set(gi.me.aCFG_MNG_Long_DisplacementA_Tolerance,    ts_sv_motor_z.dtpos["LongA_Tolerance"].ToString());

                // Height
                m_io._Set(gi.me.aCFG_MNG_Long_DisplacementA_Height_Up_Offset,   ts_sv_motor_z.dtpos["LongA_HeightUpOffset"].ToString());
                m_io._Set(gi.me.aCFG_MNG_Long_DisplacementA_Height_Down_Offset, ts_sv_motor_z.dtpos["LongA_HeightDownOffset"].ToString());

                m_io._Set(gi.me.aCFG_MNG_Long_DisplacementA_Height_Target_Value, ts_sv_motor_z.dtpos["LongA_HeightValue"].ToString());
                m_io._Set(gi.me.aCFG_MNG_Long_DisplacementA_Height_Tolerance,    ts_sv_motor_z.dtpos["LongA_HeightTolerance"].ToString());
                
                m_log._Write("*** Long Displacement A Load Complete ***");
                #endregion

                #region Opening Radius A                               
                m_io._Set(gi.me.aCFG_MNG_INS_StageA_Opening_RadiusA_Target_X, ts_sv_motor_x.dtpos["OpenRA_STARTPOS"].ToString());
                m_io._Set(gi.me.aCFG_MNG_INS_StageA_Opening_RadiusA_Target_Z, ts_sv_motor_z.dtpos["OpenRA_STARTPOS"].ToString());
                                
                m_log._Write("*** Opening Radius A Load Complete ***");
                #endregion

                #region Telecentric                               
                m_io._Set(gi.me.aCFG_MNG_INS_StageA_Telecentric_Target_X, ts_sv_motor_x.dtpos["Telecentric_STARTPOS"].ToString());
                m_io._Set(gi.me.aCFG_MNG_INS_StageA_Telecentric_Target_Z, ts_sv_motor_z.dtpos["Telecentric_STARTPOS"].ToString());

                m_log._Write("*** Telecentric Load Complete ***");
                #endregion

                #region Short Displacement A                               
                m_io._Set(gi.me.aCFG_MNG_INS_StageA_T1_Target_X, ts_sv_motor_x.dtpos["T1"].ToString());
                m_io._Set(gi.me.aCFG_MNG_INS_StageA_T2_Target_X, ts_sv_motor_x.dtpos["T2"].ToString());
                m_io._Set(gi.me.aCFG_MNG_INS_StageA_T3_Target_X, ts_sv_motor_x.dtpos["T3"].ToString());
                m_io._Set(gi.me.aCFG_MNG_INS_StageA_T4_Target_X, ts_sv_motor_x.dtpos["T4"].ToString());
                m_io._Set(gi.me.aCFG_MNG_INS_StageA_T5_Target_X, ts_sv_motor_x.dtpos["T5"].ToString());

                m_io._Set(gi.me.aCFG_MNG_INS_StageA_T1_Target_Z, ts_sv_motor_z.dtpos["T1"].ToString());
                m_io._Set(gi.me.aCFG_MNG_INS_StageA_T2_Target_Z, ts_sv_motor_z.dtpos["T2"].ToString());
                m_io._Set(gi.me.aCFG_MNG_INS_StageA_T3_Target_Z, ts_sv_motor_z.dtpos["T3"].ToString());
                m_io._Set(gi.me.aCFG_MNG_INS_StageA_T4_Target_Z, ts_sv_motor_z.dtpos["T4"].ToString());
                m_io._Set(gi.me.aCFG_MNG_INS_StageA_T5_Target_Z, ts_sv_motor_z.dtpos["T5"].ToString());

                m_io._Set(gi.me.aCFG_MNG_Short_DisplacementA_Target_Value, ts_sv_motor_z.dtpos["ShortA_Value"].ToString());
                m_io._Set(gi.me.aCFG_MNG_Short_DisplacementA_Tolerance, ts_sv_motor_z.dtpos["ShortA_Tolerance"].ToString());

                // Height
                m_io._Set(gi.me.aCFG_MNG_Short_Displacement_Height_Up_Offset, ts_sv_motor_z.dtpos["Short_HeightUpOffset"].ToString());
                m_io._Set(gi.me.aCFG_MNG_Short_Displacement_Height_Down_Offset, ts_sv_motor_z.dtpos["Short_HeightDownOffset"].ToString());

                m_io._Set(gi.me.aCFG_MNG_Short_DisplacementA_Height_Target_Value, ts_sv_motor_z.dtpos["Short_HeightValue"].ToString());
                m_io._Set(gi.me.aCFG_MNG_Short_DisplacementA_Height_Tolerance, ts_sv_motor_z.dtpos["Short_HeightTolerance"].ToString());

                m_log._Write("*** Short Displacement Load Complete ***");
                #endregion

                #region Opening Radius B                               
                m_io._Set(gi.me.aCFG_MNG_INS_StageA_Opening_RadiusB_Target_X, ts_sv_motor_x.dtpos["OpenRB_STARTPOS"].ToString());
                m_io._Set(gi.me.aCFG_MNG_INS_StageA_Opening_RadiusB_Target_Z, ts_sv_motor_z.dtpos["OpenRB_STARTPOS"].ToString());
                
                m_log._Write("*** Opening Radius B Load Complete ***");
                #endregion

                #region Long Displacement B                               
                m_io._Set(gi.me.aCFG_MNG_Long_DisplacementB_Height_X, ts_sv_motor_x.dtpos["LongB_STARTPOS"].ToString());
                m_io._Set(gi.me.aCFG_MNG_Long_DisplacementB_Height_Z, ts_sv_motor_z.dtpos["LongB_STARTPOS"].ToString());

                // Height
                m_io._Set(gi.me.aCFG_MNG_Long_DisplacementB_Height_Up_Offset, ts_sv_motor_z.dtpos["LongB_HeightUpOffset"].ToString());
                m_io._Set(gi.me.aCFG_MNG_Long_DisplacementB_Height_Down_Offset, ts_sv_motor_z.dtpos["LongB_HeightDownOffset"].ToString());

                m_io._Set(gi.me.aCFG_MNG_Long_DisplacementB_Height_Target_Value, ts_sv_motor_z.dtpos["LongB_HeightValue"].ToString());
                m_io._Set(gi.me.aCFG_MNG_Long_DisplacementB_Height_Tolerance, ts_sv_motor_z.dtpos["LongB_HeightTolerance"].ToString());

                m_log._Write("*** Long Displacement B Load Complete ***");
                #endregion

                #region 3D Line Scan
                m_io._Set(gi.me.aCFG_MNG_INS_StageB_Wait_Target_X, ts_sv_motor_x.dtpos["3DScan_Wait"].ToString());

                m_io._Set(gi.me.aCFG_MNG_INS_StageB_3D_Scan_Target_X, ts_sv_motor_x.dtpos["3DScan_STARTPOS"].ToString());

                m_log._Write("*** 3D Line Scan Load Complete ***");
                #endregion


                m_log._Write("*** Set_Recipe_Update End ***");

            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xCommon.Set_Recipe_Update() Fail");

                m_alarm._Set_Post((int)xDefine.teALARM_NO.SCH_RECIPE_OPEN_ERROR, ex.Message);

                Thread.Sleep(1000);
            }

        }
    }
}
