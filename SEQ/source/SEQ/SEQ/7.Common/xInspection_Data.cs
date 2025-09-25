using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Threading;
using Newtonsoft.Json.Linq;
using EF.Factory;
using EF.Utility;
using IO_INFO;
using MySql.Data.MySqlClient;



namespace SEQ
{
	public class xInspection_Data
	{
		public enum teINSPECTION_MODULE
		{
            OPENING_RADIUSA1 = 0,
            OPENING_RADIUSB1,
            TELECENTRIC1,
            TD_SCAN1,
        }

        public struct tsDATA
		{
			public string strtable;

			public string strcan_id;
			public string strunique_id;
			
			public string strrecipe_id;
			public string strlot_id;
			public string strtray_id;
			public string strunit_no;
            public string strcell_id;
            
            public string strjudge_opening_radiusa;
            public string strjudge_opening_radiusb;
            public string strjudge_telecentric;
            public string strjudge_3d_line_scan;         

            public int nreason_opening_radiusa;
            public int nreason_opening_radiusb;
            public int nreason_telecentric;
            public int nreason_3d_line_scan;
            
            public string strreason_opening_radiusa_detail;
            public string strreason_opening_radiusb_detail;
            public string strreason_telecentric_detail;
            public string strreason_3d_line_scan_detail;

            //Measurement
            public string strjudge_longa;
            public string strjudge_longa_height;
            public string strjudge_shorta;
            public string strjudge_shorta_height;
            public string strjudge_shortb_height;
            public string strjudge_longb_height;

            //image
            public string strimage_path;

            public int nfinal_reason;
			public string strfinal_reason;
			public string strfinal_type;
        }

		public struct tsREASON_CONVERSION_DATA
		{
			public string strmodule;
			public string strvision_name;
			public string strmc_name;
		}

        public class JSON_INSPECTION_DATA
        {
            public List<string>     can_id                          { get; set; }
            public List<string>     unique_id                       { get; set; }
            public List<string>     recipe_id                       { get; set; }
            public List<string>     lot_id                          { get; set; }
            public List<string>     tray_id                         { get; set; }
            public List<string>     unit_no                         { get; set; }
            
            public List<string>     judge_opening_radiusa           { get; set; }
            public List<string>     judge_opening_radiusb           { get; set; }
            public List<string>     judge_telecentric               { get; set; }
            public List<string>     judge_3d_line_scan              { get; set; }
            

            public List<int>        reason_code_opening_radiusa     { get; set; }
            public List<int>        reason_code_opening_radiusb     { get; set; }
            public List<int>        reason_code_telecentric         { get; set; }
            public List<int>        reason_code_3d_line_scan        { get; set; }
            

            public List<string>     reason_text_opening_radiusa     { get; set; }
            public List<string>     reason_text_opening_radiusb     { get; set; }
            public List<string>     reason_text_telecentric         { get; set; }
            public List<string>     reason_text_3d_line_scan        { get; set; }
            
        }

        private static iIO m_io                         = null;
		private static iCommon_Log m_log                = null;
		private static object m_lock_inspection_data    = new object();
		private static object m_lock_reason             = new object();
		
		private static xUtility_Path m_xpath            = new xUtility_Path();
		private static xUtility_Split m_xsplit          = new xUtility_Split();
        
        private static Dictionary<int, string> m_dtreason_priority_to_name              = new Dictionary<int, string>(); //name : ModuleName+Reason
		private static Dictionary<string, int> m_dtreason_name_to_priority              = new Dictionary<string, int>(); //name : ModuleName+Reason
        private static Dictionary<string, tsDATA> m_dtcanid_to_data                     = new Dictionary<string, tsDATA>();
		private static Dictionary<string, tsDATA> m_dtuniqueid_to_data                  = new Dictionary<string, tsDATA>();
        
        internal static Mutex m_mutex_inspection_data = null;

        private static string m_strpath_file_reason_priority = "";
		

        public static int       Set_Start(iFactory piFactory)
		{
			try
			{
				if (m_io == null)
				{
                    m_mutex_inspection_data = new Mutex(false, "MUTEX_TITLE_INSPECTION_DATA");

                    m_io = piFactory._Get_Handle_IO();
					m_log = piFactory._Get_Handle_Common_Log("sequence");

					xDB.Set_Start(piFactory);

                    Thread thread_inspection_data_file_make = new Thread(new ParameterizedThreadStart(Thread_Inspection_Data_File_Make));
                    thread_inspection_data_file_make.IsBackground = true;
                    thread_inspection_data_file_make.Start();

                }
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "xInspection_Data.Set_Start() Fail");

				return -1;
			}

			return 1;
		}

        public static int       Set_File_Link_Reason_Priority(string strFile)
        {
            try
            {
                m_xpath._Make_Path(strFile, out m_strpath_file_reason_priority);
                Data_Sync();
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xInspection_Data.Set_File_Link_Reason_Priority({0}) Fail", strFile);
            }
            return -1;
        }




        public static int       Data_Insert(string strtableid, string strCAN_ID, string strUniqueID, string strLotID, string strTrayID, string strUnitNo)
        {
            lock (m_lock_inspection_data)
            {
                try
                {
                    tsDATA tsdata                       = new tsDATA();
                    tsdata.strtable                     = strtableid;
                    tsdata.strcan_id                    = strCAN_ID;
                    tsdata.strunique_id                 = strUniqueID;
                    tsdata.strlot_id                    = strLotID;
                    tsdata.strtray_id                   = strTrayID;
                    tsdata.strunit_no                   = strUnitNo;
                    tsdata.nreason_opening_radiusa      = 0;
                    tsdata.nreason_opening_radiusb      = 0;
                    tsdata.nreason_telecentric          = 0;
                    tsdata.nreason_3d_line_scan         = 0;
                    tsdata.nfinal_reason                = 0;
                    tsdata.strfinal_type                = "";

                    m_dtcanid_to_data[strCAN_ID] = tsdata;
                    m_dtuniqueid_to_data[strUniqueID] = tsdata;
                }
                catch (Exception ex)
                {
                    xUtility_Ex_Console_And_Log._Write(m_log, ex, "xInspection_Data.Data_Insert({0}, {1}, {2}, {3}, {4}) Fail", strCAN_ID, strUniqueID, strLotID, strTrayID, strUnitNo);

                    return -1;
                }

                return 1;
            }
        }

        public static int       Data_Insert(List<string> ltCAN_ID, List<tsDATA> ltData)
        {
            lock (m_lock_inspection_data)
            {
                try
                {
                    if (ltCAN_ID.Count != ltData.Count) throw new Exception("Count mismatch");

                    for (int nindex = 0; nindex < ltCAN_ID.Count; nindex++)
                    {
                        m_dtcanid_to_data[ltCAN_ID[nindex]]               = ltData[nindex];
                        m_dtuniqueid_to_data[ltData[nindex].strunique_id] = ltData[nindex];
                    }
                }
                catch (Exception ex)
                {
                    xUtility_Ex_Console_And_Log._Write(m_log, ex, "xInspection_Data.Data_Insert({0}, {1}) Fail", ltCAN_ID.Count, ltData.Count);

                    return -1;
                }

                return 1;
            }
        }

        public static int       Data_Update_CANID_To_UnitNo(string strCAN_ID, string strUnitNo)
        {
            lock (m_lock_inspection_data)
            {
                try
                {
                    if (m_dtcanid_to_data.ContainsKey(strCAN_ID) != true)
                    {
                        throw new Exception("ID not exist");
                    }

                    tsDATA tsdata = m_dtcanid_to_data[strCAN_ID];
                    tsdata.strunit_no = strUnitNo;

                    m_dtcanid_to_data[strCAN_ID] = tsdata;
                    m_dtuniqueid_to_data[tsdata.strunique_id] = tsdata;
                }
                catch (Exception ex)
                {
                    xUtility_Ex_Console_And_Log._Write(m_log, ex, "xInspection_Data.Data_Update_CANID_To_UnitNo({0}, {1}) Fail", strCAN_ID, strUnitNo);

                    return -1;
                }

                return 1;
            }
        }

        public static int       Data_Update_UniqueID_To_Judge1(string strUniqueID, xInspection_Data.teINSPECTION_MODULE teModule, string strJudge, string strReason, string strReason_Detail, string strimage_path, int nSection = 0)
        {
            lock (m_lock_inspection_data)
            {
                try
                {
                    if (m_dtuniqueid_to_data.ContainsKey(strUniqueID) != true) throw new Exception("ID not exist");

                    xInspection_Data.teINSPECTION_MODULE temodule = teModule;
                    switch (teModule)
                    {
                        case xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSA1:    temodule = xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSA1;    break;
                        case xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSB1:    temodule = xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSB1;    break;
                        case xInspection_Data.teINSPECTION_MODULE.TELECENTRIC1:        temodule = xInspection_Data.teINSPECTION_MODULE.TELECENTRIC1;        break;
                        case xInspection_Data.teINSPECTION_MODULE.TD_SCAN1:       temodule = xInspection_Data.teINSPECTION_MODULE.TD_SCAN1;       break;
                    }

                    tsDATA tsdata = m_dtuniqueid_to_data[strUniqueID];
                    int nreason = Reason_Get_Priority(temodule, strJudge, strReason);
                    xInspection_Data.teINSPECTION_MODULE tefinal_type = teModule;
                    switch (teModule)
                    {
                        case teINSPECTION_MODULE.OPENING_RADIUSA1:                           
                               tsdata.strjudge_opening_radiusa     = strJudge;
                               tsdata.nreason_opening_radiusa      = nreason;
                               tsdata.strreason_opening_radiusa_detail = strReason_Detail;
                               tsdata.strimage_path = strimage_path;

                            break;
                        case teINSPECTION_MODULE.OPENING_RADIUSB1:                            
                             tsdata.strjudge_opening_radiusb = strJudge;
                             tsdata.nreason_opening_radiusb = nreason;
                             tsdata.strreason_opening_radiusb_detail = strReason_Detail;
                             tsdata.strimage_path = strimage_path;

                            break;
                        case teINSPECTION_MODULE.TELECENTRIC1:
                            tsdata.strjudge_telecentric = strJudge;
                            tsdata.nreason_telecentric = nreason;
                            tsdata.strreason_telecentric_detail = strReason_Detail;
                            tsdata.strimage_path = strimage_path;

                            break;
                        case teINSPECTION_MODULE.TD_SCAN1:
                            tsdata.strjudge_3d_line_scan = strJudge;
                            tsdata.nreason_3d_line_scan = nreason;
                            tsdata.strreason_3d_line_scan_detail = strReason_Detail;
                            tsdata.strimage_path = strimage_path;

                            break;                                                    
                    }

                    if (tsdata.nfinal_reason == 0)
                    {                        
                        tsdata.nfinal_reason = nreason;
                        tsdata.strfinal_reason = strReason;

                        if (nreason > 0)
                        {
                            tsdata.strfinal_type = tefinal_type.ToString();
                        }
                    }
                    else if (nreason > 0 &&
                             tsdata.nfinal_reason > nreason)
                    {
                        tsdata.nfinal_reason = nreason;
                        tsdata.strfinal_reason = strReason;
                        tsdata.strfinal_type = tefinal_type.ToString();
                    }

                    m_dtcanid_to_data[tsdata.strcan_id] = tsdata;
                    m_dtuniqueid_to_data[strUniqueID] = tsdata;
                }
                catch (Exception ex)
                {
                    xUtility_Ex_Console_And_Log._Write(m_log, ex, "xInspection_Data.Data_Update_UniqueID_To_Judge({0}, {1}, {2}, {3}) Fail", strUniqueID, teModule, strJudge, strReason);
                    return -1;
                }
                return 1;
            }
        }



        public static int       Data_Update_CANID_To_CellID(string strCAN_ID, string strCellID)
        {
            lock (m_lock_inspection_data)
            {
                try
                {
                    if (m_dtcanid_to_data.ContainsKey(strCAN_ID) != true)
                    {
                        throw new Exception("ID not exist");
                    }

                    tsDATA tsdata = m_dtcanid_to_data[strCAN_ID];
                    tsdata.strcell_id = strCellID;

                    m_dtcanid_to_data[strCAN_ID] = tsdata;
                    m_dtuniqueid_to_data[tsdata.strunique_id] = tsdata;
                }
                catch (Exception ex)
                {
                    xUtility_Ex_Console_And_Log._Write(m_log, ex, "xInspection_Data.Data_Update_CANID_To_CellID({0}, {1}) Fail", strCAN_ID, strCellID);

                    return -1;
                }

                return 1;
            }
        }

        public static int       Data_Update_CANID_To_Judge(string strCANID, xInspection_Data.teINSPECTION_MODULE teModule, string strJudge, string strReason, int nSection = 0)
        {
            lock (m_lock_inspection_data)
            {
                try
                {
                    if (m_dtcanid_to_data.ContainsKey(strCANID) != true) throw new Exception("ID not exist");

                    tsDATA tsdata = m_dtcanid_to_data[strCANID];
                    int nreason = Reason_Get_Priority(teModule, strJudge, strReason);

                    switch (teModule)
                    {
                        case teINSPECTION_MODULE.OPENING_RADIUSA1:
                            tsdata.strjudge_opening_radiusa = strJudge;
                            tsdata.nreason_opening_radiusa = nreason;

                            break;
                        case teINSPECTION_MODULE.OPENING_RADIUSB1:
                            tsdata.strjudge_opening_radiusb = strJudge;
                            tsdata.nreason_opening_radiusb = nreason;

                            break;
                        case teINSPECTION_MODULE.TELECENTRIC1:
                            tsdata.strjudge_telecentric = strJudge;
                            tsdata.nreason_telecentric = nreason;

                            break;
                        case teINSPECTION_MODULE.TD_SCAN1:
                            tsdata.strjudge_3d_line_scan = strJudge;
                            tsdata.nreason_3d_line_scan = nreason;

                            break;
                    }

                    if (tsdata.nfinal_reason == 0)
                    {
                        tsdata.nfinal_reason = nreason;
                        tsdata.strfinal_reason = strReason;

                        if (nreason > 0) tsdata.strfinal_type = teModule.ToString();
                    }
                    else if (nreason > 0 &&
                             tsdata.nfinal_reason > nreason)
                    {
                        tsdata.nfinal_reason = nreason;
                        tsdata.strfinal_reason = strReason;
                        tsdata.strfinal_type = teModule.ToString();
                    }

                    m_dtcanid_to_data[strCANID] = tsdata;
                    m_dtuniqueid_to_data[tsdata.strunique_id] = tsdata;
                }
                catch (Exception ex)
                {
                    xUtility_Ex_Console_And_Log._Write(m_log, ex, "xInspection_Data.Data_Update_CANID_To_Judge({0}, {1}, {2}, {3}) Fail", strCANID, teModule, strJudge, strReason);

                    return -1;
                }

                return 1;
            }
        }

        public static int       Data_Update_CANID_To_FinalJudge(string strCANID, int nreason)
        {
            lock (m_lock_inspection_data)
            {
                try
                {
                    if (m_dtcanid_to_data.ContainsKey(strCANID) != true) throw new Exception("ID not exist");

                    tsDATA tsdata = m_dtcanid_to_data[strCANID];

                    tsdata.nfinal_reason    = nreason;

                    m_dtcanid_to_data[strCANID] = tsdata;
                    m_dtuniqueid_to_data[tsdata.strunique_id] = tsdata;
                }
                catch (Exception ex)
                {
                    xUtility_Ex_Console_And_Log._Write(m_log, ex, "xInspection_Data.Data_Update_CANID_To_FinalJudge({0} Fail", strCANID);

                    return -1;
                }

                return 1;
            }
        }

        public static tsDATA    Data_Get_ID(string strID)
        {
            lock (m_lock_inspection_data)
            {
                try
                {
                    if (m_dtcanid_to_data.ContainsKey(strID) == true) return m_dtcanid_to_data[strID];
                }
                catch (Exception ex)
                {
                    xUtility_Ex_Console_And_Log._Write(m_log, ex, "xInspection_Data.Data_Get_ID({0}) Fail", strID);
                }

                return new tsDATA();
            }
        }

        public static tsDATA    Data_Get_UniqueID(string strUniqueID)
        {
            lock (m_lock_inspection_data)
            {
                try
                {
                    if (m_dtuniqueid_to_data.ContainsKey(strUniqueID) == true) return m_dtuniqueid_to_data[strUniqueID];
                }
                catch (Exception ex)
                {
                    xUtility_Ex_Console_And_Log._Write(m_log, ex, "xInspection_Data.Data_Get_UniqueID({0}) Fail", strUniqueID);
                }

                return new tsDATA();
            }
        }

        public static int       Data_Get_Final_Judge(string strID)
        {
            lock (m_lock_inspection_data)
            {
                try
                {
                    if (m_dtcanid_to_data.ContainsKey(strID) == true)
                    {
                        return m_dtcanid_to_data[strID].nfinal_reason;
                    }
                }
                catch (Exception ex)
                {
                    xUtility_Ex_Console_And_Log._Write(m_log, ex, "xInspection_Data.Data_Get_Final_Judge({0}) Fail", strID);
                }

                return 1;
            }
        }

  

        public static int       Data_Delete()
        {
            lock (m_lock_inspection_data)
            {
                try
                {
                    m_dtcanid_to_data.Clear();
                    m_dtuniqueid_to_data.Clear();
                }
                catch (Exception ex)
                {
                    xUtility_Ex_Console_And_Log._Write(m_log, ex, "xInspection_Data.Data_Delete() Fail");

                    return -1;
                }

                return 1;
            }
        }

        public static int       Data_Delete(string strID)
        {
            lock (m_lock_inspection_data)
            {
                try
                {
                    if (m_dtcanid_to_data.ContainsKey(strID) == true)
                    {
                        m_dtuniqueid_to_data.Remove(m_dtcanid_to_data[strID].strunique_id);
                        m_dtcanid_to_data.Remove(strID);
                    }
                }
                catch (Exception ex)
                {
                    xUtility_Ex_Console_And_Log._Write(m_log, ex, "xInspection_Data.Data_Delete({0}) Fail", strID);

                    return -1;
                }

                return 1;
            }
        }

        public static int       Data_Delete(List<string> ltID)
        {
            lock (m_lock_inspection_data)
            {
                try
                {
                    foreach (string strid in ltID)
                    {
                        if (m_dtcanid_to_data.ContainsKey(strid) == true)
                        {
                            m_dtuniqueid_to_data.Remove(m_dtcanid_to_data[strid].strunique_id);
                            m_dtcanid_to_data.Remove(strid);
                        }
                    }
                }
                catch (Exception ex)
                {
                    xUtility_Ex_Console_And_Log._Write(m_log, ex, "xInspection_Data.Data_Delete({0}) Fail", ltID.Count);

                    return -1;
                }

                return 1;
            }
        }

        public static int       Data_Is_ID(string strID)
        {
            lock (m_lock_inspection_data)
            {
                try
                {
                    if (m_dtcanid_to_data.ContainsKey(strID) == true)
                    {
                        return 1;
                    }
                }
                catch (Exception ex)
                {
                    xUtility_Ex_Console_And_Log._Write(m_log, ex, "xInspection_Data.Data_Get_ID({0}) Fail", strID);
                }

                return -1;
            }
        }
        
        public static int       Data_Is_ID(List<string> ltID, out List<string> ltemptyData)
        {
            lock (m_lock_inspection_data)
            {
                ltemptyData = new List<string>();
                try
                {
                    foreach (string strid in ltID)
                    {
                        if (int.Parse(strid) <= 0) continue;

                        if (m_dtcanid_to_data.ContainsKey(strid) == true)
                        {
                            continue;
                        }
                        else
                        {
                            ltemptyData.Add(strid);
                        }
                    }
                }
                catch (Exception ex)
                {
                    xUtility_Ex_Console_And_Log._Write(m_log, ex, "xInspection_Data.Data_Is_ID({0}) Fail", ltID);
                }

                return 1;
            }
        }
        
        public static int       ID_Is_Data(List<string> ltID, out List<string> ltemptyData)
        {
            lock (m_lock_inspection_data)
            {
                ltemptyData = new List<string>();
                try
                {
                    foreach (string strid in m_dtcanid_to_data.Keys)
                    {
                        if (ltID.Contains(strid) == true)
                        {
                            continue;
                        }
                        else
                        {
                            ltemptyData.Add(strid);
                        }
                    }
                }
                catch (Exception ex)
                {
                    xUtility_Ex_Console_And_Log._Write(m_log, ex, "xInspection_Data.Data_Is_ID({0}) Fail", ltID);
                }

                return 1;
            }
        }


        public static int       Get_Table_Name(out List<string> ltTable)
        {
            lock (m_lock_inspection_data)
            {
                ltTable = new List<string>();
                try
                {
                    foreach (KeyValuePair<string, tsDATA> key_value in m_dtcanid_to_data)
                    {
                        if (string.IsNullOrWhiteSpace(key_value.Value.strtable) != true)
                        {
                            if (ltTable.Contains(key_value.Value.strtable) != true) ltTable.Add(key_value.Value.strtable);
                        }
                    }

                    ltTable.Sort();
                    ltTable.Reverse();
                }
                catch (Exception ex)
                {
                    xUtility_Ex_Console_And_Log._Write(m_log, ex, "xInspection_Data.Get_Table_Name() Fail");

                    return -1;
                }

                return 1;
            }
        }

        private static int      Get_Collection_ID(string strIO, ref List<string> ltResult, bool bjudgeuse)
        {
            int ncount = 0;

            try
            {
                if (bjudgeuse == false)
                {
                    foreach (string strid in m_io._Get_List(strIO))
                    {
                        if (int.Parse(strid) > 0)
                        {
                            if (ltResult.Contains(strid) != true) ltResult.Add(strid);
                            ncount++;

                        }
                    }
                }
                else
                {
                    foreach (string strid in m_io._Get_List(strIO, 0, m_io._Get_List_Size(strIO) / 2))
                    {
                        if (int.Parse(strid) > 0)
                        {
                            if (ltResult.Contains(strid) != true) ltResult.Add(strid);
                            ncount++;
                        }
                    }
                }

                m_log._Write("Get_Collection_ID : [{0}][{1}]", strIO, ncount);


            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xInspection_Data.Get_Collection_ID({0}, {1}) Fail", strIO, ltResult.Count);
            }

            return -1;
        }



        public static void       File_Read_Reason_Priority()
        {
            try
            {
                m_io._Set(gi.me.dMON_REA_Change_Event_Priority, gd.me.dMON_REA_Change_Event_Priority.No);

                if (string.IsNullOrWhiteSpace(m_strpath_file_reason_priority) != true &&
                    m_xpath._Is_File(m_strpath_file_reason_priority) > 0)
                {
                    lock (m_lock_reason)
                    {
                        m_dtreason_name_to_priority.Clear();
                        m_dtreason_priority_to_name.Clear();

                        int npriority = 0;
                        string strget, strreason_name = "";
                        using (StreamReader sr = new StreamReader(m_strpath_file_reason_priority, Encoding.Default))
                        {
                            npriority = 0;

                            List<string> ltsplit;

                            while ((strget = sr.ReadLine()) != null)
                            {
                                if (m_xsplit._Set_Split(strget.Trim(), ",", StringSplitOptions.RemoveEmptyEntries, out ltsplit) == 5 )
                                {
                                    if (ltsplit[2] != "OK")
                                    {
                                        npriority++;

                                        if (ltsplit[0].Equals(teINSPECTION_MODULE.OPENING_RADIUSA1.ToString(),           StringComparison.CurrentCultureIgnoreCase) == true) strreason_name = string.Format("{0}_{1}", xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSA1, ltsplit[2].ToUpper());
                                        else if (ltsplit[0].Equals(teINSPECTION_MODULE.OPENING_RADIUSB1.ToString(),      StringComparison.CurrentCultureIgnoreCase) == true) strreason_name = string.Format("{0}_{1}", xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSB1, ltsplit[2].ToUpper());
                                        else if (ltsplit[0].Equals(teINSPECTION_MODULE.TELECENTRIC1.ToString(),          StringComparison.CurrentCultureIgnoreCase) == true) strreason_name = string.Format("{0}_{1}", xInspection_Data.teINSPECTION_MODULE.TELECENTRIC1, ltsplit[2].ToUpper());
                                        else if (ltsplit[0].Equals(teINSPECTION_MODULE.TD_SCAN1.ToString(),         StringComparison.CurrentCultureIgnoreCase) == true) strreason_name = string.Format("{0}_{1}", xInspection_Data.teINSPECTION_MODULE.TD_SCAN1, ltsplit[2].ToUpper());
                                        else strreason_name = string.Format("-_{0}", ltsplit[2].ToUpper());

                                        m_dtreason_name_to_priority[strreason_name] = npriority;
                                        m_dtreason_priority_to_name[npriority] = strreason_name;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xInspection_Data.File_Read_Reason_Priority() Fail");
            }
        }

        public static int        Reason_Get_Priority(xInspection_Data.teINSPECTION_MODULE teModule, string strJudge, string strReason)
        {
            int nreason = 0;

            if (teModule == teINSPECTION_MODULE.OPENING_RADIUSA1)

            try
            {
                if (strJudge.Equals("OK", StringComparison.CurrentCultureIgnoreCase) != true)
                {
                    string strname = "";
                    if (strReason == xDefine.cJUDGE_NOT_PROCESS_DONE ) strname = string.Format("-_{0}", strReason.ToUpper());
                    else strname = string.Format("{0}_{1}", teModule, strReason.ToUpper());

                    if (m_dtreason_name_to_priority.ContainsKey(strname) == true) nreason = m_dtreason_name_to_priority[strname];
                    else
                    {
                        m_log._Write("Reason Name[{1}] Not Exist. Reason Name Change[{0}_{1} -> {0}_OTHERS]", teModule, strReason);

                        strname = string.Format("{0}_{1}", teModule, "OTHERS");
                        nreason = m_dtreason_name_to_priority[strname];
                    }
                }
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xInspection_Data.Reason_Get_Priority({0}, {1}, {2}) Fail", teModule, strJudge, strReason);
            }

            return nreason;
        }

        public static int       Reason_Get_Priority(string strReason)
        {
            int nreason = 0;

            try
            {
                string strname = string.Format("-_{0}", strReason.ToUpper());
                if (m_dtreason_name_to_priority.ContainsKey(strname) == true) nreason = m_dtreason_name_to_priority[strname];
                else throw new Exception("Reason data not exist");
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xInspection_Data.Reason_Get_Priority({0}) Fail", strReason);
            }

            return nreason;
        }

        public static int       Reason_Count()
        {
            try
            {
                return m_dtreason_priority_to_name.Count;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xInspection_Data.Reason_Count() Fail");

                return -1;
            }
        }

        public static string    Reason_Get_Name(int nReason)
        {
            try
            {
                if (nReason == 0) return "";
                else if (m_dtreason_priority_to_name.ContainsKey(nReason) == true) return m_dtreason_priority_to_name[nReason];
                else throw new Exception("Reason data not exist");

            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xInspection_Data.Reason_Get_Name({0}) Fail", nReason);
            }

            return "";
        }


        private static int      Data_Sync()
        {
            try
            {
                xCommon.m_mutex_reason.WaitOne();
                File_Read_Reason_Priority();
                xCommon.m_mutex_reason.ReleaseMutex();

                List<string> ltid = new List<string>();
                Get_Collection_ID(gi.me.sSCH_CAN_Info_INS_StageA,            ref ltid, false);   // false : 검사 미 포함, true : 검사 포함
                Get_Collection_ID(gi.me.sSCH_CAN_Info_INS_StageB,            ref ltid, false); 

                List<string> lttable = m_io._Get_List(gi.me.lSCH_CAN_Info_DB_Sync_Table);

                while (lttable.Contains("") == true)
                {
                    lttable.Remove("");
                }

                if (ltid.Count > 0 && lttable.Count > 0)
                {
                    xDB.Select_Inspection_Data(ltid, lttable, out m_dtcanid_to_data, out m_dtuniqueid_to_data);
                }
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "xInspection_Data.Data_Sync() Fail");

                return -1;
            }

            return 1;
        }

        private static void     Thread_Inspection_Data_File_Make(object oData)
        {
            while (true)
            {
                Thread.Sleep(500);
                m_mutex_inspection_data.WaitOne();
                try
                {
                    lock (m_lock_inspection_data)
                    {
                        JSON_INSPECTION_DATA json           = new JSON_INSPECTION_DATA();
                        json.can_id                         = new List<string>();
                        json.unique_id                      = new List<string>();
                        json.recipe_id                      = new List<string>();
                        json.lot_id                         = new List<string>();
                        json.tray_id                        = new List<string>();
                        json.unit_no                        = new List<string>();

                        json.judge_opening_radiusa          = new List<string>();
                        json.judge_opening_radiusb          = new List<string>();
                        json.judge_telecentric              = new List<string>();
                        json.judge_3d_line_scan             = new List<string>();
                        
                        json.reason_code_opening_radiusa    = new List<int>();
                        json.reason_code_opening_radiusb    = new List<int>();
                        json.reason_code_telecentric        = new List<int>();
                        json.reason_code_3d_line_scan       = new List<int>();
                        
                        json.reason_text_opening_radiusa    = new List<string>();
                        json.reason_text_opening_radiusb    = new List<string>();
                        json.reason_text_telecentric        = new List<string>();
                        json.reason_text_3d_line_scan       = new List<string>();
                        
                        foreach (KeyValuePair<string, tsDATA> key_value in m_dtcanid_to_data)
                        {
                            json.can_id.Add(key_value.Key);
                            json.unique_id.Add(key_value.Value.strunique_id);
                            json.recipe_id.Add(key_value.Value.strrecipe_id);
                            json.lot_id.Add(key_value.Value.strlot_id);
                            json.tray_id.Add(key_value.Value.strtray_id);
                            json.unit_no.Add(key_value.Value.strunit_no);

                            json.judge_opening_radiusa.Add(key_value.Value.strjudge_opening_radiusa == null ? "" : key_value.Value.strjudge_opening_radiusa);
                            json.judge_opening_radiusb.Add(key_value.Value.strjudge_opening_radiusb == null ? "" : key_value.Value.strjudge_opening_radiusb);
                            json.judge_telecentric.Add(key_value.Value.strjudge_telecentric == null ? "" : key_value.Value.strjudge_telecentric);
                            json.judge_3d_line_scan.Add(key_value.Value.strjudge_3d_line_scan == null ? "" : key_value.Value.strjudge_3d_line_scan);
                            
                            json.reason_code_opening_radiusa.Add(key_value.Value.nreason_opening_radiusa);
                            json.reason_code_opening_radiusb.Add(key_value.Value.nreason_opening_radiusb);
                            json.reason_code_telecentric.Add(key_value.Value.nreason_telecentric);
                            json.reason_code_telecentric.Add(key_value.Value.nreason_3d_line_scan);
                            
                            json.reason_text_opening_radiusa.Add(key_value.Value.strreason_opening_radiusa_detail == null ? "" : key_value.Value.strreason_opening_radiusa_detail);
                            json.reason_text_opening_radiusb.Add(key_value.Value.strreason_opening_radiusb_detail == null ? "" : key_value.Value.strreason_opening_radiusb_detail);
                            json.reason_text_telecentric.Add(key_value.Value.strreason_telecentric_detail == null ? "" : key_value.Value.strreason_telecentric_detail);
                            json.reason_text_3d_line_scan.Add(key_value.Value.strreason_3d_line_scan_detail == null ? "" : key_value.Value.strreason_3d_line_scan_detail);                            
                        }
                        JObject data = new JObject();
                        data.Add("can_id",                      JArray.FromObject(json.can_id));
                        data.Add("unique_id",                   JArray.FromObject(json.unique_id));
                        data.Add("recipe_id",                   JArray.FromObject(json.recipe_id));
                        data.Add("lot_id",                      JArray.FromObject(json.lot_id));
                        data.Add("tray_id",                     JArray.FromObject(json.tray_id));
                        data.Add("unit_no",                     JArray.FromObject(json.unit_no));
                        
                        data.Add("judge_opening_radiusa",       JArray.FromObject(json.judge_opening_radiusa));
                        data.Add("judge_opening_radiusb",       JArray.FromObject(json.judge_opening_radiusb));
                        data.Add("judge_telecentric",           JArray.FromObject(json.judge_telecentric));
                        data.Add("judge_3d_line_scan",          JArray.FromObject(json.judge_3d_line_scan));
                        
                        data.Add("reason_code_opening_radiusa", JArray.FromObject(json.reason_code_opening_radiusa));
                        data.Add("reason_code_opening_radiusb", JArray.FromObject(json.reason_code_opening_radiusb));
                        data.Add("reason_code_telecentric",     JArray.FromObject(json.reason_code_telecentric));
                        data.Add("reason_code_3d_line_scan",    JArray.FromObject(json.reason_code_3d_line_scan));

                        data.Add("reason_text_opening_radiusa", JArray.FromObject(json.reason_text_opening_radiusa));
                        data.Add("reason_text_opening_radiusb", JArray.FromObject(json.reason_text_opening_radiusb));
                        data.Add("reason_text_telecentric",     JArray.FromObject(json.reason_text_telecentric));
                        data.Add("reason_text_3d_line_scan",    JArray.FromObject(json.reason_text_3d_line_scan));

                        File.WriteAllText(".\\file\\cfg\\inspection_data.json", data.ToString());
                    }
                }
                catch (Exception ex)
                {
                    xUtility_Ex_Log._Write(m_log, ex, "xInspection_Data.Thread_Inspection_Data_File_Make() Fail");
                }
                finally
                {
                    m_mutex_inspection_data.ReleaseMutex();
                }
            }
        }
    }
}