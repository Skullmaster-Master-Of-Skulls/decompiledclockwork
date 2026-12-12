using System;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// Base class for all semantically bound nodes which represent a composable collection of values.
	/// </summary>
	// Token: 0x02000045 RID: 69
	public abstract class EntityCollectionNode : CollectionNode
	{
		/// <summary>
		/// Get the resouce type of a single entity from the collection represented by this node.
		/// </summary>
		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060001B8 RID: 440
		public abstract IEdmEntityTypeReference EntityItemType { get; }

		/// <summary>
		/// Get the EntitySet that contains this collection.
		/// </summary>
		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060001B9 RID: 441
		public abstract IEdmEntitySet EntitySet { get; }
	}
}
