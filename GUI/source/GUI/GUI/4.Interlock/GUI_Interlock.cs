using System;
using System.Collections.Generic;
using System.Drawing;
using EF.Factory;
using EF.Part;
using EF.Utility;
using IO_INFO;


namespace GUI
{
	class GUI_Interlock : iGUI_Interlock
	{
		private const string cGUI_INTERLOCK = "GUI INTERLOCK";



		private enum teCHECK_SIGNAL
		{
			EQUAL = 0,
			NOT_EQUAL,
			LARGE,
			SMALL,
			MORE,
			LEFF,
		}



		private iIO m_io				= null;
		private iCommon_Log m_log		= null;
		private xUtility_Split m_xsplit	= new xUtility_Split();



		public override int _Object_Start(string strObject_Name, iFactory piFactory, List<string> ltOption)
		{
			m_log		= piFactory._Get_Handle_Common_Log("gui_exception");

			try
			{
				m_io	= piFactory._Get_Handle_IO();

			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]GUI_Interlock._Object_Start({0}, {1}) Fail", strObject_Name, ltOption.Count);

				return -1;
			}

			return 1;
		}

		public override int _Object_Version(out List<string> ltData)
		{
			ltData = new List<string>();

			try
			{
				ltData.Add("2022-12-12 : 개발 Start");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "[GUI]GUI_Interlock._Object_Version() Fail");

				return -1;
			}

			return 1;
		}

		public override int _Check(string strIO_Name, string strSet_Value)
		{
			int nresult = 1;

			try
			{
				List<string> ltsplit;
				if (m_xsplit._Set_Split(strIO_Name, "+", StringSplitOptions.None, out ltsplit) != 2)	return 1;
				List<string> ltmessage = new List<string>();


				switch (ltsplit[1])
				{
					case gi.SEQ.dLOT_Control:
						switch (strSet_Value)
						{
							case gd.SEQ.dLOT_Control.Start:	break;
						}
						break;
				
					

					
				}

				if (nresult < 1)
				{
					Check_Interlock(strIO_Name, strSet_Value, ref nresult, ref ltmessage);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "[GUI]GUI_Interlock._Check({0}, {1}) Fail", strIO_Name, strSet_Value);

				return -1;
			}

			return nresult;
		}

		public override int _Check(string strIO_Name, List<string> ltSet_Value)
		{
			try
			{

			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "[GUI]GUI_Interlock._Check({0}, {1}) Fail", strIO_Name, ltSet_Value.Count);

				return -1;
			}

			return 1;
		}

		public override int _Check(string strIO_Name, int nIndex_No, string strSet_Value)
		{
			try
			{

			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "[GUI]GUI_Interlock._Check({0}, {1}, {2}) Fail", strIO_Name, nIndex_No, strSet_Value);

				return -1;
			}

			return 1;
		}



		private int			Check_IO(string strIO_Name, string strIO_Value, teCHECK_SIGNAL teCheck_Signal, string strMessage, ref int nResult, ref List<string> ltMessage, bool bSEQ_Module_Name_Add = true)
		{
			try
			{
				bool binterlock_occur = false;
				if (bSEQ_Module_Name_Add == true)
				{
					switch (teCheck_Signal)
					{
						case teCHECK_SIGNAL.EQUAL:
							if (m_io._Equal(gm.SEQ, strIO_Name, strIO_Value) > 0)	binterlock_occur = true;

							break;
						case teCHECK_SIGNAL.NOT_EQUAL:
							if (m_io._Equal(gm.SEQ, strIO_Name, strIO_Value) < 0)	binterlock_occur = true;

							break;
						default:
							double dvalue = m_io._Get_Analog_Double(gm.SEQ, strIO_Name);
							if		(teCheck_Signal == teCHECK_SIGNAL.LARGE)
							{
								if (dvalue < double.Parse(strIO_Value))				binterlock_occur = true;
							}
							else if (teCheck_Signal == teCHECK_SIGNAL.SMALL)
							{
								if (dvalue > double.Parse(strIO_Value))				binterlock_occur = true;
							}
							else if (teCheck_Signal == teCHECK_SIGNAL.MORE)
							{
								if (dvalue <= double.Parse(strIO_Value))			binterlock_occur = true;
							}
							else
							{
								if (dvalue >= double.Parse(strIO_Value))			binterlock_occur = true;
							}

							break;
					}
				}
				else
				{
					switch (teCheck_Signal)
					{
						case teCHECK_SIGNAL.EQUAL:
							if (m_io._Equal(strIO_Name, strIO_Value) > 0)			binterlock_occur = true;

							break;
						case teCHECK_SIGNAL.NOT_EQUAL:
							if (m_io._Equal(strIO_Name, strIO_Value) < 0)			binterlock_occur = true;

							break;
						default:
							double dvalue = m_io._Get_Analog_Double(strIO_Name);
							if		(teCheck_Signal == teCHECK_SIGNAL.LARGE)
							{
								if (dvalue < double.Parse(strIO_Value))				binterlock_occur = true;
							}
							else if (teCheck_Signal == teCHECK_SIGNAL.SMALL)
							{
								if (dvalue > double.Parse(strIO_Value))				binterlock_occur = true;
							}
							else if (teCheck_Signal == teCHECK_SIGNAL.MORE)
							{
								if (dvalue <= double.Parse(strIO_Value))			binterlock_occur = true;
							}
							else
							{
								if (dvalue >= double.Parse(strIO_Value))			binterlock_occur = true;
							}

							break;
					}
				}

				if (binterlock_occur == true)
				{
					nResult = -1;
					if (ltMessage.Count > 0)	ltMessage.Insert(0, string.Format("[NG] {0}", strMessage));
					else						ltMessage.Add(string.Format("[NG] {0}", strMessage));
				}
				else							ltMessage.Add(string.Format("[OK] {0}", strMessage));
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "[GUI]GUI_Interlock.Check_IO({0}, {1}, {2}, {3}, {4}, {5}, {6}) Fail", strIO_Name, strIO_Value, teCheck_Signal, strMessage, nResult, ltMessage.Count, bSEQ_Module_Name_Add);

				return -1;
			}

			return 1;
		}

		private int			Check_IO(string strIO_Name, List<string> ltIO_Value, teCHECK_SIGNAL teCheck_Signal, string strMessage, ref int nResult, ref List<string> ltMessage, bool bSEQ_Module_Name_Add = true)
		{
			try
			{
				bool binterlock_occur = false;
				if (bSEQ_Module_Name_Add == true)
				{
					switch (teCheck_Signal)
					{
						case teCHECK_SIGNAL.EQUAL:
							foreach (string strvalue in ltIO_Value)
							{
								if (m_io._Equal(gm.SEQ, strIO_Name, strvalue) > 0)	
								{
									binterlock_occur = true;

									break;
								}
							}

							break;
						case teCHECK_SIGNAL.NOT_EQUAL:
							foreach (string strvalue in ltIO_Value)
							{
								if (m_io._Equal(gm.SEQ, strIO_Name, strvalue) < 0)
								{
									binterlock_occur = true;

									break;
								}
							}

							break;
						default:
							double dvalue = m_io._Get_Analog_Double(gm.SEQ, strIO_Name);
							if		(teCheck_Signal == teCHECK_SIGNAL.LARGE)
							{
								foreach (string strvalue in ltIO_Value)
								{
									if (dvalue < double.Parse(strvalue))
									{
										binterlock_occur = true;

										break;
									}
								}
							}
							else if (teCheck_Signal == teCHECK_SIGNAL.SMALL)
							{
								foreach (string strvalue in ltIO_Value)
								{
									if (dvalue > double.Parse(strvalue))
									{
										binterlock_occur = true;

										break;
									}
								}
							}
							else if (teCheck_Signal == teCHECK_SIGNAL.MORE)
							{
								foreach (string strvalue in ltIO_Value)
								{
									if (dvalue <= double.Parse(strvalue))
									{
										binterlock_occur = true;

										break;
									}
								}
							}
							else
							{
								foreach (string strvalue in ltIO_Value)
								{
									if (dvalue >= double.Parse(strvalue))
									{
										binterlock_occur = true;

										break;
									}
								}
							}

							break;
					}
				}
				else
				{
					switch (teCheck_Signal)
					{
						case teCHECK_SIGNAL.EQUAL:
							foreach (string strvalue in ltIO_Value)
							{
								if (m_io._Equal(strIO_Name, strvalue) > 0)
								{
									binterlock_occur = true;

									break;
								}
							}

							break;
						case teCHECK_SIGNAL.NOT_EQUAL:
							foreach (string strvalue in ltIO_Value)
							{
								if (m_io._Equal(strIO_Name, strvalue) < 0)
								{
									binterlock_occur = true;

									break;
								}
							}

							break;
						default:
							double dvalue = m_io._Get_Analog_Double(strIO_Name);
							if		(teCheck_Signal == teCHECK_SIGNAL.LARGE)
							{
								foreach (string strvalue in ltIO_Value)
								{
									if (dvalue < double.Parse(strvalue))
									{
										binterlock_occur = true;

										break;
									}
								}
							}
							else if (teCheck_Signal == teCHECK_SIGNAL.SMALL)
							{
								foreach (string strvalue in ltIO_Value)
								{
									if (dvalue > double.Parse(strvalue))
									{
										binterlock_occur = true;

										break;
									}
								}
							}
							else if (teCheck_Signal == teCHECK_SIGNAL.MORE)
							{
								foreach (string strvalue in ltIO_Value)
								{
									if (dvalue <= double.Parse(strvalue))
									{
										binterlock_occur = true;

										break;
									}
								}
							}
							else
							{
								foreach (string strvalue in ltIO_Value)
								{
									if (dvalue >= double.Parse(strvalue))
									{
										binterlock_occur = true;

										break;
									}
								}
							}

							break;
					}
				}

				if (binterlock_occur == true)
				{
					nResult = -1;
					if (ltMessage.Count > 0)	ltMessage.Insert(0, string.Format("[NG] {0}", strMessage));
					else						ltMessage.Add(string.Format("[NG] {0}", strMessage));
				}
				else							ltMessage.Add(string.Format("[OK] {0}", strMessage));
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "[GUI]GUI_Interlock.Check_IO({0}, {1}, {2}, {3}, {4}, {5}, {6}) Fail", strIO_Name, ltIO_Value.Count, teCheck_Signal, strMessage, nResult, ltMessage.Count, bSEQ_Module_Name_Add);

				return -1;
			}

			return 1;
		}

		private int			Check_IO(List<string> ltIO_Name, List<string> ltIO_Value, teCHECK_SIGNAL teCheck_Signal, string strMessage, ref int nResult, ref List<string> ltMessage, bool bSEQ_Module_Name_Add = true)
		{
			try
			{
				if (ltIO_Name.Count != ltIO_Value.Count)
				{
					nResult = -1;

					if (ltMessage.Count > 0)	ltMessage.Insert(0, string.Format("[NG] {0}", strMessage));
					else						ltMessage.Add(string.Format("[NG] {0}", strMessage));

					return 1;
				}

				int nindex;
				bool binterlock_occur = false;
				if (bSEQ_Module_Name_Add == true)
				{
					switch (teCheck_Signal)
					{
						case teCHECK_SIGNAL.EQUAL:
							for (nindex = 0; nindex < ltIO_Name.Count; nindex++)
							{
								if (m_io._Equal(gm.SEQ, ltIO_Name[nindex], ltIO_Value[nindex]) > 0)
								{
									binterlock_occur = true;

									break;
								}
							}

							break;
						case teCHECK_SIGNAL.NOT_EQUAL:
							for (nindex = 0; nindex < ltIO_Name.Count; nindex++)
							{
								if (m_io._Equal(gm.SEQ, ltIO_Name[nindex], ltIO_Value[nindex]) < 0)
								{
									binterlock_occur = true;

									break;
								}
							}

							break;
						default:
							for (nindex = 0; nindex < ltIO_Name.Count; nindex++)
							{
								double dvalue = m_io._Get_Analog_Double(gm.SEQ, ltIO_Name[nindex]);
								if		(teCheck_Signal == teCHECK_SIGNAL.LARGE)
								{
									if (dvalue < double.Parse(ltIO_Value[nindex]))
									{
										binterlock_occur = true;

										break;
									}
								}
								else if (teCheck_Signal == teCHECK_SIGNAL.SMALL)
								{
									if (dvalue > double.Parse(ltIO_Value[nindex]))
									{
										binterlock_occur = true;

										break;
									}
								}
								else if (teCheck_Signal == teCHECK_SIGNAL.MORE)
								{
									if (dvalue <= double.Parse(ltIO_Value[nindex]))
									{
										binterlock_occur = true;

										break;
									}
								}
								else
								{
									if (dvalue >= double.Parse(ltIO_Value[nindex]))
									{
										binterlock_occur = true;

										break;
									}
								}
							}

							break;
					}
				}
				else
				{
					switch (teCheck_Signal)
					{
						case teCHECK_SIGNAL.EQUAL:
							for (nindex = 0; nindex < ltIO_Name.Count; nindex++)
							{
								if (m_io._Equal(ltIO_Name[nindex], ltIO_Value[nindex]) > 0)
								{
									binterlock_occur = true;

									break;
								}
							}

							break;
						case teCHECK_SIGNAL.NOT_EQUAL:
							for (nindex = 0; nindex < ltIO_Name.Count; nindex++)
							{
								if (m_io._Equal(ltIO_Name[nindex], ltIO_Value[nindex]) < 0)
								{
									binterlock_occur = true;

									break;
								}
							}

							break;
						default:
							for (nindex = 0; nindex < ltIO_Name.Count; nindex++)
							{
								double dvalue = m_io._Get_Analog_Double(ltIO_Name[nindex]);
								if		(teCheck_Signal == teCHECK_SIGNAL.LARGE)
								{
									if (dvalue < double.Parse(ltIO_Value[nindex]))
									{
										binterlock_occur = true;

										break;
									}
								}
								else if (teCheck_Signal == teCHECK_SIGNAL.SMALL)
								{
									if (dvalue > double.Parse(ltIO_Value[nindex]))
									{
										binterlock_occur = true;

										break;
									}
								}
								else if (teCheck_Signal == teCHECK_SIGNAL.MORE)
								{
									if (dvalue <= double.Parse(ltIO_Value[nindex]))
									{
										binterlock_occur = true;

										break;
									}
								}
								else
								{
									if (dvalue >= double.Parse(ltIO_Value[nindex]))
									{
										binterlock_occur = true;

										break;
									}
								}
							}

							break;
					}
				}

				if (binterlock_occur == true)
				{
						nResult = -1;

						if (ltMessage.Count > 0)	ltMessage.Insert(0, string.Format("[NG] {0}", strMessage));
						else						ltMessage.Add(string.Format("[NG] {0}", strMessage));
				}
				else	ltMessage.Add(string.Format("[OK] {0}", strMessage));
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "[GUI]GUI_Interlock.Check_IO({0}, {1}, {2}, {3}, {4}, {5}, {6}) Fail", ltIO_Name.Count, ltIO_Value.Count, teCheck_Signal, strMessage, nResult, ltMessage.Count, bSEQ_Module_Name_Add);

				return -1;
			}

			return 1;
		}

		private int			Check_IO(List<string> ltIO_Name, List<string> ltIO_Value, List<teCHECK_SIGNAL> ltCheck_Signal, string strMessage, ref int nResult, ref List<string> ltMessage, bool bSEQ_Module_Name_Add = true)
		{
			try
			{
				if (ltIO_Name.Count != ltIO_Value.Count ||
					ltIO_Name.Count != ltCheck_Signal.Count)
				{
					nResult = -1;

					if (ltMessage.Count > 0)	ltMessage.Insert(0, string.Format("[NG] {0}", strMessage));
					else						ltMessage.Add(string.Format("[NG] {0}", strMessage));

					return 1;
				}

				int nindex;
				bool binterlock_occur = false;
				if (bSEQ_Module_Name_Add == true)
				{
					for (nindex = 0; nindex < ltIO_Name.Count; nindex++)
					{
						switch (ltCheck_Signal[nindex])
						{
							case teCHECK_SIGNAL.EQUAL:
								if (m_io._Equal(gm.SEQ, ltIO_Name[nindex], ltIO_Value[nindex]) > 0)	binterlock_occur = true;

								break;
							case teCHECK_SIGNAL.NOT_EQUAL:
								if (m_io._Equal(gm.SEQ, ltIO_Name[nindex], ltIO_Value[nindex]) < 0)	binterlock_occur = true;

								break;
							default:
								double dvalue = m_io._Get_Analog_Double(gm.SEQ, ltIO_Name[nindex]);
								if		(ltCheck_Signal[nindex] == teCHECK_SIGNAL.LARGE)
								{
									if (dvalue < double.Parse(ltIO_Value[nindex]))	binterlock_occur = true;
								}
								else if (ltCheck_Signal[nindex] == teCHECK_SIGNAL.SMALL)
								{
									if (dvalue > double.Parse(ltIO_Value[nindex]))	binterlock_occur = true;
								}
								else if (ltCheck_Signal[nindex] == teCHECK_SIGNAL.MORE)
								{
									if (dvalue <= double.Parse(ltIO_Value[nindex]))	binterlock_occur = true;
								}
								else
								{
									if (dvalue >= double.Parse(ltIO_Value[nindex]))	binterlock_occur = true;
								}

								break;
						}

						if (binterlock_occur == true)	break;
					}
				}
				else
				{
					for (nindex = 0; nindex < ltIO_Name.Count; nindex++)
					{
						switch (ltCheck_Signal[nindex])
						{
							case teCHECK_SIGNAL.EQUAL:
								if (m_io._Equal(ltIO_Name[nindex], ltIO_Value[nindex]) > 0)	binterlock_occur = true;

								break;
							case teCHECK_SIGNAL.NOT_EQUAL:
								if (m_io._Equal(ltIO_Name[nindex], ltIO_Value[nindex]) < 0)	binterlock_occur = true;

								break;
							default:
								double dvalue = m_io._Get_Analog_Double(ltIO_Name[nindex]);
								if		(ltCheck_Signal[nindex] == teCHECK_SIGNAL.LARGE)
								{
									if (dvalue < double.Parse(ltIO_Value[nindex]))	binterlock_occur = true;
								}
								else if (ltCheck_Signal[nindex] == teCHECK_SIGNAL.SMALL)
								{
									if (dvalue > double.Parse(ltIO_Value[nindex]))	binterlock_occur = true;
								}
								else if (ltCheck_Signal[nindex] == teCHECK_SIGNAL.MORE)
								{
									if (dvalue <= double.Parse(ltIO_Value[nindex]))	binterlock_occur = true;
								}
								else
								{
									if (dvalue >= double.Parse(ltIO_Value[nindex]))	binterlock_occur = true;
								}

								break;
						}

						if (binterlock_occur == true)	break;
					}
				}

				if (binterlock_occur == true)
				{
						nResult = -1;

						if (ltMessage.Count > 0)	ltMessage.Insert(0, string.Format("[NG] {0}", strMessage));
						else						ltMessage.Add(string.Format("[NG] {0}", strMessage));
				}
				else	ltMessage.Add(string.Format("[OK] {0}", strMessage));
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "[GUI]GUI_Interlock.Check_IO({0}, {1}, {2}, {3}, {4}, {5}, {6}) Fail", ltIO_Name.Count, ltIO_Value.Count, ltCheck_Signal.Count, strMessage, nResult, ltMessage.Count, bSEQ_Module_Name_Add);

				return -1;
			}

			return 1;
		}

		private int			Check_Interlock(string strIO_Name, string strIO_Value, ref int nResult, ref List<string> ltMessage)
		{
			try
			{
				if (nResult < 0)
				{
					List<string> ltshow_msg		= new List<string>();
					List<Color> ltcolor_back	= new List<Color>();
					List<Color> ltcolor_fore	= new List<Color>();

					ltshow_msg.Add(string.Format("IO NAME : {0}   <<<===    SET VALUE : {1}", strIO_Name, strIO_Value));
					ltcolor_back.Add(Color.FromArgb(50, 50, 50));
					ltcolor_fore.Add(Color.White);

					foreach (string strmsg in ltMessage)
					{
						ltshow_msg.Add(strmsg);
						ltcolor_back.Add(Color.FromArgb(50, 50, 50));

						if (strmsg.IndexOf("[NG]") == 0)	ltcolor_fore.Add(Color.Yellow);
						else								ltcolor_fore.Add(Color.White);
					}

					xPart_Message_Confirm xpart = new xPart_Message_Confirm();
					xpart._Show(ltshow_msg, ltcolor_back, ltcolor_fore, cGUI_INTERLOCK);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "[GUI]GUI_Interlock.Check_Interlock({0}, {1}, {2}, {3}) Fail", strIO_Name, strIO_Value, nResult, ltMessage.Count);

				return -1;
			}

			return 1;
		}
	}
}
