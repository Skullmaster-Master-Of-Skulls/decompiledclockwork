using System;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// A node that represents a rangeVariable that iterates over a non entity collection.
	/// </summary>
	// Token: 0x02000082 RID: 130
	public sealed class NonentityRangeVariableReferenceNode : SingleValueNode
	{
		/// <summary>
		/// Creates a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.NonentityRangeVariableReferenceNode" />.
		/// </summary>
		/// <param name="name"> The name of the associated rangeVariable</param>
		/// <param name="rangeVariable">Reference to a rangeVariable on the binding stack.</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if input name or rangeVariable is null.</exception>
		// Token: 0x06000310 RID: 784 RVA: 0x0000B03C File Offset: 0x0000923C
		public NonentityRangeVariableReferenceNode(string name, NonentityRangeVariable rangeVariable)
		{
			ExceptionUtils.CheckArgumentNotNull<string>(name, "name");
			ExceptionUtils.CheckArgumentNotNull<NonentityRangeVariable>(rangeVariable, "rangeVariable");
			this.name = name;
			this.typeReference = rangeVariable.TypeReference;
			this.rangeVariable = rangeVariable;
		}

		/// <summary>
		/// Gets the name of the associated rangeVariable.
		/// </summary>
		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000311 RID: 785 RVA: 0x0000B074 File Offset: 0x00009274
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>
		/// Gets the type item referred to by this rangeVariable.
		/// </summary>
		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000312 RID: 786 RVA: 0x0000B07C File Offset: 0x0000927C
		public override IEdmTypeReference TypeReference
		{
			get
			{
				return this.typeReference;
			}
		}

		/// <summary>
		/// Gets the reference to a rangeVariable on the binding stack.
		/// </summary>
		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000313 RID: 787 RVA: 0x0000B084 File Offset: 0x00009284
		public NonentityRangeVariable RangeVariable
		{
			get
			{
				return this.rangeVariable;
			}
		}

		/// <summary>
		/// Gets the kind of this node.
		/// </summary>
		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000314 RID: 788 RVA: 0x0000B08C File Offset: 0x0000928C
		internal override InternalQueryNodeKind InternalKind
		{
			get
			{
				return InternalQueryNodeKind.NonentityRangeVariableReference;
			}
		}

		/// <summary>
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.QueryNodeVisitor`1" /> that walks a tree of <see cref="T:Microsoft.Data.OData.Query.SemanticAst.QueryNode" />s.
		/// </summary>
		/// <typeparam name="T">Type that the visitor will return after visiting this token.</typeparam>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the visitor.</returns>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input visitor is null.</exception>
		// Token: 0x06000315 RID: 789 RVA: 0x0000B08F File Offset: 0x0000928F
		public override T Accept<T>(QueryNodeVisitor<T> visitor)
		{
			ExceptionUtils.CheckArgumentNotNull<QueryNodeVisitor<T>>(visitor, "visitor");
			return visitor.Visit(this);
		}

		/// <summary>
		///  The name of the associated rangeVariable
		/// </summary>
		// Token: 0x040000E1 RID: 225
		private readonly string name;

		/// <summary>
		/// The type item referred to by this rangeVariable.
		/// </summary>
		// Token: 0x040000E2 RID: 226
		private readonly IEdmTypeReference typeReference;

		/// <summary>
		/// Reference to a rangeVariable on the binding stack.
		/// </summary>
		// Token: 0x040000E3 RID: 227
		private readonly NonentityRangeVariable rangeVariable;
	}
}
