using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.IO;
using EF.Collection;
using EF.Driver;
using EF.Factory;
using EF.Log;
using EF.Utility;
using IO_INFO;



namespace SEQ
{
	public class xInspection
	{
		public struct tsTIMEOUT_KEY
		{
			public xInspection_Data.teINSPECTION_MODULE temodule;
			public uint unseq_no;
		}

		private struct tsTIMEOUT_VALUE
		{
			public List<string> ltid;
			public xUtility_Time xtime;
		}

		private struct tsCONNECTION_INFO
		{
			public xTCPIP_Client xtcp;
			public string strremote_ip;
			public string strremote_port;
		}

		private struct tsIO_COUNT_INDEX
		{
			public int nindex;
			public string strreason_name;
		}

		private static iIO m_io																					= null;
		private static iAlarm m_alarm																			= null;
		private static xLog m_xlog																				= new xLog();
		private static xUtility_Path m_xpath																	= new xUtility_Path();
		private static xUtility_Split m_xsplit																	= new xUtility_Split();

		private static object m_lock_seq_no																		= new object();
		private static object m_lock_recipe																		= new object();
		private static object m_lock_grab_done																	= new object();
		private static object m_lock_reason																		= new object();


		private static Dictionary<tsTIMEOUT_KEY, xUtility_Time> m_dttimeout_recipe								= new Dictionary<tsTIMEOUT_KEY, xUtility_Time>();
		private static Dictionary<tsTIMEOUT_KEY, tsTIMEOUT_VALUE> m_dttimeout_grab								= new Dictionary<tsTIMEOUT_KEY, tsTIMEOUT_VALUE>();
		private static Dictionary<xInspection_Data.teINSPECTION_MODULE, tsCONNECTION_INFO> m_dtconnection_info	= new Dictionary<xInspection_Data.teINSPECTION_MODULE, tsCONNECTION_INFO>();
		private static Dictionary<string, int> m_dtreason_name_to_io_final_index								= new Dictionary<string, int>();
		private static Dictionary<string, Dictionary<string, tsIO_COUNT_INDEX>> m_dtid_to_io_count_index		= new Dictionary<string, Dictionary<string, tsIO_COUNT_INDEX>>();


		private static bool m_bside_array_reverse = false, m_bheart_bit_use_log = true, m_brun_mode = false;
		private static uint m_unseq_number																		= 0;
		private static int  m_ntimeout_recipe_ack = 10, m_ntimeout_grab_done = 10, m_ncheck_times_heart_beat = 10, m_ninterval_time_heart_beat = 3;

		private static string m_strpath_file_reason_register = "";

		public static int		Set_Start(iFactory piFactory)
		{
			try
			{
				if (m_io == null)	
				{
					m_xlog._Set_Start("log\\inspection_interface\\", xLog.teINTERVAL.HOUR, xLog.teHEADER.TIME);
					m_io			= piFactory._Get_Handle_IO();
					m_alarm			= piFactory._Get_Handle_Alarm();

					xCommon.Set_Start(piFactory);
					xJson.Set_Start(piFactory);
					xInspection_Data.Set_Start(piFactory);

					m_brun_mode = piFactory._Get_Handle_Start()._Get_Module_Run_Mode();
					Connection(m_brun_mode, xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSA1,	OnTCP_Receive_Opening_RadiusA);
					Connection(m_brun_mode, xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSB1,	OnTCP_Receive_Opening_RadiusB);
					Connection(m_brun_mode, xInspection_Data.teINSPECTION_MODULE.TELECENTRIC1,		OnTCP_Receive_Telecentric);
					Connection(m_brun_mode, xInspection_Data.teINSPECTION_MODULE.TD_SCAN1,		OnTCP_Receive_3D_LINE_SCAN); 
					
					Config_Parameter_Update();

					Thread thread_timeout_grab_done						= new Thread(new ParameterizedThreadStart(Thread_Check_Timeout_Grab_Done));
					thread_timeout_grab_done.IsBackground				= true;
					thread_timeout_grab_done.Start();

					Thread thread_timeout_recipe						= new Thread(new ParameterizedThreadStart(Thread_Check_Timeout_Recipe));
					thread_timeout_recipe.IsBackground					= true;
					thread_timeout_recipe.Start();

				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xInspection.Set_Start() Fail");
			}

			return -1;
		}

		public static int		Set_Stop()
		{
			try
			{
				foreach (KeyValuePair<xInspection_Data.teINSPECTION_MODULE, tsCONNECTION_INFO> key_value in m_dtconnection_info)	key_value.Value.xtcp._Disconnection();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xInspection.Set_Stop() Fail");

				return -1;
			}

			return 1;
		}

		public static int		Set_Side_Array_Reverse(bool bReverse)
        {
			try
			{
				m_bside_array_reverse = bReverse;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xInspection.Set_Side_Array_Reverse({0}) Fail", bReverse);

				return -1;
			}

			return 1;
		}

		public static int		Set_File_Link_Reason_Register(string strFile)
		{
			try
			{
				xCommon.m_mutex_reason.WaitOne();
				m_xpath._Make_Path(strFile, out m_strpath_file_reason_register);
				File_Read_Reason_Register(false);
				xCommon.m_mutex_reason.ReleaseMutex();
			}
			catch (Exception ex)
			{
				xCommon.m_mutex_reason.ReleaseMutex();
				xUtility_Ex_Log._Write(m_xlog, ex, "xInspection.Set_File_Link_Reason_Register({0}) Fail", strFile);
			}
			return -1;
		}

		private static void		Connection(bool bRun_Mode, xInspection_Data.teINSPECTION_MODULE teModule, EF.Driver.DELEGATE_TCP_CLIENT_ONRECEIVE onEvent)
		{
			try
			{
				tsCONNECTION_INFO tsconnection_info = new tsCONNECTION_INFO();
				Get_Inspection_TCP_Connection_Info(bRun_Mode, teModule, out tsconnection_info.strremote_ip, out tsconnection_info.strremote_port);

				xTCPIP_Client xtcp = new xTCPIP_Client();
				tsconnection_info.xtcp = xtcp;
				tsconnection_info.xtcp.m_evReceive += onEvent;
				tsconnection_info.xtcp.m_evConnection_Title += OnCONNECTION_TITLE;
				tsconnection_info.xtcp.m_evDisconnection_Title += OnDISCONNECTION_TITLE;
				tsconnection_info.xtcp._Set_Option_Nagle_Algorithm_Disable(true);
				tsconnection_info.xtcp._Set_Title(teModule.ToString());
				tsconnection_info.xtcp._Set_Option_Receive_Buffer_Size(1024 * 1024 * 10); 


				m_dtconnection_info[teModule] = tsconnection_info;

				tsconnection_info.xtcp._Connection(tsconnection_info.strremote_ip, tsconnection_info.strremote_port, 1000);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xInspection.Connection({0}, {1}) Fail", bRun_Mode, teModule);
			}
		}

		public static void		OnCONNECTION_TITLE(string strTitle)
		{
			switch ((xInspection_Data.teINSPECTION_MODULE)Enum.Parse(typeof(xInspection_Data.teINSPECTION_MODULE), strTitle))
			{
				case xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSA1:		m_io._Set(gi.me.dMNG_INS_StageA_Communication,	gd.me.dMNG_INS_StageA_Communication.Online);	break;
				case xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSB1:		m_io._Set(gi.me.dMNG_INS_StageA_Communication,	gd.me.dMNG_INS_StageA_Communication.Online);	break;
				case xInspection_Data.teINSPECTION_MODULE.TELECENTRIC1:			m_io._Set(gi.me.dMNG_INS_StageA_Communication,	gd.me.dMNG_INS_StageA_Communication.Online);	break;
				case xInspection_Data.teINSPECTION_MODULE.TD_SCAN1:		m_io._Set(gi.me.dMNG_INS_StageB_Communication,	gd.me.dMNG_INS_StageB_Communication.Online);	break;
				
			}
		}

		public static void		OnDISCONNECTION_TITLE(string strTitle)
		{
			switch ((xInspection_Data.teINSPECTION_MODULE)Enum.Parse(typeof(xInspection_Data.teINSPECTION_MODULE), strTitle))
			{
				case xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSA1:		m_io._Set(gi.me.dMNG_INS_StageA_Communication,		gd.me.dMNG_INS_StageA_Communication.Offline);	break;
				case xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSB1:		m_io._Set(gi.me.dMNG_INS_StageA_Communication,		gd.me.dMNG_INS_StageA_Communication.Offline);	break;
				case xInspection_Data.teINSPECTION_MODULE.TELECENTRIC1:			m_io._Set(gi.me.dMNG_INS_StageA_Communication,		gd.me.dMNG_INS_StageA_Communication.Offline);	break;
				case xInspection_Data.teINSPECTION_MODULE.TD_SCAN1:		m_io._Set(gi.me.dMNG_INS_StageB_Communication,		gd.me.dMNG_INS_StageB_Communication.Online);	break;
			}
		}

		private static uint		Seq_No_Update()
		{
			lock (m_lock_seq_no)
			{
				if (m_unseq_number > 999999)	m_unseq_number = 0;

				return ++m_unseq_number;
			}
		}

		public static int		Send_HeartBeat(xInspection_Data.teINSPECTION_MODULE teModule)
		{
			try
			{
				JSON_SECTION_HEART_BEAT json_data	= new JSON_SECTION_HEART_BEAT();
				json_data._cmd						= "heartbeat";
				json_data._seq						= Seq_No_Update();

				string strsend;
				xJson.Send(teJSON_TYPE_SEND.HEART_BEAT, json_data, out strsend);

				byte[] bysend = Encoding.Default.GetBytes(strsend);
				m_dtconnection_info[teModule].xtcp._Send(bysend, bysend.Length,1000);

				if (m_bheart_bit_use_log == true)	m_xlog._Write("xInspection.Send({0}, {1}){2}", teJSON_TYPE_SEND.HEART_BEAT, teModule, strsend);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xInspection.Send_HeartBeat({0}) Fail", teModule);

				return -1;
			}

			return 1;
		}

		public static uint		Send_Recipe(string strRecipe, xInspection_Data.teINSPECTION_MODULE teModule, string strbcruse)
		{
			JSON_SECTION_RECIPE json_data = new JSON_SECTION_RECIPE();

			try
			{	
				json_data._cmd					= "recipe";
				json_data._seq					= Seq_No_Update();
				json_data.model					= strRecipe;
				json_data.bcr_use				= strbcruse;

				string strsend;
				xJson.Send(teJSON_TYPE_SEND.SET_RECIPE, json_data, out strsend);

				byte[] bysend = Encoding.Default.GetBytes(strsend);
				m_dtconnection_info[teModule].xtcp._Send(bysend, bysend.Length,1000);
				
				tsTIMEOUT_KEY tstimeout_key = new tsTIMEOUT_KEY();
				tstimeout_key.temodule		= teModule;
				tstimeout_key.unseq_no		= json_data._seq;

				xUtility_Time xtime			= new xUtility_Time();
				xtime._Set_Start(m_ntimeout_recipe_ack * 1000);

				lock (m_lock_recipe)
				{
					m_dttimeout_recipe[tstimeout_key]	= xtime;
				}

				m_xlog._Write("xInspection.Send({0}, {1}){2}", teJSON_TYPE_SEND.SET_RECIPE, teModule, strsend);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xInspection.Send_Recipe({0}, {1}) Fail", strRecipe, teModule);

				return 0;
			}

			//return 1;
			return json_data._seq;
		}

		public static uint		Send_Grab(xInspection_Data.teINSPECTION_MODULE teModule, List<string> ltID, List<uint> ltCell_Index, List<xInspection_Data.tsDATA> ltInspection_Data)
		{
			JSON_SECTION_GRAB_START json_data = new JSON_SECTION_GRAB_START();
			
			try
			{
				if (ltCell_Index.Count != ltInspection_Data.Count)	throw new Exception("Count mismatch");

				string strunique_id_key = "";
				for (int nindex = 0; nindex < ltInspection_Data.Count; nindex++)
				{
					if (string.IsNullOrWhiteSpace(ltInspection_Data[nindex].strunique_id) != true)
					{
						strunique_id_key = ltInspection_Data[nindex].strunique_id.Substring(0, ltInspection_Data[nindex].strunique_id.IndexOf("_"));

						break;
					}
				}

				if (string.IsNullOrWhiteSpace(strunique_id_key) == true)	return 0;

				string strlot_id = "", strtray_id = "";
				json_data.cell_index	= new List<uint>();
				json_data.unique_id		= new List<string>();
				json_data.unit_no		= new List<uint>();
				if (m_bside_array_reverse == true)
                {
					for (int nindex = (ltInspection_Data.Count - 1); nindex >= 0; nindex--)
					{
						if (string.IsNullOrWhiteSpace(ltInspection_Data[nindex].strlot_id) != true)
						{
							json_data.cell_index.Add(ltCell_Index[nindex]);
							json_data.unique_id.Add(ltInspection_Data[nindex].strunique_id);
							json_data.unit_no.Add(uint.Parse(ltInspection_Data[nindex].strunit_no));

							if (string.IsNullOrWhiteSpace(strlot_id) == true)
							{
								strlot_id	= ltInspection_Data[nindex].strlot_id;
								strtray_id	= ltInspection_Data[nindex].strtray_id;
							}
						}
						else
						{
							json_data.cell_index.Add(ltCell_Index[nindex]);
							json_data.unique_id.Add(string.Format("{0}_empty", strunique_id_key));
							json_data.unit_no.Add(0);
						}
					}
                }
				else
				{ 
					for (int nindex = 0; nindex < ltInspection_Data.Count; nindex++)
					{
						if (string.IsNullOrWhiteSpace(ltInspection_Data[nindex].strlot_id) != true)
						{
							json_data.cell_index.Add(ltCell_Index[nindex]);
							json_data.unique_id.Add(ltInspection_Data[nindex].strunique_id);
							json_data.unit_no.Add(uint.Parse(ltInspection_Data[nindex].strunit_no));

							if (string.IsNullOrWhiteSpace(strlot_id) == true)
							{
								strlot_id	= ltInspection_Data[nindex].strlot_id;
								strtray_id	= ltInspection_Data[nindex].strtray_id;
							}
						}
						else
						{
							json_data.cell_index.Add(ltCell_Index[nindex]);
							json_data.unique_id.Add(string.Format("{0}_empty", strunique_id_key));
							json_data.unit_no.Add(0);
						}
					}
				}

				json_data._cmd		= "grab";
				json_data._seq		= Seq_No_Update();
				json_data.lot_id	= strlot_id;
				switch (xCommon.ptSYSTEM_OPERATION_MODE)
				{
					case xCommon.teOPERATION_MODE.NORMAL:	json_data.run_mode = "Auto";	break;
					case xCommon.teOPERATION_MODE.DRY_RUN:	json_data.run_mode = "Dry";		break;
					default:								json_data.run_mode = "Manual";	break;
				}
				json_data.tray_id	= strtray_id;
				json_data.type		= teModule.ToString().ToLower();
				
				string strsend = "";
				xJson.Send(teJSON_TYPE_SEND.GRAB_START, json_data, out strsend);

				byte[] bysend = Encoding.Default.GetBytes(strsend);
				m_dtconnection_info[teModule].xtcp._Send(bysend, bysend.Length,1000);

				tsTIMEOUT_KEY tstimeout_key = new tsTIMEOUT_KEY();
				tstimeout_key.temodule		= teModule;
				tstimeout_key.unseq_no		= json_data._seq;
				lock (m_lock_grab_done)
				{
					tsTIMEOUT_VALUE tstimeout_value_done	= new tsTIMEOUT_VALUE();
					tstimeout_value_done.ltid				= new List<string>();
					foreach (string strid in ltID)
					{
						if (int.Parse(strid) > 0)	tstimeout_value_done.ltid.Add(strid);
					}
					tstimeout_value_done.xtime				= new xUtility_Time();
					tstimeout_value_done.xtime._Set_Start(m_ntimeout_grab_done * 1000);
					m_dttimeout_grab[tstimeout_key]			= tstimeout_value_done;
				}
				
				m_xlog._Write("xInspection.Send({0}, {1}){2}", teJSON_TYPE_SEND.GRAB_START, teModule, strsend);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xInspection.Send_Grab({0}, {1}, {2}, {3}) Fail", teModule, ltID.Count, ltCell_Index.Count, ltInspection_Data.Count);

				return 0;
			}

			return json_data._seq;
		}

		public static uint		Send_Grab(xInspection_Data.teINSPECTION_MODULE teModule, string strID, uint unCell_Index, xInspection_Data.tsDATA tsInspection_Data,int nSection = 0)
		{
			JSON_SECTION_GRAB_START json_data = new JSON_SECTION_GRAB_START();

			try
			{
				json_data._cmd			= "grab";
				json_data._seq			= Seq_No_Update();
				json_data.section		= nSection;
				json_data.cell_index	= new List<uint>();
				json_data.unique_id		= new List<string>();
				json_data.unit_no		= new List<uint>();
				json_data.unit_pos		= unCell_Index;
				json_data.cell_index.Add(unCell_Index);
				json_data.lot_id		= tsInspection_Data.strlot_id;
				switch (xCommon.ptSYSTEM_OPERATION_MODE)
				{
					case xCommon.teOPERATION_MODE.NORMAL:	json_data.run_mode = "Auto";	break;
					case xCommon.teOPERATION_MODE.DRY_RUN:	json_data.run_mode = "Dry";		break;
					default:								json_data.run_mode = "Manual";	break;
				}
				json_data.tray_id		= tsInspection_Data.strtray_id;
				json_data.type			= teModule.ToString().ToLower();
				json_data.unique_id.Add(tsInspection_Data.strunique_id);
				json_data.unit_no.Add(uint.Parse(tsInspection_Data.strunit_no));
				
				string strsend = "";
				xJson.Send(teJSON_TYPE_SEND.GRAB_START, json_data, out strsend);

				byte[] bysend = Encoding.Default.GetBytes(strsend);
				m_dtconnection_info[teModule].xtcp._Send(bysend, bysend.Length,1000);

				tsTIMEOUT_KEY tstimeout_key = new tsTIMEOUT_KEY();
				tstimeout_key.temodule		= teModule;
				tstimeout_key.unseq_no		= json_data._seq;
				lock (m_lock_grab_done)
				{
					tsTIMEOUT_VALUE tstimeout_value_done	= new tsTIMEOUT_VALUE();
					tstimeout_value_done.ltid				= new List<string>();
					tstimeout_value_done.ltid.Add(strID);
					tstimeout_value_done.xtime				= new xUtility_Time();
					tstimeout_value_done.xtime._Set_Start(m_ntimeout_grab_done * 1000);
					m_dttimeout_grab[tstimeout_key]			= tstimeout_value_done;
				}
				
				m_xlog._Write("xInspection.Send({0}, {1}){2}", teJSON_TYPE_SEND.GRAB_START, teModule, strsend);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xInspection.Send_Grab({0}, {1}, {2}) Fail", teModule, strID, unCell_Index);

				return 0;
			}

			return json_data._seq;
		}



		public static void		OnTCP_Receive_Opening_RadiusA(byte[] abyData, int nSize)
		{
			try
			{
				Parsing_TCP_Receive_Data(abyData, xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSA1);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xInspection.OnTCP_Receive_Opening_RadiusA({0}) Fail", abyData.Length);
			}
		}

		public static void		OnTCP_Receive_Opening_RadiusB(byte[] abyData, int nSize)
		{
			try
			{
				Parsing_TCP_Receive_Data(abyData, xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSB1);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xInspection.OnTCP_Receive_Opening_RadiusB({0}) Fail", abyData.Length);
			}
		}

		public static void		OnTCP_Receive_Telecentric(byte[] abyData, int nSize)
		{
			try
			{
				Parsing_TCP_Receive_Data(abyData, xInspection_Data.teINSPECTION_MODULE.TELECENTRIC1);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xInspection.OnTCP_Receive_Telecentric({0}) Fail", abyData.Length);
			}
		}

		public static void		OnTCP_Receive_3D_LINE_SCAN(byte[] abyData, int nSize)
		{
			try
			{
				Parsing_TCP_Receive_Data(abyData, xInspection_Data.teINSPECTION_MODULE.TD_SCAN1);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xInspection.OnTCP_Receive_3D_LINE_SCAN({0}) Fail", abyData.Length);
			}
		}


		private static void		Parsing_TCP_Receive_Data(byte[] abyData, xInspection_Data.teINSPECTION_MODULE teModule)
		{
			string strreceive_origin = Encoding.Default.GetString(abyData);

			List<string> ltreceive = new List<string>();
			Receive_Data_Parsing(strreceive_origin, ref ltreceive);
			
			try
			{
				if (ltreceive.Count > 1)
				{
					m_xlog._Write("Packet Combine : {0}", strreceive_origin);
				}

				foreach (string strreceive in ltreceive)
                {
					object oresult;
					teJSON_TYPE_RECEIVE tetype;
					xJson.Receive(strreceive, teModule, out tetype, out oresult);

					if (tetype == teJSON_TYPE_RECEIVE.HEART_BEAT)
					{
						if (m_bheart_bit_use_log == true) m_xlog._Write("xInspection.Receive({0}, {1}){2}", tetype, teModule, strreceive);
					}
					else m_xlog._Write("xInspection.Receive : {0}, {1}){2}", tetype, teModule, strreceive);

				
					switch (tetype)
					{
					case teJSON_TYPE_RECEIVE.HEART_BEAT:
						{	
							JSON_SECTION_HEART_BEAT json	= (JSON_SECTION_HEART_BEAT)oresult;
						}

						break;
						case teJSON_TYPE_RECEIVE.RECIPE_ACK:
							{
								JSON_SECTION_RECIPE_ACK json = (JSON_SECTION_RECIPE_ACK)oresult;

								tsTIMEOUT_KEY tstimeout = new tsTIMEOUT_KEY();
								tstimeout.temodule = teModule;
								tstimeout.unseq_no = json._seq;
								lock (m_lock_recipe)
								{
									m_dttimeout_recipe.Remove(tstimeout);
								}
							}

							break;
						case teJSON_TYPE_RECEIVE.GRAB_ACK:

							break;
						case teJSON_TYPE_RECEIVE.GRAB_DONE:
							{
								JSON_SECTION_GRAB_DONE json = (JSON_SECTION_GRAB_DONE)oresult;

								tsTIMEOUT_KEY tstimeout = new tsTIMEOUT_KEY();
								tstimeout.temodule = teModule;
								tstimeout.unseq_no = json._seq;
								lock (m_lock_grab_done)
								{
									m_dttimeout_grab.Remove(tstimeout);
								}
							}

							break;
						case teJSON_TYPE_RECEIVE.PROCESS_DONE:
							{
								xInspection_Data.tsDATA tsinspection_data;
								string strreason_conversion;
								

								switch (teModule)
								{
									case xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSA1:
										{
                                            #region OPEN_RA
                                            JSON_SECTION_PROCESS_DONE json = (JSON_SECTION_PROCESS_DONE)oresult;

											tsTIMEOUT_KEY tstimeout = new tsTIMEOUT_KEY();
											tstimeout.temodule = teModule;
											tstimeout.unseq_no = json._seq;
											lock (m_lock_grab_done)
											{
												m_dttimeout_grab.Remove(tstimeout);
											}

											foreach (INSPECTION_JUDGE insp_judge in json.judges)
											{
												if (insp_judge.unit_no == 0 ||
													insp_judge.unique_id.IndexOf("empty", StringComparison.CurrentCultureIgnoreCase) >= 0) continue;

												if (insp_judge.reason.ToUpper() != "OK") Reason_Name_To_Count_Update(xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSA1, insp_judge.reason.ToUpper(), out strreason_conversion);
												else strreason_conversion = "OK";

												tsinspection_data = xInspection_Data.Data_Get_UniqueID(insp_judge.unique_id);

												xDB.Queue_Enqueue_Update(tsinspection_data.strtable, tsinspection_data.strcan_id,
																			 new List<xDB.teDB_FIELD> { xDB.teDB_FIELD.JUDGE_OPENING_RADIUS_A, xDB.teDB_FIELD.REASON_OPENING_RADIUS_A, xDB.teDB_FIELD.REASON_OPENING_RADIUS_A_DETAIL },
																			 new List<string> { insp_judge.judge, strreason_conversion.ToUpper(), insp_judge.reason.ToUpper() });
												
												m_io._Set(gi.me.sSCH_Open_RA_Image_Path, insp_judge.image_path ?? "");
												xInspection_Data.Data_Update_UniqueID_To_Judge1(insp_judge.unique_id, teModule, insp_judge.judge, strreason_conversion.ToUpper(), insp_judge.reason, insp_judge.image_path);
											}
											#endregion
										}
										break;
									case xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSB1:
										{
											#region OPEN_RB
											JSON_SECTION_PROCESS_DONE json = (JSON_SECTION_PROCESS_DONE)oresult;

											tsTIMEOUT_KEY tstimeout = new tsTIMEOUT_KEY();
											tstimeout.temodule = teModule;
											tstimeout.unseq_no = json._seq;
											lock (m_lock_grab_done)
											{
												m_dttimeout_grab.Remove(tstimeout);
											}

											foreach (INSPECTION_JUDGE insp_judge in json.judges)
											{
												if (insp_judge.unit_no == 0 ||
													insp_judge.unique_id.IndexOf("empty", StringComparison.CurrentCultureIgnoreCase) >= 0) continue;

												if (insp_judge.reason.ToUpper() != "OK") Reason_Name_To_Count_Update(xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSB1, insp_judge.reason.ToUpper(), out strreason_conversion);
												else strreason_conversion = "OK";

												tsinspection_data = xInspection_Data.Data_Get_UniqueID(insp_judge.unique_id);

												xDB.Queue_Enqueue_Update(tsinspection_data.strtable, tsinspection_data.strcan_id,
																			 new List<xDB.teDB_FIELD> { xDB.teDB_FIELD.JUDGE_OPENING_RADIUS_B, xDB.teDB_FIELD.REASON_OPENING_RADIUS_B, xDB.teDB_FIELD.REASON_OPENING_RADIUS_B_DETAIL },
																			 new List<string> { insp_judge.judge, strreason_conversion.ToUpper(), insp_judge.reason.ToUpper() });

												m_io._Set(gi.me.sSCH_Open_RB_Image_Path, insp_judge.image_path ?? "");
												xInspection_Data.Data_Update_UniqueID_To_Judge1(insp_judge.unique_id, teModule, insp_judge.judge, strreason_conversion.ToUpper(), insp_judge.reason, insp_judge.image_path);
											}
											#endregion
										}
										break;
									case xInspection_Data.teINSPECTION_MODULE.TELECENTRIC1:
										{
                                            #region TELECENTRIC
                                            JSON_SECTION_PROCESS_DONE json = (JSON_SECTION_PROCESS_DONE)oresult;

											tsTIMEOUT_KEY tstimeout = new tsTIMEOUT_KEY();
											tstimeout.temodule = teModule;
											tstimeout.unseq_no = json._seq;
											lock (m_lock_grab_done)
											{
												m_dttimeout_grab.Remove(tstimeout);
											}

											int npos = 0;

											foreach (INSPECTION_JUDGE insp_judge in json.judges)
											{
												npos++;

												if (insp_judge.reason.ToUpper() != "OK") Reason_Name_To_Count_Update(xInspection_Data.teINSPECTION_MODULE.TELECENTRIC1, insp_judge.reason.ToUpper(), out strreason_conversion);
												else strreason_conversion = "OK";

												tsinspection_data = xInspection_Data.Data_Get_UniqueID(insp_judge.unique_id);


												xDB.Queue_Enqueue_Update(tsinspection_data.strtable, tsinspection_data.strcan_id,
																			 new List<xDB.teDB_FIELD> { xDB.teDB_FIELD.JUDGE_TELECENTRIC, xDB.teDB_FIELD.REASON_TELECENTRIC, xDB.teDB_FIELD.REASON_TELECENTRIC_DETAIL },
																			 new List<string> { insp_judge.judge, strreason_conversion.ToUpper(), insp_judge.reason.ToUpper() });

												m_io._Set(gi.me.sSCH_Telecentric_Image_Path, insp_judge.image_path ?? "");
												xInspection_Data.Data_Update_UniqueID_To_Judge1(insp_judge.unique_id, teModule, insp_judge.judge, strreason_conversion.ToUpper(), insp_judge.reason, insp_judge.image_path);

											}
											#endregion
										}
										break;
									case xInspection_Data.teINSPECTION_MODULE.TD_SCAN1:
										{
											#region 3D LINE SCAN
											JSON_SECTION_PROCESS_DONE json = (JSON_SECTION_PROCESS_DONE)oresult;

											tsTIMEOUT_KEY tstimeout = new tsTIMEOUT_KEY();
											tstimeout.temodule = teModule;
											tstimeout.unseq_no = json._seq;
											lock (m_lock_grab_done)
											{
												m_dttimeout_grab.Remove(tstimeout);
											}

											int ncount = 0;
											
											foreach (INSPECTION_JUDGE insp_judge in json.judges)
											{
												ncount++;

												if (insp_judge.reason.ToUpper() != "OK") Reason_Name_To_Count_Update(xInspection_Data.teINSPECTION_MODULE.TD_SCAN1, insp_judge.reason.ToUpper(), out strreason_conversion);
												else strreason_conversion = "OK";

												tsinspection_data = xInspection_Data.Data_Get_UniqueID(insp_judge.unique_id);

												xDB.Queue_Enqueue_Update(tsinspection_data.strtable, tsinspection_data.strcan_id,
																			 new List<xDB.teDB_FIELD> { xDB.teDB_FIELD.JUDGE_3D_LINE_SCAN, xDB.teDB_FIELD.REASON_3D_LINE_SCAN, xDB.teDB_FIELD.REASON_3D_LINE_SCAN_DETAIL },
																			 new List<string> { insp_judge.judge, strreason_conversion.ToUpper(), insp_judge.reason.ToUpper()});

												xInspection_Data.Data_Update_UniqueID_To_Judge1(insp_judge.unique_id, teModule, insp_judge.judge, strreason_conversion.ToUpper(), insp_judge.reason, insp_judge.image_path);

											}
											#endregion
										}
										break;								
								}
							}

							break;
						default:
							m_xlog._Write("xInspection.Receive : Parsing_TCP_Receive_Data({0}) : Syntax error\n{1}", teModule, strreceive);

							break;
					}				
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xInspection.Parsing_UDP_Receive_Data({0}) Fail\n{1}", teModule, strreceive_origin);
			}
		}


		public static int		Check_Receip_Ack_Complete(xInspection_Data.teINSPECTION_MODULE teModule, uint unSeq_No)
		{
			try
			{
				tsTIMEOUT_KEY tstimeout	= new tsTIMEOUT_KEY();
				tstimeout.temodule		= teModule;
				tstimeout.unseq_no		= unSeq_No;
				if (m_dttimeout_recipe.ContainsKey(tstimeout) != true)	return 1;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xInspection.Check_Receip_Ack_Complete({0}, {1}) Fail", teModule, unSeq_No);
			}

			return -1;
		}

		public static int		Check_Grab_Done_Complete(xInspection_Data.teINSPECTION_MODULE teModule, uint unSeq_No)
		{
			try
			{
				tsTIMEOUT_KEY tstimeout	= new tsTIMEOUT_KEY();
				tstimeout.temodule		= teModule;
				tstimeout.unseq_no		= unSeq_No;
				if (m_dttimeout_grab.ContainsKey(tstimeout) != true)	return 1;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xInspection.Check_Grab_Done_Complete({0}, {1}) Fail", teModule, unSeq_No);
			}

			return -1;
		}



		private static void		Thread_Check_Timeout_Grab_Done(object oData)
		{
			List<tsTIMEOUT_KEY> ltdelete_key = new List<tsTIMEOUT_KEY>();

			while (true)
			{
				Thread.Sleep(900);

				try
				{
					lock (m_lock_grab_done)
					{
						ltdelete_key.Clear();
						foreach (KeyValuePair<tsTIMEOUT_KEY, tsTIMEOUT_VALUE> key_value in m_dttimeout_grab)
						{
							if (key_value.Value.xtime._Get_Time_Out() > 0)
							{
								ltdelete_key.Add(key_value.Key);
								
								switch (key_value.Key.temodule)
								{
                                    case xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSA1:
									case xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSB1:
									case xInspection_Data.teINSPECTION_MODULE.TELECENTRIC1:
                                    case xInspection_Data.teINSPECTION_MODULE.TD_SCAN1:
										m_alarm._Set_Post((int)xDefine.teALARM_NO.MNG_INS_STAGE_TIMEOUT_GRAB_DONE, string.Format("{0} : _seq[{1}]", key_value.Key.temodule, key_value.Key.unseq_no));
                                        xCommon.SEQ_Abort(gi.me.dMNG_INS_StageA_Status);

                                        break;                                    
                                }

								if (xCommon.Check_SCH_Run() > 0)	m_io._Set(gi.me.dLOT_Control, gd.me.dLOT_Control.Pause);
							}
						}

						foreach (tsTIMEOUT_KEY tstimeout in ltdelete_key)	m_dttimeout_grab.Remove(tstimeout);
					}
				}
				catch (Exception ex)
				{
					xUtility_Ex_Log._Write(m_xlog, ex, "xInspection.Thread_Check_Timeout_Grab_Done() Fail");
				}
			}
		}

		private static void		Thread_Check_Timeout_Recipe(object oData)
		{
			List<tsTIMEOUT_KEY> ltdelete_key = new List<tsTIMEOUT_KEY>();

			while (true)
			{
				Thread.Sleep(900);

				try
				{
					lock (m_lock_recipe)
					{
						ltdelete_key.Clear();
						foreach (KeyValuePair<tsTIMEOUT_KEY, xUtility_Time> key_value in m_dttimeout_recipe)
						{
							if (key_value.Value._Get_Time_Out() > 0)
							{
								ltdelete_key.Add(key_value.Key);
								
								switch (key_value.Key.temodule)
								{
									case xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSA1:
									case xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSB1:			
									case xInspection_Data.teINSPECTION_MODULE.TELECENTRIC1:			
									case xInspection_Data.teINSPECTION_MODULE.TD_SCAN1:				
										m_alarm._Set_Post((int)xDefine.teALARM_NO.MNG_INS_STAGE_TIMEOUT_RECIPE_ACK,	string.Format("{0} : _seq[{1}]", key_value.Key.temodule, key_value.Key.unseq_no)); break;									
								}

								if (xCommon.Check_SCH_Run() > 0)	m_io._Set(gi.me.dLOT_Control, gd.me.dLOT_Control.Pause);
							}
						}

						foreach (tsTIMEOUT_KEY tstimeout in ltdelete_key)	m_dttimeout_recipe.Remove(tstimeout);
					}
				}
				catch (Exception ex)
				{
					xUtility_Ex_Log._Write(m_xlog, ex, "xInspection.Thread_Check_Timeout_Recipe() Fail");
				}
			}
		}

		public static int		Config_Parameter_Update()
		{
			try
			{
				m_ntimeout_recipe_ack		= m_io._Get_Analog_Integer(gi.me.aCFG_SCH_Inspection_Recipe_Ack_Timeout);
				m_ntimeout_grab_done		= m_io._Get_Analog_Integer(gi.me.aCFG_SCH_Inspection_Grab_Done_Timeout);
				m_ncheck_times_heart_beat	= m_io._Get_Analog_Integer(gi.me.aCFG_SCH_Inspection_Heart_Beat_Check_Times);
				m_ninterval_time_heart_beat = m_io._Get_Analog_Integer(gi.me.aCFG_SCH_Inspection_Heart_Beat_Interval_Time);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xInspection.Config_Parameter_Update() Fail");

				return -1;
			}

			return 1;
		}

		private static int		Get_Inspection_TCP_Connection_Info(bool bRun_Mode, xInspection_Data.teINSPECTION_MODULE teModule, out string strRemote_IP, out string strRemote_Port)
		{
			strRemote_IP = strRemote_Port = "";

			try
			{
				string strconfig_file_path;
				xUtility_Path xpath = new xUtility_Path();
				xpath._Make_Path("file\\cfg\\tcp.ini", out strconfig_file_path);
				if (xpath._Is_File(strconfig_file_path) < 0)
				{
					throw new Exception(string.Format("File path : {0}\nFile not exist", strconfig_file_path));
				}

				xUtility_IniFile xini_file = new xUtility_IniFile();
				string strsection = string.Format("{0}_{1}", bRun_Mode == true ? "RUN" : "SIMULATION", teModule);
				xini_file._Get_Data(strconfig_file_path, strsection, "REMOTE_IP", out strRemote_IP);
				xini_file._Get_Data(strconfig_file_path, strsection, "REMOTE_PORT", out strRemote_Port);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xInspection.Get_Inspection_TCP_Connection_Info({0}, {1}) Fail", bRun_Mode, teModule);

				return -1;
			}

			return 1;
		}

		public static void		Receive_Data_Parsing(string strReceive_Data, ref List<string> ltReceive)
		{
			try
			{
				int nindex_search = strReceive_Data.IndexOf("}{");
				if (nindex_search >= 0)
				{
					string strvalue = strReceive_Data.Substring(0, nindex_search + 1);
					ltReceive.Add(strvalue);
					Receive_Data_Parsing(strReceive_Data.Substring(nindex_search + 1), ref ltReceive);
				}
				else
				{
					ltReceive.Add(strReceive_Data);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xInspection_Data.Receive_Data_Parsing({0}) Fail", strReceive_Data);
			}
		}


	

		public static void		File_Read_Reason_Register(bool bReason_Count_Reset = true)
		{
			try
			{
				m_io._Set(gi.me.dMON_REA_Change_Event_Register, gd.me.dMON_REA_Change_Event_Register.No);

				if (string.IsNullOrWhiteSpace(m_strpath_file_reason_register) != true &&
					m_xpath._Is_File(m_strpath_file_reason_register) > 0)
				{
					List<xInspection_Data.teINSPECTION_MODULE> ltinspection_module = new List<xInspection_Data.teINSPECTION_MODULE>();
					ltinspection_module.Add(xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSA1);
					ltinspection_module.Add(xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSB1);
					ltinspection_module.Add(xInspection_Data.teINSPECTION_MODULE.TELECENTRIC1);
					ltinspection_module.Add(xInspection_Data.teINSPECTION_MODULE.TD_SCAN1);
					
					List<int> ltsection_no = new List<int>();
					ltsection_no.Add(-1);
					ltsection_no.Add(-1);
					ltsection_no.Add(-1);
					ltsection_no.Add(-1);
					
					List<int> ltsection_count = new List<int>();
					ltsection_count.Add(0);
					ltsection_count.Add(0);
					ltsection_count.Add(0);
					ltsection_count.Add(0);
					

					if (bReason_Count_Reset == true)
					{
						m_io._Set_List_Clear(gi.me.lINS_Reason_Count_Opening_RadiusA,	"0");
						m_io._Set_List_Clear(gi.me.lINS_Reason_Count_Opening_RadiusB,	"0");
						m_io._Set_List_Clear(gi.me.lINS_Reason_Count_Telecentric,		"0");
						m_io._Set_List_Clear(gi.me.lINS_Reason_Count_3D_Line_Scan,		"0");
						m_io._Set_List_Clear(gi.me.lINS_Reason_Count_Final,				"0");
					}

					lock (m_lock_reason)
					{
						string strvalue;
						List<string> ltsplit;
						xUtility_IniFile xini = new xUtility_IniFile();
						xUtility_Split xsplit = new xUtility_Split();
						int nid_to_count_io_index = -1, nreason_name_to_io_final_index = -1;
						for (int nindex = 0; nindex < ltinspection_module.Count; nindex++)
						{
							xini._Get_Data_Kor(m_strpath_file_reason_register, "REASON_NAME", string.Format("{0}_{1}", ltinspection_module[nindex], ltsection_no[nindex]), out strvalue);
							xsplit._Set_Split(strvalue, ",", StringSplitOptions.RemoveEmptyEntries, out ltsplit);
							List<string> ltreason_name = new List<string>();
							foreach (string strname in ltsplit)
							{
								ltreason_name.Add(strname.ToUpper());
								if (m_dtreason_name_to_io_final_index.ContainsKey(strname.ToUpper()) != true) m_dtreason_name_to_io_final_index[strname.ToUpper()] = ++nreason_name_to_io_final_index;
							}

							if (ltsection_count[nindex] == 0)
							{
								nid_to_count_io_index = -1;
								Dictionary<string, tsIO_COUNT_INDEX> dtid_to_io_count_index = new Dictionary<string, tsIO_COUNT_INDEX>();
								foreach (string strreason_name in ltreason_name)
								{
									nid_to_count_io_index++;
									xini._Get_Data_Kor(m_strpath_file_reason_register, "REASON_ID", string.Format("{0}_{1}_{2}", ltinspection_module[nindex], ltsection_no[nindex], strreason_name), out strvalue);
									xsplit._Set_Split(strvalue, ",", StringSplitOptions.RemoveEmptyEntries, out ltsplit);
									List<string> ltid = new List<string>();
									foreach (string strid in ltsplit) ltid.Add(strid.ToUpper());
									foreach (string strid in ltid)
									{
										tsIO_COUNT_INDEX tsindex = new tsIO_COUNT_INDEX();
										tsindex.nindex = nid_to_count_io_index;
										tsindex.strreason_name = strreason_name;
										dtid_to_io_count_index[strid] = tsindex;
									}
								}
								m_dtid_to_io_count_index[ltinspection_module[nindex].ToString()] = dtid_to_io_count_index;
							}
							else
							{
								List<string> ltkey = new List<string>();
								for (int nsection_count = 0; nsection_count < ltsection_count[nindex]; nsection_count++) ltkey.Add(string.Format("{0}_S{1}", ltinspection_module[nindex], nsection_count));

								Dictionary<string, List<string>> dtreason_name_to_id = new Dictionary<string, List<string>>();
								foreach (string strreason_name in ltreason_name)
								{
									xini._Get_Data_Kor(m_strpath_file_reason_register, "REASON_ID", string.Format("{0}_{1}_{2}", ltinspection_module[nindex], ltsection_no[nindex], strreason_name), out strvalue);
									xsplit._Set_Split(strvalue, ",", StringSplitOptions.RemoveEmptyEntries, out ltsplit);
									List<string> ltid = new List<string>();
									foreach (string strid in ltsplit) ltid.Add(strid.ToUpper());
									foreach (string strkey in ltkey) dtreason_name_to_id[string.Format("{0}_{1}", strkey, strreason_name)] = ltid;
								}

								foreach (string strkey in ltkey)
								{
									nid_to_count_io_index = -1;
									Dictionary<string, tsIO_COUNT_INDEX> dtid_to_io_count_index = new Dictionary<string, tsIO_COUNT_INDEX>();
									foreach (KeyValuePair<string, List<string>> key_value in dtreason_name_to_id)
									{
										if (key_value.Key.IndexOf(strkey) == 0)
										{
											nid_to_count_io_index++;
											foreach (string strid in key_value.Value)
											{
												tsIO_COUNT_INDEX tsindex = new tsIO_COUNT_INDEX();
												tsindex.nindex = nid_to_count_io_index;
												tsindex.strreason_name = key_value.Key.Replace(strkey + "_", "");
												dtid_to_io_count_index[strid] = tsindex;
											}
										}
									}
									m_dtid_to_io_count_index[strkey] = dtid_to_io_count_index;
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xInspection.File_Read_Reason_Register() Fail");
			}
		}

		public static void		Reason_Name_To_Count_Update(xInspection_Data.teINSPECTION_MODULE teModule, string strID, out string strReason_Name)
		{
			lock (m_lock_reason)
			{
				strReason_Name = "OTHERS";
				try
				{
					if (strID.Equals("OK", StringComparison.CurrentCultureIgnoreCase) == true)
					{
						strReason_Name = strID;
						return;
					}

					xInspection_Data.teINSPECTION_MODULE temodule_name = xInspection_Data.teINSPECTION_MODULE.TELECENTRIC1;

					if		(teModule == xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSA1)		temodule_name = xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSA1;
					else if (teModule == xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSB1)		temodule_name = xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSB1;
					else if (teModule == xInspection_Data.teINSPECTION_MODULE.TELECENTRIC1)			temodule_name = xInspection_Data.teINSPECTION_MODULE.TELECENTRIC1;
					else if (teModule == xInspection_Data.teINSPECTION_MODULE.TD_SCAN1)			temodule_name = xInspection_Data.teINSPECTION_MODULE.TD_SCAN1;

					if (m_dtid_to_io_count_index.ContainsKey(temodule_name.ToString()) == true)
					{
						int nio_count_index = -1;
						foreach (KeyValuePair<string, tsIO_COUNT_INDEX> key_value in m_dtid_to_io_count_index[temodule_name.ToString()])
						{
							if (strID.IndexOf(key_value.Key) >= 0)
							{
								nio_count_index = key_value.Value.nindex;
								strReason_Name = key_value.Value.strreason_name;
								break;
							}
						}

						List<string> ltcount = new List<string>();
						switch (temodule_name)
						{
							case xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSA1:	ltcount = m_io._Get_List(gi.me.lINS_Reason_Count_Opening_RadiusA);	break;
							case xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSB1:	ltcount = m_io._Get_List(gi.me.lINS_Reason_Count_Opening_RadiusB);	break;
							case xInspection_Data.teINSPECTION_MODULE.TELECENTRIC1:		ltcount = m_io._Get_List(gi.me.lINS_Reason_Count_Telecentric);		break;
							case xInspection_Data.teINSPECTION_MODULE.TD_SCAN1:		ltcount = m_io._Get_List(gi.me.lINS_Reason_Count_3D_Line_Scan);		break;
							default: ltcount = m_io._Get_List(gi.me.lINS_Reason_Count_3D_Line_Scan); break;
						}

						int ncount;
						if (nio_count_index < 0 ||
							ltcount.Count <= nio_count_index) nio_count_index = ltcount.Count - 1;
						if (string.IsNullOrWhiteSpace(ltcount[nio_count_index]) == true) ncount = 1;
						else ncount = int.Parse(ltcount[nio_count_index]) + 1;

						switch (temodule_name)
						{
							case xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSA1:	m_io._Set_List(gi.me.lINS_Reason_Count_Opening_RadiusA,		nio_count_index, ncount.ToString()); break;
							case xInspection_Data.teINSPECTION_MODULE.OPENING_RADIUSB1:	m_io._Set_List(gi.me.lINS_Reason_Count_Opening_RadiusB,		nio_count_index, ncount.ToString()); break;
							case xInspection_Data.teINSPECTION_MODULE.TELECENTRIC1:		m_io._Set_List(gi.me.lINS_Reason_Count_Telecentric,			nio_count_index, ncount.ToString()); break;
							case xInspection_Data.teINSPECTION_MODULE.TD_SCAN1:		m_io._Set_List(gi.me.lINS_Reason_Count_3D_Line_Scan,		nio_count_index, ncount.ToString()); break;
							default: m_io._Set_List(gi.me.lINS_Reason_Count_3D_Line_Scan, nio_count_index, ncount.ToString()); break;
						}
					}
				}
				catch (Exception ex)
				{
					xUtility_Ex_Log._Write(m_xlog, ex, "xInspection.Reason_Name_To_Count_Update({0}, {1}) Fail", teModule, strID);
				}
			}
		}

		public static void		Reason_Final_To_Count_Update(List<string> ltCAN_Info)
		{
			lock (m_lock_reason)
			{
				try
				{
					bool bchange = false;
					int nsize = ltCAN_Info.Count / 2, nfinal_index = -1, nreason_value = 0;
					List<string> ltcount = m_io._Get_List(gi.me.lINS_Reason_Count_Final), ltsplit;
					string strreason_name;
					for (int nindex = 0; nindex < nsize; nindex++)
					{
						nreason_value = int.Parse(ltCAN_Info[nsize + nindex]);
						if (nreason_value <= 0) continue;

						bchange = true;
						strreason_name = xInspection_Data.Reason_Get_Name(nreason_value);
						m_xsplit._Set_Split(strreason_name, "_", StringSplitOptions.None, out ltsplit);
						if (ltsplit.Count != 2 ||
							string.IsNullOrWhiteSpace(ltsplit[1]) == true ||
							strreason_name == xDefine.cJUDGE_NOT_PROCESS_DONE ||
							m_dtreason_name_to_io_final_index.ContainsKey(ltsplit[1]) != true) ltcount[ltcount.Count - 1] = (int.Parse(ltcount[ltcount.Count - 1]) + 1).ToString();
						else
						{
							nfinal_index = m_dtreason_name_to_io_final_index[ltsplit[1]];
							ltcount[nfinal_index] = (int.Parse(ltcount[nfinal_index]) + 1).ToString();
						}
					}
					if (bchange == true) m_io._Set_List(gi.me.lINS_Reason_Count_Final, ltcount);
				}
				catch (Exception ex)
				{
					xUtility_Ex_Log._Write(m_xlog, ex, "xInspection.Reason_Final_To_Count_Update({0}) Fail", ltCAN_Info.Count);
				}
			}
		}

	}
}
