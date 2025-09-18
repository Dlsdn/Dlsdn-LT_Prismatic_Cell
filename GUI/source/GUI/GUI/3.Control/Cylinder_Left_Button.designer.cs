
namespace GUI
{
    partial class Cylinder_Left_Button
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
            this.btn_Left_ON = new System.Windows.Forms.Button();
            this.led_Left_Input = new EF.Controls.LED();
            this.pn_Left_Out = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // btn_Left_ON
            // 
            this.btn_Left_ON.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_Left_ON.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Left_ON.Location = new System.Drawing.Point(0, 0);
            this.btn_Left_ON.Name = "btn_Left_ON";
            this.btn_Left_ON.Size = new System.Drawing.Size(80, 40);
            this.btn_Left_ON.TabIndex = 594;
            this.btn_Left_ON.Tag = "Sorting";
            this.btn_Left_ON.Text = "In";
            this.btn_Left_ON.UseVisualStyleBackColor = true;
            // 
            // led_Left_Input
            // 
            this.led_Left_Input.Color_Off = System.Drawing.Color.Empty;
            this.led_Left_Input.Location = new System.Drawing.Point(2, 2);
            this.led_Left_Input.Name = "led_Left_Input";
            this.led_Left_Input.On = true;
            this.led_Left_Input.Size = new System.Drawing.Size(10, 11);
            this.led_Left_Input.TabIndex = 596;
            this.led_Left_Input.Text = "led1";
            // 
            // pn_Left_Out
            // 
            this.pn_Left_Out.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.pn_Left_Out.BackColor = System.Drawing.Color.Blue;
            this.pn_Left_Out.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pn_Left_Out.Location = new System.Drawing.Point(2, 30);
            this.pn_Left_Out.Name = "pn_Left_Out";
            this.pn_Left_Out.Size = new System.Drawing.Size(12, 6);
            this.pn_Left_Out.TabIndex = 765;
            // 
            // Cylinder_Left_Button
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.Controls.Add(this.pn_Left_Out);
            this.Controls.Add(this.led_Left_Input);
            this.Controls.Add(this.btn_Left_ON);
            this.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold);
            this.ForeColor = System.Drawing.Color.White;
            this.Name = "Cylinder_Left_Button";
            this.Size = new System.Drawing.Size(80, 40);
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.Button btn_Left_ON;
        public EF.Controls.LED led_Left_Input;
        public System.Windows.Forms.Panel pn_Left_Out;
    }
}
