using System;
using System.Collections.Specialized;
using System.Web.Caching;

namespace System.Web.UI
{
	// Token: 0x02000288 RID: 648
	internal sealed class FileDataSourceCache : DataSourceCache
	{
		// Token: 0x17000892 RID: 2194
		// (get) Token: 0x06001E90 RID: 7824 RVA: 0x00061E45 File Offset: 0x00060045
		public StringCollection FileDependencies
		{
			get
			{
				if (this._fileDependencies == null)
				{
					this._fileDependencies = new StringCollection();
				}
				return this._fileDependencies;
			}
		}

		// Token: 0x06001E91 RID: 7825 RVA: 0x00061E60 File Offset: 0x00060060
		protected override void SaveDataToCacheInternal(string key, object data, CacheDependency dependency)
		{
			int count = this.FileDependencies.Count;
			string[] array = new string[count];
			this.FileDependencies.CopyTo(array, 0);
			CacheDependency cacheDependency = new CacheDependency(0, array);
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
			base.SaveDataToCacheInternal(key, data, dependency);
		}

		// Token: 0x0400199C RID: 6556
		private StringCollection _fileDependencies;
	}
}
