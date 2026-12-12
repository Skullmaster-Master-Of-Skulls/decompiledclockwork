using System;
using Spire.Pdf.General.Paper.Drawing.Rendering.BasicLayout;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Text;

// Token: 0x02000972 RID: 2418
internal class spr\u1DDE : spr\u1BFF
{
	// Token: 0x06004A39 RID: 19001 RVA: 0x003B8100 File Offset: 0x003B7100
	public spr\u1DDE(sprᡩ A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x06004A3A RID: 19002 RVA: 0x003B811C File Offset: 0x003B711C
	TextAlignment spr\u1BFF.ᜁ()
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
		return spr\u1DDE.ᜀ(this.ᜀ.ᜄ());
	}

	// Token: 0x06004A3B RID: 19003 RVA: 0x003B8168 File Offset: 0x003B7168
	double spr\u1BFF.ᜀ()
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
		return (double)this.ᜀ.ᜆ();
	}

	// Token: 0x06004A3C RID: 19004 RVA: 0x003B81B0 File Offset: 0x003B71B0
	double spr\u1BFF.ᜃ()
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
		return (double)this.ᜀ.ᜌ();
	}

	// Token: 0x06004A3D RID: 19005 RVA: 0x003B81F8 File Offset: 0x003B71F8
	double spr\u1BFF.ᜄ()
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
		return (double)this.ᜀ.ᜅ();
	}

	// Token: 0x06004A3E RID: 19006 RVA: 0x003B8240 File Offset: 0x003B7240
	spr\u2026 spr\u1BFF.ᜂ()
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
		return this.ᜀ.ᜁ().ᜀ();
	}

	// Token: 0x06004A3F RID: 19007 RVA: 0x003B828C File Offset: 0x003B728C
	spr\u2026 spr\u1BFF.ᜆ()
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
		return this.ᜀ.ᜇ().ᜀ();
	}

	// Token: 0x06004A40 RID: 19008 RVA: 0x003B82D8 File Offset: 0x003B72D8
	spr\u2026 spr\u1BFF.ᜅ()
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
		return this.ᜀ.ᜋ().ᜀ();
	}

	// Token: 0x06004A41 RID: 19009 RVA: 0x003B8324 File Offset: 0x003B7324
	private static TextAlignment ᜀ(DmlTextAlignment A_0)
	{
		for (;;)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0058;
				case 1:
					switch (A_0)
					{
					case DmlTextAlignment.Left:
						return TextAlignment.Left;
					case DmlTextAlignment.Center:
						return TextAlignment.Center;
					case DmlTextAlignment.Right:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0058;
						default:
							goto IL_0084;
						}
						break;
					case DmlTextAlignment.Justified:
						return TextAlignment.Justified;
					case DmlTextAlignment.JustifiedLow:
					case DmlTextAlignment.Distributed:
					case DmlTextAlignment.ThaiDistributed:
						return TextAlignment.Justified;
					default:
						num = 0;
						continue;
					}
					break;
				case 2:
					goto IL_0060;
				}
				break;
				IL_0058:
				num = 2;
			}
		}
		return TextAlignment.Justified;
		IL_0060:
		if (true)
		{
		}
		return TextAlignment.Left;
		IL_0084:
		if (false)
		{
		}
		return TextAlignment.Right;
	}

	// Token: 0x0400356E RID: 13678
	private readonly sprᡩ ᜀ;
}
