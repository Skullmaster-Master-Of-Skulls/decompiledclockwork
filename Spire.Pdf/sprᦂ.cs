using System;
using Spire.Pdf.Graphics;

// Token: 0x0200073C RID: 1852
internal class sprᦂ : ICloneable
{
	// Token: 0x06003791 RID: 14225 RVA: 0x002CEF80 File Offset: 0x002CDF80
	public float ᜀ(PdfStringFormat A_0)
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
		return this.ᜀ * 0.001f * this.ᜃ(A_0);
	}

	// Token: 0x06003792 RID: 14226 RVA: 0x002CEFD0 File Offset: 0x002CDFD0
	public float ᜄ(PdfStringFormat A_0)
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
		return this.ᜁ * 0.001f * this.ᜃ(A_0);
	}

	// Token: 0x06003793 RID: 14227 RVA: 0x002CF020 File Offset: 0x002CE020
	public float ᜁ(PdfStringFormat A_0)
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
		return (float)this.ᜉ * 0.001f * this.ᜃ(A_0);
	}

	// Token: 0x06003794 RID: 14228 RVA: 0x002CF070 File Offset: 0x002CE070
	public float ᜂ(PdfStringFormat A_0)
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
		return this.ᜀ(A_0) - this.ᜄ(A_0) + this.ᜁ(A_0);
	}

	// Token: 0x06003795 RID: 14229 RVA: 0x002CF0C4 File Offset: 0x002CE0C4
	public float ᜃ(PdfStringFormat A_0)
	{
		float num;
		for (;;)
		{
			for (;;)
			{
				num = this.ᜅ;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return num;
					case 1:
						if (A_0 != null)
						{
							num2 = 4;
							continue;
						}
						return num;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num2 = 5;
							continue;
						}
						break;
					case 3:
					{
						PdfSubSuperScript subSuperScript;
						switch (subSuperScript)
						{
						case PdfSubSuperScript.SuperScript:
							num /= this.ᜋ;
							num2 = 6;
							continue;
						case PdfSubSuperScript.SubScript:
							num /= this.ᜊ;
							num2 = 0;
							continue;
						default:
							num2 = 2;
							continue;
						}
						break;
					}
					case 4:
					{
						PdfSubSuperScript subSuperScript = A_0.SubSuperScript;
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					case 5:
						return num;
					case 6:
						return num;
					}
					break;
				}
			}
		}
		return num;
	}

	// Token: 0x06003796 RID: 14230 RVA: 0x002CF1A8 File Offset: 0x002CE1A8
	public object ᜀ()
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
		sprᦂ sprᦂ = (sprᦂ)base.MemberwiseClone();
		sprᦂ.ᜀ(this.ᜁ().ᜁ());
		return sprᦂ;
	}

	// Token: 0x06003797 RID: 14231 RVA: 0x002CF204 File Offset: 0x002CE204
	public spr\u254D ᜁ()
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
		return this.ᜌ;
	}

	// Token: 0x06003798 RID: 14232 RVA: 0x002CF248 File Offset: 0x002CE248
	public void ᜀ(spr\u254D A_0)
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
		this.ᜌ = A_0;
	}

	// Token: 0x040029CD RID: 10701
	public float ᜀ;

	// Token: 0x040029CE RID: 10702
	public float ᜁ;

	// Token: 0x040029CF RID: 10703
	public string ᜂ;

	// Token: 0x040029D0 RID: 10704
	internal string ᜃ;

	// Token: 0x040029D1 RID: 10705
	public string ᜄ;

	// Token: 0x040029D2 RID: 10706
	public float ᜅ;

	// Token: 0x040029D3 RID: 10707
	public float ᜆ;

	// Token: 0x040029D4 RID: 10708
	public int ᜇ;

	// Token: 0x040029D5 RID: 10709
	public int ᜈ;

	// Token: 0x040029D6 RID: 10710
	public int ᜉ;

	// Token: 0x040029D7 RID: 10711
	public float ᜊ;

	// Token: 0x040029D8 RID: 10712
	public float ᜋ;

	// Token: 0x040029D9 RID: 10713
	private spr\u254D ᜌ;
}
