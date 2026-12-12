using System;
using System.Collections.Generic;
using System.Linq;

namespace Hangfire.Common
{
	/// <summary>
	/// Defines a filter provider for filter attributes.
	/// </summary>
	// Token: 0x020000F6 RID: 246
	public class JobFilterAttributeFilterProvider : IJobFilterProvider
	{
		/// <summary>
		/// Initializes a new instance of the  <see cref="T:Hangfire.Common.JobFilterAttributeFilterProvider" />
		/// class with the attribute instance caching enabled.
		/// </summary>
		// Token: 0x0600067E RID: 1662 RVA: 0x000163BC File Offset: 0x000145BC
		public JobFilterAttributeFilterProvider()
			: this(true)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.Common.JobFilterAttributeFilterProvider" /> 
		/// class and optionally caches attribute instances.
		/// </summary>
		/// <param name="cacheAttributeInstances"></param>
		// Token: 0x0600067F RID: 1663 RVA: 0x000163C8 File Offset: 0x000145C8
		public JobFilterAttributeFilterProvider(bool cacheAttributeInstances)
		{
			this._cacheAttributeInstances = cacheAttributeInstances;
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x000163D8 File Offset: 0x000145D8
		protected virtual IEnumerable<JobFilterAttribute> GetTypeAttributes(Job job)
		{
			return job.GetTypeFilterAttributes(this._cacheAttributeInstances);
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x000163E8 File Offset: 0x000145E8
		protected virtual IEnumerable<JobFilterAttribute> GetMethodAttributes(Job job)
		{
			return job.GetMethodFilterAttributes(this._cacheAttributeInstances);
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x000163F8 File Offset: 0x000145F8
		public virtual IEnumerable<JobFilter> GetFilters(Job job)
		{
			if (job == null)
			{
				return Enumerable.Empty<JobFilter>();
			}
			IEnumerable<JobFilter> enumerable = from attr in this.GetTypeAttributes(job)
				select new JobFilter(attr, JobFilterScope.Type, null);
			IEnumerable<JobFilter> enumerable2 = from attr in this.GetMethodAttributes(job)
				select new JobFilter(attr, JobFilterScope.Method, null);
			return enumerable.Union<JobFilter>(enumerable2).ToList<JobFilter>();
		}

		// Token: 0x0400020C RID: 524
		private readonly bool _cacheAttributeInstances;
	}
}
