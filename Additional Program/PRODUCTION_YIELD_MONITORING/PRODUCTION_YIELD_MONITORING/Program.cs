using System;
using System.Threading;
using System.Windows.Forms;
using EF.Utility;



namespace PRODUCTION_YIELD_MONITORING
{
	static class Program
	{
		[STAThread]
		static void Main()
		  {
			bool bdata;
			Mutex dup = new Mutex(true, (Environment.CurrentDirectory + "\\PRODUCTION_YIELD_MONITORING").Replace("\\", ""), out bdata);

			if (bdata == true)
			{
				Application.EnableVisualStyles();
				Application.SetCompatibleTextRenderingDefault(false);
				Application.Run(new Main());

				dup.ReleaseMutex();
			}
			else
			{
				xUtility_Ex_Msg_Box._Information("The program is already running(PRODUCTION_YIELD_MONITORING)");
			}
		}
	}
}
