using System;
using System.Collections.Generic;
using System.Drawing;
using EF.GUI.Utility;
using EF.Factory;
using EF.Log;
using EF.Utility;
using IO_INFO;
using System.Windows.Forms;


namespace GUI
{
	public partial class Popup_Setting_All : iGUI
	{
		private iIO m_io					= null;
		private iCommon_Log m_log			= null;

		private List<xGU_Config> m_ltconfig = new List<xGU_Config>();
		private bool m_bflag				= false;

	


		public			Popup_Setting_All()
		{
			InitializeComponent();
		}



		public void		Set_Start(iFactory piFactory)
		{
			
			m_log = piFactory._Get_Handle_Common_Log("gui_exception");

			try
			{
				m_io = piFactory._Get_Handle_IO();
			
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_Setting_All.Set_Start() Fail");
			}
			
		}

		private void	Popup_Setting_All_Load(object sender, EventArgs e)
		{
			try
			{
				m_log = m_factory._Get_Handle_Common_Log("gui_exception");
				m_io = m_factory._Get_Handle_IO();

				xLog xlog = new xLog();
				xlog._Set_Start("log\\setting\\", xLog.teINTERVAL.DAY, xLog.teHEADER.TIME);

				xGU_Config_History xgu_cfg_history = new xGU_Config_History();
				xgu_cfg_history._Set_Start(btn_history, xlog);

				xGU_Config xgu_config_seq_svm = new xGU_Config();
				xgu_config_seq_svm._Set_Start(this, m_io, grid_seq_svm,grid_seq_svm._Config_File_Link,gi.me.sUser_Name, xlog, gm.SEQ);

			
				xGU_Config xgu_grid_sch = new xGU_Config();
				xgu_grid_sch._Set_Start(this, m_io, grid_sch, grid_sch._Config_File_Link, gi.me.sUser_Name, xlog, gm.SEQ);

				xGU_Config xgu_grid_sys = new xGU_Config();
				xgu_grid_sys._Set_Start(this, m_io, grid_sys, grid_sys._Config_File_Link, gi.me.sUser_Name, xlog, gm.SEQ);
				
				xGU_Config xgu_grid_monitor = new xGU_Config();
				xgu_grid_monitor._Set_Start(this, m_io, grid_monitor, grid_monitor._Config_File_Link, gi.me.sUser_Name, xlog, gm.SEQ);


				xGU_Config xgu_grid_loader = new xGU_Config();
				xgu_grid_loader._Set_Start(this, m_io, grid_cst_loading, grid_cst_loading._Config_File_Link, gi.me.sUser_Name, xlog, gm.SEQ);

				xGU_Config xgu_ld_picker = new xGU_Config();
				xgu_ld_picker._Set_Start(this, m_io, grid_loading_picker, grid_loading_picker._Config_File_Link, gi.me.sUser_Name, xlog, gm.SEQ);

				xGU_Config xgu_top_stage = new xGU_Config();
				xgu_top_stage._Set_Start(this, m_io, grid_top_stage, grid_top_stage._Config_File_Link, gi.me.sUser_Name, xlog, gm.SEQ);

				xGU_Config xgu_bottom_side_picker = new xGU_Config();
				xgu_bottom_side_picker._Set_Start(this, m_io, grid_bottom_side_picker, grid_bottom_side_picker._Config_File_Link, gi.me.sUser_Name, xlog, gm.SEQ);

				xGU_Config xgu_height_stage = new xGU_Config();
				xgu_height_stage._Set_Start(this, m_io, grid_height_stage, grid_height_stage._Config_File_Link, gi.me.sUser_Name, xlog, gm.SEQ);

				xGU_Config xgu_grid_ok_ng_picker = new xGU_Config();
				xgu_grid_ok_ng_picker._Set_Start(this, m_io, grid_ok_ng_picker, grid_ok_ng_picker._Config_File_Link, gi.me.sUser_Name, xlog, gm.SEQ);

				xGU_Config xgu_grid_ld_tray = new xGU_Config();
				xgu_grid_ld_tray._Set_Start(this, m_io, grid_tray_ld, grid_tray_ld._Config_File_Link, gi.me.sUser_Name, xlog, gm.SEQ);

				xGU_Config xgu_grid_ud_tray = new xGU_Config();
				xgu_grid_ud_tray._Set_Start(this, m_io, grid_tray_ud, grid_tray_ud._Config_File_Link, gi.me.sUser_Name, xlog, gm.SEQ);

				m_ltconfig.Add(xgu_config_seq_svm);

				m_ltconfig.Add(xgu_grid_sch);
				m_ltconfig.Add(xgu_grid_sys);
				m_ltconfig.Add(xgu_grid_monitor);

				m_ltconfig.Add(xgu_grid_loader);
				m_ltconfig.Add(xgu_ld_picker);
				m_ltconfig.Add(xgu_top_stage);
				m_ltconfig.Add(xgu_bottom_side_picker);
				m_ltconfig.Add(xgu_height_stage);
				m_ltconfig.Add(xgu_grid_ok_ng_picker);
				m_ltconfig.Add(xgu_grid_ld_tray);
				m_ltconfig.Add(xgu_grid_ud_tray);


				SVM_00.Set_Start(this, m_io, m_log);
				SVM_01.Set_Start(this, m_io, m_log);				
				SVM_02.Set_Start(this, m_io, m_log);				
				SVM_03.Set_Start(this, m_io, m_log);
				SVM_04.Set_Start(this, m_io, m_log); 
				SVM_05.Set_Start(this, m_io, m_log); 
				SVM_06.Set_Start(this, m_io, m_log);
				SVM_07.Set_Start(this, m_io, m_log); 
				SVM_08.Set_Start(this, m_io, m_log); 
				SVM_09.Set_Start(this, m_io, m_log);
				SVM_10.Set_Start(this, m_io, m_log); 
				SVM_11.Set_Start(this, m_io, m_log); 	
							
				tmr_update.Enabled	= true;
				btn_save.Enabled	= false;
				btn_undo.Enabled	= false;				
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_Setting_All.Popup_Setting_All_Load() Fail");
			}
		}

		private void	btn_save_Click(object sender, EventArgs e)
		{
			try
			{
				foreach (xGU_Config tsinfo in m_ltconfig)
				{
					tsinfo._Save();
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_Setting_All.btn_save_Click() Fail");
			}
		}

		private void	btn_undo_Click(object sender, EventArgs e)
		{
			try
			{
				foreach (xGU_Config tsinfo in m_ltconfig)
				{
					tsinfo._Undo();
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_Setting_All.btn_undo_Click() Fail");
			}
		}

		private void	btn_close_Click(object sender, EventArgs e)
		{
			try
			{
				m_io._Set(gi.me.dPopup_Setting_All, gd.me.dPopup_Setting_All.Hide);						
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_Setting_All.btn_close_Click() Fail");
			}
		}

		private void	tmr_update_Tick(object sender, EventArgs e)
		{
			try
			{
				if (this.Visible == true)
				{	
					bool bchange = false;

					foreach (xGU_Config tsinfo in m_ltconfig)
					{
						if (tsinfo._Is_Change() == true)
						{
							bchange = true;

							break;
						}
					}

					if (bchange == true)
					{
						m_bflag					= !m_bflag;

						btn_save.Enabled		= true;
						btn_undo.Enabled		= true;

						if (m_bflag == true)
						{
							btn_save.ForeColor	= Color.Red;
							btn_undo.ForeColor	= Color.Red;
						}
						else
						{
							btn_save.ForeColor	= Color.White;
							btn_undo.ForeColor	= Color.White;
						}
					}
					else
					{
						btn_save.Enabled		= false;
						btn_undo.Enabled		= false;

						btn_save.ForeColor		= Color.White;
						btn_undo.ForeColor		= Color.White;
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console._Write(ex, "[GUI]Popup_Setting_All.tmr_update_Tick() Fail");
			}
		}

        private void	tmr_interlock_Tick(object sender, EventArgs e)
        {
			try
			{
				bool benable_all = true;
				if (m_io._Equal(gi.me.dMaint_Interlock_Disable, gd.me.dMaint_Interlock_Disable.No) > 0 &&
					m_io._Equal(gm.SEQ, gi.SEQ.dSYS_Mode, gd.SEQ.dSYS_Mode.Auto) > 0 &&
					m_io._Equal(gm.SEQ, gi.SEQ.dLOT_Control, gd.SEQ.dLOT_Control.Pause) < 0) benable_all = false;

				foreach (Control control_main in this.Controls)
				{
					if (control_main is TabControl tab)
					{
						foreach (Control control_sub in control_main.Controls)
						{
							if (control_sub is TabPage tab_page)
							{
								foreach (Control control_final in tab_page.Controls)
								{
									if (control_final is SVM_Control svm) svm.Enabled = benable_all;
								}
							}
						}
					}
				}

				
				if(m_io._Equal(gm.SEQ, gi.SEQ.diIO_Clean_Exist, gd.SEQ.diIO_Clean_Exist.On) > 0)
                {
					SVM_00._VisibleHomeButton = SVM_01._VisibleHomeButton = SVM_02._VisibleHomeButton = false;
				}
				else
                {
					SVM_00._VisibleHomeButton = SVM_01._VisibleHomeButton = xCommon.Check_Home_Posible(((int)xDefine.teAxis_NO.LD_PICKER_Z));
				}

				SVM_04._VisibleHomeButton = xCommon.Check_Home_Posible(((int)xDefine.teAxis_NO.BOTTOM_SIDE_PICKER_Z));
				SVM_07._VisibleHomeButton = SVM_08._VisibleHomeButton = xCommon.Check_Home_Posible(((int)xDefine.teAxis_NO.OK_NG_PICKER_Z));

			}
			catch (Exception ex)
			{
				xUtility_Ex_Console._Write(ex, "[GUI]Popup_Setting_All.tmr_interlock_Tick() Fail");
			}
		}

        private void	Popup_Setting_All_VisibleChanged(object sender, EventArgs e)
        {
			try
			{
				tmr_interlock.Enabled = this.Visible;
				tmr_update.Enabled = this.Visible;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_Setting_All.Popup_Setting_All_VisibleChanged() Fail");
			}
		}
    }
}

