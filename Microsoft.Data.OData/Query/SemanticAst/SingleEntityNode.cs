using System;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// Base class for all semantic metadata bound nodes which represent a single composable entity value.
	/// </summary>
	// Token: 0x0200007F RID: 127
	public abstract class SingleEntityNode : SingleValueNode
	{
		/// <summary>
		/// Gets the EntitySet containing this single entity.
		/// </summary>
		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000300 RID: 768
		public abstract IEdmEntitySet EntitySet { get; }

		/// <summary>
		/// Gets the type of this single entity.
		/// </summary>
		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000301 RID: 769
		public abstract IEdmEntityTypeReference EntityTypeReference { get; }
	}
}
