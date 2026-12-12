using System;

// Token: 0x02000AE6 RID: 2790
internal class spr\u2257 : spr\u2026
{
	// Token: 0x0600576A RID: 22378 RVA: 0x0045E34C File Offset: 0x0045D34C
	public spr\u2257(double A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x0600576B RID: 22379 RVA: 0x0045E368 File Offset: 0x0045D368
	public double ᜀ(spr\u20DC A_0)
	{
		switch (0)
		{
		default:
		{
			double num;
			for (;;)
			{
				IL_0033:
				num = 0.0;
				sprᢲ[] array = A_0.ᜀ();
				int num2 = 0;
				int num3;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00D6:
					num3 = 3;
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num3 = 2;
					break;
				}
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						sprᢲ sprᢲ;
						if (num < (double)sprᢲ.ᜀ().ᜃ().ᜐ())
						{
							num3 = 5;
							continue;
						}
						goto IL_0075;
					}
					case 1:
						goto IL_0075;
					case 2:
						goto IL_0073;
					case 3:
					{
						if (num2 >= array.Length)
						{
							num3 = 4;
							continue;
						}
						sprᢲ sprᢲ = array[num2];
						num3 = 0;
						continue;
					}
					case 4:
						goto IL_00F4;
					case 5:
					{
						sprᢲ sprᢲ;
						num = (double)sprᢲ.ᜀ().ᜃ().ᜐ();
						num3 = 1;
						continue;
					}
					case 6:
						goto IL_0082;
					}
					goto IL_0033;
					IL_0075:
					num2++;
					num3 = 6;
				}
				IL_0082:
				IL_0073:
				goto IL_00D6;
			}
			IL_00F4:
			return num * this.ᜀ;
		}
		}
	}

	// Token: 0x0600576C RID: 22380 RVA: 0x0045E480 File Offset: 0x0045D480
	public sprℬ ᜀ(sprℬ A_0)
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
		sprἱ sprἱ = new sprἱ();
		sprἱ.ᜁ(A_0.ᜄ() * this.ᜀ);
		sprἱ.ᜂ(A_0.ᜆ() * this.ᜀ);
		sprἱ.ᜀ(A_0.ᜅ() * this.ᜀ);
		return sprἱ;
	}

	// Token: 0x04003DE6 RID: 15846
	private readonly double ᜀ;
}
