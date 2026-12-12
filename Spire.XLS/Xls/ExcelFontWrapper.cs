using System;
using Spire.Xls.Core.Spreadsheet;

namespace Spire.Xls
{
	/// <summary>
	/// Encapsulates the font object used in a spreadsheet
	/// </summary>
	// Token: 0x02000057 RID: 87
	public class ExcelFontWrapper : FontWrapper
	{
		// Token: 0x06000847 RID: 2119 RVA: 0x00056AC4 File Offset: 0x00055AC4
		public ExcelFontWrapper()
		{
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x00056AD8 File Offset: 0x00055AD8
		internal ExcelFontWrapper(XlsFont A_0)
			: base(A_0)
		{
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x00056AEC File Offset: 0x00055AEC
		internal ExcelFontWrapper(XlsFont A_0, bool A_1, bool A_2)
			: base(A_0, A_1, A_2)
		{
		}
	}
}
