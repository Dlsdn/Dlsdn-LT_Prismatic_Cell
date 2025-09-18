using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.IO;
using System.Net;
using System.Net.Sockets;
using EF.Driver;
using EF.Log;
using EF.Utility;



namespace INSPECTION_SIMULATOR
{
	public class xSocket
	{
		private Main m_main								= null;
		private xLog m_xlog								= null;
		private xTCPIP_Server m_xtcpip_server			= new xTCPIP_Server();
		private static Random m_rnd						= new Random();
		private xUtility_Path m_xpath					= new xUtility_Path();

		private List<string> m_ltimage_path_top			= new List<string>();
		private List<string> m_ltimage_path_bottom		= new List<string>();
		private List<string> m_ltimage_path_side1_s0	= new List<string>();
		private List<string> m_ltimage_path_side1_s1	= new List<string>();
		private List<string> m_ltimage_path_side2_s0	= new List<string>();
		private List<string> m_ltimage_path_side2_s1	= new List<string>();
		private List<string> m_ltimage_path_height_s0	= new List<string>();
		private List<string> m_ltimage_path_height_s1	= new List<string>();


		private List<string> m_ltreason					= new List<string>();

		private bool m_bimage_save						= true;
		private string m_strtype = "", m_strrecipe = "", m_strimage_folder_root = "E:\\VisionSys\\INSPECT", m_strimage_key_name = "";
		private int m_ntype_no = 0, m_ngrid_row = 0, m_nng_ratio = 5;


		public int Set_Start(Main pMain, xLog xLog, string strType, string strImage_Key_Name, int nType_No, int nGrid_Row, string strLocal_IP, string strLocal_Port)
		{
			try
			{
				m_main				= pMain;
				m_xlog				= xLog;
				m_strtype			= strType;


                if (strImage_Key_Name == "TOP") m_strimage_key_name = "TOP1";
                else if (strImage_Key_Name == "BOTTOM") m_strimage_key_name = "BOTTOM1";
                else if (strImage_Key_Name == "HEIGHT") m_strimage_key_name = "HEIGHT1";
                else m_strimage_key_name = strImage_Key_Name;

                //m_strimage_key_name = strImage_Key_Name;

                m_ntype_no			= nType_No;
				m_ngrid_row			= nGrid_Row;

				xJson.Set_Start(xLog);

				string strfile;
				m_xpath._Make_Path("config.ini", out strfile);
				if (m_xpath._Is_File(strfile) < 0) throw new Exception(string.Format("Path file : {0}\nFile not exist", strfile));

				string strget;
				xUtility_Split xsplit = new xUtility_Split();
				xUtility_IniFile xini_file = new xUtility_IniFile();
				xini_file._Get_Data(strfile, "REASON", strType, out strget);
				if (string.IsNullOrWhiteSpace(strget) == true) throw new Exception(string.Format("Path file : {0}\nSection : 'REASON', Key : '{0}'\nData empty", strfile, strType));
				xsplit._Set_Split(strget.Trim(), ",", StringSplitOptions.RemoveEmptyEntries, out m_ltreason);


				m_xtcpip_server._Bind(strLocal_IP, strLocal_Port);
				m_xtcpip_server._Set_Option_Nagle_Algorithm_Disable(true);
				m_xtcpip_server.m_evReceive			+= OnReceive;
				m_xtcpip_server.m_evAccept			+= OnAccept;
				m_xtcpip_server.m_evDisconnection	+= OnDisconnection;

				Image_Source("image_top",		out m_ltimage_path_top);
				Image_Source("image_bottom",	out m_ltimage_path_bottom);
				Image_Source("image_side1_s0",	out m_ltimage_path_side1_s0);
				Image_Source("image_side1_s1",	out m_ltimage_path_side1_s1);
				Image_Source("image_side2_s0",	out m_ltimage_path_side2_s0);
				Image_Source("image_side2_s1",	out m_ltimage_path_side2_s1);
				Image_Source("image_height_s0", out m_ltimage_path_height_s0);
				Image_Source("image_height_s1", out m_ltimage_path_height_s1);

			}
			catch (Exception ex)
			{
				xUtility_Ex_Console._Write(ex, "xSocket.Set_Start() Fail");
			}

			return -1;
		}

		public int	Set_Stop()
		{
			try
			{
				m_xtcpip_server._Close(true);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console._Write(ex, "xSocket.Set_Start() Fail");

				return -1;
			}

			return 1;
		}

		public int	Set_Image_Make_Drive_Change(string strDrive)
		{
			try
			{
				m_strimage_folder_root = string.Format("{0}:\\VisionSys\\INSPECT\\", strDrive);


			}
			catch (Exception ex)
			{
				xUtility_Ex_Console._Write(ex, "xSocket.Set_Image_Make_Drive_Change({0}) Fail", strDrive);

				return -1;
			}

			return 1;
		}

		public int	Set_NG_Ratio(int nRatio)
		{
			try
			{
				m_nng_ratio = nRatio;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console._Write(ex, "xSocket.Set_NG_Ratio({0}) Fail", nRatio);

				return -1;
			}

			return 1;
		}

		public int	Set_Image_Save(bool bSave)
		{
			try
			{
				m_bimage_save = bSave;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console._Write(ex, "xSocket.Set_Image_Save({0}) Fail", bSave);

				return -1;
			}

			return 1;
		}

		public void OnReceive(Socket skClient, byte[] abyData, int nSize_Receive)
		{
			try
			{
				string strreceive = Encoding.Default.GetString(abyData);

				m_xlog._Write("{0}{1} : RECEIVE : {2}", m_strtype, m_ntype_no, strreceive);

				object oresult;
				teJSON_TYPE_RECEIVE tetype;
				if (xJson.Receive(strreceive, out tetype, out oresult) > 0)
				{
					switch (tetype)
					{
						case teJSON_TYPE_RECEIVE.HEART_BEAT:
							{
								JSON_SECTION_HEART_BEAT json_receive = (JSON_SECTION_HEART_BEAT)oresult;

								m_main.Update_Data(m_ngrid_row, tetype.ToString(), json_receive._seq, strreceive);

								string strsend;
								JSON_SECTION_HEART_BEAT json_send = new JSON_SECTION_HEART_BEAT();
								json_send._cmd = json_receive._cmd;
								json_send._seq = json_receive._seq;
								xJson.Send(teJSON_TYPE_SEND.HEART_BEAT, m_strtype, json_send, out strsend);

								byte[] bysend = Encoding.Default.GetBytes(strsend);
								m_xtcpip_server._Send(skClient, bysend, bysend.Length, 1000);

								m_main.Update_Data(m_ngrid_row, teJSON_TYPE_SEND.HEART_BEAT.ToString(), json_receive._seq, strsend);

								m_xlog._Write("{0}{1} : SEND : {2}", m_strtype, m_ntype_no, strsend);
							}

							break;
						case teJSON_TYPE_RECEIVE.SET_RECIPE:
							{
								JSON_SECTION_RECIPE json_receive = (JSON_SECTION_RECIPE)oresult;
								m_strrecipe = json_receive.model;

								m_main.Update_Data(m_ngrid_row, tetype.ToString(), json_receive._seq, strreceive);

								string strsend;
								JSON_SECTION_RECIPE_ACK json_send = new JSON_SECTION_RECIPE_ACK();
								json_send._cmd = "recipe_ack";
								json_send._seq = json_receive._seq;
								json_send.judge = "OK";
								json_send.type = m_strtype.ToLower();
								xJson.Send(teJSON_TYPE_SEND.RECIPE_ACK, m_strtype, json_send, out strsend);

								byte[] bysend = Encoding.Default.GetBytes(strsend);
								m_xtcpip_server._Send(skClient, bysend, bysend.Length, 1000);

								m_main.Update_Data(m_ngrid_row, teJSON_TYPE_SEND.RECIPE_ACK.ToString(), json_receive._seq, strsend);

								m_xlog._Write("{0}{1} : SEND : {2}", m_strtype, m_ntype_no, strsend);
							}

							break;
						case teJSON_TYPE_RECEIVE.GRAB_START:
							{
								Thread.Sleep(10);

								JSON_SECTION_GRAB_START json_receive = (JSON_SECTION_GRAB_START)oresult;

								m_main.Update_Data(m_ngrid_row, tetype.ToString(), json_receive._seq, strreceive);

								string strsend;
								JSON_SECTION_GRAB_ACK json_send1 = new JSON_SECTION_GRAB_ACK();
								json_send1._cmd = "grab_ack";
								json_send1._seq = json_receive._seq;
								json_send1.type = json_receive.type;
								xJson.Send(teJSON_TYPE_SEND.GRAB_ACK, m_strtype, json_send1, out strsend);

								byte[] bysend = Encoding.Default.GetBytes(strsend);
								m_xtcpip_server._Send(skClient, bysend, bysend.Length, 1000);

								m_main.Update_Data(m_ngrid_row, teJSON_TYPE_SEND.GRAB_ACK.ToString(), json_receive._seq, strsend);

								m_xlog._Write("{0}{1} : SEND : {2}", m_strtype, m_ntype_no, strsend);

								Thread.Sleep(10);

								JSON_SECTION_GRAB_DONE json_send2 = new JSON_SECTION_GRAB_DONE();
								json_send2._cmd = "grab_done";
								json_send2._seq = json_receive._seq;
								json_send2.judge = "OK";
								json_send2.type = json_receive.type;
								xJson.Send(teJSON_TYPE_SEND.GRAB_DONE, m_strtype, json_send2, out strsend);

								bysend = Encoding.Default.GetBytes(strsend);
								m_xtcpip_server._Send(skClient, bysend, bysend.Length, 1000);

								m_main.Update_Data(m_ngrid_row, teJSON_TYPE_SEND.GRAB_DONE.ToString(), json_receive._seq, strsend);

								m_xlog._Write("{0}{1} : SEND : {2}", m_strtype, m_ntype_no, strsend);

								Thread.Sleep(10);


								JSON_SECTION_PROCESS_DONE json_send3 = new JSON_SECTION_PROCESS_DONE();
								json_send3._cmd		= "process_done";
								json_send3._seq		= json_receive._seq;
								json_send3.type		= json_receive.type;
								json_send3.unit_pos = json_receive.unit_pos;
								json_send3.unit_no	= json_receive.unit_no[0];
								json_send3.judge	= json_receive.type;
								json_send3.lot_id	= json_receive.lot_id;
								json_send3.tray_id	= json_receive.tray_id;
								json_send3.section	= json_receive.section;
								json_send3.judges	= new List<INSPECTION_JUDGE>();
								json_send3.section	= json_receive.section;

								string strpath_common_front, strpath_common_back;
								string stryear, strmonth, strday, strhour, strminute, strtray_id_date_time;
								string strinner_id, strcell_id = "", strtray_id, strlot_id, strrecipe, strpin_number;
								string strjudge, strreason;

								strlot_id = json_receive.lot_id;
								strtray_id = json_receive.tray_id;
								strrecipe = m_strrecipe;
								strtray_id_date_time = strtray_id.Substring(strtray_id.Length - 14);

								strhour = strtray_id_date_time.Substring(8, 2);
								strminute = strtray_id_date_time.Substring(10, 2);

								for (int nindex = 0; nindex < json_receive.unique_id.Count; nindex++)
								{
									if (json_receive.unique_id[nindex].IndexOf("empty", StringComparison.CurrentCultureIgnoreCase) >= 0) continue;

									strinner_id = json_receive.unique_id[nindex];
									strpin_number = json_receive.unit_no[nindex].ToString();

									stryear = strinner_id.Substring(0, 4);
									strmonth = strinner_id.Substring(4, 2);
									strday = strinner_id.Substring(6, 2);

									INSPECTION_JUDGE insp_judge = new INSPECTION_JUDGE();

									if (m_strimage_key_name.Equals("Bottom1", StringComparison.CurrentCultureIgnoreCase) == true)
									{
										DateTime dt = DateTime.Now;
										DateTime today = DateTime.Today;
										string julianDate = today.ToString("yy") + today.DayOfYear.ToString("D3");

										string strdate_and_time = string.Format("XXXXXX{0}{1:00}{2:000}", julianDate, dt.Second, dt.Millisecond);

										insp_judge.datacode_datacode = strdate_and_time;
									}


									if (m_rnd.Next(100) < m_nng_ratio)
									{
										insp_judge.judge = "NG";
										insp_judge.reason = m_ltreason[xUtility_Random._Get(m_ltreason.Count)];
									}
									else
									{
										insp_judge.judge = "OK";
										insp_judge.reason = "OK";
									}




									strjudge = insp_judge.judge;
									strreason = insp_judge.reason;

									if (m_bimage_save == true)
									{
										strpath_common_front = string.Format("{0}{1}\\{2}\\{3}\\{4}\\RESULT_TYPE\\{5}\\{6}{7}_{8}\\{1}_{5}_{8}_{9:000}_",
																						m_strimage_folder_root,
																						strrecipe,
																						stryear,
																						strmonth,
																						strday,
																						strlot_id,
																						strhour,
																						strminute,
																						strtray_id,
																						int.Parse(strpin_number));
										strpath_common_back = string.Format("_{0}_{1}.jpg",
																						string.IsNullOrWhiteSpace(strcell_id) == true ? "" : strcell_id,
																						strinner_id);

										string strresult_image_path = string.Format("{0}S{1}_{2}_{3}_{4}{5}",
																						strpath_common_front,
																						json_receive.section,
																						m_strimage_key_name,
																						strjudge,
																						strreason,
																						strpath_common_back);

										if (m_xpath._Is_Directory(strresult_image_path.Substring(0, strresult_image_path.LastIndexOf("\\"))) < 0)
										{
											m_xpath._Make_Directory(strresult_image_path.Substring(0, strresult_image_path.LastIndexOf("\\")));
										}

										if (m_strimage_key_name.Equals("Top1", StringComparison.CurrentCultureIgnoreCase) == true)
										{
											m_xpath._Copy_File(m_ltimage_path_top[(int)m_rnd.Next(m_ltimage_path_top.Count)], strresult_image_path);
										}
										else if (m_strimage_key_name.Equals("Bottom1", StringComparison.CurrentCultureIgnoreCase) == true)
										{
											m_xpath._Copy_File(m_ltimage_path_bottom[(int)m_rnd.Next(m_ltimage_path_bottom.Count)], strresult_image_path);
										}
										else if (m_strimage_key_name.Equals("Side1", StringComparison.CurrentCultureIgnoreCase) == true )
										{
											if(json_receive.section == 0) m_xpath._Copy_File(m_ltimage_path_side1_s0[(int)m_rnd.Next(m_ltimage_path_side1_s0.Count)], strresult_image_path);
											else						  m_xpath._Copy_File(m_ltimage_path_side1_s1[(int)m_rnd.Next(m_ltimage_path_side1_s1.Count)], strresult_image_path);
										}
										else if (m_strimage_key_name.Equals("Side2", StringComparison.CurrentCultureIgnoreCase) == true )
										{
											if (json_receive.section == 0)  m_xpath._Copy_File(m_ltimage_path_side2_s0[(int)m_rnd.Next(m_ltimage_path_side2_s0.Count)], strresult_image_path);
											else							m_xpath._Copy_File(m_ltimage_path_side2_s1[(int)m_rnd.Next(m_ltimage_path_side2_s1.Count)], strresult_image_path);
										}
										else if (m_strimage_key_name.Equals("Height1", StringComparison.CurrentCultureIgnoreCase) == true)
										{
											if (json_receive.section == 0)  m_xpath._Copy_File(m_ltimage_path_height_s0[(int)m_rnd.Next(m_ltimage_path_height_s0.Count)], strresult_image_path);
											else							m_xpath._Copy_File(m_ltimage_path_height_s1[(int)m_rnd.Next(m_ltimage_path_height_s1.Count)], strresult_image_path);
										}

									}

									insp_judge.unique_id = json_receive.unique_id[nindex];
									insp_judge.unit_no = json_receive.unit_no[nindex];
									
									json_send3.judges.Add(insp_judge);
								}

								xJson.Send(teJSON_TYPE_SEND.PROCESS_DONE, m_strtype, json_send3, out strsend);

								bysend = Encoding.Default.GetBytes(strsend);
								m_xtcpip_server._Send(skClient, bysend, bysend.Length, 1000);

								m_main.Update_Data(m_ngrid_row, teJSON_TYPE_SEND.PROCESS_DONE.ToString(), json_receive._seq, strsend);

								m_xlog._Write("{0}{1} : SEND : {2}", m_strtype, m_ntype_no, strsend);
							}

							break;
					}
				}
				else
				{
					m_xlog._Write("xJson.Receive() Fail");
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xSocket.OnReceive() Fail");
			}
		}

		public void OnAccept(Socket skClient)
		{
			try
			{
				string strip = ((IPEndPoint)skClient.RemoteEndPoint).Address.ToString();
				string strport = ((IPEndPoint)skClient.RemoteEndPoint).Port.ToString();

				m_xlog._Write("xSocket.OnAccept(Client Info[IP : {0}, Port : {1}]) Start", strip, strport);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xSocket.OnAccept() Fail");
			}
		}

		public void OnDisconnection(Socket skClient)
		{
			try
			{
				string strip = ((IPEndPoint)skClient.RemoteEndPoint).Address.ToString();
				string strport = ((IPEndPoint)skClient.RemoteEndPoint).Port.ToString();

				m_xlog._Write("xSocket.OnDisconnection(Client Info[IP : {0}, Port : {1}]) Start", strip, strport);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xSocket.OnDisconnection() Fail");
			}
		}


		private void Image_Source(string strFolder_Name, out List<string> ltResult)
		{
			ltResult = new List<string>();

			try
			{
				string strfolder_main;
				xUtility_Path xpath = new xUtility_Path();
				xpath._Make_Path(strFolder_Name, out strfolder_main);
				if (xpath._Is_Directory(strfolder_main) > 0)
				{
					DirectoryInfo di = new DirectoryInfo(strfolder_main);

					foreach (FileInfo fi in di.GetFiles())
					{
						ltResult.Add(fi.FullName);
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console._Write(ex, "xSocket.Image_Source({0}) Fail", strFolder_Name);
			}
		}
	}
}
