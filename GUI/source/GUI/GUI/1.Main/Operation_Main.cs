using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;
using System.IO;
using System.Text;
using EF.GUI.Utility;
using EF.Factory;
using EF.Part;
using EF.Utility;
using IO_INFO;



namespace GUI
{
	public partial class Operation_Main : iGUI
	{
		private const string cFORMAT_FILE_PATH = "{0}{1}.rcp";
		private const string cFILE_DATA_SPLIT_CHAR = "@";


        public enum teINSPECTION_MODULE
        {
            OPENING_RADIUSA = 0,
			OPENING_RADIUSB,
			TELECENTRIC,
			TD_LINE_SCAN,
			FINAL,
		}

        private iIO m_io								= null;
		private iCommon_Log m_log						= null;
		
		private xUtility_Path m_xpath = new xUtility_Path();
		private xUtility_Split m_xsplit = new xUtility_Split();
		private xUtility_IniFile m_xini_file = new xUtility_IniFile();

		private Dictionary<string, xGU_Button_Seq_Status> m_dtxgu_button_seq = new Dictionary<string, xGU_Button_Seq_Status>();


		private Mutex m_mutex_reason																= null;
		private List<teINSPECTION_MODULE> m_ltinspection_module = new List<teINSPECTION_MODULE>();
		private List<int> m_ltsection_no = new List<int>();
		private Dictionary<teINSPECTION_MODULE, List<string>> m_dtinspection_module_to_read_io = new Dictionary<teINSPECTION_MODULE, List<string>>();

		private List<string> m_ltreason_name = new List<string>();
		private Dictionary<string, int> m_dtreason_name_to_row_no = new Dictionary<string, int>();
		private Dictionary<teINSPECTION_MODULE, List<string>> m_dtinspection_module_to_reason_name = new Dictionary<teINSPECTION_MODULE, List<string>>();
		private string m_strpath_file_reason_register = "", m_strpath_file_reason_priority = "";

		private Popup_TACT m_popup_main_tact = new Popup_TACT();

		private string m_strlot_operation_mode_change = "";
		private string m_strfolder_recipe = "";

		private Point m_pt_ins_stagea = new Point(0, 0);
		private Point m_pt_ins_stageb = new Point(0, 0);
		
		//private int m_nmotor_angle_unload = 0;
		//private int m_nmotor_angle_cst_unloading = 0, m_nmotor_angle_ng = 0;

		public Operation_Main()
		{
			InitializeComponent();
		}

		private void	Operation_Main_Load(object sender, EventArgs e)
		{
			m_log = m_factory._Get_Handle_Common_Log("gui_exception");

			try
			{
				if (m_ltoption.Count != 2) throw new Exception(string.Format("Option Count[{0}] != 2", m_ltoption.Count));
				m_xpath._Make_Path(m_ltoption[0].Trim(), out m_strpath_file_reason_register);
				m_xpath._Make_Path(m_ltoption[1].Trim(), out m_strpath_file_reason_priority);
				tmr_reason.Enabled = true;

				string strpath_seq_root;
				m_factory._Get_Handle_Module()._Get_Info(gm.SEQ, out strpath_seq_root);
				m_strfolder_recipe = string.Format("{0}\\recipe\\", strpath_seq_root).Replace("\\\\", "\\");

				xCommon.Set_Start(m_factory);
				
				m_io = m_factory._Get_Handle_IO();

				m_popup_main_tact.Set_Start(m_factory);

				#region Animation Variable Setting
				
				m_pt_ins_stagea = pn_ins_stagea.Location;
				m_pt_ins_stageb = pn_ins_stageb.Location;				

				#endregion

				#region SYSTEM
				xCommon.Make_GU_Button(this, gi.SEQ.dLOT_Cycle_Stop, btn_cycle_stop, 500);

				xGU_Button_Seq_Status xgu_button_system_ready = new xGU_Button_Seq_Status();
				xgu_button_system_ready._Run_Before_Set_Mode(m_io, string.Format("{0}+{1}", gm.SEQ, gi.SEQ.dCTL_Mode_Mode), gd.SEQ.dCTL_Mode_Mode.Ready);
				xgu_button_system_ready._Set_Start(this, m_io, string.Format("{0}+{1}", gm.SEQ, gi.SEQ.dCTL_Mode_Status), btn_system_auto, 100, Color.White, Color.Red, gd.SEQ.dCTL_Mode_Status.Run, gd.SEQ.dCTL_Mode_Status.Abort, "자동", "자동-중지", "시스템 모드를 자동으로 변경하시겠습니까?");

				xGU_Button_Seq_Status xgu_button_system_maint = new xGU_Button_Seq_Status();
				xgu_button_system_maint._Run_Before_Set_Mode(m_io, string.Format("{0}+{1}", gm.SEQ, gi.SEQ.dCTL_Mode_Mode), gd.SEQ.dCTL_Mode_Mode.Maint);
				xgu_button_system_maint._Set_Start(this, m_io, string.Format("{0}+{1}", gm.SEQ, gi.SEQ.dCTL_Mode_Status), btn_system_maint, 100, Color.White, Color.Red, gd.SEQ.dCTL_Mode_Status.Run, gd.SEQ.dCTL_Mode_Status.Abort, "수동", "자동-중지", "시스템 모드를 수동으로 변경하시겠습니까?");

				#endregion

				

			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_Main.Operation_Maint_LD_Load() Fail");
			}
		}

		private void	Operation_Main_VisibleChanged(object sender, EventArgs e)
		{
			try
			{
				tmr_update.Enabled		= this.Visible;
				tmr_image_motor.Enabled = this.Visible;

				if (this.Visible != true)
				{
					m_io._Set(gi.me.dPopup_Setting_All, gd.me.dPopup_Setting_All.Hide);
					m_io._Set(gi.me.dPopup_Cylinder_Cycle, gd.me.dPopup_Cylinder_Cycle.Hide);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_Main.Operation_Maint_LD_VisibleChanged() Fail");
			}
		}
		
		public void		OnObserver(bool bList_IO, string strModule, string strName, string strValue, List<string> ltValue, DateTime dtEvent_Date_Time)
		{
			try
			{
		
				
			}
            catch (Exception ex)
			{
			

				xUtility_Ex_Console_And_Log._Write(m_log, ex, "[GUI]Operation_Main.OnObserver({0}, {1}, {2}, {3}, {4}, {5}) Fail", bList_IO, strModule, strName, strValue, ltValue.Count, dtEvent_Date_Time.ToString());
			}
		}

		private void	btn_setting_Click(object sender, EventArgs e)
		{
			try
			{
				m_io._Set(gi.me.dPopup_Setting_All, gd.me.dPopup_Setting_All.Show);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_Main.btn_setting_Click() Fail");
			}
		}

		private void	btn_popup_tact_Click(object sender, EventArgs e)
		{
			try
			{
				if (m_popup_main_tact.Visible != true)
				{
					m_popup_main_tact.Show();
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_Main.btn_tact_time_Click() Fail");
			}
		}

		private void	btn_cylinder_Click(object sender, EventArgs e)
		{
			try
			{
				m_io._Set(gi.me.dPopup_Cylinder_Cycle, gd.me.dPopup_Cylinder_Cycle.Show);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_Main.btn_cylinder_Click() Fail");
			}
		}     

		private void	btn_lot_start_Click(object sender, EventArgs e)
		{
			try
			{
				xPart_Message_Select xpart = new xPart_Message_Select();
				if (xpart._Show("LOT 운영 모드를 '시작' 변경하시겠습니까?", "No,Yes") == "Yes")
				{
					m_io._Set(gm.SEQ, gi.SEQ.dLOT_Cycle_Stop, gd.SEQ.dLOT_Cycle_Stop.No);

					m_io._Set(gm.SEQ, gi.SEQ.sLOT_Yield_Total_SUM, "0");
					m_io._Set(gm.SEQ, gi.SEQ.sLOT_Yield_Total_OK, "0");
					m_io._Set(gm.SEQ, gi.SEQ.sLOT_Yield_Total_NG, "0");
					m_io._Set(gm.SEQ, gi.SEQ.sLOT_Yield, "0.00");
					m_io._Set(gm.SEQ, gi.SEQ.aSCH_PPM, "0");

					m_io._Set_List_Clear(gm.SEQ, gi.SEQ.lINS_Reason_Count_Opening_RadiusA, "0");
					m_io._Set_List_Clear(gm.SEQ, gi.SEQ.lINS_Reason_Count_Opening_RadiusB, "0");
					m_io._Set_List_Clear(gm.SEQ, gi.SEQ.lINS_Reason_Count_Telecentric, "0");
					m_io._Set_List_Clear(gm.SEQ, gi.SEQ.lINS_Reason_Count_3D_Line_Scan, "0");
					m_io._Set_List_Clear(gm.SEQ, gi.SEQ.lINS_Reason_Count_Final, "0");

					m_io._Set(gm.SEQ, gi.SEQ.dLOT_Control, gd.SEQ.dLOT_Control.Start);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_Main.btn_lot_start_Click() Fail");
			}
		}

		private void	btn_lot_end_Click(object sender, EventArgs e)
		{
			try
			{
				xPart_Message_Select xpart = new xPart_Message_Select();
				if (xpart._Show("LOT 운영 모드를 '종료' 변경하시겠습니까?", "No,Yes") == "Yes")
				{
					m_io._Set(gm.SEQ, gi.SEQ.dLOT_Control, gd.SEQ.dLOT_Control.End);
					m_io._Set(gm.SEQ, gi.SEQ.dLOT_Cycle_Stop, gd.SEQ.dLOT_Cycle_Stop.No);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_Main.btn_lot_end_Click() Fail");
			}
		}

		private void	btn_lot_pause_Click(object sender, EventArgs e)
		{
			try
			{
				m_io._Set(gm.SEQ, gi.SEQ.dLOT_Control, gd.SEQ.dLOT_Control.Pause);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_Main.btn_pause_Click() Fail");
			}
		}

		private void	btn_lot_resume_Click(object sender, EventArgs e)
		{
			try
			{
				xPart_Message_Select xpart = new xPart_Message_Select();
				if (xpart._Show("LOT 운영 모드를 '재 시작' 변경하시겠습니까?", "No,Yes") == "Yes")
				{
					m_strlot_operation_mode_change = gd.SEQ.dLOT_Control.Resume;

					if (m_io._Equal(gm.SEQ, gi.SEQ.dSYS_Mode, gd.SEQ.dSYS_Mode.Auto) > 0 &&
						m_io._Equal(gm.SEQ, gi.SEQ.dCTL_Mode_EQP_Initialize_OK, gd.SEQ.dCTL_Mode_EQP_Initialize_OK.No) > 0 &&
						xCommon.Check_Status_Run(gi.SEQ.dCTL_Mode_Status, gi.SEQ.dCTL_Mode_Mode, gd.SEQ.dCTL_Mode_Mode.Ready) < 0)
					{
						xCommon.SEQ_Run(gi.SEQ.dCTL_Mode_Status, gi.SEQ.dCTL_Mode_Mode, gd.SEQ.dCTL_Mode_Mode.Ready);

						tmr_lot_operation_mode_change.Enabled = true;
					}
					else m_io._Set(gm.SEQ, gi.SEQ.dLOT_Control, m_strlot_operation_mode_change);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_Main.btn_lot_resume_Click() Fail");
			}
		}

		private void	btn_lotend_Click(object sender, EventArgs e)
		{
			try
			{
				xPart_Message_Select xpart = new xPart_Message_Select();
				if (xpart._Show("LOT 운영 모드를 'LOT 종료' 변경하시겠습니까?", "No,Yes") == "Yes")
				{
					m_strlot_operation_mode_change = gd.SEQ.dLOT_Control.LotEnd;

					m_io._Set(gm.SEQ, gi.SEQ.dLOT_Cycle_Stop, gd.SEQ.dLOT_Cycle_Stop.Yes);


					if (m_io._Equal(gm.SEQ, gi.SEQ.dSYS_Mode, gd.SEQ.dSYS_Mode.Auto) > 0 &&
						m_io._Equal(gm.SEQ, gi.SEQ.dCTL_Mode_EQP_Initialize_OK, gd.SEQ.dCTL_Mode_EQP_Initialize_OK.No) > 0 &&
						xCommon.Check_Status_Run(gi.SEQ.dCTL_Mode_Status, gi.SEQ.dCTL_Mode_Mode, gd.SEQ.dCTL_Mode_Mode.Ready) < 0)
					{
						xCommon.SEQ_Run(gi.SEQ.dCTL_Mode_Status, gi.SEQ.dCTL_Mode_Mode, gd.SEQ.dCTL_Mode_Mode.Ready);

						tmr_lot_operation_mode_change.Enabled = true;
					}
					else m_io._Set(gm.SEQ, gi.SEQ.dLOT_Control, m_strlot_operation_mode_change);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_Main.btn_lot_lotend_Click() Fail");
			}
		}

		private void	btn_yield_reset_Click(object sender, EventArgs e)
		{
			xPart_Message_Select xpart = new xPart_Message_Select();
			if (xpart._Show("데이타를 초기화 하시겠습니까?", "No,Yes", "확인") == "No") return;

			m_io._Set(gm.SEQ, gi.SEQ.sLOT_Yield_Total_SUM, "0");
			m_io._Set(gm.SEQ, gi.SEQ.sLOT_Yield_Total_OK, "0");
			m_io._Set(gm.SEQ, gi.SEQ.sLOT_Yield_Total_NG, "0");
			m_io._Set(gm.SEQ, gi.SEQ.sLOT_Yield, "0.00");

			m_io._Set_List_Clear(gm.SEQ, gi.SEQ.lINS_Reason_Count_Opening_RadiusA, "0");
			m_io._Set_List_Clear(gm.SEQ, gi.SEQ.lINS_Reason_Count_Opening_RadiusB, "0");
			m_io._Set_List_Clear(gm.SEQ, gi.SEQ.lINS_Reason_Count_Telecentric, "0");
			m_io._Set_List_Clear(gm.SEQ, gi.SEQ.lINS_Reason_Count_3D_Line_Scan, "0");
			m_io._Set_List_Clear(gm.SEQ, gi.SEQ.lINS_Reason_Count_Final, "0");

		}

        private void	btn_system_operation_mode_Click(object sender, EventArgs e)
        {
			try
			{
				List<string> ltrecipe = new List<String>();
				string strvalue;

				ltrecipe.Add("양산");
				ltrecipe.Add("공가동");
				ltrecipe.Add("메뉴얼");
			
				xPart_Digital xpart_digital = new xPart_Digital();
				if (xpart_digital._Show("운영 모드 설정", ltrecipe, ltrecipe[0], out strvalue) == xPart_Digital.teRESULT.OK)
				{
					switch (strvalue)
					{
						case "양산":	m_io._Set(gm.SEQ, gi.SEQ.dSYS_Operation_Mode,	gd.SEQ.dSYS_Operation_Mode.Normal);	break;
						case "공가동":	m_io._Set(gm.SEQ, gi.SEQ.dSYS_Operation_Mode,	gd.SEQ.dSYS_Operation_Mode.DryRun);	break;
						case "메뉴얼":	m_io._Set(gm.SEQ, gi.SEQ.dSYS_Operation_Mode,	gd.SEQ.dSYS_Operation_Mode.Manual); break;
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_Main.btn_system_operation_mode_Click() Fail");
			}

		}

        private void	btn_lot_info_recipe_Click(object sender, EventArgs e)
        {
			string strvalue;
			List<string> ltrecipe = new List<string>();
			DirectoryInfo di = new DirectoryInfo(m_strfolder_recipe);
			foreach (FileInfo fi in di.GetFiles())
			{
				if (fi.Extension.Equals(".rcp", StringComparison.CurrentCultureIgnoreCase) == true) ltrecipe.Add(fi.Name.Substring(0, fi.Name.Length - 4));
			}

			xPart_Digital xpart_modle = new xPart_Digital();
			if (xpart_modle._Show("모델 선택", ltrecipe, ltrecipe[0], out strvalue) == xPart_Digital.teRESULT.OK)
			{
				m_io._Set(gm.SEQ, gi.SEQ.sLOT_Recipe, strvalue);
			}
		}




		private void	tmr_lot_operation_mode_change_Tick(object sender, EventArgs e)
		{
			try
			{
				string strstatus = m_io._Get(gm.SEQ, gi.SEQ.dCTL_Mode_Status);
				if (strstatus == gd.SEQ.dCTL_Mode_Status.Idle)
				{
					tmr_lot_operation_mode_change.Enabled = false;

					m_io._Set(gm.SEQ, gi.SEQ.dCTL_Mode_Popup_Show, gd.SEQ.dCTL_Mode_Popup_Show.Hide);
					m_io._Set(gm.SEQ, gi.SEQ.dLOT_Control, m_strlot_operation_mode_change);
				}
				else if (strstatus == gd.SEQ.dCTL_Mode_Status.Aborted) tmr_lot_operation_mode_change.Enabled = false;
			}
			catch (Exception ex)
			{
				tmr_lot_operation_mode_change.Enabled = false;

				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_Main.tmr_lot_operation_mode_change_Tick() Fail");
			}
		}
       
        private void	tmr_reason_Tick(object sender, EventArgs e)
        {
			try
			{
				if (m_ltinspection_module.Count == 0)
				{
					m_mutex_reason = new Mutex(false, "MUTEX_TITLE_REASON");

					m_ltinspection_module.Add(teINSPECTION_MODULE.OPENING_RADIUSA); m_ltsection_no.Add(-1);
					m_ltinspection_module.Add(teINSPECTION_MODULE.OPENING_RADIUSB); m_ltsection_no.Add(-1);
					m_ltinspection_module.Add(teINSPECTION_MODULE.TELECENTRIC); m_ltsection_no.Add(-1);
					m_ltinspection_module.Add(teINSPECTION_MODULE.TD_LINE_SCAN); m_ltsection_no.Add(-1);
					
					m_dtinspection_module_to_read_io[teINSPECTION_MODULE.OPENING_RADIUSA] = new List<string> { gi.SEQ.lINS_Reason_Count_Opening_RadiusA };
					m_dtinspection_module_to_read_io[teINSPECTION_MODULE.OPENING_RADIUSB] = new List<string> { gi.SEQ.lINS_Reason_Count_Opening_RadiusB };
					m_dtinspection_module_to_read_io[teINSPECTION_MODULE.TELECENTRIC]	  = new List<string> { gi.SEQ.lINS_Reason_Count_Telecentric };
					m_dtinspection_module_to_read_io[teINSPECTION_MODULE.TD_LINE_SCAN]	  = new List<string> { gi.SEQ.lINS_Reason_Count_3D_Line_Scan };
					m_dtinspection_module_to_read_io[teINSPECTION_MODULE.FINAL]			  = new List<string> { gi.SEQ.lINS_Reason_Count_Final };

					File_Read_Reason_Register();
					File_Read_Reason_Priority();
				}

				if (m_io._Equal(gi.me.dGUI_REA_Change_Event_Register, gd.me.dGUI_REA_Change_Event_Register.Yes) > 0)
				{
					m_mutex_reason.WaitOne();
					File_Read_Reason_Register();
					m_mutex_reason.ReleaseMutex();
				}
				if (m_io._Equal(gi.me.dGUI_REA_Change_Event_Priority, gd.me.dGUI_REA_Change_Event_Priority.Yes) > 0)
				{
					m_mutex_reason.WaitOne();
					File_Read_Reason_Priority();
					m_mutex_reason.ReleaseMutex();
				}

				grid_yield._grid_redraw(false);

				int ncol = -1, nrow, nindex;
				List<string> ltio_value, ltreason_name;
				foreach (KeyValuePair<teINSPECTION_MODULE, List<string>> key_value in m_dtinspection_module_to_read_io)
				{
					ltreason_name = m_dtinspection_module_to_reason_name[key_value.Key];
					foreach (string strio in key_value.Value)
					{
						ncol += 2;
						ltio_value = m_io._Get_List(gm.SEQ, strio);
						for (nindex = 0; nindex < ltreason_name.Count; nindex++)
						{
							nrow = m_dtreason_name_to_row_no[ltreason_name[nindex]];
							grid_yield._set_cell_text(nrow, ncol, ltio_value[nindex]);
						}
						grid_yield._set_cell_text(grid_yield._Count_Row - 1, ncol, ltio_value[ltio_value.Count - 1]);
					}
				}

				ncol = -1;
				int ntotal;
				string strget;
				foreach (KeyValuePair<teINSPECTION_MODULE, List<string>> key_value in m_dtinspection_module_to_read_io)
				{
					foreach (string strio in key_value.Value)
					{
						ncol += 2;
						ntotal = 0;
						for (nrow = 3; nrow < grid_yield._Count_Row; nrow++)
						{
							strget = grid_yield._get_cell_text(nrow, ncol);
							if (string.IsNullOrWhiteSpace(strget) != true) ntotal += int.Parse(strget);
						}
						grid_yield._set_cell_text(2, ncol, ntotal.ToString());

						for (nrow = 3; nrow < grid_yield._Count_Row; nrow++)
						{
							strget = grid_yield._get_cell_text(nrow, ncol);
							if (string.IsNullOrWhiteSpace(strget) == true)
							{
								continue;
							}
							if (ntotal > 0) grid_yield._set_cell_text(nrow, ncol + 1, string.Format("{0:F1}", double.Parse(strget) * 100 / (double)ntotal));
							else grid_yield._set_cell_text(nrow, ncol + 1, "0.0");
						}
					}
				}

				grid_yield._grid_redraw(true);
			}
			catch (Exception ex)
			{
				m_mutex_reason.ReleaseMutex();
				tmr_reason.Enabled = false;
				grid_yield._grid_redraw(true);
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Main_Operation.tmr_reason_Tick() Fail");
			}
		}

        private void	tmr_update_Tick(object sender, EventArgs e)
		{
			try
			{
				string strlot_control = m_io._Get(gm.SEQ, gi.SEQ.dLOT_Control);
				bool bcan_not_exist_in_system = CAN_Not_Exist_In_System();


				#region PPM & YIELD
				lc_spm.Value		 = m_io._Get(gm.SEQ, gi.SEQ.aSCH_PPM);
				lc_total_sum.Value	= m_io._Get(gm.SEQ, gi.SEQ.sLOT_Yield_Total_SUM);
				lc_total_ok.Value	= m_io._Get(gm.SEQ, gi.SEQ.sLOT_Yield_Total_OK);
				lc_total_ng.Value	= m_io._Get(gm.SEQ, gi.SEQ.sLOT_Yield_Total_NG);		
				lc_yield.Value		= m_io._Get(gm.SEQ, gi.SEQ.sLOT_Yield);
				#endregion
				

				#region LOT Control
				btn_lot_info_recipe.Text = m_io._Get(gm.SEQ, gi.SEQ.sLOT_Recipe);
				btn_lot_info_recipe.ForeColor = Color.Black;
				btn_lot_info_recipe.BackColor = Color.LightGreen;

				lb_recipe_info_openr_a.Text				= m_io._Equal(gm.SEQ, gi.SEQ.dCFG_SCH_Recipe_OpeningRadiusA_Use, gd.SEQ.dCFG_SCH_Recipe_OpeningRadiusA_Use.Enable) > 0 ? "검사" : "스킵";
				lb_recipe_info_openr_b.Text				= m_io._Equal(gm.SEQ, gi.SEQ.dCFG_SCH_Recipe_OpeningRadiusB_Use, gd.SEQ.dCFG_SCH_Recipe_OpeningRadiusB_Use.Enable) > 0 ? "검사" : "스킵";
				lb_recipe_info_telecentric.Text			= m_io._Equal(gm.SEQ, gi.SEQ.dCFG_SCH_Recipe_Telecentric_Use, gd.SEQ.dCFG_SCH_Recipe_Telecentric_Use.Enable) > 0 ? "검사" : "스킵";
				lb_recipe_info_3d_scan.Text				= m_io._Equal(gm.SEQ, gi.SEQ.dCFG_SCH_Recipe_3D_Line_Scan_Use, gd.SEQ.dCFG_SCH_Recipe_3D_Line_Scan_Use.Enable) > 0 ? "검사" : "스킵";

				lb_recipe_info_openr_a.ForeColor		= m_io._Equal(gm.SEQ, gi.SEQ.dCFG_SCH_Recipe_OpeningRadiusA_Use, gd.SEQ.dCFG_SCH_Recipe_OpeningRadiusA_Use.Enable) > 0 ? Color.White : Color.Red;
				lb_recipe_info_openr_b.ForeColor		= m_io._Equal(gm.SEQ, gi.SEQ.dCFG_SCH_Recipe_OpeningRadiusB_Use, gd.SEQ.dCFG_SCH_Recipe_OpeningRadiusB_Use.Enable) > 0 ? Color.White : Color.Red;
				lb_recipe_info_telecentric.ForeColor	= m_io._Equal(gm.SEQ, gi.SEQ.dCFG_SCH_Recipe_Telecentric_Use, gd.SEQ.dCFG_SCH_Recipe_Telecentric_Use.Enable) > 0 ? Color.White : Color.Red;
				lb_recipe_info_3d_scan.ForeColor		= m_io._Equal(gm.SEQ, gi.SEQ.dCFG_SCH_Recipe_3D_Line_Scan_Use, gd.SEQ.dCFG_SCH_Recipe_3D_Line_Scan_Use.Enable) > 0 ? Color.White : Color.Red;
				
				lb_system_mode.Text		 = m_io._Equal(gm.SEQ, gi.SEQ.dSYS_Mode, gd.SEQ.dSYS_Mode.Auto) > 0 ? "자동" : "수동";
				lb_system_mode.BackColor = m_io._Equal(gm.SEQ, gi.SEQ.dSYS_Mode, gd.SEQ.dSYS_Mode.Maint) > 0 ? Color.Red : Color.LightGreen;
				lb_system_mode.ForeColor = m_io._Equal(gm.SEQ, gi.SEQ.dSYS_Mode, gd.SEQ.dSYS_Mode.Maint) > 0 ? Color.White : Color.Black;
				btn_cycle_stop.BackColor = m_io._Equal(gm.SEQ, gi.SEQ.dLOT_Cycle_Stop, gd.SEQ.dLOT_Cycle_Stop.Yes) > 0 ? Color.Red : Color.LightGreen;

				btn_system_auto.Enabled = m_io._Equal(gm.SEQ, gi.SEQ.dSYS_Mode, gd.SEQ.dSYS_Mode.Auto) > 0 ? false : true;

				btn_system_operation_mode.Enabled = m_io._Equal(gm.SEQ, gi.SEQ.dLOT_Control, gd.SEQ.dLOT_Control.End) > 0;
				btn_system_operation_mode.BackColor = m_io._Equal(gm.SEQ, gi.SEQ.dSYS_Operation_Mode, gd.SEQ.dSYS_Operation_Mode.Manual) > 0 ? Color.Red : Color.LightGreen;
				btn_system_operation_mode.ForeColor = m_io._Equal(gm.SEQ, gi.SEQ.dSYS_Operation_Mode, gd.SEQ.dSYS_Operation_Mode.Manual) > 0 ? Color.White : Color.Black;

					 if (m_io._Equal(gm.SEQ, gi.SEQ.dSYS_Operation_Mode, gd.SEQ.dSYS_Operation_Mode.Normal) > 0 ) btn_system_operation_mode.Text = "양산";
				else if (m_io._Equal(gm.SEQ, gi.SEQ.dSYS_Operation_Mode, gd.SEQ.dSYS_Operation_Mode.DryRun) > 0)  btn_system_operation_mode.Text = "공가동";
				else if (m_io._Equal(gm.SEQ, gi.SEQ.dSYS_Operation_Mode, gd.SEQ.dSYS_Operation_Mode.Manual) > 0)  btn_system_operation_mode.Text = "매뉴얼";


				led_eqp_initialize.On = m_io._Equal(gm.SEQ, gi.SEQ.dCTL_Mode_EQP_Initialize_OK, gd.SEQ.dCTL_Mode_EQP_Initialize_OK.Yes) > 0 ? true : false;

				bool bctrl_mode_ready = xCommon.Check_Status_Run(gi.SEQ.dCTL_Mode_Status, gi.SEQ.dCTL_Mode_Mode, gd.SEQ.dCTL_Mode_Mode.Ready) > 0;
				bool binitialize_ok = m_io._Equal(gm.SEQ, gi.SEQ.dCTL_Mode_EQP_Initialize_OK, gd.SEQ.dCTL_Mode_EQP_Initialize_OK.Yes) > 0;

				if (m_io._Equal(gm.SEQ, gi.SEQ.dSYS_Operation_Mode, gd.SEQ.dSYS_Operation_Mode.Manual) > 0 ||
					m_io._Equal(gm.SEQ, gi.SEQ.dSYS_Mode, gd.SEQ.dSYS_Mode.Maint) > 0 ||
					bctrl_mode_ready == true)
				{
					btn_lot_start.Enabled = false;
					btn_lot_end.Enabled = m_io._Equal(gm.SEQ, gi.SEQ.dLOT_Control, gd.SEQ.dLOT_Control.End) < 0 ? true : false;
					btn_lot_pause.Enabled = false;
					btn_lot_resume.Enabled = false;
					btn_lot_lotend.Enabled = false;
				}
				else
				{
					switch (m_io._Get(string.Format("{0}+{1}", gm.SEQ, gi.SEQ.dLOT_Control)))
					{
						case gd.SEQ.dLOT_Control.End:
							btn_lot_start.Enabled = binitialize_ok;
							btn_lot_end.Enabled = false;
							btn_lot_pause.Enabled = false;
							btn_lot_resume.Enabled = false;
							btn_lot_lotend.Enabled = false;
							lb_lot_status.BackColor = Color.Green;
							lb_lot_status.Text = "종료";

							break;
						case gd.SEQ.dLOT_Control.Start:
							btn_lot_start.Enabled = false;
							btn_lot_end.Enabled = true;
							btn_lot_pause.Enabled = true;
							btn_lot_resume.Enabled = false;
							btn_lot_lotend.Enabled = binitialize_ok;
							lb_lot_status.BackColor = Color.Green;
							lb_lot_status.Text = "시작";

							break;
						case gd.SEQ.dLOT_Control.Pause:
							btn_lot_start.Enabled = false;
							btn_lot_end.Enabled = true;
							btn_lot_pause.Enabled = false;
							btn_lot_resume.Enabled = true;
							btn_lot_lotend.Enabled = true;
							lb_lot_status.BackColor = Color.Red;
							lb_lot_status.Text = "일시중지";

							break;
						case gd.SEQ.dLOT_Control.Resume:
							btn_lot_start.Enabled = false;
							btn_lot_end.Enabled = false;
							btn_lot_pause.Enabled = false;
							btn_lot_resume.Enabled = false;
							btn_lot_lotend.Enabled = false;
							lb_lot_status.BackColor = Color.Green;
							lb_lot_status.Text = "재 시작";

							break;
						case gd.SEQ.dLOT_Control.LotEnd:
							btn_lot_end.Enabled = false;
							btn_lot_pause.Enabled = true;
							btn_lot_resume.Enabled = false;
							btn_lot_lotend.Enabled = false;
							lb_lot_status.BackColor = Color.Green;
							lb_lot_status.Text = "LOT 종료";

							break;
					}
				}

				if (CAN_Not_Exist_In_System() == true && m_io._Equal(gm.SEQ, gi.SEQ.dSYS_Mode, gd.SEQ.dSYS_Mode.Maint) > 0)
					btn_lot_info_recipe.Enabled = true;
				else
					btn_lot_info_recipe.Enabled = false;

				#endregion

				#region INS StageA

				xCommon.Update_CAN_Info(grid_ins_stagea, gi.SEQ.sSCH_CAN_Info_INS_StageA);


				// Stage Align
				switch (m_io._Get(gm.SEQ, gi.SEQ.diIO_INS_StageA_Align_FWD_1) + m_io._Get(gm.SEQ, gi.SEQ.diIO_INS_StageA_Align_BWD_1))
				{
					case (gd.SEQ.diIO_INS_StageA_Align_FWD_1.On + gd.SEQ.diIO_INS_StageA_Align_BWD_1.Off): pn_ins_stagea_align1.BackColor = Color.Blue; break;
					case (gd.SEQ.diIO_INS_StageA_Align_FWD_1.Off + gd.SEQ.diIO_INS_StageA_Align_BWD_1.On): pn_ins_stagea_align1.BackColor = Color.White; break;
					default: pn_ins_stagea_align1.BackColor = Color.Yellow; break;
				}

				switch (m_io._Get(gm.SEQ, gi.SEQ.diIO_INS_StageA_Align_FWD_2) + m_io._Get(gm.SEQ, gi.SEQ.diIO_INS_StageA_Align_BWD_2))
				{
					case (gd.SEQ.diIO_INS_StageA_Align_FWD_2.On + gd.SEQ.diIO_INS_StageA_Align_BWD_2.Off): pn_ins_stagea_align2.BackColor = Color.Blue; break;
					case (gd.SEQ.diIO_INS_StageA_Align_FWD_2.Off + gd.SEQ.diIO_INS_StageA_Align_BWD_2.On): pn_ins_stagea_align2.BackColor = Color.White; break;
					default: pn_ins_stagea_align2.BackColor = Color.Yellow; break;
				}
				// Stage Sensor 
				led_ins_stagea.On = m_io._Equal(gm.SEQ, gi.SEQ.diIO_INS_StageA_Mat_Detect, gd.SEQ.diIO_INS_StageA_Mat_Detect.On) > 0 ? true : false;

				string strcurrent_pos;
				strcurrent_pos = m_io._Get(gm.SEQ, gi.SEQ.dMNG_INS_StageA_Current_Position);
				if (strcurrent_pos.ToUpper().Contains("UNKNOWN") == true)
				{
					lb_ins_stagea_pos.ForeColor = Color.Red;
				}
				else
				{
					lb_ins_stagea_pos.ForeColor = Color.Black;
				}
				lb_ins_stagea_pos.Text = strcurrent_pos;
				lb_ins_stage_motor.Text = string.Format("X[{0}] : {2}\nZ[{1}] : {3}"	,(int)xDefine.teAxis_NO.INS_Stage_X,
																						(int)xDefine.teAxis_NO.INS_Stage_Z,
																						m_io._Get(gm.SEQ, string.Format(gi.SEQ.aiSVM_Position_X, (int)xDefine.teAxis_NO.INS_Stage_X)),
																						m_io._Get(gm.SEQ, string.Format(gi.SEQ.aiSVM_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z)));

				switch (strcurrent_pos)
				{
					case gd.SEQ.dMNG_INS_StageA_Current_Position.Wait: pn_ins_stagea.Location = m_pt_ins_stagea; break;
					case gd.SEQ.dMNG_INS_StageA_Current_Position.UnLoad: pn_ins_stagea.Location = m_pt_ins_stagea; break;
					case gd.SEQ.dMNG_INS_StageA_Current_Position.Load: pn_ins_stagea.Location = m_pt_ins_stagea; break;

					case gd.SEQ.dMNG_INS_StageA_Current_Position.L4: pn_ins_stagea.Location = new Point(m_pt_ins_stagea.X + 55, m_pt_ins_stagea.Y); break;
					case gd.SEQ.dMNG_INS_StageA_Current_Position.L3: pn_ins_stagea.Location = new Point(m_pt_ins_stagea.X + 55, m_pt_ins_stagea.Y); break;
					case gd.SEQ.dMNG_INS_StageA_Current_Position.L2: pn_ins_stagea.Location = new Point(m_pt_ins_stagea.X + 55, m_pt_ins_stagea.Y); break;
					case gd.SEQ.dMNG_INS_StageA_Current_Position.L1: pn_ins_stagea.Location = new Point(m_pt_ins_stagea.X + 55, m_pt_ins_stagea.Y); break;

					case gd.SEQ.dMNG_INS_StageA_Current_Position.TargetOpeningRadiusA: pn_ins_stagea.Location = new Point(m_pt_ins_stagea.X + 235, m_pt_ins_stagea.Y); break;

					case gd.SEQ.dMNG_INS_StageA_Current_Position.TargetTelecentric: pn_ins_stagea.Location = new Point(m_pt_ins_stagea.X + 415, m_pt_ins_stagea.Y); break;

					case gd.SEQ.dMNG_INS_StageA_Current_Position.T1: pn_ins_stagea.Location = new Point(m_pt_ins_stagea.X + 595, m_pt_ins_stagea.Y); break;
					case gd.SEQ.dMNG_INS_StageA_Current_Position.T2: pn_ins_stagea.Location = new Point(m_pt_ins_stagea.X + 595, m_pt_ins_stagea.Y); break;
					case gd.SEQ.dMNG_INS_StageA_Current_Position.T3: pn_ins_stagea.Location = new Point(m_pt_ins_stagea.X + 595, m_pt_ins_stagea.Y); break;
					case gd.SEQ.dMNG_INS_StageA_Current_Position.T4: pn_ins_stagea.Location = new Point(m_pt_ins_stagea.X + 595, m_pt_ins_stagea.Y); break;
					case gd.SEQ.dMNG_INS_StageA_Current_Position.T5: pn_ins_stagea.Location = new Point(m_pt_ins_stagea.X + 595, m_pt_ins_stagea.Y); break;

					case gd.SEQ.dMNG_INS_StageA_Current_Position.TargetOpeningRadiusB: pn_ins_stagea.Location = new Point(m_pt_ins_stagea.X + 775, m_pt_ins_stagea.Y); break;

					case gd.SEQ.dMNG_INS_StageA_Current_Position.TargetLongDisplacementB: pn_ins_stagea.Location = new Point(m_pt_ins_stagea.X + 915, m_pt_ins_stagea.Y); break;

				}
				#endregion

				// TODO
				#region Inspection Action
				pn_openr_a_inspection.Visible		= xCommon.Check_Status_Run(gi.SEQ.dMNG_INS_StageA_Status, gi.SEQ.dMNG_INS_StageA_Mode, gd.SEQ.dMNG_INS_StageA_Mode.InspectionOpeningRadiusA) > 0 ? true : false;
				pn_telecentric_inspection.Visible	= xCommon.Check_Status_Run(gi.SEQ.dMNG_INS_StageA_Status, gi.SEQ.dMNG_INS_StageA_Mode, gd.SEQ.dMNG_INS_StageA_Mode.InspectionTelecentric) > 0 ? true : false;
				pn_openr_b_inspection.Visible		= xCommon.Check_Status_Run(gi.SEQ.dMNG_INS_StageA_Status, gi.SEQ.dMNG_INS_StageA_Mode, gd.SEQ.dMNG_INS_StageA_Mode.InspectionOpeningRadiusB) > 0 ? true : false;
				//pn_3d_scan_inspection.Visible		= xCommon.Check_Status_Run(gi.SEQ.dMNG_INS_StageB_Status, gi.SEQ.dMNG_INS_StageB_Mode, gd.SEQ.dMNG_INS_StageB_Mode.StartInspection) > 0 ? true : false;
				#endregion

				#region Alarm Area
				Update_Alarm_Area(gi.SEQ.dMON_Alarm_Occur_INS_StageA,			gd.SEQ.dMON_Alarm_Occur_INS_StageA.Yes,			lb_title_ins_stagea);
				Update_Alarm_Area(gi.SEQ.dMON_Alarm_Occur_INS_StageB,			gd.SEQ.dMON_Alarm_Occur_INS_StageB.Yes,			lb_title_ins_stageb);								
				#endregion

				// TODO
				#region Model Image
				if (m_io._Equal(gm.SEQ, gi.SEQ.sLOT_Recipe, "Rear_Housing") > 0)	 pictureBox_model.Image = Properties.Resources.ST_Rear_Housing;
				else if (m_io._Equal(gm.SEQ, gi.SEQ.sLOT_Recipe, "Lens_Holder") > 0) pictureBox_model.Image = Properties.Resources.ST_Lenz_Holder;
				else if (m_io._Equal(gm.SEQ, gi.SEQ.sLOT_Recipe, "Lens_Holder") > 0) pictureBox_model.Image = Properties.Resources.WV_Rear_Housing;
				else																 pictureBox_model.Image = Properties.Resources.alarm;
				#endregion


			}
            catch (Exception ex)
			{
				tmr_update.Enabled = false;

				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_Main.tmr_update_Tick() Fail");
			}
		}

       
        private void	btn_door_status_Click(object sender, EventArgs e)
        {
			try
			{
				m_io._Set(gm.SEQ, gi.SEQ.dMON_Popup_Door_Show, gd.SEQ.dMON_Popup_Door_Show.Show);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_Maint.btn_door_status_Click() Fail");
			}			
		}

        private void	File_Read_Reason_Register()
		{
			try
			{
				if (string.IsNullOrWhiteSpace(m_strpath_file_reason_register) != true &&
					m_xpath._Is_File(m_strpath_file_reason_register) > 0)
				{
					m_ltreason_name.Clear();
					m_dtreason_name_to_row_no.Clear();
					m_dtinspection_module_to_reason_name.Clear();

					int nrow = 2, ncol = -1, nindex;
					string strvalue;
					List<string> ltsplit;
					for (nindex = 0; nindex < m_ltinspection_module.Count; nindex++)
					{
						m_xini_file._Get_Data_Kor(m_strpath_file_reason_register, "REASON_NAME", string.Format("{0}_{1}", m_ltinspection_module[nindex], m_ltsection_no[nindex]), out strvalue);
						m_xsplit._Set_Split(strvalue, ",", StringSplitOptions.RemoveEmptyEntries, out ltsplit);
						List<string> ltreason_name = new List<string>();
						foreach (string strname in ltsplit)
						{
							ltreason_name.Add(strname.Trim().ToUpper());
							if (m_ltreason_name.Contains(strname.ToUpper()) != true)
							{
								m_ltreason_name.Add(strname.ToUpper());
								m_dtreason_name_to_row_no[strname.ToUpper()] = ++nrow;
							}
						}
						m_dtinspection_module_to_reason_name[m_ltinspection_module[nindex]] = ltreason_name;
					}
					m_dtinspection_module_to_reason_name[teINSPECTION_MODULE.FINAL] = m_ltreason_name;

					grid_yield._grid_redraw(false);

					grid_yield._Count_Row = 3 + m_ltreason_name.Count + 1;

					nrow = 1;
					grid_yield._set_cell_text(++nrow, 0, "NG Total");
					foreach (string strname in m_ltreason_name) grid_yield._set_cell_text(++nrow, 0, strname.Substring(0, 1).ToUpper() + strname.Substring(1).ToLower());
					grid_yield._set_cell_text(++nrow, 0, "Others");

					for (nrow = 3; nrow < grid_yield._Count_Row; nrow++)
					{
						for (ncol = 1; ncol < grid_yield._Count_Col; ncol++) grid_yield._set_cell_text(nrow, ncol, "");
					}

					ncol = -1;
					List<string> ltget_reason_name;
					foreach (KeyValuePair<teINSPECTION_MODULE, List<string>> key_value in m_dtinspection_module_to_read_io)
					{
						ltget_reason_name = m_dtinspection_module_to_reason_name[key_value.Key];
						foreach (string strio in key_value.Value)
						{
							ncol += 2;
							for (nindex = 0; nindex < ltget_reason_name.Count; nindex++)
							{
								nrow = m_dtreason_name_to_row_no[ltget_reason_name[nindex]];
								grid_yield._set_cell_text(nrow, ncol, "0");
								grid_yield._set_cell_text(nrow, ncol + 1, "0.0");
							}
						}
					}

					grid_yield._grid_redraw(true);
				}

				m_io._Set(gi.me.dGUI_REA_Change_Event_Register, gd.me.dGUI_REA_Change_Event_Register.No);
			}
			catch (Exception ex)
			{
				grid_yield._grid_redraw(true);
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Main_Operation.File_Read_Reason_Register() Fail");
			}
		}

        private void	File_Read_Reason_Priority()
		{
			try
			{
				Dictionary<string, Color> dtreason_code_to_color = new Dictionary<string, Color>();
				Dictionary<string, string> dttext_to_reason_code = new Dictionary<string, string>();
				Dictionary<string, Color> dttext_to_color = new Dictionary<string, Color>();

				if (string.IsNullOrWhiteSpace(m_strpath_file_reason_register) != true &&
					m_xpath._Is_File(m_strpath_file_reason_register) > 0)
				{
					int npriority = 0;
					string strget, strreason_name = "";
					using (StreamReader sr = new StreamReader(m_strpath_file_reason_priority, Encoding.Default))
					{
						List<string> ltsplit;
						while ((strget = sr.ReadLine()) != null)
						{
							if (m_xsplit._Set_Split(strget.Trim(), ",", StringSplitOptions.RemoveEmptyEntries, out ltsplit) == 5)
							{
								if (ltsplit[2] == "OK") xCommon.m_color_ok = Color.FromArgb(255, 192, 128);
								else
								{
									npriority++;

									if (ltsplit[0].Equals(teINSPECTION_MODULE.OPENING_RADIUSA.ToString(), StringComparison.CurrentCultureIgnoreCase) == true) strreason_name = string.Format("{0}_{1}", teINSPECTION_MODULE.OPENING_RADIUSA, ltsplit[2].ToUpper());
									else if (ltsplit[0].Equals(teINSPECTION_MODULE.OPENING_RADIUSB.ToString(), StringComparison.CurrentCultureIgnoreCase) == true) strreason_name = string.Format("{0}_{1}", teINSPECTION_MODULE.OPENING_RADIUSB, ltsplit[2].ToUpper());
									else if (ltsplit[0].Equals(teINSPECTION_MODULE.TELECENTRIC.ToString(), StringComparison.CurrentCultureIgnoreCase) == true) strreason_name = string.Format("{0}_{1}", teINSPECTION_MODULE.TELECENTRIC, ltsplit[2].ToUpper());
									else if (ltsplit[0].Equals(teINSPECTION_MODULE.TD_LINE_SCAN.ToString(), StringComparison.CurrentCultureIgnoreCase) == true) strreason_name = string.Format("{0}_{1}", teINSPECTION_MODULE.TD_LINE_SCAN, ltsplit[2].ToUpper());
									else strreason_name = string.Format("-_{0}", ltsplit[2].ToUpper());

									dtreason_code_to_color[npriority.ToString()] = Color.FromArgb(int.Parse(ltsplit[4]));
									dttext_to_reason_code[strreason_name] = npriority.ToString();
									dttext_to_color[strreason_name] = Color.FromArgb(int.Parse(ltsplit[4]));
								}
							}
						}
					}
				}

				xCommon.m_dtreason_code_to_color = dtreason_code_to_color;
				xCommon.m_dttext_to_reason_code = dttext_to_reason_code;
				xCommon.m_dttext_to_color = dttext_to_color;

				m_io._Set(gi.me.dGUI_REA_Change_Event_Priority, gd.me.dGUI_REA_Change_Event_Priority.No);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Main_Operation.File_Read_Reason_Priority() Fail");
			}
		}

		private void	Update_Alarm_Area(string strIO, string strValue, Label pControl)
		{
			try
			{
				if (m_io._Equal(gm.SEQ, strIO, strValue) > 0) pControl.BackColor = pControl.BackColor == Color.Red ? Color.FromArgb(224, 224, 224) : Color.Red;
				else pControl.BackColor = Color.FromArgb(224, 224, 224);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "[GUI]Operation_Main.Update_Alarm_Area({0}, {1}, {2}) Fail", strIO, strValue, pControl.Name);
			}
		}

		private bool	CAN_Not_Exist_In_System()
		{
			try
			{
				if (xCommon.CAN_Exist(gi.SEQ.sSCH_CAN_Info_INS_StageA) < 0 &&
					xCommon.CAN_Exist(gi.SEQ.sSCH_CAN_Info_INS_StageB) < 0) 
					return true;
				else
					return false;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_Maint.CAN_Not_Exist_In_System() Fail");
			}

			return false;
		}
	}
}
