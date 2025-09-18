
namespace GUI.Screen.RecipeMotor.CAN
{
	partial class Motor_Control
	{
		/// <summary> 
		/// 필수 디자이너 변수입니다.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary> 
		/// 사용 중인 모든 리소스를 정리합니다.
		/// </summary>
		/// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region 구성 요소 디자이너에서 생성한 코드

		/// <summary> 
		/// 디자이너 지원에 필요한 메서드입니다. 
		/// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
		/// </summary>
		private void InitializeComponent()
		{
            this.components = new System.ComponentModel.Container();
            this.gb_Name = new System.Windows.Forms.GroupBox();
            this.led_limit_plus = new EF.Controls.LED();
            this.led_limit_minus = new EF.Controls.LED();
            this.gb_Position = new System.Windows.Forms.GroupBox();
            this.btn_set_index = new System.Windows.Forms.Button();
            this.led_InPos_State = new EF.Controls.LED();
            this.lb_cur_position = new System.Windows.Forms.Label();
            this.btn_move_position = new System.Windows.Forms.Button();
            this.lb_PosIndex = new System.Windows.Forms.Label();
            this.lb_alarm_no = new System.Windows.Forms.Label();
            this.btn_pos_clear = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lb_Name = new System.Windows.Forms.Label();
            this.led_Alarm_State = new EF.Controls.LED();
            this.btn_move_index = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.btn_servo_off = new System.Windows.Forms.Button();
            this.led_Servo_State = new EF.Controls.LED();
            this.btn_alarm_reset = new System.Windows.Forms.Button();
            this.btn_servo_on = new System.Windows.Forms.Button();
            this.led_Home_State = new EF.Controls.LED();
            this.pn_Direction_Image = new System.Windows.Forms.Panel();
            this.label_Minus_Home = new System.Windows.Forms.Label();
            this.label_Plus_Home = new System.Windows.Forms.Label();
            this.label_Plus_NoHome = new System.Windows.Forms.Label();
            this.label_Minus_NoHome = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.lb_unit_vel = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lb_unit_accel = new System.Windows.Forms.Label();
            this.lb_unit_decel = new System.Windows.Forms.Label();
            this.btn_move_accel = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.btn_move_velocity = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.btn_move_decel = new System.Windows.Forms.Button();
            this.btn_move_absolute = new System.Windows.Forms.Button();
            this.rd_Jog = new System.Windows.Forms.RadioButton();
            this.btn_home = new System.Windows.Forms.Button();
            this.rd_Rel = new System.Windows.Forms.RadioButton();
            this.btn_CCW = new System.Windows.Forms.Button();
            this.btn_CW = new System.Windows.Forms.Button();
            this.tmr_update = new System.Windows.Forms.Timer(this.components);
            this.gb_Name.SuspendLayout();
            this.gb_Position.SuspendLayout();
            this.pn_Direction_Image.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // gb_Name
            // 
            this.gb_Name.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.gb_Name.Controls.Add(this.led_limit_plus);
            this.gb_Name.Controls.Add(this.led_limit_minus);
            this.gb_Name.Controls.Add(this.gb_Position);
            this.gb_Name.Controls.Add(this.lb_alarm_no);
            this.gb_Name.Controls.Add(this.btn_pos_clear);
            this.gb_Name.Controls.Add(this.label1);
            this.gb_Name.Controls.Add(this.lb_Name);
            this.gb_Name.Controls.Add(this.led_Alarm_State);
            this.gb_Name.Controls.Add(this.btn_move_index);
            this.gb_Name.Controls.Add(this.label2);
            this.gb_Name.Controls.Add(this.btn_servo_off);
            this.gb_Name.Controls.Add(this.led_Servo_State);
            this.gb_Name.Controls.Add(this.btn_alarm_reset);
            this.gb_Name.Controls.Add(this.btn_servo_on);
            this.gb_Name.Controls.Add(this.led_Home_State);
            this.gb_Name.Controls.Add(this.pn_Direction_Image);
            this.gb_Name.Controls.Add(this.label3);
            this.gb_Name.Controls.Add(this.tableLayoutPanel2);
            this.gb_Name.Controls.Add(this.btn_move_absolute);
            this.gb_Name.Controls.Add(this.rd_Jog);
            this.gb_Name.Controls.Add(this.btn_home);
            this.gb_Name.Controls.Add(this.rd_Rel);
            this.gb_Name.Controls.Add(this.btn_CCW);
            this.gb_Name.Controls.Add(this.btn_CW);
            this.gb_Name.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.gb_Name.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.gb_Name.Location = new System.Drawing.Point(2, 1);
            this.gb_Name.Margin = new System.Windows.Forms.Padding(0);
            this.gb_Name.Name = "gb_Name";
            this.gb_Name.Size = new System.Drawing.Size(240, 417);
            this.gb_Name.TabIndex = 470;
            this.gb_Name.TabStop = false;
            // 
            // led_limit_plus
            // 
            this.led_limit_plus.Color_Off = System.Drawing.Color.Empty;
            this.led_limit_plus.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.led_limit_plus.Location = new System.Drawing.Point(14, 387);
            this.led_limit_plus.Margin = new System.Windows.Forms.Padding(0);
            this.led_limit_plus.Name = "led_limit_plus";
            this.led_limit_plus.On = true;
            this.led_limit_plus.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.led_limit_plus.Size = new System.Drawing.Size(17, 25);
            this.led_limit_plus.TabIndex = 528;
            this.led_limit_plus.Text = "led4";
            // 
            // led_limit_minus
            // 
            this.led_limit_minus.Color_Off = System.Drawing.Color.Empty;
            this.led_limit_minus.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.led_limit_minus.Location = new System.Drawing.Point(128, 388);
            this.led_limit_minus.Margin = new System.Windows.Forms.Padding(0);
            this.led_limit_minus.Name = "led_limit_minus";
            this.led_limit_minus.On = true;
            this.led_limit_minus.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.led_limit_minus.Size = new System.Drawing.Size(17, 25);
            this.led_limit_minus.TabIndex = 530;
            this.led_limit_minus.Text = "led4";
            // 
            // gb_Position
            // 
            this.gb_Position.Controls.Add(this.btn_set_index);
            this.gb_Position.Controls.Add(this.led_InPos_State);
            this.gb_Position.Controls.Add(this.lb_cur_position);
            this.gb_Position.Controls.Add(this.btn_move_position);
            this.gb_Position.Controls.Add(this.lb_PosIndex);
            this.gb_Position.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.gb_Position.ForeColor = System.Drawing.Color.White;
            this.gb_Position.Location = new System.Drawing.Point(8, 71);
            this.gb_Position.Name = "gb_Position";
            this.gb_Position.Size = new System.Drawing.Size(114, 148);
            this.gb_Position.TabIndex = 1244;
            this.gb_Position.TabStop = false;
            this.gb_Position.Text = "위치";
            // 
            // btn_set_index
            // 
            this.btn_set_index.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_set_index.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_set_index.ForeColor = System.Drawing.Color.White;
            this.btn_set_index.Location = new System.Drawing.Point(8, 118);
            this.btn_set_index.Name = "btn_set_index";
            this.btn_set_index.Size = new System.Drawing.Size(97, 22);
            this.btn_set_index.TabIndex = 558;
            this.btn_set_index.Tag = "";
            this.btn_set_index.Text = "레시피 세팅";
            this.btn_set_index.UseVisualStyleBackColor = true;
            this.btn_set_index.Click += new System.EventHandler(this.btn_SetIndex_Click);
            // 
            // led_InPos_State
            // 
            this.led_InPos_State.Color_Off = System.Drawing.Color.Empty;
            this.led_InPos_State.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.led_InPos_State.Location = new System.Drawing.Point(6, 13);
            this.led_InPos_State.Margin = new System.Windows.Forms.Padding(0);
            this.led_InPos_State.Name = "led_InPos_State";
            this.led_InPos_State.On = true;
            this.led_InPos_State.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.led_InPos_State.Size = new System.Drawing.Size(17, 25);
            this.led_InPos_State.TabIndex = 544;
            this.led_InPos_State.Text = "led4";
            // 
            // lb_cur_position
            // 
            this.lb_cur_position.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_cur_position.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_cur_position.ForeColor = System.Drawing.Color.White;
            this.lb_cur_position.Location = new System.Drawing.Point(29, 15);
            this.lb_cur_position.Name = "lb_cur_position";
            this.lb_cur_position.Padding = new System.Windows.Forms.Padding(0, 0, 2, 0);
            this.lb_cur_position.Size = new System.Drawing.Size(77, 22);
            this.lb_cur_position.TabIndex = 404;
            this.lb_cur_position.Text = "-9999.999";
            this.lb_cur_position.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btn_move_position
            // 
            this.btn_move_position.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_move_position.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_move_position.ForeColor = System.Drawing.Color.White;
            this.btn_move_position.Location = new System.Drawing.Point(8, 43);
            this.btn_move_position.Margin = new System.Windows.Forms.Padding(1);
            this.btn_move_position.Name = "btn_move_position";
            this.btn_move_position.Padding = new System.Windows.Forms.Padding(0, 0, 2, 0);
            this.btn_move_position.Size = new System.Drawing.Size(97, 22);
            this.btn_move_position.TabIndex = 403;
            this.btn_move_position.Tag = "";
            this.btn_move_position.Text = "0000.000";
            this.btn_move_position.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_move_position.UseVisualStyleBackColor = true;
            // 
            // lb_PosIndex
            // 
            this.lb_PosIndex.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_PosIndex.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_PosIndex.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lb_PosIndex.Location = new System.Drawing.Point(8, 70);
            this.lb_PosIndex.Margin = new System.Windows.Forms.Padding(3);
            this.lb_PosIndex.Name = "lb_PosIndex";
            this.lb_PosIndex.Size = new System.Drawing.Size(97, 41);
            this.lb_PosIndex.TabIndex = 553;
            this.lb_PosIndex.Text = "A\r\nA\r\nA";
            this.lb_PosIndex.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_alarm_no
            // 
            this.lb_alarm_no.Cursor = System.Windows.Forms.Cursors.Default;
            this.lb_alarm_no.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_alarm_no.ForeColor = System.Drawing.Color.White;
            this.lb_alarm_no.Location = new System.Drawing.Point(204, 78);
            this.lb_alarm_no.Margin = new System.Windows.Forms.Padding(1);
            this.lb_alarm_no.Name = "lb_alarm_no";
            this.lb_alarm_no.Size = new System.Drawing.Size(23, 18);
            this.lb_alarm_no.TabIndex = 552;
            this.lb_alarm_no.Text = "0";
            this.lb_alarm_no.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_pos_clear
            // 
            this.btn_pos_clear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_pos_clear.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_pos_clear.ForeColor = System.Drawing.Color.White;
            this.btn_pos_clear.Location = new System.Drawing.Point(125, 304);
            this.btn_pos_clear.Name = "btn_pos_clear";
            this.btn_pos_clear.Size = new System.Drawing.Size(108, 36);
            this.btn_pos_clear.TabIndex = 531;
            this.btn_pos_clear.Tag = "";
            this.btn_pos_clear.Text = "위치초기화";
            this.btn_pos_clear.UseVisualStyleBackColor = true;
            this.btn_pos_clear.Visible = false;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(153, 78);
            this.label1.Margin = new System.Windows.Forms.Padding(3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 18);
            this.label1.TabIndex = 1245;
            this.label1.Text = "알람번호";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lb_Name
            // 
            this.lb_Name.AutoSize = true;
            this.lb_Name.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Name.Location = new System.Drawing.Point(5, 0);
            this.lb_Name.MaximumSize = new System.Drawing.Size(200, 30);
            this.lb_Name.Name = "lb_Name";
            this.lb_Name.Size = new System.Drawing.Size(82, 30);
            this.lb_Name.TabIndex = 1232;
            this.lb_Name.Text = "Motor 번호\r\nMotor Name";
            // 
            // led_Alarm_State
            // 
            this.led_Alarm_State.Color_Off = System.Drawing.Color.Empty;
            this.led_Alarm_State.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.led_Alarm_State.Location = new System.Drawing.Point(124, 44);
            this.led_Alarm_State.Margin = new System.Windows.Forms.Padding(0);
            this.led_Alarm_State.Name = "led_Alarm_State";
            this.led_Alarm_State.On = true;
            this.led_Alarm_State.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.led_Alarm_State.Size = new System.Drawing.Size(17, 25);
            this.led_Alarm_State.TabIndex = 534;
            this.led_Alarm_State.Text = "led4";
            // 
            // btn_move_index
            // 
            this.btn_move_index.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_move_index.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_move_index.ForeColor = System.Drawing.Color.White;
            this.btn_move_index.Location = new System.Drawing.Point(140, 187);
            this.btn_move_index.Name = "btn_move_index";
            this.btn_move_index.Size = new System.Drawing.Size(88, 31);
            this.btn_move_index.TabIndex = 559;
            this.btn_move_index.Tag = "";
            this.btn_move_index.Text = "인덱서이동";
            this.btn_move_index.UseVisualStyleBackColor = true;
            this.btn_move_index.Visible = false;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(32, 389);
            this.label2.Margin = new System.Windows.Forms.Padding(1);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(46, 22);
            this.label2.TabIndex = 552;
            this.label2.Text = "리밋 +";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_servo_off
            // 
            this.btn_servo_off.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_servo_off.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_servo_off.ForeColor = System.Drawing.Color.White;
            this.btn_servo_off.Location = new System.Drawing.Point(146, 20);
            this.btn_servo_off.Margin = new System.Windows.Forms.Padding(1);
            this.btn_servo_off.Name = "btn_servo_off";
            this.btn_servo_off.Size = new System.Drawing.Size(88, 21);
            this.btn_servo_off.TabIndex = 6;
            this.btn_servo_off.Tag = "";
            this.btn_servo_off.Text = "서보 OFF";
            this.btn_servo_off.UseVisualStyleBackColor = true;
            // 
            // led_Servo_State
            // 
            this.led_Servo_State.Color_Off = System.Drawing.Color.Empty;
            this.led_Servo_State.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.led_Servo_State.Location = new System.Drawing.Point(8, 17);
            this.led_Servo_State.Margin = new System.Windows.Forms.Padding(0);
            this.led_Servo_State.Name = "led_Servo_State";
            this.led_Servo_State.On = true;
            this.led_Servo_State.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.led_Servo_State.Size = new System.Drawing.Size(17, 25);
            this.led_Servo_State.TabIndex = 532;
            this.led_Servo_State.Text = "led4";
            // 
            // btn_alarm_reset
            // 
            this.btn_alarm_reset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_alarm_reset.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_alarm_reset.ForeColor = System.Drawing.Color.White;
            this.btn_alarm_reset.Location = new System.Drawing.Point(145, 45);
            this.btn_alarm_reset.Margin = new System.Windows.Forms.Padding(1);
            this.btn_alarm_reset.Name = "btn_alarm_reset";
            this.btn_alarm_reset.Size = new System.Drawing.Size(89, 23);
            this.btn_alarm_reset.TabIndex = 8;
            this.btn_alarm_reset.Tag = "";
            this.btn_alarm_reset.Text = "알람해제";
            this.btn_alarm_reset.UseVisualStyleBackColor = true;
            // 
            // btn_servo_on
            // 
            this.btn_servo_on.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_servo_on.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_servo_on.ForeColor = System.Drawing.Color.White;
            this.btn_servo_on.Location = new System.Drawing.Point(30, 19);
            this.btn_servo_on.Margin = new System.Windows.Forms.Padding(1);
            this.btn_servo_on.Name = "btn_servo_on";
            this.btn_servo_on.Size = new System.Drawing.Size(88, 21);
            this.btn_servo_on.TabIndex = 7;
            this.btn_servo_on.Tag = "";
            this.btn_servo_on.Text = "서보 ON";
            this.btn_servo_on.UseVisualStyleBackColor = true;
            // 
            // led_Home_State
            // 
            this.led_Home_State.Color_Off = System.Drawing.Color.Empty;
            this.led_Home_State.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.led_Home_State.Location = new System.Drawing.Point(8, 42);
            this.led_Home_State.Margin = new System.Windows.Forms.Padding(0);
            this.led_Home_State.Name = "led_Home_State";
            this.led_Home_State.On = true;
            this.led_Home_State.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.led_Home_State.Size = new System.Drawing.Size(17, 25);
            this.led_Home_State.TabIndex = 533;
            this.led_Home_State.Text = "led4";
            // 
            // pn_Direction_Image
            // 
            this.pn_Direction_Image.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pn_Direction_Image.Controls.Add(this.label_Minus_Home);
            this.pn_Direction_Image.Controls.Add(this.label_Plus_Home);
            this.pn_Direction_Image.Controls.Add(this.label_Plus_NoHome);
            this.pn_Direction_Image.Controls.Add(this.label_Minus_NoHome);
            this.pn_Direction_Image.Location = new System.Drawing.Point(140, 105);
            this.pn_Direction_Image.Name = "pn_Direction_Image";
            this.pn_Direction_Image.Size = new System.Drawing.Size(89, 78);
            this.pn_Direction_Image.TabIndex = 1231;
            // 
            // label_Minus_Home
            // 
            this.label_Minus_Home.AutoSize = true;
            this.label_Minus_Home.BackColor = System.Drawing.Color.White;
            this.label_Minus_Home.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.label_Minus_Home.ForeColor = System.Drawing.Color.Red;
            this.label_Minus_Home.Location = new System.Drawing.Point(18, 4);
            this.label_Minus_Home.Margin = new System.Windows.Forms.Padding(0);
            this.label_Minus_Home.Name = "label_Minus_Home";
            this.label_Minus_Home.Size = new System.Drawing.Size(31, 17);
            this.label_Minus_Home.TabIndex = 1228;
            this.label_Minus_Home.Text = "-(h)";
            this.label_Minus_Home.Visible = false;
            // 
            // label_Plus_Home
            // 
            this.label_Plus_Home.AutoSize = true;
            this.label_Plus_Home.BackColor = System.Drawing.Color.White;
            this.label_Plus_Home.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Plus_Home.ForeColor = System.Drawing.Color.Blue;
            this.label_Plus_Home.Location = new System.Drawing.Point(18, 27);
            this.label_Plus_Home.Margin = new System.Windows.Forms.Padding(0);
            this.label_Plus_Home.Name = "label_Plus_Home";
            this.label_Plus_Home.Size = new System.Drawing.Size(31, 15);
            this.label_Plus_Home.TabIndex = 1230;
            this.label_Plus_Home.Text = "+(h)";
            this.label_Plus_Home.Visible = false;
            // 
            // label_Plus_NoHome
            // 
            this.label_Plus_NoHome.BackColor = System.Drawing.Color.White;
            this.label_Plus_NoHome.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Plus_NoHome.ForeColor = System.Drawing.Color.Blue;
            this.label_Plus_NoHome.Location = new System.Drawing.Point(38, 50);
            this.label_Plus_NoHome.Margin = new System.Windows.Forms.Padding(0);
            this.label_Plus_NoHome.Name = "label_Plus_NoHome";
            this.label_Plus_NoHome.Size = new System.Drawing.Size(12, 12);
            this.label_Plus_NoHome.TabIndex = 1227;
            this.label_Plus_NoHome.Text = "+";
            this.label_Plus_NoHome.Visible = false;
            // 
            // label_Minus_NoHome
            // 
            this.label_Minus_NoHome.BackColor = System.Drawing.Color.White;
            this.label_Minus_NoHome.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Minus_NoHome.ForeColor = System.Drawing.Color.Red;
            this.label_Minus_NoHome.Location = new System.Drawing.Point(18, 50);
            this.label_Minus_NoHome.Margin = new System.Windows.Forms.Padding(0);
            this.label_Minus_NoHome.Name = "label_Minus_NoHome";
            this.label_Minus_NoHome.Size = new System.Drawing.Size(12, 12);
            this.label_Minus_NoHome.TabIndex = 1229;
            this.label_Minus_NoHome.Text = "-";
            this.label_Minus_NoHome.Visible = false;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(143, 391);
            this.label3.Margin = new System.Windows.Forms.Padding(1);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 21);
            this.label3.TabIndex = 553;
            this.label3.Text = "리밋 -";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 3;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.tableLayoutPanel2.Controls.Add(this.lb_unit_vel, 2, 0);
            this.tableLayoutPanel2.Controls.Add(this.label8, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.lb_unit_accel, 2, 1);
            this.tableLayoutPanel2.Controls.Add(this.lb_unit_decel, 2, 2);
            this.tableLayoutPanel2.Controls.Add(this.btn_move_accel, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.label9, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.btn_move_velocity, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.label10, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.btn_move_decel, 1, 2);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(6, 223);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 3;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(201, 76);
            this.tableLayoutPanel2.TabIndex = 556;
            // 
            // lb_unit_vel
            // 
            this.lb_unit_vel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_unit_vel.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_unit_vel.ForeColor = System.Drawing.Color.White;
            this.lb_unit_vel.Location = new System.Drawing.Point(146, 1);
            this.lb_unit_vel.Margin = new System.Windows.Forms.Padding(1);
            this.lb_unit_vel.Name = "lb_unit_vel";
            this.lb_unit_vel.Size = new System.Drawing.Size(54, 23);
            this.lb_unit_vel.TabIndex = 557;
            this.lb_unit_vel.Text = "Vel";
            this.lb_unit_vel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label8
            // 
            this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label8.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(1, 1);
            this.label8.Margin = new System.Windows.Forms.Padding(1);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(42, 23);
            this.label8.TabIndex = 557;
            this.label8.Text = "속도";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lb_unit_accel
            // 
            this.lb_unit_accel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_unit_accel.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_unit_accel.ForeColor = System.Drawing.Color.White;
            this.lb_unit_accel.Location = new System.Drawing.Point(146, 26);
            this.lb_unit_accel.Margin = new System.Windows.Forms.Padding(1);
            this.lb_unit_accel.Name = "lb_unit_accel";
            this.lb_unit_accel.Size = new System.Drawing.Size(54, 23);
            this.lb_unit_accel.TabIndex = 557;
            this.lb_unit_accel.Text = "mm/sec2";
            this.lb_unit_accel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lb_unit_decel
            // 
            this.lb_unit_decel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_unit_decel.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_unit_decel.ForeColor = System.Drawing.Color.White;
            this.lb_unit_decel.Location = new System.Drawing.Point(146, 51);
            this.lb_unit_decel.Margin = new System.Windows.Forms.Padding(1);
            this.lb_unit_decel.Name = "lb_unit_decel";
            this.lb_unit_decel.Size = new System.Drawing.Size(54, 24);
            this.lb_unit_decel.TabIndex = 557;
            this.lb_unit_decel.Text = "Dec";
            this.lb_unit_decel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btn_move_accel
            // 
            this.btn_move_accel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_move_accel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_move_accel.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_move_accel.ForeColor = System.Drawing.Color.White;
            this.btn_move_accel.Location = new System.Drawing.Point(45, 26);
            this.btn_move_accel.Margin = new System.Windows.Forms.Padding(1);
            this.btn_move_accel.Name = "btn_move_accel";
            this.btn_move_accel.Padding = new System.Windows.Forms.Padding(0, 0, 2, 0);
            this.btn_move_accel.Size = new System.Drawing.Size(99, 23);
            this.btn_move_accel.TabIndex = 538;
            this.btn_move_accel.Tag = "";
            this.btn_move_accel.Text = "000000";
            this.btn_move_accel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_move_accel.UseVisualStyleBackColor = true;
            // 
            // label9
            // 
            this.label9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label9.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(1, 26);
            this.label9.Margin = new System.Windows.Forms.Padding(1);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(42, 23);
            this.label9.TabIndex = 557;
            this.label9.Text = "가속도";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btn_move_velocity
            // 
            this.btn_move_velocity.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_move_velocity.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_move_velocity.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_move_velocity.ForeColor = System.Drawing.Color.White;
            this.btn_move_velocity.Location = new System.Drawing.Point(45, 1);
            this.btn_move_velocity.Margin = new System.Windows.Forms.Padding(1);
            this.btn_move_velocity.Name = "btn_move_velocity";
            this.btn_move_velocity.Padding = new System.Windows.Forms.Padding(0, 0, 2, 0);
            this.btn_move_velocity.Size = new System.Drawing.Size(99, 23);
            this.btn_move_velocity.TabIndex = 542;
            this.btn_move_velocity.Tag = "";
            this.btn_move_velocity.Text = "00000";
            this.btn_move_velocity.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_move_velocity.UseVisualStyleBackColor = true;
            this.btn_move_velocity.TextChanged += new System.EventHandler(this.btn_Move_Vel_TextChanged);
            // 
            // label10
            // 
            this.label10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label10.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label10.ForeColor = System.Drawing.Color.White;
            this.label10.Location = new System.Drawing.Point(1, 51);
            this.label10.Margin = new System.Windows.Forms.Padding(1);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(42, 24);
            this.label10.TabIndex = 557;
            this.label10.Text = "감속도";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btn_move_decel
            // 
            this.btn_move_decel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_move_decel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_move_decel.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_move_decel.ForeColor = System.Drawing.Color.White;
            this.btn_move_decel.Location = new System.Drawing.Point(45, 51);
            this.btn_move_decel.Margin = new System.Windows.Forms.Padding(1);
            this.btn_move_decel.Name = "btn_move_decel";
            this.btn_move_decel.Padding = new System.Windows.Forms.Padding(0, 0, 2, 0);
            this.btn_move_decel.Size = new System.Drawing.Size(99, 24);
            this.btn_move_decel.TabIndex = 540;
            this.btn_move_decel.Tag = "";
            this.btn_move_decel.Text = "000000";
            this.btn_move_decel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_move_decel.UseVisualStyleBackColor = true;
            // 
            // btn_move_absolute
            // 
            this.btn_move_absolute.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_move_absolute.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_move_absolute.ForeColor = System.Drawing.Color.White;
            this.btn_move_absolute.Location = new System.Drawing.Point(10, 304);
            this.btn_move_absolute.Name = "btn_move_absolute";
            this.btn_move_absolute.Size = new System.Drawing.Size(108, 36);
            this.btn_move_absolute.TabIndex = 11;
            this.btn_move_absolute.Tag = "";
            this.btn_move_absolute.Text = "절대위치이동";
            this.btn_move_absolute.UseVisualStyleBackColor = true;
            // 
            // rd_Jog
            // 
            this.rd_Jog.AutoSize = true;
            this.rd_Jog.Checked = true;
            this.rd_Jog.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.rd_Jog.ForeColor = System.Drawing.Color.White;
            this.rd_Jog.Location = new System.Drawing.Point(5, 347);
            this.rd_Jog.Name = "rd_Jog";
            this.rd_Jog.Size = new System.Drawing.Size(47, 17);
            this.rd_Jog.TabIndex = 544;
            this.rd_Jog.TabStop = true;
            this.rd_Jog.Text = "조그";
            this.rd_Jog.UseVisualStyleBackColor = true;
            // 
            // btn_home
            // 
            this.btn_home.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_home.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_home.ForeColor = System.Drawing.Color.White;
            this.btn_home.Location = new System.Drawing.Point(30, 44);
            this.btn_home.Margin = new System.Windows.Forms.Padding(1);
            this.btn_home.Name = "btn_home";
            this.btn_home.Size = new System.Drawing.Size(88, 21);
            this.btn_home.TabIndex = 9;
            this.btn_home.Tag = "";
            this.btn_home.Text = "홈";
            this.btn_home.UseVisualStyleBackColor = true;
            // 
            // rd_Rel
            // 
            this.rd_Rel.AutoSize = true;
            this.rd_Rel.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.rd_Rel.ForeColor = System.Drawing.Color.White;
            this.rd_Rel.Location = new System.Drawing.Point(5, 366);
            this.rd_Rel.Name = "rd_Rel";
            this.rd_Rel.Size = new System.Drawing.Size(91, 17);
            this.rd_Rel.TabIndex = 545;
            this.rd_Rel.Text = "상대위치이동";
            this.rd_Rel.UseVisualStyleBackColor = true;
            // 
            // btn_CCW
            // 
            this.btn_CCW.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_CCW.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_CCW.ForeColor = System.Drawing.Color.White;
            this.btn_CCW.Location = new System.Drawing.Point(113, 346);
            this.btn_CCW.Name = "btn_CCW";
            this.btn_CCW.Size = new System.Drawing.Size(58, 36);
            this.btn_CCW.TabIndex = 535;
            this.btn_CCW.Tag = "CCW";
            this.btn_CCW.Text = "CCW\r\n( - )";
            this.btn_CCW.UseVisualStyleBackColor = true;
            this.btn_CCW.MouseDown += new System.Windows.Forms.MouseEventHandler(this.mouse_down);
            this.btn_CCW.MouseUp += new System.Windows.Forms.MouseEventHandler(this.mouse_up);
            // 
            // btn_CW
            // 
            this.btn_CW.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_CW.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_CW.ForeColor = System.Drawing.Color.White;
            this.btn_CW.Location = new System.Drawing.Point(175, 346);
            this.btn_CW.Name = "btn_CW";
            this.btn_CW.Size = new System.Drawing.Size(58, 36);
            this.btn_CW.TabIndex = 536;
            this.btn_CW.Tag = "CW";
            this.btn_CW.Text = "CW\r\n( + )";
            this.btn_CW.UseVisualStyleBackColor = true;
            this.btn_CW.MouseDown += new System.Windows.Forms.MouseEventHandler(this.mouse_down);
            this.btn_CW.MouseUp += new System.Windows.Forms.MouseEventHandler(this.mouse_up);
            // 
            // Motor_Control
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.Controls.Add(this.gb_Name);
            this.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Motor_Control";
            this.Size = new System.Drawing.Size(247, 419);
            this.Tag = "";
            this.Load += new System.EventHandler(this.Motor_Control_Load);
            this.VisibleChanged += new System.EventHandler(this.Motor_Control_VisibleChanged);
            this.gb_Name.ResumeLayout(false);
            this.gb_Name.PerformLayout();
            this.gb_Position.ResumeLayout(false);
            this.pn_Direction_Image.ResumeLayout(false);
            this.pn_Direction_Image.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.GroupBox gb_Name;
		private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
		private System.Windows.Forms.Label label8;
		private System.Windows.Forms.Button btn_move_position;
		private System.Windows.Forms.Button btn_move_accel;
		private System.Windows.Forms.Label label9;
		private System.Windows.Forms.Button btn_move_velocity;
		private System.Windows.Forms.Label label10;
		private System.Windows.Forms.Button btn_move_decel;
		private System.Windows.Forms.Label lb_cur_position;
		private System.Windows.Forms.Label lb_PosIndex;
		private System.Windows.Forms.Button btn_CW;
		private System.Windows.Forms.Button btn_CCW;
		private System.Windows.Forms.Button btn_move_absolute;
		private System.Windows.Forms.RadioButton rd_Rel;
		private System.Windows.Forms.RadioButton rd_Jog;
		private System.Windows.Forms.Button btn_set_index;
		private System.Windows.Forms.Button btn_move_index;
		private System.Windows.Forms.Label label_Plus_Home;
		private System.Windows.Forms.Label label_Minus_NoHome;
		private System.Windows.Forms.Label label_Minus_Home;
		private System.Windows.Forms.Label label_Plus_NoHome;
		private System.Windows.Forms.Panel pn_Direction_Image;
		private System.Windows.Forms.Label lb_Name;
		private System.Windows.Forms.Button btn_pos_clear;
        private System.Windows.Forms.Timer tmr_update;
        private System.Windows.Forms.Label lb_alarm_no;
        private System.Windows.Forms.Label label1;
        private EF.Controls.LED led_limit_plus;
        private EF.Controls.LED led_Alarm_State;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btn_servo_off;
        private EF.Controls.LED led_Servo_State;
        private EF.Controls.LED led_limit_minus;
        private System.Windows.Forms.Button btn_alarm_reset;
        private System.Windows.Forms.Button btn_servo_on;
        private EF.Controls.LED led_Home_State;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btn_home;
        private EF.Controls.LED led_InPos_State;
        private System.Windows.Forms.GroupBox gb_Position;
        private System.Windows.Forms.Label lb_unit_vel;
        private System.Windows.Forms.Label lb_unit_accel;
        private System.Windows.Forms.Label lb_unit_decel;
    }
}
