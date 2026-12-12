using System;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// Node representing a unary operator.
	/// </summary>
	// Token: 0x020000C3 RID: 195
	public sealed class UnaryOperatorNode : SingleValueNode
	{
		/// <summary>
		/// Creates a UnaryOperatorNode
		/// </summary>
		/// <param name="operatorKind">the kind of operator this node represents</param>
		/// <param name="operand">the operand that this operator modifies</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input operand is null.</exception>
		// Token: 0x060004B7 RID: 1207 RVA: 0x0000FEFE File Offset: 0x0000E0FE
		public UnaryOperatorNode(UnaryOperatorKind operatorKind, SingleValueNode operand)
		{
			ExceptionUtils.CheckArgumentNotNull<SingleValueNode>(operand, "operand");
			this.operand = operand;
			this.operatorKind = operatorKind;
			if (operand == null || operand.TypeReference == null)
			{
				this.typeReference = null;
				return;
			}
			this.typeReference = operand.TypeReference;
		}

		/// <summary>
		/// Gets the operator represented by this node.
		/// </summary>
		// Token: 0x17000123 RID: 291
		// (get) Token: 0x060004B8 RID: 1208 RVA: 0x0000FF3E File Offset: 0x0000E13E
		public UnaryOperatorKind OperatorKind
		{
			get
			{
				return this.operatorKind;
			}
		}

		/// <summary>
		/// Gets the operand of the unary operator.
		/// </summary>
		// Token: 0x17000124 RID: 292
		// (get) Token: 0x060004B9 RID: 1209 RVA: 0x0000FF46 File Offset: 0x0000E146
		public SingleValueNode Operand
		{
			get
			{
				return this.operand;
			}
		}

		/// <summary>
		/// Gets the type of the single value this node represents.
		/// </summary>
		// Token: 0x17000125 RID: 293
		// (get) Token: 0x060004BA RID: 1210 RVA: 0x0000FF4E File Offset: 0x0000E14E
		public override IEdmTypeReference TypeReference
		{
			get
			{
				return this.typeReference;
			}
		}

		/// <summary>
		/// Gets the kind of this query node.
		/// </summary>
		// Token: 0x17000126 RID: 294
		// (get) Token: 0x060004BB RID: 1211 RVA: 0x0000FF56 File Offset: 0x0000E156
		internal override InternalQueryNodeKind InternalKind
		{
			get
			{
				return InternalQueryNodeKind.UnaryOperator;
			}
		}

		/// <summary>
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.QueryNodeVisitor`1" /> that walks a tree of <see cref="T:Microsoft.Data.OData.Query.SemanticAst.QueryNode" />s.
		/// </summary>
		/// <typeparam name="T">Type that the visitor will return after visiting this token.</typeparam>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the visitor.</returns>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input visitor is null.</exception>
		// Token: 0x060004BC RID: 1212 RVA: 0x0000FF59 File Offset: 0x0000E159
		public override T Accept<T>(QueryNodeVisitor<T> visitor)
		{
			ExceptionUtils.CheckArgumentNotNull<QueryNodeVisitor<T>>(visitor, "visitor");
			return visitor.Visit(this);
		}

		/// <summary>
		/// The operand of the unary operator.
		/// </summary>
		// Token: 0x0400019B RID: 411
		private readonly SingleValueNode operand;

		/// <summary>
		/// The operator represented by this node.
		/// </summary>
		// Token: 0x0400019C RID: 412
		private readonly UnaryOperatorKind operatorKind;

		/// <summary>
		/// Cache for the TypeReference after it has been calculated for the current state of the node.
		/// This can be an expensive calculation so we want to avoid doing it repeatedly.
		/// </summary>
		// Token: 0x0400019D RID: 413
		private IEdmTypeReference typeReference;
	}
}
