using System;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Tiff.Enums;
using Spire.Pdf.General.Render.Decode.Tiff.Internal;

// Token: 0x020007BC RID: 1980
internal class spr\u1F8C : spr\u1C31
{
	// Token: 0x06003CDC RID: 15580 RVA: 0x0031E09C File Offset: 0x0031D09C
	public override bool ᜀ(sprὋ A_0, TiffTag A_1, sprᨌ[] A_2)
	{
		int num;
		spr\u21FD spr_u21FD;
		spr\u1C31 spr_u1C;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0052:
			if (A_1 == TiffTag.PREDICTOR)
			{
				num = 3;
			}
			else
			{
				spr_u1C = spr_u21FD.ᜏ();
				num = 0;
			}
			break;
		default:
			if (false)
			{
			}
			goto IL_0034;
		}
		for (;;)
		{
			IL_001E:
			switch (num)
			{
			case 0:
				if (spr_u1C != null)
				{
					num = 2;
					continue;
				}
				goto IL_00BE;
			case 1:
				goto IL_0052;
			case 2:
				goto IL_0092;
			case 3:
				goto IL_006C;
			}
			goto IL_0034;
		}
		IL_006C:
		spr_u21FD.ᜀ((Predictor)A_2[0].ᜂ());
		A_0.ᜐ(66);
		A_0.ᜡ |= TiffFlags.DIRTYDIRECT;
		return true;
		IL_0092:
		return spr_u1C.ᜀ(A_0, A_1, A_2);
		IL_00BE:
		return base.ᜀ(A_0, A_1, A_2);
		IL_0034:
		if (true)
		{
		}
		spr_u21FD = A_0.ᜨ as spr\u21FD;
		num = 1;
		goto IL_001E;
	}

	// Token: 0x06003CDD RID: 15581 RVA: 0x0031E170 File Offset: 0x0031D170
	public override sprᨌ[] ᜀ(sprὋ A_0, TiffTag A_1)
	{
		spr\u21FD spr_u21FD;
		spr\u1C31 spr_u1C;
		for (;;)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					spr_u21FD = A_0.ᜨ as spr\u21FD;
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0061;
						case 1:
							if (true)
							{
							}
							if (A_1 == TiffTag.PREDICTOR)
							{
								num = 0;
								continue;
							}
							spr_u1C = spr_u21FD.ᜏ();
							num = 3;
							continue;
						case 2:
							goto IL_00A7;
						case 3:
							if (spr_u1C != null)
							{
								num = 2;
								continue;
							}
							goto IL_00C9;
						}
						break;
					}
				}
				IL_0061:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0077;
				}
				break;
			}
		}
		IL_0077:
		if (false)
		{
		}
		sprᨌ[] array = new sprᨌ[1];
		array[0].ᜀ(spr_u21FD.ᜐ());
		return array;
		IL_00A7:
		return spr_u1C.ᜀ(A_0, A_1);
		IL_00C9:
		return base.ᜀ(A_0, A_1);
	}

	// Token: 0x06003CDE RID: 15582 RVA: 0x0031E250 File Offset: 0x0031D250
	public override void ᜀ(sprὋ A_0, Stream A_1, TiffPrintFlags A_2)
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			spr\u1C31 spr_u1C;
			for (;;)
			{
				spr\u21FD spr_u21FD = A_0.ᜨ as spr\u21FD;
				int num2 = 0;
				for (;;)
				{
					Predictor predictor;
					switch (num2)
					{
					case 0:
						if (A_0.\u1712(66))
						{
							num2 = 5;
							continue;
						}
						goto IL_016C;
					case 1:
						goto IL_0098;
					case 2:
						goto IL_018E;
					case 3:
						goto IL_016C;
					case 4:
						goto IL_0098;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
						{
							if (false)
							{
							}
							sprὋ.ᜀ(A_1, PdfNamedAction.b("ꮊ권\udf8e\ue390\uf692\uf194ﺖ滛\uef9a\uf29c\ued9e鮠莢", num), new object[0]);
							predictor = spr_u21FD.ᜐ();
							Predictor predictor2 = predictor;
							num2 = 8;
							continue;
						}
						}
						break;
					case 6:
						num2 = 7;
						continue;
					case 7:
						goto IL_0098;
					case 8:
					{
						Predictor predictor2;
						switch (predictor2)
						{
						case Predictor.NONE:
							sprὋ.ᜀ(A_1, PdfNamedAction.b("\ue58a\ue28c\ue18e\uf490뎒", num), new object[0]);
							num2 = 9;
							continue;
						case Predictor.HORIZONTAL:
							if (true)
							{
							}
							sprὋ.ᜀ(A_1, PdfNamedAction.b("\ue38a\ue28cﶎ\uf890\ue992杖練\ued98漢\uf19c뾞얠쪢쎤솦첨\ud9aa좬솮튰\udab2\udbb4킶馸", num), new object[0]);
							num2 = 1;
							continue;
						case Predictor.FLOATINGPOINT:
							sprὋ.ᜀ(A_1, PdfNamedAction.b("\ued8a\ue18c\ue08e\uf090\ue792ﲔ練ﺘ뮚\ued9c\uf09e좠춢톤螦\ud9a8\ud9aa좬쮮\ud8b0킲솴\ud8b6쮸鮺", num), new object[0]);
							num2 = 4;
							continue;
						default:
							num2 = 6;
							continue;
						}
						break;
					}
					case 9:
						goto IL_0098;
					case 10:
						if (spr_u1C != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_01F8;
					}
					break;
					IL_0098:
					sprὋ.ᜀ(A_1, PdfNamedAction.b("\uf08a붌\uf28e놐뮒ꖔ\uef96\ue298ꪚꞜ\ue79e\udca0誢ꢤ궦", num), new object[] { predictor, predictor });
					num2 = 3;
					continue;
					IL_016C:
					spr_u1C = spr_u21FD.ᜏ();
					num2 = 10;
				}
			}
			IL_018E:
			spr_u1C.ᜀ(A_0, A_1, A_2);
			return;
			IL_01F8:
			base.ᜀ(A_0, A_1, A_2);
			return;
		}
		}
	}
}
