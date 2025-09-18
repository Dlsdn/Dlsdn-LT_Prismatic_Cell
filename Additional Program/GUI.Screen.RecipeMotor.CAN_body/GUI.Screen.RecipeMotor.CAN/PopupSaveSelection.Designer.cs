
namespace GUI.Screen.RecipeMotor.CAN
{
	partial class PopupSaveSelection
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PopupSaveSelection));
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.btnSave = new System.Windows.Forms.Button();
			this.btnClose = new System.Windows.Forms.Button();
			this.grid_file = new EF.Controls.Grid();
			this.tableLayoutPanel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.grid_file)).BeginInit();
			this.SuspendLayout();
			// 
			// tableLayoutPanel1
			// 
			this.tableLayoutPanel1.ColumnCount = 3;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
			this.tableLayoutPanel1.Controls.Add(this.btnSave, 1, 1);
			this.tableLayoutPanel1.Controls.Add(this.btnClose, 2, 1);
			this.tableLayoutPanel1.Controls.Add(this.grid_file, 0, 0);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 3);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 2;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(475, 636);
			this.tableLayoutPanel1.TabIndex = 0;
			// 
			// btnSave
			// 
			this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
			this.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.White;
			this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnSave.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.btnSave.ForeColor = System.Drawing.Color.White;
			this.btnSave.Location = new System.Drawing.Point(178, 589);
			this.btnSave.Name = "btnSave";
			this.btnSave.Size = new System.Drawing.Size(144, 44);
			this.btnSave.TabIndex = 1;
			this.btnSave.Text = "Save";
			this.btnSave.UseVisualStyleBackColor = false;
			this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
			// 
			// btnClose
			// 
			this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
			this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
			this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnClose.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.btnClose.ForeColor = System.Drawing.Color.White;
			this.btnClose.Location = new System.Drawing.Point(328, 589);
			this.btnClose.Name = "btnClose";
			this.btnClose.Size = new System.Drawing.Size(144, 44);
			this.btnClose.TabIndex = 0;
			this.btnClose.Text = "Close";
			this.btnClose.UseVisualStyleBackColor = false;
			// 
			// grid_file
			// 
			this.grid_file._Config_File_Link = "";
			this.grid_file._Config_File_Open = false;
			this.grid_file._Count_Col = 3;
			this.grid_file._Count_Row = 1;
			this.grid_file._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_file._Design")));
			this.grid_file._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
			this.grid_file._Drag_Box_Color = System.Drawing.SystemColors.Control;
			this.grid_file._Drag_Box_Show = false;
			this.grid_file._Error_MessageBox_Show = false;
			this.grid_file._Fixed_Cols = 1;
			this.grid_file._Fixed_Rows = 1;
			this.grid_file._Scroll_Horizontal = false;
			this.grid_file._Scroll_Vertical = false;
			this.grid_file._Selection_Mode = SourceGrid2.GridSelectionMode.Row;
			this.grid_file.AutoSizeMinHeight = 10;
			this.grid_file.AutoSizeMinWidth = 10;
			this.grid_file.AutoStretchColumnsToFitWidth = false;
			this.grid_file.AutoStretchRowsToFitHeight = false;
			this.grid_file.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
			this.grid_file.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.tableLayoutPanel1.SetColumnSpan(this.grid_file, 3);
			this.grid_file.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
			this.grid_file.CustomSort = false;
			this.grid_file.Dock = System.Windows.Forms.DockStyle.Fill;
			this.grid_file.FocusStyle = SourceGrid2.FocusStyle.None;
			this.grid_file.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
			this.grid_file.GridToolTipActive = true;
			this.grid_file.Location = new System.Drawing.Point(3, 3);
			this.grid_file.Name = "grid_file";
			this.grid_file.Size = new System.Drawing.Size(469, 580);
			this.grid_file.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
			this.grid_file.TabIndex = 1;
			this.grid_file._grid_event_click += new EF.Controls.DELEGATE_GRID_CLICK(this.grid_file__grid_event_click);
			// 
			// PopupSaveSelection
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
			this.CancelButton = this.btnClose;
			this.ClientSize = new System.Drawing.Size(481, 642);
			this.ControlBox = false;
			this.Controls.Add(this.tableLayoutPanel1);
			this.Name = "PopupSaveSelection";
			this.Padding = new System.Windows.Forms.Padding(3);
			this.ShowInTaskbar = false;
			this.Text = "Save Selection";
			this.TopMost = true;
			this.Load += new System.EventHandler(this.PopupSaveSelection_Load);
			this.tableLayoutPanel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.grid_file)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
		private EF.Controls.Grid grid_file;
		private System.Windows.Forms.Button btnClose;
		private System.Windows.Forms.Button btnSave;
	}
}