using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using EF.Factory;
using EF.GUI.Utility;
using EF.Utility;



namespace GUI
{
    public partial class Cylinder_Control : UserControl
    {
        private iIO m_io			= null;
        private iCommon_Log m_log	= null;
        private Timer RepeatTimer;
        
		private string[] INPUT_LEFT, INPUT_RIGHT, OUTPUT_LEFT, OUTPUT_RIGHT;
        private bool RepeatShow = true, isLeft = true, isSingleActing = false;
        private string[] OutputValues = { "On", "Off" };
        private string OutputValue1 = "On", OutputValue2 = "Off";



        [Category("Input Left"), Description("왼쪽에서 사용될 IO Input")]     
        public string[] _INPUT_LEFT
        {
            get
            {
                return INPUT_LEFT;
            }
            set
            {
                INPUT_LEFT = value;
            }
        }

        [Category("Input Right"), Description("오른쪽에서 사용될 IO Input")]
        public string[] _INPUT_RIGHT
        {
            get
            {
                return INPUT_RIGHT;
            }
            set
            {
                INPUT_RIGHT = value;
            }
        }

        [Category("Output Left"), Description("왼쪽에서 사용될 IO Output")]
        public string[] _OUTPUT_LEFT
        {
            get
            {
                return OUTPUT_LEFT;
            }
            set
            {
                OUTPUT_LEFT = value;
            }
        }

        [Category("Output Right"), Description("오른쪽에서 사용될 IO Output")]
        public string[] _OUTPUT_RIGHT
        {
            get
            {
                return OUTPUT_RIGHT;
            }
            set
            {
                OUTPUT_RIGHT = value;
            }
        }

        [Category("Output Value"), Description("Output Value")]
        public string[] _OUTPUT_VALUES
        {
            get
            {
                return OutputValues;
            }
            set
            {
                OutputValues = value;
            }
        }


        [Category("Left Title"), Description("왼쪽 버튼 Text")]
        public string _Title_Left
        {
            get
            {
                return cylinder_Left_Button1.btn_Left_ON.Text;
            }
            set
            {
                cylinder_Left_Button1.btn_Left_ON.Text = value.Replace("\\n", "\n");
            }
        }

        [Category("Right Title"), Description("오른쪽 버튼 Text")]
        public string _Title_Right
        {
            get
            {
                return cylinder_Right_Button1.btn_Right_ON.Text;
            }
            set
            {
                cylinder_Right_Button1.btn_Right_ON.Text = value.Replace("\\n", "\n");
            }
        }


        [Category("Right Title"), Description("Repeat Control Show")]
        public bool _Repeat_Show
        {
            get
            {
                return RepeatShow;
            }
            set
            {
                if (value)
                {
                    this.Height += 20;
                    tableLayoutPanel2.RowStyles[1].Height = 20;
                }
                else
                {
                    if (this.Height > 20)	this.Height -= 20;
                    tableLayoutPanel2.RowStyles[1].Height = 0;
                }
               
                RepeatShow = value;
            }
        }

        [Category("Single Acting Mode"), Description("단동이면 true")]
        public bool _SingleActing
        {
            get
            {
                return isSingleActing;
            }
            set
            {
                isSingleActing = value;
                cylinder_Right_Button1.pn_Right_Out.Visible = !value;
            }
        }



        public			Cylinder_Control()
        {
            InitializeComponent();
            RepeatTimer = new Timer();
            RepeatTimer.Tick += RepeatTimer_Tick;
        }

        private void	RepeatTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                if (isLeft)
                {
                    if (_SingleActing)
                    {
                        foreach (var output in _OUTPUT_LEFT)	m_io._Set(output, OutputValue1);
                    }
                    else
                    {
                        foreach (var output in _OUTPUT_RIGHT)	m_io._Set(output, OutputValue2);
                        foreach (var output in _OUTPUT_LEFT)	m_io._Set(output, OutputValue1);
                    }
                   
                    isLeft = false;
                }
                else
                {
                    if (_SingleActing)
                    {
                        foreach (var output in _OUTPUT_LEFT)	m_io._Set(output, OutputValue2);
                    }
                    else
                    {
                        foreach (var output in _OUTPUT_LEFT)	m_io._Set(output, OutputValue2);
                        foreach (var output in _OUTPUT_RIGHT)	m_io._Set(output, OutputValue1);
                    }

                    isLeft = true;
                }
            }
            catch (Exception ex)
            {
                xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]CylinderI2O2_Control.RepeatTimer_Tick({0}) Fail", this.Name);
            }
        }

        public void		Set_Start(Form basefrom, iIO io, iCommon_Log log)
        {
            try
            {
                m_io = io;
                m_log = log;


                //string[] strINPUT_LEFT = new string[_INPUT_LEFT.Length];
                //string[] strINPUT_RIGHT = new string[_INPUT_RIGHT.Length];
                //string[] strOUTPUT_LEFT = new string[_OUTPUT_LEFT.Length];
                //string[] strOUTPUT_RIGHT = new string[_OUTPUT_RIGHT.Length];

                if (_OUTPUT_VALUES.Length > 1)
                {
                    OutputValue1 = _OUTPUT_VALUES[0];
                    OutputValue2 = _OUTPUT_VALUES[1];
                }


                EF.Controls.LED beforeled = cylinder_Left_Button1.led_Left_Input;
                if (_INPUT_LEFT != null && 
					_INPUT_LEFT.Length > 0)
                {
						for (int i = 0; i < _INPUT_LEFT.Length; i++)
						{
							_INPUT_LEFT[i] = _INPUT_LEFT[i].Contains("SEQ+") ? _INPUT_LEFT[i] : "SEQ+" + _INPUT_LEFT[i];
							
                        xGU_LED xgu_led_cylinder_Input_Left = new xGU_LED();
							if (i == 0)
							{
								xgu_led_cylinder_Input_Left._Set_Start(basefrom, m_io, _INPUT_LEFT[i], cylinder_Left_Button1.led_Left_Input, OutputValue1, Color.FromArgb(153, 255, 54), Color.Black, 100);
								toolTip1.SetToolTip(cylinder_Left_Button1.led_Left_Input, _INPUT_LEFT[i]);
							}
							else
							{
								EF.Controls.LED led = new EF.Controls.LED();
								cylinder_Left_Button1.Controls.Add(led);
								led.SetBounds(beforeled.Right, beforeled.Top, beforeled.Width, beforeled.Height);
								led.BringToFront();
								xgu_led_cylinder_Input_Left._Set_Start(basefrom, m_io, _INPUT_LEFT[i], led, OutputValue1, Color.FromArgb(153, 255, 54), Color.Black, 100);
								beforeled = led;
								toolTip1.SetToolTip(led, _INPUT_LEFT[i]);
							}
						}
                }
                else	cylinder_Left_Button1.led_Left_Input.Visible = false;

                beforeled = cylinder_Right_Button1.led_Right_Input;
                if (_INPUT_RIGHT != null && 
					_INPUT_RIGHT.Length > 0)
                {
						for (int i = 0; i < _INPUT_RIGHT.Length; i++)
						{
							_INPUT_RIGHT[i] = _INPUT_RIGHT[i].Contains("SEQ+") ? _INPUT_RIGHT[i] : "SEQ+" + _INPUT_RIGHT[i];

							xGU_LED xgu_led_cylinder_Input_Right = new xGU_LED();
							if (i == 0)
							{
								xgu_led_cylinder_Input_Right._Set_Start(basefrom, m_io, _INPUT_RIGHT[i], cylinder_Right_Button1.led_Right_Input, OutputValue1, Color.FromArgb(153, 255, 54), Color.Black, 100);
								toolTip1.SetToolTip(cylinder_Right_Button1.led_Right_Input, _INPUT_RIGHT[i]);
							}
							else
							{
								EF.Controls.LED led = new EF.Controls.LED();
								cylinder_Right_Button1.Controls.Add(led);
								led.SetBounds(beforeled.Left - beforeled.Width, beforeled.Top, beforeled.Width, beforeled.Height);
								led.BringToFront();
								xgu_led_cylinder_Input_Right._Set_Start(basefrom, m_io, _INPUT_RIGHT[i], led, OutputValue1, Color.FromArgb(153, 255, 54), Color.Black, 100);
								beforeled = led;
								toolTip1.SetToolTip(led, _INPUT_RIGHT[i]);
							}
						}
                }
                else	cylinder_Right_Button1.led_Right_Input.Visible = false;

                Panel beforepanel = cylinder_Left_Button1.pn_Left_Out;
                if (_OUTPUT_LEFT != null && 
					_OUTPUT_LEFT.Length > 0)
                {
						for (int i = 0; i < _OUTPUT_LEFT.Length; i++)
						{
							_OUTPUT_LEFT[i] = _OUTPUT_LEFT[i].Contains("SEQ+") ? _OUTPUT_LEFT[i] : "SEQ+" + _OUTPUT_LEFT[i];

							xGU_Panel_LED xGU_Panel_LED_Output_Left = new xGU_Panel_LED();
							if (i == 0)
							{
								xGU_Panel_LED_Output_Left._Set_Start(basefrom, m_io, _OUTPUT_LEFT[i], cylinder_Left_Button1.pn_Left_Out, OutputValue1, Color.FromArgb(153, 255, 54), Color.Black, 100);
								toolTip1.SetToolTip(cylinder_Left_Button1.pn_Left_Out, _OUTPUT_LEFT[i]);
							}
							else
							{
								Panel pnl = new Panel();
								cylinder_Left_Button1.Controls.Add(pnl);
								pnl.SetBounds(beforepanel.Right, beforepanel.Top, beforepanel.Width, beforepanel.Height);
								pnl.BorderStyle = BorderStyle.FixedSingle;
								pnl.BringToFront();
								xGU_Panel_LED_Output_Left._Set_Start(basefrom, m_io, _OUTPUT_LEFT[i], pnl, OutputValue1, Color.FromArgb(153, 255, 54), Color.Black, 100);
								beforepanel = pnl;
								toolTip1.SetToolTip(pnl, _OUTPUT_LEFT[i]);
							}

						}
                }
                else	cylinder_Left_Button1.pn_Left_Out.Visible = false;



                beforepanel = cylinder_Right_Button1.pn_Right_Out;
                
                if (!_SingleActing)
                {
                    if (_OUTPUT_RIGHT != null && _OUTPUT_RIGHT.Length > 0)
                    {
							for (int i = 0; i < _OUTPUT_RIGHT.Length; i++)
							{
								_OUTPUT_RIGHT[i] = _OUTPUT_RIGHT[i].Contains("SEQ+") ? _OUTPUT_RIGHT[i] : "SEQ+" + _OUTPUT_RIGHT[i];

								xGU_Panel_LED xGU_Panel_LED_Output_Right = new xGU_Panel_LED();
								if (i == 0)
								{
									xGU_Panel_LED_Output_Right._Set_Start(basefrom, m_io, _OUTPUT_RIGHT[i], cylinder_Right_Button1.pn_Right_Out, OutputValue1, Color.FromArgb(153, 255, 54), Color.Black, 100);
									toolTip1.SetToolTip(cylinder_Right_Button1.pn_Right_Out, _OUTPUT_RIGHT[i]);
								}
								else
								{
									Panel pnl = new Panel();
									cylinder_Right_Button1.Controls.Add(pnl);
									pnl.SetBounds(beforepanel.Left - beforepanel.Width, beforepanel.Top, beforepanel.Width, beforepanel.Height);
									pnl.BorderStyle = BorderStyle.FixedSingle;
									pnl.BringToFront();
									xGU_Panel_LED_Output_Right._Set_Start(basefrom, m_io, _OUTPUT_RIGHT[i], pnl, OutputValue1, Color.FromArgb(153, 255, 54), Color.Black, 100);
									beforepanel = pnl;
									toolTip1.SetToolTip(pnl, _OUTPUT_RIGHT[i]);
								}
							}
                    }
                    else	cylinder_Right_Button1.pn_Right_Out.Visible = false;
                }    

                
                cylinder_Left_Button1.btn_Left_ON.Click += btn_Left_ON_Click;
                cylinder_Right_Button1.btn_Right_ON.Click += btn_Right_ON_Click;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]CylinderI2O2_Control.SetIO({0}) Fail", this.Name);
            }
        }

        private void	btn_Left_ON_Click(object sender, EventArgs e)
        {
            try
            {  
                if (isSingleActing)
                {
                    foreach (var output in _OUTPUT_LEFT)	m_io._Set(output, OutputValue1);
                }
                else
                {
                    foreach (var output in _OUTPUT_RIGHT)	m_io._Set(output, OutputValue2);
                    foreach (var output in _OUTPUT_LEFT)	m_io._Set(output, OutputValue1);
                }
            }
            catch (Exception ex)
            {
                xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]CylinderI2O2_Control.btn_Left_ON_Click({0}) Fail", this.Name);
            }
        }

        private void	btn_Right_ON_Click(object sender, EventArgs e)
        {
            try
            {
                if (_SingleActing)
                {
                    foreach (var output in _OUTPUT_LEFT)	m_io._Set(output, OutputValue2);
                }
                else
                {
                    foreach (var output in _OUTPUT_LEFT)	m_io._Set(output, OutputValue2);
                    foreach (var output in _OUTPUT_RIGHT)	m_io._Set(output, OutputValue1);
                }
            }
            catch (Exception ex)
            {
                xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]CylinderI2O2_Control.btn_Right_ON_Click({0}) Fail", this.Name);
            }
        }
        
        private void	btn_RepeatTime_Set_Click(object sender, EventArgs e)
        {

            try
            {
                EF.Part.xPart_Analog xPart_Digital = new EF.Part.xPart_Analog();
                string value = "";
				if (xPart_Digital._Show("Repeate Time", "1", "0", "100", 3, out value) == EF.Part.xPart_Analog.teRESULT.OK)	btn_RepeatTime_Set.Text = value;
            }
            catch (Exception ex)
            {
                xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]CylinderI2O2_Control.btn_RepeatTime_Click({0}) Fail", this.Name);
            }
        }

        private void	btn_Repeat_Click(object sender, EventArgs e)
        {
            try
            {
                if (btn_Repeat.BackColor == Color.FromArgb(70, 70, 70))
                {
                    btn_Repeat.BackColor = Color.Red;
                    double dvalue = Convert.ToDouble(btn_RepeatTime_Set.Text) * 1000;
                    RepeatTimer.Interval = (int)dvalue;
                    RepeatTimer.Start();
                }
                else
                {
                    btn_Repeat.BackColor = Color.FromArgb(70, 70, 70);
                    RepeatTimer.Stop();
                }
            }
            catch (Exception ex)
            {
                xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]CylinderI2O2_Control.btn_Repeat_Click({0}) Fail", this.Name);
            }
        }

		private void	cylinder_Left_Button1_Load(object sender, EventArgs e)
		{

		}
	}
}
