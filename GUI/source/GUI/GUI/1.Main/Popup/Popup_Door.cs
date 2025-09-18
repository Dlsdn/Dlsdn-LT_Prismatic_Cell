using System;
using System.Collections.Generic;
using System.Drawing;
using EF.Factory;
using EF.GUI.Utility;
using EF.Utility;
using IO_INFO;



namespace GUI
{
	public partial class Popup_Door : iGUI
	{
		private iIO m_io				= null;
		private iCommon_Log m_log		= null;
		private Point m_origin_location_door_safety = new Point(0, 0);
		private Point m_origin_location_all_unloack_on = new Point(0, 0);



		public			Popup_Door()
		{
			InitializeComponent();
		}



		private void	Popup_Door_Load(object sender, EventArgs e)
		{
			m_log = m_factory._Get_Handle_Common_Log("gui_exception");

			try
			{
				m_io = m_factory._Get_Handle_IO();
				m_origin_location_all_unloack_on	= lb_door_all_safety_unlock_on.Location;
				m_origin_location_door_safety		= lb_door_safety_unlock_enable.Location;

			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_Door.Popup_Door_Load() Fail");
			}
		}

		private void	Popup_Door_VisibleChanged(object sender, EventArgs e)
		{
			try
			{
				tmr_update.Enabled = this.Visible;
				if (this.Visible == true) this.BringToFront();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_Door.Popup_Door_VisibleChanged() Fail");
			}
		}



		private void	btn_close_Click(object sender, EventArgs e)
		{
			try
			{
				m_io._Set(gm.SEQ, gi.SEQ.dMON_Popup_Door_Show, gd.SEQ.dMON_Popup_Door_Show.Hide);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_Door.btn_close_Click() Fail");
			}
		}



		private void	tmr_update_Tick(object sender, EventArgs e)
		{
			try
			{
				led_safety_unlock_enable.On = m_io._Equal(gm.SEQ, gi.SEQ.diIO_Safety_Key_Control_Enable, gd.SEQ.diIO_Safety_Key_Control_Enable.On) > 0;
				led_safety_unlock_on.On		= m_io._Equal(gm.SEQ, gi.SEQ.doIO_Safety_Door_Unlock,			gd.SEQ.doIO_Safety_Door_Unlock.On) > 0;

				//Door & EMO 확정후				
				led_open_01.On				= m_io._Equal(gm.SEQ, gi.SEQ.diIO_Main_Door_Open_01, gd.SEQ.diIO_Main_Door_Open_01.On) > 0;
				led_lock_01.On				= m_io._Equal(gm.SEQ, gi.SEQ.diIO_Main_Door_Lock_01, gd.SEQ.diIO_Main_Door_Lock_01.On) > 0;
				led_open_02.On				= m_io._Equal(gm.SEQ, gi.SEQ.diIO_Main_Door_Open_02, gd.SEQ.diIO_Main_Door_Open_02.On) > 0;
				led_lock_02.On				= m_io._Equal(gm.SEQ, gi.SEQ.diIO_Main_Door_Lock_02, gd.SEQ.diIO_Main_Door_Lock_02.On) > 0;
				

				led_emo_01.On				= m_io._Equal(gm.SEQ, gi.SEQ.diIO_EMO_01,      gd.SEQ.diIO_EMO_01.On) > 0;
				led_emo_02.On				= m_io._Equal(gm.SEQ, gi.SEQ.diIO_EMO_02,      gd.SEQ.diIO_EMO_02.On) > 0;
				
				
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console_And_Log._Write(m_log, ex, "[GUI]Popup_Door.tmr_update_Tick() Fail");
			}
		}   
	}
}
