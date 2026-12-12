using System;
using Spire.Pdf;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

// Token: 0x0200073A RID: 1850
internal class spr\u2083 : sprℓ
{
	// Token: 0x06003701 RID: 14081 RVA: 0x002C6478 File Offset: 0x002C5478
	public float ᜃ()
	{
		int num = 8;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return this.ᜁ(PdfNamedAction.b("얅즇", num));
	}

	// Token: 0x06003702 RID: 14082 RVA: 0x002C64D4 File Offset: 0x002C54D4
	public float ᜄ()
	{
		int num = 13;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return this.ᜁ(PdfNamedAction.b("\ue88a\uec8c", num));
	}

	// Token: 0x06003703 RID: 14083 RVA: 0x002C6530 File Offset: 0x002C5530
	public PdfBlendMode ᜁ()
	{
		int num = 17;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		string text = this.ᜀ(PdfNamedAction.b("\uec8e\uf090", num));
		return (PdfBlendMode)Enum.Parse(typeof(PdfBlendMode), text, true);
	}

	// Token: 0x06003704 RID: 14084 RVA: 0x002C65A4 File Offset: 0x002C55A4
	public spr\u2083(float A_0, float A_1, PdfBlendMode A_2)
	{
		int num = 11;
		this.ᜀ = new spr\u1C3E();
		base..ctor();
		if (A_0 < 0f)
		{
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("愈ﾊﾌ\ue08e敖\uf692", num), PdfNamedAction.b("\udd88\ue38a\ue88c꾎\ue790\uf292璉\ue296ﲘ뮚ﺜﺞ쾠莢쮤좦\udda8讪쾬쪮醰\udfb2킴쒶쪸鮺즼ힾ꓀귂\ue5c4뷆곈맊ꋌ\ue1ce", num));
		}
		if (A_1 < 0f)
		{
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uef88\ue28a\ue18c\ue38e", num), PdfNamedAction.b("\udd88\ue38a\ue88c꾎\ue790\uf292璉\ue296ﲘ뮚ﺜﺞ쾠莢쮤좦\udda8讪쾬쪮醰\udfb2킴쒶쪸鮺즼ힾ꓀귂\ue5c4뷆곈맊ꋌ\ue1ce", num));
		}
		if (PdfNewDocument.ᜉ == PdfConformanceLevel.Pdf_A1B)
		{
			A_0 = ((A_0 == 0f) ? 1f : A_0);
			A_1 = ((A_1 == 0f) ? 1f : A_1);
			A_2 = ((A_2 != PdfBlendMode.Normal) ? PdfBlendMode.Normal : A_2);
		}
		this.ᜀ.ᜀ(PdfNamedAction.b("쪈쪊", num), A_0);
		this.ᜀ.ᜀ(PdfNamedAction.b("\uea88\uea8a", num), A_1);
		this.ᜀ.ᜀ(PdfNamedAction.b("쮈욊", num), A_2.ToString());
	}

	// Token: 0x06003705 RID: 14085 RVA: 0x002C66C4 File Offset: 0x002C56C4
	public virtual bool ᜀ(object A_0)
	{
		bool flag;
		for (;;)
		{
			IL_001C:
			flag = false;
			for (;;)
			{
				IL_001E:
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_001E;
						default:
						{
							if (false)
							{
							}
							spr\u2083 spr_u = A_0 as spr\u2083;
							num = 1;
							continue;
						}
						}
						break;
					case 1:
					{
						if (true)
						{
						}
						spr\u2083 spr_u;
						if (spr_u != null)
						{
							num = 3;
							continue;
						}
						return flag;
					}
					case 2:
						if (A_0 != null)
						{
							num = 0;
							continue;
						}
						return flag;
					case 3:
					{
						flag = true;
						spr\u2083 spr_u;
						flag &= spr_u.ᜃ() != this.ᜃ();
						flag &= spr_u.ᜄ() != this.ᜄ();
						flag &= spr_u.ᜁ() != this.ᜁ();
						num = 4;
						continue;
					}
					case 4:
						return flag;
					}
					goto IL_001C;
				}
			}
		}
		return flag;
	}

	// Token: 0x06003706 RID: 14086 RVA: 0x002C67A4 File Offset: 0x002C57A4
	public virtual int ᜀ()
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
		return base.GetHashCode();
	}

	// Token: 0x06003707 RID: 14087 RVA: 0x002C67E8 File Offset: 0x002C57E8
	private float ᜁ(string A_0)
	{
		float num;
		for (;;)
		{
			num = 0f;
			spr\u22BC spr_u22BC = this.ᜀ.ᜈ(A_0) as spr\u22BC;
			if (true)
			{
			}
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (spr_u22BC != null)
					{
						goto IL_003F;
					}
					return num;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_003F;
					default:
						if (false)
						{
						}
						num = spr_u22BC.ᜂ();
						num2 = 2;
						continue;
					}
					break;
				case 2:
					return num;
				}
				break;
				IL_003F:
				num2 = 1;
			}
		}
		return num;
	}

	// Token: 0x06003708 RID: 14088 RVA: 0x002C6878 File Offset: 0x002C5878
	private string ᜀ(string A_0)
	{
		string text;
		for (;;)
		{
			text = null;
			spr\u2017 spr_u = this.ᜀ.ᜈ(A_0) as spr\u2017;
			if (true)
			{
			}
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0041;
					default:
						if (false)
						{
						}
						text = spr_u.ᜅ();
						num = 2;
						continue;
					}
					break;
				case 1:
					if (spr\u2017.ᜀ(spr_u, null))
					{
						goto IL_0041;
					}
					return text;
				case 2:
					return text;
				}
				break;
				IL_0041:
				num = 0;
			}
		}
		return text;
	}

	// Token: 0x06003709 RID: 14089 RVA: 0x002C6908 File Offset: 0x002C5908
	spr\u23E2 sprℓ.ᜂ()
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

	// Token: 0x040029B4 RID: 10676
	private spr\u1C3E ᜀ;
}
