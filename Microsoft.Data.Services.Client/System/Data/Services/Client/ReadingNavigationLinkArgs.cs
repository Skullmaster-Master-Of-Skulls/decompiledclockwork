using System;
using Microsoft.Data.OData;

namespace System.Data.Services.Client
{
	/// <summary>
	/// The reading navigation link arguments
	/// </summary>
	// Token: 0x02000050 RID: 80
	public sealed class ReadingNavigationLinkArgs
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Services.Client.ReadingNavigationLinkArgs" /> class.
		/// </summary>
		/// <param name="link">The link.</param>
		// Token: 0x0600029F RID: 671 RVA: 0x0000CE8C File Offset: 0x0000B08C
		public ReadingNavigationLinkArgs(ODataNavigationLink link)
		{
			Util.CheckArgumentNull<ODataNavigationLink>(link, "link");
			this.Link = link;
		}

		/// <summary>
		/// Gets the link.
		/// </summary>
		/// <value>
		/// The link.
		/// </value>
		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x0000CEA7 File Offset: 0x0000B0A7
		// (set) Token: 0x060002A1 RID: 673 RVA: 0x0000CEAF File Offset: 0x0000B0AF
		public ODataNavigationLink Link { get; private set; }
	}
}
