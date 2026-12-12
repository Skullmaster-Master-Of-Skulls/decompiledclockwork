using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Text;

// Token: 0x02000882 RID: 2178
internal class spr\u2153
{
	// Token: 0x06004311 RID: 17169 RVA: 0x0035F60C File Offset: 0x0035E60C
	public spr\u2153(spr᪀ A_0)
	{
		this.ᜁ = A_0;
		this.ᜀ = new sprὩ();
	}

	// Token: 0x06004312 RID: 17170 RVA: 0x0035F634 File Offset: 0x0035E634
	private bool ᜂ()
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return true;
		}
		if (true)
		{
		}
		if (false)
		{
		}
		if (!this.ᜁ())
		{
			return this.ᜀ();
		}
		return true;
	}

	// Token: 0x06004313 RID: 17171 RVA: 0x0035F684 File Offset: 0x0035E684
	private bool ᜁ()
	{
		int num = 2;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00A5;
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					if (this.ᜃ.ᜁ().ᜌ() != DmlTextVerticalType.EastAsianVertical)
					{
						num = 3;
						continue;
					}
					return true;
				case 1:
					num = 0;
					continue;
				case 3:
					goto IL_00A5;
				}
				if (this.ᜃ.ᜁ().ᜌ() == DmlTextVerticalType.Vertical)
				{
					return true;
				}
				num = 1;
				break;
			}
		}
		IL_00A5:
		return this.ᜃ.ᜁ().ᜌ() == DmlTextVerticalType.MongolianVertical;
	}

	// Token: 0x06004314 RID: 17172 RVA: 0x0035F73C File Offset: 0x0035E73C
	private bool ᜀ()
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
		return this.ᜃ.ᜁ().ᜌ() == DmlTextVerticalType.Vertical270;
	}

	// Token: 0x06004315 RID: 17173 RVA: 0x0035F78C File Offset: 0x0035E78C
	public void ᜀ(sprᱣ A_0, RectangleF A_1)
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
		this.ᜂ = this.ᜀ(A_1);
		sprᲗ sprᲗ = new sprṉ(A_0, this.ᜁ);
		this.ᜀ.ᜀ(sprᲗ, this.ᜂ, this.ᜁ, false);
	}

	// Token: 0x06004316 RID: 17174 RVA: 0x0035F804 File Offset: 0x0035E804
	public spr᪑ ᜃ()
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
		spr\u24A6 spr_u24A = this.ᜀ.ᜁ();
		this.ᜀ(spr_u24A);
		return spr_u24A;
	}

	// Token: 0x06004317 RID: 17175 RVA: 0x0035F854 File Offset: 0x0035E854
	private RectangleF ᜀ(RectangleF A_0)
	{
		RectangleF rectangleF;
		for (;;)
		{
			rectangleF = this.ᜃ.ᜁ().ᜑ().ᜀ(A_0);
			if (true)
			{
			}
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					rectangleF = new RectangleF(rectangleF.X, rectangleF.Y, rectangleF.Height, rectangleF.Width);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num = 2;
						continue;
					}
					break;
				case 1:
					if (this.ᜂ())
					{
						num = 0;
						continue;
					}
					return rectangleF;
				case 2:
					return rectangleF;
				}
				break;
			}
		}
		return rectangleF;
	}

	// Token: 0x06004318 RID: 17176 RVA: 0x0035F908 File Offset: 0x0035E908
	private void ᜀ(spr\u24A6 A_0)
	{
		int num = 4;
		for (;;)
		{
			float num2;
			float num3;
			float num4;
			switch (num)
			{
			case 0:
				if (this.ᜁ())
				{
					num = 1;
					continue;
				}
				goto IL_00A8;
			case 1:
				num2 = 90f;
				num3 = this.ᜂ.Height;
				num4 = 0f;
				goto IL_01B6;
			case 2:
				num2 = -90f;
				num3 = 0f;
				num4 = this.ᜂ.Width;
				num = 0;
				continue;
			case 3:
				goto IL_00A8;
			case 5:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01B6;
				default:
					if (false)
					{
					}
					if (this.ᜃ.ᜁ().ᜃ().ᜂ() != 0.0)
					{
						num = 6;
						continue;
					}
					return;
				}
				break;
			case 6:
				A_0.ᜀ().ᜀ((float)this.ᜃ.ᜁ().ᜃ().ᜂ(), new PointF(this.ᜂ.X + this.ᜂ.Width / 2f, this.ᜂ.Y + this.ᜂ.Height / 2f), MatrixOrder.Append);
				num = 8;
				continue;
			case 7:
				goto IL_0049;
			case 8:
				return;
			}
			if (this.ᜂ())
			{
				num = 2;
				continue;
			}
			IL_0049:
			num = 5;
			continue;
			IL_00A8:
			A_0.ᜀ().ᜀ(num2, new PointF(this.ᜂ.X, this.ᜂ.Y), MatrixOrder.Append);
			A_0.ᜀ().ᜀ(num3, num4, MatrixOrder.Append);
			num = 7;
			continue;
			IL_01B6:
			num = 3;
		}
	}

	// Token: 0x0400309B RID: 12443
	private readonly sprὩ ᜀ;

	// Token: 0x0400309C RID: 12444
	private readonly spr᪀ ᜁ;

	// Token: 0x0400309D RID: 12445
	private RectangleF ᜂ;

	// Token: 0x0400309E RID: 12446
	private sprᱣ ᜃ;
}
