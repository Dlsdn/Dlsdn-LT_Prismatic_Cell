
namespace PRODUCTION_YIELD_MONITORING
{
	partial class Popup_Reason_Multi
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Popup_Reason_Multi));
			this.grid = new EF.Controls.Grid();
			this.btn_previous = new System.Windows.Forms.Button();
			this.btn_next = new System.Windows.Forms.Button();
			this.btn_close = new System.Windows.Forms.Button();
			this.lb_title = new System.Windows.Forms.Label();
			this.ck_only_ng_can_show = new System.Windows.Forms.CheckBox();
			this.grid_data = new EF.Controls.Grid();
			((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.grid_data)).BeginInit();
			this.SuspendLayout();
			// 
			// grid
			// 
			this.grid._Config_File_Link = "";
			this.grid._Config_File_Open = false;
			this.grid._Count_Col = 1;
			this.grid._Count_Row = 1;
			this.grid._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid._Design")));
			this.grid._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
			this.grid._Drag_Box_Color = System.Drawing.SystemColors.Control;
			this.grid._Drag_Box_Show = false;
			this.grid._Error_MessageBox_Show = false;
			this.grid._Fixed_Cols = 0;
			this.grid._Fixed_Rows = 1;
			this.grid._Scroll_Horizontal = false;
			this.grid._Scroll_Vertical = false;
			this.grid._Selection_Mode = SourceGrid2.GridSelectionMode.Row;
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
			this.grid.Location = new System.Drawing.Point(0, 37);
			this.grid.Name = "grid";
			this.grid.Size = new System.Drawing.Size(491, 401);
			this.grid.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
			this.grid.TabIndex = 11;
			this.grid._grid_event_click += new EF.Controls.DELEGATE_GRID_CLICK(this.grid__grid_event_click);
			// 
			// btn_previous
			// 
			this.btn_previous.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btn_previous.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.btn_previous.ForeColor = System.Drawing.Color.White;
			this.btn_previous.Image = global::PRODUCTION_YIELD_MONITORING.Properties.Resources.previous_32;
			this.btn_previous.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_previous.Location = new System.Drawing.Point(493, 845);
			this.btn_previous.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_previous.Name = "btn_previous";
			this.btn_previous.Size = new System.Drawing.Size(129, 50);
			this.btn_previous.TabIndex = 13;
			this.btn_previous.Text = "PREVIOUS";
			this.btn_previous.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_previous.UseVisualStyleBackColor = true;
			this.btn_previous.Click += new System.EventHandler(this.btn_previous_Click);
			// 
			// btn_next
			// 
			this.btn_next.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btn_next.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.btn_next.ForeColor = System.Drawing.Color.White;
			this.btn_next.Image = global::PRODUCTION_YIELD_MONITORING.Properties.Resources.next_32;
			this.btn_next.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_next.Location = new System.Drawing.Point(625, 845);
			this.btn_next.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_next.Name = "btn_next";
			this.btn_next.Size = new System.Drawing.Size(129, 50);
			this.btn_next.TabIndex = 12;
			this.btn_next.Text = "NEXT";
			this.btn_next.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_next.UseVisualStyleBackColor = true;
			this.btn_next.Click += new System.EventHandler(this.btn_next_Click);
			// 
			// btn_close
			// 
			this.btn_close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btn_close.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.btn_close.ForeColor = System.Drawing.Color.White;
			this.btn_close.Image = global::PRODUCTION_YIELD_MONITORING.Properties.Resources.close_window_32;
			this.btn_close.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_close.Location = new System.Drawing.Point(937, 845);
			this.btn_close.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_close.Name = "btn_close";
			this.btn_close.Size = new System.Drawing.Size(129, 50);
			this.btn_close.TabIndex = 1;
			this.btn_close.Text = "CLOSE";
			this.btn_close.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_close.UseVisualStyleBackColor = true;
			this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
			// 
			// lb_title
			// 
			this.lb_title.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lb_title.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.lb_title.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.lb_title.ForeColor = System.Drawing.Color.Yellow;
			this.lb_title.Location = new System.Drawing.Point(122, 1);
			this.lb_title.Name = "lb_title";
			this.lb_title.Size = new System.Drawing.Size(1577, 34);
			this.lb_title.TabIndex = 14;
			this.lb_title.Text = "EQP NO[??]";
			this.lb_title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// ck_only_ng_can_show
			// 
			this.ck_only_ng_can_show.AutoSize = true;
			this.ck_only_ng_can_show.ForeColor = System.Drawing.Color.White;
			this.ck_only_ng_can_show.Location = new System.Drawing.Point(760, 845);
			this.ck_only_ng_can_show.Name = "ck_only_ng_can_show";
			this.ck_only_ng_can_show.Size = new System.Drawing.Size(148, 21);
			this.ck_only_ng_can_show.TabIndex = 15;
			this.ck_only_ng_can_show.Text = "NG CAN Only Show";
			this.ck_only_ng_can_show.UseVisualStyleBackColor = true;
			// 
			// grid_data
			// 
			this.grid_data._Config_File_Link = "";
			this.grid_data._Config_File_Open = false;
			this.grid_data._Count_Col = 2;
			this.grid_data._Count_Row = 2;
			this.grid_data._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_data._Design")));
			this.grid_data._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
			this.grid_data._Drag_Box_Color = System.Drawing.SystemColors.Control;
			this.grid_data._Drag_Box_Show = false;
			this.grid_data._Error_MessageBox_Show = false;
			this.grid_data._Fixed_Cols = 0;
			this.grid_data._Fixed_Rows = 1;
			this.grid_data._Scroll_Horizontal = false;
			this.grid_data._Scroll_Vertical = false;
			this.grid_data._Selection_Mode = SourceGrid2.GridSelectionMode.Row;
			this.grid_data.AutoSizeMinHeight = 10;
			this.grid_data.AutoSizeMinWidth = 10;
			this.grid_data.AutoStretchColumnsToFitWidth = false;
			this.grid_data.AutoStretchRowsToFitHeight = false;
			this.grid_data.BackColor = System.Drawing.Color.White;
			this.grid_data.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.grid_data.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
			this.grid_data.CustomSort = false;
			this.grid_data.FocusStyle = SourceGrid2.FocusStyle.None;
			this.grid_data.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
			this.grid_data.GridToolTipActive = true;
			this.grid_data.Location = new System.Drawing.Point(1, 441);
			this.grid_data.Name = "grid_data";
			this.grid_data.Size = new System.Drawing.Size(490, 363);
			this.grid_data.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
			this.grid_data.TabIndex = 17;
			// 
			// Popup_Reason_Multi
			// 
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
			this.ClientSize = new System.Drawing.Size(1699, 1061);
			this.ControlBox = false;
			this.Controls.Add(this.grid_data);
			this.Controls.Add(this.ck_only_ng_can_show);
			this.Controls.Add(this.lb_title);
			this.Controls.Add(this.btn_previous);
			this.Controls.Add(this.btn_next);
			this.Controls.Add(this.grid);
			this.Controls.Add(this.btn_close);
			this.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "Popup_Reason_Multi";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "IMAGE SHOW[MULTI]";
			this.TopMost = true;
			this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.Popup_Reason_KeyUp);
			((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.grid_data)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Button btn_close;
		private EF.Controls.Grid grid;
		private System.Windows.Forms.Button btn_next;
		private System.Windows.Forms.Button btn_previous;
		private System.Windows.Forms.Label lb_title;
		private System.Windows.Forms.CheckBox ck_only_ng_can_show;
		private EF.Controls.Grid grid_data;
	}
}