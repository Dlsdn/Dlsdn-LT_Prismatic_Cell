
namespace INSPECTION_SIMULATOR
{
	partial class Main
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

		#region Windows Form 디자이너에서 생성한 코드

		/// <summary>
		/// 디자이너 지원에 필요한 메서드입니다. 
		/// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
		/// </summary>
		private void InitializeComponent()
		{
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            this.grid = new EF.Controls.Grid();
            this.ck_auto_size = new System.Windows.Forms.CheckBox();
            this.ck_update = new System.Windows.Forms.CheckBox();
            this.ck_send_data_update = new System.Windows.Forms.CheckBox();
            this.cb_drive = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_ng_ratio = new System.Windows.Forms.Button();
            this.ck_image_save = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            // 
            // grid
            // 
            this.grid._Config_File_Link = "";
            this.grid._Config_File_Open = false;
            this.grid._Count_Col = 5;
            this.grid._Count_Row = 9;
            this.grid._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid._Design")));
            this.grid._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid._Drag_Box_Show = false;
            this.grid._Error_MessageBox_Show = false;
            this.grid._Fixed_Cols = 0;
            this.grid._Fixed_Rows = 0;
            this.grid._Scroll_Horizontal = false;
            this.grid._Scroll_Vertical = false;
            this.grid._Selection_Mode = SourceGrid2.GridSelectionMode.Cell;
            this.grid.AutoSizeMinHeight = 10;
            this.grid.AutoSizeMinWidth = 10;
            this.grid.AutoStretchColumnsToFitWidth = false;
            this.grid.AutoStretchRowsToFitHeight = false;
            this.grid.BackColor = System.Drawing.Color.White;
            this.grid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid.CustomSort = false;
            this.grid.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid.GridToolTipActive = true;
            this.grid.Location = new System.Drawing.Point(3, 43);
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(587, 1161);
            this.grid.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid.TabIndex = 0;
            // 
            // ck_auto_size
            // 
            this.ck_auto_size.AutoSize = true;
            this.ck_auto_size.Checked = true;
            this.ck_auto_size.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ck_auto_size.Location = new System.Drawing.Point(71, 4);
            this.ck_auto_size.Name = "ck_auto_size";
            this.ck_auto_size.Size = new System.Drawing.Size(134, 16);
            this.ck_auto_size.TabIndex = 1;
            this.ck_auto_size.Text = "Grid Row Auto Size";
            this.ck_auto_size.UseVisualStyleBackColor = true;
            // 
            // ck_update
            // 
            this.ck_update.AutoSize = true;
            this.ck_update.Checked = true;
            this.ck_update.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ck_update.Location = new System.Drawing.Point(2, 4);
            this.ck_update.Name = "ck_update";
            this.ck_update.Size = new System.Drawing.Size(63, 16);
            this.ck_update.TabIndex = 2;
            this.ck_update.Text = "Update";
            this.ck_update.UseVisualStyleBackColor = true;
            // 
            // ck_send_data_update
            // 
            this.ck_send_data_update.AutoSize = true;
            this.ck_send_data_update.Checked = true;
            this.ck_send_data_update.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ck_send_data_update.Location = new System.Drawing.Point(2, 26);
            this.ck_send_data_update.Name = "ck_send_data_update";
            this.ck_send_data_update.Size = new System.Drawing.Size(125, 16);
            this.ck_send_data_update.TabIndex = 3;
            this.ck_send_data_update.Text = "Send Data Update";
            this.ck_send_data_update.UseVisualStyleBackColor = true;
            // 
            // cb_drive
            // 
            this.cb_drive.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_drive.FormattingEnabled = true;
            this.cb_drive.Location = new System.Drawing.Point(504, 2);
            this.cb_drive.Name = "cb_drive";
            this.cb_drive.Size = new System.Drawing.Size(46, 20);
            this.cb_drive.TabIndex = 4;
            this.cb_drive.SelectedIndexChanged += new System.EventHandler(this.cb_drive_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(394, 6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(107, 12);
            this.label1.TabIndex = 5;
            this.label1.Text = "Image Make Drive";
            // 
            // btn_ng_ratio
            // 
            this.btn_ng_ratio.Location = new System.Drawing.Point(344, 1);
            this.btn_ng_ratio.Name = "btn_ng_ratio";
            this.btn_ng_ratio.Size = new System.Drawing.Size(41, 23);
            this.btn_ng_ratio.TabIndex = 6;
            this.btn_ng_ratio.Text = "10";
            this.btn_ng_ratio.UseVisualStyleBackColor = true;
            this.btn_ng_ratio.Click += new System.EventHandler(this.btn_ng_ratio_Click);
            // 
            // ck_image_save
            // 
            this.ck_image_save.AutoSize = true;
            this.ck_image_save.Location = new System.Drawing.Point(145, 26);
            this.ck_image_save.Name = "ck_image_save";
            this.ck_image_save.Size = new System.Drawing.Size(91, 16);
            this.ck_image_save.TabIndex = 7;
            this.ck_image_save.Text = "Image Save";
            this.ck_image_save.UseVisualStyleBackColor = true;
            this.ck_image_save.CheckedChanged += new System.EventHandler(this.ck_image_save_CheckedChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(287, 6);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 12);
            this.label3.TabIndex = 9;
            this.label3.Text = "NG Ratio";
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(596, 1206);
            this.Controls.Add(this.ck_image_save);
            this.Controls.Add(this.btn_ng_ratio);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cb_drive);
            this.Controls.Add(this.ck_send_data_update);
            this.Controls.Add(this.ck_update);
            this.Controls.Add(this.ck_auto_size);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.label3);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Main";
            this.Text = "INSPECTION SIMULATOR";
            this.Load += new System.EventHandler(this.Main_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

		}

		#endregion

		private EF.Controls.Grid grid;
		private System.Windows.Forms.CheckBox ck_auto_size;
		private System.Windows.Forms.CheckBox ck_update;
		private System.Windows.Forms.CheckBox ck_send_data_update;
		private System.Windows.Forms.ComboBox cb_drive;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button btn_ng_ratio;
		private System.Windows.Forms.CheckBox ck_image_save;
		private System.Windows.Forms.Label label3;
	}
}

