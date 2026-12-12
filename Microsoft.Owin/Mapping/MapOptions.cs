using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microsoft.Owin.Mapping
{
	/// <summary>
	/// Options for the Map middleware
	/// </summary>
	// Token: 0x02000015 RID: 21
	public class MapOptions
	{
		/// <summary>
		/// The path to match
		/// </summary>
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000BD RID: 189 RVA: 0x000034CE File Offset: 0x000016CE
		// (set) Token: 0x060000BE RID: 190 RVA: 0x000034D6 File Offset: 0x000016D6
		public PathString PathMatch { get; set; }

		/// <summary>
		/// The branch taken for a positive match
		/// </summary>
		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000BF RID: 191 RVA: 0x000034DF File Offset: 0x000016DF
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x000034E7 File Offset: 0x000016E7
		public Func<IDictionary<string, object>, Task> Branch { get; set; }
	}
}
