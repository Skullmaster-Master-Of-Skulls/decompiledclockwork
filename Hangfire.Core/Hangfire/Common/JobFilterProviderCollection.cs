using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Hangfire.Common
{
	/// <summary>
	/// Represents the collection of filter providers for the application.
	/// </summary>
	// Token: 0x020000EF RID: 239
	public class JobFilterProviderCollection : Collection<IJobFilterProvider>, IJobFilterProvider
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.Common.JobFilterProviderCollection" /> 
		/// class.
		/// </summary>
		// Token: 0x0600065F RID: 1631 RVA: 0x00016050 File Offset: 0x00014250
		public JobFilterProviderCollection()
		{
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x00016058 File Offset: 0x00014258
		public JobFilterProviderCollection(params IJobFilterProvider[] providers)
			: base(providers)
		{
		}

		/// <summary>
		/// Returns the collection of filter providers.
		/// </summary>
		/// <param name="job">Job, can be null.</param>
		/// <returns>The collection of filter providers.</returns>
		// Token: 0x06000661 RID: 1633 RVA: 0x00016064 File Offset: 0x00014264
		public IEnumerable<JobFilter> GetFilters(Job job)
		{
			return JobFilterProviderCollection.RemoveDuplicates(base.Items.SelectMany<IJobFilterProvider, JobFilter>((IJobFilterProvider fp) => fp.GetFilters(job)).OrderBy<JobFilter, JobFilter>((JobFilter filter) => filter, JobFilterProviderCollection._filterComparer).Reverse<JobFilter>()).Reverse<JobFilter>();
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x000160D4 File Offset: 0x000142D4
		private static IEnumerable<JobFilter> RemoveDuplicates(IEnumerable<JobFilter> filters)
		{
			HashSet<Type> visitedTypes = new HashSet<Type>();
			foreach (JobFilter jobFilter in filters)
			{
				object instance = jobFilter.Instance;
				Type filterInstanceType = instance.GetType();
				if (!visitedTypes.Contains(filterInstanceType) || JobFilterProviderCollection.AllowMultiple(instance))
				{
					yield return jobFilter;
					visitedTypes.Add(filterInstanceType);
				}
				filterInstanceType = null;
			}
			IEnumerator<JobFilter> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x000160E4 File Offset: 0x000142E4
		private static bool AllowMultiple(object filterInstance)
		{
			IJobFilter jobFilter = filterInstance as IJobFilter;
			return jobFilter == null || jobFilter.AllowMultiple;
		}

		// Token: 0x04000201 RID: 513
		private static readonly JobFilterProviderCollection.FilterComparer _filterComparer = new JobFilterProviderCollection.FilterComparer();

		// Token: 0x020001CD RID: 461
		private class FilterComparer : IComparer<JobFilter>
		{
			// Token: 0x06000C28 RID: 3112 RVA: 0x000253A8 File Offset: 0x000235A8
			public int Compare(JobFilter x, JobFilter y)
			{
				if (x == null && y == null)
				{
					return 0;
				}
				if (x == null)
				{
					return -1;
				}
				if (y == null)
				{
					return 1;
				}
				if (x.Order < y.Order)
				{
					return -1;
				}
				if (x.Order > y.Order)
				{
					return 1;
				}
				if (x.Scope < y.Scope)
				{
					return -1;
				}
				if (x.Scope > y.Scope)
				{
					return 1;
				}
				return 0;
			}
		}
	}
}
