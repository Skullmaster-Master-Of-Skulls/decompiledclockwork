using System;
using Spire.Xls.Core;
using Spire.Xls.Core.Spreadsheet;

namespace Spire.Xls
{
	/// <summary>
	/// Encapsulates the font object used in a spreadsheet
	/// </summary>
	// Token: 0x02000165 RID: 357
	public class XlsFontStyle : XlsFont
	{
		// Token: 0x060010C4 RID: 4292 RVA: 0x000A653C File Offset: 0x000A553C
		internal XlsFontStyle(spr\u2158 A_0, object A_1)
			: base(A_0, A_1)
		{
		}

		// Token: 0x060010C5 RID: 4293 RVA: 0x000A6554 File Offset: 0x000A5554
		internal XlsFontStyle(spr\u2158 A_0, object A_1, spr\u2267 A_2)
			: base(A_0, A_1, A_2)
		{
		}

		// Token: 0x060010C6 RID: 4294 RVA: 0x000A656C File Offset: 0x000A556C
		public XlsFontStyle(IFont basedOn)
			: base(basedOn)
		{
		}
	}
}
