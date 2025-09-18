
namespace GUI
{
	partial class Recipe_layer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Recipe_layer));
            this.grid = new EF.Controls.Grid();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            // 
            // grid
            // 
            this.grid._Config_File_Link = "";
            this.grid._Config_File_Open = false;
            this.grid._Count_Col = 5;
            this.grid._Count_Row = 4;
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
            this.grid.Location = new System.Drawing.Point(39, 32);
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(997, 722);
            this.grid.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid.TabIndex = 1;
            // 
            // Recipe_layer
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.Gray;
            this.ClientSize = new System.Drawing.Size(1120, 838);
            this.ControlBox = false;
            this.Controls.Add(this.grid);
            this.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Recipe_layer";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Module TACT";
            this.TopMost = true;
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);

		}

        #endregion

        private EF.Controls.Grid grid;
    }
}