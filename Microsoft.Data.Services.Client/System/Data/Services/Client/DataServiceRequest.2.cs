using System;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Holds a Uri and type for the request.
	/// </summary>
	/// <typeparam name="TElement">The type to construct for the request results</typeparam>
	// Token: 0x0200010C RID: 268
	public sealed class DataServiceRequest<TElement> : DataServiceRequest
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Services.Client.DataServiceRequest`1" /> class. </summary>
		/// <param name="requestUri">The URI object that contains the request string.</param>
		// Token: 0x060008CA RID: 2250 RVA: 0x000248C6 File Offset: 0x00022AC6
		public DataServiceRequest(Uri requestUri)
		{
			Util.CheckArgumentNull<Uri>(requestUri, "requestUri");
			this.requestUri = requestUri;
		}

		/// <summary>Create a request for a specific Uri</summary>
		/// <param name="requestUri">The URI for the request.</param>
		/// <param name="queryComponents">The query components for the request</param>
		/// <param name="plan">Projection plan to reuse (possibly null).</param>
		// Token: 0x060008CB RID: 2251 RVA: 0x000248E1 File Offset: 0x00022AE1
		internal DataServiceRequest(Uri requestUri, QueryComponents queryComponents, ProjectionPlan plan)
			: this(requestUri)
		{
			this.queryComponents = queryComponents;
			this.plan = plan;
		}

		/// <summary>Gets the type of the object used to create the <see cref="T:System.Data.Services.Client.DataServiceRequest`1" /> instance.</summary>
		/// <returns>A <see cref="T:System.Type" /> value that indicates the type of data returned.</returns>
		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060008CC RID: 2252 RVA: 0x000248F8 File Offset: 0x00022AF8
		public override Type ElementType
		{
			get
			{
				return typeof(TElement);
			}
		}

		/// <summary>Gets the URI object that contains the request string. </summary>
		/// <returns>A <see cref="T:System.Uri" /> object that contains the request string.</returns>
		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060008CD RID: 2253 RVA: 0x00024904 File Offset: 0x00022B04
		// (set) Token: 0x060008CE RID: 2254 RVA: 0x0002490C File Offset: 0x00022B0C
		public override Uri RequestUri
		{
			get
			{
				return this.requestUri;
			}
			internal set
			{
				this.requestUri = value;
			}
		}

		/// <summary>The ProjectionPlan for the request, if precompiled in a previous page; null otherwise.</summary>
		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060008CF RID: 2255 RVA: 0x00024915 File Offset: 0x00022B15
		internal override ProjectionPlan Plan
		{
			get
			{
				return this.plan;
			}
		}

		/// <summary>Represents the URI of the query to the data service. </summary>
		/// <returns>The requested URI as a <see cref="T:System.String" /> value.</returns>
		// Token: 0x060008D0 RID: 2256 RVA: 0x0002491D File Offset: 0x00022B1D
		public override string ToString()
		{
			return this.requestUri.ToString();
		}

		/// <summary>The QueryComponents associated with this request</summary>
		/// <param name="model">The client model.</param>
		/// <returns>an instance of QueryComponents.</returns>
		// Token: 0x060008D1 RID: 2257 RVA: 0x0002492C File Offset: 0x00022B2C
		internal override QueryComponents QueryComponents(ClientEdmModel model)
		{
			if (this.queryComponents == null)
			{
				Type type = typeof(TElement);
				type = ((PrimitiveType.IsKnownType(type) || WebUtil.IsCLRTypeCollection(type, model)) ? type : TypeSystem.GetElementType(type));
				this.queryComponents = new QueryComponents(this.requestUri, Util.DataServiceVersionEmpty, type, null, null);
			}
			return this.queryComponents;
		}

		/// <summary>The ProjectionPlan for the request (if precompiled in a previous page).</summary>
		// Token: 0x04000510 RID: 1296
		private readonly ProjectionPlan plan;

		/// <summary>Request uri for the current request.</summary>
		// Token: 0x04000511 RID: 1297
		private Uri requestUri;

		/// <summary>The QueryComponents for the request</summary>
		// Token: 0x04000512 RID: 1298
		private QueryComponents queryComponents;
	}
}
