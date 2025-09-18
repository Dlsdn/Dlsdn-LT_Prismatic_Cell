
namespace GUI.Screen.RecipeMotor.CAN
{
	partial class Main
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            this.grid_file = new EF.Controls.Grid();
            this.gb_file = new System.Windows.Forms.GroupBox();
            this.btn_reload = new System.Windows.Forms.Button();
            this.btn_new = new System.Windows.Forms.Button();
            this.btn_delete = new System.Windows.Forms.Button();
            this.btn_save_as = new System.Windows.Forms.Button();
            this.btn_undo = new System.Windows.Forms.Button();
            this.btn_save = new System.Windows.Forms.Button();
            this.tmr_update = new System.Windows.Forms.Timer(this.components);
            this.lb_info = new System.Windows.Forms.Label();
            this.grid_body = new EF.Controls.Grid();
            this.pnMotorControl4 = new System.Windows.Forms.Panel();
            this.pnMotorControl3 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.cb_Vel_Ratio = new System.Windows.Forms.ComboBox();
            this.btn_Ratio_Set_Sel = new System.Windows.Forms.Button();
            this.btn_SaveSelection = new System.Windows.Forms.Button();
            this.btn_Ratio_Set_All = new System.Windows.Forms.Button();
            this.cbGroupSel = new System.Windows.Forms.ComboBox();
            this.pnMotorControl2 = new System.Windows.Forms.Panel();
            this.pnMotorControl1 = new System.Windows.Forms.Panel();
            this.grid_MotorVel = new EF.Controls.Grid();
            this.grid_Motor = new EF.Controls.Grid();
            this.gbMotor = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.grid_file)).BeginInit();
            this.gb_file.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_body)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_MotorVel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_Motor)).BeginInit();
            this.gbMotor.SuspendLayout();
            this.SuspendLayout();
            // 
            // grid_file
            // 
            this.grid_file._Config_File_Link = "";
            this.grid_file._Config_File_Open = false;
            this.grid_file._Count_Col = 2;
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
            this.grid_file._Selection_Mode = SourceGrid2.GridSelectionMode.Cell;
            this.grid_file.AutoSizeMinHeight = 10;
            this.grid_file.AutoSizeMinWidth = 10;
            this.grid_file.AutoStretchColumnsToFitWidth = false;
            this.grid_file.AutoStretchRowsToFitHeight = false;
            this.grid_file.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.grid_file.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid_file.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid_file.CustomSort = false;
            this.grid_file.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid_file.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid_file.GridToolTipActive = true;
            this.grid_file.Location = new System.Drawing.Point(9, 11);
            this.grid_file.Name = "grid_file";
            this.grid_file.Size = new System.Drawing.Size(255, 778);
            this.grid_file.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid_file.TabIndex = 0;
            this.grid_file._grid_event_click += new EF.Controls.DELEGATE_GRID_CLICK(this.grid_file__grid_event_click);
            // 
            // gb_file
            // 
            this.gb_file.Controls.Add(this.btn_reload);
            this.gb_file.Controls.Add(this.btn_new);
            this.gb_file.Controls.Add(this.btn_delete);
            this.gb_file.Controls.Add(this.btn_save_as);
            this.gb_file.Controls.Add(this.btn_undo);
            this.gb_file.Controls.Add(this.btn_save);
            this.gb_file.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.gb_file.ForeColor = System.Drawing.Color.White;
            this.gb_file.Location = new System.Drawing.Point(9, 810);
            this.gb_file.Name = "gb_file";
            this.gb_file.Size = new System.Drawing.Size(255, 178);
            this.gb_file.TabIndex = 2;
            this.gb_file.TabStop = false;
            this.gb_file.Text = "파일 운영";
            // 
            // btn_reload
            // 
            this.btn_reload.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_reload.ForeColor = System.Drawing.Color.White;
            this.btn_reload.Location = new System.Drawing.Point(130, 125);
            this.btn_reload.Name = "btn_reload";
            this.btn_reload.Size = new System.Drawing.Size(118, 45);
            this.btn_reload.TabIndex = 5;
            this.btn_reload.Text = "파일 리스트\r\n새로고침";
            this.btn_reload.UseVisualStyleBackColor = true;
            this.btn_reload.Click += new System.EventHandler(this.btn_reload_Click);
            // 
            // btn_new
            // 
            this.btn_new.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_new.ForeColor = System.Drawing.Color.White;
            this.btn_new.Location = new System.Drawing.Point(7, 23);
            this.btn_new.Name = "btn_new";
            this.btn_new.Size = new System.Drawing.Size(118, 45);
            this.btn_new.TabIndex = 4;
            this.btn_new.Text = "생성";
            this.btn_new.UseVisualStyleBackColor = true;
            this.btn_new.Click += new System.EventHandler(this.btn_new_Click);
            // 
            // btn_delete
            // 
            this.btn_delete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_delete.ForeColor = System.Drawing.Color.White;
            this.btn_delete.Location = new System.Drawing.Point(130, 23);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Size = new System.Drawing.Size(118, 45);
            this.btn_delete.TabIndex = 3;
            this.btn_delete.Text = "삭제";
            this.btn_delete.UseVisualStyleBackColor = true;
            this.btn_delete.Click += new System.EventHandler(this.btn_delete_Click);
            // 
            // btn_save_as
            // 
            this.btn_save_as.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_save_as.ForeColor = System.Drawing.Color.White;
            this.btn_save_as.Location = new System.Drawing.Point(7, 125);
            this.btn_save_as.Name = "btn_save_as";
            this.btn_save_as.Size = new System.Drawing.Size(118, 45);
            this.btn_save_as.TabIndex = 2;
            this.btn_save_as.Text = "다른이름 저장";
            this.btn_save_as.UseVisualStyleBackColor = true;
            this.btn_save_as.Click += new System.EventHandler(this.btn_save_as_Click);
            // 
            // btn_undo
            // 
            this.btn_undo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_undo.ForeColor = System.Drawing.Color.White;
            this.btn_undo.Location = new System.Drawing.Point(130, 74);
            this.btn_undo.Name = "btn_undo";
            this.btn_undo.Size = new System.Drawing.Size(118, 45);
            this.btn_undo.TabIndex = 1;
            this.btn_undo.Text = "취소";
            this.btn_undo.UseVisualStyleBackColor = true;
            this.btn_undo.Click += new System.EventHandler(this.btn_undo_Click);
            // 
            // btn_save
            // 
            this.btn_save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_save.ForeColor = System.Drawing.Color.White;
            this.btn_save.Location = new System.Drawing.Point(7, 74);
            this.btn_save.Name = "btn_save";
            this.btn_save.Size = new System.Drawing.Size(118, 45);
            this.btn_save.TabIndex = 0;
            this.btn_save.Text = "저장";
            this.btn_save.UseVisualStyleBackColor = true;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // tmr_update
            // 
            this.tmr_update.Tick += new System.EventHandler(this.tmr_update_Tick);
            // 
            // lb_info
            // 
            this.lb_info.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_info.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_info.ForeColor = System.Drawing.Color.White;
            this.lb_info.Location = new System.Drawing.Point(270, 11);
            this.lb_info.Name = "lb_info";
            this.lb_info.Size = new System.Drawing.Size(1638, 40);
            this.lb_info.TabIndex = 3;
            this.lb_info.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grid_body
            // 
            this.grid_body._Config_File_Link = "";
            this.grid_body._Config_File_Open = false;
            this.grid_body._Count_Col = 0;
            this.grid_body._Count_Row = 0;
            this.grid_body._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_body._Design")));
            this.grid_body._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid_body._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid_body._Drag_Box_Show = false;
            this.grid_body._Error_MessageBox_Show = false;
            this.grid_body._Fixed_Cols = 0;
            this.grid_body._Fixed_Rows = 0;
            this.grid_body._Scroll_Horizontal = false;
            this.grid_body._Scroll_Vertical = false;
            this.grid_body._Selection_Mode = SourceGrid2.GridSelectionMode.Cell;
            this.grid_body.AutoSizeMinHeight = 10;
            this.grid_body.AutoSizeMinWidth = 10;
            this.grid_body.AutoStretchColumnsToFitWidth = false;
            this.grid_body.AutoStretchRowsToFitHeight = false;
            this.grid_body.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.grid_body.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid_body.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid_body.CustomSort = false;
            this.grid_body.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid_body.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid_body.GridToolTipActive = true;
            this.grid_body.Location = new System.Drawing.Point(270, 55);
            this.grid_body.Name = "grid_body";
            this.grid_body.Size = new System.Drawing.Size(534, 218);
            this.grid_body.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid_body.TabIndex = 1;
            this.grid_body._grid_event_click += new EF.Controls.DELEGATE_GRID_CLICK(this.grid_body__grid_event_click);
            this.grid_body._grid_event_double_click += new EF.Controls.DELEGATE_GRID_DOUBLE_CLICK(this.grid_body__grid_event_double_click);
            // 
            // pnMotorControl4
            // 
            this.pnMotorControl4.AutoSize = true;
            this.pnMotorControl4.Location = new System.Drawing.Point(1637, 493);
            this.pnMotorControl4.Margin = new System.Windows.Forms.Padding(0);
            this.pnMotorControl4.Name = "pnMotorControl4";
            this.pnMotorControl4.Size = new System.Drawing.Size(247, 426);
            this.pnMotorControl4.TabIndex = 9;
            // 
            // pnMotorControl3
            // 
            this.pnMotorControl3.AutoSize = true;
            this.pnMotorControl3.Location = new System.Drawing.Point(1386, 493);
            this.pnMotorControl3.Margin = new System.Windows.Forms.Padding(0);
            this.pnMotorControl3.Name = "pnMotorControl3";
            this.pnMotorControl3.Size = new System.Drawing.Size(247, 426);
            this.pnMotorControl3.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.Location = new System.Drawing.Point(1295, 77);
            this.label1.Margin = new System.Windows.Forms.Padding(0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(76, 40);
            this.label1.TabIndex = 0;
            this.label1.Text = "RATIO(%)";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.Visible = false;
            // 
            // cb_Vel_Ratio
            // 
            this.cb_Vel_Ratio.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cb_Vel_Ratio.FormattingEnabled = true;
            this.cb_Vel_Ratio.Items.AddRange(new object[] {
            "10",
            "20",
            "30",
            "40",
            "50",
            "60",
            "70",
            "80",
            "90",
            "100"});
            this.cb_Vel_Ratio.Location = new System.Drawing.Point(1386, 80);
            this.cb_Vel_Ratio.Name = "cb_Vel_Ratio";
            this.cb_Vel_Ratio.Size = new System.Drawing.Size(73, 33);
            this.cb_Vel_Ratio.TabIndex = 8;
            this.cb_Vel_Ratio.Visible = false;
            this.cb_Vel_Ratio.TextUpdate += new System.EventHandler(this.cb_Vel_Ratio_TextUpdate);
            // 
            // btn_Ratio_Set_Sel
            // 
            this.btn_Ratio_Set_Sel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Ratio_Set_Sel.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_Ratio_Set_Sel.Location = new System.Drawing.Point(1495, 77);
            this.btn_Ratio_Set_Sel.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.btn_Ratio_Set_Sel.Name = "btn_Ratio_Set_Sel";
            this.btn_Ratio_Set_Sel.Size = new System.Drawing.Size(77, 40);
            this.btn_Ratio_Set_Sel.TabIndex = 7;
            this.btn_Ratio_Set_Sel.Text = "Set\r\nSelection";
            this.btn_Ratio_Set_Sel.UseVisualStyleBackColor = true;
            this.btn_Ratio_Set_Sel.Visible = false;
            this.btn_Ratio_Set_Sel.Click += new System.EventHandler(this.btn_Ratio_Set_Sel_Click);
            // 
            // btn_SaveSelection
            // 
            this.btn_SaveSelection.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_SaveSelection.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_SaveSelection.Location = new System.Drawing.Point(1697, 77);
            this.btn_SaveSelection.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.btn_SaveSelection.Name = "btn_SaveSelection";
            this.btn_SaveSelection.Size = new System.Drawing.Size(126, 40);
            this.btn_SaveSelection.TabIndex = 7;
            this.btn_SaveSelection.Text = "Save Selection";
            this.btn_SaveSelection.UseVisualStyleBackColor = true;
            this.btn_SaveSelection.Visible = false;
            this.btn_SaveSelection.Click += new System.EventHandler(this.btn_SaveSelection_Click);
            // 
            // btn_Ratio_Set_All
            // 
            this.btn_Ratio_Set_All.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Ratio_Set_All.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_Ratio_Set_All.Location = new System.Drawing.Point(1583, 77);
            this.btn_Ratio_Set_All.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.btn_Ratio_Set_All.Name = "btn_Ratio_Set_All";
            this.btn_Ratio_Set_All.Size = new System.Drawing.Size(77, 40);
            this.btn_Ratio_Set_All.TabIndex = 7;
            this.btn_Ratio_Set_All.Text = "Set\r\nAll Axis";
            this.btn_Ratio_Set_All.UseVisualStyleBackColor = true;
            this.btn_Ratio_Set_All.Visible = false;
            this.btn_Ratio_Set_All.Click += new System.EventHandler(this.btn_Ratio_Set_All_Click);
            // 
            // cbGroupSel
            // 
            this.cbGroupSel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbGroupSel.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cbGroupSel.FormattingEnabled = true;
            this.cbGroupSel.Location = new System.Drawing.Point(934, 79);
            this.cbGroupSel.Name = "cbGroupSel";
            this.cbGroupSel.Size = new System.Drawing.Size(358, 33);
            this.cbGroupSel.TabIndex = 0;
            this.cbGroupSel.SelectedIndexChanged += new System.EventHandler(this.cbGroupSel_SelectedIndexChanged);
            // 
            // pnMotorControl2
            // 
            this.pnMotorControl2.Location = new System.Drawing.Point(719, 15);
            this.pnMotorControl2.Margin = new System.Windows.Forms.Padding(0);
            this.pnMotorControl2.Name = "pnMotorControl2";
            this.pnMotorControl2.Size = new System.Drawing.Size(247, 418);
            this.pnMotorControl2.TabIndex = 6;
            // 
            // pnMotorControl1
            // 
            this.pnMotorControl1.Location = new System.Drawing.Point(468, 15);
            this.pnMotorControl1.Margin = new System.Windows.Forms.Padding(0);
            this.pnMotorControl1.Name = "pnMotorControl1";
            this.pnMotorControl1.Size = new System.Drawing.Size(247, 418);
            this.pnMotorControl1.TabIndex = 6;
            // 
            // grid_MotorVel
            // 
            this.grid_MotorVel._Config_File_Link = "";
            this.grid_MotorVel._Config_File_Open = false;
            this.grid_MotorVel._Count_Col = 6;
            this.grid_MotorVel._Count_Row = 1;
            this.grid_MotorVel._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_MotorVel._Design")));
            this.grid_MotorVel._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid_MotorVel._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid_MotorVel._Drag_Box_Show = false;
            this.grid_MotorVel._Error_MessageBox_Show = false;
            this.grid_MotorVel._Fixed_Cols = 0;
            this.grid_MotorVel._Fixed_Rows = 1;
            this.grid_MotorVel._Scroll_Horizontal = false;
            this.grid_MotorVel._Scroll_Vertical = false;
            this.grid_MotorVel._Selection_Mode = SourceGrid2.GridSelectionMode.Cell;
            this.grid_MotorVel.AutoSizeMinHeight = 10;
            this.grid_MotorVel.AutoSizeMinWidth = 10;
            this.grid_MotorVel.AutoStretchColumnsToFitWidth = false;
            this.grid_MotorVel.AutoStretchRowsToFitHeight = false;
            this.grid_MotorVel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.grid_MotorVel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid_MotorVel.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid_MotorVel.CustomSort = false;
            this.grid_MotorVel.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid_MotorVel.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid_MotorVel.GridToolTipActive = true;
            this.grid_MotorVel.Location = new System.Drawing.Point(17, 676);
            this.grid_MotorVel.Name = "grid_MotorVel";
            this.grid_MotorVel.Size = new System.Drawing.Size(439, 186);
            this.grid_MotorVel.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid_MotorVel.TabIndex = 7;
            this.grid_MotorVel._grid_event_click += new EF.Controls.DELEGATE_GRID_CLICK(this.grid_MotorVel__grid_event_click);
            this.grid_MotorVel._grid_event_double_click += new EF.Controls.DELEGATE_GRID_DOUBLE_CLICK(this.grid_MotorVel__grid_event_double_click);
            this.grid_MotorVel._grid_event_mouse_down += new EF.Controls.DELEGATE_GRID_MOUSE_DOWN(this.grid_MotorVel__grid_event_mouse_down);
            this.grid_MotorVel._grid_event_mouse_move += new EF.Controls.DELEGATE_GRID_MOUSE_MOVE(this.grid_MotorVel__grid_event_mouse_move);
            this.grid_MotorVel._grid_event_key_up += new EF.Controls.DELEGATE_GRID_KEY_UP(this.grid_MotorVel__grid_event_key_up);
            // 
            // grid_Motor
            // 
            this.grid_Motor._Config_File_Link = "";
            this.grid_Motor._Config_File_Open = false;
            this.grid_Motor._Count_Col = 9;
            this.grid_Motor._Count_Row = 1;
            this.grid_Motor._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_Motor._Design")));
            this.grid_Motor._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid_Motor._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid_Motor._Drag_Box_Show = false;
            this.grid_Motor._Error_MessageBox_Show = false;
            this.grid_Motor._Fixed_Cols = 0;
            this.grid_Motor._Fixed_Rows = 1;
            this.grid_Motor._Scroll_Horizontal = true;
            this.grid_Motor._Scroll_Vertical = false;
            this.grid_Motor._Selection_Mode = SourceGrid2.GridSelectionMode.Cell;
            this.grid_Motor.AutoSizeMinHeight = 10;
            this.grid_Motor.AutoSizeMinWidth = 10;
            this.grid_Motor.AutoStretchColumnsToFitWidth = false;
            this.grid_Motor.AutoStretchRowsToFitHeight = false;
            this.grid_Motor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.grid_Motor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid_Motor.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid_Motor.CustomSort = false;
            this.grid_Motor.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid_Motor.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid_Motor.GridToolTipActive = true;
            this.grid_Motor.Location = new System.Drawing.Point(934, 124);
            this.grid_Motor.Name = "grid_Motor";
            this.grid_Motor.Size = new System.Drawing.Size(441, 598);
            this.grid_Motor.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid_Motor.TabIndex = 6;
            this.grid_Motor._grid_event_click += new EF.Controls.DELEGATE_GRID_CLICK(this.grid_Motor__grid_event_click);
            this.grid_Motor._grid_event_double_click += new EF.Controls.DELEGATE_GRID_DOUBLE_CLICK(this.grid_Motor__grid_event_double_click);
            this.grid_Motor._grid_event_mouse_down += new EF.Controls.DELEGATE_GRID_MOUSE_DOWN(this.grid_Motor__grid_event_mouse_down);
            this.grid_Motor._grid_event_mouse_move += new EF.Controls.DELEGATE_GRID_MOUSE_MOVE(this.grid_Motor__grid_event_mouse_move);
            this.grid_Motor._grid_event_key_up += new EF.Controls.DELEGATE_GRID_KEY_UP(this.grid_Motor__grid_event_key_up);
            // 
            // gbMotor
            // 
            this.gbMotor.Controls.Add(this.grid_MotorVel);
            this.gbMotor.Controls.Add(this.pnMotorControl1);
            this.gbMotor.Controls.Add(this.pnMotorControl2);
            this.gbMotor.ForeColor = System.Drawing.Color.Yellow;
            this.gbMotor.Location = new System.Drawing.Point(917, 54);
            this.gbMotor.Name = "gbMotor";
            this.gbMotor.Size = new System.Drawing.Size(991, 899);
            this.gbMotor.TabIndex = 10;
            this.gbMotor.TabStop = false;
            this.gbMotor.Text = "모터 설정";
            // 
            // Main
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.ClientSize = new System.Drawing.Size(1920, 1000);
            this.ControlBox = false;
            this.Controls.Add(this.pnMotorControl4);
            this.Controls.Add(this.grid_Motor);
            this.Controls.Add(this.pnMotorControl3);
            this.Controls.Add(this.btn_Ratio_Set_Sel);
            this.Controls.Add(this.btn_SaveSelection);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn_Ratio_Set_All);
            this.Controls.Add(this.cb_Vel_Ratio);
            this.Controls.Add(this.lb_info);
            this.Controls.Add(this.gb_file);
            this.Controls.Add(this.grid_body);
            this.Controls.Add(this.grid_file);
            this.Controls.Add(this.cbGroupSel);
            this.Controls.Add(this.gbMotor);
            this.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Main";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Load += new System.EventHandler(this.Main_Load);
            this.VisibleChanged += new System.EventHandler(this.Main_VisibleChanged);
            ((System.ComponentModel.ISupportInitialize)(this.grid_file)).EndInit();
            this.gb_file.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid_body)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_MotorVel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_Motor)).EndInit();
            this.gbMotor.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

		}

		#endregion

		private EF.Controls.Grid grid_file;
		private System.Windows.Forms.GroupBox gb_file;
		private System.Windows.Forms.Button btn_delete;
		private System.Windows.Forms.Button btn_save_as;
		private System.Windows.Forms.Button btn_undo;
		private System.Windows.Forms.Button btn_save;
		private System.Windows.Forms.Button btn_new;
		private System.Windows.Forms.Timer tmr_update;
		private System.Windows.Forms.Button btn_reload;
		private System.Windows.Forms.Label lb_info;
		private EF.Controls.Grid grid_body;
		private System.Windows.Forms.ComboBox cbGroupSel;
		private System.Windows.Forms.Panel pnMotorControl4;
		private System.Windows.Forms.Panel pnMotorControl3;
		private System.Windows.Forms.Button btn_SaveSelection;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.ComboBox cb_Vel_Ratio;
		private System.Windows.Forms.Button btn_Ratio_Set_Sel;
		private System.Windows.Forms.Button btn_Ratio_Set_All;
        private System.Windows.Forms.Panel pnMotorControl1;
        private System.Windows.Forms.Panel pnMotorControl2;
        private EF.Controls.Grid grid_Motor;
        private EF.Controls.Grid grid_MotorVel;
        private System.Windows.Forms.GroupBox gbMotor;
    }
}