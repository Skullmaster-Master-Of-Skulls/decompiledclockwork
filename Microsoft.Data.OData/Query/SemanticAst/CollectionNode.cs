using System;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// Base class for all semantic metadata bound nodes which represent a composable collection of values.
	/// </summary>
	// Token: 0x0200001D RID: 29
	public abstract class CollectionNode : QueryNode
	{
		/// <summary>
		/// The resouce type of a single item from the collection represented by this node.
		/// </summary>
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000AE RID: 174
		public abstract IEdmTypeReference ItemType { get; }

		/// <summary>
		/// The type of the collection represented by this node.
		/// </summary>
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000AF RID: 175
		public abstract IEdmCollectionTypeReference CollectionType { get; }

		/// <summary>
		/// Gets the kind of this node.
		/// </summary>
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x00003F1B File Offset: 0x0000211B
		public override QueryNodeKind Kind
		{
			get
			{
				return (QueryNodeKind)this.InternalKind;
			}
		}
	}
}
