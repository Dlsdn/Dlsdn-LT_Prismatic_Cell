using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Xml;
using EF.GUI.Utility;
using EF.Factory;
using EF.Part;
using EF.Utility;
using IO_INFO;



namespace GUI
{
	public partial class Popup_IO_DeviceNet : Form
	{
		public  struct tsIO_TYPE
        {
            public  const string DIGITAL_INPUT					= "di";
            public  const string DIGITAL_OUTPUT					= "do";
            public  const string ANALOG_INPUT					= "ai";
            public  const string ANALOG_OUTPUT					= "ao";
            public  const string STRING_INPUT					= "si";
            public  const string STRING_OUTPUT					= "so";
        }

		struct tsIO_CONFIG
        {
            public  const string ELEMENT_MAIN					= "io_list";
            public  const string ELEMENT_SUB_VIRTUAL			= "virtual";
            public  const string ELEMENT_SUB_REAL				= "real";
			public  const string ELEMENT_SUB_READ_IO_ORDER		= "read_io_order";
            public  const string ATTRIBUTE_TYPE					= "type";
            public  const string ATTRIBUTE_NAME					= "name";
			public  const string ATTRIBUTE_ONLINE_IDENTIFIER	= "online_identifier";
            public  const string ATTRIBUTE_DESCRIPTOR			= "descriptor";
            public  const string ATTRIBUTE_UNIT					= "unit";
            public  const string ATTRIBUTE_RECORD				= "record";
            public  const string ATTRIBUTE_RECORD_FOLDER		= "record_folder";
            public  const string ATTRIBUTE_OPTION				= "option";
            public  const string ATTRIBUTE_LOG_LIST				= "log_list";
            public  const string ATTRIBUTE_MIN					= "min";
            public  const string ATTRIBUTE_MAX					= "max";
            public  const string ATTRIBUTE_DECIMAL				= "decimal";
            public  const string ATTRIBUTE_LOOKUP				= "lookup";
        }

		private struct tsIO_INFO
		{
			public int			nrow; 
			public string		strtitle;
			public string		strio;
			public string		straddress;
			public List<string> ltdescriptor;
		}



		private iIO m_io									= null;
		private iDescriptor m_descriptor					= null;
		private iCommon_Log m_log							= null;

		private List<tsIO_INFO> m_ltio_input				= new List<tsIO_INFO>();
		private List<tsIO_INFO> m_ltio_output				= new List<tsIO_INFO>();
		private Dictionary<int, tsIO_INFO> m_dtio_output	= new Dictionary<int, tsIO_INFO>();
	


		public			Popup_IO_DeviceNet()
		{
			InitializeComponent();
		}



		public void		Set_Start(iFactory piFactory, string strXML_File)
		{
			m_log = piFactory._Get_Handle_Common_Log("gui_exception");

			XmlTextReader xml_reader = null;
			try
			{
				m_io			= piFactory._Get_Handle_IO();
				m_descriptor	= piFactory._Get_Handle_Descriptor();

				string strpath_file;
				xUtility_Path xpath = new xUtility_Path();
				xpath._Make_Path(strXML_File, out strpath_file);
				if (xpath._Is_File(strpath_file) < 0) throw new Exception(string.Format("Path file : {0}\nFile not exist", strpath_file));

				int nindex;
				string strvalue;
				bool bio_type_input = false;
				xml_reader = new XmlTextReader(strpath_file);
				while (xml_reader.Read())
				{
					if		(xml_reader.NodeType == XmlNodeType.Element)
					{
						if		(xml_reader.Name.Equals(tsIO_CONFIG.ELEMENT_MAIN, StringComparison.CurrentCultureIgnoreCase) == true				||
								 xml_reader.Name.Equals(tsIO_CONFIG.ELEMENT_SUB_VIRTUAL, StringComparison.CurrentCultureIgnoreCase) == true			||
								 xml_reader.Name.Equals(tsIO_CONFIG.ELEMENT_SUB_READ_IO_ORDER, StringComparison.CurrentCultureIgnoreCase) == true	||
								 xml_reader.Name.Equals(tsIO_CONFIG.ELEMENT_SUB_READ_IO_ORDER, StringComparison.CurrentCultureIgnoreCase) == true) continue;
						else if (xml_reader.Name.Equals(tsIO_CONFIG.ELEMENT_SUB_REAL, StringComparison.CurrentCultureIgnoreCase) == true)
						{
							tsIO_INFO tsio_info = new tsIO_INFO();
							for (nindex = 0; nindex < xml_reader.AttributeCount; nindex++)
							{
								xml_reader.MoveToAttribute(nindex);
								strvalue = xml_reader.Value.Replace('\t', ' ').Trim();
								if		(xml_reader.Name.Equals(tsIO_CONFIG.ATTRIBUTE_TYPE, StringComparison.CurrentCultureIgnoreCase) == true)
								{
									if		(strvalue.Equals(tsIO_TYPE.DIGITAL_INPUT, StringComparison.CurrentCultureIgnoreCase) == true)	bio_type_input = true;
									else if (strvalue.Equals(tsIO_TYPE.DIGITAL_OUTPUT, StringComparison.CurrentCultureIgnoreCase) == true)	bio_type_input = false;
									else																									break;
								}
								else if (xml_reader.Name.Equals(tsIO_CONFIG.ATTRIBUTE_NAME, StringComparison.CurrentCultureIgnoreCase) == true)
								{
									if (bio_type_input == true)
									{
										tsio_info.nrow		= m_ltio_input.Count + 1;
										tsio_info.strtitle	= strvalue.Replace("diIO_", "").Replace("_", " ");
										tsio_info.strio		= strvalue;
									}
									else
									{
										tsio_info.nrow		= m_ltio_output.Count + 1;
										tsio_info.strtitle	= strvalue.Replace("doIO_", "").Replace("_", " ");
										tsio_info.strio		= strvalue;
									}
								}
								else if (xml_reader.Name.Equals(tsIO_CONFIG.ATTRIBUTE_DESCRIPTOR, StringComparison.CurrentCultureIgnoreCase) == true)
								{
									m_descriptor._Get_Info(string.Format("{0}^{1}", gm.SEQ, strvalue), out tsio_info.ltdescriptor);
								}
								else if (xml_reader.Name.Equals(tsIO_CONFIG.ATTRIBUTE_OPTION, StringComparison.CurrentCultureIgnoreCase) == true)
                                {
									tsio_info.straddress = strvalue.Trim().Replace(" ", "").Replace(",", ":");
									if (bio_type_input == true) m_ltio_input.Add(tsio_info);
									else
									{
										m_ltio_output.Add(tsio_info);
										m_dtio_output[tsio_info.nrow] = tsio_info;
									}
								}
								else if (xml_reader.Name.Equals(tsIO_CONFIG.ATTRIBUTE_ONLINE_IDENTIFIER, StringComparison.CurrentCultureIgnoreCase) == true	||
										 xml_reader.Name.Equals(tsIO_CONFIG.ATTRIBUTE_UNIT, StringComparison.CurrentCultureIgnoreCase) == true				||
										 xml_reader.Name.Equals(tsIO_CONFIG.ATTRIBUTE_LOG_LIST, StringComparison.CurrentCultureIgnoreCase) == true			||
										 xml_reader.Name.Equals(tsIO_CONFIG.ATTRIBUTE_MIN, StringComparison.CurrentCultureIgnoreCase) == true				||
										 xml_reader.Name.Equals(tsIO_CONFIG.ATTRIBUTE_MAX, StringComparison.CurrentCultureIgnoreCase) == true				||
										 xml_reader.Name.Equals(tsIO_CONFIG.ATTRIBUTE_DECIMAL, StringComparison.CurrentCultureIgnoreCase) == true			||
										 xml_reader.Name.Equals(tsIO_CONFIG.ATTRIBUTE_LOOKUP, StringComparison.CurrentCultureIgnoreCase) == true			||
										 xml_reader.Name.Equals(tsIO_CONFIG.ATTRIBUTE_RECORD, StringComparison.CurrentCultureIgnoreCase) == true			||
										 xml_reader.Name.Equals(tsIO_CONFIG.ATTRIBUTE_RECORD_FOLDER, StringComparison.CurrentCultureIgnoreCase) == true) continue;
								else										throw new Exception(string.Format("Format fail : {0}={1}", xml_reader.Name, xml_reader.Value));
							}
						}
						else												throw new Exception(string.Format("Format fail : {0}={1}", xml_reader.Name, xml_reader.Value));
					}
					else if (xml_reader.NodeType == XmlNodeType.Text)		throw new Exception(string.Format("Format fail : {0}={1}", xml_reader.Name, xml_reader.Value));
					else if (xml_reader.NodeType == XmlNodeType.EndElement)	break;
				}

				xml_reader.Close();
				xml_reader = null;

				grid_input._Count_Row = m_ltio_input.Count + 1;
				foreach (tsIO_INFO tsio_info in m_ltio_input)
				{
					grid_input._set_cell_text(tsio_info.nrow, 0, string.Format("DI{0:0000} [{1}]", tsio_info.nrow - 1, tsio_info.straddress));
					grid_input._set_cell_text(tsio_info.nrow, 1, tsio_info.strtitle);
					grid_input._row_height(tsio_info.nrow, 25);
				}

				grid_output._Count_Row = m_ltio_output.Count + 1;
				foreach (tsIO_INFO tsio_info in m_ltio_output)
				{
					grid_output._set_cell_text(tsio_info.nrow, 0, string.Format("DO{0:0000} [{1}]", tsio_info.nrow - 1, tsio_info.straddress));
					grid_output._set_cell_text(tsio_info.nrow, 1, tsio_info.strtitle);
					grid_output._row_height(tsio_info.nrow, 25);
				}
			}
			catch (Exception ex)
			{
				int nfile_line = 0;
				if (xml_reader != null)
				{
					nfile_line = xml_reader.LineNumber;
					xml_reader.Close();
				}
				if (nfile_line == 0)	xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_IO_DeviceNet.Set_Start() Fail");
				else					xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_IO_DeviceNet.Set_Start() Fail\nXML File Line No : {0}", nfile_line);
			}
		}
			


		private void	Popup_IO_DeviceNet_VisibleChanged(object sender, EventArgs e)
		{
			try
			{
				tmr_update.Enabled = this.Visible;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_IO_DeviceNet.Popup_IO_DeviceNet_VisibleChanged() Fail");
			}
		}



		private void	grid_output__grid_event_click(object sender, SourceGrid2.PositionEventArgs e)
		{
			try
			{
				if (e.Position.Row > 0 &&
					e.Position.Column == 2)
				{
					if (m_dtio_output.ContainsKey(e.Position.Row) == true)
					{
						string strvalue;
						xPart_Digital xpart = new xPart_Digital();
						tsIO_INFO tsio_info = m_dtio_output[e.Position.Row];
						if (xpart._Show(tsio_info.strio, tsio_info.ltdescriptor, grid_output._get_button_text(e.Position.Row, e.Position.Column), out strvalue) == xPart_Digital.teRESULT.OK)
						{
							m_io._Set(gm.SEQ, tsio_info.strio, strvalue);
							grid_output._set_button_text(e.Position.Row, e.Position.Column, strvalue);
						}
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_IO_DeviceNet.grid_output__grid_event_click() Fail");
			}
		}



		private void	btn_close_Click(object sender, EventArgs e)
		{
			try
			{
				this.Hide();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_IO_DeviceNet.btn_close_Click() Fail");
			}
		}



		private void	tmr_update_Tick(object sender, EventArgs e)
		{
			try
			{
				
				grid_input._grid_redraw(false);
				string strvalue = "";
				foreach (tsIO_INFO tsio_info in m_ltio_input)
				{
					strvalue = m_io._Get(gm.SEQ, tsio_info.strio);
					grid_input._set_cell_text(tsio_info.nrow, 2, strvalue);
					grid_input._set_cell_color_back(tsio_info.nrow, 2, tsio_info.ltdescriptor[1] == strvalue ? Color.YellowGreen : Color.White);
				}
				grid_input._grid_redraw(true);

				grid_output._grid_redraw(false);
				foreach (tsIO_INFO tsio_info in m_ltio_output)
				{
					strvalue = m_io._Get(gm.SEQ, tsio_info.strio);
					grid_output._set_button_text(tsio_info.nrow, 2, strvalue);
					grid_output._set_button_color_back(tsio_info.nrow, 2, tsio_info.ltdescriptor[1] == strvalue ? Color.YellowGreen : Color.FromArgb(230, 230, 230));
					//grid_output._set_button_color_fore(tsio_info.nrow, 2, tsio_info.ltdescriptor[1] == strvalue ? Color.Green : Color.Black);
				}
				grid_output._grid_redraw(true);
			}
			catch (Exception ex)
			{
				grid_input._grid_redraw(true);
				grid_output._grid_redraw(true);
				tmr_update.Enabled = false;
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_IO_DeviceNet.tmr_update_Tick() Fail");
			}
		}
	}
}
