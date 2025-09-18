using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using Newtonsoft.Json;
using System.Threading;
using System.Threading.Tasks;
using EF.Factory;
using EF.Utility;
using IO_INFO;



namespace GUI
{
	public partial class Operation_Image_Monitor : iGUI
	{
		private enum teINSPECTION_MODULE
		{
			TOP1_S0   = 0,
			BOTTOM1_S0,
			SIDE1_S0,
			SIDE1_S1,
			SIDE2_S0,
			SIDE2_S1,
			HEIGHT1_S0,
			HEIGHT1_S1,
		}

		public enum teIMAGE_KEY_TEXT
		{
			S0_TOP1 = 0,
			S0_BOTTOM1,
			S0_SIDE1,
			S1_SIDE1,
			S0_SIDE2,
			S1_SIDE2,
			S0_HEIGHT1,
			S1_HEIGHT1,
		}

		private enum teMODULE
		{
			TOP_STAGE = 2,
			BOTTOM_SIDE_PICKER,
			HEIGHT_STAGE,
			OK_NG_PICKER,
		}

		private struct tsID_TO_LOCATION
		{
			public teMODULE temodule;
			public int ncol;
		}

		private struct tsIMAGE_INFO
		{
			public string strjudge_top_s0;
			public string strjudge_bottom_s0;
			public string strjudge_side1_s0;
			public string strjudge_side1_s1;
			public string strjudge_side2_s0;
			public string strjudge_side2_s1;
			public string strjudge_height_s0;
			public string strjudge_height_s1;

			public string strimage_path_top_s0;
			public string strimage_path_bottom_s0;
			public string strimage_path_side1_s0;
			public string strimage_path_side1_s1;
			public string strimage_path_side2_s0;
			public string strimage_path_side2_s1;
			public string strimage_path_height_s0;
			public string strimage_path_height_s1;


			public string strreason_code_top_s0;
			public string strreason_code_bottom_s0;
			public string strreason_code_side1_s0;
			public string strreason_code_side1_s1;
			public string strreason_code_side2_s0;
			public string strreason_code_side2_s1;
			public string strreason_code_height_s0;
			public string strreason_code_height_s1;
		}

		private iIO m_io												= null;
		private iCommon_Log m_log										= null;
		private xUtility_Time m_xtime									= new xUtility_Time();
		private xUtility_Path m_xpath									= new xUtility_Path();
		private Popup_Image_Large m_popup_image_large					= new Popup_Image_Large();
		private Mutex m_mutex_inspection_data							= null;
		private JSON_INSPECTION_DATA m_json								= null;

		private List<string> m_ltimage_loading_module_io_name			= new List<string>();
		private List<BufferedImageViewer> m_ltpic_top_s0				= new List<BufferedImageViewer>();
		private List<BufferedImageViewer> m_ltpic_bottom_s0				= new List<BufferedImageViewer>();
		private List<BufferedImageViewer> m_ltpic_side1_s0				= new List<BufferedImageViewer>();
		private List<BufferedImageViewer> m_ltpic_side1_s1				= new List<BufferedImageViewer>();
		private List<BufferedImageViewer> m_ltpic_side2_s0				= new List<BufferedImageViewer>();
		private List<BufferedImageViewer> m_ltpic_side2_s1				= new List<BufferedImageViewer>();
		private List<BufferedImageViewer> m_ltpic_height_s0				= new List<BufferedImageViewer>();
		private List<BufferedImageViewer> m_ltpic_height_s1				= new List<BufferedImageViewer>();

		private Dictionary<string, tsID_TO_LOCATION> m_dtid_to_location	= new Dictionary<string, tsID_TO_LOCATION>();
		private Dictionary<string, tsIMAGE_INFO> m_dtid_to_image_info	= new Dictionary<string, tsIMAGE_INFO>();

		private bool m_blog_write										= false;
		private string m_strimage_folder_root = "", m_strpath_file_inspection_data = "";

		public Operation_Image_Monitor()
		{
			InitializeComponent();

			m_ltimage_loading_module_io_name.Add(gi.SEQ.lSCH_CAN_Info_OK_NG_Picker);

			m_ltpic_top_s0.Add(pic_top_01);
			m_ltpic_top_s0.Add(pic_top_02);
			m_ltpic_top_s0.Add(pic_top_03);
			m_ltpic_top_s0.Add(pic_top_04);

			m_ltpic_bottom_s0.Add(pic_bottom_01);
			m_ltpic_bottom_s0.Add(pic_bottom_02);
			m_ltpic_bottom_s0.Add(pic_bottom_03);
			m_ltpic_bottom_s0.Add(pic_bottom_04);

			m_ltpic_side1_s0.Add(pic_side1_0_01);
			m_ltpic_side1_s0.Add(pic_side1_0_02);
			m_ltpic_side1_s0.Add(pic_side1_0_03);
			m_ltpic_side1_s0.Add(pic_side1_0_04);

			m_ltpic_side1_s1.Add(pic_side1_1_01);
			m_ltpic_side1_s1.Add(pic_side1_1_02);
			m_ltpic_side1_s1.Add(pic_side1_1_03);
			m_ltpic_side1_s1.Add(pic_side1_1_04);

			m_ltpic_side2_s0.Add(pic_side2_0_01);
			m_ltpic_side2_s0.Add(pic_side2_0_02);
			m_ltpic_side2_s0.Add(pic_side2_0_03);
			m_ltpic_side2_s0.Add(pic_side2_0_04);

			m_ltpic_side2_s1.Add(pic_side2_1_01);
			m_ltpic_side2_s1.Add(pic_side2_1_02);
			m_ltpic_side2_s1.Add(pic_side2_1_03);
			m_ltpic_side2_s1.Add(pic_side2_1_04);


			m_ltpic_height_s0.Add(pic_height_0_01);
			m_ltpic_height_s0.Add(pic_height_0_02);
			m_ltpic_height_s0.Add(pic_height_0_03);
			m_ltpic_height_s0.Add(pic_height_0_04);

			m_ltpic_height_s1.Add(pic_height_1_01);
			m_ltpic_height_s1.Add(pic_height_1_02);
			m_ltpic_height_s1.Add(pic_height_1_03);
			m_ltpic_height_s1.Add(pic_height_1_04);

		}



		private void	Operation_Image_Monitor_Load(object sender, System.EventArgs e)
		{
			m_log						= m_factory._Get_Handle_Common_Log("gui_exception");
			try
			{
				m_io					= m_factory._Get_Handle_IO();
				m_strimage_folder_root	= (m_ltoption[0].Trim() + "\\");
				m_popup_image_large._Set_Start(m_factory);

				m_xpath._Make_Path(m_ltoption[1].Trim(), out m_strpath_file_inspection_data);
				m_mutex_inspection_data	= new Mutex(false, "MUTEX_TITLE_INSPECTION_DATA");

                if (tmr_update.Enabled != true)
                {
                    Thread thread = new Thread(new ParameterizedThreadStart(Thread_Main));
                    thread.IsBackground = true;
                    thread.Start();
                }
            }
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_Image_Monitor.Operation_Image_Monitor_Load() Fail");
			}
		}



		private void	grid_grid_event_click(object sender, SourceGrid2.PositionEventArgs e)
		{
			try
			{
				if (e.Position.Row < 2 ||
					e.Position.Column < 1)	return;

				string strid = "";
				foreach (KeyValuePair<string, tsID_TO_LOCATION> key_value in m_dtid_to_location)
				{
					if (key_value.Value.ncol == e.Position.Column &&
						(int)key_value.Value.temodule == e.Position.Row)
					{
						strid = key_value.Key;
						break;
					}
				}

				if (string.IsNullOrWhiteSpace(strid) == true ||
					m_dtid_to_image_info.ContainsKey(strid) != true)
				{
					if (m_popup_image_large.Visible == true)	m_popup_image_large._Show("", "", "", "", "", "", "", "");
					return;
				}

				m_popup_image_large._Show(m_dtid_to_image_info[strid].strimage_path_top_s0,
										  m_dtid_to_image_info[strid].strimage_path_bottom_s0,
										  m_dtid_to_image_info[strid].strimage_path_height_s0,
										  m_dtid_to_image_info[strid].strimage_path_height_s1,
										  m_dtid_to_image_info[strid].strimage_path_side1_s0,
										  m_dtid_to_image_info[strid].strimage_path_side1_s1,
										  m_dtid_to_image_info[strid].strimage_path_side2_s0,
										  m_dtid_to_image_info[strid].strimage_path_side2_s1);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_Image_Monitor.grid_side__grid_event_click() Fail");
			}
		}


		private void	Update_Screen()
		{
            try
            {
                if (this.Visible != true ||
                    ck_update_stop.Checked == true) return;

                m_xtime._Set_Start();
                if (m_blog_write == true) m_log._Write("Start : " + m_xtime._Get_Progress_Time().ToString());

                m_mutex_inspection_data.WaitOne();
                if (m_xpath._Is_File(m_strpath_file_inspection_data) < 0) return;
                using (StreamReader sr = new StreamReader(m_strpath_file_inspection_data, Encoding.Default))
                {
                    m_json = (JSON_INSPECTION_DATA)(JsonConvert.DeserializeObject<JSON_INSPECTION_DATA>(sr.ReadToEnd()));
                }
                m_mutex_inspection_data.ReleaseMutex();
                if (m_blog_write == true) m_log._Write("Read File : " + m_xtime._Get_Progress_Time().ToString());



                m_dtid_to_location.Clear();
                List<string> ltid = new List<string>();
                List<string> ltid_image = new List<string>();
                bool bcan_exist_top_stage, bcan_exist_bottom_side_picker, bcan_exist_height_stage, bcan_exist_ok_ng_picker;
                
                Get_Collection_ID(gi.SEQ.lSCH_CAN_Info_Top_Stage,			teMODULE.TOP_STAGE,			 ref ltid, ref ltid_image, out bcan_exist_top_stage);
                Get_Collection_ID(gi.SEQ.lSCH_CAN_Info_Bottom_Side_Picker,	teMODULE.BOTTOM_SIDE_PICKER, ref ltid, ref ltid_image, out bcan_exist_bottom_side_picker);
                Get_Collection_ID(gi.SEQ.lSCH_CAN_Info_Height_Stage,		teMODULE.HEIGHT_STAGE,		 ref ltid, ref ltid_image, out bcan_exist_height_stage);
                Get_Collection_ID(gi.SEQ.lSCH_CAN_Info_OK_NG_Picker,		teMODULE.OK_NG_PICKER,		 ref ltid, ref ltid_image, out bcan_exist_ok_ng_picker);

                if (ltid.Count < 1)
                {
                    this.Invoke(new MethodInvoker(delegate
                    {
                        grid_top._grid_redraw(false);
                        grid_bottom_side._grid_redraw(false);
                        grid_height._grid_redraw(false);
                        

                        for (int ncol = 1; ncol < grid_top._Count_Col; ncol++)
                        {
                            for (int nrow = 2; nrow < grid_top._Count_Row; nrow++)
                            {
								grid_top._set_cell_color_back(nrow, ncol, Color.White);
                                grid_bottom_side._set_cell_color_back(nrow, ncol, Color.White);
                                grid_height._set_cell_color_back(nrow, ncol, Color.White);
                                
                            }
                        }

                        for (int nindex = 0; nindex < (xDefine.cCAN_HANDLING_COUNT_IN); nindex++)
                        {
                            m_ltpic_top_s0[nindex].DeleteImage();
                            m_ltpic_bottom_s0[nindex].DeleteImage();
                            m_ltpic_side1_s0[nindex].DeleteImage();
							m_ltpic_side1_s1[nindex].DeleteImage();
							m_ltpic_side2_s0[nindex].DeleteImage();
							m_ltpic_side2_s1[nindex].DeleteImage();
							m_ltpic_height_s0[nindex].DeleteImage();
							m_ltpic_height_s1[nindex].DeleteImage();
						}

						grid_top._grid_redraw(true);
						grid_bottom_side._grid_redraw(true);
						grid_height._grid_redraw(true);


					}));

                    if (m_blog_write == true) m_log._Write("Return#1 : " + m_xtime._Get_Progress_Time().ToString());

                    return;
                }

                led_db_load.On = false;
                led_image_load.On = false;

                int nsearch_index = -1;
                string strpath_common_front, strpath_common_back;
                string stryear, strmonth, strday, strhour, strminute, strtray_id_date_time;
                string strinner_id, strtray_id, strlot_id, strrecipe, strpin_number;
                string strjudge_top_s0, strjudge_bottom_s0, strjudge_side1_s0, strjudge_side1_s1, strjudge_side2_s0, strjudge_side2_s1, strjudge_height_s0, strjudge_height_s1;
                string strreason_top_s0_detail, strreason_bottom_s0_detail, strreason_side1_s0_detail, strreason_side1_s1_detail, strreason_side2_s0_detail, strreason_side2_s1_detail, strreason_height_s0_detail, strreason_height_s1_detail;
                m_dtid_to_image_info.Clear();


                foreach (string strid in ltid)
                {
                    nsearch_index = m_json.can_id.IndexOf(strid);
                    if (nsearch_index < 0)
                    {
                        continue;
                    }

                    strinner_id = m_json.unique_id[nsearch_index];
                    if (string.IsNullOrWhiteSpace(strinner_id) == true ||
                        strinner_id.Length < 14)
                    {
                        if (m_blog_write == true) m_log._Write("Return#2 : " + m_xtime._Get_Progress_Time().ToString());
                        return;
                    }

                    strtray_id = m_json.tray_id[nsearch_index];
                    if (string.IsNullOrWhiteSpace(strtray_id) == true ||
                        strtray_id.Length < 14)
                    {
                        if (m_blog_write == true) m_log._Write("Return#3 : " + m_xtime._Get_Progress_Time().ToString());
                        return;
                    }
                    strtray_id_date_time = strtray_id.Substring(strtray_id.Length - 14);

                    strlot_id					= m_json.lot_id[nsearch_index];
                    strrecipe					= m_json.recipe_id[nsearch_index];
                    strpin_number				= m_json.unit_no[nsearch_index];
					
					strjudge_top_s0				= m_json.judge_top1_s0[nsearch_index];
                    strjudge_bottom_s0			= m_json.judge_bottom1_s0[nsearch_index];
                    strjudge_side1_s0			= m_json.judge_side1_s0[nsearch_index];
					strjudge_side1_s1			= m_json.judge_side1_s1[nsearch_index];
					strjudge_side2_s0			= m_json.judge_side2_s0[nsearch_index];
					strjudge_side2_s1			= m_json.judge_side2_s1[nsearch_index];
					strjudge_height_s0			= m_json.judge_height1_s0[nsearch_index];
					strjudge_height_s1			= m_json.judge_height1_s1[nsearch_index];

                    strreason_top_s0_detail	    = m_json.reason_text_top1_s0[nsearch_index];
                    strreason_bottom_s0_detail  = m_json.reason_text_bottom1_s0[nsearch_index];
                    strreason_side1_s0_detail	= m_json.reason_text_side1_s0[nsearch_index];
					strreason_side1_s1_detail	= m_json.reason_text_side1_s1[nsearch_index];
					strreason_side2_s0_detail	= m_json.reason_text_side2_s0[nsearch_index];
					strreason_side2_s1_detail	= m_json.reason_text_side2_s1[nsearch_index];
					strreason_height_s0_detail	= m_json.reason_text_height1_s0[nsearch_index];
					strreason_height_s1_detail	= m_json.reason_text_height1_s1[nsearch_index];

					stryear = strinner_id.Substring(0, 4);
                    strmonth = strinner_id.Substring(4, 2);
                    strday = strinner_id.Substring(6, 2);
                    strhour = strtray_id_date_time.Substring(8, 2);
                    strminute = strtray_id_date_time.Substring(10, 2);

                    strpath_common_front = string.Format("{0}{1}\\{2}\\{3}\\{4}\\RESULT_TYPE\\{5}\\{6}{7}_{8}\\{1}_{5}_{8}_{9:000}_",
                                                                    m_strimage_folder_root,
                                                                    strrecipe,
                                                                    stryear,
                                                                    strmonth,
                                                                    strday,
                                                                    strlot_id,
                                                                    strhour,
                                                                    strminute,
                                                                    strtray_id,
                                                                    int.Parse(strpin_number));
                    strpath_common_back = string.Format("_{0}_{1}.jpg",
                                                                    "",
                                                                    strinner_id);

                    tsIMAGE_INFO tsimage_info_save = new tsIMAGE_INFO();

                    tsimage_info_save.strreason_code_top_s0		= m_json.reason_code_top1_s0[nsearch_index].ToString();
                    tsimage_info_save.strreason_code_bottom_s0	= m_json.reason_code_bottom1_s0[nsearch_index].ToString();
                    tsimage_info_save.strreason_code_side1_s0	= m_json.reason_code_side1_s0[nsearch_index].ToString();
					tsimage_info_save.strreason_code_side1_s1	= m_json.reason_code_side1_s1[nsearch_index].ToString();
					tsimage_info_save.strreason_code_side2_s0	= m_json.reason_code_side2_s0[nsearch_index].ToString();
					tsimage_info_save.strreason_code_side2_s1	= m_json.reason_code_side2_s1[nsearch_index].ToString();
					tsimage_info_save.strreason_code_height_s0	= m_json.reason_code_height1_s0[nsearch_index].ToString();
					tsimage_info_save.strreason_code_height_s1	= m_json.reason_code_height1_s1[nsearch_index].ToString();

					Make_Image_Path(strjudge_top_s0,	strreason_top_s0_detail,	strpath_common_front, strpath_common_back, teIMAGE_KEY_TEXT.S0_TOP1,	ref tsimage_info_save.strjudge_top_s0,	  ref tsimage_info_save.strimage_path_top_s0);
                    Make_Image_Path(strjudge_bottom_s0, strreason_bottom_s0_detail,	strpath_common_front, strpath_common_back, teIMAGE_KEY_TEXT.S0_BOTTOM1,	ref tsimage_info_save.strjudge_bottom_s0, ref tsimage_info_save.strimage_path_bottom_s0);
                    Make_Image_Path(strjudge_side1_s0,	strreason_side1_s0_detail,	strpath_common_front, strpath_common_back, teIMAGE_KEY_TEXT.S0_SIDE1,	ref tsimage_info_save.strjudge_side1_s0,  ref tsimage_info_save.strimage_path_side1_s0);
					Make_Image_Path(strjudge_side1_s1,	strreason_side1_s1_detail,  strpath_common_front, strpath_common_back, teIMAGE_KEY_TEXT.S1_SIDE1,	ref tsimage_info_save.strjudge_side1_s1,  ref tsimage_info_save.strimage_path_side1_s1);
					Make_Image_Path(strjudge_side2_s0,	strreason_side2_s0_detail,  strpath_common_front, strpath_common_back, teIMAGE_KEY_TEXT.S0_SIDE2,	ref tsimage_info_save.strjudge_side2_s0,  ref tsimage_info_save.strimage_path_side2_s0);
					Make_Image_Path(strjudge_side2_s1,	strreason_side2_s1_detail,  strpath_common_front, strpath_common_back, teIMAGE_KEY_TEXT.S1_SIDE2,	ref tsimage_info_save.strjudge_side2_s1,  ref tsimage_info_save.strimage_path_side2_s1);
					Make_Image_Path(strjudge_height_s0, strreason_height_s0_detail, strpath_common_front, strpath_common_back, teIMAGE_KEY_TEXT.S0_HEIGHT1,	ref tsimage_info_save.strjudge_height_s0, ref tsimage_info_save.strimage_path_height_s0);
					Make_Image_Path(strjudge_height_s1, strreason_height_s1_detail, strpath_common_front, strpath_common_back, teIMAGE_KEY_TEXT.S1_HEIGHT1,	ref tsimage_info_save.strjudge_height_s1, ref tsimage_info_save.strimage_path_height_s1);

                    m_dtid_to_image_info[strid] = tsimage_info_save;
                }

                this.Invoke(new MethodInvoker(delegate
                {
					grid_top._grid_redraw(false);
					grid_bottom_side._grid_redraw(false);
					grid_height._grid_redraw(false);

					for (int ncol = 1; ncol < grid_top._Count_Col; ncol++)
                    {
                        for (int nrow = 2; nrow < grid_top._Count_Row; nrow++)
                        {
							grid_top._set_cell_color_back(nrow, ncol, Color.White);
							grid_bottom_side._set_cell_color_back(nrow, ncol, Color.White);
							grid_height._set_cell_color_back(nrow, ncol, Color.White);
						}
                    }
                }));

                tsID_TO_LOCATION tsid_to_location;
                tsIMAGE_INFO tsimage_info;
                foreach (string strid in ltid)
                {
                    if (m_dtid_to_location.ContainsKey(strid) != true ||
                        m_dtid_to_image_info.ContainsKey(strid) != true)
                    {
                        continue;
                    }

                    tsid_to_location = m_dtid_to_location[strid];
                    tsimage_info = m_dtid_to_image_info[strid];

                    this.Invoke(new MethodInvoker(delegate
                    {
                        Chagne_Grid_Back_Color(grid_top,			(int)tsid_to_location.temodule, tsid_to_location.ncol, tsimage_info.strjudge_top_s0,	tsimage_info.strreason_code_top_s0);
                        Chagne_Grid_Back_Color(grid_bottom_side,	(int)tsid_to_location.temodule, tsid_to_location.ncol, tsimage_info.strjudge_bottom_s0,	tsimage_info.strreason_code_bottom_s0);
						Chagne_Grid_Back_Color(grid_bottom_side,	(int)tsid_to_location.temodule, tsid_to_location.ncol, tsimage_info.strjudge_side1_s0,	tsimage_info.strreason_code_side1_s0);
						Chagne_Grid_Back_Color(grid_bottom_side,    (int)tsid_to_location.temodule, tsid_to_location.ncol, tsimage_info.strjudge_side1_s1,	tsimage_info.strreason_code_side1_s1);
						Chagne_Grid_Back_Color(grid_bottom_side,    (int)tsid_to_location.temodule, tsid_to_location.ncol, tsimage_info.strjudge_side2_s0,	tsimage_info.strreason_code_side2_s0);
						Chagne_Grid_Back_Color(grid_bottom_side,    (int)tsid_to_location.temodule, tsid_to_location.ncol, tsimage_info.strjudge_side2_s1,	tsimage_info.strreason_code_side2_s1);
						Chagne_Grid_Back_Color(grid_height,			(int)tsid_to_location.temodule, tsid_to_location.ncol, tsimage_info.strjudge_height_s0,	tsimage_info.strreason_code_height_s0);
						Chagne_Grid_Back_Color(grid_height,			(int)tsid_to_location.temodule, tsid_to_location.ncol, tsimage_info.strjudge_height_s1,	tsimage_info.strreason_code_height_s1);
					}));


                }

                this.Invoke(new MethodInvoker(delegate
                {
					grid_top._grid_redraw(true);
					grid_bottom_side._grid_redraw(true);
					grid_height._grid_redraw(true);
				}));


                led_db_load.On = true;



                if (xCommon.CAN_Exist(ltid_image) < 0)
                {
                    bool bclear_image = bcan_exist_top_stage != true && bcan_exist_bottom_side_picker != true && bcan_exist_height_stage != true && bcan_exist_ok_ng_picker != true ;

                    if (bclear_image == true)
                    {
                        for (int nindex = 0; nindex < (xDefine.cCAN_HANDLING_COUNT_IN); nindex++)
                        {
                            this.Invoke(new MethodInvoker(delegate
                            {
								m_ltpic_top_s0[nindex].DeleteImage();
								m_ltpic_bottom_s0[nindex].DeleteImage();
								m_ltpic_side1_s0[nindex].DeleteImage();
								m_ltpic_side1_s1[nindex].DeleteImage();
								m_ltpic_side2_s0[nindex].DeleteImage();
								m_ltpic_side2_s1[nindex].DeleteImage();
								m_ltpic_height_s0[nindex].DeleteImage();
								m_ltpic_height_s1[nindex].DeleteImage();
							}));
                        }
                    }

					grid_top._grid_redraw(true);
					grid_bottom_side._grid_redraw(true);
					grid_height._grid_redraw(true);

                    if (m_blog_write == true) m_log._Write("Return#4 : " + m_xtime._Get_Progress_Time().ToString());

                    return;
                }

                if (ck_only_ng_show.Checked == true)
                {
                    for (int nindex = 0; nindex < (xDefine.cCAN_HANDLING_COUNT_IN); nindex++)
                    {
                        //                 if (string.IsNullOrWhiteSpace(ltid_image[nindex]) == true ||
                        //                     int.Parse(ltid_image[nindex]) < 1 ||
                        //                     m_dtid_to_image_info.ContainsKey(ltid_image[nindex]) != true)
                        //                 {
                        //                     this.Invoke(new MethodInvoker(delegate
                        //                     {
                        //                         m_ltpic_side[nindex].DeleteImage();
                        //                         m_ltpic_inside[nindex].DeleteImage();
                        //                         m_ltpic_bottom[nindex].DeleteImage();
                        //                         m_ltpic_insideaif[nindex].DeleteImage();

                        //}));

                        //                     continue;
                        //                 }

                        tsimage_info = m_dtid_to_image_info[ltid_image[nindex]];

                        this.Invoke(new MethodInvoker(delegate
                        {
                            Image_Show(m_ltpic_top_s0[nindex],		tsimage_info.strjudge_top_s0,		tsimage_info.strimage_path_top_s0,		true, true);
                            Image_Show(m_ltpic_bottom_s0[nindex],	tsimage_info.strjudge_bottom_s0,	tsimage_info.strimage_path_bottom_s0,	true, true);
                            Image_Show(m_ltpic_side1_s0[nindex],	tsimage_info.strjudge_side1_s0,		tsimage_info.strimage_path_side1_s0,	true, true);
							Image_Show(m_ltpic_side1_s1[nindex],	tsimage_info.strjudge_side1_s1,		tsimage_info.strimage_path_side1_s1,	true, true);
							Image_Show(m_ltpic_side2_s0[nindex],	tsimage_info.strjudge_side2_s0,		tsimage_info.strimage_path_side2_s0,	true, true);
							Image_Show(m_ltpic_side2_s1[nindex],	tsimage_info.strjudge_side2_s1,		tsimage_info.strimage_path_side2_s1,	true, true);
							Image_Show(m_ltpic_height_s0[nindex],	tsimage_info.strjudge_height_s0,	tsimage_info.strimage_path_height_s0,	true, true);
							Image_Show(m_ltpic_height_s1[nindex],	tsimage_info.strjudge_height_s1,	tsimage_info.strimage_path_height_s1,	true, true);


						}));

                    }
                }
                else
                {
                    for (int nindex = 0; nindex < (xDefine.cCAN_HANDLING_COUNT_IN); nindex++)
                    {
                        if (string.IsNullOrWhiteSpace(ltid_image[nindex]) == true ||
                            int.Parse(ltid_image[nindex]) < 1 ||
                            m_dtid_to_image_info.ContainsKey(ltid_image[nindex]) != true)
                        {
                            this.Invoke(new MethodInvoker(delegate
                            {
								m_ltpic_top_s0[nindex].DeleteImage();
								m_ltpic_bottom_s0[nindex].DeleteImage();
								m_ltpic_side1_s0[nindex].DeleteImage();
								m_ltpic_side1_s1[nindex].DeleteImage();
								m_ltpic_side2_s0[nindex].DeleteImage();
								m_ltpic_side2_s1[nindex].DeleteImage();
								m_ltpic_height_s0[nindex].DeleteImage();
								m_ltpic_height_s1[nindex].DeleteImage();
							}));

                            continue;
                        }

                        tsimage_info = m_dtid_to_image_info[ltid_image[nindex]];

                        this.Invoke(new MethodInvoker(delegate
                        {
							Image_Show(m_ltpic_top_s0[nindex],		tsimage_info.strjudge_top_s0,		tsimage_info.strimage_path_top_s0,		false, true);
                            Image_Show(m_ltpic_bottom_s0[nindex],	tsimage_info.strjudge_bottom_s0,	tsimage_info.strimage_path_bottom_s0,	false, true);
                            Image_Show(m_ltpic_side1_s0[nindex],	tsimage_info.strjudge_side1_s0,		tsimage_info.strimage_path_side1_s0,	false, true);
							Image_Show(m_ltpic_side1_s1[nindex],	tsimage_info.strjudge_side1_s1,		tsimage_info.strimage_path_side1_s1,	false, true);
							Image_Show(m_ltpic_side2_s0[nindex],	tsimage_info.strjudge_side2_s0,		tsimage_info.strimage_path_side2_s0,	false, true);
							Image_Show(m_ltpic_side2_s1[nindex],	tsimage_info.strjudge_side2_s1,		tsimage_info.strimage_path_side2_s1,	false, true);
							Image_Show(m_ltpic_height_s0[nindex],	tsimage_info.strjudge_height_s0,	tsimage_info.strimage_path_height_s0,	false, true);
							Image_Show(m_ltpic_height_s1[nindex],	tsimage_info.strjudge_height_s1,	tsimage_info.strimage_path_height_s1,	false, true);
                        }));


                    }
                }


                led_image_load.On = true;

                if (m_blog_write == true) m_log._Write("Final : " + m_xtime._Get_Progress_Time().ToString());
            }
            catch (Exception ex)
            {
                xUtility_Ex_Log._Write(m_log, ex, "[GUI]Operation_Image_Monitor.tmr_update_Tick() Fail");
            }
            finally
            {

            }
        }

		private void	Thread_Main(object oData)
		{
			while (true)
			{
				try
				{
					Thread.Sleep(500);

					m_blog_write = m_io._Equal(gi.me.dImage_Screen_Log_Use, gd.me.dImage_Screen_Log_Use.Yes) > 0;

					Update_Screen();
				}
				catch (Exception ex)
				{
					xUtility_Ex_Log._Write(m_log, ex, "Operation_Image_Monitor.Thread_Main() Fail");
				}
			}
		}



		private int		Get_Collection_ID(string strIO, teMODULE teModule, ref List<string> ltResult_Collection, ref List<string> ltResult_Image, out bool bCAN_Exist)
		{
			bCAN_Exist		= false;
			try
			{
				int ncol	= 0;
				if (m_ltimage_loading_module_io_name.Contains(strIO) == true)
				{
					foreach (string strid in m_io._Get_List(gm.SEQ, strIO))
					{
						ncol++;

						ltResult_Image.Add(strid);

						if (int.Parse(strid) > 0)	
						{
							bCAN_Exist							= true;

							tsID_TO_LOCATION tsid_to_location	= new tsID_TO_LOCATION();
							tsid_to_location.temodule			= teModule;
							tsid_to_location.ncol				= ncol;
							m_dtid_to_location[strid]			= tsid_to_location;

							if (ltResult_Collection.Contains(strid) != true) ltResult_Collection.Add(strid);
						}

						if (ncol >= xDefine.cCAN_HANDLING_COUNT_IN)	break;
					}
				}
				else
				{
					foreach (string strid in m_io._Get_List(gm.SEQ, strIO))
					{
						ncol++;

						if (int.Parse(strid) > 0)	
						{
							bCAN_Exist							= true;

							tsID_TO_LOCATION tsid_to_location	= new tsID_TO_LOCATION();
							tsid_to_location.temodule			= teModule;
							tsid_to_location.ncol				= ncol;
							m_dtid_to_location[strid]			= tsid_to_location;

							if (ltResult_Collection.Contains(strid) != true) ltResult_Collection.Add(strid);
						}

						if (ncol >= xDefine.cCAN_HANDLING_COUNT_IN)	break;
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "Operation_Image_Monitor.Get_Collection_ID({0}, {1}, {2}) Fail", strIO, ltResult_Collection.Count, ltResult_Image.Count);
			}
			return -1;
		}

		private void	Make_Image_Path(string strJudge, string strReason, string strPath_Front, string strPath_Back, teIMAGE_KEY_TEXT teImage_Key_Text, ref string strResult_Judge, ref string strResult_Path)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(strJudge) != true &&
					string.IsNullOrWhiteSpace(strReason) != true)
				{
					strResult_Judge	= strJudge;
					strResult_Path	= string.Format("{0}{1}_{2}_{3}{4}",
													strPath_Front,
													teImage_Key_Text,
													strJudge,
													strReason,
													strPath_Back);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "Operation_Image_Monitor.Make_Image_Path({0}, {1}, {2}, {3}, {4}) Fail", strJudge, strReason, strPath_Front, strPath_Back, teImage_Key_Text);
			}
		}

		private void	Chagne_Grid_Back_Color(EF.Controls.Grid pGrid, int nRow, int nCol, string strJudge, string strReason_Code)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(strJudge) != true									&&
					strJudge.Equals("OK", StringComparison.CurrentCultureIgnoreCase) != true	&&
					string.IsNullOrWhiteSpace(strReason_Code) != true							&&
					xCommon.m_dtreason_code_to_color.ContainsKey(strReason_Code) == true)	pGrid._set_cell_color_back(nRow, nCol, xCommon.m_dtreason_code_to_color[strReason_Code]);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "Operation_Image_Monitor.Chagne_Grid_Back_Color({0}, {1}, {2}, {3}, {4}) Fail", pGrid.Name, nRow, nCol, strJudge, strReason_Code);
			}
		}

        private void	pic_image_Click(object sender, EventArgs e)
        {
			try
			{
				int nindex = 0;
				PictureBox pic = (PictureBox)sender;
				for (nindex = 1; nindex <= xDefine.cCAN_HANDLING_COUNT_IN; nindex++)
				{
					if (pic.Name.IndexOf(string.Format("_{0:00}", nindex)) > 0)
					{
						nindex = nindex - 1;
						break;
					}
				}

				m_popup_image_large._Show(string.IsNullOrWhiteSpace(m_ltpic_top_s0[nindex].Tag.ToString()) == true ? "" : m_ltpic_top_s0[nindex].Tag.ToString(),
										  string.IsNullOrWhiteSpace(m_ltpic_bottom_s0[nindex].Tag.ToString()) == true ? "" : m_ltpic_bottom_s0[nindex].Tag.ToString(),
										  string.IsNullOrWhiteSpace(m_ltpic_height_s0[nindex].Tag.ToString()) == true ? "" : m_ltpic_height_s0[nindex].Tag.ToString(),
										  string.IsNullOrWhiteSpace(m_ltpic_height_s1[nindex].Tag.ToString()) == true ? "" : m_ltpic_height_s1[nindex].Tag.ToString(),
										  string.IsNullOrWhiteSpace(m_ltpic_side1_s0[nindex].Tag.ToString()) == true ? "" : m_ltpic_side1_s0[nindex].Tag.ToString(),
										  string.IsNullOrWhiteSpace(m_ltpic_side1_s1[nindex].Tag.ToString()) == true ? "" : m_ltpic_side1_s1[nindex].Tag.ToString(),
										  string.IsNullOrWhiteSpace(m_ltpic_side2_s0[nindex].Tag.ToString()) == true ? "" : m_ltpic_side2_s0[nindex].Tag.ToString(),
										  string.IsNullOrWhiteSpace(m_ltpic_side2_s1[nindex].Tag.ToString()) == true ? "" : m_ltpic_side2_s1[nindex].Tag.ToString());
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_Image_Monitor.pic_side_01_Click() Fail");
			}
		}

        private void	Image_Show(BufferedImageViewer pControl, string strJudge, string strFile_Path, bool bNG_Only_Show, bool bImage_Clear)
        {
			try
			{
				if (bImage_Clear == true) pControl.DeleteImage();

				if (string.IsNullOrWhiteSpace(strFile_Path) == false &&
					(ck_only_ng_show.Checked == false || strJudge.Equals("NG", StringComparison.CurrentCultureIgnoreCase) == true))
                {
					pControl.SetImage(strFile_Path);
				}
				else
					pControl.DeleteImage();

				if (string.IsNullOrWhiteSpace(strFile_Path) == false)
					pControl.ImagePath = string.Copy(strFile_Path);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_log, ex, "[GUI]Operation_Image_Monitor.SetImage() Fail");
			}
		}

		private void	tmr_update_Tick(object sender, EventArgs e)
		{
			Update_Screen();
		}

    }

	public class JSON_INSPECTION_DATA
	{
		public List<string>		can_id					{ get; set; }
		public List<string>		unique_id				{ get; set; }
		public List<string>		recipe_id				{ get; set; }
		public List<string>		lot_id					{ get; set; }
		public List<string>		tray_id					{ get; set; }
		public List<string>		unit_no					{ get; set; }
		
		public List<string>		judge_top1_s0			{ get; set; }
		public List<string>		judge_bottom1_s0			{ get; set; }
		public List<string>		judge_side1_s0			{ get; set; }
		public List<string>		judge_side1_s1			{ get; set; }
		public List<string>		judge_side2_s0			{ get; set; }
		public List<string>		judge_side2_s1			{ get; set; }
		public List<string>		judge_height1_s0			{ get; set; }
		public List<string>		judge_height1_s1			{ get; set; }

		public List<int>		reason_code_top1_s0		{ get; set; }
		public List<int>		reason_code_bottom1_s0	{ get; set; }
		public List<int>		reason_code_side1_s0	{ get; set; }
		public List<int>		reason_code_side1_s1	{ get; set; }
		public List<int>		reason_code_side2_s0	{ get; set; }
		public List<int>		reason_code_side2_s1	{ get; set; }
		public List<int>		reason_code_height1_s0	{ get; set; }
		public List<int>		reason_code_height1_s1	{ get; set; }

		public List<string>		reason_text_top1_s0		{ get; set; }
		public List<string>		reason_text_bottom1_s0	{ get; set; }
		public List<string>		reason_text_side1_s0	{ get; set; }
		public List<string>		reason_text_side1_s1	{ get; set; }
		public List<string>		reason_text_side2_s0	{ get; set; }
		public List<string>		reason_text_side2_s1	{ get; set; }
		public List<string>		reason_text_height1_s0	{ get; set; }
		public List<string>		reason_text_height1_s1	{ get; set; }
	}
}
