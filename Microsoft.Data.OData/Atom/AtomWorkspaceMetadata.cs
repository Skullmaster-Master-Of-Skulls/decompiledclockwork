using System;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Atom metadata description for a workspace.
	/// </summary>
	// Token: 0x0200026B RID: 619
	public sealed class AtomWorkspaceMetadata
	{
		/// <summary>Gets or sets the title of the workspace.</summary>
		/// <returns>The title of the workspace.</returns>
		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06001470 RID: 5232 RVA: 0x0004C8C8 File Offset: 0x0004AAC8
		// (set) Token: 0x06001471 RID: 5233 RVA: 0x0004C8D0 File Offset: 0x0004AAD0
		public AtomTextConstruct Title { get; set; }
	}
}
