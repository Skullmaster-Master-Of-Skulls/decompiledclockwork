using System;
using System.Collections.Generic;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// Node representing a key lookup on a collection.
	/// </summary>
	// Token: 0x020000CA RID: 202
	internal sealed class KeyLookupNode : SingleEntityNode
	{
		/// <summary>
		/// Constructs a KeyLookupNode.
		/// </summary>
		/// <param name="source">The collection that this key is referring to.</param>
		/// <param name="keyPropertyValues">List of the properties and their values that we use to look up our return value.</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input source is null.</exception>
		// Token: 0x060004F0 RID: 1264 RVA: 0x000114D0 File Offset: 0x0000F6D0
		public KeyLookupNode(EntityCollectionNode source, IEnumerable<KeyPropertyValue> keyPropertyValues)
		{
			ExceptionUtils.CheckArgumentNotNull<EntityCollectionNode>(source, "source");
			this.source = source;
			this.entitySet = source.EntitySet;
			this.entityTypeReference = source.EntityItemType;
			this.keyPropertyValues = keyPropertyValues;
		}

		/// <summary>
		/// Gets the collection that this key is referring to.
		/// </summary>
		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060004F1 RID: 1265 RVA: 0x00011509 File Offset: 0x0000F709
		public EntityCollectionNode Source
		{
			get
			{
				return this.source;
			}
		}

		/// <summary>
		/// Gets the list of the properties and their values that we use to look up our return value.
		/// </summary>
		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060004F2 RID: 1266 RVA: 0x00011511 File Offset: 0x0000F711
		public IEnumerable<KeyPropertyValue> KeyPropertyValues
		{
			get
			{
				return this.keyPropertyValues;
			}
		}

		/// <summary>
		/// Gets the resouce type of the single value that the key referrs to.
		/// </summary>
		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060004F3 RID: 1267 RVA: 0x00011519 File Offset: 0x0000F719
		public override IEdmTypeReference TypeReference
		{
			get
			{
				return this.entityTypeReference;
			}
		}

		/// <summary>
		/// Gets the resouce type of the single value that the key referrs to.
		/// </summary>
		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060004F4 RID: 1268 RVA: 0x00011521 File Offset: 0x0000F721
		public override IEdmEntityTypeReference EntityTypeReference
		{
			get
			{
				return this.entityTypeReference;
			}
		}

		/// <summary>
		/// Gets the EntitySet that contains the collection this key referrs to.
		/// </summary>
		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060004F5 RID: 1269 RVA: 0x00011529 File Offset: 0x0000F729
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
		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060004F6 RID: 1270 RVA: 0x00011531 File Offset: 0x0000F731
		internal override InternalQueryNodeKind InternalKind
		{
			get
			{
				return InternalQueryNodeKind.KeyLookup;
			}
		}

		/// <summary>
		/// The collection that this key is referring to.
		/// </summary>
		// Token: 0x040001D2 RID: 466
		private readonly EntityCollectionNode source;

		/// <summary>
		/// The EntitySet containing the collection this key referrs to.
		/// </summary>
		// Token: 0x040001D3 RID: 467
		private readonly IEdmEntitySet entitySet;

		/// <summary>
		/// The resouce type of the single value the key referrs to.
		/// </summary>
		// Token: 0x040001D4 RID: 468
		private readonly IEdmEntityTypeReference entityTypeReference;

		/// <summary>
		/// List of the properties and their values that we use to look up our return value.
		/// </summary>
		// Token: 0x040001D5 RID: 469
		private readonly IEnumerable<KeyPropertyValue> keyPropertyValues;
	}
}
