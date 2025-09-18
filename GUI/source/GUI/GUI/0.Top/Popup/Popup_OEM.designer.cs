
namespace GUI
{
	partial class Popup_OEM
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Popup_OEM));
            this.btn_close = new System.Windows.Forms.Button();
            this.tmr_update = new System.Windows.Forms.Timer(this.components);
            this.groupBox11 = new System.Windows.Forms.GroupBox();
            this.label11 = new System.Windows.Forms.Label();
            this.btn_svm_alarm_all_reset = new System.Windows.Forms.Button();
            this.btn_db_sync_id_modify_possible = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.btn_svm_servo_all_on = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.btn_section_no = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.bnt_make_can_pos = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.btn_make_can = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btn_grab_side1 = new System.Windows.Forms.Button();
            this.btn_recipe_side1 = new System.Windows.Forms.Button();
            this.btn_heart_beat_side1 = new System.Windows.Forms.Button();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.btn_grab_top1 = new System.Windows.Forms.Button();
            this.btn_recipe_top1 = new System.Windows.Forms.Button();
            this.btn_heart_beat_top1 = new System.Windows.Forms.Button();
            this.grid = new EF.Controls.Grid();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.btn_grab_height1 = new System.Windows.Forms.Button();
            this.btn_recipe_height1 = new System.Windows.Forms.Button();
            this.btn_heart_beat_height1 = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btn_grab_side2 = new System.Windows.Forms.Button();
            this.btn_recipe_side2 = new System.Windows.Forms.Button();
            this.btn_heart_beat_side2 = new System.Windows.Forms.Button();
            this.btn_make_lotid = new System.Windows.Forms.Button();
            this.btn_make_trayid = new System.Windows.Forms.Button();
            this.btn_select_recipe = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btn_grab_bottom1 = new System.Windows.Forms.Button();
            this.btn_recipe_bottom1 = new System.Windows.Forms.Button();
            this.btn_heart_beat_bottom1 = new System.Windows.Forms.Button();
            this.lb_lot_trayid = new System.Windows.Forms.Label();
            this.lb_lot_recipe = new System.Windows.Forms.Label();
            this.lb_lot_lotid = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label128 = new System.Windows.Forms.Label();
            this.label144 = new System.Windows.Forms.Label();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btn_all_can_tray_move_use = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBox11.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox7.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_close
            // 
            this.btn_close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_close.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_close.ForeColor = System.Drawing.Color.White;
            this.btn_close.Location = new System.Drawing.Point(451, 581);
            this.btn_close.Name = "btn_close";
            this.btn_close.Size = new System.Drawing.Size(236, 35);
            this.btn_close.TabIndex = 6;
            this.btn_close.Text = "CLOSE";
            this.btn_close.UseVisualStyleBackColor = true;
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
            // 
            // tmr_update
            // 
            this.tmr_update.Interval = 333;
            this.tmr_update.Tick += new System.EventHandler(this.tmr_update_Tick);
            // 
            // groupBox11
            // 
            this.groupBox11.Controls.Add(this.label11);
            this.groupBox11.Controls.Add(this.btn_svm_alarm_all_reset);
            this.groupBox11.Controls.Add(this.btn_db_sync_id_modify_possible);
            this.groupBox11.Controls.Add(this.label4);
            this.groupBox11.Controls.Add(this.label8);
            this.groupBox11.Controls.Add(this.btn_svm_servo_all_on);
            this.groupBox11.Controls.Add(this.label2);
            this.groupBox11.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.groupBox11.ForeColor = System.Drawing.Color.Yellow;
            this.groupBox11.Location = new System.Drawing.Point(22, 12);
            this.groupBox11.Name = "groupBox11";
            this.groupBox11.Size = new System.Drawing.Size(365, 127);
            this.groupBox11.TabIndex = 1058;
            this.groupBox11.TabStop = false;
            this.groupBox11.Text = "General";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label11.ForeColor = System.Drawing.Color.White;
            this.label11.Location = new System.Drawing.Point(6, 25);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(0, 21);
            this.label11.TabIndex = 1039;
            // 
            // btn_svm_alarm_all_reset
            // 
            this.btn_svm_alarm_all_reset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_svm_alarm_all_reset.Location = new System.Drawing.Point(271, 57);
            this.btn_svm_alarm_all_reset.Name = "btn_svm_alarm_all_reset";
            this.btn_svm_alarm_all_reset.Size = new System.Drawing.Size(74, 28);
            this.btn_svm_alarm_all_reset.TabIndex = 780;
            this.btn_svm_alarm_all_reset.Tag = "";
            this.btn_svm_alarm_all_reset.Text = "Reset";
            this.btn_svm_alarm_all_reset.UseVisualStyleBackColor = true;
            // 
            // btn_db_sync_id_modify_possible
            // 
            this.btn_db_sync_id_modify_possible.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_db_sync_id_modify_possible.Location = new System.Drawing.Point(271, 23);
            this.btn_db_sync_id_modify_possible.Name = "btn_db_sync_id_modify_possible";
            this.btn_db_sync_id_modify_possible.Size = new System.Drawing.Size(74, 28);
            this.btn_db_sync_id_modify_possible.TabIndex = 774;
            this.btn_db_sync_id_modify_possible.Tag = "";
            this.btn_db_sync_id_modify_possible.Text = "0";
            this.btn_db_sync_id_modify_possible.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(12, 93);
            this.label4.Margin = new System.Windows.Forms.Padding(3, 200, 3, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(165, 17);
            this.label4.TabIndex = 796;
            this.label4.Text = "모터 서보 All On ";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(11, 22);
            this.label8.Margin = new System.Windows.Forms.Padding(3, 200, 3, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(264, 30);
            this.label8.TabIndex = 773;
            this.label8.Text = "캔 정보수정 Page 내 DB 수정 가능 설정";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btn_svm_servo_all_on
            // 
            this.btn_svm_servo_all_on.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_svm_servo_all_on.Location = new System.Drawing.Point(271, 89);
            this.btn_svm_servo_all_on.Name = "btn_svm_servo_all_on";
            this.btn_svm_servo_all_on.Size = new System.Drawing.Size(74, 28);
            this.btn_svm_servo_all_on.TabIndex = 782;
            this.btn_svm_servo_all_on.Tag = "";
            this.btn_svm_servo_all_on.Text = "All On";
            this.btn_svm_servo_all_on.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(12, 60);
            this.label2.Margin = new System.Windows.Forms.Padding(3, 200, 3, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(165, 17);
            this.label2.TabIndex = 795;
            this.label2.Text = "모터 알람 All Reset";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.btn_section_no);
            this.groupBox5.Controls.Add(this.label1);
            this.groupBox5.Controls.Add(this.bnt_make_can_pos);
            this.groupBox5.Controls.Add(this.label7);
            this.groupBox5.Controls.Add(this.btn_make_can);
            this.groupBox5.Controls.Add(this.groupBox1);
            this.groupBox5.Controls.Add(this.groupBox6);
            this.groupBox5.Controls.Add(this.grid);
            this.groupBox5.Controls.Add(this.groupBox4);
            this.groupBox5.Controls.Add(this.groupBox3);
            this.groupBox5.Controls.Add(this.btn_make_lotid);
            this.groupBox5.Controls.Add(this.btn_make_trayid);
            this.groupBox5.Controls.Add(this.btn_select_recipe);
            this.groupBox5.Controls.Add(this.groupBox2);
            this.groupBox5.Controls.Add(this.lb_lot_trayid);
            this.groupBox5.Controls.Add(this.lb_lot_recipe);
            this.groupBox5.Controls.Add(this.lb_lot_lotid);
            this.groupBox5.Controls.Add(this.label9);
            this.groupBox5.Controls.Add(this.label128);
            this.groupBox5.Controls.Add(this.label144);
            this.groupBox5.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.groupBox5.Location = new System.Drawing.Point(22, 157);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(666, 398);
            this.groupBox5.TabIndex = 1054;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Manual Vision Interface Test";
            // 
            // btn_section_no
            // 
            this.btn_section_no.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_section_no.Location = new System.Drawing.Point(244, 177);
            this.btn_section_no.Name = "btn_section_no";
            this.btn_section_no.Size = new System.Drawing.Size(146, 30);
            this.btn_section_no.TabIndex = 27;
            this.btn_section_no.Tag = "";
            this.btn_section_no.Text = "Pos";
            this.btn_section_no.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 183);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(108, 17);
            this.label1.TabIndex = 26;
            this.label1.Text = "Section Number";
            // 
            // bnt_make_can_pos
            // 
            this.bnt_make_can_pos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bnt_make_can_pos.Location = new System.Drawing.Point(114, 141);
            this.bnt_make_can_pos.Name = "bnt_make_can_pos";
            this.bnt_make_can_pos.Size = new System.Drawing.Size(125, 30);
            this.bnt_make_can_pos.TabIndex = 25;
            this.bnt_make_can_pos.Tag = "";
            this.bnt_make_can_pos.Text = "Pos";
            this.bnt_make_can_pos.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 148);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(106, 17);
            this.label7.TabIndex = 24;
            this.label7.Text = "Make CAN Pos ";
            // 
            // btn_make_can
            // 
            this.btn_make_can.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_make_can.Location = new System.Drawing.Point(245, 141);
            this.btn_make_can.Name = "btn_make_can";
            this.btn_make_can.Size = new System.Drawing.Size(146, 30);
            this.btn_make_can.TabIndex = 23;
            this.btn_make_can.Tag = "Side1";
            this.btn_make_can.Text = "Make CAN Information";
            this.btn_make_can.UseVisualStyleBackColor = true;
            this.btn_make_can.Click += new System.EventHandler(this.btn_make_can_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btn_grab_side1);
            this.groupBox1.Controls.Add(this.btn_recipe_side1);
            this.groupBox1.Controls.Add(this.btn_heart_beat_side1);
            this.groupBox1.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.groupBox1.Location = new System.Drawing.Point(268, 243);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(123, 131);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Side1";
            // 
            // btn_grab_side1
            // 
            this.btn_grab_side1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_grab_side1.Location = new System.Drawing.Point(6, 93);
            this.btn_grab_side1.Name = "btn_grab_side1";
            this.btn_grab_side1.Size = new System.Drawing.Size(107, 28);
            this.btn_grab_side1.TabIndex = 2;
            this.btn_grab_side1.Tag = "Side1";
            this.btn_grab_side1.Text = "Grab Start";
            this.btn_grab_side1.UseVisualStyleBackColor = true;
            this.btn_grab_side1.Click += new System.EventHandler(this.btn_grab_start);
            // 
            // btn_recipe_side1
            // 
            this.btn_recipe_side1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_recipe_side1.Location = new System.Drawing.Point(6, 59);
            this.btn_recipe_side1.Name = "btn_recipe_side1";
            this.btn_recipe_side1.Size = new System.Drawing.Size(107, 28);
            this.btn_recipe_side1.TabIndex = 1;
            this.btn_recipe_side1.Tag = "Side1";
            this.btn_recipe_side1.Text = "Recipe ";
            this.btn_recipe_side1.UseVisualStyleBackColor = true;
            this.btn_recipe_side1.Click += new System.EventHandler(this.btn_recipe);
            // 
            // btn_heart_beat_side1
            // 
            this.btn_heart_beat_side1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_heart_beat_side1.Location = new System.Drawing.Point(6, 25);
            this.btn_heart_beat_side1.Name = "btn_heart_beat_side1";
            this.btn_heart_beat_side1.Size = new System.Drawing.Size(107, 28);
            this.btn_heart_beat_side1.TabIndex = 0;
            this.btn_heart_beat_side1.Tag = "Side1";
            this.btn_heart_beat_side1.Text = "Heart Beat";
            this.btn_heart_beat_side1.UseVisualStyleBackColor = true;
            this.btn_heart_beat_side1.Click += new System.EventHandler(this.btn_heart_beat);
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.btn_grab_top1);
            this.groupBox6.Controls.Add(this.btn_recipe_top1);
            this.groupBox6.Controls.Add(this.btn_heart_beat_top1);
            this.groupBox6.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.groupBox6.Location = new System.Drawing.Point(7, 243);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(123, 131);
            this.groupBox6.TabIndex = 11;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Top";
            // 
            // btn_grab_top1
            // 
            this.btn_grab_top1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_grab_top1.Location = new System.Drawing.Point(7, 93);
            this.btn_grab_top1.Name = "btn_grab_top1";
            this.btn_grab_top1.Size = new System.Drawing.Size(107, 28);
            this.btn_grab_top1.TabIndex = 2;
            this.btn_grab_top1.Tag = "Top1";
            this.btn_grab_top1.Text = "Grab Start";
            this.btn_grab_top1.UseVisualStyleBackColor = true;
            this.btn_grab_top1.Click += new System.EventHandler(this.btn_grab_start);
            // 
            // btn_recipe_top1
            // 
            this.btn_recipe_top1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_recipe_top1.Location = new System.Drawing.Point(6, 59);
            this.btn_recipe_top1.Name = "btn_recipe_top1";
            this.btn_recipe_top1.Size = new System.Drawing.Size(107, 28);
            this.btn_recipe_top1.TabIndex = 1;
            this.btn_recipe_top1.Tag = "Top1";
            this.btn_recipe_top1.Text = "Recipe";
            this.btn_recipe_top1.UseVisualStyleBackColor = true;
            this.btn_recipe_top1.Click += new System.EventHandler(this.btn_recipe);
            // 
            // btn_heart_beat_top1
            // 
            this.btn_heart_beat_top1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_heart_beat_top1.Location = new System.Drawing.Point(7, 25);
            this.btn_heart_beat_top1.Name = "btn_heart_beat_top1";
            this.btn_heart_beat_top1.Size = new System.Drawing.Size(107, 28);
            this.btn_heart_beat_top1.TabIndex = 0;
            this.btn_heart_beat_top1.Tag = "Top1";
            this.btn_heart_beat_top1.Text = "Heart Beat";
            this.btn_heart_beat_top1.UseVisualStyleBackColor = true;
            this.btn_heart_beat_top1.Click += new System.EventHandler(this.btn_heart_beat);
            // 
            // grid
            // 
            this.grid._Config_File_Link = "";
            this.grid._Config_File_Open = false;
            this.grid._Count_Col = 2;
            this.grid._Count_Row = 5;
            this.grid._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid._Design")));
            this.grid._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid._Drag_Box_Show = false;
            this.grid._Error_MessageBox_Show = false;
            this.grid._Fixed_Cols = 0;
            this.grid._Fixed_Rows = 0;
            this.grid._Scroll_Horizontal = false;
            this.grid._Scroll_Vertical = false;
            this.grid._Selection_Mode = SourceGrid2.GridSelectionMode.Cell;
            this.grid.AutoSizeMinHeight = 10;
            this.grid.AutoSizeMinWidth = 10;
            this.grid.AutoStretchColumnsToFitWidth = false;
            this.grid.AutoStretchRowsToFitHeight = false;
            this.grid.BackColor = System.Drawing.Color.White;
            this.grid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid.CustomSort = false;
            this.grid.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid.GridToolTipActive = true;
            this.grid.Location = new System.Drawing.Point(447, 29);
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(202, 112);
            this.grid.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid.TabIndex = 22;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.btn_grab_height1);
            this.groupBox4.Controls.Add(this.btn_recipe_height1);
            this.groupBox4.Controls.Add(this.btn_heart_beat_height1);
            this.groupBox4.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.groupBox4.Location = new System.Drawing.Point(526, 243);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(123, 131);
            this.groupBox4.TabIndex = 10;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Height";
            // 
            // btn_grab_height1
            // 
            this.btn_grab_height1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_grab_height1.Location = new System.Drawing.Point(6, 93);
            this.btn_grab_height1.Name = "btn_grab_height1";
            this.btn_grab_height1.Size = new System.Drawing.Size(107, 28);
            this.btn_grab_height1.TabIndex = 2;
            this.btn_grab_height1.Tag = "Height1";
            this.btn_grab_height1.Text = "Grab Start";
            this.btn_grab_height1.UseVisualStyleBackColor = true;
            this.btn_grab_height1.Click += new System.EventHandler(this.btn_grab_start);
            // 
            // btn_recipe_height1
            // 
            this.btn_recipe_height1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_recipe_height1.Location = new System.Drawing.Point(6, 59);
            this.btn_recipe_height1.Name = "btn_recipe_height1";
            this.btn_recipe_height1.Size = new System.Drawing.Size(107, 28);
            this.btn_recipe_height1.TabIndex = 1;
            this.btn_recipe_height1.Tag = "Height1";
            this.btn_recipe_height1.Text = "Recipe ";
            this.btn_recipe_height1.UseVisualStyleBackColor = true;
            this.btn_recipe_height1.Click += new System.EventHandler(this.btn_recipe);
            // 
            // btn_heart_beat_height1
            // 
            this.btn_heart_beat_height1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_heart_beat_height1.Location = new System.Drawing.Point(6, 25);
            this.btn_heart_beat_height1.Name = "btn_heart_beat_height1";
            this.btn_heart_beat_height1.Size = new System.Drawing.Size(107, 28);
            this.btn_heart_beat_height1.TabIndex = 0;
            this.btn_heart_beat_height1.Tag = "Height1";
            this.btn_heart_beat_height1.Text = "Heart Beat";
            this.btn_heart_beat_height1.UseVisualStyleBackColor = true;
            this.btn_heart_beat_height1.Click += new System.EventHandler(this.btn_heart_beat);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btn_grab_side2);
            this.groupBox3.Controls.Add(this.btn_recipe_side2);
            this.groupBox3.Controls.Add(this.btn_heart_beat_side2);
            this.groupBox3.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.groupBox3.Location = new System.Drawing.Point(397, 243);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(123, 131);
            this.groupBox3.TabIndex = 9;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Side2";
            // 
            // btn_grab_side2
            // 
            this.btn_grab_side2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_grab_side2.Location = new System.Drawing.Point(6, 93);
            this.btn_grab_side2.Name = "btn_grab_side2";
            this.btn_grab_side2.Size = new System.Drawing.Size(107, 28);
            this.btn_grab_side2.TabIndex = 2;
            this.btn_grab_side2.Tag = "Side2";
            this.btn_grab_side2.Text = "Grab Start";
            this.btn_grab_side2.UseVisualStyleBackColor = true;
            this.btn_grab_side2.Click += new System.EventHandler(this.btn_grab_start);
            // 
            // btn_recipe_side2
            // 
            this.btn_recipe_side2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_recipe_side2.Location = new System.Drawing.Point(6, 59);
            this.btn_recipe_side2.Name = "btn_recipe_side2";
            this.btn_recipe_side2.Size = new System.Drawing.Size(107, 28);
            this.btn_recipe_side2.TabIndex = 1;
            this.btn_recipe_side2.Tag = "Side2";
            this.btn_recipe_side2.Text = "Recipe ";
            this.btn_recipe_side2.UseVisualStyleBackColor = true;
            this.btn_recipe_side2.Click += new System.EventHandler(this.btn_recipe);
            // 
            // btn_heart_beat_side2
            // 
            this.btn_heart_beat_side2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_heart_beat_side2.Location = new System.Drawing.Point(6, 25);
            this.btn_heart_beat_side2.Name = "btn_heart_beat_side2";
            this.btn_heart_beat_side2.Size = new System.Drawing.Size(107, 28);
            this.btn_heart_beat_side2.TabIndex = 0;
            this.btn_heart_beat_side2.Tag = "Side2";
            this.btn_heart_beat_side2.Text = "Heart Beat";
            this.btn_heart_beat_side2.UseVisualStyleBackColor = true;
            this.btn_heart_beat_side2.Click += new System.EventHandler(this.btn_heart_beat);
            // 
            // btn_make_lotid
            // 
            this.btn_make_lotid.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_make_lotid.Location = new System.Drawing.Point(244, 29);
            this.btn_make_lotid.Name = "btn_make_lotid";
            this.btn_make_lotid.Size = new System.Drawing.Size(146, 30);
            this.btn_make_lotid.TabIndex = 21;
            this.btn_make_lotid.Tag = "Side1";
            this.btn_make_lotid.Text = "Make LotID";
            this.btn_make_lotid.UseVisualStyleBackColor = true;
            this.btn_make_lotid.Click += new System.EventHandler(this.btn_make_lotid_Click);
            // 
            // btn_make_trayid
            // 
            this.btn_make_trayid.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_make_trayid.Location = new System.Drawing.Point(244, 67);
            this.btn_make_trayid.Name = "btn_make_trayid";
            this.btn_make_trayid.Size = new System.Drawing.Size(147, 30);
            this.btn_make_trayid.TabIndex = 20;
            this.btn_make_trayid.Tag = "Side1";
            this.btn_make_trayid.Text = "Make TrayID";
            this.btn_make_trayid.UseVisualStyleBackColor = true;
            this.btn_make_trayid.Click += new System.EventHandler(this.btn_make_trayid_Click);
            // 
            // btn_select_recipe
            // 
            this.btn_select_recipe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_select_recipe.Location = new System.Drawing.Point(244, 105);
            this.btn_select_recipe.Name = "btn_select_recipe";
            this.btn_select_recipe.Size = new System.Drawing.Size(147, 30);
            this.btn_select_recipe.TabIndex = 19;
            this.btn_select_recipe.Tag = "Side1";
            this.btn_select_recipe.Text = "Select Recipe";
            this.btn_select_recipe.UseVisualStyleBackColor = true;
            this.btn_select_recipe.Click += new System.EventHandler(this.btn_select_recipe_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btn_grab_bottom1);
            this.groupBox2.Controls.Add(this.btn_recipe_bottom1);
            this.groupBox2.Controls.Add(this.btn_heart_beat_bottom1);
            this.groupBox2.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.groupBox2.Location = new System.Drawing.Point(138, 243);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(123, 131);
            this.groupBox2.TabIndex = 8;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Bottom";
            // 
            // btn_grab_bottom1
            // 
            this.btn_grab_bottom1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_grab_bottom1.Location = new System.Drawing.Point(6, 93);
            this.btn_grab_bottom1.Name = "btn_grab_bottom1";
            this.btn_grab_bottom1.Size = new System.Drawing.Size(107, 28);
            this.btn_grab_bottom1.TabIndex = 2;
            this.btn_grab_bottom1.Tag = "Bottom1";
            this.btn_grab_bottom1.Text = "Grab Start";
            this.btn_grab_bottom1.UseVisualStyleBackColor = true;
            this.btn_grab_bottom1.Click += new System.EventHandler(this.btn_grab_start);
            // 
            // btn_recipe_bottom1
            // 
            this.btn_recipe_bottom1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_recipe_bottom1.Location = new System.Drawing.Point(6, 59);
            this.btn_recipe_bottom1.Name = "btn_recipe_bottom1";
            this.btn_recipe_bottom1.Size = new System.Drawing.Size(107, 28);
            this.btn_recipe_bottom1.TabIndex = 1;
            this.btn_recipe_bottom1.Tag = "Bottom1";
            this.btn_recipe_bottom1.Text = "Recipe ";
            this.btn_recipe_bottom1.UseVisualStyleBackColor = true;
            this.btn_recipe_bottom1.Click += new System.EventHandler(this.btn_recipe);
            // 
            // btn_heart_beat_bottom1
            // 
            this.btn_heart_beat_bottom1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_heart_beat_bottom1.Location = new System.Drawing.Point(6, 25);
            this.btn_heart_beat_bottom1.Name = "btn_heart_beat_bottom1";
            this.btn_heart_beat_bottom1.Size = new System.Drawing.Size(107, 28);
            this.btn_heart_beat_bottom1.TabIndex = 0;
            this.btn_heart_beat_bottom1.Tag = "Bottom1";
            this.btn_heart_beat_bottom1.Text = "Heart Beat";
            this.btn_heart_beat_bottom1.UseVisualStyleBackColor = true;
            this.btn_heart_beat_bottom1.Click += new System.EventHandler(this.btn_heart_beat);
            // 
            // lb_lot_trayid
            // 
            this.lb_lot_trayid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_lot_trayid.Location = new System.Drawing.Point(73, 67);
            this.lb_lot_trayid.Name = "lb_lot_trayid";
            this.lb_lot_trayid.Size = new System.Drawing.Size(168, 30);
            this.lb_lot_trayid.TabIndex = 17;
            this.lb_lot_trayid.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_lot_recipe
            // 
            this.lb_lot_recipe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_lot_recipe.Location = new System.Drawing.Point(73, 105);
            this.lb_lot_recipe.Name = "lb_lot_recipe";
            this.lb_lot_recipe.Size = new System.Drawing.Size(168, 30);
            this.lb_lot_recipe.TabIndex = 13;
            this.lb_lot_recipe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_lot_lotid
            // 
            this.lb_lot_lotid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_lot_lotid.Location = new System.Drawing.Point(73, 29);
            this.lb_lot_lotid.Name = "lb_lot_lotid";
            this.lb_lot_lotid.Size = new System.Drawing.Size(168, 30);
            this.lb_lot_lotid.TabIndex = 15;
            this.lb_lot_lotid.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(6, 112);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(62, 17);
            this.label9.TabIndex = 18;
            this.label9.Text = "RecipeID";
            // 
            // label128
            // 
            this.label128.AutoSize = true;
            this.label128.Location = new System.Drawing.Point(4, 74);
            this.label128.Name = "label128";
            this.label128.Size = new System.Drawing.Size(49, 17);
            this.label128.TabIndex = 16;
            this.label128.Text = "TrayID";
            // 
            // label144
            // 
            this.label144.AutoSize = true;
            this.label144.Location = new System.Drawing.Point(4, 36);
            this.label144.Name = "label144";
            this.label144.Size = new System.Drawing.Size(42, 17);
            this.label144.TabIndex = 14;
            this.label144.Text = "LotID";
            // 
            // groupBox7
            // 
            this.groupBox7.Controls.Add(this.label3);
            this.groupBox7.Controls.Add(this.btn_all_can_tray_move_use);
            this.groupBox7.Controls.Add(this.label6);
            this.groupBox7.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.groupBox7.ForeColor = System.Drawing.Color.Yellow;
            this.groupBox7.Location = new System.Drawing.Point(393, 12);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(294, 127);
            this.groupBox7.TabIndex = 1059;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "Operation ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(6, 25);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(0, 21);
            this.label3.TabIndex = 1039;
            // 
            // btn_all_can_tray_move_use
            // 
            this.btn_all_can_tray_move_use.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_all_can_tray_move_use.Location = new System.Drawing.Point(211, 20);
            this.btn_all_can_tray_move_use.Name = "btn_all_can_tray_move_use";
            this.btn_all_can_tray_move_use.Size = new System.Drawing.Size(74, 32);
            this.btn_all_can_tray_move_use.TabIndex = 774;
            this.btn_all_can_tray_move_use.Tag = "";
            this.btn_all_can_tray_move_use.Text = "0";
            this.btn_all_can_tray_move_use.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(6, 21);
            this.label6.Margin = new System.Windows.Forms.Padding(3, 200, 3, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(203, 34);
            this.label6.TabIndex = 773;
            this.label6.Text = "모든 캔 강제 TRAY 배출 MODE\r\n (JUDGE 설정 무시)";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Popup_OEM
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.Gray;
            this.ClientSize = new System.Drawing.Size(699, 628);
            this.ControlBox = false;
            this.Controls.Add(this.groupBox7);
            this.Controls.Add(this.groupBox11);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.btn_close);
            this.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Popup_OEM";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "OEM Screen";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.Popup_OEM_Load);
            this.VisibleChanged += new System.EventHandler(this.Popup_OEM_VisibleChanged);
            this.groupBox11.ResumeLayout(false);
            this.groupBox11.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.groupBox4.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox7.ResumeLayout(false);
            this.groupBox7.PerformLayout();
            this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Button btn_close;
		private System.Windows.Forms.Timer tmr_update;
        private System.Windows.Forms.GroupBox groupBox11;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button btn_svm_alarm_all_reset;
        private System.Windows.Forms.Button btn_db_sync_id_modify_possible;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btn_svm_servo_all_on;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Button bnt_make_can_pos;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btn_make_can;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.Button btn_grab_top1;
        private System.Windows.Forms.Button btn_recipe_top1;
        private System.Windows.Forms.Button btn_heart_beat_top1;
        private EF.Controls.Grid grid;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button btn_grab_height1;
        private System.Windows.Forms.Button btn_recipe_height1;
        private System.Windows.Forms.Button btn_heart_beat_height1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btn_grab_side2;
        private System.Windows.Forms.Button btn_recipe_side2;
        private System.Windows.Forms.Button btn_heart_beat_side2;
        private System.Windows.Forms.Button btn_make_lotid;
        private System.Windows.Forms.Button btn_make_trayid;
        private System.Windows.Forms.Button btn_select_recipe;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btn_grab_bottom1;
        private System.Windows.Forms.Button btn_recipe_bottom1;
        private System.Windows.Forms.Button btn_heart_beat_bottom1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btn_grab_side1;
        private System.Windows.Forms.Button btn_recipe_side1;
        private System.Windows.Forms.Button btn_heart_beat_side1;
        private System.Windows.Forms.Label lb_lot_trayid;
        private System.Windows.Forms.Label lb_lot_recipe;
        private System.Windows.Forms.Label lb_lot_lotid;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label128;
        private System.Windows.Forms.Label label144;
        private System.Windows.Forms.Button btn_section_no;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox7;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btn_all_can_tray_move_use;
        private System.Windows.Forms.Label label6;
    }
}