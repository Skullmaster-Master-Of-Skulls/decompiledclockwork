using System;
using System.ServiceProcess;

namespace TechnoPro.Common.Web.Deploy.ClientUpdater3Service
{
	// Token: 0x02000002 RID: 2
	internal static class Program
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		private static void Main()
		{
			ServiceBase.Run(new ServiceBase[]
			{
				new Web3UpdaterService()
			});
		}
	}
}
