using System;

namespace Hangfire.Common
{
	/// <summary>
	/// Represents a metadata class that contains a reference to the 
	/// implementation of one or more of the filter interfaces, the filter's 
	/// order, and the filter's scope.
	/// </summary>
	// Token: 0x020000EE RID: 238
	public class JobFilter
	{
		/// <summary>
		/// Initializes a new instance of the Filter class.
		/// </summary>
		/// <param name="instance">Filter instance.</param>
		/// <param name="scope">Filter scope.</param>
		/// <param name="order">The run order.</param>
		// Token: 0x06000658 RID: 1624 RVA: 0x00015F94 File Offset: 0x00014194
		public JobFilter(object instance, JobFilterScope scope, int? order)
		{
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			if (order == null)
			{
				IJobFilter jobFilter = instance as IJobFilter;
				if (jobFilter != null)
				{
					order = new int?(jobFilter.Order);
				}
			}
			this.Instance = instance;
			this.Order = order ?? (-1);
			this.Scope = scope;
		}

		/// <summary>
		/// Gets the instance of the filter.
		/// </summary>
		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000659 RID: 1625 RVA: 0x00016014 File Offset: 0x00014214
		// (set) Token: 0x0600065A RID: 1626 RVA: 0x0001601C File Offset: 0x0001421C
		public object Instance { get; protected set; }

		/// <summary>
		/// Gets the order in which the filter is applied.
		/// </summary>
		// Token: 0x170001FF RID: 511
		// (get) Token: 0x0600065B RID: 1627 RVA: 0x00016028 File Offset: 0x00014228
		// (set) Token: 0x0600065C RID: 1628 RVA: 0x00016030 File Offset: 0x00014230
		public int Order { get; protected set; }

		/// <summary>
		/// Gets the scope ordering of the filter.
		/// </summary>
		// Token: 0x17000200 RID: 512
		// (get) Token: 0x0600065D RID: 1629 RVA: 0x0001603C File Offset: 0x0001423C
		// (set) Token: 0x0600065E RID: 1630 RVA: 0x00016044 File Offset: 0x00014244
		public JobFilterScope Scope { get; protected set; }

		/// <summary>
		/// Represents a constant that is used to specify the default ordering of filters.
		/// </summary>
		// Token: 0x040001FD RID: 509
		public const int DefaultOrder = -1;
	}
}
