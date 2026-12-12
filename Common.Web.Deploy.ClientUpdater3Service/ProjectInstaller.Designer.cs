using System;
using System.ComponentModel;
using System.Configuration.Install;
using System.ServiceProcess;

namespace TechnoPro.Common.Web.Deploy.ClientUpdater3Service
{
	// Token: 0x02000003 RID: 3
	[RunInstaller(true)]
	public class ProjectInstaller : Installer
	{
		// Token: 0x06000002 RID: 2 RVA: 0x00002065 File Offset: 0x00000265
		public ProjectInstaller()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002073 File Offset: 0x00000273
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002094 File Offset: 0x00000294
		private void InitializeComponent()
		{
			this.serviceProcessInstaller1 = new ServiceProcessInstaller();
			this.serviceInstaller1 = new ServiceInstaller();
			this.serviceProcessInstaller1.Account = ServiceAccount.LocalSystem;
			this.serviceProcessInstaller1.Password = null;
			this.serviceProcessInstaller1.Username = null;
			this.serviceInstaller1.Description = "Use to update ClockWorkWeb2 application";
			this.serviceInstaller1.DisplayName = "ClockWorkWeb3 Updater Service";
			this.serviceInstaller1.ServiceName = "WebClient3UpdaterService";
			this.serviceInstaller1.StartType = ServiceStartMode.Automatic;
			base.Installers.AddRange(new Installer[] { this.serviceProcessInstaller1, this.serviceInstaller1 });
		}

		// Token: 0x04000001 RID: 1
		private IContainer components;

		// Token: 0x04000002 RID: 2
		private ServiceProcessInstaller serviceProcessInstaller1;

		// Token: 0x04000003 RID: 3
		private ServiceInstaller serviceInstaller1;
	}
}
