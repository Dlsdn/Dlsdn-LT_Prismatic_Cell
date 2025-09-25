using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.IO;
using MySql.Data.MySqlClient;
using EF.Computer;
using EF.Collection;
using EF.Factory;
using EF.Utility;
using System.Diagnostics;
using IO_INFO;


namespace SEQ
{
	public class xDB
	{
		private enum teQUEUE_DATA_TYPE
		{
			CREATE_DB = 0,
			CREATE_TABLE,
			INSERT,
			UPDATE_ID1_VALUE1,
			UPDATE_ID1_VALUEn,
			UPDATE_IDn_VALUE1,
			UPDATE_IDn_VALUEn,
		}

		public enum teDB_FIELD
		{
			ID = 0,
			DATE_TIME,
			CELL_LOAD_DATE_TIME,
			CELL_UNLOAD_DATE_TIME,
			INNER_ID,
			CELL_ID,
			TRAY_ID,
			LOT_ID,
			RECIPE,
			CELL_INDEX,
			PIN_NUMBER,

			//OPENING_RADIUS_A
			JUDGE_OPENING_RADIUS_A,
			REASON_OPENING_RADIUS_A,
			REASON_OPENING_RADIUS_A_DETAIL,

			//OPENING_RSIDE_B
			JUDGE_OPENING_RADIUS_B,
			REASON_OPENING_RADIUS_B,
			REASON_OPENING_RADIUS_B_DETAIL,

			//TELECENTRIC
			JUDGE_TELECENTRIC,
			REASON_TELECENTRIC,
			REASON_TELECENTRIC_DETAIL,

			//3D_LINE_SCAN
			JUDGE_3D_LINE_SCAN,
			REASON_3D_LINE_SCAN,
			REASON_3D_LINE_SCAN_DETAIL,

			JUDGE_FINAL,
			REASON_FINAL,
			FINAL_TYPE,
			RUN_MODE,
			COMPLETED_POS,

			// 측정값
			LONG_DISPLACEMENTA_JUDGE,
			L1,
			L2,
			L3,
			L4,
			LONG_DISPLACEMENTA_HEIGHT,
			LONG_DISPLACEMENTA_HEIGHT_JUDGE,
			LONG_DISPLACEMENTB_HEIGHT,
			LONG_DISPLACEMENTB_HEIGHT_JUDGE,
			T1,
			T2,
			T3,
			T4,
			T5,
			SHORT_DISPLACEMENTA_JUDGE,
			SHORT_DISPLACEMENTA_HEIGHT_JUDGE,
			SHORT_DISPLACEMENTA_HEIGHT,
			SHORT_DISPLACEMENTB_HEIGHT,
		}



		private struct tsQUEUE_DATA
		{
			public teQUEUE_DATA_TYPE	tetype;
			public string				strmake_name;
			public string				strtable_name;

			public string				strdate_time;
			public int					ninsert_start_id;
			public int					ninsert_count;
			
			public string				strinsert_innerid_date_time;
			public string				strinsert_lotid;
			public string				strinsert_trayid;
			public string				strinsert_recipe;
			public string				strinsert_run_mode;
			public List<string>			ltstrinsert_lotid;

			public teDB_FIELD			teupdate_db_field;
			public string				strupdate_value;
			public string				strupdate_id;
			
			public List<string>			ltupdate_id;
			public List<teDB_FIELD>		ltupdate_db_field;
			public List<string>			ltupdate_value;
		}

		public struct tsOK_PICKER_DB_CHECK
		{
			public string strid;
			public string strjudge;
			public string strreason;
			public string strtype;
		}

		private static iCommon_Log m_log			= null;
		private static iInternal_Variable m_iv		= null;
		private static iAlarm m_alarm				= null;
		private static iIO m_io						= null;

		private static xCollection_Queue m_xqueue	= new xCollection_Queue();

		private static string m_strdb_name = "", m_strconnection_string_db_yes	= "", m_strconnection_string_db_no	= "", m_strmake_field = "";



		public static int				Set_Start(iFactory piFactory)
		{
			try
			{
				if (m_log == null)	
				{
					xWindow_Service xservice = new xWindow_Service();
					if (xservice._Check_Stop("MariaDB") > 0)	xservice._Set_Start("MariaDB", 1000 * 10);

					m_log	= piFactory._Get_Handle_Common_Log("sequence");
					m_iv	= piFactory._Get_Handle_Internal_Variable();
					m_alarm = piFactory._Get_Handle_Alarm();
					m_io	= piFactory._Get_Handle_IO();


					m_iv._Set(xCommon.tsIV.MAIN_DB, xCommon.tsIV.SUB_DB_QUEUE_SIZE, "0");

					string strconfig_file;
					xUtility_Path xpath = new xUtility_Path();
					xpath._Make_Path("file\\cfg\\db.ini", out strconfig_file);
					if (xpath._Is_File(strconfig_file) < 0)
					{
						throw new Exception(string.Format("File path : {0}\nFile not exist", strconfig_file));
					}

					xUtility_IniFile xini_file = new xUtility_IniFile();
					string strip, strport, struser, strpassword, strutf8_use;
					if (piFactory._Get_Handle_Start()._Get_Module_Run_Mode() == true)
					{
						xini_file._Get_Data_Trim(strconfig_file, "CONNECTION_INFO_RUN",		   "IP",		out strip);
						xini_file._Get_Data_Trim(strconfig_file, "CONNECTION_INFO_RUN",		   "PORT",		out strport);
						xini_file._Get_Data_Trim(strconfig_file, "CONNECTION_INFO_RUN",		   "DB_NAME",	out m_strdb_name);
						xini_file._Get_Data_Trim(strconfig_file, "CONNECTION_INFO_RUN",		   "USER",		out struser);
						xini_file._Get_Data_Trim(strconfig_file, "CONNECTION_INFO_RUN",		   "PASSWORD",	out strpassword);
						xini_file._Get_Data_Trim(strconfig_file, "CONNECTION_INFO_RUN",		   "UTF8_USE",	out strutf8_use);
					}
					else
					{
						xini_file._Get_Data_Trim(strconfig_file, "CONNECTION_INFO_SIMULATION", "IP",		out strip);
						xini_file._Get_Data_Trim(strconfig_file, "CONNECTION_INFO_SIMULATION", "PORT",		out strport);
						xini_file._Get_Data_Trim(strconfig_file, "CONNECTION_INFO_SIMULATION", "DB_NAME",	out m_strdb_name);
						xini_file._Get_Data_Trim(strconfig_file, "CONNECTION_INFO_SIMULATION", "USER",		out struser);
						xini_file._Get_Data_Trim(strconfig_file, "CONNECTION_INFO_SIMULATION", "PASSWORD",	out strpassword);
						xini_file._Get_Data_Trim(strconfig_file, "CONNECTION_INFO_SIMULATION", "UTF8_USE",	out strutf8_use);
					}

					if (strutf8_use.Equals("Yes", StringComparison.CurrentCultureIgnoreCase) == true)
					{
						m_strconnection_string_db_yes = string.Format("SERVER={0};PORT={1};DATABASE={2};UID={3};PASSWORD={4};ALLOW USER VARIABLES=true;CHARSET=utf8;",
																	  strip, strport, m_strdb_name, struser, strpassword);
						m_strconnection_string_db_no  = string.Format("SERVER={0};PORT={1};UID={2};PASSWORD={3};ALLOW USER VARIABLES=true;CHARSET=utf8;",
																	  strip, strport, struser, strpassword);
					}
					else
					{
						m_strconnection_string_db_yes = string.Format("SERVER={0};PORT={1};DATABASE={2};UID={3};PASSWORD={4};ALLOW USER VARIABLES=true;",
																	  strip, strport, m_strdb_name, struser, strpassword);
						m_strconnection_string_db_no  = string.Format("SERVER={0};PORT={1};UID={2};PASSWORD={3};ALLOW USER VARIABLES=true;",
																	  strip, strport, struser, strpassword);
					}

					m_strmake_field += "`ID` bigint(20) NOT NULL";
					m_strmake_field += ", `DATE_TIME` datetime DEFAULT NULL";
					m_strmake_field += ", `CELL_LOAD_DATE_TIME` datetime DEFAULT NULL";
					m_strmake_field += ", `CELL_UNLOAD_DATE_TIME` datetime DEFAULT NULL";

					m_strmake_field += ", `INNER_ID` varchar(20) DEFAULT NULL";
					m_strmake_field += ", `TRAY_ID` varchar(20) DEFAULT NULL";
					m_strmake_field += ", `LOT_ID` varchar(20) DEFAULT NULL";
					m_strmake_field += ", `CELL_ID` varchar(16) DEFAULT NULL";
					m_strmake_field += ", `RECIPE` varchar(20) NULL DEFAULT NULL";
					m_strmake_field += ", `CELL_INDEX` int(11) NULL DEFAULT NULL";
					m_strmake_field += ", `PIN_NUMBER` int(11) NULL DEFAULT NULL";

					m_strmake_field += ", `JUDGE_OPENING_RADIUS_A` varchar(5) NULL DEFAULT NULL";
					m_strmake_field += ", `JUDGE_OPENING_RADIUS_B` varchar(5) NULL DEFAULT NULL";
					m_strmake_field += ", `JUDGE_TELECENTRIC` varchar(5) NULL DEFAULT NULL";
					m_strmake_field += ", `JUDGE_3D_LINE_SCAN` varchar(5) NULL DEFAULT NULL";					

					m_strmake_field += ", `REASON_OPENING_RADIUS_A` varchar(30) NULL DEFAULT NULL";
					m_strmake_field += ", `REASON_OPENING_RADIUS_B` varchar(30) NULL DEFAULT NULL";
					m_strmake_field += ", `REASON_TELECENTRIC` varchar(30) NULL DEFAULT NULL";
					m_strmake_field += ", `REASON_3D_LINE_SCAN` varchar(30) NULL DEFAULT NULL";	

					m_strmake_field += ", `REASON_OPENING_RADIUS_A_DETAIL` varchar(100) NULL DEFAULT NULL";
					m_strmake_field += ", `REASON_OPENING_RADIUS_B_DETAIL` varchar(100) NULL DEFAULT NULL";
					m_strmake_field += ", `REASON_TELECENTRIC_DETAIL` varchar(100) NULL DEFAULT NULL";
					m_strmake_field += ", `REASON_3D_LINE_SCAN_DETAIL` varchar(100) NULL DEFAULT NULL";					

					m_strmake_field += ", `JUDGE_FINAL` varchar(5) NULL DEFAULT NULL";
					m_strmake_field += ", `REASON_FINAL` varchar(30) NULL DEFAULT NULL";
					m_strmake_field += ", `FINAL_TYPE` varchar(12) NULL DEFAULT NULL";
					m_strmake_field += ", `RUN_MODE` varchar(7) NULL DEFAULT NULL";
					m_strmake_field += ", `COMPLETED_POS` varchar(15) NULL DEFAULT NULL";

					m_strmake_field += ", `LONG_DISPLACEMENTA_JUDGE` varchar(10) NULL DEFAULT NULL";
					m_strmake_field += ", `LONG_DISPLACEMENTA_HEIGHT_JUDGE` varchar(10) NULL DEFAULT NULL";
					m_strmake_field += ", `SHORT_DISPLACEMENTA_JUDGE`  varchar(10) NULL DEFAULT NULL";
					m_strmake_field += ", `SHORT_DISPLACEMENTA_HEIGHT_JUDGE`  varchar(10) NULL DEFAULT NULL";
					m_strmake_field += ", `LONG_DISPLACEMENTB_HEIGHT_JUDGE` varchar(10) NULL DEFAULT NULL";
					
					m_strmake_field += ", `L1` varchar(10) NULL DEFAULT NULL";
					m_strmake_field += ", `L2`  varchar(10) NULL DEFAULT NULL";
					m_strmake_field += ", `L3`  varchar(10) NULL DEFAULT NULL";
					m_strmake_field += ", `L4`  varchar(10) NULL DEFAULT NULL";
					m_strmake_field += ", `LONG_DISPLACEMENTA_HEIGHT` varchar(10) NULL DEFAULT NULL";

					m_strmake_field += ", `T1`  varchar(10) NULL DEFAULT NULL";
					m_strmake_field += ", `T2`  varchar(10) NULL DEFAULT NULL";
					m_strmake_field += ", `T3`  varchar(10) NULL DEFAULT NULL";
					m_strmake_field += ", `T4`  varchar(10) NULL DEFAULT NULL";
					m_strmake_field += ", `T5`  varchar(10) NULL DEFAULT NULL";

					m_strmake_field += ", `SHORT_DISPLACEMENTA_HEIGHT`  varchar(10) NULL DEFAULT NULL";
					m_strmake_field += ", `SHORT_DISPLACEMENTB_HEIGHT`  varchar(10) NULL DEFAULT NULL";

					m_strmake_field += ", `LONG_DISPLACEMENTB_HEIGHT` varchar(10) NULL DEFAULT NULL";
					
					m_strmake_field += ", PRIMARY KEY (`ID`, `INNER_ID`)";

					Thread thread_queue			= new Thread(new ParameterizedThreadStart(Thread_Queue));
					thread_queue.IsBackground	= true;
					thread_queue.Priority		= ThreadPriority.AboveNormal;
					thread_queue.Start();			
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "xDB.Set_Start() Fail");
			}

			return -1;
		}

		public static int				Ping()
		{
			try
			{
				using (MySqlConnection sql_connection = new MySqlConnection(m_strconnection_string_db_no))
				{
					using (MySqlCommand sql_command = sql_connection.CreateCommand())
					{
						sql_connection.Open();

						return sql_connection.Ping() ? 1 : -1;
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "xDB.Ping() Fail");
			}

			return -1;
		}

		public static List<string>		Get_DB_List()
		{
			List<string> ltresult = new List<string>();

			try
			{
				using (MySqlConnection sql_connection = new MySqlConnection(m_strconnection_string_db_no))
				{
					using (MySqlCommand sql_command = sql_connection.CreateCommand())
					{
						sql_connection.Open();
						sql_command.CommandText = "SHOW DATABASES";

						MySqlDataReader sql_reader = sql_command.ExecuteReader();
						while (sql_reader.Read())	ltresult.Add(sql_reader.GetValue(0).ToString());
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "xDB.Get_DB_List() Fail");
			}

			return ltresult;
		}

		public static int				Is_DB(string strDB_Name)
		{
			int nresult = -1;

			try
			{
				using (MySqlConnection sql_connection = new MySqlConnection(m_strconnection_string_db_no))
				{
					using (MySqlCommand sql_command	= sql_connection.CreateCommand())
					{
						sql_connection.Open();
						sql_command.CommandText = "SHOW DATABASES";

						MySqlDataReader sql_reader = sql_command.ExecuteReader();
						while (sql_reader.Read())
						{
							if (sql_reader.GetValue(0).ToString().Equals(strDB_Name, StringComparison.CurrentCultureIgnoreCase) == true)
							{
								nresult = 1;

								break;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SCH_DB_UPDATE_ERROR, "- Is_DB");

				xUtility_Ex_Log._Write(m_log, ex, "xDB.Is_DB({0}) Fail", strDB_Name);
			}

			return nresult;
		}

		public static int				Create_DB(string strDB_Name)
		{
			try
			{
				using (MySqlConnection sql_connection = new MySqlConnection(m_strconnection_string_db_no))
				{
					using (MySqlCommand sql_command = sql_connection.CreateCommand())
					{
						sql_connection.Open();
						sql_command.CommandText	= string.Format("CREATE DATABASE {0}", strDB_Name);
						sql_command.ExecuteNonQuery();
					}
				}
			}
			catch (Exception ex)
			{
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SCH_DB_UPDATE_ERROR, "- Create_DB");

				xUtility_Ex_Log._Write(m_log, ex, "xDB.Create_DB({0}) Fail", strDB_Name);

				return -1;
			}

			return 1;
		}

		public static int				Delete_DB(string strDB_Name)
		{
			try
			{
				using (MySqlConnection sql_connection = new MySqlConnection(m_strconnection_string_db_no))
				{
					using (MySqlCommand sql_command = sql_connection.CreateCommand())
					{
						sql_connection.Open();
						sql_command.CommandText	= string.Format("DROP DATABASE {0};", strDB_Name);
						sql_command.ExecuteNonQuery();
					}
				}
			}
			catch (Exception ex)
			{
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SCH_DB_UPDATE_ERROR, "- Delete_DB");

				xUtility_Ex_Log._Write(m_log, ex, "xDB.Delete_DB({0}) Fail", strDB_Name);

				return -1;
			}

			return 1;
		}



		public static List<string>		Get_Table_List()
		{
			List<string> ltresult = new List<string>();

			try
			{
				using (MySqlConnection sql_connection = new MySqlConnection(m_strconnection_string_db_yes))
				{
					using (MySqlCommand sql_command = sql_connection.CreateCommand())
					{
						sql_connection.Open();
						sql_command.CommandText = "SHOW TABLES";

						MySqlDataReader sql_reader = sql_command.ExecuteReader();
						while (sql_reader.Read())	ltresult.Add(sql_reader.GetValue(0).ToString());
					}
				}
			}
			catch (Exception ex)
			{
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SCH_DB_UPDATE_ERROR, "- Get_Table_List");

				xUtility_Ex_Log._Write(m_log, ex, "xDB.Get_Table_List() Fail");
			}
			
			return ltresult;
		}

		public static int				Is_Table(string strTable_Name)
		{
			int nresult = -1;

			try
			{
				using (MySqlConnection sql_connection = new MySqlConnection(m_strconnection_string_db_yes))
				{
					using (MySqlCommand sql_command = sql_connection.CreateCommand())
					{
						sql_connection.Open();
						sql_command.CommandText = "SHOW TABLES";

						MySqlDataReader sql_reader = sql_command.ExecuteReader();
						while (sql_reader.Read())
						{
							if (sql_reader.GetValue(0).ToString().Equals(strTable_Name, StringComparison.CurrentCultureIgnoreCase) == true)
							{
								nresult = 1;

								break;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SCH_DB_UPDATE_ERROR, "- Is_Table");

				xUtility_Ex_Log._Write(m_log, ex, "xDB.Is_Table({0}) Fail", strTable_Name);
			}

			return nresult;
		}
		
		public static int				Create_Table(string strTable_Name)
		{
			int nresult;
			try
			{
				using (MySqlConnection sql_connection = new MySqlConnection(m_strconnection_string_db_yes))
				{
					using (MySqlCommand sql_command = sql_connection.CreateCommand())
					{
						sql_connection.Open();

						sql_command.CommandText	= string.Format("CREATE TABLE `{0}`(\n{1}\n)", strTable_Name, m_strmake_field);

						sql_command.CommandTimeout = 60;

						nresult = sql_command.ExecuteNonQuery();
					}
				}
			}
			catch (Exception ex)
			{
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SCH_DB_UPDATE_ERROR, "- Create_Table");

				xUtility_Ex_Log._Write(m_log, ex, "xDB.Create_Table({0}) Fail", strTable_Name);

				return -1;
			}

			return 1;
		}

		public static int				Delete_Table(string strTable_Name)
		{
			try
			{
				using (MySqlConnection sql_connection = new MySqlConnection(m_strconnection_string_db_yes))
				{
					using (MySqlCommand sql_command	= sql_connection.CreateCommand())
					{
						sql_connection.Open();
						sql_command.CommandText	= string.Format("DROP TABLE '{0}'", strTable_Name);
						sql_command.ExecuteNonQuery();
					}
				}
			}
			catch (Exception ex)
			{
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SCH_DB_UPDATE_ERROR, "- Delete_Table");

				xUtility_Ex_Log._Write(m_log, ex, "xDB.Delete_Table({0}) Fail", strTable_Name);

				return -1;
			}

			return 1;
		}


		public static int				Select_Inspection_Data(List<string> ltID, List<string> ltSearch_Table, out Dictionary<string, xInspection_Data.tsDATA> dtData1, out Dictionary<string, xInspection_Data.tsDATA> dtData2)
		{
			dtData1 = new Dictionary<string, xInspection_Data.tsDATA>();
			dtData2 = new Dictionary<string, xInspection_Data.tsDATA>();

			try
			{
				m_log._Write("xDB.Select_Inspection_Data{0}) Start", ltID.Count);

				int ncount_search_id_origin = ltID.Count;
				StringBuilder sb = new StringBuilder();
				foreach (string strsearch_table in ltSearch_Table)
				{
					sb.Clear();
					foreach (string strid in ltID)
					{
						if (sb.Length > 0) sb.Append(" || ");
						sb.AppendFormat("{0} = {1}", teDB_FIELD.ID, strid);
					}

					if (Is_Table(strsearch_table) > 0)
					{
						using (MySqlConnection sql_connection = new MySqlConnection(m_strconnection_string_db_yes))
						{
							using (MySqlCommand sql_command = sql_connection.CreateCommand())
							{
								//7 5 5 2 //2

								sql_connection.Open();

								sql_command.CommandText = string.Format("SELECT {0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}, {12}, {13}, {14}, {15}, {16}, {17}, {18}, {19} FROM `{20}` WHERE {21}",
																		teDB_FIELD.ID,								//  0
																		teDB_FIELD.INNER_ID,						//  1
																		teDB_FIELD.TRAY_ID,							//  2
																		teDB_FIELD.LOT_ID,							//  3
																		teDB_FIELD.CELL_ID,							//  4
																		teDB_FIELD.RECIPE,							//  5
																		teDB_FIELD.PIN_NUMBER,						//  6
																		
																		teDB_FIELD.JUDGE_OPENING_RADIUS_A,          //  7
																		teDB_FIELD.REASON_OPENING_RADIUS_A,         //  8
																		teDB_FIELD.REASON_OPENING_RADIUS_A_DETAIL,  //  9
																		teDB_FIELD.JUDGE_OPENING_RADIUS_B,          //  10
																		teDB_FIELD.REASON_OPENING_RADIUS_B,         //  11
																		teDB_FIELD.REASON_OPENING_RADIUS_B_DETAIL,  //  12
																		teDB_FIELD.JUDGE_TELECENTRIC,               //  13
																		teDB_FIELD.REASON_TELECENTRIC,              //  14
																		teDB_FIELD.REASON_TELECENTRIC_DETAIL,       //  15
																		teDB_FIELD.JUDGE_3D_LINE_SCAN,              //  16
																		teDB_FIELD.REASON_3D_LINE_SCAN,             //  17
																		teDB_FIELD.REASON_3D_LINE_SCAN_DETAIL,      //  18																		

																		teDB_FIELD.REASON_FINAL,					//  19
																		strsearch_table, sb.ToString());			//  20,21


								string strid, strinner_id, strtray_id, strlot_id, strrecipe_id, strpin_number, strcell_id; //6
								string strjudge_opening_radius_a, strjudge_opening_radius_b, strjudge_telecentric,strjudge_3d_line_scan; //10
								string strreason_opening_radius_a, strreason_opening_radius_b, strreason_telecentric, strreason_3d_line_scan; //14
								string strreason_opening_radius_a_detail, strreason_opening_radius_b_detail, strreason_telecentric_detail, strreason_3d_line_scan_detail;//18
								string strreason_final;

								MySqlDataReader sql_reader = sql_command.ExecuteReader();
								while (sql_reader.Read())
								{
									strid								= sql_reader.GetValue(0).ToString();	// teDB_FIELD.ID,		
									strinner_id							= sql_reader.GetValue(1).ToString();	// teDB_FIELD.INNER_ID,
									strtray_id							= sql_reader.GetValue(2).ToString();	// teDB_FIELD.TRAY_ID,	
									strlot_id							= sql_reader.GetValue(3).ToString();	// teDB_FIELD.LOT_ID,  
									strcell_id							= sql_reader.GetValue(4).ToString(); 	// teDB_FIELD.CELL_ID, 
									strrecipe_id						= sql_reader.GetValue(5).ToString();	// teDB_FIELD.RECIPE,	
									strpin_number						= sql_reader.GetValue(6).ToString();    // teDB_FIELD.PIN_NUMBER

									strjudge_opening_radius_a			= sql_reader.GetValue(7).ToString();    // teDB_FIELD.JUDGE_OPENING_RADIUS_A,         
									strreason_opening_radius_a			= sql_reader.GetValue(8).ToString();    // teDB_FIELD.REASON_OPENING_RADIUS_A,        
									strreason_opening_radius_a_detail	= sql_reader.GetValue(9).ToString();    // teDB_FIELD.REASON_OPENING_RADIUS_A_DETAIL, 
																											  
									strjudge_opening_radius_b			= sql_reader.GetValue(10).ToString();	// teDB_FIELD.JUDGE_OPENING_RADIUS_B,         
									strreason_opening_radius_b			= sql_reader.GetValue(11).ToString();	// teDB_FIELD.REASON_OPENING_RADIUS_B,         
									strreason_opening_radius_b_detail	= sql_reader.GetValue(12).ToString();   // teDB_FIELD.REASON_OPENING_RADIUS_B_DETAIL,  
																												
									strjudge_telecentric				= sql_reader.GetValue(13).ToString();	// teDB_FIELD.JUDGE_TELECENTRIC,              
									strreason_telecentric				= sql_reader.GetValue(14).ToString();	// teDB_FIELD.REASON_TELECENTRIC,             
									strreason_telecentric_detail		= sql_reader.GetValue(15).ToString();	// teDB_FIELD.REASON_TELECENTRIC_DETAIL,      
																												
									strjudge_3d_line_scan				= sql_reader.GetValue(16).ToString();   // teDB_FIELD.JUDGE_3D_LINE_SCAN,             
									strreason_3d_line_scan				= sql_reader.GetValue(17).ToString();   // teDB_FIELD.REASON_3D_LINE_SCAN,            
									strreason_3d_line_scan_detail		= sql_reader.GetValue(18).ToString();   // teDB_FIELD.REASON_3D_LINE_SCAN_DETAIL,     																															
									strreason_final					= sql_reader.GetValue(19).ToString();		// teDB_FIELD.REASON_FINAL

									xInspection_Data.tsDATA tsdata = new xInspection_Data.tsDATA();
									tsdata.strtable			= strsearch_table;
									tsdata.strcan_id		= strid;
									tsdata.strunique_id		= strinner_id;
									tsdata.strtray_id		= strtray_id;
									tsdata.strlot_id		= strlot_id;
									tsdata.strcell_id		= strcell_id;
									tsdata.strrecipe_id		= strrecipe_id;
									tsdata.strunit_no		= strpin_number;
									tsdata.nfinal_reason	= 0;

									Final_Judge_Update(strjudge_opening_radius_a,	strreason_opening_radius_a,	xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSA1,		ref tsdata.strjudge_opening_radiusa,	ref tsdata.nreason_opening_radiusa,	ref tsdata.strfinal_reason, ref tsdata.nfinal_reason, ref tsdata.strfinal_type);
									Final_Judge_Update(strjudge_opening_radius_b,	strreason_opening_radius_b,	xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSB1,		ref tsdata.strjudge_opening_radiusb,	ref tsdata.nreason_opening_radiusb,	ref tsdata.strfinal_reason, ref tsdata.nfinal_reason, ref tsdata.strfinal_type);
									Final_Judge_Update(strjudge_telecentric,		strreason_telecentric,		xInspection_Data.teINSPECTION_MODULE.TELECENTRIC1,			ref tsdata.strjudge_telecentric,		ref tsdata.nreason_telecentric,		ref tsdata.strfinal_reason, ref tsdata.nfinal_reason, ref tsdata.strfinal_type);
									Final_Judge_Update(strjudge_3d_line_scan,		strreason_3d_line_scan,		xInspection_Data.teINSPECTION_MODULE.TD_SCAN1,			ref tsdata.strjudge_3d_line_scan,		ref tsdata.nreason_3d_line_scan,	ref tsdata.strfinal_reason, ref tsdata.nfinal_reason, ref tsdata.strfinal_type);
									

									dtData1[strid]			= tsdata;
									dtData2[strinner_id]	= tsdata;
								}
							}
						}
					}

					foreach (KeyValuePair<string, xInspection_Data.tsDATA> key_value in dtData1) ltID.Remove(key_value.Key);

					if (ncount_search_id_origin == dtData1.Count) break;
				}

				sb.Clear();
				sb.AppendFormat("{0} ==> Count : {1}, {2}, {3}\n", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), ltID.Count, dtData1.Count, dtData2.Count);

				foreach (KeyValuePair<string, xInspection_Data.tsDATA> key_value in dtData1)
				{
					sb.AppendFormat("CANID[{0}] UNIQUE_ID[{1}] RECIPE[{2}] LOT[{3}] TRAY[{4}] UNIT[{5}] OPENR_A[{6},{7}] OPENR_B[{8},{9}] TELECENTRIC[{10},{11}] 3DSCAN[{12},{13}] FINAL[{14},{15},{16}]\n",
								key_value.Value.strcan_id,					key_value.Value.strunique_id, key_value.Value.strrecipe_id, key_value.Value.strlot_id, key_value.Value.strtray_id, key_value.Value.strunit_no,
								key_value.Value.strjudge_opening_radiusa,	key_value.Value.nreason_opening_radiusa,
								key_value.Value.strjudge_opening_radiusb,	key_value.Value.nreason_opening_radiusb,
								key_value.Value.strjudge_telecentric,		key_value.Value.nreason_telecentric,
								key_value.Value.strjudge_3d_line_scan,		key_value.Value.nreason_3d_line_scan,
								key_value.Value.strfinal_reason,			key_value.Value.nfinal_reason, key_value.Value.strfinal_type);
				}

				string strwrite_file;
				xUtility_Path xpath = new xUtility_Path();
				xpath._Make_Path("log\\db_sync.log", out strwrite_file);
				using (StreamWriter sw = new StreamWriter(strwrite_file, false, Encoding.Default))
				{
					sw.Write(sb.ToString());
				}

				m_log._Write("xDB.Select_Inspection_Data({0}, {1}, {2}) End", ltID.Count, dtData1.Count, dtData2.Count);

			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "xDB.Select_Inspection_Data({0}) Fail", ltID.Count);
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SCH_DB_UPDATE_ERROR, string.Format("xDB.Select_Inspection_Data(idList[{0}]) Failed.", ltID.Count));

				return -1;
			}

			return 1;
		}

		public static int				Insert_ID(string strTable_Name, string strStart_ID, string strEnd_ID)
		{
			try
			{
				int nstart_id	= int.Parse(strStart_ID);
				int nend_id		= int.Parse(strEnd_ID);
				StringBuilder sb = new StringBuilder();
				for (int nid = nstart_id; nid <= nend_id; nid++)
				{
					if (sb.Length > 0)	sb.Append(",");
					sb.AppendFormat("({0})", nid);
				}

				using (MySqlConnection sql_connection = new MySqlConnection(m_strconnection_string_db_yes))
				{
					using (MySqlCommand sql_command	= sql_connection.CreateCommand())
					{
						sql_connection.Open();

						sql_command.CommandText	= string.Format("INSERT INTO `{0}`(`ID`) VALUES{1};", strTable_Name, sb.ToString());
						sql_command.ExecuteNonQuery();
					}
				}
			}
			catch (Exception ex)
			{
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SCH_DB_UPDATE_ERROR, "- Insert_ID");

				xUtility_Ex_Log._Write(m_log, ex, "xDB.Insert_ID({0}, {1}, {2}) Fail", strTable_Name, strStart_ID, strEnd_ID);

				return -1;
			}

			return 1;
		}

		public static int				Insert_ID(string strTable_Name, int nStart_ID, int nEnd_ID)
		{
			try
			{
				StringBuilder sb = new StringBuilder();
				for (int nid = nStart_ID; nid <= nEnd_ID; nid++)
				{
					if (sb.Length > 0)	sb.Append(",");
					sb.AppendFormat("({0})", nid);
				}

				using (MySqlConnection sql_connection = new MySqlConnection(m_strconnection_string_db_yes))
				{
					using (MySqlCommand sql_command	= sql_connection.CreateCommand())
					{
						sql_connection.Open();

						sql_command.CommandText	= string.Format("INSERT INTO `{0}`(`ID`) VALUES{1};", strTable_Name, sb.ToString());
						sql_command.ExecuteNonQuery();
					}
				}
			}
			catch (Exception ex)
			{
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SCH_DB_UPDATE_ERROR, "- Insert_ID");

				xUtility_Ex_Log._Write(m_log, ex, "xDB.Insert_ID({0}, {1}, {2}) Fail", strTable_Name, nStart_ID, nEnd_ID);

				return -1;
			}

			return 1;
		}

		public static int				Insert_ID(string strTable_Name, List<int> ltID)
		{
			try
			{
				StringBuilder sb = new StringBuilder();
				foreach (int nid in ltID)
				{
					if (sb.Length > 0)	sb.Append(",");
					sb.AppendFormat("({0})", nid);
				}

				using (MySqlConnection sql_connection = new MySqlConnection(m_strconnection_string_db_yes))
				{
					using (MySqlCommand sql_command	= sql_connection.CreateCommand())
					{
						sql_connection.Open();

						sql_command.CommandText	= string.Format("INSERT INTO `{0}`(`ID`) VALUES{1};", strTable_Name, sb.ToString());
						sql_command.ExecuteNonQuery();
					}
				}
			}
			catch (Exception ex)
			{
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SCH_DB_UPDATE_ERROR, "- Insert_ID");

				xUtility_Ex_Log._Write(m_log, ex, "xDB.Insert_ID({0}, {1}) Fail", strTable_Name, ltID.Count);

				return -1;
			}

			return 1;
		}

		public static int				Insert_ID(string strTable_Name, List<string> ltID)
		{
			try
			{
				StringBuilder sb = new StringBuilder();
				foreach (string strid in ltID)
				{
					if (sb.Length > 0)	sb.Append(",");
					sb.AppendFormat("({0})", strid);
				}

				using (MySqlConnection sql_connection = new MySqlConnection(m_strconnection_string_db_yes))
				{
					using (MySqlCommand sql_command	= sql_connection.CreateCommand())
					{
						sql_connection.Open();

						sql_command.CommandText	= string.Format("INSERT INTO `{0}`(`ID`) VALUES{1};", strTable_Name, sb.ToString());
						sql_command.ExecuteNonQuery();
					}
				}
			}
			catch (Exception ex)
			{
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SCH_DB_UPDATE_ERROR, "- Insert_ID");

				xUtility_Ex_Log._Write(m_log, ex, "xDB.Insert_ID({0}, {1}) Fail", strTable_Name, ltID.Count);

				return -1;
			}

			return 1;
		}

		public static int				Insert_ID(string strTable_Name, string strDate_Time, int nStart_ID, int nInsert_Count,
												  string strInnerID_Date_Time, string strLotID, string strTrayID, string strRecipe)
		{
			try
			{
				int npin_number = -1;
				StringBuilder sb = new StringBuilder();
				for (int nid = nStart_ID; nid < (nStart_ID + nInsert_Count); nid++)
				{
					if (sb.Length > 0)
					{
						sb.Append(",");
						sb.AppendLine();
					}

					npin_number++;
					sb.AppendFormat("({0}, '{1}', '{2}_{3:000}', '{4}', '{5}', '{6}', {7}, {8})", 
									nid, 
									strDate_Time, 
									strInnerID_Date_Time, 
									npin_number + 1,
									strLotID,
									strTrayID, 
									strRecipe,
									npin_number + 11,
									npin_number + 1);
				}

				using (MySqlConnection sql_connection = new MySqlConnection(m_strconnection_string_db_yes))
				{
					using (MySqlCommand sql_command	= sql_connection.CreateCommand())
					{
						sql_connection.Open();

						sql_command.CommandText	= string.Format("INSERT INTO `{0}`(`{1}`,`{2}`,`{3}`,`{4}`,`{5}`,`{6}`,`{7}`,`{8}`) VALUES{9};", 
																strTable_Name, teDB_FIELD.ID, teDB_FIELD.DATE_TIME, teDB_FIELD.INNER_ID, 
																teDB_FIELD.TRAY_ID, teDB_FIELD.LOT_ID, teDB_FIELD.RECIPE, teDB_FIELD.CELL_INDEX, teDB_FIELD.PIN_NUMBER, sb.ToString());
						sql_command.ExecuteNonQuery();
					}
				}
			}
			catch (Exception ex)
			{
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SCH_DB_UPDATE_ERROR, "- Insert_ID");

				xUtility_Ex_Log._Write(m_log, ex, "xDB.Insert_ID({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}) Fail", 
												   strTable_Name, strDate_Time, nStart_ID, nInsert_Count, strInnerID_Date_Time, strLotID, strTrayID, strRecipe);

				return -1;
			}

			return 1;
		}

		public static int				Insert_ID(string strTable_Name, string strDate_Time, int nStart_ID, int nInsert_Count, string strInnerID_Date_Time, 
												  string strTrayID, string strLotID, string strRecipe, string strRunMode)
		{
			try
			{
				int npin_number = -1;
				StringBuilder sb = new StringBuilder();
				for (int nid = nStart_ID; nid < (nStart_ID + nInsert_Count); nid++)
				{
					if (sb.Length > 0)
					{
						sb.Append(",");
						sb.AppendLine();
					}

					npin_number++;
					// VALUES 순서: ID, DATE_TIME, INNER_ID, TRAY_ID, LOT_ID, RECIPE, CELL_INDEX, PIN_NUMBER, RUN_MODE
					sb.AppendFormat("({0}, '{1}', '{2}_{3:000}', '{4}', '{5}', '{6}', {7}, {8}, '{9}')",
									nid,
									strDate_Time,
									strInnerID_Date_Time,
									npin_number + 1,
									strTrayID, // TRAY_ID
									strLotID, // LOT_ID
									strRecipe, // RECIPE
									npin_number + 11, // CELL_INDEX
									npin_number + 1, // PIN_NUMBER
									strRunMode); // RUN_MODE
				}

				using (MySqlConnection sql_connection = new MySqlConnection(m_strconnection_string_db_yes))
				{
					using (MySqlCommand sql_command = sql_connection.CreateCommand())
					{
						sql_connection.Open();

						sql_command.CommandText = string.Format("INSERT INTO `{0}`(`{1}`,`{2}`,`{3}`,`{4}`,`{5}`,`{6}`,`{7}`,`{8}`,`{9}`) VALUES{10};",
																strTable_Name,teDB_FIELD.ID, teDB_FIELD.DATE_TIME, teDB_FIELD.INNER_ID,
																teDB_FIELD.TRAY_ID, teDB_FIELD.LOT_ID, teDB_FIELD.RECIPE, teDB_FIELD.CELL_INDEX, teDB_FIELD.PIN_NUMBER, teDB_FIELD.RUN_MODE,
					sb.ToString());
						sql_command.ExecuteNonQuery();
					}
				}
			}
			catch (Exception ex)
			{
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SCH_DB_UPDATE_ERROR, "- Insert_ID");

				xUtility_Ex_Log._Write(m_log, ex, "xDB.Insert_ID({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}) Fail",
												   strTable_Name, strDate_Time, nStart_ID, nInsert_Count, strInnerID_Date_Time, strLotID, strTrayID, strRecipe);

				return -1;
			}

			return 1;
		}

		public static int				Insert_ID(string strTable_Name, List<string> ltlotid, string strDate_Time, int nStart_ID, int nInsert_Count, string strInnerID_Date_Time, string strTrayID, string strRecipe, string strRun_Mode)
		{
			try
			{
				int npin_number = -1;
				StringBuilder sb = new StringBuilder();
				for (int nid = nStart_ID; nid < (nStart_ID + nInsert_Count); nid++)
				{
					if (sb.Length > 0)
					{
						sb.Append(",");
						sb.AppendLine();
					}

					npin_number++;
					sb.AppendFormat("({0},'{1}','{2}_{3:000}','{4}','{5}','{6}',{7},{8},'{9}')",
									nid,
									strDate_Time,
									strInnerID_Date_Time,
									npin_number + 1,
									strTrayID,
									ltlotid[nid - nStart_ID],
									strRecipe,
									npin_number + 1,
									npin_number + 1,
									strRun_Mode);
				}

				using (MySqlConnection sql_connection = new MySqlConnection(m_strconnection_string_db_yes))
				{
					using (MySqlCommand sql_command = sql_connection.CreateCommand())
					{
						sql_connection.Open();

						sql_command.CommandText = string.Format("INSERT INTO `{0}`(`{1}`,`{2}`,`{3}`,`{4}`,`{5}`,`{6}`,`{7}`,`{8}`,`{9}`) VALUES{10};",
																strTable_Name, teDB_FIELD.ID, teDB_FIELD.DATE_TIME, teDB_FIELD.INNER_ID, teDB_FIELD.TRAY_ID, teDB_FIELD.LOT_ID, teDB_FIELD.RECIPE, teDB_FIELD.CELL_INDEX,
																teDB_FIELD.PIN_NUMBER, teDB_FIELD.RUN_MODE, sb.ToString());
						sql_command.ExecuteNonQuery();
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "xDB.Insert_ID({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}) Fail", strTable_Name, strDate_Time, nStart_ID, nInsert_Count, strInnerID_Date_Time, strTrayID, strRecipe, strRun_Mode);
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SCH_DB_UPDATE_ERROR, string.Format("xDB.Insert_ID({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}) Failed.", strTable_Name, strDate_Time, nStart_ID, nInsert_Count, strInnerID_Date_Time, strTrayID, strRecipe, strRun_Mode));

				return -1;
			}

			return 1;
		}

		public static int				Update(string strTable_Name, int nID, teDB_FIELD teDB_Field, string strValue)
		{
			try
			{
				using (MySqlConnection sql_connection = new MySqlConnection(m_strconnection_string_db_yes))
				{
					using (MySqlCommand sql_command	= sql_connection.CreateCommand())
					{
						sql_connection.Open();
						
						sql_command.CommandText	= string.Format("UPDATE `{0}` SET {1} = '{2}' WHERE ID = {3};", strTable_Name, teDB_Field, strValue, nID);
						sql_command.ExecuteNonQuery();
					}
				}
			}
			catch (Exception ex)
			{
				string strerrormsg = string.Format("xDB.Update({0}, {1}, {2}, {3}) Fail", strTable_Name, nID, teDB_Field, strValue);

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SCH_DB_UPDATE_ERROR, strerrormsg);

				xUtility_Ex_Log._Write(m_log, ex, strerrormsg);

				return -1;
			}

			return 1;
		}

		public static int				Update(string strTable_Name, string strID, teDB_FIELD teDB_Field, string strValue)
		{
			try
			{
				using (MySqlConnection sql_connection = new MySqlConnection(m_strconnection_string_db_yes))
				{
					using (MySqlCommand sql_command	= sql_connection.CreateCommand())
					{
						sql_connection.Open();
						
						sql_command.CommandText	= string.Format("UPDATE `{0}` SET {1} = '{2}' WHERE ID = {3};", strTable_Name, teDB_Field, strValue, strID);
						sql_command.ExecuteNonQuery();
					}
				}
			}
			catch (Exception ex)
			{
				string strerrormsg = string.Format("xDB.Update({0}, {1}, {2}, {3}) Fail", strTable_Name, strID, teDB_Field, strValue);

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SCH_DB_UPDATE_ERROR, strerrormsg);

				xUtility_Ex_Log._Write(m_log, ex, strerrormsg);

				return -1;
			}

			return 1;
		}

		public static int				Update(string strTable_Name, List<int> ltID, teDB_FIELD teDB_Field, string strValue)
		{
			try
			{
				StringBuilder sb_where = new StringBuilder();
				foreach (int nid in ltID)
				{
					if (sb_where.Length > 0)	sb_where.Append(" || ");
					sb_where.AppendFormat("ID = {0}", nid);
				}

				using (MySqlConnection sql_connection = new MySqlConnection(m_strconnection_string_db_yes))
				{
					using (MySqlCommand sql_command	= sql_connection.CreateCommand())
					{
						sql_connection.Open();
						
						sql_command.CommandText	= string.Format("UPDATE `{0}` SET {1} = '{2}' WHERE {3};", strTable_Name, teDB_Field, strValue, sb_where.ToString());
						sql_command.ExecuteNonQuery();
					}
				}
			}
			catch (Exception ex)
			{
				string strerrormsg = string.Format("xDB.Update_N({0}, {1}, {2}, {3}) Fail", strTable_Name, ltID.Count, teDB_Field, strValue);

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SCH_DB_UPDATE_ERROR, strerrormsg);

				xUtility_Ex_Log._Write(m_log, ex, strerrormsg);

				return -1;
			}

			return 1;
		}

		public static int				Update(string strTable_Name, List<string> ltID, teDB_FIELD teDB_Field, string strValue)
		{
			try
			{
				StringBuilder sb_where = new StringBuilder();
				foreach (string strid in ltID)
				{
					if (sb_where.Length > 0)	sb_where.Append(" || ");
					sb_where.AppendFormat("ID = {0}", strid);
				}

				using (MySqlConnection sql_connection = new MySqlConnection(m_strconnection_string_db_yes))
				{
					using (MySqlCommand sql_command	= sql_connection.CreateCommand())
					{
						sql_connection.Open();
						
						sql_command.CommandText	= string.Format("UPDATE `{0}` SET {1} = '{2}' WHERE {3};", strTable_Name, teDB_Field, strValue, sb_where.ToString());
						sql_command.ExecuteNonQuery();
					}
				}
			}
			catch (Exception ex)
			{
				string strerrormsg = string.Format("xDB.Update_N({0}, {1}, {2}, {3}) Fail", strTable_Name, ltID.Count, teDB_Field, strValue);

				m_alarm._Set_Post((int)xDefine.teALARM_NO.SCH_DB_UPDATE_ERROR, strerrormsg);

				xUtility_Ex_Log._Write(m_log, ex, strerrormsg);

				return -1;
			}

			return 1;
		}

		public static int				Update_DateTime(string strTable_Name, int nID, teDB_FIELD teDB_Field)
		{
			try
			{
				using (MySqlConnection sql_connection = new MySqlConnection(m_strconnection_string_db_yes))
				{
					using (MySqlCommand sql_command	= sql_connection.CreateCommand())
					{
						sql_connection.Open();
						
						sql_command.CommandText	= string.Format("UPDATE `{0}` SET {1} = '{2}' WHERE ID = {3};", strTable_Name, teDB_Field, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), nID);
						sql_command.ExecuteNonQuery();
					}
				}
			}
			catch (Exception ex)
			{
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SCH_DB_UPDATE_ERROR, "- Update_DateTime");

				xUtility_Ex_Log._Write(m_log, ex, "xDB.Update_DateTime({0}, {1}, {2}) Fail", strTable_Name, nID, teDB_Field);

				return -1;
			}

			return 1;
		}

		public static int				Update_DateTime(string strTable_Name, string strID, teDB_FIELD teDB_Field)
		{
			try
			{
				using (MySqlConnection sql_connection = new MySqlConnection(m_strconnection_string_db_yes))
				{
					using (MySqlCommand sql_command	= sql_connection.CreateCommand())
					{
						sql_connection.Open();
						
						sql_command.CommandText	= string.Format("UPDATE `{0}` SET {1} = '{2}' WHERE ID = {3};", strTable_Name, teDB_Field, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), strID);
						sql_command.ExecuteNonQuery();
					}
				}
			}
			catch (Exception ex)
			{
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SCH_DB_UPDATE_ERROR, "- Update_DateTime");

				xUtility_Ex_Log._Write(m_log, ex, "xDB.Update_DateTime({0}, {1}, {2}) Fail", strTable_Name, strID, teDB_Field);

				return -1;
			}

			return 1;
		}

		public static int				Update(string strTable_Name, int nID, List<teDB_FIELD> ltDB_Field, List<string> ltValue)
		{
			try
			{
				StringBuilder sb_set = new StringBuilder();
				for (int nindex = 0; nindex < ltDB_Field.Count; nindex++)
				{
					if (sb_set.Length > 0)	sb_set.Append(", ");
					sb_set.AppendFormat("{0} = '{1}'", ltDB_Field[nindex], ltValue[nindex]);
				}

				using (MySqlConnection sql_connection = new MySqlConnection(m_strconnection_string_db_yes))
				{
					using (MySqlCommand sql_command	= sql_connection.CreateCommand())
					{
						sql_connection.Open();
						
						sql_command.CommandText	= string.Format("UPDATE `{0}` SET {1} WHERE ID = {2};", strTable_Name, sb_set.ToString(), nID);
						sql_command.ExecuteNonQuery();
					}
				}
			}
			catch (Exception ex)
			{
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SCH_DB_UPDATE_ERROR, "- Update");

				xUtility_Ex_Log._Write(m_log, ex, "xDB.Update({0}, {1}, {2}, {3}) Fail", strTable_Name, nID, ltDB_Field.Count, ltValue.Count);

				return -1;
			}

			return 1;
		}

		public static int				Update(string strTable_Name, string strID, List<teDB_FIELD> ltDB_Field, List<string> ltValue)
		{
			try
			{
				StringBuilder sb_set = new StringBuilder();
				for (int nindex = 0; nindex < ltDB_Field.Count; nindex++)
				{
					if (sb_set.Length > 0)	sb_set.Append(", ");
					sb_set.AppendFormat("{0} = '{1}'", ltDB_Field[nindex], ltValue[nindex]);
				}

				using (MySqlConnection sql_connection = new MySqlConnection(m_strconnection_string_db_yes))
				{
					using (MySqlCommand sql_command	= sql_connection.CreateCommand())
					{
						sql_connection.Open();
						
						sql_command.CommandText	= string.Format("UPDATE `{0}` SET {1} WHERE ID = {2};", strTable_Name, sb_set.ToString(), strID);
						sql_command.ExecuteNonQuery();
					}
				}
			}
			catch (Exception ex)
			{
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SCH_DB_UPDATE_ERROR, "- Update");

				xUtility_Ex_Log._Write(m_log, ex, "xDB.Update({0}, {1}, {2}, {3}) Fail", strTable_Name, strID, ltDB_Field.Count, ltValue.Count);

				return -1;
			}

			return 1;
		}

		public static int				Update(string strTable_Name, List<int> ltID, List<teDB_FIELD> ltDB_Field, List<string> ltValue)
		{
			try
			{
				StringBuilder sb_where = new StringBuilder();
				foreach (int nid in ltID)
				{
					if (sb_where.Length > 0)	sb_where.Append(" || ");
					sb_where.AppendFormat("ID = {0}", nid);
				}

				StringBuilder sb_set = new StringBuilder();
				for (int nindex = 0; nindex < ltDB_Field.Count; nindex++)
				{
					if (sb_set.Length > 0)	sb_set.Append(", ");
					sb_set.AppendFormat("{0} = '{1}'", ltDB_Field[nindex], ltValue[nindex]);
				}

				using (MySqlConnection sql_connection = new MySqlConnection(m_strconnection_string_db_yes))
				{
					using (MySqlCommand sql_command	= sql_connection.CreateCommand())
					{
						sql_connection.Open();
						
						sql_command.CommandText	= string.Format("UPDATE `{0}` SET {1} WHERE {2};", strTable_Name, sb_set.ToString(), sb_where.ToString());
						sql_command.ExecuteNonQuery();
					}
				}
			}
			catch (Exception ex)
			{
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SCH_DB_UPDATE_ERROR, "- Update");

				xUtility_Ex_Log._Write(m_log, ex, "xDB.Update_N({0}, {1}, {2}, {3}) Fail", strTable_Name, ltID.Count, ltDB_Field.Count, ltValue.Count);

				return -1;
			}

			return 1;
		}

		public static int				Update(string strTable_Name, List<string> ltID, List<teDB_FIELD> ltDB_Field, List<string> ltValue)
		{
			try
			{
				StringBuilder sb_where = new StringBuilder();
				foreach (string strid in ltID)
				{
					if (sb_where.Length > 0)	sb_where.Append(" || ");
					sb_where.AppendFormat("ID = {0}", strid);
				}

				StringBuilder sb_set = new StringBuilder();
				for (int nindex = 0; nindex < ltDB_Field.Count; nindex++)
				{
					if (sb_set.Length > 0)	sb_set.Append(", ");
					sb_set.AppendFormat("{0} = '{1}'", ltDB_Field[nindex], ltValue[nindex]);
				}

				using (MySqlConnection sql_connection = new MySqlConnection(m_strconnection_string_db_yes))
				{
					using (MySqlCommand sql_command	= sql_connection.CreateCommand())
					{
						sql_connection.Open();
						
						sql_command.CommandText	= string.Format("UPDATE `{0}` SET {1} WHERE {2};", strTable_Name, sb_set.ToString(), sb_where.ToString());
						sql_command.ExecuteNonQuery();
					}
				}
			}
			catch (Exception ex)
			{
				m_alarm._Set_Post((int)xDefine.teALARM_NO.SCH_DB_UPDATE_ERROR, "- Update");

				xUtility_Ex_Log._Write(m_log, ex, "xDB.Update_N({0}, {1}, {2}, {3}) Fail", strTable_Name, ltID.Count, ltDB_Field.Count, ltValue.Count);

				return -1;
			}

			return 1;
		}

		public static Dictionary<string, tsOK_PICKER_DB_CHECK>	Check_Final_Judge_OK(string strTable_Name, List<string> ltID)
		{
			Dictionary<string, tsOK_PICKER_DB_CHECK> dtresult = new Dictionary<string, tsOK_PICKER_DB_CHECK>();

			try
			{
				StringBuilder sb = new StringBuilder();
				sb.Clear();
				foreach (string strid in ltID)
				{
					if (sb.Length > 0)	sb.Append(" || ");
					sb.AppendFormat("{0} = {1}", teDB_FIELD.ID, strid);
				}

				if (Is_Table(strTable_Name) > 0)
				{
					List<string> ltget_id = new List<string>();
					using (MySqlConnection sql_connection = new MySqlConnection(m_strconnection_string_db_yes))
					{
						using (MySqlCommand sql_command	= sql_connection.CreateCommand())
						{
							sql_connection.Open();
							sql_command.CommandText	= string.Format("SELECT {0}, {1}, {2}, {3} FROM `{4}` WHERE {5}", 
																	teDB_FIELD.ID, teDB_FIELD.JUDGE_FINAL, teDB_FIELD.REASON_FINAL, teDB_FIELD.FINAL_TYPE, strTable_Name, sb.ToString());

							MySqlDataReader sql_reader = sql_command.ExecuteReader();
							while (sql_reader.Read())
							{
								tsOK_PICKER_DB_CHECK tsresult	= new tsOK_PICKER_DB_CHECK();
								tsresult.strid					= sql_reader.GetValue(0).ToString();
								tsresult.strjudge				= sql_reader.GetValue(1).ToString();
								tsresult.strreason				= sql_reader.GetValue(2).ToString();
								tsresult.strtype				= sql_reader.GetValue(3).ToString();
								ltget_id.Add(tsresult.strid);
								if (tsresult.strjudge.Equals("OK", StringComparison.CurrentCultureIgnoreCase) != true)
								{
									dtresult[tsresult.strid]	= tsresult;

									m_log._Write("xDB.Check_Final_Judge_OK() Error : ID[{0}], JUDGE[{1}], REASON[{2}], TYPE[{3}]", tsresult.strid, tsresult.strjudge, tsresult.strreason, tsresult.strtype);
								}
							}
						}
					}

					foreach (string strid in ltID)
					{
						if (ltget_id.Contains(strid) != true)
						{
							tsOK_PICKER_DB_CHECK tsresult	= new tsOK_PICKER_DB_CHECK();
							tsresult.strid					= strid;
							tsresult.strjudge				= "X";
							tsresult.strreason				= "X";
							tsresult.strtype				= "X";
							dtresult[tsresult.strid]		= tsresult;

							m_log._Write("xDB.Check_Final_Judge_OK() Error : ID[{0}], JUDGE[{1}], REASON[{2}], TYPE[{3}]", tsresult.strid, tsresult.strjudge, tsresult.strreason, tsresult.strtype);
						}
					}
				}
				else
				{
					foreach (string strid in ltID)
					{
						tsOK_PICKER_DB_CHECK tsresult	= new tsOK_PICKER_DB_CHECK();
						tsresult.strid					= strid;
						tsresult.strjudge				= "X";
						tsresult.strreason				= "X";
						tsresult.strtype				= "X";
						dtresult[tsresult.strid]		= tsresult;

						m_log._Write("xDB.Check_Final_Judge_OK() Error : ID[{0}], JUDGE[{1}], REASON[{2}], TYPE[{3}]", tsresult.strid, tsresult.strjudge, tsresult.strreason, tsresult.strtype);
					}
				}
			}
			catch (Exception ex)
			{
				foreach (string strid in ltID)
				{
					if (dtresult.ContainsKey(strid) != true)
					{
						tsOK_PICKER_DB_CHECK tsresult	= new tsOK_PICKER_DB_CHECK();
						tsresult.strid					= strid;
						tsresult.strjudge				= "X";
						tsresult.strreason				= "X";
						tsresult.strtype				= "X";
						dtresult[tsresult.strid]		= tsresult;

						m_log._Write("xDB.Check_Final_Judge_OK() Error : ID[{0}], JUDGE[{1}], REASON[{2}], TYPE[{3}]", tsresult.strid, tsresult.strjudge, tsresult.strreason, tsresult.strtype);
					}
				}

				xUtility_Ex_Log._Write(m_log, ex, "xDB.Select_Inspection_Data{0}) Fail", ltID.Count);
			}

			return dtresult;
		}



		public static int				Queue_Enqueue_Create_DB(string strDB_Name)
		{
			try
			{
				tsQUEUE_DATA tsqueue	= new tsQUEUE_DATA();
				tsqueue.tetype			= teQUEUE_DATA_TYPE.CREATE_DB;
				tsqueue.strmake_name	= strDB_Name;
				m_xqueue._Enqueue(tsqueue);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "xDB.Queue_Enqueue_Create_DB({0}) Fail", strDB_Name);

				return -1;
			}

			return 1;
		}
		
		public static int				Queue_Enqueue_Create_Table(string strTable_Name)
		{
			try
			{
				tsQUEUE_DATA tsqueue	= new tsQUEUE_DATA();
				tsqueue.tetype			= teQUEUE_DATA_TYPE.CREATE_TABLE;
				tsqueue.strmake_name	= strTable_Name;
				m_xqueue._Enqueue(tsqueue);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "xDB.Queue_Enqueue_Create_Table({0}) Fail", strTable_Name);

				return -1;
			}

			return 1;
		}

		public static int				Queue_Enqueue_Insert(string strTable_Name, List<string> ltlotid, string strDate_Time, int nID_Start, int nID_Count, string strInnerID_Date_Time, string strTrayID, string strRecipe, string strRun_Mode)
		{
			try
			{
				tsQUEUE_DATA tsqueue				= new tsQUEUE_DATA();
				tsqueue.tetype						= teQUEUE_DATA_TYPE.INSERT;
				tsqueue.strdate_time				= strDate_Time;
				tsqueue.strtable_name				= strTable_Name;
				tsqueue.ninsert_start_id			= nID_Start;
				tsqueue.ninsert_count				= nID_Count;
				tsqueue.strinsert_innerid_date_time = strInnerID_Date_Time;
				tsqueue.ltstrinsert_lotid			= ltlotid;
				tsqueue.strinsert_trayid			= strTrayID;
				tsqueue.strinsert_recipe			= strRecipe;
				tsqueue.strinsert_run_mode			= strRun_Mode;
				m_xqueue._Enqueue(tsqueue);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "xDB.Queue_Enqueue_Insert({0}, {1}, {2}, {3}, {4}, {5}, {6}) Fail", strTable_Name, nID_Start, nID_Count, strInnerID_Date_Time, strTrayID, strRecipe, strRun_Mode);

				return -1;
			}

			return 1;
		}
		public static int				Queue_Enqueue_Insert(string strTable_Name, string strDate_Time, int nID_Start, int nID_Count, 
															 string strInnerID_Date_Time, string strLotID, string strTrayID, string strRecipe, string strRun_Mode)
		{
			try
			{
				tsQUEUE_DATA tsqueue				= new tsQUEUE_DATA();
				tsqueue.tetype						= teQUEUE_DATA_TYPE.INSERT;
				tsqueue.strdate_time				= strDate_Time;
				tsqueue.strtable_name				= strTable_Name;
				tsqueue.ninsert_start_id			= nID_Start;
				tsqueue.ninsert_count				= nID_Count;
				tsqueue.strinsert_innerid_date_time	= strInnerID_Date_Time;
				tsqueue.strinsert_lotid				= strLotID;
				tsqueue.strinsert_trayid			= strTrayID;
				tsqueue.strinsert_recipe			= strRecipe;
				tsqueue.strinsert_run_mode			= strRun_Mode;
				
				m_xqueue._Enqueue(tsqueue);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "xDB.Queue_Enqueue_Insert({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}) Fail", strTable_Name, nID_Start, nID_Count, strInnerID_Date_Time, strLotID, strTrayID, strRecipe, strRun_Mode);

				return -1;
			}

			return 1;
		}
		
		public static int				Queue_Enqueue_Update(string strTable_Name, int nID, teDB_FIELD teDB_Field, string strValue)
		{
			try
			{
				tsQUEUE_DATA tsqueue		= new tsQUEUE_DATA();
				tsqueue.tetype				= teQUEUE_DATA_TYPE.UPDATE_ID1_VALUE1;
				tsqueue.strtable_name		= strTable_Name;
				tsqueue.teupdate_db_field	= teDB_Field;
				tsqueue.strupdate_value		= strValue;
				tsqueue.strupdate_id		= nID.ToString();
				m_xqueue._Enqueue(tsqueue);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "xDB.Queue_Enqueue_Update({0}, {1}, {2}, {3}) Fail", strTable_Name, nID, teDB_Field, strValue);

				return -1;
			}

			return 1;
		}
		
		public static int				Queue_Enqueue_Update(string strTable_Name, string strID, teDB_FIELD teDB_Field, string strValue)
		{
			try
			{
				tsQUEUE_DATA tsqueue		= new tsQUEUE_DATA();
				tsqueue.tetype				= teQUEUE_DATA_TYPE.UPDATE_ID1_VALUE1;
				tsqueue.strtable_name		= strTable_Name;
				tsqueue.teupdate_db_field	= teDB_Field;
				tsqueue.strupdate_value		= strValue;
				tsqueue.strupdate_id		= strID;
				m_xqueue._Enqueue(tsqueue);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "xDB.Queue_Enqueue_Update({0}, {1}, {2}, {3}) Fail", strTable_Name, strID, teDB_Field, strValue);

				return -1;
			}

			return 1;
		}
		
		public static int				Queue_Enqueue_Update_DateTime(string strTable_Name, int nID, teDB_FIELD teDB_Field)
		{
			try
			{
				tsQUEUE_DATA tsqueue		= new tsQUEUE_DATA();
				tsqueue.tetype				= teQUEUE_DATA_TYPE.UPDATE_ID1_VALUE1;
				tsqueue.strtable_name		= strTable_Name;
				tsqueue.teupdate_db_field	= teDB_Field;
				tsqueue.strupdate_value		= DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
				tsqueue.strupdate_id		= nID.ToString();
				m_xqueue._Enqueue(tsqueue);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "xDB.Queue_Enqueue_Update_DateTime({0}, {1}, {2}) Fail", strTable_Name, nID, teDB_Field);

				return -1;
			}

			return 1;
		}
		
		public static int				Queue_Enqueue_Update_DateTime(string strTable_Name, string strID, teDB_FIELD teDB_Field)
		{
			try
			{
				tsQUEUE_DATA tsqueue		= new tsQUEUE_DATA();
				tsqueue.tetype				= teQUEUE_DATA_TYPE.UPDATE_ID1_VALUE1;
				tsqueue.strtable_name		= strTable_Name;
				tsqueue.teupdate_db_field	= teDB_Field;
				tsqueue.strupdate_value		= DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
				tsqueue.strupdate_id		= strID;
				m_xqueue._Enqueue(tsqueue);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "xDB.Queue_Enqueue_Update_DateTime({0}, {1}, {2}) Fail", strTable_Name, strID, teDB_Field);

				return -1;
			}

			return 1;
		}
		
		public static int				Queue_Enqueue_Update(string strTable_Name, int nID, List<teDB_FIELD> ltDB_Field, List<string> ltValue)
		{
			try
			{
				tsQUEUE_DATA tsqueue		= new tsQUEUE_DATA();
				tsqueue.tetype				= teQUEUE_DATA_TYPE.UPDATE_ID1_VALUEn;
				tsqueue.strtable_name		= strTable_Name;
				tsqueue.strupdate_id		= nID.ToString();
				tsqueue.ltupdate_db_field	= new List<teDB_FIELD>();
				tsqueue.ltupdate_value		= new List<string>();

				foreach (teDB_FIELD tedb_field in ltDB_Field)	tsqueue.ltupdate_db_field.Add(tedb_field);
				foreach (string strvalue in ltValue)			tsqueue.ltupdate_value.Add(strvalue);
				m_xqueue._Enqueue(tsqueue);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "xDB.Queue_Enqueue_Update({0}, {1}, {2}, {3}) Fail", strTable_Name, nID, ltDB_Field.Count, ltValue.Count);

				return -1;
			}

			return 1;
		}
		
		public static int				Queue_Enqueue_Update(string strTable_Name, string strID, List<teDB_FIELD> ltDB_Field, List<string> ltValue)
		{
			try
			{
				tsQUEUE_DATA tsqueue		= new tsQUEUE_DATA();
				tsqueue.tetype				= teQUEUE_DATA_TYPE.UPDATE_ID1_VALUEn;
				tsqueue.strtable_name		= strTable_Name;
				tsqueue.strupdate_id		= strID;
				tsqueue.ltupdate_db_field	= new List<teDB_FIELD>();
				tsqueue.ltupdate_value		= new List<string>();

				foreach (teDB_FIELD tedb_field in ltDB_Field)	tsqueue.ltupdate_db_field.Add(tedb_field);
				foreach (string strvalue in ltValue)			tsqueue.ltupdate_value.Add(strvalue);
				m_xqueue._Enqueue(tsqueue);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "xDB.Queue_Enqueue_Update({0}, {1}, {2}, {3}) Fail", strTable_Name, strID, ltDB_Field.Count, ltValue.Count);

				return -1;
			}

			return 1;
		}
		
		public static int				Queue_Enqueue_Update(string strTable_Name, List<int> ltID, teDB_FIELD teDB_Field, string strValue)
		{
			try
			{
				tsQUEUE_DATA tsqueue		= new tsQUEUE_DATA();
				tsqueue.tetype				= teQUEUE_DATA_TYPE.UPDATE_IDn_VALUE1;
				tsqueue.strtable_name		= strTable_Name;
				tsqueue.ltupdate_id			= new List<string>();

				foreach (int nid in ltID)	tsqueue.ltupdate_id.Add(nid.ToString());
				
				tsqueue.teupdate_db_field	= teDB_Field;
				tsqueue.strupdate_value		= strValue;
				m_xqueue._Enqueue(tsqueue);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "xDB.Queue_Enqueue_Update({0}, {1}, {2}, {3}) Fail", strTable_Name, ltID.Count, teDB_Field, strValue);

				return -1;
			}

			return 1;
		}
		
		public static int				Queue_Enqueue_Update(string strTable_Name, List<string> ltID, teDB_FIELD teDB_Field, string strValue)
		{
			try
			{
				tsQUEUE_DATA tsqueue		= new tsQUEUE_DATA();
				tsqueue.tetype				= teQUEUE_DATA_TYPE.UPDATE_IDn_VALUE1;
				tsqueue.strtable_name		= strTable_Name;
				tsqueue.ltupdate_id			= new List<string>();

				foreach (string strid in ltID)	tsqueue.ltupdate_id.Add(strid);
				
				tsqueue.teupdate_db_field	= teDB_Field;
				tsqueue.strupdate_value		= strValue;
				m_xqueue._Enqueue(tsqueue);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "xDB.Queue_Enqueue_Update({0}, {1}, {2}, {3}) Fail", strTable_Name, ltID.Count, teDB_Field, strValue);

				return -1;
			}

			return 1;
		}
		
		public static int				Queue_Enqueue_Update(string strTable_Name, List<int> ltID, List<teDB_FIELD> ltDB_Field, List<string> ltValue)
		{
			try
			{
				tsQUEUE_DATA tsqueue		= new tsQUEUE_DATA();
				tsqueue.tetype				= teQUEUE_DATA_TYPE.UPDATE_IDn_VALUEn;
				tsqueue.strtable_name		= strTable_Name;
				tsqueue.ltupdate_id			= new List<string>();
				tsqueue.ltupdate_db_field	= new List<teDB_FIELD>();
				tsqueue.ltupdate_value		= new List<string>();

				foreach (int nid in ltID)						tsqueue.ltupdate_id.Add(nid.ToString());
				foreach (teDB_FIELD tedb_field in ltDB_Field)	tsqueue.ltupdate_db_field.Add(tedb_field);
				foreach (string strvalue in ltValue)			tsqueue.ltupdate_value.Add(strvalue);
				
				m_xqueue._Enqueue(tsqueue);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "xDB.Queue_Enqueue_Update({0}, {1}, {2}, {3}) Fail", strTable_Name, ltID.Count, ltDB_Field.Count, ltValue.Count);

				return -1;
			}

			return 1;
		}
		
		public static int				Queue_Enqueue_Update(string strTable_Name, List<string> ltID, List<teDB_FIELD> ltDB_Field, List<string> ltValue)
		{
			try
			{
				tsQUEUE_DATA tsqueue		= new tsQUEUE_DATA();
				tsqueue.tetype				= teQUEUE_DATA_TYPE.UPDATE_IDn_VALUEn;
				tsqueue.strtable_name		= strTable_Name;
				tsqueue.ltupdate_id			= new List<string>();
				tsqueue.ltupdate_db_field	= new List<teDB_FIELD>();
				tsqueue.ltupdate_value		= new List<string>();

				foreach (string strid in ltID)					tsqueue.ltupdate_id.Add(strid);
				foreach (teDB_FIELD tedb_field in ltDB_Field)	tsqueue.ltupdate_db_field.Add(tedb_field);
				foreach (string strvalue in ltValue)			tsqueue.ltupdate_value.Add(strvalue);
				
				m_xqueue._Enqueue(tsqueue);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "xDB.Queue_Enqueue_Update({0}, {1}, {2}, {3}) Fail", strTable_Name, ltID.Count, ltDB_Field.Count, ltValue.Count);

				return -1;
			}

			return 1;
		}

		private static void				Thread_Queue(object oData)
		{
			Thread.Sleep(1000 * 3);

			int nday_old = 0, nqueue_size;
			tsQUEUE_DATA tsqueue;
			TimeSpan ts_sleep = new TimeSpan(5000);

			Queue_Enqueue_Create_DB(m_strdb_name);

			while (true)
			{
				Thread.Sleep(ts_sleep);

				try
				{
					if (DateTime.Now.Day != nday_old)
					{
						nday_old = DateTime.Now.Day;

						Queue_Enqueue_Create_Table("TB_" + DateTime.Now.ToString("yyyyMMdd"));
					}

					m_xqueue._Count(out nqueue_size);
					m_iv._Set(xCommon.tsIV.MAIN_DB, xCommon.tsIV.SUB_DB_QUEUE_SIZE, nqueue_size.ToString());
					if (nqueue_size < 1)
					{
						Thread.Sleep(10);

						continue;
					}
					
					tsqueue = (tsQUEUE_DATA)m_xqueue._Dequeue();

					switch (tsqueue.tetype)
					{
						case teQUEUE_DATA_TYPE.CREATE_DB:
							{
								if (Is_DB(tsqueue.strmake_name) < 0) Create_DB(tsqueue.strmake_name);


								string strtable;
								strtable = m_io._Get(gi.me.sLOT_LotID);
								if (Is_Table(strtable) < 0)			Create_Table(strtable);

							}		
							
							break;
						case teQUEUE_DATA_TYPE.CREATE_TABLE:			if (Is_Table(tsqueue.strmake_name) < 0)	Create_Table(tsqueue.strmake_name);											break;
						case teQUEUE_DATA_TYPE.INSERT:					Insert_ID(tsqueue.strtable_name, tsqueue.strdate_time, tsqueue.ninsert_start_id, tsqueue.ninsert_count,
																				  tsqueue.strinsert_innerid_date_time, tsqueue.strinsert_trayid, tsqueue.strinsert_lotid,tsqueue.strinsert_recipe, tsqueue.strinsert_run_mode); break;
						case teQUEUE_DATA_TYPE.UPDATE_ID1_VALUE1:		Update(tsqueue.strtable_name, tsqueue.strupdate_id, tsqueue.teupdate_db_field, tsqueue.strupdate_value);			break;
						case teQUEUE_DATA_TYPE.UPDATE_ID1_VALUEn:		Update(tsqueue.strtable_name, tsqueue.strupdate_id, tsqueue.ltupdate_db_field, tsqueue.ltupdate_value);				break;
						case teQUEUE_DATA_TYPE.UPDATE_IDn_VALUE1:		Update(tsqueue.strtable_name, tsqueue.ltupdate_id, tsqueue.teupdate_db_field, tsqueue.strupdate_value);				break;
						case teQUEUE_DATA_TYPE.UPDATE_IDn_VALUEn:		Update(tsqueue.strtable_name, tsqueue.ltupdate_id, tsqueue.ltupdate_db_field, tsqueue.ltupdate_value);				break;
					}
				}
				catch (Exception ex)
				{
					xUtility_Ex_Log._Write(m_log, ex, "xDB.Thread_Queue() Fail");

					Thread.Sleep(100);
				}
			}
		}

		private static int				Final_Judge_Update(string strJudge, string strReason, xInspection_Data.teINSPECTION_MODULE teModule, ref string strResult_Judge, ref int nResult_Reason, ref string strResult_Final_Reason, ref int nResult_Final_Reason, ref string strResult_Final_Type)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(strJudge) != true)
				{
					strResult_Judge = strJudge;
					if (string.IsNullOrWhiteSpace(strReason) != true)
					{
						nResult_Reason = xInspection_Data.Reason_Get_Priority(teModule, strJudge, strReason);
						if (nResult_Final_Reason == 0 ||
							(nResult_Reason > 0 &&
							 nResult_Final_Reason > nResult_Reason))
						{
							nResult_Final_Reason = nResult_Reason;
							if (nResult_Reason > 0)
							{
								strResult_Final_Reason = strReason;
								strResult_Final_Type = teModule.ToString();
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "xDB.Final_Judge_Update() Fail");
				return -1;
			}
			return 1;
		}
	}
}
