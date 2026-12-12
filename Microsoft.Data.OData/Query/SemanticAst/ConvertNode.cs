using System;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// Node representing a conversion of primitive type to another type.
	/// </summary>
	// Token: 0x020000AC RID: 172
	public sealed class ConvertNode : SingleValueNode
	{
		/// <summary>
		/// Constructs a ConvertNode.
		/// </summary>
		/// <param name="source">The node to convert.</param>
		/// <param name="typeReference"> The type to convert the node to</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input source or typeReference is null.</exception>
		// Token: 0x06000404 RID: 1028 RVA: 0x0000D2F8 File Offset: 0x0000B4F8
		public ConvertNode(SingleValueNode source, IEdmTypeReference typeReference)
		{
			ExceptionUtils.CheckArgumentNotNull<SingleValueNode>(source, "source");
			ExceptionUtils.CheckArgumentNotNull<IEdmTypeReference>(typeReference, "typeReference");
			this.source = source;
			this.typeReference = typeReference;
		}

		/// <summary>
		/// Get the source value to convert.
		/// </summary>
		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x0000D324 File Offset: 0x0000B524
		public SingleValueNode Source
		{
			get
			{
				return this.source;
			}
		}

		/// <summary>
		/// Get the type we're converting to.
		/// </summary>
		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000406 RID: 1030 RVA: 0x0000D32C File Offset: 0x0000B52C
		public override IEdmTypeReference TypeReference
		{
			get
			{
				return this.typeReference;
			}
		}

		/// <summary>
		/// Get the kind of this node.
		/// </summary>
		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000407 RID: 1031 RVA: 0x0000D334 File Offset: 0x0000B534
		internal override InternalQueryNodeKind InternalKind
		{
			get
			{
				return InternalQueryNodeKind.Convert;
			}
		}

		/// <summary>
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.QueryNodeVisitor`1" /> that walks a tree of <see cref="T:Microsoft.Data.OData.Query.SemanticAst.QueryNode" />s.
		/// </summary>
		/// <typeparam name="T">Type that the visitor will return after visiting this token.</typeparam>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the visitor.</returns>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input visitor is null.</exception>
		// Token: 0x06000408 RID: 1032 RVA: 0x0000D337 File Offset: 0x0000B537
		public override T Accept<T>(QueryNodeVisitor<T> visitor)
		{
			ExceptionUtils.CheckArgumentNotNull<QueryNodeVisitor<T>>(visitor, "visitor");
			return visitor.Visit(this);
		}

		/// <summary>
		/// The source value to convert.
		/// </summary>
		// Token: 0x04000152 RID: 338
		private readonly SingleValueNode source;

		/// <summary>
		/// The target type that the source will be converted to.
		/// </summary>
		// Token: 0x04000153 RID: 339
		private readonly IEdmTypeReference typeReference;
	}
}
