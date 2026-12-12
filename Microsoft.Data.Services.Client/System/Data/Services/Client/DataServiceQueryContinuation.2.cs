using System;

namespace System.Data.Services.Client
{
	/// <summary>Encapsulates a URI that returns the next page of a paged WCF Data Services query result. </summary>
	/// <typeparam name="T">The type of continuation token.</typeparam>
	// Token: 0x0200005B RID: 91
	public sealed class DataServiceQueryContinuation<T> : DataServiceQueryContinuation
	{
		/// <summary>Initializes a new typed instance.</summary>
		/// <param name="nextLinkUri">URI to next page of data.</param>
		/// <param name="plan">Projection plan for results of next page.</param>
		// Token: 0x06000313 RID: 787 RVA: 0x0000E034 File Offset: 0x0000C234
		internal DataServiceQueryContinuation(Uri nextLinkUri, ProjectionPlan plan)
			: base(nextLinkUri, plan)
		{
		}

		/// <summary>Type of element to be paged over.</summary>
		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000314 RID: 788 RVA: 0x0000E03E File Offset: 0x0000C23E
		internal override Type ElementType
		{
			get
			{
				return typeof(T);
			}
		}
	}
}
