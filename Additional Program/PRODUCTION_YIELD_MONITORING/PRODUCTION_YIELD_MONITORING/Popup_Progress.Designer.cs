
namespace PRODUCTION_YIELD_MONITORING
{
	partial class Popup_Progress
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Popup_Progress));
			this.pgb = new System.Windows.Forms.ProgressBar();
			this.lb_time = new System.Windows.Forms.Label();
			this.lb_info = new System.Windows.Forms.Label();
			this.btn_cancel = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// pgb
			// 
			this.pgb.Location = new System.Drawing.Point(12, 59);
			this.pgb.Name = "pgb";
			this.pgb.Size = new System.Drawing.Size(1060, 38);
			this.pgb.TabIndex = 2;
			this.pgb.Value = 50;
			// 
			// lb_time
			// 
			this.lb_time.AutoSize = true;
			this.lb_time.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.lb_time.ForeColor = System.Drawing.Color.White;
			this.lb_time.Image = global::PRODUCTION_YIELD_MONITORING.Properties.Resources.time_10_16;
			this.lb_time.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lb_time.Location = new System.Drawing.Point(12, 141);
			this.lb_time.Name = "lb_time";
			this.lb_time.Size = new System.Drawing.Size(46, 17);
			this.lb_time.TabIndex = 4;
			this.lb_time.Text = "label1";
			// 
			// lb_info
			// 
			this.lb_info.AutoSize = true;
			this.lb_info.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.lb_info.ForeColor = System.Drawing.Color.White;
			this.lb_info.Image = global::PRODUCTION_YIELD_MONITORING.Properties.Resources.info_16;
			this.lb_info.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lb_info.Location = new System.Drawing.Point(12, 11);
			this.lb_info.Name = "lb_info";
			this.lb_info.Size = new System.Drawing.Size(46, 17);
			this.lb_info.TabIndex = 3;
			this.lb_info.Text = "label1";
			// 
			// btn_cancel
			// 
			this.btn_cancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btn_cancel.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.btn_cancel.ForeColor = System.Drawing.Color.White;
			this.btn_cancel.Image = global::PRODUCTION_YIELD_MONITORING.Properties.Resources.cancel_32;
			this.btn_cancel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_cancel.Location = new System.Drawing.Point(954, 108);
			this.btn_cancel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_cancel.Name = "btn_cancel";
			this.btn_cancel.Size = new System.Drawing.Size(118, 50);
			this.btn_cancel.TabIndex = 1;
			this.btn_cancel.Text = "CANCEL";
			this.btn_cancel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_cancel.UseVisualStyleBackColor = true;
			this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
			// 
			// Popup_Progress
			// 
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
			this.ClientSize = new System.Drawing.Size(1084, 171);
			this.ControlBox = false;
			this.Controls.Add(this.lb_time);
			this.Controls.Add(this.lb_info);
			this.Controls.Add(this.pgb);
			this.Controls.Add(this.btn_cancel);
			this.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "Popup_Progress";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "PROGRESS MONITORING";
			this.TopMost = true;
			this.VisibleChanged += new System.EventHandler(this.Popup_Progress_VisibleChanged);
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Button btn_cancel;
		private System.Windows.Forms.ProgressBar pgb;
		private System.Windows.Forms.Label lb_info;
		private System.Windows.Forms.Label lb_time;
	}
}