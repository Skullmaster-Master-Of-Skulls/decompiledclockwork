using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode
{
	// Token: 0x0200002F RID: 47
	public class CCITTFaxDecode
	{
		// Token: 0x0600019A RID: 410 RVA: 0x00065CA4 File Offset: 0x00064CA4
		internal static byte[] ᜀ(spr\u23E2 A_0, byte[] A_1, spr\u23E2 A_2)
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
			return CCITTFaxDecode.ᜀ(A_0, A_1);
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00065CE8 File Offset: 0x00064CE8
		internal static byte[] ᜀ(spr\u23E2 A_0, byte[] A_1)
		{
			int num = 2;
			switch (0)
			{
			default:
			{
				byte[] array;
				for (;;)
				{
					int num2 = 1728;
					spr\u23E2 spr_u23E = spr\u1AFE.ᜁ(A_0, PdfNamedAction.b("흿\ueb81\ue083\uf285\ue087", num));
					int num3 = 15;
					for (;;)
					{
						int num4;
						int num5;
						spr\u23E2 spr_u23E2;
						CCITTFaxDecoder ccittfaxDecoder;
						int num7;
						switch (num3)
						{
						case 0:
							goto IL_02B4;
						case 1:
						{
							spr\u1736 spr_u;
							num4 = (spr_u.ᜅ() as spr\u22BC).ᜀ();
							num3 = 27;
							continue;
						}
						case 2:
							if (!CCITTFaxDecode.ᜀ(A_0, PdfNamedAction.b("쉿\uee81\ue583\ue585\ue387쎉ﾋ뾍", num), false))
							{
								num3 = 12;
								continue;
							}
							return array;
						case 3:
							goto IL_0103;
						case 4:
							goto IL_01C9;
						case 5:
							goto IL_02FE;
						case 6:
							goto IL_0456;
						case 7:
							goto IL_02FE;
						case 8:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0332;
							default:
								if (false)
								{
								}
								if (num5 < 0)
								{
									num3 = 23;
									continue;
								}
								goto IL_01C9;
							}
							break;
						case 9:
							spr_u23E = spr\u1AFE.ᜁ(A_0, PdfNamedAction.b("흿", num));
							num3 = 6;
							continue;
						case 10:
						{
							spr\u1736 spr_u;
							if (spr\u1736.ᜀ(spr_u, null))
							{
								num3 = 1;
								continue;
							}
							num4 = (spr_u23E2 as spr\u22BC).ᜀ();
							num3 = 3;
							continue;
						}
						case 11:
							goto IL_0332;
						case 12:
						{
							int num6 = 0;
							num3 = 5;
							continue;
						}
						case 13:
							goto IL_01C9;
						case 14:
							goto IL_0326;
						case 15:
							if (spr_u23E == null)
							{
								num3 = 9;
								continue;
							}
							goto IL_0456;
						case 16:
							goto IL_02B4;
						case 17:
							if (num5 == 0)
							{
								num3 = 29;
								continue;
							}
							num3 = 20;
							continue;
						case 18:
						{
							spr\u1736 spr_u = spr_u23E2 as spr\u1736;
							num3 = 10;
							continue;
						}
						case 19:
							if (spr_u23E != null)
							{
								num3 = 22;
								continue;
							}
							goto IL_02B4;
						case 20:
							if (num5 > 0)
							{
								num3 = 30;
								continue;
							}
							num3 = 8;
							continue;
						case 21:
							goto IL_01C9;
						case 22:
						{
							spr\u1736 spr_u2 = spr_u23E as spr\u1736;
							num3 = 31;
							continue;
						}
						case 23:
							ccittfaxDecoder.DecodeT6(array, A_1, 0, num7);
							num3 = 4;
							continue;
						case 24:
							spr_u23E2 = spr\u1AFE.ᜁ(A_0, PdfNamedAction.b("졿", num));
							num3 = 14;
							continue;
						case 25:
						{
							int num6;
							if (num6 >= array.Length)
							{
								num3 = 28;
								continue;
							}
							array[num6] = ~array[num6];
							num6++;
							num3 = 7;
							continue;
						}
						case 26:
							if (spr_u23E2 == null)
							{
								num3 = 24;
								continue;
							}
							goto IL_0326;
						case 27:
							goto IL_0103;
						case 28:
							return array;
						case 29:
							ccittfaxDecoder.DecodeT41D(array, A_1, 0, num7);
							num3 = 21;
							continue;
						case 30:
							ccittfaxDecoder.DecodeT42D(array, A_1, 0, num7);
							num3 = 13;
							continue;
						case 31:
						{
							spr\u1736 spr_u2;
							if (spr\u1736.ᜀ(spr_u2, null))
							{
								num3 = 32;
								continue;
							}
							num2 = (spr_u23E as spr\u22BC).ᜀ();
							num3 = 16;
							continue;
						}
						case 32:
						{
							if (true)
							{
							}
							spr\u1736 spr_u2;
							num2 = (spr_u2.ᜅ() as spr\u22BC).ᜀ();
							num3 = 0;
							continue;
						}
						}
						break;
						IL_0103:
						int num8 = CCITTFaxDecode.ᜀ(A_0, PdfNamedAction.b("썿\ued81\ue883\uf385\ue587\ue489ﾋ", num), num2);
						num7 = CCITTFaxDecode.ᜀ(A_0, PdfNamedAction.b("퉿\ued81\uf383\uf585", num), num4);
						num5 = CCITTFaxDecode.ᜀ(A_0, PdfNamedAction.b("쭿", num), 0);
						int num9 = num7 * (num8 + 7 >> 3);
						array = new byte[num9];
						bool flag = CCITTFaxDecode.ᜀ(A_0, PdfNamedAction.b("앿\uec81\ue783\ue985\uec87\uef89\ue88b첍\ue98f\ue691\uf193힕\uf497\uf399ﮛ\uf09d", num), false);
						ccittfaxDecoder = new CCITTFaxDecoder(1, num8, num7);
						ccittfaxDecoder.HasAlign = flag;
						num3 = 17;
						continue;
						IL_0332:
						if (spr_u23E2 != null)
						{
							num3 = 18;
							continue;
						}
						goto IL_0103;
						IL_01C9:
						num3 = 2;
						continue;
						IL_02B4:
						num4 = 0;
						spr_u23E2 = spr\u1AFE.ᜁ(A_0, PdfNamedAction.b("졿\ue781\ued83\ue185\ue087ﺉ", num));
						num3 = 26;
						continue;
						IL_02FE:
						num3 = 25;
						continue;
						IL_0326:
						num3 = 11;
						continue;
						IL_0456:
						num3 = 19;
					}
				}
				return array;
			}
			}
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00066190 File Offset: 0x00065190
		internal static int ᜀ(spr\u23E2 A_0, string A_1, int A_2)
		{
			int num = 18;
			spr\u23E2 spr_u23E2;
			for (;;)
			{
				spr\u23E2 spr_u23E = spr\u1AFE.ᜁ(A_0, PdfNamedAction.b("풏\uf791\uf793秊ﲗﾙ첛ﾝ튟쾡힣", num));
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (spr_u23E == null)
						{
							num2 = 1;
							continue;
						}
						spr_u23E2 = spr\u1AFE.ᜁ(spr_u23E, A_1);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return A_2;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					case 1:
						return A_2;
					case 2:
						return A_2;
					case 3:
						if (spr_u23E2 == null)
						{
							if (true)
							{
							}
							num2 = 2;
							continue;
						}
						goto IL_009D;
					}
					break;
				}
			}
			return A_2;
			IL_009D:
			return (spr_u23E2 as spr\u22BC).ᜀ();
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00066248 File Offset: 0x00065248
		internal static bool ᜀ(spr\u23E2 A_0, string A_1, bool A_2)
		{
			int num = 15;
			spr\u23E2 spr_u23E2;
			for (;;)
			{
				spr\u23E2 spr_u23E = spr\u1AFE.ᜁ(A_0, PdfNamedAction.b("즌\uea8e\uf290ﲒ\uf194\uf296즘漢\uef9c\uf29e튠", num));
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (spr_u23E2 == null)
						{
							num2 = 1;
							continue;
						}
						goto IL_009D;
					case 1:
						goto IL_0091;
					case 2:
						if (spr_u23E == null)
						{
							num2 = 3;
							continue;
						}
						spr_u23E2 = spr\u1AFE.ᜁ(spr_u23E, A_1);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return A_2;
						default:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					case 3:
						return A_2;
					}
					break;
				}
			}
			return A_2;
			IL_0091:
			if (true)
			{
			}
			return A_2;
			IL_009D:
			return (spr_u23E2 as spr\u1DD5).ᜃ();
		}
	}
}
