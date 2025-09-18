using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;
using System.IO;
using System.Text;
using EF.Controls;
using EF.GUI.Utility;
using EF.Factory;
using EF.Part;
using EF.Utility;
using IO_INFO;


namespace GUI
{
	public partial class Operation_DB_Sync : iGUI
	{
		
        private iIO m_io								= null;
		private iCommon_Log m_log						= null;
		private Popup_DB_Syne_1x1	m_popup_1x1			= new Popup_DB_Syne_1x1();
		
		

		private iModule m_module = null;

		private List<string> ltmessageselect = new List<string>();

		public Operation_DB_Sync()
		{
			InitializeComponent();
		}



		private void	Operation_DB_Sync_Load(object sender, EventArgs e)
		{
			m_io = m_factory._Get_Handle_IO();
			m_module = m_factory._Get_Handle_Module();

			m_log = m_factory._Get_Handle_Common_Log("gui_exception");

			try
			{
				if (m_ltoption.Count != 0)
				{
					throw new Exception(string.Format("Option Count Fail : {0}", m_ltoption.Count));
				}

				ltmessageselect.Add("Yes");
				ltmessageselect.Add("No");

				m_io = m_factory._Get_Handle_IO();

				m_popup_1x1._Set_Start(m_factory);
				

				xCommon.Make_GU_Button(this, gi.SEQ.dMNG_Tray_LD_Exist,							btn_ld_tray_exist, 500);
				xCommon.Make_GU_Button(this, gi.SEQ.aMNG_Tray_UD_Unload_Complete_Tray_Count,	btn_ud_tray_completed_count, 500);
				xCommon.Make_GU_Button(this, gi.SEQ.dMNG_Tray_UD_Completed,						btn_ud_tray_completed, 500);
				xCommon.Make_GU_Button(this, gi.SEQ.dMNG_Tray_UD_Loading_Exist,					btn_ud_tray_exist, 500);

			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_DB_Sync.Operation_DB_Synct_LD_Load() Fail");
			}
		}

		private void	Operation_DB_Sync_VisibleChanged(object sender, EventArgs e)
		{
			try
			{
				tmr_update.Enabled		= this.Visible;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_DB_Sync.Operation_DB_Synct_LD_VisibleChanged() Fail");
			}
		}
		
		public void		OnObserver(bool bList_IO, string strModule, string strName, string strValue, List<string> ltValue, DateTime dtEvent_Date_Time)
		{
			try
			{
            }
            catch (Exception ex)
			{
			

				xUtility_Ex_Console_And_Log._Write(m_log, ex, "[GUI]Operation_DB_Sync.OnObserver({0}, {1}, {2}, {3}, {4}, {5}) Fail", bList_IO, strModule, strName, strValue, ltValue.Count, dtEvent_Date_Time.ToString());
			}
		}

		private void	tmr_update_Tick(object sender, EventArgs e)
		{
			try
			{
				xCommon.Update_CAN_Info(grid_loader,				gi.SEQ.lSCH_CAN_Info_Loader);
				xCommon.Update_CAN_Info(grid_ld_picker,				gi.SEQ.lSCH_CAN_Info_LD_Picker);
				xCommon.Update_CAN_Info(grid_top_stage,				gi.SEQ.lSCH_CAN_Info_Top_Stage);
				xCommon.Update_CAN_Info(grid_bottom_side_picker,	gi.SEQ.lSCH_CAN_Info_Bottom_Side_Picker);
				xCommon.Update_CAN_Info(grid_height_stage,			gi.SEQ.lSCH_CAN_Info_Height_Stage);
				xCommon.Update_CAN_Info(grid_okng_picker,			gi.SEQ.lSCH_CAN_Info_OK_NG_Picker);
				xCommon.Update_CAN_Info(grid_ok_buffer,				gi.SEQ.lSCH_CAN_Info_OK_Buffer);
				xCommon.Update_CAN_Info(grid_ud_tray,				gi.SEQ.lSCH_CAN_Info_Tray);

				#region Loader
				if (m_io._Equal(gm.SEQ, gi.SEQ.diIO_Clean_Exist, gd.SEQ.diIO_Clean_Exist.On) > 0)
				{
					pn_clean_bascket_exist.Visible = true;
					lb_clean_exist.On = true;
				}
				else
				{
					pn_clean_bascket_exist.Visible = false;
					lb_clean_exist.On = false;
				}

				if (m_io._Equal(gm.SEQ, gi.SEQ.diIO_Unload_CST_Exist, gd.SEQ.diIO_Unload_CST_Exist.On) > 0)
				{
					pn_Unload_bascket_exist.Visible = true;
					lb_unloader_exist.On = true;
				}
				else
				{
					pn_Unload_bascket_exist.Visible = false;
					lb_unloader_exist.On = false;
				}

				if (m_io._Equal(gm.SEQ, gi.SEQ.diIO_Load_CST_Exist, gd.SEQ.diIO_Load_CST_Exist.On) > 0 ||
					m_io._Equal(gm.SEQ, gi.SEQ.dMNG_Loader_Exist, gd.SEQ.dMNG_Loader_Exist.Yes) > 0)
				{
					grid_loader.Visible = true;
					lb_loader_exist.On = true;
				}
				else
				{
					grid_loader.Visible = false;
					lb_loader_exist.On = false;
				}

				switch (m_io._Get(gm.SEQ, gi.SEQ.diIO_CST_LD_Align_FWD_1) + m_io._Get(gm.SEQ, gi.SEQ.diIO_CST_LD_Align_BWD_1))
				{
					case (gd.SEQ.diIO_CST_LD_Align_FWD_1.On + gd.SEQ.diIO_CST_LD_Align_BWD_1.Off): pn_loader_align_1.BackColor = Color.Blue; break;
					case (gd.SEQ.diIO_CST_LD_Align_FWD_1.Off + gd.SEQ.diIO_CST_LD_Align_BWD_1.On): pn_loader_align_1.BackColor = Color.White; break;
					default: pn_loader_align_1.BackColor = Color.Yellow; break;
				}

				switch (m_io._Get(gm.SEQ, gi.SEQ.diIO_CST_LD_Align_FWD_2) + m_io._Get(gm.SEQ, gi.SEQ.diIO_CST_LD_Align_BWD_2))
				{
					case (gd.SEQ.diIO_CST_LD_Align_FWD_2.On + gd.SEQ.diIO_CST_LD_Align_BWD_2.Off): pn_loader_align_2.BackColor = Color.Blue; break;
					case (gd.SEQ.diIO_CST_LD_Align_FWD_2.Off + gd.SEQ.diIO_CST_LD_Align_BWD_2.On): pn_loader_align_2.BackColor = Color.White; break;
					default: pn_loader_align_2.BackColor = Color.Yellow; break;
				}

				switch (m_io._Get(gm.SEQ, gi.SEQ.diIO_CST_LD_Clamp_Up_1) + m_io._Get(gm.SEQ, gi.SEQ.diIO_CST_LD_Clamp_Down_1))
				{
					case (gd.SEQ.diIO_CST_LD_Clamp_Up_1.On + gd.SEQ.diIO_CST_LD_Clamp_Down_1.Off): lb_loader_up.On = true; break;
					case (gd.SEQ.diIO_CST_LD_Clamp_Up_1.Off + gd.SEQ.diIO_CST_LD_Clamp_Down_1.On): lb_loader_up.On = false; break;
					default: lb_loader_up.On = false; break;
				}

				switch (m_io._Get(gm.SEQ, gi.SEQ.diIO_CST_LD_Clamp_Up_2) + m_io._Get(gm.SEQ, gi.SEQ.diIO_CST_LD_Clamp_Down_2))
				{
					case (gd.SEQ.diIO_CST_LD_Clamp_Up_2.On + gd.SEQ.diIO_CST_LD_Clamp_Down_2.Off): lb_loader_up.On = true; break;
					case (gd.SEQ.diIO_CST_LD_Clamp_Up_2.Off + gd.SEQ.diIO_CST_LD_Clamp_Down_2.On): lb_loader_up.On = false; break;
					default: lb_loader_up.On = false; break;
				}

				switch (m_io._Get(gm.SEQ, gi.SEQ.diIO_CST_LD_Clamp_FWD_1) + m_io._Get(gm.SEQ, gi.SEQ.diIO_CST_LD_Clamp_BWD_1))
				{
					case (gd.SEQ.diIO_CST_LD_Clamp_FWD_1.On + gd.SEQ.diIO_CST_LD_Clamp_BWD_1.Off): pn_loader_clamp_1.BackColor = Color.Blue; break;
					case (gd.SEQ.diIO_CST_LD_Clamp_FWD_1.Off + gd.SEQ.diIO_CST_LD_Clamp_BWD_1.On): pn_loader_clamp_1.BackColor = Color.White; break;
					default: pn_loader_clamp_1.BackColor = Color.Yellow; break;
				}

				switch (m_io._Get(gm.SEQ, gi.SEQ.diIO_CST_LD_Clamp_FWD_2) + m_io._Get(gm.SEQ, gi.SEQ.diIO_CST_LD_Clamp_BWD_2))
				{
					case (gd.SEQ.diIO_CST_LD_Clamp_FWD_2.On + gd.SEQ.diIO_CST_LD_Clamp_BWD_2.Off): pn_loader_clamp_2.BackColor = Color.Blue; break;
					case (gd.SEQ.diIO_CST_LD_Clamp_FWD_2.Off + gd.SEQ.diIO_CST_LD_Clamp_BWD_2.On): pn_loader_clamp_2.BackColor = Color.White; break;
					default: pn_loader_clamp_2.BackColor = Color.Yellow; break;
				}

				switch (m_io._Get(gm.SEQ, gi.SEQ.diIO_CST_LD_Clamp_Up_1) + m_io._Get(gm.SEQ, gi.SEQ.diIO_CST_LD_Clamp_Down_1) + m_io._Get(gm.SEQ, gi.SEQ.diIO_CST_LD_Clamp_Up_2) + m_io._Get(gm.SEQ, gi.SEQ.diIO_CST_LD_Clamp_Down_2))
				{
					case (gd.SEQ.diIO_CST_LD_Clamp_Up_1.On + gd.SEQ.diIO_CST_LD_Clamp_Down_1.Off + gd.SEQ.diIO_CST_LD_Clamp_Up_2.On + gd.SEQ.diIO_CST_LD_Clamp_Down_2.Off): lb_loader_up.On = true; lb_loader_down.On = false; break;
					case (gd.SEQ.diIO_CST_LD_Clamp_Up_1.Off + gd.SEQ.diIO_CST_LD_Clamp_Down_1.On + gd.SEQ.diIO_CST_LD_Clamp_Up_2.Off + gd.SEQ.diIO_CST_LD_Clamp_Down_2.On): lb_loader_up.On = false; lb_loader_down.On = true; break;
					default: lb_loader_up.On = false; lb_loader_down.On = false; break;
				}

				switch (m_io._Get(gm.SEQ, gi.SEQ.diIO_CST_UD_CV_Up) + m_io._Get(gm.SEQ, gi.SEQ.diIO_CST_UD_CV_Down))
				{
					case (gd.SEQ.diIO_CST_UD_CV_Up.On + gd.SEQ.diIO_CST_UD_CV_Down.Off): lb_unloader_up.On = true; lb_unloader_down.On = false; break;
					case (gd.SEQ.diIO_CST_UD_CV_Up.Off + gd.SEQ.diIO_CST_UD_CV_Down.On): lb_unloader_up.On = false; lb_unloader_down.On = true; break;
					default: lb_unloader_up.On = false; lb_unloader_down.On = false; break;
				}

				switch (m_io._Get(gm.SEQ, gi.SEQ.diIO_CST_UD_Stopper_Up) + m_io._Get(gm.SEQ, gi.SEQ.diIO_CST_UD_Stopper_Down))
				{
					case (gd.SEQ.diIO_CST_UD_Stopper_Up.On + gd.SEQ.diIO_CST_UD_Stopper_Down.Off): pn_unloader_stopper.BackColor = Color.Blue; break;
					case (gd.SEQ.diIO_CST_UD_Stopper_Up.Off + gd.SEQ.diIO_CST_UD_Stopper_Down.On): pn_unloader_stopper.BackColor = Color.White; break;
					default: pn_unloader_stopper.BackColor = Color.Yellow; break;
				}

				#endregion

				#region LD Picker
				pn_ld_picker_grip_1.BackColor = m_io._Equal(gm.SEQ, gi.SEQ.diIO_LD_Picker_Grip_1, gd.SEQ.diIO_LD_Picker_Grip_X.On) > 0 ? Color.Blue : Color.White;
				pn_ld_picker_grip_2.BackColor = m_io._Equal(gm.SEQ, gi.SEQ.diIO_LD_Picker_Grip_2, gd.SEQ.diIO_LD_Picker_Grip_X.On) > 0 ? Color.Blue : Color.White;
				pn_ld_picker_grip_3.BackColor = m_io._Equal(gm.SEQ, gi.SEQ.diIO_LD_Picker_Grip_3, gd.SEQ.diIO_LD_Picker_Grip_X.On) > 0 ? Color.Blue : Color.White;
				pn_ld_picker_grip_4.BackColor = m_io._Equal(gm.SEQ, gi.SEQ.diIO_LD_Picker_Grip_4, gd.SEQ.diIO_LD_Picker_Grip_X.On) > 0 ? Color.Blue : Color.White;
				#endregion

				#region Top Stage
				switch (m_io._Get(gm.SEQ, gi.SEQ.diIO_Top_Stage_Align_FWD_1) + m_io._Get(gm.SEQ, gi.SEQ.diIO_Top_Stage_Align_BWD_1))
				{
					case (gd.SEQ.diIO_Top_Stage_Align_FWD_1.On + gd.SEQ.diIO_Top_Stage_Align_BWD_1.Off): pn_top_stage_align1.BackColor = Color.Blue; break;
					case (gd.SEQ.diIO_Top_Stage_Align_FWD_1.Off + gd.SEQ.diIO_Top_Stage_Align_BWD_1.On): pn_top_stage_align1.BackColor = Color.White; break;
					default: pn_top_stage_align1.BackColor = Color.Yellow; break;
				}

				switch (m_io._Get(gm.SEQ, gi.SEQ.diIO_Top_Stage_Align_FWD_2) + m_io._Get(gm.SEQ, gi.SEQ.diIO_Top_Stage_Align_BWD_2))
				{
					case (gd.SEQ.diIO_Top_Stage_Align_FWD_2.On + gd.SEQ.diIO_Top_Stage_Align_BWD_2.Off): pn_top_stage_align2.BackColor = Color.Blue; break;
					case (gd.SEQ.diIO_Top_Stage_Align_FWD_2.Off + gd.SEQ.diIO_Top_Stage_Align_BWD_2.On): pn_top_stage_align2.BackColor = Color.White; break;
					default: pn_top_stage_align2.BackColor = Color.Yellow; break;
				}


				lb_top_stage_exist_1.On = m_io._Equal(gm.SEQ, gi.SEQ.diIO_Top_Stage_Mat_Detect_1, gd.SEQ.diIO_Top_Stage_Mat_Detect_X.On) > 0 ? true : false;
				lb_top_stage_exist_2.On = m_io._Equal(gm.SEQ, gi.SEQ.diIO_Top_Stage_Mat_Detect_2, gd.SEQ.diIO_Top_Stage_Mat_Detect_X.On) > 0 ? true : false;
				lb_top_stage_exist_3.On = m_io._Equal(gm.SEQ, gi.SEQ.diIO_Top_Stage_Mat_Detect_3, gd.SEQ.diIO_Top_Stage_Mat_Detect_X.On) > 0 ? true : false;
				lb_top_stage_exist_4.On = m_io._Equal(gm.SEQ, gi.SEQ.diIO_Top_Stage_Mat_Detect_4, gd.SEQ.diIO_Top_Stage_Mat_Detect_X.On) > 0 ? true : false;

				#endregion


				#region Bottom_Side Picker
				pn_bottom_side_picker_vacuum_1.BackColor = m_io._Equal(gm.SEQ, gi.SEQ.diIO_Bottom_Side_Picker_Vacuum_1, gd.SEQ.diIO_Bottom_Side_Picker_Vacuum_X.On) > 0 ? Color.Blue : Color.White;
				pn_bottom_side_picker_vacuum_2.BackColor = m_io._Equal(gm.SEQ, gi.SEQ.diIO_Bottom_Side_Picker_Vacuum_2, gd.SEQ.diIO_Bottom_Side_Picker_Vacuum_X.On) > 0 ? Color.Blue : Color.White;
				pn_bottom_side_picker_vacuum_3.BackColor = m_io._Equal(gm.SEQ, gi.SEQ.diIO_Bottom_Side_Picker_Vacuum_3, gd.SEQ.diIO_Bottom_Side_Picker_Vacuum_X.On) > 0 ? Color.Blue : Color.White;
				pn_bottom_side_picker_vacuum_4.BackColor = m_io._Equal(gm.SEQ, gi.SEQ.diIO_Bottom_Side_Picker_Vacuum_4, gd.SEQ.diIO_Bottom_Side_Picker_Vacuum_X.On) > 0 ? Color.Blue : Color.White;
				#endregion

				#region height Stage
				switch (m_io._Get(gm.SEQ, gi.SEQ.diIO_Height_Stage_Align_FWD_1) + m_io._Get(gm.SEQ, gi.SEQ.diIO_Height_Stage_Align_BWD_1))
				{
					case (gd.SEQ.diIO_Height_Stage_Align_FWD_1.On + gd.SEQ.diIO_Height_Stage_Align_BWD_1.Off): pn_height_stage_align1.BackColor = Color.Blue; break;
					case (gd.SEQ.diIO_Height_Stage_Align_FWD_1.Off + gd.SEQ.diIO_Height_Stage_Align_BWD_1.On): pn_height_stage_align1.BackColor = Color.White; break;
					default: pn_height_stage_align1.BackColor = Color.Yellow; break;
				}

				switch (m_io._Get(gm.SEQ, gi.SEQ.diIO_Height_Stage_Align_FWD_2) + m_io._Get(gm.SEQ, gi.SEQ.diIO_Height_Stage_Align_BWD_2))
				{
					case (gd.SEQ.diIO_Height_Stage_Align_FWD_2.On + gd.SEQ.diIO_Height_Stage_Align_BWD_2.Off): pn_height_stage_align2.BackColor = Color.Blue; break;
					case (gd.SEQ.diIO_Height_Stage_Align_FWD_2.Off + gd.SEQ.diIO_Height_Stage_Align_BWD_2.On): pn_height_stage_align2.BackColor = Color.White; break;
					default: pn_height_stage_align2.BackColor = Color.Yellow; break;
				}

				lb_height_stage_exist_1.On = m_io._Equal(gm.SEQ, gi.SEQ.diIO_Height_Stage_Mat_Detect_1, gd.SEQ.diIO_Height_Stage_Mat_Detect_X.On) > 0 ? true : false;
				lb_height_stage_exist_2.On = m_io._Equal(gm.SEQ, gi.SEQ.diIO_Height_Stage_Mat_Detect_2, gd.SEQ.diIO_Height_Stage_Mat_Detect_X.On) > 0 ? true : false;
				lb_height_stage_exist_3.On = m_io._Equal(gm.SEQ, gi.SEQ.diIO_Height_Stage_Mat_Detect_3, gd.SEQ.diIO_Height_Stage_Mat_Detect_X.On) > 0 ? true : false;
				lb_height_stage_exist_4.On = m_io._Equal(gm.SEQ, gi.SEQ.diIO_Height_Stage_Mat_Detect_4, gd.SEQ.diIO_Height_Stage_Mat_Detect_X.On) > 0 ? true : false;

				#endregion

				#region OKNG PICKER							
				//VACUUM
				pn_okng_picker_vacuum_1.BackColor = m_io._Equal(gm.SEQ, gi.SEQ.diIO_OK_NG_Picker_Vacuum_1, gd.SEQ.diIO_OK_NG_Picker_Vacuum_1.On) > 0 ? Color.Blue : Color.White;
				pn_okng_picker_vacuum_2.BackColor = m_io._Equal(gm.SEQ, gi.SEQ.diIO_OK_NG_Picker_Vacuum_2, gd.SEQ.diIO_OK_NG_Picker_Vacuum_2.On) > 0 ? Color.Blue : Color.White;
				pn_okng_picker_vacuum_3.BackColor = m_io._Equal(gm.SEQ, gi.SEQ.diIO_OK_NG_Picker_Vacuum_3, gd.SEQ.diIO_OK_NG_Picker_Vacuum_3.On) > 0 ? Color.Blue : Color.White;
				pn_okng_picker_vacuum_4.BackColor = m_io._Equal(gm.SEQ, gi.SEQ.diIO_OK_NG_Picker_Vacuum_4, gd.SEQ.diIO_OK_NG_Picker_Vacuum_4.On) > 0 ? Color.Blue : Color.White;

				//UP DOWN
				switch (m_io._Get(gm.SEQ, gi.SEQ.diIO_OK_NG_Picker_Up_1) + m_io._Get(gm.SEQ, gi.SEQ.diIO_OK_NG_Picker_Down_1))
				{
					case "OnOff":
						pn_okng_picker_updown_1.BackColor = Color.Blue;
						break;
					case "OffOn":
						pn_okng_picker_updown_1.BackColor = Color.White;
						break;
					case "OffOff":
						pn_okng_picker_updown_1.BackColor = Color.Red;
						break;
					case "OnOn":
						pn_okng_picker_updown_1.BackColor = Color.Yellow;
						break;
				}

				switch (m_io._Get(gm.SEQ, gi.SEQ.diIO_OK_NG_Picker_Up_2) + m_io._Get(gm.SEQ, gi.SEQ.diIO_OK_NG_Picker_Down_2))
				{
					case "OnOff":
						pn_okng_picker_updown_2.BackColor = Color.Blue;
						break;
					case "OffOn":
						pn_okng_picker_updown_2.BackColor = Color.White;
						break;
					case "OffOff":
						pn_okng_picker_updown_2.BackColor = Color.Red;
						break;
					case "OnOn":
						pn_okng_picker_updown_2.BackColor = Color.Yellow;
						break;
				}
				switch (m_io._Get(gm.SEQ, gi.SEQ.diIO_OK_NG_Picker_Up_3) + m_io._Get(gm.SEQ, gi.SEQ.diIO_OK_NG_Picker_Down_3))
				{
					case "OnOff":
						pn_okng_picker_updown_3.BackColor = Color.Blue;
						break;
					case "OffOn":
						pn_okng_picker_updown_3.BackColor = Color.White;
						break;
					case "OffOff":
						pn_okng_picker_updown_3.BackColor = Color.Red;
						break;
					case "OnOn":
						pn_okng_picker_updown_3.BackColor = Color.Yellow;
						break;
				}
				switch (m_io._Get(gm.SEQ, gi.SEQ.diIO_OK_NG_Picker_Up_4) + m_io._Get(gm.SEQ, gi.SEQ.diIO_OK_NG_Picker_Down_4))
				{
					case "OnOff":
						pn_okng_picker_updown_4.BackColor = Color.Blue;
						break;
					case "OffOn":
						pn_okng_picker_updown_4.BackColor = Color.White;
						break;
					case "OffOff":
						pn_okng_picker_updown_4.BackColor = Color.Red;
						break;
					case "OnOn":
						pn_okng_picker_updown_4.BackColor = Color.Yellow;
						break;
				}
				
				led_okng_picker_gap_up.On = m_io._Equal(gm.SEQ, gi.SEQ.diIO_OK_NG_Picker_Gap_Out, gd.SEQ.diIO_OK_NG_Picker_Gap_Out.On) > 0 ? true : false;
				led_okng_picker_gap_down.On = m_io._Equal(gm.SEQ, gi.SEQ.diIO_OK_NG_Picker_Gap_In, gd.SEQ.diIO_OK_NG_Picker_Gap_In.On) > 0 ? true : false;
				#endregion

				#region OK Buffer	
				lb_ok_buffer_exist_1.On = m_io._Equal(gm.SEQ, gi.SEQ.diIO_Buffer_Mat_Detect_1, gd.SEQ.diIO_Buffer_Mat_Detect_1.On) > 0 ? true : false;
				lb_ok_buffer_exist_2.On = m_io._Equal(gm.SEQ, gi.SEQ.diIO_Buffer_Mat_Detect_2, gd.SEQ.diIO_Buffer_Mat_Detect_2.On) > 0 ? true : false;
				lb_ok_buffer_exist_3.On = m_io._Equal(gm.SEQ, gi.SEQ.diIO_Buffer_Mat_Detect_3, gd.SEQ.diIO_Buffer_Mat_Detect_3.On) > 0 ? true : false;
				lb_ok_buffer_exist_4.On = m_io._Equal(gm.SEQ, gi.SEQ.diIO_Buffer_Mat_Detect_4, gd.SEQ.diIO_Buffer_Mat_Detect_4.On) > 0 ? true : false;
				#endregion


				#region Tray Transfer 	
				led_tray_transfer_up.On			= m_io._Equal(gm.SEQ, gi.SEQ.diIO_Tray_Transfer_Up, gd.SEQ.diIO_Tray_Transfer_Up.On) > 0 ? true : false;
				led_tray_transfer_down.On		= m_io._Equal(gm.SEQ, gi.SEQ.diIO_Tray_Transfer_Down, gd.SEQ.diIO_Tray_Transfer_Down.On) > 0 ? true : false;
				led_tray_transfer_load.On		= m_io._Equal(gm.SEQ, gi.SEQ.diIO_Tray_Transfer_Load, gd.SEQ.diIO_Tray_Transfer_Load.On) > 0 ? true : false;
				led_tray_transfer_unload.On		= m_io._Equal(gm.SEQ, gi.SEQ.diIO_Tray_Transfer_Unload, gd.SEQ.diIO_Tray_Transfer_Unload.On) > 0 ? true : false;

				pn_tray_transfer_vac.BackColor = m_io._Equal(gm.SEQ, gi.SEQ.diIO_Tray_Transfer_Vacuum, gd.SEQ.diIO_Tray_Transfer_Vacuum.On) > 0 ? Color.Blue : Color.White;
				#endregion

				#region UD TRAY
				if (m_io._Equal(gm.SEQ, gi.SEQ.diIO_Tray_Area_Detect, gd.SEQ.diIO_Tray_Area_Detect.On) > 0)
				{
					if (pn_tray_area.BackColor != Color.Red)
					{
						pn_tray_area.BackColor = Color.Red;
					}
				}
				else
				{
					if (pn_tray_area.BackColor != Color.Lime)
					{
						pn_tray_area.BackColor = Color.Lime;
					}
				}

				if (m_io._Equal(gm.SEQ, gi.SEQ.dMNG_Tray_UD_Loading_Exist, gd.SEQ.dMNG_Tray_UD_Loading_Exist.No) > 0)
				{
					if (grid_ud_tray.Visible == true) grid_ud_tray.Visible = false;
				}
				else
				{
					if (grid_ud_tray.Visible == false) grid_ud_tray.Visible = true;
				}

				xCommon.Update_CAN_Info(grid_ud_tray, gi.SEQ.lSCH_CAN_Info_Tray);
			
				lb_tray_complete.Text = m_io._Get(gm.SEQ, gi.SEQ.dMNG_Tray_UD_Completed);

				led_ud_tray_in_top.On = m_io._Equal(gm.SEQ, gi.SEQ.diIO_Tray_UD_Detect_In_Top, gd.SEQ.diIO_Tray_UD_Detect_In_Top.On) > 0 ? true : false;
				led_ud_tray_in_btm.On = m_io._Equal(gm.SEQ, gi.SEQ.diIO_Tray_UD_Detect_In_Bottom, gd.SEQ.diIO_Tray_UD_Detect_In_Bottom.On) > 0 ? true : false;
				led_ud_tray_align_top.On = m_io._Equal(gm.SEQ, gi.SEQ.diIO_Tray_UD_Detect_Align_Top, gd.SEQ.diIO_Tray_UD_Detect_Align_Top.On) > 0 ? true : false;
				led_ud_tray_align_btm.On = m_io._Equal(gm.SEQ, gi.SEQ.diIO_Tray_UD_Detect_Align_Bottom, gd.SEQ.diIO_Tray_UD_Detect_Align_Bottom.On) > 0 ? true : false;

				led_ud_tray_in.On = m_io._Equal(gm.SEQ, gi.SEQ.diIO_Tray_UD_Stage_InOut_In, gd.SEQ.diIO_Tray_UD_Stage_InOut_In.On) > 0 ? true : false;
				led_ud_tray_out.On = m_io._Equal(gm.SEQ, gi.SEQ.diIO_Tray_UD_Stage_InOut_Out, gd.SEQ.diIO_Tray_UD_Stage_InOut_Out.On) > 0 ? true : false;
				led_ud_tray_out_top.On = m_io._Equal(gm.SEQ, gi.SEQ.diIO_Tray_UD_Detect_Out_Top, gd.SEQ.diIO_Tray_UD_Detect_Out_Top.On) > 0 ? true : false;
				led_ud_tray_out_btm.On = m_io._Equal(gm.SEQ, gi.SEQ.diIO_Tray_UD_Detect_Out_Bottom, gd.SEQ.diIO_Tray_UD_Detect_Out_Bottom.On) > 0 ? true : false;

				switch (m_io._Get(gm.SEQ, gi.SEQ.diIO_Tray_UD_Loading_Align_In_1) + m_io._Get(gm.SEQ, gi.SEQ.diIO_Tray_UD_Loading_Align_Out_1))
				{
					case "OnOff":
						pn_tray_aling_in_1.BackColor = Color.Blue;
						break;
					case "OffOn":
						pn_tray_aling_in_1.BackColor = Color.White;
						break;
					case "OffOff":
						pn_tray_aling_in_1.BackColor = Color.Red;
						break;
					case "OnOn":
						pn_tray_aling_in_1.BackColor = Color.Yellow;
						break;
				}
				switch (m_io._Get(gm.SEQ, gi.SEQ.diIO_Tray_UD_Loading_Align_In_2) + m_io._Get(gm.SEQ, gi.SEQ.diIO_Tray_UD_Loading_Align_Out_2))
				{
					case "OnOff":
						pn_tray_aling_in_2.BackColor = Color.Blue;
						break;
					case "OffOn":
						pn_tray_aling_in_2.BackColor = Color.White;
						break;
					case "OffOff":
						pn_tray_aling_in_2.BackColor = Color.Red;
						break;
					case "OnOn":
						pn_tray_aling_in_2.BackColor = Color.Yellow;
						break;
				}

				switch (m_io._Get(gm.SEQ, gi.SEQ.diIO_Tray_UD_Stage_InOut_Out) + m_io._Get(gm.SEQ, gi.SEQ.diIO_Tray_UD_Stage_InOut_In))
				{
					case "OnOff":
						if (pn_ud_tray_stage_out.Visible == false)
						{
							pn_ud_tray_stage_out.Visible = true;
						}
						if (pn_ud_tray_stage_in.Visible == true)
						{
							pn_ud_tray_stage_in.Visible = false;
						}
						break;
					case "OffOn":
						if (pn_ud_tray_stage_out.Visible == true)
						{
							pn_ud_tray_stage_out.Visible = false;
						}
						if (pn_ud_tray_stage_in.Visible == false)
						{
							pn_ud_tray_stage_in.Visible = true;
						}
						break;
				}

				lb_ud_count_tray.Text = string.Format("{0}", m_io._Get(gm.SEQ, gi.SEQ.aMNG_Tray_UD_Unload_Complete_Tray_Count));

				#endregion

				#region LD TRAY		
				lb_tray_exist.Text = m_io._Get(gm.SEQ, gi.SEQ.dMNG_Tray_LD_Exist);

				if (m_io._Equal(gm.SEQ, gi.SEQ.diIO_Tray_LD_Detect_In_Top, gd.SEQ.diIO_Tray_LD_Detect_In_Top.On) > 0 &&
				   m_io._Equal(gm.SEQ, gi.SEQ.dMNG_Tray_LD_Exist, gd.SEQ.dMNG_Tray_LD_Exist.Yes) > 0)
				{
					led_ld_tray_in_top.On = true;
					if (grid_ld_tray.Visible == false)
					{
						grid_ld_tray.Visible = true;
					}
				}
				else
				{
					led_ld_tray_in_top.On = false;
					if (grid_ld_tray.Visible == true)
					{
						grid_ld_tray.Visible = false;
					}
				}

				led_ld_tray_in_top.On = m_io._Equal(gm.SEQ, gi.SEQ.diIO_Tray_LD_Detect_In_Top, gd.SEQ.diIO_Tray_LD_Detect_In_Top.On) > 0 ? true : false;
				led_ld_tray_in_btm.On = m_io._Equal(gm.SEQ, gi.SEQ.diIO_Tray_LD_Detect_In_Bottom, gd.SEQ.diIO_Tray_LD_Detect_In_Bottom.On) > 0 ? true : false;

				led_ld_tray_in.On = m_io._Equal(gm.SEQ, gi.SEQ.diIO_Tray_LD_Stage_InOut_In, gd.SEQ.diIO_Tray_LD_Stage_InOut_In.On) > 0 ? true : false;
				led_ld_tray_out.On = m_io._Equal(gm.SEQ, gi.SEQ.diIO_Tray_LD_Stage_InOut_Out, gd.SEQ.diIO_Tray_LD_Stage_InOut_Out.On) > 0 ? true : false;
				led_ld_tray_out_top.On = m_io._Equal(gm.SEQ, gi.SEQ.diIO_Tray_LD_Detect_Out_Top, gd.SEQ.diIO_Tray_LD_Detect_Out_Top.On) > 0 ? true : false;
				led_ld_tray_out_btm.On = m_io._Equal(gm.SEQ, gi.SEQ.diIO_Tray_LD_Detect_Out_Bottom, gd.SEQ.diIO_Tray_LD_Detect_Out_Bottom.On) > 0 ? true : false;

				switch (m_io._Get(gm.SEQ, gi.SEQ.diIO_Tray_LD_Stage_InOut_Out) + m_io._Get(gm.SEQ, gi.SEQ.diIO_Tray_LD_Stage_InOut_In))
				{
					case "OnOff":
						if (pn_ld_tray_stage_out.Visible == false)
						{
							pn_ld_tray_stage_out.Visible = true;
						}
						if (pn_ld_tray_stage_in.Visible == true)
						{
							pn_ld_tray_stage_in.Visible = false;
						}
						break;

					case "OffOn":
						if (pn_ld_tray_stage_out.Visible == true)
						{
							pn_ld_tray_stage_out.Visible = false;
							pn_ld_tray_stage_in.Visible = true;
						}
						if (pn_ld_tray_stage_in.Visible == false)
						{
							pn_ld_tray_stage_in.Visible = true;
						}
						break;
				}
				#endregion

			}
			catch (Exception ex)
			{
				tmr_update.Enabled = false;

				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_DB_Sync.tmr_update_Tick() Fail");
			}
		}

        private void	grid_event_click(object sender, SourceGrid2.PositionEventArgs e)
        {
			try
			{
				Grid pcontrol = (Grid)sender;
				if (pcontrol.Name.IndexOf("grid_ld_picker") >= 0)					m_popup_4x1._Show(gi.SEQ.lSCH_CAN_Info_LD_Picker);
				else if (pcontrol.Name.IndexOf("grid_top_stage") >= 0)				m_popup_4x2._Show(gi.SEQ.lSCH_CAN_Info_Top_Stage);
				else if (pcontrol.Name.IndexOf("grid_bottom_side_picker") >= 0)		m_popup_4x2._Show(gi.SEQ.lSCH_CAN_Info_Bottom_Side_Picker);
				else if (pcontrol.Name.IndexOf("grid_height_stage") >= 0)			m_popup_4x2._Show(gi.SEQ.lSCH_CAN_Info_Height_Stage);
				else if (pcontrol.Name.IndexOf("grid_okng_picker") >= 0)			m_popup_4x2._Show(gi.SEQ.lSCH_CAN_Info_OK_NG_Picker);
				else if (pcontrol.Name.IndexOf("grid_ok_buffer") >= 0)				m_popup_4x2._Show(gi.SEQ.lSCH_CAN_Info_OK_Buffer);
				else if (pcontrol.Name.IndexOf("grid_loader") >= 0)					m_popup_12x8._Show(gi.SEQ.lSCH_CAN_Info_Loader);
				else if (pcontrol.Name.IndexOf("grid_ud_tray") >= 0)				m_popup_9x6._Show(gi.SEQ.lSCH_CAN_Info_Tray);

				else throw new Exception(string.Format("Control Name : {0}\nSyntax error", pcontrol.Name));
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_DB_Sync.grid_event_click() Fail");
			}
		}

        private void	btn_db_all_delete_Click(object sender, EventArgs e)
        {
			try
			{
				xPart_Message_Select xselect = new xPart_Message_Select();
				if (xselect._Show("모든 'DB 정보'를 삭제하시겠습니까?\n삭제 한 정보를 되돌릴 수 없습니다!!", "No,Yes") == "Yes")
				{
					m_io._Set_List_Clear(gm.SEQ, gi.SEQ.lSCH_CAN_Info_LD_Picker,			xDefine.cDB_CAN_INFO_CLEAR);
					m_io._Set_List_Clear(gm.SEQ, gi.SEQ.lSCH_CAN_Info_Top_Stage,			xDefine.cDB_CAN_INFO_CLEAR);
					m_io._Set_List_Clear(gm.SEQ, gi.SEQ.lSCH_CAN_Info_Bottom_Side_Picker,	xDefine.cDB_CAN_INFO_CLEAR);
					m_io._Set_List_Clear(gm.SEQ, gi.SEQ.lSCH_CAN_Info_Height_Stage,			xDefine.cDB_CAN_INFO_CLEAR);
					m_io._Set_List_Clear(gm.SEQ, gi.SEQ.lSCH_CAN_Info_OK_NG_Picker,			xDefine.cDB_CAN_INFO_CLEAR);
					m_io._Set_List_Clear(gm.SEQ, gi.SEQ.lSCH_CAN_Info_OK_Buffer,			xDefine.cDB_CAN_INFO_CLEAR);
					m_io._Set_List_Clear(gm.SEQ, gi.SEQ.lSCH_CAN_Info_Loader,				xDefine.cDB_CAN_INFO_CLEAR);
					m_io._Set_List_Clear(gm.SEQ, gi.SEQ.lSCH_CAN_Info_Tray,					xDefine.cDB_CAN_INFO_CLEAR);				
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_DB_Sync.btn_db_all_delete_Click() Fail");
			}
		}

		private int		DB_Move(string strIO_Name_Source, string strIO_Name_Target, bool bSelect_Message_Show = false)
		{
			try
			{
				if (bSelect_Message_Show == true)
				{
					if (User_Confirm() < 0) return -1;
				}

				List<string> ltcan_info_source = m_io._Get_List(gm.SEQ, strIO_Name_Source);
				List<string> ltcan_info_target = m_io._Get_List(gm.SEQ, strIO_Name_Target);

				if ((ltcan_info_source.Count * 2) == ltcan_info_target.Count)
				{
					for (int nindex = 0; nindex < xDefine.cCAN_HANDLING_COUNT_IN; nindex++)
					{
						ltcan_info_source.Add(xDefine.cDB_CAN_JUDGE_OK);
					}
				}
				else if (ltcan_info_source.Count == (ltcan_info_target.Count * 2))
				{
					ltcan_info_source.RemoveRange(ltcan_info_target.Count, ltcan_info_target.Count);
				}

				m_io._Set_List(gm.SEQ, strIO_Name_Target, ltcan_info_source);
				m_io._Set_List_Clear(gm.SEQ, strIO_Name_Source, xDefine.cDB_CAN_ID_NOT_EXIST);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_DB_Sync.DB_Move({0}, {1}, {2}) Fail", strIO_Name_Source, strIO_Name_Target, bSelect_Message_Show);
				return -1;
			}
			return 1;
		}

		private int		User_Confirm()
		{
			try
			{
				xPart_Message_Select xselect = new xPart_Message_Select();
				if (xselect._Show("DB(데이터) 이동'을 하시겠습니까?\n실물 과 DB 정보를 확인해 주세요!\n클릭 시 즉시 이동합니다.", "No,Yes") != "Yes")
				{
					return -1;
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_DB_Sync.User_Confirm() Fail");
				return -1;
			}
			return 1;
		}


		private void pic_ldpicker_to_topstage_Click(object sender, EventArgs e)
        {
			try
			{
				DB_Move(gi.SEQ.lSCH_CAN_Info_LD_Picker, gi.SEQ.lSCH_CAN_Info_Top_Stage, true);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_DB_Sync.pic_ldpicker_to_topstage_Click() Fail");
			}
		}

        private void pic_topstage_to_ldpicker_Click(object sender, EventArgs e)
        {
			try
			{
				DB_Move(gi.SEQ.lSCH_CAN_Info_Top_Stage, gi.SEQ.lSCH_CAN_Info_LD_Picker, true);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_DB_Sync.pic_topstage_to_ldpicker_Click() Fail");
			}
		}

        private void pic_topstage_to_sidebottompicker_Click(object sender, EventArgs e)
        {
			try
			{
				DB_Move(gi.SEQ.lSCH_CAN_Info_Top_Stage, gi.SEQ.lSCH_CAN_Info_Bottom_Side_Picker, true);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_DB_Sync.pic_topstage_to_sidebottompicker_Click() Fail");
			}
		}

        private void pic_sidebottompicker_to_topstage_Click(object sender, EventArgs e)
        {
			try
			{
				DB_Move(gi.SEQ.lSCH_CAN_Info_Bottom_Side_Picker, gi.SEQ.lSCH_CAN_Info_Top_Stage, true);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_DB_Sync.pic_sidebottompicker_to_topstage_Click() Fail");
			}
		}

        private void pic_sidebottompicker_to_heightstage_Click(object sender, EventArgs e)
        {
			try
			{
				DB_Move(gi.SEQ.lSCH_CAN_Info_Bottom_Side_Picker, gi.SEQ.lSCH_CAN_Info_Height_Stage, true);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_DB_Sync.pic_sidebottompicker_to_heightstage_Click() Fail");
			}
		}

        private void pic_heightstage_to_sidebottompicker_Click(object sender, EventArgs e)
        {
			try
			{
				DB_Move(gi.SEQ.lSCH_CAN_Info_Height_Stage, gi.SEQ.lSCH_CAN_Info_Bottom_Side_Picker, true);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_DB_Sync.pic_heightstage_to_sidebottompicker_Click() Fail");
			}
		}

        private void pic_heightstage_to_okngpicker_Click(object sender, EventArgs e)
        {
			try
			{
				DB_Move(gi.SEQ.lSCH_CAN_Info_Height_Stage, gi.SEQ.lSCH_CAN_Info_OK_NG_Picker, true);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_DB_Sync.pic_heightstage_to_okngpicker_Click() Fail");
			}
		}

        private void pic_okngpicker_to_heightstage_Click(object sender, EventArgs e)
        {
			try
			{
				DB_Move(gi.SEQ.lSCH_CAN_Info_OK_NG_Picker, gi.SEQ.lSCH_CAN_Info_Height_Stage, true);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_DB_Sync.pic_okngpicker_to_heightstage_Click() Fail");
			}
		}

        private void pic_okbuffer_to_okngpicker_Click(object sender, EventArgs e)
        {
			try
			{
				DB_Move(gi.SEQ.lSCH_CAN_Info_OK_Buffer, gi.SEQ.lSCH_CAN_Info_OK_NG_Picker, true);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_DB_Sync.pic_okbuffer_to_okngpicker_Click() Fail");
			}
		}

        private void pic_okngpicker_to_okbuffer__Click(object sender, EventArgs e)
        {
			try
			{
				DB_Move(gi.SEQ.lSCH_CAN_Info_OK_NG_Picker, gi.SEQ.lSCH_CAN_Info_OK_Buffer, true);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_DB_Sync.pic_okngpicker_to_okbuffer__Click() Fail");
			}
		}
    }
}
