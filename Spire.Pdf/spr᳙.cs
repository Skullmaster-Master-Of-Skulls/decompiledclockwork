using System;
using System.Collections;
using System.Drawing.Drawing2D;

// Token: 0x0200055A RID: 1370
internal class spr\u1CD9 : spr\u200D
{
	// Token: 0x0600255E RID: 9566 RVA: 0x001CDF3C File Offset: 0x001CCF3C
	public ArrayList ᜁ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				this.ᜀ = new ArrayList();
				num = 2;
				continue;
			case 2:
				goto IL_0065;
			}
			for (;;)
			{
				if (true)
				{
				}
				if (this.ᜀ != null)
				{
					goto IL_0067;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0042;
				}
			}
			IL_0042:
			if (false)
			{
			}
			num = 1;
		}
		IL_0065:
		IL_0067:
		return this.ᜀ;
	}

	// Token: 0x0600255F RID: 9567 RVA: 0x001CDFC0 File Offset: 0x001CCFC0
	public void ᜀ(ArrayList A_0)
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

	// Token: 0x06002560 RID: 9568 RVA: 0x001CE004 File Offset: 0x001CD004
	public override void ᜀ(spr\u23F1 A_0)
	{
		float[] array;
		for (;;)
		{
			IL_0018:
			array = new float[this.ᜁ().Count * 2];
			int num = 0;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0037;
				case 1:
					goto IL_0037;
				case 2:
				{
					if (num >= this.ᜁ().Count)
					{
						num2 = 3;
						continue;
					}
					sprẙ sprẙ = (sprẙ)this.ᜁ()[num];
					array[num * 2] = (float)sprẙ.ᜁ().ᜀ();
					array[num * 2 + 1] = (float)sprẙ.ᜀ().ᜀ();
					num++;
					num2 = 0;
					continue;
				}
				case 3:
					goto IL_0055;
				}
				goto IL_0018;
				IL_0037:
				num2 = 2;
			}
			IL_0055:
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_00C6;
			}
		}
		IL_00C6:
		if (false)
		{
		}
		A_0.ᜀ(DashStyle.Custom);
		A_0.ᜁ(array);
	}

	// Token: 0x06002561 RID: 9569 RVA: 0x001CE0EC File Offset: 0x001CD0EC
	public override spr\u200D ᜀ()
	{
		spr\u1CD9 spr_u1CD;
		for (;;)
		{
			IL_0018:
			spr_u1CD = new spr\u1CD9();
			spr_u1CD.ᜀ(new ArrayList(this.ᜁ().Count));
			int num = 0;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0040;
				case 1:
					goto IL_0040;
				case 2:
					goto IL_005E;
				case 3:
					if (num >= this.ᜁ().Count)
					{
						num2 = 2;
						continue;
					}
					spr_u1CD.ᜁ()[num] = ((sprẙ)this.ᜁ()[num]).ᜂ();
					num++;
					num2 = 0;
					continue;
				}
				goto IL_0018;
				IL_0040:
				num2 = 3;
			}
			IL_005E:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_00B3;
			}
		}
		IL_00B3:
		if (true)
		{
		}
		if (false)
		{
		}
		return spr_u1CD;
	}

	// Token: 0x04001EEA RID: 7914
	private new ArrayList ᜀ;
}
