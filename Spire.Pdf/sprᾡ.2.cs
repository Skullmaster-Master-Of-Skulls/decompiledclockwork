using System;
using System.Collections;
using System.Drawing;
using Spire.Pdf.General.Paper.Word.Doc.Structures;

// Token: 0x02000764 RID: 1892
internal class sprᾡ
{
	// Token: 0x0600393C RID: 14652 RVA: 0x002E8064 File Offset: 0x002E7064
	public void ᜀ(spr\u23BF A_0, spr\u18AF A_1)
	{
		switch (0)
		{
		default:
		{
			sprᱫ sprᱫ;
			for (;;)
			{
				A_1.ᜁ().ᜁ().ᜀ(A_0.ᜀ());
				sprᱫ = new sprᱫ();
				int num = 14;
				for (;;)
				{
					short num2;
					switch (num)
					{
					case 0:
						goto IL_0439;
					case 1:
						goto IL_0693;
					case 2:
						sprᱫ.ᜁ().Add(spr\u23AA.ᜀ(SprmEnum.sprmCFBold, new byte[] { 129 }));
						num = 0;
						continue;
					case 3:
						goto IL_05BE;
					case 4:
						if ((A_0.ᜄ().ᜂ() & FontStyle.Bold) != FontStyle.Regular)
						{
							num = 9;
							continue;
						}
						goto IL_027D;
					case 5:
						sprᱫ.ᜁ().Add(spr\u23AA.ᜀ(SprmEnum.sprmCKul, new byte[] { 1 }));
						num = 31;
						continue;
					case 6:
						sprᱫ.ᜁ().Add(spr\u23AA.ᜀ(SprmEnum.sprmCFBiDi, new byte[] { 1 }));
						sprᱫ.ᜁ().Add(spr\u23AA.ᜀ(SprmEnum.sprmCRgFtc2, num2));
						sprᱫ.ᜁ().Add(spr\u23AA.ᜀ(SprmEnum.sprmCFtcBi, num2));
						num = 11;
						continue;
					case 7:
						sprᱫ.ᜁ().Add(spr\u23AA.ᜀ(SprmEnum.sprmCFStrike, new byte[] { 129 }));
						num = 3;
						continue;
					case 8:
						if ((A_0.ᜄ().ᜂ() & FontStyle.Italic) != FontStyle.Regular)
						{
							num = 21;
							continue;
						}
						goto IL_0303;
					case 9:
						sprᱫ.ᜁ().Add(spr\u23AA.ᜀ(SprmEnum.sprmCFBold, new byte[] { 129 }));
						if (true)
						{
						}
						num = 29;
						continue;
					case 10:
						goto IL_0332;
					case 11:
						goto IL_01B9;
					case 12:
						if ((A_0.ᜄ().ᜂ() & FontStyle.Strikeout) != FontStyle.Regular)
						{
							num = 7;
							continue;
						}
						goto IL_05BE;
					case 13:
						num = 4;
						continue;
					case 14:
						if (A_0.ᜆ())
						{
							num = 25;
							continue;
						}
						num = 27;
						continue;
					case 15:
						num2 = A_1.ᜁ().ᜂ().ᜀ(A_0.ᜄ());
						num = 30;
						continue;
					case 16:
						sprᱫ.ᜁ().Add(spr\u23AA.ᜀ(SprmEnum.sprmCHps, (short)((A_0.ᜄ() != null) ? (A_0.ᜄ().ᜐ() * 2f) : (A_0.ᜃ().ᜂ() * 2f))));
						num = 23;
						continue;
					case 17:
						goto IL_0303;
					case 18:
						if (A_0.ᜂ())
						{
							num = 6;
							continue;
						}
						goto IL_01B9;
					case 19:
						if (A_0.ᜃ().ᜁ())
						{
							num = 2;
							continue;
						}
						goto IL_0439;
					case 20:
						goto IL_05ED;
					case 21:
						sprᱫ.ᜁ().Add(spr\u23AA.ᜀ(SprmEnum.sprmCFItalic, new byte[] { 129 }));
						num = 17;
						continue;
					case 22:
						if (A_0.ᜃ().ᜀ())
						{
							num = 10;
							continue;
						}
						goto IL_05ED;
					case 23:
						if (A_0.ᜄ() != null)
						{
							num = 13;
							continue;
						}
						num = 19;
						continue;
					case 24:
						goto IL_0466;
					case 25:
						sprᱫ.ᜁ().Add(spr\u23AA.ᜀ(SprmEnum.sprmCRsidProp, new byte[] { 32, 75, 221, 0 }));
						sprᱫ.ᜁ().Add(spr\u23AA.ᜀ(SprmEnum.sprmCRsidText, new byte[] { 32, 75, 221, 0 }));
						sprᱫ.ᜁ().Add(spr\u23AA.ᜀ(SprmEnum.sprmCFSpec, new byte[] { 1 }));
						sprᱫ.ᜁ().Add(spr\u23AA.ᜀ(SprmEnum.sprmCFNoProof, new byte[] { 1 }));
						num = 28;
						continue;
					case 26:
						if ((A_0.ᜄ().ᜂ() & FontStyle.Underline) != FontStyle.Regular)
						{
							num = 5;
							continue;
						}
						goto IL_05ED;
					case 27:
						if (A_0.ᜄ() != null)
						{
							num = 15;
							continue;
						}
						num2 = A_1.ᜁ().ᜂ().ᜀ(A_0.ᜃ().ᜃ(), A_0.ᜀ());
						num = 24;
						continue;
					case 28:
						goto IL_0591;
					case 29:
						goto IL_027D;
					case 30:
						goto IL_0466;
					case 31:
						goto IL_05ED;
					}
					break;
					IL_01B9:
					num = 16;
					continue;
					IL_027D:
					num = 8;
					continue;
					IL_0303:
					num = 12;
					continue;
					IL_0332:
					sprᱫ.ᜁ().Add(spr\u23AA.ᜀ(SprmEnum.sprmCFItalic, new byte[] { 129 }));
					num = 20;
					continue;
					IL_05ED:
					sprᱫ.ᜁ().Add(spr\u23AA.ᜀ(SprmEnum.sprmCIco, new byte[] { 6 }));
					ArrayList arrayList = sprᱫ.ᜁ();
					SprmEnum sprmEnum = SprmEnum.sprmCCv;
					byte[] array = new byte[4];
					array[0] = A_0.ᜁ().R;
					array[1] = A_0.ᜁ().G;
					array[2] = A_0.ᜁ().B;
					arrayList.Add(spr\u23AA.ᜀ(sprmEnum, array));
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0332;
					default:
						if (false)
						{
						}
						num = 1;
						continue;
					}
					IL_0439:
					num = 22;
					continue;
					IL_0466:
					sprᱫ.ᜁ().Add(spr\u23AA.ᜀ(SprmEnum.sprmCRgFtc0, num2));
					sprᱫ.ᜁ().Add(spr\u23AA.ᜀ(SprmEnum.sprmCRsidProp, new byte[] { 32, 75, 221, 0 }));
					sprᱫ.ᜁ().Add(spr\u23AA.ᜀ(SprmEnum.sprmCRsidText, new byte[] { 32, 75, 221, 0 }));
					num = 18;
					continue;
					IL_05BE:
					num = 26;
				}
			}
			IL_0591:
			IL_0693:
			sprᱫ.ᜀ();
			A_1.ᜁ().ᜂ().ᜀ(sprᱫ, A_1.ᜁ().ᜁ().ᜂ());
			return;
		}
		}
	}
}
