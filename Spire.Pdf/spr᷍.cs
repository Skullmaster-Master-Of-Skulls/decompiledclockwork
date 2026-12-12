using System;

// Token: 0x020006EC RID: 1772
internal class spr\u1DCD
{
	// Token: 0x06003428 RID: 13352 RVA: 0x002AD32C File Offset: 0x002AC32C
	public spr\u1DCD(spr\u25F9 A_0, spr\u20B2 A_1)
	{
		this.ᜀ = A_1;
		this.ᜁ = A_0;
	}

	// Token: 0x06003429 RID: 13353 RVA: 0x002AD350 File Offset: 0x002AC350
	public void ᜀ(sprᴍ A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				this.ᜀ.ᜀ(this.ᜁ.ᜑ().ᜂ().ᜥ);
				A_0.ᜀ(this.ᜀ.ᜄ());
				int num = 0;
				byte b = A_0.ᜀ();
				int num2 = 4;
				for (;;)
				{
					int num4;
					switch (num2)
					{
					case 0:
						goto IL_009E;
					case 1:
					{
						if (b != 3)
						{
							num2 = 6;
							continue;
						}
						int num3 = (int)this.ᜀ.ᜅ();
						num = num3 * 3 + 2;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							num2 = 7;
							continue;
						}
						break;
					}
					case 2:
						num2 = 1;
						continue;
					case 3:
						goto IL_009E;
					case 4:
						if (b != 0)
						{
							num2 = 2;
							continue;
						}
						num = (int)this.ᜁ.\u1712().ᜀ();
						num2 = 3;
						continue;
					case 5:
						return;
					case 6:
						num2 = 0;
						continue;
					case 7:
						goto IL_009E;
					case 8:
						goto IL_010C;
					case 9:
						goto IL_010C;
					case 10:
						if (num4 >= A_0.ᜁ().Length)
						{
							num2 = 5;
							continue;
						}
						A_0.ᜁ()[num4] = this.ᜀ.ᜄ();
						num4++;
						num2 = 8;
						continue;
					}
					break;
					IL_009E:
					A_0.ᜀ(new byte[num]);
					num4 = 0;
					if (true)
					{
					}
					num2 = 9;
					continue;
					IL_010C:
					num2 = 10;
				}
			}
			return;
		}
	}

	// Token: 0x04002895 RID: 10389
	private spr\u20B2 ᜀ;

	// Token: 0x04002896 RID: 10390
	private spr\u25F9 ᜁ;
}
