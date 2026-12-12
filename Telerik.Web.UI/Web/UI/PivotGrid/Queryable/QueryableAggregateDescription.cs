using System;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.Serialization;

namespace Telerik.Web.UI.PivotGrid.Queryable
{
	/// <summary>
	/// Represents an aggregate description for QueryableDataProvider.
	/// </summary>
	// Token: 0x0200072B RID: 1835
	[DataContract]
	public abstract class QueryableAggregateDescription : QueryableAggregateDescriptionBase
	{
		// Token: 0x0600411D RID: 16669 RVA: 0x000CCC61 File Offset: 0x000CAE61
		internal QueryableAggregateDescription()
		{
		}

		/// <summary>
		/// Gets or sets the name of the aggregate function, which appears as a property of the group record on which records the function works.
		/// </summary>
		/// <value>The name of the function as visible from the group record.</value>
		// Token: 0x17001541 RID: 5441
		// (get) Token: 0x0600411E RID: 16670 RVA: 0x000CCC69 File Offset: 0x000CAE69
		// (set) Token: 0x0600411F RID: 16671 RVA: 0x000CCC8A File Offset: 0x000CAE8A
		[DataMember]
		public virtual string FunctionName
		{
			get
			{
				if (string.IsNullOrEmpty(this.functionName))
				{
					this.functionName = this.GenerateFunctionName();
				}
				return this.functionName;
			}
			set
			{
				this.functionName = value;
				base.OnPropertyChanged("FunctionName");
			}
		}

		/// <summary>
		/// Gets the type of the extension methods that holds the extension methods for
		/// aggregation. For example <see cref="T:System.Linq.Enumerable" /> or <see cref="N:Telerik.Web.UI.PivotGrid.Queryable" />.
		/// </summary>
		/// <value>
		/// The type of that holds the extension methods. The default value is <see cref="T:System.Linq.Enumerable" />.
		/// </value>
		// Token: 0x17001542 RID: 5442
		// (get) Token: 0x06004120 RID: 16672 RVA: 0x000CCC9E File Offset: 0x000CAE9E
		protected virtual Type ExtensionMethodsType
		{
			get
			{
				return typeof(Enumerable);
			}
		}

		/// <summary>
		/// Gets the name of the aggregate method on the <see cref="P:Telerik.Web.UI.PivotGrid.Queryable.QueryableAggregateDescription.ExtensionMethodsType" />
		/// that will be used for aggregation.
		/// </summary>
		/// <value>The name of the aggregate method that will be used.</value>
		// Token: 0x17001543 RID: 5443
		// (get) Token: 0x06004121 RID: 16673
		protected abstract string AggregateMethodName { get; }

		/// <summary>
		/// Creates the aggregate expression.
		/// </summary>
		/// <param name="enumerableExpression">The grouping expression.</param>
		/// <param name="aggregatedValueName">TODO: finish this.</param>
		/// <returns></returns>
		// Token: 0x06004122 RID: 16674
		protected internal abstract Expression CreateAggregateExpression(Expression enumerableExpression, string aggregatedValueName);

		/// <summary>
		/// Creates the aggregate expression.
		/// </summary>
		/// <param name="itemExpression">TODO: finish this.</param>
		/// <returns></returns>
		// Token: 0x06004123 RID: 16675
		protected internal abstract Expression CreateAggregateValueExpression(ParameterExpression itemExpression);

		/// <summary>
		/// Generates identification string for this function using <see cref="P:Telerik.Web.UI.PivotGrid.Queryable.QueryableAggregateDescription.AggregateMethodName" />.
		/// </summary>
		/// <returns>
		/// Function identification string.
		/// </returns>
		// Token: 0x06004124 RID: 16676
		protected abstract string GenerateFunctionName();

		// Token: 0x04001145 RID: 4421
		private string functionName;
	}
}
