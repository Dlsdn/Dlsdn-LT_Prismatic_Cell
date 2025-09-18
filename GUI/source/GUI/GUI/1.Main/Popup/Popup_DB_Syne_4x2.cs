using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using EF.Factory;
using EF.Utility;
using EF.Part;
using IO_INFO;



namespace GUI
{
	public partial class Popup_DB_Syne_4x2 : Form
	{
		private iIO m_io					= null;
		private iCommon_Log m_log			= null;

		private List<string> m_ltcan_info	= new List<string>();

		private string m_strio_name			= "";



		public			Popup_DB_Syne_4x2()
		{
			InitializeComponent();
		}



		public int		_Set_Start(iFactory piFactory)
		{
			m_log	 = piFactory._Get_Handle_Common_Log("gui_exception");

			try
			{
				m_io = piFactory._Get_Handle_IO();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console._Write(ex, "Popup_DB_Syne_4x2._Set_Start() Fail");
			}

			return -1;
		}

		public int		_Show(string strIO_Name)
		{
			try
			{
				bool bmodify = m_io._Equal(gm.SEQ, gi.SEQ.dOEM_DB_Sync_ID_Modify_Possible, gd.SEQ.dOEM_DB_Sync_ID_Modify_Possible.Yes) > 0;

				m_strio_name = strIO_Name;

				m_ltcan_info = m_io._Get_List(gm.SEQ, m_strio_name);

				grid._grid_redraw(false);
				for (int ncol = 1; ncol < grid._Count_Col; ncol++)
				{
					grid._set_cell_text(1, ncol, m_ltcan_info[ncol - 1]);
					grid._set_cell_text(2, ncol, m_ltcan_info[ncol - 1 + xDefine.cCAN_HANDLING_COUNT_IN]);

					grid._set_cell_edit(1, ncol, bmodify);
					grid._set_cell_edit(2, ncol, bmodify);
				}
				grid._grid_redraw(true);
				this.Show();

				tmr_interlock.Enabled = true;
			}
			catch (Exception ex)
			{
				grid._grid_redraw(true);
				xUtility_Ex_Console._Write(ex, "Popup_DB_Syne_4x2._Show() Fail");
			}
			return -1;
		}



		private void	grid__grid_event_double_click(object sender, SourceGrid2.PositionEventArgs e)
		{
			try
			{
				if (e.Position.Row != 1 ||
					e.Position.Column == 0)	return;
				if (int.Parse(grid._get_cell_text(e.Position.Row, e.Position.Column)) > 0)	
				{
					grid._set_cell_text(e.Position.Row, e.Position.Column, xDefine.cDB_CAN_INFO_CLEAR);
					grid._set_cell_text(e.Position.Row + 1, e.Position.Column, xDefine.cDB_CAN_INFO_CLEAR);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_DB_Syne_4x2.grid__grid_event_double_click() Fail");
			}
		}



		private void	btn_db_change_Click(object sender, EventArgs e)
		{
			try
			{
				string strvalue;
				xPart_Message_Confirm xpart = new xPart_Message_Confirm();
				for (int nrow = 1; nrow < grid._Count_Row; nrow++)
				{
					for (int ncol = 1; ncol < grid._Count_Col; ncol++)
					{
						strvalue = grid._get_cell_text(nrow, ncol);
						if		(string.IsNullOrWhiteSpace(strvalue) == true)
						{
							xpart._Show(string.Format("Row : {0}, Column : {1}\nSyntax error. Value empty", nrow, ncol));
							return;
						}
						else if (int.Parse(strvalue) < 0)
						{
							xpart._Show(string.Format("Row : {0}, Column : {1}\nSyntax error. Value < 0", nrow, ncol));
							return;
						}
					}
				}

				List<string> ltcan_info = new List<string>();
				for (int nrow = 1; nrow < grid._Count_Row; nrow++)
				{
					for (int ncol = 1; ncol < grid._Count_Col; ncol++)
					{
						strvalue = grid._get_cell_text(nrow, ncol);
						ltcan_info.Add(strvalue);
					}
				}
				
				m_io._Set_List(gm.SEQ, m_strio_name, ltcan_info);

				this.Hide();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_DB_Syne_4x2.btn_db_change_Click() Fail");
			}
		}

		private void	btn_db_undo_Click(object sender, EventArgs e)
		{
			try
			{
				grid._grid_redraw(false);
				for (int ncol = 1; ncol < grid._Count_Col; ncol++)
				{
					grid._set_cell_text(1, ncol, m_ltcan_info[ncol - 1]);
					grid._set_cell_text(2, ncol, m_ltcan_info[ncol - 1 + xDefine.cCAN_HANDLING_COUNT_IN]);
				}
				grid._grid_redraw(true);
			}
			catch (Exception ex)
			{
				grid._grid_redraw(true);

				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_DB_Syne_4x2.btn_db_undo_Click() Fail");
			}
		}

		private void	btn_db_all_delete_Click(object sender, EventArgs e)
		{
			try
			{
				grid._grid_redraw(false);
				for (int ncol = 1; ncol < grid._Count_Col; ncol++)
				{
					grid._set_cell_text(1, ncol, xDefine.cDB_CAN_INFO_CLEAR);
					grid._set_cell_text(2, ncol, xDefine.cDB_CAN_INFO_CLEAR);
				}
				grid._grid_redraw(true);
			}
			catch (Exception ex)
			{
				grid._grid_redraw(true);

				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_DB_Syne_4x2.btn_db_all_delete_Click() Fail");
			}
		}

		private void	btn_close_Click(object sender, EventArgs e)
		{
			try
			{
				tmr_interlock.Enabled = false;
				this.Hide();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_DB_Syne_4x2.btn_close_Click() Fail");
			}
		}



		private void	tmr_interlock_Tick(object sender, EventArgs e)
		{
			try
			{
				bool benable			= false;
				string strlot_control	= m_io._Get(gm.SEQ, gi.SEQ.dLOT_Control);
				if (m_io._Equal(gm.SEQ, gi.SEQ.dSYS_Mode, gd.SEQ.dSYS_Mode.Maint) > 0 ||
					strlot_control == gd.SEQ.dLOT_Control.End ||
					strlot_control == gd.SEQ.dLOT_Control.Pause)	benable = true;
				grid.Enabled = btn_db_change.Enabled = btn_db_undo.Enabled = btn_db_all_delete.Enabled = benable;
			}
			catch (Exception ex)
			{
				tmr_interlock.Enabled = false;

				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_DB_Syne_4x2.tmr_interlock_Tick() Fail");
			}
		}
    }
}
