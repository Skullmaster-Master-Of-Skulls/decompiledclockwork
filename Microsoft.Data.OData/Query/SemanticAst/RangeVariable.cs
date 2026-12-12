using System;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// A RangeVariable, which represents an iterator variable either over a collection, either of entities or not.
	/// Exists outside of the main SemanticAST, but hooked in via a RangeVariableReferenceNode (either Non-Entity or Entity).
	/// </summary>
	// Token: 0x0200007C RID: 124
	public abstract class RangeVariable : ODataAnnotatable
	{
		/// <summary>
		/// Gets the name of the associated rangeVariable.
		/// </summary>
		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060002F1 RID: 753
		public abstract string Name { get; }

		/// <summary>
		/// Gets the type of entity referenced by this rangeVariable
		/// </summary>
		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060002F2 RID: 754
		public abstract IEdmTypeReference TypeReference { get; }

		/// <summary>
		/// Gets the kind of this rangeVariable.
		/// </summary>
		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060002F3 RID: 755
		public abstract int Kind { get; }
	}
}
