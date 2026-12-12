using System;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// Semantic node that represents a single-value open property access, which is not bound to an EDM model.
	/// </summary>
	// Token: 0x020001EC RID: 492
	public sealed class SingleValueOpenPropertyAccessNode : SingleValueNode
	{
		/// <summary>
		/// Constructs a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.SingleValueOpenPropertyAccessNode" />.
		/// </summary>
		/// <param name="source">The value containing this property.</param>
		/// <param name="openPropertyName">The name of the open property to be bound outside the EDM model.</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input source or openPropertyName is null.</exception>
		// Token: 0x06000F2B RID: 3883 RVA: 0x00036A46 File Offset: 0x00034C46
		public SingleValueOpenPropertyAccessNode(SingleValueNode source, string openPropertyName)
		{
			ExceptionUtils.CheckArgumentNotNull<SingleValueNode>(source, "source");
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(openPropertyName, "openPropertyName");
			this.name = openPropertyName;
			this.source = source;
		}

		/// <summary>
		///  Gets the value containing this property.
		/// </summary>
		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000F2C RID: 3884 RVA: 0x00036A72 File Offset: 0x00034C72
		public SingleValueNode Source
		{
			get
			{
				return this.source;
			}
		}

		/// <summary>
		/// Gets the name of the open property to be bound outside the EDM model.
		/// </summary>
		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000F2D RID: 3885 RVA: 0x00036A7A File Offset: 0x00034C7A
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>
		/// Gets the type of the single value this node represents.
		/// </summary>
		/// <remarks>
		/// The value of this property will always be null for open properties.
		/// </remarks>
		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000F2E RID: 3886 RVA: 0x00036A82 File Offset: 0x00034C82
		public override IEdmTypeReference TypeReference
		{
			get
			{
				return null;
			}
		}

		/// <summary>
		/// Gets the kind of this query node.
		/// </summary>
		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000F2F RID: 3887 RVA: 0x00036A85 File Offset: 0x00034C85
		internal override InternalQueryNodeKind InternalKind
		{
			get
			{
				return InternalQueryNodeKind.SingleValueOpenPropertyAccess;
			}
		}

		/// <summary>
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.QueryNodeVisitor`1" /> that walks a tree of <see cref="T:Microsoft.Data.OData.Query.SemanticAst.QueryNode" />s.
		/// </summary>
		/// <typeparam name="T">Type that the visitor will return after visiting this token.</typeparam>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the visitor.</returns>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input visitor is null.</exception>
		// Token: 0x06000F30 RID: 3888 RVA: 0x00036A89 File Offset: 0x00034C89
		public override T Accept<T>(QueryNodeVisitor<T> visitor)
		{
			ExceptionUtils.CheckArgumentNotNull<QueryNodeVisitor<T>>(visitor, "visitor");
			return visitor.Visit(this);
		}

		/// <summary>
		/// The value containing this property.
		/// </summary>
		// Token: 0x04000537 RID: 1335
		private readonly SingleValueNode source;

		/// <summary>
		/// The name of the open property to be bound outside the EDM model.
		/// </summary>
		// Token: 0x04000538 RID: 1336
		private readonly string name;
	}
}
