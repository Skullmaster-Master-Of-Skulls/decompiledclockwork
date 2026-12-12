using System;
using System.Drawing;

// Token: 0x0200067C RID: 1660
internal abstract class sprᨑ
{
	// Token: 0x06003011 RID: 12305 RVA: 0x0027F270 File Offset: 0x0027E270
	protected sprᨑ(RectangleF A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x06003012 RID: 12306 RVA: 0x0027F28C File Offset: 0x0027E28C
	public spr\u1B70 ᜅ()
	{
		int num = 2;
		Region region;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0042;
			case 1:
				if (region == null)
				{
					num = 3;
					continue;
				}
				goto IL_0085;
			case 3:
				goto IL_007C;
			}
			if (this.ᜁ == null)
			{
				region = this.ᜀ();
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num = 1;
					continue;
				}
			}
			if (true)
			{
			}
			num = 0;
		}
		IL_0042:
		return this.ᜁ;
		IL_007C:
		return null;
		IL_0085:
		region = region.Clone();
		region.Intersect(this.ᜀ);
		this.ᜁ = spr\u2606.ᜀ(region);
		return this.ᜁ;
	}

	// Token: 0x06003013 RID: 12307 RVA: 0x0027F344 File Offset: 0x0027E344
	protected void ᜄ()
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
		this.ᜁ = null;
	}

	// Token: 0x06003014 RID: 12308
	protected abstract Region ᜀ();

	// Token: 0x04002720 RID: 10016
	protected RectangleF ᜀ;

	// Token: 0x04002721 RID: 10017
	private spr\u1B70 ᜁ;
}
