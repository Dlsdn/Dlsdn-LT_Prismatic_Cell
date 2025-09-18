using EF.Factory;
using EF.GUI.Utility;
using EF.Log;
using EF.Utility;
using IO_INFO;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;



namespace GUI
{
	public partial class Popup_Cylinder : iGUI
	{
		private iIO m_io					= null;
		private iCommon_Log m_log			= null;


		public			Popup_Cylinder()
		{
			InitializeComponent();
		}

		public void		Set_Start(iFactory piFactory)
		{
			/*
			m_log		= piFactory._Get_Handle_Common_Log("gui_exception");

			try
			{
				m_io	= piFactory._Get_Handle_IO();

				ControlSet(m_io, m_log, this.Controls);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_Cylinder.Set_Start() Fail");
			}
			*/
		}

		private void ControlSet(iIO m_io, iCommon_Log m_log, Control.ControlCollection controls)
		{
			foreach (Control ctrl in controls)
			{
				if (ctrl is Cylinder_Control cylinderUI)
				{
					cylinderUI.Set_Start(this, m_io, m_log);
				}
				else if (ctrl.Controls.Count > 0)
				{
					ControlSet(m_io, m_log, ctrl.Controls);
				}
			}
		}


		private void	Popup_Cylinder_Load(object sender, EventArgs e)
		{
			try
			{
				m_log = m_factory._Get_Handle_Common_Log("gui_exception");
				m_io  = m_factory._Get_Handle_IO();

				ControlSet(m_io, m_log, this.Controls);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_Cylinder.Popup_Cylinder_Load() Fail");
			}
		}

		private void	Popup_Cylinder_VisibleChanged(object sender, EventArgs e)
		{
			try
			{
				tmr_interlock.Enabled	= this.Visible;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_Cylinder.Popup_Cylinder_VisibleChanged() Fail");
			}
		}


		private void	btn_close_Click(object sender, EventArgs e)
		{
			try
			{
				m_io._Set(gi.me.dPopup_Cylinder_Cycle, gd.me.dPopup_Cylinder_Cycle.Hide);				
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_Cylinder.btn_close_Click() Fail");
			}
		}

		

		private void	tmr_interlock_Tick(object sender, EventArgs e)
		{
			try
			{
				bool benable_all = true;
				if (m_io._Equal(gi.me.dMaint_Interlock_Disable, gd.me.dMaint_Interlock_Disable.No) > 0	&& 
					m_io._Equal(gm.SEQ, gi.SEQ.dSYS_Mode, gd.SEQ.dSYS_Mode.Auto) > 0					&& 
					m_io._Equal(gm.SEQ, gi.SEQ.dLOT_Control, gd.SEQ.dLOT_Control.Pause) < 0)					benable_all = false;
				
				foreach (Control control_main in this.Controls)
				{
					if (control_main is TabControl tab)
					{
						foreach (Control control_sub in control_main.Controls)
						{
							if (control_sub is TabPage tab_page)
							{
								foreach (Control ctrl in tab_page.Controls)
								{
									if (ctrl is System.Windows.Forms.GroupBox gb) gb.Enabled = benable_all;
								}							
							}
						}
					}
				}			
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console._Write(ex, "[GUI]Popup_Cylinder.tmr_interlock_Tick() Fail");
			}
		}

         

     

       
        private void btn_all_up_okng_picker_Click(object sender, EventArgs e)
        {
			try
			{
				for (int nindex = 1; nindex <= xDefine.cCAN_HANDLING_COUNT_IN; nindex++)
				{
					m_io._Set(gm.SEQ, string.Format(gi.SEQ.doIO_OK_NG_Picker_Down_X, nindex), gd.SEQ.doIO_OK_NG_Picker_Down_X.Off);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_Cylinder.btn_vacuum_all_off_okng_picker_Click() Fail");
			}
		}

        private void btn_traytrnsfer_vacuum_off_Click(object sender, EventArgs e)
        {
			try
			{				
				m_io._Set(gm.SEQ, gi.SEQ.doIO_Tray_Transfer_Vacuum, gd.SEQ.doIO_Tray_Transfer_Vacuum.Off);
				m_io._Set(gm.SEQ, gi.SEQ.doIO_Tray_Transfer_Blower, gd.SEQ.doIO_Tray_Transfer_Blower.Off);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_Cylinder.btn_vacuum_all_off_okng_picker_Click() Fail");
			}
		}
    }
}
