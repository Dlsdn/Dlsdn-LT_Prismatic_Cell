
namespace GUI
{
	partial class Top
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Top));
            this.lb_date_time = new System.Windows.Forms.Label();
            this.lb_user_level = new System.Windows.Forms.Label();
            this.lb_user_name = new System.Windows.Forms.Label();
            this.tmr_update = new System.Windows.Forms.Timer(this.components);
            this.lb_eqp_number = new System.Windows.Forms.Label();
            this.btn_reason = new System.Windows.Forms.Button();
            this.btn_recipe = new System.Windows.Forms.Button();
            this.btn_servo_lock = new System.Windows.Forms.Button();
            this.btn_buzzer_off = new System.Windows.Forms.Button();
            this.btn_alarm = new System.Windows.Forms.Button();
            this.btn_login = new System.Windows.Forms.Button();
            this.btn_data = new System.Windows.Forms.Button();
            this.btn_maint = new System.Windows.Forms.Button();
            this.btn_main = new System.Windows.Forms.Button();
            this.pic_logo = new EF.GUI.Utility.xGU_DoubleBuffer_PictureBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lb_signal_tower_red = new System.Windows.Forms.Label();
            this.lb_signal_tower_yellow = new System.Windows.Forms.Label();
            this.lb_signal_tower_green = new System.Windows.Forms.Label();
            this.btn_door_lock_disable = new System.Windows.Forms.Button();
            this.lb_door_lock_disable = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lb_rc_side2 = new GUI.Remote_Label();
            this.lb_rc_height = new GUI.Remote_Label();
            this.lb_rc_top = new GUI.Remote_Label();
            this.lb_rc_bottom = new GUI.Remote_Label();
            this.lb_rc_side1 = new GUI.Remote_Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btn_lamp_height_on = new System.Windows.Forms.Button();
            this.btn_lamp_height_off = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_lamp_on = new System.Windows.Forms.Button();
            this.btn_lamp_off = new System.Windows.Forms.Button();
            this.btn_door_lock_enable = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pic_logo)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // lb_date_time
            // 
            this.lb_date_time.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_date_time.ForeColor = System.Drawing.Color.White;
            this.lb_date_time.Location = new System.Drawing.Point(1, 57);
            this.lb_date_time.Name = "lb_date_time";
            this.lb_date_time.Size = new System.Drawing.Size(194, 20);
            this.lb_date_time.TabIndex = 0;
            this.lb_date_time.Text = "2022-07-09 07:09:00";
            this.lb_date_time.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_user_level
            // 
            this.lb_user_level.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_user_level.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.lb_user_level.ForeColor = System.Drawing.Color.White;
            this.lb_user_level.Location = new System.Drawing.Point(1816, 45);
            this.lb_user_level.Name = "lb_user_level";
            this.lb_user_level.Size = new System.Drawing.Size(96, 31);
            this.lb_user_level.TabIndex = 12;
            this.lb_user_level.Text = "User Level";
            this.lb_user_level.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_user_name
            // 
            this.lb_user_name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_user_name.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.lb_user_name.ForeColor = System.Drawing.Color.White;
            this.lb_user_name.Location = new System.Drawing.Point(1816, 6);
            this.lb_user_name.Name = "lb_user_name";
            this.lb_user_name.Size = new System.Drawing.Size(96, 31);
            this.lb_user_name.TabIndex = 11;
            this.lb_user_name.Text = "User Name";
            this.lb_user_name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tmr_update
            // 
            this.tmr_update.Interval = 500;
            this.tmr_update.Tick += new System.EventHandler(this.tmr_update_Tick);
            // 
            // lb_eqp_number
            // 
            this.lb_eqp_number.BackColor = System.Drawing.Color.LightYellow;
            this.lb_eqp_number.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_eqp_number.ForeColor = System.Drawing.Color.Black;
            this.lb_eqp_number.Location = new System.Drawing.Point(154, 2);
            this.lb_eqp_number.Name = "lb_eqp_number";
            this.lb_eqp_number.Size = new System.Drawing.Size(43, 45);
            this.lb_eqp_number.TabIndex = 706;
            this.lb_eqp_number.Text = "EQP No";
            this.lb_eqp_number.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_reason
            // 
            this.btn_reason.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.btn_reason.Image = global::GUI.Properties.Resources.reason;
            this.btn_reason.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_reason.Location = new System.Drawing.Point(385, 4);
            this.btn_reason.Name = "btn_reason";
            this.btn_reason.Size = new System.Drawing.Size(85, 72);
            this.btn_reason.TabIndex = 725;
            this.btn_reason.Tag = "Reason";
            this.btn_reason.Text = "불량명 설정";
            this.btn_reason.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_reason.UseVisualStyleBackColor = true;
            this.btn_reason.Click += new System.EventHandler(this.btn_main_Click);
            // 
            // btn_recipe
            // 
            this.btn_recipe.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_recipe.Image = global::GUI.Properties.Resources.recipe;
            this.btn_recipe.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_recipe.Location = new System.Drawing.Point(295, 4);
            this.btn_recipe.Name = "btn_recipe";
            this.btn_recipe.Size = new System.Drawing.Size(90, 72);
            this.btn_recipe.TabIndex = 711;
            this.btn_recipe.Tag = "Recipe";
            this.btn_recipe.Text = "모델별\r\n모터 레시피";
            this.btn_recipe.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_recipe.UseVisualStyleBackColor = true;
            this.btn_recipe.Click += new System.EventHandler(this.btn_recipe_Click);
            // 
            // btn_servo_lock
            // 
            this.btn_servo_lock.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_servo_lock.Image = ((System.Drawing.Image)(resources.GetObject("btn_servo_lock.Image")));
            this.btn_servo_lock.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_servo_lock.Location = new System.Drawing.Point(951, 4);
            this.btn_servo_lock.Name = "btn_servo_lock";
            this.btn_servo_lock.Size = new System.Drawing.Size(87, 72);
            this.btn_servo_lock.TabIndex = 710;
            this.btn_servo_lock.Text = "모터 구동 차단";
            this.btn_servo_lock.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_servo_lock.UseVisualStyleBackColor = true;
            this.btn_servo_lock.Click += new System.EventHandler(this.btn_servo_lock_Click);
            // 
            // btn_buzzer_off
            // 
            this.btn_buzzer_off.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.btn_buzzer_off.Image = ((System.Drawing.Image)(resources.GetObject("btn_buzzer_off.Image")));
            this.btn_buzzer_off.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_buzzer_off.Location = new System.Drawing.Point(740, 4);
            this.btn_buzzer_off.Name = "btn_buzzer_off";
            this.btn_buzzer_off.Size = new System.Drawing.Size(90, 72);
            this.btn_buzzer_off.TabIndex = 8;
            this.btn_buzzer_off.Text = "부저 OFF";
            this.btn_buzzer_off.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_buzzer_off.UseVisualStyleBackColor = true;
            this.btn_buzzer_off.Click += new System.EventHandler(this.btn_buzzer_off_Click);
            // 
            // btn_alarm
            // 
            this.btn_alarm.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.btn_alarm.Image = ((System.Drawing.Image)(resources.GetObject("btn_alarm.Image")));
            this.btn_alarm.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_alarm.Location = new System.Drawing.Point(650, 4);
            this.btn_alarm.Name = "btn_alarm";
            this.btn_alarm.Size = new System.Drawing.Size(90, 72);
            this.btn_alarm.TabIndex = 7;
            this.btn_alarm.Tag = "Alarm";
            this.btn_alarm.Text = "알람";
            this.btn_alarm.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_alarm.UseVisualStyleBackColor = true;
            this.btn_alarm.Click += new System.EventHandler(this.btn_main_Click);
            // 
            // btn_login
            // 
            this.btn_login.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.btn_login.Image = ((System.Drawing.Image)(resources.GetObject("btn_login.Image")));
            this.btn_login.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_login.Location = new System.Drawing.Point(1723, 4);
            this.btn_login.Name = "btn_login";
            this.btn_login.Size = new System.Drawing.Size(87, 72);
            this.btn_login.TabIndex = 6;
            this.btn_login.Text = "로그인";
            this.btn_login.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_login.UseVisualStyleBackColor = true;
            // 
            // btn_data
            // 
            this.btn_data.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.btn_data.Image = ((System.Drawing.Image)(resources.GetObject("btn_data.Image")));
            this.btn_data.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_data.Location = new System.Drawing.Point(560, 4);
            this.btn_data.Name = "btn_data";
            this.btn_data.Size = new System.Drawing.Size(90, 72);
            this.btn_data.TabIndex = 5;
            this.btn_data.Tag = "Data";
            this.btn_data.Text = "수율 데이터";
            this.btn_data.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_data.UseVisualStyleBackColor = true;
            this.btn_data.Click += new System.EventHandler(this.btn_main_Click);
            // 
            // btn_maint
            // 
            this.btn_maint.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.btn_maint.Image = ((System.Drawing.Image)(resources.GetObject("btn_maint.Image")));
            this.btn_maint.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_maint.Location = new System.Drawing.Point(470, 4);
            this.btn_maint.Name = "btn_maint";
            this.btn_maint.Size = new System.Drawing.Size(90, 72);
            this.btn_maint.TabIndex = 3;
            this.btn_maint.Tag = "Maint";
            this.btn_maint.Text = "수동조작";
            this.btn_maint.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_maint.UseVisualStyleBackColor = true;
            this.btn_maint.Click += new System.EventHandler(this.btn_main_Click);
            // 
            // btn_main
            // 
            this.btn_main.Enabled = false;
            this.btn_main.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.btn_main.Image = ((System.Drawing.Image)(resources.GetObject("btn_main.Image")));
            this.btn_main.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_main.Location = new System.Drawing.Point(205, 4);
            this.btn_main.Name = "btn_main";
            this.btn_main.Size = new System.Drawing.Size(90, 72);
            this.btn_main.TabIndex = 2;
            this.btn_main.Tag = "Main";
            this.btn_main.Text = "메인";
            this.btn_main.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_main.UseVisualStyleBackColor = true;
            this.btn_main.Click += new System.EventHandler(this.btn_main_Click);
            // 
            // pic_logo
            // 
            this.pic_logo.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pic_logo.BackgroundImage")));
            this.pic_logo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_logo.Location = new System.Drawing.Point(3, 2);
            this.pic_logo.Name = "pic_logo";
            this.pic_logo.Size = new System.Drawing.Size(150, 45);
            this.pic_logo.TabIndex = 1;
            this.pic_logo.TabStop = false;
            this.pic_logo.Click += new System.EventHandler(this.pic_logo_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.groupBox1.Controls.Add(this.lb_signal_tower_red);
            this.groupBox1.Controls.Add(this.lb_signal_tower_yellow);
            this.groupBox1.Controls.Add(this.lb_signal_tower_green);
            this.groupBox1.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.groupBox1.ForeColor = System.Drawing.Color.White;
            this.groupBox1.Location = new System.Drawing.Point(841, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(104, 75);
            this.groupBox1.TabIndex = 726;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Signal Tower";
            // 
            // lb_signal_tower_red
            // 
            this.lb_signal_tower_red.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.lb_signal_tower_red.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.lb_signal_tower_red.Location = new System.Drawing.Point(8, 21);
            this.lb_signal_tower_red.Name = "lb_signal_tower_red";
            this.lb_signal_tower_red.Size = new System.Drawing.Size(88, 14);
            this.lb_signal_tower_red.TabIndex = 16;
            // 
            // lb_signal_tower_yellow
            // 
            this.lb_signal_tower_yellow.BackColor = System.Drawing.Color.Ivory;
            this.lb_signal_tower_yellow.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.lb_signal_tower_yellow.Location = new System.Drawing.Point(8, 37);
            this.lb_signal_tower_yellow.Name = "lb_signal_tower_yellow";
            this.lb_signal_tower_yellow.Size = new System.Drawing.Size(88, 14);
            this.lb_signal_tower_yellow.TabIndex = 17;
            // 
            // lb_signal_tower_green
            // 
            this.lb_signal_tower_green.BackColor = System.Drawing.Color.Honeydew;
            this.lb_signal_tower_green.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.lb_signal_tower_green.Location = new System.Drawing.Point(8, 53);
            this.lb_signal_tower_green.Name = "lb_signal_tower_green";
            this.lb_signal_tower_green.Size = new System.Drawing.Size(88, 14);
            this.lb_signal_tower_green.TabIndex = 18;
            // 
            // btn_door_lock_disable
            // 
            this.btn_door_lock_disable.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_door_lock_disable.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_door_lock_disable.ForeColor = System.Drawing.Color.White;
            this.btn_door_lock_disable.Location = new System.Drawing.Point(1648, 49);
            this.btn_door_lock_disable.Name = "btn_door_lock_disable";
            this.btn_door_lock_disable.Size = new System.Drawing.Size(65, 24);
            this.btn_door_lock_disable.TabIndex = 734;
            this.btn_door_lock_disable.Tag = "Empty";
            this.btn_door_lock_disable.Text = "Off";
            this.btn_door_lock_disable.UseVisualStyleBackColor = true;
            
            // 
            // lb_door_lock_disable
            // 
            this.lb_door_lock_disable.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_door_lock_disable.ForeColor = System.Drawing.Color.White;
            this.lb_door_lock_disable.Location = new System.Drawing.Point(1643, 6);
            this.lb_door_lock_disable.Name = "lb_door_lock_disable";
            this.lb_door_lock_disable.Size = new System.Drawing.Size(73, 15);
            this.lb_door_lock_disable.TabIndex = 733;
            this.lb_door_lock_disable.Text = "도어 잠금";
            this.lb_door_lock_disable.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.groupBox3.Controls.Add(this.lb_rc_side2);
            this.groupBox3.Controls.Add(this.lb_rc_height);
            this.groupBox3.Controls.Add(this.lb_rc_top);
            this.groupBox3.Controls.Add(this.lb_rc_bottom);
            this.groupBox3.Controls.Add(this.lb_rc_side1);
            this.groupBox3.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.groupBox3.ForeColor = System.Drawing.Color.White;
            this.groupBox3.Location = new System.Drawing.Point(1279, 4);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(355, 71);
            this.groupBox3.TabIndex = 735;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "검사 PC 연결 정보";
            this.groupBox3.Enter += new System.EventHandler(this.groupBox3_Enter);
            // 
            // lb_rc_side2
            // 
            this.lb_rc_side2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_rc_side2.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_rc_side2.Location = new System.Drawing.Point(214, 22);
            this.lb_rc_side2.Name = "lb_rc_side2";
            this.lb_rc_side2.Size = new System.Drawing.Size(64, 37);
            this.lb_rc_side2.TabIndex = 4;
            this.lb_rc_side2.Text = "SIDE2";
            this.lb_rc_side2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_rc_height
            // 
            this.lb_rc_height.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_rc_height.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_rc_height.Location = new System.Drawing.Point(282, 22);
            this.lb_rc_height.Name = "lb_rc_height";
            this.lb_rc_height.Size = new System.Drawing.Size(64, 37);
            this.lb_rc_height.TabIndex = 3;
            this.lb_rc_height.Text = "HEIGHT";
            this.lb_rc_height.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_rc_top
            // 
            this.lb_rc_top.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_rc_top.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_rc_top.Location = new System.Drawing.Point(10, 22);
            this.lb_rc_top.Name = "lb_rc_top";
            this.lb_rc_top.Size = new System.Drawing.Size(64, 37);
            this.lb_rc_top.TabIndex = 2;
            this.lb_rc_top.Text = "TOP";
            this.lb_rc_top.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_rc_bottom
            // 
            this.lb_rc_bottom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_rc_bottom.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_rc_bottom.Location = new System.Drawing.Point(78, 22);
            this.lb_rc_bottom.Name = "lb_rc_bottom";
            this.lb_rc_bottom.Size = new System.Drawing.Size(64, 37);
            this.lb_rc_bottom.TabIndex = 1;
            this.lb_rc_bottom.Text = "BOTTOM";
            this.lb_rc_bottom.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_rc_side1
            // 
            this.lb_rc_side1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_rc_side1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_rc_side1.Location = new System.Drawing.Point(146, 22);
            this.lb_rc_side1.Name = "lb_rc_side1";
            this.lb_rc_side1.Size = new System.Drawing.Size(64, 37);
            this.lb_rc_side1.TabIndex = 0;
            this.lb_rc_side1.Text = "SIDE1";
            this.lb_rc_side1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.btn_lamp_height_on);
            this.groupBox2.Controls.Add(this.btn_lamp_height_off);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.btn_lamp_on);
            this.groupBox2.Controls.Add(this.btn_lamp_off);
            this.groupBox2.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.groupBox2.ForeColor = System.Drawing.Color.White;
            this.groupBox2.Location = new System.Drawing.Point(1072, 1);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(182, 75);
            this.groupBox2.TabIndex = 736;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Lamp";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(4, 44);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 25);
            this.label2.TabIndex = 738;
            this.label2.Text = "높이 조명";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_lamp_height_on
            // 
            this.btn_lamp_height_on.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_lamp_height_on.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_lamp_height_on.ForeColor = System.Drawing.Color.White;
            this.btn_lamp_height_on.Location = new System.Drawing.Point(72, 45);
            this.btn_lamp_height_on.Name = "btn_lamp_height_on";
            this.btn_lamp_height_on.Size = new System.Drawing.Size(50, 23);
            this.btn_lamp_height_on.TabIndex = 736;
            this.btn_lamp_height_on.Tag = "Empty";
            this.btn_lamp_height_on.Text = "On";
            this.btn_lamp_height_on.UseVisualStyleBackColor = true;
            
            // 
            // btn_lamp_height_off
            // 
            this.btn_lamp_height_off.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_lamp_height_off.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_lamp_height_off.ForeColor = System.Drawing.Color.White;
            this.btn_lamp_height_off.Location = new System.Drawing.Point(127, 45);
            this.btn_lamp_height_off.Name = "btn_lamp_height_off";
            this.btn_lamp_height_off.Size = new System.Drawing.Size(50, 23);
            this.btn_lamp_height_off.TabIndex = 737;
            this.btn_lamp_height_off.Tag = "Empty";
            this.btn_lamp_height_off.Text = "Off";
            this.btn_lamp_height_off.UseVisualStyleBackColor = true;
            
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(4, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 25);
            this.label1.TabIndex = 735;
            this.label1.Text = "장비 내부";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_lamp_on
            // 
            this.btn_lamp_on.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_lamp_on.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_lamp_on.ForeColor = System.Drawing.Color.White;
            this.btn_lamp_on.Location = new System.Drawing.Point(72, 20);
            this.btn_lamp_on.Name = "btn_lamp_on";
            this.btn_lamp_on.Size = new System.Drawing.Size(50, 23);
            this.btn_lamp_on.TabIndex = 709;
            this.btn_lamp_on.Tag = "Empty";
            this.btn_lamp_on.Text = "On";
            this.btn_lamp_on.UseVisualStyleBackColor = true;
            this.btn_lamp_on.Click += new System.EventHandler(this.btn_lamp_on_Click);
            // 
            // btn_lamp_off
            // 
            this.btn_lamp_off.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_lamp_off.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_lamp_off.ForeColor = System.Drawing.Color.White;
            this.btn_lamp_off.Location = new System.Drawing.Point(127, 20);
            this.btn_lamp_off.Name = "btn_lamp_off";
            this.btn_lamp_off.Size = new System.Drawing.Size(50, 23);
            this.btn_lamp_off.TabIndex = 710;
            this.btn_lamp_off.Tag = "Empty";
            this.btn_lamp_off.Text = "Off";
            this.btn_lamp_off.UseVisualStyleBackColor = true;
            this.btn_lamp_off.Click += new System.EventHandler(this.btn_lamp_off_Click);
            // 
            // btn_door_lock_enable
            // 
            this.btn_door_lock_enable.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_door_lock_enable.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_door_lock_enable.ForeColor = System.Drawing.Color.White;
            this.btn_door_lock_enable.Location = new System.Drawing.Point(1648, 24);
            this.btn_door_lock_enable.Name = "btn_door_lock_enable";
            this.btn_door_lock_enable.Size = new System.Drawing.Size(65, 24);
            this.btn_door_lock_enable.TabIndex = 737;
            this.btn_door_lock_enable.Tag = "Empty";
            this.btn_door_lock_enable.Text = "On";
            this.btn_door_lock_enable.UseVisualStyleBackColor = true;
            
            // 
            // Top
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.ClientSize = new System.Drawing.Size(1920, 80);
            this.ControlBox = false;
            this.Controls.Add(this.btn_door_lock_enable);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.btn_door_lock_disable);
            this.Controls.Add(this.lb_door_lock_disable);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btn_reason);
            this.Controls.Add(this.btn_recipe);
            this.Controls.Add(this.btn_servo_lock);
            this.Controls.Add(this.lb_eqp_number);
            this.Controls.Add(this.lb_user_level);
            this.Controls.Add(this.lb_user_name);
            this.Controls.Add(this.btn_buzzer_off);
            this.Controls.Add(this.btn_alarm);
            this.Controls.Add(this.btn_login);
            this.Controls.Add(this.btn_data);
            this.Controls.Add(this.btn_maint);
            this.Controls.Add(this.btn_main);
            this.Controls.Add(this.pic_logo);
            this.Controls.Add(this.lb_date_time);
            this.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Top";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "";
            this.Load += new System.EventHandler(this.Top_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pic_logo)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Label lb_date_time;
		private EF.GUI.Utility.xGU_DoubleBuffer_PictureBox pic_logo;
		private System.Windows.Forms.Button btn_main;
		private System.Windows.Forms.Button btn_maint;
		private System.Windows.Forms.Button btn_data;
		private System.Windows.Forms.Button btn_login;
		private System.Windows.Forms.Button btn_alarm;
		private System.Windows.Forms.Button btn_buzzer_off;
		private System.Windows.Forms.Label lb_user_level;
		private System.Windows.Forms.Label lb_user_name;
		private System.Windows.Forms.Timer tmr_update;
        private System.Windows.Forms.Label lb_eqp_number;
        private System.Windows.Forms.Button btn_servo_lock;
        private System.Windows.Forms.Button btn_recipe;
        private System.Windows.Forms.Button btn_reason;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lb_signal_tower_red;
        private System.Windows.Forms.Label lb_signal_tower_yellow;
        private System.Windows.Forms.Label lb_signal_tower_green;
        private System.Windows.Forms.Button btn_door_lock_disable;
        private System.Windows.Forms.Label lb_door_lock_disable;
        private System.Windows.Forms.GroupBox groupBox3;
        private Remote_Label lb_rc_side2;
        private Remote_Label lb_rc_height;
        private Remote_Label lb_rc_top;
        private Remote_Label lb_rc_bottom;
        private Remote_Label lb_rc_side1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_lamp_on;
        private System.Windows.Forms.Button btn_lamp_off;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btn_lamp_height_on;
        private System.Windows.Forms.Button btn_lamp_height_off;
        private System.Windows.Forms.Button btn_door_lock_enable;
    }
}