using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using Spire.Pdf.General.Paper.Drawing.Rendering.Ps;

// Token: 0x02000B3A RID: 2874
internal class spr\u25F0
{
	// Token: 0x060059D6 RID: 22998 RVA: 0x00483630 File Offset: 0x00482630
	internal spr\u25F0(spr\u24A6 A_0, RectangleF A_1)
	{
		this.ᜀ(A_0);
		this.ᜀ(A_1);
	}

	// Token: 0x060059D7 RID: 22999 RVA: 0x00483654 File Offset: 0x00482654
	[CompilerGenerated]
	public spr\u24A6 ᜀ()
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

	// Token: 0x060059D8 RID: 23000 RVA: 0x00483698 File Offset: 0x00482698
	[CompilerGenerated]
	public void ᜀ(spr\u24A6 A_0)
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

	// Token: 0x060059D9 RID: 23001 RVA: 0x004836DC File Offset: 0x004826DC
	[CompilerGenerated]
	public RectangleF ᜁ()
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

	// Token: 0x060059DA RID: 23002 RVA: 0x00483720 File Offset: 0x00482720
	[CompilerGenerated]
	public void ᜀ(RectangleF A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x060059DB RID: 23003 RVA: 0x00483764 File Offset: 0x00482764
	public void ᜀ(PsUnits A_0)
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
		sprὫ sprὫ = new sprὫ();
		sprὫ.ᜀ(true);
		sprὫ.ᜀ(this.ᜀ(), PsUnits.Emu, A_0);
		this.ᜀ(sprὫ.ᜀ(this.ᜁ()));
	}

	// Token: 0x060059DC RID: 23004 RVA: 0x004837D0 File Offset: 0x004827D0
	public void ᜀ(SizeF A_0)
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
		spr\u25FD spr_u25FD = spr\u25F0.ᜀ(this.ᜁ(), A_0);
		this.ᜀ().ᜀ().ᜀ(spr_u25FD, MatrixOrder.Append);
		this.ᜀ(spr\u25F0.ᜀ(this.ᜁ(), spr_u25FD));
	}

	// Token: 0x060059DD RID: 23005 RVA: 0x0048383C File Offset: 0x0048283C
	public void ᜀ(float A_0, float A_1, SizeF A_2)
	{
		int num = 10;
		float num4;
		float num5;
		for (;;)
		{
			float num2;
			float num3;
			switch (num)
			{
			case 0:
				if (spr\u25FD.ᜁ(this.ᜀ().ᜀ(), null))
				{
					num = 5;
					continue;
				}
				goto IL_0139;
			case 1:
				num2 = 1f;
				goto IL_00E6;
			case 2:
				num2 = A_2.Height / A_1;
				goto IL_00E6;
			case 3:
				goto IL_00CE;
			case 4:
				if (true)
				{
				}
				num = 7;
				continue;
			case 5:
				this.ᜀ().ᜀ(new spr\u25FD());
				num = 3;
				continue;
			case 6:
				if (A_1 != 0f)
				{
					num = 9;
					continue;
				}
				num = 1;
				continue;
			case 7:
				num3 = A_2.Width / A_0;
				goto IL_0112;
			case 8:
				num3 = 1f;
				goto IL_0112;
			case 9:
				num = 2;
				continue;
			}
			IL_003C:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_003C;
			}
			if (false)
			{
			}
			if (A_0 != 0f)
			{
				num = 4;
				continue;
			}
			num = 8;
			continue;
			IL_00E6:
			num4 = num2;
			num = 0;
			continue;
			IL_0112:
			num5 = num3;
			num = 6;
		}
		IL_00CE:
		IL_0139:
		this.ᜀ().ᜀ().ᜁ(num5, num4, MatrixOrder.Append);
	}

	// Token: 0x060059DE RID: 23006 RVA: 0x00483998 File Offset: 0x00482998
	private static RectangleF ᜀ(RectangleF A_0, spr\u25FD A_1)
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
		PointF[] array = new PointF[]
		{
			new PointF(A_0.Left, A_0.Top),
			new PointF(A_0.Right, A_0.Bottom)
		};
		A_1.ᜀ(array);
		float num = array[1].X - array[0].X;
		float num2 = array[1].Y - array[0].Y;
		return new RectangleF(array[0], new SizeF(num, num2));
	}

	// Token: 0x060059DF RID: 23007 RVA: 0x00483A6C File Offset: 0x00482A6C
	private static spr\u25FD ᜀ(RectangleF A_0, SizeF A_1)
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
		double num = (double)((float)spr\u1AD4.ᜈ((double)A_1.Width) / A_0.Width);
		double num2 = (double)((float)spr\u1AD4.ᜈ((double)A_1.Height) / A_0.Height);
		return new spr\u25FD((float)num, 0f, 0f, (float)num2, 0f, 0f);
	}

	// Token: 0x04003F0B RID: 16139
	[CompilerGenerated]
	private spr\u24A6 ᜀ;

	// Token: 0x04003F0C RID: 16140
	[CompilerGenerated]
	private RectangleF ᜁ;
}
