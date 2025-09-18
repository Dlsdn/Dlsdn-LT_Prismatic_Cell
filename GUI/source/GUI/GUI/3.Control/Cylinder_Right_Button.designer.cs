
namespace GUI
{
    partial class Cylinder_Right_Button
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
            this.btn_Right_ON = new System.Windows.Forms.Button();
            this.led_Right_Input = new EF.Controls.LED();
            this.pn_Right_Out = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // btn_Right_ON
            // 
            this.btn_Right_ON.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_Right_ON.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Right_ON.Location = new System.Drawing.Point(0, 0);
            this.btn_Right_ON.Margin = new System.Windows.Forms.Padding(0);
            this.btn_Right_ON.Name = "btn_Right_ON";
            this.btn_Right_ON.Size = new System.Drawing.Size(80, 40);
            this.btn_Right_ON.TabIndex = 595;
            this.btn_Right_ON.Tag = "Sorting";
            this.btn_Right_ON.Text = "Out";
            this.btn_Right_ON.UseVisualStyleBackColor = true;
            // 
            // led_Right_Input
            // 
            this.led_Right_Input.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.led_Right_Input.Color_Off = System.Drawing.Color.Empty;
            this.led_Right_Input.Location = new System.Drawing.Point(67, 2);
            this.led_Right_Input.Name = "led_Right_Input";
            this.led_Right_Input.On = true;
            this.led_Right_Input.Size = new System.Drawing.Size(10, 11);
            this.led_Right_Input.TabIndex = 597;
            this.led_Right_Input.Text = "led2";
            // 
            // pn_Right_Out
            // 
            this.pn_Right_Out.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.pn_Right_Out.BackColor = System.Drawing.Color.Blue;
            this.pn_Right_Out.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pn_Right_Out.Location = new System.Drawing.Point(65, 30);
            this.pn_Right_Out.Name = "pn_Right_Out";
            this.pn_Right_Out.Size = new System.Drawing.Size(12, 6);
            this.pn_Right_Out.TabIndex = 766;
            // 
            // Cylinder_Right_Button
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.Controls.Add(this.pn_Right_Out);
            this.Controls.Add(this.led_Right_Input);
            this.Controls.Add(this.btn_Right_ON);
            this.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold);
            this.ForeColor = System.Drawing.Color.White;
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "Cylinder_Right_Button";
            this.Size = new System.Drawing.Size(80, 40);
            this.ResumeLayout(false);

        }

        #endregion       
        public System.Windows.Forms.Button btn_Right_ON;
        public EF.Controls.LED led_Right_Input;
        public System.Windows.Forms.Panel pn_Right_Out;
    }
}
