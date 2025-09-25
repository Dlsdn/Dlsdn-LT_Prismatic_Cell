using System;
using System.Text;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Threading;
using EF.GUI.Utility;
using EF.Factory;
using EF.Utility;
using IO_INFO;



namespace GUI
{
	class xCommon
	{
		public enum teLANGUAGE
		{
			NONE = 0,
			KOREAN,
            ENGLISH,
        }

		private static iIO m_io												= null;
		private static iCommon_Log m_log									= null;
		internal static Color m_color_ok									= Color.FromArgb(255, 192, 128);

		internal static Dictionary<string, Color> m_dtreason_code_to_color	= new Dictionary<string, Color>();
		internal static Dictionary<string, Color> m_dttext_to_color			= new Dictionary<string, Color>();
		internal static Dictionary<string, string> m_dttext_to_reason_code	= new Dictionary<string, string>();

		public static int		Set_Start(iFactory piFactory)
		{
			try
			{
				if (m_io == null)
				{
					m_io = piFactory._Get_Handle_IO();
				}
				if (m_log == null) m_log = piFactory._Get_Handle_Common_Log("gui_exception");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console_And_Log._Write(m_log, ex, "xCommon.Set_Start() Fail");
			}

			return -1;
		}



		public static int		Check_Status_Run(string strIO_Name_Status)
		{
			try
			{
				string strstatus = m_io._Get(gm.SEQ, strIO_Name_Status);
				if (strstatus == "Run")	return 1;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console_And_Log._Write(m_log, ex, "xCommon.Check_Status_Run({0}) Fail", strIO_Name_Status);
			}

			return -1;
		}

		public static int		Check_Status_Run(string strIO_Name_Status, string strIO_Name_Mode, string strIO_Value_Mode)
		{
			try
			{
				string strstatus = m_io._Get(gm.SEQ, strIO_Name_Status);
				string strmode   = m_io._Get(gm.SEQ, strIO_Name_Mode);
				if (strstatus == "Run" &&
					strmode == strIO_Value_Mode)	return 1;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "xCommon.Check_Status_Run({0}, {1}, {2}) Fail", strIO_Name_Status, strIO_Name_Mode, strIO_Value_Mode);
			}

			return -1;
		}

		public static int		Check_Status_Idle_Aborted(string strIO)
		{
			try
			{
				string strstatus = m_io._Get(gm.SEQ, strIO);
				if (strstatus == "Idle" ||
					strstatus == "Aborted")	return 1;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console_And_Log._Write(m_log, ex, "xCommon.Check_Status_Idle_Aborted({0}) Fail", strIO);
			}

			return -1;
		}		
		


		public static int		SEQ_Run(string strIO_Name_Status, string strIO_Name_Mode, string strIO_Value_Mode)
		{
			try
			{
				m_io._Set(gm.SEQ, strIO_Name_Mode,	 strIO_Value_Mode);
				m_io._Set(gm.SEQ, strIO_Name_Status, "Run");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console._Write(ex, "xCommon.SEQ_Run({0}, {1}, {2}) Fail", strIO_Name_Status, strIO_Name_Mode, strIO_Value_Mode);

				return -1;
			}

			return 1;
		}

		public static int		SEQ_Abort(string strIO_Name_Status)
		{
			try
			{
				m_io._Set_Equal_Change(gm.SEQ, strIO_Name_Status, "Run", "Abort");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console._Write(ex, "xCommon.SEQ_Abort({0}) Fail", strIO_Name_Status);
			}

			return -1;
		}
		public static void		Update_CAN_Info(EF.Controls.Grid pGrid, string strIO)
		{
			try
			{
				string strcan_info = m_io._Get(gm.SEQ, strIO);
				pGrid._grid_redraw(false);
				
				if (string.IsNullOrWhiteSpace(strcan_info) != true && int.Parse(strcan_info) > 0)
				{
					pGrid._set_cell_color_back(0, 0, xDefine.cCOLOR_DB_CAN_ID_EXIST);
				}
				else
				{
					pGrid._set_cell_color_back(0, 0, xDefine.cCOLOR_DB_CAN_ID_NOT_EXIST);
				}

				pGrid._grid_redraw(true);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console_And_Log._Write(m_log, ex, "xCommon.Update_CAN_Info({0}, {1}) Fail", pGrid.Name, strIO);
			}
		}

		/*public static void		Update_CAN_Info(EF.Controls.Grid pGrid, string strIO)
		{
			try
			{
				List<string> ltcan_info = m_io._Get_List(gm.SEQ, strIO);
				if (pGrid._Count_Row * pGrid._Count_Col == ltcan_info.Count)
				{
					pGrid._grid_redraw(false);
					string strcan_id;

					for (int nrow = 0; nrow < pGrid._Count_Row; nrow++)
					{
						for (int ncol = 0; ncol < pGrid._Count_Col; ncol++)
						{
							strcan_id = ltcan_info[nrow * pGrid._Count_Col + ncol];
							if (string.IsNullOrWhiteSpace(strcan_id) != true &&
								int.Parse(strcan_id) > 0) pGrid._set_cell_color_back(nrow, ncol, xDefine.cCOLOR_DB_CAN_ID_EXIST);
							else pGrid._set_cell_color_back(nrow, ncol, xDefine.cCOLOR_DB_CAN_ID_NOT_EXIST);
						}
					}
					pGrid._grid_redraw(true);
				}
				else if (pGrid._Count_Row * pGrid._Count_Col == ltcan_info.Count / 2)
				{
					pGrid._grid_redraw(false);
					int ncan_size = ltcan_info.Count / 2;
					string strcan_id, strcan_judge;
					for (int nrow = 0; nrow < pGrid._Count_Row; nrow++)
					{
						for (int ncol = 0; ncol < pGrid._Count_Col; ncol++)
						{
							strcan_id = ltcan_info[nrow * pGrid._Count_Col + ncol];
							strcan_judge = ltcan_info[nrow * pGrid._Count_Col + ncol + ncan_size];
							if (string.IsNullOrWhiteSpace(strcan_id) != true &&
								int.Parse(strcan_id) > 0)
							{
								if (strcan_judge == xDefine.cDB_CAN_JUDGE_OK) pGrid._set_cell_color_back(nrow, ncol, xDefine.cCOLOR_DB_CAN_ID_EXIST);
								else
								{
									if (m_dtreason_code_to_color.ContainsKey(strcan_judge) == true) pGrid._set_cell_color_back(nrow, ncol, m_dtreason_code_to_color[strcan_judge]);
									else pGrid._set_cell_color_back(nrow, ncol, Color.Black);
								}
							}
							else pGrid._set_cell_color_back(nrow, ncol, xDefine.cCOLOR_DB_CAN_ID_NOT_EXIST);
						}
					}
					pGrid._grid_redraw(true);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console_And_Log._Write(m_log, ex, "xCommon.Update_CAN_Info({0}, {1}) Fail", pGrid.Name, strIO);
			}
		}*/

		public static int		Update_CAN_Info(EF.Controls.Grid pGrid, int nRow, int nCol, string strInfo_CAN_ID, string strInfo_CAN_Judge = xDefine.cDB_CAN_JUDGE_OK)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(strInfo_CAN_ID) != true &&
					int.Parse(strInfo_CAN_ID) > 0)
				{
						if (strInfo_CAN_Judge == xDefine.cDB_CAN_JUDGE_OK)	pGrid._set_cell_color_back(nRow, nCol, xDefine.cCOLOR_DB_CAN_ID_EXIST);
						else
						{
							if (m_dtreason_code_to_color.ContainsKey(strInfo_CAN_Judge) == true)	pGrid._set_cell_color_back(nRow, nCol, m_dtreason_code_to_color[strInfo_CAN_Judge]);
							else																	pGrid._set_cell_color_back(nRow, nCol, Color.Black);
						}
				}
				else	pGrid._set_cell_color_back(nRow, nCol, xDefine.cCOLOR_DB_CAN_ID_NOT_EXIST);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console_And_Log._Write(m_log, ex, "xCommon.Update_CAN_Info({0}. {1}, {2}, {3}) Fail", nRow, nCol, strInfo_CAN_ID, strInfo_CAN_Judge);
			}

			return -1;
		}



		public static int		CAN_All_Exist(string strIO)
		{
			try
			{
				int nlist_size			= m_io._Get_List_Size(gm.SEQ, strIO);
				List<string> ltcan_info = m_io._Get_List(gm.SEQ, strIO);
				if		(nlist_size == (xDefine.cCAN_HANDLING_COUNT_IN * 2))
				{
					for (int nindex = 0; nindex < xDefine.cCAN_HANDLING_COUNT_IN; nindex++)
					{
						if (int.Parse(ltcan_info[nindex]) < 1)	return -1;
					}
				}
				else if (nlist_size == (xDefine.cCAN_HANDLING_COUNT_OUT * 2))
				{
					for (int nindex = 0; nindex < xDefine.cCAN_HANDLING_COUNT_OUT; nindex++)
					{
						if (int.Parse(ltcan_info[nindex]) < 1)	return -1;
					}
				}
				else
				{
					foreach (string strcan_info in ltcan_info)
					{
						if (int.Parse(strcan_info) < 1)	return -1;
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

		/*public static int		CAN_Exist(string strIO)
		{
			try
			{
				int nlist_size			= m_io._Get_List_Size(gm.SEQ, strIO);
				List<string> ltcan_info = m_io._Get_List(gm.SEQ, strIO);
				if		(nlist_size == (xDefine.cCAN_HANDLING_COUNT_IN * 2))
				{
					for (int nindex = 0; nindex < xDefine.cCAN_HANDLING_COUNT_IN; nindex++)
					{
						if (int.Parse(ltcan_info[nindex]) > 0)	return 1;
					}
				}
				else if (nlist_size == (xDefine.cCAN_HANDLING_COUNT_OUT * 2))
				{
					for (int nindex = 0; nindex < xDefine.cCAN_HANDLING_COUNT_OUT; nindex++)
					{
						if (int.Parse(ltcan_info[nindex]) > 0)	return 1;
					}
				}
				else
				{
					foreach (string strcan_info in ltcan_info)
					{
						if (int.Parse(strcan_info) > 0)	return 1;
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
				string strcan_info = m_io._Get(gm.SEQ, strIO);

				if (string.IsNullOrWhiteSpace(strcan_info))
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

		public static int		CAN_Exist(List<string> ltCAN_Info)
		{
			try
			{
				if		(ltCAN_Info.Count == (xDefine.cCAN_HANDLING_COUNT_IN * 2))
				{
					for (int nindex = 0; nindex < xDefine.cCAN_HANDLING_COUNT_IN; nindex++)
					{
						if (int.Parse(ltCAN_Info[nindex]) > 0)	return 1;
					}
				}
				else if (ltCAN_Info.Count == (xDefine.cCAN_HANDLING_COUNT_OUT * 2))
				{
					for (int nindex = 0; nindex < xDefine.cCAN_HANDLING_COUNT_OUT; nindex++)
					{
						if (int.Parse(ltCAN_Info[nindex]) > 0)	return 1;
					}
				}
				else
				{
					foreach (string strcan_info in ltCAN_Info)
					{
						if (int.Parse(strcan_info) > 0)	return 1;
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "xCommon.CAN_Exist({0}) Fail", ltCAN_Info.Count);
			}

			return -1;
		}

		public static int		CAN_Exist_Count(string strIO, out int nCount)
		{
			nCount = 0;

			try
			{
				int nlist_size			= m_io._Get_List_Size(gm.SEQ, strIO);
				List<string> ltcan_info = m_io._Get_List(gm.SEQ, strIO);
				if		(nlist_size == (xDefine.cCAN_HANDLING_COUNT_IN * 2))
				{
					for (int nindex = 0; nindex < xDefine.cCAN_HANDLING_COUNT_IN; nindex++)
					{
						if (int.Parse(ltcan_info[nindex]) > 0)	nCount++;
					}
				}
				else if (nlist_size == (xDefine.cCAN_HANDLING_COUNT_OUT * 2))
				{
					for (int nindex = 0; nindex < xDefine.cCAN_HANDLING_COUNT_OUT; nindex++)
					{
						if (int.Parse(ltcan_info[nindex]) > 0)	nCount++;
					}
				}
				else
				{
					foreach (string strcan_info in ltcan_info)
					{
						if (int.Parse(strcan_info) > 0)	nCount++;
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

		public static int		CAN_Not_Exist(string strIO)
		{
			try
			{
				int nlist_size			= m_io._Get_List_Size(gm.SEQ, strIO);
				List<string> ltcan_info = m_io._Get_List(gm.SEQ, strIO);
				if		(nlist_size == (xDefine.cCAN_HANDLING_COUNT_IN * 2))
				{
					for (int nindex = 0; nindex < xDefine.cCAN_HANDLING_COUNT_IN; nindex++)
					{
						if (int.Parse(ltcan_info[nindex]) < 1)	return 1;
					}
				}
				else if (nlist_size == (xDefine.cCAN_HANDLING_COUNT_OUT * 2))
				{
					for (int nindex = 0; nindex < xDefine.cCAN_HANDLING_COUNT_OUT; nindex++)
					{
						if (int.Parse(ltcan_info[nindex]) < 1)	return 1;
					}
				}
				else
				{
					foreach (string strcan_info in ltcan_info)
					{
						if (int.Parse(strcan_info) < 1)	return 1;
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "xCommon.CAN_Not_Exist({0}) Fail", strIO);
			}

			return -1;
		}

		public static int		CAN_Exist_Position(string strIO, out int nCAN_Exist_No)
		{
			nCAN_Exist_No = 0;

			try
			{
				int nlist_size			= m_io._Get_List_Size(gm.SEQ, strIO);
				List<string> ltcan_info = m_io._Get_List(gm.SEQ, strIO);
				if		(nlist_size == (xDefine.cCAN_HANDLING_COUNT_IN * 2))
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

	

		public static void		Motor_Animation(List<string> ltIO_Name_Run, string strIO_Value_Run, List<string> ltIO_Name_Direction, string strIO_Value_CW, string strIO_Value_CCW, PictureBox pControl, Bitmap btmPower_Moller, ref int nAngle)
		{
			try
			{
				string strio_value_run = "";
				foreach (string strio_name_run in ltIO_Name_Run)	strio_value_run += m_io._Get(gm.SEQ, strio_name_run);

				if (strio_value_run == strIO_Value_Run)
				{
					string strio_value_direction = "";
					foreach (string strio_name_direction in ltIO_Name_Direction)	strio_value_direction += m_io._Get(gm.SEQ, strio_name_direction);

					if		(strio_value_direction == strIO_Value_CW)
					{
						nAngle += 10;

						Image_Rotate(pControl, btmPower_Moller, nAngle);

						if (nAngle >= 360)	nAngle = 0;
					}
					else if (strio_value_direction == strIO_Value_CCW)
					{
						nAngle -= 10;

						Image_Rotate(pControl, btmPower_Moller, nAngle);

						if (nAngle <= -360)	nAngle = 0;
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console_And_Log._Write(m_log, ex, "[GUI]xCommon.Motor_Animation() Fail");
			}
		}

		public static void		Motor_Animation(List<string> ltIO_Name_Run, string strIO_Value_Run, List<string> ltIO_Name_Direction, string strIO_Value_CW, string strIO_Value_CCW, PictureBox pControl, Bitmap btmPower_Moller_Run, Bitmap btmPower_Moller_Stop, ref int nAngle)
		{
			try
			{
				string strio_value_run = "";
				foreach (string strio_name_run in ltIO_Name_Run)	strio_value_run += m_io._Get(gm.SEQ, strio_name_run);

				if (strio_value_run == strIO_Value_Run)
				{
						string strio_value_direction = "";
						foreach (string strio_name_direction in ltIO_Name_Direction)	strio_value_direction += m_io._Get(gm.SEQ, strio_name_direction);

						if (strio_value_direction == strIO_Value_CW)
						{
							nAngle += 10;

							Image_Rotate(pControl, btmPower_Moller_Run, nAngle);

							if (nAngle >= 360)	nAngle = 0;
						}
						else if (strio_value_direction == strIO_Value_CCW)
						{
							nAngle -= 10;

							Image_Rotate(pControl, btmPower_Moller_Run, nAngle);

							if (nAngle <= -360)	nAngle = 0;
						}
				}
                else	Image_Rotate(pControl, btmPower_Moller_Stop, nAngle);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console_And_Log._Write(m_log, ex, "[GUI]xCommon.Motor_Animation() Fail");
			}
		}
		
		public static void		Motor_Animation(string strIO_Name_Moving, string strIO_Value_Moving, PictureBox pControl, Bitmap btmPower_Moller, ref int nAngle)
		{
			try
			{
				if (m_io._Equal(gm.SEQ, strIO_Name_Moving, strIO_Value_Moving) < 0)	return;

				nAngle += 10;

				Image_Rotate(pControl, btmPower_Moller, nAngle);

				if (nAngle >= 360)	nAngle = 0;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console_And_Log._Write(m_log, ex, "[GUI]xCommon.Motor_Animation() Fail");
			}
		}

		public static void		Motor_Animation(string strIO_Name_Moving, string strIO_Value_Moving, PictureBox pControl, Bitmap btmPower_Moller_Run, Bitmap btmPower_Moller_Stop, ref int nAngle)
		{
			try
			{
				if (m_io._Equal(gm.SEQ, strIO_Name_Moving, strIO_Value_Moving) < 0)
				{
					Image_Rotate(pControl, btmPower_Moller_Stop, nAngle);
				
					return;
				}

				nAngle += 10;

				Image_Rotate(pControl, btmPower_Moller_Run, nAngle);

				if (nAngle >= 360)	nAngle = 0;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console_And_Log._Write(m_log, ex, "[GUI]xCommon.Motor_Animation() Fail");
			}
		}

		public static void		Stopper_Image_Change(List<string> ltIO_Name_input, List<string> ltIO_Name_output, PictureBox pControl, Bitmap btm_ng_image, Bitmap btm_ok_image, int ncheckcount = 50)
        {
			try
			{
				if (ltIO_Name_input.Count != ltIO_Name_output.Count)	return;

				bool bchange = false;
				int  ncount = 0;
				string strdata;
				for (int nindex = 0; nindex < ltIO_Name_input.Count; nindex++)
				{
					strdata = m_io._Get(gm.SEQ, ltIO_Name_output[nindex]);
					if (m_io._Equal(gm.SEQ, ltIO_Name_input[nindex], strdata) < 0)
					{
						bchange = true;
						ncount++;

						break;
					}
				}

				if (btm_ng_image == null ||
					btm_ok_image == null ||
					pControl.BackgroundImage == null)	return;

				if (bchange == true)
                {
					if (pControl.BackgroundImage != btm_ng_image)	pControl.BackgroundImage = btm_ng_image;
				}
				else
                {
					if (pControl.BackgroundImage != btm_ok_image)	pControl.BackgroundImage = btm_ok_image;
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console_And_Log._Write(m_log, ex, "[GUI]xCommon.Stopper_Image_Change() Fail");
			}
		}



		public static string	Screen_Update_IO_Input_2(Panel pnControl, string strIO_Up_FWD, string strIO_Down_BWD)
		{
			string strvalue = "";

			try
			{
				strvalue = m_io._Get(gm.SEQ, strIO_Up_FWD) + m_io._Get(gm.SEQ, strIO_Down_BWD);
				switch (strvalue)
				{
					case "OnOn":	pnControl.BackColor = Color.Red;	break;
					case "OnOff":	pnControl.BackColor = Color.Blue;	break;
					case "OffOn":	pnControl.BackColor = Color.Black;	break;
					case "OffOff":	pnControl.BackColor = Color.Yellow;	break;
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console_And_Log._Write(m_log, ex, "[GUI]xCommon.Screen_Update_IO_Input_2() Fail");
			}

			return strvalue;
		}

		public static string	Screen_Update_Value_Input_2(Panel pnControl, string strValue_Up_FWD, string strValue_Down_BWD)
		{
			string strvalue = "";

			try
			{
				strvalue = strValue_Up_FWD + strValue_Down_BWD;
				switch (strvalue)
				{
					case "OnOn":	pnControl.BackColor = Color.Red;	break;
					case "OnOff":	pnControl.BackColor = Color.Blue;	break;
					case "OffOn":	pnControl.BackColor = Color.Black;	break;
					case "OffOff":	pnControl.BackColor = Color.Yellow;	break;
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console_And_Log._Write(m_log, ex, "[GUI]xCommon.Screen_Update_Value_Input_2() Fail");
			}

			return strvalue;
		}

		public static xGU_Button_Seq_Status Make_GU_Button_Seq_Status(Form pMain, List<int> ltAxis_No, string strIO_Status, string strIO_Mode, string strMode_Value, Button cBtn, string strTitle)
		{
			try
			{
				xGU_Button_Seq_Status xgu_button = new xGU_Button_Seq_Status();
				
				xgu_button._Run_Before_Set_Mode(m_io, string.Format("{0}+{1}", gm.SEQ, strIO_Mode), strMode_Value);
				xgu_button._Set_Start(pMain, m_io, string.Format("{0}+{1}", gm.SEQ, strIO_Status), cBtn, 100, Color.White, Color.Red, "Run", "Abort", strTitle, strTitle + "-Abort", strTitle + "\nDo you want to execute ?");
				return xgu_button;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]xCommon.Make_GU_Button_Seq_Status({0}, {1}, {2}, {3}, {4}) Fail", ltAxis_No.Count, strIO_Status, strIO_Mode, strMode_Value, cBtn.Name);
			}
			return null;
		}

		public static xGU_Button_Seq_Status Make_GU_Button_Seq_Status(Form pMain, string strIO_Status, string strIO_Mode, string strMode_Value, Button pControl, string strTitle)
		{
			try
			{
				xGU_Button_Seq_Status xgu_button = new xGU_Button_Seq_Status();
				xgu_button._Run_Before_Set_Mode(m_io, string.Format("{0}+{1}", gm.SEQ, strIO_Mode), strMode_Value);
				xgu_button._Set_Start(pMain, m_io, string.Format("{0}+{1}", gm.SEQ, strIO_Status), pControl, 100, Color.White, Color.Red, "Run", "Abort", strTitle, strTitle + "-Abort", strTitle + "\nDo you want to execute ?");
				return xgu_button;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]xCommon.Make_GU_Button_Seq_Status({0}, {1}, {2}, {3}) Fail", strIO_Status, strIO_Mode, strMode_Value, pControl.Name);
			}
			return null;
		}

		public static void		Make_GU_Button(Form pMain, string strIO_Name, Button pControl, int nUpdate_Time = 100)
		{
			try
			{
				xGU_Button xgu_button = new xGU_Button();
				xgu_button._Set_Start(pMain, m_io, string.Format("{0}+{1}", gm.SEQ, strIO_Name), pControl, nUpdate_Time);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]xCommon.Make_GU_Button({0}, {1}) Fail", strIO_Name, pControl.Name);
			}
		}
		
		public static void		Make_GU_LED(Form pMain, string strIO_Name, EF.Controls.LED pControl, string strIO_Value_On, Color cColor_On, Color cColor_Off, int nUpdate_Time = 100)
		{
			try
			{
				xGU_LED xgu_led = new xGU_LED();
				xgu_led._Set_Start(pMain, m_io, string.Format("{0}+{1}", gm.SEQ, strIO_Name), pControl, strIO_Value_On, cColor_On, cColor_Off, nUpdate_Time);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]xCommon.Make_GU_LED({0}, {1}, {2}) Fail", strIO_Name, pControl.Name, strIO_Value_On);
			}
		}
		
		public static void		Make_GU_Label(Form pMain, string strIO_Name, Label pControl, int nUpdate_Time = 100)
		{
			try
			{
				xGU_Label xgu_label = new xGU_Label();
				xgu_label._Set_Start(pMain, m_io, string.Format("{0}+{1}", gm.SEQ, strIO_Name), pControl, nUpdate_Time);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]xCommon.Make_GU_Label({0}, {1}) Fail", strIO_Name, pControl.Name);
			}
		}

		public static void		Image_Rotate(PictureBox cPictureBox, Image pImage, float fAngle)
		{
			try
			{
				if (pImage == null ||
					cPictureBox.BackgroundImage == null)	return;

				using (Image oldImage = cPictureBox.BackgroundImage)	cPictureBox.BackgroundImage = Rotate(pImage, new PointF((float)pImage.Width / 2, (float)pImage.Height / 2), fAngle);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console_And_Log._Write(m_log, ex, "[GUI]xCommon.Image_Rotate() Fail");
			}
		}

		public static Bitmap	Rotate(Image pImage, PointF pOffset, float fAngle)
		{
			Bitmap bitmap			= null;

			try
			{
				bitmap				= new Bitmap(pImage.Width, pImage.Height);
				bitmap.SetResolution(pImage.HorizontalResolution, pImage.VerticalResolution);

				Graphics graphics	= Graphics.FromImage(bitmap);
				graphics.TranslateTransform(pOffset.X, pOffset.Y);
				graphics.RotateTransform(fAngle);
				graphics.TranslateTransform(-pOffset.X, -pOffset.Y);
				graphics.DrawImage(pImage, new PointF(0, 0));
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console_And_Log._Write(m_log, ex, "[GUI]xCommon.Rotate() Fail");
			}

			return bitmap;
		}



		public static bool		Check_Home_Posible(int nAxis_No)
		{
			try
			{
				double dpos = m_io._Get_Analog_Double(gm.SEQ, string.Format(gi.SEQ.aiSVM_Position_X, nAxis_No));
				if (m_io._Equal(gm.SEQ, string.Format(gi.SEQ.diSVM_Home_X, nAxis_No), gd.SEQ.diSVM_Home_X.Yes) > 0 &&
					m_io._Equal(gm.SEQ, string.Format(gi.SEQ.diSVM_ServoOn_X, nAxis_No), gd.SEQ.diSVM_ServoOn_X.Yes) > 0 &&
					dpos >= -0.001 &&
					dpos <= 0.001)	return true;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console_And_Log._Write(m_log, ex, "[GUI]xCommon.Check_Home_Posible({0}) Fail", nAxis_No);
			}

			return false;
		}
	}
}
