using System;
using System.Windows.Forms;
using System.Threading;
using EF.Log;
using EF.Utility;



namespace PRODUCTION_YIELD_MONITORING
{
	public partial class Popup_Progress : Form
	{
		private const int cROW_SHOW		= 25;
		private const int cROW_HIDE		= 0;



		private xLog m_xlog						= null;
		private Main m_main						= null;
		private xUtility_Time m_xtime			= new xUtility_Time();
		private Thread m_thread_progress_time	= null;

		private bool m_bcancel					= false;



		internal void	LanguageChange()
        {
			try
			{
				this.Text		= xLanguage.Get_Text("Popup_Progress");

				btn_cancel.Text = xLanguage.Get_Text("CANCEL");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Popup_Progress.LanguageChange() Fail");
			}
        }

		public			Popup_Progress()
		{
			InitializeComponent();
		}



		private void	Popup_Progress_VisibleChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.Visible == true)
				{
					if (m_thread_progress_time != null)
					{
						m_thread_progress_time.Abort();

						m_thread_progress_time = null;
					}

					m_xtime._Set_Start();

					m_thread_progress_time				= new Thread(new ParameterizedThreadStart(Thread_Progress_Time));
					m_thread_progress_time.IsBackground	= true;
					m_thread_progress_time.Start();
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Popup_Progress.Popup_Progress_VisibleChanged() Fail");
			}
		}



		public int		_Start(Main pMain, xLog pLog)
		{
			m_xlog		= pLog;

			try
			{
				m_main	= pMain;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Popup_Progress._Start() Fail");

				return -1;
			}

			return 1;
		}

		public int		_Show(int nMin, int nMax)
		{
			try
			{
				m_bcancel		= false;

				lb_info.Text	= "";
				pgb.Minimum		= nMin;
				pgb.Value		= nMin;
				pgb.Maximum		= nMax;

				this.Show(m_main);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Popup_Progress.Update_Data() Fail");

				return -1;
			}

			return 1;
		}

		public int		_Update_Data(string strInfo)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(strInfo) == true)	lb_info.Visible = false;
				else
				{
					lb_info.Visible	= true;
					lb_info.Text	= "     " + strInfo;
				}

				pgb.Value		+= 1;

				if (pgb.Value == pgb.Maximum)	
				{
					if (m_thread_progress_time != null)
					{
						m_thread_progress_time.Abort();

						m_thread_progress_time = null;
					}

					this.Hide();
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console._WriteLine(ex, "[PRODUCTION_YIELD_MONITORING]Popup_Progress.Update_Data() Fail");

				return -1;
			}

			return 1;
		}

		public int		_Check_Cancel()
		{
			try
			{
				if (m_bcancel == true)	return 1;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Popup_Progress._Check_Cancel() Fail");
			}

			return -1;
		}
		


		private void	btn_cancel_Click(object sender, EventArgs e)
		{
			try
			{
				m_bcancel = true;

				if (m_thread_progress_time != null)
				{
					m_thread_progress_time.Abort();

					m_thread_progress_time = null;
				}

				this.Hide();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(this, m_xlog, ex, "[PRODUCTION_YIELD_MONITORING]Popup_Progress.btn_cancel_Click() Fail");
			}
		}



		private void	Thread_Progress_Time(object oData)
		{
			while (true)
			{
				try
				{
					xUtility_Ex_Console._WriteLine(DateTime.Now.ToString());
					int nprogress_time = m_xtime._Get_Progress_Time();
					this.Invoke(new MethodInvoker(delegate {	lb_time.Text = string.Format("     {0}.{1:000} sec", nprogress_time / 1000, nprogress_time % 1000);	}));	
				}
				catch (Exception ex)
				{
					xUtility_Ex_Console._WriteLine(ex, "[PRODUCTION_YIELD_MONITORING]Popup_Progress.Thread_Progress_Time() Fail");
				}

				Thread.Sleep(33);
			}
		}
	}
}
