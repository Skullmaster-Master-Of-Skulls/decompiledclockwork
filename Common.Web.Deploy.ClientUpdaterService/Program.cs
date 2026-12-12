using System;
using System.ServiceProcess;

namespace TechnoPro.Common.Web.Deploy.ClientUpdaterService
{
	// Token: 0x02000004 RID: 4
	internal static class Program
	{
		// Token: 0x06000011 RID: 17 RVA: 0x000023C0 File Offset: 0x000005C0
		private static void Main()
		{
			ServiceBase.Run(new ServiceBase[]
			{
				new WebUpdaterService()
			});
		}
	}
}
