using System;
using System.Text.RegularExpressions;
using Spire.Pdf.Actions;

// Token: 0x020004C4 RID: 1220
internal class sprឞ : spr\u1DB6
{
	// Token: 0x060020C0 RID: 8384 RVA: 0x00198310 File Offset: 0x00197310
	public spr\u22C4 ᜀ(spr\u2392 A_0)
	{
		int num = 4;
		spr\u22C4 spr_u22C;
		for (;;)
		{
			spr_u22C = null;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0133;
			default:
			{
				if (false)
				{
				}
				int num2 = 8;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 5;
						continue;
					case 1:
						if (true)
						{
						}
						spr_u22C = new spr\u2435((sprᜠ)A_0);
						num2 = 4;
						continue;
					case 2:
						goto IL_00BB;
					case 3:
						goto IL_0133;
					case 4:
						goto IL_0110;
					case 5:
						if (A_0 is spr\u2390)
						{
							num2 = 7;
							continue;
						}
						spr_u22C = new spr\u17FB((spr\u24B9)A_0);
						num2 = 2;
						continue;
					case 6:
						if (A_0.ᜂ() == spr\u25A2.ᜀ())
						{
							num2 = 9;
							continue;
						}
						goto IL_00E5;
					case 7:
						goto IL_016A;
					case 8:
						if (A_0.ᜂ() == spr\u25A2.ᜁ())
						{
							num2 = 1;
							continue;
						}
						num2 = 10;
						continue;
					case 9:
						spr_u22C = new spr\u1AAA((spr\u25F9)A_0);
						num2 = 3;
						continue;
					case 10:
						if (A_0.ᜂ() == spr\u25A2.ᜂ())
						{
							num2 = 0;
							continue;
						}
						num2 = 6;
						continue;
					}
					break;
				}
				break;
			}
			}
		}
		IL_00BB:
		return spr_u22C;
		IL_00E5:
		throw new NotSupportedException(PdfNamedAction.b("쒁\ueb83\ue885ﲇꪉ\uf88b\uf78d\ue08f\uf791뒓\uf595聯\uf499벛\uf09d쾟횡蒣향\udda7\udaa9\udcab솭슯욱톳튵隷", num));
		IL_0110:
		IL_0133:
		return spr_u22C;
		IL_016A:
		throw new sprẂ(PdfNamedAction.b("쒁\ueb83\ue885ﲇꪉ\uf88b\uf78d\ue08f\uf791뒓\uf595聯\uf499벛\uf09d쾟횡蒣향\udda7\udaa9\udcab솭슯욱톳튵隷", num));
	}

	// Token: 0x060020C1 RID: 8385 RVA: 0x0019848C File Offset: 0x0019748C
	public void ᜀ(string A_0, out string A_1, out string A_2)
	{
		int num = 11;
		for (;;)
		{
			IL_004B:
			A_1 = A_0;
			A_2 = string.Empty;
			Match match = sprឞ.ᜀ.Match(A_1);
			int num2 = 2;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						A_1 = match.Groups[PdfNamedAction.b("\uef88\ue48a\ue38cﮎ\udf90\uf292\uf894\uf296", num)].Value;
						A_2 = match.Groups[PdfNamedAction.b("愈ﺊ\uef8cﲎ\uf490\ue792솔\uf696ﺘ", num)].Value;
						goto IL_00BC;
					case 1:
						return;
					case 2:
						if (match.Success)
						{
							num2 = 0;
							continue;
						}
						return;
					}
					goto IL_004B;
				}
				IL_00BC:
				num2 = 1;
			}
		}
	}

	// Token: 0x060020C3 RID: 8387 RVA: 0x00198578 File Offset: 0x00197578
	// Note: this type is marked as 'beforefieldinit'.
	static sprឞ()
	{
		int num = 14;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		sprឞ.ᜀ = new Regex(PdfNamedAction.b("ꒋ농겏\ue191\ue193\uf495\ueb97ﾙ\ue89b쪝솟얡骣ﶥ\ue9a7螩\uf6ab\uf3ad쮯蒱즳龵\ue4b7醹钻膽ﲿ꓁ꯃ\ua8c5볇蓉귋ꏍ뗏\uecd1䀘ﳕ\uf1d7", num));
	}

	// Token: 0x04001CA4 RID: 7332
	private static Regex ᜀ;
}
