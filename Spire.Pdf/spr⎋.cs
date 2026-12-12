using System;
using Spire.Pdf.General.Render.Font.OpenTypeFile;

// Token: 0x02000A83 RID: 2691
internal class spr\u238B
{
	// Token: 0x06005467 RID: 21607 RVA: 0x0043BCB8 File Offset: 0x0043ACB8
	public spr\u238B(int A_0, int A_1, bool A_2)
	{
		this.ᜀ = A_0;
		this.ᜁ = A_1;
		this.ᜂ = A_2;
	}

	// Token: 0x06005468 RID: 21608 RVA: 0x0043BCE0 File Offset: 0x0043ACE0
	public spr\u238B(Table_glyf.SimpleGlyph.Coordinate[] A_0, int A_1)
	{
		this.ᜀ = (int)A_0[A_1].x;
		this.ᜁ = (int)A_0[A_1].y;
		this.ᜂ = A_0[A_1].bOnCurve;
	}

	// Token: 0x04003C4B RID: 15435
	internal int ᜀ;

	// Token: 0x04003C4C RID: 15436
	internal int ᜁ;

	// Token: 0x04003C4D RID: 15437
	internal bool ᜂ;
}
