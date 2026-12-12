using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// Query node representing a binary operator.
	/// </summary>
	// Token: 0x020000AD RID: 173
	public sealed class BinaryOperatorNode : SingleValueNode
	{
		/// <summary>
		/// Create a BinaryOperatorNode
		/// </summary>
		/// <param name="operatorKind">The binary operator type.</param>
		/// <param name="left">The left operand.</param>
		/// <param name="right">The right operand.</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the left or right inputs are null.</exception>
		/// <exception cref="T:Microsoft.Data.OData.ODataException">Throws if the two operands don't have the same type.</exception>
		// Token: 0x06000409 RID: 1033 RVA: 0x0000D34C File Offset: 0x0000B54C
		public BinaryOperatorNode(BinaryOperatorKind operatorKind, SingleValueNode left, SingleValueNode right)
		{
			ExceptionUtils.CheckArgumentNotNull<SingleValueNode>(left, "left");
			ExceptionUtils.CheckArgumentNotNull<SingleValueNode>(right, "right");
			this.operatorKind = operatorKind;
			this.left = left;
			this.right = right;
			if (this.Left == null || this.Right == null || this.Left.TypeReference == null || this.Right.TypeReference == null)
			{
				this.typeReference = null;
				return;
			}
			if (!this.Left.TypeReference.Definition.IsEquivalentTo(this.Right.TypeReference.Definition))
			{
				throw new ODataException(Strings.BinaryOperatorQueryNode_OperandsMustHaveSameTypes(this.Left.TypeReference.ODataFullName(), this.Right.TypeReference.ODataFullName()));
			}
			IEdmPrimitiveTypeReference edmPrimitiveTypeReference = this.Left.TypeReference.AsPrimitive();
			this.typeReference = QueryNodeUtils.GetBinaryOperatorResultType(edmPrimitiveTypeReference, this.OperatorKind);
		}

		/// <summary>
		/// Gets the operator represented by this node.
		/// </summary>
		// Token: 0x170000FF RID: 255
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x0000D431 File Offset: 0x0000B631
		public BinaryOperatorKind OperatorKind
		{
			get
			{
				return this.operatorKind;
			}
		}

		/// <summary>
		/// Gets the left operand.
		/// </summary>
		// Token: 0x17000100 RID: 256
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x0000D439 File Offset: 0x0000B639
		public SingleValueNode Left
		{
			get
			{
				return this.left;
			}
		}

		/// <summary>
		/// Gets the right operand.
		/// </summary>
		// Token: 0x17000101 RID: 257
		// (get) Token: 0x0600040C RID: 1036 RVA: 0x0000D441 File Offset: 0x0000B641
		public SingleValueNode Right
		{
			get
			{
				return this.right;
			}
		}

		/// <summary>
		/// Gets the resource type of the single value this node represents.
		/// </summary>
		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x0000D449 File Offset: 0x0000B649
		public override IEdmTypeReference TypeReference
		{
			get
			{
				return this.typeReference;
			}
		}

		/// <summary>
		/// Gets the kind of this node.
		/// </summary>
		// Token: 0x17000103 RID: 259
		// (get) Token: 0x0600040E RID: 1038 RVA: 0x0000D451 File Offset: 0x0000B651
		internal override InternalQueryNodeKind InternalKind
		{
			get
			{
				return InternalQueryNodeKind.BinaryOperator;
			}
		}

		/// <summary>
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.QueryNodeVisitor`1" /> that walks a tree of <see cref="T:Microsoft.Data.OData.Query.SemanticAst.QueryNode" />s.
		/// </summary>
		/// <typeparam name="T">Type that the visitor will return after visiting this token.</typeparam>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the visitor.</returns>
		/// <exception cref="T:System.ArgumentNullException">throws if the input visitor is null.</exception>
		// Token: 0x0600040F RID: 1039 RVA: 0x0000D454 File Offset: 0x0000B654
		public override T Accept<T>(QueryNodeVisitor<T> visitor)
		{
			ExceptionUtils.CheckArgumentNotNull<QueryNodeVisitor<T>>(visitor, "visitor");
			return visitor.Visit(this);
		}

		/// <summary>
		/// The operator represented by this node.
		/// </summary>
		// Token: 0x04000154 RID: 340
		private readonly BinaryOperatorKind operatorKind;

		/// <summary>
		/// The left operand.
		/// </summary>
		// Token: 0x04000155 RID: 341
		private readonly SingleValueNode left;

		/// <summary>
		/// The right operand.
		/// </summary>
		// Token: 0x04000156 RID: 342
		private readonly SingleValueNode right;

		/// <summary>
		/// Cache for the TypeReference after it has been calculated for the current state of the node.
		/// This can be an expensive calculation so we want to avoid doing it repeatedly.
		/// </summary>
		// Token: 0x04000157 RID: 343
		private IEdmTypeReference typeReference;
	}
}
