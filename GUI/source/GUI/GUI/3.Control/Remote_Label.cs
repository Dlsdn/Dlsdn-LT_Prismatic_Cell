using System;
using System.Diagnostics;
using System.Windows.Forms;
using EF.Utility;



namespace GUI
{    
    public class Remote_Label : Label
    {
        private Process m_process;

        private string m_strip = "", m_struser = "", m_strpassword = "", m_strport = "3389";



        public void Remote_Connection_Info(string strUser, string strPassword, string strIP, string strPort = "3389")
        {
            m_strip			= strIP;
            m_struser		= strUser;
            m_strpassword	= strPassword;
            m_strport		= strPort;
        }

        public void Remote_Connection()
        {
            try
            {
                if (m_process != null && m_process.HasExited == false)	m_process.Kill();

				m_process						= new Process();
				m_process.StartInfo.FileName	= Environment.ExpandEnvironmentVariables(@"%SystemRoot%\system32\cmdkey.exe");
				m_process.StartInfo.Arguments	= $"/add:TERMSRY/{m_strip} / user: {m_struser} /pass:{m_strpassword}";
				m_process.Start();

				m_process.StartInfo.FileName	= Environment.ExpandEnvironmentVariables(@"%SystemRoot%\system32\mstsc.exe");
				m_process.StartInfo.Arguments	= $"/v {m_strip}:{m_strport}";
				m_process.Start();
			}
            catch (Exception ex)
            {
				xUtility_Ex_Console._Write(ex, "[GUI]Remote_Label.Remote_Connection() Fail");
			}
        }
    }
}
                                                                                               