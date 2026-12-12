using System;

namespace Microsoft.Data.Edm
{
	/// <summary>
	/// Represents an EDM documentation.
	/// </summary>
	// Token: 0x0200016A RID: 362
	public interface IEdmDocumentation
	{
		/// <summary>
		/// Gets a summary of this documentation.
		/// </summary>
		// Token: 0x17000311 RID: 785
		// (get) Token: 0x060007A3 RID: 1955
		string Summary { get; }

		/// <summary>
		/// Gets a long description of this documentation.
		/// </summary>
		// Token: 0x17000312 RID: 786
		// (get) Token: 0x060007A4 RID: 1956
		string Description { get; }
	}
}
