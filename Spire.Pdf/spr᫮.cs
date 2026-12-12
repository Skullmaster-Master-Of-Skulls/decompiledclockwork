using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Tiff.Enums;

// Token: 0x02000B04 RID: 2820
internal class spr\u1AEE : spr\u1C31
{
	// Token: 0x0600584C RID: 22604 RVA: 0x0046B040 File Offset: 0x0046A040
	public override bool ᜀ(sprὋ A_0, TiffTag A_1, sprᨌ[] A_2)
	{
		int num = 9;
		spr\u1FB5 spr_u1FB;
		for (;;)
		{
			spr_u1FB = A_0.ᜨ as spr\u1FB5;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_1 == TiffTag.ZIPQUALITY)
					{
						if (true)
						{
						}
						num2 = 5;
						continue;
					}
					goto IL_012D;
				case 1:
					if (spr_u1FB.ᜂ.ᜁ(spr_u1FB.ᜃ, 0) != 0)
					{
						num2 = 4;
						continue;
					}
					return true;
				case 2:
					num2 = 1;
					continue;
				case 3:
					if ((spr_u1FB.ᜄ & 2) == 0)
					{
						return true;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00DB;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				case 4:
					goto IL_00D9;
				case 5:
					goto IL_00DB;
				}
				break;
				IL_00DB:
				spr_u1FB.ᜃ = A_2[0].ᜋ();
				num2 = 3;
			}
		}
		IL_00D9:
		sprὋ.ᜁ(A_0, A_0.ᜮ, PdfNamedAction.b("\udd86삈\udb8a\udb8c\udc8e\uf490\ue792펔ﺖﲘ\uf79a列", num), PdfNamedAction.b("ﲆ릈\uf68a람꾎\ueb90ﾒﲔ\uf596릘ﺚ\uef9c\ued9e캠톢龤螦튨鮪킬", num), new object[]
		{
			A_0.ᜟ,
			spr_u1FB.ᜂ.\u1719
		});
		return false;
		IL_012D:
		return base.ᜀ(A_0, A_1, A_2);
	}

	// Token: 0x0600584D RID: 22605 RVA: 0x0046B184 File Offset: 0x0046A184
	public override sprᨌ[] ᜀ(sprὋ A_0, TiffTag A_1)
	{
		spr\u1FB5 spr_u1FB;
		for (;;)
		{
			spr_u1FB = A_0.ᜨ as spr\u1FB5;
			if (A_1 != TiffTag.ZIPQUALITY)
			{
				goto IL_0066;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_002C;
			}
		}
		IL_002C:
		if (true)
		{
		}
		if (false)
		{
		}
		sprᨌ[] array = new sprᨌ[1];
		array[0].ᜀ(spr_u1FB.ᜃ);
		return array;
		IL_0066:
		return base.ᜀ(A_0, A_1);
	}
}
