using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Drawing;

// Token: 0x02000890 RID: 2192
internal class spr\u201C : spr\u1F58
{
	// Token: 0x06004392 RID: 17298 RVA: 0x003631E0 File Offset: 0x003621E0
	public spr\u201C(RectangleF A_0, spr\u2262 A_1, spr\u2262 A_2)
	{
		int num = 6;
		this.ᜀ = spr\u2262.ទ;
		this.ᜁ = RectangleF.Empty;
		this.ᜂ = spr\u2262.ទ;
		base..ctor(PsBrushType.LinearGradient);
		if (A_0.Width != 0f)
		{
			if (A_0.Height != 0f)
			{
				this.ᜀ(A_0);
				this.ᜁ(A_1);
				this.ᜀ(A_2);
				return;
			}
		}
		throw new ArgumentException(string.Format(PdfNamedAction.b("횃\ue385\ueb87ﺉ\ued8b\ue08d\uf78fﺑ\uf193뚕뾗\ue199겛\ue39d螟芡잣장욧쒩쎫\udaad邯\udab1햳삵\uddb7骹\uddbb麽랿ꯁꃃ닅ꃇ\ueac9ꏋ볍\uf0cf뫑뇓뿕뿗닙\ua8dbﻝ藟鏡釣蟥蓧쫩飫臭탯싱\udaf3", num), A_0));
	}

	// Token: 0x06004393 RID: 17299 RVA: 0x00363274 File Offset: 0x00362274
	public spr\u201C(RectangleF A_0)
		: this(A_0, spr\u2262.ទ, spr\u2262.ទ)
	{
	}

	// Token: 0x06004394 RID: 17300 RVA: 0x00363294 File Offset: 0x00362294
	public spr\u201C(RectangleF A_0, double A_1, bool A_2)
		: this(A_0, spr\u2262.ទ, spr\u2262.ទ)
	{
		this.ᜀ(A_1);
		this.ᜀ(A_2);
	}

	// Token: 0x06004395 RID: 17301 RVA: 0x003632C0 File Offset: 0x003622C0
	public RectangleF ᜅ()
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
		return this.ᜁ;
	}

	// Token: 0x06004396 RID: 17302 RVA: 0x00363304 File Offset: 0x00362304
	public void ᜀ(RectangleF A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x06004397 RID: 17303 RVA: 0x00363348 File Offset: 0x00362348
	public spr\u2262 ᜀ()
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
		return this.ᜂ;
	}

	// Token: 0x06004398 RID: 17304 RVA: 0x0036338C File Offset: 0x0036238C
	public void ᜁ(spr\u2262 A_0)
	{
		int num = 12;
		if (!spr\u2262.ᜁ(A_0, null))
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0014;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜂ = A_0;
			return;
		}
		IL_0014:
		throw new ArgumentNullException(PdfNamedAction.b("ﲉ\ued8b\ue28d\ue58f\uf791", num));
	}

	// Token: 0x06004399 RID: 17305 RVA: 0x003633F8 File Offset: 0x003623F8
	public spr\u2262 ᜁ()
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

	// Token: 0x0600439A RID: 17306 RVA: 0x0036343C File Offset: 0x0036243C
	public void ᜀ(spr\u2262 A_0)
	{
		int num = 1;
		if (!spr\u2262.ᜁ(A_0, null))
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
				this.ᜀ = A_0;
				return;
			}
		}
		if (true)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("ॾ\ue080\uef82\uf084\ue286", num));
	}

	// Token: 0x0600439B RID: 17307 RVA: 0x003634A8 File Offset: 0x003624A8
	[CompilerGenerated]
	public bool ᜂ()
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
		return this.ᜃ;
	}

	// Token: 0x0600439C RID: 17308 RVA: 0x003634EC File Offset: 0x003624EC
	[CompilerGenerated]
	public void ᜀ(bool A_0)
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
		this.ᜃ = A_0;
	}

	// Token: 0x0600439D RID: 17309 RVA: 0x00363530 File Offset: 0x00362530
	[CompilerGenerated]
	public double ᜃ()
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
		return this.ᜄ;
	}

	// Token: 0x0600439E RID: 17310 RVA: 0x00363574 File Offset: 0x00362574
	[CompilerGenerated]
	public void ᜀ(double A_0)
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
		this.ᜄ = A_0;
	}

	// Token: 0x040030C6 RID: 12486
	private new spr\u2262 ᜀ;

	// Token: 0x040030C7 RID: 12487
	private RectangleF ᜁ;

	// Token: 0x040030C8 RID: 12488
	private spr\u2262 ᜂ;

	// Token: 0x040030C9 RID: 12489
	[CompilerGenerated]
	private bool ᜃ;

	// Token: 0x040030CA RID: 12490
	[CompilerGenerated]
	private double ᜄ;
}
