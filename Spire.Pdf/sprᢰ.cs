using System;

// Token: 0x02000C5F RID: 3167
internal class sprᢰ
{
	// Token: 0x06006224 RID: 25124 RVA: 0x004E127C File Offset: 0x004E027C
	public sprᢰ(spr\u20B2 A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x06006225 RID: 25125 RVA: 0x004E1298 File Offset: 0x004E0298
	internal void ᜀ(sprὨ A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				A_0.ᜁ(this.ᜀ.ᜂ());
				A_0.ᜀ((int)this.ᜀ.ᜅ());
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00CD;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0119;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							if (A_0.ᜅ() > 0)
							{
								num = 2;
								continue;
							}
							goto IL_01BC;
						}
						break;
					case 2:
					{
						A_0.ᜀ(this.ᜀ.ᜁ());
						A_0.ᜀ(new int[A_0.ᜅ() + 1]);
						int num2 = 0;
						goto IL_0119;
					}
					case 3:
						goto IL_0131;
					case 4:
						goto IL_00CD;
					case 5:
					{
						int num3;
						if (num3 >= A_0.ᜀ().Length)
						{
							num = 6;
							continue;
						}
						A_0.ᜀ()[num3] = this.ᜀ.ᜄ();
						num3++;
						num = 3;
						continue;
					}
					case 6:
						goto IL_0157;
					case 7:
					{
						int num2;
						if (num2 > A_0.ᜅ())
						{
							num = 9;
							continue;
						}
						A_0.ᜃ()[num2] = this.ᜀ.ᜀ((int)A_0.ᜄ());
						num2++;
						num = 0;
						continue;
					}
					case 8:
						goto IL_0131;
					case 9:
					{
						int num4 = A_0.ᜃ()[A_0.ᜃ().Length - 1];
						int num5 = num4 - 1;
						A_0.ᜀ(new byte[num5]);
						int num3 = 0;
						num = 8;
						continue;
					}
					}
					break;
					IL_00CD:
					num = 7;
					continue;
					IL_0119:
					num = 4;
					continue;
					IL_0131:
					num = 5;
				}
			}
			IL_0157:
			IL_01BC:
			A_0.ᜀ(this.ᜀ.ᜂ() - 1L);
			return;
		}
	}

	// Token: 0x04004430 RID: 17456
	private spr\u20B2 ᜀ;
}
