using System;
using System.Drawing;

// Token: 0x02000676 RID: 1654
internal struct spr\u187D
{
	// Token: 0x06002FEF RID: 12271 RVA: 0x0027E694 File Offset: 0x0027D694
	public PointF ᜁ()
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

	// Token: 0x06002FF0 RID: 12272 RVA: 0x0027E6D8 File Offset: 0x0027D6D8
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
		this.ᜂ = A_0;
	}

	// Token: 0x06002FF1 RID: 12273 RVA: 0x0027E71C File Offset: 0x0027D71C
	public PointF ᜂ()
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
		return this.ᜀ;
	}

	// Token: 0x06002FF2 RID: 12274 RVA: 0x0027E760 File Offset: 0x0027D760
	public void ᜁ(PointF A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x06002FF3 RID: 12275 RVA: 0x0027E7A4 File Offset: 0x0027D7A4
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
		return this.ᜁ;
	}

	// Token: 0x06002FF4 RID: 12276 RVA: 0x0027E7E8 File Offset: 0x0027D7E8
	public void ᜂ(PointF A_0)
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

	// Token: 0x06002FF5 RID: 12277 RVA: 0x0027E82C File Offset: 0x0027D82C
	public float ᜃ()
	{
		PointF pointF;
		for (;;)
		{
			pointF = new PointF(this.ᜂ.X - 2f * this.ᜀ.X + this.ᜁ.X, this.ᜂ.Y - 2f * this.ᜀ.Y + this.ᜁ.Y);
			if (!pointF.IsEmpty)
			{
				goto IL_00D3;
			}
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_008C;
			}
		}
		IL_008C:
		if (false)
		{
		}
		return (float)Math.Sqrt((double)(sprὍ.ᜀ(this.ᜁ.X - this.ᜂ.X) + sprὍ.ᜀ(this.ᜁ.Y - this.ᜂ.Y)));
		IL_00D3:
		PointF pointF2 = new PointF(2f * this.ᜀ.X - 2f * this.ᜂ.X, 2f * this.ᜀ.Y - 2f * this.ᜂ.Y);
		float num = 4f * (pointF.X * pointF.X + pointF.Y * pointF.Y);
		float num2 = 4f * (pointF.X * pointF2.X + pointF.Y * pointF2.Y);
		float num3 = pointF2.X * pointF2.X + pointF2.Y * pointF2.Y;
		double num4 = 2.0 * Math.Sqrt((double)(num + num2 + num3));
		double num5 = Math.Sqrt((double)num);
		double num6 = (double)(2f * num) * num5;
		double num7 = 2.0 * Math.Sqrt((double)num3);
		double num8 = (double)num2 / num5;
		return (float)((num6 * num4 + num5 * (double)num2 * (num4 - num7) + (double)(4f * num3 * num - num2 * num2) * Math.Log((2.0 * num5 + num8 + num4) / (num8 + num7))) / (4.0 * num6));
	}

	// Token: 0x04002717 RID: 10007
	private PointF ᜀ;

	// Token: 0x04002718 RID: 10008
	private PointF ᜁ;

	// Token: 0x04002719 RID: 10009
	private PointF ᜂ;
}
