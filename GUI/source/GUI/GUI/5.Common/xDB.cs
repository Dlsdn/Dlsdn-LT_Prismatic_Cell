using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;
using EF.Computer;
using EF.Factory;
using EF.Utility;
using IO_INFO;



namespace GUI
{
	public class xDB
	{
		public enum teDB_FIELD
		{
			ID = 0,
			DATE_TIME,
			CELL_LOAD_DATE_TIME,
			CELL_UNLOAD_DATE_TIME,
			PRESS_NO,
			INNER_ID,
			CELL_ID,
			TRAY_ID,
			LOT_ID,
			RECIPE,
			CELL_INDEX,
			PIN_NUMBER,

			//SIDE
			JUDGE_SIDE,
			REASON_SIDE,
			REASON_SIDE_DETAIL,
			//SHORT
			JUDGE_SHORT,
			REASON_SHORT,
			//BOTTOM
			JUDGE_BOTTOM,
			REASON_BOTTOM,
			REASON_BOTTOM_DETAIL,
			//MAT3D
			JUDGE_MAT3D,
			REASON_MAT3D,
			REASON_MAT3D_DETAIL,
			//INSIDE
			JUDGE_INSIDE,
			REASON_INSIDE,
			REASON_INSIDE_DETAIL,

			//INSIDEAIF
			JUDGE_INSIDEAIF,
			REASON_INSIDEAIF,
			REASON_INSIDEAIF_DETAIL,

			JUDGE_FINAL,
			REASON_FINAL,
			FINAL_TYPE,
			RUN_MODE,

			//MEASUERMENT
			SHORT_REGI,




		}



		private static iCommon_Log m_log	= null;
		
		private static string m_strdb_name = "", m_strconnection_string_db	= "";



		public static int				Set_Start(iFactory piFactory)
		{
			try
			{
				if (m_log == null)	
				{
					m_log	= piFactory._Get_Handle_Common_Log("gui_exception");
					
					string strseq_root;
					piFactory._Get_Handle_Module()._Get_Info(gm.SEQ, out strseq_root);

					string strconfig_file;
					xUtility_Path xpath = new xUtility_Path();
					xpath._Make_Path(strseq_root, "file\\cfg\\db.ini", out strconfig_file);
					if (xpath._Is_File(strconfig_file) < 0)	throw new Exception(string.Format("File path : {0}\nFile not exist", strconfig_file));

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
						m_strconnection_string_db = string.Format("SERVER={0};PORT={1};DATABASE={2};UID={3};PASSWORD={4};ALLOW USER VARIABLES=true;CHARSET=utf8;",
																  strip, strport, m_strdb_name, struser, strpassword);
					else
						m_strconnection_string_db = string.Format("SERVER={0};PORT={1};DATABASE={2};UID={3};PASSWORD={4};ALLOW USER VARIABLES=true;",
																  strip, strport, m_strdb_name, struser, strpassword);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "xDB.Set_Start() Fail");
			}

			return -1;
		}



		public static int				Is_Table(string strTable_Name)
		{
			int nresult = -1;

			try
			{
				using (MySqlConnection sql_connection = new MySqlConnection(m_strconnection_string_db))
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
				xUtility_Ex_Log._Write(m_log, ex, "xDB.Is_Table({0}) Fail", strTable_Name);
			}

			return nresult;
		}



		public static MySqlDataReader	Select_Image(string strTable_Name, List<string> ltID, MySqlConnection sqlConnection, MySqlCommand sqlCommand)
		{
			try
			{
				StringBuilder sb = new StringBuilder();
				foreach (string strid in ltID)
				{
					if (sb.Length > 0)	sb.Append(" || ");
					sb.AppendFormat("{0} = ({1})", teDB_FIELD.ID, strid);
				}

				sqlConnection			= new MySqlConnection(m_strconnection_string_db);
				sqlCommand				= sqlConnection.CreateCommand();
				sqlConnection.Open();
				sqlCommand.CommandText	= string.Format("SELECT {0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}, {12}, {13}, {14}, {15}, {16},{17},{18} FROM `{19}` WHERE {20}", 
														teDB_FIELD.ID, teDB_FIELD.INNER_ID, teDB_FIELD.CELL_ID, teDB_FIELD.TRAY_ID, teDB_FIELD.LOT_ID, teDB_FIELD.RECIPE, teDB_FIELD.PIN_NUMBER, 
														teDB_FIELD.JUDGE_SIDE, teDB_FIELD.JUDGE_BOTTOM, teDB_FIELD.JUDGE_INSIDE, teDB_FIELD.JUDGE_INSIDEAIF,
														teDB_FIELD.REASON_SIDE, teDB_FIELD.REASON_BOTTOM, teDB_FIELD.REASON_INSIDE, teDB_FIELD.REASON_INSIDEAIF,
														teDB_FIELD.REASON_INSIDE_DETAIL, teDB_FIELD.REASON_BOTTOM_DETAIL, teDB_FIELD.REASON_SIDE_DETAIL, teDB_FIELD.REASON_INSIDEAIF_DETAIL,
														strTable_Name, sb.ToString());

				return sqlCommand.ExecuteReader();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "xDB.Select_Image({0}, {1}) Fail", strTable_Name, ltID.Count);
			}

			return null;
		}
	}
}
