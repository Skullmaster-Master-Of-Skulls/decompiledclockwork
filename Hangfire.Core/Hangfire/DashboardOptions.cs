using System;
using System.Collections.Generic;
using Hangfire.Dashboard;

namespace Hangfire
{
	// Token: 0x02000021 RID: 33
	public class DashboardOptions
	{
		// Token: 0x06000104 RID: 260 RVA: 0x00004EE0 File Offset: 0x000030E0
		public DashboardOptions()
		{
			this.AppPath = "/";
			this.Authorization = new LocalRequestsOnlyAuthorizationFilter[]
			{
				new LocalRequestsOnlyAuthorizationFilter()
			};
			this.StatsPollingInterval = 2000;
			this.DisplayStorageConnectionString = true;
		}

		/// <summary>
		/// The path for the Back To Site link. Set to <see langword="null" /> in order to hide the Back To Site link.
		/// </summary>
		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000105 RID: 261 RVA: 0x00004F28 File Offset: 0x00003128
		// (set) Token: 0x06000106 RID: 262 RVA: 0x00004F30 File Offset: 0x00003130
		public string AppPath { get; set; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000107 RID: 263 RVA: 0x00004F3C File Offset: 0x0000313C
		// (set) Token: 0x06000108 RID: 264 RVA: 0x00004F44 File Offset: 0x00003144
		[Obsolete("Please use `Authorization` property instead. Will be removed in 2.0.0.")]
		public IEnumerable<IAuthorizationFilter> AuthorizationFilters { get; set; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000109 RID: 265 RVA: 0x00004F50 File Offset: 0x00003150
		// (set) Token: 0x0600010A RID: 266 RVA: 0x00004F58 File Offset: 0x00003158
		public IEnumerable<IDashboardAuthorizationFilter> Authorization { get; set; }

		/// <summary>
		/// The interval the /stats endpoint should be polled with.
		/// </summary>
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600010B RID: 267 RVA: 0x00004F64 File Offset: 0x00003164
		// (set) Token: 0x0600010C RID: 268 RVA: 0x00004F6C File Offset: 0x0000316C
		public int StatsPollingInterval { get; set; }

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600010D RID: 269 RVA: 0x00004F78 File Offset: 0x00003178
		// (set) Token: 0x0600010E RID: 270 RVA: 0x00004F80 File Offset: 0x00003180
		public bool DisplayStorageConnectionString { get; set; }
	}
}
