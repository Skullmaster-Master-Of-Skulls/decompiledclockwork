using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.AutomaticFields;

// Token: 0x02000B54 RID: 2900
internal class spr\u23F9
{
	// Token: 0x06005AF3 RID: 23283 RVA: 0x0048E084 File Offset: 0x0048D084
	public spr\u23F9(PdfAutomaticField A_0, PointF A_1)
	{
		int num = 17;
		this.ᜀ = PointF.Empty;
		this.ᜂ = 1f;
		this.ᜃ = 1f;
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\ue98e\uf890\uf692璉\uf396", num));
		}
		this.ᜁ = A_0;
		this.ᜀ = A_1;
	}

	// Token: 0x06005AF4 RID: 23284 RVA: 0x0048E0E8 File Offset: 0x0048D0E8
	public spr\u23F9(PdfAutomaticField A_0, PointF A_1, float A_2, float A_3)
	{
		int num = 13;
		this.ᜀ = PointF.Empty;
		this.ᜂ = 1f;
		this.ᜃ = 1f;
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\ued8a\ue48c\uea8e\ufd90\uf792", num));
		}
		this.ᜁ = A_0;
		this.ᜀ = A_1;
		this.ᜂ = A_2;
		this.ᜃ = A_3;
	}

	// Token: 0x06005AF5 RID: 23285 RVA: 0x0048E15C File Offset: 0x0048D15C
	public spr\u23F9(spr\u23F9 A_0)
	{
		int num = 11;
		this.ᜀ = PointF.Empty;
		this.ᜂ = 1f;
		this.ᜃ = 1f;
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\uef88\ue28a\ue88c\ue38e\uf590\uda92ﮔ\uf196\uf698", num));
		}
		this.ᜁ = A_0.ᜂ();
		this.ᜀ = A_0.ᜀ();
		this.ᜂ = A_0.ᜁ();
		this.ᜃ = A_0.ᜃ();
	}

	// Token: 0x06005AF6 RID: 23286 RVA: 0x0048E1E4 File Offset: 0x0048D1E4
	public PointF ᜀ()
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

	// Token: 0x06005AF7 RID: 23287 RVA: 0x0048E228 File Offset: 0x0048D228
	public void ᜀ(PointF A_0)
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

	// Token: 0x06005AF8 RID: 23288 RVA: 0x0048E26C File Offset: 0x0048D26C
	public PdfAutomaticField ᜂ()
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

	// Token: 0x06005AF9 RID: 23289 RVA: 0x0048E2B0 File Offset: 0x0048D2B0
	public void ᜀ(PdfAutomaticField A_0)
	{
		int num = 19;
		if (A_0 == null)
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
				break;
			}
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("힐朗\uf094ﮖﶘ", num));
		}
		this.ᜁ = A_0;
	}

	// Token: 0x06005AFA RID: 23290 RVA: 0x0048E314 File Offset: 0x0048D314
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
		return this.ᜂ;
	}

	// Token: 0x06005AFB RID: 23291 RVA: 0x0048E358 File Offset: 0x0048D358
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
		this.ᜂ = A_0;
	}

	// Token: 0x06005AFC RID: 23292 RVA: 0x0048E39C File Offset: 0x0048D39C
	public float ᜃ()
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

	// Token: 0x06005AFD RID: 23293 RVA: 0x0048E3E0 File Offset: 0x0048D3E0
	public void ᜁ(float A_0)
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

	// Token: 0x04003F7C RID: 16252
	private PointF ᜀ;

	// Token: 0x04003F7D RID: 16253
	private PdfAutomaticField ᜁ;

	// Token: 0x04003F7E RID: 16254
	private float ᜂ;

	// Token: 0x04003F7F RID: 16255
	private float ᜃ;
}
