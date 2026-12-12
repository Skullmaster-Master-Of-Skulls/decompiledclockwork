using System;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// Base class for all semantic metadata bound nodes which represent a single composable value.
	/// </summary>
	// Token: 0x0200007E RID: 126
	public abstract class SingleValueNode : QueryNode
	{
		/// <summary>
		/// Gets the type of the single value this node represents.
		/// </summary>
		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060002FD RID: 765
		public abstract IEdmTypeReference TypeReference { get; }

		/// <summary>
		/// Gets the kind of this node.
		/// </summary>
		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060002FE RID: 766 RVA: 0x0000AF21 File Offset: 0x00009121
		public override QueryNodeKind Kind
		{
			get
			{
				return (QueryNodeKind)this.InternalKind;
			}
		}
	}
}
