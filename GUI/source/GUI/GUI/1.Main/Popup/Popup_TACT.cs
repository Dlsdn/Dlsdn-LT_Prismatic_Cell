using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EF.GUI.Utility;
using EF.Factory;
using EF.Utility;



namespace GUI
{
	public partial class Popup_TACT : Form
	{
		private iIO m_io			= null;
		private iCommon_Log m_log	= null;
		
		public			Popup_TACT()
		{
			InitializeComponent();
		}



		public void		Set_Start(iFactory piFactory)
		{
			m_log		= piFactory._Get_Handle_Common_Log("gui_exception");

			try
			{
				m_io	= piFactory._Get_Handle_IO();

				//xGU_Grid xgu_grid_tact = new xGU_Grid();
				//xgu_grid_tact._Set_Start(this, m_io, grid_tact, grid_tact._Config_File_Link);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_TACT.Set_Start() Fail");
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
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_TACT.btn_close_Click() Fail");
			}
		}

    }
}
