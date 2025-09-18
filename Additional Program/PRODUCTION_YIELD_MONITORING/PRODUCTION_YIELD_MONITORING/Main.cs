using Microsoft.Office.Interop.Excel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using EF.Document;
using EF.Log;
using EF.Utility;
using EF.Controls;
using ChartDirector;



namespace PRODUCTION_YIELD_MONITORING
{
	public partial class Main : Form
	{
		private struct tsRESULT_KEY
		{
			public string streqp_no;
			public string strsub_data;
		}

		private struct tsREASON_COUNT
		{
			public int nok;
			public int nng;
		}

		private struct tsSUB_DATA
		{
			public string strdate;
			public string strlotid;
			public string strrecipe;
			public string strpress_die;
		}



		private xLog m_xlog																														= new xLog();
		private xUtility_Path m_xpath																											= new xUtility_Path();
		private xUtility_IniFile m_xini_file																									= new xUtility_IniFile();
		private xUtility_Time m_xtime																											= new xUtility_Time();
		private Popup_Progress m_popup_progress																									= new Popup_Progress();
		private Popup_Reason_Single m_popup_reason_single																						= new Popup_Reason_Single();
		private Popup_Reason_Multi m_popup_reason_multi																							= new Popup_Reason_Multi();
		private Popup_Graph_Setting m_popup_graph																								= new Popup_Graph_Setting();
		private xDB m_xdb																														= new xDB();
		private System.Drawing.Point m_ptlocation_cursor																						= new System.Drawing.Point(0, 0);
		private System.Drawing.Point m_ptlocation_screen																						= new System.Drawing.Point(0, 0);
		private object m_lock																													= new object();
		private Color m_color_grid_row_header_back																								= Color.FromArgb(100, 100, 100);
		private Color m_color_grid_row_header_fore																								= Color.FromArgb(255, 128, 64);
		private Color m_color_grid_min																											= Color.Red;
		private Color m_color_grid_max																											= Color.Blue;
		private System.Drawing.Font m_font_grid_row_header																						= new System.Drawing.Font("맑은 고딕", 10, FontStyle.Bold);
		private Color m_color_default																											= Color.FromArgb(100, 200, 200);
		private xCommon.tsCOLOR m_tscolor;
		internal JSON_CONFIG m_config;
		internal Color m_color_grid_col_header_back																								= Color.FromArgb(50, 50, 50);
		internal Color m_color_grid_col_header_fore																								= Color.Yellow;
		internal System.Drawing.Font m_font_grid_col_header																						= new System.Drawing.Font("맑은 고딕", 10, FontStyle.Bold);
		private DateTime m_dtprocess_start																										= DateTime.Now;
		private DateTime m_dtprocess_end																										= DateTime.Now;
		private DateTime m_dtdate_start																											= DateTime.Now;
		private DateTime m_dtdate_end																											= DateTime.Now;
		private DateTime m_dthour_start																											= DateTime.Now;
		private DateTime m_dthour_end																											= DateTime.Now;
		private DateTime m_dttime_start																											= DateTime.Now;
		private DateTime m_dttime_end																											= DateTime.Now;
		private xCommon.teSEARCH_PROCESS_TYPE m_tesearch_process_type																			= xCommon.teSEARCH_PROCESS_TYPE.LOTID;

		private List<Task> m_lttask_start																										= new List<Task>();
		private List<int> m_ltcolor_reason_all_layer																							= new List<int>();
		private List<string> m_ltimage_get_field_name_single																					= new List<string>();
		private List<string> m_ltimage_get_field_name_multi																						= new List<string>();

		private DateTime m_dtbarcode_start																										= DateTime.Now;
		private string m_strbarcode_search_eqp_no																								= "";
		internal Dictionary<string, int> m_dtkey_to_index																						= new Dictionary<string, int>();
		private Dictionary<string, EF.Controls.PictureBox_Extend> m_dtinspection_type_to_picturebox												= new Dictionary<string, EF.Controls.PictureBox_Extend>();
		private Dictionary<string, int> m_dtyear																								= new Dictionary<string, int>();
		private Dictionary<string, int> m_dt36to10																								= new Dictionary<string, int>();
		private Dictionary<string, JSON_EQP_INFO> m_dteqp_no_to_info																			= new Dictionary<string, JSON_EQP_INFO>();
		private Dictionary<string, string> m_dttable_main_date_format_text_change																= new Dictionary<string, string>();
		private Dictionary<string, string> m_dtinspection_type_to_field_reason																	= new Dictionary<string, string>();
		
		private List<string> m_ltprocess_sub_data_field_name																					= new List<string>();
		private List<tsRESULT_KEY> m_ltprocess_key_sort																							= new List<tsRESULT_KEY>();
		private Dictionary<string, List<string>> m_dtprocess_eqp_no_to_table																	= new Dictionary<string, List<string>>();
		private Dictionary<string, int> m_dtprocess_reason_type_to_col_no																		= new Dictionary<string, int>();
		private Dictionary<string, List<string>> m_dtprocess_insepction_type_to_reason_type														= new Dictionary<string, List<string>>();
		private Dictionary<tsRESULT_KEY, Dictionary<string, Dictionary<string, Dictionary<string, int>>>> m_dtprocess_result_reason_type_count	= new Dictionary<tsRESULT_KEY, Dictionary<string, Dictionary<string, Dictionary<string, int>>>>();
		private Dictionary<tsRESULT_KEY, Dictionary<string, tsREASON_COUNT>> m_dtprocess_result_reason_final_count_lotid						= new Dictionary<tsRESULT_KEY, Dictionary<string, tsREASON_COUNT>>();
		private Dictionary<tsRESULT_KEY, tsREASON_COUNT> m_dtprocess_result_reason_final_count_total											= new Dictionary<tsRESULT_KEY, tsREASON_COUNT>();
		private Dictionary<string, Dictionary<string, List<string>>> m_dtprocess_eqp_no_to_lotid_to_table										= new Dictionary<string, Dictionary<string, List<string>>>();
		private Dictionary<tsRESULT_KEY, tsSUB_DATA> m_dtprocess_sub_data																		= new Dictionary<tsRESULT_KEY, tsSUB_DATA>();

		private List<tsRESULT_KEY> m_ltdate_key_sort																							= new List<tsRESULT_KEY>();
		private Dictionary<string, List<string>> m_dtdate_eqp_no_to_table																		= new Dictionary<string, List<string>>();
		private Dictionary<string, int> m_dtdate_reason_type_to_col_no																			= new Dictionary<string, int>();
		private Dictionary<string, List<string>> m_dtdate_insepction_type_to_reason_type														= new Dictionary<string, List<string>>();
		private Dictionary<tsRESULT_KEY, Dictionary<string, Dictionary<string, int>>> m_dtdate_result_reason_type_count							= new Dictionary<tsRESULT_KEY, Dictionary<string, Dictionary<string, int>>>();
		private Dictionary<tsRESULT_KEY, tsREASON_COUNT> m_dtdate_result_reason_final_count														= new Dictionary<tsRESULT_KEY, tsREASON_COUNT>();

		private List<tsRESULT_KEY> m_lthour_key_sort																							= new List<tsRESULT_KEY>();
		private Dictionary<string, List<string>> m_dthour_eqp_no_to_table																		= new Dictionary<string, List<string>>();
		private Dictionary<string, int> m_dthour_reason_type_to_col_no																			= new Dictionary<string, int>();
		private Dictionary<string, List<string>> m_dthour_insepction_type_to_reason_type														= new Dictionary<string, List<string>>();
		private Dictionary<tsRESULT_KEY, Dictionary<string, Dictionary<string, int>>> m_dthour_result_reason_type_count							= new Dictionary<tsRESULT_KEY, Dictionary<string, Dictionary<string, int>>>();
		private Dictionary<tsRESULT_KEY, tsREASON_COUNT> m_dthour_result_reason_final_count														= new Dictionary<tsRESULT_KEY, tsREASON_COUNT>();

		private List<tsRESULT_KEY> m_lttime_key_sort																							= new List<tsRESULT_KEY>();
		private Dictionary<string, List<string>> m_dttime_eqp_no_to_table																		= new Dictionary<string, List<string>>();
		private Dictionary<string, int> m_dttime_reason_type_to_col_no																			= new Dictionary<string, int>();
		private Dictionary<string, List<string>> m_dttime_insepction_type_to_reason_type														= new Dictionary<string, List<string>>();
		private Dictionary<tsRESULT_KEY, Dictionary<string, Dictionary<string, int>>> m_dttime_result_reason_type_count							= new Dictionary<tsRESULT_KEY, Dictionary<string, Dictionary<string, int>>>();
		private Dictionary<tsRESULT_KEY, tsREASON_COUNT> m_dttime_result_reason_final_count														= new Dictionary<tsRESULT_KEY, tsREASON_COUNT>();

		private string m_strpath_setting = "", m_strdate_search_lotid = "", m_strdate_search_recipe = "", m_strhour_search_lotid = "", m_strhour_search_recipe = "", m_strtime_search_lotid = "", m_strtime_search_recipe = "";
		private string m_strsearch_condition_barcode																							= "";
		private bool m_bscreen_move																												= false;
		private int m_ndate_search_day = 0, m_nlanguage_index = 0;


		#region Main
		public			Main()
		{
			InitializeComponent();
	
			xLanguage.Set_Start();

			m_dtyear["A"]   = 2020;		m_dtyear["B"]   = 2021;		m_dtyear["C"]   = 2022;		m_dtyear["D"]   = 2023;		m_dtyear["E"]   = 2024;	
			m_dtyear["F"]   = 2025;		m_dtyear["G"]   = 2026;		m_dtyear["H"]   = 2027;		m_dtyear["I"]   = 2028;		m_dtyear["J"]   = 2029;	
			m_dtyear["K"]   = 2030;		m_dtyear["L"]   = 2031;		m_dtyear["M"]   = 2032;		m_dtyear["N"]   = 2033;		m_dtyear["O"]   = 2034;	
			m_dtyear["P"]   = 2035;		m_dtyear["Q"]   = 2036;		m_dtyear["R"]   = 2037;		m_dtyear["S"]   = 2038;		m_dtyear["T"]   = 2039;	

			m_dt36to10["0"] = 0;		m_dt36to10["1"] = 1;		m_dt36to10["2"] = 2;		m_dt36to10["3"] = 3;		m_dt36to10["4"] = 4;	
			m_dt36to10["5"] = 5;		m_dt36to10["6"] = 6;		m_dt36to10["7"] = 7;		m_dt36to10["8"] = 8;		m_dt36to10["9"] = 9;	
			m_dt36to10["A"] = 10;		m_dt36to10["B"] = 11;		m_dt36to10["C"] = 12;		m_dt36to10["D"] = 13;		m_dt36to10["E"] = 14;	
			m_dt36to10["F"] = 15;		m_dt36to10["G"] = 16;		m_dt36to10["H"] = 17;		m_dt36to10["I"] = 18;		m_dt36to10["J"] = 19;	
			m_dt36to10["K"] = 20;		m_dt36to10["L"] = 21;		m_dt36to10["M"] = 22;		m_dt36to10["N"] = 23;		m_dt36to10["O"] = 24;	
			m_dt36to10["P"] = 25;		m_dt36to10["Q"] = 26;		m_dt36to10["R"] = 27;		m_dt36to10["S"] = 28;		m_dt36to10["T"] = 29;	
			m_dt36to10["U"] = 30;		m_dt36to10["V"] = 31;		m_dt36to10["W"] = 32;		m_dt36to10["X"] = 33;		m_dt36to10["Y"] = 34;	
			m_dt36to10["Z"] = 35;
			
			m_tscolor = new xCommon.tsCOLOR(m_color_default);
		}



		private void	LanguageChange()
        {
			try
			{
				#region Main
				lb_main_title.Text								= string.Format("{0} [ {1} : {2} ]", xLanguage.Get_Text("This_Title"), xLanguage.Get_Text("Version"), m_config.version);

				grid_eqp_no._set_col_header_text(0, 0, xLanguage.Get_Text("EQP_No"));

				//if (tab.TabPages.Count == 4)
				//{
				//	tab.TabPages[0].Text						= xLanguage.Get_Text("Tab_Title_Process");
				//	tab.TabPages[1].Text						= xLanguage.Get_Text("Tab_Title_Date");
				//	tab.TabPages[2].Text						= xLanguage.Get_Text("Tab_Title_Hour");
				//	tab.TabPages[3].Text						= xLanguage.Get_Text("Tab_Title_Time");
				//}
				//else
				//{
				//	tab.TabPages[0].Text						= xLanguage.Get_Text("Tab_Title_Barcode_Reader");
				//	tab.TabPages[1].Text						= xLanguage.Get_Text("Tab_Title_Process");
				//	tab.TabPages[2].Text						= xLanguage.Get_Text("Tab_Title_Date");
				//	tab.TabPages[3].Text						= xLanguage.Get_Text("Tab_Title_Hour");
				//	tab.TabPages[4].Text						= xLanguage.Get_Text("Tab_Title_Time");
				//}

				btn_eqp_no_all_checked.Text						= xLanguage.Get_Text("Select_All");
				btn_eqp_no_all_unchecked.Text					= xLanguage.Get_Text("Deselect_All");

				lb_language.Text								= xLanguage.Get_Text("Label_Language");
				#endregion

				#region Barcode
				lb_barcode_reader.Text							= xLanguage.Get_Text("Tab_Title_Barcode_Reader");
				
				btn_barcode_data_search.Text					= xLanguage.Get_Text("Data_Search");

				btn_barcode_export.Text							= xLanguage.Get_Text("Export");
				
				rdo_barcode_export_csv.Text						= xLanguage.Get_Text("Export_CSV");
				rdo_barcode_export_excel.Text					= xLanguage.Get_Text("Export_Excel");
				
				grid_barcode_search_result._set_col_header_text(0, 0, xLanguage.Get_Text("NO"));
				grid_barcode_search_result._set_col_header_text(0, 2, xLanguage.Get_Text("id"));
				grid_barcode_search_result._set_col_header_text(0, 3, xLanguage.Get_Text("BCR"));
				//grid_barcode_search_result._set_col_header_text(0, 4, xLanguage.Get_Text("Laser"));

				grid_barcode_data._set_col_header_text(0, 0, xLanguage.Get_Text("Name"));
				grid_barcode_data._set_col_header_text(0, 1, xLanguage.Get_Text("Value"));

				foreach (KeyValuePair<string, EF.Controls.PictureBox_Extend> key_value in m_dtinspection_type_to_picturebox)
				{	
					key_value.Value._Label_Title = string.Format("{0} : {1}", xLanguage.Get_Text("Image"), xCommon.Get_Inspection_Type(key_value.Key));
				}

				btn_graph_setting.Text							= xLanguage.Get_Text("Popup_Graph_Line_Feed");
				#endregion

				#region LotID
				lb_process_start.Text							= xLanguage.Get_Text("Start");
				lb_process_end.Text								= xLanguage.Get_Text("End");

				btn_process_data_search.Text					= xLanguage.Get_Text("Data_Search");
				
				btn_process_export.Text							= xLanguage.Get_Text("Export");
				
				rdo_process_export_csv.Text						= xLanguage.Get_Text("Export_CSV");
				rdo_process_export_excel.Text					= xLanguage.Get_Text("Export_Excel");
				
				ck_process_chart_reason_ok_display.Text			= xLanguage.Get_Text("Chart_Reason_OK_Display");
				ck_process_chart_reason_all_display.Text		= xLanguage.Get_Text("Chart_Reason_All_Display");
				ck_process_chart_reason_not_define_exclude.Text	= xLanguage.Get_Text("Chart_Reason_Not_Define_Exclude");

				rdo_process_chart_type_bar.Text					= xLanguage.Get_Text("Chart_Bar");
				rdo_process_chart_type_line.Text				= xLanguage.Get_Text("Chart_Line");

				lb_process_limit_search.Text					= xLanguage.Get_Text("Limit_Date") + string.Format("\n[{0}]", m_config.search_lotid_limit_day);

				grid_process_eqp._set_col_header_text(0, 0, xLanguage.Get_Text("EQP_No"));
				grid_process_eqp._set_col_header_text(0, 1, xLanguage.Get_Text("Input"));
				grid_process_eqp._set_col_header_text(0, 2, xLanguage.Get_Text("OK"));
				grid_process_eqp._set_col_header_text(0, 3, xLanguage.Get_Text("NG"));
				grid_process_eqp._set_col_header_text(0, 4, xLanguage.Get_Text("Yield"));
				
				grid_process_info._set_col_header_text(0, 0, xLanguage.Get_Text("Date"));
				grid_process_info._set_col_header_text(0, 1, xLanguage.Get_Text("LOT_ID"));
				grid_process_info._set_col_header_text(0, 2, xLanguage.Get_Text("RECIPE"));
				grid_process_info._set_col_header_text(0, 3, xLanguage.Get_Text("Press_Die_Line_Change"));
				grid_process_info._set_col_header_text(0, 4, xLanguage.Get_Text("Input"));
				grid_process_info._set_col_header_text(0, 5, xLanguage.Get_Text("OK"));
				grid_process_info._set_col_header_text(0, 6, xLanguage.Get_Text("NG"));
				grid_process_info._set_col_header_text(0, 7, xLanguage.Get_Text("Yield"));

				grid_process_reason._set_row_header_text(0, 0, xLanguage.Get_Text("Type"));
				int nrow = 0;
				foreach (string strinspection_type in m_config.inspection_type)	grid_process_reason._set_row_header_text(++nrow, 0, xLanguage.Get_Text(strinspection_type));
				grid_process_reason._set_row_header_text(m_config.inspection_type.Count + 1, 0, xLanguage.Get_Text("Total"));
				
				rdo_process_lotid.Text							= xLanguage.Get_Text("LOT_ID");
				rdo_process_recipe.Text							= xLanguage.Get_Text("RECIPE");
				rdo_process_press.Text							= xLanguage.Get_Text("Press");

				lb_process_eqp.Text								= xLanguage.Get_Text("Yield_By_Equipment");
				lb_process_info.Text							= xLanguage.Get_Text("Yield_By_Date");
				
				lb_process_info.Text							= xLanguage.Get_Text("LOT_ID");
				
				if (lb_process_reason.Text.IndexOf("???") > 0 ||
					grid_process_reason._row_active() < 1)	lb_process_reason.Text	= string.Format("{0} [???]", xLanguage.Get_Text("Reason"));
				else
				{
					string strinspection_type	= grid_process_reason._get_row_header_text(grid_process_reason._row_active(), 0);
					lb_process_reason.Text		= string.Format("{0} [{1}]", xLanguage.Get_Text("Reason"), xCommon.Get_Inspection_Type(strinspection_type));
				}

				foreach (KeyValuePair<string, int> key_value in m_dtprocess_reason_type_to_col_no)
				{
					grid_process_reason._set_col_header_text(0, key_value.Value, xCommon.Get_Reason_Code(key_value.Key));
				}
				#endregion

				#region Date
				lb_date_start.Text								= xLanguage.Get_Text("Start");
				lb_date_search_day.Text							= xLanguage.Get_Text("Search_Day");

				btn_date_data_search.Text						= xLanguage.Get_Text("Data_Search");
				
				btn_date_export.Text							= xLanguage.Get_Text("Export");
				
				rdo_date_export_csv.Text						= xLanguage.Get_Text("Export_CSV");
				rdo_date_export_excel.Text						= xLanguage.Get_Text("Export_Excel");
				
				ck_date_chart_reason_ok_display.Text			= xLanguage.Get_Text("Chart_Reason_OK_Display");
				ck_date_chart_reason_all_display.Text			= xLanguage.Get_Text("Chart_Reason_All_Display");
				ck_date_chart_reason_not_define_exclude.Text	= xLanguage.Get_Text("Chart_Reason_Not_Define_Exclude");

				rdo_date_chart_type_bar.Text					= xLanguage.Get_Text("Chart_Bar");
				rdo_date_chart_type_line.Text					= xLanguage.Get_Text("Chart_Line");

				lb_date_limit_search.Text						= xLanguage.Get_Text("Limit_Date") + string.Format("\n[{0}]", m_config.search_date_limit_day);

				grid_date_eqp._set_col_header_text(0, 0, xLanguage.Get_Text("EQP_No"));
				grid_date_eqp._set_col_header_text(0, 1, xLanguage.Get_Text("Input"));
				grid_date_eqp._set_col_header_text(0, 2, xLanguage.Get_Text("OK"));
				grid_date_eqp._set_col_header_text(0, 3, xLanguage.Get_Text("NG"));
				grid_date_eqp._set_col_header_text(0, 4, xLanguage.Get_Text("Yield"));
				
				grid_date_date._set_col_header_text(0, 0, xLanguage.Get_Text("Date"));
				grid_date_date._set_col_header_text(0, 1, xLanguage.Get_Text("Input"));
				grid_date_date._set_col_header_text(0, 2, xLanguage.Get_Text("OK"));
				grid_date_date._set_col_header_text(0, 3, xLanguage.Get_Text("NG"));
				grid_date_date._set_col_header_text(0, 4, xLanguage.Get_Text("Yield"));

				grid_date_reason._set_row_header_text(0, 0, xLanguage.Get_Text("Type"));
				nrow = 0;
				foreach (string strinspection_type in m_config.inspection_type)	grid_date_reason._set_row_header_text(++nrow, 0, xLanguage.Get_Text(strinspection_type));
				grid_date_reason._set_row_header_text(m_config.inspection_type.Count + 1, 0, xLanguage.Get_Text("Total"));
				
				lb_date_eqp.Text								= xLanguage.Get_Text("Yield_By_Equipment");
				lb_date_date.Text								= xLanguage.Get_Text("Yield_By_Date");
				
				lb_date_lotid.Text								= xLanguage.Get_Text("LOT_ID");
				lb_date_recipe.Text								= xLanguage.Get_Text("RECIPE");

				if (lb_date_reason.Text.IndexOf("???") > 0 ||
					grid_date_reason._row_active() < 1)	lb_date_reason.Text	= string.Format("{0} [???]", xLanguage.Get_Text("Reason"));
				else
				{
					string strinspection_type			= grid_date_reason._get_row_header_text(grid_date_reason._row_active(), 0);
					lb_date_reason.Text					= string.Format("{0} [{1}]", xLanguage.Get_Text("Reason"), xCommon.Get_Inspection_Type(strinspection_type));
				}

				foreach (KeyValuePair<string, int> key_value in m_dtdate_reason_type_to_col_no)
				{
					grid_date_reason._set_col_header_text(0, key_value.Value, xCommon.Get_Reason_Code(key_value.Key));
				}
				#endregion

				#region Hour
				lb_hour_start.Text								= xLanguage.Get_Text("Start");
				lb_hour_end.Text								= xLanguage.Get_Text("End");

				btn_hour_data_search.Text						= xLanguage.Get_Text("Data_Search");
				
				btn_hour_export.Text							= xLanguage.Get_Text("Export");
				
				rdo_hour_export_csv.Text						= xLanguage.Get_Text("Export_CSV");
				rdo_hour_export_excel.Text						= xLanguage.Get_Text("Export_Excel");
				
				ck_hour_chart_reason_ok_display.Text			= xLanguage.Get_Text("Chart_Reason_OK_Display");
				ck_hour_chart_reason_all_display.Text			= xLanguage.Get_Text("Chart_Reason_All_Display");
				ck_hour_chart_reason_not_define_exclude.Text	= xLanguage.Get_Text("Chart_Reason_Not_Define_Exclude");

				rdo_hour_chart_type_bar.Text					= xLanguage.Get_Text("Chart_Bar");
				rdo_hour_chart_type_line.Text					= xLanguage.Get_Text("Chart_Line");

				lb_hour_limit_search.Text						= xLanguage.Get_Text("Limit_Hour") + string.Format("\n[{0}]", m_config.search_hour_limit_hour);

				grid_hour_eqp._set_col_header_text(0, 0, xLanguage.Get_Text("EQP_No"));
				grid_hour_eqp._set_col_header_text(0, 1, xLanguage.Get_Text("Input"));
				grid_hour_eqp._set_col_header_text(0, 2, xLanguage.Get_Text("OK"));
				grid_hour_eqp._set_col_header_text(0, 3, xLanguage.Get_Text("NG"));
				grid_hour_eqp._set_col_header_text(0, 4, xLanguage.Get_Text("Yield"));
				
				grid_hour_hour._set_col_header_text(0, 0, xLanguage.Get_Text("Date"));
				grid_hour_hour._set_col_header_text(0, 1, xLanguage.Get_Text("Input"));
				grid_hour_hour._set_col_header_text(0, 2, xLanguage.Get_Text("OK"));
				grid_hour_hour._set_col_header_text(0, 3, xLanguage.Get_Text("NG"));
				grid_hour_hour._set_col_header_text(0, 4, xLanguage.Get_Text("Yield"));

				grid_hour_reason._set_row_header_text(0, 0, xLanguage.Get_Text("Type"));
				nrow = 0;
				foreach (string strinspection_type in m_config.inspection_type)	grid_hour_reason._set_row_header_text(++nrow, 0, xLanguage.Get_Text(strinspection_type));
				grid_hour_reason._set_row_header_text(m_config.inspection_type.Count + 1, 0, xLanguage.Get_Text("Total"));
				
				lb_hour_eqp.Text								= xLanguage.Get_Text("Yield_By_Equipment");
				lb_hour_hour.Text								= xLanguage.Get_Text("Yield_By_Hour");

				lb_hour_lotid.Text								= xLanguage.Get_Text("LOT_ID");
				lb_hour_recipe.Text								= xLanguage.Get_Text("RECIPE");

				if (lb_hour_reason.Text.IndexOf("???") > 0 ||
					grid_hour_reason._row_active() < 1)	lb_hour_reason.Text	= string.Format("{0} [???]", xLanguage.Get_Text("Reason"));
				else
				{
					string strinspection_type			= grid_hour_reason._get_row_header_text(grid_hour_reason._row_active(), 0);
					lb_hour_reason.Text					= string.Format("{0} [{1}]", xLanguage.Get_Text("Reason"), xCommon.Get_Inspection_Type(strinspection_type));
				}

				foreach (KeyValuePair<string, int> key_value in m_dthour_reason_type_to_col_no)
				{
					grid_hour_reason._set_col_header_text(0, key_value.Value, xCommon.Get_Reason_Code(key_value.Key));
				}
				#endregion

				#region Time
				lb_time_start.Text								= xLanguage.Get_Text("Start");
				lb_time_end.Text								= xLanguage.Get_Text("End");

				btn_time_data_search.Text						= xLanguage.Get_Text("Data_Search");

				btn_time_export.Text							= xLanguage.Get_Text("Export");

				rdo_time_export_csv.Text						= xLanguage.Get_Text("Export_CSV");
				rdo_time_export_excel.Text						= xLanguage.Get_Text("Export_Excel");
				
				ck_time_chart_reason_ok_display.Text			= xLanguage.Get_Text("Chart_Reason_OK_Display");
				ck_time_chart_reason_all_display.Text			= xLanguage.Get_Text("Chart_Reason_All_Display");
				ck_time_chart_reason_not_define_exclude.Text	= xLanguage.Get_Text("Chart_Reason_Not_Define_Exclude");

				lb_time_limit_search.Text						= xLanguage.Get_Text("Limit_Hour") + string.Format("\n[{0}]", m_config.search_time_limit_hour);

				grid_time_eqp._set_col_header_text(0, 0, xLanguage.Get_Text("EQP_No"));
				grid_time_eqp._set_col_header_text(0, 1, xLanguage.Get_Text("Input"));
				grid_time_eqp._set_col_header_text(0, 2, xLanguage.Get_Text("OK"));
				grid_time_eqp._set_col_header_text(0, 3, xLanguage.Get_Text("NG"));
				grid_time_eqp._set_col_header_text(0, 4, xLanguage.Get_Text("Yield"));

				grid_time_reason._set_row_header_text(0, 0, xLanguage.Get_Text("Type"));
				nrow = 0;
				foreach (string strinspection_type in m_config.inspection_type)	grid_time_reason._set_row_header_text(++nrow, 0, xLanguage.Get_Text(strinspection_type));
				grid_time_reason._set_row_header_text(m_config.inspection_type.Count + 1, 0, xLanguage.Get_Text("Total"));
				
				lb_time_eqp.Text								= xLanguage.Get_Text("Yield_By_Equipment");

				lb_time_lotid.Text								= xLanguage.Get_Text("LOT_ID");
				lb_time_recipe.Text								= xLanguage.Get_Text("RECIPE");

				if (lb_time_reason.Text.IndexOf("???") > 0 ||
					grid_time_reason._row_active() < 1)	lb_time_reason.Text	= string.Format("{0} [???]", xLanguage.Get_Text("Reason"));
				else
				{
					string strinspection_type	= grid_time_reason._get_row_header_text(grid_time_reason._row_active(), 0);
					lb_time_reason.Text			= string.Format("{0} [{1}]", xLanguage.Get_Text("Reason"), xCommon.Get_Inspection_Type(strinspection_type));
				}

				foreach (KeyValuePair<string, int> key_value in m_dttime_reason_type_to_col_no)
				{
					grid_time_reason._set_col_header_text(0, key_value.Value, xCommon.Get_Reason_Code(key_value.Key));
				}
				#endregion

				m_popup_progress.LanguageChange();
				m_popup_reason_single.LanguageChange();
				m_popup_reason_multi.LanguageChange();
				m_popup_graph.LanguageChange();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.LanguageChange() Fail");
			}
        }

		private void	Main_Load(object sender, EventArgs e)
		{
			m_xlog._Set_Start("log\\", xLog.teINTERVAL.HOUR, xLog.teHEADER.TIME, 30, true);

			try
			{
				string strpath_file_config;
				m_xpath._Make_Path("config.json", out strpath_file_config);
				if (m_xpath._Is_File(strpath_file_config) < 0)
				{
					throw new Exception(string.Format("File Path : {0}\nFile not exist", strpath_file_config));
				}

				using (StreamReader sr = new StreamReader(strpath_file_config, Encoding.Default))
				{
					string strconfig = sr.ReadToEnd();

					m_config = JsonConvert.DeserializeObject<JSON_CONFIG>(strconfig);
				}

				#region Windows 자격 증명 등록
				if (m_config.nas_use == true)
				{
					string strerror;
					List<string> ltoption;
					xUtility_CMD xcmd = new xUtility_CMD();
					foreach (JSON_EQP_INFO json in m_config.eqp_info)	
					{
						xcmd._Set_CMD(string.Format("cmdkey /delete:{0}", json.nas_name), out strerror, out ltoption);
						xcmd._Set_CMD(string.Format("cmdkey /add:{0} /user:{1} /pass:{2}", json.nas_name, json.nas_user, json.nas_password), out strerror, out ltoption);
					}
				}
				#endregion
				
				Control_Location_Size_Change();
				Variable_Initialize();
				Control_Initialize();

				m_xpath._Make_Path("setting.ini", out m_strpath_setting);
				if (m_xpath._Is_File(m_strpath_setting) > 0)	Setting_Read();

				m_xdb._Start(m_xlog, m_config.ignore_reason_type, m_config.field_name_date, m_config.field_name_lot_id, m_config.field_name_recipe, m_config.field_name_press_die);
				m_popup_progress._Start(this, m_xlog);
				m_popup_reason_single._Start(this, m_xlog, m_ltimage_get_field_name_single, m_config.field_name_numerical_value, m_config.nas_use);
				m_popup_reason_multi._Start(this, m_xlog, m_ltimage_get_field_name_multi, m_config.field_name_numerical_value, m_config.nas_use, m_dtinspection_type_to_picturebox);
				m_popup_graph._Start(this, m_xlog, m_dteqp_no_to_info.Keys.ToList(), ref m_tscolor);

				if (m_config.language_use == true) cb_language.SelectedIndex = m_nlanguage_index;

                int nrow = 0;
                foreach (KeyValuePair<string, JSON_EQP_INFO> key_value in m_dteqp_no_to_info)
                {
                    Task.Run(() => Task_DB_Ping_Start(++nrow, key_value.Value));
                    Thread.Sleep(10);
                }

                Task.Run(() => Task_DB_Ping());
            }
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Main_Load() Fail");
			}
		}

		private void	Main_FormClosing(object sender, FormClosingEventArgs e)
		{
			try
			{
				Setting_Write();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.pic_exit_Click() Fail");
			}
		}



		private void	btn_eqp_no_all_checked_Click(object sender, EventArgs e)
		{
			try
			{
				for (int nrow = 1; nrow < grid_eqp_no._Count_Row; nrow++)	grid_eqp_no._set_checkbox_checked(nrow, 0, true);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.btn_eqp_no_all_checked_Click() Fail");
			}
		}
		 
		private void	btn_eqp_no_all_unchecked_Click(object sender, EventArgs e)
		{
			try
			{
				for (int nrow = 1; nrow < grid_eqp_no._Count_Row; nrow++)	grid_eqp_no._set_checkbox_checked(nrow, 0, false);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.btn_eqp_no_all_unchecked_Click() Fail");
			}
		}

		private void	btn_color_setting_Click(object sender, EventArgs e)
		{
			try
			{
				if (m_popup_graph.Visible != true)	m_popup_graph.Show(this);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.btn_color_setting_Click() Fail");
			}
		}



		private void	lb_main_title_MouseDown(object sender, MouseEventArgs e)
		{
			try
			{
				m_bscreen_move		= true;
				m_ptlocation_screen	= this.Location;
				m_ptlocation_cursor	= Cursor.Position;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.lb_main_title_MouseDown() Fail");
			}
		}

		private void	lb_main_title_MouseUp(object sender, MouseEventArgs e)
		{
			try
			{
				m_bscreen_move = false;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.lb_main_title_MouseUp() Fail");
			}
		}

		private void	lb_main_title_MouseMove(object sender, MouseEventArgs e)
		{
			try
			{
				if (m_bscreen_move == true)	this.Location = new System.Drawing.Point(m_ptlocation_screen.X + (Cursor.Position.X - m_ptlocation_cursor.X), m_ptlocation_screen.Y + (Cursor.Position.Y - m_ptlocation_cursor.Y));
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.lb_main_title_MouseMove() Fail");
			}
		}

		private void	lb_main_title_DoubleClick(object sender, EventArgs e)
		{
			try
			{
				this.Location = new System.Drawing.Point(m_config.screen_location[0], m_config.screen_location[1]);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.lb_main_title_DoubleClick() Fail");
			}
		}



		private void	pic_exit_Click(object sender, EventArgs e)
		{
			try
			{
				this.Close();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.pic_exit_Click() Fail");
			}
		}

		private void	pic_min_Click(object sender, EventArgs e)
		{
			try
			{
				this.WindowState = FormWindowState.Minimized;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.pic_min_Click() Fail");
			}
		}



		private void	cb_language_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				//Lang.LanguageManager.SetLanguage((Lang.LanguageManager.LANGUAGE)cb_language.SelectedIndex);
				switch (cb_language.SelectedIndex)
				{
					case 0: xLanguage.ptLANGUAGE = xLanguage.teLANGUAGE.ENGLISH;	break;
					case 1: xLanguage.ptLANGUAGE = xLanguage.teLANGUAGE.KOREAN;		break;
					case 2: xLanguage.ptLANGUAGE = xLanguage.teLANGUAGE.CHINESE;	break;
				}
				m_xini_file._Set_Data(m_strpath_setting, "Language", "Language", cb_language.SelectedIndex.ToString());
				LanguageChange();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.cb_language_SelectedIndexChanged() Fail");
			}
		}



		private int		Control_Location_Size_Change()
		{
			try
			{
				this.Size							= new Size(m_config.screen_size[0], m_config.screen_size[1]);
				this.Location						= new System.Drawing.Point(m_config.screen_location[0], m_config.screen_location[1]);



				lb_main_title.Location				= new System.Drawing.Point(2, 2);
				lb_main_title.Size					= new Size(this.Width - 4, lb_main_title.Height);

				pic_exit.Location					= new System.Drawing.Point(lb_main_title.Location.X + lb_main_title.Width - pic_exit.Width - 4, lb_main_title.Location.Y + 4);
				pic_min.Location					= new System.Drawing.Point(pic_exit.Location.X - pic_min.Width - 2, pic_exit.Location.Y);

				if (m_config.language_use == true)
				{
					cb_language.Location			= new System.Drawing.Point(pic_min.Location.X - cb_language.Width - 30, (lb_main_title.Height - cb_language.Height) / 2 + 4);
					lb_language.Location			= new System.Drawing.Point(cb_language.Location.X - lb_language.Width, lb_language.Location.Y);

					btn_graph_setting.Location		= new System.Drawing.Point(lb_language.Location.X - btn_graph_setting.Width - 30, btn_graph_setting.Location.Y + 1);
				}
				else
				{
					cb_language.Visible				= false;
					lb_language.Visible				= false;

					btn_graph_setting.Location		= new System.Drawing.Point(pic_min.Location.X - btn_graph_setting.Width - 30, btn_graph_setting.Location.Y + 1);
				}

				btn_eqp_no_all_unchecked.Location	= new System.Drawing.Point(2, this.Height - 2 - btn_eqp_no_all_unchecked.Height);
				btn_eqp_no_all_checked.Location		= new System.Drawing.Point(2, btn_eqp_no_all_unchecked.Location.Y - 2 - btn_eqp_no_all_checked.Height);

				grid_eqp_no.Location				= new System.Drawing.Point(2, lb_main_title.Location.Y + lb_main_title.Height + 3);
				grid_eqp_no.Size					= new Size(grid_eqp_no.Width, btn_eqp_no_all_checked.Location.Y - grid_eqp_no.Location.Y - 2);



				tab.Location						= new System.Drawing.Point(grid_eqp_no.Location.X + grid_eqp_no.Width + 5, grid_eqp_no.Location.Y);
				tab.Size							= new Size(this.Width - tab.Location.X - 2, this.Height - tab.Location.Y - 2);
				tab.ItemSize						= new Size((tab.Width - 50) / 5, tab.ItemSize.Height);

				

				gb_barcode.Size						= new Size(tab.Width - (gb_barcode.Location.X * 2) - 8, gb_barcode.Height);

				grid_barcode_search_result.Location	= new System.Drawing.Point(gb_barcode.Location.X, gb_barcode.Location.Y + gb_barcode.Height + 5);
				grid_barcode_search_result.Size		= new Size(grid_barcode_data.Width, grid_barcode_search_result.Height);

				grid_barcode_data.Location			= new System.Drawing.Point(gb_barcode.Location.X,grid_barcode_search_result.Location.Y + grid_barcode_search_result.Height + 5);
				grid_barcode_data.Size				= new Size(grid_barcode_data.Width, tab.ClientSize.Height - grid_barcode_data.Location.Y - 42);

				List<string> ltinspection_type		= new List<string>();
				int npicture_box_control_count		= m_config.inspection_type.Count + ((string.IsNullOrWhiteSpace(m_config.field_name_cell_id_bcr) == true || m_config.bcr_use != true) ? 0 : 1);
				for (int nindex = 0; nindex < npicture_box_control_count; nindex++)
				{
					if (nindex < m_config.inspection_type.Count &&
						m_config.image_show[nindex] != true)	continue;

					EF.Controls.PictureBox_Extend xpic	= new EF.Controls.PictureBox_Extend();

					page_barcode.Controls.Add(xpic);

					xpic._BackColor						= System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
					xpic._Height_Control_Interval		= 2;
					xpic._Image							= null;
					xpic._Image_File					= "";
					xpic._Label_Font					= new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
					xpic._Label_ForeColor				= System.Drawing.Color.Yellow;
					xpic._Label_Height					= 20;
					xpic._Label_Show					= true;
					xpic._Label_Title					= string.Format("Image : {0}", nindex < m_config.inspection_type.Count ? m_config.inspection_type[nindex] : xCommon.cBCR);
					xpic.AutoSizeMode					= System.Windows.Forms.AutoSizeMode.GrowAndShrink;
					xpic.BackColor						= System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
					xpic.Font							= new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
					xpic.Name							= string.Format("xpic_{0}", nindex < m_config.inspection_type.Count ? m_config.inspection_type[nindex] : xCommon.cBCR);

					if (nindex < m_config.inspection_type.Count)	
					{
						m_dtinspection_type_to_picturebox[m_config.inspection_type[nindex]] = xpic;
						ltinspection_type.Add(m_config.inspection_type[nindex]);
					}
				}

                int nline_totoal = 2;
                int nimage_heigth = 350;
                
				m_dtinspection_type_to_picturebox[ltinspection_type[0]].Size = new Size(nimage_heigth, nimage_heigth);
                m_dtinspection_type_to_picturebox[ltinspection_type[0]].Location = new System.Drawing.Point(grid_barcode_search_result.Location.X + grid_barcode_search_result.Width +10 , grid_barcode_search_result.Location.Y);

                m_dtinspection_type_to_picturebox[ltinspection_type[1]].Size = m_dtinspection_type_to_picturebox[ltinspection_type[0]].Size;
                m_dtinspection_type_to_picturebox[ltinspection_type[1]].Location = new System.Drawing.Point(m_dtinspection_type_to_picturebox[ltinspection_type[0]].Location.X + nimage_heigth , m_dtinspection_type_to_picturebox[ltinspection_type[0]].Location.Y);

				m_dtinspection_type_to_picturebox[ltinspection_type[2]].Size = m_dtinspection_type_to_picturebox[ltinspection_type[0]].Size;
				m_dtinspection_type_to_picturebox[ltinspection_type[2]].Location = new System.Drawing.Point(m_dtinspection_type_to_picturebox[ltinspection_type[1]].Location.X + nimage_heigth, m_dtinspection_type_to_picturebox[ltinspection_type[0]].Location.Y);

				m_dtinspection_type_to_picturebox[ltinspection_type[3]].Size = m_dtinspection_type_to_picturebox[ltinspection_type[0]].Size;
				m_dtinspection_type_to_picturebox[ltinspection_type[3]].Location = new System.Drawing.Point(m_dtinspection_type_to_picturebox[ltinspection_type[2]].Location.X + nimage_heigth, m_dtinspection_type_to_picturebox[ltinspection_type[0]].Location.Y);

				m_dtinspection_type_to_picturebox[ltinspection_type[4]].Size = m_dtinspection_type_to_picturebox[ltinspection_type[0]].Size;
				m_dtinspection_type_to_picturebox[ltinspection_type[4]].Location = new System.Drawing.Point(m_dtinspection_type_to_picturebox[ltinspection_type[0]].Location.X,	m_dtinspection_type_to_picturebox[ltinspection_type[0]].Location.Y + nimage_heigth + 10);

				m_dtinspection_type_to_picturebox[ltinspection_type[5]].Size = m_dtinspection_type_to_picturebox[ltinspection_type[0]].Size;
				m_dtinspection_type_to_picturebox[ltinspection_type[5]].Location = new System.Drawing.Point(m_dtinspection_type_to_picturebox[ltinspection_type[1]].Location.X, m_dtinspection_type_to_picturebox[ltinspection_type[0]].Location.Y + nimage_heigth + 10);

				m_dtinspection_type_to_picturebox[ltinspection_type[6]].Size = m_dtinspection_type_to_picturebox[ltinspection_type[0]].Size;
				m_dtinspection_type_to_picturebox[ltinspection_type[6]].Location = new System.Drawing.Point(m_dtinspection_type_to_picturebox[ltinspection_type[2]].Location.X, m_dtinspection_type_to_picturebox[ltinspection_type[0]].Location.Y + nimage_heigth + 10);

				m_dtinspection_type_to_picturebox[ltinspection_type[7]].Size = m_dtinspection_type_to_picturebox[ltinspection_type[0]].Size;
				m_dtinspection_type_to_picturebox[ltinspection_type[7]].Location = new System.Drawing.Point(m_dtinspection_type_to_picturebox[ltinspection_type[3]].Location.X, m_dtinspection_type_to_picturebox[ltinspection_type[0]].Location.Y + nimage_heigth + 10);

				//gb_lotid.Size						= gb_barcode.Size;

				grid_process_eqp.Location			= grid_barcode_search_result.Location;
				grid_process_eqp.Size				= new Size(grid_process_eqp.Width, grid_barcode_data.Location.Y + grid_barcode_data.Height - grid_barcode_search_result.Location.Y);
				
				grid_process_info.Location			= new System.Drawing.Point(grid_process_eqp.Location.X + grid_process_eqp.Width + 2, grid_process_eqp.Location.Y);
				grid_process_info.Size				= new Size(grid_process_info.Width, grid_process_eqp.Height);
				
				grid_process_reason.Location		= new System.Drawing.Point(grid_process_info.Location.X + grid_process_info.Width + 2, grid_process_eqp.Location.Y);
				grid_process_reason.Size			= new Size(gb_lotid.Width - grid_process_reason.Location.X + 3, 30 + 24 * (m_config.inspection_type.Count + 1) + 2);
				
				int nchart_height					= (grid_process_eqp.Height - grid_process_reason.Height - 9) / 3;
				cv_process_reason.Size				= new Size(grid_process_reason.Width, nchart_height);
				cv_process_reason.Location			= new System.Drawing.Point(grid_process_reason.Location.X, grid_process_eqp.Location.Y + grid_process_eqp.Height - nchart_height);
				
				cv_process_info.Size				= cv_process_reason.Size;
				cv_process_info.Location			= new System.Drawing.Point(grid_process_reason.Location.X, cv_process_reason.Location.Y - nchart_height - 2);
				
				cv_process_eqp.Size					= cv_process_reason.Size;
				cv_process_eqp.Location				= new System.Drawing.Point(grid_process_reason.Location.X, cv_process_info.Location.Y - nchart_height - 2);
				
				lb_process_eqp.Size					= new Size(cv_process_eqp.Width - 2, lb_process_eqp.Height);
				lb_process_eqp.Location				= new System.Drawing.Point(cv_process_eqp.Location.X + 1, cv_process_eqp.Location.Y + cv_process_eqp.Height - lb_process_eqp.Height);
				
				lb_process_info.Size				= lb_process_eqp.Size;
				lb_process_info.Location			= new System.Drawing.Point(cv_process_eqp.Location.X + 1, cv_process_info.Location.Y + cv_process_info.Height - lb_process_info.Height);
				
				lb_process_reason.Size				= lb_process_eqp.Size;
				lb_process_reason.Location			= new System.Drawing.Point(cv_process_eqp.Location.X + 1, cv_process_reason.Location.Y + cv_process_reason.Height - lb_process_reason.Height);
				
				btn_process_data_search.Location	= new System.Drawing.Point(pn_lotid_add_condition.Location.X + pn_lotid_add_condition.Width + 3, btn_process_data_search.Location.Y);
				lb_process_error.Location			= new System.Drawing.Point(btn_process_data_search.Location.X + btn_process_data_search.Width + 3, lb_process_error.Location.Y);

				lb_process_limit_search.Location	= new System.Drawing.Point(gb_lotid.Width - lb_process_limit_search.Width - 5, lb_process_limit_search.Location.Y);



				gb_date.Size						= gb_barcode.Size;

				grid_date_eqp.Location				= grid_process_eqp.Location;
				grid_date_eqp.Size					= new Size(grid_process_eqp.Width, grid_process_eqp.Height);

				grid_date_date.Location				= new System.Drawing.Point(grid_date_eqp.Location.X + grid_date_eqp.Width + 2, grid_date_eqp.Location.Y);
				grid_date_date.Size					= new Size(grid_date_date.Width, grid_date_eqp.Height);

				grid_date_reason.Location			= new System.Drawing.Point(grid_date_date.Location.X + grid_date_date.Width + 2, grid_date_eqp.Location.Y);
				grid_date_reason.Size				= new Size(gb_date.Width - grid_date_reason.Location.X + 3, 30 + 24 * (m_config.inspection_type.Count + 1) + 2);

				nchart_height						= (grid_date_eqp.Height - grid_date_reason.Height - 9) / 3;
				cv_date_reason.Size					= new Size(grid_date_reason.Width, nchart_height);
				cv_date_reason.Location				= new System.Drawing.Point(grid_date_reason.Location.X, grid_date_eqp.Location.Y + grid_date_eqp.Height - nchart_height);
				
				cv_date_date.Size					= cv_date_reason.Size;
				cv_date_date.Location				= new System.Drawing.Point(grid_date_reason.Location.X, cv_date_reason.Location.Y - nchart_height - 2);
				
				cv_date_eqp.Size					= cv_date_reason.Size;
				cv_date_eqp.Location				= new System.Drawing.Point(grid_date_reason.Location.X, cv_date_date.Location.Y - nchart_height - 2);

				lb_date_eqp.Size					= new Size(cv_date_eqp.Width - 2, lb_date_eqp.Height);
				lb_date_eqp.Location				= new System.Drawing.Point(cv_date_eqp.Location.X + 1, cv_date_eqp.Location.Y + cv_date_eqp.Height - lb_date_eqp.Height);

				lb_date_date.Size					= lb_date_eqp.Size;
				lb_date_date.Location				= new System.Drawing.Point(cv_date_eqp.Location.X + 1, cv_date_date.Location.Y + cv_date_date.Height - lb_date_date.Height);

				lb_date_reason.Size					= lb_date_eqp.Size;
				lb_date_reason.Location				= new System.Drawing.Point(cv_date_eqp.Location.X + 1, cv_date_reason.Location.Y + cv_date_reason.Height - lb_date_reason.Height);

				btn_date_data_search.Location		= new System.Drawing.Point(txt_date_lotid.Location.X + txt_date_lotid.Width + 3, btn_date_data_search.Location.Y);
				lb_date_error.Location				= new System.Drawing.Point(btn_date_data_search.Location.X + btn_date_data_search.Width + 3, lb_date_error.Location.Y);

				lb_date_limit_search.Location		= new System.Drawing.Point(gb_date.Width - lb_date_limit_search.Width - 5, lb_date_limit_search.Location.Y);



				gb_hour.Size						= gb_barcode.Size;

				grid_hour_eqp.Location				= grid_process_eqp.Location;
				grid_hour_eqp.Size					= new Size(grid_process_eqp.Width, grid_process_eqp.Height);

				grid_hour_hour.Location				= new System.Drawing.Point(grid_hour_eqp.Location.X + grid_hour_eqp.Width + 2, grid_hour_eqp.Location.Y);
				grid_hour_hour.Size					= new Size(grid_hour_hour.Width, grid_hour_eqp.Height);

				grid_hour_reason.Location			= new System.Drawing.Point(grid_hour_hour.Location.X + grid_hour_hour.Width + 2, grid_hour_eqp.Location.Y);
				grid_hour_reason.Size				= new Size(gb_hour.Width - grid_hour_reason.Location.X + 3, 30 + 24 * (m_config.inspection_type.Count + 1) + 2);

				cv_hour_reason.Size					= new Size(grid_hour_reason.Width, nchart_height);
				cv_hour_reason.Location				= new System.Drawing.Point(grid_hour_reason.Location.X, grid_hour_eqp.Location.Y + grid_hour_eqp.Height - nchart_height);
				
				cv_hour_hour.Size					= cv_hour_reason.Size;
				cv_hour_hour.Location				= new System.Drawing.Point(grid_hour_reason.Location.X, cv_hour_reason.Location.Y - nchart_height - 2);
				
				cv_hour_eqp.Size					= cv_hour_reason.Size;
				cv_hour_eqp.Location				= new System.Drawing.Point(grid_hour_reason.Location.X, cv_hour_hour.Location.Y - nchart_height - 2);

				lb_hour_eqp.Size					= new Size(cv_hour_eqp.Width - 2, lb_hour_eqp.Height);
				lb_hour_eqp.Location				= new System.Drawing.Point(cv_hour_eqp.Location.X + 1, cv_hour_eqp.Location.Y + cv_hour_eqp.Height - lb_hour_eqp.Height);

				lb_hour_hour.Size					= lb_hour_eqp.Size;
				lb_hour_hour.Location				= new System.Drawing.Point(cv_hour_eqp.Location.X + 1, cv_hour_hour.Location.Y + cv_hour_hour.Height - lb_hour_hour.Height);

				lb_hour_reason.Size					= lb_hour_eqp.Size;
				lb_hour_reason.Location				= new System.Drawing.Point(cv_hour_eqp.Location.X + 1, cv_hour_reason.Location.Y + cv_hour_reason.Height - lb_hour_reason.Height);

				btn_hour_data_search.Location		= new System.Drawing.Point(txt_hour_lotid.Location.X + txt_hour_lotid.Width + 3, btn_hour_data_search.Location.Y);
				lb_hour_error.Location				= new System.Drawing.Point(btn_hour_data_search.Location.X + btn_hour_data_search.Width + 3, lb_hour_error.Location.Y);

				lb_hour_limit_search.Location		= new System.Drawing.Point(gb_hour.Width - lb_hour_limit_search.Width - 5, lb_hour_limit_search.Location.Y);



				gb_time.Size						= gb_barcode.Size;

				grid_time_eqp.Location				= grid_process_eqp.Location;
				grid_time_eqp.Size					= new Size(grid_process_eqp.Width, grid_process_eqp.Height);

				grid_time_reason.Location			= new System.Drawing.Point(grid_time_eqp.Location.X + grid_time_eqp.Width + 2, grid_time_eqp.Location.Y);
				grid_time_reason.Size				= new Size(gb_time.Width - grid_time_reason.Location.X + 3, 30 + 24 * (m_config.inspection_type.Count + 1) + 2);

				cv_time_reason.Size					= new Size(grid_time_reason.Width, (int)(nchart_height * 1.5));
				cv_time_reason.Location				= new System.Drawing.Point(grid_time_reason.Location.X, grid_time_eqp.Location.Y + grid_time_eqp.Height - (int)(nchart_height * 1.5));
				
				cv_time_eqp.Size					= cv_time_reason.Size;
				cv_time_eqp.Location				= new System.Drawing.Point(grid_time_reason.Location.X, cv_time_reason.Location.Y - (int)(nchart_height * 1.5) - 2);

				lb_time_eqp.Size					= new Size(cv_time_eqp.Width - 2, lb_time_eqp.Height);
				lb_time_eqp.Location				= new System.Drawing.Point(cv_time_eqp.Location.X + 1, cv_time_eqp.Location.Y + cv_time_eqp.Height - lb_time_eqp.Height);

				lb_time_reason.Size					= lb_time_eqp.Size;
				lb_time_reason.Location				= new System.Drawing.Point(cv_time_eqp.Location.X + 1, cv_time_reason.Location.Y + cv_time_reason.Height - lb_time_reason.Height);

				btn_time_data_search.Location		= new System.Drawing.Point(txt_time_lotid.Location.X + txt_time_lotid.Width + 3, btn_time_data_search.Location.Y);
				lb_time_error.Location				= new System.Drawing.Point(btn_time_data_search.Location.X + btn_time_data_search.Width + 3, lb_time_error.Location.Y);

				lb_time_limit_search.Location		= new System.Drawing.Point(gb_time.Width - lb_time_limit_search.Width - 5, lb_time_limit_search.Location.Y);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Control_Location_Size_Change() Fail");
				return -1;
			}
			return 1;
		}

		private int		Variable_Initialize()
		{
			try
			{
				m_ltcolor_reason_all_layer.Add(0xff0000);
				m_ltcolor_reason_all_layer.Add(0x00ff00);
				m_ltcolor_reason_all_layer.Add(0x0000ff);
				m_ltcolor_reason_all_layer.Add(0xff00ff);
				m_ltcolor_reason_all_layer.Add(0x00ffff);

				if (string.IsNullOrWhiteSpace(m_config.field_name_inner_id) != true)	m_ltimage_get_field_name_single.Add(m_config.field_name_inner_id);
				if (string.IsNullOrWhiteSpace(m_config.field_name_cell_id_bcr) != true) m_ltimage_get_field_name_single.Add(m_config.field_name_cell_id_bcr);
				if (string.IsNullOrWhiteSpace(m_config.field_name_tray_id) != true)		m_ltimage_get_field_name_single.Add(m_config.field_name_tray_id);
				if (string.IsNullOrWhiteSpace(m_config.field_name_lot_id) != true)		m_ltimage_get_field_name_single.Add(m_config.field_name_lot_id);
				if (string.IsNullOrWhiteSpace(m_config.field_name_recipe) != true)		m_ltimage_get_field_name_single.Add(m_config.field_name_recipe);
				if (string.IsNullOrWhiteSpace(m_config.field_name_pin_number) != true)	m_ltimage_get_field_name_single.Add(m_config.field_name_pin_number);

				if (string.IsNullOrWhiteSpace(m_config.field_name_inner_id) != true)	m_ltimage_get_field_name_multi.Add(m_config.field_name_inner_id);
				if (string.IsNullOrWhiteSpace(m_config.field_name_cell_id_bcr) != true) m_ltimage_get_field_name_multi.Add(m_config.field_name_cell_id_bcr);
				if (string.IsNullOrWhiteSpace(m_config.field_name_tray_id) != true)		m_ltimage_get_field_name_multi.Add(m_config.field_name_tray_id);
				if (string.IsNullOrWhiteSpace(m_config.field_name_lot_id) != true)		m_ltimage_get_field_name_multi.Add(m_config.field_name_lot_id);
				if (string.IsNullOrWhiteSpace(m_config.field_name_recipe) != true)		m_ltimage_get_field_name_multi.Add(m_config.field_name_recipe);
				if (string.IsNullOrWhiteSpace(m_config.field_name_pin_number) != true)	m_ltimage_get_field_name_multi.Add(m_config.field_name_pin_number);

				int nindex = 0;
				foreach (string strreason in m_config.field_name_reason)	
				{
					m_ltimage_get_field_name_multi.Add(strreason);
					m_dtkey_to_index[strreason] = nindex;
					nindex++;
				}

				nindex = 0;
				foreach (string strdetail_reason in m_config.field_name_detail_reason)	
				{
					m_ltimage_get_field_name_multi.Add(strdetail_reason);
					m_dtkey_to_index[strdetail_reason] = nindex;
					nindex++;
				}

				nindex = 0;
				foreach (string strjudge in m_config.field_name_judge)		
				{
					m_ltimage_get_field_name_multi.Add(strjudge);
					m_dtkey_to_index[strjudge] = nindex;
					nindex++;
				}
				if (string.IsNullOrWhiteSpace(m_config.field_name_cell_id_bcr) != true) m_ltimage_get_field_name_multi.Add(m_config.field_name_cell_id_bcr);

				nindex = 0;
				foreach (string strtype in m_config.inspection_type)		
				{
					m_dtkey_to_index[strtype]						= nindex;
					m_dtinspection_type_to_field_reason[strtype]	= m_config.field_name_reason[nindex];
					nindex++;
				}


				Dictionary<string, JSON_EQP_INFO> dteqp_no_to_info = new Dictionary<string, JSON_EQP_INFO>();
				foreach (JSON_EQP_INFO json in m_config.eqp_info)	
				{
					dteqp_no_to_info[json.eqp_no] = json;
				}
				List<string> lteqp_no = dteqp_no_to_info.Keys.ToList();
				lteqp_no.Sort();
				foreach (string streqp_no in lteqp_no)	m_dteqp_no_to_info[streqp_no] = dteqp_no_to_info[streqp_no];

				for (nindex = 0; nindex < m_config.table_main_delete_text.Count; nindex++)
				{
					m_dttable_main_date_format_text_change[m_config.table_main_delete_text[nindex]] = string.Format("{0}{0}{0}", Encoding.Default.GetString(new byte[1]{(byte)(65 + nindex) }));
				}

				foreach (string streqp_no in lteqp_no)	m_tscolor.dteqp_no_to_color[streqp_no] = m_color_default;



				if (string.IsNullOrWhiteSpace(m_config.field_name_date) != true)		m_ltprocess_sub_data_field_name.Add(m_config.field_name_date);
				if (string.IsNullOrWhiteSpace(m_config.field_name_lot_id) != true)		m_ltprocess_sub_data_field_name.Add(m_config.field_name_lot_id);
				if (string.IsNullOrWhiteSpace(m_config.field_name_recipe) != true)		m_ltprocess_sub_data_field_name.Add(m_config.field_name_recipe);
				if (string.IsNullOrWhiteSpace(m_config.field_name_press_die) != true)	m_ltprocess_sub_data_field_name.Add(m_config.field_name_press_die);
				if (string.IsNullOrWhiteSpace(m_config.field_name_temp) != true)		m_ltprocess_sub_data_field_name.Add(m_config.field_name_temp);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Variable_Initialize() Fail");
				return -1;
			}
			return 1;
		}
		
		private int		Control_Initialize()
		{
			try
			{
				rdo_process_press.Enabled	= string.IsNullOrWhiteSpace(m_config.field_name_press_die) != true;

				grid_eqp_no._Count_Row	= 1;
				foreach (KeyValuePair<string, JSON_EQP_INFO> key_value in m_dteqp_no_to_info)
				{
					grid_eqp_no._row_insert();
					grid_eqp_no._set_checkbox_text(grid_eqp_no._Count_Row - 1, 0, key_value.Key);
				}
				


				XYChart chart_initialize	= new XYChart(cv_process_eqp.Width - 2, cv_process_eqp.Height - 2);
				cv_process_eqp.Chart		= chart_initialize;
				
				chart_initialize			= new XYChart(cv_process_info.Width - 2, cv_process_info.Height - 2);
				cv_process_info.Chart		= chart_initialize;
				
				chart_initialize			= new XYChart(cv_process_reason.Width - 2, cv_process_reason.Height - 2);
				cv_process_reason.Chart		= chart_initialize;

				chart_initialize			= new XYChart(cv_date_eqp.Width - 2, cv_date_eqp.Height - 2);
				cv_date_eqp.Chart			= chart_initialize;
				
				chart_initialize			= new XYChart(cv_date_date.Width - 2, cv_date_date.Height - 2);
				cv_date_date.Chart			= chart_initialize;
				
				chart_initialize			= new XYChart(cv_date_reason.Width - 2, cv_date_reason.Height - 2);
				cv_date_reason.Chart		= chart_initialize;

				chart_initialize			= new XYChart(cv_hour_eqp.Width - 2, cv_hour_eqp.Height - 2);
				cv_hour_eqp.Chart			= chart_initialize;
				
				chart_initialize			= new XYChart(cv_hour_hour.Width - 2, cv_hour_hour.Height - 2);
				cv_hour_hour.Chart			= chart_initialize;
				
				chart_initialize			= new XYChart(cv_hour_reason.Width - 2, cv_hour_reason.Height - 2);
				cv_hour_reason.Chart		= chart_initialize;

				chart_initialize			= new XYChart(cv_time_eqp.Width - 2, cv_time_eqp.Height - 2);
				cv_time_eqp.Chart			= chart_initialize;
				
				chart_initialize			= new XYChart(cv_time_reason.Width - 2, cv_time_reason.Height - 2);
				cv_time_reason.Chart		= chart_initialize;



				grid_barcode_data._col_width(0, grid_barcode_data.Width / 2 - 10);
				grid_barcode_data._col_width(1, grid_barcode_data.Width / 2 - 10);



				lb_process_limit_search.Text	= string.Format("{0}\n[{1}]", xLanguage.Get_Text("Limit_Date"), m_config.search_lotid_limit_day);
				lb_date_limit_search.Text		= string.Format("{0}\n[{1}]", xLanguage.Get_Text("Limit_Date"), m_config.search_date_limit_day);
				lb_hour_limit_search.Text		= string.Format("{0}\n[{1}]", xLanguage.Get_Text("Limit_Hour"), m_config.search_hour_limit_hour);
				lb_time_limit_search.Text		= string.Format("{0}\n[{1}]", xLanguage.Get_Text("Limit_Time"), m_config.search_hour_limit_hour);



				grid_process_reason._col_width(0, m_config.grid_reason_row_header_width);
				grid_date_reason._col_width(0, m_config.grid_reason_row_header_width);
				grid_hour_reason._col_width(0, m_config.grid_reason_row_header_width);
				grid_time_reason._col_width(0, m_config.grid_reason_row_header_width);



				cb_date_recipe.Items.Clear();
				cb_hour_recipe.Items.Clear();
				cb_time_recipe.Items.Clear();
				foreach (string strrecipe in m_config.reicpe_list)
				{
					cb_date_recipe.Items.Add(strrecipe);
					cb_hour_recipe.Items.Add(strrecipe);
					cb_time_recipe.Items.Add(strrecipe);
				}
				cb_date_recipe.SelectedIndex	= 0;
				cb_hour_recipe.SelectedIndex	= 0;
				cb_time_recipe.SelectedIndex	= 0;
				


				if (m_config.test_mode == true)
				{
					dt_process_end.Value	= new DateTime(2022, 12, 31, 0, 0, 0);
					dt_process_start.Value	= dt_process_end.Value.AddDays(-1);

					dt_date_start.Value		= new DateTime(2022, 12, 30, 0, 0, 0);

					dt_hour_end.Value		= new DateTime(2022, 12, 21, 23, 0, 0);
					dt_hour_start.Value		= dt_hour_end.Value.AddHours(-23);

					dt_time_end.Value		= new DateTime(2022, 12, 21, 23, 0, 0);
					dt_time_start.Value		= dt_time_end.Value.AddHours(-23);

					//txt_barcode_data.Text	= "I1CCL050356MM5";
					txt_barcode_data.Text	= "XXCCVXX01XXXX1";
				}
				else
				{
					DateTime dt = DateTime.Now, dt_sub = DateTime.Now.AddDays(-1);
					dt_process_start.Value	= new DateTime(dt.Year,		dt.Month,		dt.Day,		m_config.search_start_hour,  0,  0);
					dt_process_end.Value	= new DateTime(dt.Year,		dt.Month,		dt.Day,		23,							 0,  0);
					
					dt_date_start.Value		= new DateTime(dt.Year,		dt.Month,		dt.Day,		m_config.search_start_hour,  0,  0);
					
					dt_hour_start.Value		= new DateTime(dt.Year,		dt.Month,		dt.Day,		m_config.search_start_hour,  0,  0);
					dt_hour_end.Value		= new DateTime(dt.Year,		dt.Month,		dt.Day,		23,							 0,  0);
					
					dt_time_start.Value		= new DateTime(dt.Year,		dt.Month,		dt.Day,		m_config.search_start_hour,  0,  0);
					dt_time_end.Value		= new DateTime(dt.Year,		dt.Month,		dt.Day,		23,							59, 59);

					//if (m_config.search_start_hour == 0)
					//{
					//	dt_process_start.Value	= new DateTime(dt.Year,		dt.Month,		dt.Day,		 0,  0,  0);
					//	dt_process_end.Value	= new DateTime(dt.Year,		dt.Month,		dt.Day,		23,  0,  0);
					//
					//	dt_date_start.Value		= new DateTime(dt.Year,		dt.Month,		dt.Day,		 0,  0,  0);
					//
					//	dt_hour_start.Value		= new DateTime(dt.Year,		dt.Month,		dt.Day,		 0,  0,  0);
					//	dt_hour_end.Value		= new DateTime(dt.Year,		dt.Month,		dt.Day,		23,  0,  0);
					//
					//	dt_time_start.Value		= new DateTime(dt.Year,		dt.Month,		dt.Day,		 0,  0,  0);
					//	dt_time_end.Value		= new DateTime(dt.Year,		dt.Month,		dt.Day,		23, 59, 59);
					//}
					//else
					//{
					//	dt_process_start.Value	= new DateTime(dt_sub.Year, dt_sub.Month,	dt_sub.Day, m_config.search_start_hour,		 0,  0);
					//	dt_process_end.Value	= new DateTime(dt.Year,		dt.Month,		dt.Day,		m_config.search_start_hour - 1,  0,  0);
					//																													 	 
					//	dt_date_start.Value		= new DateTime(dt_sub.Year, dt_sub.Month,	dt_sub.Day, m_config.search_start_hour,		 0,  0);
					//																													 	 
					//	dt_hour_start.Value		= new DateTime(dt_sub.Year, dt_sub.Month,	dt_sub.Day, m_config.search_start_hour,      0,  0);
					//	dt_hour_end.Value		= new DateTime(dt.Year,		dt.Month,		dt.Day,		m_config.search_start_hour - 1,  0,  0);
					//
					//	dt_time_start.Value		= new DateTime(dt_sub.Year, dt_sub.Month,	dt_sub.Day, m_config.search_start_hour,		 0,  0);
					//	dt_time_end.Value		= new DateTime(dt.Year,		dt.Month,		dt.Day,		m_config.search_start_hour - 1, 59, 59);
					//}
				}

				for (int nday = 1; nday <= m_config.search_date_limit_day; nday++)	cb_date_search_day.Items.Add(string.Format("{0:00}", nday));
				cb_date_search_day.SelectedIndex = 0;



				grid_process_reason._Count_Row = 1 + m_config.inspection_type.Count + 1;
				grid_date_reason._Count_Row  = 1 + m_config.inspection_type.Count + 1;
				grid_hour_reason._Count_Row  = 1 + m_config.inspection_type.Count + 1;
				grid_time_reason._Count_Row  = 1 + m_config.inspection_type.Count + 1;

				grid_process_reason._make_row_header(0, 0, "Type", m_color_grid_row_header_back, m_color_grid_row_header_fore, ContentAlignment.MiddleCenter, m_font_grid_row_header);
				grid_date_reason._make_row_header(0, 0, "Type", m_color_grid_row_header_back, m_color_grid_row_header_fore, ContentAlignment.MiddleCenter, m_font_grid_row_header);
				grid_hour_reason._make_row_header(0, 0, "Type", m_color_grid_row_header_back, m_color_grid_row_header_fore, ContentAlignment.MiddleCenter, m_font_grid_row_header);
				grid_time_reason._make_row_header(0, 0, "Type", m_color_grid_row_header_back, m_color_grid_row_header_fore, ContentAlignment.MiddleCenter, m_font_grid_row_header);

				for (int nrow = 1; nrow <= m_config.inspection_type.Count; nrow++)
				{
					grid_process_reason._make_row_header(nrow, 0, m_config.inspection_type[nrow - 1], m_color_grid_row_header_back, m_color_grid_row_header_fore, ContentAlignment.MiddleCenter, m_font_grid_row_header);
					grid_date_reason._make_row_header(nrow, 0, m_config.inspection_type[nrow - 1], m_color_grid_row_header_back, m_color_grid_row_header_fore, ContentAlignment.MiddleCenter, m_font_grid_row_header);
					grid_hour_reason._make_row_header(nrow, 0, m_config.inspection_type[nrow - 1], m_color_grid_row_header_back, m_color_grid_row_header_fore, ContentAlignment.MiddleCenter, m_font_grid_row_header);
					grid_time_reason._make_row_header(nrow, 0, m_config.inspection_type[nrow - 1], m_color_grid_row_header_back, m_color_grid_row_header_fore, ContentAlignment.MiddleCenter, m_font_grid_row_header);
				}

				grid_process_reason._make_row_header(m_config.inspection_type.Count + 1, 0, "Total", m_color_grid_row_header_back, m_color_grid_row_header_fore, ContentAlignment.MiddleCenter, m_font_grid_row_header);
				grid_date_reason._make_row_header(m_config.inspection_type.Count + 1, 0, "Total", m_color_grid_row_header_back, m_color_grid_row_header_fore, ContentAlignment.MiddleCenter, m_font_grid_row_header);
				grid_hour_reason._make_row_header(m_config.inspection_type.Count + 1, 0, "Total", m_color_grid_row_header_back, m_color_grid_row_header_fore, ContentAlignment.MiddleCenter, m_font_grid_row_header);
				grid_time_reason._make_row_header(m_config.inspection_type.Count + 1, 0, "Total", m_color_grid_row_header_back, m_color_grid_row_header_fore, ContentAlignment.MiddleCenter, m_font_grid_row_header);



				if (m_config.bcr_use != true)	tab.TabPages.RemoveAt(0);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Control_Initialize() Fail");
				return -1;
			}
			return 1;
		}

		

		private void	Setting_Write()
		{
			try
			{
				m_xini_file._Set_Data(m_strpath_setting, "Barcode", "Export",	rdo_barcode_export_csv.Checked						? "CSV" : "Excel");

				m_xini_file._Set_Data(m_strpath_setting, "LotNo", "Export",		rdo_process_export_csv.Checked						? "CSV" : "Excel");
				m_xini_file._Set_Data(m_strpath_setting, "LotNo", "Reason_OK",	ck_process_chart_reason_ok_display.Checked			? "1" : "0");
				m_xini_file._Set_Data(m_strpath_setting, "LotNo", "Reason_All",	ck_process_chart_reason_all_display.Checked			? "1" : "0");
				m_xini_file._Set_Data(m_strpath_setting, "LotNo", "Reason_Not",	ck_process_chart_reason_not_define_exclude.Checked	? "1" : "0");
				m_xini_file._Set_Data(m_strpath_setting, "LotNo", "Chart",		rdo_process_chart_type_bar.Checked					? "Bar" : "Line");

				m_xini_file._Set_Data(m_strpath_setting, "Date", "Export",		rdo_date_export_csv.Checked							? "CSV" : "Excel");
				m_xini_file._Set_Data(m_strpath_setting, "Date", "Reason_OK",	ck_date_chart_reason_ok_display.Checked				? "1" : "0");
				m_xini_file._Set_Data(m_strpath_setting, "Date", "Reason_All",	ck_date_chart_reason_all_display.Checked			? "1" : "0");
				m_xini_file._Set_Data(m_strpath_setting, "Date", "Reason_Not",	ck_date_chart_reason_not_define_exclude.Checked		? "1" : "0");
				m_xini_file._Set_Data(m_strpath_setting, "Date", "Chart",		rdo_date_chart_type_bar.Checked						? "Bar" : "Line");

				m_xini_file._Set_Data(m_strpath_setting, "Hour", "Export",		rdo_hour_export_csv.Checked							? "CSV" : "Excel");
				m_xini_file._Set_Data(m_strpath_setting, "Hour", "Reason_OK",	ck_hour_chart_reason_ok_display.Checked				? "1" : "0");
				m_xini_file._Set_Data(m_strpath_setting, "Hour", "Reason_All",	ck_hour_chart_reason_all_display.Checked			? "1" : "0");
				m_xini_file._Set_Data(m_strpath_setting, "Hour", "Reason_Not",	ck_hour_chart_reason_not_define_exclude.Checked		? "1" : "0");
				m_xini_file._Set_Data(m_strpath_setting, "Hour", "Chart",		rdo_hour_chart_type_bar.Checked						? "Bar" : "Line");

				m_xini_file._Set_Data(m_strpath_setting, "Time", "Export",		rdo_time_export_csv.Checked							? "CSV" : "Excel");
				m_xini_file._Set_Data(m_strpath_setting, "Time", "Reason_OK",	ck_time_chart_reason_ok_display.Checked				? "1" : "0");
				m_xini_file._Set_Data(m_strpath_setting, "Time", "Reason_All",	ck_time_chart_reason_all_display.Checked			? "1" : "0");
				m_xini_file._Set_Data(m_strpath_setting, "Time", "Reason_Not",	ck_time_chart_reason_not_define_exclude.Checked		? "1" : "0");

				foreach (KeyValuePair<string, Color> key_value in m_tscolor.dteqp_no_to_color)
				{
					m_xini_file._Set_Data(m_strpath_setting, "Color_EQP", key_value.Key, key_value.Value.ToArgb().ToString());
				}

				foreach (string strinspection_type in m_config.inspection_type)
				{
					m_xini_file._Set_Data(m_strpath_setting, "Color_Type", strinspection_type,	m_tscolor.dtinspection_type_to_color[strinspection_type].ToArgb().ToString());
				}

				m_xini_file._Set_Data(m_strpath_setting, "Color_Type", "Total",		m_tscolor.dtinspection_type_to_color["Total"].ToArgb().ToString());

				m_xini_file._Set_Data(m_strpath_setting, "Font", "Size",			xCommon.m_ngraph_value_font_size.ToString());
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Setting_Write() Fail");
			}
		}

		private void	Setting_Read()
		{
			try
			{
				string strvalue;
				m_xini_file._Get_Data(m_strpath_setting, "Language", "Language",out strvalue);	if (string.IsNullOrWhiteSpace(strvalue) != true)	{	m_nlanguage_index = int.Parse(strvalue);																												}

				m_xini_file._Get_Data(m_strpath_setting, "Barcode", "Export",	out strvalue);	if (string.IsNullOrWhiteSpace(strvalue) != true)	{	rdo_barcode_export_csv.Checked						= strvalue == "CSV";	rdo_barcode_export_excel.Checked	= !rdo_barcode_export_csv.Checked;		}

				m_xini_file._Get_Data(m_strpath_setting, "LotNo", "Export",		out strvalue);	if (string.IsNullOrWhiteSpace(strvalue) != true)	{	rdo_process_export_csv.Checked						= strvalue == "CSV";	rdo_process_export_excel.Checked	= !rdo_process_export_csv.Checked;		}
				m_xini_file._Get_Data(m_strpath_setting, "LotNo", "Reason_OK",	out strvalue);	if (string.IsNullOrWhiteSpace(strvalue) != true)	{	ck_process_chart_reason_ok_display.Checked			= strvalue == "1";																					}
				m_xini_file._Get_Data(m_strpath_setting, "LotNo", "Reason_All",	out strvalue);	if (string.IsNullOrWhiteSpace(strvalue) != true)	{	ck_process_chart_reason_all_display.Checked			= strvalue == "1";																					}
				m_xini_file._Get_Data(m_strpath_setting, "LotNo", "Reason_Not",	out strvalue);	if (string.IsNullOrWhiteSpace(strvalue) != true)	{	ck_process_chart_reason_not_define_exclude.Checked	= strvalue == "1";																					}
				m_xini_file._Get_Data(m_strpath_setting, "LotNo", "Chart",		out strvalue);	if (string.IsNullOrWhiteSpace(strvalue) != true)	{	rdo_process_chart_type_bar.Checked					= strvalue == "Bar";	rdo_process_chart_type_line.Checked	= !rdo_process_chart_type_bar.Checked;	}

				m_xini_file._Get_Data(m_strpath_setting, "Date", "Export",		out strvalue);	if (string.IsNullOrWhiteSpace(strvalue) != true)	{	rdo_date_export_csv.Checked							= strvalue == "CSV";	rdo_date_export_excel.Checked		= !rdo_date_export_csv.Checked;			}
				m_xini_file._Get_Data(m_strpath_setting, "Date", "Reason_OK",	out strvalue);	if (string.IsNullOrWhiteSpace(strvalue) != true)	{	ck_date_chart_reason_ok_display.Checked				= strvalue == "1";																					}
				m_xini_file._Get_Data(m_strpath_setting, "Date", "Reason_All",	out strvalue);	if (string.IsNullOrWhiteSpace(strvalue) != true)	{	ck_date_chart_reason_all_display.Checked			= strvalue == "1";																					}
				m_xini_file._Get_Data(m_strpath_setting, "Date", "Reason_Not",	out strvalue);	if (string.IsNullOrWhiteSpace(strvalue) != true)	{	ck_date_chart_reason_not_define_exclude.Checked		= strvalue == "1";																					}
				m_xini_file._Get_Data(m_strpath_setting, "Date", "Chart",		out strvalue);	if (string.IsNullOrWhiteSpace(strvalue) != true)	{	rdo_date_chart_type_bar.Checked						= strvalue == "Bar";	rdo_date_chart_type_line.Checked	= !rdo_date_chart_type_bar.Checked;		}

				m_xini_file._Get_Data(m_strpath_setting, "Hour", "Export",		out strvalue);	if (string.IsNullOrWhiteSpace(strvalue) != true)	{	rdo_hour_export_csv.Checked							= strvalue == "CSV";	rdo_hour_export_excel.Checked		= !rdo_hour_export_csv.Checked;			}
				m_xini_file._Get_Data(m_strpath_setting, "Hour", "Reason_OK",	out strvalue);	if (string.IsNullOrWhiteSpace(strvalue) != true)	{	ck_hour_chart_reason_ok_display.Checked				= strvalue == "1";																					}
				m_xini_file._Get_Data(m_strpath_setting, "Hour", "Reason_All",	out strvalue);	if (string.IsNullOrWhiteSpace(strvalue) != true)	{	ck_hour_chart_reason_all_display.Checked			= strvalue == "1";																					}
				m_xini_file._Get_Data(m_strpath_setting, "Hour", "Reason_Not",	out strvalue);	if (string.IsNullOrWhiteSpace(strvalue) != true)	{	ck_hour_chart_reason_not_define_exclude.Checked		= strvalue == "1";																					}
				m_xini_file._Get_Data(m_strpath_setting, "Hour", "Chart",		out strvalue);	if (string.IsNullOrWhiteSpace(strvalue) != true)	{	rdo_hour_chart_type_bar.Checked						= strvalue == "Bar";	rdo_hour_chart_type_line.Checked	= !rdo_hour_chart_type_bar.Checked;		}

				m_xini_file._Get_Data(m_strpath_setting, "Time", "Export",		out strvalue);	if (string.IsNullOrWhiteSpace(strvalue) != true)	{	rdo_time_export_csv.Checked							= strvalue == "CSV";	rdo_time_export_excel.Checked		= !rdo_time_export_csv.Checked;			}
				m_xini_file._Get_Data(m_strpath_setting, "Time", "Reason_OK",	out strvalue);	if (string.IsNullOrWhiteSpace(strvalue) != true)	{	ck_time_chart_reason_ok_display.Checked				= strvalue == "1";																					}
				m_xini_file._Get_Data(m_strpath_setting, "Time", "Reason_All",	out strvalue);	if (string.IsNullOrWhiteSpace(strvalue) != true)	{	ck_time_chart_reason_all_display.Checked			= strvalue == "1";																					}
				m_xini_file._Get_Data(m_strpath_setting, "Time", "Reason_Not",	out strvalue);	if (string.IsNullOrWhiteSpace(strvalue) != true)	{	ck_time_chart_reason_not_define_exclude.Checked		= strvalue == "1";																					}

				m_tscolor.dteqp_no_to_color.Clear();
				foreach (KeyValuePair<string, JSON_EQP_INFO> key_value in m_dteqp_no_to_info)
				{
					m_xini_file._Get_Data(m_strpath_setting, "Color_EQP", key_value.Key, out strvalue);			m_tscolor.dteqp_no_to_color[key_value.Key] = string.IsNullOrWhiteSpace(strvalue) != true ? Color.FromArgb(int.Parse(strvalue)) : Color.Red;
				}

				foreach (string strinspection_type in m_config.inspection_type)
				{
					m_xini_file._Get_Data(m_strpath_setting, "Color_Type", strinspection_type, out strvalue);	if (string.IsNullOrWhiteSpace(strvalue) != true)	m_tscolor.dtinspection_type_to_color[strinspection_type]	= Color.FromArgb(int.Parse(strvalue));
				}

				m_xini_file._Get_Data(m_strpath_setting, "Color_Type", "Total", out strvalue);					if (string.IsNullOrWhiteSpace(strvalue) != true)	m_tscolor.dtinspection_type_to_color["Total"]				= Color.FromArgb(int.Parse(strvalue));

				m_xini_file._Get_Data(m_strpath_setting, "Font", "Size", out strvalue);							if (string.IsNullOrWhiteSpace(strvalue) != true)	xCommon.m_ngraph_value_font_size = int.Parse(strvalue);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Setting_Read() Fail");
			}
		}
		#endregion

		#region Barcode
		private void	grid_barcode_search_result__grid_event_double_click(object sender, SourceGrid2.PositionEventArgs e)
		{
			try
			{
				if (grid_barcode_search_result._Count_Row < 2 ||
					e.Position.Row < 1)	return;

				grid_barcode_data._Count_Row	= 1;
				foreach (KeyValuePair<string, EF.Controls.PictureBox_Extend> key_value in m_dtinspection_type_to_picturebox)	key_value.Value._Image_Delete();

				Task.Run(() => Search_Barcode_Data(e.Position.Row));
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.btn_barcode_data_search_Click() Fail");
			}
		}



		private void	btn_barcode_data_search_Click(object sender, EventArgs e)
		{
			try
			{
				grid_barcode_data._Count_Row			= 1;
				grid_barcode_search_result._Count_Row	= 1;

				foreach (KeyValuePair<string, EF.Controls.PictureBox_Extend> key_value in m_dtinspection_type_to_picturebox)	key_value.Value._Image_Delete();

				if (txt_barcode_data.Text.Length != m_config.search_barcode_length)
				{
					xUtility_Ex_Msg_Box._Error(this, string.Format("{0} != {1}", xLanguage.Get_Text("Error_Msg_Barcode_Data_Length"), m_config.search_barcode_length));

					return;
				}

				btn_barcode_data_search.Enabled	= false;
				m_strsearch_condition_barcode	= txt_barcode_data.Text.Trim();

				Task.Run(() => Search_Barcode_Start());
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.btn_barcode_data_search_Click() Fail");
			}
		}

		private void	btn_barcode_export_Click(object sender, EventArgs e)
		{
			try
			{
				if (grid_barcode_data._Count_Row > 1)
				{
					if (rdo_barcode_export_excel.Checked == true)
					{
						btn_barcode_export.Enabled			= false;
						grid_barcode_search_result.Enabled	= false;

						Task.Run(() => Task_Barcode_Excel_Export());
					}
					else
					{
						StringBuilder sb = new StringBuilder();
						sb.AppendFormat("Search Barcode,{0}", m_strsearch_condition_barcode);	sb.AppendLine();	sb.AppendLine();

						sb.Append("DB Data");													sb.AppendLine();
						for (int nrow = 0; nrow < grid_barcode_data._Count_Row; nrow++)
						{
							for (int ncol = 0; ncol < grid_barcode_data._Count_Col; ncol++)
							{
								sb.Append(nrow == 0 ? grid_barcode_data._get_col_header_text(nrow, ncol) : grid_barcode_data._get_cell_text(nrow, ncol));	
								sb.Append(",");
							}

							sb.AppendLine();
						}



						List<string> ltdrive	= m_xpath._Get_Drive();
						string strpath_file		= string.Format("{0}:\\Barcode_{1}_{2}.csv", ltdrive[ltdrive.Count - 1], m_strsearch_condition_barcode, DateTime.Now.ToString("yyyyMMdd_HHmmss"));
						using (StreamWriter sw = new StreamWriter(strpath_file, false, Encoding.Default))
						{
							sw.Write(sb.ToString());
						}

						xUtility_Ex_Msg_Box._Information(this, string.Format("{0}\n{1} : {2}", xLanguage.Get_Text("CSV_Export_Success"), xLanguage.Get_Text("File_Path"), strpath_file));
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.btn_barcode_export_Click() Fail");
			}
		}



		public void		Search_Barcode_Start()
		{
			try
			{
				string strtable;
				string strjuliandate = m_strsearch_condition_barcode.Substring(6, 5);

				int nyear, ndayOfYear;

				int nyy = int.Parse(strjuliandate.Substring(0, 2));
				nyear = 2000 + nyy; 
				ndayOfYear = int.Parse(strjuliandate.Substring(2, 3));

				DateTime result = new DateTime(nyear, 1, 1).AddDays(ndayOfYear - 1);
				m_dtbarcode_start = new DateTime(result.Year, result.Month, result.Day);

				int nbarcode_search_eqp_no								= 1;
				m_strbarcode_search_eqp_no								= string.Format(m_config.eqp_no_format, nbarcode_search_eqp_no);
				JSON_EQP_INFO json										= m_dteqp_no_to_info[m_strbarcode_search_eqp_no];
				List<xCommon.tsBARCODE_RESULT_KEY> ltbarcode_result_key = new List<xCommon.tsBARCODE_RESULT_KEY>();
				for (int nadd_day = (m_config.search_barcode_length_limit_day * -1); nadd_day <= m_config.search_barcode_length_limit_day; nadd_day++)
				{
					strtable				= Get_Main_Table_Name(m_dtbarcode_start.AddDays(nadd_day));

					if (string.IsNullOrWhiteSpace(strtable) == true)	continue;

					if (m_xdb._Is_Table(json.db_ip, json.db_port, json.db_name, json.db_user, json.db_password, strtable) < 0 ||
						m_xdb._Get_Barcode_Search(json.db_ip, json.db_port, json.db_name, json.db_user, json.db_password, strtable, m_config.field_name_id, m_config.field_name_cell_id_bcr, m_config.field_name_cell_id_laser, m_strsearch_condition_barcode, ref ltbarcode_result_key) < 0)	continue;
				}

				if (ltbarcode_result_key.Count == 0)
				{
					xUtility_Ex_Msg_Box._Error(this, string.Format("'{0}' {1}", m_strsearch_condition_barcode, xLanguage.Get_Text("Not_Exist")));

					return;
				}

				this.Invoke(new MethodInvoker(delegate {	
					grid_barcode_search_result._Count_Row = ltbarcode_result_key.Count + 1;

					for (int nindex = 0; nindex < ltbarcode_result_key.Count; nindex++)
					{
						grid_barcode_search_result._set_cell_text(nindex + 1, 1, ltbarcode_result_key[nindex].strtable);
						grid_barcode_search_result._set_cell_text(nindex + 1, 2, ltbarcode_result_key[nindex].strid);
						grid_barcode_search_result._set_cell_text(nindex + 1, 3, ltbarcode_result_key[nindex].strbcr);
						//grid_barcode_search_result._set_cell_text(nindex + 1, 4, ltbarcode_result_key[nindex].strlaser);
					}
				}));
			}
			catch (Exception ex)
			{
				if (ex.Message.IndexOf("The given key was not present in the dictionary") >= 0)	xUtility_Ex_Msg_Box._Error(this, xLanguage.Get_Text("Search_Fail"));
				else																			xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Search_Barcode_Start() Fail");
			}
			finally
			{
				this.Invoke(new MethodInvoker(delegate {	btn_barcode_data_search.Enabled = true;	 }));
			}
		}

		public void		Search_Barcode_Data(int nRow)
		{
			try
			{
				JSON_EQP_INFO json			= m_dteqp_no_to_info[m_strbarcode_search_eqp_no];
				List<string> ltfield_name	= new List<string>();
				List<string> ltfield_value	= new List<string>();
				string strtable				= grid_barcode_search_result._get_cell_text(nRow, 1);
				string strid				= grid_barcode_search_result._get_cell_text(nRow, 2);
				string strbcr				= grid_barcode_search_result._get_cell_text(nRow, 3);
				//string strlaser				= grid_barcode_search_result._get_cell_text(nRow, 4);
				if (m_xdb._Get_Barcode_Data(json.db_ip, json.db_port, json.db_name, json.db_user, json.db_password, strtable, m_config.field_name_id, strid, out ltfield_name, out ltfield_value) > 0)
				{
					this.Invoke(new MethodInvoker(delegate {
						int nstart_row					= grid_barcode_data._Count_Row;
						grid_barcode_data._Count_Row	+= ltfield_name.Count;
				
						for (int nindex = 0; nindex <ltfield_name.Count; nindex++)
						{
							grid_barcode_data._set_cell_text(nstart_row + nindex, 0, xCommon.Get_Main_Field_Name(ltfield_name[nindex]));
							grid_barcode_data._set_cell_text(nstart_row + nindex, 1, ltfield_value[nindex]);
						}
					}));
				}
				else
				{
					return;
				}

				
				if (grid_barcode_data._Count_Row > 1)
				{
					if (m_config.test_mode == true)
					{
						this.Invoke(new MethodInvoker(delegate {	
							string strimage_path;
							Random rnd = new Random();
							int nnindex = rnd.Next(5);
				
							for (int nindex = 0; nindex < m_config.inspection_type.Count; nindex++)
							{
								m_xpath._Make_Path(string.Format("image\\{0}{1}.jpg", m_config.inspection_type[nindex], nnindex), out strimage_path);
								m_dtinspection_type_to_picturebox[m_config.inspection_type[nindex]]._Image_File = strimage_path;
							}
				
							m_xpath._Make_Path(string.Format("image\\bcr{0}.{1}", nnindex, m_config.bcr_image_extension), out strimage_path);
							m_dtinspection_type_to_picturebox[xCommon.cBCR]._Image_File = strimage_path;
						}));
					}
					else
					{
						string strget_field = "";
						string strinner_id = "", strcell_id = "", strtray_id = "", strlot_id = "", strrecipe = "", strpin_number = "", strlaser_marking_data = "";
						List<string> ltjudge = new List<string>();
						List<string> ltreason = new List<string>();
						List<string> ltdetail_reason = new List<string>();
				
						foreach (string strtype in m_config.inspection_type)
						{
							ltjudge.Add("");
							ltreason.Add("");
							ltdetail_reason.Add("");
						}
				
						for (int nrow = 1; nrow < ltfield_name.Count; nrow++)
						{
							strget_field = grid_barcode_data._get_cell_text(nrow, 0);
							if		(strget_field == m_config.field_name_inner_id)						strinner_id										= grid_barcode_data._get_cell_text(nrow, 1);
							else if (strget_field == m_config.field_name_cell_id_bcr)					strcell_id										= grid_barcode_data._get_cell_text(nrow, 1);
							else if (strget_field == m_config.field_name_tray_id)						strtray_id										= grid_barcode_data._get_cell_text(nrow, 1);
							else if (strget_field == m_config.field_name_lot_id)						strlot_id										= grid_barcode_data._get_cell_text(nrow, 1);
							else if (strget_field == m_config.field_name_recipe)						strrecipe										= grid_barcode_data._get_cell_text(nrow, 1);
							else if (strget_field == m_config.field_name_pin_number)					strpin_number									= grid_barcode_data._get_cell_text(nrow, 1);
							else if (strget_field == m_config.field_name_cell_id_laser)					strlaser_marking_data							= grid_barcode_data._get_cell_text(nrow, 1);
							else if (m_config.field_name_judge.Contains(strget_field) == true)			ltjudge[m_dtkey_to_index[strget_field]]			= grid_barcode_data._get_cell_text(nrow, 1);
							else if (m_config.field_name_reason.Contains(strget_field) == true)			ltreason[m_dtkey_to_index[strget_field]]		= grid_barcode_data._get_cell_text(nrow, 1);
							else if (m_config.field_name_detail_reason.Contains(strget_field) == true)	ltdetail_reason[m_dtkey_to_index[strget_field]]	= grid_barcode_data._get_cell_text(nrow, 1);
						}
				
						if (string.IsNullOrWhiteSpace(strinner_id) == true ||
							string.IsNullOrWhiteSpace(strtray_id) == true) return;
				
						string stryear						= strinner_id.Substring(0, 4);
						string strmonth						= strinner_id.Substring(4, 2);
						string strday						= strinner_id.Substring(6, 2);
						string strhour						= strtray_id.Substring(13, 2);
						string strminute					= strtray_id.Substring(15, 2);

						string strpath_common_inspection, strpath_common_bcr;

						if (m_config.nas_use == true)
						{
							strpath_common_inspection = string.Format("\\\\{0}\\{1}\\{2}\\{3}\\{4}\\{5}\\RESULT_TYPE\\{6}\\{7}{8}_{9}\\{2}_{6}_{9}_{10:000}_",
																			json.nas_name,
																			json.folder_main_inspection,
																			strrecipe,
																			stryear,
																			strmonth,
																			strday,
																			strlot_id,
																			strhour,
																			strminute,
																			strtray_id,
																			int.Parse(strpin_number));

							strpath_common_bcr = string.Format("\\\\{0}\\{1}\\{2}\\{3}\\{4}\\{5}\\RESULT_TYPE\\{6}\\{7}{8}_{9}\\",
																			json.nas_name,
																			json.folder_main_bcr,
																			strrecipe,
																			stryear,
																			strmonth,
																			strday,
																			strlot_id,
																			strhour,
																			strminute,
																			strtray_id);
						}
						else
						{
							strpath_common_inspection = string.Format("{0}\\{1}\\{2}\\{3}\\{4}\\RESULT_TYPE\\{5}\\{6}{7}_{8}\\{1}_{5}_{8}_{9:000}_",
																			json.folder_main_inspection,
																			strrecipe,
																			stryear,
																			strmonth,
																			strday,
																			strlot_id,
																			strhour,
																			strminute,
																			strtray_id,
																			int.Parse(strpin_number));
							strpath_common_bcr = string.Format("{0}\\{1}\\{2}\\{3}\\{4}\\RESULT_TYPE\\{5}\\{6}{7}_{8}\\",
																			json.folder_main_bcr,
																			strrecipe,
																			stryear,
																			strmonth,
																			strday,
																			strlot_id,
																			strhour,
																			strminute,
																			strtray_id);
						}

						string strpath_common_back			= string.Format("_{0}_{1}.jpg",
																			"",
																			strinner_id);
				
						this.Invoke(new MethodInvoker(delegate {	
							string strimage_path;
				
							for (int nindex = 0; nindex < m_config.inspection_type.Count; nindex++)
							{
								if (string.IsNullOrWhiteSpace(json.image_file_name_key[nindex]) == true)	continue;
				
								if (string.IsNullOrWhiteSpace(ltjudge[nindex]) != true &&
									string.IsNullOrWhiteSpace(ltreason[nindex]) != true &&
									string.IsNullOrWhiteSpace(ltdetail_reason[nindex]) != true)
								{
									strimage_path						= string.Format("{0}{1}_{2}_{3}{4}",
																							strpath_common_inspection,
																							json.image_file_name_key[nindex],
																							ltjudge[nindex],
																							ltdetail_reason[nindex],
																							strpath_common_back);
				
									if (File.Exists(strimage_path) == true)	m_dtinspection_type_to_picturebox[m_config.inspection_type[nindex]]._Image_File = strimage_path;
								}
							}
						
							if (string.IsNullOrWhiteSpace(strinner_id) != true &&
								string.IsNullOrWhiteSpace(strlaser_marking_data) != true)
							{
								//File Name : InnerID_CellID.jpg
								strimage_path						= string.Format("{0}{1}_{2}.{3}",
																					strpath_common_bcr,
																					strinner_id,
																					strlaser_marking_data,
																					m_config.bcr_image_extension);
						
								if (File.Exists(strimage_path) == true)	m_dtinspection_type_to_picturebox[xCommon.cBCR]._Image_File = strimage_path;
							}
						}));
					}
				}
			}
			catch (Exception ex)
			{
				if (ex.Message.IndexOf("The given key was not present in the dictionary") >= 0)	xUtility_Ex_Msg_Box._Error(this, xLanguage.Get_Text("Search_Fail"));
				else																			xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Search_Barcode_Start() Fail");
			}
			finally
			{
				this.Invoke(new MethodInvoker(delegate {	btn_barcode_data_search.Enabled = true;	 }));
			}
		}

		public void		Task_Barcode_Excel_Export()
		{
			xDocument_Excel xdoc = new xDocument_Excel();
				
			try
			{
				int nmax_count = grid_barcode_data._Count_Row + grid_barcode_data._Count_Col;
				foreach (KeyValuePair<string, EF.Controls.PictureBox_Extend> key_value in m_dtinspection_type_to_picturebox)	nmax_count = key_value.Value._Image != null ? 1 : 0;
				this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Show(0, nmax_count);	}));

				int nrow, ncol, nrow_start, ncol_start;
				
				xdoc._Set_Start("Barcode");

				xdoc._Cell_Text(2, 2, xLanguage.Get_Text("Condition"));
				xdoc._Cell_Text(2, 3, m_strsearch_condition_barcode);
				


				nrow_start = 4;
				ncol_start = 2;
				xdoc._Cell_Text(nrow_start, ncol_start, xLanguage.Get_Text("DataBase_Information"));
				xdoc._Cell_Merge(nrow_start, ncol_start, 1, grid_barcode_data._Count_Col);	

				for (nrow = 0; nrow < grid_barcode_data._Count_Row; nrow++)
				{
					nrow_start += 1;
					for (ncol = 0; ncol < grid_barcode_data._Count_Col; ncol++)
					{
						if (nrow == 0)	xdoc._Cell_Text(nrow_start, ncol_start + ncol, grid_barcode_data._get_col_header_text(nrow, ncol));
						else			xdoc._Cell_Text(nrow_start, ncol_start + ncol, grid_barcode_data._get_cell_text(nrow, ncol));
					}
					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data(string.Format("{0}[{1}]     {2}[{3} : {4}]", xLanguage.Get_Text("Excel_Export"), xLanguage.Get_Text("Barcode"), xLanguage.Get_Text("Grid_Result"), xLanguage.Get_Text("Row"), nrow));	}));
					if (m_popup_progress._Check_Cancel() > 0)	return;
				}


					
				xdoc._Cell_Width(1, 1);
				
				ncol_start = 1;
				for (ncol = 0; ncol < grid_barcode_data._Count_Col; ncol++)
				{
					ncol_start++;
					xdoc._Cell_Width(ncol_start, 25);
					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data(string.Format("{0}[{1}]     {2}[{3} : {4}]", xLanguage.Get_Text("Excel_Export"), xLanguage.Get_Text("Barcode"), xLanguage.Get_Text("Col_Width"), xLanguage.Get_Text("Col"), ncol));	}));
					if (m_popup_progress._Check_Cancel() > 0)	return;
				}
				
				xdoc._Cell_Width(++ncol_start, 1);



				List<string> ltdrive	= m_xpath._Get_Drive();

				ncol_start++;
				string strpath_image	= "";
				foreach (KeyValuePair<string, EF.Controls.PictureBox_Extend> key_value in m_dtinspection_type_to_picturebox)
				{
					if (key_value.Value._Image != null)
					{
						strpath_image = string.Format("{0}:\\image_{1}.jpg", ltdrive[ltdrive.Count - 1], key_value.Key);
						key_value.Value._Image.Save(strpath_image);
					
						xdoc._Cell_Text(2, ncol_start, xCommon.Get_Inspection_Type(key_value.Key));
					
						xdoc._Image_Add(strpath_image, 3, ncol_start, key_value.Value._Image.Width / 4, key_value.Value._Image.Height / 4);
					
						m_xpath._Delete_File(strpath_image);

						//Image Width 378면 7개 Cell을 차지함
						ncol_start += 7 * (key_value.Value._Image.Width / 4) / 378 + 1;
						this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data(string.Format("{0}[{1}]     {2}[{3}]", xLanguage.Get_Text("Excel_Export"), xLanguage.Get_Text("Barcode"), xLanguage.Get_Text("Image_Attach"), xLanguage.Get_Text("Side")));	}));
						if (m_popup_progress._Check_Cancel() > 0)	return;
					}
				}



				string strpath_file		= string.Format("{0}:\\Barcode_{1}_{2}.xlsx", ltdrive[ltdrive.Count - 1], m_strsearch_condition_barcode, DateTime.Now.ToString("yyyyMMdd_HHmmss"));
				xdoc._Save(strpath_file);

				xUtility_Ex_Msg_Box._Information(this, string.Format("{0}\n{1} : {2}", xLanguage.Get_Text("Excel_Export_Success"), xLanguage.Get_Text("File_Path"), strpath_file));
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Task_Barcode_Excel_Export() Fail");
			}
			finally
			{
				xdoc._Set_End();

				this.Invoke(new MethodInvoker(delegate {	btn_barcode_export.Enabled = true;	 }));
			}
		}
		#endregion

		#region Search - Process Info
		private void	grid_process_eqp__grid_event_click(object sender, SourceGrid2.PositionEventArgs e)
		{
			try
			{
				if (e.Position.Row < 1)	return;

				for (int nrow = 1; nrow < grid_process_reason._Count_Row; nrow++)
				{
					for (int ncol = 1; ncol < grid_process_reason._Count_Col; ncol++)	grid_process_reason._set_cell_text(nrow, ncol, "");
				}

				Update_Process_Grid_LotID(grid_process_eqp._get_cell_text(e.Position.Row, 0));
				Update_Process_Grid_Reason(grid_process_eqp._get_cell_text(e.Position.Row, 0), "", true);

				if (ck_process_chart_reason_all_display.Checked == true)	Update_Process_Chart_Reason_All();
				else														Update_Process_Chart_Reason(grid_process_reason._Count_Row - 1);

				if (rdo_process_chart_type_bar.Checked == true)	Update_Process_Chart_Date_Bar();
				else											Update_Process_Chart_Date_Line();

				grid_process_reason._grid_active(grid_process_reason._Count_Row - 1, 1);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.grid_process_eqp__grid_event_click() Fail");
			}
		}

		private void	grid_process_lotid__grid_event_click(object sender, SourceGrid2.PositionEventArgs e)
		{
			try
			{
				if (e.Position.Row < 1)	return;

				for (int nrow = 1; nrow < grid_process_reason._Count_Row; nrow++)
				{
					for (int ncol = 1; ncol < grid_process_reason._Count_Col; ncol++)	grid_process_reason._set_cell_text(nrow, ncol, "");
				}
					
				if (grid_process_info._get_cell_text(e.Position.Row, 4) == "0" &&
					grid_process_info._get_cell_text(e.Position.Row, 5) == "0")
				{
					XYChart chart_initialize	= new XYChart(cv_process_reason.Width - 2, cv_process_reason.Height - 2);
					cv_process_reason.Chart		= chart_initialize;

					lb_process_reason.Text			= string.Format("{0} [???]", xLanguage.Get_Text("Reason"));
				}
				else
				{
					if		(m_tesearch_process_type == xCommon.teSEARCH_PROCESS_TYPE.LOTID)	Update_Process_Grid_Reason(grid_process_eqp._get_cell_text(grid_process_eqp._row_active(), 0), grid_process_info._get_cell_text(e.Position.Row, 1), false);
					else if (m_tesearch_process_type == xCommon.teSEARCH_PROCESS_TYPE.RECIPE)	Update_Process_Grid_Reason(grid_process_eqp._get_cell_text(grid_process_eqp._row_active(), 0), grid_process_info._get_cell_text(e.Position.Row, 2), false);
					else																		Update_Process_Grid_Reason(grid_process_eqp._get_cell_text(grid_process_eqp._row_active(), 0), grid_process_info._get_cell_text(e.Position.Row, 3), false);

					if (ck_process_chart_reason_all_display.Checked == true)	Update_Process_Chart_Reason_All();
					else														Update_Process_Chart_Reason(grid_process_reason._Count_Row - 1);

					grid_process_reason._grid_active(grid_process_reason._Count_Row - 1, 1);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.grid_process_lotid__grid_event_click() Fail");
			}
		}

		private void	grid_process_reason__grid_event_click(object sender, SourceGrid2.PositionEventArgs e)
		{
			try
			{
				if (e.Position.Row < 1 ||
					e.Position.Column < 1)	return;

				if (ck_process_chart_reason_all_display.Checked == true)	Update_Process_Chart_Reason_All();
				else														Update_Process_Chart_Reason(e.Position.Row);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.grid_process_reason__grid_event_click() Fail");
			}
		}

		private void	grid_process_reason__grid_event_double_click(object sender, SourceGrid2.PositionEventArgs e)
		{
			try
			{
				if (e.Position.Row < 1					||
					e.Position.Column < 1				||
					grid_process_eqp._row_active() < 1	||
					grid_process_info._row_active() < 1	||
					m_popup_progress.Visible == true)	return;

				if (grid_process_reason._Count_Row > (e.Position.Row + 1))
				{
					if (m_config.image_show[e.Position.Row - 1] != true)	return;
				}

				grid_process_reason.Enabled = false;
				
				Task.Run(() => Task_Process_Image_Show(e.Position));
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.grid_process_reason__grid_event_double_click() Fail");
			}
		}



		private void	btn_process_data_search_Click(object sender, EventArgs e)
		{
			try
			{
				m_xtime._Set_Start();

				if		(rdo_process_lotid.Checked == true)		m_tesearch_process_type = xCommon.teSEARCH_PROCESS_TYPE.LOTID;
				else if (rdo_process_recipe.Checked == true)	m_tesearch_process_type = xCommon.teSEARCH_PROCESS_TYPE.RECIPE;
				else											m_tesearch_process_type = xCommon.teSEARCH_PROCESS_TYPE.PRESS;
				m_dtprocess_eqp_no_to_lotid_to_table.Clear();
				m_ltprocess_key_sort.Clear();
				m_dtprocess_eqp_no_to_table.Clear();
				m_dtprocess_reason_type_to_col_no.Clear();
				m_dtprocess_insepction_type_to_reason_type.Clear();
				m_dtprocess_result_reason_type_count.Clear();
				m_dtprocess_result_reason_final_count_lotid.Clear();
				m_dtprocess_result_reason_final_count_total.Clear();

				grid_process_eqp._Count_Row		= 1;
				grid_process_info._Count_Row	= 1;
				grid_process_reason._Count_Col	= 1;

				XYChart chart_initialize		= new XYChart(cv_process_eqp.Width - 2, cv_process_eqp.Height - 2);
				cv_process_eqp.Chart			= chart_initialize;
				
				chart_initialize				= new XYChart(cv_process_info.Width - 2, cv_process_info.Height - 2);
				cv_process_info.Chart			= chart_initialize;
				
				chart_initialize				= new XYChart(cv_process_reason.Width - 2, cv_process_reason.Height - 2);
				cv_process_reason.Chart			= chart_initialize;
				lb_process_reason.Text			= string.Format("{0} [???]", xLanguage.Get_Text("Reason"));



				int nrow;
				string streqp_name;
				JSON_EQP_INFO json;
				m_dtprocess_start	= dt_process_start.Value;
				m_dtprocess_end		= dt_process_end.Value;
				int nstart			= int.Parse(dt_process_start.Value.AddDays(-1).ToString("yyyyMMdd"));
				int nend			= int.Parse(dt_process_end.Value.ToString("yyyyMMdd"));
				TimeSpan ts			= dt_process_end.Value.Subtract(dt_process_start.Value);
				for (nrow = 1; nrow < grid_eqp_no._Count_Row; nrow++)
				{
					if (grid_eqp_no._get_checkbox_checked(nrow, 0) == true &&
						grid_eqp_no._get_checkbox_color_fore(nrow, 0) == Color.Blue)
					{
						streqp_name									= grid_eqp_no._get_checkbox_text(nrow, 0);
						json										= m_dteqp_no_to_info[streqp_name];
						m_dtprocess_eqp_no_to_table[streqp_name]	= m_xdb._Get_Table_List(json.db_ip, json.db_port, json.db_name, json.db_user, json.db_password, m_config.table_main_delete_text, nstart, nend);
					}
				}

				if (m_dtprocess_eqp_no_to_table.Count > 0)
				{
					btn_process_data_search.Enabled = false;

					int ncount_max = 0;
					foreach (KeyValuePair<string, List<string>> key_value in m_dtprocess_eqp_no_to_table)
					{
						ncount_max += m_config.inspection_type.Count + 1;
					}
					m_popup_progress._Show(0, ncount_max);

					m_lttask_start.Clear();
					foreach (KeyValuePair<string, List<string>> key_value in m_dtprocess_eqp_no_to_table)	m_lttask_start.Add(Task.Run(()=>Task_Process_Start(key_value.Key, key_value.Value)));
					
					Task.Run(()=>Task_Process_End(m_lttask_start));
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.btn_process_data_search_Click() Fail");
			}
		}

		private void	btn_process_export_Click(object sender, EventArgs e)
		{
			try
			{
				m_xtime._Set_Start();

				if (grid_process_reason._Count_Row > 1)
				{
					if (rdo_process_export_excel.Checked == true)
					{
						btn_process_export.Enabled = false;
				
						Task.Run(() => Task_Process_Excel_Export());
					}
					else
					{
						StringBuilder sb = new StringBuilder();
						sb.AppendFormat("{0} {1},{2},{3}~{4}", 
										xLanguage.Get_Text("Searching"), xLanguage.Get_Text("Condition"),
										xLanguage.Get_Text("Date"), m_dtprocess_start.ToString("yyyy-MM-dd HH:00:00"), m_dtprocess_end.ToString("yyyy-MM-dd HH:59:59"));		
						sb.AppendLine();	
						


						sb.AppendLine();
						for (int nrow = 0; nrow < grid_process_eqp._Count_Row; nrow++)
						{
							for (int ncol = 0; ncol < grid_process_eqp._Count_Col; ncol++)	sb.AppendFormat("{0},", grid_process_eqp._get_text(nrow, ncol));	
							sb.AppendLine();
						}



						sb.AppendLine();
						sb.AppendFormat("{0},{1},{2},{3},{4},{5},{6},{7},{8},", 
										xLanguage.Get_Text("EQP_No"), xLanguage.Get_Text("Date"), xLanguage.Get_Text("LOT_ID"), xLanguage.Get_Text("RECIPE"), xLanguage.Get_Text("Press_Die"), 
										xLanguage.Get_Text("Input"), xLanguage.Get_Text("OK"), xLanguage.Get_Text("NG"), xLanguage.Get_Text("Yield"));
						sb.AppendLine();
						
						int nsum;
						tsRESULT_KEY tskey_sub_data = new tsRESULT_KEY();
						foreach (tsRESULT_KEY tskey in m_ltprocess_key_sort)
						{
							foreach (KeyValuePair<string, tsREASON_COUNT> key_value in m_dtprocess_result_reason_final_count_lotid[tskey])
							{
								tskey_sub_data.streqp_no	= tskey.streqp_no;
								tskey_sub_data.strsub_data	= key_value.Key;

								nsum						= key_value.Value.nok + key_value.Value.nng;

								if (m_dtprocess_sub_data.ContainsKey(tskey_sub_data) == true)
								{
									if (nsum == 0)	sb.AppendFormat("{0},{1},{2},{3},{4},{5},{6},{7},0,", 
																	tskey.streqp_no, m_dtprocess_sub_data[tskey_sub_data].strdate, m_dtprocess_sub_data[tskey_sub_data].strlotid, m_dtprocess_sub_data[tskey_sub_data].strrecipe, m_dtprocess_sub_data[tskey_sub_data].strpress_die, nsum, key_value.Value.nok, key_value.Value.nng);
									else			sb.AppendFormat("{0},{1},{2},{3},{4},{5},{6},{7},{8:F" + m_config.percent_decimal.ToString() + "},", 
																	tskey.streqp_no, m_dtprocess_sub_data[tskey_sub_data].strdate, m_dtprocess_sub_data[tskey_sub_data].strlotid, m_dtprocess_sub_data[tskey_sub_data].strrecipe, m_dtprocess_sub_data[tskey_sub_data].strpress_die, nsum, key_value.Value.nok, key_value.Value.nng, (((double)key_value.Value.nok * 100) / (double)nsum));
								}
								else
								{
									if		(m_tesearch_process_type == xCommon.teSEARCH_PROCESS_TYPE.LOTID)
									{
										if (nsum == 0)	sb.AppendFormat("{0},{1},{2},{3},{4},{5},{6},{7},0,", 
																		tskey.streqp_no, tskey.strsub_data, key_value.Key, "", "", nsum, key_value.Value.nok, key_value.Value.nng);
										else			sb.AppendFormat("{0},{1},{2},{3},{4},{5},{6},{7},{8:F" + m_config.percent_decimal.ToString() + "},", 
																		tskey.streqp_no, tskey.strsub_data, key_value.Key, "", "", nsum, key_value.Value.nok, key_value.Value.nng, (((double)key_value.Value.nok * 100) / (double)nsum));
									}
									else if (m_tesearch_process_type == xCommon.teSEARCH_PROCESS_TYPE.RECIPE)
									{
										if (nsum == 0)	sb.AppendFormat("{0},{1},{2},{3},{4},{5},{6},{7},0,", 
																		tskey.streqp_no, tskey.strsub_data, "", key_value.Key, "", nsum, key_value.Value.nok, key_value.Value.nng);
										else			sb.AppendFormat("{0},{1},{2},{3},{4},{5},{6},{7},{8:F" + m_config.percent_decimal.ToString() + "},", 
																		tskey.streqp_no, tskey.strsub_data, "", key_value.Key, "", nsum, key_value.Value.nok, key_value.Value.nng, (((double)key_value.Value.nok * 100) / (double)nsum));
									}
									else
									{
										if (nsum == 0)	sb.AppendFormat("{0},{1},{2},{3},{4},{5},{6},{7},0,", 
																		tskey.streqp_no, tskey.strsub_data, "", "", key_value.Key, nsum, key_value.Value.nok, key_value.Value.nng);
										else			sb.AppendFormat("{0},{1},{2},{3},{4},{5},{6},{7},{8:F" + m_config.percent_decimal.ToString() + "},", 
																		tskey.streqp_no, tskey.strsub_data, "", "", key_value.Key, nsum, key_value.Value.nok, key_value.Value.nng, (((double)key_value.Value.nok * 100) / (double)nsum));
									}
								}

								sb.AppendLine();
							}
						}



						sb.AppendLine();
						
						if		(m_tesearch_process_type == xCommon.teSEARCH_PROCESS_TYPE.LOTID)	sb.AppendFormat("{0},{1},{2},{3},", xLanguage.Get_Text("EQP_No"), xLanguage.Get_Text("Date"), xLanguage.Get_Text("LOT_ID"), xLanguage.Get_Text("Type"));
						else if (m_tesearch_process_type == xCommon.teSEARCH_PROCESS_TYPE.RECIPE)	sb.AppendFormat("{0},{1},{2},{3},", xLanguage.Get_Text("EQP_No"), xLanguage.Get_Text("Date"), xLanguage.Get_Text("RECIPE"), xLanguage.Get_Text("Type"));
						else																		sb.AppendFormat("{0},{1},{2},{3},", xLanguage.Get_Text("EQP_No"), xLanguage.Get_Text("Date"), xLanguage.Get_Text("Press"), xLanguage.Get_Text("Type"));
						for (int ncol = 1; ncol < grid_process_reason._Count_Col; ncol++)	sb.AppendFormat("{0},", grid_process_reason._get_col_header_text(0, ncol));
						sb.AppendLine();

						foreach (tsRESULT_KEY tskey in m_ltprocess_key_sort)	
						{
							foreach (KeyValuePair<string, Dictionary<string, Dictionary<string, int>>> key_value_main in m_dtprocess_result_reason_type_count[tskey])
							{
								foreach (KeyValuePair<string, Dictionary<string, int>> key_value_middle in key_value_main.Value)
								{
									sb.AppendFormat("{0},{1},{2},{3},", tskey.streqp_no, tskey.strsub_data, key_value_main.Key, xCommon.Get_Inspection_Type(key_value_middle.Key.ToString()));

									foreach (KeyValuePair<string, int> key_value_final in m_dtprocess_reason_type_to_col_no)
									{
										if (key_value_middle.Value.ContainsKey(key_value_final.Key) == true)	sb.AppendFormat("{0},", key_value_middle.Value[key_value_final.Key]);
										else																	sb.Append("0,");
									}
									sb.AppendLine();
								}
							}
						}
						


						List<string> ltdrive	= m_xpath._Get_Drive();
						string strpath_file		= "";
						if		(m_tesearch_process_type == xCommon.teSEARCH_PROCESS_TYPE.LOTID)	strpath_file = string.Format("{0}:\\{1}_{2}.csv", ltdrive[ltdrive.Count - 1], "LotID", DateTime.Now.ToString("yyyyMMdd_HHmmss"));
						else if (m_tesearch_process_type == xCommon.teSEARCH_PROCESS_TYPE.RECIPE)	strpath_file = string.Format("{0}:\\{1}_{2}.csv", ltdrive[ltdrive.Count - 1], "Recipe", DateTime.Now.ToString("yyyyMMdd_HHmmss"));
						else																		strpath_file = string.Format("{0}:\\{1}_{2}.csv", ltdrive[ltdrive.Count - 1], "Press", DateTime.Now.ToString("yyyyMMdd_HHmmss"));
						using (StreamWriter sw = new StreamWriter(strpath_file, false, Encoding.Default))
						{
							sw.Write(sb.ToString());
						}
						
						xUtility_Ex_Msg_Box._Information(this, string.Format("{0}\n{1} : {2}", xLanguage.Get_Text("CSV_Export_Success"), xLanguage.Get_Text("File_Path"), strpath_file));
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.btn_process_export_Click() Fail");
			}
		}



		private void	ck_process_chart_reason_ok_display_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				if (ck_process_chart_reason_all_display.Checked == true)	Update_Process_Chart_Reason_All();
				else
				{
					int nrow = grid_process_reason._row_active();
					if (nrow > 0)	Update_Process_Chart_Reason(nrow);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.ck_process_chart_reason_ok_display_CheckedChanged() Fail");
			}
		}

		private void	rdo_process_chart_type_bar_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				if (rdo_process_chart_type_bar.Checked == true)	Update_Process_Chart_Date_Bar();
				else											Update_Process_Chart_Date_Line();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.rdo_process_chart_type_bar_CheckedChanged() Fail");
			}
		}



		private void	Task_Process_Start(string strSeq_No, List<string> ltTable)
		{
			try
			{
				JSON_EQP_INFO json = m_dteqp_no_to_info[strSeq_No];
				Dictionary<string, Dictionary<string, Dictionary<string, int>>> dtlotid_to_inspection_type_to_reason_count = new Dictionary<string, Dictionary<string, Dictionary<string, int>>>();
				Dictionary<string, Dictionary<string, int>> dtinspection_type_to_reason_count_get;
				Dictionary<string, int> dtreason_type_to_count;
				Dictionary<string, List<string>> dtlotid_to_table;
				foreach (string strinspection_type in m_config.inspection_type)
				{
					Dictionary<string, Dictionary<string, int>> dtlotid_to_reason_count	= m_xdb._Get_Process_Reason_Count(json.db_ip, json.db_port, json.db_name, json.db_user, json.db_password, 
																														  ltTable, m_dtprocess_start, m_dtprocess_end, m_dtinspection_type_to_field_reason[strinspection_type], 
																														  json.db_query_add, m_tesearch_process_type, out dtlotid_to_table);
					if (dtlotid_to_table.Count > 0)	Update_Process_To_Table(strSeq_No, dtlotid_to_table);

					foreach (KeyValuePair<string, Dictionary<string, int>> key_value in dtlotid_to_reason_count)
					{
						Dictionary<string, Dictionary<string, int>> dtinspection_type_to_reason_count	= new Dictionary<string, Dictionary<string, int>>();
						dtinspection_type_to_reason_count[strinspection_type]							= key_value.Value;

						if (dtlotid_to_inspection_type_to_reason_count.ContainsKey(key_value.Key) == true)
						{
							dtinspection_type_to_reason_count_get										= dtlotid_to_inspection_type_to_reason_count[key_value.Key];

							if (dtinspection_type_to_reason_count_get.ContainsKey(strinspection_type) == true)
							{
								dtreason_type_to_count													= dtinspection_type_to_reason_count_get[strinspection_type];

								foreach (KeyValuePair<string, int> key_value_sub in key_value.Value)
								{
									if (dtreason_type_to_count.ContainsKey(key_value_sub.Key) == true)
									{
										dtreason_type_to_count[key_value_sub.Key]						= dtreason_type_to_count[key_value_sub.Key] + key_value_sub.Value;
									}
									else
									{
										dtreason_type_to_count[key_value_sub.Key]						= key_value_sub.Value;
									}
								}

								dtinspection_type_to_reason_count_get[strinspection_type]				= dtreason_type_to_count;
							}
							else
							{
								dtinspection_type_to_reason_count_get[strinspection_type]				= key_value.Value;
							}

							dtlotid_to_inspection_type_to_reason_count[key_value.Key]					= dtinspection_type_to_reason_count_get;
						}
						else
						{
							dtlotid_to_inspection_type_to_reason_count[key_value.Key]					= dtinspection_type_to_reason_count;
						}
					}

					lock (m_lock)
					{
						List<string> ltreason_type;
						if (m_dtprocess_insepction_type_to_reason_type.ContainsKey(strinspection_type) == true)	ltreason_type = m_dtprocess_insepction_type_to_reason_type[strinspection_type];
						else																					ltreason_type = new List<string>();
							
						foreach (KeyValuePair<string, Dictionary<string, int>> key_value in dtlotid_to_reason_count)
						{
							ltreason_type.AddRange(key_value.Value.Keys.ToList());
						}

						m_dtprocess_insepction_type_to_reason_type[strinspection_type] = ltreason_type;
					}
					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data(string.Format("{0} ==> {1}[{2}]     {3}[{4}]", xLanguage.Get_Text("Searching"), xLanguage.Get_Text("EQP_No"), strSeq_No, xLanguage.Get_Text("INSPECTION_TYPE"), xCommon.Get_Inspection_Type(strinspection_type)));	 }));
					if (m_popup_progress._Check_Cancel() > 0)	return;
				}

				tsRESULT_KEY tsresult_key								= new tsRESULT_KEY();
				tsresult_key.streqp_no									= strSeq_No;
				tsresult_key.strsub_data								= m_dtprocess_end.ToString("yyyy-MM-dd");
				lock (m_lock)
				{
					m_dtprocess_result_reason_type_count[tsresult_key]	= dtlotid_to_inspection_type_to_reason_count;
				}



				Dictionary<string, Dictionary<string, int>> dtreason_final_count	= m_xdb._Get_Process_Reason_Count(json.db_ip, json.db_port, json.db_name, json.db_user, json.db_password, 
																													  ltTable, m_dtprocess_start, m_dtprocess_end, m_config.field_name_reason_final, 
																													  json.db_query_add, m_tesearch_process_type, out dtlotid_to_table);

				if (dtlotid_to_table.Count > 0)	Update_Process_To_Table(strSeq_No, dtlotid_to_table);

				Dictionary<string, tsREASON_COUNT> dtreason_name_to_count			= new Dictionary<string, tsREASON_COUNT>();
				tsREASON_COUNT tsreason_count_lotid;
				tsREASON_COUNT tsreason_count_total									= new tsREASON_COUNT();
				tsreason_count_total.nok											= 0;
				tsreason_count_total.nng											= 0;
				foreach (KeyValuePair<string, Dictionary<string, int>> key_value_main in dtreason_final_count)
				{
					if (dtreason_name_to_count.ContainsKey(key_value_main.Key) == true)	
					{
						tsreason_count_lotid = dtreason_name_to_count[key_value_main.Key];
					}
					else																		
					{
						tsreason_count_lotid		= new tsREASON_COUNT();
						tsreason_count_lotid.nok	= 0;
						tsreason_count_lotid.nng	= 0;
					}

					foreach (KeyValuePair<string, int> key_value_sub in key_value_main.Value)
					{
						if (key_value_sub.Key.Equals("OK", StringComparison.CurrentCultureIgnoreCase) == true)	
						{
							tsreason_count_lotid.nok += key_value_sub.Value;
							tsreason_count_total.nok += key_value_sub.Value;
						}
						else	
						{
							tsreason_count_lotid.nng += key_value_sub.Value;
							tsreason_count_total.nng += key_value_sub.Value;
						}
					}

					dtreason_name_to_count[key_value_main.Key] = tsreason_count_lotid;
				}

				List<string> ltsub_data_value;
				foreach (KeyValuePair<string, tsREASON_COUNT> key_value in dtreason_name_to_count)
				{
					m_xdb._Get_Process_Sub_Data(json.db_ip, json.db_port, json.db_name, json.db_user, json.db_password, 
											    ltTable, m_dtprocess_start, m_dtprocess_end, m_tesearch_process_type, key_value.Key, 
											    m_ltprocess_sub_data_field_name, out ltsub_data_value);
					
					if (m_ltprocess_sub_data_field_name.Count == ltsub_data_value.Count)
					{
						tsRESULT_KEY tskey			= new tsRESULT_KEY();
						tskey.streqp_no				= strSeq_No;
						tskey.strsub_data			= key_value.Key;

						tsSUB_DATA tssub_data		= new tsSUB_DATA();
						if (string.IsNullOrWhiteSpace(ltsub_data_value[0]) == true)	tssub_data.strdate = "";
						else														tssub_data.strdate = DateTime.Parse(ltsub_data_value[0]).ToString("yyyyMMdd HHmmss");
						tssub_data.strlotid			= ltsub_data_value[1];
						tssub_data.strrecipe		= ltsub_data_value[2];
						//tssub_data.strpress_die		= ltsub_data_value[3];
						
						lock (m_lock)
						{
							m_dtprocess_sub_data[tskey]	= tssub_data;
						}
					}
				}

				lock (m_lock)
				{
					m_dtprocess_result_reason_final_count_lotid[tsresult_key]	= dtreason_name_to_count;
					m_dtprocess_result_reason_final_count_total[tsresult_key]	= tsreason_count_total;
				}
				this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data(string.Format("{0} ==> {1}[{2}]", xLanguage.Get_Text("Searching"), xLanguage.Get_Text("EQP_No"), strSeq_No));	 }));
				if (m_popup_progress._Check_Cancel() > 0)	return;

				lock (m_lock)
				{
					foreach (string strinspection_type in m_config.inspection_type)
					{
						m_dtprocess_insepction_type_to_reason_type[strinspection_type] = m_dtprocess_insepction_type_to_reason_type[strinspection_type].Distinct().ToList();
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Task_Process_Start() Fail");
			}
		}

		private void	Task_Process_End(List<Task> ltTask)
		{
			bool bthread_all_stop = true;

			try
			{
				while (true)
				{
					Thread.Sleep(100);

					bthread_all_stop = true;
					foreach (Task tk in ltTask)
					{
						if (tk.IsCompleted != true)
						{
							bthread_all_stop = false;

							break;
						}
					}

					if (bthread_all_stop == true)	break;
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Task_Process_Start() Fail");
			}
			finally
			{
				if (m_popup_progress._Check_Cancel() < 0)
				{
					List<string> ltdata;
					Dictionary<string, List<string>> dtsort = new Dictionary<string, List<string>>();
					foreach (KeyValuePair<tsRESULT_KEY, tsREASON_COUNT> key_value in m_dtprocess_result_reason_final_count_total)
					{
						if (dtsort.ContainsKey(key_value.Key.streqp_no) == true)	ltdata = dtsort[key_value.Key.streqp_no];
						else														ltdata = new List<string>();
						ltdata.Add(key_value.Key.strsub_data);

						dtsort[key_value.Key.streqp_no] = ltdata;
					}

					var vsort = dtsort.OrderBy(x => x.Key);
					foreach (KeyValuePair<string, List<string>> key_value in vsort)
					{
						foreach (string strdata in key_value.Value)
						{
							tsRESULT_KEY tskey		= new tsRESULT_KEY();
							tskey.streqp_no			= key_value.Key;
							tskey.strsub_data	= strdata;

							m_ltprocess_key_sort.Add(tskey);
						}
					}

					this.Invoke(new MethodInvoker(delegate {	
						if (m_ltprocess_key_sort.Count > 0)
						{
							Update_Process_Grid_EQP_No();
							Update_Process_Chart_EQP_No();
						}

						btn_process_data_search.Enabled = true;
						
						if (m_config.tact_show == true)	MessageBox.Show(this, m_xtime._Get_Progress_Time().ToString());
					}));
				}
			}
		}

		public void		Task_Process_Excel_Export()
		{
			xDocument_Excel xdoc = new xDocument_Excel();
				
			try
			{
				int nmax_count = 1 + grid_process_eqp._Count_Row + 1 + 1 + 1;
				foreach (tsRESULT_KEY tskey in m_ltprocess_key_sort)
				{
					nmax_count += m_dtprocess_result_reason_final_count_lotid[tskey].Count;
				}
				foreach (tsRESULT_KEY tskey in m_ltprocess_key_sort)
				{
					foreach (KeyValuePair<string, Dictionary<string, Dictionary<string, int>>> key_value_main in m_dtprocess_result_reason_type_count[tskey])
					{
						nmax_count += key_value_main.Value.Count;
					}
				}
				this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Show(0, nmax_count);	}));



				xdoc._Set_Start("LotID");

				int nrow_excel = 1;
				xdoc._Cell_Text(nrow_excel, 1, string.Format("{0} {1}", xLanguage.Get_Text("Searching"), xLanguage.Get_Text("Condition")));
				xdoc._Cell_Text(nrow_excel, 2, xLanguage.Get_Text("Date"));
				xdoc._Cell_Text(nrow_excel, 3, string.Format("{0}~{1}", m_dtprocess_start.ToString("yyyy-MM-dd HH:00:00"), m_dtprocess_end.ToString("yyyy-MM-dd HH:59:59")));
				nrow_excel++;
				this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));
				if (m_popup_progress._Check_Cancel() > 0)	return;		

				nrow_excel++;
				for (int nrow = 0; nrow < grid_process_eqp._Count_Row; nrow++)
				{
					for (int ncol = 0; ncol < grid_process_eqp._Count_Col; ncol++)	xdoc._Cell_Text(nrow_excel, ncol + 1, grid_process_eqp._get_text(nrow, ncol));
					nrow_excel++;
					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));
					if (m_popup_progress._Check_Cancel() > 0)	return;
				}



				nrow_excel++;
				xdoc._Cell_Text(nrow_excel, 1, xLanguage.Get_Text("EQP_No"));
				xdoc._Cell_Text(nrow_excel, 2, xLanguage.Get_Text("Date"));
				if		(m_tesearch_process_type == xCommon.teSEARCH_PROCESS_TYPE.LOTID)	xdoc._Cell_Text(nrow_excel, 3, xLanguage.Get_Text("LOT_ID"));
				else if (m_tesearch_process_type == xCommon.teSEARCH_PROCESS_TYPE.RECIPE)	xdoc._Cell_Text(nrow_excel, 3, xLanguage.Get_Text("RECIPE"));
				else																		xdoc._Cell_Text(nrow_excel, 3, xLanguage.Get_Text("Press"));
				xdoc._Cell_Text(nrow_excel, 4, xLanguage.Get_Text("Input"));
				xdoc._Cell_Text(nrow_excel, 5, xLanguage.Get_Text("OK"));
				xdoc._Cell_Text(nrow_excel, 6, xLanguage.Get_Text("NG"));
				xdoc._Cell_Text(nrow_excel, 7, string.Format("{0}", xLanguage.Get_Text("Yield")));
				nrow_excel++;
				this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));
				if (m_popup_progress._Check_Cancel() > 0)	return;
				
				int nsum;
				foreach (tsRESULT_KEY tskey in m_ltprocess_key_sort)
				{
					foreach (KeyValuePair<string, tsREASON_COUNT> key_value in m_dtprocess_result_reason_final_count_lotid[tskey])
					{
						nsum = key_value.Value.nok + key_value.Value.nng;

						xdoc._Cell_Text(nrow_excel, 1, tskey.streqp_no);
						xdoc._Cell_Text(nrow_excel, 2, tskey.strsub_data);
						xdoc._Cell_Text(nrow_excel, 3, key_value.Key);
						xdoc._Cell_Text(nrow_excel, 4, nsum.ToString());
						xdoc._Cell_Text(nrow_excel, 5, key_value.Value.nok.ToString());
						xdoc._Cell_Text(nrow_excel, 6, key_value.Value.nng.ToString());
					
						if (nsum == 0)	xdoc._Cell_Text(nrow_excel, 7, "0");
						else			xdoc._Cell_Text(nrow_excel, 7, string.Format("{0:F" + m_config.percent_decimal.ToString() + "}", (((double)key_value.Value.nok * 100) / (double)nsum)));
						nrow_excel++;
						this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));
						if (m_popup_progress._Check_Cancel() > 0)	return;
					}
				}



				nrow_excel++;
				xdoc._Cell_Text(nrow_excel, 1, xLanguage.Get_Text("EQP_No"));
				xdoc._Cell_Text(nrow_excel, 2, xLanguage.Get_Text("Date"));
				if		(m_tesearch_process_type == xCommon.teSEARCH_PROCESS_TYPE.LOTID)	xdoc._Cell_Text(nrow_excel, 3, xLanguage.Get_Text("LOT_ID"));
				else if (m_tesearch_process_type == xCommon.teSEARCH_PROCESS_TYPE.RECIPE)	xdoc._Cell_Text(nrow_excel, 3, xLanguage.Get_Text("RECIPE"));
				else																		xdoc._Cell_Text(nrow_excel, 3, xLanguage.Get_Text("Press"));
				xdoc._Cell_Text(nrow_excel, 4, xLanguage.Get_Text("Type"));
				for (int ncol = 1; ncol < grid_process_reason._Count_Col; ncol++)	xdoc._Cell_Text(nrow_excel, ncol + 4, grid_process_reason._get_col_header_text(0, ncol));	
				nrow_excel++;
				this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));
				if (m_popup_progress._Check_Cancel() > 0)	return;

				int nloop = 0;
				foreach (tsRESULT_KEY tskey in m_ltprocess_key_sort)
				{
					foreach (KeyValuePair<string, Dictionary<string, Dictionary<string, int>>> key_value_main in m_dtprocess_result_reason_type_count[tskey])
					{
						foreach (KeyValuePair<string, Dictionary<string, int>> key_value_middle in key_value_main.Value)
						{
							xdoc._Cell_Text(nrow_excel, 1, tskey.streqp_no);
							xdoc._Cell_Text(nrow_excel, 2, tskey.strsub_data);
							xdoc._Cell_Text(nrow_excel, 3, key_value_main.Key);
							xdoc._Cell_Text(nrow_excel, 4, xCommon.Get_Inspection_Type(key_value_middle.Key.ToString()));

							nloop = 4;
							foreach (KeyValuePair<string, int> key_value_final in m_dtprocess_reason_type_to_col_no)
							{
								nloop++;
								if (key_value_middle.Value.ContainsKey(key_value_final.Key) == true)	xdoc._Cell_Text(nrow_excel, nloop, key_value_middle.Value[key_value_final.Key].ToString());
								else																	xdoc._Cell_Text(nrow_excel, nloop, "0");
							}
						
							nrow_excel++;
							this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));
							if (m_popup_progress._Check_Cancel() > 0)	return;
						}
					}
				}

				List<string> ltdrive	= m_xpath._Get_Drive();
				string strpath_image	= string.Format("{0}:\\image_eqp.jpg", ltdrive[ltdrive.Count - 1]);
				Bitmap bitmap			= new Bitmap(cv_process_eqp.Image);
				bitmap					= bitmap.Clone(new System.Drawing.Rectangle(0, 0, bitmap.Width, bitmap.Height - 10), System.Drawing.Imaging.PixelFormat.DontCare);
				bitmap.Save(strpath_image);

				xdoc._Image_Add(strpath_image, 3, 8, bitmap.Width, bitmap.Height);
					
				m_xpath._Delete_File(strpath_image);
				this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));
				if (m_popup_progress._Check_Cancel() > 0)	return;

				
				
				string strpath_file		= "";
				if		(m_tesearch_process_type == xCommon.teSEARCH_PROCESS_TYPE.LOTID)	strpath_file = string.Format("{0}:\\{1}_{2}.xlsx", ltdrive[ltdrive.Count - 1], "LotID", DateTime.Now.ToString("yyyyMMdd_HHmmss"));
				else if (m_tesearch_process_type == xCommon.teSEARCH_PROCESS_TYPE.RECIPE)	strpath_file = string.Format("{0}:\\{1}_{2}.xlsx", ltdrive[ltdrive.Count - 1], "Recipe", DateTime.Now.ToString("yyyyMMdd_HHmmss"));
				else																		strpath_file = string.Format("{0}:\\{1}_{2}.xlsx", ltdrive[ltdrive.Count - 1], "Press", DateTime.Now.ToString("yyyyMMdd_HHmmss"));
				xdoc._Save(strpath_file);
				
				xUtility_Ex_Msg_Box._Information(this, string.Format("{0}\n{1} : {2}", xLanguage.Get_Text("Excel_Export_Success"), xLanguage.Get_Text("File_Path"), strpath_file));
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Task_Process_Excel_Export() Fail");
			}
			finally
			{
				xdoc._Set_End();

				this.Invoke(new MethodInvoker(delegate {	
					btn_process_export.Enabled = true;	 
					
					if (m_config.tact_show == true)	MessageBox.Show(this, m_xtime._Get_Progress_Time().ToString());
				}));
			}
		}

		private void	Task_Process_Image_Show(SourceGrid2.Position Grid_Pos)
		{
			try
			{
				string strreason_count			= grid_process_reason._get_cell_text(Grid_Pos.Row, Grid_Pos.Column);
				if (string.IsNullOrWhiteSpace(strreason_count) == true ||
					int.Parse(strreason_count) < 1)		return;		

				string strsearch_reason_code	= xCommon.Get_Reason_Code_English(grid_process_reason._get_col_header_text(0, Grid_Pos.Column));
				//if (strsearch_reason_code.Equals("OK", StringComparison.CurrentCultureIgnoreCase) == true)			return;
				if (strsearch_reason_code.Equals("NOT DEFINE", StringComparison.CurrentCultureIgnoreCase) == true ||
					strsearch_reason_code.Equals("2DCODE", StringComparison.CurrentCultureIgnoreCase) == true)
				{
					if (grid_process_reason._Count_Row > (Grid_Pos.Row + 1))
					{
						this.Invoke(new MethodInvoker(delegate
						{
							MessageBox.Show(this, xLanguage.Get_Text("Search_In_Total"), MessageBoxIcon.Information.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Information);
						}));

						return;
					}

					if (strsearch_reason_code.Equals("2DCODE", StringComparison.CurrentCultureIgnoreCase) != true)	strsearch_reason_code = "";
				}

				string streqp_no				= grid_process_eqp._get_cell_text(grid_process_eqp._row_active(), 0);
				string strsearch_type_value		= "";
				if		(m_tesearch_process_type == xCommon.teSEARCH_PROCESS_TYPE.LOTID)	strsearch_type_value = grid_process_info._get_cell_text(grid_process_info._row_active(), 1);
				else if (m_tesearch_process_type == xCommon.teSEARCH_PROCESS_TYPE.RECIPE)	strsearch_type_value = grid_process_info._get_cell_text(grid_process_info._row_active(), 2);
				else																		strsearch_type_value = grid_process_info._get_cell_text(grid_process_info._row_active(), 3);
				List<string> ltsearch_table		= new List<string>();
				if (m_dtprocess_eqp_no_to_lotid_to_table.ContainsKey(streqp_no) == true)
				{
					if (m_dtprocess_eqp_no_to_lotid_to_table[streqp_no].ContainsKey(strsearch_type_value) == true)
					{
						ltsearch_table			= m_dtprocess_eqp_no_to_lotid_to_table[streqp_no][strsearch_type_value];
					}
				}
				if (ltsearch_table.Count < 1)	return;



				JSON_EQP_INFO json						= m_dteqp_no_to_info[streqp_no];
				
				List<List<string>> ltdata				= new List<List<string>>();
				List<List<string>> ltdata_numerical		= new List<List<string>>();
				List<string> ltsearch_field				= new List<string>();
				List<string> ltinspection_type			= new List<string>();
				if (Grid_Pos.Row < (grid_process_reason._Count_Row - 1))
				{
					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Show(0, 2);	}));
					
					ltsearch_field.Add(m_config.field_name_reason[Grid_Pos.Row - 1]);	
					ltinspection_type.Add(m_config.inspection_type[Grid_Pos.Row - 1]);

					List<string> ltget_field_name_single = new List<string>();
					foreach (string strsingle in m_ltimage_get_field_name_single)	ltget_field_name_single.Add(strsingle);
					ltget_field_name_single.Add(m_config.field_name_detail_reason[m_dtkey_to_index[ltinspection_type[0]]]);

					if		(m_tesearch_process_type == xCommon.teSEARCH_PROCESS_TYPE.LOTID)	
						ltdata = m_xdb._Get_Process_Reason_Data(json.db_ip, json.db_port, json.db_name, json.db_user, json.db_password,
																ltget_field_name_single, m_config.field_name_numerical_value, ltsearch_table, m_dtprocess_start, m_dtprocess_end, ltsearch_field, strsearch_reason_code, json.db_query_add,
																m_tesearch_process_type, grid_process_info._get_cell_text(grid_process_info._row_active(), 1), out ltdata_numerical);
					else if (m_tesearch_process_type == xCommon.teSEARCH_PROCESS_TYPE.RECIPE)	
						ltdata = m_xdb._Get_Process_Reason_Data(json.db_ip, json.db_port, json.db_name, json.db_user, json.db_password,
																ltget_field_name_single, m_config.field_name_numerical_value, ltsearch_table, m_dtprocess_start, m_dtprocess_end, ltsearch_field, strsearch_reason_code, json.db_query_add,
																m_tesearch_process_type, grid_process_info._get_cell_text(grid_process_info._row_active(), 2), out ltdata_numerical);
					else																	
						ltdata = m_xdb._Get_Process_Reason_Data(json.db_ip, json.db_port, json.db_name, json.db_user, json.db_password,
																ltget_field_name_single, m_config.field_name_numerical_value, ltsearch_table, m_dtprocess_start, m_dtprocess_end, ltsearch_field, strsearch_reason_code, json.db_query_add,
																m_tesearch_process_type, grid_process_info._get_cell_text(grid_process_info._row_active(), 3), out ltdata_numerical);

					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));

					this.Invoke(new MethodInvoker(delegate {	m_popup_reason_single._Show(ltdata, ltdata_numerical, streqp_no, ltinspection_type[0], strsearch_reason_code, json);	}));
					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));
				}
				else
				{
					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Show(0, grid_process_reason._Count_Row - 2 + 2);	}));

					for (int nrow = 1; nrow < (grid_process_reason._Count_Row - 1); nrow++)
					{
						this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));

						strreason_count			= grid_process_reason._get_cell_text(nrow, Grid_Pos.Column);
						if (string.IsNullOrWhiteSpace(strreason_count) == true ||
							int.Parse(strreason_count) < 1)		continue;	

						ltsearch_field.Add(m_config.field_name_reason[nrow - 1]);	
						ltinspection_type.Add(m_config.inspection_type[nrow - 1]);
					}

					if		(m_tesearch_process_type == xCommon.teSEARCH_PROCESS_TYPE.LOTID)	
						ltdata = m_xdb._Get_Process_Reason_Data(json.db_ip, json.db_port, json.db_name, json.db_user, json.db_password,
															    m_ltimage_get_field_name_multi, m_config.field_name_numerical_value, ltsearch_table, m_dtprocess_start, m_dtprocess_end, ltsearch_field, strsearch_reason_code, json.db_query_add, 
															    m_tesearch_process_type, grid_process_info._get_cell_text(grid_process_info._row_active(), 1), out ltdata_numerical);
					else if (m_tesearch_process_type == xCommon.teSEARCH_PROCESS_TYPE.RECIPE)	
						ltdata = m_xdb._Get_Process_Reason_Data(json.db_ip, json.db_port, json.db_name, json.db_user, json.db_password,
															    m_ltimage_get_field_name_multi, m_config.field_name_numerical_value, ltsearch_table, m_dtprocess_start, m_dtprocess_end, ltsearch_field, strsearch_reason_code, json.db_query_add, 
															    m_tesearch_process_type, grid_process_info._get_cell_text(grid_process_info._row_active(), 2), out ltdata_numerical);
					else									
						ltdata = m_xdb._Get_Process_Reason_Data(json.db_ip, json.db_port, json.db_name, json.db_user, json.db_password,
															    m_ltimage_get_field_name_multi, m_config.field_name_numerical_value, ltsearch_table, m_dtprocess_start, m_dtprocess_end, ltsearch_field, strsearch_reason_code, json.db_query_add, 
															    m_tesearch_process_type, grid_process_info._get_cell_text(grid_process_info._row_active(), 3), out ltdata_numerical);
					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));

					this.Invoke(new MethodInvoker(delegate {	m_popup_reason_multi._Show(ltdata, ltdata_numerical, streqp_no, strsearch_reason_code, json);	}));	
					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Task_Process_Image_Show() Fail");
			}
			finally
			{
				this.Invoke(new MethodInvoker(delegate {	m_popup_progress.Visible = false;	grid_process_reason.Enabled = true;	 }));
			}
		}
		


		private	int 	Update_Process_Grid_EQP_No()
		{
			try
			{
				grid_process_eqp._grid_redraw(false);

				tsREASON_COUNT tsreason_final_count;
				Dictionary<string, tsREASON_COUNT> dtresult = new Dictionary<string, tsREASON_COUNT>();
				foreach (KeyValuePair<tsRESULT_KEY, tsREASON_COUNT> key_value in m_dtprocess_result_reason_final_count_total)	
				{
					if (dtresult.ContainsKey(key_value.Key.streqp_no) == true)	tsreason_final_count = dtresult[key_value.Key.streqp_no];
					else														tsreason_final_count = new tsREASON_COUNT();

					tsreason_final_count.nok += key_value.Value.nok;
					tsreason_final_count.nng += key_value.Value.nng;

					dtresult[key_value.Key.streqp_no] = tsreason_final_count;
				}

				var drresult_sort = dtresult.OrderBy(x => x.Key);

				grid_process_eqp._Count_Row = dtresult.Count + 1;

				List<int> ltrow_pos_min = new List<int>();
				List<int> ltrow_pos_max = new List<int>();
				int nrow = 0, nsum;
				double dpercent, dmax = double.MinValue, dmin = double.MaxValue;
				foreach (KeyValuePair<string, tsREASON_COUNT> key_value in drresult_sort)
				{
					nrow++;
					nsum		= key_value.Value.nok + key_value.Value.nng;
					
					grid_process_eqp._set_cell_text(nrow, 0, key_value.Key);
					grid_process_eqp._set_cell_text(nrow, 1, nsum.ToString());
					grid_process_eqp._set_cell_text(nrow, 2, key_value.Value.nok.ToString());
					grid_process_eqp._set_cell_text(nrow, 3, key_value.Value.nng.ToString());

					dpercent	= nsum == 0 ? 0 : (((double)key_value.Value.nok * 100) / (double)nsum);
					grid_process_eqp._set_cell_text(nrow, 4, string.Format("{0:F" + m_config.percent_decimal.ToString() + "}", dpercent));

					if (dpercent > 0)
					{
						if (dmin >= dpercent)
						{
							if (ltrow_pos_min.Count != 0 &&
								dmin != dpercent)	ltrow_pos_min.Clear();
							ltrow_pos_min.Add(nrow);

							dmin = dpercent;
						}

						if (dmax <= dpercent)	
						{
							if (ltrow_pos_max.Count != 0 &&
								dmax != dpercent)	ltrow_pos_max.Clear();
							ltrow_pos_max.Add(nrow);

							dmax = dpercent;
						}
					}
				}

				if (dmin != dmax)
				{
					foreach (int npos_min in ltrow_pos_min) grid_process_eqp._set_cell_color_fore(npos_min, 4, m_color_grid_min);
					foreach (int npos_max in ltrow_pos_max) grid_process_eqp._set_cell_color_fore(npos_max, 4, m_color_grid_max);
				}
				
				grid_process_eqp._grid_redraw(true);



				grid_process_reason._grid_redraw(false);

				grid_process_reason._Count_Col = 1;

				List<string> ltreason_type	= new List<string>();
				foreach (KeyValuePair<string, List<string>> key_value in m_dtprocess_insepction_type_to_reason_type)
				{
					ltreason_type.AddRange(key_value.Value);
				}
				ltreason_type = ltreason_type.Distinct().ToList();
				ltreason_type.Sort();

				foreach (string strreason in ltreason_type)
				{
					if (strreason.Equals("OK", StringComparison.CurrentCultureIgnoreCase) == true)	
					{
						grid_process_reason._Count_Col += 1;

						grid_process_reason._make_col_header(0, grid_process_reason._Count_Col - 1, xCommon.Get_Reason_Code(strreason), false, m_color_grid_col_header_back, m_color_grid_col_header_fore, ContentAlignment.MiddleCenter, m_font_grid_col_header);
						grid_process_reason._col_width(grid_process_reason._Count_Col - 1, m_config.grid_reason_col_width_min);

						m_dtprocess_reason_type_to_col_no[strreason] = grid_process_reason._Count_Col - 1;

						break;
					}
				}

				foreach (string strreason in ltreason_type)
				{
					if (strreason.Equals("OK", StringComparison.CurrentCultureIgnoreCase) != true)	
					{
						grid_process_reason._Count_Col += 1;

						grid_process_reason._make_col_header(0, grid_process_reason._Count_Col - 1, xCommon.Get_Reason_Code(strreason), false, m_color_grid_col_header_back, m_color_grid_col_header_fore, ContentAlignment.MiddleCenter, m_font_grid_col_header);
						grid_process_reason._col_width(grid_process_reason._Count_Col - 1, m_config.grid_reason_col_width_min);

						m_dtprocess_reason_type_to_col_no[strreason] = grid_process_reason._Count_Col - 1;
					}
				}

				grid_process_reason._grid_redraw(true);
			}
			catch (Exception ex)
			{
				grid_process_eqp._grid_redraw(true);
				grid_process_reason._grid_redraw(true);

				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Update_Process_Grid_EQP_No() Fail");

				return -1;
			}

			return 1;
		}

		private	int 	Update_Process_Grid_LotID(string strEQP_No)
		{
			try
			{
				grid_process_reason._grid_redraw(false);

				int nrow, ncol;
				for (nrow = 1; nrow < grid_process_reason._Count_Row; nrow++)
				{
					for (ncol = 1; ncol < grid_process_reason._Count_Col; ncol++)	grid_process_reason._set_cell_text(nrow, ncol, "");
				}

				grid_process_reason._grid_redraw(true);



				grid_process_info._grid_redraw(false);

				grid_process_info._Count_Row = 1;

				tsRESULT_KEY tskey		= new tsRESULT_KEY();
				List<int> ltrow_pos_min = new List<int>();
				List<int> ltrow_pos_max = new List<int>();
				int nsum;
				double dpercent, dmax = double.MinValue, dmin = double.MaxValue;
				foreach (KeyValuePair<tsRESULT_KEY, Dictionary<string, tsREASON_COUNT>> key_value_main in m_dtprocess_result_reason_final_count_lotid)	
				{
					foreach (KeyValuePair<string, tsREASON_COUNT> key_value_sub in key_value_main.Value)
					{
						if (strEQP_No == key_value_main.Key.streqp_no)
						{
							tskey.streqp_no					= strEQP_No;
							tskey.strsub_data				= key_value_sub.Key;

							grid_process_info._Count_Row	+= 1;

							nrow							= grid_process_info._Count_Row - 1;
							nsum							= key_value_sub.Value.nok + key_value_sub.Value.nng;

							if (m_dtprocess_sub_data.ContainsKey(tskey) == true)
							{
								grid_process_info._set_cell_text(nrow, 0, m_dtprocess_sub_data[tskey].strdate.Substring(2));
								grid_process_info._set_cell_text(nrow, 1, m_dtprocess_sub_data[tskey].strlotid);
								grid_process_info._set_cell_text(nrow, 2, m_dtprocess_sub_data[tskey].strrecipe);
								grid_process_info._set_cell_text(nrow, 3, m_dtprocess_sub_data[tskey].strpress_die);
							}
							grid_process_info._set_cell_text(nrow, 4, nsum.ToString());
							grid_process_info._set_cell_text(nrow, 5, key_value_sub.Value.nok.ToString());
							grid_process_info._set_cell_text(nrow, 6, key_value_sub.Value.nng.ToString());

							dpercent						= nsum == 0 ? 0 : (((double)key_value_sub.Value.nok * 100) / (double)nsum);
							grid_process_info._set_cell_text(nrow, 7, nsum == 0 ? "0" : string.Format("{0:F" + m_config.percent_decimal.ToString() + "}", dpercent));

							if (dpercent > 0)
							{
								if (dmin >= dpercent)
								{
									if (ltrow_pos_min.Count != 0 &&
										dmin != dpercent)	ltrow_pos_min.Clear();
									ltrow_pos_min.Add(nrow);

									dmin = dpercent;
								}

								if (dmax <= dpercent)	
								{
									if (ltrow_pos_max.Count != 0 &&
										dmax != dpercent)	ltrow_pos_max.Clear();
									ltrow_pos_max.Add(nrow);

									dmax = dpercent;
								}
							}
						}
					}
				}

				if (dmin != dmax)
				{
					foreach (int npos_min in ltrow_pos_min) grid_process_info._set_cell_color_fore(npos_min, 7, m_color_grid_min);
					foreach (int npos_max in ltrow_pos_max) grid_process_info._set_cell_color_fore(npos_max, 7, m_color_grid_max);
				}

				grid_process_info._grid_redraw(true);
			}
			catch (Exception ex)
			{
				grid_process_reason._grid_redraw(true);
				grid_process_info._grid_redraw(true);
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Update_Process_Grid_LotID({0}) Fail", strEQP_No);
				return -1;
			}
			return 1;
		}

		private	int 	Update_Process_Grid_Reason(string strEQP_No, string strSearch_Type_Value, bool bAll)
		{
			try
			{
				grid_process_reason._grid_redraw(false);

				int nrow = 0, ncol;
				if (bAll == true)
				{
					Dictionary<string, int> dtreason_type_to_count;
					Dictionary<string, Dictionary<string, int>> dtresult_eqp_reason_count = new Dictionary<string, Dictionary<string, int>>();
					foreach (tsRESULT_KEY tskey in m_ltprocess_key_sort)
					{
						if (tskey.streqp_no != strEQP_No)	continue;

						foreach (KeyValuePair<string, Dictionary<string, Dictionary<string, int>>> key_value_main in m_dtprocess_result_reason_type_count[tskey])
						{
							foreach (KeyValuePair<string, Dictionary<string, int>> key_value_middle in key_value_main.Value)
							{
								if (dtresult_eqp_reason_count.ContainsKey(key_value_middle.Key) == true)	dtreason_type_to_count = dtresult_eqp_reason_count[key_value_middle.Key];
								else																		dtreason_type_to_count = new Dictionary<string, int>();

								foreach (KeyValuePair<string, int> key_value_sub in key_value_middle.Value)
								{
									if (dtreason_type_to_count.ContainsKey(key_value_sub.Key) == true)	dtreason_type_to_count[key_value_sub.Key] += key_value_sub.Value;
									else																dtreason_type_to_count[key_value_sub.Key] = key_value_sub.Value;
								}

								dtresult_eqp_reason_count[key_value_middle.Key] = dtreason_type_to_count;
							}
						}
					}

					foreach (KeyValuePair<string, Dictionary<string, int>> key_value_main in dtresult_eqp_reason_count)
					{
						nrow = m_dtkey_to_index[key_value_main.Key] + 1;

						foreach (KeyValuePair<string, int> key_value_sub in key_value_main.Value)
						{
							grid_process_reason._set_cell_text(nrow, m_dtprocess_reason_type_to_col_no[key_value_sub.Key], key_value_sub.Value.ToString());
						}
					}
				}
				else
				{
					foreach (tsRESULT_KEY tskey in m_ltprocess_key_sort)
					{
						if (tskey.streqp_no != strEQP_No)	continue;

						foreach (KeyValuePair<string, Dictionary<string, Dictionary<string, int>>> key_value_main in m_dtprocess_result_reason_type_count[tskey])
						{
							if (key_value_main.Key != strSearch_Type_Value)	continue;
								
							foreach (KeyValuePair<string, Dictionary<string, int>> key_value_middle in key_value_main.Value)
							{
								nrow = m_dtkey_to_index[key_value_middle.Key] + 1;

								foreach (KeyValuePair<string, int> key_value_sub in key_value_middle.Value)
								{
									grid_process_reason._set_cell_text(nrow, m_dtprocess_reason_type_to_col_no[key_value_sub.Key], key_value_sub.Value.ToString());
								}
							}
						}

						break;
					}
				}

				int nsum;
				string strcount;
				for (ncol = 1; ncol < grid_process_reason._Count_Col; ncol++)
				{
					nsum = 0;

					for (nrow = 1; nrow < (grid_process_reason._Count_Row - 1); nrow++)
					{
						strcount = grid_process_reason._get_cell_text(nrow, ncol);
						
						nsum += string.IsNullOrWhiteSpace(strcount) == true ? 0 : int.Parse(strcount);
					}

					grid_process_reason._set_cell_text(grid_process_reason._Count_Row - 1, ncol, nsum.ToString());
					grid_process_reason._set_cell_font(grid_process_reason._Count_Row - 1, ncol, m_font_grid_col_header);
				}

				grid_process_reason._grid_redraw(true);
			}
			catch (Exception ex)
			{
				grid_process_reason._grid_redraw(true);
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Update_Process_Grid_Reason({0}, {1}) Fail", strEQP_No, strSearch_Type_Value);
				return -1;
			}
			return 1;
		}



		private int 	Update_Process_Chart_EQP_No()
		{
			try
			{
				if (grid_process_eqp._Count_Row < 2)	return 1;

				string[] astrlabel	= new string[grid_process_eqp._Count_Row - 1];
				double[] addata		= new double[grid_process_eqp._Count_Row - 1];
				int[] ancolor		= new int[grid_process_eqp._Count_Row - 1];
				string streqp_no	= "";
				Color color;
				for (int nrow = 1; nrow < grid_process_eqp._Count_Row; nrow++)
				{
					streqp_no			= grid_process_eqp._get_cell_text(nrow, 0);
					color				= m_tscolor.dteqp_no_to_color[streqp_no];
					astrlabel[nrow - 1]	= streqp_no;
					addata[nrow - 1]	= double.Parse(grid_process_eqp._get_cell_text(nrow, 4));
					ancolor[nrow - 1]	= color.R * 0x10000 + color.G * 0x100 + color.B;
				}



				XYChart c = new XYChart(cv_process_eqp.Width - 2, cv_process_eqp.Height - 2);
				
				c.setColor(ChartDirector.Chart.TextColor, 0x333333);

				c.setPlotArea(30, 15, cv_process_eqp.Width - 40, cv_process_eqp.Height - 55, ChartDirector.Chart.Transparent, -1, ChartDirector.Chart.Transparent, 0xcccccc);

				c.addBarLayer3(addata, ancolor);
				c.xAxis().setColors(ChartDirector.Chart.Transparent);
				c.xAxis().setLabels(astrlabel);
				c.yAxis().setColors(ChartDirector.Chart.Transparent);
				c.yAxis().setLinearScale(0, 100, 10);
				c.yAxis().setTickDensity(20);

				BarLayer layer = c.addBarLayer(addata, 0x6699bb);
				layer.setAggregateLabelStyle();
				layer.setAggregateLabelFormat(m_config.graph_unit_display == true ? "{value}%" : "{value}");
				layer.setAggregateLabelStyle("Arial", xCommon.m_ngraph_value_font_size);

				cv_process_eqp.Chart	= c;
				cv_process_eqp.ImageMap	= c.getHTMLImageMap("clickable", "", "title='{xLabel}:{value}%'");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Update_Process_Chart_EQP_No() Fail");
				return -1;
			}
			return 1;
		}

		internal int 	Update_Process_Chart_Date_Bar()
		{
			try
			{
				if (grid_process_info._Count_Row < 2)	return 1;

				string streqp_no	= grid_process_eqp._get_cell_text(grid_process_eqp._row_active(), 0);
				Color color			= m_tscolor.dteqp_no_to_color[streqp_no];

				string[] astrlabel	= new string[grid_process_info._Count_Row - 1];
				double[] addata		= new double[grid_process_info._Count_Row - 1];
				int[] ancolor		= new int[grid_process_info._Count_Row - 1];
				for (int nrow = 1; nrow < grid_process_info._Count_Row; nrow++)
				{
					if		(m_tesearch_process_type == xCommon.teSEARCH_PROCESS_TYPE.LOTID)	astrlabel[nrow - 1]	= grid_process_info._get_cell_text(nrow, 1);
					else if (m_tesearch_process_type == xCommon.teSEARCH_PROCESS_TYPE.RECIPE)	astrlabel[nrow - 1]	= grid_process_info._get_cell_text(nrow, 2);
					else																		astrlabel[nrow - 1]	= grid_process_info._get_cell_text(nrow, 3);
					addata[nrow - 1]	= double.Parse(grid_process_info._get_cell_text(nrow, 7));
					ancolor[nrow - 1]	= color.R * 0x10000 + color.G * 0x100 + color.B;
				}



				XYChart c = new XYChart(cv_process_info.Width - 2, cv_process_info.Height - 2);
				
				c.setColor(ChartDirector.Chart.TextColor, 0x333333);

				c.setPlotArea(30, 15, cv_process_info.Width - 40, cv_process_info.Height - 55, ChartDirector.Chart.Transparent, -1, ChartDirector.Chart.Transparent, 0xcccccc);

				c.addBarLayer3(addata, ancolor);
				c.xAxis().setColors(ChartDirector.Chart.Transparent);
				c.xAxis().setLabels(astrlabel);
				c.yAxis().setColors(ChartDirector.Chart.Transparent);
				c.yAxis().setLinearScale(0, 100, 10);
				c.yAxis().setTickDensity(20);

				BarLayer layer = c.addBarLayer(addata, 0x6699bb);
				layer.setAggregateLabelStyle();
				layer.setAggregateLabelFormat(m_config.graph_unit_display == true ? "{value}%" : "{value}");
				layer.setAggregateLabelStyle("Arial", xCommon.m_ngraph_value_font_size);
				
				cv_process_info.Chart		= c;
				cv_process_info.ImageMap	= c.getHTMLImageMap("clickable", "", "title='{xLabel}:{value}%'");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Update_Process_Chart_Date_Bar() Fail");
				return -1;
			}
			return 1;
		}

		internal int 	Update_Process_Chart_Date_Line()
		{
			try
			{
				if (grid_process_info._Count_Row < 2)	return 1;

				string streqp_no	= grid_process_eqp._get_cell_text(grid_process_eqp._row_active(), 0);
				Color color			= m_tscolor.dteqp_no_to_color[streqp_no];

				string[] astrlabel	= new string[grid_process_info._Count_Row - 1];
				double[] ddata		= new double[grid_process_info._Count_Row - 1];
				for (int nrow = 1; nrow < grid_process_info._Count_Row; nrow++)
				{
					if		(m_tesearch_process_type == xCommon.teSEARCH_PROCESS_TYPE.LOTID)	astrlabel[nrow - 1]	= grid_process_info._get_cell_text(nrow, 1);
					else if (m_tesearch_process_type == xCommon.teSEARCH_PROCESS_TYPE.RECIPE)	astrlabel[nrow - 1]	= grid_process_info._get_cell_text(nrow, 2);
					else																		astrlabel[nrow - 1]	= grid_process_info._get_cell_text(nrow, 3);
					ddata[nrow - 1]		= double.Parse(grid_process_info._get_cell_text(nrow, 7));
				}



				XYChart c = new XYChart(cv_process_info.Width - 2, cv_process_info.Height - 2);
				
				c.setPlotArea(30, 15, cv_process_info.Width - 40, cv_process_info.Height - 55, 0xffffff, -1, -1, 0xc0c0c0, -1);
				
				c.xAxis().setLabels(astrlabel);
				c.yAxis().setLabelFormat("{value}");
				c.yAxis().setLinearScale(0, 100, 10);

				LineLayer layer = c.addLineLayer();
				layer.addDataSet(ddata, color.R * 0x10000 + color.G * 0x100 + color.B, "").setDataSymbol(ChartDirector.Chart.SquareSymbol, 7);
				layer.setDataLabelFormat(m_config.graph_unit_display == true ? "{value}%" : "{value}");
				layer.setAggregateLabelStyle("Arial", xCommon.m_ngraph_value_font_size);

				cv_process_info.Chart		= c;
				cv_process_info.ImageMap	= c.getHTMLImageMap("clickable", "", "title='{xLabel}:{value}%'");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Update_Process_Chart_Date_Line() Fail");
				return -1;
			}
			return 1;
		}

		internal int 	Update_Process_Chart_Reason(int nSelect_Row)
		{
			try
			{
				if (grid_process_reason._Count_Col < 2)	return 1;

				string strinspection_type	= xCommon.Get_Inspection_Type_English(grid_process_reason._get_row_header_text(nSelect_Row, 0));
				Color color					= Color.Black;
				if (m_tscolor.dtinspection_type_to_color.ContainsKey(strinspection_type) == true)	color = m_tscolor.dtinspection_type_to_color[strinspection_type];
				lb_process_reason.Text		= string.Format("{0} [{1}]", xLanguage.Get_Text("Reason"), xCommon.Get_Inspection_Type(strinspection_type));
				
				int ncol_no_not_define		= Get_Col_No_Reason_Type_Not_Define(grid_process_reason, ck_process_chart_reason_not_define_exclude);
				int ncol_no_ok				= Get_Col_No_Reason_Type_OK(grid_process_reason);
				
				string[] astrlabel;
				double[] addata;
				int[] ancolor;
				if (ncol_no_ok > 0)	
				{
					astrlabel				= new string[grid_process_reason._Count_Col - (ck_process_chart_reason_ok_display.Checked == true ? 1 : 2) - (ncol_no_not_define > 0 ? 1 : 0)];
					addata					= new double[grid_process_reason._Count_Col - (ck_process_chart_reason_ok_display.Checked == true ? 1 : 2) - (ncol_no_not_define > 0 ? 1 : 0)];
					ancolor					= new int[grid_process_reason._Count_Col - (ck_process_chart_reason_ok_display.Checked == true ? 1 : 2) - (ncol_no_not_define > 0 ? 1 : 0)];
				}
				else				
				{
					astrlabel				= new string[grid_process_reason._Count_Col - (ncol_no_not_define > 0 ? 1 : 0)];
					addata					= new double[grid_process_reason._Count_Col - (ncol_no_not_define > 0 ? 1 : 0)];
					ancolor					= new int[grid_process_reason._Count_Col - (ncol_no_not_define > 0 ? 1 : 0)];
				}
									
				int nindex					= 0;
				string strget_count;		
				double dcount_total			= 0;
				if (astrlabel.Length > 0)
				{
					for (int ncol = 1; ncol < grid_process_reason._Count_Col; ncol++)
					{
						if (ncol_no_not_define == ncol)	continue;

						strget_count = grid_process_reason._get_cell_text(nSelect_Row, ncol);
						if		(ck_process_chart_reason_ok_display.Checked == true)
						{
							astrlabel[nindex]	= grid_process_reason._get_col_header_text(0, ncol);
							nindex++;
							dcount_total		+= string.IsNullOrWhiteSpace(strget_count) == true ? 0 : double.Parse(strget_count);
						}
						else if (xCommon.Get_Reason_Code_English(grid_process_reason._get_col_header_text(0, ncol)) != "OK")
						{
							astrlabel[nindex]	= grid_process_reason._get_col_header_text(0, ncol);
							nindex++;
							dcount_total		+= string.IsNullOrWhiteSpace(strget_count) == true ? 0 : double.Parse(strget_count);
						}
					}
				
					nindex = 0;
					for (int ncol = 1; ncol < grid_process_reason._Count_Col; ncol++)
					{
						if (ncol_no_not_define == ncol)	continue;

						strget_count = grid_process_reason._get_cell_text(nSelect_Row, ncol);
						if		(ck_process_chart_reason_ok_display.Checked == true)
						{
							addata[nindex]		= string.IsNullOrWhiteSpace(strget_count) == true ? 0 : double.Parse(string.Format("{0:F" + m_config.percent_decimal.ToString() + "}", dcount_total == 0 ? 0 : double.Parse(strget_count) * 100 / dcount_total));
							ancolor[nindex]		= color.R * 0x10000 + color.G * 0x100 + color.B;
							nindex++;
						}
						else if (xCommon.Get_Reason_Code_English(grid_process_reason._get_col_header_text(0, ncol)) != "OK")
						{
							addata[nindex]		= string.IsNullOrWhiteSpace(strget_count) == true ? 0 : double.Parse(string.Format("{0:F" + m_config.percent_decimal.ToString() + "}", dcount_total == 0 ? 0 : double.Parse(strget_count) * 100 / dcount_total));
							ancolor[nindex]		= color.R * 0x10000 + color.G * 0x100 + color.B;
							nindex++;
						}
					}
				}



				XYChart c = new XYChart(cv_process_reason.Width - 2, cv_process_reason.Height - 2);
				
				c.setColor(ChartDirector.Chart.TextColor, 0x333333);

				c.setPlotArea(30, 15, cv_process_reason.Width - 40, cv_process_reason.Height - 55, ChartDirector.Chart.Transparent, -1, ChartDirector.Chart.Transparent, 0xcccccc);

				c.addBarLayer3(addata, ancolor);
				c.xAxis().setColors(ChartDirector.Chart.Transparent);
				c.xAxis().setLabels(astrlabel);
				c.yAxis().setColors(ChartDirector.Chart.Transparent);
				c.yAxis().setLinearScale(0, 100, 10);
				c.yAxis().setTickDensity(20);

				BarLayer layer = c.addBarLayer(addata, 0x6699bb);
				layer.setAggregateLabelStyle();
				layer.setAggregateLabelFormat(m_config.graph_unit_display == true ? "{value}%" : "{value}");
				layer.setAggregateLabelStyle("Arial", xCommon.m_ngraph_value_font_size);
				
				cv_process_reason.Chart		= c;
				cv_process_reason.ImageMap	= c.getHTMLImageMap("clickable", "", "title='{xLabel}:{value}%'");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Update_Process_Chart_Reason() Fail");
				return -1;
			}
			return 1;
		}

		internal int 	Update_Process_Chart_Reason_All()
		{
			try
			{
				if (grid_process_reason._Count_Col < 2)	return 1;

				lb_process_reason.Text	= string.Format("{0} [{1}]", xLanguage.Get_Text("Reason"), xLanguage.Get_Text("All"));

				int ncol_no_not_define	= Get_Col_No_Reason_Type_Not_Define(grid_process_reason, ck_process_chart_reason_not_define_exclude);
				int ncol_no_ok			= Get_Col_No_Reason_Type_OK(grid_process_reason);

				string[] astrlabel;
				double[][] addata;
				if (ncol_no_ok > 0)
				{
					astrlabel			= new string[grid_process_reason._Count_Col - (ck_process_chart_reason_ok_display.Checked == true ? 1 : 2) - (ncol_no_not_define > 0 ? 1 : 0)];
					addata				= new double[grid_process_reason._Count_Row - 1][];
				}
				else
				{
					astrlabel			= new string[grid_process_reason._Count_Col - (ncol_no_not_define > 0 ? 1 : 0)];
					addata				= new double[grid_process_reason._Count_Row - 1][];
				}

				int nindex				= 0;
				if (astrlabel.Length > 0)
				{
					for (int ncol = 1; ncol < grid_process_reason._Count_Col; ncol++)
					{
						if (ncol_no_not_define == ncol)	continue;

						if		(ck_process_chart_reason_ok_display.Checked == true)
						{
							astrlabel[nindex]	= grid_process_reason._get_col_header_text(0, ncol);
							nindex++;
						}
						else if (xCommon.Get_Reason_Code_English(grid_process_reason._get_col_header_text(0, ncol)) != "OK")
						{
							astrlabel[nindex]	= grid_process_reason._get_col_header_text(0, ncol);
							nindex++;
						}
					}

					string strget_count;
					double[] dcount_total	= new double[grid_process_reason._Count_Row - 1];
					for (int nrow = 1; nrow < grid_process_reason._Count_Row; nrow++)
					{
						dcount_total[nrow - 1]			= 0;
						for (int ncol = 1; ncol < grid_process_reason._Count_Col; ncol++)
						{
							if (ncol_no_not_define == ncol)	continue;

							strget_count = grid_process_reason._get_cell_text(nrow, ncol);
							if		(ck_process_chart_reason_ok_display.Checked == true)
							{
								dcount_total[nrow - 1]	+= string.IsNullOrWhiteSpace(strget_count) == true ? 0 : double.Parse(strget_count);
							}
							else if (xCommon.Get_Reason_Code_English(grid_process_reason._get_col_header_text(0, ncol)) != "OK")
							{
								dcount_total[nrow - 1]	+= string.IsNullOrWhiteSpace(strget_count) == true ? 0 : double.Parse(strget_count);
							}
						}
					}
				
					for (int nrow = 1; nrow < grid_process_reason._Count_Row; nrow++)
					{
						nindex				= 0;
						if (ncol_no_ok > 0)	addata[nrow - 1]	= new double[grid_process_reason._Count_Col - (ck_process_chart_reason_ok_display.Checked == true ? 1 : 2) - (ncol_no_not_define > 0 ? 1 : 0)];
						else				addata[nrow - 1]	= new double[grid_process_reason._Count_Col - (ncol_no_not_define > 0 ? 1 : 0)];
						for (int ncol = 1; ncol < grid_process_reason._Count_Col; ncol++)
						{
							if (ncol_no_not_define == ncol)	continue;

							strget_count = grid_process_reason._get_cell_text(nrow, ncol);
							if		(ck_process_chart_reason_ok_display.Checked == true)
							{
								addata[nrow - 1][nindex]		= string.IsNullOrWhiteSpace(strget_count) == true ? 0 : double.Parse(string.Format("{0:F" + m_config.percent_decimal.ToString() + "}", dcount_total[nrow - 1] == 0 ? 0 : double.Parse(strget_count) * 100 / dcount_total[nrow - 1]));
								nindex++;
							}
							else if (xCommon.Get_Reason_Code_English(grid_process_reason._get_col_header_text(0, ncol)) != "OK")
							{
								addata[nrow - 1][nindex]		= string.IsNullOrWhiteSpace(strget_count) == true ? 0 : double.Parse(string.Format("{0:F" + m_config.percent_decimal.ToString() + "}", dcount_total[nrow - 1] == 0 ? 0 : double.Parse(strget_count) * 100 / dcount_total[nrow - 1]));
								nindex++;
							}
						}
					}
				}



				XYChart c = new XYChart(cv_process_reason.Width - 2, cv_process_reason.Height - 2);

				c.setPlotArea(30, 15, cv_process_reason.Width - 40, cv_process_reason.Height - 55, 0xffffff, 0xf8f8f8, ChartDirector.Chart.Transparent, c.dashLineColor(0xcccccc, ChartDirector.Chart.DotLine), c.dashLineColor(0xcccccc, ChartDirector.Chart.DotLine));
				
				if (m_config.inspection_type.Count <= 9)	c.addLegend(300, -10, false, "Arial Bold", 10).setBackground(ChartDirector.Chart.Transparent);
				else										c.addLegend(30, -10, false, "Arial Bold", 8).setBackground(ChartDirector.Chart.Transparent);

				c.xAxis().setLabels(astrlabel);
				c.xAxis().setTickOffset(0.5);
				c.xAxis().setWidth(1);
				c.yAxis().setWidth(1);
				c.yAxis().setLinearScale(0, 100, 10);

				BarLayer layer = c.addBarLayer2(ChartDirector.Chart.Side);
				string strreason_type;
				Color color;
				for (int nrow = 1; nrow < grid_process_reason._Count_Row; nrow++)	
				{
					strreason_type	= xCommon.Get_Inspection_Type_English(grid_process_reason._get_row_header_text(nrow, 0));
					color			= strreason_type != "-" ? m_tscolor.dtinspection_type_to_color[strreason_type] : m_color_default;

					if (nrow + 1 >= grid_process_reason._Count_Row)	layer.addDataSet(addata[nrow - 1], color.R * 0x10000 + color.G * 0x100 + color.B, grid_process_reason._get_row_header_text(nrow, 0));
					else											layer.addDataSet(addata[nrow - 1], color.R * 0x10000 + color.G * 0x100 + color.B, m_config.inspection_type_short_name[nrow - 1]);
				}
				layer.setBarGap(0.2, ChartDirector.Chart.TouchBar);
				layer.setAggregateLabelStyle();
				layer.setAggregateLabelFormat(m_config.graph_unit_display == true ? "{value}%" : "{value}");
				layer.setAggregateLabelStyle("Arial", xCommon.m_ngraph_value_font_size);

				cv_process_reason.Chart		= c;
				cv_process_reason.ImageMap	= c.getHTMLImageMap("clickable", "", "title='{dataSetName} on {xLabel}:{value}%'");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Update_Process_Chart_Reason_All() Fail");

				return -1;
			}

			return 1;
		}

		private int		Update_Process_To_Table(string strEQP_No, Dictionary<string, List<string>> dtLotID_To_Table)
		{
			try
			{
				lock (m_lock)
				{
					List<string> lttable;
					Dictionary<string, List<string>> dtlotid_to_table;
					if (m_dtprocess_eqp_no_to_lotid_to_table.ContainsKey(strEQP_No) == true)	dtlotid_to_table = m_dtprocess_eqp_no_to_lotid_to_table[strEQP_No];
					else																	dtlotid_to_table = new Dictionary<string, List<string>>();
					foreach (KeyValuePair<string, List<string>> key_value in dtLotID_To_Table)
					{
						if (dtlotid_to_table.ContainsKey(key_value.Key) == true)	lttable = dtlotid_to_table[key_value.Key];
						else														lttable = new List<string>();

						foreach (string strtable in key_value.Value)
						{
							if (lttable.Contains(strtable) != true)	lttable.Add(strtable);
						}

						dtlotid_to_table[key_value.Key] = lttable;
					}

					m_dtprocess_eqp_no_to_lotid_to_table[strEQP_No] = dtlotid_to_table;
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Update_Process_Chart_Reason_All() Fail");
				return -1;
			}
			return 1;
		}
		#endregion

		#region Search - Date
		private void	grid_date_eqp__grid_event_click(object sender, SourceGrid2.PositionEventArgs e)
		{
			try
			{
				if (e.Position.Row < 1)	return;

				for (int nrow = 1; nrow < grid_date_reason._Count_Row; nrow++)
				{
					for (int ncol = 1; ncol < grid_date_reason._Count_Col; ncol++)	grid_date_reason._set_cell_text(nrow, ncol, "");
				}

				Update_Date_Grid_Date(grid_date_eqp._get_cell_text(e.Position.Row, 0));
				Update_Date_Grid_Reason(grid_date_eqp._get_cell_text(e.Position.Row, 0), "");

				if (ck_date_chart_reason_all_display.Checked == true)	Update_Date_Chart_Reason_All();
				else													Update_Date_Chart_Reason(grid_date_reason._Count_Row - 1);

				if (rdo_date_chart_type_bar.Checked == true)	Update_Date_Chart_Date_Bar();
				else											Update_Date_Chart_Date_Line();

				grid_date_reason._grid_active(grid_date_reason._Count_Row - 1, 1);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.grid_date_eqp__grid_event_click() Fail");
			}
		}

		private void	grid_date_date__grid_event_click(object sender, SourceGrid2.PositionEventArgs e)
		{
			try
			{
				if (e.Position.Row < 1)	return;

				for (int nrow = 1; nrow < grid_date_reason._Count_Row; nrow++)
				{
					for (int ncol = 1; ncol < grid_date_reason._Count_Col; ncol++)	grid_date_reason._set_cell_text(nrow, ncol, "");
				}
					
				if (grid_date_date._get_cell_text(e.Position.Row, 1) == "0" &&
					grid_date_date._get_cell_text(e.Position.Row, 2) == "0")
				{
					XYChart chart_initialize	= new XYChart(cv_date_reason.Width - 2, cv_date_reason.Height - 2);
					cv_date_reason.Chart		= chart_initialize;

					lb_date_reason.Text			= string.Format("{0} [???]", xLanguage.Get_Text("Reason"));
				}
				else
				{
					Update_Date_Grid_Reason(grid_date_eqp._get_cell_text(grid_date_eqp._row_active(), 0), grid_date_date._get_cell_text(e.Position.Row, 0));

					if (ck_date_chart_reason_all_display.Checked == true)	Update_Date_Chart_Reason_All();
					else													Update_Date_Chart_Reason(grid_date_reason._Count_Row - 1);

					grid_date_reason._grid_active(grid_date_reason._Count_Row - 1, 1);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.grid_date_date__grid_event_click() Fail");
			}
		}

		private void	grid_date_reason__grid_event_click(object sender, SourceGrid2.PositionEventArgs e)
		{
			try
			{
				if (e.Position.Row < 1 ||
					e.Position.Column < 1)	return;

				if (ck_date_chart_reason_all_display.Checked == true)	Update_Date_Chart_Reason_All();
				else													Update_Date_Chart_Reason(e.Position.Row);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.grid_date_reason__grid_event_click() Fail");
			}
		}

		private void	grid_date_reason__grid_event_double_click(object sender, SourceGrid2.PositionEventArgs e)
		{
			try
			{
				if (e.Position.Row < 1					||
					e.Position.Column < 1				||
					grid_date_eqp._row_active() < 1		||
					grid_date_date._row_active() < 1	||
					m_popup_progress.Visible == true)	return;

				if (grid_date_reason._Count_Row > (e.Position.Row + 1))
				{
					if (m_config.image_show[e.Position.Row - 1] != true)	return;
				}

				grid_date_reason.Enabled = false;
				
				Task.Run(() => Task_Date_Image_Show(e.Position));
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.grid_date_reason__grid_event_click() Fail");
			}
		}



		private void	btn_date_data_search_Click(object sender, EventArgs e)
		{
			try
			{
				m_xtime._Set_Start();

				m_dtdate_start			= new DateTime(dt_date_start.Value.Year, dt_date_start.Value.Month, dt_date_start.Value.Day, dt_date_start.Value.Hour, 0, 0);
				DateTime dt_end			= dt_date_start.Value.AddDays(dt_date_start.Value.Hour == 0 ? cb_date_search_day.SelectedIndex : cb_date_search_day.SelectedIndex + 1);
				m_dtdate_end			= new DateTime(dt_end.Year, dt_end.Month,dt_end.Day, dt_date_start.Value.Hour == 0 ? 23 : (dt_date_start.Value.Hour - 1), 0, 0);
				m_ndate_search_day		= cb_date_search_day.SelectedIndex + 1;
				m_ltdate_key_sort.Clear();
				m_dtdate_eqp_no_to_table.Clear();
				m_dtdate_reason_type_to_col_no.Clear();
				m_dtdate_insepction_type_to_reason_type.Clear();
				m_dtdate_result_reason_type_count.Clear();
				m_dtdate_result_reason_final_count.Clear();

				grid_date_eqp._Count_Row		= 1;
				grid_date_date._Count_Row		= 1;
				grid_date_reason._Count_Col		= 1;

				XYChart chart_initialize		= new XYChart(cv_date_eqp.Width - 2, cv_date_eqp.Height - 2);
				cv_date_eqp.Chart				= chart_initialize;
				
				chart_initialize				= new XYChart(cv_date_date.Width - 2, cv_date_date.Height - 2);
				cv_date_date.Chart				= chart_initialize;
				
				chart_initialize				= new XYChart(cv_date_reason.Width - 2, cv_date_reason.Height - 2);
				cv_date_reason.Chart			= chart_initialize;
				lb_date_reason.Text				= string.Format("{0} [???]", xLanguage.Get_Text("Reason"));



				int nrow;
				string streqp_name;
				JSON_EQP_INFO json;
				int nstart	= int.Parse(dt_date_start.Value.AddDays(-1).ToString("yyyyMMdd"));
				int nend	= int.Parse(dt_date_start.Value.AddDays(dt_date_start.Value.Hour == 0 ? cb_date_search_day.SelectedIndex : (cb_date_search_day.SelectedIndex + 1)).ToString("yyyyMMdd"));

				for (nrow = 1; nrow < grid_eqp_no._Count_Row; nrow++)
				{
					if (grid_eqp_no._get_checkbox_checked(nrow, 0) == true &&
						grid_eqp_no._get_checkbox_color_fore(nrow, 0) == Color.Blue)
					{
						streqp_name								= grid_eqp_no._get_checkbox_text(nrow, 0);
						json									= m_dteqp_no_to_info[streqp_name];
						m_dtdate_eqp_no_to_table[streqp_name]	= m_xdb._Get_Table_List(json.db_ip, json.db_port, json.db_name, json.db_user, json.db_password, m_config.table_main_delete_text, nstart, nend);
					}
				}

				m_strdate_search_lotid		= txt_date_lotid.Text.Trim().ToUpper();
				m_strdate_search_recipe		= cb_date_recipe.SelectedItem.ToString().ToUpper();

				if (m_dtdate_eqp_no_to_table.Count > 0)
				{
					btn_date_data_search.Enabled = false;

					int ncount_max = 0;
					foreach (KeyValuePair<string, List<string>> key_value in m_dtdate_eqp_no_to_table)
					{
						ncount_max += m_ndate_search_day * (m_config.inspection_type.Count + 1);
					}
					m_popup_progress._Show(0, ncount_max);

					m_lttask_start.Clear();
					foreach (KeyValuePair<string, List<string>> key_value in m_dtdate_eqp_no_to_table)	m_lttask_start.Add(Task.Run(()=>Task_Date_Start(m_ndate_search_day, key_value.Key, key_value.Value)));
					
					Task.Run(()=>Task_Date_End(m_lttask_start));
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.btn_date_data_search_Click() Fail");
			}
		}

		private void	btn_date_export_Click(object sender, EventArgs e)
		{
			try
			{
				m_xtime._Set_Start();

				if (grid_date_reason._Count_Row > 1)
				{
					if (rdo_date_export_excel.Checked == true)
					{
						btn_date_export.Enabled = false;
				
						Task.Run(() => Task_Date_Excel_Export());
					}
					else
					{
						StringBuilder sb = new StringBuilder();
						sb.AppendFormat("{0} {1},{2},{3}~{4},{5},{6},{7},{8}", 
										xLanguage.Get_Text("Searching"), xLanguage.Get_Text("Condition"),
										xLanguage.Get_Text("Date"), m_dtdate_start.ToString("yyyy-MM-dd HH:00:00"), m_dtdate_end.ToString("yyyy-MM-dd HH:59:59"), 
										xLanguage.Get_Text("LOT_ID"), m_strdate_search_lotid, xLanguage.Get_Text("RECIPE"), m_strdate_search_recipe);		
						sb.AppendLine();	
						


						sb.AppendLine();
						for (int nrow = 0; nrow < grid_process_eqp._Count_Row; nrow++)
						{
							for (int ncol = 0; ncol < grid_process_eqp._Count_Col; ncol++)	sb.AppendFormat("{0},", grid_process_eqp._get_text(nrow, ncol));	
							sb.AppendLine();
						}



						sb.AppendLine();
						sb.AppendFormat("{0},{1},{2},{3},{4},{5},", xLanguage.Get_Text("EQP_No"), xLanguage.Get_Text("Date"), xLanguage.Get_Text("Input"), xLanguage.Get_Text("OK"), xLanguage.Get_Text("NG"), xLanguage.Get_Text("Yield"));
						sb.AppendLine();
						
						int nsum;
						tsREASON_COUNT tsvalue;
						foreach (tsRESULT_KEY tskey in m_ltdate_key_sort)
						{
							tsvalue	= m_dtdate_result_reason_final_count[tskey];
							nsum	= tsvalue.nok + tsvalue.nng;

							if (nsum == 0)	sb.AppendFormat("{0},{1},{2},{3},{4},0,", 
															tskey.streqp_no, tskey.strsub_data, nsum, tsvalue.nok, tsvalue.nng);
							else			sb.AppendFormat("{0},{1},{2},{3},{4},{5:F" + m_config.percent_decimal.ToString() + "},", 
															tskey.streqp_no, tskey.strsub_data, nsum, tsvalue.nok, tsvalue.nng, (((double)tsvalue.nok * 100) / (double)nsum));
							sb.AppendLine();
						}



						sb.AppendLine();
						sb.AppendFormat("{0},{1},{2},", xLanguage.Get_Text("EQP_No"), xLanguage.Get_Text("Date"), xLanguage.Get_Text("Type"));
						for (int ncol = 1; ncol < grid_date_reason._Count_Col; ncol++)	sb.AppendFormat("{0},", grid_date_reason._get_col_header_text(0, ncol));
						sb.AppendLine();

						foreach (tsRESULT_KEY tskey in m_ltdate_key_sort)
						{
							foreach (KeyValuePair<string, Dictionary<string, int>> key_value_main in m_dtdate_result_reason_type_count[tskey])
							{
								sb.AppendFormat("{0},{1},{2},", tskey.streqp_no, tskey.strsub_data, xCommon.Get_Inspection_Type(key_value_main.Key.ToString()));

								foreach (KeyValuePair<string, int> key_value_sub in m_dtdate_reason_type_to_col_no)
								{
									if (key_value_main.Value.ContainsKey(key_value_sub.Key) == true)	sb.AppendFormat("{0},", key_value_main.Value[key_value_sub.Key]);
									else																sb.Append("0,");
								}
								 sb.AppendLine();
							}
						}
						


						List<string> ltdrive	= m_xpath._Get_Drive();
						string strpath_file		= string.Format("{0}:\\Date_{1}.csv", ltdrive[ltdrive.Count - 1], DateTime.Now.ToString("yyyyMMdd_HHmmss"));
						using (StreamWriter sw = new StreamWriter(strpath_file, false, Encoding.Default))
						{
							sw.Write(sb.ToString());
						}
						
						xUtility_Ex_Msg_Box._Information(this, string.Format("{0}\n{1} : {2}", xLanguage.Get_Text("CSV_Export_Success"), xLanguage.Get_Text("File_Path"), strpath_file));
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.btn_date_export_Click() Fail");
			}
		}



		private void	ck_date_chart_reason_ok_display_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				if (ck_date_chart_reason_all_display.Checked == true)
				{
					Update_Date_Chart_Reason_All();
				}
				else
				{
					int nrow = grid_date_reason._row_active();
					if (nrow > 0)	Update_Date_Chart_Reason(nrow);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.ck_date_chart_reason_ok_display_CheckedChanged() Fail");
			}
		}

		private void	rdo_date_chart_type_bar_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				if (rdo_date_chart_type_bar.Checked == true)	Update_Date_Chart_Date_Bar();
				else											Update_Date_Chart_Date_Line();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.rdo_date_chart_type_bar_CheckedChanged() Fail");
			}
		}



		private void	Task_Date_Start(int nSearch_Date, string strSeq_No, List<string> ltTable)
		{
			try
			{
				int nhour_start				= m_dtdate_start.Hour;
				int nhour_end				= nhour_start == 0 ? 23 : nhour_start - 1;
				DateTime dt_start_standard	= m_dtdate_start.AddDays(-1);
				DateTime dt_start			= dt_start_standard;
				DateTime dt_end				= m_dtdate_start;
				DateTime dt_start_plus_day  = DateTime.Now;
				string strdate_start, strdate_end, strtable_date;
				List<string> ltsearch_table	= new List<string>();
				JSON_EQP_INFO json			= m_dteqp_no_to_info[strSeq_No];

				for (int nday = 0; nday < nSearch_Date; nday++)
				{
					if (nhour_start == 0)
					{
						dt_start			= dt_start_standard.AddDays(nday);
						dt_end				= dt_start.AddDays(1);
						strdate_start		= dt_start.ToString("yyyyMMdd");
						strdate_end			= dt_end.ToString("yyyyMMdd");

						ltsearch_table.Clear();
						foreach (string strtable in ltTable)
						{
							strtable_date	= strtable;
							foreach (string strdelete_text in m_config.table_main_delete_text)	strtable_date = strtable_date.Replace(strdelete_text, "");

							if (int.Parse(strtable_date) >= int.Parse(strdate_start) &&
								int.Parse(strtable_date) <= int.Parse(strdate_end))	ltsearch_table.Add(strtable);

							if (ltsearch_table.Count == 2)	break;
						}

						dt_start			= (new DateTime(dt_start.Year, dt_start.Month, dt_start.Day, 0, 0, 0)).AddDays(1);
						dt_end				= new DateTime(dt_start.Year, dt_start.Month, dt_start.Day, 23, 59, 59);
					}
					else
					{
						dt_start			= dt_start_standard.AddDays(nday);
						dt_end				= dt_start.AddDays(2);
						strdate_start		= dt_start.ToString("yyyyMMdd");
						strdate_end			= dt_end.ToString("yyyyMMdd");

						ltsearch_table.Clear();
						foreach (string strtable in ltTable)
						{
							strtable_date	= strtable;
							foreach (string strdelete_text in m_config.table_main_delete_text)	strtable_date = strtable_date.Replace(strdelete_text, "");

							if (int.Parse(strtable_date) >= int.Parse(strdate_start) &&
								int.Parse(strtable_date) <= int.Parse(strdate_end))	ltsearch_table.Add(strtable);

							if (ltsearch_table.Count == 3)	break;
						}

						dt_start			= (new DateTime(dt_start.Year, dt_start.Month, dt_start.Day, nhour_start, 0, 0)).AddDays(1);
						dt_start_plus_day	= dt_start.AddDays(1);
						dt_end				= new DateTime(dt_start_plus_day.Year, dt_start_plus_day.Month, dt_start_plus_day.Day, nhour_end, 59, 59);
					}

					Dictionary<string, Dictionary<string, int>> dtinspection_type_to_reason_count = new Dictionary<string, Dictionary<string, int>>();
					foreach (string strinspection_type in m_config.inspection_type)
					{
						Dictionary<string, int> dtreason_type_count				= m_xdb._Get_Date_Reason_Count(json.db_ip, json.db_port, json.db_name, json.db_user, json.db_password, 
																											   ltsearch_table, dt_start, dt_end, m_dtinspection_type_to_field_reason[strinspection_type], json.db_query_add, m_strdate_search_lotid, m_strdate_search_recipe == "ALL" ? "" : m_strdate_search_recipe);
						dtinspection_type_to_reason_count[strinspection_type]	= dtreason_type_count;
							
						lock (m_lock)
						{
							List<string> ltreason_type;
							if (m_dtdate_insepction_type_to_reason_type.ContainsKey(strinspection_type) == true)	ltreason_type = m_dtdate_insepction_type_to_reason_type[strinspection_type];
							else																					ltreason_type = new List<string>();
							ltreason_type.AddRange(dtreason_type_count.Keys.ToList());

							m_dtdate_insepction_type_to_reason_type[strinspection_type] = ltreason_type;
						}
						this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data(string.Format("{0} ==> {1}[{2}]     {3}[{4}]     {5}[{6}]", xLanguage.Get_Text("Searching"), xLanguage.Get_Text("EQP_No"), strSeq_No, xLanguage.Get_Text("Date"), dt_end.ToString("yyyy-MM-dd"), xLanguage.Get_Text("INSPECTION_TYPE"), xCommon.Get_Inspection_Type(strinspection_type)));	 }));
						if (m_popup_progress._Check_Cancel() > 0)	return;
					}

					tsRESULT_KEY tsresult_key						= new tsRESULT_KEY();
					tsresult_key.streqp_no							= strSeq_No;
					tsresult_key.strsub_data						= dt_start.ToString("yyyy-MM-dd");
					lock (m_lock)
					{
						m_dtdate_result_reason_type_count[tsresult_key]	= dtinspection_type_to_reason_count;
					}



					Dictionary<string, int> dtreason_final_count	= m_xdb._Get_Date_Reason_Count(json.db_ip, json.db_port, json.db_name, json.db_user, json.db_password, 
																								   ltsearch_table, dt_start, dt_end, m_config.field_name_reason_final, json.db_query_add, m_strdate_search_lotid, m_strdate_search_recipe == "ALL" ? "" : m_strdate_search_recipe);
					tsREASON_COUNT tsreason_final_count				= new tsREASON_COUNT();
					tsreason_final_count.nok						= 0;
					tsreason_final_count.nng						= 0;
					foreach (KeyValuePair<string, int> key_value_reason_final in dtreason_final_count)
					{
						if (key_value_reason_final.Key.Equals("OK", StringComparison.CurrentCultureIgnoreCase) == true)	tsreason_final_count.nok += key_value_reason_final.Value;
						else																							tsreason_final_count.nng += key_value_reason_final.Value;
					}
					lock (m_lock)
					{
						m_dtdate_result_reason_final_count[tsresult_key]	= tsreason_final_count;
					}
					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data(string.Format("{0} ==> {1}[{2}]", xLanguage.Get_Text("Searching"), xLanguage.Get_Text("EQP_No"), strSeq_No));	 }));
					if (m_popup_progress._Check_Cancel() > 0)	return;
				}

				lock (m_lock)
				{
					foreach (string strinspection_type in m_config.inspection_type)
					{
						m_dtdate_insepction_type_to_reason_type[strinspection_type] = m_dtdate_insepction_type_to_reason_type[strinspection_type].Distinct().ToList();
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Task_Date_Start() Fail");
			}
		}

		private void	Task_Date_End(List<Task> ltTask)
		{
			bool bthread_all_stop = true;

			try
			{
				while (true)
				{
					Thread.Sleep(100);

					bthread_all_stop = true;
					foreach (Task tk in ltTask)
					{
						if (tk.IsCompleted != true)
						{
							bthread_all_stop = false;

							break;
						}
					}

					if (bthread_all_stop == true)	break;
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Task_Date_Start() Fail");
			}
			finally
			{
				if (m_popup_progress._Check_Cancel() < 0)
				{
					List<string> ltdata;
					Dictionary<string, List<string>> dtsort = new Dictionary<string, List<string>>();
					foreach (KeyValuePair<tsRESULT_KEY, tsREASON_COUNT> key_value in m_dtdate_result_reason_final_count)
					{
						if (dtsort.ContainsKey(key_value.Key.streqp_no) == true)	ltdata = dtsort[key_value.Key.streqp_no];
						else														ltdata = new List<string>();
						ltdata.Add(key_value.Key.strsub_data);

						dtsort[key_value.Key.streqp_no] = ltdata;
					}

					var vsort = dtsort.OrderBy(x => x.Key);
					foreach (KeyValuePair<string, List<string>> key_value in vsort)
					{
						foreach (string strdata in key_value.Value)
						{
							tsRESULT_KEY tskey		= new tsRESULT_KEY();
							tskey.streqp_no			= key_value.Key;
							tskey.strsub_data	= strdata;

							m_ltdate_key_sort.Add(tskey);
						}
					}

					this.Invoke(new MethodInvoker(delegate {	
						if (m_ltdate_key_sort.Count > 0)
						{
							Update_Date_Grid_EQP_No();
							Update_Date_Chart_EQP_No();
						}

						btn_date_data_search.Enabled = true;	

						if (m_config.tact_show == true)	MessageBox.Show(this, m_xtime._Get_Progress_Time().ToString());
					}));
				}
			}
		}

		public void		Task_Date_Excel_Export()
		{
			xDocument_Excel xdoc = new xDocument_Excel();
				
			try
			{
				int nmax_count = 1 + grid_process_eqp._Count_Row + 1 + m_dtdate_result_reason_final_count.Count + 1 + 1;
				foreach (KeyValuePair<tsRESULT_KEY, Dictionary<string, Dictionary<string, int>>> key_value in m_dtdate_result_reason_type_count)	nmax_count += key_value.Value.Count;
				this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Show(0, nmax_count);	}));



				xdoc._Set_Start("Date");
					
				int nrow_excel = 1;
				xdoc._Cell_Text(nrow_excel, 1, string.Format("{0} {1}", xLanguage.Get_Text("Searching"), xLanguage.Get_Text("Condition")));
				xdoc._Cell_Text(nrow_excel, 2, xLanguage.Get_Text("Condition"));
				xdoc._Cell_Text(nrow_excel, 3, string.Format("{0}~{1}", m_dtdate_start.ToString("yyyy-MM-dd HH:00:00"), m_dtdate_end.ToString("yyyy-MM-dd HH:59:59")));
				xdoc._Cell_Text(nrow_excel, 4, xLanguage.Get_Text("LOT_ID"));
				xdoc._Cell_Text(nrow_excel, 5, m_strdate_search_lotid);
				xdoc._Cell_Text(nrow_excel, 6, xLanguage.Get_Text("RECIPE"));
				xdoc._Cell_Text(nrow_excel, 7, m_strdate_search_recipe);
				nrow_excel++;
				this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));
				if (m_popup_progress._Check_Cancel() > 0)	return;		

				nrow_excel++;
				for (int nrow = 0; nrow < grid_process_eqp._Count_Row; nrow++)
				{
					for (int ncol = 0; ncol < grid_process_eqp._Count_Col; ncol++)	xdoc._Cell_Text(nrow_excel, ncol + 1, grid_date_eqp._get_text(nrow, ncol));
					nrow_excel++;
					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));
					if (m_popup_progress._Check_Cancel() > 0)	return;
				}



				nrow_excel++;
				xdoc._Cell_Text(nrow_excel, 1, xLanguage.Get_Text("EQP_No"));
				xdoc._Cell_Text(nrow_excel, 2, xLanguage.Get_Text("Date"));
				xdoc._Cell_Text(nrow_excel, 3, xLanguage.Get_Text("Input"));
				xdoc._Cell_Text(nrow_excel, 4, xLanguage.Get_Text("OK"));
				xdoc._Cell_Text(nrow_excel, 5, xLanguage.Get_Text("NG"));
				xdoc._Cell_Text(nrow_excel, 6, string.Format("{0}", xLanguage.Get_Text("Yield")));
				nrow_excel++;
				this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));
				if (m_popup_progress._Check_Cancel() > 0)	return;
				
				int nsum;
				tsREASON_COUNT tsvalue;
				foreach (tsRESULT_KEY tskey in m_ltdate_key_sort)
				{
					tsvalue	= m_dtdate_result_reason_final_count[tskey];
					nsum	= tsvalue.nok + tsvalue.nng;

					xdoc._Cell_Text(nrow_excel, 1, tskey.streqp_no);
					xdoc._Cell_Text(nrow_excel, 2, tskey.strsub_data);
					xdoc._Cell_Text(nrow_excel, 3, nsum.ToString());
					xdoc._Cell_Text(nrow_excel, 4, tsvalue.nok.ToString());
					xdoc._Cell_Text(nrow_excel, 5, tsvalue.nng.ToString());
					
					if (nsum == 0)	xdoc._Cell_Text(nrow_excel, 6, "0");
					else			xdoc._Cell_Text(nrow_excel, 6, string.Format("{0:F" + m_config.percent_decimal.ToString() + "}", (((double)tsvalue.nok * 100) / (double)nsum)));
					nrow_excel++;
					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));
					if (m_popup_progress._Check_Cancel() > 0)	return;
				}



				nrow_excel++;
				xdoc._Cell_Text(nrow_excel, 1, xLanguage.Get_Text("EQP_No"));
				xdoc._Cell_Text(nrow_excel, 2, xLanguage.Get_Text("Date"));
				xdoc._Cell_Text(nrow_excel, 3, xLanguage.Get_Text("Type"));
				for (int ncol = 1; ncol < grid_date_reason._Count_Col; ncol++)	xdoc._Cell_Text(nrow_excel, ncol + 3, grid_date_reason._get_col_header_text(0, ncol));	
				nrow_excel++;
				this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));
				if (m_popup_progress._Check_Cancel() > 0)	return;

				int nloop = 0;
				foreach (tsRESULT_KEY tskey in m_ltdate_key_sort)
				{
					foreach (KeyValuePair<string, Dictionary<string, int>> key_value_main in m_dtdate_result_reason_type_count[tskey])
					{
						xdoc._Cell_Text(nrow_excel, 1, tskey.streqp_no);
						xdoc._Cell_Text(nrow_excel, 2, tskey.strsub_data);
						xdoc._Cell_Text(nrow_excel, 3, xCommon.Get_Inspection_Type(key_value_main.Key.ToString()));

						nloop = 3;
						foreach (KeyValuePair<string, int> key_value_sub in m_dtdate_reason_type_to_col_no)
						{
							nloop++;
							if (key_value_main.Value.ContainsKey(key_value_sub.Key) == true)	xdoc._Cell_Text(nrow_excel, nloop, key_value_main.Value[key_value_sub.Key].ToString());
							else																xdoc._Cell_Text(nrow_excel, nloop, "0");
						}
						
						nrow_excel++;
						this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));
						if (m_popup_progress._Check_Cancel() > 0)	return;
					}
				}

				List<string> ltdrive	= m_xpath._Get_Drive();
				string strpath_image	= string.Format("{0}:\\image_eqp.jpg", ltdrive[ltdrive.Count - 1]);
				Bitmap bitmap			= new Bitmap(cv_date_eqp.Image);
				bitmap					= bitmap.Clone(new System.Drawing.Rectangle(0, 0, bitmap.Width, bitmap.Height - 10), System.Drawing.Imaging.PixelFormat.DontCare);
				bitmap.Save(strpath_image);

				xdoc._Image_Add(strpath_image, 3, 8, bitmap.Width, bitmap.Height);
					
				m_xpath._Delete_File(strpath_image);
				this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));
				if (m_popup_progress._Check_Cancel() > 0)	return;

				
				
				string strpath_file		= string.Format("{0}:\\Date_{1}.xlsx", ltdrive[ltdrive.Count - 1], DateTime.Now.ToString("yyyyMMdd_HHmmss"));
				xdoc._Save(strpath_file);
				
				xUtility_Ex_Msg_Box._Information(this, string.Format("{0}\n{1} : {2}", xLanguage.Get_Text("Excel_Export_Success"), xLanguage.Get_Text("File_Path"), strpath_file));
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Task_Date_Excel_Export() Fail");
			}
			finally
			{
				xdoc._Set_End();

				this.Invoke(new MethodInvoker(delegate {	
					btn_date_export.Enabled = true;	 
					
					if (m_config.tact_show == true)	MessageBox.Show(this, m_xtime._Get_Progress_Time().ToString());
				}));
			}
		}

		private void	Task_Date_Image_Show(SourceGrid2.Position Grid_Pos)
		{
			try
			{
				string strreason_count			= grid_date_reason._get_cell_text(Grid_Pos.Row, Grid_Pos.Column);
				if (string.IsNullOrWhiteSpace(strreason_count) == true ||
					int.Parse(strreason_count) < 1)		return;		

				string strsearch_reason_code	= xCommon.Get_Reason_Code_English(grid_date_reason._get_col_header_text(0, Grid_Pos.Column));
				//if (strsearch_reason_code.Equals("OK", StringComparison.CurrentCultureIgnoreCase) == true)			return;
				if (strsearch_reason_code.Equals("NOT DEFINE", StringComparison.CurrentCultureIgnoreCase) == true ||
					strsearch_reason_code.Equals("2DCODE", StringComparison.CurrentCultureIgnoreCase) == true)
				{
					if (grid_date_reason._Count_Row > (Grid_Pos.Row + 1))
					{
						this.Invoke(new MethodInvoker(delegate
						{
							MessageBox.Show(this, xLanguage.Get_Text("Search_In_Total"), MessageBoxIcon.Information.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Information);
						}));

						return;
					}

					if (strsearch_reason_code.Equals("2DCODE", StringComparison.CurrentCultureIgnoreCase) != true)	strsearch_reason_code = "";
				}

				string streqp_no				= grid_date_eqp._get_cell_text(grid_date_eqp._row_active(), 0);
				DateTime dt_search_date			= DateTime.Parse(grid_date_date._get_cell_text(grid_date_date._row_active(), 0));
				List<string> lttable			= m_dtdate_eqp_no_to_table[streqp_no];
				List<string> ltsearch_table		= new List<string>();

				if (m_dtdate_start.Hour == 0)
				{
					string strsearch_table			= Get_Main_Table_Name(dt_search_date.AddDays(-1));
					if (lttable.Contains(strsearch_table) == true)	ltsearch_table.Add(strsearch_table);
					strsearch_table					= Get_Main_Table_Name(dt_search_date);
					if (lttable.Contains(strsearch_table) == true)	ltsearch_table.Add(strsearch_table);
				}
				else
				{
					string strsearch_table			= Get_Main_Table_Name(dt_search_date.AddDays(-1));
					if (lttable.Contains(strsearch_table) == true)	ltsearch_table.Add(strsearch_table);
					strsearch_table					= Get_Main_Table_Name(dt_search_date);
					if (lttable.Contains(strsearch_table) == true)	ltsearch_table.Add(strsearch_table);
					strsearch_table					= Get_Main_Table_Name(dt_search_date.AddDays(1));
					if (lttable.Contains(strsearch_table) == true)	ltsearch_table.Add(strsearch_table);
				}

				DateTime dt_search_start		= new DateTime(dt_search_date.Year, dt_search_date.Month, dt_search_date.Day, m_dtdate_start.Hour, 0, 0);
				DateTime dt_add_day				= dt_search_start.AddDays(m_dtdate_start.Hour == 0 ? 0 : 1);
				DateTime dt_search_end 			= new DateTime(dt_add_day.Year, dt_add_day.Month, dt_add_day.Day, m_dtdate_start.Hour == 0 ? 23 : m_dtdate_start.Hour - 1, 59, 59);
				JSON_EQP_INFO json				= m_dteqp_no_to_info[streqp_no];
				
				List<List<string>> ltdata			= new List<List<string>>();
				List<List<string>> ltdata_numerical	= new List<List<string>>();
				List<string> ltsearch_field			= new List<string>();
				List<string> ltinspection_type		= new List<string>();
				if (Grid_Pos.Row < (grid_date_reason._Count_Row - 1))
				{
					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Show(0, 2);	}));
					
					ltsearch_field.Add(m_config.field_name_reason[Grid_Pos.Row - 1]);	
					ltinspection_type.Add(m_config.inspection_type[Grid_Pos.Row - 1]);

					List<string> ltget_field_name_single = new List<string>();
					foreach (string strsingle in m_ltimage_get_field_name_single)	ltget_field_name_single.Add(strsingle);
					ltget_field_name_single.Add(m_config.field_name_detail_reason[m_dtkey_to_index[ltinspection_type[0]]]);

					ltdata = m_xdb._Get_Date_Reason_Data(json.db_ip, json.db_port, json.db_name, json.db_user, json.db_password,
														 ltget_field_name_single, m_config.field_name_numerical_value, ltsearch_table, dt_search_start, dt_search_end, ltsearch_field, strsearch_reason_code, 
														 json.db_query_add, m_strdate_search_lotid, m_strdate_search_recipe == "ALL" ? "" : m_strdate_search_recipe, out ltdata_numerical);
					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));

					this.Invoke(new MethodInvoker(delegate {	m_popup_reason_single._Show(ltdata, ltdata_numerical, streqp_no, ltinspection_type[0], strsearch_reason_code, json);	}));
					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));
				}
				else
				{
					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Show(0, grid_date_reason._Count_Row - 2 + 2);	}));

					for (int nrow = 1; nrow < (grid_date_reason._Count_Row - 1); nrow++)
					{
						this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));

						strreason_count			= grid_date_reason._get_cell_text(nrow, Grid_Pos.Column);
						if (string.IsNullOrWhiteSpace(strreason_count) == true ||
							int.Parse(strreason_count) < 1)		continue;	

						ltsearch_field.Add(m_config.field_name_reason[nrow - 1]);	
						ltinspection_type.Add(m_config.inspection_type[nrow - 1]);
					}

					ltdata = m_xdb._Get_Date_Reason_Data(json.db_ip, json.db_port, json.db_name, json.db_user, json.db_password,
														 m_ltimage_get_field_name_multi, m_config.field_name_numerical_value, ltsearch_table, dt_search_start, dt_search_end, ltsearch_field, strsearch_reason_code, 
														 json.db_query_add, m_strdate_search_lotid, m_strdate_search_recipe == "ALL" ? "" : m_strdate_search_recipe, out ltdata_numerical);
					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));

					this.Invoke(new MethodInvoker(delegate {	m_popup_reason_multi._Show(ltdata, ltdata_numerical, streqp_no, strsearch_reason_code, json);	}));	
					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Task_Date_Image_Show() Fail");
			}
			finally
			{
				this.Invoke(new MethodInvoker(delegate {	m_popup_progress.Visible = false;	grid_date_reason.Enabled = true;	 }));
			}
		}
		


		private	int 	Update_Date_Grid_EQP_No()
		{
			try
			{
				grid_date_eqp._grid_redraw(false);

				tsREASON_COUNT tsreason_final_count;
				Dictionary<string, tsREASON_COUNT> dtresult = new Dictionary<string, tsREASON_COUNT>();
				foreach (KeyValuePair<tsRESULT_KEY, tsREASON_COUNT> key_value in m_dtdate_result_reason_final_count)	
				{
					if (dtresult.ContainsKey(key_value.Key.streqp_no) == true)	tsreason_final_count = dtresult[key_value.Key.streqp_no];
					else														tsreason_final_count = new tsREASON_COUNT();

					tsreason_final_count.nok += key_value.Value.nok;
					tsreason_final_count.nng += key_value.Value.nng;

					dtresult[key_value.Key.streqp_no] = tsreason_final_count;
				}

				var drresult_sort = dtresult.OrderBy(x => x.Key);

				grid_date_eqp._Count_Row = dtresult.Count + 1;

				List<int> ltrow_pos_min = new List<int>();
				List<int> ltrow_pos_max = new List<int>();
				int nrow = 0, nsum;
				double dpercent, dmax = double.MinValue, dmin = double.MaxValue;
				foreach (KeyValuePair<string, tsREASON_COUNT> key_value in drresult_sort)
				{
					nrow++;
					nsum		= key_value.Value.nok + key_value.Value.nng;
					
					grid_date_eqp._set_cell_text(nrow, 0, key_value.Key);
					grid_date_eqp._set_cell_text(nrow, 1, nsum.ToString());
					grid_date_eqp._set_cell_text(nrow, 2, key_value.Value.nok.ToString());
					grid_date_eqp._set_cell_text(nrow, 3, key_value.Value.nng.ToString());

					dpercent	= nsum == 0 ? 0 : (((double)key_value.Value.nok * 100) / (double)nsum);
					grid_date_eqp._set_cell_text(nrow, 4, string.Format("{0:F" + m_config.percent_decimal.ToString() + "}", dpercent));

					if (dpercent > 0)
					{
						if (dmin >= dpercent)
						{
							if (ltrow_pos_min.Count != 0 &&
								dmin != dpercent)	ltrow_pos_min.Clear();
							ltrow_pos_min.Add(nrow);

							dmin = dpercent;
						}

						if (dmax <= dpercent)	
						{
							if (ltrow_pos_max.Count != 0 &&
								dmax != dpercent)	ltrow_pos_max.Clear();
							ltrow_pos_max.Add(nrow);

							dmax = dpercent;
						}
					}
				}

				if (dmin != dmax)
				{
					foreach (int npos_min in ltrow_pos_min) grid_date_eqp._set_cell_color_fore(npos_min, 4, m_color_grid_min);
					foreach (int npos_max in ltrow_pos_max) grid_date_eqp._set_cell_color_fore(npos_max, 4, m_color_grid_max);
				}
				
				grid_date_eqp._grid_redraw(true);



				grid_date_reason._grid_redraw(false);

				grid_date_reason._Count_Col = 1;

				List<string> ltreason_type	= new List<string>();
				foreach (KeyValuePair<string, List<string>> key_value in m_dtdate_insepction_type_to_reason_type)
				{
					ltreason_type.AddRange(key_value.Value);
				}
				ltreason_type = ltreason_type.Distinct().ToList();
				ltreason_type.Sort();

				foreach (string strreason in ltreason_type)
				{
					if (strreason.Equals("OK", StringComparison.CurrentCultureIgnoreCase) == true)	
					{
						grid_date_reason._Count_Col += 1;

						grid_date_reason._make_col_header(0, grid_date_reason._Count_Col - 1, xCommon.Get_Reason_Code(strreason), false, m_color_grid_col_header_back, m_color_grid_col_header_fore, ContentAlignment.MiddleCenter, m_font_grid_col_header);
						grid_date_reason._col_width(grid_date_reason._Count_Col - 1, m_config.grid_reason_col_width_max);

						m_dtdate_reason_type_to_col_no[strreason] = grid_date_reason._Count_Col - 1;

						break;
					}
				}

				foreach (string strreason in ltreason_type)
				{
					if (strreason.Equals("OK", StringComparison.CurrentCultureIgnoreCase) != true)	
					{
						grid_date_reason._Count_Col += 1;

						grid_date_reason._make_col_header(0, grid_date_reason._Count_Col - 1, xCommon.Get_Reason_Code(strreason), false, m_color_grid_col_header_back, m_color_grid_col_header_fore, ContentAlignment.MiddleCenter, m_font_grid_col_header);
						grid_date_reason._col_width(grid_date_reason._Count_Col - 1, m_config.grid_reason_col_width_max);

						m_dtdate_reason_type_to_col_no[strreason] = grid_date_reason._Count_Col - 1;
					}
				}

				grid_date_reason._grid_redraw(true);
			}
			catch (Exception ex)
			{
				grid_date_eqp._grid_redraw(true);
				grid_date_reason._grid_redraw(true);

				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Update_Date_Grid_EQP_No() Fail");

				return -1;
			}

			return 1;
		}

		private	int 	Update_Date_Grid_Date(string strEQP_No)
		{
			try
			{
				grid_date_reason._grid_redraw(false);

				int nrow, ncol;
				for (nrow = 1; nrow < grid_date_reason._Count_Row; nrow++)
				{
					for (ncol = 1; ncol < grid_date_reason._Count_Col; ncol++)	grid_date_reason._set_cell_text(nrow, ncol, "");
				}

				grid_date_reason._grid_redraw(true);



				grid_date_date._grid_redraw(false);

				grid_date_date._Count_Row = 1;

				List<int> ltrow_pos_min = new List<int>();
				List<int> ltrow_pos_max = new List<int>();
				int nsum;
				double dpercent, dmax = double.MinValue, dmin = double.MaxValue;
				foreach (KeyValuePair<tsRESULT_KEY, tsREASON_COUNT> key_value in m_dtdate_result_reason_final_count)	
				{
					if (strEQP_No == key_value.Key.streqp_no)
					{
						grid_date_date._Count_Row	+= 1;

						nrow						= grid_date_date._Count_Row - 1;
						nsum						= key_value.Value.nok + key_value.Value.nng;

						grid_date_date._set_cell_text(nrow, 0, key_value.Key.strsub_data);
						grid_date_date._set_cell_text(nrow, 1, nsum.ToString());
						grid_date_date._set_cell_text(nrow, 2, key_value.Value.nok.ToString());
						grid_date_date._set_cell_text(nrow, 3, key_value.Value.nng.ToString());

						dpercent					= nsum == 0 ? 0 : (((double)key_value.Value.nok * 100) / (double)nsum);
						grid_date_date._set_cell_text(nrow, 4, nsum == 0 ? "0" : string.Format("{0:F" + m_config.percent_decimal.ToString() + "}", dpercent));

						if (dpercent > 0)
						{
							if (dmin >= dpercent)
							{
								if (ltrow_pos_min.Count != 0 &&
									dmin != dpercent)	ltrow_pos_min.Clear();
								ltrow_pos_min.Add(nrow);

								dmin = dpercent;
							}

							if (dmax <= dpercent)	
							{
								if (ltrow_pos_max.Count != 0 &&
									dmax != dpercent)	ltrow_pos_max.Clear();
								ltrow_pos_max.Add(nrow);

								dmax = dpercent;
							}
						}
					}
				}

				if (dmin != dmax)
				{
					foreach (int npos_min in ltrow_pos_min) grid_date_date._set_cell_color_fore(npos_min, 4, m_color_grid_min);
					foreach (int npos_max in ltrow_pos_max) grid_date_date._set_cell_color_fore(npos_max, 4, m_color_grid_max);
				}

				grid_date_date._grid_redraw(true);
			}
			catch (Exception ex)
			{
				grid_date_reason._grid_redraw(true);
				grid_date_date._grid_redraw(true);

				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Update_Date_Grid_Date({0}) Fail", strEQP_No);

				return -1;
			}

			return 1;
		}

		private	int 	Update_Date_Grid_Reason(string strEQP_No, string strDate)
		{
			try
			{
				grid_date_reason._grid_redraw(false);

				int nrow = 0, ncol;
				if (string.IsNullOrWhiteSpace(strDate) == true)
				{
					Dictionary<string, int> dtreason_type_to_count;
					Dictionary<string, Dictionary<string, int>> dtresult_eqp_reason_count = new Dictionary<string, Dictionary<string, int>>();
					foreach (tsRESULT_KEY tskey in m_ltdate_key_sort)
					{
						if (tskey.streqp_no != strEQP_No)	continue;

						foreach (KeyValuePair<string, Dictionary<string, int>> key_value_main in m_dtdate_result_reason_type_count[tskey])
						{
							if (dtresult_eqp_reason_count.ContainsKey(key_value_main.Key) == true)	dtreason_type_to_count = dtresult_eqp_reason_count[key_value_main.Key];
							else																	dtreason_type_to_count = new Dictionary<string, int>();

							foreach (KeyValuePair<string, int> key_value_sub in key_value_main.Value)
							{
								if (dtreason_type_to_count.ContainsKey(key_value_sub.Key) == true)	dtreason_type_to_count[key_value_sub.Key] += key_value_sub.Value;
								else																dtreason_type_to_count[key_value_sub.Key] = key_value_sub.Value;
							}

							dtresult_eqp_reason_count[key_value_main.Key] = dtreason_type_to_count;
						}
					}

					foreach (KeyValuePair<string, Dictionary<string, int>> key_value_main in dtresult_eqp_reason_count)
					{
						nrow = m_dtkey_to_index[key_value_main.Key] + 1;

						foreach (KeyValuePair<string, int> key_value_sub in key_value_main.Value)
						{
							grid_date_reason._set_cell_text(nrow, m_dtdate_reason_type_to_col_no[key_value_sub.Key], key_value_sub.Value.ToString());
						}
					}
				}
				else
				{
					foreach (tsRESULT_KEY tskey in m_ltdate_key_sort)
					{
						if (tskey.streqp_no != strEQP_No ||
							tskey.strsub_data != strDate)	continue;

						foreach (KeyValuePair<string, Dictionary<string, int>> key_value_main in m_dtdate_result_reason_type_count[tskey])
						{
							nrow = m_dtkey_to_index[key_value_main.Key] + 1;

							foreach (KeyValuePair<string, int> key_value_sub in key_value_main.Value)
							{
								grid_date_reason._set_cell_text(nrow, m_dtdate_reason_type_to_col_no[key_value_sub.Key], key_value_sub.Value.ToString());
							}
						}

						break;
					}
				}

				int nsum;
				string strcount;
				for (ncol = 1; ncol < grid_date_reason._Count_Col; ncol++)
				{
					nsum = 0;

					for (nrow = 1; nrow < (grid_date_reason._Count_Row - 1); nrow++)
					{
						strcount = grid_date_reason._get_cell_text(nrow, ncol);
						
						nsum += string.IsNullOrWhiteSpace(strcount) == true ? 0 : int.Parse(strcount);
					}

					grid_date_reason._set_cell_text(grid_date_reason._Count_Row - 1, ncol, nsum.ToString());
					grid_date_reason._set_cell_font(grid_date_reason._Count_Row - 1, ncol, m_font_grid_col_header);
				}

				grid_date_reason._grid_redraw(true);
			}
			catch (Exception ex)
			{
				grid_date_reason._grid_redraw(true);

				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Update_Date_Grid_Reason({0}, {1}) Fail", strEQP_No, strDate);

				return -1;
			}

			return 1;
		}



		private int 	Update_Date_Chart_EQP_No()
		{
			try
			{
				if (grid_date_eqp._Count_Row < 2)	return 1;

				string[] astrlabel	= new string[grid_date_eqp._Count_Row - 1];
				double[] addata		= new double[grid_date_eqp._Count_Row - 1];
				int[] ancolor		= new int[grid_date_eqp._Count_Row - 1];
				string streqp_no	= "";
				Color color;
				for (int nrow = 1; nrow < grid_date_eqp._Count_Row; nrow++)
				{
					streqp_no			= grid_date_eqp._get_cell_text(nrow, 0);
					color				= m_tscolor.dteqp_no_to_color[streqp_no];
					astrlabel[nrow - 1]	= streqp_no;
					addata[nrow - 1]	= double.Parse(grid_date_eqp._get_cell_text(nrow, 4));
					ancolor[nrow - 1]	= color.R * 0x10000 + color.G * 0x100 + color.B;
				}



				XYChart c = new XYChart(cv_date_eqp.Width - 2, cv_date_eqp.Height - 2);
				
				c.setColor(ChartDirector.Chart.TextColor, 0x333333);

				c.setPlotArea(30, 15, cv_date_eqp.Width - 40, cv_date_eqp.Height - 55, ChartDirector.Chart.Transparent, -1, ChartDirector.Chart.Transparent, 0xcccccc);

				c.addBarLayer3(addata, ancolor);
				c.xAxis().setColors(ChartDirector.Chart.Transparent);
				c.xAxis().setLabels(astrlabel);
				c.yAxis().setColors(ChartDirector.Chart.Transparent);
				c.yAxis().setLinearScale(0, 100, 10);
				c.yAxis().setTickDensity(20);

				BarLayer layer = c.addBarLayer(addata, 0x6699bb);
				layer.setAggregateLabelStyle();
				layer.setAggregateLabelFormat(m_config.graph_unit_display == true ? "{value}%" : "{value}");
				layer.setAggregateLabelStyle("Arial", xCommon.m_ngraph_value_font_size);

				cv_date_eqp.Chart		= c;
				cv_date_eqp.ImageMap	= c.getHTMLImageMap("clickable", "", "title='{xLabel}:{value}%'");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Update_Date_Chart_EQP_No() Fail");

				return -1;
			}

			return 1;
		}

		internal int 	Update_Date_Chart_Date_Bar()
		{
			try
			{
				if (grid_date_date._Count_Row < 2)	return 1;

				string streqp_no	= grid_date_eqp._get_cell_text(grid_date_eqp._row_active(), 0);
				Color color			= m_tscolor.dteqp_no_to_color[streqp_no];

				string[] astrlabel	= new string[grid_date_date._Count_Row - 1];
				double[] addata		= new double[grid_date_date._Count_Row - 1];
				int[] ancolor		= new int[grid_date_date._Count_Row - 1];
				for (int nrow = 1; nrow < grid_date_date._Count_Row; nrow++)
				{
					astrlabel[nrow - 1]	= grid_date_date._get_cell_text(nrow, 0).Substring(8);
					addata[nrow - 1]	= double.Parse(grid_date_date._get_cell_text(nrow, 4));
					ancolor[nrow - 1]	= color.R * 0x10000 + color.G * 0x100 + color.B;
				}



				XYChart c = new XYChart(cv_date_date.Width - 2, cv_date_date.Height - 2);
				
				c.setColor(ChartDirector.Chart.TextColor, 0x333333);

				c.setPlotArea(30, 15, cv_date_date.Width - 40, cv_date_date.Height - 55, ChartDirector.Chart.Transparent, -1, ChartDirector.Chart.Transparent, 0xcccccc);

				c.addBarLayer3(addata, ancolor);
				c.xAxis().setColors(ChartDirector.Chart.Transparent);
				c.xAxis().setLabels(astrlabel);
				c.yAxis().setColors(ChartDirector.Chart.Transparent);
				c.yAxis().setLinearScale(0, 100, 10);
				c.yAxis().setTickDensity(20);

				BarLayer layer = c.addBarLayer(addata, 0x6699bb);
				layer.setAggregateLabelStyle();
				layer.setAggregateLabelFormat(m_config.graph_unit_display == true ? "{value}%" : "{value}");
				layer.setAggregateLabelStyle("Arial", xCommon.m_ngraph_value_font_size);
				
				cv_date_date.Chart	= c;
				cv_date_date.ImageMap	= c.getHTMLImageMap("clickable", "", "title='{xLabel}:{value}%'");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Update_Date_Chart_Date_Bar() Fail");

				return -1;
			}

			return 1;
		}

		internal int 	Update_Date_Chart_Date_Line()
		{
			try
			{
				if (grid_date_date._Count_Row < 2)	return 1;

				string streqp_no	= grid_date_eqp._get_cell_text(grid_date_eqp._row_active(), 0);
				Color color			= m_tscolor.dteqp_no_to_color[streqp_no];

				string[] astrlabel	= new string[grid_date_date._Count_Row - 1];
				double[] ddata		= new double[grid_date_date._Count_Row - 1];
				for (int nrow = 1; nrow < grid_date_date._Count_Row; nrow++)
				{
					astrlabel[nrow - 1]	= grid_date_date._get_cell_text(nrow, 0).Substring(8);
					ddata[nrow - 1]		= double.Parse(grid_date_date._get_cell_text(nrow, 4));
				}



				XYChart c = new XYChart(cv_date_date.Width - 2, cv_date_date.Height - 2);
				
				c.setPlotArea(30, 15, cv_date_date.Width - 40, cv_date_date.Height - 55, 0xffffff, -1, -1, 0xc0c0c0, -1);
				
				c.xAxis().setLabels(astrlabel);
				c.yAxis().setLabelFormat("{value}");
				c.yAxis().setLinearScale(0, 100, 10);

				LineLayer layer = c.addLineLayer();
				layer.addDataSet(ddata, color.R * 0x10000 + color.G * 0x100 + color.B, "").setDataSymbol(ChartDirector.Chart.SquareSymbol, 7);
				layer.setDataLabelFormat(m_config.graph_unit_display == true ? "{value}%" : "{value}");
				layer.setAggregateLabelStyle("Arial", xCommon.m_ngraph_value_font_size);

				cv_date_date.Chart	= c;
				cv_date_date.ImageMap = c.getHTMLImageMap("clickable", "", "title='{xLabel}:{value}%'");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Update_Date_Chart_Date_Line() Fail");

				return -1;
			}

			return 1;
		}

		internal int 	Update_Date_Chart_Reason(int nSelect_Row)
		{
			try
			{
				if (grid_date_reason._Count_Col < 2)	return 1;

				string strinspection_type	= xCommon.Get_Inspection_Type_English(grid_date_reason._get_row_header_text(nSelect_Row, 0));
				Color color					= Color.Black;
				if (m_tscolor.dtinspection_type_to_color.ContainsKey(strinspection_type) == true)	color = m_tscolor.dtinspection_type_to_color[strinspection_type];
				lb_date_reason.Text			= string.Format("{0} [{1}]", xLanguage.Get_Text("Reason"), xCommon.Get_Inspection_Type(strinspection_type));
				
				int ncol_no_not_define		= Get_Col_No_Reason_Type_Not_Define(grid_date_reason, ck_date_chart_reason_not_define_exclude);
				int ncol_no_ok				= Get_Col_No_Reason_Type_OK(grid_date_reason);

				string[] astrlabel;
				double[] addata;
				int[] ancolor;
				if (ncol_no_ok > 0)	
				{
					astrlabel				= new string[grid_date_reason._Count_Col - (ck_date_chart_reason_ok_display.Checked == true ? 1 : 2) - (ncol_no_not_define > 0 ? 1 : 0)];
					addata					= new double[grid_date_reason._Count_Col - (ck_date_chart_reason_ok_display.Checked == true ? 1 : 2) - (ncol_no_not_define > 0 ? 1 : 0)];
					ancolor					= new int[grid_date_reason._Count_Col - (ck_date_chart_reason_ok_display.Checked == true ? 1 : 2) - (ncol_no_not_define > 0 ? 1 : 0)];
				}
				else				
				{
					astrlabel				= new string[grid_date_reason._Count_Col - (ncol_no_not_define > 0 ? 1 : 0)];
					addata					= new double[grid_date_reason._Count_Col - (ncol_no_not_define > 0 ? 1 : 0)];
					ancolor					= new int[grid_date_reason._Count_Col - (ncol_no_not_define > 0 ? 1 : 0)];
				}

				int nindex					= 0;
				string strget_count;		
				double dcount_total			= 0;
				if (astrlabel.Length > 0)
				{
					for (int ncol = 1; ncol < grid_date_reason._Count_Col; ncol++)
					{
						if (ncol_no_not_define == ncol)	continue;

						strget_count = grid_date_reason._get_cell_text(nSelect_Row, ncol);
						if		(ck_date_chart_reason_ok_display.Checked == true)
						{
							astrlabel[nindex]	= grid_date_reason._get_col_header_text(0, ncol);
							nindex++;
							dcount_total		+= string.IsNullOrWhiteSpace(strget_count) == true ? 0 : double.Parse(strget_count);
						}
						else if (xCommon.Get_Reason_Code_English(grid_date_reason._get_col_header_text(0, ncol)) != "OK")
						{
							astrlabel[nindex]	= grid_date_reason._get_col_header_text(0, ncol);
							nindex++;
							dcount_total		+= string.IsNullOrWhiteSpace(strget_count) == true ? 0 : double.Parse(strget_count);
						}
					}
				
					nindex = 0;
					for (int ncol = 1; ncol < grid_date_reason._Count_Col; ncol++)
					{
						if (ncol_no_not_define == ncol)	continue;

						strget_count = grid_date_reason._get_cell_text(nSelect_Row, ncol);
						if		(ck_date_chart_reason_ok_display.Checked == true)
						{
							addata[nindex]		= string.IsNullOrWhiteSpace(strget_count) == true ? 0 : double.Parse(string.Format("{0:F" + m_config.percent_decimal.ToString() + "}", dcount_total == 0 ? 0 : double.Parse(strget_count) * 100 / dcount_total));
							ancolor[nindex]		= color.R * 0x10000 + color.G * 0x100 + color.B;
							nindex++;
						}
						else if (xCommon.Get_Reason_Code_English(grid_date_reason._get_col_header_text(0, ncol)) != "OK")
						{
							addata[nindex]		= string.IsNullOrWhiteSpace(strget_count) == true ? 0 : double.Parse(string.Format("{0:F" + m_config.percent_decimal.ToString() + "}", dcount_total == 0 ? 0 : double.Parse(strget_count) * 100 / dcount_total));
							ancolor[nindex]		= color.R * 0x10000 + color.G * 0x100 + color.B;
							nindex++;
						}
					}
				}



				XYChart c = new XYChart(cv_date_reason.Width - 2, cv_date_reason.Height - 2);
				
				c.setColor(ChartDirector.Chart.TextColor, 0x333333);

				c.setPlotArea(30, 15, cv_date_reason.Width - 40, cv_date_reason.Height - 55, ChartDirector.Chart.Transparent, -1, ChartDirector.Chart.Transparent, 0xcccccc);

				c.addBarLayer3(addata, ancolor);
				c.xAxis().setColors(ChartDirector.Chart.Transparent);
				c.xAxis().setLabels(astrlabel);
				c.yAxis().setColors(ChartDirector.Chart.Transparent);
				c.yAxis().setLinearScale(0, 100, 10);
				c.yAxis().setTickDensity(20);

				BarLayer layer = c.addBarLayer(addata, 0x6699bb);
				layer.setAggregateLabelStyle();
				layer.setAggregateLabelFormat(m_config.graph_unit_display == true ? "{value}%" : "{value}");
				layer.setAggregateLabelStyle("Arial", xCommon.m_ngraph_value_font_size);

				
				cv_date_reason.Chart	= c;
				cv_date_reason.ImageMap = c.getHTMLImageMap("clickable", "", "title='{xLabel}:{value}%'");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Update_Date_Chart_Reason() Fail");

				return -1;
			}

			return 1;
		}

		internal int 	Update_Date_Chart_Reason_All()
		{
			try
			{
				if (grid_date_reason._Count_Col < 2)	return 1;

				lb_date_reason.Text		= string.Format("{0} [{1}]", xLanguage.Get_Text("Reason"), xLanguage.Get_Text("All"));

				int ncol_no_not_define	= Get_Col_No_Reason_Type_Not_Define(grid_date_reason, ck_date_chart_reason_not_define_exclude);
				int ncol_no_ok			= Get_Col_No_Reason_Type_OK(grid_date_reason);

				string[] astrlabel;
				double[][] addata;
				if (ncol_no_ok > 0)
				{
					astrlabel			= new string[grid_date_reason._Count_Col - (ck_date_chart_reason_ok_display.Checked == true ? 1 : 2) - (ncol_no_not_define > 0 ? 1 : 0)];
					addata				= new double[grid_date_reason._Count_Row - 1][];
				}
				else
				{
					astrlabel			= new string[grid_date_reason._Count_Col - (ncol_no_not_define > 0 ? 1 : 0)];
					addata				= new double[grid_date_reason._Count_Row - 1][];
				}

				int nindex				= 0;
				if (astrlabel.Length > 0)
				{
					for (int ncol = 1; ncol < grid_date_reason._Count_Col; ncol++)
					{
						if (ncol_no_not_define == ncol)	continue;

						if		(ck_date_chart_reason_ok_display.Checked == true)
						{
							astrlabel[nindex]	= grid_date_reason._get_col_header_text(0, ncol);
							nindex++;
						}
						else if (xCommon.Get_Reason_Code_English(grid_date_reason._get_col_header_text(0, ncol)) != "OK")
						{
							astrlabel[nindex]	= grid_date_reason._get_col_header_text(0, ncol);
							nindex++;
						}
					}

					string strget_count;
					double[] dcount_total	= new double[grid_date_reason._Count_Row - 1];
					for (int nrow = 1; nrow < grid_date_reason._Count_Row; nrow++)
					{
						dcount_total[nrow - 1]			= 0;
						for (int ncol = 1; ncol < grid_date_reason._Count_Col; ncol++)
						{
							if (ncol_no_not_define == ncol)	continue;

							strget_count = grid_date_reason._get_cell_text(nrow, ncol);
							if		(ck_date_chart_reason_ok_display.Checked == true)
							{
								dcount_total[nrow - 1]	+= string.IsNullOrWhiteSpace(strget_count) == true ? 0 : double.Parse(strget_count);
							}
							else if (xCommon.Get_Reason_Code_English(grid_date_reason._get_col_header_text(0, ncol)) != "OK")
							{
								dcount_total[nrow - 1]	+= string.IsNullOrWhiteSpace(strget_count) == true ? 0 : double.Parse(strget_count);
							}
						}
					}
				
					for (int nrow = 1; nrow < grid_date_reason._Count_Row; nrow++)
					{
						nindex			= 0;
						if (ncol_no_ok > 0)	addata[nrow - 1]	= new double[grid_date_reason._Count_Col - (ck_date_chart_reason_ok_display.Checked == true ? 1 : 2) - (ncol_no_not_define > 0 ? 1 : 0)];
						else				addata[nrow - 1]	= new double[grid_date_reason._Count_Col - (ncol_no_not_define > 0 ? 1 : 0)];
						for (int ncol = 1; ncol < grid_date_reason._Count_Col; ncol++)
						{
							if (ncol_no_not_define == ncol)	continue;

							strget_count = grid_date_reason._get_cell_text(nrow, ncol);
							if		(ck_date_chart_reason_ok_display.Checked == true)
							{
								addata[nrow - 1][nindex]		= string.IsNullOrWhiteSpace(strget_count) == true ? 0 : double.Parse(string.Format("{0:F" + m_config.percent_decimal.ToString() + "}", dcount_total[nrow - 1] == 0 ? 0 : double.Parse(strget_count) * 100 / dcount_total[nrow - 1]));
								nindex++;
							}
							else if (xCommon.Get_Reason_Code_English(grid_date_reason._get_col_header_text(0, ncol)) != "OK")
							{
								addata[nrow - 1][nindex]		= string.IsNullOrWhiteSpace(strget_count) == true ? 0 : double.Parse(string.Format("{0:F" + m_config.percent_decimal.ToString() + "}", dcount_total[nrow - 1] == 0 ? 0 : double.Parse(strget_count) * 100 / dcount_total[nrow - 1]));
								nindex++;
							}
						}
					}
				}



				XYChart c = new XYChart(cv_date_reason.Width - 2, cv_date_reason.Height - 2);

				c.setPlotArea(30, 15, cv_date_reason.Width - 40, cv_date_reason.Height - 55, 0xffffff, 0xf8f8f8, ChartDirector.Chart.Transparent, c.dashLineColor(0xcccccc, ChartDirector.Chart.DotLine), c.dashLineColor(0xcccccc, ChartDirector.Chart.DotLine));
				
				if (m_config.inspection_type.Count <= 9)	c.addLegend(300, -10, false, "Arial Bold", 10).setBackground(ChartDirector.Chart.Transparent);
				else										c.addLegend(30, -10, false, "Arial Bold", 8).setBackground(ChartDirector.Chart.Transparent);

				c.xAxis().setLabels(astrlabel);
				c.xAxis().setTickOffset(0.5);
				c.xAxis().setWidth(1);
				c.yAxis().setWidth(1);
				c.yAxis().setLinearScale(0, 100, 10);

				BarLayer layer = c.addBarLayer2(ChartDirector.Chart.Side);
				string strreason_type;
				Color color;
				for (int nrow = 1; nrow < grid_date_reason._Count_Row; nrow++)	
				{
					strreason_type	= xCommon.Get_Inspection_Type_English(grid_date_reason._get_row_header_text(nrow, 0));
					color			= strreason_type != "-" ? m_tscolor.dtinspection_type_to_color[strreason_type] : m_color_default;

					if (nrow + 1 >= grid_date_reason._Count_Row)	layer.addDataSet(addata[nrow - 1], color.R * 0x10000 + color.G * 0x100 + color.B, grid_date_reason._get_row_header_text(nrow, 0));
					else											layer.addDataSet(addata[nrow - 1], color.R * 0x10000 + color.G * 0x100 + color.B, m_config.inspection_type_short_name[nrow - 1]);
				}
				layer.setBarGap(0.2, ChartDirector.Chart.TouchBar);
				layer.setAggregateLabelStyle();
				layer.setAggregateLabelFormat(m_config.graph_unit_display == true ? "{value}%" : "{value}");
				layer.setAggregateLabelStyle("Arial", xCommon.m_ngraph_value_font_size);

				cv_date_reason.Chart	= c;
				cv_date_reason.ImageMap = c.getHTMLImageMap("clickable", "", "title='{dataSetName} on {xLabel}:{value}%'");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Update_Date_Chart_Reason_All() Fail");

				return -1;
			}

			return 1;
		}
		#endregion

		#region Search - Hour
		private void	grid_hour_eqp__grid_event_click(object sender, SourceGrid2.PositionEventArgs e)
		{
			try
			{
				if (e.Position.Row < 1)	return;

				for (int nrow = 1; nrow < grid_hour_reason._Count_Row; nrow++)
				{
					for (int ncol = 1; ncol < grid_hour_reason._Count_Col; ncol++)	grid_hour_reason._set_cell_text(nrow, ncol, "");
				}

				Update_Hour_Grid_Hour(grid_hour_eqp._get_cell_text(e.Position.Row, 0));
				Update_Hour_Grid_Reason(grid_hour_eqp._get_cell_text(e.Position.Row, 0), "");
				
				if (ck_hour_chart_reason_all_display.Checked == true)	Update_Hour_Chart_Reason_All();
				else													Update_Hour_Chart_Reason(grid_hour_reason._Count_Row - 1);

				if (rdo_hour_chart_type_bar.Checked == true)	Update_Hour_Chart_Hour_Bar();
				else											Update_Hour_Chart_Hour_Line();

				grid_hour_reason._grid_active(grid_hour_reason._Count_Row - 1, 1);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.grid_hour_eqp__grid_event_click() Fail");
			}
		}

		private void	grid_hour_hour__grid_event_click(object sender, SourceGrid2.PositionEventArgs e)
		{
			try
			{
				if (e.Position.Row < 1)	return;

				for (int nrow = 1; nrow < grid_hour_reason._Count_Row; nrow++)
				{
					for (int ncol = 1; ncol < grid_hour_reason._Count_Col; ncol++)	grid_hour_reason._set_cell_text(nrow, ncol, "");
				}

				if (grid_hour_hour._get_cell_text(e.Position.Row, 1) == "0" &&
					grid_hour_hour._get_cell_text(e.Position.Row, 2) == "0")
				{
					XYChart chart_initialize	= new XYChart(cv_hour_reason.Width - 2, cv_hour_reason.Height - 2);
					cv_hour_reason.Chart		= chart_initialize;

					lb_hour_reason.Text			= "Reason [???]";
				}
				else
				{
					Update_Hour_Grid_Reason(grid_hour_eqp._get_cell_text(grid_hour_eqp._row_active(), 0), grid_hour_hour._get_cell_text(e.Position.Row, 0));

					if (ck_hour_chart_reason_all_display.Checked == true)	Update_Hour_Chart_Reason_All();
					else													Update_Hour_Chart_Reason(grid_hour_reason._Count_Row - 1);

					grid_hour_reason._grid_active(grid_hour_reason._Count_Row - 1, 1);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.grid_hour_hour__grid_event_click() Fail");
			}
		}

		private void	grid_hour_reason__grid_event_click(object sender, SourceGrid2.PositionEventArgs e)
		{
			try
			{
				if (e.Position.Row < 1 ||
					e.Position.Column < 1)	return;

				if (ck_hour_chart_reason_all_display.Checked == true)	Update_Hour_Chart_Reason_All();
				else													Update_Hour_Chart_Reason(e.Position.Row);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.grid_hour_reason__grid_event_click() Fail");
			}
		}

		private void	grid_hour_reason__grid_event_double_click(object sender, SourceGrid2.PositionEventArgs e)
		{
			try
			{
				if (e.Position.Row < 1					||
					e.Position.Column < 1				||
					grid_hour_eqp._row_active() < 1		||
					grid_hour_hour._row_active() < 1	||
					m_popup_progress.Visible == true)	return;
				
				if (grid_hour_reason._Count_Row > (e.Position.Row + 1))
				{
					if (m_config.image_show[e.Position.Row - 1] != true)	return;
				}

				grid_hour_reason.Enabled = false;
				
				Task.Run(() => Task_Hour_Image_Show(e.Position));
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.grid_hour_reason__grid_event_double_click() Fail");
			}
		}



		private void	btn_hour_data_search_Click(object sender, EventArgs e)
		{
			try
			{
				m_xtime._Set_Start();

				m_lthour_key_sort.Clear();
				m_dthour_eqp_no_to_table.Clear();
				m_dthour_reason_type_to_col_no.Clear();
				m_dthour_insepction_type_to_reason_type.Clear();
				m_dthour_result_reason_type_count.Clear();
				m_dthour_result_reason_final_count.Clear();

				grid_hour_eqp._Count_Row		= 1;
				grid_hour_hour._Count_Row		= 1;
				grid_hour_reason._Count_Col		= 1;

				XYChart chart_initialize		= new XYChart(cv_hour_eqp.Width - 2, cv_hour_eqp.Height - 2);
				cv_hour_eqp.Chart				= chart_initialize;
				
				chart_initialize				= new XYChart(cv_hour_hour.Width - 2, cv_hour_hour.Height - 2);
				cv_hour_hour.Chart				= chart_initialize;
				
				chart_initialize				= new XYChart(cv_hour_reason.Width - 2, cv_hour_reason.Height - 2);
				cv_hour_reason.Chart			= chart_initialize;
				lb_hour_reason.Text				= string.Format("{0} [???]", xLanguage.Get_Text("Reason"));



				m_dthour_start					= new DateTime(dt_hour_start.Value.Year, dt_hour_start.Value.Month, dt_hour_start.Value.Day, dt_hour_start.Value.Hour, 0, 0);
				m_dthour_end					= new DateTime(dt_hour_end.Value.Year, dt_hour_end.Value.Month, dt_hour_end.Value.Day, dt_hour_end.Value.Hour, 59, 59);

				int nrow;
				string streqp_name;
				JSON_EQP_INFO json;
				int nstart	= int.Parse(dt_hour_start.Value.AddDays(-1).ToString("yyyyMMdd"));
				int nend	= int.Parse(dt_hour_end.Value.ToString("yyyyMMdd"));
				TimeSpan ts	= dt_hour_end.Value.Subtract(dt_hour_start.Value);
				for (nrow = 1; nrow < grid_eqp_no._Count_Row; nrow++)
				{
					if (grid_eqp_no._get_checkbox_checked(nrow, 0) == true &&
						grid_eqp_no._get_checkbox_color_fore(nrow, 0) == Color.Blue)
					{
						streqp_name								= grid_eqp_no._get_checkbox_text(nrow, 0);
						json									= m_dteqp_no_to_info[streqp_name];
						m_dthour_eqp_no_to_table[streqp_name]	= m_xdb._Get_Table_List(json.db_ip, json.db_port, json.db_name, json.db_user, json.db_password, m_config.table_main_delete_text, nstart, nend);
					}
				}

				m_strhour_search_lotid		= txt_hour_lotid.Text.Trim().ToUpper();
				m_strhour_search_recipe		= cb_hour_recipe.SelectedItem.ToString().ToUpper();
				if (m_dthour_eqp_no_to_table.Count > 0)
				{
					btn_hour_data_search.Enabled = false;

					int ncount_max = 0;
					foreach (KeyValuePair<string, List<string>> key_value in m_dthour_eqp_no_to_table)
					{
						ncount_max += ((int)ts.TotalHours + 1) * (m_config.inspection_type.Count + 1);
					}
					m_popup_progress._Show(0, ncount_max);

					m_lttask_start.Clear();
					foreach (KeyValuePair<string, List<string>> key_value in m_dthour_eqp_no_to_table)
					{
						m_lttask_start.Add(Task.Run(()=>Task_Hour_Start((int)ts.TotalHours + 1, key_value.Key, key_value.Value)));
					}

					Task.Run(()=>Task_Hour_End(m_lttask_start));
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.btn_hour_data_search_Click() Fail");
			}
		}

		private void	btn_hour_export_Click(object sender, EventArgs e)
		{
			try
			{
				m_xtime._Set_Start();

				if (grid_hour_reason._Count_Row > 1)
				{
					if (rdo_hour_export_excel.Checked == true)
					{
						btn_hour_export.Enabled = false;
				
						Task.Run(() => Task_Hour_Excel_Export());
					}
					else
					{
						StringBuilder sb = new StringBuilder();
						sb.AppendFormat("{0} {1},{2},{3}:00:00~{4}:59:59,{5},{6},{7},{8}", 
										xLanguage.Get_Text("Searching"), xLanguage.Get_Text("Condition"),
										xLanguage.Get_Text("Date"), xLanguage.Get_Text("Date"), m_dthour_start.ToString("yyyy-MM-dd HH"), m_dthour_end.ToString("yyyy-MM-dd HH"), 
										xLanguage.Get_Text("LOT_ID"), m_strhour_search_lotid, xLanguage.Get_Text("RECIPE"), m_strhour_search_recipe);		
						sb.AppendLine();	
						


						sb.AppendLine();
						for (int nrow = 0; nrow < grid_hour_eqp._Count_Row; nrow++)
						{
							for (int ncol = 0; ncol < grid_hour_eqp._Count_Col; ncol++)	sb.AppendFormat("{0},", grid_hour_eqp._get_text(nrow, ncol));	
							sb.AppendLine();
						}



						sb.AppendLine();
						sb.AppendFormat("{0},{1},{2},{3},{4},{5},", xLanguage.Get_Text("EQP_No"), xLanguage.Get_Text("Date"), xLanguage.Get_Text("Input"), xLanguage.Get_Text("OK"), xLanguage.Get_Text("NG"), xLanguage.Get_Text("Yield"));
						sb.AppendLine();
						
						int nsum;
						tsREASON_COUNT tsvalue;
						foreach (tsRESULT_KEY tskey in m_lthour_key_sort)
						{
							tsvalue	= m_dthour_result_reason_final_count[tskey];
							nsum	= tsvalue.nok + tsvalue.nng;

							if (nsum == 0)	sb.AppendFormat("{0},{1},{2},{3},{4},0,", 
															tskey.streqp_no, tskey.strsub_data, nsum, tsvalue.nok, tsvalue.nng);
							else			sb.AppendFormat("{0},{1},{2},{3},{4},{5:F" + m_config.percent_decimal.ToString() + "},", 
															tskey.streqp_no, tskey.strsub_data, nsum, tsvalue.nok, tsvalue.nng, (((double)tsvalue.nok * 100) / (double)nsum));
							sb.AppendLine();
						}



						sb.AppendLine();
						sb.AppendFormat("{0},{1},{2},", xLanguage.Get_Text("EQP_No"), xLanguage.Get_Text("Date"), xLanguage.Get_Text("Type"));
						for (int ncol = 1; ncol < grid_hour_reason._Count_Col; ncol++)	sb.AppendFormat("{0},", grid_hour_reason._get_col_header_text(0, ncol));
						sb.AppendLine();

						foreach (tsRESULT_KEY tskey in m_lthour_key_sort)
						{
							foreach (KeyValuePair<string, Dictionary<string, int>> key_value_main in m_dthour_result_reason_type_count[tskey])
							{
								sb.AppendFormat("{0},{1},{2},", tskey.streqp_no, tskey.strsub_data, xCommon.Get_Inspection_Type(key_value_main.Key.ToString()));

								foreach (KeyValuePair<string, int> key_value_sub in m_dthour_reason_type_to_col_no)
								{
									if (key_value_main.Value.ContainsKey(key_value_sub.Key) == true)	sb.AppendFormat("{0},", key_value_main.Value[key_value_sub.Key]);
									else																sb.Append("0,");
								}
								 sb.AppendLine();
							}
						}
						


						List<string> ltdrive	= m_xpath._Get_Drive();
						string strpath_file		= string.Format("{0}:\\Hour_{1}.csv", ltdrive[ltdrive.Count - 1], DateTime.Now.ToString("yyyyMMdd_HHmmss"));
						using (StreamWriter sw = new StreamWriter(strpath_file, false, Encoding.Default))
						{
							sw.Write(sb.ToString());
						}
						
						xUtility_Ex_Msg_Box._Information(this, string.Format("{0}\n{1} : {2}", xLanguage.Get_Text("CSV_Export_Success"), xLanguage.Get_Text("File_Path"), strpath_file));
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.btn_hour_export_Click() Fail");
			}
		}



		private void	ck_hour_chart_reason_ok_display_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				if (ck_hour_chart_reason_all_display.Checked == true)
				{
					Update_Hour_Chart_Reason_All();
				}
				else
				{
					int nrow = grid_hour_reason._row_active();
					if (nrow > 0)	Update_Hour_Chart_Reason(nrow);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.ck_hour_chart_reason_ok_display_CheckedChanged() Fail");
			}
		}

		private void	rdo_hour_chart_type_bar_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				if (rdo_hour_chart_type_bar.Checked == true)	Update_Hour_Chart_Hour_Bar();
				else											Update_Hour_Chart_Hour_Line();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.rdo_hour_chart_type_bar_CheckedChanged() Fail");
			}
		}



		public void		Task_Hour_Start(int nSearch_Hour, string strSeq_No, List<string> ltTable)
		{
			try
			{
				DateTime dt_start_standard								= m_dthour_start;
				DateTime dtsearch_hour									= dt_start_standard;
				Dictionary<string, int> dtreason_count					= new Dictionary<string, int>();
				Dictionary<string, Dictionary<string, int>> dtresult	= new Dictionary<string, Dictionary<string, int>>();
				JSON_EQP_INFO json										= m_dteqp_no_to_info[strSeq_No];
				for (int nhour = 0; nhour < nSearch_Hour; nhour++)
				{
					dtsearch_hour = dt_start_standard.AddHours(nhour);

					Dictionary<string, Dictionary<string, int>> dtinspection_type_to_reason_count = new Dictionary<string, Dictionary<string, int>>();
					foreach (string strinspection_type in m_config.inspection_type)
					{
						Dictionary<string, int> dtreason_type_count				= m_xdb._Get_Hour_Reason_Count(json.db_ip, json.db_port, json.db_name, json.db_user, json.db_password, 
																											   ltTable, dtsearch_hour, m_dtinspection_type_to_field_reason[strinspection_type], json.db_query_add, m_strhour_search_lotid, m_strhour_search_recipe == "ALL" ? "" : m_strhour_search_recipe);
						dtinspection_type_to_reason_count[strinspection_type]	= dtreason_type_count;
						
						lock (m_lock)
						{
							List<string> ltreason_type;
							if (m_dthour_insepction_type_to_reason_type.ContainsKey(strinspection_type) == true)	ltreason_type = m_dthour_insepction_type_to_reason_type[strinspection_type];
							else																				ltreason_type = new List<string>();
							ltreason_type.AddRange(dtreason_type_count.Keys.ToList());
							m_dthour_insepction_type_to_reason_type[strinspection_type] = ltreason_type;
						}
						this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data(string.Format("{0} ==> {1}[{2}]     {3}[{4}]     {5}[{6}]", xLanguage.Get_Text("Searching"), xLanguage.Get_Text("EQP_No"), strSeq_No, xLanguage.Get_Text("Date"), dtsearch_hour.ToString("yyyy-MM-dd HH"), xLanguage.Get_Text("INSPECTION_TYPE"), xCommon.Get_Inspection_Type(strinspection_type)));	 }));
						if (m_popup_progress._Check_Cancel() > 0)	return;
					}

					tsRESULT_KEY tsresult_key						= new tsRESULT_KEY();
					tsresult_key.streqp_no							= strSeq_No;
					tsresult_key.strsub_data						= dtsearch_hour.ToString("yyyy-MM-dd HH");
					lock (m_lock)
					{
						m_dthour_result_reason_type_count[tsresult_key]	= dtinspection_type_to_reason_count;
					}



					Dictionary<string, int> dtreason_final_count	= m_xdb._Get_Hour_Reason_Count(json.db_ip, json.db_port, json.db_name, json.db_user, json.db_password, 
																								   ltTable, dtsearch_hour, m_config.field_name_reason_final, json.db_query_add, m_strhour_search_lotid, m_strhour_search_recipe == "ALL" ? "" : m_strhour_search_recipe);
					tsREASON_COUNT tsreason_final_count		= new tsREASON_COUNT();
					tsreason_final_count.nok						= 0;
					tsreason_final_count.nng						= 0;
					foreach (KeyValuePair<string, int> key_value_reason_final in dtreason_final_count)
					{
						if (key_value_reason_final.Key.Equals("OK", StringComparison.CurrentCultureIgnoreCase) == true)	tsreason_final_count.nok += key_value_reason_final.Value;
						else																							tsreason_final_count.nng += key_value_reason_final.Value;
					}
					lock (m_lock)
					{
						m_dthour_result_reason_final_count[tsresult_key]	= tsreason_final_count;
					}
					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data(string.Format("{0} ==> {1}[{2}]", xLanguage.Get_Text("Searching"), xLanguage.Get_Text("EQP_No"), strSeq_No));	 }));
					if (m_popup_progress._Check_Cancel() > 0)	return;
				}
				
				lock (m_lock)
				{
					foreach (string strinspection_type in m_config.inspection_type)
					{
						m_dthour_insepction_type_to_reason_type[strinspection_type] = m_dthour_insepction_type_to_reason_type[strinspection_type].Distinct().ToList();
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Task_Hour_Start() Fail");
			}
		}

		private void	Task_Hour_End(List<Task> ltTask)
		{
			bool bthread_all_stop = true;

			try
			{
				while (true)
				{
					Thread.Sleep(100);

					bthread_all_stop = true;
					foreach (Task tk in ltTask)
					{
						if (tk.IsCompleted != true)
						{
							bthread_all_stop = false;

							break;
						}
					}

					if (bthread_all_stop == true)	break;
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Task_Hour_End() Fail");
			}
			finally
			{
				if (m_popup_progress._Check_Cancel() < 0)
				{
					List<string> ltdata;
					Dictionary<string, List<string>> dtsort = new Dictionary<string, List<string>>();
					foreach (KeyValuePair<tsRESULT_KEY, tsREASON_COUNT> key_value in m_dthour_result_reason_final_count)
					{
						if (dtsort.ContainsKey(key_value.Key.streqp_no) == true)	ltdata = dtsort[key_value.Key.streqp_no];
						else														ltdata = new List<string>();
						ltdata.Add(key_value.Key.strsub_data);

						dtsort[key_value.Key.streqp_no] = ltdata;
					}

					var vsort = dtsort.OrderBy(x => x.Key);
					foreach (KeyValuePair<string, List<string>> key_value in vsort)
					{
						foreach (string strdata in key_value.Value)
						{
							tsRESULT_KEY tskey		= new tsRESULT_KEY();
							tskey.streqp_no			= key_value.Key;
							tskey.strsub_data	= strdata;

							m_lthour_key_sort.Add(tskey);
						}
					}

					this.Invoke(new MethodInvoker(delegate {	
						if (m_lthour_key_sort.Count > 0)
						{
							Update_Hour_Grid_EQP_No();
							Update_Hour_Chart_EQP_No();
						}
						
						btn_hour_data_search.Enabled = true;
						
						if (m_config.tact_show == true)	MessageBox.Show(this, m_xtime._Get_Progress_Time().ToString());
					}));
				}
			}
		}

		public void		Task_Hour_Excel_Export()
		{
			xDocument_Excel xdoc = new xDocument_Excel();
				
			try
			{
				int nmax_count = 1 + grid_hour_eqp._Count_Row + 1 + m_dthour_result_reason_final_count.Count + 1 + 1;
				foreach (KeyValuePair<tsRESULT_KEY, Dictionary<string, Dictionary<string, int>>> key_value in m_dthour_result_reason_type_count)	nmax_count += key_value.Value.Count;
				this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Show(0, nmax_count);	}));



				xdoc._Set_Start("Hour");

				int nrow_excel = 1;
				xdoc._Cell_Text(nrow_excel, 1, string.Format("{0} {1}", xLanguage.Get_Text("Searching"), xLanguage.Get_Text("Condition")));
				xdoc._Cell_Text(nrow_excel, 2, xLanguage.Get_Text("Date"), XlLineStyle.xlContinuous, XlBorderWeight.xlThin);
				xdoc._Cell_Text(nrow_excel, 3, string.Format("{0}:00:00~{1}:59:59", m_dthour_start.ToString("yyyy-MM-dd HH"), m_dthour_end.ToString("yyyy-MM-dd HH")));
				xdoc._Cell_Text(nrow_excel, 4, xLanguage.Get_Text("LOT_ID"));
				xdoc._Cell_Text(nrow_excel, 5, m_strhour_search_lotid);
				xdoc._Cell_Text(nrow_excel, 6, xLanguage.Get_Text("RECIPE"));
				xdoc._Cell_Text(nrow_excel, 7, m_strhour_search_recipe);
				nrow_excel++;
				this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));
				if (m_popup_progress._Check_Cancel() > 0)	return;
										

				nrow_excel++;
				for (int nrow = 0; nrow < grid_hour_eqp._Count_Row; nrow++)
				{
					for (int ncol = 0; ncol < grid_hour_eqp._Count_Col; ncol++)	xdoc._Cell_Text(nrow_excel, ncol + 1, grid_hour_eqp._get_text(nrow, ncol));
					nrow_excel++;
					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));
					if (m_popup_progress._Check_Cancel() > 0)	return;
				}



				nrow_excel++;
				xdoc._Cell_Text(nrow_excel, 1, xLanguage.Get_Text("EQP_No"));
				xdoc._Cell_Text(nrow_excel, 2, xLanguage.Get_Text("Date"));
				xdoc._Cell_Text(nrow_excel, 3, xLanguage.Get_Text("Input"));
				xdoc._Cell_Text(nrow_excel, 4, xLanguage.Get_Text("OK"));
				xdoc._Cell_Text(nrow_excel, 5, xLanguage.Get_Text("NG"));
				xdoc._Cell_Text(nrow_excel, 6, string.Format("{0}", xLanguage.Get_Text("Yield")));
				nrow_excel++;
				this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));
				if (m_popup_progress._Check_Cancel() > 0)	return;
						
				int nsum;
				tsREASON_COUNT tsvalue;
				foreach (tsRESULT_KEY tskey in m_lthour_key_sort)
				{
					tsvalue	= m_dthour_result_reason_final_count[tskey];
					nsum	= tsvalue.nok + tsvalue.nng;

					xdoc._Cell_Text(nrow_excel, 1, tskey.streqp_no);
					xdoc._Cell_Text(nrow_excel, 2, tskey.strsub_data);
					xdoc._Cell_Text(nrow_excel, 3, nsum.ToString());
					xdoc._Cell_Text(nrow_excel, 4, tsvalue.nok.ToString());
					xdoc._Cell_Text(nrow_excel, 5, tsvalue.nng.ToString());
					
					if (nsum == 0)	xdoc._Cell_Text(nrow_excel, 6, "0");
					else			xdoc._Cell_Text(nrow_excel, 6, string.Format("{0:F" + m_config.percent_decimal.ToString() + "}", (((double)tsvalue.nok * 100) / (double)nsum)));
					nrow_excel++;
					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));
					if (m_popup_progress._Check_Cancel() > 0)	return;
				}



				nrow_excel++;
				xdoc._Cell_Text(nrow_excel, 1, xLanguage.Get_Text("EQP_No"));
				xdoc._Cell_Text(nrow_excel, 2, xLanguage.Get_Text("Date"));
				xdoc._Cell_Text(nrow_excel, 3, xLanguage.Get_Text("Type"));
				for (int ncol = 1; ncol < grid_hour_reason._Count_Col; ncol++)	xdoc._Cell_Text(nrow_excel, ncol + 3, grid_hour_reason._get_col_header_text(0, ncol));	
				nrow_excel++;
				this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));
				if (m_popup_progress._Check_Cancel() > 0)	return;

				int nloop = 0;
				foreach (tsRESULT_KEY tskey in m_lthour_key_sort)
				{
					foreach (KeyValuePair<string, Dictionary<string, int>> key_value_main in m_dthour_result_reason_type_count[tskey])
					{
						xdoc._Cell_Text(nrow_excel, 1, tskey.streqp_no);
						xdoc._Cell_Text(nrow_excel, 2, tskey.strsub_data);
						xdoc._Cell_Text(nrow_excel, 3, xCommon.Get_Inspection_Type(key_value_main.Key.ToString()));

						nloop = 3;
						foreach (KeyValuePair<string, int> key_value_sub in m_dthour_reason_type_to_col_no)
						{
							nloop++;
							if (key_value_main.Value.ContainsKey(key_value_sub.Key) == true)	xdoc._Cell_Text(nrow_excel, nloop, key_value_main.Value[key_value_sub.Key].ToString());
							else																xdoc._Cell_Text(nrow_excel, nloop, "0");
						}
						
						nrow_excel++;
						this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));
						if (m_popup_progress._Check_Cancel() > 0)	return;
					}
				}



				List<string> ltdrive	= m_xpath._Get_Drive();
				string strpath_image	= string.Format("{0}:\\image_eqp.jpg", ltdrive[ltdrive.Count - 1]);
				Bitmap bitmap			= new Bitmap(cv_hour_eqp.Image);
				bitmap					= bitmap.Clone(new System.Drawing.Rectangle(0, 0, bitmap.Width, bitmap.Height - 10), System.Drawing.Imaging.PixelFormat.DontCare);
				bitmap.Save(strpath_image);

				xdoc._Image_Add(strpath_image, 3, 8, bitmap.Width, bitmap.Height);
					
				m_xpath._Delete_File(strpath_image);
				this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));
				if (m_popup_progress._Check_Cancel() > 0)	return;



				string strpath_file		= string.Format("{0}:\\Hour_{1}.xlsx", ltdrive[ltdrive.Count - 1], DateTime.Now.ToString("yyyyMMdd_HHmmss"));
				xdoc._Save(strpath_file);
				
				xUtility_Ex_Msg_Box._Information(this, string.Format("{0}\n{1} : {2}", xLanguage.Get_Text("Excel_Export_Success"), xLanguage.Get_Text("File_Path"), strpath_file));
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Task_Hour_Excel_Export() Fail");
			}
			finally
			{
				xdoc._Set_End();

				this.Invoke(new MethodInvoker(delegate {	
					btn_hour_export.Enabled = true;	 
					
					if (m_config.tact_show == true)	MessageBox.Show(this, m_xtime._Get_Progress_Time().ToString());
				}));
			}
		}

		private void	Task_Hour_Image_Show(SourceGrid2.Position Grid_Pos)
		{
			try
			{
				string strreason_count			= grid_hour_reason._get_cell_text(Grid_Pos.Row, Grid_Pos.Column);
				if (string.IsNullOrWhiteSpace(strreason_count) == true ||
					int.Parse(strreason_count) < 1)		return;		

				string strsearch_reason_code	= xCommon.Get_Reason_Code_English(grid_hour_reason._get_col_header_text(0, Grid_Pos.Column));
				//if (strsearch_reason_code.Equals("OK", StringComparison.CurrentCultureIgnoreCase) == true)			return;
				if (strsearch_reason_code.Equals("NOT DEFINE", StringComparison.CurrentCultureIgnoreCase) == true ||
					strsearch_reason_code.Equals("2DCODE", StringComparison.CurrentCultureIgnoreCase) == true)
				{
					if (grid_hour_reason._Count_Row > (Grid_Pos.Row + 1))
					{
						this.Invoke(new MethodInvoker(delegate
						{
							MessageBox.Show(this, xLanguage.Get_Text("Search_In_Total"), MessageBoxIcon.Information.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Information);
						}));

						return;
					}

					if (strsearch_reason_code.Equals("2DCODE", StringComparison.CurrentCultureIgnoreCase) != true)	strsearch_reason_code = "";
				}

				string streqp_no				= grid_hour_eqp._get_cell_text(grid_hour_eqp._row_active(), 0);
				DateTime dt_search				= DateTime.Parse(grid_hour_hour._get_cell_text(grid_hour_hour._row_active(), 0) + ":00:00");
				List<string> lttable			= m_dthour_eqp_no_to_table[streqp_no];
				List<string> ltsearch_table		= new List<string>();
				string strsearch_table			= Get_Main_Table_Name(dt_search.AddDays(-1));
				if (lttable.Contains(strsearch_table) == true)	ltsearch_table.Add(strsearch_table);
				strsearch_table					= Get_Main_Table_Name(dt_search);
				if (lttable.Contains(strsearch_table) == true)	ltsearch_table.Add(strsearch_table);
					
				JSON_EQP_INFO json				= m_dteqp_no_to_info[streqp_no];
				
				List<List<string>> ltdata			= new List<List<string>>();
				List<List<string>> ltdata_numerical	= new List<List<string>>();
				List<string> ltsearch_field			= new List<string>();
				List<string> ltinspection_type		= new List<string>();
				if (Grid_Pos.Row < (grid_hour_reason._Count_Row - 1))
				{
					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Show(0, 2);	}));
					
					ltsearch_field.Add(m_config.field_name_reason[Grid_Pos.Row - 1]);
					ltinspection_type.Add(m_config.inspection_type[Grid_Pos.Row - 1]);

					List<string> ltget_field_name_single = new List<string>();
					foreach (string strsingle in m_ltimage_get_field_name_single)	ltget_field_name_single.Add(strsingle);
					ltget_field_name_single.Add(m_config.field_name_detail_reason[m_dtkey_to_index[ltinspection_type[0]]]);

					ltdata = m_xdb._Get_Hour_Reason_Data(json.db_ip, json.db_port, json.db_name, json.db_user, json.db_password,
														 ltget_field_name_single, m_config.field_name_numerical_value, ltsearch_table, dt_search, ltsearch_field, strsearch_reason_code, 
														 json.db_query_add, m_strhour_search_lotid, m_strhour_search_recipe == "ALL" ? "" : m_strhour_search_recipe, out ltdata_numerical);
					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));

					this.Invoke(new MethodInvoker(delegate {	m_popup_reason_single._Show(ltdata, ltdata_numerical, streqp_no, ltinspection_type[0], strsearch_reason_code, json);	}));
					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));
				}
				else
				{
					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Show(0, grid_hour_reason._Count_Row - 2 + 2);	}));

					for (int nrow = 1; nrow < (grid_hour_reason._Count_Row - 1); nrow++)
					{
						this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));

						strreason_count			= grid_hour_reason._get_cell_text(nrow, Grid_Pos.Column);
						if (string.IsNullOrWhiteSpace(strreason_count) == true ||
							int.Parse(strreason_count) < 1)		continue;	

						ltsearch_field.Add(m_config.field_name_reason[nrow - 1]);
						ltinspection_type.Add(m_config.inspection_type[nrow - 1]);
					}

					ltdata = m_xdb._Get_Hour_Reason_Data(json.db_ip, json.db_port, json.db_name, json.db_user, json.db_password,
														 m_ltimage_get_field_name_multi, m_config.field_name_numerical_value, ltsearch_table, dt_search, ltsearch_field, strsearch_reason_code, 
														 json.db_query_add, m_strhour_search_lotid, m_strhour_search_recipe == "ALL" ? "" : m_strhour_search_recipe, out ltdata_numerical);
					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));

					this.Invoke(new MethodInvoker(delegate {	m_popup_reason_multi._Show(ltdata, ltdata_numerical, streqp_no, strsearch_reason_code, json);	}));	
					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Task_Hour_Image_Show() Fail");
			}
			finally
			{
				this.Invoke(new MethodInvoker(delegate {	m_popup_progress.Visible = false;	grid_hour_reason.Enabled = true;	 }));
			}
		}



		private	int 	Update_Hour_Grid_EQP_No()
		{
			try
			{
				grid_hour_eqp._grid_redraw(false);

				tsREASON_COUNT tsreason_final_count;
				Dictionary<string, tsREASON_COUNT> dtresult = new Dictionary<string, tsREASON_COUNT>();
				foreach (KeyValuePair<tsRESULT_KEY, tsREASON_COUNT> key_value in m_dthour_result_reason_final_count)	
				{
					if (dtresult.ContainsKey(key_value.Key.streqp_no) == true)	tsreason_final_count = dtresult[key_value.Key.streqp_no];
					else														tsreason_final_count = new tsREASON_COUNT();

					tsreason_final_count.nok += key_value.Value.nok;
					tsreason_final_count.nng += key_value.Value.nng;

					dtresult[key_value.Key.streqp_no] = tsreason_final_count;
				}

				var drresult_sort = dtresult.OrderBy(x => x.Key);

				grid_hour_eqp._Count_Row = dtresult.Count + 1;

				List<int> ltrow_pos_min = new List<int>();
				List<int> ltrow_pos_max = new List<int>();
				int nrow = 0, nsum;
				double dpercent, dmax = double.MinValue, dmin = double.MaxValue;
				foreach (KeyValuePair<string, tsREASON_COUNT> key_value in drresult_sort)
				{
					nrow++;
					nsum		= key_value.Value.nok + key_value.Value.nng;
					
					grid_hour_eqp._set_cell_text(nrow, 0, key_value.Key);
					grid_hour_eqp._set_cell_text(nrow, 1, nsum.ToString());
					grid_hour_eqp._set_cell_text(nrow, 2, key_value.Value.nok.ToString());
					grid_hour_eqp._set_cell_text(nrow, 3, key_value.Value.nng.ToString());

					dpercent	= nsum == 0 ? 0 : (((double)key_value.Value.nok * 100) / (double)nsum);
					grid_hour_eqp._set_cell_text(nrow, 4, nsum == 0 ? "0" : string.Format("{0:F" + m_config.percent_decimal.ToString() + "}", dpercent));

					if (dpercent > 0)
					{
						if (dmin >= dpercent)
						{
							if (ltrow_pos_min.Count != 0 &&
								dmin != dpercent)	ltrow_pos_min.Clear();
							ltrow_pos_min.Add(nrow);

							dmin = dpercent;
						}

						if (dmax <= dpercent)	
						{
							if (ltrow_pos_max.Count != 0 &&
								dmax != dpercent)	ltrow_pos_max.Clear();
							ltrow_pos_max.Add(nrow);

							dmax = dpercent;
						}
					}
				}

				if (dmin != dmax)
				{
					foreach (int npos_min in ltrow_pos_min) grid_hour_eqp._set_cell_color_fore(npos_min, 4, m_color_grid_min);
					foreach (int npos_max in ltrow_pos_max) grid_hour_eqp._set_cell_color_fore(npos_max, 4, m_color_grid_max);
				}

				grid_hour_eqp._grid_redraw(true);



				grid_hour_reason._grid_redraw(false);

				grid_hour_reason._Count_Col = 1;

				List<string> ltreason_type	= new List<string>();
				foreach (KeyValuePair<string, List<string>> key_value in m_dthour_insepction_type_to_reason_type)
				{
					ltreason_type.AddRange(key_value.Value);
				}
				ltreason_type = ltreason_type.Distinct().ToList();
				ltreason_type.Sort();

				foreach (string strreason in ltreason_type)
				{
					if (strreason.Equals("OK", StringComparison.CurrentCultureIgnoreCase) == true)	
					{
						grid_hour_reason._Count_Col += 1;

						grid_hour_reason._make_col_header(0, grid_hour_reason._Count_Col - 1, xCommon.Get_Reason_Code(strreason), false, m_color_grid_col_header_back, m_color_grid_col_header_fore, ContentAlignment.MiddleCenter, m_font_grid_col_header);
						grid_hour_reason._col_width(grid_hour_reason._Count_Col - 1, m_config.grid_reason_col_width_max);

						m_dthour_reason_type_to_col_no[strreason] = grid_hour_reason._Count_Col - 1;

						break;
					}
				}

				foreach (string strreason in ltreason_type)
				{
					if (strreason.Equals("OK", StringComparison.CurrentCultureIgnoreCase) != true)	
					{
						grid_hour_reason._Count_Col += 1;

						grid_hour_reason._make_col_header(0, grid_hour_reason._Count_Col - 1, xCommon.Get_Reason_Code(strreason), false, m_color_grid_col_header_back, m_color_grid_col_header_fore, ContentAlignment.MiddleCenter, m_font_grid_col_header);
						grid_hour_reason._col_width(grid_hour_reason._Count_Col - 1, m_config.grid_reason_col_width_max);

						m_dthour_reason_type_to_col_no[strreason] = grid_hour_reason._Count_Col - 1;
					}
				}

				grid_hour_reason._grid_redraw(true);
			}
			catch (Exception ex)
			{
				grid_hour_eqp._grid_redraw(true);
				grid_hour_reason._grid_redraw(true);

				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Update_Hour_Grid_EQP_No() Fail");

				return -1;
			}

			return 1;
		}

		private	int 	Update_Hour_Grid_Hour(string strEQP_No)
		{
			try
			{
				grid_hour_reason._grid_redraw(false);

				int nrow, ncol;
				for (nrow = 1; nrow < grid_hour_reason._Count_Row; nrow++)
				{
					for (ncol = 1; ncol < grid_hour_reason._Count_Col; ncol++)	grid_hour_reason._set_cell_text(nrow, ncol, "");
				}

				grid_hour_reason._grid_redraw(true);



				grid_hour_hour._grid_redraw(false);

				grid_hour_hour._Count_Row = 1;

				List<int> ltrow_pos_min = new List<int>();
				List<int> ltrow_pos_max = new List<int>();
				int nsum;
				double dpercent, dmax = double.MinValue, dmin = double.MaxValue;
				foreach (KeyValuePair<tsRESULT_KEY, tsREASON_COUNT> key_value in m_dthour_result_reason_final_count)	
				{
					if (strEQP_No == key_value.Key.streqp_no)
					{
						grid_hour_hour._Count_Row	+= 1;

						nrow						= grid_hour_hour._Count_Row - 1;
						nsum						= key_value.Value.nok + key_value.Value.nng;

						grid_hour_hour._set_cell_text(nrow, 0, key_value.Key.strsub_data);
						grid_hour_hour._set_cell_text(nrow, 1, nsum.ToString());
						grid_hour_hour._set_cell_text(nrow, 2, key_value.Value.nok.ToString());
						grid_hour_hour._set_cell_text(nrow, 3, key_value.Value.nng.ToString());

						dpercent					= nsum == 0 ? 0 : (((double)key_value.Value.nok * 100) / (double)nsum);
						grid_hour_hour._set_cell_text(nrow, 4, nsum == 0 ? "0" : string.Format("{0:F" + m_config.percent_decimal.ToString() + "}", dpercent));

						if (dpercent > 0)
						{
							if (dmin >= dpercent)
							{
								if (ltrow_pos_min.Count != 0 &&
									dmin != dpercent)	ltrow_pos_min.Clear();
								ltrow_pos_min.Add(nrow);

								dmin = dpercent;
							}

							if (dmax <= dpercent)	
							{
								if (ltrow_pos_max.Count != 0 &&
									dmax != dpercent)	ltrow_pos_max.Clear();
								ltrow_pos_max.Add(nrow);

								dmax = dpercent;
							}
						}
					}
				}

				if (dmin != dmax)
				{
					foreach (int npos_min in ltrow_pos_min) grid_hour_hour._set_cell_color_fore(npos_min, 4, m_color_grid_min);
					foreach (int npos_max in ltrow_pos_max) grid_hour_hour._set_cell_color_fore(npos_max, 4, m_color_grid_max);
				}

				grid_hour_hour._grid_redraw(true);
			}
			catch (Exception ex)
			{
				grid_hour_reason._grid_redraw(true);
				grid_hour_hour._grid_redraw(true);

				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Update_Hour_Grid_Hour({0}) Fail", strEQP_No);

				return -1;
			}

			return 1;
		}

		private	int 	Update_Hour_Grid_Reason(string strEQP_No, string strHour)
		{
			try
			{
				grid_hour_reason._grid_redraw(false);

				int nrow = 0, ncol;
				if (string.IsNullOrWhiteSpace(strHour) == true)
				{
					Dictionary<string, int> dtreason_type_to_count;
					Dictionary<string, Dictionary<string, int>> dtresult_eqp_reason_count = new Dictionary<string, Dictionary<string, int>>();
					foreach (tsRESULT_KEY tskey in m_lthour_key_sort)
					{
						if (tskey.streqp_no != strEQP_No)	continue;

						foreach (KeyValuePair<string, Dictionary<string, int>> key_value_main in m_dthour_result_reason_type_count[tskey])
						{
							if (dtresult_eqp_reason_count.ContainsKey(key_value_main.Key) == true)	dtreason_type_to_count = dtresult_eqp_reason_count[key_value_main.Key];
							else																	dtreason_type_to_count = new Dictionary<string, int>();

							foreach (KeyValuePair<string, int> key_value_sub in key_value_main.Value)
							{
								if (dtreason_type_to_count.ContainsKey(key_value_sub.Key) == true)	dtreason_type_to_count[key_value_sub.Key] += key_value_sub.Value;
								else																dtreason_type_to_count[key_value_sub.Key] = key_value_sub.Value;
							}

							dtresult_eqp_reason_count[key_value_main.Key] = dtreason_type_to_count;
						}
					}

					foreach (KeyValuePair<string, Dictionary<string, int>> key_value_main in dtresult_eqp_reason_count)
					{
						nrow = m_dtkey_to_index[key_value_main.Key] + 1;

						foreach (KeyValuePair<string, int> key_value_sub in key_value_main.Value)
						{
							grid_hour_reason._set_cell_text(nrow, m_dthour_reason_type_to_col_no[key_value_sub.Key], key_value_sub.Value.ToString());
						}
					}
				}
				else
				{
					foreach (tsRESULT_KEY tskey in m_lthour_key_sort)
					{
						if (tskey.streqp_no != strEQP_No ||
							tskey.strsub_data != strHour)	continue;

						foreach (KeyValuePair<string, Dictionary<string, int>> key_value_main in m_dthour_result_reason_type_count[tskey])
						{
							nrow = m_dtkey_to_index[key_value_main.Key] + 1;

							foreach (KeyValuePair<string, int> key_value_sub in key_value_main.Value)
							{
								grid_hour_reason._set_cell_text(nrow, m_dthour_reason_type_to_col_no[key_value_sub.Key], key_value_sub.Value.ToString());
							}
						}

						break;
					}
				}

				int nsum;
				string strcount;
				for (ncol = 1; ncol < grid_hour_reason._Count_Col; ncol++)
				{
					nsum = 0;

					for (nrow = 1; nrow < (grid_hour_reason._Count_Row - 1); nrow++)
					{
						strcount = grid_hour_reason._get_cell_text(nrow, ncol);
						
						nsum += string.IsNullOrWhiteSpace(strcount) == true ? 0 : int.Parse(strcount);
					}

					grid_hour_reason._set_cell_text(grid_hour_reason._Count_Row - 1, ncol, nsum.ToString());
					grid_hour_reason._set_cell_font(grid_hour_reason._Count_Row - 1, ncol, m_font_grid_col_header);
				}

				grid_hour_reason._grid_redraw(true);
			}
			catch (Exception ex)
			{
				grid_hour_reason._grid_redraw(true);

				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Update_Hour_Grid_Reason({0}, {1}) Fail", strEQP_No, strHour);

				return -1;
			}

			return 1;
		}



		private int 	Update_Hour_Chart_EQP_No()
		{
			try
			{
				if (grid_hour_eqp._Count_Row < 2)	return 1;

				string[] astrlabel	= new string[grid_hour_eqp._Count_Row - 1];
				double[] addata		= new double[grid_hour_eqp._Count_Row - 1];
				int[] ancolor		= new int[grid_hour_eqp._Count_Row - 1];
				string streqp_no	= "";
				Color color;
				for (int nrow = 1; nrow < grid_hour_eqp._Count_Row; nrow++)
				{
					streqp_no			= grid_hour_eqp._get_cell_text(nrow, 0);
					color				= m_tscolor.dteqp_no_to_color[streqp_no];
					astrlabel[nrow - 1]	= streqp_no;
					addata[nrow - 1]	= double.Parse(grid_hour_eqp._get_cell_text(nrow, 4));
					ancolor[nrow - 1]	= color.R * 0x10000 + color.G * 0x100 + color.B;
				}



				XYChart c = new XYChart(cv_hour_eqp.Width - 2, cv_hour_eqp.Height - 2);
				
				c.setColor(ChartDirector.Chart.TextColor, 0x333333);

				c.setPlotArea(30, 15, cv_hour_eqp.Width - 40, cv_hour_eqp.Height - 55, ChartDirector.Chart.Transparent, -1, ChartDirector.Chart.Transparent, 0xcccccc);

				c.addBarLayer3(addata, ancolor);
				c.xAxis().setColors(ChartDirector.Chart.Transparent);
				c.xAxis().setLabels(astrlabel);
				c.yAxis().setColors(ChartDirector.Chart.Transparent);
				c.yAxis().setLinearScale(0, 100, 10);
				c.yAxis().setTickDensity(20);

				BarLayer layer = c.addBarLayer(addata, 0x6699bb);
				layer.setAggregateLabelStyle();
				layer.setAggregateLabelFormat(m_config.graph_unit_display == true ? "{value}%" : "{value}");
				layer.setAggregateLabelStyle("Arial", xCommon.m_ngraph_value_font_size);

				cv_hour_eqp.Chart		= c;
				cv_hour_eqp.ImageMap	= c.getHTMLImageMap("clickable", "", "title='{xLabel}:{value}%'");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Update_Hour_Chart_EQP_No() Fail");

				return -1;
			}

			return 1;
		}

		internal int 	Update_Hour_Chart_Hour_Bar()
		{
			try
			{
				if (grid_hour_hour._Count_Row < 2)	return 1;

				string streqp_no	= grid_hour_eqp._get_cell_text(grid_hour_eqp._row_active(), 0);
				Color color			= m_tscolor.dteqp_no_to_color[streqp_no];

				string[] astrlabel	= new string[grid_hour_hour._Count_Row - 1];
				double[] addata		= new double[grid_hour_hour._Count_Row - 1];
				int[] ancolor		= new int[grid_hour_hour._Count_Row - 1];
				for (int nrow = 1; nrow < grid_hour_hour._Count_Row; nrow++)
				{
					astrlabel[nrow - 1]	= grid_hour_hour._get_cell_text(nrow, 0).Substring(11);
					addata[nrow - 1]	= double.Parse(grid_hour_hour._get_cell_text(nrow, 4));
					ancolor[nrow - 1]	= color.R * 0x10000 + color.G * 0x100 + color.B;
				}



				XYChart c = new XYChart(cv_hour_hour.Width - 2, cv_hour_hour.Height - 2);
				
				c.setColor(ChartDirector.Chart.TextColor, 0x333333);

				c.setPlotArea(30, 15, cv_hour_hour.Width - 40, cv_hour_hour.Height - 55, ChartDirector.Chart.Transparent, -1, ChartDirector.Chart.Transparent, 0xcccccc);

				c.addBarLayer3(addata, ancolor);
				c.xAxis().setColors(ChartDirector.Chart.Transparent);
				c.xAxis().setLabels(astrlabel);
				c.yAxis().setColors(ChartDirector.Chart.Transparent);
				c.yAxis().setLinearScale(0, 100, 10);
				c.yAxis().setTickDensity(20);

				BarLayer layer = c.addBarLayer(addata, 0x6699bb);
				layer.setAggregateLabelStyle();
				layer.setAggregateLabelFormat(m_config.graph_unit_display == true ? "{value}%" : "{value}");
				layer.setAggregateLabelStyle("Arial", xCommon.m_ngraph_value_font_size);

				cv_hour_hour.Chart	= c;
				cv_hour_hour.ImageMap	= c.getHTMLImageMap("clickable", "", "title='{xLabel}:{value}%'");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Update_Hour_Chart_Hour_Bar() Fail");

				return -1;
			}

			return 1;
		}

		internal int 	Update_Hour_Chart_Hour_Line()
		{
			try
			{
				if (grid_hour_hour._Count_Row < 2)	return 1;

				string streqp_no	= grid_hour_eqp._get_cell_text(grid_hour_eqp._row_active(), 0);
				Color color			= m_tscolor.dteqp_no_to_color[streqp_no];

				string[] astrlabel	= new string[grid_hour_hour._Count_Row - 1];
				double[] ddata		= new double[grid_hour_hour._Count_Row - 1];
				for (int nrow = 1; nrow < grid_hour_hour._Count_Row; nrow++)
				{
					astrlabel[nrow - 1]	= grid_hour_hour._get_cell_text(nrow, 0).Substring(11);
					ddata[nrow - 1]		= double.Parse(grid_hour_hour._get_cell_text(nrow, 4));
				}



				XYChart c = new XYChart(cv_hour_hour.Width - 2, cv_hour_hour.Height - 2);
				
				c.setPlotArea(30, 15, cv_hour_hour.Width - 40, cv_hour_hour.Height - 55, 0xffffff, -1, -1, 0xc0c0c0, -1);

				c.yAxis().setLabelFormat("{value}");
				c.xAxis().setLabels(astrlabel);
				c.yAxis().setLinearScale(0, 100, 10);

				LineLayer layer = c.addLineLayer();
				layer.addDataSet(ddata, color.R * 0x10000 + color.G * 0x100 + color.B, "").setDataSymbol(ChartDirector.Chart.SquareSymbol, 7);
				layer.setDataLabelFormat(m_config.graph_unit_display == true ? "{value}%" : "{value}");
				layer.setAggregateLabelStyle("Arial", xCommon.m_ngraph_value_font_size);

				cv_hour_hour.Chart	= c;
				cv_hour_hour.ImageMap = c.getHTMLImageMap("clickable", "", "title='{xLabel}:{value}%'");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Update_Hour_Chart_Hour_Line() Fail");

				return -1;
			}

			return 1;
		}

		internal int 	Update_Hour_Chart_Reason(int nSelect_Row)
		{
			try
			{
				if (grid_hour_reason._Count_Col < 2)	return 1;

				string strinspection_type	= xCommon.Get_Inspection_Type_English(grid_hour_reason._get_row_header_text(nSelect_Row, 0));
				Color color					= Color.Black;
				if (m_tscolor.dtinspection_type_to_color.ContainsKey(strinspection_type) == true)	color = m_tscolor.dtinspection_type_to_color[strinspection_type];
				lb_hour_reason.Text			= string.Format("{0} [{1}]", xLanguage.Get_Text("Reason"), xCommon.Get_Inspection_Type(strinspection_type));

				int ncol_no_not_define		= Get_Col_No_Reason_Type_Not_Define(grid_hour_reason, ck_hour_chart_reason_not_define_exclude);
				int ncol_no_ok				= Get_Col_No_Reason_Type_OK(grid_hour_reason);

				string[] astrlabel;
				double[] addata;
				int[] ancolor;
				if (ncol_no_ok > 0)	
				{
					astrlabel				= new string[grid_hour_reason._Count_Col - (ck_hour_chart_reason_ok_display.Checked == true ? 1 : 2) - (ncol_no_not_define > 0 ? 1 : 0)];
					addata					= new double[grid_hour_reason._Count_Col - (ck_hour_chart_reason_ok_display.Checked == true ? 1 : 2) - (ncol_no_not_define > 0 ? 1 : 0)];
					ancolor					= new int[grid_hour_reason._Count_Col - (ck_hour_chart_reason_ok_display.Checked == true ? 1 : 2) - (ncol_no_not_define > 0 ? 1 : 0)];
				}
				else				
				{
					astrlabel				= new string[grid_hour_reason._Count_Col - (ncol_no_not_define > 0 ? 1 : 0)];
					addata					= new double[grid_hour_reason._Count_Col - (ncol_no_not_define > 0 ? 1 : 0)];
					ancolor					= new int[grid_hour_reason._Count_Col - (ncol_no_not_define > 0 ? 1 : 0)];
				}

				int nindex					= 0;
				string strget_count;
				double dcount_total			= 0;
				if (astrlabel.Length > 0)
				{
					for (int ncol = 1; ncol < grid_hour_reason._Count_Col; ncol++)
					{
						if (ncol_no_not_define == ncol)	continue;

						strget_count = grid_hour_reason._get_cell_text(nSelect_Row, ncol);
						if		(ck_hour_chart_reason_ok_display.Checked == true)
						{
							astrlabel[nindex]	= grid_hour_reason._get_col_header_text(0, ncol);
							nindex++;
							dcount_total		+= string.IsNullOrWhiteSpace(strget_count) == true ? 0 : double.Parse(strget_count);
						}
						else if (xCommon.Get_Reason_Code_English(grid_hour_reason._get_col_header_text(0, ncol)) != "OK")
						{
							astrlabel[nindex] = grid_hour_reason._get_col_header_text(0, ncol);
							nindex++;
							dcount_total		+= string.IsNullOrWhiteSpace(strget_count) == true ? 0 : double.Parse(strget_count);
						}
					}
				
					nindex = 0;
					for (int ncol = 1; ncol < grid_hour_reason._Count_Col; ncol++)
					{
						if (ncol_no_not_define == ncol)	continue;

						strget_count = grid_hour_reason._get_cell_text(nSelect_Row, ncol);
						if		(ck_hour_chart_reason_ok_display.Checked == true)
						{
							addata[nindex]		= string.IsNullOrWhiteSpace(strget_count) == true ? 0 : double.Parse(string.Format("{0:F" + m_config.percent_decimal.ToString() + "}", dcount_total == 0 ? 0 : double.Parse(strget_count) * 100 / dcount_total));
							ancolor[nindex]		= color.R * 0x10000 + color.G * 0x100 + color.B;
							nindex++;
						}
						else if (xCommon.Get_Reason_Code_English(grid_hour_reason._get_col_header_text(0, ncol)) != "OK")
						{
							addata[nindex]		= string.IsNullOrWhiteSpace(strget_count) == true ? 0 : double.Parse(string.Format("{0:F" + m_config.percent_decimal.ToString() + "}", dcount_total == 0 ? 0 : double.Parse(strget_count) * 100 / dcount_total));
							ancolor[nindex]		= color.R * 0x10000 + color.G * 0x100 + color.B;
							nindex++;
						}
					}
				}



				XYChart c = new XYChart(cv_hour_reason.Width - 2, cv_hour_reason.Height - 2);
				
				c.setColor(ChartDirector.Chart.TextColor, 0x333333);

				c.setPlotArea(30, 15, cv_hour_reason.Width - 40, cv_hour_reason.Height - 55, ChartDirector.Chart.Transparent, -1, ChartDirector.Chart.Transparent, 0xcccccc);

				c.addBarLayer3(addata, ancolor);
				c.xAxis().setColors(ChartDirector.Chart.Transparent);
				c.xAxis().setLabels(astrlabel);
				c.yAxis().setColors(ChartDirector.Chart.Transparent);
				c.yAxis().setLinearScale(0, 100, 10);
				c.yAxis().setTickDensity(20);

				BarLayer layer = c.addBarLayer(addata, 0x6699bb);
				layer.setAggregateLabelStyle();
				layer.setAggregateLabelFormat(m_config.graph_unit_display == true ? "{value}%" : "{value}");
				layer.setAggregateLabelStyle("Arial", xCommon.m_ngraph_value_font_size);

				cv_hour_reason.Chart	= c;
				cv_hour_reason.ImageMap = c.getHTMLImageMap("clickable", "", "title='{xLabel}:{value}%'");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Update_Hour_Chart_Reason() Fail");

				return -1;
			}

			return 1;
		}

		internal int 	Update_Hour_Chart_Reason_All()
		{
			try
			{
				if (grid_hour_reason._Count_Col < 2)	return 1;

				lb_hour_reason.Text		= string.Format("{0} [{1}]", xLanguage.Get_Text("Reason"), xLanguage.Get_Text("All"));

				int ncol_no_not_define	= Get_Col_No_Reason_Type_Not_Define(grid_hour_reason, ck_hour_chart_reason_not_define_exclude);
				int ncol_no_ok			= Get_Col_No_Reason_Type_OK(grid_hour_reason);

				string[] astrlabel;
				double[][] addata;
				if (ncol_no_ok > 0)
				{
					astrlabel			= new string[grid_hour_reason._Count_Col - (ck_hour_chart_reason_ok_display.Checked == true ? 1 : 2) - (ncol_no_not_define > 0 ? 1 : 0)];
					addata				= new double[grid_hour_reason._Count_Row - 1][];
				}
				else
				{
					astrlabel			= new string[grid_hour_reason._Count_Col - (ncol_no_not_define > 0 ? 1 : 0)];
					addata				= new double[grid_hour_reason._Count_Row - 1][];
				}

				int nindex				= 0;
				if (astrlabel.Length > 0)
				{
					for (int ncol = 1; ncol < grid_hour_reason._Count_Col; ncol++)
					{
						if (ncol_no_not_define == ncol)	continue;

						if		(ck_hour_chart_reason_ok_display.Checked == true)
						{
							astrlabel[nindex]			= grid_hour_reason._get_col_header_text(0, ncol);
							nindex++;
						}
						else if (xCommon.Get_Reason_Code_English(grid_hour_reason._get_col_header_text(0, ncol)) != "OK")
						{
							astrlabel[nindex] = grid_hour_reason._get_col_header_text(0, ncol);
							nindex++;
						}
					}

					string strget_count;
					double[] dcount_total	= new double[grid_hour_reason._Count_Row - 1];
					for (int nrow = 1; nrow < grid_hour_reason._Count_Row; nrow++)
					{
						dcount_total[nrow - 1]			= 0;
						for (int ncol = 1; ncol < grid_hour_reason._Count_Col; ncol++)
						{
							if (ncol_no_not_define == ncol)	continue;

							strget_count = grid_hour_reason._get_cell_text(nrow, ncol);
							if		(ck_hour_chart_reason_ok_display.Checked == true)
							{
								dcount_total[nrow - 1]	+= string.IsNullOrWhiteSpace(strget_count) == true ? 0 : double.Parse(strget_count);
							}
							else if (xCommon.Get_Reason_Code_English(grid_hour_reason._get_col_header_text(0, ncol)) != "OK")
							{
								dcount_total[nrow - 1]	+= string.IsNullOrWhiteSpace(strget_count) == true ? 0 : double.Parse(strget_count);
							}
						}
					}
				
					for (int nrow = 1; nrow < grid_hour_reason._Count_Row; nrow++)
					{
						nindex			= 0;
						if (ncol_no_ok > 0)	addata[nrow - 1]	= new double[grid_hour_reason._Count_Col - (ck_hour_chart_reason_ok_display.Checked == true ? 1 : 2) - (ncol_no_not_define > 0 ? 1 : 0)];
						else				addata[nrow - 1]	= new double[grid_hour_reason._Count_Col - (ncol_no_not_define > 0 ? 1 : 0)];
						for (int ncol = 1; ncol < grid_hour_reason._Count_Col; ncol++)
						{
							if (ncol_no_not_define == ncol)	continue;

							strget_count = grid_hour_reason._get_cell_text(nrow, ncol);
							if		(ck_hour_chart_reason_ok_display.Checked == true)
							{
								addata[nrow - 1][nindex]		= string.IsNullOrWhiteSpace(strget_count) == true ? 0 : double.Parse(string.Format("{0:F" + m_config.percent_decimal.ToString() + "}", dcount_total[nrow - 1] == 0 ? 0 : double.Parse(strget_count) * 100 / dcount_total[nrow - 1]));
								nindex++;
							}
							else if (xCommon.Get_Reason_Code_English(grid_hour_reason._get_col_header_text(0, ncol)) != "OK")
							{
								addata[nrow - 1][nindex]		= string.IsNullOrWhiteSpace(strget_count) == true ? 0 : double.Parse(string.Format("{0:F" + m_config.percent_decimal.ToString() + "}", dcount_total[nrow - 1] == 0 ? 0 : double.Parse(strget_count) * 100 / dcount_total[nrow - 1]));
								nindex++;
							}
						}
					}
				}



				XYChart c = new XYChart(cv_hour_reason.Width - 2, cv_hour_reason.Height - 2);

				c.setPlotArea(30, 15, cv_hour_reason.Width - 40, cv_hour_reason.Height - 55, 0xffffff, 0xf8f8f8, ChartDirector.Chart.Transparent, c.dashLineColor(0xcccccc, ChartDirector.Chart.DotLine), c.dashLineColor(0xcccccc, ChartDirector.Chart.DotLine));
				
				if (m_config.inspection_type.Count <= 9)	c.addLegend(300, -10, false, "Arial Bold", 10).setBackground(ChartDirector.Chart.Transparent);
				else										c.addLegend(30, -10, false, "Arial Bold", 8).setBackground(ChartDirector.Chart.Transparent);

				c.xAxis().setLabels(astrlabel);
				c.xAxis().setTickOffset(0.5);
				c.xAxis().setWidth(1);
				c.yAxis().setWidth(1);
				c.yAxis().setLinearScale(0, 100, 10);

				BarLayer layer = c.addBarLayer2(ChartDirector.Chart.Side);
				string strinspection_type;
				Color color;
				for (int nrow = 1; nrow < grid_hour_reason._Count_Row; nrow++)	
				{
					strinspection_type	= xCommon.Get_Inspection_Type_English(grid_hour_reason._get_row_header_text(nrow, 0));
					color				= m_tscolor.dtinspection_type_to_color[strinspection_type];		

					if (nrow + 1 >= grid_hour_reason._Count_Row)	layer.addDataSet(addata[nrow - 1], color.R * 0x10000 + color.G * 0x100 + color.B, grid_hour_reason._get_row_header_text(nrow, 0));
					else											layer.addDataSet(addata[nrow - 1], color.R * 0x10000 + color.G * 0x100 + color.B, m_config.inspection_type_short_name[nrow - 1]);
				}
				layer.setBarGap(0.2, ChartDirector.Chart.TouchBar);
				layer.setAggregateLabelStyle();
				layer.setAggregateLabelFormat(m_config.graph_unit_display == true ? "{value}%" : "{value}");
				layer.setAggregateLabelStyle("Arial", xCommon.m_ngraph_value_font_size);

				cv_hour_reason.Chart	= c;
				cv_hour_reason.ImageMap = c.getHTMLImageMap("clickable", "", "title='{dataSetName} on {xLabel}:{value}%'");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Update_Hour_Chart_Reason_All() Fail");

				return -1;
			}

			return 1;
		}
		#endregion

		#region Search - Time
		private void	grid_time_eqp__grid_event_click(object sender, SourceGrid2.PositionEventArgs e)
		{
			try
			{
				if (e.Position.Row < 1)	return;

				for (int nrow = 1; nrow < grid_time_reason._Count_Row; nrow++)
				{
					for (int ncol = 1; ncol < grid_time_reason._Count_Col; ncol++)	grid_time_reason._set_cell_text(nrow, ncol, "");
				}

				Update_Time_Grid_Reason(grid_time_eqp._get_cell_text(e.Position.Row, 0), "");
				
				if (ck_time_chart_reason_all_display.Checked == true)	Update_Time_Chart_Reason_All();
				else													Update_Time_Chart_Reason(grid_time_reason._Count_Row - 1);

				grid_time_reason._grid_active(grid_time_reason._Count_Row - 1, 1);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.grid_time_eqp__grid_event_click() Fail");
			}
		}

		private void	grid_time_reason__grid_event_click(object sender, SourceGrid2.PositionEventArgs e)
		{
			try
			{
				if (e.Position.Row < 1 ||
					e.Position.Column < 1)	return;

				if (ck_time_chart_reason_all_display.Checked == true)	Update_Time_Chart_Reason_All();
				else													Update_Time_Chart_Reason(e.Position.Row);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.grid_time_reason__grid_event_click() Fail");
			}
		}

		private void	grid_time_reason__grid_event_double_click(object sender, SourceGrid2.PositionEventArgs e)
		{
			try
			{
				if (e.Position.Row < 1				||
					e.Position.Column < 1			||
					grid_time_eqp._row_active() < 1	||
					m_popup_progress.Visible == true)	return;

				if (grid_time_reason._Count_Row > (e.Position.Row + 1))
				{
					if (m_config.image_show[e.Position.Row - 1] != true)	return;
				}

				grid_time_reason.Enabled = false;
				
				Task.Run(() => Task_Time_Image_Show(e.Position));
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.grid_time_reason__grid_event_double_click() Fail");
			}
		}



		private void	btn_time_data_search_Click(object sender, EventArgs e)
		{
			try
			{
				m_xtime._Set_Start();

				m_lttime_key_sort.Clear();
				m_dttime_eqp_no_to_table.Clear();
				m_dttime_reason_type_to_col_no.Clear();
				m_dttime_insepction_type_to_reason_type.Clear();
				m_dttime_result_reason_type_count.Clear();
				m_dttime_result_reason_final_count.Clear();

				grid_time_eqp._Count_Row		= 1;
				grid_time_reason._Count_Col		= 1;

				XYChart chart_initialize		= new XYChart(cv_time_eqp.Width - 2, cv_time_eqp.Height - 2);
				cv_time_eqp.Chart				= chart_initialize;
				
				chart_initialize				= new XYChart(cv_time_reason.Width - 2, cv_time_reason.Height - 2);
				cv_time_reason.Chart			= chart_initialize;
				lb_time_reason.Text				= string.Format("{0} [???]", xLanguage.Get_Text("Reason"));



				m_dttime_start					= dt_time_start.Value;
				m_dttime_end					= dt_time_end.Value;

				int nrow;
				string streqp_name;
				JSON_EQP_INFO json;
				int nstart	= int.Parse(dt_time_start.Value.AddDays(-1).ToString("yyyyMMdd"));
				int nend	= int.Parse(dt_time_end.Value.AddDays(1).ToString("yyyyMMdd"));
				for (nrow = 1; nrow < grid_eqp_no._Count_Row; nrow++)
				{
					if (grid_eqp_no._get_checkbox_checked(nrow, 0) == true &&
						grid_eqp_no._get_checkbox_color_fore(nrow, 0) == Color.Blue)
					{
						streqp_name								= grid_eqp_no._get_checkbox_text(nrow, 0);
						json									= m_dteqp_no_to_info[streqp_name];
						m_dttime_eqp_no_to_table[streqp_name]	= m_xdb._Get_Table_List(json.db_ip, json.db_port, json.db_name, json.db_user, json.db_password, m_config.table_main_delete_text, nstart, nend);
					}
				}

				m_strtime_search_lotid		= txt_time_lotid.Text.Trim().ToUpper();
				m_strtime_search_recipe		= cb_time_recipe.SelectedItem.ToString().ToUpper();

				if (m_dttime_eqp_no_to_table.Count > 0)
				{
					btn_time_data_search.Enabled = false;

					int ncount_max = m_dttime_eqp_no_to_table.Count * (m_config.inspection_type.Count + 1);
					m_popup_progress._Show(0, ncount_max);

					m_lttask_start.Clear();
					foreach (KeyValuePair<string, List<string>> key_value in m_dttime_eqp_no_to_table)
					{
						m_lttask_start.Add(Task.Run(()=>Task_Time_Start(key_value.Key, key_value.Value)));
					}

					Task.Run(()=>Task_Time_End(m_lttask_start));
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.btn_time_data_search_Click() Fail");
			}
		}

		private void	btn_time_export_Click(object sender, EventArgs e)
		{
			try
			{
				m_xtime._Set_Start();

				if (grid_time_reason._Count_Row > 1)
				{
					if (rdo_time_export_excel.Checked == true)
					{
						btn_time_export.Enabled = false;
				
						Task.Run(() => Task_Time_Excel_Export());
					}
					else
					{
						StringBuilder sb = new StringBuilder();
						sb.AppendFormat("{0} {1},{2},{3}~{4},{5},{6},{7},{8}", 
										xLanguage.Get_Text("Searching"), xLanguage.Get_Text("Condition"),
										xLanguage.Get_Text("Date"), m_dttime_start.ToString("yyyy-MM-dd HH:mm:ss"), m_dttime_end.ToString("yyyy-MM-dd HH:mm:ss"), 
										xLanguage.Get_Text("LOT_ID"), m_strtime_search_lotid, xLanguage.Get_Text("RECIPE"), m_strtime_search_recipe);	
						sb.AppendLine();	
						


						sb.AppendLine();
						for (int nrow = 0; nrow < grid_time_eqp._Count_Row; nrow++)
						{
							for (int ncol = 0; ncol < grid_time_eqp._Count_Col; ncol++)	sb.AppendFormat("{0},", grid_time_eqp._get_text(nrow, ncol));	
							sb.AppendLine();
						}



						sb.AppendLine();
						sb.AppendFormat("{0},{1},{2},{3},{4},{5},", xLanguage.Get_Text("EQP_No"), xLanguage.Get_Text("Date"), xLanguage.Get_Text("Input"), xLanguage.Get_Text("OK"), xLanguage.Get_Text("NG"), xLanguage.Get_Text("Yield"));
						sb.AppendLine();
						
						int nsum;
						tsREASON_COUNT tsvalue;
						foreach (tsRESULT_KEY tskey in m_lttime_key_sort)
						{
							tsvalue = m_dttime_result_reason_final_count[tskey];
							nsum	= tsvalue.nok + tsvalue.nng;

							if (nsum == 0)	sb.AppendFormat("{0},{1},{2},{3},{4},0,", 
															tskey.streqp_no, tskey.strsub_data, nsum, tsvalue.nok, tsvalue.nng);
							else			sb.AppendFormat("{0},{1},{2},{3},{4},{5:F" + m_config.percent_decimal.ToString() + "},", 
															tskey.streqp_no, tskey.strsub_data, nsum, tsvalue.nok, tsvalue.nng, (((double)tsvalue.nok * 100) / (double)nsum));
							sb.AppendLine();
						}



						sb.AppendLine();
						sb.AppendFormat("{0},{1},{2},", xLanguage.Get_Text("EQP_No"), xLanguage.Get_Text("Date"), xLanguage.Get_Text("Type"));
						for (int ncol = 1; ncol < grid_time_reason._Count_Col; ncol++)	sb.AppendFormat("{0},", grid_time_reason._get_col_header_text(0, ncol));
						sb.AppendLine();

						foreach (tsRESULT_KEY tskey in m_lttime_key_sort)
						{
							foreach (KeyValuePair<string, Dictionary<string, int>> key_value_main in m_dttime_result_reason_type_count[tskey])
							{
								sb.AppendFormat("{0},{1},{2},", tskey.streqp_no, tskey.strsub_data, xCommon.Get_Inspection_Type(key_value_main.Key.ToString()));

								foreach (KeyValuePair<string, int> key_value_sub in m_dttime_reason_type_to_col_no)
								{
									if (key_value_main.Value.ContainsKey(key_value_sub.Key) == true)	sb.AppendFormat("{0},", key_value_main.Value[key_value_sub.Key]);
									else																sb.Append("0,");
								}
								 sb.AppendLine();
							}
						}
						


						List<string> ltdrive	= m_xpath._Get_Drive();
						string strpath_file		= string.Format("{0}:\\Time_{1}.csv", ltdrive[ltdrive.Count - 1], DateTime.Now.ToString("yyyyMMdd_HHmmss"));
						using (StreamWriter sw = new StreamWriter(strpath_file, false, Encoding.Default))
						{
							sw.Write(sb.ToString());
						}
						
						xUtility_Ex_Msg_Box._Information(this, string.Format("'CSV EXPORT' Success!!!\nFile Path : {0}", strpath_file));
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.btn_time_export_Click() Fail");
			}
		}



		private void	ck_time_chart_reason_ok_display_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				if (ck_time_chart_reason_all_display.Checked == true)
				{
					Update_Time_Chart_Reason_All();
				}
				else
				{
					int nrow = grid_time_reason._row_active();
					if (nrow > 0)	Update_Time_Chart_Reason(nrow);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.ck_time_chart_reason_ok_display_CheckedChanged() Fail");
			}
		}



		public void		Task_Time_Start(string strSeq_No, List<string> ltTable)
		{
			try
			{
				Dictionary<string, int> dtreason_count																= new Dictionary<string, int>();
				Dictionary<string, Dictionary<string, int>> dtresult												= new Dictionary<string, Dictionary<string, int>>();
				JSON_EQP_INFO json																					= m_dteqp_no_to_info[strSeq_No];
				Dictionary<string, Dictionary<string, int>> dtinspection_type_to_reason_count	= new Dictionary<string, Dictionary<string, int>>();
				foreach (string strinspection_type in m_config.inspection_type)
				{
					Dictionary<string, int> dtreason_type_count				= m_xdb._Get_Time_Reason_Count(json.db_ip, json.db_port, json.db_name, json.db_user, json.db_password, 
																										   ltTable, m_dttime_start, m_dttime_end, m_dtinspection_type_to_field_reason[strinspection_type], json.db_query_add, m_strtime_search_lotid, m_strtime_search_recipe == "ALL" ? "" : m_strtime_search_recipe);
					dtinspection_type_to_reason_count[strinspection_type]	= dtreason_type_count;
				
					lock (m_lock)
					{
						List<string> ltreason_type;
						if (m_dttime_insepction_type_to_reason_type.ContainsKey(strinspection_type) == true)	ltreason_type = m_dttime_insepction_type_to_reason_type[strinspection_type];
						else																					ltreason_type = new List<string>();
						ltreason_type.AddRange(dtreason_type_count.Keys.ToList());
						m_dttime_insepction_type_to_reason_type[strinspection_type] = ltreason_type;
					}
					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data(string.Format("{0} ==> {1}[{2}]     {3}[{4}]", xLanguage.Get_Text("Searching"), xLanguage.Get_Text("EQP_No"), strSeq_No, xLanguage.Get_Text("INSPECTION_TYPE"), xCommon.Get_Inspection_Type(strinspection_type)));	 }));
					if (m_popup_progress._Check_Cancel() > 0)	return;
				}

				tsRESULT_KEY tsresult_key						= new tsRESULT_KEY();
				tsresult_key.streqp_no							= strSeq_No;
				tsresult_key.strsub_data						= "";
				lock (m_lock)
				{
					m_dttime_result_reason_type_count[tsresult_key]	= dtinspection_type_to_reason_count;
				}
				


				Dictionary<string, int> dtreason_final_count	= m_xdb._Get_Time_Reason_Count(json.db_ip, json.db_port, json.db_name, json.db_user, json.db_password, 
																							   ltTable, m_dttime_start, m_dttime_end, m_config.field_name_reason_final, json.db_query_add, m_strtime_search_lotid, m_strtime_search_recipe == "ALL" ? "" : m_strtime_search_recipe);
				tsREASON_COUNT tsreason_final_count				= new tsREASON_COUNT();
				tsreason_final_count.nok						= 0;
				tsreason_final_count.nng						= 0;
				foreach (KeyValuePair<string, int> key_value_reason_final in dtreason_final_count)
				{
					if (key_value_reason_final.Key.Equals("OK", StringComparison.CurrentCultureIgnoreCase) == true)	tsreason_final_count.nok += key_value_reason_final.Value;
					else																							tsreason_final_count.nng += key_value_reason_final.Value;
				}
				lock (m_lock)
				{
					m_dttime_result_reason_final_count[tsresult_key]	= tsreason_final_count;
				}
				
				lock (m_lock)
				{
					foreach (string strinspection_type in m_config.inspection_type)
					{
						m_dttime_insepction_type_to_reason_type[strinspection_type] = m_dttime_insepction_type_to_reason_type[strinspection_type].Distinct().ToList();
					}
				}
				this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data(string.Format("{0} ==> {1}[{2}]", xLanguage.Get_Text("Searching"), xLanguage.Get_Text("EQP_No"), strSeq_No));	 }));
				if (m_popup_progress._Check_Cancel() > 0)	return;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Task_Time_Start() Fail");
			}
		}

		public void		Task_Time_End(List<Task> ltTask)
		{
			bool bthread_all_stop = true;

			try
			{
				while (true)
				{
					Thread.Sleep(100);

					bthread_all_stop = true;
					foreach (Task tk in ltTask)
					{
						if (tk.IsCompleted != true)
						{
							bthread_all_stop = false;

							break;
						}
					}

					if (bthread_all_stop == true)	break;
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Task_Time_End() Fail");
			}
			finally
			{
				if (m_popup_progress._Check_Cancel() < 0)
				{
					List<string> ltdata;
					Dictionary<string, List<string>> dtsort = new Dictionary<string, List<string>>();
					foreach (KeyValuePair<tsRESULT_KEY, tsREASON_COUNT> key_value in m_dttime_result_reason_final_count)
					{
						if (dtsort.ContainsKey(key_value.Key.streqp_no) == true)	ltdata = dtsort[key_value.Key.streqp_no];
						else														ltdata = new List<string>();
						ltdata.Add(key_value.Key.strsub_data);

						dtsort[key_value.Key.streqp_no] = ltdata;
					}

					var vsort = dtsort.OrderBy(x => x.Key);
					foreach (KeyValuePair<string, List<string>> key_value in vsort)
					{
						foreach (string strdata in key_value.Value)
						{
							tsRESULT_KEY tskey		= new tsRESULT_KEY();
							tskey.streqp_no			= key_value.Key;
							tskey.strsub_data	= strdata;

							m_lttime_key_sort.Add(tskey);
						}
					}

					this.Invoke(new MethodInvoker(delegate {	
						if (m_lttime_key_sort.Count > 0)
						{
							Update_Time_Grid_EQP_No();
							Update_Time_Chart_EQP_No();
						}

						btn_time_data_search.Enabled = true;
						
						if (m_config.tact_show == true)	MessageBox.Show(this, m_xtime._Get_Progress_Time().ToString());
					}));
				}
			}
		}

		public void		Task_Time_Excel_Export()
		{
			xDocument_Excel xdoc = new xDocument_Excel();
				
			try
			{
				int nmax_count = 1 + grid_time_eqp._Count_Row + 1 + 1;
				foreach (KeyValuePair<tsRESULT_KEY, Dictionary<string, Dictionary<string, int>>> key_value in m_dttime_result_reason_type_count)	nmax_count += key_value.Value.Count;
				this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Show(0, nmax_count);	}));



				xdoc._Set_Start("Time");

				int nrow_excel = 1;
				xdoc._Cell_Text(nrow_excel, 1, string.Format("{0} {1}", xLanguage.Get_Text("Searching"), xLanguage.Get_Text("Condition")));
				xdoc._Cell_Text(nrow_excel, 2, xLanguage.Get_Text("Date"), XlLineStyle.xlContinuous, XlBorderWeight.xlThin);
				xdoc._Cell_Text(nrow_excel, 3, string.Format("{0}~{1}", m_dttime_start.ToString("yyyy-MM-dd HH:mm:ss"), m_dttime_end.ToString("yyyy-MM-dd HH:mm:ss")));
				xdoc._Cell_Text(nrow_excel, 4, xLanguage.Get_Text("LOT_ID"));
				xdoc._Cell_Text(nrow_excel, 5, m_strtime_search_lotid);
				xdoc._Cell_Text(nrow_excel, 6, xLanguage.Get_Text("RECIPE"));
				xdoc._Cell_Text(nrow_excel, 7, m_strtime_search_recipe);
				nrow_excel++;
				this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));
				if (m_popup_progress._Check_Cancel() > 0)	return;
										


				nrow_excel++;
				for (int nrow = 0; nrow < grid_time_eqp._Count_Row; nrow++)
				{
					for (int ncol = 0; ncol < grid_time_eqp._Count_Col; ncol++)	xdoc._Cell_Text(nrow_excel, ncol + 1, grid_time_eqp._get_text(nrow, ncol));
					nrow_excel++;
					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));
					if (m_popup_progress._Check_Cancel() > 0)	return;
				}



				nrow_excel++;
				xdoc._Cell_Text(nrow_excel, 1, xLanguage.Get_Text("EQP_No"));
				xdoc._Cell_Text(nrow_excel, 2, xLanguage.Get_Text("Type"));
				for (int ncol = 1; ncol < grid_time_reason._Count_Col; ncol++)	xdoc._Cell_Text(nrow_excel, ncol + 2, grid_time_reason._get_col_header_text(0, ncol));	
				nrow_excel++;
				this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));
				if (m_popup_progress._Check_Cancel() > 0)	return;

				int nloop = 0;
				foreach (tsRESULT_KEY tskey in m_lttime_key_sort)
				{
					foreach (KeyValuePair<string, Dictionary<string, int>> key_value_main in m_dttime_result_reason_type_count[tskey])
					{
						xdoc._Cell_Text(nrow_excel, 1, tskey.streqp_no);
						xdoc._Cell_Text(nrow_excel, 2, xCommon.Get_Inspection_Type(key_value_main.Key.ToString()));

						nloop = 2;
						foreach (KeyValuePair<string, int> key_value_sub in m_dttime_reason_type_to_col_no)
						{
							nloop++;
							if (key_value_main.Value.ContainsKey(key_value_sub.Key) == true)	xdoc._Cell_Text(nrow_excel, nloop, key_value_main.Value[key_value_sub.Key].ToString());
							else																xdoc._Cell_Text(nrow_excel, nloop, "0");
						}
						
						nrow_excel++;
						this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));
						if (m_popup_progress._Check_Cancel() > 0)	return;
					}
				}



				List<string> ltdrive	= m_xpath._Get_Drive();
				string strpath_image	= string.Format("{0}:\\image_eqp.jpg", ltdrive[ltdrive.Count - 1]);
				Bitmap bitmap			= new Bitmap(cv_time_eqp.Image);
				bitmap					= bitmap.Clone(new System.Drawing.Rectangle(0, 0, bitmap.Width, bitmap.Height - 10), System.Drawing.Imaging.PixelFormat.DontCare);
				bitmap.Save(strpath_image);

				xdoc._Image_Add(strpath_image, 3, 8, bitmap.Width, bitmap.Height);
					
				m_xpath._Delete_File(strpath_image);
				this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));
				if (m_popup_progress._Check_Cancel() > 0)	return;



				string strpath_file		= string.Format("{0}:\\Time_{1}.xlsx", ltdrive[ltdrive.Count - 1], DateTime.Now.ToString("yyyyMMdd_HHmmss"));
				xdoc._Save(strpath_file);
				
				xUtility_Ex_Msg_Box._Information(this, string.Format("{0}\n{1} : {2}", xLanguage.Get_Text("Excel_Export_Success"), xLanguage.Get_Text("File_Path"), strpath_file));
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Task_Time_Excel_Export() Fail");
			}
			finally
			{
				xdoc._Set_End();

				this.Invoke(new MethodInvoker(delegate {	
					btn_time_export.Enabled = true;	 

					if (m_config.tact_show == true)	MessageBox.Show(this, m_xtime._Get_Progress_Time().ToString());
				}));
			}
		}

		private void	Task_Time_Image_Show(SourceGrid2.Position Grid_Pos)
		{
			try
			{
				string strreason_count			= grid_time_reason._get_cell_text(Grid_Pos.Row, Grid_Pos.Column);
				if (string.IsNullOrWhiteSpace(strreason_count) == true ||
					int.Parse(strreason_count) < 1)		return;		

				string strsearch_reason_code	= xCommon.Get_Reason_Code_English(grid_time_reason._get_col_header_text(0, Grid_Pos.Column));
				//if (strsearch_reason_code.Equals("OK", StringComparison.CurrentCultureIgnoreCase) == true)			return;
				if (strsearch_reason_code.Equals("NOT DEFINE", StringComparison.CurrentCultureIgnoreCase) == true ||
					strsearch_reason_code.Equals("2DCODE", StringComparison.CurrentCultureIgnoreCase) == true)
				{
					if (grid_time_reason._Count_Row > (Grid_Pos.Row + 1))
					{
						this.Invoke(new MethodInvoker(delegate
						{
							MessageBox.Show(this, xLanguage.Get_Text("Search_In_Total"), MessageBoxIcon.Information.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Information);
						}));

						return;
					}

					if (strsearch_reason_code.Equals("2DCODE", StringComparison.CurrentCultureIgnoreCase) != true)	strsearch_reason_code = "";
				}

				string streqp_no				= grid_time_eqp._get_cell_text(grid_time_eqp._row_active(), 0);
				DateTime dt_search_start		= m_dttime_start;
				DateTime dt_search_end			= m_dttime_end;
				List<string> lttable			= m_dttime_eqp_no_to_table[streqp_no];
				List<string> ltsearch_table		= new List<string>();
				string strsearch_table			= Get_Main_Table_Name(dt_search_start.AddDays(-1));
				if (lttable.Contains(strsearch_table) == true)	ltsearch_table.Add(strsearch_table);
				strsearch_table					= Get_Main_Table_Name(dt_search_start);
				if (lttable.Contains(strsearch_table) == true)	ltsearch_table.Add(strsearch_table);
				strsearch_table					= Get_Main_Table_Name(dt_search_end);
				if (lttable.Contains(strsearch_table) == true)	ltsearch_table.Add(strsearch_table);
				strsearch_table					= Get_Main_Table_Name(dt_search_end.AddDays(1));
				if (lttable.Contains(strsearch_table) == true)	ltsearch_table.Add(strsearch_table);
				ltsearch_table					= ltsearch_table.Distinct().ToList();
			
				JSON_EQP_INFO json				= m_dteqp_no_to_info[streqp_no];
				
				List<List<string>> ltdata			= new List<List<string>>();
				List<List<string>> ltdata_numerical	= new List<List<string>>();
				List<string> ltsearch_field			= new List<string>();
				List<string> ltinspection_type		= new List<string>();
				if (Grid_Pos.Row < (grid_time_reason._Count_Row - 1))
				{
					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Show(0, 2);	}));
					
					ltsearch_field.Add(m_config.field_name_reason[Grid_Pos.Row - 1]);
					ltinspection_type.Add(m_config.inspection_type[Grid_Pos.Row - 1]);

					List<string> ltget_field_name_single = new List<string>();
					foreach (string strsingle in m_ltimage_get_field_name_single)	ltget_field_name_single.Add(strsingle);
					ltget_field_name_single.Add(m_config.field_name_detail_reason[m_dtkey_to_index[ltinspection_type[0]]]);

					ltdata = m_xdb._Get_Time_Reason_Data(json.db_ip, json.db_port, json.db_name, json.db_user, json.db_password,
														 ltget_field_name_single, m_config.field_name_numerical_value, ltsearch_table, m_dttime_start, m_dttime_end, ltsearch_field, strsearch_reason_code,
														 json.db_query_add, m_strtime_search_lotid, m_strtime_search_recipe == "ALL" ? "" : m_strtime_search_recipe, out ltdata_numerical);
					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));

					this.Invoke(new MethodInvoker(delegate {	m_popup_reason_single._Show(ltdata, ltdata_numerical, streqp_no, ltinspection_type[0], strsearch_reason_code, json);	}));
					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));
				}
				else
				{
					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Show(0, grid_time_reason._Count_Row - 2 + 2);	}));

					for (int nrow = 1; nrow < (grid_time_reason._Count_Row - 1); nrow++)
					{
						this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));

						strreason_count			= grid_time_reason._get_cell_text(nrow, Grid_Pos.Column);
						if (string.IsNullOrWhiteSpace(strreason_count) == true ||
							int.Parse(strreason_count) < 1)		continue;	

						ltsearch_field.Add(m_config.field_name_reason[nrow - 1]);
						ltinspection_type.Add(m_config.inspection_type[nrow - 1]);
					}

					ltdata = m_xdb._Get_Time_Reason_Data(json.db_ip, json.db_port, json.db_name, json.db_user, json.db_password,
														 m_ltimage_get_field_name_multi, m_config.field_name_numerical_value, ltsearch_table, m_dttime_start, m_dttime_end, ltsearch_field, 
														 strsearch_reason_code, json.db_query_add, m_strtime_search_lotid, m_strtime_search_recipe == "ALL" ? "" : m_strtime_search_recipe, out ltdata_numerical);
					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));

					this.Invoke(new MethodInvoker(delegate {	m_popup_reason_multi._Show(ltdata, ltdata_numerical, streqp_no, strsearch_reason_code, json);	}));	
					this.Invoke(new MethodInvoker(delegate {	m_popup_progress._Update_Data("");	}));
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Task_Time_Image_Show() Fail");
			}
			finally
			{
				this.Invoke(new MethodInvoker(delegate {	m_popup_progress.Visible = false;	grid_time_reason.Enabled = true;	 }));
			}
		}



		private	int 	Update_Time_Grid_EQP_No()
		{
			try
			{
				grid_time_eqp._grid_redraw(false);

				tsREASON_COUNT tsreason_final_count;
				Dictionary<string, tsREASON_COUNT> dtresult = new Dictionary<string, tsREASON_COUNT>();
				foreach (KeyValuePair<tsRESULT_KEY, tsREASON_COUNT> key_value in m_dttime_result_reason_final_count)	
				{
					if (dtresult.ContainsKey(key_value.Key.streqp_no) == true)	tsreason_final_count = dtresult[key_value.Key.streqp_no];
					else														tsreason_final_count = new tsREASON_COUNT();

					tsreason_final_count.nok += key_value.Value.nok;
					tsreason_final_count.nng += key_value.Value.nng;

					dtresult[key_value.Key.streqp_no] = tsreason_final_count;
				}

				var drresult_sort = dtresult.OrderBy(x => x.Key);

				grid_time_eqp._Count_Row = dtresult.Count + 1;

				List<int> ltrow_pos_min = new List<int>();
				List<int> ltrow_pos_max = new List<int>();
				int nrow = 0, nsum;
				double dpercent, dmax = double.MinValue, dmin = double.MaxValue;
				foreach (KeyValuePair<string, tsREASON_COUNT> key_value in drresult_sort)
				{
					nrow++;
					nsum		= key_value.Value.nok + key_value.Value.nng;
					
					grid_time_eqp._set_cell_text(nrow, 0, key_value.Key);
					grid_time_eqp._set_cell_text(nrow, 1, nsum.ToString());
					grid_time_eqp._set_cell_text(nrow, 2, key_value.Value.nok.ToString());
					grid_time_eqp._set_cell_text(nrow, 3, key_value.Value.nng.ToString());

					dpercent	= nsum == 0 ? 0 : (((double)key_value.Value.nok * 100) / (double)nsum);
					grid_time_eqp._set_cell_text(nrow, 4, nsum == 0 ? "0" : string.Format("{0:F" + m_config.percent_decimal.ToString() + "}", dpercent));

					if (dpercent > 0)
					{
						if (dmin >= dpercent)
						{
							if (ltrow_pos_min.Count != 0 &&
								dmin != dpercent)	ltrow_pos_min.Clear();
							ltrow_pos_min.Add(nrow);

							dmin = dpercent;
						}

						if (dmax <= dpercent)	
						{
							if (ltrow_pos_max.Count != 0 &&
								dmax != dpercent)	ltrow_pos_max.Clear();
							ltrow_pos_max.Add(nrow);

							dmax = dpercent;
						}
					}
				}

				if (dmin != dmax)
				{
					foreach (int npos_min in ltrow_pos_min) grid_time_eqp._set_cell_color_fore(npos_min, 4, m_color_grid_min);
					foreach (int npos_max in ltrow_pos_max) grid_time_eqp._set_cell_color_fore(npos_max, 4, m_color_grid_max);
				}

				grid_time_eqp._grid_redraw(true);



				grid_time_reason._grid_redraw(false);

				grid_time_reason._Count_Col = 1;

				List<string> ltreason_type	= new List<string>();
				foreach (KeyValuePair<string, List<string>> key_value in m_dttime_insepction_type_to_reason_type)
				{
					ltreason_type.AddRange(key_value.Value);
				}
				ltreason_type = ltreason_type.Distinct().ToList();
				ltreason_type.Sort();

				foreach (string strreason in ltreason_type)
				{
					if (strreason.Equals("OK", StringComparison.CurrentCultureIgnoreCase) == true)	
					{
						grid_time_reason._Count_Col += 1;

						grid_time_reason._make_col_header(0, grid_time_reason._Count_Col - 1, xCommon.Get_Reason_Code(strreason), false, m_color_grid_col_header_back, m_color_grid_col_header_fore, ContentAlignment.MiddleCenter, m_font_grid_col_header);
						grid_time_reason._col_width(grid_time_reason._Count_Col - 1, m_config.grid_reason_col_width_max);

						m_dttime_reason_type_to_col_no[strreason] = grid_time_reason._Count_Col - 1;

						break;
					}
				}

				foreach (string strreason in ltreason_type)
				{
					if (strreason.Equals("OK", StringComparison.CurrentCultureIgnoreCase) != true)	
					{
						grid_time_reason._Count_Col += 1;

						grid_time_reason._make_col_header(0, grid_time_reason._Count_Col - 1, xCommon.Get_Reason_Code(strreason), false, m_color_grid_col_header_back, m_color_grid_col_header_fore, ContentAlignment.MiddleCenter, m_font_grid_col_header);
						grid_time_reason._col_width(grid_time_reason._Count_Col - 1, m_config.grid_reason_col_width_max);

						m_dttime_reason_type_to_col_no[strreason] = grid_time_reason._Count_Col - 1;
					}
				}

				grid_time_reason._grid_redraw(true);
			}
			catch (Exception ex)
			{
				grid_time_eqp._grid_redraw(true);
				grid_time_reason._grid_redraw(true);

				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Update_Time_Grid_EQP_No() Fail");

				return -1;
			}

			return 1;
		}

		private	int 	Update_Time_Grid_Reason(string strEQP_No, string strTime)
		{
			try
			{
				grid_time_reason._grid_redraw(false);

				int nrow = 0, ncol;
				if (string.IsNullOrWhiteSpace(strTime) == true)
				{
					Dictionary<string, int> dtreason_type_to_count;
					Dictionary<string, Dictionary<string, int>> dtresult_eqp_reason_count = new Dictionary<string, Dictionary<string, int>>();
					foreach (tsRESULT_KEY tskey in m_lttime_key_sort)
					{
						if (tskey.streqp_no != strEQP_No)	continue;

						foreach (KeyValuePair<string, Dictionary<string, int>> key_value_main in m_dttime_result_reason_type_count[tskey])
						{
							if (dtresult_eqp_reason_count.ContainsKey(key_value_main.Key) == true)	dtreason_type_to_count = dtresult_eqp_reason_count[key_value_main.Key];
							else																	dtreason_type_to_count = new Dictionary<string, int>();

							foreach (KeyValuePair<string, int> key_value_sub in key_value_main.Value)
							{
								if (dtreason_type_to_count.ContainsKey(key_value_sub.Key) == true)	dtreason_type_to_count[key_value_sub.Key] += key_value_sub.Value;
								else																dtreason_type_to_count[key_value_sub.Key] = key_value_sub.Value;
							}

							dtresult_eqp_reason_count[key_value_main.Key] = dtreason_type_to_count;
						}
					}

					foreach (KeyValuePair<string, Dictionary<string, int>> key_value_main in dtresult_eqp_reason_count)
					{
						nrow = m_dtkey_to_index[key_value_main.Key] + 1;

						foreach (KeyValuePair<string, int> key_value_sub in key_value_main.Value)
						{
							grid_time_reason._set_cell_text(nrow, m_dttime_reason_type_to_col_no[key_value_sub.Key], key_value_sub.Value.ToString());
						}
					}
				}
				else
				{
					foreach (tsRESULT_KEY tskey in m_lttime_key_sort)
					{
						if (tskey.streqp_no != strEQP_No ||
							tskey.strsub_data != strTime)	continue;

						foreach (KeyValuePair<string, Dictionary<string, int>> key_value_main in m_dttime_result_reason_type_count[tskey])
						{
							nrow = m_dtkey_to_index[key_value_main.Key] + 1;

							foreach (KeyValuePair<string, int> key_value_sub in key_value_main.Value)
							{
								grid_time_reason._set_cell_text(nrow, m_dttime_reason_type_to_col_no[key_value_sub.Key], key_value_sub.Value.ToString());
							}
						}

						break;
					}
				}

				int nsum;
				string strcount;
				for (ncol = 1; ncol < grid_time_reason._Count_Col; ncol++)
				{
					nsum = 0;

					for (nrow = 1; nrow < (grid_time_reason._Count_Row - 1); nrow++)
					{
						strcount = grid_time_reason._get_cell_text(nrow, ncol);
						
						nsum += string.IsNullOrWhiteSpace(strcount) == true ? 0 : int.Parse(strcount);
					}

					grid_time_reason._set_cell_text(grid_time_reason._Count_Row - 1, ncol, nsum.ToString());
					grid_time_reason._set_cell_font(grid_time_reason._Count_Row - 1, ncol, m_font_grid_col_header);
				}

				grid_time_reason._grid_redraw(true);
			}
			catch (Exception ex)
			{
				grid_time_reason._grid_redraw(true);

				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Update_Time_Grid_Reason({0}, {1}) Fail", strEQP_No, strTime);

				return -1;
			}

			return 1;
		}



		private int 	Update_Time_Chart_EQP_No()
		{
			try
			{
				if (grid_time_eqp._Count_Row < 2)	return 1;

				string[] astrlabel	= new string[grid_time_eqp._Count_Row - 1];
				double[] addata		= new double[grid_time_eqp._Count_Row - 1];
				int[] ancolor		= new int[grid_time_eqp._Count_Row - 1];
				string streqp_no	= "";
				Color color;
				for (int nrow = 1; nrow < grid_time_eqp._Count_Row; nrow++)
				{
					streqp_no			= grid_time_eqp._get_cell_text(nrow, 0);
					color				= m_tscolor.dteqp_no_to_color[streqp_no];
					astrlabel[nrow - 1]	= streqp_no;
					addata[nrow - 1]	= double.Parse(grid_time_eqp._get_cell_text(nrow, 4));
					ancolor[nrow - 1]	= color.R * 0x10000 + color.G * 0x100 + color.B;
				}



				XYChart c = new XYChart(cv_time_eqp.Width - 2, cv_time_eqp.Height - 2);
				
				c.setColor(ChartDirector.Chart.TextColor, 0x333333);

				c.setPlotArea(30, 15, cv_time_eqp.Width - 40, cv_time_eqp.Height - 55, ChartDirector.Chart.Transparent, -1, ChartDirector.Chart.Transparent, 0xcccccc);

				c.addBarLayer3(addata, ancolor);
				c.xAxis().setColors(ChartDirector.Chart.Transparent);
				c.xAxis().setLabels(astrlabel);
				c.yAxis().setColors(ChartDirector.Chart.Transparent);
				c.yAxis().setLinearScale(0, 100, 10);
				c.yAxis().setTickDensity(20);

				BarLayer layer = c.addBarLayer(addata, 0x6699bb);
				layer.setAggregateLabelStyle();
				layer.setAggregateLabelFormat(m_config.graph_unit_display == true ? "{value}%" : "{value}");
				layer.setAggregateLabelStyle("Arial", xCommon.m_ngraph_value_font_size);

				cv_time_eqp.Chart		= c;
				cv_time_eqp.ImageMap	= c.getHTMLImageMap("clickable", "", "title='{xLabel}:{value}%'");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Update_Time_Chart_EQP_No() Fail");

				return -1;
			}

			return 1;
		}

		internal int 	Update_Time_Chart_Reason(int nSelect_Row)
		{
			try
			{
				if (grid_time_reason._Count_Col < 2)	return 1;

				string strinspection_type	= xCommon.Get_Inspection_Type_English(grid_time_reason._get_row_header_text(nSelect_Row, 0));
				Color color					= Color.Black;
				if (m_tscolor.dtinspection_type_to_color.ContainsKey(strinspection_type) == true)	color = m_tscolor.dtinspection_type_to_color[strinspection_type];
				lb_time_reason.Text			= string.Format("{0} [{1}]", xLanguage.Get_Text("Reason"), xCommon.Get_Inspection_Type(strinspection_type));

				int ncol_no_not_define		= Get_Col_No_Reason_Type_Not_Define(grid_time_reason, ck_time_chart_reason_not_define_exclude);
				int ncol_no_ok				= Get_Col_No_Reason_Type_OK(grid_time_reason);

				string[] astrlabel;
				double[] addata;
				int[] ancolor;
				if (ncol_no_ok > 0)	
				{
					astrlabel				= new string[grid_time_reason._Count_Col - (ck_time_chart_reason_ok_display.Checked == true ? 1 : 2) - (ncol_no_not_define > 0 ? 1 : 0)];
					addata					= new double[grid_time_reason._Count_Col - (ck_time_chart_reason_ok_display.Checked == true ? 1 : 2) - (ncol_no_not_define > 0 ? 1 : 0)];
					ancolor					= new int[grid_time_reason._Count_Col - (ck_time_chart_reason_ok_display.Checked == true ? 1 : 2) - (ncol_no_not_define > 0 ? 1 : 0)];
				}
				else				
				{
					astrlabel				= new string[grid_time_reason._Count_Col - (ncol_no_not_define > 0 ? 1 : 0)];
					addata					= new double[grid_time_reason._Count_Col - (ncol_no_not_define > 0 ? 1 : 0)];
					ancolor					= new int[grid_time_reason._Count_Col - (ncol_no_not_define > 0 ? 1 : 0)];
				}

				int nindex					= 0;
				string strget_count;
				double dcount_total			= 0;
				if (astrlabel.Length > 0)
				{
					for (int ncol = 1; ncol < grid_time_reason._Count_Col; ncol++)
					{
						if (ncol_no_not_define == ncol)	continue;

						strget_count = grid_time_reason._get_cell_text(nSelect_Row, ncol);
						if		(ck_time_chart_reason_ok_display.Checked == true)
						{
							astrlabel[nindex]	= grid_time_reason._get_col_header_text(0, ncol);
							nindex++;
							dcount_total		+= string.IsNullOrWhiteSpace(strget_count) == true ? 0 : double.Parse(strget_count);
						}
						else if (xCommon.Get_Reason_Code_English(grid_time_reason._get_col_header_text(0, ncol)) != "OK")
						{
							astrlabel[nindex] = grid_time_reason._get_col_header_text(0, ncol);
							nindex++;
							dcount_total		+= string.IsNullOrWhiteSpace(strget_count) == true ? 0 : double.Parse(strget_count);
						}
					}
				
					nindex = 0;
					for (int ncol = 1; ncol < grid_time_reason._Count_Col; ncol++)
					{
						if (ncol_no_not_define == ncol)	continue;

						strget_count = grid_time_reason._get_cell_text(nSelect_Row, ncol);
						if		(ck_time_chart_reason_ok_display.Checked == true)
						{
							addata[nindex]		= string.IsNullOrWhiteSpace(strget_count) == true ? 0 : double.Parse(string.Format("{0:F" + m_config.percent_decimal.ToString() + "}", dcount_total == 0 ? 0 : double.Parse(strget_count) * 100 / dcount_total));
							ancolor[nindex]		= color.R * 0x10000 + color.G * 0x100 + color.B;
							nindex++;
						}
						else if (xCommon.Get_Reason_Code_English(grid_time_reason._get_col_header_text(0, ncol)) != "OK")
						{
							addata[nindex]		= string.IsNullOrWhiteSpace(strget_count) == true ? 0 : double.Parse(string.Format("{0:F" + m_config.percent_decimal.ToString() + "}", dcount_total == 0 ? 0 : double.Parse(strget_count) * 100 / dcount_total));
							ancolor[nindex]		= color.R * 0x10000 + color.G * 0x100 + color.B;
							nindex++;
						}
					}
				}



				XYChart c = new XYChart(cv_time_reason.Width - 2, cv_time_reason.Height - 2);
				
				c.setColor(ChartDirector.Chart.TextColor, 0x333333);

				c.setPlotArea(30, 15, cv_time_reason.Width - 40, cv_time_reason.Height - 55, ChartDirector.Chart.Transparent, -1, ChartDirector.Chart.Transparent, 0xcccccc);

				c.addBarLayer3(addata, ancolor);
				c.xAxis().setColors(ChartDirector.Chart.Transparent);
				c.xAxis().setLabels(astrlabel);
				c.yAxis().setColors(ChartDirector.Chart.Transparent);
				c.yAxis().setLinearScale(0, 100, 10);
				c.yAxis().setTickDensity(20);

				BarLayer layer = c.addBarLayer(addata, 0x6699bb);
				layer.setAggregateLabelStyle();
				layer.setAggregateLabelFormat(m_config.graph_unit_display == true ? "{value}%" : "{value}");
				layer.setAggregateLabelStyle("Arial", xCommon.m_ngraph_value_font_size);

				cv_time_reason.Chart	= c;
				cv_time_reason.ImageMap = c.getHTMLImageMap("clickable", "", "title='{xLabel}:{value}%'");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Update_Time_Chart_Reason() Fail");

				return -1;
			}

			return 1;
		}

		internal int 	Update_Time_Chart_Reason_All()
		{
			try
			{
				if (grid_time_reason._Count_Col < 2)	return 1;

				lb_time_reason.Text		= string.Format("{0} [{1}]", xLanguage.Get_Text("Reason"), xLanguage.Get_Text("All"));

				int ncol_no_not_define	= Get_Col_No_Reason_Type_Not_Define(grid_time_reason, ck_time_chart_reason_not_define_exclude);
				int ncol_no_ok			= Get_Col_No_Reason_Type_OK(grid_time_reason);

				string[] astrlabel;
				double[][] addata;
				if (ncol_no_ok > 0)
				{
					astrlabel			= new string[grid_time_reason._Count_Col - (ck_time_chart_reason_ok_display.Checked == true ? 1 : 2) - (ncol_no_not_define > 0 ? 1 : 0)];
					addata				= new double[grid_time_reason._Count_Row - 1][];
				}
				else
				{
					astrlabel			= new string[grid_time_reason._Count_Col - (ncol_no_not_define > 0 ? 1 : 0)];
					addata				= new double[grid_time_reason._Count_Row - 1][];
				}

				int nindex				= 0;
				if (astrlabel.Length > 0)
				{
					for (int ncol = 1; ncol < grid_time_reason._Count_Col; ncol++)
					{
						if (ncol_no_not_define == ncol)	continue;

						if		(ck_time_chart_reason_ok_display.Checked == true)
						{
							astrlabel[nindex]			= grid_time_reason._get_col_header_text(0, ncol);
							nindex++;
						}
						else if (xCommon.Get_Reason_Code_English(grid_time_reason._get_col_header_text(0, ncol)) != "OK")
						{
							astrlabel[nindex] = grid_time_reason._get_col_header_text(0, ncol);
							nindex++;
						}
					}

					string strget_count;
					double[] dcount_total	= new double[grid_time_reason._Count_Row - 1];
					for (int nrow = 1; nrow < grid_time_reason._Count_Row; nrow++)
					{
						dcount_total[nrow - 1]			= 0;
						for (int ncol = 1; ncol < grid_time_reason._Count_Col; ncol++)
						{
							if (ncol_no_not_define == ncol)	continue;

							strget_count = grid_time_reason._get_cell_text(nrow, ncol);
							if		(ck_time_chart_reason_ok_display.Checked == true)
							{
								dcount_total[nrow - 1]	+= string.IsNullOrWhiteSpace(strget_count) == true ? 0 : double.Parse(strget_count);
							}
							else if (xCommon.Get_Reason_Code_English(grid_time_reason._get_col_header_text(0, ncol)) != "OK")
							{
								dcount_total[nrow - 1]	+= string.IsNullOrWhiteSpace(strget_count) == true ? 0 : double.Parse(strget_count);
							}
						}
					}
				
					for (int nrow = 1; nrow < grid_time_reason._Count_Row; nrow++)
					{
						nindex			= 0;
						if (ncol_no_ok > 0)	addata[nrow - 1]	= new double[grid_time_reason._Count_Col - (ck_time_chart_reason_ok_display.Checked == true ? 1 : 2) - (ncol_no_not_define > 0 ? 1 : 0)];
						else				addata[nrow - 1]	= new double[grid_time_reason._Count_Col - (ncol_no_not_define > 0 ? 1 : 0)];
						for (int ncol = 1; ncol < grid_time_reason._Count_Col; ncol++)
						{
							if (ncol_no_not_define == ncol)	continue;

							strget_count = grid_time_reason._get_cell_text(nrow, ncol);
							if		(ck_time_chart_reason_ok_display.Checked == true)
							{
								addata[nrow - 1][nindex]		= string.IsNullOrWhiteSpace(strget_count) == true ? 0 : double.Parse(string.Format("{0:F" + m_config.percent_decimal.ToString() + "}", dcount_total[nrow - 1] == 0 ? 0 : double.Parse(strget_count) * 100 / dcount_total[nrow - 1]));
								nindex++;
							}
							else if (xCommon.Get_Reason_Code_English(grid_time_reason._get_col_header_text(0, ncol)) != "OK")
							{
								addata[nrow - 1][nindex]		= string.IsNullOrWhiteSpace(strget_count) == true ? 0 : double.Parse(string.Format("{0:F" + m_config.percent_decimal.ToString() + "}", dcount_total[nrow - 1] == 0 ? 0 : double.Parse(strget_count) * 100 / dcount_total[nrow - 1]));
								nindex++;
							}
						}
					}
				}



				XYChart c = new XYChart(cv_time_reason.Width - 2, cv_time_reason.Height - 2);

				c.setPlotArea(30, 15, cv_time_reason.Width - 40, cv_time_reason.Height - 55, 0xffffff, 0xf8f8f8, ChartDirector.Chart.Transparent, c.dashLineColor(0xcccccc, ChartDirector.Chart.DotLine), c.dashLineColor(0xcccccc, ChartDirector.Chart.DotLine));
				
				if (m_config.inspection_type.Count <= 9)	c.addLegend(300, -10, false, "Arial Bold", 10).setBackground(ChartDirector.Chart.Transparent);
				else										c.addLegend(30, -10, false, "Arial Bold", 8).setBackground(ChartDirector.Chart.Transparent);

				c.xAxis().setLabels(astrlabel);
				c.xAxis().setTickOffset(0.5);
				c.xAxis().setWidth(1);
				c.yAxis().setWidth(1);
				c.yAxis().setLinearScale(0, 100, 10);

				BarLayer layer = c.addBarLayer2(ChartDirector.Chart.Side);
				string strinspection_type;
				Color color;
				for (int nrow = 1; nrow < grid_time_reason._Count_Row; nrow++)	
				{
					strinspection_type	= xCommon.Get_Inspection_Type_English(grid_time_reason._get_row_header_text(nrow, 0));
					color				= m_tscolor.dtinspection_type_to_color[strinspection_type];

					if (nrow + 1 >= grid_time_reason._Count_Row)	layer.addDataSet(addata[nrow - 1], color.R * 0x10000 + color.G * 0x100 + color.B, grid_time_reason._get_row_header_text(nrow, 0));
					else											layer.addDataSet(addata[nrow - 1], color.R * 0x10000 + color.G * 0x100 + color.B, m_config.inspection_type_short_name[nrow - 1]);
				}
				layer.setBarGap(0.2, ChartDirector.Chart.TouchBar);
				layer.setAggregateLabelStyle();
				layer.setAggregateLabelFormat(m_config.graph_unit_display == true ? "{value}%" : "{value}");
				layer.setAggregateLabelStyle("Arial", xCommon.m_ngraph_value_font_size);

				cv_time_reason.Chart	= c;
				cv_time_reason.ImageMap = c.getHTMLImageMap("clickable", "", "title='{dataSetName} on {xLabel}:{value}%'");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Update_Time_Chart_Reason_All() Fail");

				return -1;
			}

			return 1;
		}
		#endregion

		private void	tmr_interlock_Tick(object sender, EventArgs e)
		{
			try
			{
				lb_date_time.Text			= DateTime.Now.ToString("yyyy-MM-dd\nHH:mm:ss");

				string strerror_msg_barcode = "", strerror_msg_lotid = "", strerror_msg_date = "", strerror_msg_hour = "", strerror_msg_time = "";

				lb_barcode_error.Text		= strerror_msg_barcode;
				lb_process_error.Text		= strerror_msg_lotid;
				lb_date_error.Text			= strerror_msg_date;
				lb_hour_error.Text			= strerror_msg_hour;
				lb_time_error.Text			= strerror_msg_time;

				if		(string.IsNullOrWhiteSpace(txt_barcode_data.Text) == true)				lb_barcode_error.Text = string.Format("      {0}", xLanguage.Get_Text("Error_Msg_Barcode_Data_Empty"));
				else if (txt_barcode_data.Text.Trim().Length != m_config.search_barcode_length)	lb_barcode_error.Text = string.Format("      {0} != {1}", xLanguage.Get_Text("Error_Msg_Barcode_Data_Length"), m_config.search_barcode_length);

				DateTime dt_start			= dt_process_start.Value;
				DateTime dt_end				= dt_process_end.Value;
				TimeSpan ts_sub				= dt_end - dt_start;
				if		(dt_start.ToString("yyyyMMdd") != dt_end.ToString("yyyyMMdd") &&
						 ts_sub.TotalDays < 0)													lb_process_error.Text = string.Format("      {0}", xLanguage.Get_Text("Error_Msg_Start_Date_Large"));
				else if (ts_sub.TotalDays >= m_config.search_lotid_limit_day)					lb_process_error.Text = string.Format("      {0} > {1}", xLanguage.Get_Text("Error_Msg_Search_Total_Day"), m_config.search_lotid_limit_day);
				
				dt_start					= dt_hour_start.Value;
				dt_end						= dt_hour_end.Value;
				ts_sub						= dt_end - dt_start;
				if		(dt_start.ToString("yyyyMMddHH") != dt_end.ToString("yyyyMMddHH") &&
						 ts_sub.TotalHours < 0)													lb_hour_error.Text = string.Format("      {0}", xLanguage.Get_Text("Error_Msg_Start_Date_Large"));
				else if (ts_sub.TotalHours >= m_config.search_hour_limit_hour)					lb_hour_error.Text = string.Format("      {0} > {1}", xLanguage.Get_Text("Error_Msg_Search_Total_Hour"), m_config.search_hour_limit_hour);
				
				dt_start					= dt_time_start.Value;
				dt_end						= dt_time_end.Value;
				ts_sub						= dt_end - dt_start;
				if		(dt_start.ToString("yyyyMMddHHmmss") != dt_end.ToString("yyyyMMddHHmmss") &&
						 ts_sub.TotalSeconds < 0)												lb_time_error.Text = string.Format("      {0}", xLanguage.Get_Text("Error_Msg_Start_Date_Large"));
				else if (ts_sub.TotalSeconds >= (m_config.search_hour_limit_hour * 60 * 60))	lb_time_error.Text = string.Format("      {0} > {1}", xLanguage.Get_Text("Error_Msg_Search_Total_Hour"), m_config.search_time_limit_hour);

				lb_barcode_error.Visible	= !string.IsNullOrWhiteSpace(lb_barcode_error.Text);
				lb_process_error.Visible	= !string.IsNullOrWhiteSpace(lb_process_error.Text);
				lb_date_error.Visible		= !string.IsNullOrWhiteSpace(lb_date_error.Text);
				lb_hour_error.Visible		= !string.IsNullOrWhiteSpace(lb_hour_error.Text);
				lb_time_error.Visible		= !string.IsNullOrWhiteSpace(lb_time_error.Text);

				if (m_popup_progress.Visible == true)
				{
					btn_barcode_data_search.Enabled = btn_barcode_export.Enabled = btn_process_data_search.Enabled	= btn_process_export.Enabled	= btn_date_data_search.Enabled	= btn_date_export.Enabled = 
					btn_hour_data_search.Enabled	= btn_hour_export.Enabled	 = btn_time_data_search.Enabled		= btn_time_export.Enabled	= false;
				}
				else
				{
					btn_barcode_data_search.Enabled	= !lb_barcode_error.Visible;
					btn_barcode_export.Enabled		= grid_barcode_data._Count_Row > 1;

					btn_process_data_search.Enabled	= !lb_process_error.Visible;
					btn_process_export.Enabled		= grid_process_eqp._Count_Row > 1;

					btn_date_data_search.Enabled	= !lb_date_error.Visible;
					btn_date_export.Enabled			= grid_date_eqp._Count_Row > 1;

					btn_hour_data_search.Enabled	= !lb_hour_error.Visible;
					btn_hour_export.Enabled			= grid_hour_eqp._Count_Row > 1;

					btn_time_data_search.Enabled	= !lb_time_error.Visible;
					btn_time_export.Enabled			= grid_time_eqp._Count_Row > 1;
				}
			}
			catch (Exception ex)
			{
				tmr_interlock.Enabled = false;

				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.tmr_interlock_Tick() Fail");
			}
		}

		private void	Task_DB_Ping()
		{
			int nrow = 0, nresult;

			while (true)
			{
				try
				{
					Thread.Sleep(1000 * 10);

					nrow = 0;
					foreach (KeyValuePair<string, JSON_EQP_INFO> key_value in m_dteqp_no_to_info)
					{
						nrow++;

						nresult = m_xdb._Ping(key_value.Value.db_ip, key_value.Value.db_port, key_value.Value.db_name, key_value.Value.db_user, key_value.Value.db_password);
						
						this.Invoke(new MethodInvoker(delegate {
							grid_eqp_no._set_checkbox_color_fore(nrow, 0, nresult > 0 ? Color.Blue : Color.Red);
						}));
					}
				}
				catch (Exception ex)
				{
					Thread.Sleep(1000);

					xUtility_Ex_Console_And_Log._Write(m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Task_DB_Ping() Fail");
				}
			}
		}

		private void	Task_DB_Ping_Start(int nRow, JSON_EQP_INFO Json)
		{
			try
			{
				int nresult = m_xdb._Ping(Json.db_ip, Json.db_port, Json.db_name, Json.db_user, Json.db_password);

				this.Invoke(new MethodInvoker(delegate {
					grid_eqp_no._set_checkbox_color_fore(nRow, 0, nresult > 0 ? Color.Blue : Color.Red);
				}));
			}
			catch (Exception ex)
			{
				this.Invoke(new MethodInvoker(delegate {
					grid_eqp_no._set_checkbox_color_fore(nRow, 0, Color.Red);
				}));

				Thread.Sleep(1000);

				xUtility_Ex_Console_And_Log._Write(m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Task_DB_Ping_Start() Fail");
			}
		}

		private string	Get_Main_Table_Name(DateTime dtDate)
		{
			string strtable = "";

			try
			{
				string strformat_change	= m_config.table_main_date_format;
				foreach (string strdelete_text in m_config.table_main_delete_text)	strformat_change = strformat_change.Replace(strdelete_text, m_dttable_main_date_format_text_change[strdelete_text]);

				strtable				= dtDate.ToString(strformat_change);
				foreach (string strdelete_text in m_config.table_main_delete_text)	strtable = strtable.Replace(m_dttable_main_date_format_text_change[strdelete_text], strdelete_text);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console_And_Log._Write(m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Get_Main_Table_Name() Fail");
			}

			return strtable;
		}

		private int		Get_Col_No_Reason_Type_Not_Define(Grid pGrid, System.Windows.Forms.CheckBox pCheckBox)
		{
			int nresult = -1;

			try
			{
				if (pCheckBox.Checked == true)
				{
					for (int ncol = 1; ncol < pGrid._Count_Col; ncol++)
					{
						if (xCommon.Get_Reason_Code_English(pGrid._get_col_header_text(0, ncol)) == xCommon.cNOT_DEFINE)
						{
							nresult = ncol;

							break;
						}
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console_And_Log._Write(m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Get_Col_No_Reason_Type_Not_Define() Fail");
			}

			return nresult;
		}

		private int		Get_Col_No_Reason_Type_OK(Grid pGrid)
		{
			int nresult = -1;

			try
			{
				for (int ncol = 1; ncol < pGrid._Count_Col; ncol++)
				{
					if (xCommon.Get_Reason_Code_English(pGrid._get_col_header_text(0, ncol)) == xCommon.cOK)
					{
						nresult = ncol;

						break;
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console_And_Log._Write(m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Main.Get_Col_No_Reason_Type_OK() Fail");
			}

			return nresult;
		}
	}



	public class JSON_EQP_INFO
	{
		public string eqp_no { get; set; }
		public string nas_name { get; set; }
		public string nas_user { get; set; }
		public string nas_password { get; set; }
		public string folder_main_inspection { get; set; }
		public string folder_main_bcr { get; set; }
		public string db_ip { get; set; }
		public string db_port { get; set; }
		public string db_user { get; set; }
		public string db_password { get; set; }
		public string db_name { get; set; }
		public List<string> image_file_name_key { get; set; }
		public string db_query_add { get; set; }
	}

	public class JSON_CONFIG
	{
		public List<int> screen_size { get; set; }
		public List<int> screen_location { get; set; }
		public string version { get; set; }
		public bool test_mode { get; set; }
		public bool tact_show { get; set; }
		public bool nas_use { get; set; }
		public bool bcr_use { get; set; }
		public string bcr_image_extension { get; set; }
		public bool language_use { get; set; }
		public bool graph_unit_display { get; set; }
		public int grid_reason_row_header_width { get; set; }
		public int grid_reason_col_width_min { get; set; }
		public int grid_reason_col_width_max { get; set; }
		public int percent_decimal { get; set; }
		public int search_barcode_length { get; set; }
		public int search_barcode_length_limit_day { get; set; }
		public int search_lotid_limit_day { get; set; }
		public int search_date_limit_day { get; set; }
		public int search_hour_limit_hour { get; set; }
		public int search_time_limit_hour { get; set; }
		public int search_start_hour { get; set; }
		public List<string> reicpe_list { get; set; }
		public List<string> table_main_delete_text { get; set; }
		public string table_main_date_format { get; set; }
		public string field_name_date { get; set; }
		public string field_name_id { get; set; }
		public string field_name_inner_id { get; set; }
		public string field_name_cell_id_bcr { get; set; }
		public string field_name_cell_id_laser { get; set; }
		public string field_name_tray_id { get; set; }
		public string field_name_lot_id { get; set; }
		public string field_name_recipe { get; set; }
		public string field_name_pin_number { get; set; }
		public string field_name_press_die { get; set; }
		public string field_name_temp { get; set; }
		public List<string> inspection_type { get; set; }
		public List<string> inspection_type_short_name { get; set; }
		public List<bool> image_show { get; set; }
		public List<string> field_name_judge { get; set; }
		public List<string> field_name_reason { get; set; }
		public List<string> field_name_detail_reason { get; set; }
		public string field_name_reason_final { get; set; }
		public List<string> field_name_numerical_value { get; set; }
		public List<string> ignore_reason_type { get; set; }
		public string eqp_no_format { get; set; }
		public List<JSON_EQP_INFO> eqp_info { get; set; }
	}
}
