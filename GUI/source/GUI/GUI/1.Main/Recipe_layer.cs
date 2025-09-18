using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EF.GUI.Utility;
using EF.Factory;
using EF.Utility;



namespace GUI
{
	public partial class Recipe_layer : Form
	{
		private iIO m_io			= null;
		private iCommon_Log m_log	= null;
		


		public			Recipe_layer()
		{
			InitializeComponent();
		}



		public void		Set_Start(iFactory piFactory)
		{
			m_log		= piFactory._Get_Handle_Common_Log("gui_exception");

			try
			{
				m_io	= piFactory._Get_Handle_IO();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Recipe_layer.Set_Start() Fail");
			}
		}	
    }
}
