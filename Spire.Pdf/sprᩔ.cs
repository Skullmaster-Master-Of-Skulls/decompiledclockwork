using System;

// Token: 0x0200095F RID: 2399
internal class sprᩔ : spr៤
{
	// Token: 0x060049A1 RID: 18849 RVA: 0x003B3134 File Offset: 0x003B2134
	public sprᩔ(spr\u2579 A_0, uint A_1, uint A_2, uint A_3)
		: base(A_0, A_1, A_2, A_3)
	{
	}

	// Token: 0x060049A2 RID: 18850 RVA: 0x003B314C File Offset: 0x003B214C
	public spr\u2292 ᜀ()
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
		base.ᜧ();
		return this.ᜂ;
	}

	// Token: 0x060049A3 RID: 18851 RVA: 0x003B3194 File Offset: 0x003B2194
	internal override void ᜀ(spr\u2545 A_0)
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
		base.ᜀ(A_0);
	}

	// Token: 0x060049A4 RID: 18852 RVA: 0x003B31D8 File Offset: 0x003B21D8
	protected override void ᜁ(spr\u2545 A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				base.ᜁ(A_0);
				this.ᜂ = new spr\u2292(base.ᜥ().ᜁ());
				A_0.ᜀ((long)((ulong)base.ᜨ()));
				A_0.ᜄ();
				ushort num = A_0.ᜄ();
				int num2 = 0;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
				{
					if (false)
					{
					}
					int num3 = 11;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_0175;
						case 1:
							num3 = 0;
							continue;
						case 2:
							return;
						case 3:
							goto IL_018A;
						case 4:
							goto IL_018A;
						case 5:
						{
							int num4;
							if (num4 == 0)
							{
								num3 = 6;
								continue;
							}
							num3 = 10;
							continue;
						}
						case 6:
						{
							ushort num5 = A_0.ᜄ();
							A_0.ᜄ();
							A_0.ᜄ();
							A_0.ᜄ();
							int num6 = 0;
							num3 = 3;
							continue;
						}
						case 7:
							goto IL_0105;
						case 8:
						{
							if (num2 >= (int)num)
							{
								num3 = 2;
								continue;
							}
							A_0.ᜄ();
							A_0.ᜄ();
							ushort num7 = A_0.ᜄ();
							int num4 = (num7 & 65280) >> 8;
							num3 = 5;
							continue;
						}
						case 9:
						{
							if (true)
							{
							}
							ushort num5;
							int num6;
							if (num6 >= (int)num5)
							{
								num3 = 1;
								continue;
							}
							ushort num8 = A_0.ᜄ();
							ushort num9 = A_0.ᜄ();
							short num10 = A_0.ᜏ();
							this.ᜂ.ᜀ(new spr\u20B8((int)num8), new spr\u20B8((int)num9), (double)num10);
							num6++;
							num3 = 4;
							continue;
						}
						case 10:
							goto IL_0175;
						case 11:
							goto IL_0105;
						}
						break;
						IL_0105:
						num3 = 8;
						continue;
						IL_0175:
						num2++;
						num3 = 7;
						continue;
						IL_018A:
						num3 = 9;
					}
					break;
				}
				}
			}
			return;
		}
	}

	// Token: 0x04003521 RID: 13601
	public new const string ᜀ = "kern";

	// Token: 0x04003522 RID: 13602
	public new const string ᜁ = "kern";

	// Token: 0x04003523 RID: 13603
	private spr\u2292 ᜂ;
}
