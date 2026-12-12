using System;
using System.Drawing;

// Token: 0x02000B9F RID: 2975
internal class sprἰ : sprᡐ
{
	// Token: 0x06005D19 RID: 23833 RVA: 0x004A451C File Offset: 0x004A351C
	public sprἰ(byte[] A_0)
		: base(A_0)
	{
	}

	// Token: 0x06005D1A RID: 23834 RVA: 0x004A4530 File Offset: 0x004A3530
	protected override spr᪑ ᜀ()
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
		return new spr\u1DB3(default(PointF), this.ᜁ(), base.ᜃ());
	}

	// Token: 0x06005D1B RID: 23835 RVA: 0x004A4588 File Offset: 0x004A3588
	private SizeF ᜁ()
	{
		spr\u2091 spr_u = new spr\u2091(base.ᜃ());
		SizeF sizeF;
		try
		{
			if (true)
			{
			}
			sizeF = new SizeF((float)spr_u.ᜃ(), (float)spr_u.ᜍ());
		}
		finally
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0065;
				case 2:
					((IDisposable)spr_u).Dispose();
					goto IL_005B;
				}
				if (spr_u != null)
				{
					num = 2;
					continue;
				}
				goto IL_0065;
				IL_005B:
				num = 0;
				continue;
				IL_0065:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_005B;
				default:
					goto IL_007B;
				}
			}
			IL_007B:
			if (false)
			{
			}
		}
		return sizeF;
	}
}
