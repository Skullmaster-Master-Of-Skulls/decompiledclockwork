using System;
using Spire.Pdf.Actions;

// Token: 0x02000A01 RID: 2561
internal class sprᠥ : spr\u2343
{
	// Token: 0x06004ED4 RID: 20180 RVA: 0x003F9FBC File Offset: 0x003F8FBC
	internal static sprᠥ ᜀ(spr\u25CD A_0, int A_1)
	{
		int num = 13;
		int num3;
		int num4;
		sprᠥ sprᠥ;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
		{
			IL_010C:
			int num2;
			if (num2 >= num3)
			{
				num4 = 4;
			}
			else
			{
				sprᠥ.ᜁ[num2] = spr\u1D3E.ᜀ(A_0, A_1, sprᠥ.ᜀ);
				num2++;
				num4 = 1;
			}
			break;
		}
		default:
			if (false)
			{
			}
			goto IL_004D;
		}
		for (;;)
		{
			IL_0027:
			switch (num4)
			{
			case 0:
			{
				if (sprᠥ.ᜀ < spr\u1D3E.ᜀ(A_1))
				{
					num4 = 2;
					continue;
				}
				sprᠥ.ᜁ = new spr\u1D3E[num3];
				int num2 = 0;
				num4 = 6;
				continue;
			}
			case 1:
				goto IL_0101;
			case 2:
				goto IL_00FF;
			case 3:
				num4 = 0;
				continue;
			case 4:
				return sprᠥ;
			case 5:
				if (num3 >= 0)
				{
					num4 = 3;
					continue;
				}
				goto IL_0127;
			case 6:
				goto IL_0101;
			case 7:
				goto IL_010C;
			}
			goto IL_004D;
			IL_0101:
			num4 = 7;
		}
		IL_00FF:
		IL_0127:
		throw new InvalidOperationException(PdfNamedAction.b("\ude8a\ue38cﲎ\ue490\ue392\ue594\uf896\ueb98\uef9a\uf89cﮞ膠쮢솤쪦톨讪\ud9ac캮펰\udfb2킴鞶\udfb8풺쾼튾ꃀ럂\uebc4", num));
		IL_004D:
		sprᠥ = new sprᠥ();
		sprᠥ.ᜂ = A_1;
		sprᠥ.ᜃ = A_0.ᜆ();
		num3 = (int)A_0.ᜅ();
		sprᠥ.ᜀ = A_0.ᜁ();
		if (true)
		{
		}
		num4 = 5;
		goto IL_0027;
	}

	// Token: 0x06004ED5 RID: 20181 RVA: 0x003FA108 File Offset: 0x003F9108
	internal override void ᜀ(spr\u24E2 A_0)
	{
		for (;;)
		{
			A_0.ᜁ((int)this.ᜃ);
			A_0.ᜃ(this.ᜁ.Length);
			A_0.ᜂ(this.ᜀ);
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					goto IL_005C;
				case 1:
					return;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						goto IL_005C;
					}
					break;
				case 3:
					if (num >= this.ᜁ.Length)
					{
						num2 = 1;
						continue;
					}
					this.ᜁ[num].ᜀ(A_0, this.ᜀ);
					num++;
					num2 = 2;
					continue;
				}
				break;
				IL_005C:
				num2 = 3;
			}
		}
	}

	// Token: 0x06004ED6 RID: 20182 RVA: 0x003FA1D0 File Offset: 0x003F91D0
	internal void ᜀ()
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
		this.ᜀ = spr\u1CC6.ᜀ((long)spr\u1D3E.ᜀ(this.ᜂ), 4);
	}

	// Token: 0x04003940 RID: 14656
	internal new int ᜀ;

	// Token: 0x04003941 RID: 14657
	internal spr\u1D3E[] ᜁ;

	// Token: 0x04003942 RID: 14658
	internal int ᜂ;

	// Token: 0x04003943 RID: 14659
	internal new ushort ᜃ;
}
