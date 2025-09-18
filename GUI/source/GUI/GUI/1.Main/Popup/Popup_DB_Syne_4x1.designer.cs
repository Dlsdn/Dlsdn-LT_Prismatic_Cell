
namespace GUI
{
    partial class Popup_DB_Syne_4x1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Popup_DB_Syne_4x1));
            this.grid = new EF.Controls.Grid();
            this.btn_db_change = new System.Windows.Forms.Button();
            this.btn_close = new System.Windows.Forms.Button();
            this.btn_db_undo = new System.Windows.Forms.Button();
            this.btn_db_all_delete = new System.Windows.Forms.Button();
            this.tmr_interlock = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            // 
            // grid
            // 
            this.grid._Config_File_Link = "";
            this.grid._Config_File_Open = false;
            this.grid._Count_Col = 5;
            this.grid._Count_Row = 2;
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
            this.grid.Dock = System.Windows.Forms.DockStyle.Top;
            this.grid.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid.GridToolTipActive = true;
            this.grid.Location = new System.Drawing.Point(0, 0);
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(442, 67);
            this.grid.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V)
            | SourceGrid2.GridSpecialKeys.Ctrl_X)
            | SourceGrid2.GridSpecialKeys.Delete)
            | SourceGrid2.GridSpecialKeys.Arrows)
            | SourceGrid2.GridSpecialKeys.Tab)
            | SourceGrid2.GridSpecialKeys.PageDownUp)
            | SourceGrid2.GridSpecialKeys.Enter)
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid.TabIndex = 0;
            this.grid._grid_event_double_click += new EF.Controls.DELEGATE_GRID_DOUBLE_CLICK(this.grid__grid_event_double_click);
            // 
            // btn_db_change
            // 
            this.btn_db_change.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_db_change.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_db_change.ForeColor = System.Drawing.Color.Blue;
            this.btn_db_change.Location = new System.Drawing.Point(2, 94);
            this.btn_db_change.Name = "btn_db_change";
            this.btn_db_change.Size = new System.Drawing.Size(95, 44);
            this.btn_db_change.TabIndex = 13;
            this.btn_db_change.Text = "DB CHANGE";
            this.btn_db_change.UseVisualStyleBackColor = true;
            this.btn_db_change.Click += new System.EventHandler(this.btn_db_change_Click);
            // 
            // btn_close
            // 
            this.btn_close.BackColor = System.Drawing.Color.Black;
            this.btn_close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_close.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.btn_close.ForeColor = System.Drawing.Color.White;
            this.btn_close.Location = new System.Drawing.Point(347, 94);
            this.btn_close.Name = "btn_close";
            this.btn_close.Size = new System.Drawing.Size(95, 44);
            this.btn_close.TabIndex = 12;
            this.btn_close.Text = "CLOSE";
            this.btn_close.UseVisualStyleBackColor = false;
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
            // 
            // btn_db_undo
            // 
            this.btn_db_undo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_db_undo.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_db_undo.ForeColor = System.Drawing.Color.White;
            this.btn_db_undo.Location = new System.Drawing.Point(120, 94);
            this.btn_db_undo.Name = "btn_db_undo";
            this.btn_db_undo.Size = new System.Drawing.Size(95, 44);
            this.btn_db_undo.TabIndex = 25;
            this.btn_db_undo.Text = "DB UNDO";
            this.btn_db_undo.UseVisualStyleBackColor = true;
            this.btn_db_undo.Click += new System.EventHandler(this.btn_db_undo_Click);
            // 
            // btn_db_all_delete
            // 
            this.btn_db_all_delete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_db_all_delete.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_db_all_delete.ForeColor = System.Drawing.Color.White;
            this.btn_db_all_delete.Location = new System.Drawing.Point(218, 94);
            this.btn_db_all_delete.Name = "btn_db_all_delete";
            this.btn_db_all_delete.Size = new System.Drawing.Size(95, 44);
            this.btn_db_all_delete.TabIndex = 24;
            this.btn_db_all_delete.Text = "DB ALL DELETE";
            this.btn_db_all_delete.UseVisualStyleBackColor = true;
            this.btn_db_all_delete.Click += new System.EventHandler(this.btn_db_all_delete_Click);
            // 
            // tmr_interlock
            // 
            this.tmr_interlock.Tick += new System.EventHandler(this.tmr_interlock_Tick);
            // 
            // Popup_DB_Syne_4x1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.Gray;
            this.ClientSize = new System.Drawing.Size(442, 146);
            this.ControlBox = false;
            this.Controls.Add(this.btn_db_undo);
            this.Controls.Add(this.btn_db_all_delete);
            this.Controls.Add(this.btn_db_change);
            this.Controls.Add(this.btn_close);
            this.Controls.Add(this.grid);
            this.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Popup_DB_Syne_4x1";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DB Sync [CAN:4]";
            this.TopMost = true;
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private EF.Controls.Grid grid;
        private System.Windows.Forms.Button btn_db_change;
        private System.Windows.Forms.Button btn_close;
        private System.Windows.Forms.Button btn_db_undo;
        private System.Windows.Forms.Button btn_db_all_delete;
        private System.Windows.Forms.Timer tmr_interlock;
    }
}