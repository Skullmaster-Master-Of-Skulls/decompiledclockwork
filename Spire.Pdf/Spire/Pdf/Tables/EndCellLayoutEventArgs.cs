using System;
using System.Drawing;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Tables
{
	/// <summary>
	/// Represents arguments of EndCellLayout Event.
	/// </summary>
	// Token: 0x02000104 RID: 260
	public class EndCellLayoutEventArgs : CellLayoutEventArgs
	{
		// Token: 0x0600085D RID: 2141 RVA: 0x000A92FC File Offset: 0x000A82FC
		internal EndCellLayoutEventArgs(PdfCanvas A_0, int A_1, int A_2, RectangleF A_3, string A_4)
			: base(A_0, A_1, A_2, A_3, A_4)
		{
		}
	}
}
