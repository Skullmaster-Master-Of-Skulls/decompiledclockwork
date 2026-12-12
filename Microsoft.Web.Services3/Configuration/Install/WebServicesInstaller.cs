using System;
using System.ComponentModel;
using System.Configuration.Install;

namespace Microsoft.Web.Services3.Configuration.Install
{
	// Token: 0x02000070 RID: 112
	[RunInstaller(true)]
	public class WebServicesInstaller : Installer
	{
		// Token: 0x060003E4 RID: 996 RVA: 0x0000F51D File Offset: 0x0000E51D
		public WebServicesInstaller()
		{
			base.Installers.Add(new ConfigInstaller());
		}
	}
}
