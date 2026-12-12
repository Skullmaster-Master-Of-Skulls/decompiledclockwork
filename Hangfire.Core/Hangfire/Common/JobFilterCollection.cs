using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Hangfire.Client;
using Hangfire.Server;
using Hangfire.States;

namespace Hangfire.Common
{
	/// <summary>
	/// Represents a class that contains the job filters.
	/// </summary>
	/// <remarks>
	/// Job filters run for every create, perform and state change
	/// of every job. All the instances in the filters collection
	/// should be thread-safe.
	///
	/// You can register a filter using the 
	/// <see cref="P:Hangfire.GlobalJobFilters.Filters" /> registration endpoint.
	/// </remarks>
	// Token: 0x020000F3 RID: 243
	public class JobFilterCollection : IJobFilterProvider, IEnumerable<JobFilter>, IEnumerable
	{
		/// <summary>
		/// Gets the number of filters in the global job filter collection.
		/// </summary>
		// Token: 0x17000202 RID: 514
		// (get) Token: 0x0600066B RID: 1643 RVA: 0x000161C0 File Offset: 0x000143C0
		public int Count
		{
			get
			{
				return this._filters.Count;
			}
		}

		/// <summary>
		/// Adds the specified filter to the global filter collection.
		/// </summary>
		/// <param name="filter">The filter instance.</param>
		// Token: 0x0600066C RID: 1644 RVA: 0x000161D0 File Offset: 0x000143D0
		public void Add(object filter)
		{
			this.AddInternal(filter, null);
		}

		/// <summary>
		/// Adds the specified filter to the global filter collection 
		/// using the specified filter run order.
		/// </summary>
		/// <param name="filter">The filter instance.</param>
		/// <param name="order">The run order.</param>
		// Token: 0x0600066D RID: 1645 RVA: 0x000161F4 File Offset: 0x000143F4
		public void Add(object filter, int order)
		{
			this.AddInternal(filter, new int?(order));
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x00016204 File Offset: 0x00014404
		private void AddInternal(object filter, int? order)
		{
			JobFilterCollection.ValidateFilterInstance(filter);
			this._filters.Add(new JobFilter(filter, JobFilterScope.Global, order));
		}

		/// <summary>
		/// Removes all filters from the global filter collection.
		/// </summary>
		// Token: 0x0600066F RID: 1647 RVA: 0x00016220 File Offset: 0x00014420
		public void Clear()
		{
			this._filters.Clear();
		}

		/// <summary>
		/// Determines wheither a filter is in the global filter collection.
		/// </summary>
		/// <param name="filter">The filter instance.</param>
		/// <returns>True if the global filter collection contains the filter, otherwise false.</returns>
		// Token: 0x06000670 RID: 1648 RVA: 0x00016230 File Offset: 0x00014430
		public bool Contains(object filter)
		{
			return this._filters.Any<JobFilter>((JobFilter x) => x.Instance == filter);
		}

		/// <summary>
		/// Removes all filters that match the specified filter.
		/// </summary>
		/// <param name="filter">The filter instance.</param>
		// Token: 0x06000671 RID: 1649 RVA: 0x00016268 File Offset: 0x00014468
		public void Remove(object filter)
		{
			this._filters.RemoveAll((JobFilter x) => x.Instance == filter);
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x000162A0 File Offset: 0x000144A0
		public IEnumerator<JobFilter> GetEnumerator()
		{
			return this._filters.GetEnumerator();
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x000162B4 File Offset: 0x000144B4
		IEnumerable<JobFilter> IJobFilterProvider.GetFilters(Job job)
		{
			return this;
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x000162B8 File Offset: 0x000144B8
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x000162C0 File Offset: 0x000144C0
		private static void ValidateFilterInstance(object instance)
		{
			if (instance != null && !(instance is IClientFilter) && !(instance is IServerFilter) && !(instance is IClientExceptionFilter) && !(instance is IServerExceptionFilter) && !(instance is IApplyStateFilter) && !(instance is IElectStateFilter))
			{
				throw new InvalidOperationException("Unsupported filter instance");
			}
		}

		// Token: 0x04000209 RID: 521
		private readonly List<JobFilter> _filters = new List<JobFilter>();
	}
}
