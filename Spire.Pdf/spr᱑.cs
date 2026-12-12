using System;
using System.Drawing;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player;

// Token: 0x020006F8 RID: 1784
internal class spr᱑ : spr\u1A1F
{
	// Token: 0x06003478 RID: 13432 RVA: 0x002AF78C File Offset: 0x002AE78C
	public spr᱑(SizeF A_0, float A_1, float A_2)
	{
		this.ᜀ = A_0;
		this.ᜁ = A_1;
		this.ᜂ = A_2;
		this.ᜀ = GdiMapMode.Text;
		this.ᜄ();
	}

	// Token: 0x06003479 RID: 13433 RVA: 0x002AF7C4 File Offset: 0x002AE7C4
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
	}

	// Token: 0x0600347A RID: 13434 RVA: 0x002AF82C File Offset: 0x002AE82C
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
		this.ᜀ(0.003937008f);
	}

	// Token: 0x0600347B RID: 13435 RVA: 0x002AF874 File Offset: 0x002AE874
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
		this.ᜀ(0.0003937008f);
	}

	// Token: 0x0600347C RID: 13436 RVA: 0x002AF8BC File Offset: 0x002AE8BC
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
		this.ᜀ(0.01f);
	}

	// Token: 0x0600347D RID: 13437 RVA: 0x002AF904 File Offset: 0x002AE904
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
		this.ᜀ(0.001f);
	}

	// Token: 0x0600347E RID: 13438 RVA: 0x002AF94C File Offset: 0x002AE94C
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
		this.ᜀ(0.00069444446f);
	}

	// Token: 0x0600347F RID: 13439 RVA: 0x002AF994 File Offset: 0x002AE994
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
		this.ᜁ = new SizeF(this.ᜀ.Width, -this.ᜀ.Height);
		this.ᜃ = new SizeF(this.ᜀ.Width / this.ᜁ / A_0, this.ᜀ.Height / this.ᜂ / A_0);
	}

	// Token: 0x06003480 RID: 13440 RVA: 0x002AFA30 File Offset: 0x002AEA30
	public override void ᜁ(SizeF A_0)
	{
		for (;;)
		{
			IL_0014:
			GdiMapMode gdiMapMode = this.ᜀ;
			for (;;)
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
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
							this.ᜃ = A_0;
							num = 2;
							continue;
						default:
							num = 1;
							continue;
						}
						break;
					case 1:
						goto IL_005D;
					case 2:
						goto IL_0095;
					}
					goto IL_0014;
				}
				IL_005D:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0073;
				}
			}
		}
		IL_0073:
		if (false)
		{
		}
		if (true)
		{
		}
		return;
		IL_0095:
		return;
		IL_0097:
		this.ᜃ(A_0);
	}

	// Token: 0x06003481 RID: 13441 RVA: 0x002AFAE0 File Offset: 0x002AEAE0
	public override void ᜀ(SizeF A_0)
	{
		for (;;)
		{
			IL_0014:
			GdiMapMode gdiMapMode = this.ᜀ;
			for (;;)
			{
				if (true)
				{
				}
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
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
							this.ᜁ = A_0;
							num = 1;
							continue;
						default:
							num = 2;
							continue;
						}
						break;
					case 1:
						goto IL_0095;
					case 2:
						goto IL_0065;
					}
					goto IL_0014;
				}
				IL_0065:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_007B;
				}
			}
		}
		IL_007B:
		if (false)
		{
		}
		return;
		IL_0095:
		return;
		IL_0097:
		this.ᜂ(A_0);
	}

	// Token: 0x06003482 RID: 13442 RVA: 0x002AFB90 File Offset: 0x002AEB90
	private new void ᜃ(SizeF A_0)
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
		this.ᜃ = A_0;
		this.ᜂ(this.ᜁ);
	}

	// Token: 0x06003483 RID: 13443 RVA: 0x002AFBE0 File Offset: 0x002AEBE0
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
		float num = Math.Abs(this.ᜃ.Width / this.ᜃ.Height);
		float num2 = Math.Abs(A_0.Width / A_0.Height);
		this.ᜁ = ((num2 < num) ? new SizeF(A_0.Width, (float)Math.Sign(A_0.Height) * Math.Abs(A_0.Width) / num) : new SizeF((float)Math.Sign(A_0.Width) * Math.Abs(A_0.Height) * num, A_0.Height));
	}

	// Token: 0x06003484 RID: 13444 RVA: 0x002AFCB0 File Offset: 0x002AECB0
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

	// Token: 0x06003485 RID: 13445 RVA: 0x002AFCF4 File Offset: 0x002AECF4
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
		this.ᜂ = A_0;
	}

	// Token: 0x040028B0 RID: 10416
	private new readonly SizeF ᜀ;

	// Token: 0x040028B1 RID: 10417
	private new readonly float ᜁ;

	// Token: 0x040028B2 RID: 10418
	private new readonly float ᜂ;
}
