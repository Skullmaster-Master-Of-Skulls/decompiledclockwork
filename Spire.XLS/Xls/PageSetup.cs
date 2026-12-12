using System;
using System.Collections.Generic;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Spreadsheet;

namespace Spire.Xls
{
	/// <summary>
	/// Represents the page setup description. The PageSetup object contains all page setup attributes (left margin, bottom margin, paper size, and so on) as properties.
	/// </summary>
	// Token: 0x0200016C RID: 364
	public class PageSetup : XlsPageSetup
	{
		// Token: 0x06001159 RID: 4441 RVA: 0x000AA34C File Offset: 0x000A934C
		internal PageSetup(spr\u2158 A_0, object A_1)
			: base(A_0, A_1)
		{
		}

		// Token: 0x0600115A RID: 4442 RVA: 0x000AA364 File Offset: 0x000A9364
		[CLSCompliant(false)]
		internal PageSetup(spr\u2158 A_0, object A_1, List<BiffRecordRaw> A_2, int A_3)
			: base(A_0, A_1, A_2, A_3)
		{
		}
	}
}
