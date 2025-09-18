
namespace GUI
{
	partial class Operation_Main
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Operation_Main));
            this.tmr_update = new System.Windows.Forms.Timer(this.components);
            this.tmr_lot_operation_mode_change = new System.Windows.Forms.Timer(this.components);
            this.tmr_image_motor = new System.Windows.Forms.Timer(this.components);
            this.tmr_reason = new System.Windows.Forms.Timer(this.components);
            this.btn_cylinder = new System.Windows.Forms.Button();
            this.btn_setting = new System.Windows.Forms.Button();
            this.grid_yield = new EF.Controls.Grid();
            this.btn_yield_reset = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.pictureBox_model = new System.Windows.Forms.PictureBox();
            this.lb_recipe_info_3d_scan = new System.Windows.Forms.Label();
            this.lb_recipe_info_telecentric = new System.Windows.Forms.Label();
            this.lb_recipe_info_openr_b = new System.Windows.Forms.Label();
            this.lb_recipe_info_openr_a = new System.Windows.Forms.Label();
            this.lb_lot_info_skip_3d_scan = new System.Windows.Forms.Label();
            this.btn_lot_info_recipe = new System.Windows.Forms.Button();
            this.lb_lot_info_recipe = new System.Windows.Forms.Label();
            this.lb_lot_info_skip_telecentric = new System.Windows.Forms.Label();
            this.lb_lot_info_skip_openr_a = new System.Windows.Forms.Label();
            this.lb_lot_info_skip_openr_b = new System.Windows.Forms.Label();
            this.gb_system_operation = new System.Windows.Forms.GroupBox();
            this.btn_cycle_stop = new System.Windows.Forms.Button();
            this.label89 = new System.Windows.Forms.Label();
            this.btn_system_operation_mode = new System.Windows.Forms.Button();
            this.gb_system_mode = new System.Windows.Forms.GroupBox();
            this.lb_system_mode = new System.Windows.Forms.Label();
            this.btn_system_auto = new System.Windows.Forms.Button();
            this.btn_system_maint = new System.Windows.Forms.Button();
            this.gb_lot_control = new System.Windows.Forms.GroupBox();
            this.led_eqp_initialize = new EF.Controls.LED();
            this.label19 = new System.Windows.Forms.Label();
            this.btn_lot_start = new System.Windows.Forms.Button();
            this.btn_lot_pause = new System.Windows.Forms.Button();
            this.btn_lot_end = new System.Windows.Forms.Button();
            this.lb_lot_status = new System.Windows.Forms.Label();
            this.btn_lot_resume = new System.Windows.Forms.Button();
            this.btn_lot_lotend = new System.Windows.Forms.Button();
            this.lc_total_sum = new EF.Controls.LED_Counter();
            this.label118 = new System.Windows.Forms.Label();
            this.lc_total_ok = new EF.Controls.LED_Counter();
            this.lc_yield = new EF.Controls.LED_Counter();
            this.lc_total_ng = new EF.Controls.LED_Counter();
            this.lb_total_input = new System.Windows.Forms.Label();
            this.lc_spm = new EF.Controls.LED_Counter();
            this.lb_title_yield = new System.Windows.Forms.Label();
            this.lb_total_ng_box = new System.Windows.Forms.Label();
            this.lb_total_ok_box = new System.Windows.Forms.Label();
            this.gb_yield = new System.Windows.Forms.GroupBox();
            this.btn_popup_tact = new System.Windows.Forms.Button();
            this.btn_door_status = new System.Windows.Forms.Button();
            this.button24 = new System.Windows.Forms.Button();
            this.bufferedImageViewer2 = new GUI.BufferedImageViewer();
            this.bufferedImageViewer1 = new GUI.BufferedImageViewer();
            this.button23 = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.panel22 = new System.Windows.Forms.Panel();
            this.pn_3d_scan_inspection = new System.Windows.Forms.Panel();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pn_ins_stageb = new System.Windows.Forms.Panel();
            this.label57 = new System.Windows.Forms.Label();
            this.label58 = new System.Windows.Forms.Label();
            this.label60 = new System.Windows.Forms.Label();
            this.lb_title_ins_stageb = new System.Windows.Forms.Label();
            this.led_ins_stageb = new EF.Controls.LED();
            this.panel28 = new System.Windows.Forms.Panel();
            this.panel29 = new System.Windows.Forms.Panel();
            this.grid1 = new EF.Controls.Grid();
            this.pn_openr_a_inspection = new System.Windows.Forms.Panel();
            this.pictureBox11 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.led2 = new EF.Controls.LED();
            this.led1 = new EF.Controls.LED();
            this.pictureBox9 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.pn_openr_b_inspection = new System.Windows.Forms.Panel();
            this.pictureBox6 = new System.Windows.Forms.PictureBox();
            this.pn_telecentric_inspection = new System.Windows.Forms.Panel();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.led3 = new EF.Controls.LED();
            this.pn_ins_stagea = new System.Windows.Forms.Panel();
            this.lb_ins_stage_motor = new System.Windows.Forms.Label();
            this.lb_ins_stagea_pos = new System.Windows.Forms.Label();
            this.lb_title_ins_stagea = new System.Windows.Forms.Label();
            this.led_ins_stagea = new EF.Controls.LED();
            this.pn_ins_stagea_align2 = new System.Windows.Forms.Panel();
            this.pn_ins_stagea_align1 = new System.Windows.Forms.Panel();
            this.grid_ins_stagea = new EF.Controls.Grid();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.led_tray_transfer_up = new EF.Controls.LED();
            this.grid_short_displacement_result = new EF.Controls.Grid();
            this.button26 = new System.Windows.Forms.Button();
            this.button25 = new System.Windows.Forms.Button();
            this.bufferedImageViewer3 = new GUI.BufferedImageViewer();
            this.pic_side1_0_01 = new GUI.BufferedImageViewer();
            this.grid_long_displacement_result = new EF.Controls.Grid();
            ((System.ComponentModel.ISupportInitialize)(this.grid_yield)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_model)).BeginInit();
            this.gb_system_operation.SuspendLayout();
            this.gb_system_mode.SuspendLayout();
            this.gb_lot_control.SuspendLayout();
            this.gb_yield.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bufferedImageViewer2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bufferedImageViewer1)).BeginInit();
            this.panel22.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            this.pn_ins_stageb.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox11)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.pn_ins_stagea.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_ins_stagea)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_short_displacement_result)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bufferedImageViewer3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_side1_0_01)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_long_displacement_result)).BeginInit();
            this.SuspendLayout();
            // 
            // tmr_update
            // 
            this.tmr_update.Tick += new System.EventHandler(this.tmr_update_Tick);
            // 
            // tmr_lot_operation_mode_change
            // 
            this.tmr_lot_operation_mode_change.Tick += new System.EventHandler(this.tmr_lot_operation_mode_change_Tick);
            // 
            // tmr_reason
            // 
            this.tmr_reason.Tick += new System.EventHandler(this.tmr_reason_Tick);
            // 
            // btn_cylinder
            // 
            this.btn_cylinder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_cylinder.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_cylinder.ForeColor = System.Drawing.Color.Yellow;
            this.btn_cylinder.Location = new System.Drawing.Point(728, 862);
            this.btn_cylinder.Name = "btn_cylinder";
            this.btn_cylinder.Size = new System.Drawing.Size(199, 32);
            this.btn_cylinder.TabIndex = 2004;
            this.btn_cylinder.Tag = "";
            this.btn_cylinder.Text = "실린더 제어 및 사이클";
            this.btn_cylinder.UseVisualStyleBackColor = true;
            this.btn_cylinder.Click += new System.EventHandler(this.btn_cylinder_Click);
            // 
            // btn_setting
            // 
            this.btn_setting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_setting.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_setting.ForeColor = System.Drawing.Color.Yellow;
            this.btn_setting.Location = new System.Drawing.Point(728, 821);
            this.btn_setting.Name = "btn_setting";
            this.btn_setting.Size = new System.Drawing.Size(199, 32);
            this.btn_setting.TabIndex = 2002;
            this.btn_setting.Tag = "CW";
            this.btn_setting.Text = "셋팅 설정 값";
            this.btn_setting.UseVisualStyleBackColor = true;
            this.btn_setting.Click += new System.EventHandler(this.btn_setting_Click);
            // 
            // grid_yield
            // 
            this.grid_yield._Config_File_Link = "";
            this.grid_yield._Config_File_Open = false;
            this.grid_yield._Count_Col = 11;
            this.grid_yield._Count_Row = 10;
            this.grid_yield._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_yield._Design")));
            this.grid_yield._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid_yield._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid_yield._Drag_Box_Show = false;
            this.grid_yield._Error_MessageBox_Show = false;
            this.grid_yield._Fixed_Cols = 0;
            this.grid_yield._Fixed_Rows = 0;
            this.grid_yield._Scroll_Horizontal = false;
            this.grid_yield._Scroll_Vertical = false;
            this.grid_yield._Selection_Mode = SourceGrid2.GridSelectionMode.None;
            this.grid_yield.AutoSizeMinHeight = 10;
            this.grid_yield.AutoSizeMinWidth = 10;
            this.grid_yield.AutoStretchColumnsToFitWidth = false;
            this.grid_yield.AutoStretchRowsToFitHeight = false;
            this.grid_yield.BackColor = System.Drawing.Color.White;
            this.grid_yield.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid_yield.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid_yield.CustomSort = false;
            this.grid_yield.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid_yield.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid_yield.GridToolTipActive = true;
            this.grid_yield.Location = new System.Drawing.Point(1147, 690);
            this.grid_yield.Name = "grid_yield";
            this.grid_yield.Size = new System.Drawing.Size(594, 204);
            this.grid_yield.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid_yield.TabIndex = 2001;
            this.grid_yield.Visible = false;
            // 
            // btn_yield_reset
            // 
            this.btn_yield_reset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btn_yield_reset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_yield_reset.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_yield_reset.ForeColor = System.Drawing.Color.White;
            this.btn_yield_reset.Location = new System.Drawing.Point(16, 229);
            this.btn_yield_reset.Margin = new System.Windows.Forms.Padding(3, 3, 0, 3);
            this.btn_yield_reset.Name = "btn_yield_reset";
            this.btn_yield_reset.Size = new System.Drawing.Size(209, 32);
            this.btn_yield_reset.TabIndex = 2236;
            this.btn_yield_reset.Tag = "";
            this.btn_yield_reset.Text = "수율 정보 초기화";
            this.btn_yield_reset.UseVisualStyleBackColor = false;
            this.btn_yield_reset.Click += new System.EventHandler(this.btn_yield_reset_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.pictureBox_model);
            this.groupBox2.Controls.Add(this.lb_recipe_info_3d_scan);
            this.groupBox2.Controls.Add(this.lb_recipe_info_telecentric);
            this.groupBox2.Controls.Add(this.lb_recipe_info_openr_b);
            this.groupBox2.Controls.Add(this.lb_recipe_info_openr_a);
            this.groupBox2.Controls.Add(this.lb_lot_info_skip_3d_scan);
            this.groupBox2.Controls.Add(this.btn_lot_info_recipe);
            this.groupBox2.Controls.Add(this.lb_lot_info_recipe);
            this.groupBox2.Controls.Add(this.lb_lot_info_skip_telecentric);
            this.groupBox2.Controls.Add(this.lb_lot_info_skip_openr_a);
            this.groupBox2.Controls.Add(this.lb_lot_info_skip_openr_b);
            this.groupBox2.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.groupBox2.ForeColor = System.Drawing.Color.Yellow;
            this.groupBox2.Location = new System.Drawing.Point(1432, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(327, 303);
            this.groupBox2.TabIndex = 2240;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Recipe 설정 및 검사 상태";
            // 
            // pictureBox_model
            // 
            this.pictureBox_model.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pictureBox_model.ErrorImage = null;
            this.pictureBox_model.InitialImage = global::GUI.Properties.Resources.WV_Rear_Housing;
            this.pictureBox_model.Location = new System.Drawing.Point(193, 133);
            this.pictureBox_model.Name = "pictureBox_model";
            this.pictureBox_model.Size = new System.Drawing.Size(127, 147);
            this.pictureBox_model.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox_model.TabIndex = 2242;
            this.pictureBox_model.TabStop = false;
            // 
            // lb_recipe_info_3d_scan
            // 
            this.lb_recipe_info_3d_scan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_recipe_info_3d_scan.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_recipe_info_3d_scan.ForeColor = System.Drawing.Color.White;
            this.lb_recipe_info_3d_scan.Location = new System.Drawing.Point(87, 241);
            this.lb_recipe_info_3d_scan.Name = "lb_recipe_info_3d_scan";
            this.lb_recipe_info_3d_scan.Size = new System.Drawing.Size(95, 39);
            this.lb_recipe_info_3d_scan.TabIndex = 1851;
            this.lb_recipe_info_3d_scan.Text = "상태";
            this.lb_recipe_info_3d_scan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_recipe_info_telecentric
            // 
            this.lb_recipe_info_telecentric.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_recipe_info_telecentric.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_recipe_info_telecentric.ForeColor = System.Drawing.Color.White;
            this.lb_recipe_info_telecentric.Location = new System.Drawing.Point(88, 133);
            this.lb_recipe_info_telecentric.Name = "lb_recipe_info_telecentric";
            this.lb_recipe_info_telecentric.Size = new System.Drawing.Size(95, 39);
            this.lb_recipe_info_telecentric.TabIndex = 1850;
            this.lb_recipe_info_telecentric.Text = "상태";
            this.lb_recipe_info_telecentric.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_recipe_info_openr_b
            // 
            this.lb_recipe_info_openr_b.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_recipe_info_openr_b.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_recipe_info_openr_b.ForeColor = System.Drawing.Color.White;
            this.lb_recipe_info_openr_b.Location = new System.Drawing.Point(87, 187);
            this.lb_recipe_info_openr_b.Name = "lb_recipe_info_openr_b";
            this.lb_recipe_info_openr_b.Size = new System.Drawing.Size(95, 39);
            this.lb_recipe_info_openr_b.TabIndex = 1849;
            this.lb_recipe_info_openr_b.Text = "상태";
            this.lb_recipe_info_openr_b.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_recipe_info_openr_a
            // 
            this.lb_recipe_info_openr_a.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_recipe_info_openr_a.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_recipe_info_openr_a.ForeColor = System.Drawing.Color.White;
            this.lb_recipe_info_openr_a.Location = new System.Drawing.Point(88, 81);
            this.lb_recipe_info_openr_a.Name = "lb_recipe_info_openr_a";
            this.lb_recipe_info_openr_a.Size = new System.Drawing.Size(95, 39);
            this.lb_recipe_info_openr_a.TabIndex = 1848;
            this.lb_recipe_info_openr_a.Text = "상태";
            this.lb_recipe_info_openr_a.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_lot_info_skip_3d_scan
            // 
            this.lb_lot_info_skip_3d_scan.AutoSize = true;
            this.lb_lot_info_skip_3d_scan.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_lot_info_skip_3d_scan.Location = new System.Drawing.Point(5, 247);
            this.lb_lot_info_skip_3d_scan.Name = "lb_lot_info_skip_3d_scan";
            this.lb_lot_info_skip_3d_scan.Size = new System.Drawing.Size(75, 20);
            this.lb_lot_info_skip_3d_scan.TabIndex = 18;
            this.lb_lot_info_skip_3d_scan.Text = "3D SCAN";
            // 
            // btn_lot_info_recipe
            // 
            this.btn_lot_info_recipe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_lot_info_recipe.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_lot_info_recipe.ForeColor = System.Drawing.Color.White;
            this.btn_lot_info_recipe.Location = new System.Drawing.Point(88, 39);
            this.btn_lot_info_recipe.Name = "btn_lot_info_recipe";
            this.btn_lot_info_recipe.Size = new System.Drawing.Size(232, 31);
            this.btn_lot_info_recipe.TabIndex = 7;
            this.btn_lot_info_recipe.Text = "AAAA_BBBB";
            this.btn_lot_info_recipe.UseVisualStyleBackColor = true;
            this.btn_lot_info_recipe.Click += new System.EventHandler(this.btn_lot_info_recipe_Click);
            // 
            // lb_lot_info_recipe
            // 
            this.lb_lot_info_recipe.AutoSize = true;
            this.lb_lot_info_recipe.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_lot_info_recipe.Location = new System.Drawing.Point(11, 40);
            this.lb_lot_info_recipe.Name = "lb_lot_info_recipe";
            this.lb_lot_info_recipe.Size = new System.Drawing.Size(39, 20);
            this.lb_lot_info_recipe.TabIndex = 0;
            this.lb_lot_info_recipe.Text = "모델";
            // 
            // lb_lot_info_skip_telecentric
            // 
            this.lb_lot_info_skip_telecentric.AutoSize = true;
            this.lb_lot_info_skip_telecentric.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_lot_info_skip_telecentric.Location = new System.Drawing.Point(5, 141);
            this.lb_lot_info_skip_telecentric.Name = "lb_lot_info_skip_telecentric";
            this.lb_lot_info_skip_telecentric.Size = new System.Drawing.Size(85, 20);
            this.lb_lot_info_skip_telecentric.TabIndex = 16;
            this.lb_lot_info_skip_telecentric.Text = "Telecentric";
            // 
            // lb_lot_info_skip_openr_a
            // 
            this.lb_lot_info_skip_openr_a.AutoSize = true;
            this.lb_lot_info_skip_openr_a.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_lot_info_skip_openr_a.Location = new System.Drawing.Point(5, 90);
            this.lb_lot_info_skip_openr_a.Name = "lb_lot_info_skip_openr_a";
            this.lb_lot_info_skip_openr_a.Size = new System.Drawing.Size(73, 20);
            this.lb_lot_info_skip_openr_a.TabIndex = 10;
            this.lb_lot_info_skip_openr_a.Text = "OpenR A";
            // 
            // lb_lot_info_skip_openr_b
            // 
            this.lb_lot_info_skip_openr_b.AutoSize = true;
            this.lb_lot_info_skip_openr_b.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_lot_info_skip_openr_b.Location = new System.Drawing.Point(5, 194);
            this.lb_lot_info_skip_openr_b.Name = "lb_lot_info_skip_openr_b";
            this.lb_lot_info_skip_openr_b.Size = new System.Drawing.Size(72, 20);
            this.lb_lot_info_skip_openr_b.TabIndex = 12;
            this.lb_lot_info_skip_openr_b.Text = "OpenR B";
            // 
            // gb_system_operation
            // 
            this.gb_system_operation.Controls.Add(this.btn_cycle_stop);
            this.gb_system_operation.Controls.Add(this.label89);
            this.gb_system_operation.Controls.Add(this.btn_system_operation_mode);
            this.gb_system_operation.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.gb_system_operation.ForeColor = System.Drawing.Color.Yellow;
            this.gb_system_operation.Location = new System.Drawing.Point(1146, 159);
            this.gb_system_operation.Name = "gb_system_operation";
            this.gb_system_operation.Size = new System.Drawing.Size(273, 142);
            this.gb_system_operation.TabIndex = 2239;
            this.gb_system_operation.TabStop = false;
            this.gb_system_operation.Text = "운영 모드 설정";
            // 
            // btn_cycle_stop
            // 
            this.btn_cycle_stop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_cycle_stop.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_cycle_stop.ForeColor = System.Drawing.Color.White;
            this.btn_cycle_stop.Location = new System.Drawing.Point(138, 83);
            this.btn_cycle_stop.Name = "btn_cycle_stop";
            this.btn_cycle_stop.Size = new System.Drawing.Size(118, 45);
            this.btn_cycle_stop.TabIndex = 9;
            this.btn_cycle_stop.Text = "button2";
            this.btn_cycle_stop.UseVisualStyleBackColor = true;
            // 
            // label89
            // 
            this.label89.AutoSize = true;
            this.label89.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.label89.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label89.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label89.Location = new System.Drawing.Point(22, 86);
            this.label89.Name = "label89";
            this.label89.Size = new System.Drawing.Size(106, 40);
            this.label89.TabIndex = 8;
            this.label89.Text = "CST 투입 중지\r\n(Cycle Stop)";
            // 
            // btn_system_operation_mode
            // 
            this.btn_system_operation_mode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_system_operation_mode.ForeColor = System.Drawing.Color.White;
            this.btn_system_operation_mode.Location = new System.Drawing.Point(17, 27);
            this.btn_system_operation_mode.Name = "btn_system_operation_mode";
            this.btn_system_operation_mode.Size = new System.Drawing.Size(240, 46);
            this.btn_system_operation_mode.TabIndex = 7;
            this.btn_system_operation_mode.Text = "button3";
            this.btn_system_operation_mode.UseVisualStyleBackColor = true;
            this.btn_system_operation_mode.Click += new System.EventHandler(this.btn_system_operation_mode_Click);
            // 
            // gb_system_mode
            // 
            this.gb_system_mode.Controls.Add(this.lb_system_mode);
            this.gb_system_mode.Controls.Add(this.btn_system_auto);
            this.gb_system_mode.Controls.Add(this.btn_system_maint);
            this.gb_system_mode.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.gb_system_mode.ForeColor = System.Drawing.Color.Yellow;
            this.gb_system_mode.Location = new System.Drawing.Point(1146, 12);
            this.gb_system_mode.Name = "gb_system_mode";
            this.gb_system_mode.Size = new System.Drawing.Size(273, 132);
            this.gb_system_mode.TabIndex = 2237;
            this.gb_system_mode.TabStop = false;
            this.gb_system_mode.Text = "시스템 모드 설정";
            // 
            // lb_system_mode
            // 
            this.lb_system_mode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_system_mode.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_system_mode.ForeColor = System.Drawing.Color.White;
            this.lb_system_mode.Location = new System.Drawing.Point(16, 25);
            this.lb_system_mode.Name = "lb_system_mode";
            this.lb_system_mode.Size = new System.Drawing.Size(241, 41);
            this.lb_system_mode.TabIndex = 16;
            this.lb_system_mode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_system_auto
            // 
            this.btn_system_auto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_system_auto.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_system_auto.ForeColor = System.Drawing.Color.White;
            this.btn_system_auto.Location = new System.Drawing.Point(16, 73);
            this.btn_system_auto.Name = "btn_system_auto";
            this.btn_system_auto.Size = new System.Drawing.Size(116, 47);
            this.btn_system_auto.TabIndex = 7;
            this.btn_system_auto.Text = "자동\r\n";
            this.btn_system_auto.UseVisualStyleBackColor = true;
            // 
            // btn_system_maint
            // 
            this.btn_system_maint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_system_maint.ForeColor = System.Drawing.Color.White;
            this.btn_system_maint.Location = new System.Drawing.Point(141, 73);
            this.btn_system_maint.Name = "btn_system_maint";
            this.btn_system_maint.Size = new System.Drawing.Size(116, 47);
            this.btn_system_maint.TabIndex = 6;
            this.btn_system_maint.Text = "수동";
            this.btn_system_maint.UseVisualStyleBackColor = true;
            // 
            // gb_lot_control
            // 
            this.gb_lot_control.Controls.Add(this.led_eqp_initialize);
            this.gb_lot_control.Controls.Add(this.label19);
            this.gb_lot_control.Controls.Add(this.btn_lot_start);
            this.gb_lot_control.Controls.Add(this.btn_lot_pause);
            this.gb_lot_control.Controls.Add(this.btn_lot_end);
            this.gb_lot_control.Controls.Add(this.lb_lot_status);
            this.gb_lot_control.Controls.Add(this.btn_lot_resume);
            this.gb_lot_control.Controls.Add(this.btn_lot_lotend);
            this.gb_lot_control.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.gb_lot_control.ForeColor = System.Drawing.Color.Yellow;
            this.gb_lot_control.Location = new System.Drawing.Point(1146, 321);
            this.gb_lot_control.Name = "gb_lot_control";
            this.gb_lot_control.Size = new System.Drawing.Size(227, 303);
            this.gb_lot_control.TabIndex = 2238;
            this.gb_lot_control.TabStop = false;
            this.gb_lot_control.Text = "LOT 운영 모드";
            // 
            // led_eqp_initialize
            // 
            this.led_eqp_initialize.Color_Off = System.Drawing.Color.Empty;
            this.led_eqp_initialize.Location = new System.Drawing.Point(15, 28);
            this.led_eqp_initialize.Name = "led_eqp_initialize";
            this.led_eqp_initialize.On = true;
            this.led_eqp_initialize.Size = new System.Drawing.Size(14, 16);
            this.led_eqp_initialize.TabIndex = 1847;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label19.ForeColor = System.Drawing.Color.White;
            this.label19.Location = new System.Drawing.Point(44, 29);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(99, 15);
            this.label19.TabIndex = 1846;
            this.label19.Text = "장비 초기화 상태";
            this.label19.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btn_lot_start
            // 
            this.btn_lot_start.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btn_lot_start.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_lot_start.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_lot_start.ForeColor = System.Drawing.Color.White;
            this.btn_lot_start.Location = new System.Drawing.Point(14, 94);
            this.btn_lot_start.Name = "btn_lot_start";
            this.btn_lot_start.Size = new System.Drawing.Size(199, 33);
            this.btn_lot_start.TabIndex = 17;
            this.btn_lot_start.Text = "시작";
            this.btn_lot_start.UseVisualStyleBackColor = false;
            this.btn_lot_start.Click += new System.EventHandler(this.btn_lot_start_Click);
            // 
            // btn_lot_pause
            // 
            this.btn_lot_pause.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btn_lot_pause.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_lot_pause.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_lot_pause.ForeColor = System.Drawing.Color.White;
            this.btn_lot_pause.Location = new System.Drawing.Point(14, 174);
            this.btn_lot_pause.Name = "btn_lot_pause";
            this.btn_lot_pause.Size = new System.Drawing.Size(199, 33);
            this.btn_lot_pause.TabIndex = 13;
            this.btn_lot_pause.Text = "일시정지";
            this.btn_lot_pause.UseVisualStyleBackColor = false;
            this.btn_lot_pause.Click += new System.EventHandler(this.btn_lot_pause_Click);
            // 
            // btn_lot_end
            // 
            this.btn_lot_end.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btn_lot_end.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_lot_end.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_lot_end.ForeColor = System.Drawing.Color.White;
            this.btn_lot_end.Location = new System.Drawing.Point(14, 134);
            this.btn_lot_end.Name = "btn_lot_end";
            this.btn_lot_end.Size = new System.Drawing.Size(199, 33);
            this.btn_lot_end.TabIndex = 16;
            this.btn_lot_end.Text = "종료";
            this.btn_lot_end.UseVisualStyleBackColor = false;
            this.btn_lot_end.Click += new System.EventHandler(this.btn_lot_end_Click);
            // 
            // lb_lot_status
            // 
            this.lb_lot_status.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_lot_status.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_lot_status.ForeColor = System.Drawing.Color.White;
            this.lb_lot_status.Location = new System.Drawing.Point(15, 53);
            this.lb_lot_status.Name = "lb_lot_status";
            this.lb_lot_status.Size = new System.Drawing.Size(199, 33);
            this.lb_lot_status.TabIndex = 14;
            this.lb_lot_status.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_lot_resume
            // 
            this.btn_lot_resume.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btn_lot_resume.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_lot_resume.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_lot_resume.ForeColor = System.Drawing.Color.White;
            this.btn_lot_resume.Location = new System.Drawing.Point(14, 214);
            this.btn_lot_resume.Name = "btn_lot_resume";
            this.btn_lot_resume.Size = new System.Drawing.Size(199, 33);
            this.btn_lot_resume.TabIndex = 14;
            this.btn_lot_resume.Text = "재 시작";
            this.btn_lot_resume.UseVisualStyleBackColor = false;
            this.btn_lot_resume.Click += new System.EventHandler(this.btn_lot_resume_Click);
            // 
            // btn_lot_lotend
            // 
            this.btn_lot_lotend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btn_lot_lotend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_lot_lotend.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_lot_lotend.ForeColor = System.Drawing.Color.White;
            this.btn_lot_lotend.Location = new System.Drawing.Point(14, 254);
            this.btn_lot_lotend.Name = "btn_lot_lotend";
            this.btn_lot_lotend.Size = new System.Drawing.Size(199, 33);
            this.btn_lot_lotend.TabIndex = 15;
            this.btn_lot_lotend.Text = "LOT 종료";
            this.btn_lot_lotend.UseVisualStyleBackColor = false;
            this.btn_lot_lotend.Click += new System.EventHandler(this.btn_lotend_Click);
            // 
            // lc_total_sum
            // 
            this.lc_total_sum.ArrayCount = 6;
            this.lc_total_sum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lc_total_sum.ColorBackground = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lc_total_sum.ColorDark = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lc_total_sum.ColorLight = System.Drawing.Color.Lime;
            this.lc_total_sum.DecimalShow = true;
            this.lc_total_sum.ElementPadding = new System.Windows.Forms.Padding(2);
            this.lc_total_sum.ElementWidth = 13;
            this.lc_total_sum.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lc_total_sum.ItalicFactor = 0F;
            this.lc_total_sum.Location = new System.Drawing.Point(138, 56);
            this.lc_total_sum.Name = "lc_total_sum";
            this.lc_total_sum.Size = new System.Drawing.Size(81, 21);
            this.lc_total_sum.TabIndex = 1522;
            this.lc_total_sum.TabStop = false;
            this.lc_total_sum.Value = "999999";
            // 
            // label118
            // 
            this.label118.AutoSize = true;
            this.label118.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label118.ForeColor = System.Drawing.Color.White;
            this.label118.Location = new System.Drawing.Point(46, 17);
            this.label118.Name = "label118";
            this.label118.Size = new System.Drawing.Size(40, 20);
            this.label118.TabIndex = 1033;
            this.label118.Text = "SPM";
            // 
            // lc_total_ok
            // 
            this.lc_total_ok.ArrayCount = 6;
            this.lc_total_ok.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lc_total_ok.ColorBackground = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lc_total_ok.ColorDark = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lc_total_ok.ColorLight = System.Drawing.Color.Lime;
            this.lc_total_ok.DecimalShow = true;
            this.lc_total_ok.ElementPadding = new System.Windows.Forms.Padding(2);
            this.lc_total_ok.ElementWidth = 13;
            this.lc_total_ok.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lc_total_ok.ItalicFactor = 0F;
            this.lc_total_ok.Location = new System.Drawing.Point(138, 94);
            this.lc_total_ok.Name = "lc_total_ok";
            this.lc_total_ok.Size = new System.Drawing.Size(81, 21);
            this.lc_total_ok.TabIndex = 1034;
            this.lc_total_ok.TabStop = false;
            this.lc_total_ok.Value = "999999";
            // 
            // lc_yield
            // 
            this.lc_yield.ArrayCount = 5;
            this.lc_yield.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lc_yield.ColorBackground = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lc_yield.ColorDark = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lc_yield.ColorLight = System.Drawing.Color.Lime;
            this.lc_yield.DecimalShow = true;
            this.lc_yield.ElementPadding = new System.Windows.Forms.Padding(2);
            this.lc_yield.ElementWidth = 13;
            this.lc_yield.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lc_yield.ItalicFactor = 0F;
            this.lc_yield.Location = new System.Drawing.Point(153, 167);
            this.lc_yield.Name = "lc_yield";
            this.lc_yield.Size = new System.Drawing.Size(66, 21);
            this.lc_yield.TabIndex = 1043;
            this.lc_yield.TabStop = false;
            this.lc_yield.Value = "100.0";
            // 
            // lc_total_ng
            // 
            this.lc_total_ng.ArrayCount = 6;
            this.lc_total_ng.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lc_total_ng.ColorBackground = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lc_total_ng.ColorDark = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lc_total_ng.ColorLight = System.Drawing.Color.Lime;
            this.lc_total_ng.DecimalShow = true;
            this.lc_total_ng.ElementPadding = new System.Windows.Forms.Padding(2);
            this.lc_total_ng.ElementWidth = 13;
            this.lc_total_ng.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lc_total_ng.ItalicFactor = 0F;
            this.lc_total_ng.Location = new System.Drawing.Point(138, 132);
            this.lc_total_ng.Name = "lc_total_ng";
            this.lc_total_ng.Size = new System.Drawing.Size(81, 21);
            this.lc_total_ng.TabIndex = 1042;
            this.lc_total_ng.TabStop = false;
            this.lc_total_ng.Value = "999999";
            // 
            // lb_total_input
            // 
            this.lb_total_input.AutoSize = true;
            this.lb_total_input.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_total_input.ForeColor = System.Drawing.Color.White;
            this.lb_total_input.Location = new System.Drawing.Point(12, 57);
            this.lb_total_input.Name = "lb_total_input";
            this.lb_total_input.Size = new System.Drawing.Size(74, 20);
            this.lb_total_input.TabIndex = 1521;
            this.lb_total_input.Text = "투입 수량";
            // 
            // lc_spm
            // 
            this.lc_spm.ArrayCount = 5;
            this.lc_spm.ColorBackground = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lc_spm.ColorDark = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lc_spm.ColorLight = System.Drawing.Color.Lime;
            this.lc_spm.DecimalShow = true;
            this.lc_spm.ElementPadding = new System.Windows.Forms.Padding(2);
            this.lc_spm.ElementWidth = 13;
            this.lc_spm.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lc_spm.ItalicFactor = 0F;
            this.lc_spm.Location = new System.Drawing.Point(153, 18);
            this.lc_spm.Name = "lc_spm";
            this.lc_spm.Size = new System.Drawing.Size(66, 21);
            this.lc_spm.TabIndex = 1032;
            this.lc_spm.TabStop = false;
            this.lc_spm.Value = "999.9";
            // 
            // lb_title_yield
            // 
            this.lb_title_yield.AutoSize = true;
            this.lb_title_yield.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_title_yield.ForeColor = System.Drawing.Color.Yellow;
            this.lb_title_yield.Location = new System.Drawing.Point(47, 169);
            this.lb_title_yield.Name = "lb_title_yield";
            this.lb_title_yield.Size = new System.Drawing.Size(39, 20);
            this.lb_title_yield.TabIndex = 1040;
            this.lb_title_yield.Text = "수율";
            // 
            // lb_total_ng_box
            // 
            this.lb_total_ng_box.AutoSize = true;
            this.lb_total_ng_box.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_total_ng_box.ForeColor = System.Drawing.Color.Red;
            this.lb_total_ng_box.Location = new System.Drawing.Point(12, 137);
            this.lb_total_ng_box.Name = "lb_total_ng_box";
            this.lb_total_ng_box.Size = new System.Drawing.Size(74, 20);
            this.lb_total_ng_box.TabIndex = 1038;
            this.lb_total_ng_box.Text = "불량 수량";
            // 
            // lb_total_ok_box
            // 
            this.lb_total_ok_box.AutoSize = true;
            this.lb_total_ok_box.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_total_ok_box.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lb_total_ok_box.Location = new System.Drawing.Point(12, 97);
            this.lb_total_ok_box.Name = "lb_total_ok_box";
            this.lb_total_ok_box.Size = new System.Drawing.Size(74, 20);
            this.lb_total_ok_box.TabIndex = 1036;
            this.lb_total_ok_box.Text = "정상 수량";
            // 
            // gb_yield
            // 
            this.gb_yield.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.gb_yield.Controls.Add(this.btn_yield_reset);
            this.gb_yield.Controls.Add(this.lb_total_ok_box);
            this.gb_yield.Controls.Add(this.lb_total_ng_box);
            this.gb_yield.Controls.Add(this.lb_title_yield);
            this.gb_yield.Controls.Add(this.lc_spm);
            this.gb_yield.Controls.Add(this.lb_total_input);
            this.gb_yield.Controls.Add(this.lc_total_ng);
            this.gb_yield.Controls.Add(this.lc_yield);
            this.gb_yield.Controls.Add(this.lc_total_ok);
            this.gb_yield.Controls.Add(this.label118);
            this.gb_yield.Controls.Add(this.lc_total_sum);
            this.gb_yield.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.gb_yield.ForeColor = System.Drawing.Color.White;
            this.gb_yield.Location = new System.Drawing.Point(1432, 321);
            this.gb_yield.Name = "gb_yield";
            this.gb_yield.Size = new System.Drawing.Size(243, 301);
            this.gb_yield.TabIndex = 2241;
            this.gb_yield.TabStop = false;
            this.gb_yield.Visible = false;
            // 
            // btn_popup_tact
            // 
            this.btn_popup_tact.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_popup_tact.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_popup_tact.ForeColor = System.Drawing.Color.Yellow;
            this.btn_popup_tact.Location = new System.Drawing.Point(931, 821);
            this.btn_popup_tact.Name = "btn_popup_tact";
            this.btn_popup_tact.Size = new System.Drawing.Size(199, 32);
            this.btn_popup_tact.TabIndex = 1998;
            this.btn_popup_tact.Text = "모듈별 택타임";
            this.btn_popup_tact.UseVisualStyleBackColor = true;
            this.btn_popup_tact.Click += new System.EventHandler(this.btn_popup_tact_Click);
            // 
            // btn_door_status
            // 
            this.btn_door_status.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_door_status.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_door_status.ForeColor = System.Drawing.Color.Yellow;
            this.btn_door_status.Location = new System.Drawing.Point(931, 862);
            this.btn_door_status.Name = "btn_door_status";
            this.btn_door_status.Size = new System.Drawing.Size(199, 32);
            this.btn_door_status.TabIndex = 2229;
            this.btn_door_status.Tag = "CW";
            this.btn_door_status.Text = "DOOR 및 EMO 상태";
            this.btn_door_status.UseVisualStyleBackColor = true;
            this.btn_door_status.Click += new System.EventHandler(this.btn_door_status_Click);
            // 
            // button24
            // 
            this.button24.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.button24.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button24.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.button24.ForeColor = System.Drawing.Color.Yellow;
            this.button24.Location = new System.Drawing.Point(729, 202);
            this.button24.Name = "button24";
            this.button24.Size = new System.Drawing.Size(400, 37);
            this.button24.TabIndex = 2274;
            this.button24.Text = "Opening RadiusB";
            this.button24.UseVisualStyleBackColor = false;
            // 
            // bufferedImageViewer2
            // 
            this.bufferedImageViewer2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.bufferedImageViewer2.ImagePath = null;
            this.bufferedImageViewer2.Location = new System.Drawing.Point(729, 245);
            this.bufferedImageViewer2.Name = "bufferedImageViewer2";
            this.bufferedImageViewer2.Size = new System.Drawing.Size(400, 250);
            this.bufferedImageViewer2.TabIndex = 2273;
            this.bufferedImageViewer2.TabStop = false;
            // 
            // bufferedImageViewer1
            // 
            this.bufferedImageViewer1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.bufferedImageViewer1.ImagePath = null;
            this.bufferedImageViewer1.Location = new System.Drawing.Point(323, 245);
            this.bufferedImageViewer1.Name = "bufferedImageViewer1";
            this.bufferedImageViewer1.Size = new System.Drawing.Size(400, 250);
            this.bufferedImageViewer1.TabIndex = 2272;
            this.bufferedImageViewer1.TabStop = false;
            // 
            // button23
            // 
            this.button23.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.button23.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button23.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.button23.ForeColor = System.Drawing.Color.Yellow;
            this.button23.Location = new System.Drawing.Point(323, 202);
            this.button23.Name = "button23";
            this.button23.Size = new System.Drawing.Size(400, 37);
            this.button23.TabIndex = 2271;
            this.button23.Text = "Opening RadiusA";
            this.button23.UseVisualStyleBackColor = false;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.DimGray;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.ForeColor = System.Drawing.Color.Yellow;
            this.label3.Location = new System.Drawing.Point(50, 200);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(267, 25);
            this.label3.TabIndex = 2270;
            this.label3.Text = "3D Scanner";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel22
            // 
            this.panel22.BackColor = System.Drawing.Color.White;
            this.panel22.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel22.Controls.Add(this.pn_3d_scan_inspection);
            this.panel22.Controls.Add(this.pictureBox4);
            this.panel22.Controls.Add(this.pn_ins_stageb);
            this.panel22.Location = new System.Drawing.Point(50, 231);
            this.panel22.Name = "panel22";
            this.panel22.Size = new System.Drawing.Size(267, 191);
            this.panel22.TabIndex = 2269;
            // 
            // pn_3d_scan_inspection
            // 
            this.pn_3d_scan_inspection.BackColor = System.Drawing.Color.Lime;
            this.pn_3d_scan_inspection.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pn_3d_scan_inspection.Location = new System.Drawing.Point(195, 39);
            this.pn_3d_scan_inspection.Name = "pn_3d_scan_inspection";
            this.pn_3d_scan_inspection.Size = new System.Drawing.Size(31, 8);
            this.pn_3d_scan_inspection.TabIndex = 2241;
            // 
            // pictureBox4
            // 
            this.pictureBox4.ErrorImage = global::GUI.Properties.Resources.carmera;
            this.pictureBox4.Image = global::GUI.Properties.Resources.carmera;
            this.pictureBox4.Location = new System.Drawing.Point(195, 6);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(31, 33);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox4.TabIndex = 2242;
            this.pictureBox4.TabStop = false;
            // 
            // pn_ins_stageb
            // 
            this.pn_ins_stageb.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.pn_ins_stageb.Controls.Add(this.label57);
            this.pn_ins_stageb.Controls.Add(this.label58);
            this.pn_ins_stageb.Controls.Add(this.label60);
            this.pn_ins_stageb.Controls.Add(this.lb_title_ins_stageb);
            this.pn_ins_stageb.Controls.Add(this.led_ins_stageb);
            this.pn_ins_stageb.Controls.Add(this.panel28);
            this.pn_ins_stageb.Controls.Add(this.panel29);
            this.pn_ins_stageb.Controls.Add(this.grid1);
            this.pn_ins_stageb.Location = new System.Drawing.Point(4, 78);
            this.pn_ins_stageb.Name = "pn_ins_stageb";
            this.pn_ins_stageb.Size = new System.Drawing.Size(152, 54);
            this.pn_ins_stageb.TabIndex = 2289;
            // 
            // label57
            // 
            this.label57.AutoSize = true;
            this.label57.Font = new System.Drawing.Font("맑은 고딕", 5.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.label57.ForeColor = System.Drawing.Color.Black;
            this.label57.Location = new System.Drawing.Point(72, 30);
            this.label57.Name = "label57";
            this.label57.Size = new System.Drawing.Size(61, 11);
            this.label57.TabIndex = 2292;
            this.label57.Text = "Z[0] : 100.000";
            // 
            // label58
            // 
            this.label58.AutoSize = true;
            this.label58.Font = new System.Drawing.Font("맑은 고딕", 5.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.label58.ForeColor = System.Drawing.Color.Black;
            this.label58.Location = new System.Drawing.Point(72, 19);
            this.label58.Name = "label58";
            this.label58.Size = new System.Drawing.Size(61, 11);
            this.label58.TabIndex = 2291;
            this.label58.Text = "X[0] : 100.000";
            // 
            // label60
            // 
            this.label60.AutoSize = true;
            this.label60.Font = new System.Drawing.Font("맑은 고딕", 5.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.label60.ForeColor = System.Drawing.Color.Black;
            this.label60.Location = new System.Drawing.Point(2, 40);
            this.label60.Name = "label60";
            this.label60.Size = new System.Drawing.Size(84, 11);
            this.label60.TabIndex = 2290;
            this.label60.Text = "InspectionTelecentric";
            // 
            // lb_title_ins_stageb
            // 
            this.lb_title_ins_stageb.AutoSize = true;
            this.lb_title_ins_stageb.Font = new System.Drawing.Font("맑은 고딕", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.lb_title_ins_stageb.ForeColor = System.Drawing.Color.Black;
            this.lb_title_ins_stageb.Location = new System.Drawing.Point(52, 5);
            this.lb_title_ins_stageb.Name = "lb_title_ins_stageb";
            this.lb_title_ins_stageb.Size = new System.Drawing.Size(66, 13);
            this.lb_title_ins_stageb.TabIndex = 2289;
            this.lb_title_ins_stageb.Text = "INS_StageB";
            // 
            // led_ins_stageb
            // 
            this.led_ins_stageb.Color_Off = System.Drawing.Color.Empty;
            this.led_ins_stageb.Color_On = System.Drawing.Color.Lime;
            this.led_ins_stageb.Location = new System.Drawing.Point(51, 22);
            this.led_ins_stageb.Name = "led_ins_stageb";
            this.led_ins_stageb.On = true;
            this.led_ins_stageb.Size = new System.Drawing.Size(15, 16);
            this.led_ins_stageb.TabIndex = 2288;
            // 
            // panel28
            // 
            this.panel28.BackColor = System.Drawing.Color.Blue;
            this.panel28.Location = new System.Drawing.Point(3, 32);
            this.panel28.Name = "panel28";
            this.panel28.Size = new System.Drawing.Size(42, 5);
            this.panel28.TabIndex = 2287;
            // 
            // panel29
            // 
            this.panel29.BackColor = System.Drawing.Color.Blue;
            this.panel29.Location = new System.Drawing.Point(3, 5);
            this.panel29.Name = "panel29";
            this.panel29.Size = new System.Drawing.Size(42, 5);
            this.panel29.TabIndex = 2287;
            // 
            // grid1
            // 
            this.grid1._Config_File_Link = "";
            this.grid1._Config_File_Open = false;
            this.grid1._Count_Col = 1;
            this.grid1._Count_Row = 1;
            this.grid1._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid1._Design")));
            this.grid1._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid1._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid1._Drag_Box_Show = false;
            this.grid1._Error_MessageBox_Show = false;
            this.grid1._Fixed_Cols = 0;
            this.grid1._Fixed_Rows = 0;
            this.grid1._Scroll_Horizontal = false;
            this.grid1._Scroll_Vertical = false;
            this.grid1._Selection_Mode = SourceGrid2.GridSelectionMode.None;
            this.grid1.AutoSizeMinHeight = 20;
            this.grid1.AutoSizeMinWidth = 20;
            this.grid1.AutoStretchColumnsToFitWidth = false;
            this.grid1.AutoStretchRowsToFitHeight = false;
            this.grid1.BackColor = System.Drawing.Color.White;
            this.grid1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid1.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid1.CustomSort = false;
            this.grid1.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid1.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid1.GridToolTipActive = true;
            this.grid1.Location = new System.Drawing.Point(3, 10);
            this.grid1.Name = "grid1";
            this.grid1.Size = new System.Drawing.Size(42, 22);
            this.grid1.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid1.TabIndex = 1264;
            // 
            // pn_openr_a_inspection
            // 
            this.pn_openr_a_inspection.BackColor = System.Drawing.Color.Lime;
            this.pn_openr_a_inspection.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pn_openr_a_inspection.Location = new System.Drawing.Point(253, 36);
            this.pn_openr_a_inspection.Name = "pn_openr_a_inspection";
            this.pn_openr_a_inspection.Size = new System.Drawing.Size(31, 8);
            this.pn_openr_a_inspection.TabIndex = 1790;
            // 
            // pictureBox11
            // 
            this.pictureBox11.ErrorImage = global::GUI.Properties.Resources.carmera;
            this.pictureBox11.Image = global::GUI.Properties.Resources.carmera;
            this.pictureBox11.Location = new System.Drawing.Point(253, 3);
            this.pictureBox11.Name = "pictureBox11";
            this.pictureBox11.Size = new System.Drawing.Size(31, 33);
            this.pictureBox11.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox11.TabIndex = 2240;
            this.pictureBox11.TabStop = false;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.DimGray;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label2.ForeColor = System.Drawing.Color.Yellow;
            this.label2.Location = new System.Drawing.Point(945, 11);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(179, 23);
            this.label2.TabIndex = 2267;
            this.label2.Text = "Long DisplacementB";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.DimGray;
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label7.ForeColor = System.Drawing.Color.Yellow;
            this.label7.Location = new System.Drawing.Point(587, 11);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(179, 23);
            this.label7.TabIndex = 2265;
            this.label7.Text = "Short Displacement";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // led2
            // 
            this.led2.Color_Off = System.Drawing.Color.Empty;
            this.led2.Color_On = System.Drawing.Color.Lime;
            this.led2.Location = new System.Drawing.Point(648, 114);
            this.led2.Name = "led2";
            this.led2.On = true;
            this.led2.Size = new System.Drawing.Size(15, 16);
            this.led2.TabIndex = 2248;
            // 
            // led1
            // 
            this.led1.Color_Off = System.Drawing.Color.Empty;
            this.led1.Color_On = System.Drawing.Color.Lime;
            this.led1.Location = new System.Drawing.Point(648, 19);
            this.led1.Name = "led1";
            this.led1.On = true;
            this.led1.Size = new System.Drawing.Size(15, 16);
            this.led1.TabIndex = 2239;
            // 
            // pictureBox9
            // 
            this.pictureBox9.ErrorImage = global::GUI.Properties.Resources.HL_G2;
            this.pictureBox9.Image = global::GUI.Properties.Resources.HL_G21;
            this.pictureBox9.Location = new System.Drawing.Point(611, 114);
            this.pictureBox9.Name = "pictureBox9";
            this.pictureBox9.Size = new System.Drawing.Size(31, 33);
            this.pictureBox9.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox9.TabIndex = 2247;
            this.pictureBox9.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.ErrorImage = global::GUI.Properties.Resources.HL_G2;
            this.pictureBox2.Image = global::GUI.Properties.Resources.HL_G21;
            this.pictureBox2.Location = new System.Drawing.Point(611, 3);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(31, 33);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 2238;
            this.pictureBox2.TabStop = false;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.DimGray;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label5.ForeColor = System.Drawing.Color.Yellow;
            this.label5.Location = new System.Drawing.Point(766, 11);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(179, 23);
            this.label5.TabIndex = 2264;
            this.label5.Text = "Opening RadiusB";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.DimGray;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label4.ForeColor = System.Drawing.Color.Yellow;
            this.label4.Location = new System.Drawing.Point(408, 11);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(179, 23);
            this.label4.TabIndex = 2262;
            this.label4.Text = "Telecentric";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.DimGray;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.ForeColor = System.Drawing.Color.Yellow;
            this.label1.Location = new System.Drawing.Point(229, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(179, 23);
            this.label1.TabIndex = 2260;
            this.label1.Text = "Opening RadiusA";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.DimGray;
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label6.ForeColor = System.Drawing.Color.Yellow;
            this.label6.Location = new System.Drawing.Point(50, 11);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(179, 23);
            this.label6.TabIndex = 2257;
            this.label6.Text = "Long DisplacementA";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.pn_openr_b_inspection);
            this.panel2.Controls.Add(this.pictureBox6);
            this.panel2.Controls.Add(this.pn_telecentric_inspection);
            this.panel2.Controls.Add(this.pictureBox5);
            this.panel2.Controls.Add(this.pictureBox1);
            this.panel2.Controls.Add(this.pn_openr_a_inspection);
            this.panel2.Controls.Add(this.pictureBox11);
            this.panel2.Controls.Add(this.led3);
            this.panel2.Controls.Add(this.led2);
            this.panel2.Controls.Add(this.pn_ins_stagea);
            this.panel2.Controls.Add(this.led1);
            this.panel2.Controls.Add(this.pictureBox3);
            this.panel2.Controls.Add(this.pictureBox9);
            this.panel2.Controls.Add(this.pictureBox2);
            this.panel2.Controls.Add(this.led_tray_transfer_up);
            this.panel2.Location = new System.Drawing.Point(50, 37);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1074, 152);
            this.panel2.TabIndex = 2258;
            // 
            // pn_openr_b_inspection
            // 
            this.pn_openr_b_inspection.BackColor = System.Drawing.Color.Lime;
            this.pn_openr_b_inspection.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pn_openr_b_inspection.Location = new System.Drawing.Point(782, 36);
            this.pn_openr_b_inspection.Name = "pn_openr_b_inspection";
            this.pn_openr_b_inspection.Size = new System.Drawing.Size(31, 8);
            this.pn_openr_b_inspection.TabIndex = 2293;
            // 
            // pictureBox6
            // 
            this.pictureBox6.ErrorImage = global::GUI.Properties.Resources.carmera;
            this.pictureBox6.Image = global::GUI.Properties.Resources.carmera;
            this.pictureBox6.Location = new System.Drawing.Point(782, 3);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Size = new System.Drawing.Size(31, 33);
            this.pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox6.TabIndex = 2294;
            this.pictureBox6.TabStop = false;
            // 
            // pn_telecentric_inspection
            // 
            this.pn_telecentric_inspection.BackColor = System.Drawing.Color.Lime;
            this.pn_telecentric_inspection.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pn_telecentric_inspection.Location = new System.Drawing.Point(427, 36);
            this.pn_telecentric_inspection.Name = "pn_telecentric_inspection";
            this.pn_telecentric_inspection.Size = new System.Drawing.Size(31, 8);
            this.pn_telecentric_inspection.TabIndex = 2291;
            // 
            // pictureBox5
            // 
            this.pictureBox5.ErrorImage = global::GUI.Properties.Resources.carmera;
            this.pictureBox5.Image = global::GUI.Properties.Resources.carmera;
            this.pictureBox5.Location = new System.Drawing.Point(427, 3);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(31, 33);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox5.TabIndex = 2292;
            this.pictureBox5.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.ErrorImage = global::GUI.Properties.Resources.HL_G2;
            this.pictureBox1.Image = global::GUI.Properties.Resources.HL_G21;
            this.pictureBox1.Location = new System.Drawing.Point(924, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(31, 33);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 2290;
            this.pictureBox1.TabStop = false;
            // 
            // led3
            // 
            this.led3.Color_Off = System.Drawing.Color.Empty;
            this.led3.Color_On = System.Drawing.Color.Lime;
            this.led3.Location = new System.Drawing.Point(971, 3);
            this.led3.Name = "led3";
            this.led3.On = true;
            this.led3.Size = new System.Drawing.Size(15, 16);
            this.led3.TabIndex = 2289;
            // 
            // pn_ins_stagea
            // 
            this.pn_ins_stagea.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.pn_ins_stagea.Controls.Add(this.lb_ins_stage_motor);
            this.pn_ins_stagea.Controls.Add(this.lb_ins_stagea_pos);
            this.pn_ins_stagea.Controls.Add(this.lb_title_ins_stagea);
            this.pn_ins_stagea.Controls.Add(this.led_ins_stagea);
            this.pn_ins_stagea.Controls.Add(this.pn_ins_stagea_align2);
            this.pn_ins_stagea.Controls.Add(this.pn_ins_stagea_align1);
            this.pn_ins_stagea.Controls.Add(this.grid_ins_stagea);
            this.pn_ins_stagea.Location = new System.Drawing.Point(0, 55);
            this.pn_ins_stagea.Name = "pn_ins_stagea";
            this.pn_ins_stagea.Size = new System.Drawing.Size(154, 54);
            this.pn_ins_stagea.TabIndex = 2288;
            // 
            // lb_ins_stage_motor
            // 
            this.lb_ins_stage_motor.AutoSize = true;
            this.lb_ins_stage_motor.Font = new System.Drawing.Font("맑은 고딕", 5.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.lb_ins_stage_motor.ForeColor = System.Drawing.Color.Black;
            this.lb_ins_stage_motor.Location = new System.Drawing.Point(72, 19);
            this.lb_ins_stage_motor.Name = "lb_ins_stage_motor";
            this.lb_ins_stage_motor.Size = new System.Drawing.Size(64, 22);
            this.lb_ins_stage_motor.TabIndex = 2291;
            this.lb_ins_stage_motor.Text = "X[0] : 100.000 \r\nZ[0] : 100.000\r\n";
            // 
            // lb_ins_stagea_pos
            // 
            this.lb_ins_stagea_pos.AutoSize = true;
            this.lb_ins_stagea_pos.Font = new System.Drawing.Font("맑은 고딕", 5.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.lb_ins_stagea_pos.ForeColor = System.Drawing.Color.Black;
            this.lb_ins_stagea_pos.Location = new System.Drawing.Point(1, 40);
            this.lb_ins_stagea_pos.Name = "lb_ins_stagea_pos";
            this.lb_ins_stagea_pos.Size = new System.Drawing.Size(152, 11);
            this.lb_ins_stagea_pos.TabIndex = 2290;
            this.lb_ins_stagea_pos.Text = "MeasurementShortDisplacementHeight";
            // 
            // lb_title_ins_stagea
            // 
            this.lb_title_ins_stagea.AutoSize = true;
            this.lb_title_ins_stagea.Font = new System.Drawing.Font("맑은 고딕", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.lb_title_ins_stagea.ForeColor = System.Drawing.Color.Black;
            this.lb_title_ins_stagea.Location = new System.Drawing.Point(52, 5);
            this.lb_title_ins_stagea.Name = "lb_title_ins_stagea";
            this.lb_title_ins_stagea.Size = new System.Drawing.Size(67, 13);
            this.lb_title_ins_stagea.TabIndex = 2289;
            this.lb_title_ins_stagea.Text = "INS_StageA";
            // 
            // led_ins_stagea
            // 
            this.led_ins_stagea.Color_Off = System.Drawing.Color.Empty;
            this.led_ins_stagea.Color_On = System.Drawing.Color.Lime;
            this.led_ins_stagea.Location = new System.Drawing.Point(51, 22);
            this.led_ins_stagea.Name = "led_ins_stagea";
            this.led_ins_stagea.On = true;
            this.led_ins_stagea.Size = new System.Drawing.Size(15, 16);
            this.led_ins_stagea.TabIndex = 2288;
            // 
            // pn_ins_stagea_align2
            // 
            this.pn_ins_stagea_align2.BackColor = System.Drawing.Color.Blue;
            this.pn_ins_stagea_align2.Location = new System.Drawing.Point(3, 32);
            this.pn_ins_stagea_align2.Name = "pn_ins_stagea_align2";
            this.pn_ins_stagea_align2.Size = new System.Drawing.Size(42, 5);
            this.pn_ins_stagea_align2.TabIndex = 2287;
            // 
            // pn_ins_stagea_align1
            // 
            this.pn_ins_stagea_align1.BackColor = System.Drawing.Color.Blue;
            this.pn_ins_stagea_align1.Location = new System.Drawing.Point(3, 5);
            this.pn_ins_stagea_align1.Name = "pn_ins_stagea_align1";
            this.pn_ins_stagea_align1.Size = new System.Drawing.Size(42, 5);
            this.pn_ins_stagea_align1.TabIndex = 2287;
            // 
            // grid_ins_stagea
            // 
            this.grid_ins_stagea._Config_File_Link = "";
            this.grid_ins_stagea._Config_File_Open = false;
            this.grid_ins_stagea._Count_Col = 1;
            this.grid_ins_stagea._Count_Row = 1;
            this.grid_ins_stagea._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_ins_stagea._Design")));
            this.grid_ins_stagea._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid_ins_stagea._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid_ins_stagea._Drag_Box_Show = false;
            this.grid_ins_stagea._Error_MessageBox_Show = false;
            this.grid_ins_stagea._Fixed_Cols = 0;
            this.grid_ins_stagea._Fixed_Rows = 0;
            this.grid_ins_stagea._Scroll_Horizontal = false;
            this.grid_ins_stagea._Scroll_Vertical = false;
            this.grid_ins_stagea._Selection_Mode = SourceGrid2.GridSelectionMode.None;
            this.grid_ins_stagea.AutoSizeMinHeight = 20;
            this.grid_ins_stagea.AutoSizeMinWidth = 20;
            this.grid_ins_stagea.AutoStretchColumnsToFitWidth = false;
            this.grid_ins_stagea.AutoStretchRowsToFitHeight = false;
            this.grid_ins_stagea.BackColor = System.Drawing.Color.White;
            this.grid_ins_stagea.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid_ins_stagea.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid_ins_stagea.CustomSort = false;
            this.grid_ins_stagea.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid_ins_stagea.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid_ins_stagea.GridToolTipActive = true;
            this.grid_ins_stagea.Location = new System.Drawing.Point(3, 10);
            this.grid_ins_stagea.Name = "grid_ins_stagea";
            this.grid_ins_stagea.Size = new System.Drawing.Size(42, 22);
            this.grid_ins_stagea.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid_ins_stagea.TabIndex = 1264;
            // 
            // pictureBox3
            // 
            this.pictureBox3.ErrorImage = global::GUI.Properties.Resources.HL_G2;
            this.pictureBox3.Image = global::GUI.Properties.Resources.HL_G21;
            this.pictureBox3.Location = new System.Drawing.Point(69, 3);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(31, 33);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox3.TabIndex = 2238;
            this.pictureBox3.TabStop = false;
            // 
            // led_tray_transfer_up
            // 
            this.led_tray_transfer_up.Color_Off = System.Drawing.Color.Empty;
            this.led_tray_transfer_up.Color_On = System.Drawing.Color.Lime;
            this.led_tray_transfer_up.Location = new System.Drawing.Point(116, 3);
            this.led_tray_transfer_up.Name = "led_tray_transfer_up";
            this.led_tray_transfer_up.On = true;
            this.led_tray_transfer_up.Size = new System.Drawing.Size(15, 16);
            this.led_tray_transfer_up.TabIndex = 1768;
            // 
            // grid_short_displacement_result
            // 
            this.grid_short_displacement_result._Config_File_Link = "GUI\\file\\cfg\\xgu_grid_long_displacementa_result.cfg";
            this.grid_short_displacement_result._Config_File_Open = false;
            this.grid_short_displacement_result._Count_Col = 2;
            this.grid_short_displacement_result._Count_Row = 9;
            this.grid_short_displacement_result._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_short_displacement_result._Design")));
            this.grid_short_displacement_result._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid_short_displacement_result._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid_short_displacement_result._Drag_Box_Show = false;
            this.grid_short_displacement_result._Error_MessageBox_Show = false;
            this.grid_short_displacement_result._Fixed_Cols = 0;
            this.grid_short_displacement_result._Fixed_Rows = 1;
            this.grid_short_displacement_result._Scroll_Horizontal = false;
            this.grid_short_displacement_result._Scroll_Vertical = false;
            this.grid_short_displacement_result._Selection_Mode = SourceGrid2.GridSelectionMode.None;
            this.grid_short_displacement_result.AutoSizeMinHeight = 10;
            this.grid_short_displacement_result.AutoSizeMinWidth = 10;
            this.grid_short_displacement_result.AutoStretchColumnsToFitWidth = false;
            this.grid_short_displacement_result.AutoStretchRowsToFitHeight = false;
            this.grid_short_displacement_result.BackColor = System.Drawing.Color.White;
            this.grid_short_displacement_result.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid_short_displacement_result.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid_short_displacement_result.CustomSort = false;
            this.grid_short_displacement_result.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid_short_displacement_result.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid_short_displacement_result.GridToolTipActive = true;
            this.grid_short_displacement_result.Location = new System.Drawing.Point(50, 690);
            this.grid_short_displacement_result.Name = "grid_short_displacement_result";
            this.grid_short_displacement_result.Size = new System.Drawing.Size(192, 245);
            this.grid_short_displacement_result.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid_short_displacement_result.TabIndex = 2279;
            // 
            // button26
            // 
            this.button26.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.button26.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button26.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.button26.ForeColor = System.Drawing.Color.Yellow;
            this.button26.Location = new System.Drawing.Point(728, 513);
            this.button26.Name = "button26";
            this.button26.Size = new System.Drawing.Size(400, 37);
            this.button26.TabIndex = 2278;
            this.button26.Text = "3D Line Scan";
            this.button26.UseVisualStyleBackColor = false;
            // 
            // button25
            // 
            this.button25.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.button25.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button25.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.button25.ForeColor = System.Drawing.Color.Yellow;
            this.button25.Location = new System.Drawing.Point(322, 513);
            this.button25.Name = "button25";
            this.button25.Size = new System.Drawing.Size(400, 37);
            this.button25.TabIndex = 2277;
            this.button25.Text = "Telecentric";
            this.button25.UseVisualStyleBackColor = false;
            // 
            // bufferedImageViewer3
            // 
            this.bufferedImageViewer3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.bufferedImageViewer3.ImagePath = null;
            this.bufferedImageViewer3.Location = new System.Drawing.Point(728, 556);
            this.bufferedImageViewer3.Name = "bufferedImageViewer3";
            this.bufferedImageViewer3.Size = new System.Drawing.Size(400, 250);
            this.bufferedImageViewer3.TabIndex = 2276;
            this.bufferedImageViewer3.TabStop = false;
            // 
            // pic_side1_0_01
            // 
            this.pic_side1_0_01.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_side1_0_01.ImagePath = null;
            this.pic_side1_0_01.Location = new System.Drawing.Point(322, 556);
            this.pic_side1_0_01.Name = "pic_side1_0_01";
            this.pic_side1_0_01.Size = new System.Drawing.Size(400, 250);
            this.pic_side1_0_01.TabIndex = 2275;
            this.pic_side1_0_01.TabStop = false;
            // 
            // grid_long_displacement_result
            // 
            this.grid_long_displacement_result._Config_File_Link = "GUI\\file\\cfg\\xgu_grid_long_displacementa_result.cfg";
            this.grid_long_displacement_result._Config_File_Open = false;
            this.grid_long_displacement_result._Count_Col = 2;
            this.grid_long_displacement_result._Count_Row = 8;
            this.grid_long_displacement_result._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_long_displacement_result._Design")));
            this.grid_long_displacement_result._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid_long_displacement_result._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid_long_displacement_result._Drag_Box_Show = false;
            this.grid_long_displacement_result._Error_MessageBox_Show = false;
            this.grid_long_displacement_result._Fixed_Cols = 0;
            this.grid_long_displacement_result._Fixed_Rows = 1;
            this.grid_long_displacement_result._Scroll_Horizontal = false;
            this.grid_long_displacement_result._Scroll_Vertical = false;
            this.grid_long_displacement_result._Selection_Mode = SourceGrid2.GridSelectionMode.None;
            this.grid_long_displacement_result.AutoSizeMinHeight = 10;
            this.grid_long_displacement_result.AutoSizeMinWidth = 10;
            this.grid_long_displacement_result.AutoStretchColumnsToFitWidth = false;
            this.grid_long_displacement_result.AutoStretchRowsToFitHeight = false;
            this.grid_long_displacement_result.BackColor = System.Drawing.Color.White;
            this.grid_long_displacement_result.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid_long_displacement_result.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid_long_displacement_result.CustomSort = false;
            this.grid_long_displacement_result.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid_long_displacement_result.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid_long_displacement_result.GridToolTipActive = true;
            this.grid_long_displacement_result.Location = new System.Drawing.Point(50, 453);
            this.grid_long_displacement_result.Name = "grid_long_displacement_result";
            this.grid_long_displacement_result.Size = new System.Drawing.Size(192, 218);
            this.grid_long_displacement_result.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid_long_displacement_result.TabIndex = 2280;
            // 
            // Operation_Main
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.ClientSize = new System.Drawing.Size(1770, 1000);
            this.ControlBox = false;
            this.Controls.Add(this.grid_long_displacement_result);
            this.Controls.Add(this.grid_short_displacement_result);
            this.Controls.Add(this.button26);
            this.Controls.Add(this.button25);
            this.Controls.Add(this.bufferedImageViewer3);
            this.Controls.Add(this.pic_side1_0_01);
            this.Controls.Add(this.button24);
            this.Controls.Add(this.bufferedImageViewer2);
            this.Controls.Add(this.bufferedImageViewer1);
            this.Controls.Add(this.button23);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.panel22);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.gb_system_operation);
            this.Controls.Add(this.gb_system_mode);
            this.Controls.Add(this.gb_lot_control);
            this.Controls.Add(this.gb_yield);
            this.Controls.Add(this.btn_door_status);
            this.Controls.Add(this.btn_cylinder);
            this.Controls.Add(this.btn_setting);
            this.Controls.Add(this.btn_popup_tact);
            this.Controls.Add(this.grid_yield);
            this.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Operation_Main";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "23";
            this.Load += new System.EventHandler(this.Operation_Main_Load);
            this.VisibleChanged += new System.EventHandler(this.Operation_Main_VisibleChanged);
            ((System.ComponentModel.ISupportInitialize)(this.grid_yield)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_model)).EndInit();
            this.gb_system_operation.ResumeLayout(false);
            this.gb_system_operation.PerformLayout();
            this.gb_system_mode.ResumeLayout(false);
            this.gb_lot_control.ResumeLayout(false);
            this.gb_lot_control.PerformLayout();
            this.gb_yield.ResumeLayout(false);
            this.gb_yield.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bufferedImageViewer2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bufferedImageViewer1)).EndInit();
            this.panel22.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            this.pn_ins_stageb.ResumeLayout(false);
            this.pn_ins_stageb.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox11)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.pn_ins_stagea.ResumeLayout(false);
            this.pn_ins_stagea.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_ins_stagea)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_short_displacement_result)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bufferedImageViewer3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_side1_0_01)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_long_displacement_result)).EndInit();
            this.ResumeLayout(false);

		}

		#endregion
		private System.Windows.Forms.Timer tmr_update;
        private System.Windows.Forms.Timer tmr_lot_operation_mode_change;
        private System.Windows.Forms.Timer tmr_image_motor;
        private System.Windows.Forms.Timer tmr_reason;
        private System.Windows.Forms.Button btn_cylinder;
        private System.Windows.Forms.Button btn_setting;
        private EF.Controls.Grid grid_yield;
        private System.Windows.Forms.Button btn_yield_reset;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lb_recipe_info_3d_scan;
        private System.Windows.Forms.Label lb_recipe_info_telecentric;
        private System.Windows.Forms.Label lb_recipe_info_openr_b;
        private System.Windows.Forms.Label lb_recipe_info_openr_a;
        private System.Windows.Forms.Label lb_lot_info_skip_3d_scan;
        private System.Windows.Forms.Button btn_lot_info_recipe;
        private System.Windows.Forms.Label lb_lot_info_recipe;
        private System.Windows.Forms.Label lb_lot_info_skip_telecentric;
        private System.Windows.Forms.Label lb_lot_info_skip_openr_a;
        private System.Windows.Forms.Label lb_lot_info_skip_openr_b;
        private System.Windows.Forms.GroupBox gb_system_operation;
        private System.Windows.Forms.Button btn_cycle_stop;
        private System.Windows.Forms.Label label89;
        private System.Windows.Forms.Button btn_system_operation_mode;
        private System.Windows.Forms.GroupBox gb_system_mode;
        private System.Windows.Forms.Label lb_system_mode;
        private System.Windows.Forms.Button btn_system_auto;
        private System.Windows.Forms.Button btn_system_maint;
        private System.Windows.Forms.GroupBox gb_lot_control;
        private EF.Controls.LED led_eqp_initialize;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Button btn_lot_start;
        private System.Windows.Forms.Button btn_lot_pause;
        private System.Windows.Forms.Button btn_lot_end;
        private System.Windows.Forms.Label lb_lot_status;
        private System.Windows.Forms.Button btn_lot_resume;
        private System.Windows.Forms.Button btn_lot_lotend;
        private System.Windows.Forms.PictureBox pictureBox_model;
        private EF.Controls.LED_Counter lc_total_sum;
        private System.Windows.Forms.Label label118;
        private EF.Controls.LED_Counter lc_total_ok;
        private EF.Controls.LED_Counter lc_yield;
        private EF.Controls.LED_Counter lc_total_ng;
        private System.Windows.Forms.Label lb_total_input;
        private EF.Controls.LED_Counter lc_spm;
        private System.Windows.Forms.Label lb_title_yield;
        private System.Windows.Forms.Label lb_total_ng_box;
        private System.Windows.Forms.Label lb_total_ok_box;
        private System.Windows.Forms.GroupBox gb_yield;
        private System.Windows.Forms.Button btn_popup_tact;
        private System.Windows.Forms.Button btn_door_status;
        private System.Windows.Forms.Button button24;
        private BufferedImageViewer bufferedImageViewer2;
        private BufferedImageViewer bufferedImageViewer1;
        private System.Windows.Forms.Button button23;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel22;
        private System.Windows.Forms.Panel pn_ins_stageb;
        private System.Windows.Forms.Label label57;
        private System.Windows.Forms.Label label58;
        private System.Windows.Forms.Label label60;
        private System.Windows.Forms.Label lb_title_ins_stageb;
        private EF.Controls.LED led_ins_stageb;
        private System.Windows.Forms.Panel panel28;
        private System.Windows.Forms.Panel panel29;
        private EF.Controls.Grid grid1;
        private System.Windows.Forms.Panel pn_openr_a_inspection;
        private System.Windows.Forms.PictureBox pictureBox11;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label7;
        private EF.Controls.LED led2;
        private EF.Controls.LED led1;
        private System.Windows.Forms.PictureBox pictureBox9;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel pn_ins_stagea;
        private System.Windows.Forms.Label lb_ins_stage_motor;
        private System.Windows.Forms.Label lb_ins_stagea_pos;
        private System.Windows.Forms.Label lb_title_ins_stagea;
        private EF.Controls.LED led_ins_stagea;
        private System.Windows.Forms.Panel pn_ins_stagea_align2;
        private System.Windows.Forms.Panel pn_ins_stagea_align1;
        private EF.Controls.Grid grid_ins_stagea;
        private System.Windows.Forms.PictureBox pictureBox3;
        private EF.Controls.LED led_tray_transfer_up;
        private EF.Controls.Grid grid_short_displacement_result;
        private System.Windows.Forms.Button button26;
        private System.Windows.Forms.Button button25;
        private BufferedImageViewer bufferedImageViewer3;
        private BufferedImageViewer pic_side1_0_01;
        private EF.Controls.Grid grid_long_displacement_result;
        private System.Windows.Forms.PictureBox pictureBox1;
        private EF.Controls.LED led3;
        private System.Windows.Forms.Panel pn_3d_scan_inspection;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.Panel pn_openr_b_inspection;
        private System.Windows.Forms.PictureBox pictureBox6;
        private System.Windows.Forms.Panel pn_telecentric_inspection;
        private System.Windows.Forms.PictureBox pictureBox5;
    }
}