using System;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// Node representing a type segment that casts a single entity parent node.
	/// </summary>
	// Token: 0x020000C1 RID: 193
	public sealed class SingleEntityCastNode : SingleEntityNode
	{
		/// <summary>
		/// Created a SingleEntityCastNode with the given source node and the given type to cast to.
		/// </summary>
		/// <param name="source"> Source <see cref="T:Microsoft.Data.OData.Query.SemanticAst.SingleValueNode" /> that is being cast.</param>
		/// <param name="entityType">Type to cast to.</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input entityType is null.</exception>
		// Token: 0x060004AA RID: 1194 RVA: 0x0000FE46 File Offset: 0x0000E046
		public SingleEntityCastNode(SingleEntityNode source, IEdmEntityType entityType)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmEntityType>(entityType, "entityType");
			this.source = source;
			this.entitySet = ((source != null) ? source.EntitySet : null);
			this.entityTypeReference = new EdmEntityTypeReference(entityType, false);
		}

		/// <summary>
		/// Gets the entity that we're casting to a different type.
		/// </summary>
		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060004AB RID: 1195 RVA: 0x0000FE7F File Offset: 0x0000E07F
		public SingleEntityNode Source
		{
			get
			{
				return this.source;
			}
		}

		/// <summary>
		/// Gets the target type that the source is cast to.
		/// </summary>
		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060004AC RID: 1196 RVA: 0x0000FE87 File Offset: 0x0000E087
		public override IEdmTypeReference TypeReference
		{
			get
			{
				return this.entityTypeReference;
			}
		}

		/// <summary>
		/// Gets the target type that the source is cast to.
		/// </summary>
		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060004AD RID: 1197 RVA: 0x0000FE8F File Offset: 0x0000E08F
		public override IEdmEntityTypeReference EntityTypeReference
		{
			get
			{
				return this.entityTypeReference;
			}
		}

		/// <summary>
		/// Gets the EntitySet containing the source entity..
		/// </summary>
		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060004AE RID: 1198 RVA: 0x0000FE97 File Offset: 0x0000E097
		public override IEdmEntitySet EntitySet
		{
			get
			{
				return this.entitySet;
			}
		}

		/// <summary>
		/// Gets the kind of this query node.
		/// </summary>
		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060004AF RID: 1199 RVA: 0x0000FE9F File Offset: 0x0000E09F
		internal override InternalQueryNodeKind InternalKind
		{
			get
			{
				return InternalQueryNodeKind.SingleEntityCast;
			}
		}

		/// <summary>
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.QueryNodeVisitor`1" /> that walks a tree of <see cref="T:Microsoft.Data.OData.Query.SemanticAst.QueryNode" />s.
		/// </summary>
		/// <typeparam name="T">Type that the visitor will return after visiting this token.</typeparam>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the visitor.</returns>
		// Token: 0x060004B0 RID: 1200 RVA: 0x0000FEA3 File Offset: 0x0000E0A3
		public override T Accept<T>(QueryNodeVisitor<T> visitor)
		{
			ExceptionUtils.CheckArgumentNotNull<QueryNodeVisitor<T>>(visitor, "visitor");
			return visitor.Visit(this);
		}

		/// <summary>
		/// The entity that we're casting to a different type.
		/// </summary>
		// Token: 0x04000196 RID: 406
		private readonly SingleEntityNode source;

		/// <summary>
		/// The target type that the source is cast to.
		/// </summary>
		// Token: 0x04000197 RID: 407
		private readonly IEdmEntityTypeReference entityTypeReference;

		/// <summary>
		/// The EntitySet containing the source entity.
		/// </summary>
		// Token: 0x04000198 RID: 408
		private readonly IEdmEntitySet entitySet;
	}
}
