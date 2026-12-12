using System;
using System.Collections;
using System.Drawing;

// Token: 0x02000B32 RID: 2866
internal class spr\u247A : sprᥧ
{
	// Token: 0x060059C1 RID: 22977 RVA: 0x00482EEC File Offset: 0x00481EEC
	public spr\u247A(spr\u24EC A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x060059C2 RID: 22978 RVA: 0x00482F14 File Offset: 0x00481F14
	public sprᝊ ᜀ(sprᢒ A_0)
	{
		switch (0)
		{
		default:
		{
			sprᝊ sprᝊ;
			for (;;)
			{
				if (true)
				{
				}
				sprᝊ = (sprᝊ)this.ᜁ[A_0];
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return sprᝊ;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return sprᝊ;
						default:
							if (false)
							{
							}
							if (sprᝊ == null)
							{
								num = 2;
								continue;
							}
							return sprᝊ;
						}
						break;
					case 2:
					{
						spr\u1F9C spr_u1F9C = A_0.ᜃ();
						string text = spr_u1F9C.ᜀ();
						double num2 = A_0.ᜄ().ᜂ();
						FontStyle fontStyle = A_0.\u1714();
						sprᝊ = this.ᜀ.ᜀ(text, (float)num2, fontStyle);
						this.ᜁ[A_0] = sprᝊ;
						num = 0;
						continue;
					}
					}
					break;
				}
			}
			return sprᝊ;
		}
		}
	}

	// Token: 0x04003F05 RID: 16133
	private readonly spr\u24EC ᜀ;

	// Token: 0x04003F06 RID: 16134
	private readonly Hashtable ᜁ = new Hashtable();
}
