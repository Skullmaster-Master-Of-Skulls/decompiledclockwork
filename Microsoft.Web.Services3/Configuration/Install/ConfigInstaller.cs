using System;
using System.Collections;
using System.Configuration.Install;
using System.Diagnostics;

namespace Microsoft.Web.Services3.Configuration.Install
{
	// Token: 0x02000071 RID: 113
	public class ConfigInstaller : Installer
	{
		// Token: 0x060003E6 RID: 998 RVA: 0x0000F53E File Offset: 0x0000E53E
		public void Install()
		{
			if (!EventLog.SourceExists("Microsoft WSE 3.0"))
			{
				EventLog.CreateEventSource("Microsoft WSE 3.0", "Application");
			}
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x0000F55B File Offset: 0x0000E55B
		public override void Install(IDictionary stateSaver)
		{
			base.Install(stateSaver);
			this.Install();
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x0000F56A File Offset: 0x0000E56A
		public override void Commit(IDictionary savedState)
		{
			base.Commit(savedState);
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x0000F573 File Offset: 0x0000E573
		public override void Rollback(IDictionary savedState)
		{
			base.Rollback(savedState);
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x0000F57C File Offset: 0x0000E57C
		public void Uninstall()
		{
			if (EventLog.SourceExists("Microsoft WSE 3.0"))
			{
				EventLog.DeleteEventSource("Microsoft WSE 3.0");
			}
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x0000F594 File Offset: 0x0000E594
		public override void Uninstall(IDictionary savedState)
		{
			base.Uninstall(savedState);
			this.Uninstall();
		}

		// Token: 0x04000416 RID: 1046
		internal const string EventLogSource = "Microsoft WSE 3.0";
	}
}
