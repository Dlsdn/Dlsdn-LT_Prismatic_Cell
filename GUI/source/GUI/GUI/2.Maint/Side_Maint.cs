using System;
using EF.GUI.Utility;
using EF.Factory;
using EF.Utility;
using IO_INFO;



namespace GUI
{
	public partial class Side_Maint : iGUI
	{
		private iIO m_io								= null;
		private iCommon_Log m_log						= null;
		

		public			Side_Maint()
		{
			InitializeComponent();
		}



		private void	Side_Maint_Load(object sender, EventArgs e)
		{
			m_log = m_factory._Get_Handle_Common_Log("gui_exception");

			try
			{
				xCommon.Set_Start(m_factory);
				
				m_io = m_factory._Get_Handle_IO();

				xGU_Button xgu_button_maint	= new xGU_Button(); xgu_button_maint._Set_Start(this, m_io, gi.me.dNavi_Side_Maint, gd.me.dNavi_Side_Maint.Maint, true, btn_maint, 100);

			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Side_Maint.Side_Maint_Load() Fail");
			}
		}

    }
}
