using System;

namespace System.Web.Hosting
{
	/// <summary>A group of replaceable monitor objects used by ASP.NET subsystems to maintain application health.</summary>
	// Token: 0x02000782 RID: 1922
	public sealed class ApplicationMonitors
	{
		/// <summary>Gets or sets a memory monitor. Setting this property (even null) will stop and dispose any previously assigned monitor. For the default implementation see <see cref="T:System.Web.Hosting.AspNetMemoryMonitor" />.</summary>
		// Token: 0x17001B00 RID: 6912
		// (get) Token: 0x06005C39 RID: 23609 RVA: 0x0013F120 File Offset: 0x0013D320
		// (set) Token: 0x06005C3A RID: 23610 RVA: 0x0013F128 File Offset: 0x0013D328
		public IApplicationMonitor MemoryMonitor
		{
			get
			{
				return this._memoryMonitor;
			}
			set
			{
				if (this._memoryMonitor != null && this._memoryMonitor != value)
				{
					this._memoryMonitor.Stop();
					this._memoryMonitor.Dispose();
				}
				this._memoryMonitor = value;
				if (this._memoryMonitor != null)
				{
					this._memoryMonitor.Start();
				}
			}
		}

		// Token: 0x06005C3B RID: 23611 RVA: 0x0013F178 File Offset: 0x0013D378
		internal ApplicationMonitors()
		{
			this._memoryMonitor = new AspNetMemoryMonitor();
			this._memoryMonitor.Start();
			ApplicationMonitors.AppMonitorRegisteredObject appMonitorRegisteredObject = new ApplicationMonitors.AppMonitorRegisteredObject(this);
			HostingEnvironment.RegisterObject(appMonitorRegisteredObject);
		}

		// Token: 0x04003087 RID: 12423
		private IApplicationMonitor _memoryMonitor;

		// Token: 0x02000A48 RID: 2632
		private class AppMonitorRegisteredObject : IRegisteredObject
		{
			// Token: 0x06006E96 RID: 28310 RVA: 0x00189C6C File Offset: 0x00187E6C
			public AppMonitorRegisteredObject(ApplicationMonitors appMonitors)
			{
				this._appMonitors = appMonitors;
			}

			// Token: 0x06006E97 RID: 28311 RVA: 0x00189C7C File Offset: 0x00187E7C
			public void Stop(bool immediate)
			{
				if (this._appMonitors != null)
				{
					IApplicationMonitor memoryMonitor = this._appMonitors.MemoryMonitor;
					if (memoryMonitor != null)
					{
						memoryMonitor.Stop();
						memoryMonitor.Dispose();
					}
				}
				HostingEnvironment.UnregisterObject(this);
			}

			// Token: 0x04003B2A RID: 15146
			private ApplicationMonitors _appMonitors;
		}
	}
}
