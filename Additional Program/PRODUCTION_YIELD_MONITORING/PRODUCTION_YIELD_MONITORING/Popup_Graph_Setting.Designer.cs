
namespace PRODUCTION_YIELD_MONITORING
{
	partial class Popup_Graph_Setting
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Popup_Graph_Setting));
			this.btn_close = new System.Windows.Forms.Button();
			this.grid = new EF.Controls.Grid();
			this.lb_value_font_size = new System.Windows.Forms.Label();
			this.cb_font_size = new System.Windows.Forms.ComboBox();
			((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
			this.SuspendLayout();
			// 
			// btn_close
			// 
			this.btn_close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btn_close.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.btn_close.ForeColor = System.Drawing.Color.White;
			this.btn_close.Image = global::PRODUCTION_YIELD_MONITORING.Properties.Resources.cancel_32;
			this.btn_close.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_close.Location = new System.Drawing.Point(384, 491);
			this.btn_close.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_close.Name = "btn_close";
			this.btn_close.Size = new System.Drawing.Size(118, 47);
			this.btn_close.TabIndex = 1;
			this.btn_close.Text = "CLOSE";
			this.btn_close.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_close.UseVisualStyleBackColor = true;
			this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
			// 
			// grid
			// 
			this.grid._Config_File_Link = "";
			this.grid._Config_File_Open = false;
			this.grid._Count_Col = 4;
			this.grid._Count_Row = 41;
			this.grid._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid._Design")));
			this.grid._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
			this.grid._Drag_Box_Color = System.Drawing.SystemColors.Control;
			this.grid._Drag_Box_Show = false;
			this.grid._Error_MessageBox_Show = false;
			this.grid._Fixed_Cols = 0;
			this.grid._Fixed_Rows = 1;
			this.grid._Scroll_Horizontal = false;
			this.grid._Scroll_Vertical = true;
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
			this.grid.Location = new System.Drawing.Point(1, 1);
			this.grid.Name = "grid";
			this.grid.Size = new System.Drawing.Size(502, 485);
			this.grid.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
			this.grid.TabIndex = 2;
			this.grid._grid_event_click += new EF.Controls.DELEGATE_GRID_CLICK(this.grid__grid_event_click);
			// 
			// lb_value_font_size
			// 
			this.lb_value_font_size.AutoSize = true;
			this.lb_value_font_size.ForeColor = System.Drawing.Color.White;
			this.lb_value_font_size.Location = new System.Drawing.Point(6, 507);
			this.lb_value_font_size.Name = "lb_value_font_size";
			this.lb_value_font_size.Size = new System.Drawing.Size(100, 17);
			this.lb_value_font_size.TabIndex = 29;
			this.lb_value_font_size.Text = "Value Font Size";
			// 
			// cb_font_size
			// 
			this.cb_font_size.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cb_font_size.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.cb_font_size.FormattingEnabled = true;
			this.cb_font_size.Items.AddRange(new object[] {
            "6",
            "7",
            "8",
            "9",
            "10"});
			this.cb_font_size.Location = new System.Drawing.Point(109, 503);
			this.cb_font_size.Name = "cb_font_size";
			this.cb_font_size.Size = new System.Drawing.Size(80, 25);
			this.cb_font_size.TabIndex = 30;
			this.cb_font_size.SelectedIndexChanged += new System.EventHandler(this.cb_font_size_SelectedIndexChanged);
			// 
			// Popup_Graph_Setting
			// 
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
			this.ClientSize = new System.Drawing.Size(503, 538);
			this.ControlBox = false;
			this.Controls.Add(this.grid);
			this.Controls.Add(this.cb_font_size);
			this.Controls.Add(this.lb_value_font_size);
			this.Controls.Add(this.btn_close);
			this.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "Popup_Graph_Setting";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "GRAPH SETTING";
			this.TopMost = true;
			((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Button btn_close;
		private EF.Controls.Grid grid;
		private System.Windows.Forms.Label lb_value_font_size;
		private System.Windows.Forms.ComboBox cb_font_size;
	}
}