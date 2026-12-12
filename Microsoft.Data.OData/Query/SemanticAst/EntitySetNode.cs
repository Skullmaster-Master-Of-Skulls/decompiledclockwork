using System;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;
using Microsoft.Data.OData.Query.Metadata;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// Node representing an entity set.
	/// TODO : This should be deleted but it is used in many, many tests.
	/// </summary>
	// Token: 0x020000D8 RID: 216
	internal sealed class EntitySetNode : EntityCollectionNode
	{
		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.Query.SemanticAst.EntitySetNode" />
		/// </summary>
		/// <param name="entitySet">The entity set this node represents</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input entitySet is null.</exception>
		// Token: 0x0600053C RID: 1340 RVA: 0x00011E40 File Offset: 0x00010040
		public EntitySetNode(IEdmEntitySet entitySet)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmEntitySet>(entitySet, "entitySet");
			this.entitySet = entitySet;
			this.entityType = new EdmEntityTypeReference(UriEdmHelpers.GetEntitySetElementType(this.EntitySet), false);
			this.collectionTypeReference = EdmCoreModel.GetCollection(this.entityType);
		}

		/// <summary>
		/// Gets the resouce type of a single entity in the entity set.
		/// </summary>
		// Token: 0x1700015C RID: 348
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x00011E8D File Offset: 0x0001008D
		public override IEdmTypeReference ItemType
		{
			get
			{
				return this.entityType;
			}
		}

		/// <summary>
		/// The type of the collection represented by this node.
		/// </summary>
		// Token: 0x1700015D RID: 349
		// (get) Token: 0x0600053E RID: 1342 RVA: 0x00011E95 File Offset: 0x00010095
		public override IEdmCollectionTypeReference CollectionType
		{
			get
			{
				return this.collectionTypeReference;
			}
		}

		/// <summary>
		/// Gets the resouce type of a single entity in the entity set.
		/// </summary>
		// Token: 0x1700015E RID: 350
		// (get) Token: 0x0600053F RID: 1343 RVA: 0x00011E9D File Offset: 0x0001009D
		public override IEdmEntityTypeReference EntityItemType
		{
			get
			{
				return this.entityType;
			}
		}

		/// <summary>
		/// Gets the entity set this node represents.
		/// </summary>
		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000540 RID: 1344 RVA: 0x00011EA5 File Offset: 0x000100A5
		public override IEdmEntitySet EntitySet
		{
			get
			{
				return this.entitySet;
			}
		}

		/// <summary>
		/// Gets the kind for this node.
		/// </summary>
		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000541 RID: 1345 RVA: 0x00011EAD File Offset: 0x000100AD
		internal override InternalQueryNodeKind InternalKind
		{
			get
			{
				return InternalQueryNodeKind.EntitySet;
			}
		}

		/// <summary>
		/// The entity set this node represents.
		/// </summary>
		// Token: 0x04000225 RID: 549
		private readonly IEdmEntitySet entitySet;

		/// <summary>
		/// The resouce type of a single entity in the entity set.
		/// </summary>
		// Token: 0x04000226 RID: 550
		private readonly IEdmEntityTypeReference entityType;

		/// <summary>
		/// the type of the collection returned by this function
		/// </summary>
		// Token: 0x04000227 RID: 551
		private readonly IEdmCollectionTypeReference collectionTypeReference;
	}
}
