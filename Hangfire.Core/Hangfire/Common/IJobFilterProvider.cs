using System;
using System.Collections.Generic;

namespace Hangfire.Common
{
	/// <summary>
	/// Provides an interface for finding filters.
	/// </summary>
	// Token: 0x020000F4 RID: 244
	public interface IJobFilterProvider
	{
		/// <summary>
		/// Returns an enumerator that contains all the <see cref="T:Hangfire.Common.IJobFilterProvider" />.
		/// </summary>
		///
		/// <returns>
		/// The enumerator that contains all the <see cref="T:Hangfire.Common.IJobFilterProvider" />.
		/// </returns>
		// Token: 0x06000677 RID: 1655
		IEnumerable<JobFilter> GetFilters(Job job);
	}
}
