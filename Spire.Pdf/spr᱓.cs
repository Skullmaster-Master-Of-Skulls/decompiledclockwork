using System;
using System.Drawing;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player;

// Token: 0x0200067B RID: 1659
internal class spr᱓ : spr\u1A1F
{
	// Token: 0x06003001 RID: 12289 RVA: 0x0027EC08 File Offset: 0x0027DC08
	public spr᱓(SizeF A_0, PointF A_1, SizeF A_2, float A_3, float A_4)
	{
		this.ᜀ = GdiMapMode.Anisotropic;
		this.ᜃ = A_2;
		this.ᜁ = A_2;
		this.ᜄ = A_1;
		this.ᜂ = A_1;
		this.ᜂ = A_0;
		this.ᜀ = A_3;
		this.ᜁ = A_4;
	}

	// Token: 0x06003002 RID: 12290 RVA: 0x0027EC58 File Offset: 0x0027DC58
	protected override void ᜄ()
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
		this.ᜁ = new SizeF(1f, 1f);
		this.ᜃ = new SizeF(1f, 1f);
		this.ᜆ();
	}

	// Token: 0x06003003 RID: 12291 RVA: 0x0027ECC4 File Offset: 0x0027DCC4
	protected override void ᜁ()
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
		this.ᜀ(0.28346458f);
	}

	// Token: 0x06003004 RID: 12292 RVA: 0x0027ED0C File Offset: 0x0027DD0C
	protected override void ᜅ()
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
		this.ᜀ(0.028346457f);
	}

	// Token: 0x06003005 RID: 12293 RVA: 0x0027ED54 File Offset: 0x0027DD54
	protected override void ᜃ()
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
		this.ᜀ(0.71999997f);
	}

	// Token: 0x06003006 RID: 12294 RVA: 0x0027ED9C File Offset: 0x0027DD9C
	protected override void ᜀ()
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
		this.ᜀ(0.072000004f);
	}

	// Token: 0x06003007 RID: 12295 RVA: 0x0027EDE4 File Offset: 0x0027DDE4
	protected override void ᜂ()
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
		this.ᜀ(0.05f);
	}

	// Token: 0x06003008 RID: 12296 RVA: 0x0027EE2C File Offset: 0x0027DE2C
	private new void ᜀ(float A_0)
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
		this.ᜁ = new SizeF(this.ᜂ.Width, -this.ᜂ.Height);
		this.ᜃ = new SizeF(this.ᜂ.Width / A_0, this.ᜂ.Height / A_0);
		this.ᜆ();
	}

	// Token: 0x06003009 RID: 12297 RVA: 0x0027EEB4 File Offset: 0x0027DEB4
	private void ᜆ()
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
		this.ᜁ = new SizeF(this.ᜁ.Width * this.ᜀ, this.ᜁ.Height * this.ᜁ);
	}

	// Token: 0x0600300A RID: 12298 RVA: 0x0027EF20 File Offset: 0x0027DF20
	public override void ᜁ(SizeF A_0)
	{
		for (;;)
		{
			GdiMapMode gdiMapMode = this.ᜀ;
			if (true)
			{
			}
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						switch (gdiMapMode)
						{
						case GdiMapMode.Text:
						case GdiMapMode.LoMetric:
						case GdiMapMode.HiMetric:
						case GdiMapMode.LoEnglish:
						case GdiMapMode.HiEnglish:
						case GdiMapMode.Twips:
							return;
						case GdiMapMode.Isotropic:
							goto IL_0097;
						case GdiMapMode.Anisotropic:
							break;
						default:
							num = 1;
							continue;
						}
						break;
					}
					this.ᜃ = A_0;
					num = 2;
					continue;
				case 1:
					return;
				case 2:
					goto IL_0095;
				}
				break;
			}
		}
		return;
		IL_0095:
		return;
		IL_0097:
		this.ᜂ(A_0);
	}

	// Token: 0x0600300B RID: 12299 RVA: 0x0027EFD0 File Offset: 0x0027DFD0
	private new void ᜂ(SizeF A_0)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		float num = Math.Abs(A_0.Width / A_0.Height);
		float num2 = Math.Abs(this.ᜁ.Width / this.ᜁ.Height);
		this.ᜃ = ((num2 < num) ? new SizeF(A_0.Width, (float)Math.Sign(A_0.Height) * Math.Abs(A_0.Width) / num2) : new SizeF((float)Math.Sign(A_0.Width) * Math.Abs(A_0.Height) * num2, A_0.Height));
	}

	// Token: 0x0600300C RID: 12300 RVA: 0x0027F0A0 File Offset: 0x0027E0A0
	public override void ᜀ(SizeF A_0)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
	}

	// Token: 0x0600300D RID: 12301 RVA: 0x0027F0DC File Offset: 0x0027E0DC
	public override void ᜀ(spr\u2050 A_0)
	{
		for (;;)
		{
			GdiMapMode gdiMapMode = this.ᜀ;
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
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
						switch (gdiMapMode)
						{
						case GdiMapMode.Text:
						case GdiMapMode.LoMetric:
						case GdiMapMode.HiMetric:
						case GdiMapMode.LoEnglish:
						case GdiMapMode.HiEnglish:
						case GdiMapMode.Twips:
							return;
						case GdiMapMode.Isotropic:
							goto IL_00A2;
						case GdiMapMode.Anisotropic:
							break;
						default:
							num = 1;
							continue;
						}
						break;
					}
					this.ᜁ = A_0.ᜀ(this.ᜁ);
					num = 2;
					continue;
				case 1:
					return;
				case 2:
					goto IL_00A0;
				}
				break;
			}
		}
		return;
		IL_00A0:
		return;
		IL_00A2:
		this.ᜁ(A_0);
	}

	// Token: 0x0600300E RID: 12302 RVA: 0x0027F194 File Offset: 0x0027E194
	private new void ᜁ(spr\u2050 A_0)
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
		this.ᜁ = A_0.ᜀ(this.ᜁ);
		this.ᜂ(this.ᜃ);
	}

	// Token: 0x0600300F RID: 12303 RVA: 0x0027F1F0 File Offset: 0x0027E1F0
	public override void ᜀ(PointF A_0)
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
		this.ᜄ = A_0;
	}

	// Token: 0x06003010 RID: 12304 RVA: 0x0027F234 File Offset: 0x0027E234
	public override void ᜁ(PointF A_0)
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
	}

	// Token: 0x0400271D RID: 10013
	private new readonly float ᜀ;

	// Token: 0x0400271E RID: 10014
	private new readonly float ᜁ;

	// Token: 0x0400271F RID: 10015
	private new SizeF ᜂ;
}
