using System;
using System.Web.Caching;

namespace System.Web.UI
{
	// Token: 0x020002FE RID: 766
	internal sealed class SqlDataSourceCache : DataSourceCache
	{
		// Token: 0x170009E4 RID: 2532
		// (get) Token: 0x0600235A RID: 9050 RVA: 0x00073510 File Offset: 0x00071710
		// (set) Token: 0x0600235B RID: 9051 RVA: 0x0007353D File Offset: 0x0007173D
		public string SqlCacheDependency
		{
			get
			{
				object obj = base.ViewState["SqlCacheDependency"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["SqlCacheDependency"] = value;
			}
		}

		// Token: 0x0600235C RID: 9052 RVA: 0x00073550 File Offset: 0x00071750
		protected override void SaveDataToCacheInternal(string key, object data, CacheDependency dependency)
		{
			string sqlCacheDependency = this.SqlCacheDependency;
			if (sqlCacheDependency.Length > 0 && !string.Equals(sqlCacheDependency, "CommandNotification", StringComparison.OrdinalIgnoreCase))
			{
				CacheDependency cacheDependency = global::System.Web.Caching.SqlCacheDependency.CreateOutputCacheDependency(sqlCacheDependency);
				if (dependency != null)
				{
					AggregateCacheDependency aggregateCacheDependency = new AggregateCacheDependency();
					aggregateCacheDependency.Add(new CacheDependency[] { cacheDependency, dependency });
					dependency = aggregateCacheDependency;
				}
				else
				{
					dependency = cacheDependency;
				}
			}
			base.SaveDataToCacheInternal(key, data, dependency);
		}

		// Token: 0x04001CBA RID: 7354
		internal const string Sql9CacheDependencyDirective = "CommandNotification";
	}
}
