using System;
using System.Collections.Generic;
using System.Drawing;
using EF.Factory;
using EF.GUI.Utility;
using EF.Utility;
using IO_INFO;



namespace GUI
{
	public partial class Popup_System_Pause : iGUI
	{
		private iIO m_io				= null;
		private iCommon_Log m_log		= null;



		public			Popup_System_Pause()
		{
			InitializeComponent();
		}



		private void	Popup_System_Pause_Load(object sender, EventArgs e)
		{
			m_log = m_factory._Get_Handle_Common_Log("gui_exception");

			try
			{
				m_io = m_factory._Get_Handle_IO();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_System_Pause.Popup_System_Pause_Load() Fail");
			}
		}

		private void	Popup_System_Pause_VisibleChanged(object sender, EventArgs e)
		{
			try
			{
				tmr_update.Enabled	= this.Visible;

				if (this.Visible == true)	this.BringToFront();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_System_Pause.Popup_System_Pause_VisibleChanged() Fail");
			}
		}



		private void	grid__grid_event_button_click(object sender, SourceGrid2.PositionEventArgs e)
		{
			try
			{
				if (e.Position.Row == 0 ||
					e.Position.Column != 2 )	return;

				if (grid._get_button_text(e.Position.Row, e.Position.Column) != "Stop")	return;

				switch (e.Position.Column)
				{
					case 2:
						switch (e.Position.Row)
						{
							case 1:		xCommon.SEQ_Abort(gi.SEQ.dMNG_INS_StageA_Status);				break;
							case 2:		xCommon.SEQ_Abort(gi.SEQ.dMNG_INS_StageB_Status);				break;

						}
						break;					
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_System_Pause.grid__grid_event_button_click() Fail");
			}
		}



		private void	btn_close_Click(object sender, EventArgs e)
		{
			try
			{
				m_io._Set(gm.SEQ, gi.SEQ.dSCH_Pause_Popup_Show, gd.SEQ.dSCH_Pause_Popup_Show.Hide);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_System_Pause.btn_close_Click() Fail");
			}
		}



		private void	tmr_update_Tick(object sender, EventArgs e)
		{
			try
			{
				grid._grid_redraw(false);

				bool bcheck_run = false;
				int nrow	= 1;	

				nrow		= 1;	

							bcheck_run = xCommon.Check_Status_Run(gi.SEQ.dMNG_INS_StageA_Status) > 0;				grid._set_button_text(nrow, 2, bcheck_run == true ? "Stop" : "Idle");	grid._set_button_color_fore(nrow, 2, bcheck_run == true ? Color.Red : Color.Black);
				nrow++;		bcheck_run = xCommon.Check_Status_Run(gi.SEQ.dMNG_INS_StageB_Status) > 0;				grid._set_button_text(nrow, 2, bcheck_run == true ? "Stop" : "Idle");	grid._set_button_color_fore(nrow, 2, bcheck_run == true ? Color.Red : Color.Black);
				grid._grid_redraw(true);
			}
			catch (Exception ex)
			{
				grid._grid_redraw(true);

				xUtility_Ex_Console_And_Log._Write(m_log, ex, "[GUI]Popup_System_Pause.tmr_update_Tick() Fail");
			}
		}
    }
}
