using System;
using System.Collections.Generic;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class representing the a workspace of a data service.
	/// </summary>
	// Token: 0x02000279 RID: 633
	public sealed class ODataWorkspace : ODataAnnotatable
	{
		/// <summary>Gets or sets the set of collections in the workspace.</summary>
		/// <returns>The set of collections in the workspace.</returns>
		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x060014F2 RID: 5362 RVA: 0x0004E257 File Offset: 0x0004C457
		// (set) Token: 0x060014F3 RID: 5363 RVA: 0x0004E25F File Offset: 0x0004C45F
		public IEnumerable<ODataResourceCollectionInfo> Collections { get; set; }
	}
}
