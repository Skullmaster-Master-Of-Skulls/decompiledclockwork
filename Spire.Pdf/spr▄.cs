using System;
using System.Drawing;
using Spire.Pdf.Actions;

// Token: 0x02000591 RID: 1425
internal struct spr\u2584
{
	// Token: 0x06002840 RID: 10304 RVA: 0x001EE160 File Offset: 0x001ED160
	public spr\u2584(int A_0, int A_1, int A_2, int A_3)
	{
		this.ᜀ = A_0;
		this.ᜁ = A_1;
		this.ᜂ = A_2;
		this.ᜃ = A_3;
	}

	// Token: 0x06002841 RID: 10305 RVA: 0x001EE18C File Offset: 0x001ED18C
	public int ᜄ()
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
		return this.ᜂ - this.ᜀ;
	}

	// Token: 0x06002842 RID: 10306 RVA: 0x001EE1D4 File Offset: 0x001ED1D4
	public int ᜁ()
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
		return this.ᜃ - this.ᜁ;
	}

	// Token: 0x06002843 RID: 10307 RVA: 0x001EE21C File Offset: 0x001ED21C
	public Point ᜃ()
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
		return new Point(this.ᜀ, this.ᜁ);
	}

	// Token: 0x06002844 RID: 10308 RVA: 0x001EE268 File Offset: 0x001ED268
	public Size ᜀ()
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
		return new Size(this.ᜄ(), this.ᜁ());
	}

	// Token: 0x06002845 RID: 10309 RVA: 0x001EE2B4 File Offset: 0x001ED2B4
	public string ᜂ()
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
		return string.Format(PdfNamedAction.b("\uf08a붌\uf28e\ue990\ue892꒔\uea96", num), this.ᜃ(), this.ᜀ());
	}

	// Token: 0x06002846 RID: 10310 RVA: 0x001EE324 File Offset: 0x001ED324
	public static Rectangle ᜂ(spr\u2584 A_0)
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
		return Rectangle.FromLTRB(A_0.ᜀ, A_0.ᜁ, A_0.ᜂ, A_0.ᜃ);
	}

	// Token: 0x06002847 RID: 10311 RVA: 0x001EE380 File Offset: 0x001ED380
	public static RectangleF ᜁ(spr\u2584 A_0)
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
		return RectangleF.FromLTRB((float)A_0.ᜀ, (float)A_0.ᜁ, (float)A_0.ᜂ, (float)A_0.ᜃ);
	}

	// Token: 0x06002848 RID: 10312 RVA: 0x001EE3E0 File Offset: 0x001ED3E0
	public static Size ᜀ(spr\u2584 A_0)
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
		return new Size(A_0.ᜂ - A_0.ᜀ, A_0.ᜃ - A_0.ᜁ);
	}

	// Token: 0x06002849 RID: 10313 RVA: 0x001EE440 File Offset: 0x001ED440
	public static spr\u2584 ᜀ(Rectangle A_0)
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
		return new spr\u2584
		{
			ᜀ = A_0.Left,
			ᜂ = A_0.Right,
			ᜁ = A_0.Top,
			ᜃ = A_0.Bottom
		};
	}

	// Token: 0x0400204F RID: 8271
	public int ᜀ;

	// Token: 0x04002050 RID: 8272
	public int ᜁ;

	// Token: 0x04002051 RID: 8273
	public int ᜂ;

	// Token: 0x04002052 RID: 8274
	public int ᜃ;
}
