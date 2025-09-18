
namespace GUI
{
	partial class Popup_TACT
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Popup_TACT));
            this.btn_close = new System.Windows.Forms.Button();
            this.grid_tact = new EF.Controls.Grid();
            ((System.ComponentModel.ISupportInitialize)(this.grid_tact)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_close
            // 
            this.btn_close.BackColor = System.Drawing.Color.Black;
            this.btn_close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_close.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_close.ForeColor = System.Drawing.Color.White;
            this.btn_close.Location = new System.Drawing.Point(1174, 258);
            this.btn_close.Name = "btn_close";
            this.btn_close.Size = new System.Drawing.Size(157, 40);
            this.btn_close.TabIndex = 7;
            this.btn_close.Text = "종료";
            this.btn_close.UseVisualStyleBackColor = false;
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
            // 
            // grid_tact
            // 
            this.grid_tact._Config_File_Link = "file\\cfg\\xgu_grid_tact.cfg";
            this.grid_tact._Config_File_Open = false;
            this.grid_tact._Count_Col = 13;
            this.grid_tact._Count_Row = 8;
            this.grid_tact._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_tact._Design")));
            this.grid_tact._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid_tact._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid_tact._Drag_Box_Show = false;
            this.grid_tact._Error_MessageBox_Show = false;
            this.grid_tact._Fixed_Cols = 0;
            this.grid_tact._Fixed_Rows = 0;
            this.grid_tact._Scroll_Horizontal = false;
            this.grid_tact._Scroll_Vertical = false;
            this.grid_tact._Selection_Mode = SourceGrid2.GridSelectionMode.None;
            this.grid_tact.AutoSizeMinHeight = 10;
            this.grid_tact.AutoSizeMinWidth = 10;
            this.grid_tact.AutoStretchColumnsToFitWidth = false;
            this.grid_tact.AutoStretchRowsToFitHeight = false;
            this.grid_tact.BackColor = System.Drawing.Color.White;
            this.grid_tact.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid_tact.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid_tact.CustomSort = false;
            this.grid_tact.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid_tact.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid_tact.GridToolTipActive = true;
            this.grid_tact.Location = new System.Drawing.Point(9, 11);
            this.grid_tact.Name = "grid_tact";
            this.grid_tact.Size = new System.Drawing.Size(1327, 242);
            this.grid_tact.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid_tact.TabIndex = 1473;
            // 
            // Popup_TACT
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.Gray;
            this.ClientSize = new System.Drawing.Size(1343, 305);
            this.ControlBox = false;
            this.Controls.Add(this.grid_tact);
            this.Controls.Add(this.btn_close);
            this.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Popup_TACT";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Module TACT";
            this.TopMost = true;
            ((System.ComponentModel.ISupportInitialize)(this.grid_tact)).EndInit();
            this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Button btn_close;
        private EF.Controls.Grid grid_tact;
    }
}