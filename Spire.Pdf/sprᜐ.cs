using System;
using System.Drawing;
using System.Runtime.CompilerServices;

// Token: 0x020008E9 RID: 2281
internal class sprᜐ : sprἮ
{
	// Token: 0x06004670 RID: 18032 RVA: 0x00383124 File Offset: 0x00382124
	[CompilerGenerated]
	internal spr\u18FE ᜀ()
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

	// Token: 0x06004671 RID: 18033 RVA: 0x00383168 File Offset: 0x00382168
	[CompilerGenerated]
	internal void ᜀ(spr\u18FE A_0)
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

	// Token: 0x06004672 RID: 18034 RVA: 0x003831AC File Offset: 0x003821AC
	[CompilerGenerated]
	internal spr\u18FE ᜂ()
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

	// Token: 0x06004673 RID: 18035 RVA: 0x003831F0 File Offset: 0x003821F0
	[CompilerGenerated]
	internal void ᜁ(spr\u18FE A_0)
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

	// Token: 0x06004674 RID: 18036 RVA: 0x00383234 File Offset: 0x00382234
	[CompilerGenerated]
	internal sprᮉ ᜁ()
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

	// Token: 0x06004675 RID: 18037 RVA: 0x00383278 File Offset: 0x00382278
	[CompilerGenerated]
	internal void ᜁ(sprᮉ A_0)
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

	// Token: 0x06004676 RID: 18038 RVA: 0x003832BC File Offset: 0x003822BC
	[CompilerGenerated]
	internal sprᮉ ᜃ()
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

	// Token: 0x06004677 RID: 18039 RVA: 0x00383300 File Offset: 0x00382300
	[CompilerGenerated]
	internal void ᜀ(sprᮉ A_0)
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

	// Token: 0x06004678 RID: 18040 RVA: 0x00383344 File Offset: 0x00382344
	public void ᜀ(sprᥨ A_0, spr\u1926 A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 1:
					if (Math.Abs(this.ᜂ().ᜀ(A_0.ᜁ())) < 1.0)
					{
						num = 3;
						continue;
					}
					goto IL_00C3;
				case 3:
					goto IL_00C1;
				}
				if (true)
				{
				}
				if (Math.Abs(this.ᜀ().ᜀ(A_0.ᜁ())) < 1.0)
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00C1;
				default:
					if (false)
					{
					}
					num = 0;
					break;
				}
			}
			return;
			IL_00C1:
			return;
			IL_00C3:
			double num2 = this.ᜁ().ᜁ(A_0.ᜁ());
			double num3 = this.ᜃ().ᜁ(A_0.ᜁ());
			PointF pointF = A_0.ᜀ();
			double num4 = A_0.ᜀ(this.ᜀ(), false);
			double num5 = A_0.ᜀ(this.ᜂ(), true);
			double num6 = Math.Atan2(1.0 / num4 * Math.Sin(num2), 1.0 / num5 * Math.Cos(num2));
			double num7 = Math.Round((double)pointF.X - num5 * Math.Cos(num6));
			double num8 = Math.Round((double)pointF.Y - num4 * Math.Sin(num6));
			double num9 = num7 - num5;
			double num10 = num8 - num4;
			RectangleF rectangleF = new RectangleF((float)num9, (float)num10, (float)(num5 * 2.0), (float)(num4 * 2.0));
			spr\u220E spr_u220E = new spr\u220E(rectangleF, spr\u2109.ᜃ(num2), spr\u2109.ᜃ(num3));
			A_1.ᜀ(spr_u220E);
			A_0.ᜀ(spr_u220E.ᜀ());
			return;
		}
		}
	}

	// Token: 0x040032A9 RID: 12969
	[CompilerGenerated]
	private spr\u18FE ᜀ;

	// Token: 0x040032AA RID: 12970
	[CompilerGenerated]
	private spr\u18FE ᜁ;

	// Token: 0x040032AB RID: 12971
	[CompilerGenerated]
	private sprᮉ ᜂ;

	// Token: 0x040032AC RID: 12972
	[CompilerGenerated]
	private sprᮉ ᜃ;
}
