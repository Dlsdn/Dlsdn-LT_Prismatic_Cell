using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using EF.GUI.Utility;
using EF.Factory;
using EF.Utility;
using IO_INFO;

namespace GUI
{
	public partial class Recipe_Control : iGUI
	{
		private iIO m_io								= null;
		private iCommon_Log m_log						= null;

		private xUtility_Path		m_xpath					= new xUtility_Path();
		private xUtility_Split		m_xsplit				= new xUtility_Split();
		
		public Recipe_Control()
		{
			InitializeComponent();
		}



		private void	Recipe_Control_Load(object sender, EventArgs e)
		{
			m_log = m_factory._Get_Handle_Common_Log("gui_exception");

			try
			{
				xCommon.Set_Start(m_factory);				
				m_io = m_factory._Get_Handle_IO();

			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Recipe_Control.Recipe_Control_Load() Fail");
			}
		}
		   

        private void Recipe_Control_VisibleChanged(object sender, EventArgs e)
        {
			try
			{
				if (this.Visible != true)
				{
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Recipe_Control.Recipe_Control_VisibleChanged() Fail");
			}
		}
		private void btn_setting_Click(object sender, EventArgs e)
		{
			try
			{
				m_io._Set(gi.me.dPopup_Setting_All, gd.me.dPopup_Setting_All.Show);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Recipe_Control.btn_setting_Click() Fail");
			}
		}

		private void btn_cylinder_Click(object sender, EventArgs e)
        {
			try
			{
				m_io._Set(gi.me.dPopup_Cylinder_Cycle, gd.me.dPopup_Cylinder_Cycle.Show);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Recipe_Control.btn_cylinder_Click() Fail");
			}
		}
    }
}
