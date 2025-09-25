
namespace GUI
{
	partial class Popup_System_Pause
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Popup_System_Pause));
            this.btn_close = new System.Windows.Forms.Button();
            this.grid = new EF.Controls.Grid();
            this.tmr_update = new System.Windows.Forms.Timer(this.components);
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_close
            // 
            this.btn_close.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btn_close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_close.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_close.ForeColor = System.Drawing.Color.White;
            this.btn_close.Location = new System.Drawing.Point(0, 456);
            this.btn_close.Name = "btn_close";
            this.btn_close.Size = new System.Drawing.Size(343, 38);
            this.btn_close.TabIndex = 6;
            this.btn_close.Text = "종료";
            this.btn_close.UseVisualStyleBackColor = true;
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
            // 
            // grid
            // 
            this.grid._Config_File_Link = "";
            this.grid._Config_File_Open = false;
            this.grid._Count_Col = 3;
            this.grid._Count_Row = 3;
            this.grid._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid._Design")));
            this.grid._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid._Drag_Box_Show = false;
            this.grid._Error_MessageBox_Show = false;
            this.grid._Fixed_Cols = 0;
            this.grid._Fixed_Rows = 0;
            this.grid._Scroll_Horizontal = false;
            this.grid._Scroll_Vertical = false;
            this.grid._Selection_Mode = SourceGrid2.GridSelectionMode.None;
            this.grid.AutoSizeMinHeight = 10;
            this.grid.AutoSizeMinWidth = 10;
            this.grid.AutoStretchColumnsToFitWidth = false;
            this.grid.AutoStretchRowsToFitHeight = false;
            this.grid.BackColor = System.Drawing.Color.Gray;
            this.grid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid.CustomSort = false;
            this.grid.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid.GridToolTipActive = true;
            this.grid.Location = new System.Drawing.Point(8, 99);
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(327, 107);
            this.grid.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid.TabIndex = 7;
            this.grid._grid_event_button_click += new EF.Controls.DELEGATE_GRID_BUTTON_CLICK(this.grid__grid_event_button_click);
            // 
            // tmr_update
            // 
            this.tmr_update.Tick += new System.EventHandler(this.tmr_update_Tick);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(343, 86);
            this.label1.TabIndex = 8;
            this.label1.Text = "장비 작업 前 \'Status\'에 \'Stop\'이 있으면 작업 금지\r\n[\'Stop\' : 해당 Module이 구동중 상태]\r\n해당 Module 중지 원" +
    "할 경우 \'Stop\' 진행";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Popup_System_Pause
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.Gray;
            this.ClientSize = new System.Drawing.Size(343, 494);
            this.ControlBox = false;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.btn_close);
            this.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Popup_System_Pause";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "System Pause Status";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.Popup_System_Pause_Load);
            this.VisibleChanged += new System.EventHandler(this.Popup_System_Pause_VisibleChanged);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Button btn_close;
		private EF.Controls.Grid grid;
		private System.Windows.Forms.Timer tmr_update;
		private System.Windows.Forms.Label label1;
    }
}