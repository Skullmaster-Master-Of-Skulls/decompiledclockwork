using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;

namespace System.Data.Services.Client
{
	/// <summary>Encapsulates a URI that returns the next page of a paged WCF Data Services query result.</summary>
	// Token: 0x0200005A RID: 90
	[DebuggerDisplay("{NextLinkUri}")]
	public abstract class DataServiceQueryContinuation
	{
		/// <summary>Initializes a new <see cref="T:System.Data.Services.Client.DataServiceQueryContinuation" /> instance.</summary>
		/// <param name="nextLinkUri">URI to next page of data.</param>
		/// <param name="plan">Projection plan for results of next page.</param>
		// Token: 0x0600030A RID: 778 RVA: 0x0000DF5F File Offset: 0x0000C15F
		internal DataServiceQueryContinuation(Uri nextLinkUri, ProjectionPlan plan)
		{
			this.nextLinkUri = nextLinkUri;
			this.plan = plan;
		}

		/// <summary>Gets the URI that is used to return the next page of data from a paged query result.</summary>
		/// <returns>A URI that returns the next page of data.</returns>
		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x0600030B RID: 779 RVA: 0x0000DF75 File Offset: 0x0000C175
		// (set) Token: 0x0600030C RID: 780 RVA: 0x0000DF7D File Offset: 0x0000C17D
		public Uri NextLinkUri
		{
			get
			{
				return this.nextLinkUri;
			}
			internal set
			{
				this.nextLinkUri = value;
			}
		}

		/// <summary>Type of element to be paged over.</summary>
		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600030D RID: 781
		internal abstract Type ElementType { get; }

		/// <summary>Projection plan for the next page of data; null if not available.</summary>
		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600030E RID: 782 RVA: 0x0000DF86 File Offset: 0x0000C186
		// (set) Token: 0x0600030F RID: 783 RVA: 0x0000DF8E File Offset: 0x0000C18E
		internal ProjectionPlan Plan
		{
			get
			{
				return this.plan;
			}
			set
			{
				this.plan = value;
			}
		}

		/// <summary>Returns the next link URI as a string.</summary>
		/// <returns>A string representation of the next link URI.  </returns>
		// Token: 0x06000310 RID: 784 RVA: 0x0000DF97 File Offset: 0x0000C197
		public override string ToString()
		{
			return this.NextLinkUri.ToString();
		}

		/// <summary>Creates a new <see cref="T:System.Data.Services.Client.DataServiceQueryContinuation" /> instance.</summary>
		/// <param name="nextLinkUri">Link to next page of data (possibly null).</param>
		/// <param name="plan">Plan to materialize the data (only null if nextLinkUri is null).</param>
		/// <returns>A new continuation object; null if nextLinkUri is null.</returns>
		// Token: 0x06000311 RID: 785 RVA: 0x0000DFA4 File Offset: 0x0000C1A4
		internal static DataServiceQueryContinuation Create(Uri nextLinkUri, ProjectionPlan plan)
		{
			if (nextLinkUri == null)
			{
				return null;
			}
			IEnumerable<ConstructorInfo> instanceConstructors = typeof(DataServiceQueryContinuation<>).MakeGenericType(new Type[] { plan.ProjectedType }).GetInstanceConstructors(false);
			object obj = Util.ConstructorInvoke(instanceConstructors.Single<ConstructorInfo>(), new object[] { nextLinkUri, plan });
			return (DataServiceQueryContinuation)obj;
		}

		/// <summary>
		/// Initializes a new <see cref="T:System.Data.Services.Client.QueryComponents" /> instance that can 
		/// be used for this continuation.
		/// </summary>
		/// <returns>A new initializes <see cref="T:System.Data.Services.Client.QueryComponents" />.</returns>
		// Token: 0x06000312 RID: 786 RVA: 0x0000E008 File Offset: 0x0000C208
		internal QueryComponents CreateQueryComponents()
		{
			return new QueryComponents(this.NextLinkUri, Util.DataServiceVersionEmpty, this.Plan.LastSegmentType, null, null);
		}

		/// <summary>URI to next page of data.</summary>
		// Token: 0x04000277 RID: 631
		private Uri nextLinkUri;

		/// <summary>Projection plan for results of next page.</summary>
		// Token: 0x04000278 RID: 632
		private ProjectionPlan plan;
	}
}
