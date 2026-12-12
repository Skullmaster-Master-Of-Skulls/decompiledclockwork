using System;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// Singleton sentinal instance of <see cref="T:Microsoft.Data.OData.Query.SemanticAst.Selection" /> that indicates that $select has not been processed yet. Should never be exposed to the user.
	/// </summary>
	// Token: 0x02000089 RID: 137
	internal sealed class UnknownSelection : Selection
	{
		/// <summary>
		/// Creates the singleton instance of this class.
		/// </summary>
		// Token: 0x0600033F RID: 831 RVA: 0x0000B62A File Offset: 0x0000982A
		private UnknownSelection()
		{
		}

		/// <summary>
		/// Singleton instance of <see cref="T:Microsoft.Data.OData.Query.SemanticAst.UnknownSelection" />.
		/// </summary>
		// Token: 0x040000F9 RID: 249
		public static readonly UnknownSelection Instance = new UnknownSelection();
	}
}
