using System;

// Token: 0x020009D3 RID: 2515
internal class sprᴡ
{
	// Token: 0x06004D5C RID: 19804 RVA: 0x003EC394 File Offset: 0x003EB394
	public sprᴡ(spr\u2232 A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x06004D5D RID: 19805 RVA: 0x003EC3B0 File Offset: 0x003EB3B0
	internal void ᜀ(sprὨ A_0, long A_1)
	{
		for (;;)
		{
			this.ᜀ.ᜀ(A_1);
			this.ᜀ.ᜁ((ushort)A_0.ᜅ());
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					int num2;
					if (num2 > A_0.ᜅ())
					{
						num = 2;
						continue;
					}
					this.ᜀ.ᜀ((int)A_0.ᜄ(), A_0.ᜃ()[num2]);
					num2++;
					goto IL_0142;
				}
				case 1:
					if (A_0.ᜅ() > 0)
					{
						num = 9;
						continue;
					}
					return;
				case 2:
				{
					int num3 = 0;
					num = 3;
					continue;
				}
				case 3:
					goto IL_00FF;
				case 4:
					return;
				case 5:
				{
					int num3;
					if (num3 >= A_0.ᜀ().Length)
					{
						num = 4;
						continue;
					}
					this.ᜀ.ᜁ(A_0.ᜀ()[num3]);
					num3++;
					if (true)
					{
					}
					num = 7;
					continue;
				}
				case 6:
					goto IL_00BE;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0142;
					default:
						if (false)
						{
						}
						goto IL_00FF;
					}
					break;
				case 8:
					goto IL_00BE;
				case 9:
				{
					this.ᜀ.ᜀ(A_0.ᜄ());
					int num2 = 0;
					num = 6;
					continue;
				}
				}
				break;
				IL_00BE:
				num = 0;
				continue;
				IL_00FF:
				num = 5;
				continue;
				IL_0142:
				num = 8;
			}
		}
	}

	// Token: 0x0400381C RID: 14364
	private spr\u2232 ᜀ;
}
