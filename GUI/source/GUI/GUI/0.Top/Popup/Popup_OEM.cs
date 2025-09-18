using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using EF.GUI.Utility;
using EF.Factory;
using EF.Part;
using EF.Utility;
using IO_INFO;



namespace GUI
{
	public partial class Popup_OEM : Form
	{
		private iIO m_io								= null;
		private iCommon_Log m_log						= null;

		private string m_strfolder_recipe = "";

		public			Popup_OEM()
		{
			InitializeComponent();
		}



		public void		Set_Start(iFactory piFactory, string strFolder_Recipe)
		{
			m_log		= piFactory._Get_Handle_Common_Log("gui_exception");

			try
			{
				m_io	= piFactory._Get_Handle_IO();

				m_strfolder_recipe = strFolder_Recipe;

				xCommon.Make_GU_Button(this, gi.SEQ.dOEM_DB_Sync_ID_Modify_Possible,	btn_db_sync_id_modify_possible);
				xCommon.Make_GU_Label(this,  gi.SEQ.sOEM_Vision_Interface_Recipe,		lb_lot_recipe);
				xCommon.Make_GU_Label(this,  gi.SEQ.sOEM_Vision_Interface_LotID,		lb_lot_lotid);
				xCommon.Make_GU_Label(this,  gi.SEQ.sOEM_Vision_Interface_TrayID,		lb_lot_trayid);
				xCommon.Make_GU_Button(this, gi.SEQ.dOEM_Vision_Interface_Make_Pos,		bnt_make_can_pos);
				xCommon.Make_GU_Button(this, gi.SEQ.dOEM_Vision_Interface_Section,		btn_section_no);

				

			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_OEM.Set_Start() Fail");
			}
		}

		private void	Popup_OEM_Load(object sender, EventArgs e)
		{
			try
			{
				xCommon.Make_GU_Button(this, gi.SEQ.dOEM_DB_Sync_ID_Modify_Possible,		btn_db_sync_id_modify_possible);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_OEM.Popup_OEM_Load() Fail");
			}
		}

		private void	Popup_OEM_VisibleChanged(object sender, EventArgs e)
		{
			try
			{
				tmr_update.Enabled = this.Visible;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_OEM.Popup_OEM_VisibleChanged() Fail");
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
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_OEM.btn_close_Click() Fail");
			}
		}
		

		private void	tmr_update_Tick(object sender, EventArgs e)
		{
			try
			{
				string strcan_info = "";

				switch (m_io._Get(gm.SEQ, gi.SEQ.dOEM_Vision_Interface_Make_Pos))
				{
					case gd.SEQ.dOEM_Vision_Interface_Make_Pos.INS_StageA:		strcan_info = m_io._Get(gm.SEQ, gi.SEQ.sSCH_CAN_Info_INS_StageA); break;
					case gd.SEQ.dOEM_Vision_Interface_Make_Pos.INS_StageB:		strcan_info = m_io._Get(gm.SEQ, gi.SEQ.sSCH_CAN_Info_INS_StageB); break;
				}

				for (int nrow = 1; nrow < grid._Count_Row; nrow++) grid._set_cell_text(nrow, 1, strcan_info);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console._Write(ex, "[GUI]Popup_OEM.tmr_update_Tick() Fail");
			}
		}

        private void btn_svm_alarm_all_reset_Click_1(object sender, EventArgs e)
        {
			try
			{
				for (int nindex = 0; nindex < xDefine.cSVM_COUNT; nindex++)
				{
					if (m_io._Equal(gm.SEQ, string.Format(gi.SEQ.diSVM_Alarm_X, nindex), gd.SEQ.diSVM_Alarm_X.Alarm) > 0)
						m_io._Set(gm.SEQ, string.Format(gi.SEQ.doSVM_Control_X, nindex), gd.SEQ.doSVM_Control_X.AlarmReset);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_OEM.btn_svm_alarm_all_reset_Click() Fail");
			}
		}

        private void btn_svm_servo_all_on_Click_1(object sender, EventArgs e)
        {
			try
			{
				for (int nindex = 0; nindex < xDefine.cSVM_COUNT; nindex++)
				{
					if (m_io._Equal(gm.SEQ, string.Format(gi.SEQ.diSVM_ServoOn_X, nindex), gd.SEQ.diSVM_ServoOn_X.No) > 0)
						m_io._Set(gm.SEQ, string.Format(gi.SEQ.doSVM_Control_X, nindex), gd.SEQ.doSVM_Control_X.ServoOn);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_OEM.btn_svm_servo_all_on_Click() Fail");
			}
		}

		private void btn_make_lotid_Click(object sender, EventArgs e)
		{
			try
			{
				m_io._Set(gm.SEQ, gi.SEQ.sOEM_Vision_Interface_LotID, string.Format("TB_{0}", DateTime.Now.ToString("yyyyMMdd")));
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_Vision_Interface.btn_make_lotid_Click() Fail");
			}
		}

		private void btn_make_trayid_Click(object sender, EventArgs e)
		{
			try
			{
				m_io._Set(gm.SEQ, gi.SEQ.sOEM_Vision_Interface_TrayID, string.Format("TRAY_{0}", DateTime.Now.ToString("yyyyMMddHHmmss")));
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_Vision_Interface.btn_make_trayid_Click() Fail");
			}
		}

		private void btn_select_recipe_Click(object sender, EventArgs e)
		{
			try
			{
				List<string> ltrecipe = new List<string>();
				DirectoryInfo di = new DirectoryInfo(m_strfolder_recipe);
				foreach (FileInfo fi in di.GetFiles())
				{
					if (fi.Extension.Equals(".rcp", StringComparison.CurrentCultureIgnoreCase) == true) ltrecipe.Add(fi.Name.Substring(0, fi.Name.Length - 4));
				}

				string strvalue;
				xPart_Digital xpart_digital = new xPart_Digital();
				if (xpart_digital._Show("SELECT RECIPE", ltrecipe, ltrecipe[0], out strvalue) == xPart_Digital.teRESULT.OK) m_io._Set(gm.SEQ, gi.SEQ.sOEM_Vision_Interface_Recipe, strvalue);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_Vision_Interface.btn_select_recipe_Click() Fail");
			}
		}

		private void btn_make_can_Click(object sender, EventArgs e)
		{
			try
			{
				m_io._Set(gm.SEQ, gi.SEQ.dOEM_Vision_Interface_Make_CAN_Info, gd.SEQ.dOEM_Vision_Interface_Make_CAN_Info.Yes);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_Vision_Interface.btn_make_trayid_Click() Fail");
			}
		}

		private void btn_heart_beat(object sender, EventArgs e)
		{
			try
			{
				Button btn = (Button)sender;

				switch (btn.Tag.ToString())
				{
					case "Open_RA":		m_io._Set(gm.SEQ, gi.SEQ.dOEM_Vision_Interface_Opening_RadiusA,	gd.SEQ.dOEM_Vision_Interface_Opening_RadiusA.HeartBeat);	break;
					case "Open_RB":		m_io._Set(gm.SEQ, gi.SEQ.dOEM_Vision_Interface_Opening_RadiusB,	gd.SEQ.dOEM_Vision_Interface_Opening_RadiusB.HeartBeat);	break;
					case "Telecentric":	m_io._Set(gm.SEQ, gi.SEQ.dOEM_Vision_Interface_Telecentric,		gd.SEQ.dOEM_Vision_Interface_Telecentric.HeartBeat);		break;
					case "3DScan":		m_io._Set(gm.SEQ, gi.SEQ.dOEM_Vision_Interface_3D_Line_Scan,	gd.SEQ.dOEM_Vision_Interface_3D_Line_Scan.HeartBeat);		break;
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_Vision_Interface.btn_heart_beat() Fail");
			}
		}

		private void btn_recipe(object sender, EventArgs e)
		{
			try
			{
				Button btn = (Button)sender;

				switch (btn.Tag.ToString())
				{
					case "Open_RA":		m_io._Set(gm.SEQ, gi.SEQ.dOEM_Vision_Interface_Opening_RadiusA,	gd.SEQ.dOEM_Vision_Interface_Opening_RadiusA.Recipe);	break;
					case "Open_RB":		m_io._Set(gm.SEQ, gi.SEQ.dOEM_Vision_Interface_Opening_RadiusB,	gd.SEQ.dOEM_Vision_Interface_Opening_RadiusB.Recipe);	break;
					case "Telecentric":	m_io._Set(gm.SEQ, gi.SEQ.dOEM_Vision_Interface_Telecentric,		gd.SEQ.dOEM_Vision_Interface_Telecentric.Recipe);		break;
					case "3DScan":		m_io._Set(gm.SEQ, gi.SEQ.dOEM_Vision_Interface_3D_Line_Scan,	gd.SEQ.dOEM_Vision_Interface_3D_Line_Scan.Recipe);		break;
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_Vision_Interface.btn_recipe() Fail");
			}
		}

		private void btn_grab_start(object sender, EventArgs e)
		{
			try
			{
				Button btn = (Button)sender;

				switch (btn.Tag.ToString())
				{
					case "Open_RA":		m_io._Set(gm.SEQ, gi.SEQ.dOEM_Vision_Interface_Opening_RadiusA,	gd.SEQ.dOEM_Vision_Interface_Opening_RadiusA.Grab);	break;
					case "Open_RB":		m_io._Set(gm.SEQ, gi.SEQ.dOEM_Vision_Interface_Opening_RadiusB,	gd.SEQ.dOEM_Vision_Interface_Opening_RadiusB.Grab);	break;
					case "Telecentric":	m_io._Set(gm.SEQ, gi.SEQ.dOEM_Vision_Interface_Telecentric,		gd.SEQ.dOEM_Vision_Interface_Telecentric.Grab);		break;
					case "3DScan":		m_io._Set(gm.SEQ, gi.SEQ.dOEM_Vision_Interface_3D_Line_Scan,	gd.SEQ.dOEM_Vision_Interface_3D_Line_Scan.Grab);	break;

				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_Vision_Interface.btn_grab_start() Fail");
			}
		}
	}
}
