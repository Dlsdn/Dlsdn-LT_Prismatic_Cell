using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;
using EF.Log;
using EF.Utility;



namespace PRODUCTION_YIELD_MONITORING
{
	class xDB
	{
		private xLog m_xlog									= null;
		private xUtility_Data_Confirm m_xdata_confirm		= new xUtility_Data_Confirm();

		private List<string> m_ltignore_reason_type			= new List<string>();

		private string m_strfield_name_date = "", m_strfield_name_lotid = "", m_strfield_name_recipe = "", m_strfield_name_press = "";



		public int											_Start(xLog pLog, List<string> ltIgnore_Reason_Type, string strField_Name_Date, string strField_Name_LotID, string strField_Name_Recipe, string strField_Name_Press)
		{
			m_xlog = pLog;

			try
			{
				m_ltignore_reason_type	= ltIgnore_Reason_Type;
				m_strfield_name_date	= strField_Name_Date;
				m_strfield_name_lotid	= strField_Name_LotID;
				m_strfield_name_recipe	= strField_Name_Recipe;
				m_strfield_name_press	= strField_Name_Press;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]xDB._Start() Fail");

				return -1;
			}

			return 1;
		}
		
		public int											_Ping(string strIP, string strPort, string strDB, string strUser, string strPassword)
		{
			try
			{
				string strconnection_string = string.Format("SERVER={0};PORT={1};DATABASE={2};UID={3};PASSWORD={4};ALLOW USER VARIABLES=true;CHARSET=utf8;Convert Zero Datetime=True",
															strIP, strPort, strDB, strUser, strPassword);
				
				using (MySqlConnection sql_connection = new MySqlConnection(strconnection_string))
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
				xUtility_Ex_Log._Write(m_xlog, ex, "xDB_Maria._Ping() Fail");
			}

			return -1;
		}

		public int											_Is_Table(string strIP, string strPort, string strDB, string strUser, string strPassword, 
																	  string strTable_Name)
		{
			try
			{
				string strconnection_string = string.Format("SERVER={0};PORT={1};DATABASE={2};UID={3};PASSWORD={4};ALLOW USER VARIABLES=true;CHARSET=utf8;Convert Zero Datetime=True",
															strIP, strPort, strDB, strUser, strPassword);

				using (MySqlConnection sql_connection = new MySqlConnection(strconnection_string))
				{
					using (MySqlCommand sql_command = sql_connection.CreateCommand())
					{
						sql_connection.Open();
						sql_command.CommandText = string.Format("SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA = '{0}' AND TABLE_NAME = '{1}'",
																strDB, strTable_Name);

						MySqlDataReader sql_reader	= sql_command.ExecuteReader();
						while (sql_reader.Read())
						{
							if (sql_reader.GetInt32(0) > 0)	return 1;
						}
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xDB_Maria._Is_Table({0}) Fail", strTable_Name);
			}

			return -1;
		}

		public List<string>									_Get_Table_List(string strIP, string strPort, string strDB, string strUser, string strPassword, 
																			List<string> ltTable_Delete_Text, int nDate_Start, int nDate_End)
		{
			List<string> ltresult = new List<string>();

			try
			{
				string strconnection_string = string.Format("SERVER={0};PORT={1};DATABASE={2};UID={3};PASSWORD={4};ALLOW USER VARIABLES=true;CHARSET=utf8;Convert Zero Datetime=True",
															strIP, strPort, strDB, strUser, strPassword);

				using (MySqlConnection sql_connection = new MySqlConnection(strconnection_string))
				{
					using (MySqlCommand sql_command = sql_connection.CreateCommand())
					{
						sql_connection.Open();
						sql_command.CommandText		= "SHOW TABLES";

						bool bsearch_table_ok		= true;
						int ntable_date				= 0;
						string strtable_name = "", strtable_date = "";
						MySqlDataReader sql_reader	= sql_command.ExecuteReader();
						while (sql_reader.Read())
						{
							strtable_name		= sql_reader.GetValue(0).ToString();
							strtable_date		= strtable_name;

							bsearch_table_ok	= true;
							foreach (string strdelete_text in ltTable_Delete_Text)
							{
								if (strtable_date.IndexOf(strdelete_text, StringComparison.CurrentCultureIgnoreCase) < 0)	
								{
									bsearch_table_ok = false;

									break;
								}
							}

							if (bsearch_table_ok != true)	continue;

							foreach (string strdelete_text in ltTable_Delete_Text)
							{
								strtable_date = strtable_date.Replace(strdelete_text, "");
							}

							if (m_xdata_confirm._Is_Numeric(strtable_date) < 0)	continue;

							ntable_date		= int.Parse(strtable_date);

							if (ntable_date >= nDate_Start &&
								ntable_date <= nDate_End)	ltresult.Add(strtable_name);
						}
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xDB._Get_Table_List() Fail");
			}

			return ltresult;
		}

		public int											_Get_Barcode_Search(string strIP, string strPort, string strDB, string strUser, string strPassword, 
																			    string strTable_Name, string strField_Name_ID, string strField_Name_BCR, string strField_Name_Laser, string strBarcode_Data, ref List<xCommon.tsBARCODE_RESULT_KEY> ltResult)
		{
			try
			{
				string strconnection_string = string.Format("SERVER={0};PORT={1};DATABASE={2};UID={3};PASSWORD={4};ALLOW USER VARIABLES=true;CHARSET=utf8;Convert Zero Datetime=True",
															strIP, strPort, strDB, strUser, strPassword);

				using (MySqlConnection sql_connection = new MySqlConnection(strconnection_string))
				{
					using (MySqlCommand sql_command = sql_connection.CreateCommand())
					{
						sql_connection.Open();
						//sql_command.CommandText		= string.Format("SELECT {0}, {1}, {2} FROM {3} WHERE ({1}='{4}' OR {2}='{4}')",
						//											strField_Name_ID, strField_Name_BCR, strField_Name_Laser, strTable_Name, strBarcode_Data);

						sql_command.CommandText = string.Format("SELECT {0}, {1} FROM {2} WHERE ({1}='{3}')",
																	strField_Name_ID, strField_Name_BCR, strTable_Name, strBarcode_Data);

						MySqlDataReader sql_reader	= sql_command.ExecuteReader();
						while (sql_reader.Read())
						{
							xCommon.tsBARCODE_RESULT_KEY tskey	= new xCommon.tsBARCODE_RESULT_KEY();
							tskey.strtable						= strTable_Name;
							tskey.strid							= sql_reader.GetValue(0).ToString();
							tskey.strbcr						= sql_reader.IsDBNull(1) == true ? "" : sql_reader.GetValue(1).ToString();
							//tskey.strlaser						= sql_reader.IsDBNull(2) == true ? "" : sql_reader.GetValue(2).ToString();
							ltResult.Add(tskey);
						}
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xDB._Get_Barcode_Search() Fail");
			}

			return -1;
		}

		public int											_Get_Barcode_Data(string strIP, string strPort, string strDB, string strUser, string strPassword, 
																			  string strTable_Name, string strField_Name_ID, string strValue_ID, out List<string> ltField_Name, out List<string> ltField_Value)
		{
			ltField_Name	= new List<string>();
			ltField_Value	= new List<string>();

			try
			{
				string strconnection_string = string.Format("SERVER={0};PORT={1};DATABASE={2};UID={3};PASSWORD={4};ALLOW USER VARIABLES=true;CHARSET=utf8;Convert Zero Datetime=True",
															strIP, strPort, strDB, strUser, strPassword);

				using (MySqlConnection sql_connection = new MySqlConnection(strconnection_string))
				{
					using (MySqlCommand sql_command = sql_connection.CreateCommand())
					{
						sql_connection.Open();
						sql_command.CommandText		= string.Format("SELECT * FROM {0} WHERE {1}={2}",
																	strTable_Name, strField_Name_ID, strValue_ID);

						MySqlDataReader sql_reader	= sql_command.ExecuteReader();
						while (sql_reader.Read())
						{
							for (int nindex = 0; nindex < sql_reader.FieldCount; nindex++)
							{
								ltField_Value.Add(sql_reader.IsDBNull(nindex) == true ? "" : sql_reader.GetValue(nindex).ToString());
							}

							break;
						}
					}
				}

				

				if (ltField_Value.Count > 0)
				{
					using (MySqlConnection sql_connection = new MySqlConnection(strconnection_string))
					{
						using (MySqlCommand sql_command = sql_connection.CreateCommand())
						{
							sql_connection.Open();
							sql_command.CommandText		= string.Format("desc {0}", strTable_Name);

							MySqlDataReader sql_reader	= sql_command.ExecuteReader();
							while (sql_reader.Read())
							{
								if (sql_reader.FieldCount != 6)
								{
									throw new Exception(string.Format("Field Count[{0}] != 6", sql_reader.FieldCount));
								}

								ltField_Name.Add(sql_reader.GetValue(0).ToString());
							}
						}
					}

					return 1;
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xDB._Get_Barcode_Data() Fail");
			}

			return -1;
		}

		public Dictionary<string, Dictionary<string, int>>	_Get_Process_Reason_Count(string strIP, string strPort, string strDB, string strUser, string strPassword, 
																					  List<string> ltTable_Name, DateTime dtSearch_Start, DateTime dtSearch_End, string strField_Name_Reason, 
																					  string strDB_Query_Add, xCommon.teSEARCH_PROCESS_TYPE teSearch_Process_Type, out Dictionary<string, List<string>> dtLotID_To_Table)
		{
			dtLotID_To_Table										= new Dictionary<string, List<string>>();
			Dictionary<string, Dictionary<string, int>> dtresult	= new Dictionary<string, Dictionary<string, int>>();

			try
			{
				if (ltTable_Name.Count == 0)	return dtresult;

				string strconnection_string = string.Format("SERVER={0};PORT={1};DATABASE={2};UID={3};PASSWORD={4};ALLOW USER VARIABLES=true;CHARSET=utf8;Convert Zero Datetime=True",
															strIP, strPort, strDB, strUser, strPassword);

				string strsearch_lotid_type_field_name = "";
				if		(teSearch_Process_Type == xCommon.teSEARCH_PROCESS_TYPE.LOTID)	strsearch_lotid_type_field_name = m_strfield_name_lotid;
				else if (teSearch_Process_Type == xCommon.teSEARCH_PROCESS_TYPE.RECIPE)	strsearch_lotid_type_field_name = m_strfield_name_recipe;
				else																	strsearch_lotid_type_field_name = m_strfield_name_press;
				foreach (string strtable in ltTable_Name)
				{
					using (MySqlConnection sql_connection = new MySqlConnection(strconnection_string))
					{
						using (MySqlCommand sql_command = sql_connection.CreateCommand())
						{
							sql_connection.Open();
						
							if (string.IsNullOrWhiteSpace(strDB_Query_Add) == true)
							{
								sql_command.CommandText		= string.Format("SELECT {0}, COUNT(IFNULL({0},0)), {5} FROM {1} WHERE ({2} >= '{3}' AND {2} <= '{4}') GROUP BY {0}, {5}",
																			strField_Name_Reason, strtable, m_strfield_name_date, dtSearch_Start.ToString("yyyy-MM-dd HH:00:00Z"), dtSearch_End.ToString("yyyy-MM-dd HH:59:59Z"), 
																			strsearch_lotid_type_field_name);
							}
							else
							{
								sql_command.CommandText		= string.Format("SELECT {0}, COUNT(IFNULL({0},0)), {6} FROM {1} WHERE ({2} >= '{3}' AND {2} <= '{4}') AND {5} GROUP BY {0}, {6}",
																			strField_Name_Reason, strtable, m_strfield_name_date, dtSearch_Start.ToString("yyyy-MM-dd HH:00:00Z"), dtSearch_End.ToString("yyyy-MM-dd HH:59:59Z"), strDB_Query_Add, 
																			strsearch_lotid_type_field_name);
							}

							int nreason_count			= 0;
							string strreason_name = "", strlotid_name = "";
							List<string> lttable;
							MySqlDataReader sql_reader	= sql_command.ExecuteReader();
							Dictionary<string, int> dtreason_to_count;
							while (sql_reader.Read())
							{
								strreason_name	= sql_reader.IsDBNull(0) == true ? "" : sql_reader.GetString(0).ToUpper();
								nreason_count	= sql_reader.GetInt32(1);
								strlotid_name	= sql_reader.IsDBNull(2) == true ? "" : sql_reader.GetString(2).ToUpper();

								if (dtresult.ContainsKey(strlotid_name) == true)	dtreason_to_count = dtresult[strlotid_name];
								else												dtreason_to_count = new Dictionary<string, int>();
								dtreason_to_count[strreason_name]	= dtreason_to_count.ContainsKey(strreason_name) == true ? dtreason_to_count[strreason_name] + nreason_count : nreason_count;
								dtresult[strlotid_name]				= dtreason_to_count;
									
								if (dtLotID_To_Table.ContainsKey(strlotid_name) == true)	lttable = dtLotID_To_Table[strlotid_name];
								else														lttable = new List<string>();
								lttable.Add(strtable);
								dtLotID_To_Table[strlotid_name]		= lttable;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xDB._Get_Process_Reason_Count() Fail");
			}

			foreach (string strignore_reason_type in m_ltignore_reason_type)	dtresult.Remove(strignore_reason_type);

			return dtresult;
		}

		public int											_Get_Process_Sub_Data(string strIP, string strPort, string strDB, string strUser, string strPassword, 
																				  List<string> ltTable_Name, DateTime dtSearch_Start, DateTime dtSearch_End, xCommon.teSEARCH_PROCESS_TYPE teSearch_Process_Type, 
																				  string strSearch_Process_Type_Value, List<string> ltSub_Data_Field_Name, out List<string> ltSub_Data_Field_Value)
		{
			ltSub_Data_Field_Value = new List<string>();

			try
			{
				if (ltTable_Name.Count == 0 ||
					ltSub_Data_Field_Name.Count == 0)	return -1;

				string strconnection_string = string.Format("SERVER={0};PORT={1};DATABASE={2};UID={3};PASSWORD={4};ALLOW USER VARIABLES=true;CHARSET=utf8;Convert Zero Datetime=True",
															strIP, strPort, strDB, strUser, strPassword);

				StringBuilder sbselect = new StringBuilder();
				foreach (string strsub_field in ltSub_Data_Field_Name)
				{
					if (string.IsNullOrWhiteSpace(sbselect.ToString()) != true)	sbselect.Append(",");
					sbselect.Append(strsub_field);
				}

				string strsearch_lotid_type_field_name = "";
				if		(teSearch_Process_Type == xCommon.teSEARCH_PROCESS_TYPE.LOTID)	strsearch_lotid_type_field_name = m_strfield_name_lotid;
				else if (teSearch_Process_Type == xCommon.teSEARCH_PROCESS_TYPE.RECIPE)	strsearch_lotid_type_field_name = m_strfield_name_recipe;
				else																	strsearch_lotid_type_field_name = m_strfield_name_press;

				foreach (string strtable in ltTable_Name)
				{
					using (MySqlConnection sql_connection = new MySqlConnection(strconnection_string))
					{
						using (MySqlCommand sql_command = sql_connection.CreateCommand())
						{
							sql_connection.Open();
						
							sql_command.CommandText		= string.Format("SELECT {0} FROM {1} WHERE ({2} >= '{3}' AND {2} <= '{4}') AND ({5}='{6}') LIMIT 1",
																		sbselect.ToString(), strtable, m_strfield_name_date, dtSearch_Start.ToString("yyyy-MM-dd HH:00:00Z"), dtSearch_End.ToString("yyyy-MM-dd HH:59:59Z"), 
																		strsearch_lotid_type_field_name, strSearch_Process_Type_Value);

							MySqlDataReader sql_reader	= sql_command.ExecuteReader();
							while (sql_reader.Read())
							{
								for (int nindex = 0; nindex < ltSub_Data_Field_Name.Count; nindex++)	ltSub_Data_Field_Value.Add(sql_reader.IsDBNull(nindex) == true ? "" : sql_reader.GetString(nindex).ToUpper());

								return 1;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xDB._Get_Process_Sub_Data() Fail");
			}

			return -1;
		}

		public List<List<string>>							_Get_Process_Reason_Data(string strIP, string strPort, string strDB, string strUser, string strPassword, 
																				     List<string> ltField_Name_Get, List<string> ltField_Name_Data, List<string> ltTable_Name, DateTime dtSearch_Start, DateTime dtSearch_End, List<string> ltField_Name_Reason, string strField_Name_Reason_Type, 
																				     string strDB_Query_Add, xCommon.teSEARCH_PROCESS_TYPE teSearch_Process_Type, string strSearch_Process_Type_Value, out List<List<string>> ltData_Numerical)
		{
			List<List<string>> ltresult = new List<List<string>>();
			ltData_Numerical			= new List<List<string>>();

			try
			{
				if (ltTable_Name.Count == 0)	return ltresult;

				StringBuilder sb_field_name_get = new StringBuilder();
				foreach (string strfield_name in ltField_Name_Get)
				{
					if (sb_field_name_get.Length > 0)	sb_field_name_get.Append(",");
					sb_field_name_get.Append(strfield_name);
				}
				foreach (string strfield_name in ltField_Name_Data)
				{
					if (sb_field_name_get.Length > 0)	sb_field_name_get.Append(",");
					sb_field_name_get.Append(strfield_name);
				}

				string strconnection_string = string.Format("SERVER={0};PORT={1};DATABASE={2};UID={3};PASSWORD={4};ALLOW USER VARIABLES=true;CHARSET=utf8;Convert Zero Datetime=True",
															strIP, strPort, strDB, strUser, strPassword);

				string strwhere_reason		= "";
				foreach (string strfield_name_reason in ltField_Name_Reason)
				{
					if (string.IsNullOrWhiteSpace(strwhere_reason) != true)	strwhere_reason += " OR ";
					strwhere_reason			+= string.Format("({0}='{1}')", strfield_name_reason, strField_Name_Reason_Type);

					if (String.IsNullOrWhiteSpace(strField_Name_Reason_Type) == true)
					{
						if (string.IsNullOrWhiteSpace(strwhere_reason) != true) strwhere_reason += " OR ";
						strwhere_reason += string.Format("({0} IS NULL)", strfield_name_reason);
					}
				}

				string straddition			= Addition_Search_Condition(strDB_Query_Add, teSearch_Process_Type, strSearch_Process_Type_Value);

				int nindex_date = -1;
				foreach (string strtable in ltTable_Name)
				{
					nindex_date++;
					using (MySqlConnection sql_connection = new MySqlConnection(strconnection_string))
					{
						using (MySqlCommand sql_command = sql_connection.CreateCommand())
						{
							sql_connection.Open();
						
							if (string.IsNullOrWhiteSpace(straddition) == true)
							{
								sql_command.CommandText		= string.Format("SELECT {0} FROM {1} WHERE ({2}) AND ({3} >= '{4}' AND {3} <= '{5}')",
																			sb_field_name_get, strtable, strwhere_reason, 
																			m_strfield_name_date, dtSearch_Start.ToString("yyyy-MM-dd HH:00:00Z"), dtSearch_End.ToString("yyyy-MM-dd HH:59:59Z"));
							}
							else
							{
								sql_command.CommandText		= string.Format("SELECT {0} FROM {1} WHERE ({2}) AND ({3} >= '{4}' AND {3} <= '{5}') AND {6}",
																			sb_field_name_get, strtable, strwhere_reason, 
																			m_strfield_name_date, dtSearch_Start.ToString("yyyy-MM-dd HH:00:00Z"), dtSearch_End.ToString("yyyy-MM-dd HH:59:59Z"), straddition);
							}
						
							int nindex					= 0;
							MySqlDataReader sql_reader	= sql_command.ExecuteReader();
							while (sql_reader.Read())
							{
								List<string> ltdata1 = new List<string>();
								for (nindex = 0; nindex < ltField_Name_Get.Count; nindex++)
								{
									ltdata1.Add(sql_reader.IsDBNull(nindex) == true ? "" : sql_reader.GetString(nindex));
								}

								List<string> ltdata2 = new List<string>();
								for (nindex = ltField_Name_Get.Count; nindex < (ltField_Name_Get.Count + ltField_Name_Data.Count) ; nindex++)
								{
									ltdata2.Add(sql_reader.IsDBNull(nindex) == true ? "" : sql_reader.GetString(nindex));
								}

								ltresult.Add(ltdata1);
								ltData_Numerical.Add(ltdata2);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xDB._Get_Process_Reason_Data() Fail");
			}

			return ltresult;
		}

		public Dictionary<string, int>						_Get_Date_Reason_Count(string strIP, string strPort, string strDB, string strUser, string strPassword, 
																				   List<string> ltTable_Name, DateTime dtStart, DateTime dtEnd, string strField_Name_Reason, 
																				   string strDB_Query_Add, string strLotID, string strRecipe)
		{
			Dictionary<string, int> dtresult = new Dictionary<string, int>();

			try
			{
				if (ltTable_Name.Count == 0)	return dtresult;

				string strconnection_string = string.Format("SERVER={0};PORT={1};DATABASE={2};UID={3};PASSWORD={4};ALLOW USER VARIABLES=true;CHARSET=utf8;Convert Zero Datetime=True",
															strIP, strPort, strDB, strUser, strPassword);

				string straddition			= Addition_Search_Condition(strDB_Query_Add, strLotID, strRecipe);

				foreach (string strtable in ltTable_Name)
				{
					using (MySqlConnection sql_connection = new MySqlConnection(strconnection_string))
					{
						using (MySqlCommand sql_command = sql_connection.CreateCommand())
						{
							sql_connection.Open();
						
							if (string.IsNullOrWhiteSpace(straddition) == true)
							{
								sql_command.CommandText		= string.Format("SELECT {0}, COUNT(IFNULL({0},0)) FROM {1} WHERE ({2} >= '{3}' AND {2} <= '{4}') GROUP BY {0}",
																			strField_Name_Reason, strtable, m_strfield_name_date, dtStart.ToString("yyyy-MM-dd HH:00:00Z"), dtEnd.ToString("yyyy-MM-dd HH:59:59Z"));
							}
							else
							{
								sql_command.CommandText		= string.Format("SELECT {0}, COUNT(IFNULL({0},0)) FROM {1} WHERE ({2} >= '{3}' AND {2} <= '{4}') AND {5} GROUP BY {0}",
																			strField_Name_Reason, strtable, m_strfield_name_date, dtStart.ToString("yyyy-MM-dd HH:00:00Z"), dtEnd.ToString("yyyy-MM-dd HH:59:59Z"), straddition);
							}

							int nreason_count			= 0;
							string strreason_name		= "";
							MySqlDataReader sql_reader	= sql_command.ExecuteReader();
							while (sql_reader.Read())
							{
								strreason_name	= sql_reader.IsDBNull(0) == true ? "" : sql_reader.GetString(0).ToUpper();
								nreason_count	= sql_reader.GetInt32(1);
						
								if (dtresult.ContainsKey(strreason_name) == true)	dtresult[strreason_name] += nreason_count;
								else												dtresult[strreason_name] = nreason_count;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xDB._Get_Date_Reason_Count() Fail");
			}

			foreach (string strignore_reason_type in m_ltignore_reason_type)	dtresult.Remove(strignore_reason_type);

			return dtresult;
		}

		public List<List<string>>							_Get_Date_Reason_Data(string strIP, string strPort, string strDB, string strUser, string strPassword, 
																				  List<string> ltField_Name_Get, List<string> ltField_Name_Data, List<string> ltTable_Name, DateTime dtStart, DateTime dtEnd, 
																				  List<string> ltField_Name_Reason, string strField_Name_Reason_Type, string strDB_Query_Add, string strLotID, string strRecipe, out List<List<string>> ltData_Numerical)
		{
			List<List<string>> ltresult = new List<List<string>>();
			ltData_Numerical			= new List<List<string>>();

			try
			{
				if (ltTable_Name.Count == 0)	return ltresult;

				StringBuilder sb_field_name_get = new StringBuilder();
				foreach (string strfield_name in ltField_Name_Get)
				{
					if (sb_field_name_get.Length > 0)	sb_field_name_get.Append(",");
					sb_field_name_get.Append(strfield_name);
				}
				foreach (string strfield_name in ltField_Name_Data)
				{
					if (sb_field_name_get.Length > 0)	sb_field_name_get.Append(",");
					sb_field_name_get.Append(strfield_name);
				}

				string strconnection_string = string.Format("SERVER={0};PORT={1};DATABASE={2};UID={3};PASSWORD={4};ALLOW USER VARIABLES=true;CHARSET=utf8;Convert Zero Datetime=True",
															strIP, strPort, strDB, strUser, strPassword);

				string strwhere_reason		= "";
				foreach (string strfield_name_reason in ltField_Name_Reason)
				{
					if (string.IsNullOrWhiteSpace(strwhere_reason) != true)	strwhere_reason += " OR ";
					strwhere_reason			+= string.Format("({0}='{1}')", strfield_name_reason, strField_Name_Reason_Type);

					if (String.IsNullOrWhiteSpace(strField_Name_Reason_Type) == true)
                    {
						if (string.IsNullOrWhiteSpace(strwhere_reason) != true) strwhere_reason += " OR ";
						strwhere_reason += string.Format("({0} IS NULL)", strfield_name_reason);
					}
				}

				string straddition			= Addition_Search_Condition(strDB_Query_Add, strLotID, strRecipe);

				
				foreach (string strtable in ltTable_Name)
				{
					using (MySqlConnection sql_connection = new MySqlConnection(strconnection_string))
					{
						using (MySqlCommand sql_command = sql_connection.CreateCommand())
						{
							sql_connection.Open();
						
							if (string.IsNullOrWhiteSpace(straddition) == true)
							{
								sql_command.CommandText		= string.Format("SELECT {0} FROM {1} WHERE ({2}) AND ({3} >= '{4}' AND {3} <= '{5}')",
																			sb_field_name_get, strtable, strwhere_reason, 
																			m_strfield_name_date, dtStart.ToString("yyyy-MM-dd HH:00:00Z"), dtEnd.ToString("yyyy-MM-dd HH:59:59Z"));
							}
							else
							{
								sql_command.CommandText		= string.Format("SELECT {0} FROM {1} WHERE ({2}) AND ({3} >= '{4}' AND {3} <= '{5}') AND {6}",
																			sb_field_name_get, strtable, strwhere_reason, 
																			m_strfield_name_date, dtStart.ToString("yyyy-MM-dd HH:00:00Z"), dtEnd.ToString("yyyy-MM-dd HH:59:59Z"), straddition);
							}
						
							int nindex					= 0;
							MySqlDataReader sql_reader	= sql_command.ExecuteReader();
							while (sql_reader.Read())
							{
								List<string> ltdata1 = new List<string>();
								for (nindex = 0; nindex < ltField_Name_Get.Count; nindex++)
								{
									ltdata1.Add(sql_reader.IsDBNull(nindex) == true ? "" : sql_reader.GetString(nindex));
								}

								List<string> ltdata2 = new List<string>();
								for (nindex = ltField_Name_Get.Count; nindex < (ltField_Name_Get.Count + ltField_Name_Data.Count) ; nindex++)
								{
									ltdata2.Add(sql_reader.IsDBNull(nindex) == true ? "" : sql_reader.GetString(nindex));
								}

								ltresult.Add(ltdata1);
								ltData_Numerical.Add(ltdata2);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xDB._Get_Date_Reason_Data() Fail");
			}

			return ltresult;
		}

		public Dictionary<string, int>						_Get_Hour_Reason_Count(string strIP, string strPort, string strDB, string strUser, string strPassword, 
																				   List<string> ltTable_Name, DateTime dtSearch, string strField_Name_Reason, 
																				   string strDB_Query_Add, string strLotID, string strRecipe)
		{
			Dictionary<string, int> dtresult = new Dictionary<string, int>();

			try
			{
				if (ltTable_Name.Count == 0)	return dtresult;

				string strconnection_string = string.Format("SERVER={0};PORT={1};DATABASE={2};UID={3};PASSWORD={4};ALLOW USER VARIABLES=true;CHARSET=utf8;Convert Zero Datetime=True",
															strIP, strPort, strDB, strUser, strPassword);

				string straddition			= Addition_Search_Condition(strDB_Query_Add, strLotID, strRecipe);
				
				foreach (string strtable in ltTable_Name)
				{
					using (MySqlConnection sql_connection = new MySqlConnection(strconnection_string))
					{
						using (MySqlCommand sql_command = sql_connection.CreateCommand())
						{
							sql_connection.Open();
						
							if (string.IsNullOrWhiteSpace(straddition) == true)
							{
								sql_command.CommandText		= string.Format("SELECT {0}, COUNT(IFNULL({0},0)) FROM {1} WHERE ({2} >= '{3}' AND {2} <= '{4}')  GROUP BY {0}",
																			strField_Name_Reason, strtable, m_strfield_name_date, dtSearch.ToString("yyyy-MM-dd HH:00:00Z"), dtSearch.ToString("yyyy-MM-dd HH:59:59Z"));
							}
							else
							{
								sql_command.CommandText		= string.Format("SELECT {0}, COUNT(IFNULL({0},0)) FROM {1} WHERE ({2} >= '{3}' AND {2} <= '{4}') AND {5} GROUP BY {0}",
																			strField_Name_Reason, strtable, m_strfield_name_date, dtSearch.ToString("yyyy-MM-dd HH:00:00Z"), dtSearch.ToString("yyyy-MM-dd HH:59:59Z"), straddition);
							}
						
							int nreason_count			= 0;
							string strreason_name		= "";
							MySqlDataReader sql_reader	= sql_command.ExecuteReader();
							while (sql_reader.Read())
							{
								strreason_name	= sql_reader.IsDBNull(0) == true ? "" : sql_reader.GetString(0).ToUpper();
								nreason_count	= sql_reader.GetInt32(1);
						
								if (dtresult.ContainsKey(strreason_name) == true)	dtresult[strreason_name] += nreason_count;
								else												dtresult[strreason_name] = nreason_count;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xDB._Get_Hour_Reason_Count() Fail");
			}

			foreach (string strignore_reason_type in m_ltignore_reason_type)	dtresult.Remove(strignore_reason_type);

			return dtresult;
		}

		public List<List<string>>							_Get_Hour_Reason_Data(string strIP, string strPort, string strDB, string strUser, string strPassword, 
																				  List<string> ltField_Name_Get, List<string> ltField_Name_Data, List<string> ltTable_Name, DateTime dtSearch, List<string> ltField_Name_Reason, string strField_Name_Reason_Type, 
																				 string strDB_Query_Add, string strLotID, string strRecipe, out List<List<string>> ltData_Numerical)
		{
			List<List<string>> ltresult = new List<List<string>>();
			ltData_Numerical			= new List<List<string>>();

			try
			{
				if (ltTable_Name.Count == 0)	return ltresult;

				StringBuilder sb_field_name_get = new StringBuilder();
				foreach (string strfield_name in ltField_Name_Get)
				{
					if (sb_field_name_get.Length > 0)	sb_field_name_get.Append(",");
					sb_field_name_get.Append(strfield_name);
				}
				foreach (string strfield_name in ltField_Name_Data)
				{
					if (sb_field_name_get.Length > 0)	sb_field_name_get.Append(",");
					sb_field_name_get.Append(strfield_name);
				}

				string strconnection_string = string.Format("SERVER={0};PORT={1};DATABASE={2};UID={3};PASSWORD={4};ALLOW USER VARIABLES=true;CHARSET=utf8;Convert Zero Datetime=True",
															strIP, strPort, strDB, strUser, strPassword);

				string strwhere_reason		= "";
				foreach (string strfield_name_reason in ltField_Name_Reason)
				{
					if (string.IsNullOrWhiteSpace(strwhere_reason) != true)	strwhere_reason += " OR ";
					strwhere_reason			+= string.Format("({0}='{1}')", strfield_name_reason, strField_Name_Reason_Type);

					if (String.IsNullOrWhiteSpace(strField_Name_Reason_Type) == true)
					{
						if (string.IsNullOrWhiteSpace(strwhere_reason) != true) strwhere_reason += " OR ";
						strwhere_reason += string.Format("({0} IS NULL)", strfield_name_reason);
					}
				}

				string straddition			= Addition_Search_Condition(strDB_Query_Add, strLotID, strRecipe);
				
				foreach (string strtable in ltTable_Name)
				{
					using (MySqlConnection sql_connection = new MySqlConnection(strconnection_string))
					{
						using (MySqlCommand sql_command = sql_connection.CreateCommand())
						{
							sql_connection.Open();
						
							if (string.IsNullOrWhiteSpace(straddition) == true)
							{
								sql_command.CommandText		= string.Format("SELECT {0} FROM {1} WHERE ({2}) AND ({3} >= '{4}' AND {3} <= '{5}')",
																			sb_field_name_get, strtable, strwhere_reason, 
																			m_strfield_name_date, dtSearch.ToString("yyyy-MM-dd HH:00:00Z"), dtSearch.ToString("yyyy-MM-dd HH:59:59Z"));
							}
							else
							{
								sql_command.CommandText		= string.Format("SELECT {0} FROM {1} WHERE ({2}) AND ({3} >= '{4}' AND {3} <= '{5}') AND {6}",
																			sb_field_name_get, strtable, strwhere_reason, 
																			m_strfield_name_date, dtSearch.ToString("yyyy-MM-dd HH:00:00Z"), dtSearch.ToString("yyyy-MM-dd HH:59:59Z"), straddition);
							}
						
							int nindex					= 0;
							MySqlDataReader sql_reader	= sql_command.ExecuteReader();
							while (sql_reader.Read())
							{
								List<string> ltdata1 = new List<string>();
								for (nindex = 0; nindex < ltField_Name_Get.Count; nindex++)
								{
									ltdata1.Add(sql_reader.IsDBNull(nindex) == true ? "" : sql_reader.GetString(nindex));
								}

								List<string> ltdata2 = new List<string>();
								for (nindex = ltField_Name_Get.Count; nindex < (ltField_Name_Get.Count + ltField_Name_Data.Count) ; nindex++)
								{
									ltdata2.Add(sql_reader.IsDBNull(nindex) == true ? "" : sql_reader.GetString(nindex));
								}

								ltresult.Add(ltdata1);
								ltData_Numerical.Add(ltdata2);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xDB._Get_Hour_Reason_Data() Fail");
			}

			return ltresult;
		}

		public Dictionary<string, int>						_Get_Time_Reason_Count(string strIP, string strPort, string strDB, string strUser, string strPassword, 
																				   List<string> ltTable_Name, DateTime dtSearch_Start, DateTime dtSearch_End, string strField_Name_Reason, 
																				   string strDB_Query_Add, string strLotID, string strRecipe)
		{
			Dictionary<string, int> dtresult = new Dictionary<string, int>();

			try
			{
				if (ltTable_Name.Count == 0)	return dtresult;

				string strconnection_string = string.Format("SERVER={0};PORT={1};DATABASE={2};UID={3};PASSWORD={4};ALLOW USER VARIABLES=true;CHARSET=utf8;Convert Zero Datetime=True",
															strIP, strPort, strDB, strUser, strPassword);

				string straddition			= Addition_Search_Condition(strDB_Query_Add, strLotID, strRecipe);
				
				foreach (string strtable in ltTable_Name)
				{
					using (MySqlConnection sql_connection = new MySqlConnection(strconnection_string))
					{
						using (MySqlCommand sql_command = sql_connection.CreateCommand())
						{
							sql_connection.Open();
						
							if (string.IsNullOrWhiteSpace(straddition) == true)
							{
								sql_command.CommandText		= string.Format("SELECT {0}, COUNT(IFNULL({0},0)) FROM {1} WHERE ({2} >= '{3}' AND {2} < '{4}') GROUP BY {0}",
																			strField_Name_Reason, strtable, m_strfield_name_date, dtSearch_Start.ToString("yyyy-MM-dd HH:mm:ssZ"), dtSearch_End.ToString("yyyy-MM-dd HH:mm:ssZ"));
							}
							else
							{
								sql_command.CommandText		= string.Format("SELECT {0}, COUNT(IFNULL({0},0)) FROM {1} WHERE ({2} >= '{3}' AND {2} < '{4}') AND {5} GROUP BY {0}",
																			strField_Name_Reason, strtable, m_strfield_name_date, dtSearch_Start.ToString("yyyy-MM-dd HH:mm:ssZ"), dtSearch_End.ToString("yyyy-MM-dd HH:mm:ssZ"), straddition);
							}
						
							int nreason_count			= 0;
							string strreason_name		= "";
							MySqlDataReader sql_reader	= sql_command.ExecuteReader();
							while (sql_reader.Read())
							{
								strreason_name	= sql_reader.IsDBNull(0) == true ? "" : sql_reader.GetString(0).ToUpper();
								nreason_count	= sql_reader.GetInt32(1);
						
								if (dtresult.ContainsKey(strreason_name) == true)	dtresult[strreason_name] += nreason_count;
								else												dtresult[strreason_name] = nreason_count;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xDB._Get_Time_Reason_Count() Fail");
			}

			foreach (string strignore_reason_type in m_ltignore_reason_type)	dtresult.Remove(strignore_reason_type);

			return dtresult;
		}

		public List<List<string>>							_Get_Time_Reason_Data(string strIP, string strPort, string strDB, string strUser, string strPassword, 
																				  List<string> ltField_Name_Get, List<string> ltField_Name_Data, List<string> ltTable_Name, DateTime dtSearch_Start, DateTime dtSearch_End, List<string> ltField_Name_Reason, string strField_Name_Reason_Type, 
																				  string strDB_Query_Add, string strLotID, string strRecipe, out List<List<string>> ltData_Numerical)
		{
			List<List<string>> ltresult = new List<List<string>>();
			ltData_Numerical			= new List<List<string>>();

			try
			{
				if (ltTable_Name.Count == 0)	return ltresult;

				StringBuilder sb_field_name_get = new StringBuilder();
				foreach (string strfield_name in ltField_Name_Get)
				{
					if (sb_field_name_get.Length > 0)	sb_field_name_get.Append(",");
					sb_field_name_get.Append(strfield_name);
				}
				foreach (string strfield_name in ltField_Name_Data)
				{
					if (sb_field_name_get.Length > 0)	sb_field_name_get.Append(",");
					sb_field_name_get.Append(strfield_name);
				}

				string strconnection_string = string.Format("SERVER={0};PORT={1};DATABASE={2};UID={3};PASSWORD={4};ALLOW USER VARIABLES=true;CHARSET=utf8;Convert Zero Datetime=True",
															strIP, strPort, strDB, strUser, strPassword);

				string strwhere_reason		= "";
				foreach (string strfield_name_reason in ltField_Name_Reason)
				{
					if (string.IsNullOrWhiteSpace(strwhere_reason) != true)	strwhere_reason += " OR ";
					strwhere_reason			+= string.Format("({0}='{1}')", strfield_name_reason, strField_Name_Reason_Type);

					if (String.IsNullOrWhiteSpace(strField_Name_Reason_Type) == true)
					{
						if (string.IsNullOrWhiteSpace(strwhere_reason) != true) strwhere_reason += " OR ";
						strwhere_reason += string.Format("({0} IS NULL)", strfield_name_reason);
					}
				}

				string straddition			= Addition_Search_Condition(strDB_Query_Add, strLotID, strRecipe);
				
				foreach (string strtable in ltTable_Name)
				{
					using (MySqlConnection sql_connection = new MySqlConnection(strconnection_string))
					{
						using (MySqlCommand sql_command = sql_connection.CreateCommand())
						{
							sql_connection.Open();
						
							if (string.IsNullOrWhiteSpace(straddition) == true)
							{
								sql_command.CommandText		= string.Format("SELECT {0} FROM {1} WHERE ({2}) AND ({3} >= '{4}' AND {3} < '{5}')",
																			sb_field_name_get, strtable, strwhere_reason, 
																			m_strfield_name_date, dtSearch_Start.ToString("yyyy-MM-dd HH:mm:ssZ"), dtSearch_End.ToString("yyyy-MM-dd HH:mm:ssZ"));
							}
							else
							{
								sql_command.CommandText		= string.Format("SELECT {0} FROM {1} WHERE ({2}) AND ({3} >= '{4}' AND {3} < '{5}') AND {6}",
																			sb_field_name_get, strtable, strwhere_reason, 
																			m_strfield_name_date, dtSearch_Start.ToString("yyyy-MM-dd HH:mm:ssZ"), dtSearch_End.ToString("yyyy-MM-dd HH:mm:ssZ"), straddition);
							}
						
							int nindex					= 0;
							MySqlDataReader sql_reader	= sql_command.ExecuteReader();
							while (sql_reader.Read())
							{
								List<string> ltdata1 = new List<string>();
								for (nindex = 0; nindex < ltField_Name_Get.Count; nindex++)
								{
									ltdata1.Add(sql_reader.IsDBNull(nindex) == true ? "" : sql_reader.GetString(nindex));
								}

								List<string> ltdata2 = new List<string>();
								for (nindex = ltField_Name_Get.Count; nindex < (ltField_Name_Get.Count + ltField_Name_Data.Count) ; nindex++)
								{
									ltdata2.Add(sql_reader.IsDBNull(nindex) == true ? "" : sql_reader.GetString(nindex));
								}

								ltresult.Add(ltdata1);
								ltData_Numerical.Add(ltdata2);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xDB._Get_Time_Reason_Data() Fail");
			}

			return ltresult;
		}

		private string										Addition_Search_Condition(string strDB_Query_Add, string strLotID, string strRecipe)
		{
			string straddition	= "";
				
			try
			{
				if		(string.IsNullOrWhiteSpace(strLotID) != true)
				{
					if (string.IsNullOrWhiteSpace(strRecipe) != true)
					{
						straddition = string.Format("({0} = '{1}') AND ({2} = '{3}')", m_strfield_name_lotid, strLotID, m_strfield_name_recipe, strRecipe);
					}
					else
					{
						straddition = string.Format("({0} = '{1}')", m_strfield_name_lotid, strLotID);
					}
				}
				else if (string.IsNullOrWhiteSpace(strRecipe) != true)
				{
					straddition = string.Format("({0} = '{1}')", m_strfield_name_recipe, strRecipe);
				}

				if (string.IsNullOrWhiteSpace(strDB_Query_Add) != true)	
				{
					if (string.IsNullOrWhiteSpace(straddition) != true)	straddition += string.Format("AND ({0})", strDB_Query_Add);
					else												straddition += string.Format("({0})", strDB_Query_Add);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xDB.Addition_Search_Condition() Fail");
			}

			return straddition;
		}

		private string										Addition_Search_Condition(string strDB_Query_Add, xCommon.teSEARCH_PROCESS_TYPE teSearch_Process_Type, string strSearch_Process_Type_Value)
		{
			string straddition = "";

			try
			{
				if		(teSearch_Process_Type == xCommon.teSEARCH_PROCESS_TYPE.LOTID)	straddition = string.Format("({0} = '{1}')", m_strfield_name_lotid, strSearch_Process_Type_Value);
				else if (teSearch_Process_Type == xCommon.teSEARCH_PROCESS_TYPE.RECIPE)	straddition = string.Format("({0} = '{1}')", m_strfield_name_recipe, strSearch_Process_Type_Value);
				else																	straddition = string.Format("({0} = '{1}')", m_strfield_name_press, strSearch_Process_Type_Value);

				if (string.IsNullOrWhiteSpace(strDB_Query_Add) != true)
				{
					if (string.IsNullOrWhiteSpace(straddition) != true) straddition += string.Format("AND ({0})", strDB_Query_Add);
					else												straddition += string.Format("({0})", strDB_Query_Add);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xDB.Addition_Search_Condition() Fail");
			}

			return straddition;
		}
	}
}
