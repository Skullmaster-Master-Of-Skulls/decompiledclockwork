using System;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// Class that represents a selection of all properties and functions on an entity.
	/// </summary>
	// Token: 0x02000063 RID: 99
	internal sealed class AllSelection : Selection
	{
		/// <summary>
		/// Creates the singleton instance of this class.
		/// </summary>
		// Token: 0x0600026F RID: 623 RVA: 0x00009FA5 File Offset: 0x000081A5
		private AllSelection()
		{
		}

		/// <summary>
		/// Singleton instance of <see cref="T:Microsoft.Data.OData.Query.SemanticAst.AllSelection" />.
		/// </summary>
		// Token: 0x040000A3 RID: 163
		public static readonly AllSelection Instance = new AllSelection();
	}
}
