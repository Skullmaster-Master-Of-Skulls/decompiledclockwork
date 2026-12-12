using System;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// Node representing a type segment that casts an entity collection node.
	/// </summary>
	// Token: 0x02000078 RID: 120
	public sealed class EntityCollectionCastNode : EntityCollectionNode
	{
		/// <summary>
		/// Create a CollectionCastNode with the given source node and the given target type.
		/// </summary>
		/// <param name="source">Parent <see cref="T:Microsoft.Data.OData.Query.SemanticAst.CollectionNode" /> that is being cast.</param>
		/// <param name="entityType">Type to cast to.</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input source or entityType are null.</exception>
		// Token: 0x060002D3 RID: 723 RVA: 0x0000AC0C File Offset: 0x00008E0C
		public EntityCollectionCastNode(EntityCollectionNode source, IEdmEntityType entityType)
		{
			ExceptionUtils.CheckArgumentNotNull<EntityCollectionNode>(source, "source");
			ExceptionUtils.CheckArgumentNotNull<IEdmEntityType>(entityType, "entityType");
			this.source = source;
			this.edmTypeReference = new EdmEntityTypeReference(entityType, false);
			this.entitySet = source.EntitySet;
			this.collectionTypeReference = EdmCoreModel.GetCollection(this.edmTypeReference);
		}

		/// <summary>
		/// Gets the entity collection node that we're casting.
		/// </summary>
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060002D4 RID: 724 RVA: 0x0000AC66 File Offset: 0x00008E66
		public EntityCollectionNode Source
		{
			get
			{
				return this.source;
			}
		}

		/// <summary>
		/// Gets the type that we're casting all items in this collection to.
		/// </summary>
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x0000AC6E File Offset: 0x00008E6E
		public override IEdmTypeReference ItemType
		{
			get
			{
				return this.edmTypeReference;
			}
		}

		/// <summary>
		/// The type of the collection represented by this node.
		/// </summary>
		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060002D6 RID: 726 RVA: 0x0000AC76 File Offset: 0x00008E76
		public override IEdmCollectionTypeReference CollectionType
		{
			get
			{
				return this.collectionTypeReference;
			}
		}

		/// <summary>
		/// Gets the entity type that we're casting all items in this collection to.
		/// </summary>
		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060002D7 RID: 727 RVA: 0x0000AC7E File Offset: 0x00008E7E
		public override IEdmEntityTypeReference EntityItemType
		{
			get
			{
				return this.edmTypeReference;
			}
		}

		/// <summary>
		/// Gets the EntitySet that our collection comes from.
		/// </summary>
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060002D8 RID: 728 RVA: 0x0000AC86 File Offset: 0x00008E86
		public override IEdmEntitySet EntitySet
		{
			get
			{
				return this.entitySet;
			}
		}

		/// <summary>
		/// Gets the kind of this node.
		/// </summary>
		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060002D9 RID: 729 RVA: 0x0000AC8E File Offset: 0x00008E8E
		internal override InternalQueryNodeKind InternalKind
		{
			get
			{
				return InternalQueryNodeKind.EntityCollectionCast;
			}
		}

		/// <summary>
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.QueryNodeVisitor`1" /> that walk a tree of <see cref="T:Microsoft.Data.OData.Query.SemanticAst.QueryNode" />s.
		/// </summary>
		/// <typeparam name="T">Type that the visitor will return after visiting this token.</typeparam>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the visitor.</returns>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input visitor is null.</exception>
		// Token: 0x060002DA RID: 730 RVA: 0x0000AC92 File Offset: 0x00008E92
		public override T Accept<T>(QueryNodeVisitor<T> visitor)
		{
			ExceptionUtils.CheckArgumentNotNull<QueryNodeVisitor<T>>(visitor, "visitor");
			return visitor.Visit(this);
		}

		/// <summary>
		/// The entity collection node that we're casting.
		/// </summary>
		// Token: 0x040000C7 RID: 199
		private readonly EntityCollectionNode source;

		/// <summary>
		/// The target type that we're casting our entity collection node to.
		/// </summary>
		// Token: 0x040000C8 RID: 200
		private readonly IEdmEntityTypeReference edmTypeReference;

		/// <summary>
		/// the type of the collection returned by this function
		/// </summary>
		// Token: 0x040000C9 RID: 201
		private readonly IEdmCollectionTypeReference collectionTypeReference;

		/// <summary>
		/// The EntitySet that our collection comes from.
		/// </summary>
		// Token: 0x040000CA RID: 202
		private readonly IEdmEntitySet entitySet;
	}
}
