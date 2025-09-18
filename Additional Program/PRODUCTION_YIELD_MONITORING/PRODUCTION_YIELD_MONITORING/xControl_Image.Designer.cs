
namespace PRODUCTION_YIELD_MONITORING
{
	partial class xControl_Image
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
			this.lb = new System.Windows.Forms.Label();
			this.pic = new System.Windows.Forms.PictureBox();
			((System.ComponentModel.ISupportInitialize)(this.pic)).BeginInit();
			this.SuspendLayout();
			// 
			// lb
			// 
			this.lb.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lb.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.lb.ForeColor = System.Drawing.Color.Yellow;
			this.lb.Location = new System.Drawing.Point(0, 1);
			this.lb.Name = "lb";
			this.lb.Size = new System.Drawing.Size(400, 19);
			this.lb.TabIndex = 1041;
			this.lb.Text = "Image Title";
			this.lb.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// pic
			// 
			this.pic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.pic.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.pic.Location = new System.Drawing.Point(0, 22);
			this.pic.Name = "pic";
			this.pic.Size = new System.Drawing.Size(400, 400);
			this.pic.TabIndex = 1040;
			this.pic.TabStop = false;
			this.pic.Tag = "1";
			this.pic.Paint += new System.Windows.Forms.PaintEventHandler(this.pic_Paint);
			this.pic.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pic_MouseDown);
			this.pic.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pic_MouseMove);
			// 
			// xControl_Image
			// 
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.Controls.Add(this.pic);
			this.Controls.Add(this.lb);
			this.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.Name = "xControl_Image";
			this.Size = new System.Drawing.Size(410, 463);
			this.SizeChanged += new System.EventHandler(this.xControl_Image_SizeChanged);
			((System.ComponentModel.ISupportInitialize)(this.pic)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion
		private System.Windows.Forms.Label lb;
		private System.Windows.Forms.PictureBox pic;
	}
}
