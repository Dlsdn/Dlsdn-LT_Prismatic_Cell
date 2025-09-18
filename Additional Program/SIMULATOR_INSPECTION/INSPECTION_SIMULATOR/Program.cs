using System;
using System.Threading;
using System.Windows.Forms;

namespace INSPECTION_SIMULATOR
{
	static class Program
	{
		/// <summary>
		/// 해당 애플리케이션의 주 진입점입니다.
		/// </summary>
		[STAThread]
		static void Main()
		{
			bool bdata;

			Mutex dup = new Mutex(true, (Environment.CurrentDirectory + "\\INSPECTION_SIMULATOR").Replace("\\", ""), out bdata);

			if (bdata == true)
			{
				Application.EnableVisualStyles();
				Application.SetCompatibleTextRenderingDefault(false);
				Application.Run(new Main());

				dup.ReleaseMutex();
			}
		}
	}
}
