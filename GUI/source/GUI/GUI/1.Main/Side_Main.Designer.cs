
namespace GUI
{
	partial class Side_Main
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
            this.btn_main = new System.Windows.Forms.Button();
            this.btn_db_sync = new System.Windows.Forms.Button();
            this.lb_version = new System.Windows.Forms.Label();
            this.lb_version_gui = new System.Windows.Forms.Label();
            this.lb_version_seq = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btn_main
            // 
            this.btn_main.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btn_main.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_main.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_main.ForeColor = System.Drawing.Color.White;
            this.btn_main.Location = new System.Drawing.Point(12, 10);
            this.btn_main.Name = "btn_main";
            this.btn_main.Size = new System.Drawing.Size(126, 68);
            this.btn_main.TabIndex = 3;
            this.btn_main.Text = "메인";
            this.btn_main.UseVisualStyleBackColor = false;
            // 
            // btn_db_sync
            // 
            this.btn_db_sync.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btn_db_sync.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_db_sync.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_db_sync.ForeColor = System.Drawing.Color.White;
            this.btn_db_sync.Location = new System.Drawing.Point(12, 87);
            this.btn_db_sync.Name = "btn_db_sync";
            this.btn_db_sync.Size = new System.Drawing.Size(126, 68);
            this.btn_db_sync.TabIndex = 5;
            this.btn_db_sync.Text = "캔 정보 수정";
            this.btn_db_sync.UseVisualStyleBackColor = false;
            // 
            // lb_version
            // 
            this.lb_version.Font = new System.Drawing.Font("맑은 고딕", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_version.ForeColor = System.Drawing.Color.Yellow;
            this.lb_version.Location = new System.Drawing.Point(2, 840);
            this.lb_version.Margin = new System.Windows.Forms.Padding(3, 200, 3, 0);
            this.lb_version.Name = "lb_version";
            this.lb_version.Size = new System.Drawing.Size(146, 33);
            this.lb_version.TabIndex = 6;
            this.lb_version.Text = "버젼";
            this.lb_version.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lb_version_gui
            // 
            this.lb_version_gui.AutoSize = true;
            this.lb_version_gui.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_version_gui.ForeColor = System.Drawing.Color.White;
            this.lb_version_gui.Location = new System.Drawing.Point(7, 882);
            this.lb_version_gui.Name = "lb_version_gui";
            this.lb_version_gui.Size = new System.Drawing.Size(50, 20);
            this.lb_version_gui.TabIndex = 7;
            this.lb_version_gui.Text = "GUI : ";
            // 
            // lb_version_seq
            // 
            this.lb_version_seq.AutoSize = true;
            this.lb_version_seq.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_version_seq.ForeColor = System.Drawing.Color.White;
            this.lb_version_seq.Location = new System.Drawing.Point(7, 911);
            this.lb_version_seq.Name = "lb_version_seq";
            this.lb_version_seq.Size = new System.Drawing.Size(51, 20);
            this.lb_version_seq.TabIndex = 8;
            this.lb_version_seq.Text = "SEQ : ";
            // 
            // Side_Main
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.ClientSize = new System.Drawing.Size(150, 1000);
            this.ControlBox = false;
            this.Controls.Add(this.lb_version_seq);
            this.Controls.Add(this.lb_version_gui);
            this.Controls.Add(this.lb_version);
            this.Controls.Add(this.btn_db_sync);
            this.Controls.Add(this.btn_main);
            this.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Side_Main";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "";
            this.Load += new System.EventHandler(this.Side_Main_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

		}

		#endregion
		private System.Windows.Forms.Button btn_main;
		private System.Windows.Forms.Button btn_db_sync;
        private System.Windows.Forms.Label lb_version;
        private System.Windows.Forms.Label lb_version_gui;
        private System.Windows.Forms.Label lb_version_seq;
    }
}