using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using EF.GUI.Utility;
using EF.Factory;
using EF.Part;
using EF.Utility;
using IO_INFO;



namespace GUI
{
	public partial class Operation_Maint : iGUI
	{
		
		private iIO m_io							= null;
		private iCommon_Log m_log					= null;


		private Point m_pt_ins_stagea	= new Point(0, 0);
		private Point m_pt_ins_stageb	= new Point(0, 0);
		

		private Popup_IO_DeviceNet	m_popup_devicenet		= new Popup_IO_DeviceNet();


		private Dictionary<string, xGU_Button_Seq_Status> m_dtxgu_button_seq = new Dictionary<string, xGU_Button_Seq_Status>();
       
		//private int m_nmotor_angle_cst_unloading = 0, m_nmotor_angle_ng = 0;
		private bool m_simulation_mode = false;
		public			Operation_Maint()
		{
			InitializeComponent();
		}



		private void	Operation_Maint_Load(object sender, EventArgs e)
		{
			m_log = m_factory._Get_Handle_Common_Log("gui_exception");

			try
			{
				xCommon.Set_Start(m_factory);				
				m_io = m_factory._Get_Handle_IO();				

				m_simulation_mode = m_factory._Get_Handle_Start()._Get_Module_Run_Mode();

				m_popup_devicenet.Set_Start(m_factory, m_ltoption[0]);


				#region Animation Variable Setting
				
				m_pt_ins_stagea = pn_ins_stagea.Location;
				m_pt_ins_stageb = pn_ins_stageb.Location;

				#endregion
				# region Stage Init, Wait, Unload
				xCommon.Make_GU_Button_Seq_Status(this, gi.SEQ.dMNG_INS_StageA_Status, gi.SEQ.dMNG_INS_StageA_Mode, gd.SEQ.dMNG_INS_StageA_Mode.ManualLoad, btn_ins_stagea_manual_init, btn_ins_stagea_manual_init.Text);
				xCommon.Make_GU_Button_Seq_Status(this, gi.SEQ.dMNG_INS_StageA_Status, gi.SEQ.dMNG_INS_StageA_Mode, gd.SEQ.dMNG_INS_StageA_Mode.MoveWait,	btn_ins_stagea_move_wait,	btn_ins_stagea_move_wait.Text);
				xCommon.Make_GU_Button_Seq_Status(this, gi.SEQ.dMNG_INS_StageA_Status, gi.SEQ.dMNG_INS_StageA_Mode, gd.SEQ.dMNG_INS_StageA_Mode.MoveUnloadPos, btn_ins_stagea_move_unload,		btn_ins_stagea_move_unload.Text);
				#endregion

				#region Long Displacement A
				xCommon.Make_GU_Button_Seq_Status(this, gi.SEQ.dMNG_INS_StageA_Status, gi.SEQ.dMNG_INS_StageA_Mode, gd.SEQ.dMNG_INS_StageA_Mode.MoveLongDisplacementA, btn_move_long_displacementa, btn_move_long_displacementa.Text);
				xCommon.Make_GU_Button_Seq_Status(this, gi.SEQ.dMNG_INS_StageA_Status, gi.SEQ.dMNG_INS_StageA_Mode, gd.SEQ.dMNG_INS_StageA_Mode.MeasurementLongDisplacementA, btn_measurement_long_displacementa, btn_measurement_long_displacementa.Text);
				xCommon.Make_GU_Button_Seq_Status(this, gi.SEQ.dMNG_INS_StageA_Status, gi.SEQ.dMNG_INS_StageA_Mode, gd.SEQ.dMNG_INS_StageA_Mode.MeasurementLongDisplacementAHeight, btn_measurement_long_displacementa_height, btn_measurement_long_displacementa_height.Text);
				xCommon.Make_GU_Button(this, gi.SEQ.dMNG_INS_StageA_Long_DisplacementA_Position, btn_long_displacementa_move_pos);
				#endregion

				#region Short Displacement
				xCommon.Make_GU_Button_Seq_Status(this, gi.SEQ.dMNG_INS_StageA_Status, gi.SEQ.dMNG_INS_StageA_Mode, gd.SEQ.dMNG_INS_StageA_Mode.MoveShortDisplacementA, btn_move_short_displacementa, btn_move_short_displacementa.Text);
				xCommon.Make_GU_Button_Seq_Status(this, gi.SEQ.dMNG_INS_StageA_Status, gi.SEQ.dMNG_INS_StageA_Mode, gd.SEQ.dMNG_INS_StageA_Mode.MeasurementShortDisplacementA, btn_measurement_short_displacementa, btn_measurement_short_displacementa.Text);
				xCommon.Make_GU_Button_Seq_Status(this, gi.SEQ.dMNG_INS_StageA_Status, gi.SEQ.dMNG_INS_StageA_Mode, gd.SEQ.dMNG_INS_StageA_Mode.MeasurementShortDisplacementAHeight, btn_measurement_short_displacementa_height, btn_measurement_short_displacementa_height.Text);
				xCommon.Make_GU_Button_Seq_Status(this, gi.SEQ.dMNG_INS_StageA_Status, gi.SEQ.dMNG_INS_StageA_Mode, gd.SEQ.dMNG_INS_StageA_Mode.MeasurementShortDisplacementBHeight, btn_measurement_short_displacementb_height, btn_measurement_short_displacementb_height.Text);
				xCommon.Make_GU_Button(this, gi.SEQ.dMNG_INS_StageA_Short_DisplacementA_Position, btn_short_displacement_move_pos);
				#endregion

				#region Opening Radius 
				xCommon.Make_GU_Button_Seq_Status(this, gi.SEQ.dMNG_INS_StageA_Status, gi.SEQ.dMNG_INS_StageA_Mode, gd.SEQ.dMNG_INS_StageA_Mode.MoveOpeningRadiusA, btn_move_openr_a, btn_move_openr_a.Text);
				xCommon.Make_GU_Button_Seq_Status(this, gi.SEQ.dMNG_INS_StageA_Status, gi.SEQ.dMNG_INS_StageA_Mode, gd.SEQ.dMNG_INS_StageA_Mode.InspectionOpeningRadiusA, btn_inspection_openr_a, btn_inspection_openr_a.Text);
				xCommon.Make_GU_Button_Seq_Status(this, gi.SEQ.dMNG_INS_StageA_Status, gi.SEQ.dMNG_INS_StageA_Mode, gd.SEQ.dMNG_INS_StageA_Mode.MoveOpeningRadiusB, btn_move_openr_b, btn_move_openr_b.Text);
				xCommon.Make_GU_Button_Seq_Status(this, gi.SEQ.dMNG_INS_StageA_Status, gi.SEQ.dMNG_INS_StageA_Mode, gd.SEQ.dMNG_INS_StageA_Mode.InspectionOpeningRadiusB, btn_inspection_openr_b, btn_inspection_openr_b.Text);
				#endregion

				#region Telecentric
				xCommon.Make_GU_Button_Seq_Status(this, gi.SEQ.dMNG_INS_StageA_Status, gi.SEQ.dMNG_INS_StageA_Mode, gd.SEQ.dMNG_INS_StageA_Mode.MoveTelecentric, btn_move_telecentric, btn_move_telecentric.Text);
				xCommon.Make_GU_Button_Seq_Status(this, gi.SEQ.dMNG_INS_StageA_Status, gi.SEQ.dMNG_INS_StageA_Mode, gd.SEQ.dMNG_INS_StageA_Mode.InspectionTelecentric, btn_inspection_telecentric, btn_inspection_telecentric.Text);
				#endregion

				#region Long Displacement B
				xCommon.Make_GU_Button_Seq_Status(this, gi.SEQ.dMNG_INS_StageA_Status, gi.SEQ.dMNG_INS_StageA_Mode, gd.SEQ.dMNG_INS_StageA_Mode.MoveLongDisplacementB, btn_move_long_displacementb, btn_move_long_displacementb.Text);
				xCommon.Make_GU_Button_Seq_Status(this, gi.SEQ.dMNG_INS_StageA_Status, gi.SEQ.dMNG_INS_StageA_Mode, gd.SEQ.dMNG_INS_StageA_Mode.MeasurementLongDisplacementBHeight, btn_measurement_long_displacementb_height, btn_measurement_long_displacementb_height.Text);
				#endregion

				#region 3D Line Scan
				xCommon.Make_GU_Button_Seq_Status(this, gi.SEQ.dMNG_INS_StageB_Status, gi.SEQ.dMNG_INS_StageB_Mode, gd.SEQ.dMNG_INS_StageB_Mode.Move3DScan, btn_move_3d_scan, btn_move_3d_scan.Text);
				xCommon.Make_GU_Button_Seq_Status(this, gi.SEQ.dMNG_INS_StageB_Status, gi.SEQ.dMNG_INS_StageB_Mode, gd.SEQ.dMNG_INS_StageB_Mode.Inspection3DScan, btn_inspection_3d_scan, btn_inspection_3d_scan.Text);
				#endregion				

			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_Maint.Operation_Maint_LD_Load() Fail");
			}
		}

		private void	Operation_Maint_VisibleChanged(object sender, EventArgs e)
		{
			try
			{
				tmr_update.Enabled		= this.Visible;
				tmr_interlock.Enabled	= this.Visible;
				tmr_image_motor.Enabled = this.Visible;

				if (this.Visible != true)
                {
					m_io._Set(gi.me.dPopup_Setting_All, gd.me.dPopup_Setting_All.Hide);
					m_io._Set(gi.me.dPopup_Cylinder_Cycle, gd.me.dPopup_Cylinder_Cycle.Hide);
				}
                else tmr_interlock_Tick(tmr_interlock, null);
            }
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_Maint.Operation_Maint_LD_VisibleChanged() Fail");
			}
		}
		
		public void		OnObserver(bool bList_IO, string strModule, string strName, string strValue, List<string> ltValue, DateTime dtEvent_Date_Time)
		{
			try
			{
				
			}
            catch (Exception ex)
			{
			

				xUtility_Ex_Console_And_Log._Write(m_log, ex, "[GUI]Operation_Maint.OnObserver({0}, {1}, {2}, {3}, {4}, {5}) Fail", bList_IO, strModule, strName, strValue, ltValue.Count, dtEvent_Date_Time.ToString());
			}
		}

		
		
		private void	tmr_update_Tick(object sender, EventArgs e)
		{
			try
			{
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
				lb_ins_stage_motor.Text = string.Format("X[{0}] : {2}\nZ[{1}] : {3}", (int)xDefine.teAxis_NO.INS_Stage_X,
																						(int)xDefine.teAxis_NO.INS_Stage_Z,
																						m_io._Get(gm.SEQ, string.Format(gi.SEQ.aiSVM_Position_X, (int)xDefine.teAxis_NO.INS_Stage_X)),
																						m_io._Get(gm.SEQ, string.Format(gi.SEQ.aiSVM_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z)));

				switch (strcurrent_pos)
				{
					case gd.SEQ.dMNG_INS_StageA_Current_Position.Wait: pn_ins_stagea.Location = m_pt_ins_stagea; break;
					case gd.SEQ.dMNG_INS_StageA_Current_Position.Unload: pn_ins_stagea.Location = m_pt_ins_stagea; break;
					case gd.SEQ.dMNG_INS_StageA_Current_Position.Load: pn_ins_stagea.Location = m_pt_ins_stagea; break;

					case gd.SEQ.dMNG_INS_StageA_Current_Position.L4: pn_ins_stagea.Location = new Point(m_pt_ins_stagea.X + 50, m_pt_ins_stagea.Y); break;
					case gd.SEQ.dMNG_INS_StageA_Current_Position.L3: pn_ins_stagea.Location = new Point(m_pt_ins_stagea.X + 50, m_pt_ins_stagea.Y); break;
					case gd.SEQ.dMNG_INS_StageA_Current_Position.L2: pn_ins_stagea.Location = new Point(m_pt_ins_stagea.X + 50, m_pt_ins_stagea.Y); break;
					case gd.SEQ.dMNG_INS_StageA_Current_Position.L1: pn_ins_stagea.Location = new Point(m_pt_ins_stagea.X + 50, m_pt_ins_stagea.Y); break;

					case gd.SEQ.dMNG_INS_StageA_Current_Position.TargetOpeningRadiusA: pn_ins_stagea.Location = new Point(m_pt_ins_stagea.X + 230, m_pt_ins_stagea.Y); break;

					case gd.SEQ.dMNG_INS_StageA_Current_Position.TargetTelecentric: pn_ins_stagea.Location = new Point(m_pt_ins_stagea.X + 395, m_pt_ins_stagea.Y); break;

					case gd.SEQ.dMNG_INS_StageA_Current_Position.T1: pn_ins_stagea.Location = new Point(m_pt_ins_stagea.X + 570, m_pt_ins_stagea.Y); break;
					case gd.SEQ.dMNG_INS_StageA_Current_Position.T2: pn_ins_stagea.Location = new Point(m_pt_ins_stagea.X + 570, m_pt_ins_stagea.Y); break;
					case gd.SEQ.dMNG_INS_StageA_Current_Position.T3: pn_ins_stagea.Location = new Point(m_pt_ins_stagea.X + 570, m_pt_ins_stagea.Y); break;
					case gd.SEQ.dMNG_INS_StageA_Current_Position.T4: pn_ins_stagea.Location = new Point(m_pt_ins_stagea.X + 570, m_pt_ins_stagea.Y); break;
					case gd.SEQ.dMNG_INS_StageA_Current_Position.T5: pn_ins_stagea.Location = new Point(m_pt_ins_stagea.X + 570, m_pt_ins_stagea.Y); break;

					case gd.SEQ.dMNG_INS_StageA_Current_Position.TargetOpeningRadiusB: pn_ins_stagea.Location = new Point(m_pt_ins_stagea.X + 720, m_pt_ins_stagea.Y); break;

					case gd.SEQ.dMNG_INS_StageA_Current_Position.TargetLongDisplacementB: pn_ins_stagea.Location = new Point(m_pt_ins_stagea.X + 870, m_pt_ins_stagea.Y); break;

				}
				#endregion				

				// TODO
				#region Inspection Action
				pn_openr_a_inspection.Visible = xCommon.Check_Status_Run(gi.SEQ.dMNG_INS_StageA_Status, gi.SEQ.dMNG_INS_StageA_Mode, gd.SEQ.dMNG_INS_StageA_Mode.InspectionOpeningRadiusA) > 0 ? true : false;
				pn_telecentric_inspection.Visible = xCommon.Check_Status_Run(gi.SEQ.dMNG_INS_StageA_Status, gi.SEQ.dMNG_INS_StageA_Mode, gd.SEQ.dMNG_INS_StageA_Mode.InspectionTelecentric) > 0 ? true : false;
				pn_openr_b_inspection.Visible = xCommon.Check_Status_Run(gi.SEQ.dMNG_INS_StageA_Status, gi.SEQ.dMNG_INS_StageA_Mode, gd.SEQ.dMNG_INS_StageA_Mode.InspectionOpeningRadiusB) > 0 ? true : false;
				//pn_3d_scan_inspection.Visible		= xCommon.Check_Status_Run(gi.SEQ.dMNG_INS_StageB_Status, gi.SEQ.dMNG_INS_StageB_Mode, gd.SEQ.dMNG_INS_StageB_Mode.StartInspection) > 0 ? true : false;
				#endregion

				#region Alarm Area
				Update_Alarm_Area(gi.SEQ.dMON_Alarm_Occur_INS_StageA, gd.SEQ.dMON_Alarm_Occur_INS_StageA.Yes, lb_title_ins_stagea);
				Update_Alarm_Area(gi.SEQ.dMON_Alarm_Occur_INS_StageB, gd.SEQ.dMON_Alarm_Occur_INS_StageB.Yes, lb_title_ins_stageb);
				#endregion				


			}
			catch (Exception ex)
			{
				tmr_update.Enabled = false;

				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_Maint.tmr_update_Tick() Fail");
			}
		}

   
        private void	tmr_interlock_Tick(object sender, EventArgs e)
        {
			try
			{
				bool benable = true;
				if (m_io._Equal(gi.me.dMaint_Interlock_Disable, gd.me.dMaint_Interlock_Disable.No) > 0 &&
					m_io._Equal(gm.SEQ, gi.SEQ.dSYS_Mode, gd.SEQ.dSYS_Mode.Auto) > 0 &&
					m_io._Equal(gm.SEQ, gi.SEQ.dLOT_Control, gd.SEQ.dLOT_Control.Pause) < 0 &&
					m_io._Equal(gm.SEQ, gi.SEQ.dLOT_Control, gd.SEQ.dLOT_Control.End) < 0) benable = false;

				foreach (Control ctrl in this.Controls)
				{
					if (ctrl is System.Windows.Forms.GroupBox gb) gb.Enabled = benable;
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_Maint_LD.tmr_interlock_Tick() Fail");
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
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_Maint.btn_setting_Click() Fail");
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
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_Maint.btn_cylinder_Click() Fail");
			}
		}
        
        private void	btn_io_Click(object sender, EventArgs e)
        {
			try
			{
				if (m_popup_devicenet.Visible != true) m_popup_devicenet.Show();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Side_Maint.btn_io_Click() Fail");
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
	}
}
