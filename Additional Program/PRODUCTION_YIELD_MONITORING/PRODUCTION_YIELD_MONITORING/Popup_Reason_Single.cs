using System;
using System.Drawing;
using System.Collections.Generic;
using System.Windows.Forms;
using System.IO;
using EF.Log;
using EF.Utility;



namespace PRODUCTION_YIELD_MONITORING
{
	public partial class Popup_Reason_Single : Form
	{
		private xLog m_xlog											= null;
		private Main m_main											= null;
		private xUtility_Path m_xpath								= new xUtility_Path();
		private JSON_EQP_INFO m_json;

		private List<string> m_ltfield_name_get						= new List<string>();
		private List<string> m_ltfield_name_data					= new List<string>();
		private List<List<string>> m_ltdata_numerical				= new List<List<string>>();
		private Dictionary<string, int> m_dtfield_name_to_col_no	= new Dictionary<string, int>();

		private bool m_bnas_use										= false;
		private string m_streqp_no = "", m_strreason_code = "", m_strinspection_type = "";



		internal void	LanguageChange()
        {
			try
			{
				this.Text			= xLanguage.Get_Text("Popup_Single");

				grid._set_col_header_text(0, 0, xLanguage.Get_Text("NO"));
				for (int ncol = 1; ncol < (grid._Count_Col - 1); ncol++)
				{
					grid._set_col_header_text(0, ncol, xCommon.Get_Main_Field_Name(m_ltfield_name_get[ncol - 1]));
				}

				btn_close.Text		= xLanguage.Get_Text("CLOSE");
				btn_previous.Text	= xLanguage.Get_Text("PREVIOUS");
				btn_next.Text		= xLanguage.Get_Text("NEXT");

				lb_title.Text		= string.Format("{0}[{1}]     {2}[{3}]     {4}[{5}]", 
													xLanguage.Get_Text("EQP_No"), 
													string.IsNullOrWhiteSpace(m_streqp_no) == true ? "???" : m_streqp_no, 
													xLanguage.Get_Text("INSPECTION_TYPE"), 
													string.IsNullOrWhiteSpace(m_strinspection_type) == true ? "???" : xCommon.Get_Inspection_Type(m_strinspection_type), 
													xLanguage.Get_Text("REASON_CODE"), 
													string.IsNullOrWhiteSpace(m_strreason_code) == true ? "???" : xCommon.Get_Reason_Code(m_strreason_code));
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Popup_Reason_Single.LanguageChange() Fail");
			}
        }
		
		public			Popup_Reason_Single()
		{
			InitializeComponent();

			this.KeyPreview = true;
		}

 

		private void	Popup_Reason_KeyUp(object sender, KeyEventArgs e)
		{
			try
			{
				if		(e.KeyCode == Keys.Left ||
						 e.KeyCode == Keys.Up)
				{
					if (btn_previous.Enabled == true)	btn_previous_Click(btn_previous, null);
				}
				else if (e.KeyCode == Keys.Right ||
						 e.KeyCode == Keys.Down)
				{
					if (btn_next.Enabled == true)		btn_next_Click(btn_next, null);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Popup_Reason_Single.Popup_Reason_KeyUp() Fail");
			}
		}



		public int		_Start(Main pMain, xLog pLog, List<string> ltField_Name_Get, List<string> ltField_Name_Data, bool bNAS_Use)
		{
			m_xlog					= pLog;

			try
			{
				m_main				= pMain;
				m_bnas_use			= bNAS_Use;

				grid._Count_Col		= ltField_Name_Get.Count + 2;
				grid._Count_Row		= 1;

				m_ltfield_name_get	= ltField_Name_Get;
				m_ltfield_name_data = ltField_Name_Data;

				grid._set_col_header_text(0, 0, xLanguage.Get_Text("NO"));
				for (int ncol = 1; ncol < (grid._Count_Col - 1); ncol++)
				{
					grid._make_col_header(0, ncol, ltField_Name_Get[ncol - 1], false, m_main.m_color_grid_col_header_back, m_main.m_color_grid_col_header_fore, ContentAlignment.MiddleCenter, m_main.m_font_grid_col_header);
					m_dtfield_name_to_col_no[ltField_Name_Get[ncol - 1]] = ncol;
				}
				grid._col_width(grid._Count_Col - 1, 0);
				
				if (ltField_Name_Data.Count > 0)
				{
					grid_data._set_col_header_text(0, 0, xLanguage.Get_Text("Name"));
					grid_data._set_col_header_text(0, 1, xLanguage.Get_Text("Value"));

					grid_data._Count_Row = ltField_Name_Data.Count + 1;

					int nrow = 0;
					foreach (string strname in ltField_Name_Data)
					{
						nrow++;
						grid_data._set_cell_text(nrow, 0, strname);
					}
				}
				else
				{
					this.Size		= new Size(btn_close.Location.X + btn_close.Width + 17, this.Height + 37);
					lb_title.Size	= new Size(lb_title.Width - grid_data.Width - 1, lb_title.Height);

					grid_data._Count_Col = grid_data._Count_Row = 0;
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Popup_Reason_Single._Start() Fail");

				return -1;
			}

			return 1;
		}

		public int		_Show(List<List<string>> ltData_Image, List<List<string>> ltData_Numerical, string strEQP_No, string  strInspection_Type, string strReason_Code, JSON_EQP_INFO Json)
		{
			try
			{
				m_streqp_no				= strEQP_No;
				m_strinspection_type	= strInspection_Type;
				m_strreason_code		= strReason_Code;
				m_json					= Json;
				m_ltdata_numerical		= ltData_Numerical;



				lb_title.Text		= string.Format("{0}[{1}]     {2}[{3}]     {4}[{5}]", xLanguage.Get_Text("EQP_No"), strEQP_No, xLanguage.Get_Text("INSPECTION_TYPE"), xCommon.Get_Inspection_Type(strInspection_Type), xLanguage.Get_Text("REASON_CODE"), xCommon.Get_Reason_Code(strReason_Code));



				grid._Count_Row		= 1;
				
				grid._grid_redraw(false);
				
				grid._Count_Row		= ltData_Image.Count + 1;

				int ncol, nrow = 0;
				foreach (List<string> ltdata in ltData_Image)
				{
					nrow++;
					ncol = 0;
					foreach (string strdata in ltdata)
					{
						grid._set_cell_text(nrow, ++ncol, strdata);
					}
				}

				grid._grid_redraw(true);
				grid._row_active(1);

				Image_Update();

				btn_previous.Enabled	= false;
				btn_next.Enabled		= grid._Count_Row > 2;

				if (this.Visible != true)	this.Show();

				this.Focus();
			}
			catch (Exception ex)
			{
				grid._grid_redraw(true);

				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Popup_Reason_Single.Update_Data() Fail");

				return -1;
			}

			return 1;
		}



		private void	grid__grid_event_click(object sender, SourceGrid2.PositionEventArgs e)
		{
			try
			{
				if (e.Position.Row > 0)
				{
					btn_previous.Enabled	= e.Position.Row > 1;
					btn_next.Enabled		= (e.Position.Row + 1) < grid._Count_Row;

					Image_Update();
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Popup_Reason_Single.grid__grid_event_click() Fail");
			}
		}



		private void	btn_previous_Click(object sender, EventArgs e)
		{
			try
			{
				int nactive_row			= grid._row_active();
				grid._grid_active(nactive_row - 1, 1);
				
				Image_Update();
				
				nactive_row				= grid._row_active();
				btn_previous.Enabled	= nactive_row > 1;
				btn_next.Enabled		= nactive_row > 0 && (nactive_row + 1) < grid._Count_Row;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Popup_Reason_Single.btn_previous_Click() Fail");
			}
		}

		private void	btn_next_Click(object sender, EventArgs e)
		{
			try
			{
				int nactive_row			= grid._row_active();
				grid._grid_active(nactive_row + 1, 1);

				Image_Update();
				
				nactive_row				= grid._row_active();
				btn_previous.Enabled	= nactive_row > 1;
				btn_next.Enabled		= nactive_row > 0 && (nactive_row + 1) < grid._Count_Row;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Popup_Reason_Single.btn_next_Click() Fail");
			}
		}
		
		
		
		private void	btn_close_Click(object sender, EventArgs e)
		{
			try
			{
				this.Hide();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Popup_Reason_Single.btn_close_Click() Fail");
			}
		}



		private void	Image_Update()
		{
			try
			{
				int nselect_row = grid._row_active();
					
				if (m_main.m_config.test_mode == true)
				{
					nselect_row = nselect_row % 5;
					string strimage_path;

					m_xpath._Make_Path(string.Format("image\\{0}{1}.jpg", m_strinspection_type, nselect_row), out strimage_path);

					xpic._Image_File = strimage_path;
				}
				else
				{
					if (grid._Count_Row > 1 &&
						grid_data._Count_Row > 1)
					{
						int nrow = 0;
						foreach (string strvalue in m_ltdata_numerical[nselect_row - 1])
						{
							nrow++;
							grid_data._set_cell_text(nrow, 1, strvalue);
						}
					}

					xpic._Image_Delete();

					string strimage_file_name			= m_json.image_file_name_key[m_main.m_dtkey_to_index[m_strinspection_type]];
					string strinner_id					= grid._get_cell_text(nselect_row, m_dtfield_name_to_col_no[m_main.m_config.field_name_inner_id]);
					//string strcell_id					= grid._get_cell_text(nselect_row, m_dtfield_name_to_col_no[m_main.m_config.field_name_cell_id_bcr]);
					string strtray_id					= grid._get_cell_text(nselect_row, m_dtfield_name_to_col_no[m_main.m_config.field_name_tray_id]);
					string strlot_id					= grid._get_cell_text(nselect_row, m_dtfield_name_to_col_no[m_main.m_config.field_name_lot_id]);
					string strrecipe					= grid._get_cell_text(nselect_row, m_dtfield_name_to_col_no[m_main.m_config.field_name_recipe]);
					string strpin_number				= grid._get_cell_text(nselect_row, m_dtfield_name_to_col_no[m_main.m_config.field_name_pin_number]);
					string strjudge						= m_strreason_code == "OK" ? "OK" : "NG";
					string strreason					= m_strreason_code; //OK //OTHERS // SKIP
					string strdetail_reason				= grid._get_cell_text(nselect_row, grid._Count_Col - 1);

					if(strdetail_reason.ToUpper() == "SKIP")
                    {
						strjudge = "OK";
					}


					if (string.IsNullOrWhiteSpace(strinner_id) == true ||
						string.IsNullOrWhiteSpace(strtray_id) == true) return;

					string stryear						= strinner_id.Substring(0, 4);
					string strmonth						= strinner_id.Substring(4, 2);
					string strday						= strinner_id.Substring(6, 2);
					string strhour						= strtray_id.Substring(13, 2);
					string strminute					= strtray_id.Substring(15, 2);

					string strpath_common_inspection	= "";
					if (m_bnas_use == true)
					{
						strpath_common_inspection		= string.Format("\\\\{0}\\{1}\\{2}\\{3}\\{4}\\{5}\\RESULT_TYPE\\{6}\\{7}{8}_{9}\\{2}_{6}_{9}_{10:000}_",
																		m_json.nas_name,
																		m_json.folder_main_inspection,
																		strrecipe,
																		stryear,
																		strmonth,
																		strday,
																		strlot_id,
																		strhour,
																		strminute,
																		strtray_id,
																		int.Parse(strpin_number));
					}
					else
					{
						strpath_common_inspection		= string.Format("{0}\\{1}\\{2}\\{3}\\{4}\\RESULT_TYPE\\{5}\\{6}{7}_{8}\\{1}_{5}_{8}_{9:000}_",
																		m_json.folder_main_inspection,
																		strrecipe,
																		stryear,
																		strmonth,
																		strday,
																		strlot_id,
																		strhour,
																		strminute,
																		strtray_id,
																		int.Parse(strpin_number));
					}

					string strpath_common_back			= string.Format("_{0}_{1}.jpg",
																		"",
																		strinner_id);

					string strimage_path;
					if (m_strinspection_type.Equals("Side", StringComparison.CurrentCultureIgnoreCase) == true)
					{
						if (strjudge.Equals("NG", StringComparison.CurrentCultureIgnoreCase) == true &&
							strreason.Equals("2DCODE", StringComparison.CurrentCultureIgnoreCase) == true)
						{
							strimage_path					= string.Format("{0}{1}_{2}_{3}{4}",
																			strpath_common_inspection,
																			strimage_file_name,
																			"OK",
																			"OK",
																			strpath_common_back);
						}
						else
						{
							strimage_path					= string.Format("{0}{1}_{2}_{3}{4}",
																			strpath_common_inspection,
																			strimage_file_name,
																			strjudge,
																			strdetail_reason,
																			strpath_common_back);
						}

						if (File.Exists(strimage_path) == true)	xpic._Image_File = strimage_path;
					}
					else
					{
						if (string.IsNullOrWhiteSpace(strjudge) != true &&
							string.IsNullOrWhiteSpace(strreason) != true)
						{
							strimage_path					= string.Format("{0}{1}_{2}_{3}{4}",
																			strpath_common_inspection,
																			strimage_file_name,
																			strjudge,
																			strdetail_reason,
																			strpath_common_back);
						
							if (File.Exists(strimage_path) == true)	xpic._Image_File = strimage_path;
						}
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Popup_Reason_Single.Image_Update() Fail");
			}
		}
	}
}
