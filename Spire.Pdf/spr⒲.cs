using System;
using System.Drawing;

// Token: 0x02000729 RID: 1833
internal class spr\u24B2
{
	// Token: 0x060035E8 RID: 13800 RVA: 0x002B922C File Offset: 0x002B822C
	internal spr\u24B2(spr\u25CD A_0)
	{
		this.\u171C = A_0.ᜆ();
		this.\u171D = A_0.ᜅ();
		this.\u1718 = A_0.ᜆ();
		this.\u1719 = A_0.ᜆ();
		this.ᜅ = A_0.ᜆ();
		this.ᜡ = A_0.ᜅ();
		this.ᜣ = A_0.ᜅ();
		this.ᜠ = A_0.ᜅ();
		this.ᜢ = A_0.ᜅ();
		this.ᜥ = A_0.ᜅ();
		this.ᜧ = A_0.ᜅ();
		this.ᜤ = A_0.ᜅ();
		this.ᜦ = A_0.ᜅ();
		this.ᜟ = A_0.ᜅ();
		this.\u171E = A_0.ᜅ();
		this.ᜈ = A_0.ᜅ();
		this.ᜆ = A_0.ᜁ(10);
		this.ᜏ = A_0.ᜄ();
		this.ᜐ = A_0.ᜄ();
		this.ᜑ = A_0.ᜄ();
		this.\u1712 = A_0.ᜄ();
		this.ᜃ = A_0.ᜁ(4);
		this.ᜄ = A_0.ᜆ();
		this.\u1715 = A_0.ᜆ();
		this.\u1716 = A_0.ᜆ();
		this.ᜉ = A_0.ᜅ();
		this.ᜊ = A_0.ᜅ();
		this.ᜋ = A_0.ᜅ();
		this.\u171A = A_0.ᜆ();
		this.\u171B = A_0.ᜆ();
		if (this.\u171C <= 0)
		{
			return;
		}
		this.ᜍ = A_0.ᜄ();
		this.ᜎ = A_0.ᜄ();
		if (this.\u171C <= 1)
		{
			return;
		}
		this.ᜌ = A_0.ᜅ();
		this.ᜇ = A_0.ᜅ();
		this.\u1714 = A_0.ᜆ();
		this.\u1713 = A_0.ᜆ();
		this.\u1717 = A_0.ᜆ();
	}

	// Token: 0x060035E9 RID: 13801 RVA: 0x002B9418 File Offset: 0x002B8418
	internal bool ᜃ()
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
		return sprṝ.ᜀ(this.ᜐ, 770703360U);
	}

	// Token: 0x060035EA RID: 13802 RVA: 0x002B9464 File Offset: 0x002B8464
	internal bool ᜀ()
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
		return sprṝ.ᜀ(this.ᜄ, 128);
	}

	// Token: 0x060035EB RID: 13803 RVA: 0x002B94B0 File Offset: 0x002B84B0
	internal bool ᜂ()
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
		return sprṝ.ᜀ(this.ᜍ, 2147483648U);
	}

	// Token: 0x060035EC RID: 13804 RVA: 0x002B94FC File Offset: 0x002B84FC
	internal FontStyle ᜁ()
	{
		FontStyle fontStyle;
		for (;;)
		{
			IL_0034:
			fontStyle = FontStyle.Regular;
			int num = 1;
			for (;;)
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
					switch (num)
					{
					case 0:
						fontStyle |= (((this.ᜄ & 2) != 0) ? FontStyle.Underline : FontStyle.Regular);
						goto IL_0070;
					case 1:
						fontStyle |= (((this.ᜄ & 1) != 0) ? FontStyle.Italic : FontStyle.Regular);
						num = 0;
						continue;
					case 2:
						goto IL_0099;
					case 3:
						fontStyle |= (((this.ᜄ & 16) != 0) ? FontStyle.Strikeout : FontStyle.Regular);
						num = 2;
						continue;
					}
					goto IL_0034;
				}
				IL_0070:
				num = 3;
			}
		}
		IL_0099:
		if (true)
		{
		}
		return fontStyle | (((this.ᜄ & 32) != 0) ? FontStyle.Bold : FontStyle.Regular);
	}

	// Token: 0x04002939 RID: 10553
	private const ushort ᜀ = 128;

	// Token: 0x0400293A RID: 10554
	private const uint ᜁ = 2147483648U;

	// Token: 0x0400293B RID: 10555
	private const uint ᜂ = 770703360U;

	// Token: 0x0400293C RID: 10556
	internal byte[] ᜃ;

	// Token: 0x0400293D RID: 10557
	internal ushort ᜄ;

	// Token: 0x0400293E RID: 10558
	internal ushort ᜅ;

	// Token: 0x0400293F RID: 10559
	internal byte[] ᜆ;

	// Token: 0x04002940 RID: 10560
	internal short ᜇ;

	// Token: 0x04002941 RID: 10561
	internal short ᜈ;

	// Token: 0x04002942 RID: 10562
	internal short ᜉ;

	// Token: 0x04002943 RID: 10563
	internal short ᜊ;

	// Token: 0x04002944 RID: 10564
	internal short ᜋ;

	// Token: 0x04002945 RID: 10565
	internal short ᜌ;

	// Token: 0x04002946 RID: 10566
	internal uint ᜍ;

	// Token: 0x04002947 RID: 10567
	internal uint ᜎ;

	// Token: 0x04002948 RID: 10568
	internal uint ᜏ;

	// Token: 0x04002949 RID: 10569
	internal uint ᜐ;

	// Token: 0x0400294A RID: 10570
	internal uint ᜑ;

	// Token: 0x0400294B RID: 10571
	internal uint \u1712;

	// Token: 0x0400294C RID: 10572
	internal ushort \u1713;

	// Token: 0x0400294D RID: 10573
	internal ushort \u1714;

	// Token: 0x0400294E RID: 10574
	internal ushort \u1715;

	// Token: 0x0400294F RID: 10575
	internal ushort \u1716;

	// Token: 0x04002950 RID: 10576
	internal ushort \u1717;

	// Token: 0x04002951 RID: 10577
	internal ushort \u1718;

	// Token: 0x04002952 RID: 10578
	internal ushort \u1719;

	// Token: 0x04002953 RID: 10579
	internal ushort \u171A;

	// Token: 0x04002954 RID: 10580
	internal ushort \u171B;

	// Token: 0x04002955 RID: 10581
	internal ushort \u171C;

	// Token: 0x04002956 RID: 10582
	internal short \u171D;

	// Token: 0x04002957 RID: 10583
	internal short \u171E;

	// Token: 0x04002958 RID: 10584
	internal short ᜟ;

	// Token: 0x04002959 RID: 10585
	internal short ᜠ;

	// Token: 0x0400295A RID: 10586
	internal short ᜡ;

	// Token: 0x0400295B RID: 10587
	internal short ᜢ;

	// Token: 0x0400295C RID: 10588
	internal short ᜣ;

	// Token: 0x0400295D RID: 10589
	internal short ᜤ;

	// Token: 0x0400295E RID: 10590
	internal short ᜥ;

	// Token: 0x0400295F RID: 10591
	internal short ᜦ;

	// Token: 0x04002960 RID: 10592
	internal short ᜧ;
}
