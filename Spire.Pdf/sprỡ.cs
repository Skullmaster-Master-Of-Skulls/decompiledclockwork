using System;
using System.Drawing;
using Spire.Pdf.Actions;

// Token: 0x02000BD9 RID: 3033
internal struct sprỡ
{
	// Token: 0x06005F3A RID: 24378 RVA: 0x004BC4B4 File Offset: 0x004BB4B4
	public sprỡ(int A_0, int A_1, int A_2, int A_3)
	{
		this.ᜀ = A_0;
		this.ᜁ = A_1;
		this.ᜂ = A_2;
		this.ᜃ = A_3;
	}

	// Token: 0x06005F3B RID: 24379 RVA: 0x004BC4E0 File Offset: 0x004BB4E0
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

	// Token: 0x06005F3C RID: 24380 RVA: 0x004BC528 File Offset: 0x004BB528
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

	// Token: 0x06005F3D RID: 24381 RVA: 0x004BC570 File Offset: 0x004BB570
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

	// Token: 0x06005F3E RID: 24382 RVA: 0x004BC5BC File Offset: 0x004BB5BC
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

	// Token: 0x06005F3F RID: 24383 RVA: 0x004BC608 File Offset: 0x004BB608
	public string ᜂ()
	{
		int num = 19;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return string.Format(PdfNamedAction.b("\uea90ꎒ\ue894\uef96\ue298ꪚ\ue09c", num), this.ᜃ(), this.ᜀ());
	}

	// Token: 0x06005F40 RID: 24384 RVA: 0x004BC678 File Offset: 0x004BB678
	public static Rectangle ᜂ(sprỡ A_0)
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

	// Token: 0x06005F41 RID: 24385 RVA: 0x004BC6D4 File Offset: 0x004BB6D4
	public static RectangleF ᜁ(sprỡ A_0)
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

	// Token: 0x06005F42 RID: 24386 RVA: 0x004BC734 File Offset: 0x004BB734
	public static Size ᜀ(sprỡ A_0)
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

	// Token: 0x06005F43 RID: 24387 RVA: 0x004BC794 File Offset: 0x004BB794
	public static sprỡ ᜀ(Rectangle A_0)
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
		return new sprỡ
		{
			ᜀ = A_0.Left,
			ᜂ = A_0.Right,
			ᜁ = A_0.Top,
			ᜃ = A_0.Bottom
		};
	}

	// Token: 0x04004147 RID: 16711
	public int ᜀ;

	// Token: 0x04004148 RID: 16712
	public int ᜁ;

	// Token: 0x04004149 RID: 16713
	public int ᜂ;

	// Token: 0x0400414A RID: 16714
	public int ᜃ;
}
