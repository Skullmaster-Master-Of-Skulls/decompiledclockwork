using System;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Possible content types of expanded navigation link in ATOM.
	/// </summary>
	// Token: 0x0200021B RID: 539
	internal enum ODataAtomDeserializerExpandedNavigationLinkContent
	{
		/// <summary>No content found, no m:inline.</summary>
		// Token: 0x0400060A RID: 1546
		None,
		/// <summary>Empty content found, m:inline without anything in it. Usually represents null entry.</summary>
		// Token: 0x0400060B RID: 1547
		Empty,
		/// <summary>Expanded entry found.</summary>
		// Token: 0x0400060C RID: 1548
		Entry,
		/// <summary>Expanded feed found.</summary>
		// Token: 0x0400060D RID: 1549
		Feed
	}
}
