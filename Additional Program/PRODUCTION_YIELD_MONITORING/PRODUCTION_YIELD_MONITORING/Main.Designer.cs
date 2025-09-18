
namespace PRODUCTION_YIELD_MONITORING
{
	partial class Main
	{
		/// <summary>
		/// 필수 디자이너 변수입니다.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// 사용 중인 모든 리소스를 정리합니다.
		/// </summary>
		/// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form 디자이너에서 생성한 코드

		/// <summary>
		/// 디자이너 지원에 필요한 메서드입니다. 
		/// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
		/// </summary>
		private void InitializeComponent()
		{
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            this.grid_eqp_no = new EF.Controls.Grid();
            this.tab = new System.Windows.Forms.TabControl();
            this.page_lotid = new System.Windows.Forms.TabPage();
            this.grid_process_info = new EF.Controls.Grid();
            this.lb_process_reason = new System.Windows.Forms.Label();
            this.cv_process_reason = new ChartDirector.WinChartViewer();
            this.lb_process_info = new System.Windows.Forms.Label();
            this.cv_process_info = new ChartDirector.WinChartViewer();
            this.gb_lotid = new System.Windows.Forms.GroupBox();
            this.pn_lotid_add_condition = new System.Windows.Forms.Panel();
            this.rdo_process_press = new System.Windows.Forms.RadioButton();
            this.rdo_process_recipe = new System.Windows.Forms.RadioButton();
            this.rdo_process_lotid = new System.Windows.Forms.RadioButton();
            this.lb_process_error = new System.Windows.Forms.Label();
            this.btn_process_export = new System.Windows.Forms.Button();
            this.rdo_process_chart_type_line = new System.Windows.Forms.RadioButton();
            this.rdo_process_chart_type_bar = new System.Windows.Forms.RadioButton();
            this.lb_process_limit_search = new System.Windows.Forms.Label();
            this.dt_process_end = new System.Windows.Forms.DateTimePicker();
            this.lb_process_end = new System.Windows.Forms.Label();
            this.lb_process_start = new System.Windows.Forms.Label();
            this.dt_process_start = new System.Windows.Forms.DateTimePicker();
            this.btn_process_data_search = new System.Windows.Forms.Button();
            this.ck_process_chart_reason_ok_display = new System.Windows.Forms.CheckBox();
            this.ck_process_chart_reason_all_display = new System.Windows.Forms.CheckBox();
            this.ck_process_chart_reason_not_define_exclude = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.rdo_process_export_excel = new System.Windows.Forms.RadioButton();
            this.rdo_process_export_csv = new System.Windows.Forms.RadioButton();
            this.lb_process_eqp = new System.Windows.Forms.Label();
            this.grid_process_reason = new EF.Controls.Grid();
            this.cv_process_eqp = new ChartDirector.WinChartViewer();
            this.grid_process_eqp = new EF.Controls.Grid();
            this.page_hour = new System.Windows.Forms.TabPage();
            this.grid_hour_hour = new EF.Controls.Grid();
            this.lb_hour_reason = new System.Windows.Forms.Label();
            this.cv_hour_reason = new ChartDirector.WinChartViewer();
            this.lb_hour_hour = new System.Windows.Forms.Label();
            this.cv_hour_hour = new ChartDirector.WinChartViewer();
            this.lb_hour_eqp = new System.Windows.Forms.Label();
            this.grid_hour_reason = new EF.Controls.Grid();
            this.cv_hour_eqp = new ChartDirector.WinChartViewer();
            this.grid_hour_eqp = new EF.Controls.Grid();
            this.gb_hour = new System.Windows.Forms.GroupBox();
            this.ck_hour_chart_reason_not_define_exclude = new System.Windows.Forms.CheckBox();
            this.cb_hour_recipe = new System.Windows.Forms.ComboBox();
            this.txt_hour_lotid = new System.Windows.Forms.TextBox();
            this.lb_hour_lotid = new System.Windows.Forms.Label();
            this.ck_hour_chart_reason_all_display = new System.Windows.Forms.CheckBox();
            this.btn_hour_export = new System.Windows.Forms.Button();
            this.lb_hour_error = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.rdo_hour_export_excel = new System.Windows.Forms.RadioButton();
            this.rdo_hour_export_csv = new System.Windows.Forms.RadioButton();
            this.rdo_hour_chart_type_line = new System.Windows.Forms.RadioButton();
            this.rdo_hour_chart_type_bar = new System.Windows.Forms.RadioButton();
            this.lb_hour_limit_search = new System.Windows.Forms.Label();
            this.ck_hour_chart_reason_ok_display = new System.Windows.Forms.CheckBox();
            this.dt_hour_end = new System.Windows.Forms.DateTimePicker();
            this.lb_hour_end = new System.Windows.Forms.Label();
            this.lb_hour_start = new System.Windows.Forms.Label();
            this.dt_hour_start = new System.Windows.Forms.DateTimePicker();
            this.btn_hour_data_search = new System.Windows.Forms.Button();
            this.lb_hour_recipe = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.page_barcode = new System.Windows.Forms.TabPage();
            this.grid_barcode_search_result = new EF.Controls.Grid();
            this.grid_barcode_data = new EF.Controls.Grid();
            this.gb_barcode = new System.Windows.Forms.GroupBox();
            this.lb_barcode_error = new System.Windows.Forms.Label();
            this.rdo_barcode_export_excel = new System.Windows.Forms.RadioButton();
            this.rdo_barcode_export_csv = new System.Windows.Forms.RadioButton();
            this.btn_barcode_export = new System.Windows.Forms.Button();
            this.btn_barcode_data_search = new System.Windows.Forms.Button();
            this.txt_barcode_data = new System.Windows.Forms.TextBox();
            this.lb_barcode_reader = new System.Windows.Forms.Label();
            this.page_date = new System.Windows.Forms.TabPage();
            this.grid_date_date = new EF.Controls.Grid();
            this.lb_date_reason = new System.Windows.Forms.Label();
            this.cv_date_reason = new ChartDirector.WinChartViewer();
            this.lb_date_date = new System.Windows.Forms.Label();
            this.cv_date_date = new ChartDirector.WinChartViewer();
            this.gb_date = new System.Windows.Forms.GroupBox();
            this.cb_date_search_day = new System.Windows.Forms.ComboBox();
            this.lb_date_search_day = new System.Windows.Forms.Label();
            this.ck_date_chart_reason_not_define_exclude = new System.Windows.Forms.CheckBox();
            this.cb_date_recipe = new System.Windows.Forms.ComboBox();
            this.txt_date_lotid = new System.Windows.Forms.TextBox();
            this.lb_date_lotid = new System.Windows.Forms.Label();
            this.ck_date_chart_reason_all_display = new System.Windows.Forms.CheckBox();
            this.lb_date_error = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.rdo_date_export_excel = new System.Windows.Forms.RadioButton();
            this.rdo_date_export_csv = new System.Windows.Forms.RadioButton();
            this.btn_date_export = new System.Windows.Forms.Button();
            this.rdo_date_chart_type_line = new System.Windows.Forms.RadioButton();
            this.rdo_date_chart_type_bar = new System.Windows.Forms.RadioButton();
            this.lb_date_limit_search = new System.Windows.Forms.Label();
            this.ck_date_chart_reason_ok_display = new System.Windows.Forms.CheckBox();
            this.lb_date_start = new System.Windows.Forms.Label();
            this.dt_date_start = new System.Windows.Forms.DateTimePicker();
            this.btn_date_data_search = new System.Windows.Forms.Button();
            this.lb_date_recipe = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lb_date_eqp = new System.Windows.Forms.Label();
            this.grid_date_reason = new EF.Controls.Grid();
            this.cv_date_eqp = new ChartDirector.WinChartViewer();
            this.grid_date_eqp = new EF.Controls.Grid();
            this.page_time = new System.Windows.Forms.TabPage();
            this.lb_time_reason = new System.Windows.Forms.Label();
            this.cv_time_reason = new ChartDirector.WinChartViewer();
            this.lb_time_eqp = new System.Windows.Forms.Label();
            this.grid_time_reason = new EF.Controls.Grid();
            this.cv_time_eqp = new ChartDirector.WinChartViewer();
            this.grid_time_eqp = new EF.Controls.Grid();
            this.gb_time = new System.Windows.Forms.GroupBox();
            this.ck_time_chart_reason_not_define_exclude = new System.Windows.Forms.CheckBox();
            this.cb_time_recipe = new System.Windows.Forms.ComboBox();
            this.txt_time_lotid = new System.Windows.Forms.TextBox();
            this.ck_time_chart_reason_all_display = new System.Windows.Forms.CheckBox();
            this.btn_time_export = new System.Windows.Forms.Button();
            this.lb_time_error = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.rdo_time_export_excel = new System.Windows.Forms.RadioButton();
            this.rdo_time_export_csv = new System.Windows.Forms.RadioButton();
            this.lb_time_limit_search = new System.Windows.Forms.Label();
            this.ck_time_chart_reason_ok_display = new System.Windows.Forms.CheckBox();
            this.dt_time_end = new System.Windows.Forms.DateTimePicker();
            this.dt_time_start = new System.Windows.Forms.DateTimePicker();
            this.btn_time_data_search = new System.Windows.Forms.Button();
            this.lb_time_recipe = new System.Windows.Forms.Label();
            this.lb_time_lotid = new System.Windows.Forms.Label();
            this.lb_time_end = new System.Windows.Forms.Label();
            this.lb_time_start = new System.Windows.Forms.Label();
            this.tmr_interlock = new System.Windows.Forms.Timer(this.components);
            this.lb_main_title = new System.Windows.Forms.Label();
            this.lb_date_time = new System.Windows.Forms.Label();
            this.lb_language = new System.Windows.Forms.Label();
            this.cb_language = new System.Windows.Forms.ComboBox();
            this.btn_graph_setting = new System.Windows.Forms.Button();
            this.pic_log = new System.Windows.Forms.PictureBox();
            this.pic_exit = new System.Windows.Forms.PictureBox();
            this.pic_min = new System.Windows.Forms.PictureBox();
            this.btn_eqp_no_all_unchecked = new System.Windows.Forms.Button();
            this.btn_eqp_no_all_checked = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.grid_eqp_no)).BeginInit();
            this.tab.SuspendLayout();
            this.page_lotid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_process_info)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cv_process_reason)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cv_process_info)).BeginInit();
            this.gb_lotid.SuspendLayout();
            this.pn_lotid_add_condition.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_process_reason)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cv_process_eqp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_process_eqp)).BeginInit();
            this.page_hour.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_hour_hour)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cv_hour_reason)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cv_hour_hour)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_hour_reason)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cv_hour_eqp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_hour_eqp)).BeginInit();
            this.gb_hour.SuspendLayout();
            this.panel3.SuspendLayout();
            this.page_barcode.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_barcode_search_result)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_barcode_data)).BeginInit();
            this.gb_barcode.SuspendLayout();
            this.page_date.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_date_date)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cv_date_reason)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cv_date_date)).BeginInit();
            this.gb_date.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_date_reason)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cv_date_eqp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_date_eqp)).BeginInit();
            this.page_time.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cv_time_reason)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_time_reason)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cv_time_eqp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_time_eqp)).BeginInit();
            this.gb_time.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_log)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_exit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_min)).BeginInit();
            this.SuspendLayout();
            // 
            // grid_eqp_no
            // 
            this.grid_eqp_no._Config_File_Link = "";
            this.grid_eqp_no._Config_File_Open = false;
            this.grid_eqp_no._Count_Col = 1;
            this.grid_eqp_no._Count_Row = 41;
            this.grid_eqp_no._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_eqp_no._Design")));
            this.grid_eqp_no._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid_eqp_no._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid_eqp_no._Drag_Box_Show = false;
            this.grid_eqp_no._Error_MessageBox_Show = false;
            this.grid_eqp_no._Fixed_Cols = 0;
            this.grid_eqp_no._Fixed_Rows = 0;
            this.grid_eqp_no._Scroll_Horizontal = false;
            this.grid_eqp_no._Scroll_Vertical = false;
            this.grid_eqp_no._Selection_Mode = SourceGrid2.GridSelectionMode.Cell;
            this.grid_eqp_no.AutoSizeMinHeight = 10;
            this.grid_eqp_no.AutoSizeMinWidth = 10;
            this.grid_eqp_no.AutoStretchColumnsToFitWidth = false;
            this.grid_eqp_no.AutoStretchRowsToFitHeight = false;
            this.grid_eqp_no.BackColor = System.Drawing.Color.White;
            this.grid_eqp_no.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid_eqp_no.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid_eqp_no.CustomSort = false;
            this.grid_eqp_no.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid_eqp_no.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid_eqp_no.GridToolTipActive = true;
            this.grid_eqp_no.Location = new System.Drawing.Point(1, 69);
            this.grid_eqp_no.Name = "grid_eqp_no";
            this.grid_eqp_no.Size = new System.Drawing.Size(90, 952);
            this.grid_eqp_no.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid_eqp_no.TabIndex = 1;
            // 
            // tab
            // 
            this.tab.Appearance = System.Windows.Forms.TabAppearance.Buttons;
            this.tab.Controls.Add(this.page_lotid);
            this.tab.Controls.Add(this.page_hour);
            this.tab.Controls.Add(this.page_barcode);
            this.tab.Controls.Add(this.page_date);
            this.tab.Controls.Add(this.page_time);
            this.tab.ItemSize = new System.Drawing.Size(250, 30);
            this.tab.Location = new System.Drawing.Point(95, 69);
            this.tab.Name = "tab";
            this.tab.SelectedIndex = 0;
            this.tab.Size = new System.Drawing.Size(1793, 1003);
            this.tab.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tab.TabIndex = 13;
            // 
            // page_lotid
            // 
            this.page_lotid.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.page_lotid.Controls.Add(this.grid_process_info);
            this.page_lotid.Controls.Add(this.lb_process_reason);
            this.page_lotid.Controls.Add(this.cv_process_reason);
            this.page_lotid.Controls.Add(this.lb_process_info);
            this.page_lotid.Controls.Add(this.cv_process_info);
            this.page_lotid.Controls.Add(this.gb_lotid);
            this.page_lotid.Controls.Add(this.lb_process_eqp);
            this.page_lotid.Controls.Add(this.grid_process_reason);
            this.page_lotid.Controls.Add(this.cv_process_eqp);
            this.page_lotid.Controls.Add(this.grid_process_eqp);
            this.page_lotid.Location = new System.Drawing.Point(4, 34);
            this.page_lotid.Name = "page_lotid";
            this.page_lotid.Size = new System.Drawing.Size(1785, 965);
            this.page_lotid.TabIndex = 5;
            this.page_lotid.Text = "Search - Process Info";
            // 
            // grid_process_info
            // 
            this.grid_process_info._Config_File_Link = "";
            this.grid_process_info._Config_File_Open = false;
            this.grid_process_info._Count_Col = 8;
            this.grid_process_info._Count_Row = 1;
            this.grid_process_info._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_process_info._Design")));
            this.grid_process_info._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid_process_info._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid_process_info._Drag_Box_Show = false;
            this.grid_process_info._Error_MessageBox_Show = false;
            this.grid_process_info._Fixed_Cols = 0;
            this.grid_process_info._Fixed_Rows = 1;
            this.grid_process_info._Scroll_Horizontal = true;
            this.grid_process_info._Scroll_Vertical = false;
            this.grid_process_info._Selection_Mode = SourceGrid2.GridSelectionMode.Row;
            this.grid_process_info.AutoSizeMinHeight = 10;
            this.grid_process_info.AutoSizeMinWidth = 10;
            this.grid_process_info.AutoStretchColumnsToFitWidth = false;
            this.grid_process_info.AutoStretchRowsToFitHeight = false;
            this.grid_process_info.BackColor = System.Drawing.Color.White;
            this.grid_process_info.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid_process_info.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid_process_info.CustomSort = false;
            this.grid_process_info.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid_process_info.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid_process_info.GridToolTipActive = true;
            this.grid_process_info.Location = new System.Drawing.Point(333, 79);
            this.grid_process_info.Name = "grid_process_info";
            this.grid_process_info.Size = new System.Drawing.Size(505, 868);
            this.grid_process_info.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid_process_info.TabIndex = 36;
            this.grid_process_info._grid_event_click += new EF.Controls.DELEGATE_GRID_CLICK(this.grid_process_lotid__grid_event_click);
            // 
            // lb_process_reason
            // 
            this.lb_process_reason.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_process_reason.ForeColor = System.Drawing.Color.White;
            this.lb_process_reason.Location = new System.Drawing.Point(838, 937);
            this.lb_process_reason.Name = "lb_process_reason";
            this.lb_process_reason.Size = new System.Drawing.Size(936, 16);
            this.lb_process_reason.TabIndex = 34;
            this.lb_process_reason.Text = "Reason [???]";
            this.lb_process_reason.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cv_process_reason
            // 
            this.cv_process_reason.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cv_process_reason.Location = new System.Drawing.Point(837, 754);
            this.cv_process_reason.Name = "cv_process_reason";
            this.cv_process_reason.Size = new System.Drawing.Size(938, 202);
            this.cv_process_reason.TabIndex = 33;
            this.cv_process_reason.TabStop = false;
            // 
            // lb_process_info
            // 
            this.lb_process_info.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_process_info.ForeColor = System.Drawing.Color.White;
            this.lb_process_info.Location = new System.Drawing.Point(838, 668);
            this.lb_process_info.Name = "lb_process_info";
            this.lb_process_info.Size = new System.Drawing.Size(936, 16);
            this.lb_process_info.TabIndex = 32;
            this.lb_process_info.Text = "Yield By LotID";
            this.lb_process_info.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cv_process_info
            // 
            this.cv_process_info.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cv_process_info.Location = new System.Drawing.Point(837, 485);
            this.cv_process_info.Name = "cv_process_info";
            this.cv_process_info.Size = new System.Drawing.Size(938, 202);
            this.cv_process_info.TabIndex = 31;
            this.cv_process_info.TabStop = false;
            // 
            // gb_lotid
            // 
            this.gb_lotid.Controls.Add(this.pn_lotid_add_condition);
            this.gb_lotid.Controls.Add(this.lb_process_error);
            this.gb_lotid.Controls.Add(this.btn_process_export);
            this.gb_lotid.Controls.Add(this.rdo_process_chart_type_line);
            this.gb_lotid.Controls.Add(this.rdo_process_chart_type_bar);
            this.gb_lotid.Controls.Add(this.lb_process_limit_search);
            this.gb_lotid.Controls.Add(this.dt_process_end);
            this.gb_lotid.Controls.Add(this.lb_process_end);
            this.gb_lotid.Controls.Add(this.lb_process_start);
            this.gb_lotid.Controls.Add(this.dt_process_start);
            this.gb_lotid.Controls.Add(this.btn_process_data_search);
            this.gb_lotid.Controls.Add(this.ck_process_chart_reason_ok_display);
            this.gb_lotid.Controls.Add(this.ck_process_chart_reason_all_display);
            this.gb_lotid.Controls.Add(this.ck_process_chart_reason_not_define_exclude);
            this.gb_lotid.Controls.Add(this.label3);
            this.gb_lotid.Controls.Add(this.label4);
            this.gb_lotid.Controls.Add(this.panel4);
            this.gb_lotid.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.gb_lotid.ForeColor = System.Drawing.Color.White;
            this.gb_lotid.Location = new System.Drawing.Point(3, -5);
            this.gb_lotid.Name = "gb_lotid";
            this.gb_lotid.Size = new System.Drawing.Size(1770, 71);
            this.gb_lotid.TabIndex = 27;
            this.gb_lotid.TabStop = false;
            // 
            // pn_lotid_add_condition
            // 
            this.pn_lotid_add_condition.Controls.Add(this.rdo_process_press);
            this.pn_lotid_add_condition.Controls.Add(this.rdo_process_recipe);
            this.pn_lotid_add_condition.Controls.Add(this.rdo_process_lotid);
            this.pn_lotid_add_condition.Location = new System.Drawing.Point(215, 10);
            this.pn_lotid_add_condition.Name = "pn_lotid_add_condition";
            this.pn_lotid_add_condition.Size = new System.Drawing.Size(143, 58);
            this.pn_lotid_add_condition.TabIndex = 29;
            this.pn_lotid_add_condition.Visible = false;
            // 
            // rdo_process_press
            // 
            this.rdo_process_press.AutoSize = true;
            this.rdo_process_press.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.rdo_process_press.Location = new System.Drawing.Point(3, 39);
            this.rdo_process_press.Name = "rdo_process_press";
            this.rdo_process_press.Size = new System.Drawing.Size(58, 21);
            this.rdo_process_press.TabIndex = 23;
            this.rdo_process_press.Text = "Press";
            this.rdo_process_press.UseVisualStyleBackColor = true;
            // 
            // rdo_process_recipe
            // 
            this.rdo_process_recipe.AutoSize = true;
            this.rdo_process_recipe.Checked = true;
            this.rdo_process_recipe.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.rdo_process_recipe.Location = new System.Drawing.Point(3, 21);
            this.rdo_process_recipe.Name = "rdo_process_recipe";
            this.rdo_process_recipe.Size = new System.Drawing.Size(66, 21);
            this.rdo_process_recipe.TabIndex = 22;
            this.rdo_process_recipe.TabStop = true;
            this.rdo_process_recipe.Text = "Recipe";
            this.rdo_process_recipe.UseVisualStyleBackColor = true;
            // 
            // rdo_process_lotid
            // 
            this.rdo_process_lotid.AutoSize = true;
            this.rdo_process_lotid.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.rdo_process_lotid.Location = new System.Drawing.Point(3, 3);
            this.rdo_process_lotid.Name = "rdo_process_lotid";
            this.rdo_process_lotid.Size = new System.Drawing.Size(60, 21);
            this.rdo_process_lotid.TabIndex = 21;
            this.rdo_process_lotid.Text = "LotID";
            this.rdo_process_lotid.UseVisualStyleBackColor = true;
            // 
            // lb_process_error
            // 
            this.lb_process_error.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_process_error.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(64)))), ((int)(((byte)(9)))));
            this.lb_process_error.Image = global::PRODUCTION_YIELD_MONITORING.Properties.Resources.error_4_24;
            this.lb_process_error.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb_process_error.Location = new System.Drawing.Point(550, 14);
            this.lb_process_error.Name = "lb_process_error";
            this.lb_process_error.Size = new System.Drawing.Size(269, 50);
            this.lb_process_error.TabIndex = 26;
            this.lb_process_error.Text = "     Error Message";
            this.lb_process_error.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb_process_error.Visible = false;
            // 
            // btn_process_export
            // 
            this.btn_process_export.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_process_export.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_process_export.ForeColor = System.Drawing.Color.White;
            this.btn_process_export.Image = global::PRODUCTION_YIELD_MONITORING.Properties.Resources.document_2_32;
            this.btn_process_export.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_process_export.Location = new System.Drawing.Point(826, 14);
            this.btn_process_export.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_process_export.Name = "btn_process_export";
            this.btn_process_export.Size = new System.Drawing.Size(112, 50);
            this.btn_process_export.TabIndex = 17;
            this.btn_process_export.Text = "EXPORT";
            this.btn_process_export.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_process_export.UseVisualStyleBackColor = true;
            this.btn_process_export.Click += new System.EventHandler(this.btn_process_export_Click);
            // 
            // rdo_process_chart_type_line
            // 
            this.rdo_process_chart_type_line.AutoSize = true;
            this.rdo_process_chart_type_line.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.rdo_process_chart_type_line.Location = new System.Drawing.Point(1336, 43);
            this.rdo_process_chart_type_line.Name = "rdo_process_chart_type_line";
            this.rdo_process_chart_type_line.Size = new System.Drawing.Size(248, 21);
            this.rdo_process_chart_type_line.TabIndex = 13;
            this.rdo_process_chart_type_line.Text = "\'Yeild By Date\'  - Chart Type - Line";
            this.rdo_process_chart_type_line.UseVisualStyleBackColor = true;
            // 
            // rdo_process_chart_type_bar
            // 
            this.rdo_process_chart_type_bar.AutoSize = true;
            this.rdo_process_chart_type_bar.Checked = true;
            this.rdo_process_chart_type_bar.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.rdo_process_chart_type_bar.Location = new System.Drawing.Point(1336, 16);
            this.rdo_process_chart_type_bar.Name = "rdo_process_chart_type_bar";
            this.rdo_process_chart_type_bar.Size = new System.Drawing.Size(242, 21);
            this.rdo_process_chart_type_bar.TabIndex = 12;
            this.rdo_process_chart_type_bar.TabStop = true;
            this.rdo_process_chart_type_bar.Text = "\'Yeild By Date\'  - Chart Type - Bar";
            this.rdo_process_chart_type_bar.UseVisualStyleBackColor = true;
            this.rdo_process_chart_type_bar.CheckedChanged += new System.EventHandler(this.rdo_process_chart_type_bar_CheckedChanged);
            // 
            // lb_process_limit_search
            // 
            this.lb_process_limit_search.AutoSize = true;
            this.lb_process_limit_search.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_process_limit_search.ForeColor = System.Drawing.Color.Red;
            this.lb_process_limit_search.Location = new System.Drawing.Point(1577, 17);
            this.lb_process_limit_search.Name = "lb_process_limit_search";
            this.lb_process_limit_search.Size = new System.Drawing.Size(187, 42);
            this.lb_process_limit_search.TabIndex = 10;
            this.lb_process_limit_search.Text = "Search LotID Limit Day\r\n[??]";
            this.lb_process_limit_search.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dt_process_end
            // 
            this.dt_process_end.CustomFormat = "yyyy-MM-dd HH";
            this.dt_process_end.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dt_process_end.Location = new System.Drawing.Point(42, 41);
            this.dt_process_end.Name = "dt_process_end";
            this.dt_process_end.Size = new System.Drawing.Size(122, 25);
            this.dt_process_end.TabIndex = 7;
            // 
            // lb_process_end
            // 
            this.lb_process_end.Location = new System.Drawing.Point(6, 45);
            this.lb_process_end.Name = "lb_process_end";
            this.lb_process_end.Size = new System.Drawing.Size(37, 17);
            this.lb_process_end.TabIndex = 6;
            this.lb_process_end.Text = "End";
            this.lb_process_end.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lb_process_start
            // 
            this.lb_process_start.Location = new System.Drawing.Point(6, 18);
            this.lb_process_start.Name = "lb_process_start";
            this.lb_process_start.Size = new System.Drawing.Size(37, 17);
            this.lb_process_start.TabIndex = 5;
            this.lb_process_start.Text = "Start";
            this.lb_process_start.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // dt_process_start
            // 
            this.dt_process_start.CustomFormat = "yyyy-MM-dd HH";
            this.dt_process_start.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dt_process_start.Location = new System.Drawing.Point(42, 14);
            this.dt_process_start.Name = "dt_process_start";
            this.dt_process_start.Size = new System.Drawing.Size(122, 25);
            this.dt_process_start.TabIndex = 4;
            // 
            // btn_process_data_search
            // 
            this.btn_process_data_search.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_process_data_search.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_process_data_search.ForeColor = System.Drawing.Color.White;
            this.btn_process_data_search.Image = global::PRODUCTION_YIELD_MONITORING.Properties.Resources.accept_database_32;
            this.btn_process_data_search.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_process_data_search.Location = new System.Drawing.Point(435, 14);
            this.btn_process_data_search.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_process_data_search.Name = "btn_process_data_search";
            this.btn_process_data_search.Size = new System.Drawing.Size(112, 50);
            this.btn_process_data_search.TabIndex = 3;
            this.btn_process_data_search.Text = "DATA\r\nSEARCH";
            this.btn_process_data_search.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_process_data_search.UseVisualStyleBackColor = true;
            this.btn_process_data_search.Click += new System.EventHandler(this.btn_process_data_search_Click);
            // 
            // ck_process_chart_reason_ok_display
            // 
            this.ck_process_chart_reason_ok_display.AutoSize = true;
            this.ck_process_chart_reason_ok_display.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.ck_process_chart_reason_ok_display.Location = new System.Drawing.Point(1062, 13);
            this.ck_process_chart_reason_ok_display.Name = "ck_process_chart_reason_ok_display";
            this.ck_process_chart_reason_ok_display.Size = new System.Drawing.Size(191, 21);
            this.ck_process_chart_reason_ok_display.TabIndex = 9;
            this.ck_process_chart_reason_ok_display.Text = "Chart Reason \'OK\' Display";
            this.ck_process_chart_reason_ok_display.UseVisualStyleBackColor = false;
            this.ck_process_chart_reason_ok_display.UseWaitCursor = true;
            this.ck_process_chart_reason_ok_display.CheckedChanged += new System.EventHandler(this.ck_process_chart_reason_ok_display_CheckedChanged);
            // 
            // ck_process_chart_reason_all_display
            // 
            this.ck_process_chart_reason_all_display.AutoSize = true;
            this.ck_process_chart_reason_all_display.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.ck_process_chart_reason_all_display.Location = new System.Drawing.Point(1062, 30);
            this.ck_process_chart_reason_all_display.Name = "ck_process_chart_reason_all_display";
            this.ck_process_chart_reason_all_display.Size = new System.Drawing.Size(182, 21);
            this.ck_process_chart_reason_all_display.TabIndex = 27;
            this.ck_process_chart_reason_all_display.Text = "Chart Reason All Display";
            this.ck_process_chart_reason_all_display.UseVisualStyleBackColor = false;
            this.ck_process_chart_reason_all_display.UseWaitCursor = true;
            this.ck_process_chart_reason_all_display.CheckedChanged += new System.EventHandler(this.ck_process_chart_reason_ok_display_CheckedChanged);
            // 
            // ck_process_chart_reason_not_define_exclude
            // 
            this.ck_process_chart_reason_not_define_exclude.AutoSize = true;
            this.ck_process_chart_reason_not_define_exclude.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.ck_process_chart_reason_not_define_exclude.Location = new System.Drawing.Point(1062, 47);
            this.ck_process_chart_reason_not_define_exclude.Name = "ck_process_chart_reason_not_define_exclude";
            this.ck_process_chart_reason_not_define_exclude.Size = new System.Drawing.Size(243, 21);
            this.ck_process_chart_reason_not_define_exclude.TabIndex = 30;
            this.ck_process_chart_reason_not_define_exclude.Text = "Chart Reason \'Not Define\' Exclude";
            this.ck_process_chart_reason_not_define_exclude.UseVisualStyleBackColor = false;
            this.ck_process_chart_reason_not_define_exclude.UseWaitCursor = true;
            this.ck_process_chart_reason_not_define_exclude.CheckedChanged += new System.EventHandler(this.ck_process_chart_reason_ok_display_CheckedChanged);
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.ForeColor = System.Drawing.Color.Red;
            this.label3.Location = new System.Drawing.Point(162, 18);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 17);
            this.label3.TabIndex = 44;
            this.label3.Text = ":00:00";
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label4.ForeColor = System.Drawing.Color.Red;
            this.label4.Location = new System.Drawing.Point(162, 45);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(46, 17);
            this.label4.TabIndex = 45;
            this.label4.Text = ":59:59";
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.rdo_process_export_excel);
            this.panel4.Controls.Add(this.rdo_process_export_csv);
            this.panel4.Location = new System.Drawing.Point(942, 10);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(121, 58);
            this.panel4.TabIndex = 23;
            // 
            // rdo_process_export_excel
            // 
            this.rdo_process_export_excel.AutoSize = true;
            this.rdo_process_export_excel.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.rdo_process_export_excel.Location = new System.Drawing.Point(3, 33);
            this.rdo_process_export_excel.Name = "rdo_process_export_excel";
            this.rdo_process_export_excel.Size = new System.Drawing.Size(102, 21);
            this.rdo_process_export_excel.TabIndex = 22;
            this.rdo_process_export_excel.Text = "Export Excel";
            this.rdo_process_export_excel.UseVisualStyleBackColor = true;
            // 
            // rdo_process_export_csv
            // 
            this.rdo_process_export_csv.AutoSize = true;
            this.rdo_process_export_csv.Checked = true;
            this.rdo_process_export_csv.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.rdo_process_export_csv.Location = new System.Drawing.Point(3, 6);
            this.rdo_process_export_csv.Name = "rdo_process_export_csv";
            this.rdo_process_export_csv.Size = new System.Drawing.Size(95, 21);
            this.rdo_process_export_csv.TabIndex = 21;
            this.rdo_process_export_csv.TabStop = true;
            this.rdo_process_export_csv.Text = "Export CSV";
            this.rdo_process_export_csv.UseVisualStyleBackColor = true;
            // 
            // lb_process_eqp
            // 
            this.lb_process_eqp.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_process_eqp.ForeColor = System.Drawing.Color.White;
            this.lb_process_eqp.Location = new System.Drawing.Point(838, 437);
            this.lb_process_eqp.Name = "lb_process_eqp";
            this.lb_process_eqp.Size = new System.Drawing.Size(936, 16);
            this.lb_process_eqp.TabIndex = 30;
            this.lb_process_eqp.Text = "Yield By Equipment";
            this.lb_process_eqp.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grid_process_reason
            // 
            this.grid_process_reason._Config_File_Link = "";
            this.grid_process_reason._Config_File_Open = false;
            this.grid_process_reason._Count_Col = 1;
            this.grid_process_reason._Count_Row = 6;
            this.grid_process_reason._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_process_reason._Design")));
            this.grid_process_reason._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid_process_reason._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid_process_reason._Drag_Box_Show = false;
            this.grid_process_reason._Error_MessageBox_Show = false;
            this.grid_process_reason._Fixed_Cols = 1;
            this.grid_process_reason._Fixed_Rows = 1;
            this.grid_process_reason._Scroll_Horizontal = false;
            this.grid_process_reason._Scroll_Vertical = false;
            this.grid_process_reason._Selection_Mode = SourceGrid2.GridSelectionMode.Row;
            this.grid_process_reason.AutoSizeMinHeight = 10;
            this.grid_process_reason.AutoSizeMinWidth = 10;
            this.grid_process_reason.AutoStretchColumnsToFitWidth = false;
            this.grid_process_reason.AutoStretchRowsToFitHeight = false;
            this.grid_process_reason.BackColor = System.Drawing.Color.White;
            this.grid_process_reason.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid_process_reason.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid_process_reason.CustomSort = false;
            this.grid_process_reason.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid_process_reason.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid_process_reason.GridToolTipActive = true;
            this.grid_process_reason.Location = new System.Drawing.Point(838, 79);
            this.grid_process_reason.Name = "grid_process_reason";
            this.grid_process_reason.Size = new System.Drawing.Size(936, 152);
            this.grid_process_reason.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid_process_reason.TabIndex = 28;
            this.grid_process_reason._grid_event_click += new EF.Controls.DELEGATE_GRID_CLICK(this.grid_process_reason__grid_event_click);
            this.grid_process_reason._grid_event_double_click += new EF.Controls.DELEGATE_GRID_DOUBLE_CLICK(this.grid_process_reason__grid_event_double_click);
            // 
            // cv_process_eqp
            // 
            this.cv_process_eqp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cv_process_eqp.Location = new System.Drawing.Point(837, 253);
            this.cv_process_eqp.Name = "cv_process_eqp";
            this.cv_process_eqp.Size = new System.Drawing.Size(938, 202);
            this.cv_process_eqp.TabIndex = 29;
            this.cv_process_eqp.TabStop = false;
            // 
            // grid_process_eqp
            // 
            this.grid_process_eqp._Config_File_Link = "";
            this.grid_process_eqp._Config_File_Open = false;
            this.grid_process_eqp._Count_Col = 5;
            this.grid_process_eqp._Count_Row = 1;
            this.grid_process_eqp._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_process_eqp._Design")));
            this.grid_process_eqp._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid_process_eqp._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid_process_eqp._Drag_Box_Show = false;
            this.grid_process_eqp._Error_MessageBox_Show = false;
            this.grid_process_eqp._Fixed_Cols = 0;
            this.grid_process_eqp._Fixed_Rows = 1;
            this.grid_process_eqp._Scroll_Horizontal = false;
            this.grid_process_eqp._Scroll_Vertical = false;
            this.grid_process_eqp._Selection_Mode = SourceGrid2.GridSelectionMode.Row;
            this.grid_process_eqp.AutoSizeMinHeight = 10;
            this.grid_process_eqp.AutoSizeMinWidth = 10;
            this.grid_process_eqp.AutoStretchColumnsToFitWidth = false;
            this.grid_process_eqp.AutoStretchRowsToFitHeight = false;
            this.grid_process_eqp.BackColor = System.Drawing.Color.White;
            this.grid_process_eqp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid_process_eqp.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid_process_eqp.CustomSort = false;
            this.grid_process_eqp.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid_process_eqp.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid_process_eqp.GridToolTipActive = true;
            this.grid_process_eqp.Location = new System.Drawing.Point(5, 79);
            this.grid_process_eqp.Name = "grid_process_eqp";
            this.grid_process_eqp.Size = new System.Drawing.Size(327, 868);
            this.grid_process_eqp.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid_process_eqp.TabIndex = 35;
            this.grid_process_eqp._grid_event_click += new EF.Controls.DELEGATE_GRID_CLICK(this.grid_process_eqp__grid_event_click);
            // 
            // page_hour
            // 
            this.page_hour.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.page_hour.Controls.Add(this.grid_hour_hour);
            this.page_hour.Controls.Add(this.lb_hour_reason);
            this.page_hour.Controls.Add(this.cv_hour_reason);
            this.page_hour.Controls.Add(this.lb_hour_hour);
            this.page_hour.Controls.Add(this.cv_hour_hour);
            this.page_hour.Controls.Add(this.lb_hour_eqp);
            this.page_hour.Controls.Add(this.grid_hour_reason);
            this.page_hour.Controls.Add(this.cv_hour_eqp);
            this.page_hour.Controls.Add(this.grid_hour_eqp);
            this.page_hour.Controls.Add(this.gb_hour);
            this.page_hour.Location = new System.Drawing.Point(4, 34);
            this.page_hour.Name = "page_hour";
            this.page_hour.Size = new System.Drawing.Size(1785, 965);
            this.page_hour.TabIndex = 1;
            this.page_hour.Text = "Search - Hour";
            // 
            // grid_hour_hour
            // 
            this.grid_hour_hour._Config_File_Link = "";
            this.grid_hour_hour._Config_File_Open = false;
            this.grid_hour_hour._Count_Col = 5;
            this.grid_hour_hour._Count_Row = 1;
            this.grid_hour_hour._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_hour_hour._Design")));
            this.grid_hour_hour._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid_hour_hour._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid_hour_hour._Drag_Box_Show = false;
            this.grid_hour_hour._Error_MessageBox_Show = false;
            this.grid_hour_hour._Fixed_Cols = 0;
            this.grid_hour_hour._Fixed_Rows = 1;
            this.grid_hour_hour._Scroll_Horizontal = false;
            this.grid_hour_hour._Scroll_Vertical = false;
            this.grid_hour_hour._Selection_Mode = SourceGrid2.GridSelectionMode.Row;
            this.grid_hour_hour.AutoSizeMinHeight = 10;
            this.grid_hour_hour.AutoSizeMinWidth = 10;
            this.grid_hour_hour.AutoStretchColumnsToFitWidth = false;
            this.grid_hour_hour.AutoStretchRowsToFitHeight = false;
            this.grid_hour_hour.BackColor = System.Drawing.Color.White;
            this.grid_hour_hour.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid_hour_hour.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid_hour_hour.CustomSort = false;
            this.grid_hour_hour.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid_hour_hour.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid_hour_hour.GridToolTipActive = true;
            this.grid_hour_hour.Location = new System.Drawing.Point(332, 79);
            this.grid_hour_hour.Name = "grid_hour_hour";
            this.grid_hour_hour.Size = new System.Drawing.Size(362, 879);
            this.grid_hour_hour.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid_hour_hour.TabIndex = 35;
            this.grid_hour_hour._grid_event_click += new EF.Controls.DELEGATE_GRID_CLICK(this.grid_hour_hour__grid_event_click);
            // 
            // lb_hour_reason
            // 
            this.lb_hour_reason.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_hour_reason.ForeColor = System.Drawing.Color.White;
            this.lb_hour_reason.Location = new System.Drawing.Point(700, 937);
            this.lb_hour_reason.Name = "lb_hour_reason";
            this.lb_hour_reason.Size = new System.Drawing.Size(1076, 17);
            this.lb_hour_reason.TabIndex = 33;
            this.lb_hour_reason.Text = "Reason [???]";
            this.lb_hour_reason.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cv_hour_reason
            // 
            this.cv_hour_reason.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cv_hour_reason.Location = new System.Drawing.Point(699, 755);
            this.cv_hour_reason.Name = "cv_hour_reason";
            this.cv_hour_reason.Size = new System.Drawing.Size(1078, 201);
            this.cv_hour_reason.TabIndex = 32;
            this.cv_hour_reason.TabStop = false;
            this.cv_hour_reason.Tag = "";
            // 
            // lb_hour_hour
            // 
            this.lb_hour_hour.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_hour_hour.ForeColor = System.Drawing.Color.White;
            this.lb_hour_hour.Location = new System.Drawing.Point(700, 668);
            this.lb_hour_hour.Name = "lb_hour_hour";
            this.lb_hour_hour.Size = new System.Drawing.Size(1076, 17);
            this.lb_hour_hour.TabIndex = 31;
            this.lb_hour_hour.Text = "Yield By Hour";
            this.lb_hour_hour.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cv_hour_hour
            // 
            this.cv_hour_hour.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cv_hour_hour.Location = new System.Drawing.Point(699, 486);
            this.cv_hour_hour.Name = "cv_hour_hour";
            this.cv_hour_hour.Size = new System.Drawing.Size(1078, 201);
            this.cv_hour_hour.TabIndex = 30;
            this.cv_hour_hour.TabStop = false;
            this.cv_hour_hour.Tag = "";
            // 
            // lb_hour_eqp
            // 
            this.lb_hour_eqp.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_hour_eqp.ForeColor = System.Drawing.Color.White;
            this.lb_hour_eqp.Location = new System.Drawing.Point(700, 445);
            this.lb_hour_eqp.Name = "lb_hour_eqp";
            this.lb_hour_eqp.Size = new System.Drawing.Size(1076, 17);
            this.lb_hour_eqp.TabIndex = 29;
            this.lb_hour_eqp.Text = "Yield By Equipment";
            this.lb_hour_eqp.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grid_hour_reason
            // 
            this.grid_hour_reason._Config_File_Link = "";
            this.grid_hour_reason._Config_File_Open = false;
            this.grid_hour_reason._Count_Col = 1;
            this.grid_hour_reason._Count_Row = 6;
            this.grid_hour_reason._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_hour_reason._Design")));
            this.grid_hour_reason._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid_hour_reason._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid_hour_reason._Drag_Box_Show = false;
            this.grid_hour_reason._Error_MessageBox_Show = false;
            this.grid_hour_reason._Fixed_Cols = 1;
            this.grid_hour_reason._Fixed_Rows = 1;
            this.grid_hour_reason._Scroll_Horizontal = false;
            this.grid_hour_reason._Scroll_Vertical = false;
            this.grid_hour_reason._Selection_Mode = SourceGrid2.GridSelectionMode.Row;
            this.grid_hour_reason.AutoSizeMinHeight = 10;
            this.grid_hour_reason.AutoSizeMinWidth = 10;
            this.grid_hour_reason.AutoStretchColumnsToFitWidth = false;
            this.grid_hour_reason.AutoStretchRowsToFitHeight = false;
            this.grid_hour_reason.BackColor = System.Drawing.Color.White;
            this.grid_hour_reason.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid_hour_reason.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid_hour_reason.CustomSort = false;
            this.grid_hour_reason.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid_hour_reason.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid_hour_reason.GridToolTipActive = true;
            this.grid_hour_reason.Location = new System.Drawing.Point(699, 79);
            this.grid_hour_reason.Name = "grid_hour_reason";
            this.grid_hour_reason.Size = new System.Drawing.Size(1077, 152);
            this.grid_hour_reason.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid_hour_reason.TabIndex = 27;
            this.grid_hour_reason._grid_event_click += new EF.Controls.DELEGATE_GRID_CLICK(this.grid_hour_reason__grid_event_click);
            this.grid_hour_reason._grid_event_double_click += new EF.Controls.DELEGATE_GRID_DOUBLE_CLICK(this.grid_hour_reason__grid_event_double_click);
            // 
            // cv_hour_eqp
            // 
            this.cv_hour_eqp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cv_hour_eqp.Location = new System.Drawing.Point(699, 263);
            this.cv_hour_eqp.Name = "cv_hour_eqp";
            this.cv_hour_eqp.Size = new System.Drawing.Size(1078, 201);
            this.cv_hour_eqp.TabIndex = 28;
            this.cv_hour_eqp.TabStop = false;
            this.cv_hour_eqp.Tag = "";
            // 
            // grid_hour_eqp
            // 
            this.grid_hour_eqp._Config_File_Link = "";
            this.grid_hour_eqp._Config_File_Open = false;
            this.grid_hour_eqp._Count_Col = 5;
            this.grid_hour_eqp._Count_Row = 1;
            this.grid_hour_eqp._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_hour_eqp._Design")));
            this.grid_hour_eqp._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid_hour_eqp._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid_hour_eqp._Drag_Box_Show = false;
            this.grid_hour_eqp._Error_MessageBox_Show = false;
            this.grid_hour_eqp._Fixed_Cols = 0;
            this.grid_hour_eqp._Fixed_Rows = 1;
            this.grid_hour_eqp._Scroll_Horizontal = false;
            this.grid_hour_eqp._Scroll_Vertical = false;
            this.grid_hour_eqp._Selection_Mode = SourceGrid2.GridSelectionMode.Row;
            this.grid_hour_eqp.AutoSizeMinHeight = 10;
            this.grid_hour_eqp.AutoSizeMinWidth = 10;
            this.grid_hour_eqp.AutoStretchColumnsToFitWidth = false;
            this.grid_hour_eqp.AutoStretchRowsToFitHeight = false;
            this.grid_hour_eqp.BackColor = System.Drawing.Color.White;
            this.grid_hour_eqp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid_hour_eqp.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid_hour_eqp.CustomSort = false;
            this.grid_hour_eqp.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid_hour_eqp.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid_hour_eqp.GridToolTipActive = true;
            this.grid_hour_eqp.Location = new System.Drawing.Point(3, 79);
            this.grid_hour_eqp.Name = "grid_hour_eqp";
            this.grid_hour_eqp.Size = new System.Drawing.Size(327, 879);
            this.grid_hour_eqp.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid_hour_eqp.TabIndex = 34;
            this.grid_hour_eqp._grid_event_click += new EF.Controls.DELEGATE_GRID_CLICK(this.grid_hour_eqp__grid_event_click);
            // 
            // gb_hour
            // 
            this.gb_hour.Controls.Add(this.ck_hour_chart_reason_not_define_exclude);
            this.gb_hour.Controls.Add(this.cb_hour_recipe);
            this.gb_hour.Controls.Add(this.txt_hour_lotid);
            this.gb_hour.Controls.Add(this.lb_hour_lotid);
            this.gb_hour.Controls.Add(this.ck_hour_chart_reason_all_display);
            this.gb_hour.Controls.Add(this.btn_hour_export);
            this.gb_hour.Controls.Add(this.lb_hour_error);
            this.gb_hour.Controls.Add(this.panel3);
            this.gb_hour.Controls.Add(this.rdo_hour_chart_type_line);
            this.gb_hour.Controls.Add(this.rdo_hour_chart_type_bar);
            this.gb_hour.Controls.Add(this.lb_hour_limit_search);
            this.gb_hour.Controls.Add(this.ck_hour_chart_reason_ok_display);
            this.gb_hour.Controls.Add(this.dt_hour_end);
            this.gb_hour.Controls.Add(this.lb_hour_end);
            this.gb_hour.Controls.Add(this.lb_hour_start);
            this.gb_hour.Controls.Add(this.dt_hour_start);
            this.gb_hour.Controls.Add(this.btn_hour_data_search);
            this.gb_hour.Controls.Add(this.lb_hour_recipe);
            this.gb_hour.Controls.Add(this.label2);
            this.gb_hour.Controls.Add(this.label5);
            this.gb_hour.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.gb_hour.ForeColor = System.Drawing.Color.White;
            this.gb_hour.Location = new System.Drawing.Point(3, -5);
            this.gb_hour.Name = "gb_hour";
            this.gb_hour.Size = new System.Drawing.Size(1770, 71);
            this.gb_hour.TabIndex = 5;
            this.gb_hour.TabStop = false;
            // 
            // ck_hour_chart_reason_not_define_exclude
            // 
            this.ck_hour_chart_reason_not_define_exclude.AutoSize = true;
            this.ck_hour_chart_reason_not_define_exclude.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.ck_hour_chart_reason_not_define_exclude.Location = new System.Drawing.Point(1062, 47);
            this.ck_hour_chart_reason_not_define_exclude.Name = "ck_hour_chart_reason_not_define_exclude";
            this.ck_hour_chart_reason_not_define_exclude.Size = new System.Drawing.Size(243, 21);
            this.ck_hour_chart_reason_not_define_exclude.TabIndex = 39;
            this.ck_hour_chart_reason_not_define_exclude.Text = "Chart Reason \'Not Define\' Exclude";
            this.ck_hour_chart_reason_not_define_exclude.UseVisualStyleBackColor = false;
            this.ck_hour_chart_reason_not_define_exclude.UseWaitCursor = true;
            this.ck_hour_chart_reason_not_define_exclude.CheckedChanged += new System.EventHandler(this.ck_hour_chart_reason_ok_display_CheckedChanged);
            // 
            // cb_hour_recipe
            // 
            this.cb_hour_recipe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_hour_recipe.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cb_hour_recipe.FormattingEnabled = true;
            this.cb_hour_recipe.Items.AddRange(new object[] {
            "NOT USE",
            "1",
            "2",
            "3",
            "4"});
            this.cb_hour_recipe.Location = new System.Drawing.Point(292, 41);
            this.cb_hour_recipe.Name = "cb_hour_recipe";
            this.cb_hour_recipe.Size = new System.Drawing.Size(134, 25);
            this.cb_hour_recipe.TabIndex = 38;
            this.cb_hour_recipe.Visible = false;
            // 
            // txt_hour_lotid
            // 
            this.txt_hour_lotid.Location = new System.Drawing.Point(292, 14);
            this.txt_hour_lotid.Name = "txt_hour_lotid";
            this.txt_hour_lotid.Size = new System.Drawing.Size(134, 25);
            this.txt_hour_lotid.TabIndex = 34;
            this.txt_hour_lotid.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_hour_lotid.Visible = false;
            // 
            // lb_hour_lotid
            // 
            this.lb_hour_lotid.Location = new System.Drawing.Point(224, 17);
            this.lb_hour_lotid.Name = "lb_hour_lotid";
            this.lb_hour_lotid.Size = new System.Drawing.Size(69, 17);
            this.lb_hour_lotid.TabIndex = 33;
            this.lb_hour_lotid.Text = "LOTID";
            this.lb_hour_lotid.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lb_hour_lotid.Visible = false;
            // 
            // ck_hour_chart_reason_all_display
            // 
            this.ck_hour_chart_reason_all_display.AutoSize = true;
            this.ck_hour_chart_reason_all_display.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.ck_hour_chart_reason_all_display.Location = new System.Drawing.Point(1062, 30);
            this.ck_hour_chart_reason_all_display.Name = "ck_hour_chart_reason_all_display";
            this.ck_hour_chart_reason_all_display.Size = new System.Drawing.Size(182, 21);
            this.ck_hour_chart_reason_all_display.TabIndex = 28;
            this.ck_hour_chart_reason_all_display.Text = "Chart Reason All Display";
            this.ck_hour_chart_reason_all_display.UseVisualStyleBackColor = false;
            this.ck_hour_chart_reason_all_display.UseWaitCursor = true;
            this.ck_hour_chart_reason_all_display.CheckedChanged += new System.EventHandler(this.ck_hour_chart_reason_ok_display_CheckedChanged);
            // 
            // btn_hour_export
            // 
            this.btn_hour_export.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_hour_export.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_hour_export.ForeColor = System.Drawing.Color.White;
            this.btn_hour_export.Image = global::PRODUCTION_YIELD_MONITORING.Properties.Resources.document_2_32;
            this.btn_hour_export.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_hour_export.Location = new System.Drawing.Point(826, 14);
            this.btn_hour_export.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_hour_export.Name = "btn_hour_export";
            this.btn_hour_export.Size = new System.Drawing.Size(112, 50);
            this.btn_hour_export.TabIndex = 27;
            this.btn_hour_export.Text = "EXPORT";
            this.btn_hour_export.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_hour_export.UseVisualStyleBackColor = true;
            this.btn_hour_export.Click += new System.EventHandler(this.btn_hour_export_Click);
            // 
            // lb_hour_error
            // 
            this.lb_hour_error.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_hour_error.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(64)))), ((int)(((byte)(9)))));
            this.lb_hour_error.Image = global::PRODUCTION_YIELD_MONITORING.Properties.Resources.error_4_24;
            this.lb_hour_error.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb_hour_error.Location = new System.Drawing.Point(603, 14);
            this.lb_hour_error.Name = "lb_hour_error";
            this.lb_hour_error.Size = new System.Drawing.Size(220, 50);
            this.lb_hour_error.TabIndex = 26;
            this.lb_hour_error.Text = "     Error Message";
            this.lb_hour_error.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb_hour_error.Visible = false;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.rdo_hour_export_excel);
            this.panel3.Controls.Add(this.rdo_hour_export_csv);
            this.panel3.Location = new System.Drawing.Point(942, 11);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(121, 58);
            this.panel3.TabIndex = 24;
            // 
            // rdo_hour_export_excel
            // 
            this.rdo_hour_export_excel.AutoSize = true;
            this.rdo_hour_export_excel.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.rdo_hour_export_excel.Location = new System.Drawing.Point(3, 32);
            this.rdo_hour_export_excel.Name = "rdo_hour_export_excel";
            this.rdo_hour_export_excel.Size = new System.Drawing.Size(102, 21);
            this.rdo_hour_export_excel.TabIndex = 24;
            this.rdo_hour_export_excel.Text = "Export Excel";
            this.rdo_hour_export_excel.UseVisualStyleBackColor = true;
            // 
            // rdo_hour_export_csv
            // 
            this.rdo_hour_export_csv.AutoSize = true;
            this.rdo_hour_export_csv.Checked = true;
            this.rdo_hour_export_csv.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.rdo_hour_export_csv.Location = new System.Drawing.Point(3, 5);
            this.rdo_hour_export_csv.Name = "rdo_hour_export_csv";
            this.rdo_hour_export_csv.Size = new System.Drawing.Size(95, 21);
            this.rdo_hour_export_csv.TabIndex = 23;
            this.rdo_hour_export_csv.TabStop = true;
            this.rdo_hour_export_csv.Text = "Export CSV";
            this.rdo_hour_export_csv.UseVisualStyleBackColor = true;
            // 
            // rdo_hour_chart_type_line
            // 
            this.rdo_hour_chart_type_line.AutoSize = true;
            this.rdo_hour_chart_type_line.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.rdo_hour_chart_type_line.Location = new System.Drawing.Point(1336, 43);
            this.rdo_hour_chart_type_line.Name = "rdo_hour_chart_type_line";
            this.rdo_hour_chart_type_line.Size = new System.Drawing.Size(250, 21);
            this.rdo_hour_chart_type_line.TabIndex = 15;
            this.rdo_hour_chart_type_line.Text = "\'Yeild By Hour\'  - Chart Type - Line";
            this.rdo_hour_chart_type_line.UseVisualStyleBackColor = true;
            // 
            // rdo_hour_chart_type_bar
            // 
            this.rdo_hour_chart_type_bar.AutoSize = true;
            this.rdo_hour_chart_type_bar.Checked = true;
            this.rdo_hour_chart_type_bar.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.rdo_hour_chart_type_bar.Location = new System.Drawing.Point(1336, 16);
            this.rdo_hour_chart_type_bar.Name = "rdo_hour_chart_type_bar";
            this.rdo_hour_chart_type_bar.Size = new System.Drawing.Size(244, 21);
            this.rdo_hour_chart_type_bar.TabIndex = 14;
            this.rdo_hour_chart_type_bar.TabStop = true;
            this.rdo_hour_chart_type_bar.Text = "\'Yeild By Hour\'  - Chart Type - Bar";
            this.rdo_hour_chart_type_bar.UseVisualStyleBackColor = true;
            this.rdo_hour_chart_type_bar.CheckedChanged += new System.EventHandler(this.rdo_hour_chart_type_bar_CheckedChanged);
            // 
            // lb_hour_limit_search
            // 
            this.lb_hour_limit_search.AutoSize = true;
            this.lb_hour_limit_search.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_hour_limit_search.ForeColor = System.Drawing.Color.Red;
            this.lb_hour_limit_search.Location = new System.Drawing.Point(1567, 17);
            this.lb_hour_limit_search.Name = "lb_hour_limit_search";
            this.lb_hour_limit_search.Size = new System.Drawing.Size(192, 42);
            this.lb_hour_limit_search.TabIndex = 11;
            this.lb_hour_limit_search.Text = "Search Hour Limit Hour\r\n[??]";
            this.lb_hour_limit_search.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ck_hour_chart_reason_ok_display
            // 
            this.ck_hour_chart_reason_ok_display.AutoSize = true;
            this.ck_hour_chart_reason_ok_display.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.ck_hour_chart_reason_ok_display.Location = new System.Drawing.Point(1062, 13);
            this.ck_hour_chart_reason_ok_display.Name = "ck_hour_chart_reason_ok_display";
            this.ck_hour_chart_reason_ok_display.Size = new System.Drawing.Size(191, 21);
            this.ck_hour_chart_reason_ok_display.TabIndex = 10;
            this.ck_hour_chart_reason_ok_display.Text = "Chart Reason \'OK\' Display";
            this.ck_hour_chart_reason_ok_display.UseVisualStyleBackColor = false;
            this.ck_hour_chart_reason_ok_display.UseWaitCursor = true;
            this.ck_hour_chart_reason_ok_display.CheckedChanged += new System.EventHandler(this.ck_hour_chart_reason_ok_display_CheckedChanged);
            // 
            // dt_hour_end
            // 
            this.dt_hour_end.CustomFormat = "yyyy-MM-dd HH";
            this.dt_hour_end.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dt_hour_end.Location = new System.Drawing.Point(42, 41);
            this.dt_hour_end.Name = "dt_hour_end";
            this.dt_hour_end.Size = new System.Drawing.Size(125, 25);
            this.dt_hour_end.TabIndex = 7;
            // 
            // lb_hour_end
            // 
            this.lb_hour_end.Location = new System.Drawing.Point(6, 45);
            this.lb_hour_end.Name = "lb_hour_end";
            this.lb_hour_end.Size = new System.Drawing.Size(37, 17);
            this.lb_hour_end.TabIndex = 6;
            this.lb_hour_end.Text = "End";
            this.lb_hour_end.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lb_hour_start
            // 
            this.lb_hour_start.Location = new System.Drawing.Point(6, 18);
            this.lb_hour_start.Name = "lb_hour_start";
            this.lb_hour_start.Size = new System.Drawing.Size(37, 17);
            this.lb_hour_start.TabIndex = 5;
            this.lb_hour_start.Text = "Start";
            this.lb_hour_start.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // dt_hour_start
            // 
            this.dt_hour_start.CustomFormat = "yyyy-MM-dd HH";
            this.dt_hour_start.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dt_hour_start.Location = new System.Drawing.Point(42, 14);
            this.dt_hour_start.Name = "dt_hour_start";
            this.dt_hour_start.Size = new System.Drawing.Size(125, 25);
            this.dt_hour_start.TabIndex = 4;
            // 
            // btn_hour_data_search
            // 
            this.btn_hour_data_search.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_hour_data_search.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_hour_data_search.ForeColor = System.Drawing.Color.White;
            this.btn_hour_data_search.Image = global::PRODUCTION_YIELD_MONITORING.Properties.Resources.accept_database_32;
            this.btn_hour_data_search.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_hour_data_search.Location = new System.Drawing.Point(488, 14);
            this.btn_hour_data_search.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_hour_data_search.Name = "btn_hour_data_search";
            this.btn_hour_data_search.Size = new System.Drawing.Size(112, 50);
            this.btn_hour_data_search.TabIndex = 3;
            this.btn_hour_data_search.Text = "DATA\r\nSEARCH";
            this.btn_hour_data_search.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_hour_data_search.UseVisualStyleBackColor = true;
            this.btn_hour_data_search.Click += new System.EventHandler(this.btn_hour_data_search_Click);
            // 
            // lb_hour_recipe
            // 
            this.lb_hour_recipe.Location = new System.Drawing.Point(224, 44);
            this.lb_hour_recipe.Name = "lb_hour_recipe";
            this.lb_hour_recipe.Size = new System.Drawing.Size(69, 17);
            this.lb_hour_recipe.TabIndex = 36;
            this.lb_hour_recipe.Text = "RECIPE";
            this.lb_hour_recipe.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lb_hour_recipe.Visible = false;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(165, 18);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(46, 17);
            this.label2.TabIndex = 46;
            this.label2.Text = ":00:00";
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label5.ForeColor = System.Drawing.Color.Red;
            this.label5.Location = new System.Drawing.Point(165, 45);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(46, 17);
            this.label5.TabIndex = 47;
            this.label5.Text = ":59:59";
            // 
            // page_barcode
            // 
            this.page_barcode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.page_barcode.Controls.Add(this.grid_barcode_search_result);
            this.page_barcode.Controls.Add(this.grid_barcode_data);
            this.page_barcode.Controls.Add(this.gb_barcode);
            this.page_barcode.Location = new System.Drawing.Point(4, 34);
            this.page_barcode.Name = "page_barcode";
            this.page_barcode.Size = new System.Drawing.Size(1785, 965);
            this.page_barcode.TabIndex = 2;
            this.page_barcode.Text = "Search - CELL ID";
            // 
            // grid_barcode_search_result
            // 
            this.grid_barcode_search_result._Config_File_Link = "";
            this.grid_barcode_search_result._Config_File_Open = false;
            this.grid_barcode_search_result._Count_Col = 4;
            this.grid_barcode_search_result._Count_Row = 1;
            this.grid_barcode_search_result._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_barcode_search_result._Design")));
            this.grid_barcode_search_result._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid_barcode_search_result._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid_barcode_search_result._Drag_Box_Show = false;
            this.grid_barcode_search_result._Error_MessageBox_Show = false;
            this.grid_barcode_search_result._Fixed_Cols = 0;
            this.grid_barcode_search_result._Fixed_Rows = 1;
            this.grid_barcode_search_result._Scroll_Horizontal = false;
            this.grid_barcode_search_result._Scroll_Vertical = false;
            this.grid_barcode_search_result._Selection_Mode = SourceGrid2.GridSelectionMode.Row;
            this.grid_barcode_search_result.AutoSizeMinHeight = 10;
            this.grid_barcode_search_result.AutoSizeMinWidth = 10;
            this.grid_barcode_search_result.AutoStretchColumnsToFitWidth = false;
            this.grid_barcode_search_result.AutoStretchRowsToFitHeight = false;
            this.grid_barcode_search_result.BackColor = System.Drawing.Color.White;
            this.grid_barcode_search_result.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid_barcode_search_result.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid_barcode_search_result.CustomSort = false;
            this.grid_barcode_search_result.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid_barcode_search_result.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid_barcode_search_result.GridToolTipActive = true;
            this.grid_barcode_search_result.Location = new System.Drawing.Point(6, 72);
            this.grid_barcode_search_result.Name = "grid_barcode_search_result";
            this.grid_barcode_search_result.Size = new System.Drawing.Size(402, 83);
            this.grid_barcode_search_result.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid_barcode_search_result.TabIndex = 8;
            this.grid_barcode_search_result._grid_event_double_click += new EF.Controls.DELEGATE_GRID_DOUBLE_CLICK(this.grid_barcode_search_result__grid_event_double_click);
            // 
            // grid_barcode_data
            // 
            this.grid_barcode_data._Config_File_Link = "";
            this.grid_barcode_data._Config_File_Open = false;
            this.grid_barcode_data._Count_Col = 2;
            this.grid_barcode_data._Count_Row = 1;
            this.grid_barcode_data._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_barcode_data._Design")));
            this.grid_barcode_data._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid_barcode_data._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid_barcode_data._Drag_Box_Show = false;
            this.grid_barcode_data._Error_MessageBox_Show = false;
            this.grid_barcode_data._Fixed_Cols = 0;
            this.grid_barcode_data._Fixed_Rows = 1;
            this.grid_barcode_data._Scroll_Horizontal = false;
            this.grid_barcode_data._Scroll_Vertical = false;
            this.grid_barcode_data._Selection_Mode = SourceGrid2.GridSelectionMode.Cell;
            this.grid_barcode_data.AutoSizeMinHeight = 10;
            this.grid_barcode_data.AutoSizeMinWidth = 10;
            this.grid_barcode_data.AutoStretchColumnsToFitWidth = false;
            this.grid_barcode_data.AutoStretchRowsToFitHeight = false;
            this.grid_barcode_data.BackColor = System.Drawing.Color.White;
            this.grid_barcode_data.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid_barcode_data.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid_barcode_data.CustomSort = false;
            this.grid_barcode_data.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid_barcode_data.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid_barcode_data.GridToolTipActive = true;
            this.grid_barcode_data.Location = new System.Drawing.Point(4, 176);
            this.grid_barcode_data.Name = "grid_barcode_data";
            this.grid_barcode_data.Size = new System.Drawing.Size(402, 845);
            this.grid_barcode_data.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid_barcode_data.TabIndex = 6;
            // 
            // gb_barcode
            // 
            this.gb_barcode.Controls.Add(this.lb_barcode_error);
            this.gb_barcode.Controls.Add(this.rdo_barcode_export_excel);
            this.gb_barcode.Controls.Add(this.rdo_barcode_export_csv);
            this.gb_barcode.Controls.Add(this.btn_barcode_export);
            this.gb_barcode.Controls.Add(this.btn_barcode_data_search);
            this.gb_barcode.Controls.Add(this.txt_barcode_data);
            this.gb_barcode.Controls.Add(this.lb_barcode_reader);
            this.gb_barcode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.gb_barcode.ForeColor = System.Drawing.Color.White;
            this.gb_barcode.Location = new System.Drawing.Point(3, -5);
            this.gb_barcode.Name = "gb_barcode";
            this.gb_barcode.Size = new System.Drawing.Size(1770, 71);
            this.gb_barcode.TabIndex = 5;
            this.gb_barcode.TabStop = false;
            // 
            // lb_barcode_error
            // 
            this.lb_barcode_error.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_barcode_error.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(64)))), ((int)(((byte)(9)))));
            this.lb_barcode_error.Image = global::PRODUCTION_YIELD_MONITORING.Properties.Resources.error_4_24;
            this.lb_barcode_error.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb_barcode_error.Location = new System.Drawing.Point(297, 14);
            this.lb_barcode_error.Name = "lb_barcode_error";
            this.lb_barcode_error.Size = new System.Drawing.Size(413, 50);
            this.lb_barcode_error.TabIndex = 21;
            this.lb_barcode_error.Text = "     Error Message";
            this.lb_barcode_error.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb_barcode_error.Visible = false;
            // 
            // rdo_barcode_export_excel
            // 
            this.rdo_barcode_export_excel.AutoSize = true;
            this.rdo_barcode_export_excel.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.rdo_barcode_export_excel.Location = new System.Drawing.Point(853, 43);
            this.rdo_barcode_export_excel.Name = "rdo_barcode_export_excel";
            this.rdo_barcode_export_excel.Size = new System.Drawing.Size(102, 21);
            this.rdo_barcode_export_excel.TabIndex = 20;
            this.rdo_barcode_export_excel.Text = "Export Excel";
            this.rdo_barcode_export_excel.UseVisualStyleBackColor = true;
            // 
            // rdo_barcode_export_csv
            // 
            this.rdo_barcode_export_csv.AutoSize = true;
            this.rdo_barcode_export_csv.Checked = true;
            this.rdo_barcode_export_csv.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.rdo_barcode_export_csv.Location = new System.Drawing.Point(853, 16);
            this.rdo_barcode_export_csv.Name = "rdo_barcode_export_csv";
            this.rdo_barcode_export_csv.Size = new System.Drawing.Size(95, 21);
            this.rdo_barcode_export_csv.TabIndex = 19;
            this.rdo_barcode_export_csv.TabStop = true;
            this.rdo_barcode_export_csv.Text = "Export CSV";
            this.rdo_barcode_export_csv.UseVisualStyleBackColor = true;
            // 
            // btn_barcode_export
            // 
            this.btn_barcode_export.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_barcode_export.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_barcode_export.ForeColor = System.Drawing.Color.White;
            this.btn_barcode_export.Image = global::PRODUCTION_YIELD_MONITORING.Properties.Resources.document_2_32;
            this.btn_barcode_export.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_barcode_export.Location = new System.Drawing.Point(734, 14);
            this.btn_barcode_export.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_barcode_export.Name = "btn_barcode_export";
            this.btn_barcode_export.Size = new System.Drawing.Size(112, 50);
            this.btn_barcode_export.TabIndex = 18;
            this.btn_barcode_export.Text = "EXPORT";
            this.btn_barcode_export.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_barcode_export.UseVisualStyleBackColor = true;
            this.btn_barcode_export.Click += new System.EventHandler(this.btn_barcode_export_Click);
            // 
            // btn_barcode_data_search
            // 
            this.btn_barcode_data_search.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_barcode_data_search.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_barcode_data_search.ForeColor = System.Drawing.Color.White;
            this.btn_barcode_data_search.Image = global::PRODUCTION_YIELD_MONITORING.Properties.Resources.accept_database_32;
            this.btn_barcode_data_search.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_barcode_data_search.Location = new System.Drawing.Point(182, 14);
            this.btn_barcode_data_search.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_barcode_data_search.Name = "btn_barcode_data_search";
            this.btn_barcode_data_search.Size = new System.Drawing.Size(112, 50);
            this.btn_barcode_data_search.TabIndex = 5;
            this.btn_barcode_data_search.Text = "DATA\r\nSEARCH";
            this.btn_barcode_data_search.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_barcode_data_search.UseVisualStyleBackColor = true;
            this.btn_barcode_data_search.Click += new System.EventHandler(this.btn_barcode_data_search_Click);
            // 
            // txt_barcode_data
            // 
            this.txt_barcode_data.Location = new System.Drawing.Point(9, 40);
            this.txt_barcode_data.Name = "txt_barcode_data";
            this.txt_barcode_data.Size = new System.Drawing.Size(170, 25);
            this.txt_barcode_data.TabIndex = 4;
            this.txt_barcode_data.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lb_barcode_reader
            // 
            this.lb_barcode_reader.Location = new System.Drawing.Point(6, 19);
            this.lb_barcode_reader.Name = "lb_barcode_reader";
            this.lb_barcode_reader.Size = new System.Drawing.Size(170, 17);
            this.lb_barcode_reader.TabIndex = 3;
            this.lb_barcode_reader.Text = "CELL ID";
            this.lb_barcode_reader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // page_date
            // 
            this.page_date.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.page_date.Controls.Add(this.grid_date_date);
            this.page_date.Controls.Add(this.lb_date_reason);
            this.page_date.Controls.Add(this.cv_date_reason);
            this.page_date.Controls.Add(this.lb_date_date);
            this.page_date.Controls.Add(this.cv_date_date);
            this.page_date.Controls.Add(this.gb_date);
            this.page_date.Controls.Add(this.lb_date_eqp);
            this.page_date.Controls.Add(this.grid_date_reason);
            this.page_date.Controls.Add(this.cv_date_eqp);
            this.page_date.Controls.Add(this.grid_date_eqp);
            this.page_date.Location = new System.Drawing.Point(4, 34);
            this.page_date.Name = "page_date";
            this.page_date.Size = new System.Drawing.Size(1785, 965);
            this.page_date.TabIndex = 3;
            this.page_date.Text = "Search - Date";
            // 
            // grid_date_date
            // 
            this.grid_date_date._Config_File_Link = "";
            this.grid_date_date._Config_File_Open = false;
            this.grid_date_date._Count_Col = 5;
            this.grid_date_date._Count_Row = 1;
            this.grid_date_date._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_date_date._Design")));
            this.grid_date_date._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid_date_date._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid_date_date._Drag_Box_Show = false;
            this.grid_date_date._Error_MessageBox_Show = false;
            this.grid_date_date._Fixed_Cols = 0;
            this.grid_date_date._Fixed_Rows = 1;
            this.grid_date_date._Scroll_Horizontal = false;
            this.grid_date_date._Scroll_Vertical = false;
            this.grid_date_date._Selection_Mode = SourceGrid2.GridSelectionMode.Row;
            this.grid_date_date.AutoSizeMinHeight = 10;
            this.grid_date_date.AutoSizeMinWidth = 10;
            this.grid_date_date.AutoStretchColumnsToFitWidth = false;
            this.grid_date_date.AutoStretchRowsToFitHeight = false;
            this.grid_date_date.BackColor = System.Drawing.Color.White;
            this.grid_date_date.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid_date_date.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid_date_date.CustomSort = false;
            this.grid_date_date.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid_date_date.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid_date_date.GridToolTipActive = true;
            this.grid_date_date.Location = new System.Drawing.Point(334, 79);
            this.grid_date_date.Name = "grid_date_date";
            this.grid_date_date.Size = new System.Drawing.Size(342, 868);
            this.grid_date_date.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid_date_date.TabIndex = 26;
            this.grid_date_date._grid_event_click += new EF.Controls.DELEGATE_GRID_CLICK(this.grid_date_date__grid_event_click);
            // 
            // lb_date_reason
            // 
            this.lb_date_reason.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_date_reason.ForeColor = System.Drawing.Color.White;
            this.lb_date_reason.Location = new System.Drawing.Point(678, 937);
            this.lb_date_reason.Name = "lb_date_reason";
            this.lb_date_reason.Size = new System.Drawing.Size(1098, 16);
            this.lb_date_reason.TabIndex = 24;
            this.lb_date_reason.Text = "Reason [???]";
            this.lb_date_reason.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cv_date_reason
            // 
            this.cv_date_reason.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cv_date_reason.Location = new System.Drawing.Point(677, 754);
            this.cv_date_reason.Name = "cv_date_reason";
            this.cv_date_reason.Size = new System.Drawing.Size(1100, 202);
            this.cv_date_reason.TabIndex = 23;
            this.cv_date_reason.TabStop = false;
            // 
            // lb_date_date
            // 
            this.lb_date_date.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_date_date.ForeColor = System.Drawing.Color.White;
            this.lb_date_date.Location = new System.Drawing.Point(678, 668);
            this.lb_date_date.Name = "lb_date_date";
            this.lb_date_date.Size = new System.Drawing.Size(1098, 16);
            this.lb_date_date.TabIndex = 22;
            this.lb_date_date.Text = "Yield By Date";
            this.lb_date_date.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cv_date_date
            // 
            this.cv_date_date.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cv_date_date.Location = new System.Drawing.Point(677, 485);
            this.cv_date_date.Name = "cv_date_date";
            this.cv_date_date.Size = new System.Drawing.Size(1100, 202);
            this.cv_date_date.TabIndex = 21;
            this.cv_date_date.TabStop = false;
            // 
            // gb_date
            // 
            this.gb_date.Controls.Add(this.cb_date_search_day);
            this.gb_date.Controls.Add(this.lb_date_search_day);
            this.gb_date.Controls.Add(this.ck_date_chart_reason_not_define_exclude);
            this.gb_date.Controls.Add(this.cb_date_recipe);
            this.gb_date.Controls.Add(this.txt_date_lotid);
            this.gb_date.Controls.Add(this.lb_date_lotid);
            this.gb_date.Controls.Add(this.ck_date_chart_reason_all_display);
            this.gb_date.Controls.Add(this.lb_date_error);
            this.gb_date.Controls.Add(this.panel1);
            this.gb_date.Controls.Add(this.btn_date_export);
            this.gb_date.Controls.Add(this.rdo_date_chart_type_line);
            this.gb_date.Controls.Add(this.rdo_date_chart_type_bar);
            this.gb_date.Controls.Add(this.lb_date_limit_search);
            this.gb_date.Controls.Add(this.ck_date_chart_reason_ok_display);
            this.gb_date.Controls.Add(this.lb_date_start);
            this.gb_date.Controls.Add(this.dt_date_start);
            this.gb_date.Controls.Add(this.btn_date_data_search);
            this.gb_date.Controls.Add(this.lb_date_recipe);
            this.gb_date.Controls.Add(this.label1);
            this.gb_date.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.gb_date.ForeColor = System.Drawing.Color.White;
            this.gb_date.Location = new System.Drawing.Point(3, -5);
            this.gb_date.Name = "gb_date";
            this.gb_date.Size = new System.Drawing.Size(1770, 71);
            this.gb_date.TabIndex = 13;
            this.gb_date.TabStop = false;
            // 
            // cb_date_search_day
            // 
            this.cb_date_search_day.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_date_search_day.FormattingEnabled = true;
            this.cb_date_search_day.Location = new System.Drawing.Point(105, 41);
            this.cb_date_search_day.Name = "cb_date_search_day";
            this.cb_date_search_day.Size = new System.Drawing.Size(59, 25);
            this.cb_date_search_day.TabIndex = 42;
            // 
            // lb_date_search_day
            // 
            this.lb_date_search_day.Location = new System.Drawing.Point(3, 45);
            this.lb_date_search_day.Name = "lb_date_search_day";
            this.lb_date_search_day.Size = new System.Drawing.Size(105, 17);
            this.lb_date_search_day.TabIndex = 41;
            this.lb_date_search_day.Text = "Search Day";
            this.lb_date_search_day.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // ck_date_chart_reason_not_define_exclude
            // 
            this.ck_date_chart_reason_not_define_exclude.AutoSize = true;
            this.ck_date_chart_reason_not_define_exclude.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.ck_date_chart_reason_not_define_exclude.Location = new System.Drawing.Point(1062, 47);
            this.ck_date_chart_reason_not_define_exclude.Name = "ck_date_chart_reason_not_define_exclude";
            this.ck_date_chart_reason_not_define_exclude.Size = new System.Drawing.Size(243, 21);
            this.ck_date_chart_reason_not_define_exclude.TabIndex = 39;
            this.ck_date_chart_reason_not_define_exclude.Text = "Chart Reason \'Not Define\' Exclude";
            this.ck_date_chart_reason_not_define_exclude.UseVisualStyleBackColor = false;
            this.ck_date_chart_reason_not_define_exclude.UseWaitCursor = true;
            this.ck_date_chart_reason_not_define_exclude.CheckedChanged += new System.EventHandler(this.ck_date_chart_reason_ok_display_CheckedChanged);
            // 
            // cb_date_recipe
            // 
            this.cb_date_recipe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_date_recipe.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cb_date_recipe.FormattingEnabled = true;
            this.cb_date_recipe.Items.AddRange(new object[] {
            "NOT USE",
            "1",
            "2",
            "3",
            "4"});
            this.cb_date_recipe.Location = new System.Drawing.Point(293, 41);
            this.cb_date_recipe.Name = "cb_date_recipe";
            this.cb_date_recipe.Size = new System.Drawing.Size(134, 25);
            this.cb_date_recipe.TabIndex = 38;
            this.cb_date_recipe.Visible = false;
            // 
            // txt_date_lotid
            // 
            this.txt_date_lotid.Location = new System.Drawing.Point(293, 14);
            this.txt_date_lotid.Name = "txt_date_lotid";
            this.txt_date_lotid.Size = new System.Drawing.Size(134, 25);
            this.txt_date_lotid.TabIndex = 30;
            this.txt_date_lotid.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_date_lotid.Visible = false;
            // 
            // lb_date_lotid
            // 
            this.lb_date_lotid.Location = new System.Drawing.Point(225, 17);
            this.lb_date_lotid.Name = "lb_date_lotid";
            this.lb_date_lotid.Size = new System.Drawing.Size(69, 17);
            this.lb_date_lotid.TabIndex = 29;
            this.lb_date_lotid.Text = "LOTID";
            this.lb_date_lotid.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lb_date_lotid.Visible = false;
            // 
            // ck_date_chart_reason_all_display
            // 
            this.ck_date_chart_reason_all_display.AutoSize = true;
            this.ck_date_chart_reason_all_display.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.ck_date_chart_reason_all_display.Location = new System.Drawing.Point(1062, 30);
            this.ck_date_chart_reason_all_display.Name = "ck_date_chart_reason_all_display";
            this.ck_date_chart_reason_all_display.Size = new System.Drawing.Size(182, 21);
            this.ck_date_chart_reason_all_display.TabIndex = 27;
            this.ck_date_chart_reason_all_display.Text = "Chart Reason All Display";
            this.ck_date_chart_reason_all_display.UseVisualStyleBackColor = false;
            this.ck_date_chart_reason_all_display.UseWaitCursor = true;
            this.ck_date_chart_reason_all_display.CheckedChanged += new System.EventHandler(this.ck_date_chart_reason_ok_display_CheckedChanged);
            // 
            // lb_date_error
            // 
            this.lb_date_error.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_date_error.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(64)))), ((int)(((byte)(9)))));
            this.lb_date_error.Image = global::PRODUCTION_YIELD_MONITORING.Properties.Resources.error_4_24;
            this.lb_date_error.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb_date_error.Location = new System.Drawing.Point(581, 14);
            this.lb_date_error.Name = "lb_date_error";
            this.lb_date_error.Size = new System.Drawing.Size(242, 50);
            this.lb_date_error.TabIndex = 26;
            this.lb_date_error.Text = "     Error Message";
            this.lb_date_error.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb_date_error.Visible = false;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.rdo_date_export_excel);
            this.panel1.Controls.Add(this.rdo_date_export_csv);
            this.panel1.Location = new System.Drawing.Point(942, 10);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(121, 58);
            this.panel1.TabIndex = 23;
            // 
            // rdo_date_export_excel
            // 
            this.rdo_date_export_excel.AutoSize = true;
            this.rdo_date_export_excel.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.rdo_date_export_excel.Location = new System.Drawing.Point(3, 33);
            this.rdo_date_export_excel.Name = "rdo_date_export_excel";
            this.rdo_date_export_excel.Size = new System.Drawing.Size(102, 21);
            this.rdo_date_export_excel.TabIndex = 22;
            this.rdo_date_export_excel.Text = "Export Excel";
            this.rdo_date_export_excel.UseVisualStyleBackColor = true;
            // 
            // rdo_date_export_csv
            // 
            this.rdo_date_export_csv.AutoSize = true;
            this.rdo_date_export_csv.Checked = true;
            this.rdo_date_export_csv.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.rdo_date_export_csv.Location = new System.Drawing.Point(3, 6);
            this.rdo_date_export_csv.Name = "rdo_date_export_csv";
            this.rdo_date_export_csv.Size = new System.Drawing.Size(95, 21);
            this.rdo_date_export_csv.TabIndex = 21;
            this.rdo_date_export_csv.TabStop = true;
            this.rdo_date_export_csv.Text = "Export CSV";
            this.rdo_date_export_csv.UseVisualStyleBackColor = true;
            // 
            // btn_date_export
            // 
            this.btn_date_export.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_date_export.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_date_export.ForeColor = System.Drawing.Color.White;
            this.btn_date_export.Image = global::PRODUCTION_YIELD_MONITORING.Properties.Resources.document_2_32;
            this.btn_date_export.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_date_export.Location = new System.Drawing.Point(826, 14);
            this.btn_date_export.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_date_export.Name = "btn_date_export";
            this.btn_date_export.Size = new System.Drawing.Size(112, 50);
            this.btn_date_export.TabIndex = 17;
            this.btn_date_export.Text = "EXPORT";
            this.btn_date_export.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_date_export.UseVisualStyleBackColor = true;
            this.btn_date_export.Click += new System.EventHandler(this.btn_date_export_Click);
            // 
            // rdo_date_chart_type_line
            // 
            this.rdo_date_chart_type_line.AutoSize = true;
            this.rdo_date_chart_type_line.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.rdo_date_chart_type_line.Location = new System.Drawing.Point(1336, 43);
            this.rdo_date_chart_type_line.Name = "rdo_date_chart_type_line";
            this.rdo_date_chart_type_line.Size = new System.Drawing.Size(248, 21);
            this.rdo_date_chart_type_line.TabIndex = 13;
            this.rdo_date_chart_type_line.Text = "\'Yeild By Date\'  - Chart Type - Line";
            this.rdo_date_chart_type_line.UseVisualStyleBackColor = true;
            // 
            // rdo_date_chart_type_bar
            // 
            this.rdo_date_chart_type_bar.AutoSize = true;
            this.rdo_date_chart_type_bar.Checked = true;
            this.rdo_date_chart_type_bar.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.rdo_date_chart_type_bar.Location = new System.Drawing.Point(1336, 16);
            this.rdo_date_chart_type_bar.Name = "rdo_date_chart_type_bar";
            this.rdo_date_chart_type_bar.Size = new System.Drawing.Size(242, 21);
            this.rdo_date_chart_type_bar.TabIndex = 12;
            this.rdo_date_chart_type_bar.TabStop = true;
            this.rdo_date_chart_type_bar.Text = "\'Yeild By Date\'  - Chart Type - Bar";
            this.rdo_date_chart_type_bar.UseVisualStyleBackColor = true;
            this.rdo_date_chart_type_bar.CheckedChanged += new System.EventHandler(this.rdo_date_chart_type_bar_CheckedChanged);
            // 
            // lb_date_limit_search
            // 
            this.lb_date_limit_search.AutoSize = true;
            this.lb_date_limit_search.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_date_limit_search.ForeColor = System.Drawing.Color.Red;
            this.lb_date_limit_search.Location = new System.Drawing.Point(1577, 17);
            this.lb_date_limit_search.Name = "lb_date_limit_search";
            this.lb_date_limit_search.Size = new System.Drawing.Size(182, 42);
            this.lb_date_limit_search.TabIndex = 10;
            this.lb_date_limit_search.Text = "Search Date Limit Day\r\n[??]";
            this.lb_date_limit_search.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ck_date_chart_reason_ok_display
            // 
            this.ck_date_chart_reason_ok_display.AutoSize = true;
            this.ck_date_chart_reason_ok_display.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.ck_date_chart_reason_ok_display.Location = new System.Drawing.Point(1062, 13);
            this.ck_date_chart_reason_ok_display.Name = "ck_date_chart_reason_ok_display";
            this.ck_date_chart_reason_ok_display.Size = new System.Drawing.Size(191, 21);
            this.ck_date_chart_reason_ok_display.TabIndex = 9;
            this.ck_date_chart_reason_ok_display.Text = "Chart Reason \'OK\' Display";
            this.ck_date_chart_reason_ok_display.UseVisualStyleBackColor = false;
            this.ck_date_chart_reason_ok_display.UseWaitCursor = true;
            this.ck_date_chart_reason_ok_display.CheckedChanged += new System.EventHandler(this.ck_date_chart_reason_ok_display_CheckedChanged);
            // 
            // lb_date_start
            // 
            this.lb_date_start.Location = new System.Drawing.Point(6, 18);
            this.lb_date_start.Name = "lb_date_start";
            this.lb_date_start.Size = new System.Drawing.Size(37, 17);
            this.lb_date_start.TabIndex = 5;
            this.lb_date_start.Text = "Start";
            this.lb_date_start.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // dt_date_start
            // 
            this.dt_date_start.CustomFormat = "yyyy-MM-dd HH";
            this.dt_date_start.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dt_date_start.Location = new System.Drawing.Point(42, 14);
            this.dt_date_start.Name = "dt_date_start";
            this.dt_date_start.Size = new System.Drawing.Size(122, 25);
            this.dt_date_start.TabIndex = 4;
            // 
            // btn_date_data_search
            // 
            this.btn_date_data_search.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_date_data_search.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_date_data_search.ForeColor = System.Drawing.Color.White;
            this.btn_date_data_search.Image = global::PRODUCTION_YIELD_MONITORING.Properties.Resources.accept_database_32;
            this.btn_date_data_search.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_date_data_search.Location = new System.Drawing.Point(466, 14);
            this.btn_date_data_search.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_date_data_search.Name = "btn_date_data_search";
            this.btn_date_data_search.Size = new System.Drawing.Size(112, 50);
            this.btn_date_data_search.TabIndex = 3;
            this.btn_date_data_search.Text = "DATA\r\nSEARCH";
            this.btn_date_data_search.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_date_data_search.UseVisualStyleBackColor = true;
            this.btn_date_data_search.Click += new System.EventHandler(this.btn_date_data_search_Click);
            // 
            // lb_date_recipe
            // 
            this.lb_date_recipe.Location = new System.Drawing.Point(225, 44);
            this.lb_date_recipe.Name = "lb_date_recipe";
            this.lb_date_recipe.Size = new System.Drawing.Size(69, 17);
            this.lb_date_recipe.TabIndex = 32;
            this.lb_date_recipe.Text = "RECIPE";
            this.lb_date_recipe.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lb_date_recipe.Visible = false;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(162, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(46, 17);
            this.label1.TabIndex = 46;
            this.label1.Text = ":00:00";
            // 
            // lb_date_eqp
            // 
            this.lb_date_eqp.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_date_eqp.ForeColor = System.Drawing.Color.White;
            this.lb_date_eqp.Location = new System.Drawing.Point(678, 437);
            this.lb_date_eqp.Name = "lb_date_eqp";
            this.lb_date_eqp.Size = new System.Drawing.Size(1098, 16);
            this.lb_date_eqp.TabIndex = 17;
            this.lb_date_eqp.Text = "Yield By Equipment";
            this.lb_date_eqp.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grid_date_reason
            // 
            this.grid_date_reason._Config_File_Link = "";
            this.grid_date_reason._Config_File_Open = false;
            this.grid_date_reason._Count_Col = 1;
            this.grid_date_reason._Count_Row = 6;
            this.grid_date_reason._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_date_reason._Design")));
            this.grid_date_reason._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid_date_reason._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid_date_reason._Drag_Box_Show = false;
            this.grid_date_reason._Error_MessageBox_Show = false;
            this.grid_date_reason._Fixed_Cols = 1;
            this.grid_date_reason._Fixed_Rows = 1;
            this.grid_date_reason._Scroll_Horizontal = false;
            this.grid_date_reason._Scroll_Vertical = false;
            this.grid_date_reason._Selection_Mode = SourceGrid2.GridSelectionMode.Row;
            this.grid_date_reason.AutoSizeMinHeight = 10;
            this.grid_date_reason.AutoSizeMinWidth = 10;
            this.grid_date_reason.AutoStretchColumnsToFitWidth = false;
            this.grid_date_reason.AutoStretchRowsToFitHeight = false;
            this.grid_date_reason.BackColor = System.Drawing.Color.White;
            this.grid_date_reason.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid_date_reason.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid_date_reason.CustomSort = false;
            this.grid_date_reason.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid_date_reason.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid_date_reason.GridToolTipActive = true;
            this.grid_date_reason.Location = new System.Drawing.Point(678, 79);
            this.grid_date_reason.Name = "grid_date_reason";
            this.grid_date_reason.Size = new System.Drawing.Size(1098, 152);
            this.grid_date_reason.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid_date_reason.TabIndex = 14;
            this.grid_date_reason._grid_event_click += new EF.Controls.DELEGATE_GRID_CLICK(this.grid_date_reason__grid_event_click);
            this.grid_date_reason._grid_event_double_click += new EF.Controls.DELEGATE_GRID_DOUBLE_CLICK(this.grid_date_reason__grid_event_double_click);
            // 
            // cv_date_eqp
            // 
            this.cv_date_eqp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cv_date_eqp.Location = new System.Drawing.Point(677, 253);
            this.cv_date_eqp.Name = "cv_date_eqp";
            this.cv_date_eqp.Size = new System.Drawing.Size(1100, 202);
            this.cv_date_eqp.TabIndex = 15;
            this.cv_date_eqp.TabStop = false;
            // 
            // grid_date_eqp
            // 
            this.grid_date_eqp._Config_File_Link = "";
            this.grid_date_eqp._Config_File_Open = false;
            this.grid_date_eqp._Count_Col = 5;
            this.grid_date_eqp._Count_Row = 1;
            this.grid_date_eqp._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_date_eqp._Design")));
            this.grid_date_eqp._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid_date_eqp._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid_date_eqp._Drag_Box_Show = false;
            this.grid_date_eqp._Error_MessageBox_Show = false;
            this.grid_date_eqp._Fixed_Cols = 0;
            this.grid_date_eqp._Fixed_Rows = 1;
            this.grid_date_eqp._Scroll_Horizontal = false;
            this.grid_date_eqp._Scroll_Vertical = false;
            this.grid_date_eqp._Selection_Mode = SourceGrid2.GridSelectionMode.Row;
            this.grid_date_eqp.AutoSizeMinHeight = 10;
            this.grid_date_eqp.AutoSizeMinWidth = 10;
            this.grid_date_eqp.AutoStretchColumnsToFitWidth = false;
            this.grid_date_eqp.AutoStretchRowsToFitHeight = false;
            this.grid_date_eqp.BackColor = System.Drawing.Color.White;
            this.grid_date_eqp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid_date_eqp.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid_date_eqp.CustomSort = false;
            this.grid_date_eqp.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid_date_eqp.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid_date_eqp.GridToolTipActive = true;
            this.grid_date_eqp.Location = new System.Drawing.Point(5, 79);
            this.grid_date_eqp.Name = "grid_date_eqp";
            this.grid_date_eqp.Size = new System.Drawing.Size(327, 868);
            this.grid_date_eqp.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid_date_eqp.TabIndex = 25;
            this.grid_date_eqp._grid_event_click += new EF.Controls.DELEGATE_GRID_CLICK(this.grid_date_eqp__grid_event_click);
            // 
            // page_time
            // 
            this.page_time.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.page_time.Controls.Add(this.lb_time_reason);
            this.page_time.Controls.Add(this.cv_time_reason);
            this.page_time.Controls.Add(this.lb_time_eqp);
            this.page_time.Controls.Add(this.grid_time_reason);
            this.page_time.Controls.Add(this.cv_time_eqp);
            this.page_time.Controls.Add(this.grid_time_eqp);
            this.page_time.Controls.Add(this.gb_time);
            this.page_time.Location = new System.Drawing.Point(4, 34);
            this.page_time.Name = "page_time";
            this.page_time.Size = new System.Drawing.Size(1785, 965);
            this.page_time.TabIndex = 4;
            this.page_time.Text = "Search - Time";
            // 
            // lb_time_reason
            // 
            this.lb_time_reason.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_time_reason.ForeColor = System.Drawing.Color.White;
            this.lb_time_reason.Location = new System.Drawing.Point(355, 839);
            this.lb_time_reason.Name = "lb_time_reason";
            this.lb_time_reason.Size = new System.Drawing.Size(1123, 17);
            this.lb_time_reason.TabIndex = 43;
            this.lb_time_reason.Text = "Reason [???]";
            this.lb_time_reason.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cv_time_reason
            // 
            this.cv_time_reason.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cv_time_reason.Location = new System.Drawing.Point(354, 593);
            this.cv_time_reason.Name = "cv_time_reason";
            this.cv_time_reason.Size = new System.Drawing.Size(1125, 267);
            this.cv_time_reason.TabIndex = 42;
            this.cv_time_reason.TabStop = false;
            this.cv_time_reason.Tag = "";
            // 
            // lb_time_eqp
            // 
            this.lb_time_eqp.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_time_eqp.ForeColor = System.Drawing.Color.White;
            this.lb_time_eqp.Location = new System.Drawing.Point(355, 525);
            this.lb_time_eqp.Name = "lb_time_eqp";
            this.lb_time_eqp.Size = new System.Drawing.Size(1123, 17);
            this.lb_time_eqp.TabIndex = 39;
            this.lb_time_eqp.Text = "Yield By Equipment";
            this.lb_time_eqp.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grid_time_reason
            // 
            this.grid_time_reason._Config_File_Link = "";
            this.grid_time_reason._Config_File_Open = false;
            this.grid_time_reason._Count_Col = 1;
            this.grid_time_reason._Count_Row = 6;
            this.grid_time_reason._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_time_reason._Design")));
            this.grid_time_reason._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid_time_reason._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid_time_reason._Drag_Box_Show = false;
            this.grid_time_reason._Error_MessageBox_Show = false;
            this.grid_time_reason._Fixed_Cols = 1;
            this.grid_time_reason._Fixed_Rows = 1;
            this.grid_time_reason._Scroll_Horizontal = false;
            this.grid_time_reason._Scroll_Vertical = false;
            this.grid_time_reason._Selection_Mode = SourceGrid2.GridSelectionMode.Row;
            this.grid_time_reason.AutoSizeMinHeight = 10;
            this.grid_time_reason.AutoSizeMinWidth = 10;
            this.grid_time_reason.AutoStretchColumnsToFitWidth = false;
            this.grid_time_reason.AutoStretchRowsToFitHeight = false;
            this.grid_time_reason.BackColor = System.Drawing.Color.White;
            this.grid_time_reason.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid_time_reason.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid_time_reason.CustomSort = false;
            this.grid_time_reason.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid_time_reason.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid_time_reason.GridToolTipActive = true;
            this.grid_time_reason.Location = new System.Drawing.Point(354, 79);
            this.grid_time_reason.Name = "grid_time_reason";
            this.grid_time_reason.Size = new System.Drawing.Size(1124, 152);
            this.grid_time_reason.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid_time_reason.TabIndex = 37;
            this.grid_time_reason._grid_event_click += new EF.Controls.DELEGATE_GRID_CLICK(this.grid_time_reason__grid_event_click);
            this.grid_time_reason._grid_event_double_click += new EF.Controls.DELEGATE_GRID_DOUBLE_CLICK(this.grid_time_reason__grid_event_double_click);
            // 
            // cv_time_eqp
            // 
            this.cv_time_eqp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cv_time_eqp.Location = new System.Drawing.Point(354, 279);
            this.cv_time_eqp.Name = "cv_time_eqp";
            this.cv_time_eqp.Size = new System.Drawing.Size(1125, 267);
            this.cv_time_eqp.TabIndex = 38;
            this.cv_time_eqp.TabStop = false;
            this.cv_time_eqp.Tag = "";
            // 
            // grid_time_eqp
            // 
            this.grid_time_eqp._Config_File_Link = "";
            this.grid_time_eqp._Config_File_Open = false;
            this.grid_time_eqp._Count_Col = 5;
            this.grid_time_eqp._Count_Row = 1;
            this.grid_time_eqp._Design = ((EF.Controls.xDefine.tsGRID_DESIGN)(resources.GetObject("grid_time_eqp._Design")));
            this.grid_time_eqp._Design_Popup_Type = EF.Controls.xDefine.teDESIGN_POPUP_TYPE.TOTAL;
            this.grid_time_eqp._Drag_Box_Color = System.Drawing.SystemColors.Control;
            this.grid_time_eqp._Drag_Box_Show = false;
            this.grid_time_eqp._Error_MessageBox_Show = false;
            this.grid_time_eqp._Fixed_Cols = 0;
            this.grid_time_eqp._Fixed_Rows = 1;
            this.grid_time_eqp._Scroll_Horizontal = false;
            this.grid_time_eqp._Scroll_Vertical = false;
            this.grid_time_eqp._Selection_Mode = SourceGrid2.GridSelectionMode.Row;
            this.grid_time_eqp.AutoSizeMinHeight = 10;
            this.grid_time_eqp.AutoSizeMinWidth = 10;
            this.grid_time_eqp.AutoStretchColumnsToFitWidth = false;
            this.grid_time_eqp.AutoStretchRowsToFitHeight = false;
            this.grid_time_eqp.BackColor = System.Drawing.Color.White;
            this.grid_time_eqp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid_time_eqp.ContextMenuStyle = SourceGrid2.ContextMenuStyle.None;
            this.grid_time_eqp.CustomSort = false;
            this.grid_time_eqp.FocusStyle = SourceGrid2.FocusStyle.None;
            this.grid_time_eqp.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.grid_time_eqp.GridToolTipActive = true;
            this.grid_time_eqp.Location = new System.Drawing.Point(5, 79);
            this.grid_time_eqp.Name = "grid_time_eqp";
            this.grid_time_eqp.Size = new System.Drawing.Size(327, 811);
            this.grid_time_eqp.SpecialKeys = ((SourceGrid2.GridSpecialKeys)(((((((((SourceGrid2.GridSpecialKeys.Ctrl_C | SourceGrid2.GridSpecialKeys.Ctrl_V) 
            | SourceGrid2.GridSpecialKeys.Ctrl_X) 
            | SourceGrid2.GridSpecialKeys.Delete) 
            | SourceGrid2.GridSpecialKeys.Arrows) 
            | SourceGrid2.GridSpecialKeys.Tab) 
            | SourceGrid2.GridSpecialKeys.PageDownUp) 
            | SourceGrid2.GridSpecialKeys.Enter) 
            | SourceGrid2.GridSpecialKeys.Escape)));
            this.grid_time_eqp.TabIndex = 44;
            this.grid_time_eqp._grid_event_click += new EF.Controls.DELEGATE_GRID_CLICK(this.grid_time_eqp__grid_event_click);
            // 
            // gb_time
            // 
            this.gb_time.Controls.Add(this.ck_time_chart_reason_not_define_exclude);
            this.gb_time.Controls.Add(this.cb_time_recipe);
            this.gb_time.Controls.Add(this.txt_time_lotid);
            this.gb_time.Controls.Add(this.ck_time_chart_reason_all_display);
            this.gb_time.Controls.Add(this.btn_time_export);
            this.gb_time.Controls.Add(this.lb_time_error);
            this.gb_time.Controls.Add(this.panel2);
            this.gb_time.Controls.Add(this.lb_time_limit_search);
            this.gb_time.Controls.Add(this.ck_time_chart_reason_ok_display);
            this.gb_time.Controls.Add(this.dt_time_end);
            this.gb_time.Controls.Add(this.dt_time_start);
            this.gb_time.Controls.Add(this.btn_time_data_search);
            this.gb_time.Controls.Add(this.lb_time_recipe);
            this.gb_time.Controls.Add(this.lb_time_lotid);
            this.gb_time.Controls.Add(this.lb_time_end);
            this.gb_time.Controls.Add(this.lb_time_start);
            this.gb_time.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.gb_time.ForeColor = System.Drawing.Color.White;
            this.gb_time.Location = new System.Drawing.Point(3, -5);
            this.gb_time.Name = "gb_time";
            this.gb_time.Size = new System.Drawing.Size(1770, 71);
            this.gb_time.TabIndex = 36;
            this.gb_time.TabStop = false;
            // 
            // ck_time_chart_reason_not_define_exclude
            // 
            this.ck_time_chart_reason_not_define_exclude.AutoSize = true;
            this.ck_time_chart_reason_not_define_exclude.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.ck_time_chart_reason_not_define_exclude.Location = new System.Drawing.Point(1062, 47);
            this.ck_time_chart_reason_not_define_exclude.Name = "ck_time_chart_reason_not_define_exclude";
            this.ck_time_chart_reason_not_define_exclude.Size = new System.Drawing.Size(243, 21);
            this.ck_time_chart_reason_not_define_exclude.TabIndex = 38;
            this.ck_time_chart_reason_not_define_exclude.Text = "Chart Reason \'Not Define\' Exclude";
            this.ck_time_chart_reason_not_define_exclude.UseVisualStyleBackColor = false;
            this.ck_time_chart_reason_not_define_exclude.UseWaitCursor = true;
            this.ck_time_chart_reason_not_define_exclude.CheckedChanged += new System.EventHandler(this.ck_time_chart_reason_ok_display_CheckedChanged);
            // 
            // cb_time_recipe
            // 
            this.cb_time_recipe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_time_recipe.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cb_time_recipe.FormattingEnabled = true;
            this.cb_time_recipe.Items.AddRange(new object[] {
            "NOT USE",
            "1",
            "2",
            "3",
            "4"});
            this.cb_time_recipe.Location = new System.Drawing.Point(266, 41);
            this.cb_time_recipe.Name = "cb_time_recipe";
            this.cb_time_recipe.Size = new System.Drawing.Size(134, 25);
            this.cb_time_recipe.TabIndex = 37;
            this.cb_time_recipe.Visible = false;
            // 
            // txt_time_lotid
            // 
            this.txt_time_lotid.Location = new System.Drawing.Point(266, 14);
            this.txt_time_lotid.Name = "txt_time_lotid";
            this.txt_time_lotid.Size = new System.Drawing.Size(134, 25);
            this.txt_time_lotid.TabIndex = 34;
            this.txt_time_lotid.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_time_lotid.Visible = false;
            // 
            // ck_time_chart_reason_all_display
            // 
            this.ck_time_chart_reason_all_display.AutoSize = true;
            this.ck_time_chart_reason_all_display.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.ck_time_chart_reason_all_display.Location = new System.Drawing.Point(1062, 30);
            this.ck_time_chart_reason_all_display.Name = "ck_time_chart_reason_all_display";
            this.ck_time_chart_reason_all_display.Size = new System.Drawing.Size(182, 21);
            this.ck_time_chart_reason_all_display.TabIndex = 29;
            this.ck_time_chart_reason_all_display.Text = "Chart Reason All Display";
            this.ck_time_chart_reason_all_display.UseVisualStyleBackColor = false;
            this.ck_time_chart_reason_all_display.UseWaitCursor = true;
            this.ck_time_chart_reason_all_display.CheckedChanged += new System.EventHandler(this.ck_time_chart_reason_ok_display_CheckedChanged);
            // 
            // btn_time_export
            // 
            this.btn_time_export.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_time_export.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_time_export.ForeColor = System.Drawing.Color.White;
            this.btn_time_export.Image = global::PRODUCTION_YIELD_MONITORING.Properties.Resources.document_2_32;
            this.btn_time_export.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_time_export.Location = new System.Drawing.Point(826, 14);
            this.btn_time_export.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_time_export.Name = "btn_time_export";
            this.btn_time_export.Size = new System.Drawing.Size(112, 50);
            this.btn_time_export.TabIndex = 27;
            this.btn_time_export.Text = "EXPORT";
            this.btn_time_export.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_time_export.UseVisualStyleBackColor = true;
            this.btn_time_export.Click += new System.EventHandler(this.btn_time_export_Click);
            // 
            // lb_time_error
            // 
            this.lb_time_error.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_time_error.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(64)))), ((int)(((byte)(9)))));
            this.lb_time_error.Image = global::PRODUCTION_YIELD_MONITORING.Properties.Resources.error_4_24;
            this.lb_time_error.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb_time_error.Location = new System.Drawing.Point(634, 16);
            this.lb_time_error.Name = "lb_time_error";
            this.lb_time_error.Size = new System.Drawing.Size(187, 50);
            this.lb_time_error.TabIndex = 26;
            this.lb_time_error.Text = "     Error Message";
            this.lb_time_error.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb_time_error.Visible = false;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.rdo_time_export_excel);
            this.panel2.Controls.Add(this.rdo_time_export_csv);
            this.panel2.Location = new System.Drawing.Point(942, 11);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(121, 58);
            this.panel2.TabIndex = 24;
            // 
            // rdo_time_export_excel
            // 
            this.rdo_time_export_excel.AutoSize = true;
            this.rdo_time_export_excel.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.rdo_time_export_excel.Location = new System.Drawing.Point(3, 32);
            this.rdo_time_export_excel.Name = "rdo_time_export_excel";
            this.rdo_time_export_excel.Size = new System.Drawing.Size(102, 21);
            this.rdo_time_export_excel.TabIndex = 24;
            this.rdo_time_export_excel.Text = "Export Excel";
            this.rdo_time_export_excel.UseVisualStyleBackColor = true;
            // 
            // rdo_time_export_csv
            // 
            this.rdo_time_export_csv.AutoSize = true;
            this.rdo_time_export_csv.Checked = true;
            this.rdo_time_export_csv.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.rdo_time_export_csv.Location = new System.Drawing.Point(3, 5);
            this.rdo_time_export_csv.Name = "rdo_time_export_csv";
            this.rdo_time_export_csv.Size = new System.Drawing.Size(95, 21);
            this.rdo_time_export_csv.TabIndex = 23;
            this.rdo_time_export_csv.TabStop = true;
            this.rdo_time_export_csv.Text = "Export CSV";
            this.rdo_time_export_csv.UseVisualStyleBackColor = true;
            // 
            // lb_time_limit_search
            // 
            this.lb_time_limit_search.AutoSize = true;
            this.lb_time_limit_search.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_time_limit_search.ForeColor = System.Drawing.Color.Red;
            this.lb_time_limit_search.Location = new System.Drawing.Point(1567, 17);
            this.lb_time_limit_search.Name = "lb_time_limit_search";
            this.lb_time_limit_search.Size = new System.Drawing.Size(191, 42);
            this.lb_time_limit_search.TabIndex = 11;
            this.lb_time_limit_search.Text = "Search Time Limit Hour\r\n[??]";
            this.lb_time_limit_search.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ck_time_chart_reason_ok_display
            // 
            this.ck_time_chart_reason_ok_display.AutoSize = true;
            this.ck_time_chart_reason_ok_display.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.ck_time_chart_reason_ok_display.Location = new System.Drawing.Point(1062, 13);
            this.ck_time_chart_reason_ok_display.Name = "ck_time_chart_reason_ok_display";
            this.ck_time_chart_reason_ok_display.Size = new System.Drawing.Size(191, 21);
            this.ck_time_chart_reason_ok_display.TabIndex = 10;
            this.ck_time_chart_reason_ok_display.Text = "Chart Reason \'OK\' Display";
            this.ck_time_chart_reason_ok_display.UseVisualStyleBackColor = false;
            this.ck_time_chart_reason_ok_display.UseWaitCursor = true;
            this.ck_time_chart_reason_ok_display.CheckedChanged += new System.EventHandler(this.ck_time_chart_reason_ok_display_CheckedChanged);
            // 
            // dt_time_end
            // 
            this.dt_time_end.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dt_time_end.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dt_time_end.Location = new System.Drawing.Point(42, 41);
            this.dt_time_end.Name = "dt_time_end";
            this.dt_time_end.Size = new System.Drawing.Size(156, 25);
            this.dt_time_end.TabIndex = 7;
            // 
            // dt_time_start
            // 
            this.dt_time_start.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dt_time_start.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dt_time_start.Location = new System.Drawing.Point(42, 14);
            this.dt_time_start.Name = "dt_time_start";
            this.dt_time_start.Size = new System.Drawing.Size(156, 25);
            this.dt_time_start.TabIndex = 4;
            // 
            // btn_time_data_search
            // 
            this.btn_time_data_search.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_time_data_search.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_time_data_search.ForeColor = System.Drawing.Color.White;
            this.btn_time_data_search.Image = global::PRODUCTION_YIELD_MONITORING.Properties.Resources.accept_database_32;
            this.btn_time_data_search.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_time_data_search.Location = new System.Drawing.Point(519, 14);
            this.btn_time_data_search.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_time_data_search.Name = "btn_time_data_search";
            this.btn_time_data_search.Size = new System.Drawing.Size(112, 50);
            this.btn_time_data_search.TabIndex = 3;
            this.btn_time_data_search.Text = "DATA\r\nSEARCH";
            this.btn_time_data_search.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_time_data_search.UseVisualStyleBackColor = true;
            this.btn_time_data_search.Click += new System.EventHandler(this.btn_time_data_search_Click);
            // 
            // lb_time_recipe
            // 
            this.lb_time_recipe.Location = new System.Drawing.Point(198, 44);
            this.lb_time_recipe.Name = "lb_time_recipe";
            this.lb_time_recipe.Size = new System.Drawing.Size(69, 17);
            this.lb_time_recipe.TabIndex = 36;
            this.lb_time_recipe.Text = "RECIPE";
            this.lb_time_recipe.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lb_time_recipe.Visible = false;
            // 
            // lb_time_lotid
            // 
            this.lb_time_lotid.Location = new System.Drawing.Point(198, 17);
            this.lb_time_lotid.Name = "lb_time_lotid";
            this.lb_time_lotid.Size = new System.Drawing.Size(69, 17);
            this.lb_time_lotid.TabIndex = 33;
            this.lb_time_lotid.Text = "LOTID";
            this.lb_time_lotid.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lb_time_lotid.Visible = false;
            // 
            // lb_time_end
            // 
            this.lb_time_end.Location = new System.Drawing.Point(6, 45);
            this.lb_time_end.Name = "lb_time_end";
            this.lb_time_end.Size = new System.Drawing.Size(37, 17);
            this.lb_time_end.TabIndex = 6;
            this.lb_time_end.Text = "End";
            this.lb_time_end.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lb_time_start
            // 
            this.lb_time_start.Location = new System.Drawing.Point(6, 18);
            this.lb_time_start.Name = "lb_time_start";
            this.lb_time_start.Size = new System.Drawing.Size(37, 17);
            this.lb_time_start.TabIndex = 5;
            this.lb_time_start.Text = "Start";
            this.lb_time_start.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // tmr_interlock
            // 
            this.tmr_interlock.Enabled = true;
            this.tmr_interlock.Tick += new System.EventHandler(this.tmr_interlock_Tick);
            // 
            // lb_main_title
            // 
            this.lb_main_title.BackColor = System.Drawing.Color.Black;
            this.lb_main_title.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_main_title.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_main_title.ForeColor = System.Drawing.Color.Lime;
            this.lb_main_title.Location = new System.Drawing.Point(1, 1);
            this.lb_main_title.Name = "lb_main_title";
            this.lb_main_title.Size = new System.Drawing.Size(1886, 52);
            this.lb_main_title.TabIndex = 14;
            this.lb_main_title.Text = "PRODUCTION   YIELD   MONITORING";
            this.lb_main_title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb_main_title.DoubleClick += new System.EventHandler(this.lb_main_title_DoubleClick);
            this.lb_main_title.MouseDown += new System.Windows.Forms.MouseEventHandler(this.lb_main_title_MouseDown);
            this.lb_main_title.MouseMove += new System.Windows.Forms.MouseEventHandler(this.lb_main_title_MouseMove);
            this.lb_main_title.MouseUp += new System.Windows.Forms.MouseEventHandler(this.lb_main_title_MouseUp);
            // 
            // lb_date_time
            // 
            this.lb_date_time.BackColor = System.Drawing.Color.Black;
            this.lb_date_time.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_date_time.ForeColor = System.Drawing.Color.White;
            this.lb_date_time.Location = new System.Drawing.Point(177, 4);
            this.lb_date_time.Name = "lb_date_time";
            this.lb_date_time.Size = new System.Drawing.Size(102, 47);
            this.lb_date_time.TabIndex = 18;
            this.lb_date_time.Text = "2023-01-09\r\n13:24:48";
            this.lb_date_time.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_language
            // 
            this.lb_language.BackColor = System.Drawing.Color.Black;
            this.lb_language.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_language.ForeColor = System.Drawing.Color.White;
            this.lb_language.Location = new System.Drawing.Point(1539, 4);
            this.lb_language.Name = "lb_language";
            this.lb_language.Size = new System.Drawing.Size(88, 47);
            this.lb_language.TabIndex = 19;
            this.lb_language.Text = "Language";
            this.lb_language.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lb_language.Visible = false;
            // 
            // cb_language
            // 
            this.cb_language.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_language.FormattingEnabled = true;
            this.cb_language.Items.AddRange(new object[] {
            "English",
            "한국어"});
            this.cb_language.Location = new System.Drawing.Point(1626, 17);
            this.cb_language.Name = "cb_language";
            this.cb_language.Size = new System.Drawing.Size(121, 25);
            this.cb_language.TabIndex = 20;
            this.cb_language.Visible = false;
            this.cb_language.SelectedIndexChanged += new System.EventHandler(this.cb_language_SelectedIndexChanged);
            // 
            // btn_graph_setting
            // 
            this.btn_graph_setting.BackColor = System.Drawing.Color.Black;
            this.btn_graph_setting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_graph_setting.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_graph_setting.ForeColor = System.Drawing.Color.White;
            this.btn_graph_setting.Image = global::PRODUCTION_YIELD_MONITORING.Properties.Resources.text_bg_color_24;
            this.btn_graph_setting.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_graph_setting.Location = new System.Drawing.Point(1421, 5);
            this.btn_graph_setting.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_graph_setting.Name = "btn_graph_setting";
            this.btn_graph_setting.Size = new System.Drawing.Size(112, 44);
            this.btn_graph_setting.TabIndex = 21;
            this.btn_graph_setting.Text = "GRAPH\r\nSETTING";
            this.btn_graph_setting.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_graph_setting.UseVisualStyleBackColor = false;
            this.btn_graph_setting.Click += new System.EventHandler(this.btn_color_setting_Click);
            // 
            // pic_log
            // 
            this.pic_log.BackgroundImage = global::PRODUCTION_YIELD_MONITORING.Properties.Resources.enscape;
            this.pic_log.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_log.Location = new System.Drawing.Point(4, 4);
            this.pic_log.Name = "pic_log";
            this.pic_log.Size = new System.Drawing.Size(173, 48);
            this.pic_log.TabIndex = 17;
            this.pic_log.TabStop = false;
            // 
            // pic_exit
            // 
            this.pic_exit.BackColor = System.Drawing.Color.Black;
            this.pic_exit.BackgroundImage = global::PRODUCTION_YIELD_MONITORING.Properties.Resources.close_window_24;
            this.pic_exit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.pic_exit.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pic_exit.ImageLocation = "";
            this.pic_exit.Location = new System.Drawing.Point(1839, 6);
            this.pic_exit.Name = "pic_exit";
            this.pic_exit.Size = new System.Drawing.Size(44, 44);
            this.pic_exit.TabIndex = 16;
            this.pic_exit.TabStop = false;
            this.pic_exit.Click += new System.EventHandler(this.pic_exit_Click);
            // 
            // pic_min
            // 
            this.pic_min.BackColor = System.Drawing.Color.Black;
            this.pic_min.BackgroundImage = global::PRODUCTION_YIELD_MONITORING.Properties.Resources.minus_2_24;
            this.pic_min.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.pic_min.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pic_min.ImageLocation = "";
            this.pic_min.Location = new System.Drawing.Point(1793, 5);
            this.pic_min.Name = "pic_min";
            this.pic_min.Size = new System.Drawing.Size(44, 44);
            this.pic_min.TabIndex = 15;
            this.pic_min.TabStop = false;
            this.pic_min.Click += new System.EventHandler(this.pic_min_Click);
            // 
            // btn_eqp_no_all_unchecked
            // 
            this.btn_eqp_no_all_unchecked.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_eqp_no_all_unchecked.ForeColor = System.Drawing.Color.White;
            this.btn_eqp_no_all_unchecked.Image = global::PRODUCTION_YIELD_MONITORING.Properties.Resources.checked_checkbox_24;
            this.btn_eqp_no_all_unchecked.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_eqp_no_all_unchecked.Location = new System.Drawing.Point(1, 1069);
            this.btn_eqp_no_all_unchecked.Name = "btn_eqp_no_all_unchecked";
            this.btn_eqp_no_all_unchecked.Size = new System.Drawing.Size(90, 44);
            this.btn_eqp_no_all_unchecked.TabIndex = 3;
            this.btn_eqp_no_all_unchecked.Text = "Deselect\r\nAll";
            this.btn_eqp_no_all_unchecked.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_eqp_no_all_unchecked.UseVisualStyleBackColor = true;
            this.btn_eqp_no_all_unchecked.Click += new System.EventHandler(this.btn_eqp_no_all_unchecked_Click);
            // 
            // btn_eqp_no_all_checked
            // 
            this.btn_eqp_no_all_checked.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_eqp_no_all_checked.ForeColor = System.Drawing.Color.White;
            this.btn_eqp_no_all_checked.Image = global::PRODUCTION_YIELD_MONITORING.Properties.Resources.check_mark_8_24;
            this.btn_eqp_no_all_checked.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_eqp_no_all_checked.Location = new System.Drawing.Point(1, 1022);
            this.btn_eqp_no_all_checked.Name = "btn_eqp_no_all_checked";
            this.btn_eqp_no_all_checked.Size = new System.Drawing.Size(90, 44);
            this.btn_eqp_no_all_checked.TabIndex = 2;
            this.btn_eqp_no_all_checked.Text = "Select\r\nAll";
            this.btn_eqp_no_all_checked.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_eqp_no_all_checked.UseVisualStyleBackColor = true;
            this.btn_eqp_no_all_checked.Click += new System.EventHandler(this.btn_eqp_no_all_checked_Click);
            // 
            // Main
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.ClientSize = new System.Drawing.Size(1920, 1084);
            this.ControlBox = false;
            this.Controls.Add(this.btn_graph_setting);
            this.Controls.Add(this.cb_language);
            this.Controls.Add(this.lb_language);
            this.Controls.Add(this.lb_date_time);
            this.Controls.Add(this.pic_log);
            this.Controls.Add(this.pic_exit);
            this.Controls.Add(this.pic_min);
            this.Controls.Add(this.lb_main_title);
            this.Controls.Add(this.tab);
            this.Controls.Add(this.btn_eqp_no_all_unchecked);
            this.Controls.Add(this.btn_eqp_no_all_checked);
            this.Controls.Add(this.grid_eqp_no);
            this.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Main";
            this.Text = "PRODUCTION_YIELD_MONITORING";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Main_FormClosing);
            this.Load += new System.EventHandler(this.Main_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grid_eqp_no)).EndInit();
            this.tab.ResumeLayout(false);
            this.page_lotid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid_process_info)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cv_process_reason)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cv_process_info)).EndInit();
            this.gb_lotid.ResumeLayout(false);
            this.gb_lotid.PerformLayout();
            this.pn_lotid_add_condition.ResumeLayout(false);
            this.pn_lotid_add_condition.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_process_reason)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cv_process_eqp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_process_eqp)).EndInit();
            this.page_hour.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid_hour_hour)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cv_hour_reason)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cv_hour_hour)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_hour_reason)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cv_hour_eqp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_hour_eqp)).EndInit();
            this.gb_hour.ResumeLayout(false);
            this.gb_hour.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.page_barcode.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid_barcode_search_result)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_barcode_data)).EndInit();
            this.gb_barcode.ResumeLayout(false);
            this.gb_barcode.PerformLayout();
            this.page_date.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid_date_date)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cv_date_reason)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cv_date_date)).EndInit();
            this.gb_date.ResumeLayout(false);
            this.gb_date.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_date_reason)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cv_date_eqp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_date_eqp)).EndInit();
            this.page_time.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cv_time_reason)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_time_reason)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cv_time_eqp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid_time_eqp)).EndInit();
            this.gb_time.ResumeLayout(false);
            this.gb_time.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_log)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_exit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_min)).EndInit();
            this.ResumeLayout(false);

		}

		#endregion
		private EF.Controls.Grid grid_eqp_no;
		private System.Windows.Forms.Button btn_eqp_no_all_checked;
		private System.Windows.Forms.Button btn_eqp_no_all_unchecked;
		private System.Windows.Forms.TabControl tab;
		private System.Windows.Forms.TabPage page_hour;
		private System.Windows.Forms.TabPage page_barcode;
		private System.Windows.Forms.GroupBox gb_barcode;
		private System.Windows.Forms.Button btn_barcode_data_search;
		private System.Windows.Forms.TextBox txt_barcode_data;
		private System.Windows.Forms.Label lb_barcode_reader;
		private System.Windows.Forms.GroupBox gb_hour;
		private System.Windows.Forms.DateTimePicker dt_hour_end;
		private System.Windows.Forms.Label lb_hour_end;
		private System.Windows.Forms.Label lb_hour_start;
		private System.Windows.Forms.DateTimePicker dt_hour_start;
		private System.Windows.Forms.Button btn_hour_data_search;
		private EF.Controls.Grid grid_barcode_data;
		private System.Windows.Forms.TabPage page_date;
		private System.Windows.Forms.GroupBox gb_date;
		private System.Windows.Forms.Label lb_date_start;
		private System.Windows.Forms.DateTimePicker dt_date_start;
		private System.Windows.Forms.Button btn_date_data_search;
		private System.Windows.Forms.Label lb_date_eqp;
		private EF.Controls.Grid grid_date_reason;
		private ChartDirector.WinChartViewer cv_date_eqp;
		private System.Windows.Forms.Label lb_date_date;
		private ChartDirector.WinChartViewer cv_date_date;
		private System.Windows.Forms.Label lb_date_reason;
		private ChartDirector.WinChartViewer cv_date_reason;
		private System.Windows.Forms.CheckBox ck_date_chart_reason_ok_display;
		private System.Windows.Forms.CheckBox ck_hour_chart_reason_ok_display;
		private System.Windows.Forms.Label lb_date_limit_search;
		private System.Windows.Forms.Label lb_hour_limit_search;
		private System.Windows.Forms.RadioButton rdo_date_chart_type_line;
		private System.Windows.Forms.RadioButton rdo_date_chart_type_bar;
		private System.Windows.Forms.RadioButton rdo_hour_chart_type_line;
		private System.Windows.Forms.RadioButton rdo_hour_chart_type_bar;
		private System.Windows.Forms.Button btn_date_export;
		private System.Windows.Forms.Button btn_barcode_export;
		private System.Windows.Forms.RadioButton rdo_barcode_export_excel;
		private System.Windows.Forms.RadioButton rdo_barcode_export_csv;
		private System.Windows.Forms.RadioButton rdo_date_export_excel;
		private System.Windows.Forms.RadioButton rdo_date_export_csv;
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.Panel panel3;
		private System.Windows.Forms.RadioButton rdo_hour_export_excel;
		private System.Windows.Forms.RadioButton rdo_hour_export_csv;
		private System.Windows.Forms.Timer tmr_interlock;
		private System.Windows.Forms.Label lb_barcode_error;
		private System.Windows.Forms.Label lb_date_error;
		private System.Windows.Forms.Label lb_hour_error;
		private EF.Controls.Grid grid_date_eqp;
		private EF.Controls.Grid grid_date_date;
		private System.Windows.Forms.Button btn_hour_export;
		private EF.Controls.Grid grid_hour_hour;
		private System.Windows.Forms.Label lb_hour_reason;
		private ChartDirector.WinChartViewer cv_hour_reason;
		private System.Windows.Forms.Label lb_hour_hour;
		private ChartDirector.WinChartViewer cv_hour_hour;
		private System.Windows.Forms.Label lb_hour_eqp;
		private EF.Controls.Grid grid_hour_reason;
		private ChartDirector.WinChartViewer cv_hour_eqp;
		private EF.Controls.Grid grid_hour_eqp;
		private System.Windows.Forms.Label lb_main_title;
		private System.Windows.Forms.PictureBox pic_min;
		private System.Windows.Forms.PictureBox pic_exit;
		private System.Windows.Forms.TabPage page_time;
		private System.Windows.Forms.Label lb_time_reason;
		private ChartDirector.WinChartViewer cv_time_reason;
		private System.Windows.Forms.Label lb_time_eqp;
		private EF.Controls.Grid grid_time_reason;
		private ChartDirector.WinChartViewer cv_time_eqp;
		private EF.Controls.Grid grid_time_eqp;
		private System.Windows.Forms.GroupBox gb_time;
		private System.Windows.Forms.Button btn_time_export;
		private System.Windows.Forms.Label lb_time_error;
		private System.Windows.Forms.Panel panel2;
		private System.Windows.Forms.RadioButton rdo_time_export_excel;
		private System.Windows.Forms.RadioButton rdo_time_export_csv;
		private System.Windows.Forms.Label lb_time_limit_search;
		private System.Windows.Forms.CheckBox ck_time_chart_reason_ok_display;
		private System.Windows.Forms.DateTimePicker dt_time_end;
		private System.Windows.Forms.Label lb_time_end;
		private System.Windows.Forms.Label lb_time_start;
		private System.Windows.Forms.DateTimePicker dt_time_start;
		private System.Windows.Forms.Button btn_time_data_search;
		private System.Windows.Forms.CheckBox ck_date_chart_reason_all_display;
		private System.Windows.Forms.CheckBox ck_hour_chart_reason_all_display;
		private System.Windows.Forms.CheckBox ck_time_chart_reason_all_display;
		private System.Windows.Forms.PictureBox pic_log;
		private System.Windows.Forms.Label lb_date_time;
		private System.Windows.Forms.Label lb_language;
		private System.Windows.Forms.ComboBox cb_language;
		private System.Windows.Forms.Button btn_graph_setting;
		private System.Windows.Forms.Label lb_date_recipe;
		private System.Windows.Forms.TextBox txt_date_lotid;
		private System.Windows.Forms.Label lb_date_lotid;
		private System.Windows.Forms.Label lb_hour_recipe;
		private System.Windows.Forms.TextBox txt_hour_lotid;
		private System.Windows.Forms.Label lb_hour_lotid;
		private System.Windows.Forms.Label lb_time_recipe;
		private System.Windows.Forms.TextBox txt_time_lotid;
		private System.Windows.Forms.Label lb_time_lotid;
		private System.Windows.Forms.ComboBox cb_date_recipe;
		private System.Windows.Forms.ComboBox cb_hour_recipe;
		private System.Windows.Forms.ComboBox cb_time_recipe;
		private System.Windows.Forms.TabPage page_lotid;
		private EF.Controls.Grid grid_process_info;
		private System.Windows.Forms.Label lb_process_reason;
		private ChartDirector.WinChartViewer cv_process_reason;
		private System.Windows.Forms.Label lb_process_info;
		private ChartDirector.WinChartViewer cv_process_info;
		private System.Windows.Forms.GroupBox gb_lotid;
		private System.Windows.Forms.CheckBox ck_process_chart_reason_all_display;
		private System.Windows.Forms.Label lb_process_error;
		private System.Windows.Forms.Panel panel4;
		private System.Windows.Forms.RadioButton rdo_process_export_excel;
		private System.Windows.Forms.RadioButton rdo_process_export_csv;
		private System.Windows.Forms.Button btn_process_export;
		private System.Windows.Forms.RadioButton rdo_process_chart_type_line;
		private System.Windows.Forms.RadioButton rdo_process_chart_type_bar;
		private System.Windows.Forms.Label lb_process_limit_search;
		private System.Windows.Forms.CheckBox ck_process_chart_reason_ok_display;
		private System.Windows.Forms.DateTimePicker dt_process_end;
		private System.Windows.Forms.Label lb_process_end;
		private System.Windows.Forms.Label lb_process_start;
		private System.Windows.Forms.DateTimePicker dt_process_start;
		private System.Windows.Forms.Button btn_process_data_search;
		private System.Windows.Forms.Label lb_process_eqp;
		private EF.Controls.Grid grid_process_reason;
		private ChartDirector.WinChartViewer cv_process_eqp;
		private EF.Controls.Grid grid_process_eqp;
		private System.Windows.Forms.Panel pn_lotid_add_condition;
		private System.Windows.Forms.RadioButton rdo_process_recipe;
		private System.Windows.Forms.RadioButton rdo_process_lotid;
		private System.Windows.Forms.CheckBox ck_process_chart_reason_not_define_exclude;
		private System.Windows.Forms.CheckBox ck_date_chart_reason_not_define_exclude;
		private System.Windows.Forms.CheckBox ck_hour_chart_reason_not_define_exclude;
		private System.Windows.Forms.CheckBox ck_time_chart_reason_not_define_exclude;
		private EF.Controls.Grid grid_barcode_search_result;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.ComboBox cb_date_search_day;
		private System.Windows.Forms.Label lb_date_search_day;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.RadioButton rdo_process_press;
	}
}

