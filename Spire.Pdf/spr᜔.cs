using System;
using Spire.Pdf.General.Paper.Drawing.Rendering.BasicLayout;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Text;

// Token: 0x02000881 RID: 2177
internal class spr\u1714 : spr\u1B65
{
	// Token: 0x0600430C RID: 17164 RVA: 0x0035F484 File Offset: 0x0035E484
	public spr\u1714(spr\u2357 A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x0600430D RID: 17165 RVA: 0x0035F4A0 File Offset: 0x0035E4A0
	TextAnchoringType spr\u1B65.ᜁ()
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
		return spr\u1714.ᜀ(this.ᜀ.ᜉ());
	}

	// Token: 0x0600430E RID: 17166 RVA: 0x0035F4EC File Offset: 0x0035E4EC
	int spr\u1B65.ᜀ()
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
		return this.ᜀ.ᜀ();
	}

	// Token: 0x0600430F RID: 17167 RVA: 0x0035F534 File Offset: 0x0035E534
	double spr\u1B65.ᜂ()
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
		return (double)this.ᜀ.ᜂ();
	}

	// Token: 0x06004310 RID: 17168 RVA: 0x0035F57C File Offset: 0x0035E57C
	private static TextAnchoringType ᜀ(DmlTextAnchoringType A_0)
	{
		for (;;)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 1:
					switch (A_0)
					{
					case DmlTextAnchoringType.Top:
						return TextAnchoringType.Top;
					case DmlTextAnchoringType.Center:
						return TextAnchoringType.Center;
					case DmlTextAnchoringType.Bottom:
						return TextAnchoringType.Bottom;
					case DmlTextAnchoringType.Justified:
					case DmlTextAnchoringType.Distributed:
						goto IL_0076;
					default:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return TextAnchoringType.Center;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					}
					break;
				case 2:
					return TextAnchoringType.Top;
				}
				break;
			}
		}
		return TextAnchoringType.Bottom;
		IL_0076:
		if (true)
		{
		}
		return TextAnchoringType.Top;
	}

	// Token: 0x0400309A RID: 12442
	private readonly spr\u2357 ᜀ;
}
