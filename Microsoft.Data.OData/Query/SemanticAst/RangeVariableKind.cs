using System;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// Enumeration of the different kinds of RangeVariables.
	/// </summary>
	// Token: 0x02000083 RID: 131
	public static class RangeVariableKind
	{
		/// <summary>
		/// A range variable that referrs to entity types.
		/// </summary>
		// Token: 0x040000E4 RID: 228
		public const int Entity = 0;

		/// <summary>
		/// A range variable that referrs to non-entity types.
		/// </summary>
		// Token: 0x040000E5 RID: 229
		public const int Nonentity = 1;
	}
}
