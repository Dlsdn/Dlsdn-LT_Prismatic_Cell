using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using EF.Computer;
using EF.GUI.Utility;
using EF.Factory;
using EF.Part;
using EF.Utility;
using IO_INFO;



namespace GUI
{
	public partial class Top : iGUI
	{
		private IntPtr m_ip_data					= IntPtr.Zero;
		private iIO m_io							= null;
		private iModule m_module					= null;
		private iCommon_Log m_log					= null;
		private Popup_OEM m_popup_oem				= new Popup_OEM();
		private xProcess_Control m_xprocess_control	= new xProcess_Control();
		private xUtility_IniFile m_xini_file		= new xUtility_IniFile();

		private bool m_balarm_toggle				= false;

		private int m_npopup_oem_click_count = 0, m_ncount_data_exist = 0;
		private string m_strpopup_oem_config_file	= "", m_strfile_path_db_viewer = "";
		private string m_strfile_path_SafetyPopup = "";


		public			Top()
		{
			InitializeComponent();
		}



        private void	Top_Load(object sender, EventArgs e)
		{
			m_log = m_factory._Get_Handle_Common_Log("gui_exception");

			try
			{
				m_io		= m_factory._Get_Handle_IO();
				m_module	= m_factory._Get_Handle_Module();

				xCommon.Set_Start(m_factory);

				if (m_ltoption.Count != 1)	throw new Exception(string.Format("Option Count Fail : {0}", m_ltoption.Count));

				xUtility_Path xpath = new xUtility_Path();
				xpath._Make_Path(m_ltoption[0], out m_strpopup_oem_config_file);
				if (xpath._Is_File(m_strpopup_oem_config_file) < 0)	throw new Exception(string.Format("File Not Exist : {0}", m_strpopup_oem_config_file));

				string strpath_seq_root;
				m_module._Get_Info(gm.SEQ, out strpath_seq_root);
				m_popup_oem.Set_Start(m_factory, string.Format("{0}\\recipe\\", strpath_seq_root).Replace("\\\\", "\\"));

				xGU_Button xgu_button_login = new xGU_Button();
				xgu_button_login._Set_Start(this, m_io, gi.me.dPopup_Login, gd.me.dPopup_Login.Show, true, btn_login, 100);

				xGU_Label xgu_label_user_name = new xGU_Label();
				xgu_label_user_name._Set_Start(this, m_io, gi.me.sUser_Name, lb_user_name, 1000);

				xGU_Label xgu_label_user_level = new xGU_Label();
				xgu_label_user_level._Set_Start(this, m_io, gi.me.sUser_Level, lb_user_level, 1000);

				tmr_update.Enabled			= true;

				xpath._Make_Path("bin\\db_viewer\\PRODUCTION_YIELD_MONITORING.exe", out m_strfile_path_db_viewer);
				xpath._Make_Path("MAINTENANCE_SCREEN.exe", out m_strfile_path_SafetyPopup);

				List<string> ltrc_module = new List<string>();
				ltrc_module.Add("OPEN_RA");
				ltrc_module.Add("TELECENTRIC");
				ltrc_module.Add("OPEN_RB");
				ltrc_module.Add("3D_SCAN");

				string strpath_file_ini, strip, strport, struser, strpassword;
				xUtility_IniFile xini_file = new xUtility_IniFile();
				xpath._Make_Path("file\\cfg\\remote_connection.ini", out strpath_file_ini);

				if (xpath._Is_File(strpath_file_ini) > 0)
				{
					foreach (string strmodule in ltrc_module)
					{
						xini_file._Get_Data(strpath_file_ini, strmodule, "IP", out strip);
						xini_file._Get_Data(strpath_file_ini, strmodule, "PORT", out strport);
						xini_file._Get_Data(strpath_file_ini, strmodule, "USER", out struser);
						xini_file._Get_Data(strpath_file_ini, strmodule, "PASSWORD", out strpassword);

						switch (strmodule)
						{
							case "OPEN_RA":		lb_rc_open_ra.Remote_Connection_Info(struser, strpassword, strip, strport); break;
							case "TELECENTRIC":	lb_rc_telecentric.Remote_Connection_Info(struser, strpassword, strip, strport); break;
							case "OPEN_RB":		lb_rc_open_rb.Remote_Connection_Info(struser, strpassword, strip, strport); break;
							case "3D_SCAN":		lb_rc_3d_scan.Remote_Connection_Info(struser, strpassword, strip, strport); break;							
						}
					}
				}
				else lb_rc_open_ra.Visible = lb_rc_telecentric.Visible = lb_rc_open_rb.Visible = lb_rc_3d_scan.Visible = false;

			}
            catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Top.Top_Load() Fail");
			}
		}

		private void	pic_logo_Click(object sender, EventArgs e)
		{
			try
			{
				m_npopup_oem_click_count++;

				if (m_npopup_oem_click_count >= 2)
				{
					m_npopup_oem_click_count = 0;

					if (m_popup_oem.Visible == true) return;
					else if (m_module._Client_Connection(gm.SEQ) < 0) return;

					string strpassword_input;
					xPart_String xpart = new xPart_String();
					xpart._Set_Option_Password();
					if (xpart._Show("OEM Popup Passwork", 0, out strpassword_input) != xPart_String.teRESULT.OK) return;

					string strpasswork_setting;
					m_xini_file._Get_Data(m_strpopup_oem_config_file, "OEM", "Password", out strpasswork_setting);
					if (strpasswork_setting == strpassword_input &&
						string.IsNullOrWhiteSpace(strpassword_input) != true) m_popup_oem.Show();
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Top.pic_logo_Click() Fail");
			}
		}

		private void	btn_main_Click(object sender, EventArgs e)
		{
			try
			{
				Button btn = (Button)sender;

				if (btn.Tag.ToString() == "Data")
				{
					if (m_ip_data != IntPtr.Zero)
					{
							if (((Button)sender).Tag.ToString() == "Data")	xDllImport.ShowWindow(m_ip_data, xDllImport.cSHOW_WINDOW_SHOW);
							else											xDllImport.ShowWindow(m_ip_data, xDllImport.cSHOW_WINDOW_HIDE);
					}
					else	m_xprocess_control._Start(m_strfile_path_db_viewer);
				}
				else
				{
					m_io._Set(gi.me.dNavi_Top, btn.Tag.ToString());

					btn_main.Enabled	= btn_main.Tag	 != btn.Tag;
					btn_recipe.Enabled	= btn_recipe.Tag != btn.Tag;
					btn_maint.Enabled	= btn_maint.Tag	 != btn.Tag;
					btn_alarm.Enabled	= btn_alarm.Tag	 != btn.Tag;
					
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Top.btn_main_Click() Fail");
			}
		}

        private void	btn_servo_lock_Click(object sender, EventArgs e)
        {
			try
			{
				//m_io._Set(gm.SEQ, gi.SEQ.dSVM_Control_Lock, m_io._Equal(gm.SEQ, gi.SEQ.dSVM_Control_Lock, gd.SEQ.dSVM_Control_Lock.No) > 0 ? gd.SEQ.dSVM_Control_Lock.Yes : gd.SEQ.dSVM_Control_Lock.No);

				//// 23.03.18 Safety Popup 출력 
				//if (m_io._Equal(gm.SEQ, gi.SEQ.dSVM_Control_Lock, gd.SEQ.dSVM_Control_Lock.Yes) > 0)
				//{
				//	m_xprocess_control._Start(m_strfile_path_SafetyPopup);
				//}

			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Top.btn_servo_lock_Click() Fail");
			}
		}

        private void	btn_recipe_Click(object sender, EventArgs e)
        {
			try
			{
				Button btn = (Button)sender;

				m_io._Set(gi.me.dNavi_Top, btn.Tag.ToString());

				btn_main.Enabled	= btn_main.Tag != btn.Tag;
				btn_recipe.Enabled	= btn_recipe.Tag != btn.Tag;
				btn_maint.Enabled	= btn_maint.Tag != btn.Tag;
				btn_alarm.Enabled	= btn_alarm.Tag != btn.Tag;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Top.btn_main_Click() Fail");
			}
		}

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void btn_lamp_on_Click(object sender, EventArgs e)
        {
			try
			{
				m_io._Set(gm.SEQ, gi.SEQ.doIO_Lamp_Inside, gd.SEQ.doIO_Lamp_Inside.On);

			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Top.btn_lamp_on_Click() Fail");
			}
		}

        private void btn_lamp_off_Click(object sender, EventArgs e)
        {
			try
			{
				m_io._Set(gm.SEQ, gi.SEQ.doIO_Lamp_Inside, gd.SEQ.doIO_Lamp_Inside.Off);

			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Top.btn_lamp_on_Click() Fail");
			}
		}

		private void lb_Remote_Click(object sender, EventArgs e)
		{
			try
			{
				Remote_Label label = sender as Remote_Label;

				label.Remote_Connection();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Top.lb_Remote_Click() Fail");
			}
		}




		private void	btn_buzzer_off_Click(object sender, EventArgs e)
		{
			try
			{
				m_io._Set(gm.SEQ, gi.SEQ.doIO_Buzzer_1, gd.SEQ.doIO_Buzzer_1.Off);
				m_io._Set(gm.SEQ, gi.SEQ.doIO_Buzzer_2, gd.SEQ.doIO_Buzzer_2.Off);
				m_io._Set(gm.SEQ, gi.SEQ.doIO_Buzzer_3, gd.SEQ.doIO_Buzzer_3.Off);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Top.btn_buzzer_off_Click() Fail");
			}
		}

		private void	tmr_update_Tick(object sender, EventArgs e)
		{
			try
			{
				m_ncount_data_exist++;

				if (m_ncount_data_exist >= 3)
				{
					m_ncount_data_exist = 0;

					m_ip_data = xDllImport.FindWindow(null, "PRODUCTION_YIELD_MONITORING");
				}



				lb_date_time.Text		= DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
				btn_buzzer_off.Enabled	= m_io._Equal(gm.SEQ, gi.SEQ.doIO_Buzzer_1, gd.SEQ.doIO_Buzzer_1.On) > 0 || m_io._Equal(gm.SEQ, gi.SEQ.doIO_Buzzer_2, gd.SEQ.doIO_Buzzer_2.On) > 0 || m_io._Equal(gm.SEQ, gi.SEQ.doIO_Buzzer_3, gd.SEQ.doIO_Buzzer_3.On) > 0;

				#region BUTTON ALARM
				if		(btn_alarm.Enabled == true &&
						 m_io._Equal(gi.me.dAlarm_Exsit, gd.me.dAlarm_Exsit.Yes) > 0)
				{
					if (btn_alarm.Image != null)	btn_alarm.Image.Dispose();

					m_balarm_toggle		= !m_balarm_toggle;
					btn_alarm.Image		= m_balarm_toggle ? GUI.Properties.Resources.alarm_exist : GUI.Properties.Resources.alarm;
				}
				else if (m_balarm_toggle == true)
				{
					m_balarm_toggle = false;

					btn_alarm.Image = GUI.Properties.Resources.alarm;
				}
				#endregion

				#region POPUP OEM
				if (m_npopup_oem_click_count < 2) m_npopup_oem_click_count = 0;

				if (m_popup_oem.Visible == true)
				{
					if (m_module._Client_Connection(gm.SEQ) < 0) m_popup_oem.Hide();
				}
				#endregion

				#region EQP Number
				string streqpno = "";
                m_io._Get(gm.SEQ, gi.SEQ.aCFG_SYS_Equipment_No, out streqpno);
                lb_eqp_number.Text = string.Format("#{0}", streqpno);
                #endregion

                #region Auto Logout
                if (m_io._Equal(gm.SEQ, gi.SEQ.dMON_Auto_Logout_Execute, gd.SEQ.dMON_Auto_Logout_Execute.Yes) > 0)
                {
                    m_io._Set(gi.me.sUser_Level_Index, "0");
                    m_io._Set(gi.me.sUser_Level, "Unknown");
                    m_io._Set(gi.me.sUser_Name, "");

                    m_io._Set(gm.SEQ, gi.SEQ.dMON_Auto_Logout_Execute, gd.SEQ.dMON_Auto_Logout_Execute.No);
                }
                #endregion

                #region Servo Lock
                btn_servo_lock.ForeColor = m_io._Equal(gm.SEQ, gi.SEQ.dSVM_Control_Lock, gd.SEQ.dSVM_Control_Lock.No) > 0 ? Color.Blue : Color.Red;
                btn_servo_lock.Text = m_io._Equal(gm.SEQ, gi.SEQ.dSVM_Control_Lock, gd.SEQ.dSVM_Control_Lock.No) > 0 ? "모터 구동 차단" : "모터 구동 차단 해지";
                btn_servo_lock.Image = m_io._Equal(gm.SEQ, gi.SEQ.dSVM_Control_Lock, gd.SEQ.dSVM_Control_Lock.No) > 0 ? GUI.Properties.Resources.motorunlock : GUI.Properties.Resources.motorlock;
				#endregion

				#region Remote Online Check 
				lb_rc_open_ra.BackColor			= m_io._Equal(gm.SEQ, gi.SEQ.dMNG_INS_StageA_Communication, gd.SEQ.dMNG_INS_StageA_Communication.Offline) > 0 ? Color.Red : Color.Green;
				lb_rc_telecentric.BackColor		= m_io._Equal(gm.SEQ, gi.SEQ.dMNG_INS_StageA_Communication, gd.SEQ.dMNG_INS_StageA_Communication.Offline) > 0 ? Color.Red : Color.Green;
				lb_rc_open_rb.BackColor			= m_io._Equal(gm.SEQ, gi.SEQ.dMNG_INS_StageA_Communication, gd.SEQ.dMNG_INS_StageA_Communication.Offline) > 0 ? Color.Red : Color.Green;
				lb_rc_3d_scan.BackColor			= m_io._Equal(gm.SEQ, gi.SEQ.dMNG_INS_StageB_Communication, gd.SEQ.dMNG_INS_StageB_Communication.Offline) > 0 ? Color.Red : Color.Green;
				#endregion

				#region SIGNAL TOWER
				lb_signal_tower_red.BackColor		= m_io._Equal(gm.SEQ, gi.SEQ.doIO_Signal_Tower_Red, gd.SEQ.doIO_Signal_Tower_Red.On) > 0		? Color.Red : Color.FromArgb(255, 240, 240);
				lb_signal_tower_yellow.BackColor	= m_io._Equal(gm.SEQ, gi.SEQ.doIO_Signal_Tower_Yellow, gd.SEQ.doIO_Signal_Tower_Yellow.On) > 0	? Color.Yellow : Color.FromArgb(255, 255, 240);
				lb_signal_tower_green.BackColor		= m_io._Equal(gm.SEQ, gi.SEQ.doIO_Signal_Tower_Green, gd.SEQ.doIO_Signal_Tower_Green.On) > 0	? Color.GreenYellow : Color.FromArgb(240, 255, 240);
                #endregion



                #region Door
                if (m_io._Equal(gm.SEQ, gi.SEQ.doIO_Safety_Door_Unlock, gd.SEQ.doIO_Safety_Door_Unlock.On) > 0)
                {
                    btn_door_lock_disable.BackColor = Color.Green;
                    btn_door_lock_enable.BackColor = Color.FromArgb(60, 60, 60);
                }
                else
                {
                    btn_door_lock_enable.BackColor = Color.Green;
                    btn_door_lock_disable.BackColor = Color.FromArgb(60, 60, 60);
                }
                #endregion
            }
            catch (Exception ex)
			{
				tmr_update.Enabled = false;

				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Top.tmr_update_Tick() Fail");
			}
		}
	}
}
