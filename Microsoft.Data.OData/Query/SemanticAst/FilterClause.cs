using System;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// The result of parsing a $filter query option.
	/// </summary>
	// Token: 0x0200007A RID: 122
	public sealed class FilterClause
	{
		/// <summary>
		/// Creates a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.FilterClause" />.
		/// </summary>
		/// <param name="expression">The filter expression - this should evaluate to a single boolean value. Cannot be null.</param>
		/// <param name="rangeVariable">The parameter for the expression which represents a single value from the collection. Cannot be null.</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input expression or rangeVariable is null.</exception>
		// Token: 0x060002E7 RID: 743 RVA: 0x0000ADB1 File Offset: 0x00008FB1
		public FilterClause(SingleValueNode expression, RangeVariable rangeVariable)
		{
			ExceptionUtils.CheckArgumentNotNull<SingleValueNode>(expression, "expression");
			ExceptionUtils.CheckArgumentNotNull<RangeVariable>(rangeVariable, "parameter");
			this.expression = expression;
			this.rangeVariable = rangeVariable;
		}

		/// <summary>
		/// Gets the filter expression - this should evaluate to a single boolean value.
		/// </summary>
		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060002E8 RID: 744 RVA: 0x0000ADDD File Offset: 0x00008FDD
		public SingleValueNode Expression
		{
			get
			{
				return this.expression;
			}
		}

		/// <summary>
		/// Gets the parameter for the expression which represents a single value from the collection.
		/// </summary>
		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x0000ADE5 File Offset: 0x00008FE5
		public RangeVariable RangeVariable
		{
			get
			{
				return this.rangeVariable;
			}
		}

		/// <summary>
		/// Gets the type of item returned by this clause.
		/// </summary>
		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060002EA RID: 746 RVA: 0x0000ADED File Offset: 0x00008FED
		public IEdmTypeReference ItemType
		{
			get
			{
				return this.RangeVariable.TypeReference;
			}
		}

		/// <summary>
		/// The filter expression - this should evaluate to a single boolean value.
		/// </summary>
		// Token: 0x040000D0 RID: 208
		private readonly SingleValueNode expression;

		/// <summary>
		/// The parameter for the expression which represents a single value from the collection.
		/// </summary>
		// Token: 0x040000D1 RID: 209
		private readonly RangeVariable rangeVariable;
	}
}
