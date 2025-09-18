using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using EF.Factory;
using EF.GUI.Utility;
using EF.Utility;
using IO_INFO;



namespace GUI
{
    public partial class SVM_Control : UserControl
    {
        #region Define
        public enum DirectionImageValue
        {
            None,
            X,
            Y,
            Z,
            R1,
            R2,
        }

        public enum HomeDirectionValue
        {
            None,
            Plus,
            Minus,
        }

        public enum teUNIT_VEL
		{
			mm_per_sec = 0,
			degree_per_sec,
		}

		public enum teUNIT_DECEL_ACEL
		{
			mm_per_sec_2 = 0,
			msec,
        }
        #endregion

        #region Field
        private iIO m_io                                        = null;
        private iCommon_Log m_log                               = null;
		private teUNIT_VEL m_teunit_vel                         = teUNIT_VEL.mm_per_sec;
		private teUNIT_DECEL_ACEL m_teunit_decel_acel           = teUNIT_DECEL_ACEL.mm_per_sec_2;
        private DirectionImageValue m_DirectionImage;
        private HomeDirectionValue m_HomeDirection;
        private bool m_DirectionReverse;

        private int m_nindex                                    = 0;
        private bool m_buse_home                                = true;
        private bool m_bvisible_home_button                     = true;

        private string m_strio_current_position                 = "";
        private string m_strio_current_position_unknown_text    = "Unknown";
        #endregion

        #region Constructor
        public SVM_Control()
        {
            InitializeComponent();
            this.DirectionImage = DirectionImageValue.None;
            this.HomeDirection = HomeDirectionValue.None;
            this.DirectionReverse = false;
        }
        #endregion

        #region Property
        [Category("Title"), Description("표시이름")]
        public string _Title
        {
            get
            {
                return this.gb_Name.Text;
            }
            set
            {
                this.gb_Name.Text = value;
            }
        }
        
		[Category("IO_Link_Current_Position"), Description("Manager Current Position IO Link")]
        public string _IO_Link_Current_Position
        {
            get
            {
                return m_strio_current_position;
            }
            set
            {
                m_strio_current_position = value;
            }
        }
        
		[Category("IO_Link_Current_Position_Unknown_Text"), Description("Manager Current Position Unknown Text")]
        public string _IO_Link_Current_Position_Unknown_Text
        {
            get
            {
                return m_strio_current_position_unknown_text;
            }
            set
            {
                m_strio_current_position_unknown_text = value;
            }
        }

		[Category("Axis Num"), Description("축 번호")]
        public int _AxisNum
        {
            get
            {
                return this.m_nindex;
            }
            set
            {
                m_nindex = value;
            }
        }

        [Category("Use Clear Pos"), Description("클리어 포스 사용 유무")]
        public bool _UseClearPos
        {
            get
            {
                return this.btn_servo_clearpos.Visible;
            }
            set
            {
                this.btn_servo_clearpos.Visible = value;
            }
        }

        [Category("Use Home"), Description("홈 사용 유무")]
        public bool _UseHome
        {
            get
            {
                return m_buse_home;
            }
            set
            {
                led_svm_Home_State.Visible = value;
                btn_servo_home.Visible = value;
                m_buse_home = value;                
            }
        }

        [Category("MoveAbs Enabled"), Description("컨트롤 사용 여부")]
        public bool _Enabled_MoveAbs
        {
            get
            {
                return btn_servo_absolute.Enabled;
            }
            set
            {
                btn_servo_absolute.Enabled = value;
            }
        }

        [Category("CW Enabled"), Description("컨트롤 사용 여부")]
        public bool _Enabled_CW
        {
            get
            {
                return btn_CW.Enabled;
            }
            set
            {
                btn_CW.Enabled = value;
            }
        }

        [Category("CCW Enabled"), Description("컨트롤 사용 여부")]
        public bool _Enabled_CCW
        {
            get
            {
                return btn_CCW.Enabled;
            }
            set
            {
                btn_CCW.Enabled = value;
            }
        }

        [DefaultValue(DirectionImageValue.None)]
        [Category("Direction Image"), Description("SVM 방향 이미지 설정")]
        public DirectionImageValue DirectionImage
        {
            get
            {
                return this.m_DirectionImage; 
            }
            set 
            { 
                this.m_DirectionImage = value;
                this.SetDirectionImage();
            }
        }

        [DefaultValue(HomeDirectionValue.None)]
        [Category("Direction Image"), Description("SVM 홈 방향 설정")]
        public HomeDirectionValue HomeDirection
        {
            get { return this.m_HomeDirection; }
            set 
            { 
                this.m_HomeDirection = value;
                this.SetDirectionImage();
            }
        }

        [DefaultValue(false)]
        [Category("Direction Image"), Description("SVM 방향 안내 텍스트 반전 설정")]
        public bool DirectionReverse
        {
            get { return this.m_DirectionReverse; }
            set 
            { 
                this.m_DirectionReverse = value;
                this.SetDirectionImage();
            }
        }

        [Category("Setting Vel Unit"), Description("Velocity 단위 설정")]
        public teUNIT_DECEL_ACEL _Unit_Decel_Acel_
        {
            get
            {
                return m_teunit_decel_acel;
            }
            set
            {
                m_teunit_decel_acel = value;                

				if (m_teunit_decel_acel == teUNIT_DECEL_ACEL.mm_per_sec_2)	
				{
					lb_unit_acel.Text	= "mm/sec\u00B2";
					lb_unit_decel.Text	= "mm/sec\u00B2";
				}
				else
				{
					lb_unit_acel.Text	= "msec";
					lb_unit_decel.Text	= "msec";
				}
            }
        }

        [Category("Setting Vel Unit"), Description("Velocity 단위 설정")]
        public teUNIT_VEL _Unit_Vel
        {
            get
            {
                return m_teunit_vel;
            }
            set
            {
                m_teunit_vel = value;                

				if (m_teunit_vel == teUNIT_VEL.mm_per_sec)	lb_unit_vel.Text = "mm/sec";
				else										lb_unit_vel.Text = "degree/sec";
            }
        }

        public bool _VisibleHomeButton
        {
            get
            {
                return m_bvisible_home_button;
            }
            set
            {
                btn_servo_home.Visible = value;
                m_bvisible_home_button = value;
            }
        }



        #endregion

        #region Event Handler
        private void	SVM_Control_Load(object sender, EventArgs e)
        {
            try
            {
				if (m_teunit_decel_acel == teUNIT_DECEL_ACEL.mm_per_sec_2)	
				{
					lb_unit_acel.Text	= "mm/sec\u00B2";
					lb_unit_decel.Text	= "mm/sec\u00B2";
				}
				else
				{
					lb_unit_acel.Text	= "msec";
					lb_unit_decel.Text	= "msec";
				}

				if (m_teunit_vel == teUNIT_VEL.mm_per_sec)	lb_unit_vel.Text = "mm/sec";
				else										lb_unit_vel.Text = "degree/sec";

                if (this.DesignMode == true)
                    this.SetDirectionImage();
            }
            catch (Exception ex)
            {
                xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]SVM_Control.SVM_Control_Load({0}) Fail", this.Name);
            }

        }

        private void	mouse_down(object sender, MouseEventArgs e)
        {
            try
            {
                this.Current_Position_Unknown_Change();

                Button button	= sender as Button;
                if (rd_Jog.Checked)
                {
                    if (e.Button == MouseButtons.Left)
                    {
                        var dir = button.Tag.ToString();

                        m_io._Set(string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.aSVM_Set_Move_Vel_X, _AxisNum)), btn_servo_Vel.Text);
                        m_io._Set(string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.aSVM_Set_Move_Acc_X, _AxisNum)), btn_servo_Acel.Text);
                        m_io._Set(string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.aSVM_Set_Move_Dec_X, _AxisNum)), btn_servo_Dcel.Text);
                        m_io._Set(string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.doSVM_Control_Jog_X, _AxisNum)), dir == "CCW" ? gd.SEQ.doSVM_Control_Jog_X.Minus : gd.SEQ.doSVM_Control_Jog_X.Plus);
                    }
                       
                }
            }
            catch (Exception ex)
            {
                xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_IO_Motion_Loader.grid_svm__grid_event_mouse_down() Fail");
            }
        }

        private void	mouse_up(object sender, MouseEventArgs e)
        {
            try
            {
                if (rd_Jog.Checked)
                {
                    if(e.Button == MouseButtons.Left)
					{
						m_io._Set(string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.doSVM_Control_Jog_X, _AxisNum)), gd.SEQ.doSVM_Control_Jog_X.Stop);
					}
                }
                else
                {
                    var state = m_io._Get(gm.SEQ, string.Format(gi.SEQ.dSEQ_SVM_Status_X, _AxisNum));

                    if (state != gd.SEQ.dSEQ_SVM_Status_X.Run)
                    {
                        this.Current_Position_Unknown_Change();

                        Button button	= sender as Button;
                        var dir			= button.Tag.ToString();
                        var value		= double.Parse(btn_servo_position.Text);
                        var Mvalue		= Math.Abs(value);

                        if (dir.IndexOf("CCW") >= 0) Mvalue *= -1;

                        m_io._Set(gm.SEQ, string.Format(gi.SEQ.aSEQ_SVM_Move_Position_X, _AxisNum), Mvalue.ToString());    
						m_io._Set(gm.SEQ, string.Format(gi.SEQ.aSEQ_SVM_Move_Vel_X,	  _AxisNum), btn_servo_Vel.Text);
						m_io._Set(gm.SEQ, string.Format(gi.SEQ.aSEQ_SVM_Move_Acc_X,	  _AxisNum), btn_servo_Acel.Text);
						m_io._Set(gm.SEQ, string.Format(gi.SEQ.aSEQ_SVM_Move_Dec_X,	  _AxisNum), btn_servo_Dcel.Text);
                        m_io._Set(gm.SEQ, string.Format(gi.SEQ.dSEQ_SVM_Mode_X,		  _AxisNum), gd.SEQ.dSEQ_SVM_Mode_X.MoveRelManual);
                        m_io._Set(gm.SEQ, string.Format(gi.SEQ.dSEQ_SVM_Status_X,		  _AxisNum), gd.SEQ.dSEQ_SVM_Status_X.Run);
                    }
                }
            }
            catch (Exception ex)
            {
                xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Popup_IO_Motion_Loader.grid_svm__grid_event_mouse_up() Fail");
            }
        }

        private void    rd_Rel_CheckedChanged(object sender, EventArgs e)
        {
            btn_servo_absolute.Enabled = rd_Rel.Checked != true;
        }

		private void	SVM_Control_VisibleChanged(object sender, EventArgs e)
		{	
			if (m_io != null &&
				this.Visible == true)
			{
				Button_Interlock_CW_CCW();
			}
		}

		private void	btn_servo_Vel_TextChanged(object sender, EventArgs e)
		{
			Button_Interlock_CW_CCW();
		}
        #endregion

        #region Method
        private void	LanguageChange()
        {   
            try
			{
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]SVM_Control.LanguageChange({0}) Fail", this.Name);
			}
        }

        public void		Set_Start(Form basefrom, iIO io, iCommon_Log log)
        {
            try
            {
                m_io	= io;
                m_log	= log;



                xGU_Label xgu_label_alarm_no = new xGU_Label();
                xgu_label_alarm_no._Set_Start(basefrom, m_io, string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.siSVM_Alarm_No_X, _AxisNum)), lb_alarm_no, 100);

                xGU_Label xgu_label_servo_position = new xGU_Label();
                xgu_label_servo_position._Set_Start(basefrom, m_io, string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.aiSVM_Position_X, _AxisNum)), lb_servo_position, 100);

                xGU_Button xgu_button_servo_position = new xGU_Button();
                xgu_button_servo_position._Set_Start(basefrom, m_io, string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.aSEQ_SVM_Manual_Position_X, _AxisNum)), btn_servo_position, 100);

                xGU_Button xgu_button_servo_acel = new xGU_Button();
                xgu_button_servo_acel._Set_Start(basefrom, m_io, string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.aSEQ_SVM_Manual_Acc_X, _AxisNum)), btn_servo_Acel, 100);

                xGU_Button xgu_button_servo_dcel = new xGU_Button();
                xgu_button_servo_dcel._Set_Start(basefrom, m_io, string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.aSEQ_SVM_Manual_Dec_X, _AxisNum)), btn_servo_Dcel, 100);

                xGU_Button xgu_button_servo_vel = new xGU_Button();
                xgu_button_servo_vel._Set_Start(basefrom, m_io, string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.aSEQ_SVM_Manual_Vel_X, _AxisNum)), btn_servo_Vel, 100);


                
                xGU_Button_Seq_Status xgu_button_seq_servo_servo_on = new xGU_Button_Seq_Status();
				if (string.IsNullOrWhiteSpace(m_strio_current_position) != true &&
					string.IsNullOrWhiteSpace(m_strio_current_position_unknown_text) != true)	xgu_button_seq_servo_servo_on._Run_Before_Set_IO(m_io, string.Format("{0}+{1}", gm.SEQ, m_strio_current_position), m_strio_current_position_unknown_text);
                xgu_button_seq_servo_servo_on._Run_Before_Set_Mode(m_io, string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.dSEQ_SVM_Mode_X, _AxisNum)), gd.SEQ.dSEQ_SVM_Mode_X.ServoOn);
                xgu_button_seq_servo_servo_on._Set_Start(basefrom, m_io, string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.dSEQ_SVM_Status_X, _AxisNum)), btn_servo_servo_on, 100, Color.White, Color.Red, gd.SEQ.dSEQ_SVM_Status_X.Run, gd.SEQ.dSEQ_SVM_Status_X.Abort, "서보 On", "Servo On-Abort", "Servo On\nDo you want to execute ?");

                xGU_Button_Seq_Status xgu_button_seq_servo_servo_off = new xGU_Button_Seq_Status();
				if (string.IsNullOrWhiteSpace(m_strio_current_position) != true &&
					string.IsNullOrWhiteSpace(m_strio_current_position_unknown_text) != true)	xgu_button_seq_servo_servo_off._Run_Before_Set_IO(m_io, string.Format("{0}+{1}", gm.SEQ, m_strio_current_position), m_strio_current_position_unknown_text);
                xgu_button_seq_servo_servo_off._Run_Before_Set_Mode(m_io, string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.dSEQ_SVM_Mode_X, _AxisNum)), gd.SEQ.dSEQ_SVM_Mode_X.ServoOff);
                xgu_button_seq_servo_servo_off._Set_Start(basefrom, m_io, string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.dSEQ_SVM_Status_X, _AxisNum)), btn_servo_servo_off, 100, Color.White, Color.Red, gd.SEQ.dSEQ_SVM_Status_X.Run, gd.SEQ.dSEQ_SVM_Status_X.Abort, "서보 Off", "Servo Off-Abort", "Servo Off\nDo you want to execute ?");

                xGU_Button_Seq_Status xgu_button_seq_servo_home = new xGU_Button_Seq_Status();
                if (string.IsNullOrWhiteSpace(m_strio_current_position) != true &&
					string.IsNullOrWhiteSpace(m_strio_current_position_unknown_text) != true)	xgu_button_seq_servo_home._Run_Before_Set_IO(m_io, string.Format("{0}+{1}", gm.SEQ, m_strio_current_position), m_strio_current_position_unknown_text);
                xgu_button_seq_servo_home._Run_Before_Set_Mode(m_io, string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.dSEQ_SVM_Mode_X, _AxisNum)), gd.SEQ.dSEQ_SVM_Mode_X.Home);
                xgu_button_seq_servo_home._Set_Start(basefrom, m_io, string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.dSEQ_SVM_Status_X, _AxisNum)), btn_servo_home, 100, Color.White, Color.Red, gd.SEQ.dSEQ_SVM_Status_X.Run, gd.SEQ.dSEQ_SVM_Status_X.Abort, "홈", "Home-Abort", "Home\nDo you want to execute ?");

                xGU_Button_Seq_Status xgu_button_seq_servo_alarm = new xGU_Button_Seq_Status();
                xgu_button_seq_servo_alarm._Run_Before_Set_Mode(m_io, string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.dSEQ_SVM_Mode_X, _AxisNum)), gd.SEQ.dSEQ_SVM_Mode_X.AlarmReset);
                xgu_button_seq_servo_alarm._Set_Start(basefrom, m_io, string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.dSEQ_SVM_Status_X, _AxisNum)), btn_servo_alarm, 100, Color.White, Color.Red, gd.SEQ.dSEQ_SVM_Status_X.Run, gd.SEQ.dSEQ_SVM_Status_X.Abort, "알람해체", "Alarm Reset-Abort");
                
                xGU_Button_Seq_Status xgu_button_seq_servo_absolute = new xGU_Button_Seq_Status();
                if (string.IsNullOrWhiteSpace(m_strio_current_position) != true &&
					string.IsNullOrWhiteSpace(m_strio_current_position_unknown_text) != true)	xgu_button_seq_servo_absolute._Run_Before_Set_IO(m_io, string.Format("{0}+{1}", gm.SEQ, m_strio_current_position), m_strio_current_position_unknown_text);
                xgu_button_seq_servo_absolute._Run_Before_Set_IO_Copy(m_io, string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.aSEQ_SVM_Move_Acc_X, _AxisNum)), string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.aSEQ_SVM_Manual_Acc_X, _AxisNum)));
                xgu_button_seq_servo_absolute._Run_Before_Set_IO_Copy(m_io, string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.aSEQ_SVM_Move_Dec_X, _AxisNum)), string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.aSEQ_SVM_Manual_Dec_X, _AxisNum)));
                xgu_button_seq_servo_absolute._Run_Before_Set_IO_Copy(m_io, string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.aSEQ_SVM_Move_Vel_X, _AxisNum)), string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.aSEQ_SVM_Manual_Vel_X, _AxisNum)));
                xgu_button_seq_servo_absolute._Run_Before_Set_IO_Copy(m_io, string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.aSEQ_SVM_Move_Position_X, _AxisNum)), string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.aSEQ_SVM_Manual_Position_X, _AxisNum)));
                xgu_button_seq_servo_absolute._Run_Before_Set_Mode(m_io, string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.dSEQ_SVM_Mode_X, _AxisNum)), gd.SEQ.dSEQ_SVM_Mode_X.MoveAbsManual);               
                xgu_button_seq_servo_absolute._Set_Start(basefrom, m_io, string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.dSEQ_SVM_Status_X, _AxisNum)), btn_servo_absolute, 100, Color.White, Color.Red, gd.SEQ.dSEQ_SVM_Status_X.Run, gd.SEQ.dSEQ_SVM_Status_X.Abort, "절대위치이동", "Move Abs-Abort", "Move Absolute\nDo you want to execute ?");

                xGU_Button_Seq_Status xgu_button_seq_servo_Clear = new xGU_Button_Seq_Status();
                xgu_button_seq_servo_Clear._Run_Before_Set_Mode(m_io, string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.dSEQ_SVM_Mode_X, _AxisNum)), gd.SEQ.dSEQ_SVM_Mode_X.ClearPos);
                xgu_button_seq_servo_Clear._Set_Start(basefrom, m_io, string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.dSEQ_SVM_Status_X, _AxisNum)), btn_servo_clearpos, 100, Color.White, Color.Red, gd.SEQ.dSEQ_SVM_Status_X.Run, gd.SEQ.dSEQ_SVM_Status_X.Abort, "위치초기화", "Clear Pos-Abort");



                xGU_LED xgu_led_svm_limit_plus = new xGU_LED();
                xgu_led_svm_limit_plus._Set_Start(basefrom, m_io, string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.diSVM_Limit_Positive_X, _AxisNum)), led_svm_limit_plus, gd.SEQ.diSVM_Limit_Positive_X.Detect, Color.FromArgb(153, 255, 54), Color.Black, 100);

                xGU_LED xgu_led_svm_limit_minus = new xGU_LED();
                xgu_led_svm_limit_minus._Set_Start(basefrom, m_io, string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.diSVM_Limit_Negative_X, _AxisNum)), led_svm_limit_minus, gd.SEQ.diSVM_Limit_Negative_X.Detect, Color.FromArgb(153, 255, 54), Color.Black, 100);

                xGU_LED xgu_led_svm_servo_state = new xGU_LED();
                xgu_led_svm_servo_state._Set_Start(basefrom, m_io, string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.diSVM_ServoOn_X, _AxisNum)), led_svm_Servo_State, gd.SEQ.diSVM_ServoOn_X.Yes, Color.FromArgb(153, 255, 54), Color.Black, 100);

                xGU_LED xgu_led_svm_Alram_state = new xGU_LED();
                xgu_led_svm_Alram_state._Set_Start(basefrom, m_io, string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.diSVM_Alarm_X, _AxisNum)), led_svm_Alarm_State, gd.SEQ.diSVM_Alarm_X.NotAlarm, Color.Black, Color.Red, 100);

                xGU_LED xgu_led_svm_Home_state = new xGU_LED();
                xgu_led_svm_Home_state._Set_Start(basefrom, m_io, string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.diSVM_Home_X, _AxisNum)), led_svm_Home_State, gd.SEQ.diSVM_Home_X.Yes, Color.FromArgb(153, 255, 54), Color.Black, 100);

                xGU_LED xgu_led_svm_inpos_state = new xGU_LED();
                xgu_led_svm_inpos_state._Set_Start(basefrom, m_io, string.Format("{0}+{1}", gm.SEQ, string.Format(gi.SEQ.diSVM_Inposition_X, _AxisNum)), led_svm_InPos_State, gd.SEQ.diSVM_Inposition_X.Yes, Color.FromArgb(153, 255, 54), Color.Black, 100);

                this.SetDirectionImage();
            }
            catch (Exception ex)
            {
                xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]SVM_Control{}.SetIO({0}) Fail", this.Name);
            }
        }

        private void	Button_Interlock_CW_CCW()
		{
		}

        private void    SetDirectionImage()
        {
            #region Image
            switch (this.DirectionImage)
            {
                case DirectionImageValue.None:
                    this.pictureBox_Direction.BackgroundImage = null;
                    break;
                case DirectionImageValue.X:
                    this.pictureBox_Direction.BackgroundImage = Properties.Resources.motor_x;
                    break;
                case DirectionImageValue.Y:
                    this.pictureBox_Direction.BackgroundImage = Properties.Resources.motor_y;
                    break;
                case DirectionImageValue.Z:
                    this.pictureBox_Direction.BackgroundImage = Properties.Resources.motor_z;
                    break;
                case DirectionImageValue.R1:
                    this.pictureBox_Direction.BackgroundImage = Properties.Resources.motor_r1;
                    break;
                case DirectionImageValue.R2:
                    this.pictureBox_Direction.BackgroundImage = Properties.Resources.motor_r2;
                    break;
            }
            this.pictureBox_Direction.Visible = this.pictureBox_Direction.BackgroundImage != null;
            #endregion

            #region Label
            this.label_Plus_NoHome.Visible = this.label_Minus_NoHome.Visible = this.label_Plus_Home.Visible = this.label_Minus_Home.Visible = false;
            if (this.DirectionImage != DirectionImageValue.None)
            {
                this.label_Plus_NoHome.Visible  = this.HomeDirection != HomeDirectionValue.Plus;
                this.label_Minus_NoHome.Visible = this.HomeDirection != HomeDirectionValue.Minus;

                this.label_Plus_Home.Visible    = this.HomeDirection == HomeDirectionValue.Plus;
                this.label_Minus_Home.Visible   = this.HomeDirection == HomeDirectionValue.Minus;

                switch (this.DirectionImage)
                {
                    case DirectionImageValue.X:
                        this.Register_Image_Control(this.DirectionImage, true,      new Point(145, 100),    new Point(184, 100));
                        this.Register_Image_Control(this.DirectionImage, false,     new Point(150, 100),    new Point(196, 100));
                        break;
                    case DirectionImageValue.Y:
                        this.Register_Image_Control(this.DirectionImage, true,      new Point(183, 88),    new Point(167, 117));
                        this.Register_Image_Control(this.DirectionImage, false,     new Point(186, 87),    new Point(166, 120));
                        break;
                    case DirectionImageValue.Z:
                        this.Register_Image_Control(this.DirectionImage, true,      new Point(178, 117),    new Point(178, 83));
                        this.Register_Image_Control(this.DirectionImage, false,     new Point(177, 117),    new Point(177, 85));
                        break;
                    case DirectionImageValue.R1:         
                        this.Register_Image_Control(this.DirectionImage, true,      new Point(187, 79),     new Point(187, 121));
                        this.Register_Image_Control(this.DirectionImage, false,     new Point(187, 79),     new Point(187, 123));
                        break;
                    case DirectionImageValue.R2:
                        this.Register_Image_Control(this.DirectionImage, true,      new Point(187, 79),     new Point(187, 121));
                        this.Register_Image_Control(this.DirectionImage, false,     new Point(187, 79),     new Point(187, 123));
                        break;
                }
            }
            #endregion
        }

        private void    Register_Image_Control(DirectionImageValue direction, bool isHome, Point plus, Point minus)
        {
            Point pPlus, pMinus;

            if (this.DirectionReverse == true)
            {
                pPlus = minus;
                pMinus = plus;
            }
            else
            {
                pPlus = plus;
                pMinus = minus;
            }

            if (isHome == true)
            {
                this.label_Plus_Home.Location = pPlus;
                this.label_Minus_Home.Location = pMinus;
            }
            else
            {
                this.label_Plus_NoHome.Location = pPlus;
                this.label_Minus_NoHome.Location = pMinus;
            }
        }

        private void    Current_Position_Unknown_Change()
        {
            if (string.IsNullOrWhiteSpace(m_strio_current_position) != true &&
                string.IsNullOrWhiteSpace(m_strio_current_position_unknown_text) != true)
            {
                m_io._Set(gm.SEQ, m_strio_current_position, m_strio_current_position_unknown_text);
            }
        }
        #endregion
    }
}
