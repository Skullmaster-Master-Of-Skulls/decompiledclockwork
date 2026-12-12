using System;

namespace Hangfire.Client
{
	/// <summary>
	/// Defines methods that are required for a client filter.
	/// </summary>
	// Token: 0x02000116 RID: 278
	public interface IClientFilter
	{
		/// <summary>
		/// Called before the creation of the job. 
		/// </summary>
		/// <param name="filterContext">The filter context.</param>
		// Token: 0x06000722 RID: 1826
		void OnCreating(CreatingContext filterContext);

		/// <summary>
		/// Called after the creation of the job.
		/// </summary>
		/// <param name="filterContext">The filter context.</param>
		// Token: 0x06000723 RID: 1827
		void OnCreated(CreatedContext filterContext);
	}
}
