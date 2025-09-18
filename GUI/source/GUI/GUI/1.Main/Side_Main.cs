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
	public partial class Side_Main : iGUI
	{
		private iIO m_io			= null;
		private iCommon_Log m_log	= null;

		private xUtility_Path m_xpath = new xUtility_Path();
		private xUtility_Split m_xsplit = new xUtility_Split();
		private string m_strpath_file_version = "";



		public Side_Main()
		{
			InitializeComponent();
		}



		private void	Side_Main_Load(object sender, EventArgs e)
		{
			m_log = m_factory._Get_Handle_Common_Log("gui_exception");

			try
			{
				//xCommon.Set_Start(m_factory);
				
				m_io = m_factory._Get_Handle_IO();

				xGU_Button xgu_button_main = new xGU_Button();
				xgu_button_main._Set_Start(this, m_io, gi.me.dNavi_Side_Main, gd.me.dNavi_Side_Main.Main, true, btn_main, 100);

				xGU_Button xgu_button_db_sync = new xGU_Button();
				xgu_button_db_sync._Set_Start(this, m_io, gi.me.dNavi_Side_Main, gd.me.dNavi_Side_Main.DBSync, true, btn_db_sync, 100);

				string strpath_root_seq;

				m_factory._Get_Handle_Module()._Get_Info(gm.SEQ, out strpath_root_seq);
				strpath_root_seq = strpath_root_seq.Replace("\\SEQ", "");
				m_xpath._Make_Path(strpath_root_seq, "version.cfg", out m_strpath_file_version);

				if (m_xpath._Is_File(m_strpath_file_version) > 0)
				{
					using (StreamReader sr = new StreamReader(m_strpath_file_version, Encoding.Default))
					{
						string strget;
						int ninsert_row = 0;
						List<string> ltsplit;

						while ((strget = sr.ReadLine()) != null)
						{
							if (m_xsplit._Set_Split_Trim(strget.Trim(), ",", StringSplitOptions.RemoveEmptyEntries, out ltsplit) != 2) continue;
							ninsert_row++;

							if(ninsert_row == 1) lb_version_gui.Text = string.Format("GUI : {0}", ltsplit[1]);
							else				 lb_version_seq.Text = string.Format("SEQ : {0}", ltsplit[1]);							
						}
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Side_Maint.Side_Main_Load() Fail");
			}
		}
    }
}
