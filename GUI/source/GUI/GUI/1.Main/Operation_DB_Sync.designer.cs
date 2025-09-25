
namespace GUI
{
	partial class Operation_DB_Sync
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Operation_DB_Sync));
            this.tmr_update = new System.Windows.Forms.Timer(this.components);
            this.lb_dbsync_notion = new System.Windows.Forms.Label();
            this.lb_dbsync_title = new System.Windows.Forms.Label();
            this.btn_db_all_delete = new System.Windows.Forms.Button();
            this.label12 = new System.Windows.Forms.Label();
            this.pic_insstageb_to_insstagea = new System.Windows.Forms.PictureBox();
            this.pic_insstagea_to_insstageb = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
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
            this.pn_openr_a_inspection = new System.Windows.Forms.Panel();
            this.pictureBox11 = new System.Windows.Forms.PictureBox();
            this.led3 = new EF.Controls.LED();
            this.led2 = new EF.Controls.LED();
            this.pn_ins_stagea = new System.Windows.Forms.Panel();
            this.lb_ins_stage_motor = new System.Windows.Forms.Label();
            this.lb_ins_stagea_pos = new System.Windows.Forms.Label();
            this.lb_title_ins_stagea = new System.Windows.Forms.Label();
            this.led_ins_stagea = new EF.Controls.LED();
            this.pn_ins_stagea_align2 = new System.Windows.Forms.Panel();
            this.pn_ins_stagea_align1 = new System.Windows.Forms.Panel();
            this.grid_ins_stagea = new EF.Controls.Grid();
            this.led1 = new EF.Controls.LED();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox9 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.led_tray_transfer_up = new EF.Controls.LED();
            this.label3 = new System.Windows.Forms.Label();
            this.panel22 = new System.Windows.Forms.Panel();
            this.pn_3d_scan_inspection = new System.Windows.Forms.Panel();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pn_ins_stageb = new System.Windows.Forms.Panel();
            this.lb_ins_stageb_motor = new System.Windows.Forms.Label();
            this.lb_ins_stageb_pos = new System.Windows.Forms.Label();
            this.lb_title_ins_stageb = new System.Windows.Forms.Label();
            this.led_ins_stageb = new EF.Controls.LED();
            this.grid_ins_stageb = new EF.Controls.Grid();
            ((System.ComponentModel.ISupportInitialize)(this.pic_insstageb_to_insstagea)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_insstagea_to_insstageb)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox11)).BeginInit();
            this.pn_ins_stagea.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_ins_stagea)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panel22.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            this.pn_ins_stageb.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_ins_stageb)).BeginInit();
            this.SuspendLayout();
            // 
            // tmr_update
            // 
            this.tmr_update.Tick += new System.EventHandler(this.tmr_update_Tick);
            // 
            // lb_dbsync_notion
            // 
            this.lb_dbsync_notion.AutoSize = true;
            this.lb_dbsync_notion.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_dbsync_notion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.lb_dbsync_notion.Location = new System.Drawing.Point(9, 50);
            this.lb_dbsync_notion.Margin = new System.Windows.Forms.Padding(3, 200, 3, 0);
            this.lb_dbsync_notion.Name = "lb_dbsync_notion";
            this.lb_dbsync_notion.Size = new System.Drawing.Size(465, 63);
            this.lb_dbsync_notion.TabIndex = 1292;
            this.lb_dbsync_notion.Text = "DB Change Condition \r\n설비 모드가 \'수동\' 이거나 \r\nLOT 운영 모드가 \'종료\' 이거나 \'일시 정지\' 상태에서 수정 가능";
            // 
            // lb_dbsync_title
            // 
            this.lb_dbsync_title.AutoSize = true;
            this.lb_dbsync_title.Font = new System.Drawing.Font("맑은 고딕", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_dbsync_title.ForeColor = System.Drawing.Color.Yellow;
            this.lb_dbsync_title.Location = new System.Drawing.Point(3, 5);
            this.lb_dbsync_title.Margin = new System.Windows.Forms.Padding(3, 200, 3, 0);
            this.lb_dbsync_title.Name = "lb_dbsync_title";
            this.lb_dbsync_title.Size = new System.Drawing.Size(292, 25);
            this.lb_dbsync_title.TabIndex = 1291;
            this.lb_dbsync_title.Text = "◎ Operation - Main - DB Sync";
            // 
            // btn_db_all_delete
            // 
            this.btn_db_all_delete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_db_all_delete.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_db_all_delete.ForeColor = System.Drawing.Color.White;
            this.btn_db_all_delete.Location = new System.Drawing.Point(6, 777);
            this.btn_db_all_delete.Name = "btn_db_all_delete";
            this.btn_db_all_delete.Size = new System.Drawing.Size(375, 211);
            this.btn_db_all_delete.TabIndex = 1976;
            this.btn_db_all_delete.Text = "DB All Delete\r\n(정보 전체 삭제)";
            this.btn_db_all_delete.UseVisualStyleBackColor = true;
            this.btn_db_all_delete.Click += new System.EventHandler(this.btn_db_all_delete_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.label12.Location = new System.Drawing.Point(7, 145);
            this.label12.Margin = new System.Windows.Forms.Padding(3, 200, 3, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(575, 63);
            this.label12.TabIndex = 1983;
            this.label12.Text = "캔 정보 수정\r\n-. 실제 CAN 위치 여부 확인 후 해당 위치 캔 제거 / 이동 을 진행 한다\r\n-. 변경 하고자 하는 모듈의 캔정보(DB표시)" +
    " 부분을 클릭 수정 POPUP 표시됨 ";
            // 
            // pic_insstageb_to_insstagea
            // 
            this.pic_insstageb_to_insstagea.BackgroundImage = global::GUI.Properties.Resources.arrow_138_32;
            this.pic_insstageb_to_insstagea.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_insstageb_to_insstagea.Location = new System.Drawing.Point(178, 13);
            this.pic_insstageb_to_insstagea.Name = "pic_insstageb_to_insstagea";
            this.pic_insstageb_to_insstagea.Size = new System.Drawing.Size(30, 30);
            this.pic_insstageb_to_insstagea.TabIndex = 2224;
            this.pic_insstageb_to_insstagea.TabStop = false;
            this.pic_insstageb_to_insstagea.Click += new System.EventHandler(this.pic_insstageb_to_insstagea_Click);
            // 
            // pic_insstagea_to_insstageb
            // 
            this.pic_insstagea_to_insstageb.BackgroundImage = global::GUI.Properties.Resources.arrow_293_32;
            this.pic_insstagea_to_insstageb.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_insstagea_to_insstageb.Location = new System.Drawing.Point(178, 74);
            this.pic_insstagea_to_insstageb.Name = "pic_insstagea_to_insstageb";
            this.pic_insstagea_to_insstageb.Size = new System.Drawing.Size(30, 30);
            this.pic_insstagea_to_insstageb.TabIndex = 2223;
            this.pic_insstagea_to_insstageb.TabStop = false;
            this.pic_insstagea_to_insstageb.Click += new System.EventHandler(this.pic_insstagea_to_insstageb_Click);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.DimGray;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label2.ForeColor = System.Drawing.Color.Yellow;
            this.label2.Location = new System.Drawing.Point(1029, 259);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(179, 23);
            this.label2.TabIndex = 2274;
            this.label2.Text = "Long DisplacementB";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.DimGray;
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label7.ForeColor = System.Drawing.Color.Yellow;
            this.label7.Location = new System.Drawing.Point(671, 259);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(179, 23);
            this.label7.TabIndex = 2273;
            this.label7.Text = "Short Displacement";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.DimGray;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label5.ForeColor = System.Drawing.Color.Yellow;
            this.label5.Location = new System.Drawing.Point(850, 259);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(179, 23);
            this.label5.TabIndex = 2272;
            this.label5.Text = "Opening RadiusB";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.DimGray;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label4.ForeColor = System.Drawing.Color.Yellow;
            this.label4.Location = new System.Drawing.Point(492, 259);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(179, 23);
            this.label4.TabIndex = 2271;
            this.label4.Text = "Telecentric";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.DimGray;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.ForeColor = System.Drawing.Color.Yellow;
            this.label1.Location = new System.Drawing.Point(313, 259);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(179, 23);
            this.label1.TabIndex = 2270;
            this.label1.Text = "Opening RadiusA";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.DimGray;
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label6.ForeColor = System.Drawing.Color.Yellow;
            this.label6.Location = new System.Drawing.Point(134, 259);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(179, 23);
            this.label6.TabIndex = 2268;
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
            this.panel2.Controls.Add(this.pic_insstagea_to_insstageb);
            this.panel2.Controls.Add(this.pn_ins_stagea);
            this.panel2.Controls.Add(this.led1);
            this.panel2.Controls.Add(this.pictureBox3);
            this.panel2.Controls.Add(this.pictureBox9);
            this.panel2.Controls.Add(this.pictureBox2);
            this.panel2.Controls.Add(this.led_tray_transfer_up);
            this.panel2.Location = new System.Drawing.Point(134, 285);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1074, 152);
            this.panel2.TabIndex = 2269;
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
            this.grid_ins_stagea._grid_event_click += new EF.Controls.DELEGATE_GRID_CLICK(this.grid_event_click);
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
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.DimGray;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.ForeColor = System.Drawing.Color.Yellow;
            this.label3.Location = new System.Drawing.Point(134, 487);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(267, 25);
            this.label3.TabIndex = 2276;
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
            this.panel22.Controls.Add(this.pic_insstageb_to_insstagea);
            this.panel22.Location = new System.Drawing.Point(134, 518);
            this.panel22.Name = "panel22";
            this.panel22.Size = new System.Drawing.Size(267, 191);
            this.panel22.TabIndex = 2275;
            // 
            // pn_3d_scan_inspection
            // 
            this.pn_3d_scan_inspection.BackColor = System.Drawing.Color.Lime;
            this.pn_3d_scan_inspection.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pn_3d_scan_inspection.Location = new System.Drawing.Point(117, 35);
            this.pn_3d_scan_inspection.Name = "pn_3d_scan_inspection";
            this.pn_3d_scan_inspection.Size = new System.Drawing.Size(31, 8);
            this.pn_3d_scan_inspection.TabIndex = 2241;
            // 
            // pictureBox4
            // 
            this.pictureBox4.ErrorImage = global::GUI.Properties.Resources.carmera;
            this.pictureBox4.Image = global::GUI.Properties.Resources.carmera;
            this.pictureBox4.Location = new System.Drawing.Point(116, 3);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(31, 33);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox4.TabIndex = 2242;
            this.pictureBox4.TabStop = false;
            // 
            // pn_ins_stageb
            // 
            this.pn_ins_stageb.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.pn_ins_stageb.Controls.Add(this.lb_ins_stageb_motor);
            this.pn_ins_stageb.Controls.Add(this.lb_ins_stageb_pos);
            this.pn_ins_stageb.Controls.Add(this.lb_title_ins_stageb);
            this.pn_ins_stageb.Controls.Add(this.led_ins_stageb);
            this.pn_ins_stageb.Controls.Add(this.grid_ins_stageb);
            this.pn_ins_stageb.Location = new System.Drawing.Point(0, 70);
            this.pn_ins_stageb.Name = "pn_ins_stageb";
            this.pn_ins_stageb.Size = new System.Drawing.Size(152, 54);
            this.pn_ins_stageb.TabIndex = 2289;
            // 
            // lb_ins_stageb_motor
            // 
            this.lb_ins_stageb_motor.AutoSize = true;
            this.lb_ins_stageb_motor.Font = new System.Drawing.Font("맑은 고딕", 5.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.lb_ins_stageb_motor.ForeColor = System.Drawing.Color.Black;
            this.lb_ins_stageb_motor.Location = new System.Drawing.Point(69, 19);
            this.lb_ins_stageb_motor.Name = "lb_ins_stageb_motor";
            this.lb_ins_stageb_motor.Size = new System.Drawing.Size(64, 22);
            this.lb_ins_stageb_motor.TabIndex = 2292;
            this.lb_ins_stageb_motor.Text = "X[0] : 100.000 \r\nZ[0] : 100.000\r\n";
            // 
            // lb_ins_stageb_pos
            // 
            this.lb_ins_stageb_pos.AutoSize = true;
            this.lb_ins_stageb_pos.Font = new System.Drawing.Font("맑은 고딕", 5.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.lb_ins_stageb_pos.ForeColor = System.Drawing.Color.Black;
            this.lb_ins_stageb_pos.Location = new System.Drawing.Point(2, 40);
            this.lb_ins_stageb_pos.Name = "lb_ins_stageb_pos";
            this.lb_ins_stageb_pos.Size = new System.Drawing.Size(84, 11);
            this.lb_ins_stageb_pos.TabIndex = 2290;
            this.lb_ins_stageb_pos.Text = "InspectionTelecentric";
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
            // grid_ins_stageb
            // 
            this.grid_ins_stageb._Config_File_Link = "";
            this.grid_ins_stageb._Config_File_Open = false;
            this.grid_ins_stageb._Count_Col = 1;
            this.grid_ins_stageb._Count_Row = 1;
            this.grid_ins_stageb._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_ins_stageb._Design")));
            this.grid_ins_stageb._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid_ins_stageb._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid_ins_stageb._Drag_Box_Show = false;
            this.grid_ins_stageb._Error_MessageBox_Show = false;
            this.grid_ins_stageb._Fixed_Cols = 0;
            this.grid_ins_stageb._Fixed_Rows = 0;
            this.grid_ins_stageb._Scroll_Horizontal = false;
            this.grid_ins_stageb._Scroll_Vertical = false;
            this.grid_ins_stageb._Selection_Mode = SourceGrid2.GridSelectionMode.None;
            this.grid_ins_stageb.AutoSizeMinHeight = 20;
            this.grid_ins_stageb.AutoSizeMinWidth = 20;
            this.grid_ins_stageb.AutoStretchColumnsToFitWidth = false;
            this.grid_ins_stageb.AutoStretchRowsToFitHeight = false;
            this.grid_ins_stageb.BackColor = System.Drawing.Color.White;
            this.grid_ins_stageb.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid_ins_stageb.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid_ins_stageb.CustomSort = false;
            this.grid_ins_stageb.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid_ins_stageb.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid_ins_stageb.GridToolTipActive = true;
            this.grid_ins_stageb.Location = new System.Drawing.Point(3, 10);
            this.grid_ins_stageb.Name = "grid_ins_stageb";
            this.grid_ins_stageb.Size = new System.Drawing.Size(42, 22);
            this.grid_ins_stageb.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid_ins_stageb.TabIndex = 1264;
            this.grid_ins_stageb._grid_event_click += new EF.Controls.DELEGATE_GRID_CLICK(this.grid_event_click);
            // 
            // Operation_DB_Sync
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.ClientSize = new System.Drawing.Size(1770, 1000);
            this.ControlBox = false;
            this.Controls.Add(this.label3);
            this.Controls.Add(this.panel22);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.btn_db_all_delete);
            this.Controls.Add(this.lb_dbsync_notion);
            this.Controls.Add(this.lb_dbsync_title);
            this.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Operation_DB_Sync";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "23";
            this.Load += new System.EventHandler(this.Operation_DB_Sync_Load);
            this.VisibleChanged += new System.EventHandler(this.Operation_DB_Sync_VisibleChanged);
            ((System.ComponentModel.ISupportInitialize)(this.pic_insstageb_to_insstagea)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_insstagea_to_insstageb)).EndInit();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox11)).EndInit();
            this.pn_ins_stagea.ResumeLayout(false);
            this.pn_ins_stagea.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_ins_stagea)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panel22.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            this.pn_ins_stageb.ResumeLayout(false);
            this.pn_ins_stageb.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_ins_stageb)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

		}

		#endregion
		private System.Windows.Forms.Timer tmr_update;
        private System.Windows.Forms.Label lb_dbsync_notion;
        private System.Windows.Forms.Label lb_dbsync_title;
        private System.Windows.Forms.Button btn_db_all_delete;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.PictureBox pic_insstageb_to_insstagea;
        private System.Windows.Forms.PictureBox pic_insstagea_to_insstageb;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel pn_openr_b_inspection;
        private System.Windows.Forms.PictureBox pictureBox6;
        private System.Windows.Forms.Panel pn_telecentric_inspection;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel pn_openr_a_inspection;
        private System.Windows.Forms.PictureBox pictureBox11;
        private EF.Controls.LED led3;
        private EF.Controls.LED led2;
        private System.Windows.Forms.Panel pn_ins_stagea;
        private System.Windows.Forms.Label lb_ins_stage_motor;
        private System.Windows.Forms.Label lb_ins_stagea_pos;
        private System.Windows.Forms.Label lb_title_ins_stagea;
        private EF.Controls.LED led_ins_stagea;
        private System.Windows.Forms.Panel pn_ins_stagea_align2;
        private System.Windows.Forms.Panel pn_ins_stagea_align1;
        private EF.Controls.Grid grid_ins_stagea;
        private EF.Controls.LED led1;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox9;
        private System.Windows.Forms.PictureBox pictureBox2;
        private EF.Controls.LED led_tray_transfer_up;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel22;
        private System.Windows.Forms.Panel pn_3d_scan_inspection;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.Panel pn_ins_stageb;
        private System.Windows.Forms.Label lb_ins_stageb_motor;
        private System.Windows.Forms.Label lb_ins_stageb_pos;
        private System.Windows.Forms.Label lb_title_ins_stageb;
        private EF.Controls.LED led_ins_stageb;
        private EF.Controls.Grid grid_ins_stageb;
    }
}