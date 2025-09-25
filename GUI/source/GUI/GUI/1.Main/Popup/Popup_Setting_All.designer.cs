
namespace GUI
{
    partial class Popup_Setting_All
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Popup_Setting_All));
            this.btn_history = new System.Windows.Forms.Button();
            this.btn_undo = new System.Windows.Forms.Button();
            this.btn_save = new System.Windows.Forms.Button();
            this.tmr_update = new System.Windows.Forms.Timer(this.components);
            this.btn_close = new System.Windows.Forms.Button();
            this.grid_ud_tray = new System.Windows.Forms.TabControl();
            this.tabPage31 = new System.Windows.Forms.TabPage();
            this.grid_monitor = new EF.Controls.Grid();
            this.grid_sys = new EF.Controls.Grid();
            this.grid_sch = new EF.Controls.Grid();
            this.tabPage7 = new System.Windows.Forms.TabPage();
            this.grid_tray_ld = new EF.Controls.Grid();
            this.SVM_10 = new GUI.SVM_Control();
            this.tabPage8 = new System.Windows.Forms.TabPage();
            this.grid_tray_ud = new EF.Controls.Grid();
            this.SVM_11 = new GUI.SVM_Control();
            this.grid_seq_svm = new EF.Controls.Grid();
            this.tmr_interlock = new System.Windows.Forms.Timer(this.components);
            this.SVM_07 = new GUI.SVM_Control();
            this.SVM_08 = new GUI.SVM_Control();
            this.SVM_09 = new GUI.SVM_Control();
            this.grid_ok_ng_picker = new EF.Controls.Grid();
            this.tabPage6 = new System.Windows.Forms.TabPage();
            this.SVM_06 = new GUI.SVM_Control();
            this.grid_height_stage = new EF.Controls.Grid();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.SVM_00 = new GUI.SVM_Control();
            this.SVM_01 = new GUI.SVM_Control();
            this.grid_ins_stagea = new EF.Controls.Grid();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.grid_ud_tray.SuspendLayout();
            this.tabPage31.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_monitor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_sys)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_sch)).BeginInit();
            this.tabPage7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_tray_ld)).BeginInit();
            this.tabPage8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_tray_ud)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_seq_svm)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_ok_ng_picker)).BeginInit();
            this.tabPage6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_height_stage)).BeginInit();
            this.tabPage5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_ins_stagea)).BeginInit();
            this.tabPage4.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_history
            // 
            this.btn_history.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_history.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_history.ForeColor = System.Drawing.Color.White;
            this.btn_history.Location = new System.Drawing.Point(983, 863);
            this.btn_history.Name = "btn_history";
            this.btn_history.Size = new System.Drawing.Size(137, 39);
            this.btn_history.TabIndex = 38;
            this.btn_history.Tag = "D:\\Conversion\\Config\\";
            this.btn_history.Text = "변경 이력";
            this.btn_history.UseVisualStyleBackColor = true;
            // 
            // btn_undo
            // 
            this.btn_undo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_undo.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_undo.ForeColor = System.Drawing.Color.White;
            this.btn_undo.Location = new System.Drawing.Point(1272, 863);
            this.btn_undo.Name = "btn_undo";
            this.btn_undo.Size = new System.Drawing.Size(137, 39);
            this.btn_undo.TabIndex = 37;
            this.btn_undo.Text = "취소";
            this.btn_undo.UseVisualStyleBackColor = true;
            this.btn_undo.Click += new System.EventHandler(this.btn_undo_Click);
            // 
            // btn_save
            // 
            this.btn_save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_save.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_save.ForeColor = System.Drawing.Color.White;
            this.btn_save.Location = new System.Drawing.Point(1129, 863);
            this.btn_save.Name = "btn_save";
            this.btn_save.Size = new System.Drawing.Size(137, 39);
            this.btn_save.TabIndex = 36;
            this.btn_save.Text = "저장";
            this.btn_save.UseVisualStyleBackColor = true;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // tmr_update
            // 
            this.tmr_update.Tick += new System.EventHandler(this.tmr_update_Tick);
            // 
            // btn_close
            // 
            this.btn_close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_close.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_close.ForeColor = System.Drawing.Color.White;
            this.btn_close.Location = new System.Drawing.Point(1464, 864);
            this.btn_close.Name = "btn_close";
            this.btn_close.Size = new System.Drawing.Size(240, 39);
            this.btn_close.TabIndex = 45;
            this.btn_close.Text = "종료";
            this.btn_close.UseVisualStyleBackColor = true;
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
            // 
            // grid_ud_tray
            // 
            this.grid_ud_tray.Appearance = System.Windows.Forms.TabAppearance.Buttons;
            this.grid_ud_tray.Controls.Add(this.tabPage31);
            this.grid_ud_tray.Controls.Add(this.tabPage4);
            this.grid_ud_tray.Controls.Add(this.tabPage5);
            this.grid_ud_tray.Controls.Add(this.tabPage6);
            this.grid_ud_tray.Controls.Add(this.tabPage7);
            this.grid_ud_tray.Controls.Add(this.tabPage8);
            this.grid_ud_tray.Cursor = System.Windows.Forms.Cursors.Default;
            this.grid_ud_tray.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.grid_ud_tray.ItemSize = new System.Drawing.Size(190, 30);
            this.grid_ud_tray.Location = new System.Drawing.Point(470, 13);
            this.grid_ud_tray.Margin = new System.Windows.Forms.Padding(5);
            this.grid_ud_tray.Multiline = true;
            this.grid_ud_tray.Name = "grid_ud_tray";
            this.grid_ud_tray.RightToLeftLayout = true;
            this.grid_ud_tray.SelectedIndex = 0;
            this.grid_ud_tray.Size = new System.Drawing.Size(1230, 842);
            this.grid_ud_tray.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.grid_ud_tray.TabIndex = 49;
            // 
            // tabPage31
            // 
            this.tabPage31.Controls.Add(this.grid_monitor);
            this.tabPage31.Controls.Add(this.grid_sys);
            this.tabPage31.Controls.Add(this.grid_sch);
            this.tabPage31.Location = new System.Drawing.Point(4, 34);
            this.tabPage31.Name = "tabPage31";
            this.tabPage31.Size = new System.Drawing.Size(1222, 804);
            this.tabPage31.TabIndex = 30;
            this.tabPage31.Text = "SYSTEM";
            this.tabPage31.UseVisualStyleBackColor = true;
            // 
            // grid_monitor
            // 
            this.grid_monitor._Config_File_Link = "file\\cfg\\xgu_config_maint_monitor.cfg";
            this.grid_monitor._Config_File_Open = false;
            this.grid_monitor._Count_Col = 5;
            this.grid_monitor._Count_Row = 9;
            this.grid_monitor._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_monitor._Design")));
            this.grid_monitor._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid_monitor._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid_monitor._Drag_Box_Show = false;
            this.grid_monitor._Error_MessageBox_Show = false;
            this.grid_monitor._Fixed_Cols = 0;
            this.grid_monitor._Fixed_Rows = 0;
            this.grid_monitor._Scroll_Horizontal = false;
            this.grid_monitor._Scroll_Vertical = false;
            this.grid_monitor._Selection_Mode = SourceGrid2.GridSelectionMode.None;
            this.grid_monitor.AutoSizeMinHeight = 10;
            this.grid_monitor.AutoSizeMinWidth = 10;
            this.grid_monitor.AutoStretchColumnsToFitWidth = false;
            this.grid_monitor.AutoStretchRowsToFitHeight = false;
            this.grid_monitor.BackColor = System.Drawing.Color.White;
            this.grid_monitor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid_monitor.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid_monitor.CustomSort = false;
            this.grid_monitor.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid_monitor.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid_monitor.GridToolTipActive = true;
            this.grid_monitor.Location = new System.Drawing.Point(491, 309);
            this.grid_monitor.Name = "grid_monitor";
            this.grid_monitor.Size = new System.Drawing.Size(482, 277);
            this.grid_monitor.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid_monitor.TabIndex = 1230;
            // 
            // grid_sys
            // 
            this.grid_sys._Config_File_Link = "file\\cfg\\xgu_config_main_system.cfg";
            this.grid_sys._Config_File_Open = false;
            this.grid_sys._Count_Col = 4;
            this.grid_sys._Count_Row = 9;
            this.grid_sys._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_sys._Design")));
            this.grid_sys._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid_sys._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid_sys._Drag_Box_Show = false;
            this.grid_sys._Error_MessageBox_Show = false;
            this.grid_sys._Fixed_Cols = 0;
            this.grid_sys._Fixed_Rows = 0;
            this.grid_sys._Scroll_Horizontal = false;
            this.grid_sys._Scroll_Vertical = false;
            this.grid_sys._Selection_Mode = SourceGrid2.GridSelectionMode.None;
            this.grid_sys.AutoSizeMinHeight = 10;
            this.grid_sys.AutoSizeMinWidth = 10;
            this.grid_sys.AutoStretchColumnsToFitWidth = false;
            this.grid_sys.AutoStretchRowsToFitHeight = false;
            this.grid_sys.BackColor = System.Drawing.Color.White;
            this.grid_sys.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid_sys.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid_sys.CustomSort = false;
            this.grid_sys.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid_sys.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid_sys.GridToolTipActive = true;
            this.grid_sys.Location = new System.Drawing.Point(492, 5);
            this.grid_sys.Name = "grid_sys";
            this.grid_sys.Size = new System.Drawing.Size(482, 277);
            this.grid_sys.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid_sys.TabIndex = 47;
            // 
            // grid_sch
            // 
            this.grid_sch._Config_File_Link = "file\\cfg\\xgu_config_main_sch.cfg";
            this.grid_sch._Config_File_Open = false;
            this.grid_sch._Count_Col = 4;
            this.grid_sch._Count_Row = 17;
            this.grid_sch._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_sch._Design")));
            this.grid_sch._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid_sch._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid_sch._Drag_Box_Show = false;
            this.grid_sch._Error_MessageBox_Show = false;
            this.grid_sch._Fixed_Cols = 0;
            this.grid_sch._Fixed_Rows = 0;
            this.grid_sch._Scroll_Horizontal = false;
            this.grid_sch._Scroll_Vertical = false;
            this.grid_sch._Selection_Mode = SourceGrid2.GridSelectionMode.None;
            this.grid_sch.AutoSizeMinHeight = 10;
            this.grid_sch.AutoSizeMinWidth = 10;
            this.grid_sch.AutoStretchColumnsToFitWidth = false;
            this.grid_sch.AutoStretchRowsToFitHeight = false;
            this.grid_sch.BackColor = System.Drawing.Color.White;
            this.grid_sch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid_sch.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid_sch.CustomSort = false;
            this.grid_sch.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid_sch.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid_sch.GridToolTipActive = true;
            this.grid_sch.Location = new System.Drawing.Point(3, 4);
            this.grid_sch.Name = "grid_sch";
            this.grid_sch.Size = new System.Drawing.Size(482, 367);
            this.grid_sch.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid_sch.TabIndex = 46;
            // 
            // tabPage7
            // 
            this.tabPage7.Controls.Add(this.grid_tray_ld);
            this.tabPage7.Controls.Add(this.SVM_10);
            this.tabPage7.Location = new System.Drawing.Point(4, 34);
            this.tabPage7.Name = "tabPage7";
            this.tabPage7.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage7.Size = new System.Drawing.Size(1222, 804);
            this.tabPage7.TabIndex = 6;
            this.tabPage7.Text = "TRAY LD";
            this.tabPage7.UseVisualStyleBackColor = true;
            // 
            // grid_tray_ld
            // 
            this.grid_tray_ld._Config_File_Link = "file\\cfg\\xgu_config_maint_ld_tray.cfg";
            this.grid_tray_ld._Config_File_Open = false;
            this.grid_tray_ld._Count_Col = 5;
            this.grid_tray_ld._Count_Row = 7;
            this.grid_tray_ld._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_tray_ld._Design")));
            this.grid_tray_ld._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid_tray_ld._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid_tray_ld._Drag_Box_Show = false;
            this.grid_tray_ld._Error_MessageBox_Show = false;
            this.grid_tray_ld._Fixed_Cols = 0;
            this.grid_tray_ld._Fixed_Rows = 0;
            this.grid_tray_ld._Scroll_Horizontal = false;
            this.grid_tray_ld._Scroll_Vertical = false;
            this.grid_tray_ld._Selection_Mode = SourceGrid2.GridSelectionMode.None;
            this.grid_tray_ld.AutoSizeMinHeight = 10;
            this.grid_tray_ld.AutoSizeMinWidth = 10;
            this.grid_tray_ld.AutoStretchColumnsToFitWidth = false;
            this.grid_tray_ld.AutoStretchRowsToFitHeight = false;
            this.grid_tray_ld.BackColor = System.Drawing.Color.White;
            this.grid_tray_ld.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid_tray_ld.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid_tray_ld.CustomSort = false;
            this.grid_tray_ld.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid_tray_ld.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid_tray_ld.GridToolTipActive = true;
            this.grid_tray_ld.Location = new System.Drawing.Point(6, 6);
            this.grid_tray_ld.Name = "grid_tray_ld";
            this.grid_tray_ld.Size = new System.Drawing.Size(482, 217);
            this.grid_tray_ld.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid_tray_ld.TabIndex = 1227;
            // 
            // SVM_10
            // 
            this.SVM_10._AxisNum = 11;
            this.SVM_10._Enabled_CCW = true;
            this.SVM_10._Enabled_CW = true;
            this.SVM_10._Enabled_MoveAbs = true;
            this.SVM_10._IO_Link_Current_Position = "dMNG_Tray_LD_Current_Position";
            this.SVM_10._IO_Link_Current_Position_Unknown_Text = "Unknown";
            this.SVM_10._Title = "TRAY LD - 11(Z)";
            this.SVM_10._Unit_Decel_Acel_ = GUI.SVM_Control.teUNIT_DECEL_ACEL.mm_per_sec_2;
            this.SVM_10._Unit_Vel = GUI.SVM_Control.teUNIT_VEL.mm_per_sec;
            this.SVM_10._UseClearPos = false;
            this.SVM_10._UseHome = true;
            this.SVM_10._VisibleHomeButton = true;
            this.SVM_10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.SVM_10.DirectionImage = GUI.SVM_Control.DirectionImageValue.Z;
            this.SVM_10.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.SVM_10.HomeDirection = GUI.SVM_Control.HomeDirectionValue.Plus;
            this.SVM_10.Location = new System.Drawing.Point(507, 6);
            this.SVM_10.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.SVM_10.Name = "SVM_10";
            this.SVM_10.Size = new System.Drawing.Size(231, 292);
            this.SVM_10.TabIndex = 1224;
            this.SVM_10.Tag = "";
            // 
            // tabPage8
            // 
            this.tabPage8.Controls.Add(this.grid_tray_ud);
            this.tabPage8.Controls.Add(this.SVM_11);
            this.tabPage8.Location = new System.Drawing.Point(4, 34);
            this.tabPage8.Name = "tabPage8";
            this.tabPage8.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage8.Size = new System.Drawing.Size(1222, 804);
            this.tabPage8.TabIndex = 7;
            this.tabPage8.Text = "TRAY UD";
            this.tabPage8.UseVisualStyleBackColor = true;
            // 
            // grid_tray_ud
            // 
            this.grid_tray_ud._Config_File_Link = "file\\cfg\\xgu_config_maint_ud_tray.cfg";
            this.grid_tray_ud._Config_File_Open = false;
            this.grid_tray_ud._Count_Col = 5;
            this.grid_tray_ud._Count_Row = 14;
            this.grid_tray_ud._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_tray_ud._Design")));
            this.grid_tray_ud._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid_tray_ud._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid_tray_ud._Drag_Box_Show = false;
            this.grid_tray_ud._Error_MessageBox_Show = false;
            this.grid_tray_ud._Fixed_Cols = 0;
            this.grid_tray_ud._Fixed_Rows = 0;
            this.grid_tray_ud._Scroll_Horizontal = false;
            this.grid_tray_ud._Scroll_Vertical = false;
            this.grid_tray_ud._Selection_Mode = SourceGrid2.GridSelectionMode.None;
            this.grid_tray_ud.AutoSizeMinHeight = 10;
            this.grid_tray_ud.AutoSizeMinWidth = 10;
            this.grid_tray_ud.AutoStretchColumnsToFitWidth = false;
            this.grid_tray_ud.AutoStretchRowsToFitHeight = false;
            this.grid_tray_ud.BackColor = System.Drawing.Color.White;
            this.grid_tray_ud.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid_tray_ud.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid_tray_ud.CustomSort = false;
            this.grid_tray_ud.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid_tray_ud.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid_tray_ud.GridToolTipActive = true;
            this.grid_tray_ud.Location = new System.Drawing.Point(3, 6);
            this.grid_tray_ud.Name = "grid_tray_ud";
            this.grid_tray_ud.Size = new System.Drawing.Size(482, 427);
            this.grid_tray_ud.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid_tray_ud.TabIndex = 1226;
            // 
            // SVM_11
            // 
            this.SVM_11._AxisNum = 10;
            this.SVM_11._Enabled_CCW = true;
            this.SVM_11._Enabled_CW = true;
            this.SVM_11._Enabled_MoveAbs = true;
            this.SVM_11._IO_Link_Current_Position = "dMNG_Tray_UD_Current_Position";
            this.SVM_11._IO_Link_Current_Position_Unknown_Text = "Unknown";
            this.SVM_11._Title = "TRAY UD- 10(Z)";
            this.SVM_11._Unit_Decel_Acel_ = GUI.SVM_Control.teUNIT_DECEL_ACEL.mm_per_sec_2;
            this.SVM_11._Unit_Vel = GUI.SVM_Control.teUNIT_VEL.mm_per_sec;
            this.SVM_11._UseClearPos = false;
            this.SVM_11._UseHome = true;
            this.SVM_11._VisibleHomeButton = true;
            this.SVM_11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.SVM_11.DirectionImage = GUI.SVM_Control.DirectionImageValue.Z;
            this.SVM_11.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.SVM_11.HomeDirection = GUI.SVM_Control.HomeDirectionValue.Plus;
            this.SVM_11.Location = new System.Drawing.Point(512, 6);
            this.SVM_11.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.SVM_11.Name = "SVM_11";
            this.SVM_11.Size = new System.Drawing.Size(231, 292);
            this.SVM_11.TabIndex = 1225;
            this.SVM_11.Tag = "";
            // 
            // grid_seq_svm
            // 
            this.grid_seq_svm._Config_File_Link = "file\\cfg\\xgu_config_main_all_seq_svm.cfg";
            this.grid_seq_svm._Config_File_Open = false;
            this.grid_seq_svm._Count_Col = 5;
            this.grid_seq_svm._Count_Row = 29;
            this.grid_seq_svm._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_seq_svm._Design")));
            this.grid_seq_svm._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid_seq_svm._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid_seq_svm._Drag_Box_Show = false;
            this.grid_seq_svm._Error_MessageBox_Show = false;
            this.grid_seq_svm._Fixed_Cols = 0;
            this.grid_seq_svm._Fixed_Rows = 3;
            this.grid_seq_svm._Scroll_Horizontal = false;
            this.grid_seq_svm._Scroll_Vertical = false;
            this.grid_seq_svm._Selection_Mode = SourceGrid2.GridSelectionMode.None;
            this.grid_seq_svm.AutoSizeMinHeight = 10;
            this.grid_seq_svm.AutoSizeMinWidth = 10;
            this.grid_seq_svm.AutoStretchColumnsToFitWidth = false;
            this.grid_seq_svm.AutoStretchRowsToFitHeight = false;
            this.grid_seq_svm.BackColor = System.Drawing.Color.White;
            this.grid_seq_svm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid_seq_svm.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid_seq_svm.CustomSort = false;
            this.grid_seq_svm.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid_seq_svm.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid_seq_svm.GridToolTipActive = true;
            this.grid_seq_svm.Location = new System.Drawing.Point(5, 13);
            this.grid_seq_svm.Name = "grid_seq_svm";
            this.grid_seq_svm.Size = new System.Drawing.Size(458, 795);
            this.grid_seq_svm.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid_seq_svm.TabIndex = 50;
            // 
            // tmr_interlock
            // 
            this.tmr_interlock.Tick += new System.EventHandler(this.tmr_interlock_Tick);
            // 
            // SVM_07
            // 
            this.SVM_07._AxisNum = 7;
            this.SVM_07._Enabled_CCW = true;
            this.SVM_07._Enabled_CW = true;
            this.SVM_07._Enabled_MoveAbs = true;
            this.SVM_07._IO_Link_Current_Position = "dMNG_OK_NG_Picker_Current_Position";
            this.SVM_07._IO_Link_Current_Position_Unknown_Text = "Unknown";
            this.SVM_07._Title = "";
            this.SVM_07._Unit_Decel_Acel_ = GUI.SVM_Control.teUNIT_DECEL_ACEL.mm_per_sec_2;
            this.SVM_07._Unit_Vel = GUI.SVM_Control.teUNIT_VEL.mm_per_sec;
            this.SVM_07._UseClearPos = false;
            this.SVM_07._UseHome = true;
            this.SVM_07._VisibleHomeButton = true;
            this.SVM_07.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.SVM_07.DirectionImage = GUI.SVM_Control.DirectionImageValue.X;
            this.SVM_07.DirectionReverse = true;
            this.SVM_07.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.SVM_07.HomeDirection = GUI.SVM_Control.HomeDirectionValue.Minus;
            this.SVM_07.Location = new System.Drawing.Point(504, 6);
            this.SVM_07.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.SVM_07.Name = "SVM_07";
            this.SVM_07.Size = new System.Drawing.Size(231, 292);
            this.SVM_07.TabIndex = 1224;
            this.SVM_07.Tag = "";
            // 
            // SVM_08
            // 
            this.SVM_08._AxisNum = 8;
            this.SVM_08._Enabled_CCW = true;
            this.SVM_08._Enabled_CW = true;
            this.SVM_08._Enabled_MoveAbs = true;
            this.SVM_08._IO_Link_Current_Position = "dMNG_OK_NG_Picker_Current_Position";
            this.SVM_08._IO_Link_Current_Position_Unknown_Text = "Unknown";
            this.SVM_08._Title = "";
            this.SVM_08._Unit_Decel_Acel_ = GUI.SVM_Control.teUNIT_DECEL_ACEL.mm_per_sec_2;
            this.SVM_08._Unit_Vel = GUI.SVM_Control.teUNIT_VEL.mm_per_sec;
            this.SVM_08._UseClearPos = false;
            this.SVM_08._UseHome = true;
            this.SVM_08._VisibleHomeButton = true;
            this.SVM_08.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.SVM_08.DirectionImage = GUI.SVM_Control.DirectionImageValue.Y;
            this.SVM_08.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.SVM_08.HomeDirection = GUI.SVM_Control.HomeDirectionValue.Minus;
            this.SVM_08.Location = new System.Drawing.Point(740, 6);
            this.SVM_08.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.SVM_08.Name = "SVM_08";
            this.SVM_08.Size = new System.Drawing.Size(231, 292);
            this.SVM_08.TabIndex = 1225;
            this.SVM_08.Tag = "";
            // 
            // SVM_09
            // 
            this.SVM_09._AxisNum = 9;
            this.SVM_09._Enabled_CCW = true;
            this.SVM_09._Enabled_CW = true;
            this.SVM_09._Enabled_MoveAbs = true;
            this.SVM_09._IO_Link_Current_Position = "dMNG_OK_NG_Picker_Current_Position";
            this.SVM_09._IO_Link_Current_Position_Unknown_Text = "Unknown";
            this.SVM_09._Title = "";
            this.SVM_09._Unit_Decel_Acel_ = GUI.SVM_Control.teUNIT_DECEL_ACEL.mm_per_sec_2;
            this.SVM_09._Unit_Vel = GUI.SVM_Control.teUNIT_VEL.mm_per_sec;
            this.SVM_09._UseClearPos = false;
            this.SVM_09._UseHome = true;
            this.SVM_09._VisibleHomeButton = true;
            this.SVM_09.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.SVM_09.DirectionImage = GUI.SVM_Control.DirectionImageValue.Z;
            this.SVM_09.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.SVM_09.HomeDirection = GUI.SVM_Control.HomeDirectionValue.Minus;
            this.SVM_09.Location = new System.Drawing.Point(976, 6);
            this.SVM_09.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.SVM_09.Name = "SVM_09";
            this.SVM_09.Size = new System.Drawing.Size(231, 292);
            this.SVM_09.TabIndex = 1226;
            this.SVM_09.Tag = "";
            // 
            // grid_ok_ng_picker
            // 
            this.grid_ok_ng_picker._Config_File_Link = "file\\cfg\\xgu_config_maint_ok_ng_picker.cfg";
            this.grid_ok_ng_picker._Config_File_Open = false;
            this.grid_ok_ng_picker._Count_Col = 5;
            this.grid_ok_ng_picker._Count_Row = 16;
            this.grid_ok_ng_picker._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_ok_ng_picker._Design")));
            this.grid_ok_ng_picker._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid_ok_ng_picker._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid_ok_ng_picker._Drag_Box_Show = false;
            this.grid_ok_ng_picker._Error_MessageBox_Show = false;
            this.grid_ok_ng_picker._Fixed_Cols = 0;
            this.grid_ok_ng_picker._Fixed_Rows = 0;
            this.grid_ok_ng_picker._Scroll_Horizontal = false;
            this.grid_ok_ng_picker._Scroll_Vertical = false;
            this.grid_ok_ng_picker._Selection_Mode = SourceGrid2.GridSelectionMode.None;
            this.grid_ok_ng_picker.AutoSizeMinHeight = 10;
            this.grid_ok_ng_picker.AutoSizeMinWidth = 10;
            this.grid_ok_ng_picker.AutoStretchColumnsToFitWidth = false;
            this.grid_ok_ng_picker.AutoStretchRowsToFitHeight = false;
            this.grid_ok_ng_picker.BackColor = System.Drawing.Color.White;
            this.grid_ok_ng_picker.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid_ok_ng_picker.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid_ok_ng_picker.CustomSort = false;
            this.grid_ok_ng_picker.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid_ok_ng_picker.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid_ok_ng_picker.GridToolTipActive = true;
            this.grid_ok_ng_picker.Location = new System.Drawing.Point(6, 6);
            this.grid_ok_ng_picker.Name = "grid_ok_ng_picker";
            this.grid_ok_ng_picker.Size = new System.Drawing.Size(482, 487);
            this.grid_ok_ng_picker.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid_ok_ng_picker.TabIndex = 1228;
            // 
            // tabPage6
            // 
            this.tabPage6.Controls.Add(this.grid_ok_ng_picker);
            this.tabPage6.Controls.Add(this.SVM_09);
            this.tabPage6.Controls.Add(this.SVM_08);
            this.tabPage6.Controls.Add(this.SVM_07);
            this.tabPage6.Location = new System.Drawing.Point(4, 34);
            this.tabPage6.Name = "tabPage6";
            this.tabPage6.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage6.Size = new System.Drawing.Size(1222, 804);
            this.tabPage6.TabIndex = 5;
            this.tabPage6.Text = "OKNG Picker";
            this.tabPage6.UseVisualStyleBackColor = true;
            // 
            // SVM_06
            // 
            this.SVM_06._AxisNum = 6;
            this.SVM_06._Enabled_CCW = true;
            this.SVM_06._Enabled_CW = true;
            this.SVM_06._Enabled_MoveAbs = true;
            this.SVM_06._IO_Link_Current_Position = "dMNG_Height_Stage_Current_Position";
            this.SVM_06._IO_Link_Current_Position_Unknown_Text = "Unknown";
            this.SVM_06._Title = "";
            this.SVM_06._Unit_Decel_Acel_ = GUI.SVM_Control.teUNIT_DECEL_ACEL.mm_per_sec_2;
            this.SVM_06._Unit_Vel = GUI.SVM_Control.teUNIT_VEL.mm_per_sec;
            this.SVM_06._UseClearPos = false;
            this.SVM_06._UseHome = true;
            this.SVM_06._VisibleHomeButton = true;
            this.SVM_06.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.SVM_06.DirectionImage = GUI.SVM_Control.DirectionImageValue.X;
            this.SVM_06.DirectionReverse = true;
            this.SVM_06.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.SVM_06.HomeDirection = GUI.SVM_Control.HomeDirectionValue.Minus;
            this.SVM_06.Location = new System.Drawing.Point(509, 7);
            this.SVM_06.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.SVM_06.Name = "SVM_06";
            this.SVM_06.Size = new System.Drawing.Size(229, 290);
            this.SVM_06.TabIndex = 1223;
            this.SVM_06.Tag = "";
            // 
            // grid_height_stage
            // 
            this.grid_height_stage._Config_File_Link = "file\\cfg\\xgu_config_maint_height_stage.cfg";
            this.grid_height_stage._Config_File_Open = false;
            this.grid_height_stage._Count_Col = 5;
            this.grid_height_stage._Count_Row = 9;
            this.grid_height_stage._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_height_stage._Design")));
            this.grid_height_stage._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid_height_stage._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid_height_stage._Drag_Box_Show = false;
            this.grid_height_stage._Error_MessageBox_Show = false;
            this.grid_height_stage._Fixed_Cols = 0;
            this.grid_height_stage._Fixed_Rows = 0;
            this.grid_height_stage._Scroll_Horizontal = false;
            this.grid_height_stage._Scroll_Vertical = false;
            this.grid_height_stage._Selection_Mode = SourceGrid2.GridSelectionMode.None;
            this.grid_height_stage.AutoSizeMinHeight = 10;
            this.grid_height_stage.AutoSizeMinWidth = 10;
            this.grid_height_stage.AutoStretchColumnsToFitWidth = false;
            this.grid_height_stage.AutoStretchRowsToFitHeight = false;
            this.grid_height_stage.BackColor = System.Drawing.Color.White;
            this.grid_height_stage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid_height_stage.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid_height_stage.CustomSort = false;
            this.grid_height_stage.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid_height_stage.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid_height_stage.GridToolTipActive = true;
            this.grid_height_stage.Location = new System.Drawing.Point(6, 6);
            this.grid_height_stage.Name = "grid_height_stage";
            this.grid_height_stage.Size = new System.Drawing.Size(482, 277);
            this.grid_height_stage.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid_height_stage.TabIndex = 1224;
            // 
            // tabPage5
            // 
            this.tabPage5.Controls.Add(this.grid_height_stage);
            this.tabPage5.Controls.Add(this.SVM_06);
            this.tabPage5.Location = new System.Drawing.Point(4, 34);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage5.Size = new System.Drawing.Size(1222, 804);
            this.tabPage5.TabIndex = 4;
            this.tabPage5.Text = "Height Insp. Stage";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // SVM_00
            // 
            this.SVM_00._AxisNum = 0;
            this.SVM_00._Enabled_CCW = true;
            this.SVM_00._Enabled_CW = true;
            this.SVM_00._Enabled_MoveAbs = true;
            this.SVM_00._IO_Link_Current_Position = "dMNG_Bottom_Side_Picker_Current_Position";
            this.SVM_00._IO_Link_Current_Position_Unknown_Text = "Unknown";
            this.SVM_00._Title = "";
            this.SVM_00._Unit_Decel_Acel_ = GUI.SVM_Control.teUNIT_DECEL_ACEL.mm_per_sec_2;
            this.SVM_00._Unit_Vel = GUI.SVM_Control.teUNIT_VEL.mm_per_sec;
            this.SVM_00._UseClearPos = false;
            this.SVM_00._UseHome = true;
            this.SVM_00._VisibleHomeButton = true;
            this.SVM_00.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.SVM_00.DirectionImage = GUI.SVM_Control.DirectionImageValue.X;
            this.SVM_00.DirectionReverse = true;
            this.SVM_00.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.SVM_00.HomeDirection = GUI.SVM_Control.HomeDirectionValue.Minus;
            this.SVM_00.Location = new System.Drawing.Point(497, 6);
            this.SVM_00.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.SVM_00.Name = "SVM_00";
            this.SVM_00.Size = new System.Drawing.Size(231, 292);
            this.SVM_00.TabIndex = 1222;
            this.SVM_00.Tag = "";
            // 
            // SVM_01
            // 
            this.SVM_01._AxisNum = 1;
            this.SVM_01._Enabled_CCW = true;
            this.SVM_01._Enabled_CW = true;
            this.SVM_01._Enabled_MoveAbs = true;
            this.SVM_01._IO_Link_Current_Position = "dMNG_Bottom_Side_Picker_Current_Position";
            this.SVM_01._IO_Link_Current_Position_Unknown_Text = "Unknown";
            this.SVM_01._Title = "";
            this.SVM_01._Unit_Decel_Acel_ = GUI.SVM_Control.teUNIT_DECEL_ACEL.mm_per_sec_2;
            this.SVM_01._Unit_Vel = GUI.SVM_Control.teUNIT_VEL.mm_per_sec;
            this.SVM_01._UseClearPos = false;
            this.SVM_01._UseHome = true;
            this.SVM_01._VisibleHomeButton = true;
            this.SVM_01.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.SVM_01.DirectionImage = GUI.SVM_Control.DirectionImageValue.Z;
            this.SVM_01.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.SVM_01.HomeDirection = GUI.SVM_Control.HomeDirectionValue.Minus;
            this.SVM_01.Location = new System.Drawing.Point(734, 6);
            this.SVM_01.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.SVM_01.Name = "SVM_01";
            this.SVM_01.Size = new System.Drawing.Size(231, 292);
            this.SVM_01.TabIndex = 1223;
            this.SVM_01.Tag = "";
            // 
            // grid_ins_stagea
            // 
            this.grid_ins_stagea._Config_File_Link = "file\\cfg\\xgu_config_ins_stagea.cfg";
            this.grid_ins_stagea._Config_File_Open = false;
            this.grid_ins_stagea._Count_Col = 5;
            this.grid_ins_stagea._Count_Row = 18;
            this.grid_ins_stagea._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_ins_stagea._Design")));
            this.grid_ins_stagea._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid_ins_stagea._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid_ins_stagea._Drag_Box_Show = false;
            this.grid_ins_stagea._Error_MessageBox_Show = false;
            this.grid_ins_stagea._Fixed_Cols = 0;
            this.grid_ins_stagea._Fixed_Rows = 0;
            this.grid_ins_stagea._Scroll_Horizontal = false;
            this.grid_ins_stagea._Scroll_Vertical = false;
            this.grid_ins_stagea._Selection_Mode = SourceGrid2.GridSelectionMode.None;
            this.grid_ins_stagea.AutoSizeMinHeight = 10;
            this.grid_ins_stagea.AutoSizeMinWidth = 10;
            this.grid_ins_stagea.AutoStretchColumnsToFitWidth = false;
            this.grid_ins_stagea.AutoStretchRowsToFitHeight = false;
            this.grid_ins_stagea.BackColor = System.Drawing.Color.White;
            this.grid_ins_stagea.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid_ins_stagea.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid_ins_stagea.CustomSort = false;
            this.grid_ins_stagea.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid_ins_stagea.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid_ins_stagea.GridToolTipActive = true;
            this.grid_ins_stagea.Location = new System.Drawing.Point(6, 6);
            this.grid_ins_stagea.Name = "grid_ins_stagea";
            this.grid_ins_stagea.Size = new System.Drawing.Size(482, 557);
            this.grid_ins_stagea.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid_ins_stagea.TabIndex = 1224;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.grid_ins_stagea);
            this.tabPage4.Controls.Add(this.SVM_01);
            this.tabPage4.Controls.Add(this.SVM_00);
            this.tabPage4.Location = new System.Drawing.Point(4, 34);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(1222, 804);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "Bottom/Side Picker";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // Popup_Setting_All
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.Gray;
            this.ClientSize = new System.Drawing.Size(1714, 914);
            this.ControlBox = false;
            this.Controls.Add(this.grid_seq_svm);
            this.Controls.Add(this.grid_ud_tray);
            this.Controls.Add(this.btn_close);
            this.Controls.Add(this.btn_history);
            this.Controls.Add(this.btn_undo);
            this.Controls.Add(this.btn_save);
            this.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Popup_Setting_All";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Setting Parameter";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.Popup_Setting_All_Load);
            this.VisibleChanged += new System.EventHandler(this.Popup_Setting_All_VisibleChanged);
            this.grid_ud_tray.ResumeLayout(false);
            this.tabPage31.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid_monitor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_sys)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_sch)).EndInit();
            this.tabPage7.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid_tray_ld)).EndInit();
            this.tabPage8.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid_tray_ud)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_seq_svm)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_ok_ng_picker)).EndInit();
            this.tabPage6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid_height_stage)).EndInit();
            this.tabPage5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid_ins_stagea)).EndInit();
            this.tabPage4.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btn_history;
        private System.Windows.Forms.Button btn_undo;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.Timer tmr_update;
        private System.Windows.Forms.Button btn_close;
        private System.Windows.Forms.TabControl grid_ud_tray;
        private System.Windows.Forms.TabPage tabPage7;
        private System.Windows.Forms.TabPage tabPage8;
        private SVM_Control SVM_10;
        private SVM_Control SVM_11;
        private EF.Controls.Grid grid_seq_svm;
        private System.Windows.Forms.TabPage tabPage31;
        private EF.Controls.Grid grid_sys;
        private EF.Controls.Grid grid_sch;
        private System.Windows.Forms.Timer tmr_interlock;
        private EF.Controls.Grid grid_tray_ud;
        private EF.Controls.Grid grid_tray_ld;
        private EF.Controls.Grid grid_monitor;
        private System.Windows.Forms.TabPage tabPage4;
        private EF.Controls.Grid grid_ins_stagea;
        private SVM_Control SVM_01;
        private SVM_Control SVM_00;
        private System.Windows.Forms.TabPage tabPage5;
        private EF.Controls.Grid grid_height_stage;
        private SVM_Control SVM_06;
        private System.Windows.Forms.TabPage tabPage6;
        private EF.Controls.Grid grid_ok_ng_picker;
        private SVM_Control SVM_09;
        private SVM_Control SVM_08;
        private SVM_Control SVM_07;
    }
}