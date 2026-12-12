using System;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// Class that represents a selecting none of the properties or functions at this level, but there are still relevant expansions in this subtree.
	/// </summary>
	// Token: 0x0200006F RID: 111
	internal sealed class ExpansionsOnly : Selection
	{
		/// <summary>
		/// Creates the singleton instance of this class.
		/// </summary>
		// Token: 0x060002A7 RID: 679 RVA: 0x0000A51E File Offset: 0x0000871E
		private ExpansionsOnly()
		{
		}

		/// <summary>
		/// Get the singleton instance of <see cref="T:Microsoft.Data.OData.Query.SemanticAst.ExpansionsOnly" />.
		/// </summary>
		// Token: 0x040000B9 RID: 185
		public static readonly ExpansionsOnly Instance = new ExpansionsOnly();
	}
}
