using System;
using System.Collections.Generic;
using System.Drawing;
using EF.Factory;
using EF.GUI.Utility;
using EF.Utility;
using IO_INFO;



namespace GUI
{
	public partial class Popup_System_Ready : iGUI
	{
		private iIO m_io				= null;
		private iCommon_Log m_log		= null;



		public			Popup_System_Ready()
		{
			InitializeComponent();
		}



		private void	Popup_System_Ready_Load(object sender, EventArgs e)
		{
			m_log = m_factory._Get_Handle_Common_Log("gui_exception");

			try
			{
				m_io = m_factory._Get_Handle_IO();

				xGU_Grid xgu_grid = new xGU_Grid();
				xgu_grid._Set_Start(this, m_io, grid, grid._Config_File_Link);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_System_Ready.Popup_System_Ready_Load() Fail");
			}
		}

		private void	Popup_System_Auto_VisibleChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.Visible == true)
				{
					for (int nrow = 1; nrow < grid._Count_Row; nrow++)	grid._set_cell_color_back(nrow, 2, Color.White);
				}

				tmr_update.Enabled	= this.Visible;

				if (this.Visible == true)	this.BringToFront();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_System_Ready.Popup_System_Auto_VisibleChanged() Fail");
			}
		}



		private void	btn_close_Click(object sender, EventArgs e)
		{
			try
			{
				m_io._Set(gm.SEQ, gi.SEQ.dCTL_Mode_Popup_Show, gd.SEQ.dCTL_Mode_Popup_Show.Hide);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_System_Ready.btn_close_Click() Fail");
			}
		}



		private void	tmr_update_Tick(object sender, EventArgs e)
		{
			try
			{
				for (int nrow = 1; nrow < grid._Count_Row; nrow++)
				{
					switch (grid._get_cell_text(nrow, 2))
					{
						case "OK":	grid._set_cell_color_back(nrow, 2, Color.YellowGreen);	break;
						case "NG":	grid._set_cell_color_back(nrow, 2, Color.OrangeRed);	break;
						default:	grid._set_cell_color_back(nrow, 2, Color.White);		break;
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console_And_Log._Write(m_log, ex, "[GUI]Popup_System_Ready.tmr_update_Tick() Fail");
			}
		}
	
    }
}
