using System;
using System.Drawing;
using System.Collections.Generic;
using System.Windows.Forms;
using EF.Log;
using EF.Utility;



namespace PRODUCTION_YIELD_MONITORING
{
	public partial class Popup_Graph_Setting : Form
	{
		private xLog m_xlog			= null;
		private Main m_main			= null;
		private xCommon.tsCOLOR m_tscolor;



		internal void	LanguageChange()
        {
			try
			{
				this.Text				= xLanguage.Get_Text("Popup_Graph");

				grid._set_col_header_text(0, 0, xLanguage.Get_Text("EQP_No"));
				grid._set_col_header_text(0, 1, xLanguage.Get_Text("Color"));
				grid._set_col_header_text(0, 2, xLanguage.Get_Text("INSPECTION_TYPE"));
				grid._set_col_header_text(0, 3, xLanguage.Get_Text("Color"));

				int nrow = 0;
				foreach (string strinspection_type in m_main.m_config.inspection_type) grid._set_cell_text(++nrow, 2, xLanguage.Get_Text(strinspection_type));
				grid._set_cell_text(++nrow, 2, xLanguage.Get_Text("Total"));

				lb_value_font_size.Text	= xLanguage.Get_Text("Value_Font_Size");
				btn_close.Text			= xLanguage.Get_Text("CANCEL");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Popup_Graph_Setting.LanguageChange() Fail");
			}
        }

		public			Popup_Graph_Setting()
		{
			InitializeComponent();
		}



		public int		_Start(Main pMain, xLog pLog, List<string> ltEQP_No, ref xCommon.tsCOLOR tsColor)
		{
			m_xlog				= pLog;

			try
			{
				m_main			= pMain;
				m_tscolor		= tsColor;

				if (ltEQP_No.Count > (m_main.m_config.inspection_type.Count + 1))	grid._Count_Row = ltEQP_No.Count + 1;
				else																grid._Count_Row = m_main.m_config.inspection_type.Count + 2;

				for (int nrow = 1; nrow <= ltEQP_No.Count; nrow++)	
				{
					grid._set_cell_text(nrow, 0, ltEQP_No[nrow - 1]);
					grid._set_cell_color_back(nrow, 1, m_tscolor.dteqp_no_to_color[ltEQP_No[nrow - 1]]);
				}

				for (int nrow = 1; nrow <= m_main.m_config.inspection_type.Count; nrow++)	
				{
					grid._set_cell_text(nrow, 2, m_main.m_config.inspection_type[nrow - 1]);
					grid._set_cell_color_back(nrow, 3, m_tscolor.dtinspection_type_to_color[m_main.m_config.inspection_type[nrow - 1]]);
				}
				grid._set_cell_text(m_main.m_config.inspection_type.Count + 1, 2, "Total");
				grid._set_cell_color_back(m_main.m_config.inspection_type.Count + 1, 3, m_tscolor.dtinspection_type_to_color["Total"]);

				grid._span_cell(6, 2, grid._Count_Row - 6, 2);
				grid._set_cell_color_back(6, 2, Color.White);

				cb_font_size.SelectedIndex = xCommon.m_ngraph_value_font_size - 6;
			}  
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Popup_Graph_Setting._Start() Fail");

				return -1;
			}

			return 1;
		}



		private void	grid__grid_event_click(object sender, SourceGrid2.PositionEventArgs e)
		{
			try
			{
				if (e.Position.Row < 1 ||
					e.Position.Column % 2 == 0)						return;

				string strtype = "";
				if (e.Position.Column == 1)	strtype = grid._get_cell_text(e.Position.Row, e.Position.Column - 1);
				else						strtype = xCommon.Get_Inspection_Type_English(grid._get_cell_text(e.Position.Row, e.Position.Column - 1));
				if (string.IsNullOrWhiteSpace(strtype) == true)	return;

				ColorDialog cd = new ColorDialog();
				if (cd.ShowDialog(new Form{TopMost = true}) != DialogResult.OK)	
				{
					return;
				}

				grid._set_cell_color_back(e.Position.Row, e.Position.Column, cd.Color);

				if		(e.Position.Column == 1)	m_tscolor.dteqp_no_to_color[strtype]			= cd.Color;
				else if (e.Position.Column == 3)	m_tscolor.dtinspection_type_to_color[strtype]	= cd.Color;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Popup_Graph_Setting.grid__grid_event_click() Fail");
			}
		}



		private void	cb_font_size_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				xCommon.m_ngraph_value_font_size = cb_font_size.SelectedIndex + 6;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Popup_Graph_Setting.cb_font_size_SelectedIndexChanged() Fail");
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
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Popup_Graph_Setting.btn_close_Click() Fail");
			}
		}
	}
}
