using System;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// This represents one level of expansion for a particular expansion tree.
	/// </summary>
	// Token: 0x0200006B RID: 107
	public sealed class ExpandedNavigationSelectItem : SelectItem
	{
		/// <summary>
		/// Create an Expand item using a nav prop, its entity set and a SelectExpandClause 
		/// </summary>
		/// <param name="pathToNavigationProperty">the path to the navigation property for this expand item, including any type segments</param>
		/// <param name="entitySet">the entity set for this ExpandItem</param>
		/// <param name="selectExpandOption">This level select and any sub expands for this expand item.</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if input pathToNavigationProperty is null.</exception>
		// Token: 0x0600028E RID: 654 RVA: 0x0000A2EC File Offset: 0x000084EC
		public ExpandedNavigationSelectItem(ODataExpandPath pathToNavigationProperty, IEdmEntitySet entitySet, SelectExpandClause selectExpandOption)
			: this(pathToNavigationProperty, entitySet, null, null, null, null, null, selectExpandOption)
		{
		}

		/// <summary>
		/// Create an expand item, using a navigationProperty, its entity set, and any expand options.
		/// </summary>
		/// <param name="pathToNavigationProperty">the path to the navigation property for this expand item, including any type segments</param>
		/// <param name="entitySet">the entity set for this expand level.</param>
		/// <param name="filterOption">A filter clause for this expand (can be null)</param>
		/// <param name="orderByOption">An Orderby clause for this expand (can be null)</param>
		/// <param name="topOption">A top clause for this expand (can be null)</param>
		/// <param name="skipOption">A skip clause for this expand (can be null)</param>
		/// <param name="inlineCountOption">An Inlinecount clause for this expand (can be null)</param>
		/// <param name="selectAndExpand">This level select and any sub expands for this expand item.</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if input pathToNavigationProperty is null.</exception>
		// Token: 0x0600028F RID: 655 RVA: 0x0000A320 File Offset: 0x00008520
		internal ExpandedNavigationSelectItem(ODataExpandPath pathToNavigationProperty, IEdmEntitySet entitySet, FilterClause filterOption, OrderByClause orderByOption, long? topOption, long? skipOption, InlineCountKind? inlineCountOption, SelectExpandClause selectAndExpand)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataExpandPath>(pathToNavigationProperty, "navigationProperty");
			this.pathToNavigationProperty = pathToNavigationProperty;
			this.entitySet = entitySet;
			this.filterOption = filterOption;
			this.orderByOption = orderByOption;
			this.topOption = topOption;
			this.skipOption = skipOption;
			this.inlineCountOption = inlineCountOption;
			this.selectAndExpand = selectAndExpand;
		}

		/// <summary>
		/// Gets the Path for this expand level.
		/// This path includes zero or more type segments followed by exactly one Navigation Property.
		/// </summary>
		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000290 RID: 656 RVA: 0x0000A37B File Offset: 0x0000857B
		public ODataExpandPath PathToNavigationProperty
		{
			get
			{
				return this.pathToNavigationProperty;
			}
		}

		/// <summary>
		/// Gets the EntitySet for this level.
		/// </summary>
		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000291 RID: 657 RVA: 0x0000A383 File Offset: 0x00008583
		public IEdmEntitySet EntitySet
		{
			get
			{
				return this.entitySet;
			}
		}

		/// <summary>
		/// The select and expand clause for this expanded navigation.
		/// </summary>
		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000292 RID: 658 RVA: 0x0000A38B File Offset: 0x0000858B
		public SelectExpandClause SelectAndExpand
		{
			get
			{
				return this.selectAndExpand;
			}
		}

		/// <summary>
		/// The filter clause for this expand item
		/// </summary>
		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000293 RID: 659 RVA: 0x0000A393 File Offset: 0x00008593
		internal FilterClause FilterOption
		{
			get
			{
				return this.filterOption;
			}
		}

		/// <summary>
		/// Gets the orderby clause for this expand item. Can be null if not specified(and will always be null in NonOptionMode).
		/// </summary>
		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000294 RID: 660 RVA: 0x0000A39B File Offset: 0x0000859B
		internal OrderByClause OrderByOption
		{
			get
			{
				return this.orderByOption;
			}
		}

		/// <summary>
		/// Gets the top clause for this expand item. Can be null if not specified(and will always be null in NonOptionMode).
		/// </summary>
		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000295 RID: 661 RVA: 0x0000A3A3 File Offset: 0x000085A3
		internal long? TopOption
		{
			get
			{
				return this.topOption;
			}
		}

		/// <summary>
		/// Gets the skip clause for this expand item. Can be null if not specified(and will always be null in NonOptionMode).
		/// </summary>
		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000296 RID: 662 RVA: 0x0000A3AB File Offset: 0x000085AB
		internal long? SkipOption
		{
			get
			{
				return this.skipOption;
			}
		}

		/// <summary>
		/// Gets the inlinecount clause for this expand item. Can be null if not specified(and will always be null in NonOptionMode).
		/// </summary>
		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000297 RID: 663 RVA: 0x0000A3B3 File Offset: 0x000085B3
		internal InlineCountKind? InlineCountOption
		{
			get
			{
				return this.inlineCountOption;
			}
		}

		/// <summary>
		/// The Path for this expand level.
		/// This path includes zero or more type segments followed by exactly one Navigation Property.
		/// </summary>
		// Token: 0x040000AC RID: 172
		private readonly ODataExpandPath pathToNavigationProperty;

		/// <summary>
		/// The entity set for this expansion level.
		/// </summary>
		// Token: 0x040000AD RID: 173
		private readonly IEdmEntitySet entitySet;

		/// <summary>
		/// The filter expand option for this expandItem. Can be null if not specified(and will always be null in NonOptionMode).
		/// </summary>
		// Token: 0x040000AE RID: 174
		private readonly FilterClause filterOption;

		/// <summary>
		/// The orderby expand option for this expand item. Can be null if not specified(and will always be null in NonOptionMode).
		/// </summary>
		// Token: 0x040000AF RID: 175
		private readonly OrderByClause orderByOption;

		/// <summary>
		/// the top expand option for this expand item. Can be null if not specified(and will always be null in NonOptionMode).
		/// </summary>
		// Token: 0x040000B0 RID: 176
		private readonly long? topOption;

		/// <summary>
		/// The skip option for this expand item. Can be null if not specified(and will always be null in NonOptionMode).
		/// </summary>
		// Token: 0x040000B1 RID: 177
		private readonly long? skipOption;

		/// <summary>
		/// The inlinecount option for this expand item. Can be null if not specified(and will always be null in NonOptionMode).
		/// </summary>
		// Token: 0x040000B2 RID: 178
		private readonly InlineCountKind? inlineCountOption;

		/// <summary>
		/// The select that applies to this level, and any sub expand levels below this one.
		/// </summary>
		// Token: 0x040000B3 RID: 179
		private readonly SelectExpandClause selectAndExpand;
	}
}
