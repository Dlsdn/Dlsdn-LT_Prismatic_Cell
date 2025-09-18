
namespace GUI
{
	partial class Popup_IO_DeviceNet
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Popup_IO_DeviceNet));
            this.btn_close = new System.Windows.Forms.Button();
            this.grid_input = new EF.Controls.Grid();
            this.grid_output = new EF.Controls.Grid();
            this.tmr_update = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.grid_input)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_output)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_close
            // 
            this.btn_close.BackColor = System.Drawing.Color.Black;
            this.btn_close.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btn_close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_close.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.btn_close.ForeColor = System.Drawing.Color.White;
            this.btn_close.Location = new System.Drawing.Point(0, 698);
            this.btn_close.Name = "btn_close";
            this.btn_close.Size = new System.Drawing.Size(927, 35);
            this.btn_close.TabIndex = 7;
            this.btn_close.Text = "CLOSE";
            this.btn_close.UseVisualStyleBackColor = false;
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
            // 
            // grid_input
            // 
            this.grid_input._Config_File_Link = "file\\cfg\\xgu_grid_maint_popup_io_devicenet_input.cfg";
            this.grid_input._Config_File_Open = false;
            this.grid_input._Count_Col = 3;
            this.grid_input._Count_Row = 33;
            this.grid_input._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_input._Design")));
            this.grid_input._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid_input._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid_input._Drag_Box_Show = false;
            this.grid_input._Error_MessageBox_Show = false;
            this.grid_input._Fixed_Cols = 0;
            this.grid_input._Fixed_Rows = 1;
            this.grid_input._Scroll_Horizontal = false;
            this.grid_input._Scroll_Vertical = false;
            this.grid_input._Selection_Mode = SourceGrid2.GridSelectionMode.Row;
            this.grid_input.AutoSizeMinHeight = 10;
            this.grid_input.AutoSizeMinWidth = 10;
            this.grid_input.AutoStretchColumnsToFitWidth = false;
            this.grid_input.AutoStretchRowsToFitHeight = false;
            this.grid_input.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.grid_input.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid_input.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid_input.CustomSort = false;
            this.grid_input.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid_input.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid_input.GridToolTipActive = true;
            this.grid_input.Location = new System.Drawing.Point(0, 0);
            this.grid_input.Name = "grid_input";
            this.grid_input.Size = new System.Drawing.Size(462, 692);
            this.grid_input.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid_input.TabIndex = 9;
            // 
            // grid_output
            // 
            this.grid_output._Config_File_Link = "file\\cfg\\xgu_grid_maint_popup_io_devicenet_output.cfg";
            this.grid_output._Config_File_Open = false;
            this.grid_output._Count_Col = 3;
            this.grid_output._Count_Row = 33;
            this.grid_output._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_output._Design")));
            this.grid_output._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid_output._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid_output._Drag_Box_Show = false;
            this.grid_output._Error_MessageBox_Show = false;
            this.grid_output._Fixed_Cols = 0;
            this.grid_output._Fixed_Rows = 1;
            this.grid_output._Scroll_Horizontal = false;
            this.grid_output._Scroll_Vertical = false;
            this.grid_output._Selection_Mode = SourceGrid2.GridSelectionMode.Row;
            this.grid_output.AutoSizeMinHeight = 10;
            this.grid_output.AutoSizeMinWidth = 10;
            this.grid_output.AutoStretchColumnsToFitWidth = false;
            this.grid_output.AutoStretchRowsToFitHeight = false;
            this.grid_output.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.grid_output.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid_output.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid_output.CustomSort = false;
            this.grid_output.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid_output.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid_output.GridToolTipActive = true;
            this.grid_output.Location = new System.Drawing.Point(465, 0);
            this.grid_output.Name = "grid_output";
            this.grid_output.Size = new System.Drawing.Size(462, 692);
            this.grid_output.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid_output.TabIndex = 10;
            this.grid_output._grid_event_click += new EF.Controls.DELEGATE_GRID_CLICK(this.grid_output__grid_event_click);
            // 
            // tmr_update
            // 
            this.tmr_update.Tick += new System.EventHandler(this.tmr_update_Tick);
            // 
            // Popup_IO_DeviceNet
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.Gray;
            this.ClientSize = new System.Drawing.Size(927, 733);
            this.ControlBox = false;
            this.Controls.Add(this.grid_input);
            this.Controls.Add(this.grid_output);
            this.Controls.Add(this.btn_close);
            this.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Popup_IO_DeviceNet";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "I/O Information - DeviceNet";
            this.TopMost = true;
            this.VisibleChanged += new System.EventHandler(this.Popup_IO_DeviceNet_VisibleChanged);
            ((System.ComponentModel.ISupportInitialize)(this.grid_input)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_output)).EndInit();
            this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Button btn_close;
		private EF.Controls.Grid grid_input;
		private EF.Controls.Grid grid_output;
		private System.Windows.Forms.Timer tmr_update;
	}
}