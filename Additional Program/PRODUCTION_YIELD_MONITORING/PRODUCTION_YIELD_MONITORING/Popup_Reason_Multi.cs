using System;
using System.Drawing;
using System.Collections.Generic;
using System.Windows.Forms;
using System.IO;
using EF.Log;
using EF.Utility;



namespace PRODUCTION_YIELD_MONITORING
{
	public partial class Popup_Reason_Multi : Form
	{
		private xLog m_xlog																= null;
		private Main m_main																= null;
		private xUtility_Path m_xpath													= new xUtility_Path();
		private JSON_EQP_INFO m_json;

		private List<string> m_ltfield_name_get											= new List<string>();
		private List<string> m_ltfield_name_data										= new List<string>();
		private List<List<string>> m_ltdata_numerical									= new List<List<string>>();
		private Dictionary<string, EF.Controls.PictureBox_Extend> m_dtctrl_picturebox	= new Dictionary<string, EF.Controls.PictureBox_Extend>();
		private Dictionary<string, int> m_dtfield_name_to_col_no						= new Dictionary<string, int>();

		private bool m_bnas_use															= false;
		private string m_streqp_no = "", m_strreason_code = "";



		internal void	LanguageChange()
        {
			try
			{
				this.Text			= xLanguage.Get_Text("Popup_Multi");

				grid._set_col_header_text(0, 0, xLanguage.Get_Text("NO"));
				for (int ncol = 1; ncol < grid._Count_Col; ncol++)
				{
					grid._set_col_header_text(0, ncol, xCommon.Get_Main_Field_Name(m_ltfield_name_get[ncol - 1]));
				}

				btn_close.Text		= xLanguage.Get_Text("CLOSE");
				btn_previous.Text	= xLanguage.Get_Text("PREVIOUS");
				btn_next.Text		= xLanguage.Get_Text("NEXT");

				foreach (KeyValuePair<string, EF.Controls.PictureBox_Extend> key_value in m_dtctrl_picturebox)	key_value.Value._Label_Title = xCommon.Get_Inspection_Type(key_value.Key);

				lb_title.Text		= string.Format("{0}[{1}]     {2}[{3}]     {4}[{5}]", 
													xLanguage.Get_Text("EQP_No"), 
													string.IsNullOrWhiteSpace(m_streqp_no) == true ? "???" : m_streqp_no, 
													xLanguage.Get_Text("INSPECTION_TYPE"), 
													xLanguage.Get_Text("All"), 
													xLanguage.Get_Text("REASON_CODE"), 
													string.IsNullOrWhiteSpace(m_strreason_code) == true ? "???" : xCommon.Get_Reason_Code(m_strreason_code));

				ck_only_ng_can_show.Text	= xLanguage.Get_Text("NG_CAN_Only_Show");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Popup_Reason_Multi.LanguageChange() Fail");
			}
        }
		
		public			Popup_Reason_Multi()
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
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Popup_Reason_Multi.Popup_Reason_KeyUp() Fail");
			}
		}



		public int		_Start(Main pMain, xLog pLog, List<string> ltField_Name_Get, List<string> ltField_Name_Data, bool bNAS_Use, Dictionary<string, EF.Controls.PictureBox_Extend> dtPictureBox)
		{
			m_xlog					= pLog;

			try
			{
				m_main				= pMain;
				m_bnas_use			= bNAS_Use;

				grid._Count_Col		= ltField_Name_Get.Count + 1;
				grid._Count_Row		= 1;

				m_ltfield_name_get	= ltField_Name_Get;
				m_ltfield_name_data = ltField_Name_Data;

				grid._set_col_header_text(0, 0, xLanguage.Get_Text("NO"));
				for (int ncol = 1; ncol < grid._Count_Col; ncol++)
				{
					grid._make_col_header(0, ncol, xCommon.Get_Main_Field_Name(ltField_Name_Get[ncol - 1]), true, m_main.m_color_grid_col_header_back, m_main.m_color_grid_col_header_fore, ContentAlignment.MiddleCenter, m_main.m_font_grid_col_header);
					m_dtfield_name_to_col_no[ltField_Name_Get[ncol - 1]] = ncol;

					//grid.Width  = 1920;

					//if (ncol == 1 ||
					//	ncol == 2 ||
					//	ncol == 3 )	grid._col_width(ncol, 150);//grid._col_width(ncol, 150);
					//else			grid._col_width(ncol, 120);
				}

				int nindex															= 0;
				Dictionary<int, EF.Controls.PictureBox_Extend> dtctrl_picturebox	= new Dictionary<int, EF.Controls.PictureBox_Extend>();
				foreach (KeyValuePair<string, EF.Controls.PictureBox_Extend> key_value in dtPictureBox)
				{
					EF.Controls.PictureBox_Extend xpic	= new EF.Controls.PictureBox_Extend();

					this.Controls.Add(xpic);

					xpic._BackColor						= System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
					xpic._Height_Control_Interval		= 2;
					xpic._Image							= null;
					xpic._Image_File					= "";
					xpic._Label_Font					= new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
					xpic._Label_ForeColor				= System.Drawing.Color.Yellow;
					xpic._Label_Height					= 20;
					xpic._Label_Show					= true;
					xpic._Label_Title					= string.Format("Image : {0}", key_value.Key);
					xpic.AutoSizeMode					= System.Windows.Forms.AutoSizeMode.GrowAndShrink;
					xpic.BackColor						= System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
					xpic.Font							= new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
					xpic.Name							= string.Format("xpic_{0}", key_value.Key);
					xpic.Size							= new Size(300, 300);

					m_dtctrl_picturebox[key_value.Key]	= xpic;
					dtctrl_picturebox[nindex]			= xpic;

					nindex++;
				}

				int nline_totoal	= (int)Math.Ceiling((double)dtctrl_picturebox.Count / 3);
				for (int nline = 0; nline < nline_totoal; nline++)
				{
					for (int ncol = 0; ncol < 3; ncol++)
					{
						if (nline * 3 + ncol >= dtctrl_picturebox.Count)	break;

						if (nline == 0)
						{
							if (m_dtctrl_picturebox.Count > 0)	dtctrl_picturebox[0].Location = new Point(grid.Location.X + grid.Width + 5, grid.Location.Y);
							if (m_dtctrl_picturebox.Count > 1)	dtctrl_picturebox[1].Location = new Point(dtctrl_picturebox[0].Location.X + dtctrl_picturebox[0].Width + 2, grid.Location.Y);
							if (m_dtctrl_picturebox.Count > 2)	dtctrl_picturebox[2].Location = new Point(dtctrl_picturebox[1].Location.X + dtctrl_picturebox[1].Width + 2, grid.Location.Y);

							break;
						}
						else
						{
							dtctrl_picturebox[nline * 3 + ncol].Location = new Point(dtctrl_picturebox[(nline - 1) * 3 + ncol].Location.X, dtctrl_picturebox[(nline - 1) * 3 + ncol].Location.Y + dtctrl_picturebox[(nline - 1) * 3 + ncol].Width + 2);
						}
					}
				}

				btn_previous.Location			= new Point(dtctrl_picturebox[0].Location.X, dtctrl_picturebox[dtctrl_picturebox.Count - 1].Location.Y + dtctrl_picturebox[dtctrl_picturebox.Count - 1].Height + 5);
				btn_next.Location				= new Point(btn_previous.Location.X + btn_previous.Width + 2, btn_previous.Location.Y);
				ck_only_ng_can_show.Location	= new Point(btn_next.Location.X + btn_next.Width + 5, btn_next.Location.Y);

				int npic_most_location_x = ck_only_ng_can_show.Location.X + ck_only_ng_can_show.Width + 30;
				if (dtctrl_picturebox.Count >= 3)	
				{
					this.Size				= new Size(dtctrl_picturebox[2].Location.X + dtctrl_picturebox[2].Width + 18, btn_previous.Location.Y + btn_previous.Height + 42);
					npic_most_location_x	= dtctrl_picturebox[2].Location.X + dtctrl_picturebox[2].Width;
				}
				else				
				{
					this.Size				= new Size(dtctrl_picturebox[dtctrl_picturebox.Count - 1].Location.X + dtctrl_picturebox[dtctrl_picturebox.Count - 1].Width + 18, btn_previous.Location.Y + btn_previous.Height + 42);
					npic_most_location_x	= dtctrl_picturebox[dtctrl_picturebox.Count - 1].Location.X + dtctrl_picturebox[dtctrl_picturebox.Count - 1].Width;
				}

				grid.Size					= new Size(grid.Width, btn_previous.Location.Y + btn_previous.Height - grid.Location.Y);

				
				if (ltField_Name_Data.Count > 0)
				{
					grid_data.Size		= new Size(grid.Width, 32 + ltField_Name_Data.Count * 24);

					if (dtctrl_picturebox.Count > 3)	
					{
						grid.Size			= new Size(grid.Width, grid.Height - grid_data.Height - 2);
						grid_data.Location	= new Point(grid.Location.X, grid.Location.Y + grid.Height + 2);
					}
					else
					{
						this.Size			= new Size(this.Width, this.Height + grid_data.Height + 2);
						grid_data.Location	= new Point(grid.Location.X, grid.Location.Y + grid.Height + 2);
					}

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
					grid_data.Visible	= false;

					lb_title.Size		= new Size(lb_title.Width - grid_data.Width - 1, lb_title.Height);

					grid_data._Count_Col = grid_data._Count_Row = 0;
				}

				btn_close.Location = new Point(npic_most_location_x - btn_close.Width, btn_previous.Location.Y);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Popup_Reason_Multi._Start() Fail");

				return -1;
			}

			return 1;
		}

		public int		_Show(List<List<string>> ltData, List<List<string>> ltData_Numerical, string strEQP_No, string strReason_Code, JSON_EQP_INFO Json)
		{
			try
			{
				m_streqp_no			= strEQP_No;
				m_strreason_code	= strReason_Code;
				m_json				= Json;
				m_ltdata_numerical	= ltData_Numerical;



				lb_title.Text		= string.Format("{0}[{1}]     {2}[{3}]     {4}[{5}]", xLanguage.Get_Text("EQP_No"), strEQP_No, xLanguage.Get_Text("INSPECTION_TYPE"), xLanguage.Get_Text("All"), xLanguage.Get_Text("REASON_CODE"), xCommon.Get_Reason_Code(strReason_Code));


				grid._Count_Row		= 1;
				
				grid._grid_redraw(false);
				
				grid._Count_Row		= ltData.Count + 1;

				int ncol, nrow = 0;
				foreach (List<string> ltdata in ltData)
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

				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Popup_Reason_Multi.Update_Data() Fail");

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
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Popup_Reason_Multi.grid__grid_event_click() Fail");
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
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Popup_Reason_Multi.btn_previous_Click() Fail");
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
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Popup_Reason_Multi.btn_next_Click() Fail");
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
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Popup_Reason_Multi.btn_close_Click() Fail");
			}
		}



		private void	Image_Update()
		{
			try
			{
				int nselect_row		= grid._row_active();
				
				if (nselect_row < 1)	foreach (KeyValuePair<string, EF.Controls.PictureBox_Extend> key_value in m_dtctrl_picturebox)	key_value.Value._Image_Delete();

				if (m_main.m_config.test_mode == true)
				{
					Dictionary<string, string> dtreason = new Dictionary<string, string>();
					foreach (string strtype in m_main.m_config.inspection_type)
					{
						dtreason[strtype]				= grid._get_cell_text(nselect_row, m_dtfield_name_to_col_no[m_main.m_config.field_name_reason[m_main.m_dtkey_to_index[strtype]]]);
					}

					nselect_row = nselect_row % 5;
					string strimage_path;

					foreach (KeyValuePair<string, EF.Controls.PictureBox_Extend> key_value in m_dtctrl_picturebox)
					{
						key_value.Value._Label_Title		= xCommon.Get_Inspection_Type(key_value.Key);
						key_value.Value._Label_ForeColor	= Color.Yellow;

						if (key_value.Key != xCommon.cBCR)	m_xpath._Make_Path(string.Format("image\\{0}{1}.jpg", key_value.Key, nselect_row), out strimage_path);
						else								m_xpath._Make_Path(string.Format("image\\{0}{1}.{2}", key_value.Key, nselect_row, m_main.m_config.bcr_image_extension), out strimage_path);
						if (m_xpath._Is_File(strimage_path) > 0)	key_value.Value._Image_File = strimage_path;

						if (key_value.Key != xCommon.cBCR &&
							dtreason[key_value.Key].Equals("OK", StringComparison.CurrentCultureIgnoreCase) != true)
						{
							key_value.Value._Label_Title		+= string.Format(" [{0}]",  dtreason[key_value.Key]);
							key_value.Value._Label_ForeColor	= Color.Red;
						}
					}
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

					foreach (KeyValuePair<string, EF.Controls.PictureBox_Extend> key_value in m_dtctrl_picturebox)	key_value.Value._Image_Delete();

					string strinner_id					= grid._get_cell_text(nselect_row, m_dtfield_name_to_col_no[m_main.m_config.field_name_inner_id]);
					//string strcell_id					= grid._get_cell_text(nselect_row, m_dtfield_name_to_col_no[m_main.m_config.field_name_cell_id_bcr]);
					string strtray_id					= grid._get_cell_text(nselect_row, m_dtfield_name_to_col_no[m_main.m_config.field_name_tray_id]);
					string strlot_id					= grid._get_cell_text(nselect_row, m_dtfield_name_to_col_no[m_main.m_config.field_name_lot_id]);
					string strrecipe					= grid._get_cell_text(nselect_row, m_dtfield_name_to_col_no[m_main.m_config.field_name_recipe]);
					string strpin_number				= grid._get_cell_text(nselect_row, m_dtfield_name_to_col_no[m_main.m_config.field_name_pin_number]);

					if (string.IsNullOrWhiteSpace(strinner_id) == true ||
							string.IsNullOrWhiteSpace(strtray_id) == true) return;

					Dictionary<string, string> dtjudge			= new Dictionary<string, string>();
					Dictionary<string, string> dtreason			= new Dictionary<string, string>();
					Dictionary<string, string> dtdetail_reason	= new Dictionary<string, string>();
					foreach (string strtype in m_main.m_config.inspection_type)
					{
						dtjudge[strtype]				= grid._get_cell_text(nselect_row, m_dtfield_name_to_col_no[m_main.m_config.field_name_judge[m_main.m_dtkey_to_index[strtype]]]);
						dtreason[strtype]				= grid._get_cell_text(nselect_row, m_dtfield_name_to_col_no[m_main.m_config.field_name_reason[m_main.m_dtkey_to_index[strtype]]]);
						dtdetail_reason[strtype]		= grid._get_cell_text(nselect_row, m_dtfield_name_to_col_no[m_main.m_config.field_name_detail_reason[m_main.m_dtkey_to_index[strtype]]]);
					}

					string stryear						= strinner_id.Substring(0, 4);
					string strmonth						= strinner_id.Substring(4, 2);
					string strday						= strinner_id.Substring(6, 2);
					string strhour						= strtray_id.Substring(13, 2);
					string strminute					= strtray_id.Substring(15, 2);

					string strpath_common_inspection = "", strpath_common_bcr = "";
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
						strpath_common_bcr				= string.Format("\\\\{0}\\{1}\\{2}\\{3}\\{4}\\{5}\\RESULT_TYPE\\{6}\\{7}{8}_{9}\\",
																		m_json.nas_name,
																		m_json.folder_main_bcr,
																		strrecipe,
																		stryear,
																		strmonth,
																		strday,
																		strlot_id,
																		strhour,
																		strminute,
																		strtray_id);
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
						strpath_common_bcr				= string.Format("{0}\\{1}\\{2}\\{3}\\{4}\\RESULT_TYPE\\{5}\\{6}{7}_{8}\\",
																		m_json.folder_main_bcr,
																		strrecipe,
																		stryear,
																		strmonth,
																		strday,
																		strlot_id,
																		strhour,
																		strminute,
																		strtray_id);
					}

					string strpath_common_back			= string.Format("_{0}_{1}.jpg",
																		"",
																		strinner_id);

					string strimage_path;

					foreach (KeyValuePair<string, EF.Controls.PictureBox_Extend> key_value in m_dtctrl_picturebox)
					{
						key_value.Value._Label_Title		= xCommon.Get_Inspection_Type(key_value.Key);
						key_value.Value._Label_ForeColor	= Color.Yellow;

						if (key_value.Key == xCommon.cBCR)
						{
							string strbcr_image_cell_id				= grid._get_cell_text(nselect_row, m_dtfield_name_to_col_no[m_main.m_config.field_name_cell_id_bcr]);
							if (string.IsNullOrWhiteSpace(strinner_id) != true &&
								string.IsNullOrWhiteSpace(strbcr_image_cell_id) != true)
							{
								//File Name : InnerID_CellID.jpg
								strimage_path							= string.Format("{0}{1}_{2}.{3}",
																						strpath_common_bcr,
																						strinner_id,
																						strbcr_image_cell_id,
																						m_main.m_config.bcr_image_extension);
						
								if (m_xpath._Is_File(strimage_path) > 0)	key_value.Value._Image_File		= strimage_path;
							}
						}
						else
						{
							if (string.IsNullOrWhiteSpace(m_json.image_file_name_key[m_main.m_dtkey_to_index[key_value.Key]]) != true)	
							{
								if (string.IsNullOrWhiteSpace(dtjudge[key_value.Key]) == true ||
									string.IsNullOrWhiteSpace(dtreason[key_value.Key]) == true)	continue;
								if (ck_only_ng_can_show.Checked == true &&
									dtreason[key_value.Key] == "OK")							continue;
									
								if (key_value.Key.Equals("Side", StringComparison.CurrentCultureIgnoreCase) == true)
								{
									if (dtjudge[key_value.Key].Equals("NG", StringComparison.CurrentCultureIgnoreCase) == true &&
										dtreason[key_value.Key].Equals("2DCODE", StringComparison.CurrentCultureIgnoreCase) == true)
									{
										strimage_path					= string.Format("{0}{1}_{2}_{3}{4}",
																						strpath_common_inspection,
																						m_json.image_file_name_key[m_main.m_dtkey_to_index[key_value.Key]],
																						"OK",
																						"OK",
																						strpath_common_back);
									}
									else
									{
										strimage_path					= string.Format("{0}{1}_{2}_{3}{4}",
																						strpath_common_inspection,
																						m_json.image_file_name_key[m_main.m_dtkey_to_index[key_value.Key]],
																						dtjudge[key_value.Key],
																						dtdetail_reason[key_value.Key],
																						strpath_common_back);
									}

									if (m_xpath._Is_File(strimage_path) > 0)	
									{
										key_value.Value._Image_File			= strimage_path;

										key_value.Value._Label_Title		+= string.Format(" [{0}]",  dtreason[key_value.Key]);
										if (dtreason[key_value.Key] != "OK")	key_value.Value._Label_ForeColor = Color.Red;
									}
								}
								else
								{
									strimage_path							= string.Format("{0}{1}_{2}_{3}{4}",
																							strpath_common_inspection,
																							m_json.image_file_name_key[m_main.m_dtkey_to_index[key_value.Key]],
																							dtjudge[key_value.Key],
																							dtdetail_reason[key_value.Key],
																							strpath_common_back);
									if (m_xpath._Is_File(strimage_path) > 0)	
									{
										key_value.Value._Image_File			= strimage_path;

										key_value.Value._Label_Title		+= string.Format(" [{0}]",  dtreason[key_value.Key]);
										if (dtreason[key_value.Key] != "OK")	key_value.Value._Label_ForeColor = Color.Red;
									}
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Popup_Reason_Multi.Image_Update() Fail");
			}
		}
	}
}
