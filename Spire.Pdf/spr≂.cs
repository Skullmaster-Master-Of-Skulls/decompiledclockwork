using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// Token: 0x02000785 RID: 1925
internal class spr\u2242
{
	// Token: 0x06003A39 RID: 14905 RVA: 0x002F1CF8 File Offset: 0x002F0CF8
	public spr\u2242(sprᰅ A_0, SizeF A_1)
	{
		this.ᜀ = A_0;
		this.ᜁ = A_1;
		this.ᜄ = new spr\u1A77();
		this.ᜃ = new spr\u21EE(A_0.ᜀ().ᜍ());
		this.ᜀ(spr\u2262.ថ);
	}

	// Token: 0x06003A3A RID: 14906 RVA: 0x002F1D50 File Offset: 0x002F0D50
	public SizeF ᜁ()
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

	// Token: 0x06003A3B RID: 14907 RVA: 0x002F1D94 File Offset: 0x002F0D94
	public spr\u1A77 ᜂ()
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

	// Token: 0x06003A3C RID: 14908 RVA: 0x002F1DD8 File Offset: 0x002F0DD8
	public spr\u24A6 ᜀ()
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
		RectangleF rectangleF = this.ᜀ.ᜀ().ᜍ();
		float num = this.ᜁ.Width / rectangleF.Width;
		float num2 = this.ᜁ.Height / rectangleF.Height;
		this.ᜅ.ᜀ(new spr\u25FD(num, 0f, 0f, num2, 0f, 0f));
		this.ᜅ.ᜀ().ᜀ(-rectangleF.X, -rectangleF.Y, MatrixOrder.Prepend);
		this.ᜅ.ᜀ(spr\u1B70.ᜀ(rectangleF));
		return this.ᜅ;
	}

	// Token: 0x06003A3D RID: 14909 RVA: 0x002F1EB4 File Offset: 0x002F0EB4
	public void ᜁ(spr\u2262 A_0)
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
		this.ᜀ(A_0);
	}

	// Token: 0x06003A3E RID: 14910 RVA: 0x002F1EF8 File Offset: 0x002F0EF8
	private void ᜀ(spr\u2262 A_0)
	{
		this.ᜅ = new spr\u24A6();
		if (spr\u2262.ᜁ(A_0, spr\u2262.ថ))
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
				return;
			}
		}
		spr\u2002 spr_u = this.ᜀ.ᜀ();
		RectangleF rectangleF = spr_u.ᜍ();
		spr\u1B70 spr_u1B = spr\u1B70.ᜀ(rectangleF);
		spr_u1B.ᜀ(new spr\u253E(A_0));
		this.ᜅ.ᜁ(spr_u1B);
	}

	// Token: 0x06003A3F RID: 14911 RVA: 0x002F1F84 File Offset: 0x002F0F84
	public void ᜃ()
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
		this.ᜃ.ᜃ();
	}

	// Token: 0x06003A40 RID: 14912 RVA: 0x002F1FCC File Offset: 0x002F0FCC
	public void ᜀ(RectangleF A_0, CombineMode A_1)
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
		this.ᜀ(new Region(A_0), A_1);
	}

	// Token: 0x06003A41 RID: 14913 RVA: 0x002F2014 File Offset: 0x002F1014
	public void ᜀ(int A_0, CombineMode A_1)
	{
		switch (0)
		{
		default:
		{
			Matrix matrix;
			spr\u22F8 spr_u22F;
			GraphicsPath graphicsPath;
			for (;;)
			{
				spr\u1B70 spr_u1B = (spr\u1B70)this.ᜀ.ᜃ().ᜀ(A_0);
				int num = 3;
				for (;;)
				{
					float num4;
					switch (num)
					{
					case 0:
					{
						float num2;
						if (num2 == -1f)
						{
							num = 14;
							continue;
						}
						goto IL_0281;
					}
					case 1:
					{
						PointF pointF;
						matrix.RotateAt(270f, pointF);
						num = 11;
						continue;
					}
					case 2:
						return;
					case 3:
					{
						if (spr_u1B == null)
						{
							num = 2;
							continue;
						}
						spr_u22F = new spr\u22F8();
						spr_u1B.ᜀ(spr_u22F);
						graphicsPath = spr_u22F.ᜀ();
						float num3 = this.ᜄ.ᜃ().ᜏ();
						num4 = this.ᜄ.ᜃ().\u1712();
						float num2 = this.ᜄ.ᜃ().\u1714();
						float num5 = this.ᜄ.ᜃ().ᜌ();
						matrix = new Matrix();
						PointF pointF = new PointF(this.ᜁ.Width / 2f, this.ᜁ.Height / 2f);
						num = 15;
						continue;
					}
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_026A;
						default:
							if (false)
							{
							}
							num = 7;
							continue;
						}
						break;
					case 5:
					{
						float num5;
						if (num5 == 1f)
						{
							num = 18;
							continue;
						}
						goto IL_0281;
					}
					case 6:
						num = 19;
						continue;
					case 7:
						if (num4 == -1f)
						{
							num = 13;
							continue;
						}
						goto IL_02CC;
					case 8:
						num = 0;
						continue;
					case 9:
					{
						float num5;
						if (num5 == 0f)
						{
							num = 1;
							continue;
						}
						goto IL_02CC;
					}
					case 10:
						goto IL_0281;
					case 11:
						goto IL_0229;
					case 12:
						if (true)
						{
						}
						num = 9;
						continue;
					case 13:
						num = 17;
						continue;
					case 14:
						num = 5;
						continue;
					case 15:
					{
						float num3;
						if (num3 == 1f)
						{
							num = 6;
							continue;
						}
						goto IL_0281;
					}
					case 16:
					{
						float num3;
						if (num3 == 0f)
						{
							num = 4;
							continue;
						}
						goto IL_02CC;
					}
					case 17:
					{
						float num2;
						if (num2 == 1f)
						{
							num = 12;
							continue;
						}
						goto IL_02CC;
					}
					case 18:
					{
						PointF pointF;
						matrix.RotateAt(90f, pointF);
						num = 10;
						continue;
					}
					case 19:
						goto IL_026A;
					}
					break;
					IL_026A:
					if (num4 == 1f)
					{
						num = 8;
						continue;
					}
					IL_0281:
					num = 16;
				}
			}
			return;
			IL_0229:
			IL_02CC:
			graphicsPath.Transform(matrix);
			this.ᜀ(new Region(spr_u22F.ᜀ()), A_1);
			return;
		}
		}
	}

	// Token: 0x06003A42 RID: 14914 RVA: 0x002F2308 File Offset: 0x002F1308
	public void ᜁ(int A_0, CombineMode A_1)
	{
		Region region = (Region)this.ᜀ.ᜃ().ᜀ(A_0);
		if (region == null)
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
				return;
			}
		}
		this.ᜀ(region.Clone(), A_1);
	}

	// Token: 0x06003A43 RID: 14915 RVA: 0x002F2370 File Offset: 0x002F1370
	private void ᜀ(Region A_0, CombineMode A_1)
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
		A_0.Transform(spr\u20AD.ᜁ(this.ᜂ().ᜂ()));
		this.ᜃ.ᜀ(A_0, A_1);
	}

	// Token: 0x06003A44 RID: 14916 RVA: 0x002F23D0 File Offset: 0x002F13D0
	public void ᜀ(SizeF A_0)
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
		PointF pointF = this.ᜂ().ᜂ().ᜀ(new PointF(A_0.Width, A_0.Height));
		this.ᜃ.ᜀ(new SizeF(pointF.X, pointF.Y));
	}

	// Token: 0x06003A45 RID: 14917 RVA: 0x002F2450 File Offset: 0x002F1450
	public void ᜀ(spr᪑ A_0)
	{
		if (A_0 == null)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				return;
			}
		}
		spr\u24A6 spr_u24A = new spr\u24A6();
		spr_u24A.ᜀ(this.ᜃ.ᜅ());
		spr\u24A6 spr_u24A2 = new spr\u24A6();
		spr_u24A2.ᜀ(this.ᜄ.ᜂ().ᜎ());
		spr_u24A2.ᜁ(A_0);
		spr_u24A.ᜁ(spr_u24A2);
		this.ᜅ.ᜁ(spr_u24A);
	}

	// Token: 0x06003A46 RID: 14918 RVA: 0x002F24E4 File Offset: 0x002F14E4
	public void ᜀ(spr\u24A6 A_0)
	{
		if (A_0 == null)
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
				return;
			}
		}
		this.ᜅ.ᜁ(A_0);
	}

	// Token: 0x06003A47 RID: 14919 RVA: 0x002F2534 File Offset: 0x002F1534
	public void ᜂ(int A_0)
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
		sprᲶ sprᲶ = this.ᜀ(A_0);
		this.ᜂ.ᜀ(sprᲶ);
	}

	// Token: 0x06003A48 RID: 14920 RVA: 0x002F2584 File Offset: 0x002F1584
	public void ᜄ(int A_0)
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
		sprᲶ sprᲶ = this.ᜂ.ᜀ(A_0);
		this.ᜀ(sprᲶ);
	}

	// Token: 0x06003A49 RID: 14921 RVA: 0x002F25D4 File Offset: 0x002F15D4
	public void ᜃ(int A_0)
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
		sprᲶ sprᲶ = this.ᜀ(A_0);
		this.ᜂ.ᜀ(sprᲶ);
	}

	// Token: 0x06003A4A RID: 14922 RVA: 0x002F2624 File Offset: 0x002F1624
	public void ᜀ(RectangleF A_0, RectangleF A_1, int A_2)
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
		sprᲶ sprᲶ = this.ᜀ(A_2);
		this.ᜂ.ᜀ(sprᲶ);
	}

	// Token: 0x06003A4B RID: 14923 RVA: 0x002F2674 File Offset: 0x002F1674
	public void ᜁ(int A_0)
	{
		for (;;)
		{
			for (;;)
			{
				sprᲶ sprᲶ = this.ᜂ.ᜀ(A_0);
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						if (sprᲶ != null)
						{
							num = 1;
							continue;
						}
						return;
					case 1:
						this.ᜀ(sprᲶ);
						num = 2;
						continue;
					case 2:
						goto IL_0057;
					}
					break;
				}
			}
			IL_0057:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_006D;
			}
		}
		IL_006D:
		if (false)
		{
		}
	}

	// Token: 0x06003A4C RID: 14924 RVA: 0x002F26F8 File Offset: 0x002F16F8
	private sprᲶ ᜀ(int A_0)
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
		return new sprᲶ(this.ᜃ, this.ᜄ, A_0);
	}

	// Token: 0x06003A4D RID: 14925 RVA: 0x002F2748 File Offset: 0x002F1748
	private void ᜀ(sprᲶ A_0)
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
		this.ᜃ = A_0.ᜀ();
		this.ᜄ = A_0.ᜁ();
	}

	// Token: 0x04002B02 RID: 11010
	private readonly sprᰅ ᜀ;

	// Token: 0x04002B03 RID: 11011
	internal readonly SizeF ᜁ;

	// Token: 0x04002B04 RID: 11012
	private readonly spr\u2431 ᜂ = new spr\u2431();

	// Token: 0x04002B05 RID: 11013
	private spr\u21EE ᜃ;

	// Token: 0x04002B06 RID: 11014
	private spr\u1A77 ᜄ;

	// Token: 0x04002B07 RID: 11015
	private spr\u24A6 ᜅ;
}
