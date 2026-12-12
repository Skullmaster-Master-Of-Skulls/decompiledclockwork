using System;
using System.Drawing;

// Token: 0x0200060C RID: 1548
internal class spr\u2388
{
	// Token: 0x06002C66 RID: 11366 RVA: 0x002223BC File Offset: 0x002213BC
	public spr\u2388(int A_0)
	{
		this.ᜁ = new sprᯎ(1024f / (float)A_0);
	}

	// Token: 0x06002C67 RID: 11367 RVA: 0x002223E4 File Offset: 0x002213E4
	public sprᯎ ᜁ()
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

	// Token: 0x06002C68 RID: 11368 RVA: 0x00222428 File Offset: 0x00221428
	public spr\u1B70 ᜀ()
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
		return this.ᜀ(true);
	}

	// Token: 0x06002C69 RID: 11369 RVA: 0x0022246C File Offset: 0x0022146C
	public spr\u1B70 ᜀ(bool A_0)
	{
		switch (0)
		{
		default:
		{
			sprᯕ sprᯕ;
			sprᯕ sprᯕ2;
			spr\u1926 spr_u;
			sprᯕ sprᯕ4;
			int num3;
			int num4;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
			{
				IL_0502:
				int num = spr\u2109.ᜂ((double)((float)(sprᯕ.ᜅ() - sprᯕ2.ᜅ()) / 2f));
				int num2 = spr\u2109.ᜂ((double)((float)(sprᯕ.ᜄ() - sprᯕ2.ᜄ()) / 2f));
				sprᯕ sprᯕ3 = new sprᯕ(num, num2, sprᯕ2.ᜅ() + num, sprᯕ2.ᜄ() + num2, true, false);
				spr_u.ᜁ(new spr\u17F0(new PointF((float)sprᯕ4.ᜅ(), (float)(num3 * sprᯕ4.ᜄ())), new PointF((float)sprᯕ2.ᜅ(), (float)(num3 * sprᯕ2.ᜄ())), new PointF((float)sprᯕ3.ᜅ(), (float)(num3 * sprᯕ3.ᜄ()))));
				sprᯕ4 = sprᯕ2;
				sprᯕ2 = sprᯕ3;
				num4 = 19;
				break;
			}
			default:
				if (false)
				{
				}
				num4 = 8;
				break;
			}
			spr\u1B70 spr_u1B;
			for (;;)
			{
				int num5;
				sprᯕ sprᯕ5;
				sprᯕ sprᯕ6;
				int num6;
				switch (num4)
				{
				case 0:
					if (sprᯕ2.ᜆ())
					{
						num4 = 4;
						continue;
					}
					num4 = 14;
					continue;
				case 1:
					num4 = 29;
					continue;
				case 2:
					num4 = 26;
					continue;
				case 3:
					goto IL_0242;
				case 4:
					goto IL_01B0;
				case 5:
					if (num5 < this.ᜁ.ᜁ())
					{
						num4 = 2;
						continue;
					}
					goto IL_00EA;
				case 6:
					num4 = 0;
					continue;
				case 7:
					spr_u.ᜁ(new spr\u17F0(new PointF((float)sprᯕ4.ᜅ(), (float)(num3 * sprᯕ4.ᜄ())), new PointF((float)sprᯕ2.ᜅ(), (float)(num3 * sprᯕ2.ᜄ())), new PointF((float)sprᯕ.ᜅ(), (float)(num3 * sprᯕ.ᜄ()))));
					sprᯕ4 = sprᯕ2;
					sprᯕ2 = sprᯕ;
					num5++;
					num4 = 17;
					continue;
				case 9:
					goto IL_03E5;
				case 10:
					if (num5 > this.ᜁ.ᜁ())
					{
						num4 = 21;
						continue;
					}
					num4 = 5;
					continue;
				case 11:
					if (this.ᜂ != null)
					{
						num4 = 12;
						continue;
					}
					goto IL_05EF;
				case 12:
					spr_u.ᜁ(new sprᴎ(new float[]
					{
						(float)this.ᜂ.ᜅ(),
						(float)(num3 * this.ᜂ.ᜄ())
					}));
					num4 = 35;
					continue;
				case 13:
					goto IL_0242;
				case 14:
					if (num5 + 1 < this.ᜁ.ᜁ())
					{
						num4 = 1;
						continue;
					}
					goto IL_0158;
				case 15:
					spr_u = spr\u2388.ᜀ(spr_u, spr_u1B);
					num4 = 30;
					continue;
				case 16:
					sprᯕ5 = this.ᜁ.ᜀ(num5);
					goto IL_0130;
				case 17:
					if (true)
					{
					}
					goto IL_03E5;
				case 18:
					sprᯕ2 = this.ᜁ.ᜀ(num5);
					num4 = 25;
					continue;
				case 19:
					goto IL_03E5;
				case 20:
					sprᯕ6 = this.ᜁ.ᜀ(num5 + 1);
					goto IL_03BD;
				case 21:
					num4 = 11;
					continue;
				case 22:
					num6 = 1;
					goto IL_033F;
				case 23:
					sprᯕ6 = this.ᜀ(this.ᜁ.ᜀ(num5 + 1));
					goto IL_03BD;
				case 24:
					num4 = 16;
					continue;
				case 25:
					goto IL_0325;
				case 26:
					if (!sprᯕ4.ᜂ())
					{
						num4 = 24;
						continue;
					}
					goto IL_00EA;
				case 27:
					if (!sprᯕ2.ᜀ())
					{
						num4 = 6;
						continue;
					}
					goto IL_01B0;
				case 28:
					if (sprᯕ.ᜀ())
					{
						num4 = 7;
						continue;
					}
					goto IL_0502;
				case 29:
					if (!sprᯕ2.ᜂ())
					{
						num4 = 36;
						continue;
					}
					goto IL_0158;
				case 30:
					if (num5 < this.ᜁ.ᜁ())
					{
						num4 = 18;
						continue;
					}
					goto IL_0325;
				case 31:
					num4 = 22;
					continue;
				case 32:
					sprᯕ5 = this.ᜀ(this.ᜁ.ᜀ(num5));
					goto IL_0130;
				case 33:
					num6 = -1;
					goto IL_033F;
				case 34:
					if (sprᯕ4.ᜂ())
					{
						num4 = 15;
						continue;
					}
					goto IL_0325;
				case 35:
					goto IL_04C6;
				case 36:
					num4 = 20;
					continue;
				}
				if (!A_0)
				{
					num4 = 31;
					continue;
				}
				num4 = 33;
				continue;
				IL_00EA:
				num4 = 32;
				continue;
				IL_0130:
				sprᯕ2 = sprᯕ5;
				num4 = 27;
				continue;
				IL_0158:
				num4 = 23;
				continue;
				IL_01B0:
				spr_u.ᜁ(new sprᴎ(new float[]
				{
					(float)sprᯕ2.ᜅ(),
					(float)(num3 * sprᯕ2.ᜄ())
				}));
				num4 = 9;
				continue;
				IL_0242:
				num4 = 10;
				continue;
				IL_0325:
				sprᯕ4 = sprᯕ2;
				num5++;
				num4 = 13;
				continue;
				IL_033F:
				num3 = num6;
				spr_u1B = new spr\u1B70();
				spr_u = new spr\u1926();
				this.ᜂ = this.ᜁ.ᜀ(0);
				this.ᜂ.ᜀ(true);
				sprᯕ4 = this.ᜂ;
				spr_u.ᜁ(new sprᴎ(new float[]
				{
					(float)this.ᜂ.ᜅ(),
					(float)(num3 * this.ᜂ.ᜄ())
				}));
				num5 = 1;
				num4 = 3;
				continue;
				IL_03BD:
				sprᯕ = sprᯕ6;
				num4 = 28;
				continue;
				IL_03E5:
				num4 = 34;
			}
			IL_04C6:
			IL_05EF:
			spr\u2388.ᜀ(spr_u, spr_u1B);
			return spr_u1B;
		}
		}
	}

	// Token: 0x06002C6A RID: 11370 RVA: 0x00222A74 File Offset: 0x00221A74
	private static spr\u1926 ᜀ(spr\u1926 A_0, spr\u1B70 A_1)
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
		A_0.ᜀ(true);
		A_1.ᜁ(A_0);
		return new spr\u1926();
	}

	// Token: 0x06002C6B RID: 11371 RVA: 0x00222AC4 File Offset: 0x00221AC4
	private sprᯕ ᜀ(sprᯕ A_0)
	{
		sprᯕ sprᯕ;
		for (;;)
		{
			sprᯕ = this.ᜂ;
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						this.ᜂ = A_0;
						this.ᜂ.ᜀ(true);
						num = 2;
						continue;
					}
					break;
				case 1:
					if (A_0 != null)
					{
						num = 0;
						continue;
					}
					return sprᯕ;
				case 2:
					return sprᯕ;
				}
				break;
			}
		}
		return sprᯕ;
	}

	// Token: 0x0400230C RID: 8972
	private const int ᜀ = 1024;

	// Token: 0x0400230D RID: 8973
	private readonly sprᯎ ᜁ;

	// Token: 0x0400230E RID: 8974
	private sprᯕ ᜂ;
}
