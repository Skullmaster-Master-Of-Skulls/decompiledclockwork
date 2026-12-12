using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.Serialization;
using Telerik.Web.UI.PivotGrid.Core;

namespace Telerik.Web.UI.PivotGrid.Queryable
{
	/// <summary>
	/// Serves as a base class for group descriptors of <see cref="T:Telerik.Web.UI.PivotGrid.Queryable.QueryableDataProvider" />.
	/// that will be used for column and row grouping.
	/// </summary>
	// Token: 0x0200072E RID: 1838
	[DataContract]
	public abstract class QueryableGroupDescription : GroupDescription
	{
		// Token: 0x06004150 RID: 16720 RVA: 0x000CD70B File Offset: 0x000CB90B
		internal QueryableGroupDescription()
		{
		}

		/// <summary>
		/// Gets the collection of calculated items that are used to initialize a group with a set of subgroups and summarized value.
		/// </summary>
		// Token: 0x1700154E RID: 5454
		// (get) Token: 0x06004151 RID: 16721 RVA: 0x000CD713 File Offset: 0x000CB913
		[DataMember]
		public Collection<CalculatedItem> CalculatedItems
		{
			get
			{
				if (this.calculatedItems == null)
				{
					this.calculatedItems = new Collection<CalculatedItem>();
				}
				return this.calculatedItems;
			}
		}

		/// <summary>
		/// Gets a value indicating whether grouped data should be processed before handing it over to the engine.
		/// </summary>
		/// <value>
		///   <c>true</c> if should process; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x1700154F RID: 5455
		// (get) Token: 0x06004152 RID: 16722 RVA: 0x000CD72E File Offset: 0x000CB92E
		protected internal virtual bool NeedsProcessing
		{
			get
			{
				return false;
			}
		}

		/// <inheritdoc />
		// Token: 0x06004153 RID: 16723 RVA: 0x000CD731 File Offset: 0x000CB931
		protected internal override IEnumerable<object> GetAllNames(IEnumerable<object> uniqueNames, IEnumerable<object> parentGroupNames)
		{
			return uniqueNames.Concat<object>(this.CalculatedItems);
		}

		/// <summary>
		/// Creates the group key expression.
		/// </summary>
		/// <param name="valueExpressions">Value expressions used for generating group key.</param>
		/// <returns>Expression that creates group key for the given item.</returns>
		// Token: 0x06004154 RID: 16724
		protected internal abstract Expression CreateGroupKeyExpression(IEnumerable<Expression> valueExpressions);

		// Token: 0x06004155 RID: 16725
		internal abstract Expression CreateMemberAccessExpression(ParameterExpression itemExpression);

		/// <summary>
		/// Creates value expressions for values that will be used for generating group key expression.
		/// </summary>
		/// <param name="itemExpression">The parameter expression, which will be used for grouping.</param>
		/// <returns>Value expressions.</returns>
		// Token: 0x06004156 RID: 16726
		protected internal abstract IEnumerable<Expression> CreateGroupKeyValuesExpressions(ParameterExpression itemExpression);

		// Token: 0x06004157 RID: 16727 RVA: 0x000CD73F File Offset: 0x000CB93F
		internal virtual object ProcessGroupItem(object data)
		{
			return data;
		}

		// Token: 0x06004158 RID: 16728 RVA: 0x000CD742 File Offset: 0x000CB942
		internal override bool RequiresRefreshForDistinct()
		{
			return false;
		}

		/// <inheritdoc />
		// Token: 0x06004159 RID: 16729 RVA: 0x000CD748 File Offset: 0x000CB948
		protected override void CloneCore(Cloneable source)
		{
			base.CloneCore(source);
			QueryableGroupDescription queryableGroupDescription = source as QueryableGroupDescription;
			if (queryableGroupDescription != null)
			{
				this.CalculatedItems.Clear();
				foreach (CalculatedItem calculatedItem in queryableGroupDescription.CalculatedItems)
				{
					this.calculatedItems.Add(calculatedItem);
				}
			}
		}

		// Token: 0x0400114A RID: 4426
		private Collection<CalculatedItem> calculatedItems;
	}
}
