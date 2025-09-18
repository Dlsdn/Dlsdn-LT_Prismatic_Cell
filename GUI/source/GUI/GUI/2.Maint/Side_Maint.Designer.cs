
namespace GUI
{
	partial class Side_Maint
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
            this.btn_maint = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btn_maint
            // 
            this.btn_maint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btn_maint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_maint.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_maint.ForeColor = System.Drawing.Color.White;
            this.btn_maint.Location = new System.Drawing.Point(12, 12);
            this.btn_maint.Name = "btn_maint";
            this.btn_maint.Size = new System.Drawing.Size(126, 68);
            this.btn_maint.TabIndex = 4;
            this.btn_maint.Text = "수동조작";
            this.btn_maint.UseVisualStyleBackColor = false;
            // 
            // Side_Maint
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.ClientSize = new System.Drawing.Size(150, 1000);
            this.ControlBox = false;
            this.Controls.Add(this.btn_maint);
            this.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Side_Maint";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Load += new System.EventHandler(this.Side_Maint_Load);
            this.ResumeLayout(false);

		}

		#endregion
		private System.Windows.Forms.Button btn_maint;
    }
}