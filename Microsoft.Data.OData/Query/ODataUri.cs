using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Data.OData.Query.SemanticAst;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// The root node of a query. Holds the query itself plus additional metadata about the query.
	/// </summary>
	// Token: 0x020000D3 RID: 211
	internal sealed class ODataUri
	{
		/// <summary>
		/// Create a new ODataUri. This contains the semantic meaning of the 
		/// entire uri.
		/// </summary>
		/// <param name="path">The top level path for this uri.</param>
		/// <param name="customQueryOptions">Any custom query options for this uri. Can be null.</param>
		/// <param name="selectAndExpand">Any $select or $expand option for this uri. Can be null.</param>
		/// <param name="filter">Any $filter option for this uri. Can be null.</param>
		/// <param name="orderby">Any $orderby option for this uri. Can be null</param>
		/// <param name="skip">Any $skip option for this uri. Can be null.</param>
		/// <param name="top">Any $top option for this uri. Can be null.</param>
		/// <param name="inlineCount">Any $inlinecount option for this uri. Can be null.</param>
		// Token: 0x06000525 RID: 1317 RVA: 0x00011A74 File Offset: 0x0000FC74
		public ODataUri(ODataPath path, IEnumerable<QueryNode> customQueryOptions, SelectExpandClause selectAndExpand, FilterClause filter, OrderByClause orderby, long? skip, long? top, InlineCountKind? inlineCount)
		{
			this.path = path;
			this.customQueryOptions = new ReadOnlyCollection<QueryNode>(customQueryOptions.ToList<QueryNode>());
			this.selectAndExpand = selectAndExpand;
			this.filter = filter;
			this.orderBy = orderby;
			this.skip = skip;
			this.top = top;
			this.inlineCount = inlineCount;
		}

		/// <summary>
		/// Gets the top level path for this uri.
		/// </summary>
		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000526 RID: 1318 RVA: 0x00011ACE File Offset: 0x0000FCCE
		public ODataPath Path
		{
			get
			{
				return this.path;
			}
		}

		/// <summary>
		/// Gets any custom query options for this uri. 
		/// </summary>
		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000527 RID: 1319 RVA: 0x00011AD6 File Offset: 0x0000FCD6
		public IEnumerable<QueryNode> CustomQueryOptions
		{
			get
			{
				return this.customQueryOptions;
			}
		}

		/// <summary>
		/// Gets any $select or $expand option for this uri.
		/// </summary>
		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000528 RID: 1320 RVA: 0x00011ADE File Offset: 0x0000FCDE
		public SelectExpandClause SelectAndExpand
		{
			get
			{
				return this.selectAndExpand;
			}
		}

		/// <summary>
		/// Gets any $filter option for this uri.
		/// </summary>
		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000529 RID: 1321 RVA: 0x00011AE6 File Offset: 0x0000FCE6
		public FilterClause Filter
		{
			get
			{
				return this.filter;
			}
		}

		/// <summary>
		/// Gets any $orderby option for this uri.
		/// </summary>
		// Token: 0x1700014E RID: 334
		// (get) Token: 0x0600052A RID: 1322 RVA: 0x00011AEE File Offset: 0x0000FCEE
		public OrderByClause OrderBy
		{
			get
			{
				return this.orderBy;
			}
		}

		/// <summary>
		/// Gets any $skip option for this uri.
		/// </summary>
		// Token: 0x1700014F RID: 335
		// (get) Token: 0x0600052B RID: 1323 RVA: 0x00011AF6 File Offset: 0x0000FCF6
		public long? Skip
		{
			get
			{
				return this.skip;
			}
		}

		/// <summary>
		/// Gets any $top option for this uri.
		/// </summary>
		// Token: 0x17000150 RID: 336
		// (get) Token: 0x0600052C RID: 1324 RVA: 0x00011AFE File Offset: 0x0000FCFE
		public long? Top
		{
			get
			{
				return this.top;
			}
		}

		/// <summary>
		/// Get any $inlinecount option for this uri.
		/// </summary>
		// Token: 0x17000151 RID: 337
		// (get) Token: 0x0600052D RID: 1325 RVA: 0x00011B06 File Offset: 0x0000FD06
		public InlineCountKind? InlineCount
		{
			get
			{
				return this.inlineCount;
			}
		}

		/// <summary>
		/// The top level path for this Uri.
		/// </summary>
		// Token: 0x040001E4 RID: 484
		private readonly ODataPath path;

		/// <summary>
		/// Any custom query options for this Uri.
		/// </summary>
		// Token: 0x040001E5 RID: 485
		private readonly IEnumerable<QueryNode> customQueryOptions;

		/// <summary>
		/// Any select or expand options in this uri. Can be null.
		/// </summary>
		// Token: 0x040001E6 RID: 486
		private readonly SelectExpandClause selectAndExpand;

		/// <summary>
		/// Any filter option in this uri. Can be null.
		/// </summary>
		// Token: 0x040001E7 RID: 487
		private readonly FilterClause filter;

		/// <summary>
		/// Any order by option in this uri. Can be null.
		/// </summary>
		// Token: 0x040001E8 RID: 488
		private readonly OrderByClause orderBy;

		/// <summary>
		/// Any skip option in this uri. Can be null.
		/// </summary>
		// Token: 0x040001E9 RID: 489
		private readonly long? skip;

		/// <summary>
		/// Any top option in this uri. Can be null.
		/// </summary>
		// Token: 0x040001EA RID: 490
		private readonly long? top;

		/// <summary>
		/// Any inline count option in this uri. Can be null.
		/// </summary>
		// Token: 0x040001EB RID: 491
		private readonly InlineCountKind? inlineCount;
	}
}
