
namespace GUI
{
	partial class Recipe_Control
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
            this.btn_setting = new System.Windows.Forms.Button();
            this.btn_cylinder = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btn_setting
            // 
            this.btn_setting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_setting.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_setting.ForeColor = System.Drawing.Color.Yellow;
            this.btn_setting.Location = new System.Drawing.Point(12, 15);
            this.btn_setting.Name = "btn_setting";
            this.btn_setting.Size = new System.Drawing.Size(241, 51);
            this.btn_setting.TabIndex = 1997;
            this.btn_setting.Tag = "";
            this.btn_setting.Text = "세팅 설정 값";
            this.btn_setting.UseVisualStyleBackColor = true;
            this.btn_setting.Click += new System.EventHandler(this.btn_setting_Click);
            // 
            // btn_cylinder
            // 
            this.btn_cylinder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_cylinder.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_cylinder.ForeColor = System.Drawing.Color.Yellow;
            this.btn_cylinder.Location = new System.Drawing.Point(259, 15);
            this.btn_cylinder.Name = "btn_cylinder";
            this.btn_cylinder.Size = new System.Drawing.Size(241, 51);
            this.btn_cylinder.TabIndex = 1998;
            this.btn_cylinder.Tag = "";
            this.btn_cylinder.Text = "실린더 제어 및 사이클";
            this.btn_cylinder.UseVisualStyleBackColor = true;
            this.btn_cylinder.Click += new System.EventHandler(this.btn_cylinder_Click);
            // 
            // Recipe_Control
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.ClientSize = new System.Drawing.Size(1920, 80);
            this.ControlBox = false;
            this.Controls.Add(this.btn_cylinder);
            this.Controls.Add(this.btn_setting);
            this.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Recipe_Control";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "";
            this.Load += new System.EventHandler(this.Recipe_Control_Load);
            this.VisibleChanged += new System.EventHandler(this.Recipe_Control_VisibleChanged);
            this.ResumeLayout(false);

		}

        #endregion

        private System.Windows.Forms.Button btn_setting;
        private System.Windows.Forms.Button btn_cylinder;
    }
}