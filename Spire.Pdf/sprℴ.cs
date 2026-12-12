using System;
using System.Drawing;
using Spire.Pdf.Actions;

// Token: 0x02000AFC RID: 2812
internal class sprℴ
{
	// Token: 0x06005814 RID: 22548 RVA: 0x00467DA8 File Offset: 0x00466DA8
	public float ᜁ()
	{
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return this.ᜀ;
	}

	// Token: 0x06005815 RID: 22549 RVA: 0x00467DEC File Offset: 0x00466DEC
	public void ᜀ(float A_0)
	{
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		this.ᜀ = A_0;
	}

	// Token: 0x06005816 RID: 22550 RVA: 0x00467E30 File Offset: 0x00466E30
	public float ᜀ()
	{
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		return this.ᜁ;
	}

	// Token: 0x06005817 RID: 22551 RVA: 0x00467E74 File Offset: 0x00466E74
	public void ᜁ(float A_0)
	{
		int num = 18;
		while (A_0 < 0f)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue68f\uf391\uf893\ue395ﶗ", num), A_0, PdfNamedAction.b("\ud88f\uf791ﶓ\uf195\uf097\uee99벛ﶝ솟첡蒣좥잧\udea9貫청햯銱\ud8b3펵쮷즹鲻躽", num));
			}
		}
		this.ᜁ = A_0;
	}

	// Token: 0x06005818 RID: 22552 RVA: 0x00467EF4 File Offset: 0x00466EF4
	public sprℴ()
	{
	}

	// Token: 0x06005819 RID: 22553 RVA: 0x00467F08 File Offset: 0x00466F08
	public sprℴ(float A_0, float A_1)
	{
		int num = 2;
		base..ctor();
		if (A_1 < 0f)
		{
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue87f\ue781\ued83\ue185\ue087ﺉ", num), A_1, PdfNamedAction.b("홿\ue381\ue883\uf385\ued87ꪉ\uef8b\uef8dﺏ늑望秊\uec97몙ﺛﮝ肟캡솣향\udba7誩鲫", num));
		}
		this.ᜀ(A_0);
		this.ᜁ(A_1);
	}

	// Token: 0x0600581A RID: 22554 RVA: 0x00467F64 File Offset: 0x00466F64
	public static sprℴ ᜀ(sprℴ A_0, sprℴ A_1)
	{
		int num = 12;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!A_0.ᜀ(A_1))
				{
					num2 = 3;
					continue;
				}
				goto IL_00E4;
			case 1:
				goto IL_003C;
			case 2:
				if (true)
				{
				}
				if (A_1 != null)
				{
					num2 = 0;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0084;
				default:
					if (false)
					{
					}
					num2 = 5;
					continue;
				}
				break;
			case 3:
				goto IL_005A;
			case 5:
				goto IL_00DF;
			}
			if (A_0 == null)
			{
				num2 = 1;
			}
			else
			{
				num2 = 2;
			}
		}
		IL_003C:
		throw new ArgumentNullException(PdfNamedAction.b("\uf889\ue98b\ue98d憐\ufd91望ꞕ", num));
		IL_005A:
		IL_0084:
		throw new ArgumentException(PdfNamedAction.b("\ude89\ue48b\ueb8d낏\ue191\ue493\uf395ﮗ\uf399瀞\uf79d얟욡蒣풥춧충얫솭\udeaf솱钳튵ힷ풹鮻쪽\ue0bfꯁ\uaac3닅귇룉뿋ꯍ돏ꛑ", num));
		IL_00DF:
		throw new ArgumentNullException(PdfNamedAction.b("\uf889\ue98b\ue98d憐\ufd91望꒕", num));
		IL_00E4:
		sprℴ sprℴ = new sprℴ();
		float num3 = Math.Min(A_0.ᜁ(), A_1.ᜁ());
		float num4 = Math.Max(A_0.ᜁ() + A_0.ᜀ(), A_1.ᜁ() + A_1.ᜀ()) - num3;
		sprℴ.ᜀ(num3);
		sprℴ.ᜁ(num4);
		return sprℴ;
	}

	// Token: 0x0600581B RID: 22555 RVA: 0x004680A0 File Offset: 0x004670A0
	public bool ᜀ(sprℴ A_0)
	{
		int num = 4;
		while (A_0 == null)
		{
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\uf081\ue183\ue185\ue187\ue589\ue28b", num));
			}
		}
		RectangleF rectangleF = new RectangleF(0f, this.ᜁ(), 1f, this.ᜀ());
		RectangleF rectangleF2 = new RectangleF(0f, A_0.ᜁ(), 1f, A_0.ᜀ());
		return rectangleF.IntersectsWith(rectangleF2);
	}

	// Token: 0x04003E29 RID: 15913
	private float ᜀ;

	// Token: 0x04003E2A RID: 15914
	private float ᜁ;
}
