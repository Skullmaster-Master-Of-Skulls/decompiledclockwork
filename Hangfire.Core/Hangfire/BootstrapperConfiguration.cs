using System;
using System.Collections.Generic;
using Hangfire.Dashboard;

namespace Hangfire
{
	/// <exclude />
	// Token: 0x02000030 RID: 48
	[Obsolete]
	internal class BootstrapperConfiguration : IBootstrapperConfiguration
	{
		// Token: 0x06000175 RID: 373 RVA: 0x00006070 File Offset: 0x00004270
		public BootstrapperConfiguration()
		{
			this.Servers = new List<Func<BackgroundJobServer>>();
			this.DashboardPath = DashboardOwinExtensions.DefaultDashboardPath;
			this.AppPath = DashboardOwinExtensions.DefaultAppPath;
			this.AuthorizationFilters = DashboardOwinExtensions.DefaultAuthorizationFilters;
			this.Filters = new List<object>();
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000176 RID: 374 RVA: 0x000060C0 File Offset: 0x000042C0
		// (set) Token: 0x06000177 RID: 375 RVA: 0x000060C8 File Offset: 0x000042C8
		public string DashboardPath { get; private set; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000178 RID: 376 RVA: 0x000060D4 File Offset: 0x000042D4
		// (set) Token: 0x06000179 RID: 377 RVA: 0x000060DC File Offset: 0x000042DC
		public string AppPath { get; private set; }

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600017A RID: 378 RVA: 0x000060E8 File Offset: 0x000042E8
		// (set) Token: 0x0600017B RID: 379 RVA: 0x000060F0 File Offset: 0x000042F0
		public JobStorage Storage { get; private set; }

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600017C RID: 380 RVA: 0x000060FC File Offset: 0x000042FC
		// (set) Token: 0x0600017D RID: 381 RVA: 0x00006104 File Offset: 0x00004304
		public JobActivator Activator { get; private set; }

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600017E RID: 382 RVA: 0x00006110 File Offset: 0x00004310
		public List<Func<BackgroundJobServer>> Servers { get; }

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600017F RID: 383 RVA: 0x00006118 File Offset: 0x00004318
		// (set) Token: 0x06000180 RID: 384 RVA: 0x00006120 File Offset: 0x00004320
		public IAuthorizationFilter[] AuthorizationFilters { get; private set; }

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000181 RID: 385 RVA: 0x0000612C File Offset: 0x0000432C
		public List<object> Filters { get; }

		// Token: 0x06000182 RID: 386 RVA: 0x00006134 File Offset: 0x00004334
		public void UseAuthorizationFilters(params IAuthorizationFilter[] filters)
		{
			this.AuthorizationFilters = filters;
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00006140 File Offset: 0x00004340
		public void UseFilter(object filter)
		{
			this.Filters.Add(filter);
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00006150 File Offset: 0x00004350
		public void UseDashboardPath(string path)
		{
			this.DashboardPath = path;
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0000615C File Offset: 0x0000435C
		public void UseAppPath(string path)
		{
			this.AppPath = path;
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00006168 File Offset: 0x00004368
		public void UseStorage(JobStorage storage)
		{
			this.Storage = storage;
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00006174 File Offset: 0x00004374
		public void UseActivator(JobActivator activator)
		{
			this.Activator = activator;
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00006180 File Offset: 0x00004380
		public void UseServer(Func<BackgroundJobServer> server)
		{
			this.Servers.Add(server);
		}
	}
}
