using System;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// A RangeVariable inside an any or all expression that doesn't refer to an entity set
	/// </summary>
	// Token: 0x0200007D RID: 125
	public sealed class EntityRangeVariable : RangeVariable
	{
		/// <summary>
		/// Creates a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.EntityRangeVariable" />.
		/// </summary>
		/// <param name="name"> The name of the associated any/all parameter (null if none)</param>
		/// <param name="entityType">The entity type of each item in the collection that this range variable iterates over.</param>
		/// <param name="entityCollectionNode">The Entity collection that this rangeVariable node iterates over</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input name or entityType is null.</exception>
		// Token: 0x060002F5 RID: 757 RVA: 0x0000AE6C File Offset: 0x0000906C
		public EntityRangeVariable(string name, IEdmEntityTypeReference entityType, EntityCollectionNode entityCollectionNode)
		{
			ExceptionUtils.CheckArgumentNotNull<string>(name, "name");
			ExceptionUtils.CheckArgumentNotNull<IEdmEntityTypeReference>(entityType, "entityType");
			this.name = name;
			this.entityTypeReference = entityType;
			this.entityCollectionNode = entityCollectionNode;
			this.entitySet = ((entityCollectionNode != null) ? entityCollectionNode.EntitySet : null);
		}

		/// <summary>
		/// Creates a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.EntityRangeVariable" />.
		/// </summary>
		/// <param name="name"> The name of the associated any/all parameter (null if none)</param>
		/// <param name="entityType">The entity type of each item in the collection that this range variable iterates over.</param>
		/// <param name="entitySet">The Entity set of the collection this node iterates over.</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input name or entityType is null.</exception>
		// Token: 0x060002F6 RID: 758 RVA: 0x0000AEBC File Offset: 0x000090BC
		public EntityRangeVariable(string name, IEdmEntityTypeReference entityType, IEdmEntitySet entitySet)
		{
			ExceptionUtils.CheckArgumentNotNull<string>(name, "name");
			ExceptionUtils.CheckArgumentNotNull<IEdmEntityTypeReference>(entityType, "entityType");
			this.name = name;
			this.entityTypeReference = entityType;
			this.entityCollectionNode = null;
			this.entitySet = entitySet;
		}

		/// <summary>
		/// Gets the name of the associated any/all parameter (null if none)
		/// </summary>
		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x0000AEF6 File Offset: 0x000090F6
		public override string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>
		/// Gets the Entity collection that this rangeVariable node iterates over
		/// </summary>
		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060002F8 RID: 760 RVA: 0x0000AEFE File Offset: 0x000090FE
		public EntityCollectionNode EntityCollectionNode
		{
			get
			{
				return this.entityCollectionNode;
			}
		}

		/// <summary>
		/// Gets the Entity set of the collection this node iterates over.
		/// </summary>
		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x0000AF06 File Offset: 0x00009106
		public IEdmEntitySet EntitySet
		{
			get
			{
				return this.entitySet;
			}
		}

		/// <summary>
		/// Gets the entity type of each item in the collection that this range variable iterates over.
		/// </summary>
		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060002FA RID: 762 RVA: 0x0000AF0E File Offset: 0x0000910E
		public override IEdmTypeReference TypeReference
		{
			get
			{
				return this.entityTypeReference;
			}
		}

		/// <summary>
		/// Gets the entity type of each item in the collection that this range variable iterates over.
		/// </summary>
		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060002FB RID: 763 RVA: 0x0000AF16 File Offset: 0x00009116
		public IEdmEntityTypeReference EntityTypeReference
		{
			get
			{
				return this.entityTypeReference;
			}
		}

		/// <summary>
		/// Gets the kind of this node.
		/// </summary>
		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060002FC RID: 764 RVA: 0x0000AF1E File Offset: 0x0000911E
		public override int Kind
		{
			get
			{
				return 0;
			}
		}

		/// <summary>
		///  The name of the associated any/all parameter (null if none)
		/// </summary>
		// Token: 0x040000D6 RID: 214
		private readonly string name;

		/// <summary>
		/// The Entity collection that this rangeVariable node iterates over
		/// </summary>
		// Token: 0x040000D7 RID: 215
		private readonly EntityCollectionNode entityCollectionNode;

		/// <summary>
		/// The Entity set of the collection this node iterates over.
		/// </summary>
		// Token: 0x040000D8 RID: 216
		private readonly IEdmEntitySet entitySet;

		/// <summary>
		/// The entity type of each item in the collection that this range variable iterates over.
		/// </summary>
		// Token: 0x040000D9 RID: 217
		private readonly IEdmEntityTypeReference entityTypeReference;
	}
}
