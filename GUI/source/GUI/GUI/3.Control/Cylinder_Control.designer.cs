
namespace GUI
{
    partial class Cylinder_Control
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
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.cylinder_Left_Button1 = new GUI.Cylinder_Left_Button();
			this.cylinder_Right_Button1 = new GUI.Cylinder_Right_Button();
			this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
			this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
			this.btn_RepeatTime_Set = new System.Windows.Forms.Button();
			this.btn_Repeat = new System.Windows.Forms.Button();
			this.label1 = new System.Windows.Forms.Label();
			this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
			this.tableLayoutPanel1.SuspendLayout();
			this.tableLayoutPanel2.SuspendLayout();
			this.tableLayoutPanel3.SuspendLayout();
			this.SuspendLayout();
			// 
			// tableLayoutPanel1
			// 
			this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.tableLayoutPanel1.ColumnCount = 2;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
			this.tableLayoutPanel1.Controls.Add(this.cylinder_Left_Button1, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.cylinder_Right_Button1, 1, 0);
			this.tableLayoutPanel1.Location = new System.Drawing.Point(1, 1);
			this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 1;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(138, 37);
			this.tableLayoutPanel1.TabIndex = 767;
			// 
			// cylinder_Left_Button1
			// 
			this.cylinder_Left_Button1._Left_Title = "Left";
			this.cylinder_Left_Button1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.cylinder_Left_Button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
			this.cylinder_Left_Button1.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold);
			this.cylinder_Left_Button1.ForeColor = System.Drawing.Color.White;
			this.cylinder_Left_Button1.Location = new System.Drawing.Point(0, 0);
			this.cylinder_Left_Button1.Margin = new System.Windows.Forms.Padding(0);
			this.cylinder_Left_Button1.Name = "cylinder_Left_Button1";
			this.cylinder_Left_Button1.Size = new System.Drawing.Size(69, 37);
			this.cylinder_Left_Button1.TabIndex = 0;
			this.cylinder_Left_Button1.Load += new System.EventHandler(this.cylinder_Left_Button1_Load);
			// 
			// cylinder_Right_Button1
			// 
			this.cylinder_Right_Button1._Right_Title = "Right";
			this.cylinder_Right_Button1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.cylinder_Right_Button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
			this.cylinder_Right_Button1.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold);
			this.cylinder_Right_Button1.ForeColor = System.Drawing.Color.White;
			this.cylinder_Right_Button1.Location = new System.Drawing.Point(69, 0);
			this.cylinder_Right_Button1.Margin = new System.Windows.Forms.Padding(0);
			this.cylinder_Right_Button1.Name = "cylinder_Right_Button1";
			this.cylinder_Right_Button1.Size = new System.Drawing.Size(69, 37);
			this.cylinder_Right_Button1.TabIndex = 1;
			// 
			// tableLayoutPanel2
			// 
			this.tableLayoutPanel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.tableLayoutPanel2.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
			this.tableLayoutPanel2.ColumnCount = 1;
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel3, 0, 1);
			this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel1, 0, 0);
			this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
			this.tableLayoutPanel2.Name = "tableLayoutPanel2";
			this.tableLayoutPanel2.RowCount = 2;
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
			this.tableLayoutPanel2.Size = new System.Drawing.Size(140, 60);
			this.tableLayoutPanel2.TabIndex = 768;
			// 
			// tableLayoutPanel3
			// 
			this.tableLayoutPanel3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.tableLayoutPanel3.ColumnCount = 3;
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 28F));
			this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));
			this.tableLayoutPanel3.Controls.Add(this.btn_RepeatTime_Set, 0, 0);
			this.tableLayoutPanel3.Controls.Add(this.btn_Repeat, 2, 0);
			this.tableLayoutPanel3.Controls.Add(this.label1, 1, 0);
			this.tableLayoutPanel3.Location = new System.Drawing.Point(1, 39);
			this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(0);
			this.tableLayoutPanel3.Name = "tableLayoutPanel3";
			this.tableLayoutPanel3.RowCount = 1;
			this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this.tableLayoutPanel3.Size = new System.Drawing.Size(138, 20);
			this.tableLayoutPanel3.TabIndex = 769;
			// 
			// btn_RepeatTime_Set
			// 
			this.btn_RepeatTime_Set.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.btn_RepeatTime_Set.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btn_RepeatTime_Set.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.btn_RepeatTime_Set.Location = new System.Drawing.Point(0, 0);
			this.btn_RepeatTime_Set.Margin = new System.Windows.Forms.Padding(0);
			this.btn_RepeatTime_Set.Name = "btn_RepeatTime_Set";
			this.btn_RepeatTime_Set.Size = new System.Drawing.Size(80, 20);
			this.btn_RepeatTime_Set.TabIndex = 769;
			this.btn_RepeatTime_Set.Tag = "";
			this.btn_RepeatTime_Set.Text = "1.000";
			this.btn_RepeatTime_Set.UseVisualStyleBackColor = true;
			this.btn_RepeatTime_Set.Click += new System.EventHandler(this.btn_RepeatTime_Set_Click);
			// 
			// btn_Repeat
			// 
			this.btn_Repeat.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.btn_Repeat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btn_Repeat.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.btn_Repeat.Location = new System.Drawing.Point(108, 0);
			this.btn_Repeat.Margin = new System.Windows.Forms.Padding(0);
			this.btn_Repeat.Name = "btn_Repeat";
			this.btn_Repeat.Size = new System.Drawing.Size(30, 20);
			this.btn_Repeat.TabIndex = 770;
			this.btn_Repeat.Tag = "";
			this.btn_Repeat.Text = "R";
			this.btn_Repeat.UseVisualStyleBackColor = true;
			this.btn_Repeat.Click += new System.EventHandler(this.btn_Repeat_Click);
			// 
			// label1
			// 
			this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(80, 0);
			this.label1.Margin = new System.Windows.Forms.Padding(0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(28, 20);
			this.label1.TabIndex = 771;
			this.label1.Text = "sec";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// Cylinder_Control
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
			this.Controls.Add(this.tableLayoutPanel2);
			this.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.ForeColor = System.Drawing.Color.White;
			this.Margin = new System.Windows.Forms.Padding(0);
			this.Name = "Cylinder_Control";
			this.Size = new System.Drawing.Size(140, 60);
			this.tableLayoutPanel1.ResumeLayout(false);
			this.tableLayoutPanel2.ResumeLayout(false);
			this.tableLayoutPanel3.ResumeLayout(false);
			this.tableLayoutPanel3.PerformLayout();
			this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private Cylinder_Left_Button cylinder_Left_Button1;
        private Cylinder_Right_Button cylinder_Right_Button1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Button btn_Repeat;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_RepeatTime_Set;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
