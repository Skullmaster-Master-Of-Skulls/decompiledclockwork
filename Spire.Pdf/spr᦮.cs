using System;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x020008D8 RID: 2264
internal abstract class spr\u19AE
{
	// Token: 0x060045E2 RID: 17890 RVA: 0x0037D744 File Offset: 0x0037C744
	public static spr\u19AE ᜀ(spr\u2392 A_0, Stream A_1)
	{
		int num = 4;
		spr\u19AE spr_u19AE;
		for (;;)
		{
			spr_u19AE = null;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_0 is spr\u2435)
					{
						num2 = 4;
						continue;
					}
					num2 = 11;
					continue;
				case 1:
					if (A_0 is spr\u24B9)
					{
						num2 = 5;
						continue;
					}
					num2 = 2;
					continue;
				case 2:
					if (A_0 is spr\u25F9)
					{
						if (true)
						{
						}
						num2 = 8;
						continue;
					}
					goto IL_00BF;
				case 3:
					goto IL_009A;
				case 4:
					spr_u19AE = new spr\u229D();
					num2 = 10;
					continue;
				case 5:
					spr_u19AE = new spr\u1D36();
					num2 = 3;
					continue;
				case 6:
					goto IL_0113;
				case 7:
					goto IL_014C;
				case 8:
					spr_u19AE = new sprὮ();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00BF;
					default:
						if (false)
						{
						}
						num2 = 6;
						continue;
					}
					break;
				case 9:
					spr_u19AE = new spr\u1AB0();
					num2 = 7;
					continue;
				case 10:
					goto IL_00E4;
				case 11:
					if (A_0 is sprᜠ)
					{
						num2 = 9;
						continue;
					}
					num2 = 1;
					continue;
				}
				break;
			}
		}
		IL_009A:
		goto IL_014E;
		IL_00BF:
		throw new sprẂ(PdfNamedAction.b("쒁\ue583\uef85\ue487ꪉ\uf88b\ue18d낏\ue191\uf593\ue095ﶗ뒙벛춝솟풡춣좥쾧誩쎫좭邯삱톳잵춷\udfb9쾻쪽ꖿꛁ\ue4c3ꃅꟇ\ua4c9룋\ueecd\ua4cfꯑꓓ돕\uf8d7동꿛ﻝ軟跡郣웥鯧鿩鳫黭鿯胱胳鏵鳷퓹", num));
		IL_00E4:
		IL_0113:
		IL_014C:
		IL_014E:
		spr_u19AE.ᜀ = A_0;
		spr_u19AE.ᜁ = A_1;
		return spr_u19AE;
	}

	// Token: 0x060045E3 RID: 17891
	public abstract void ᜀ();

	// Token: 0x0400327D RID: 12925
	protected spr\u2392 ᜀ;

	// Token: 0x0400327E RID: 12926
	protected Stream ᜁ;
}
