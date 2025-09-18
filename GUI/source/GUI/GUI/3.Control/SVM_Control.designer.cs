
namespace GUI
{
    partial class SVM_Control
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
            this.gb_Name = new System.Windows.Forms.GroupBox();
            this.label_Plus_Home = new System.Windows.Forms.Label();
            this.label_Minus_NoHome = new System.Windows.Forms.Label();
            this.label_Minus_Home = new System.Windows.Forms.Label();
            this.label_Plus_NoHome = new System.Windows.Forms.Label();
            this.rd_Rel = new System.Windows.Forms.RadioButton();
            this.rd_Jog = new System.Windows.Forms.RadioButton();
            this.btn_servo_Vel = new System.Windows.Forms.Button();
            this.lb_Vel = new System.Windows.Forms.Label();
            this.btn_servo_Dcel = new System.Windows.Forms.Button();
            this.lb_Dcel = new System.Windows.Forms.Label();
            this.btn_servo_Acel = new System.Windows.Forms.Button();
            this.lb_Acel = new System.Windows.Forms.Label();
            this.gb_Position = new System.Windows.Forms.GroupBox();
            this.led_svm_InPos_State = new EF.Controls.LED();
            this.lb_servo_position = new System.Windows.Forms.Label();
            this.btn_servo_position = new System.Windows.Forms.Button();
            this.btn_CW = new System.Windows.Forms.Button();
            this.btn_CCW = new System.Windows.Forms.Button();
            this.led_svm_Alarm_State = new EF.Controls.LED();
            this.led_svm_Home_State = new EF.Controls.LED();
            this.led_svm_Servo_State = new EF.Controls.LED();
            this.btn_servo_clearpos = new System.Windows.Forms.Button();
            this.led_svm_limit_minus = new EF.Controls.LED();
            this.led_svm_limit_plus = new EF.Controls.LED();
            this.btn_servo_absolute = new System.Windows.Forms.Button();
            this.btn_servo_home = new System.Windows.Forms.Button();
            this.btn_servo_alarm = new System.Windows.Forms.Button();
            this.btn_servo_servo_on = new System.Windows.Forms.Button();
            this.btn_servo_servo_off = new System.Windows.Forms.Button();
            this.lb_unit_vel = new System.Windows.Forms.Label();
            this.lb_unit_acel = new System.Windows.Forms.Label();
            this.lb_unit_decel = new System.Windows.Forms.Label();
            this.lb_LimitN = new System.Windows.Forms.Label();
            this.lb_LimitP = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lb_alarm_no = new System.Windows.Forms.Label();
            this.pictureBox_Direction = new System.Windows.Forms.PictureBox();
            this.gb_Name.SuspendLayout();
            this.gb_Position.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Direction)).BeginInit();
            this.SuspendLayout();
            // 
            // gb_Name
            // 
            this.gb_Name.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.gb_Name.Controls.Add(this.label_Plus_Home);
            this.gb_Name.Controls.Add(this.label_Minus_NoHome);
            this.gb_Name.Controls.Add(this.label_Minus_Home);
            this.gb_Name.Controls.Add(this.label_Plus_NoHome);
            this.gb_Name.Controls.Add(this.rd_Rel);
            this.gb_Name.Controls.Add(this.rd_Jog);
            this.gb_Name.Controls.Add(this.btn_servo_Vel);
            this.gb_Name.Controls.Add(this.lb_Vel);
            this.gb_Name.Controls.Add(this.btn_servo_Dcel);
            this.gb_Name.Controls.Add(this.lb_Dcel);
            this.gb_Name.Controls.Add(this.btn_servo_Acel);
            this.gb_Name.Controls.Add(this.lb_Acel);
            this.gb_Name.Controls.Add(this.gb_Position);
            this.gb_Name.Controls.Add(this.btn_CW);
            this.gb_Name.Controls.Add(this.btn_CCW);
            this.gb_Name.Controls.Add(this.led_svm_Alarm_State);
            this.gb_Name.Controls.Add(this.led_svm_Home_State);
            this.gb_Name.Controls.Add(this.led_svm_Servo_State);
            this.gb_Name.Controls.Add(this.btn_servo_clearpos);
            this.gb_Name.Controls.Add(this.led_svm_limit_minus);
            this.gb_Name.Controls.Add(this.led_svm_limit_plus);
            this.gb_Name.Controls.Add(this.btn_servo_absolute);
            this.gb_Name.Controls.Add(this.btn_servo_home);
            this.gb_Name.Controls.Add(this.btn_servo_alarm);
            this.gb_Name.Controls.Add(this.btn_servo_servo_on);
            this.gb_Name.Controls.Add(this.btn_servo_servo_off);
            this.gb_Name.Controls.Add(this.lb_unit_vel);
            this.gb_Name.Controls.Add(this.lb_unit_acel);
            this.gb_Name.Controls.Add(this.lb_unit_decel);
            this.gb_Name.Controls.Add(this.lb_LimitN);
            this.gb_Name.Controls.Add(this.lb_LimitP);
            this.gb_Name.Controls.Add(this.label1);
            this.gb_Name.Controls.Add(this.lb_alarm_no);
            this.gb_Name.Controls.Add(this.pictureBox_Direction);
            this.gb_Name.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.gb_Name.ForeColor = System.Drawing.Color.White;
            this.gb_Name.Location = new System.Drawing.Point(3, 3);
            this.gb_Name.Name = "gb_Name";
            this.gb_Name.Size = new System.Drawing.Size(224, 286);
            this.gb_Name.TabIndex = 468;
            this.gb_Name.TabStop = false;
            this.gb_Name.Text = "RTEX - 서보모터";
            // 
            // label_Plus_Home
            // 
            this.label_Plus_Home.AutoSize = true;
            this.label_Plus_Home.BackColor = System.Drawing.Color.White;
            this.label_Plus_Home.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Plus_Home.ForeColor = System.Drawing.Color.Blue;
            this.label_Plus_Home.Location = new System.Drawing.Point(100, 102);
            this.label_Plus_Home.Margin = new System.Windows.Forms.Padding(0);
            this.label_Plus_Home.Name = "label_Plus_Home";
            this.label_Plus_Home.Size = new System.Drawing.Size(31, 15);
            this.label_Plus_Home.TabIndex = 1226;
            this.label_Plus_Home.Text = "+(h)";
            this.label_Plus_Home.Visible = false;
            // 
            // label_Minus_NoHome
            // 
            this.label_Minus_NoHome.BackColor = System.Drawing.Color.White;
            this.label_Minus_NoHome.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Minus_NoHome.ForeColor = System.Drawing.Color.Red;
            this.label_Minus_NoHome.Location = new System.Drawing.Point(99, 122);
            this.label_Minus_NoHome.Margin = new System.Windows.Forms.Padding(0);
            this.label_Minus_NoHome.Name = "label_Minus_NoHome";
            this.label_Minus_NoHome.Size = new System.Drawing.Size(12, 12);
            this.label_Minus_NoHome.TabIndex = 1225;
            this.label_Minus_NoHome.Text = "-";
            this.label_Minus_NoHome.Visible = false;
            // 
            // label_Minus_Home
            // 
            this.label_Minus_Home.AutoSize = true;
            this.label_Minus_Home.BackColor = System.Drawing.Color.White;
            this.label_Minus_Home.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.label_Minus_Home.ForeColor = System.Drawing.Color.Red;
            this.label_Minus_Home.Location = new System.Drawing.Point(99, 76);
            this.label_Minus_Home.Margin = new System.Windows.Forms.Padding(0);
            this.label_Minus_Home.Name = "label_Minus_Home";
            this.label_Minus_Home.Size = new System.Drawing.Size(31, 17);
            this.label_Minus_Home.TabIndex = 1222;
            this.label_Minus_Home.Text = "-(h)";
            this.label_Minus_Home.Visible = false;
            // 
            // label_Plus_NoHome
            // 
            this.label_Plus_NoHome.BackColor = System.Drawing.Color.White;
            this.label_Plus_NoHome.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Plus_NoHome.ForeColor = System.Drawing.Color.Blue;
            this.label_Plus_NoHome.Location = new System.Drawing.Point(119, 122);
            this.label_Plus_NoHome.Margin = new System.Windows.Forms.Padding(0);
            this.label_Plus_NoHome.Name = "label_Plus_NoHome";
            this.label_Plus_NoHome.Size = new System.Drawing.Size(12, 12);
            this.label_Plus_NoHome.TabIndex = 1221;
            this.label_Plus_NoHome.Text = "+";
            this.label_Plus_NoHome.Visible = false;
            // 
            // rd_Rel
            // 
            this.rd_Rel.AutoSize = true;
            this.rd_Rel.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.rd_Rel.Location = new System.Drawing.Point(3, 262);
            this.rd_Rel.Name = "rd_Rel";
            this.rd_Rel.Size = new System.Drawing.Size(69, 17);
            this.rd_Rel.TabIndex = 545;
            this.rd_Rel.Text = "상대위치";
            this.rd_Rel.UseVisualStyleBackColor = true;
            this.rd_Rel.CheckedChanged += new System.EventHandler(this.rd_Rel_CheckedChanged);
            // 
            // rd_Jog
            // 
            this.rd_Jog.AutoSize = true;
            this.rd_Jog.Checked = true;
            this.rd_Jog.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.rd_Jog.Location = new System.Drawing.Point(3, 242);
            this.rd_Jog.Name = "rd_Jog";
            this.rd_Jog.Size = new System.Drawing.Size(47, 17);
            this.rd_Jog.TabIndex = 544;
            this.rd_Jog.TabStop = true;
            this.rd_Jog.Text = "조그";
            this.rd_Jog.UseVisualStyleBackColor = true;
            // 
            // btn_servo_Vel
            // 
            this.btn_servo_Vel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_servo_Vel.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_servo_Vel.Location = new System.Drawing.Point(39, 214);
            this.btn_servo_Vel.Name = "btn_servo_Vel";
            this.btn_servo_Vel.Size = new System.Drawing.Size(58, 23);
            this.btn_servo_Vel.TabIndex = 542;
            this.btn_servo_Vel.Tag = "";
            this.btn_servo_Vel.Text = "0.000";
            this.btn_servo_Vel.UseVisualStyleBackColor = true;
            this.btn_servo_Vel.TextChanged += new System.EventHandler(this.btn_servo_Vel_TextChanged);
            // 
            // lb_Vel
            // 
            this.lb_Vel.AutoSize = true;
            this.lb_Vel.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Vel.ForeColor = System.Drawing.Color.White;
            this.lb_Vel.Location = new System.Drawing.Point(2, 219);
            this.lb_Vel.Margin = new System.Windows.Forms.Padding(3, 200, 3, 0);
            this.lb_Vel.Name = "lb_Vel";
            this.lb_Vel.Size = new System.Drawing.Size(29, 13);
            this.lb_Vel.TabIndex = 541;
            this.lb_Vel.Text = "속도";
            // 
            // btn_servo_Dcel
            // 
            this.btn_servo_Dcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_servo_Dcel.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_servo_Dcel.Location = new System.Drawing.Point(39, 164);
            this.btn_servo_Dcel.Name = "btn_servo_Dcel";
            this.btn_servo_Dcel.Size = new System.Drawing.Size(58, 23);
            this.btn_servo_Dcel.TabIndex = 540;
            this.btn_servo_Dcel.Tag = "";
            this.btn_servo_Dcel.Text = "0.000";
            this.btn_servo_Dcel.UseVisualStyleBackColor = true;
            // 
            // lb_Dcel
            // 
            this.lb_Dcel.AutoSize = true;
            this.lb_Dcel.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Dcel.ForeColor = System.Drawing.Color.White;
            this.lb_Dcel.Location = new System.Drawing.Point(2, 169);
            this.lb_Dcel.Margin = new System.Windows.Forms.Padding(3, 200, 3, 0);
            this.lb_Dcel.Name = "lb_Dcel";
            this.lb_Dcel.Size = new System.Drawing.Size(40, 13);
            this.lb_Dcel.TabIndex = 539;
            this.lb_Dcel.Text = "감속도";
            // 
            // btn_servo_Acel
            // 
            this.btn_servo_Acel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_servo_Acel.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_servo_Acel.Location = new System.Drawing.Point(39, 189);
            this.btn_servo_Acel.Name = "btn_servo_Acel";
            this.btn_servo_Acel.Size = new System.Drawing.Size(58, 23);
            this.btn_servo_Acel.TabIndex = 538;
            this.btn_servo_Acel.Tag = "";
            this.btn_servo_Acel.Text = "0.000";
            this.btn_servo_Acel.UseVisualStyleBackColor = true;
            // 
            // lb_Acel
            // 
            this.lb_Acel.AutoSize = true;
            this.lb_Acel.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Acel.ForeColor = System.Drawing.Color.White;
            this.lb_Acel.Location = new System.Drawing.Point(2, 194);
            this.lb_Acel.Margin = new System.Windows.Forms.Padding(3, 200, 3, 0);
            this.lb_Acel.Name = "lb_Acel";
            this.lb_Acel.Size = new System.Drawing.Size(40, 13);
            this.lb_Acel.TabIndex = 537;
            this.lb_Acel.Text = "가속도";
            // 
            // gb_Position
            // 
            this.gb_Position.Controls.Add(this.led_svm_InPos_State);
            this.gb_Position.Controls.Add(this.lb_servo_position);
            this.gb_Position.Controls.Add(this.btn_servo_position);
            this.gb_Position.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.gb_Position.ForeColor = System.Drawing.Color.White;
            this.gb_Position.Location = new System.Drawing.Point(5, 83);
            this.gb_Position.Name = "gb_Position";
            this.gb_Position.Size = new System.Drawing.Size(87, 67);
            this.gb_Position.TabIndex = 543;
            this.gb_Position.TabStop = false;
            this.gb_Position.Text = "위치";
            // 
            // led_svm_InPos_State
            // 
            this.led_svm_InPos_State.Color_Off = System.Drawing.Color.Empty;
            this.led_svm_InPos_State.Location = new System.Drawing.Point(4, 16);
            this.led_svm_InPos_State.Name = "led_svm_InPos_State";
            this.led_svm_InPos_State.On = true;
            this.led_svm_InPos_State.Size = new System.Drawing.Size(16, 18);
            this.led_svm_InPos_State.TabIndex = 544;
            this.led_svm_InPos_State.Text = "led4";
            // 
            // lb_servo_position
            // 
            this.lb_servo_position.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_servo_position.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_servo_position.ForeColor = System.Drawing.Color.White;
            this.lb_servo_position.Location = new System.Drawing.Point(26, 15);
            this.lb_servo_position.Name = "lb_servo_position";
            this.lb_servo_position.Size = new System.Drawing.Size(56, 19);
            this.lb_servo_position.TabIndex = 404;
            this.lb_servo_position.Text = "0000.000";
            this.lb_servo_position.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_servo_position
            // 
            this.btn_servo_position.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_servo_position.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_servo_position.Location = new System.Drawing.Point(6, 37);
            this.btn_servo_position.Name = "btn_servo_position";
            this.btn_servo_position.Size = new System.Drawing.Size(75, 22);
            this.btn_servo_position.TabIndex = 403;
            this.btn_servo_position.Tag = "";
            this.btn_servo_position.Text = "0.000";
            this.btn_servo_position.UseVisualStyleBackColor = true;
            // 
            // btn_CW
            // 
            this.btn_CW.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_CW.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_CW.Location = new System.Drawing.Point(116, 243);
            this.btn_CW.Name = "btn_CW";
            this.btn_CW.Size = new System.Drawing.Size(41, 36);
            this.btn_CW.TabIndex = 536;
            this.btn_CW.Tag = "CW";
            this.btn_CW.Text = "CW \r\n( + )";
            this.btn_CW.UseVisualStyleBackColor = true;
            this.btn_CW.MouseDown += new System.Windows.Forms.MouseEventHandler(this.mouse_down);
            this.btn_CW.MouseUp += new System.Windows.Forms.MouseEventHandler(this.mouse_up);
            // 
            // btn_CCW
            // 
            this.btn_CCW.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_CCW.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_CCW.Location = new System.Drawing.Point(72, 243);
            this.btn_CCW.Name = "btn_CCW";
            this.btn_CCW.Size = new System.Drawing.Size(41, 36);
            this.btn_CCW.TabIndex = 535;
            this.btn_CCW.Tag = "CCW";
            this.btn_CCW.Text = "CCW\r\n( - )";
            this.btn_CCW.UseVisualStyleBackColor = true;
            this.btn_CCW.MouseDown += new System.Windows.Forms.MouseEventHandler(this.mouse_down);
            this.btn_CCW.MouseUp += new System.Windows.Forms.MouseEventHandler(this.mouse_up);
            // 
            // led_svm_Alarm_State
            // 
            this.led_svm_Alarm_State.Color_Off = System.Drawing.Color.Empty;
            this.led_svm_Alarm_State.Location = new System.Drawing.Point(120, 49);
            this.led_svm_Alarm_State.Name = "led_svm_Alarm_State";
            this.led_svm_Alarm_State.On = true;
            this.led_svm_Alarm_State.Size = new System.Drawing.Size(16, 18);
            this.led_svm_Alarm_State.TabIndex = 534;
            this.led_svm_Alarm_State.Text = "led4";
            // 
            // led_svm_Home_State
            // 
            this.led_svm_Home_State.Color_Off = System.Drawing.Color.Empty;
            this.led_svm_Home_State.Location = new System.Drawing.Point(6, 49);
            this.led_svm_Home_State.Name = "led_svm_Home_State";
            this.led_svm_Home_State.On = true;
            this.led_svm_Home_State.Size = new System.Drawing.Size(16, 18);
            this.led_svm_Home_State.TabIndex = 533;
            this.led_svm_Home_State.Text = "led4";
            // 
            // led_svm_Servo_State
            // 
            this.led_svm_Servo_State.Color_Off = System.Drawing.Color.Empty;
            this.led_svm_Servo_State.Location = new System.Drawing.Point(6, 23);
            this.led_svm_Servo_State.Name = "led_svm_Servo_State";
            this.led_svm_Servo_State.On = true;
            this.led_svm_Servo_State.Size = new System.Drawing.Size(16, 18);
            this.led_svm_Servo_State.TabIndex = 532;
            this.led_svm_Servo_State.Text = "led4";
            // 
            // btn_servo_clearpos
            // 
            this.btn_servo_clearpos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_servo_clearpos.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_servo_clearpos.Location = new System.Drawing.Point(157, 164);
            this.btn_servo_clearpos.Name = "btn_servo_clearpos";
            this.btn_servo_clearpos.Size = new System.Drawing.Size(61, 36);
            this.btn_servo_clearpos.TabIndex = 531;
            this.btn_servo_clearpos.Tag = "";
            this.btn_servo_clearpos.Text = "위치\r\n초기화";
            this.btn_servo_clearpos.UseVisualStyleBackColor = true;
            this.btn_servo_clearpos.Visible = false;
            // 
            // led_svm_limit_minus
            // 
            this.led_svm_limit_minus.Color_Off = System.Drawing.Color.Empty;
            this.led_svm_limit_minus.Location = new System.Drawing.Point(161, 262);
            this.led_svm_limit_minus.Name = "led_svm_limit_minus";
            this.led_svm_limit_minus.On = true;
            this.led_svm_limit_minus.Size = new System.Drawing.Size(16, 18);
            this.led_svm_limit_minus.TabIndex = 530;
            this.led_svm_limit_minus.Text = "led4";
            // 
            // led_svm_limit_plus
            // 
            this.led_svm_limit_plus.Color_Off = System.Drawing.Color.Empty;
            this.led_svm_limit_plus.Location = new System.Drawing.Point(161, 245);
            this.led_svm_limit_plus.Name = "led_svm_limit_plus";
            this.led_svm_limit_plus.On = true;
            this.led_svm_limit_plus.Size = new System.Drawing.Size(16, 18);
            this.led_svm_limit_plus.TabIndex = 528;
            this.led_svm_limit_plus.Text = "led4";
            // 
            // btn_servo_absolute
            // 
            this.btn_servo_absolute.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_servo_absolute.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_servo_absolute.Location = new System.Drawing.Point(157, 201);
            this.btn_servo_absolute.Name = "btn_servo_absolute";
            this.btn_servo_absolute.Size = new System.Drawing.Size(61, 36);
            this.btn_servo_absolute.TabIndex = 11;
            this.btn_servo_absolute.Tag = "";
            this.btn_servo_absolute.Text = "절대위치\r\n이동";
            this.btn_servo_absolute.UseVisualStyleBackColor = true;
            // 
            // btn_servo_home
            // 
            this.btn_servo_home.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_servo_home.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_servo_home.Location = new System.Drawing.Point(24, 46);
            this.btn_servo_home.Name = "btn_servo_home";
            this.btn_servo_home.Size = new System.Drawing.Size(80, 23);
            this.btn_servo_home.TabIndex = 9;
            this.btn_servo_home.Tag = "";
            this.btn_servo_home.Text = "홍";
            this.btn_servo_home.UseVisualStyleBackColor = true;
            // 
            // btn_servo_alarm
            // 
            this.btn_servo_alarm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_servo_alarm.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_servo_alarm.Location = new System.Drawing.Point(138, 46);
            this.btn_servo_alarm.Name = "btn_servo_alarm";
            this.btn_servo_alarm.Size = new System.Drawing.Size(80, 23);
            this.btn_servo_alarm.TabIndex = 8;
            this.btn_servo_alarm.Tag = "";
            this.btn_servo_alarm.Text = "Alarm Reset";
            this.btn_servo_alarm.UseVisualStyleBackColor = true;
            // 
            // btn_servo_servo_on
            // 
            this.btn_servo_servo_on.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_servo_servo_on.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_servo_servo_on.Location = new System.Drawing.Point(24, 20);
            this.btn_servo_servo_on.Name = "btn_servo_servo_on";
            this.btn_servo_servo_on.Size = new System.Drawing.Size(80, 23);
            this.btn_servo_servo_on.TabIndex = 7;
            this.btn_servo_servo_on.Tag = "";
            this.btn_servo_servo_on.Text = "서보 ON";
            this.btn_servo_servo_on.UseVisualStyleBackColor = true;
            // 
            // btn_servo_servo_off
            // 
            this.btn_servo_servo_off.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_servo_servo_off.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_servo_servo_off.Location = new System.Drawing.Point(138, 20);
            this.btn_servo_servo_off.Name = "btn_servo_servo_off";
            this.btn_servo_servo_off.Size = new System.Drawing.Size(80, 23);
            this.btn_servo_servo_off.TabIndex = 6;
            this.btn_servo_servo_off.Tag = "";
            this.btn_servo_servo_off.Text = "서보 OFF";
            this.btn_servo_servo_off.UseVisualStyleBackColor = true;
            // 
            // lb_unit_vel
            // 
            this.lb_unit_vel.AutoSize = true;
            this.lb_unit_vel.Font = new System.Drawing.Font("맑은 고딕", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_unit_vel.ForeColor = System.Drawing.Color.White;
            this.lb_unit_vel.Location = new System.Drawing.Point(99, 219);
            this.lb_unit_vel.Margin = new System.Windows.Forms.Padding(3, 200, 3, 0);
            this.lb_unit_vel.Name = "lb_unit_vel";
            this.lb_unit_vel.Size = new System.Drawing.Size(22, 12);
            this.lb_unit_vel.TabIndex = 548;
            this.lb_unit_vel.Text = "Acel";
            // 
            // lb_unit_acel
            // 
            this.lb_unit_acel.AutoSize = true;
            this.lb_unit_acel.Font = new System.Drawing.Font("맑은 고딕", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_unit_acel.ForeColor = System.Drawing.Color.White;
            this.lb_unit_acel.Location = new System.Drawing.Point(99, 194);
            this.lb_unit_acel.Margin = new System.Windows.Forms.Padding(3, 200, 3, 0);
            this.lb_unit_acel.Name = "lb_unit_acel";
            this.lb_unit_acel.Size = new System.Drawing.Size(22, 12);
            this.lb_unit_acel.TabIndex = 547;
            this.lb_unit_acel.Text = "Acel";
            // 
            // lb_unit_decel
            // 
            this.lb_unit_decel.AutoSize = true;
            this.lb_unit_decel.Font = new System.Drawing.Font("맑은 고딕", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_unit_decel.ForeColor = System.Drawing.Color.White;
            this.lb_unit_decel.Location = new System.Drawing.Point(99, 169);
            this.lb_unit_decel.Margin = new System.Windows.Forms.Padding(3, 200, 3, 0);
            this.lb_unit_decel.Name = "lb_unit_decel";
            this.lb_unit_decel.Size = new System.Drawing.Size(27, 12);
            this.lb_unit_decel.TabIndex = 546;
            this.lb_unit_decel.Text = "Decel";
            // 
            // lb_LimitN
            // 
            this.lb_LimitN.AutoSize = true;
            this.lb_LimitN.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_LimitN.ForeColor = System.Drawing.Color.White;
            this.lb_LimitN.Location = new System.Drawing.Point(182, 264);
            this.lb_LimitN.Margin = new System.Windows.Forms.Padding(3, 200, 3, 0);
            this.lb_LimitN.Name = "lb_LimitN";
            this.lb_LimitN.Size = new System.Drawing.Size(34, 13);
            this.lb_LimitN.TabIndex = 529;
            this.lb_LimitN.Text = "리밋-";
            // 
            // lb_LimitP
            // 
            this.lb_LimitP.AutoSize = true;
            this.lb_LimitP.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_LimitP.ForeColor = System.Drawing.Color.White;
            this.lb_LimitP.Location = new System.Drawing.Point(182, 247);
            this.lb_LimitP.Margin = new System.Windows.Forms.Padding(3, 200, 3, 0);
            this.lb_LimitP.Name = "lb_LimitP";
            this.lb_LimitP.Size = new System.Drawing.Size(37, 13);
            this.lb_LimitP.TabIndex = 527;
            this.lb_LimitP.Text = "리밋+";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(119, 149);
            this.label1.Margin = new System.Windows.Forms.Padding(3, 200, 3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 13);
            this.label1.TabIndex = 550;
            this.label1.Text = "Alarm No :";
            // 
            // lb_alarm_no
            // 
            this.lb_alarm_no.AutoSize = true;
            this.lb_alarm_no.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_alarm_no.ForeColor = System.Drawing.Color.White;
            this.lb_alarm_no.Location = new System.Drawing.Point(183, 149);
            this.lb_alarm_no.Margin = new System.Windows.Forms.Padding(3, 200, 3, 0);
            this.lb_alarm_no.Name = "lb_alarm_no";
            this.lb_alarm_no.Size = new System.Drawing.Size(13, 13);
            this.lb_alarm_no.TabIndex = 549;
            this.lb_alarm_no.Text = "0";
            // 
            // pictureBox_Direction
            // 
            this.pictureBox_Direction.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox_Direction.ErrorImage = null;
            this.pictureBox_Direction.Location = new System.Drawing.Point(138, 76);
            this.pictureBox_Direction.Name = "pictureBox_Direction";
            this.pictureBox_Direction.Size = new System.Drawing.Size(80, 65);
            this.pictureBox_Direction.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_Direction.TabIndex = 1202;
            this.pictureBox_Direction.TabStop = false;
            // 
            // SVM_Control
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.Controls.Add(this.gb_Name);
            this.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "SVM_Control";
            this.Size = new System.Drawing.Size(230, 289);
            this.Tag = "";
            this.Load += new System.EventHandler(this.SVM_Control_Load);
            this.VisibleChanged += new System.EventHandler(this.SVM_Control_VisibleChanged);
            this.gb_Name.ResumeLayout(false);
            this.gb_Name.PerformLayout();
            this.gb_Position.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Direction)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gb_Name;
        private EF.Controls.LED led_svm_limit_minus;
        private EF.Controls.LED led_svm_limit_plus;
        private System.Windows.Forms.Label lb_servo_position;
        private System.Windows.Forms.Button btn_servo_position;
        private System.Windows.Forms.Button btn_servo_absolute;
        private System.Windows.Forms.Button btn_servo_home;
        private System.Windows.Forms.Button btn_servo_alarm;
        private System.Windows.Forms.Button btn_servo_servo_on;
        private System.Windows.Forms.Button btn_servo_servo_off;
        private System.Windows.Forms.Label lb_LimitN;
        private System.Windows.Forms.Label lb_LimitP;
        private System.Windows.Forms.Button btn_servo_clearpos;
        private EF.Controls.LED led_svm_Home_State;
        private EF.Controls.LED led_svm_Servo_State;
        private System.Windows.Forms.Button btn_CW;
        private System.Windows.Forms.Button btn_CCW;
        private EF.Controls.LED led_svm_Alarm_State;
        private System.Windows.Forms.GroupBox gb_Position;
        private System.Windows.Forms.Button btn_servo_Vel;
        private System.Windows.Forms.Label lb_Vel;
        private System.Windows.Forms.Button btn_servo_Dcel;
        private System.Windows.Forms.Label lb_Dcel;
        private System.Windows.Forms.Button btn_servo_Acel;
        private System.Windows.Forms.Label lb_Acel;
        private EF.Controls.LED led_svm_InPos_State;
        private System.Windows.Forms.RadioButton rd_Rel;
        private System.Windows.Forms.RadioButton rd_Jog;
		private System.Windows.Forms.Label lb_unit_decel;
		private System.Windows.Forms.Label lb_unit_vel;
		private System.Windows.Forms.Label lb_unit_acel;
        private System.Windows.Forms.Label lb_alarm_no;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox_Direction;
        private System.Windows.Forms.Label label_Minus_Home;
        private System.Windows.Forms.Label label_Plus_NoHome;
        private System.Windows.Forms.Label label_Plus_Home;
        private System.Windows.Forms.Label label_Minus_NoHome;
    }
}
