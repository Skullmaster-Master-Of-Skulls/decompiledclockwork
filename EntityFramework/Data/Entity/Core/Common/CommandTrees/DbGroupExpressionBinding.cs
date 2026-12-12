using System;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Data.Entity.Core.Metadata.Edm;

namespace System.Data.Entity.Core.Common.CommandTrees
{
	/// <summary>
	/// Defines the binding for the input set to a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbGroupByExpression" />.
	/// In addition to the properties of <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionBinding" />, DbGroupExpressionBinding
	/// also provides access to the group element via the <seealso cref="P:System.Data.Entity.Core.Common.CommandTrees.DbGroupExpressionBinding.GroupVariable" /> variable reference
	/// and to the group aggregate via the <seealso cref="P:System.Data.Entity.Core.Common.CommandTrees.DbGroupExpressionBinding.GroupAggregate" /> property.
	/// </summary>
	// Token: 0x0200011B RID: 283
	public sealed class DbGroupExpressionBinding
	{
		// Token: 0x06000770 RID: 1904 RVA: 0x0002840E File Offset: 0x0002660E
		internal DbGroupExpressionBinding(DbExpression input, DbVariableReferenceExpression inputRef, DbVariableReferenceExpression groupRef)
		{
			this._expr = input;
			this._varRef = inputRef;
			this._groupVarRef = groupRef;
		}

		/// <summary>
		/// Gets the <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> that defines the input set.
		/// </summary>
		/// <returns>
		/// The <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> that defines the input set.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException">The expression is null.</exception>
		/// <exception cref="T:System.ArgumentException">
		/// The expression is not associated with the command tree of the
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbGroupExpressionBinding" />
		/// , or its result type is not equal or promotable to the result type of the current value of the property.
		/// </exception>
		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000771 RID: 1905 RVA: 0x0002842B File Offset: 0x0002662B
		public DbExpression Expression
		{
			get
			{
				return this._expr;
			}
		}

		/// <summary>Gets the name assigned to the element variable.</summary>
		/// <returns>The name assigned to the element variable.</returns>
		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000772 RID: 1906 RVA: 0x00028433 File Offset: 0x00026633
		public string VariableName
		{
			get
			{
				return this._varRef.VariableName;
			}
		}

		/// <summary>Gets the type metadata of the element variable.</summary>
		/// <returns>The type metadata of the element variable.</returns>
		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000773 RID: 1907 RVA: 0x00028440 File Offset: 0x00026640
		public TypeUsage VariableType
		{
			get
			{
				return this._varRef.ResultType;
			}
		}

		/// <summary>
		/// Gets the <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbVariableReferenceExpression" /> that references the element variable.
		/// </summary>
		/// <returns>A reference to the element variable.</returns>
		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000774 RID: 1908 RVA: 0x0002844D File Offset: 0x0002664D
		public DbVariableReferenceExpression Variable
		{
			get
			{
				return this._varRef;
			}
		}

		/// <summary>Gets the name assigned to the group element variable.</summary>
		/// <returns>The name assigned to the group element variable.</returns>
		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000775 RID: 1909 RVA: 0x00028455 File Offset: 0x00026655
		public string GroupVariableName
		{
			get
			{
				return this._groupVarRef.VariableName;
			}
		}

		/// <summary>Gets the type metadata of the group element variable.</summary>
		/// <returns>The type metadata of the group element variable.</returns>
		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000776 RID: 1910 RVA: 0x00028462 File Offset: 0x00026662
		public TypeUsage GroupVariableType
		{
			get
			{
				return this._groupVarRef.ResultType;
			}
		}

		/// <summary>
		/// Gets the <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbVariableReferenceExpression" /> that references the group element variable.
		/// </summary>
		/// <returns>A reference to the group element variable.</returns>
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000777 RID: 1911 RVA: 0x0002846F File Offset: 0x0002666F
		public DbVariableReferenceExpression GroupVariable
		{
			get
			{
				return this._groupVarRef;
			}
		}

		/// <summary>
		/// Gets the <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbGroupAggregate" /> that represents the collection of elements in the group.
		/// </summary>
		/// <returns>The elements in the group.</returns>
		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000778 RID: 1912 RVA: 0x00028477 File Offset: 0x00026677
		public DbGroupAggregate GroupAggregate
		{
			get
			{
				if (this._groupAggregate == null)
				{
					this._groupAggregate = DbExpressionBuilder.GroupAggregate(this.GroupVariable);
				}
				return this._groupAggregate;
			}
		}

		// Token: 0x04000258 RID: 600
		private readonly DbExpression _expr;

		// Token: 0x04000259 RID: 601
		private readonly DbVariableReferenceExpression _varRef;

		// Token: 0x0400025A RID: 602
		private readonly DbVariableReferenceExpression _groupVarRef;

		// Token: 0x0400025B RID: 603
		private DbGroupAggregate _groupAggregate;
	}
}
