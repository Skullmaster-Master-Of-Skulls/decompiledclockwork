using System;
using System.Globalization;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Tiff.Enums;

// Token: 0x0200047B RID: 1147
internal class sprᲕ
{
	// Token: 0x06001DF7 RID: 7671 RVA: 0x001726A0 File Offset: 0x001716A0
	private sprᲕ()
	{
	}

	// Token: 0x06001DF8 RID: 7672 RVA: 0x001726B4 File Offset: 0x001716B4
	public static sprᲕ ᜀ(sprὋ A_0, bool A_1, out string A_2)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			sprᲕ sprᲕ;
			InkSet inkSet;
			PlanarConfig planarConfig;
			int num6;
			for (;;)
			{
				A_2 = null;
				sprᲕ = new sprᲕ();
				sprᲕ.\u171B = 0;
				sprᲕ.\u171C = 0;
				sprᲕ.ᜏ = null;
				sprᲕ.ᜐ = null;
				sprᲕ.ᜑ = null;
				sprᲕ.ᜍ = Orientation.BOTLEFT;
				sprᲕ.ᜄ = A_0;
				sprᲕ.ᜅ = A_1;
				sprᨌ[] array = A_0.ᜄ(TiffTag.BITSPERSAMPLE);
				sprᲕ.ᜊ = array[0].ᜄ();
				short num2 = sprᲕ.ᜊ;
				int num3 = 70;
				for (;;)
				{
					Photometric photometric;
					byte[] array5;
					short num5;
					Compression compression2;
					switch (num3)
					{
					case 0:
						if (array == null)
						{
							num3 = 75;
							continue;
						}
						sprᲕ.ᜎ = (Photometric)array[0].ᜋ();
						num3 = 9;
						continue;
					case 1:
						num3 = 66;
						continue;
					case 2:
						num3 = 49;
						continue;
					case 3:
						goto IL_09AF;
					case 4:
						if (!sprᲕ.ᜈ())
						{
							num3 = 34;
							continue;
						}
						return sprᲕ;
					case 5:
					{
						Compression compression;
						if (compression == Compression.JPEG)
						{
							num3 = 63;
							continue;
						}
						goto IL_0A24;
					}
					case 6:
						goto IL_0734;
					case 7:
						num3 = 67;
						continue;
					case 8:
						switch (photometric)
						{
						case Photometric.MINISWHITE:
						case Photometric.MINISBLACK:
							num3 = 50;
							continue;
						case Photometric.RGB:
							num3 = 25;
							continue;
						case Photometric.PALETTE:
							array = A_0.ᜃ(TiffTag.COLORMAP);
							num3 = 13;
							continue;
						case Photometric.MASK:
						case (Photometric)7:
							goto IL_08E0;
						case Photometric.SEPARATED:
							array = A_0.ᜄ(TiffTag.INKSET);
							inkSet = (InkSet)array[0].ᜂ();
							num3 = 30;
							continue;
						case Photometric.YCBCR:
							num3 = 29;
							continue;
						case Photometric.CIELAB:
							goto IL_0A24;
						default:
							num3 = 62;
							continue;
						}
						break;
					case 9:
						goto IL_09AF;
					case 10:
						if (planarConfig != PlanarConfig.CONTIG)
						{
							num3 = 40;
							continue;
						}
						A_0.ᜀ(TiffTag.SGILOGDATAFMT, new object[] { 3 });
						sprᲕ.ᜎ = Photometric.RGB;
						sprᲕ.ᜊ = 8;
						num3 = 21;
						continue;
					case 11:
						num3 = 81;
						continue;
					case 12:
						num3 = 74;
						continue;
					case 13:
					{
						if (array == null)
						{
							num3 = 22;
							continue;
						}
						if (true)
						{
						}
						short[] array2 = array[0].ᜀ();
						short[] array3 = array[1].ᜀ();
						short[] array4 = array[2].ᜀ();
						int num4 = 1 << (int)sprᲕ.ᜊ;
						sprᲕ.ᜏ = new short[num4];
						sprᲕ.ᜐ = new short[num4];
						sprᲕ.ᜑ = new short[num4];
						Buffer.BlockCopy(array2, 0, sprᲕ.ᜏ, 0, num4 * 2);
						Buffer.BlockCopy(array3, 0, sprᲕ.ᜐ, 0, num4 * 2);
						Buffer.BlockCopy(array4, 0, sprᲕ.ᜑ, 0, num4 * 2);
						num3 = 18;
						continue;
					}
					case 14:
					{
						ExtraSample extraSample;
						switch (extraSample)
						{
						case ExtraSample.UNSPECIFIED:
							num3 = 65;
							continue;
						case ExtraSample.ASSOCALPHA:
						case ExtraSample.UNASSALPHA:
							sprᲕ.ᜇ = (ExtraSample)array5[0];
							num3 = 44;
							continue;
						default:
							num3 = 1;
							continue;
						}
						break;
					}
					case 15:
						if (sprᲕ.ᜋ())
						{
							num3 = 51;
							continue;
						}
						sprᲕ.ᜎ = Photometric.MINISBLACK;
						num3 = 3;
						continue;
					case 16:
						switch (photometric)
						{
						case Photometric.LOGL:
							num3 = 48;
							continue;
						case Photometric.LOGLUV:
							num3 = 42;
							continue;
						default:
							num3 = 11;
							continue;
						}
						break;
					case 17:
						goto IL_070C;
					case 18:
						if (planarConfig == PlanarConfig.CONTIG)
						{
							num3 = 76;
							continue;
						}
						goto IL_0A24;
					case 19:
						sprᲕ.ᜇ = ExtraSample.ASSOCALPHA;
						num5 = 1;
						num3 = 6;
						continue;
					case 20:
						num3 = 57;
						continue;
					case 21:
						goto IL_0A24;
					case 22:
						goto IL_0CF9;
					case 23:
						sprᲕ.ᜎ = Photometric.MINISWHITE;
						num3 = 54;
						continue;
					case 24:
						if (sprᲕ.ᜋ < 4)
						{
							num3 = 59;
							continue;
						}
						goto IL_0A24;
					case 25:
						if (num6 < 3)
						{
							num3 = 33;
							continue;
						}
						goto IL_0A24;
					case 26:
						if (num5 == 0)
						{
							num3 = 12;
							continue;
						}
						goto IL_0734;
					case 27:
						if (sprᲕ.ᜎ == Photometric.RGB)
						{
							num3 = 19;
							continue;
						}
						goto IL_0734;
					case 28:
						if (sprᲕ.ᜋ != 1)
						{
							num3 = 20;
							continue;
						}
						goto IL_0A24;
					case 29:
						if (planarConfig == PlanarConfig.CONTIG)
						{
							num3 = 61;
							continue;
						}
						goto IL_0A24;
					case 30:
						if (inkSet != InkSet.CMYK)
						{
							num3 = 68;
							continue;
						}
						num3 = 24;
						continue;
					case 31:
						sprᲕ.ᜆ = planarConfig != PlanarConfig.SEPARATE || num6 <= 1;
						num3 = 73;
						continue;
					case 32:
						goto IL_0230;
					case 33:
						goto IL_0AEA;
					case 34:
						goto IL_04FC;
					case 35:
						if (num2 != 8)
						{
							num3 = 69;
							continue;
						}
						goto IL_080E;
					case 36:
						num3 = 64;
						continue;
					case 37:
						sprᲕ.ᜇ = ExtraSample.ASSOCALPHA;
						num3 = 46;
						continue;
					case 38:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_070C;
						default:
							goto IL_0C74;
						}
						break;
					case 39:
						goto IL_09AF;
					case 40:
						goto IL_0436;
					case 41:
						if (!sprᲕ.ᜉ())
						{
							num3 = 38;
							continue;
						}
						return sprᲕ;
					case 42:
						if (compression2 != Compression.SGILOG)
						{
							num3 = 7;
							continue;
						}
						goto IL_0416;
					case 43:
						num3 = 55;
						continue;
					case 44:
						goto IL_0C06;
					case 45:
						goto IL_0371;
					case 46:
						goto IL_0C06;
					case 47:
						if (num2 != 16)
						{
							num3 = 45;
							continue;
						}
						goto IL_080E;
					case 48:
						if (compression2 != Compression.SGILOG)
						{
							num3 = 32;
							continue;
						}
						A_0.ᜀ(TiffTag.SGILOGDATAFMT, new object[] { 3 });
						sprᲕ.ᜎ = Photometric.MINISBLACK;
						sprᲕ.ᜊ = 8;
						num3 = 82;
						continue;
					case 49:
						if (sprᲕ.ᜊ < 8)
						{
							num3 = 72;
							continue;
						}
						goto IL_0A24;
					case 50:
						if (planarConfig == PlanarConfig.CONTIG)
						{
							num3 = 36;
							continue;
						}
						goto IL_0A24;
					case 51:
						sprᲕ.ᜎ = Photometric.MINISWHITE;
						num3 = 39;
						continue;
					case 52:
						goto IL_09AF;
					case 53:
						if (array == null)
						{
							num3 = 23;
							continue;
						}
						goto IL_0EAB;
					case 54:
						goto IL_0EAB;
					case 55:
						goto IL_08DB;
					case 56:
					{
						int num7;
						switch (num7)
						{
						case 1:
							num3 = 15;
							continue;
						case 2:
							goto IL_02CC;
						case 3:
							sprᲕ.ᜎ = Photometric.RGB;
							num3 = 52;
							continue;
						default:
							num3 = 43;
							continue;
						}
						break;
					}
					case 57:
						if (sprᲕ.ᜊ < 8)
						{
							num3 = 60;
							continue;
						}
						goto IL_0A24;
					case 58:
						goto IL_0328;
					case 59:
						goto IL_07C5;
					case 60:
						goto IL_08CA;
					case 61:
					{
						Compression compression = compression2;
						num3 = 5;
						continue;
					}
					case 62:
						num3 = 16;
						continue;
					case 63:
						A_0.ᜀ(TiffTag.JPEGCOLORMODE, new object[] { JpegColorMode.RGB });
						sprᲕ.ᜎ = Photometric.RGB;
						num3 = 71;
						continue;
					case 64:
						if (sprᲕ.ᜋ != 1)
						{
							num3 = 2;
							continue;
						}
						goto IL_0A24;
					case 65:
						if (sprᲕ.ᜋ > 3)
						{
							num3 = 37;
							continue;
						}
						goto IL_0C06;
					case 66:
						goto IL_0C06;
					case 67:
						if (compression2 != Compression.SGILOG24)
						{
							num3 = 58;
							continue;
						}
						goto IL_0416;
					case 68:
						goto IL_0E8E;
					case 69:
						num3 = 47;
						continue;
					case 70:
						switch (num2)
						{
						case 1:
						case 2:
						case 4:
							goto IL_080E;
						case 3:
							goto IL_04A4;
						default:
							num3 = 77;
							continue;
						}
						break;
					case 71:
						goto IL_0A24;
					case 72:
						goto IL_094B;
					case 73:
						if (sprᲕ.ᜆ)
						{
							num3 = 17;
							continue;
						}
						num3 = 4;
						continue;
					case 74:
						if (sprᲕ.ᜋ == 4)
						{
							num3 = 79;
							continue;
						}
						goto IL_0734;
					case 75:
					{
						int num7 = num6;
						num3 = 56;
						continue;
					}
					case 76:
						num3 = 28;
						continue;
					case 77:
						num3 = 35;
						continue;
					case 78:
					{
						ExtraSample extraSample = (ExtraSample)array5[0];
						num3 = 14;
						continue;
					}
					case 79:
						num3 = 27;
						continue;
					case 80:
						if (num5 >= 1)
						{
							num3 = 78;
							continue;
						}
						goto IL_0C06;
					case 81:
						goto IL_0651;
					case 82:
						goto IL_0A24;
					}
					break;
					IL_0416:
					num3 = 10;
					continue;
					IL_070C:
					num3 = 41;
					continue;
					IL_0734:
					num6 = (int)(sprᲕ.ᜋ - num5);
					array = A_0.ᜄ(TiffTag.COMPRESSION);
					compression2 = (Compression)array[0].ᜋ();
					array = A_0.ᜄ(TiffTag.PLANARCONFIG);
					planarConfig = (PlanarConfig)array[0].ᜄ();
					array = A_0.ᜃ(TiffTag.PHOTOMETRIC);
					num3 = 0;
					continue;
					IL_080E:
					sprᲕ.ᜇ = ExtraSample.UNSPECIFIED;
					array = A_0.ᜄ(TiffTag.SAMPLESPERPIXEL);
					sprᲕ.ᜋ = array[0].ᜄ();
					array = A_0.ᜄ(TiffTag.EXTRASAMPLES);
					num5 = array[0].ᜄ();
					array5 = array[1].ᜉ();
					num3 = 80;
					continue;
					IL_09AF:
					photometric = sprᲕ.ᜎ;
					num3 = 8;
					continue;
					IL_0A24:
					sprᲕ.\u1715 = null;
					sprᲕ.\u1716 = null;
					sprᲕ.\u1717 = null;
					sprᲕ.\u1718 = null;
					sprᲕ.\u1719 = null;
					array = A_0.ᜃ(TiffTag.IMAGEWIDTH);
					sprᲕ.ᜈ = array[0].ᜋ();
					array = A_0.ᜃ(TiffTag.IMAGELENGTH);
					sprᲕ.ᜉ = array[0].ᜋ();
					array = A_0.ᜄ(TiffTag.ORIENTATION);
					sprᲕ.ᜌ = (Orientation)array[0].ᜂ();
					num3 = 31;
					continue;
					IL_0C06:
					array = A_0.ᜃ(TiffTag.PHOTOMETRIC);
					num3 = 53;
					continue;
					IL_0EAB:
					num3 = 26;
				}
			}
			IL_0230:
			A_2 = string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("\udd8dﾏ\ue091\ue693\uef95뒗몙킛\uf19d잟\ueea1蒣슥즧\udea9춫躭\uddaf잱잳습颷특\uddbb좽ꖿ\ue2c1뿃\uf6c5뗇\uf7c9럋ￍ귏", num), new object[]
			{
				PdfNamedAction.b("춍ﾏﾑ\ue493\ue495ﶗ\ue999\uef9b\uf79d쾟첡", num),
				Compression.SGILOG
			});
			return null;
			IL_02CC:
			A_2 = string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("쎍憐\ue191\ue793ﾕ\uf697ﶙ벛\uf09d얟잡삣쎥첧誩\ud7ab麭춯銱삳ힵ\udfb7", num), new object[] { PdfNamedAction.b("\ude8d\uf88f\ufd91\ue093秊\uf597ﾙ\ue89b\uec9d즟송\ueda3좥\udca7쾩\udeab\udead슯ힱ삳ힵ첷펹펻킽", num) });
			return null;
			IL_0328:
			A_2 = string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("\udd8dﾏ\ue091\ue693\uef95뒗몙킛\uf19d잟\ueea1톣킥袧캩춫\udaad톯銱\ud9b3쎵쮷캹鲻횽ꆿ듁ꇃ\ue6c5돇韛뇋\uf3cdꯏ\ue3d1꧓\uf6d5럗꣙ﳛꗝ틟鿡", num), new object[]
			{
				PdfNamedAction.b("춍ﾏﾑ\ue493\ue495ﶗ\ue999\uef9b\uf79d쾟첡", num),
				Compression.SGILOG,
				Compression.SGILOG24
			});
			return null;
			IL_0371:
			goto IL_04A4;
			IL_0436:
			A_2 = string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("\udd8dﾏ\ue091\ue693\uef95뒗몙ﾛﾝ캟芡쪣즥\udca7誩쒫쾭\udeaf횱\ud8b3펵颷\uf6b9펻\ud9bd貿럁닃\ue6c5ꇇꟉ귋꧍뗏ꇑ\uf4d3ꇕ뇗껙듛ﻝ鯟틡駣\udbe5鏧\udbe9釫", num), new object[]
			{
				PdfNamedAction.b("\ude8dﲏ\uf391望\uf795\uea97蓮\uf39b\uf09d욟쮡쎣펥\udaa7쮩\ud8ab잭\udfaf\udcb1", num),
				planarConfig
			});
			return null;
			IL_04A4:
			A_2 = string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("\udd8dﾏ\ue091\ue693\uef95뒗몙ﾛﾝ캟芡쪣즥\udca7誩쒫쾭\udeaf횱\ud8b3펵颷펹톻\udfbdꞿꟁ럃\ue6c5뿇ꏉ룋ꛍ\uf0cf꧑\ue4d3ꯕ\uf5d7룙뗛ꫝ샟釡藣该飧蛩觫鷭", num), new object[] { sprᲕ.ᜊ });
			return null;
			IL_04FC:
			A_2 = PdfNamedAction.b("\udd8dﾏ\ue091\ue693\uef95뒗몙ﾛﾝ캟芡쪣즥\udca7誩쒫쾭\udeaf횱\ud8b3펵颷펹톻\udfbdꞿꟁ", num);
			return null;
			IL_0651:
			goto IL_08E0;
			IL_07C5:
			A_2 = string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("\udd8dﾏ\ue091\ue693\uef95뒗몙ﾛﾝ캟芡쪣즥\udca7誩쒫쾭\udeaf횱\ud8b3펵颷즹\ud9bb캽ꆿ냁ꗃ닅귇껉\ueccbꟍ뷏돑돓돕\uf8d7귙뗛ꫝ裟싡鿣훥闧ퟩ韫\udfed路", num), new object[]
			{
				PdfNamedAction.b("\udd8d\uf18fﾑ\ue493歹ﶗ\ue999뎛\uee9d즟\udaa1솣쪥", num),
				sprᲕ.ᜋ
			});
			return null;
			IL_08CA:
			A_2 = string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("\udd8dﾏ\ue091\ue693\uef95뒗몙ﾛﾝ캟芡쪣즥\udca7誩쒫쾭\udeaf횱\ud8b3펵颷\ud9b9펻킽뒿ꯁꏃ독Ꟈ뿉뿋\ueecd듏돑ꃓ럕\uf8d7귙뗛ꫝ裟싡鿣훥闧ퟩ韫\udfed路\udef1퓳韵雷黹\udcfb藽㋿缁㤃紅㬇眉Ⰻ漍縏瘑㐓吕焗渙漛ㄝ猟䌡䤣嘥䐧伩ᄫ唭Я伱", num), new object[]
			{
				PdfNamedAction.b("\ude8d\uf88f\ufd91\ue093秊\uf597ﾙ\ue89b\uec9d즟송\ueda3좥\udca7쾩\udeab\udead슯ힱ삳ힵ첷펹펻킽", num),
				sprᲕ.ᜎ,
				PdfNamedAction.b("\udd8d\uf18fﾑ\ue493歹ﶗ\ue999뎛\uee9d즟\udaa1솣쪥", num),
				sprᲕ.ᜋ,
				sprᲕ.ᜊ
			});
			return null;
			IL_08DB:
			goto IL_02CC;
			IL_08E0:
			A_2 = string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("\udd8dﾏ\ue091\ue693\uef95뒗몙ﾛﾝ캟芡쪣즥\udca7誩쒫쾭\udeaf횱\ud8b3펵颷펹톻\udfbdꞿꟁ\ue4c3뇅ꇇ뻉\ua4cb\ueecdꯏ\ue2d1꧓\uebd5ꏗ\uebd9ꇛ", num), new object[]
			{
				PdfNamedAction.b("\ude8d\uf88f\ufd91\ue093秊\uf597ﾙ\ue89b\uec9d즟송\ueda3좥\udca7쾩\udeab\udead슯ힱ삳ힵ첷펹펻킽", num),
				sprᲕ.ᜎ
			});
			return null;
			IL_094B:
			A_2 = string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("\udd8dﾏ\ue091\ue693\uef95뒗몙ﾛﾝ캟芡쪣즥\udca7誩쒫쾭\udeaf횱\ud8b3펵颷\ud9b9펻킽뒿ꯁꏃ독Ꟈ뿉뿋\ueecd듏돑ꃓ럕\uf8d7귙뗛ꫝ裟싡鿣훥闧ퟩ韫\udfed路\udef1퓳韵雷黹\udcfb藽㋿缁㤃紅㬇眉Ⰻ漍縏瘑㐓吕焗渙漛ㄝ猟䌡䤣嘥䐧伩ᄫ唭Я伱", num), new object[]
			{
				PdfNamedAction.b("\ude8d\uf88f\ufd91\ue093秊\uf597ﾙ\ue89b\uec9d즟송\ueda3좥\udca7쾩\udeab\udead슯ힱ삳ힵ첷펹펻킽", num),
				sprᲕ.ᜎ,
				PdfNamedAction.b("\udd8d\uf18fﾑ\ue493歹ﶗ\ue999뎛\uee9d즟\udaa1솣쪥", num),
				sprᲕ.ᜋ,
				sprᲕ.ᜊ
			});
			return null;
			IL_0AEA:
			A_2 = string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("\udd8dﾏ\ue091\ue693\uef95뒗몙ﾛﾝ캟芡쪣즥\udca7誩쒫쾭\udeaf횱\ud8b3펵颷\ue8b9\ufbbbﲽ\ue0bfꯁ꧃Ʂ꿇꿉\ueccb맍맏ꛑ볓\uf6d5ꏗ\uead9ꇛ\ue3dd鯟폡駣", num), new object[]
			{
				PdfNamedAction.b("춍ﾏﺑﮓ\ue495뢗蓮\uf49bﾝ캟첡솣쪥\udba7", num),
				num6
			});
			return null;
			IL_0C74:
			if (false)
			{
			}
			A_2 = PdfNamedAction.b("\udd8dﾏ\ue091\ue693\uef95뒗몙ﾛﾝ캟芡쪣즥\udca7誩쒫쾭\udeaf횱\ud8b3펵颷펹톻\udfbdꞿꟁ", num);
			return null;
			IL_0CF9:
			A_2 = string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("쎍憐\ue191\ue793ﾕ\uf697ﶙ벛\uec9d얟펡톣쾥\udaa7쾩좫躭銯\uf1b1\udbb3\udab5ힷ좹톻\udfbd낿\ue0c1\ue4c3닅꧇귉", num), new object[0]);
			return null;
			IL_0E8E:
			A_2 = string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("\udd8dﾏ\ue091\ue693\uef95뒗몙ﾛﾝ캟芡쪣즥\udca7誩쒫쾭\udeaf횱\ud8b3펵颷즹\ud9bb캽ꆿ냁ꗃ닅귇껉\ueccbꟍ뷏돑돓돕\uf8d7귙뗛ꫝ裟싡鿣훥闧ퟩ韫\udfed路", num), new object[]
			{
				PdfNamedAction.b("잍ﺏ撚잓\uf395\uec97", num),
				inkSet
			});
			return null;
		}
		}
	}

	// Token: 0x06001DF9 RID: 7673 RVA: 0x00173598 File Offset: 0x00172598
	public bool ᜍ()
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
		return this.ᜆ;
	}

	// Token: 0x06001DFA RID: 7674 RVA: 0x001735DC File Offset: 0x001725DC
	public ExtraSample \u1717()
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
		return this.ᜇ;
	}

	// Token: 0x06001DFB RID: 7675 RVA: 0x00173620 File Offset: 0x00172620
	public int \u1714()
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
		return this.ᜈ;
	}

	// Token: 0x06001DFC RID: 7676 RVA: 0x00173664 File Offset: 0x00172664
	public int ᜎ()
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
		return this.ᜉ;
	}

	// Token: 0x06001DFD RID: 7677 RVA: 0x001736A8 File Offset: 0x001726A8
	public short ᜑ()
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
		return this.ᜊ;
	}

	// Token: 0x06001DFE RID: 7678 RVA: 0x001736EC File Offset: 0x001726EC
	public short ᜐ()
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
		return this.ᜋ;
	}

	// Token: 0x06001DFF RID: 7679 RVA: 0x00173730 File Offset: 0x00172730
	public Orientation \u1716()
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
		return this.ᜌ;
	}

	// Token: 0x06001E00 RID: 7680 RVA: 0x00173774 File Offset: 0x00172774
	public Orientation ᜌ()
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
		return this.ᜍ;
	}

	// Token: 0x06001E01 RID: 7681 RVA: 0x001737B8 File Offset: 0x001727B8
	public void ᜀ(Orientation A_0)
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
		this.ᜍ = A_0;
	}

	// Token: 0x06001E02 RID: 7682 RVA: 0x001737FC File Offset: 0x001727FC
	public Photometric \u1712()
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		return this.ᜎ;
	}

	// Token: 0x06001E03 RID: 7683 RVA: 0x00173840 File Offset: 0x00172840
	public sprᲕ.ᜀ ᜏ()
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
		return this.\u1712;
	}

	// Token: 0x06001E04 RID: 7684 RVA: 0x00173884 File Offset: 0x00172884
	public void ᜀ(sprᲕ.ᜀ A_0)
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
		this.\u1712 = A_0;
	}

	// Token: 0x06001E05 RID: 7685 RVA: 0x001738C8 File Offset: 0x001728C8
	public sprᲕ.ᜂ \u1715()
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
		return this.\u1713;
	}

	// Token: 0x06001E06 RID: 7686 RVA: 0x0017390C File Offset: 0x0017290C
	public void ᜀ(sprᲕ.ᜂ A_0)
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
		this.\u1713 = A_0;
	}

	// Token: 0x06001E07 RID: 7687 RVA: 0x00173950 File Offset: 0x00172950
	public sprᲕ.ᜁ \u1713()
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		return this.\u1714;
	}

	// Token: 0x06001E08 RID: 7688 RVA: 0x00173994 File Offset: 0x00172994
	public void ᜀ(sprᲕ.ᜁ A_0)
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
		this.\u1714 = A_0;
	}

	// Token: 0x06001E09 RID: 7689 RVA: 0x001739D8 File Offset: 0x001729D8
	public bool ᜀ(int[] A_0, int A_1, int A_2, int A_3)
	{
		int num = 1;
		if (this.\u1712 == null)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0078;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			sprὋ.ᜁ(this.ᜄ, this.ᜄ.ᜮ, this.ᜄ.ᜏ(), PdfNamedAction.b("ㅾ\uee80ꎂꞄ\ue086\uec88ﾊ꾌꾎ﲐ\uf692\ue194ﾖ\uf698ﾚ붜\uec9e쒠힢키\ud7a6", num), new object[0]);
			return false;
		}
		IL_0078:
		return this.\u1712(this, A_0, A_1, A_2, A_3);
	}

	// Token: 0x06001E0A RID: 7690 RVA: 0x00173A70 File Offset: 0x00172A70
	private static int ᜀ(int A_0, int A_1, int A_2)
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
		return A_0 | (A_1 << 8) | (A_2 << 16) | -16777216;
	}

	// Token: 0x06001E0B RID: 7691 RVA: 0x00173ABC File Offset: 0x00172ABC
	private static int ᜀ(int A_0, int A_1, int A_2, int A_3)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		return A_0 | (A_1 << 8) | (A_2 << 16) | (A_3 << 24);
	}

	// Token: 0x06001E0C RID: 7692 RVA: 0x00173B08 File Offset: 0x00172B08
	private static int ᜀ(short A_0)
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
		return (A_0 >> 8) & 255;
	}

	// Token: 0x06001E0D RID: 7693 RVA: 0x00173B4C File Offset: 0x00172B4C
	private static int ᜀ(short A_0, short A_1, short A_2)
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
		return sprᲕ.ᜀ(A_0) | (sprᲕ.ᜀ(A_1) << 8) | (sprᲕ.ᜀ(A_2) << 16) | -16777216;
	}

	// Token: 0x06001E0E RID: 7694 RVA: 0x00173BA8 File Offset: 0x00172BA8
	private static int ᜀ(short A_0, short A_1, short A_2, short A_3)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		return sprᲕ.ᜀ(A_0) | (sprᲕ.ᜀ(A_1) << 8) | (sprᲕ.ᜀ(A_2) << 16) | (sprᲕ.ᜀ(A_3) << 24);
	}

	// Token: 0x06001E0F RID: 7695 RVA: 0x00173C08 File Offset: 0x00172C08
	private void ᜁ(int A_0, int A_1, ref int A_2)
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
		this.\u1717[A_1][A_2++] = sprᲕ.ᜀ((int)(this.ᜏ[A_0] & 255), (int)(this.ᜐ[A_0] & 255), (int)(this.ᜑ[A_0] & 255));
	}

	// Token: 0x06001E10 RID: 7696 RVA: 0x00173C84 File Offset: 0x00172C84
	private void ᜀ(int A_0, int A_1, ref int A_2)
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
		int num = (int)this.\u1715[A_0];
		this.\u1716[A_1][A_2++] = sprᲕ.ᜀ(num, num, num);
	}

	// Token: 0x06001E11 RID: 7697 RVA: 0x00173CE4 File Offset: 0x00172CE4
	private static bool ᜃ(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				byte[] array = new byte[A_0.ᜄ.ᜋ()];
				sprᨌ[] array2 = A_0.ᜄ.ᜃ(TiffTag.TILEWIDTH);
				int num = array2[0].ᜋ();
				array2 = A_0.ᜄ.ᜃ(TiffTag.TILELENGTH);
				int num2 = array2[0].ᜋ();
				int num3 = A_0.ᜊ();
				int num4 = 17;
				for (;;)
				{
					int num5;
					int num8;
					int num9;
					int num10;
					int num12;
					int num13;
					switch (num4)
					{
					case 0:
						goto IL_020B;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_022C;
						default:
						{
							if (false)
							{
							}
							if (num5 + num > A_3)
							{
								num4 = 27;
								continue;
							}
							int num6;
							int num7;
							A_0.\u1713(A_0, A_1, A_2 + num6 * A_3 + num5, num7, num5, num6, num, num8, array, num9, 0);
							num4 = 33;
							continue;
						}
						}
						break;
					case 2:
						goto IL_020B;
					case 3:
						num4 = 16;
						continue;
					case 4:
					{
						int num6 = A_4 - 1;
						int num7 = -(num + A_3);
						num4 = 31;
						continue;
					}
					case 5:
					{
						int num11;
						num10 = num11;
						goto IL_0463;
					}
					case 6:
						goto IL_0444;
					case 7:
					{
						int num6;
						num6 += (((num3 & 1) != 0) ? (-num8) : num8);
						num12 += num8;
						num4 = 24;
						continue;
					}
					case 8:
						goto IL_03A7;
					case 9:
						goto IL_02A2;
					case 10:
						num13 = 0;
						num4 = 35;
						continue;
					case 11:
					{
						if (num13 >= A_4)
						{
							num4 = 30;
							continue;
						}
						int num14 = A_2 + num13 * A_3;
						int num15 = num14 + A_3 - 1;
						num4 = 2;
						continue;
					}
					case 12:
						if (A_0.ᜅ)
						{
							num4 = 32;
							continue;
						}
						goto IL_0141;
					case 13:
						goto IL_0125;
					case 14:
					{
						int num14;
						int num15;
						if (num14 >= num15)
						{
							num4 = 22;
							continue;
						}
						int num16 = A_1[num14];
						A_1[num14] = A_1[num15];
						A_1[num15] = num16;
						num14++;
						num15--;
						num4 = 0;
						continue;
					}
					case 15:
						if (A_0.ᜄ.ᜁ(array, 0, num5 + A_0.\u171C, num12 + A_0.\u171B, 0, 0) < 0)
						{
							num4 = 23;
							continue;
						}
						goto IL_0141;
					case 16:
						if ((num3 & 2) != 0)
						{
							num4 = 10;
							continue;
						}
						return flag;
					case 17:
					{
						if ((num3 & 1) != 0)
						{
							num4 = 4;
							continue;
						}
						int num6 = 0;
						int num7 = -(num - A_3);
						num4 = 6;
						continue;
					}
					case 18:
					{
						int num11;
						if (num12 + num11 <= A_4)
						{
							num4 = 20;
							continue;
						}
						num4 = 19;
						continue;
					}
					case 19:
						num10 = A_4 - num12;
						goto IL_0463;
					case 20:
						num4 = 5;
						continue;
					case 21:
						if (num5 >= A_3)
						{
							num4 = 13;
							continue;
						}
						num4 = 15;
						continue;
					case 22:
						goto IL_022C;
					case 23:
						num4 = 12;
						continue;
					case 24:
						goto IL_03A7;
					case 25:
					{
						if (num12 >= A_4)
						{
							num4 = 3;
							continue;
						}
						int num11 = num2 - (num12 + A_0.\u171B) % num2;
						num4 = 18;
						continue;
					}
					case 26:
						goto IL_02A2;
					case 27:
					{
						int num17 = A_3 - num5;
						int num18 = num - num17;
						int num6;
						int num7;
						A_0.\u1713(A_0, A_1, A_2 + num6 * A_3 + num5, num7 + num18, num5, num6, num17, num8, array, num9, num18);
						num4 = 28;
						continue;
					}
					case 28:
						goto IL_0359;
					case 29:
						goto IL_0125;
					case 30:
						return flag;
					case 31:
						goto IL_0444;
					case 32:
						flag = false;
						num4 = 29;
						continue;
					case 33:
						goto IL_0359;
					case 34:
						goto IL_0479;
					case 35:
						goto IL_0479;
					}
					break;
					IL_0125:
					num4 = 7;
					continue;
					IL_0141:
					num9 = (num12 + A_0.\u171B) % num2 * A_0.ᜄ.\u171D();
					num4 = 1;
					continue;
					IL_020B:
					num4 = 14;
					continue;
					IL_022C:
					num13++;
					num4 = 34;
					continue;
					IL_02A2:
					num4 = 21;
					continue;
					IL_0359:
					num5 += num;
					num4 = 9;
					continue;
					IL_03A7:
					num4 = 25;
					continue;
					IL_0444:
					flag = true;
					num12 = 0;
					if (true)
					{
					}
					num4 = 8;
					continue;
					IL_0463:
					num8 = num10;
					num5 = 0;
					num4 = 26;
					continue;
					IL_0479:
					num4 = 11;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x06001E12 RID: 7698 RVA: 0x001741C0 File Offset: 0x001731C0
	private static bool ᜂ(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				int num = A_0.ᜄ.ᜋ();
				int num2 = 52;
				for (;;)
				{
					int num3;
					int num6;
					byte[] array;
					int num7;
					int num8;
					int num9;
					int num11;
					int num14;
					int num15;
					int num16;
					int num17;
					int num19;
					int num18;
					int num20;
					int num21;
					switch (num2)
					{
					case 0:
						goto IL_0618;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_041E;
						default:
							goto IL_076A;
						}
						break;
					case 2:
						num2 = 32;
						continue;
					case 3:
						if (A_0.ᜅ)
						{
							num2 = 27;
							continue;
						}
						goto IL_0357;
					case 4:
					{
						if ((num3 & 1) != 0)
						{
							num2 = 8;
							continue;
						}
						int num4 = 0;
						int num5 = -(num6 - A_3);
						num2 = 20;
						continue;
					}
					case 5:
						if (A_0.ᜄ.ᜁ(array, num7, num8 + A_0.\u171C, num9 + A_0.\u171B, 0, 1) < 0)
						{
							num2 = 7;
							continue;
						}
						goto IL_03CB;
					case 6:
					{
						if (num9 >= A_4)
						{
							num2 = 36;
							continue;
						}
						int num10 = num11 - (num9 + A_0.\u171B) % num11;
						num2 = 24;
						continue;
					}
					case 7:
						num2 = 11;
						continue;
					case 8:
					{
						int num4 = A_4 - 1;
						int num5 = -(num6 + A_3);
						num2 = 23;
						continue;
					}
					case 9:
						goto IL_05E1;
					case 10:
						if (A_0.ᜇ == ExtraSample.UNSPECIFIED)
						{
							num2 = 39;
							continue;
						}
						num2 = 30;
						continue;
					case 11:
						if (A_0.ᜅ)
						{
							num2 = 61;
							continue;
						}
						goto IL_03CB;
					case 12:
						flag = false;
						num2 = 0;
						continue;
					case 13:
					{
						int num12 = A_3 - num8;
						int num13 = num6 - num12;
						num2 = 33;
						continue;
					}
					case 14:
					{
						int num4;
						num4 += (((num3 & 1) != 0) ? (-num14) : num14);
						num9 += num14;
						num2 = 28;
						continue;
					}
					case 15:
						num2 = 3;
						continue;
					case 16:
						if (A_0.ᜄ.ᜁ(array, num15, num8 + A_0.\u171C, num9 + A_0.\u171B, 0, 0) < 0)
						{
							num2 = 15;
							continue;
						}
						goto IL_0357;
					case 17:
						num2 = 40;
						continue;
					case 18:
						goto IL_0618;
					case 19:
						num16 = 4;
						goto IL_0162;
					case 20:
						goto IL_0257;
					case 21:
						goto IL_0618;
					case 22:
						goto IL_06F5;
					case 23:
						goto IL_0257;
					case 24:
					{
						int num10;
						if (num9 + num10 <= A_4)
						{
							num2 = 17;
							continue;
						}
						num2 = 29;
						continue;
					}
					case 25:
						flag = false;
						num2 = 21;
						continue;
					case 26:
						goto IL_06F5;
					case 27:
						flag = false;
						num2 = 18;
						continue;
					case 28:
						goto IL_064F;
					case 29:
						num17 = A_4 - num9;
						goto IL_02C5;
					case 30:
						num18 = num19 + num;
						goto IL_01B8;
					case 31:
						num2 = 54;
						continue;
					case 32:
						num16 = 3;
						goto IL_0162;
					case 33:
					{
						int num4;
						int num5;
						int num12;
						int num13;
						A_0.\u1714(A_0, A_1, A_2 + num4 * A_3 + num8, num5 + num13, num8, num4, num12, num14, array, num15 + num20, num7 + num20, num19 + num20, (A_0.ᜇ != ExtraSample.UNSPECIFIED) ? (num21 + num20) : (-1), num13);
						num2 = 59;
						continue;
					}
					case 34:
						if (A_0.ᜄ.ᜁ(array, num19, num8 + A_0.\u171C, num9 + A_0.\u171B, 0, 2) < 0)
						{
							num2 = 31;
							continue;
						}
						goto IL_0440;
					case 35:
						goto IL_0733;
					case 36:
						num2 = 60;
						continue;
					case 37:
					{
						int num22;
						num22++;
						num2 = 45;
						continue;
					}
					case 38:
						goto IL_0618;
					case 39:
						num2 = 49;
						continue;
					case 40:
					{
						int num10;
						num17 = num10;
						goto IL_02C5;
					}
					case 41:
						if (A_0.ᜇ != ExtraSample.UNSPECIFIED)
						{
							num2 = 55;
							continue;
						}
						goto IL_04DA;
					case 42:
					{
						int num23;
						int num24;
						if (num23 >= num24)
						{
							num2 = 37;
							continue;
						}
						int num25 = A_1[num23];
						A_1[num23] = A_1[num24];
						A_1[num24] = num25;
						num23++;
						num24--;
						num2 = 26;
						continue;
					}
					case 43:
						goto IL_064F;
					case 44:
						if (num8 + num6 > A_3)
						{
							num2 = 13;
							continue;
						}
						num2 = 62;
						continue;
					case 45:
						goto IL_0733;
					case 46:
						if (A_0.ᜄ.ᜁ(array, num21, num8 + A_0.\u171C, num9 + A_0.\u171B, 0, 3) < 0)
						{
							num2 = 50;
							continue;
						}
						goto IL_04DA;
					case 47:
					{
						int num22 = 0;
						num2 = 35;
						continue;
					}
					case 48:
						goto IL_0618;
					case 49:
						num18 = -1;
						goto IL_01B8;
					case 50:
						num2 = 53;
						continue;
					case 51:
						goto IL_05F6;
					case 52:
						if (A_0.ᜇ == ExtraSample.UNSPECIFIED)
						{
							num2 = 2;
							continue;
						}
						num2 = 19;
						continue;
					case 53:
						if (A_0.ᜅ)
						{
							num2 = 25;
							continue;
						}
						goto IL_04DA;
					case 54:
						if (A_0.ᜅ)
						{
							goto IL_041E;
						}
						goto IL_0440;
					case 55:
						num2 = 46;
						continue;
					case 56:
						if (num8 >= A_3)
						{
							num2 = 38;
							continue;
						}
						num2 = 16;
						continue;
					case 57:
					{
						int num22;
						if (num22 >= A_4)
						{
							num2 = 1;
							continue;
						}
						int num23 = A_2 + num22 * A_3;
						int num24 = num23 + A_3 - 1;
						num2 = 22;
						continue;
					}
					case 58:
						goto IL_05F6;
					case 59:
						goto IL_05E1;
					case 60:
						if ((num3 & 2) != 0)
						{
							num2 = 47;
							continue;
						}
						return flag;
					case 61:
						flag = false;
						num2 = 48;
						continue;
					case 62:
					{
						int num4;
						int num5;
						A_0.\u1714(A_0, A_1, A_2 + num4 * A_3 + num8, num5, num8, num4, num6, num14, array, num15 + num20, num7 + num20, num19 + num20, (A_0.ᜇ != ExtraSample.UNSPECIFIED) ? (num21 + num20) : (-1), 0);
						num2 = 9;
						continue;
					}
					}
					break;
					IL_0162:
					array = new byte[num16 * num];
					num15 = 0;
					num7 = num15 + num;
					num19 = num7 + num;
					num2 = 10;
					continue;
					IL_01B8:
					num21 = num18;
					sprᨌ[] array2 = A_0.ᜄ.ᜃ(TiffTag.TILEWIDTH);
					num6 = array2[0].ᜋ();
					array2 = A_0.ᜄ.ᜃ(TiffTag.TILELENGTH);
					num11 = array2[0].ᜋ();
					num3 = A_0.ᜊ();
					num2 = 4;
					continue;
					IL_0257:
					flag = true;
					num9 = 0;
					num2 = 43;
					continue;
					IL_02C5:
					num14 = num17;
					num8 = 0;
					if (true)
					{
					}
					num2 = 51;
					continue;
					IL_0357:
					num2 = 5;
					continue;
					IL_03CB:
					num2 = 34;
					continue;
					IL_041E:
					num2 = 12;
					continue;
					IL_0440:
					num2 = 41;
					continue;
					IL_04DA:
					num20 = (num9 + A_0.\u171B) % num11 * A_0.ᜄ.\u171D();
					num2 = 44;
					continue;
					IL_05E1:
					num8 += num6;
					num2 = 58;
					continue;
					IL_05F6:
					num2 = 56;
					continue;
					IL_0618:
					num2 = 14;
					continue;
					IL_064F:
					num2 = 6;
					continue;
					IL_06F5:
					num2 = 42;
					continue;
					IL_0733:
					num2 = 57;
				}
			}
			IL_076A:
			if (false)
			{
			}
			return flag;
		}
		}
	}

	// Token: 0x06001E13 RID: 7699 RVA: 0x00174944 File Offset: 0x00173944
	private static bool ᜁ(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				byte[] array = new byte[A_0.ᜄ.\u171B()];
				int num = A_0.ᜊ();
				int num2 = 31;
				for (;;)
				{
					int num3;
					int num4;
					int num7;
					int num6;
					int num8;
					short num9;
					int num10;
					int num11;
					int num16;
					int num17;
					switch (num2)
					{
					case 0:
						num3 = int.MaxValue;
						num2 = 2;
						continue;
					case 1:
						if ((num & 2) != 0)
						{
							num2 = 5;
							continue;
						}
						return flag;
					case 2:
						goto IL_0476;
					case 3:
						num4 = 0;
						goto IL_04CD;
					case 4:
						flag = false;
						num2 = 16;
						continue;
					case 5:
					{
						int num5 = 0;
						num2 = 29;
						continue;
					}
					case 6:
						num2 = 33;
						continue;
					case 7:
						goto IL_0446;
					case 8:
						if (A_0.ᜅ)
						{
							num2 = 4;
							continue;
						}
						goto IL_01DA;
					case 9:
						goto IL_012B;
					case 10:
						goto IL_02DB;
					case 11:
						num6 = A_4 - num7;
						goto IL_038B;
					case 12:
						if (num3 == -1)
						{
							num2 = 0;
							continue;
						}
						goto IL_0476;
					case 13:
						num8 += (int)num9 - num8 % (int)num9;
						num2 = 10;
						continue;
					case 14:
						if (A_3 >= A_0.ᜈ)
						{
							num2 = 37;
							continue;
						}
						num2 = 17;
						continue;
					case 15:
						goto IL_026A;
					case 16:
						goto IL_026A;
					case 17:
						num4 = A_0.ᜈ - A_3;
						goto IL_04CD;
					case 18:
						num10 += (((num & 1) != 0) ? (-num11) : num11);
						num7 += num11;
						num2 = 32;
						continue;
					case 19:
						goto IL_012B;
					case 20:
						num2 = 8;
						continue;
					case 21:
					{
						int num5;
						num5++;
						num2 = 35;
						continue;
					}
					case 22:
						goto IL_0446;
					case 23:
					{
						if (num7 >= A_4)
						{
							num2 = 15;
							continue;
						}
						int num12 = num3 - (num7 + A_0.\u171B) % num3;
						num2 = 24;
						continue;
					}
					case 24:
					{
						int num12;
						if (num7 + num12 > A_4)
						{
							num2 = 11;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_04FB;
						default:
							if (false)
							{
							}
							num2 = 6;
							continue;
						}
						break;
					}
					case 25:
					{
						int num13;
						int num14;
						if (num13 >= num14)
						{
							num2 = 21;
							continue;
						}
						int num15 = A_1[num13];
						A_1[num13] = A_1[num14];
						A_1[num14] = num15;
						num13++;
						num14--;
						num2 = 7;
						continue;
					}
					case 26:
						if (A_0.ᜄ.ᜃ(A_0.ᜄ.ᜁ(num7 + A_0.\u171B, 0), array, 0, ((num7 + A_0.\u171B) % num3 + num8) * num16) < 0)
						{
							num2 = 20;
							continue;
						}
						goto IL_01DA;
					case 27:
						return flag;
					case 28:
						if (num8 % (int)num9 != 0)
						{
							num2 = 13;
							continue;
						}
						goto IL_02DB;
					case 29:
						goto IL_0240;
					case 30:
						goto IL_03F3;
					case 31:
						if ((num & 1) != 0)
						{
							num2 = 34;
							continue;
						}
						num10 = 0;
						num17 = -(A_3 - A_3);
						num2 = 19;
						continue;
					case 32:
						goto IL_04FB;
					case 33:
					{
						int num12;
						num6 = num12;
						goto IL_038B;
					}
					case 34:
						if (true)
						{
						}
						num10 = A_4 - 1;
						num17 = -(A_3 + A_3);
						num2 = 9;
						continue;
					case 35:
						goto IL_0240;
					case 36:
					{
						int num5;
						if (num5 >= A_4)
						{
							num2 = 27;
							continue;
						}
						int num13 = A_2 + num5 * A_3;
						int num14 = num13 + A_3 - 1;
						num2 = 22;
						continue;
					}
					case 37:
						num2 = 3;
						continue;
					}
					break;
					IL_012B:
					sprᨌ[] array2 = A_0.ᜄ.ᜄ(TiffTag.ROWSPERSTRIP);
					num3 = array2[0].ᜋ();
					num2 = 12;
					continue;
					IL_01DA:
					int num18 = (num7 + A_0.\u171B) % num3 * num16;
					int num19;
					A_0.\u1713(A_0, A_1, A_2 + num10 * A_3, num17, 0, num10, A_3, num11, array, num18, num19);
					num2 = 18;
					continue;
					IL_0240:
					num2 = 36;
					continue;
					IL_026A:
					num2 = 1;
					continue;
					IL_02DB:
					num2 = 26;
					continue;
					IL_038B:
					num11 = num6;
					num8 = num11;
					num2 = 28;
					continue;
					IL_03F3:
					num2 = 23;
					continue;
					IL_04FB:
					goto IL_03F3;
					IL_0446:
					num2 = 25;
					continue;
					IL_0476:
					array2 = A_0.ᜄ.ᜄ(TiffTag.YCBCRSUBSAMPLING);
					num9 = array2[1].ᜄ();
					num16 = A_0.ᜄ.\u1714();
					num2 = 14;
					continue;
					IL_04CD:
					num19 = num4;
					flag = true;
					num7 = 0;
					num2 = 30;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x06001E14 RID: 7700 RVA: 0x00174E54 File Offset: 0x00173E54
	private static bool ᜀ(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				int num = A_0.ᜄ.\u171B();
				int num2 = 42;
				for (;;)
				{
					int num3;
					byte[] array;
					int num4;
					int num5;
					int num6;
					int num7;
					int num8;
					int num9;
					int num15;
					int num16;
					int num17;
					int num18;
					int num19;
					int num20;
					int num21;
					int num22;
					int num23;
					switch (num2)
					{
					case 0:
						if (A_0.ᜄ.ᜃ(A_0.ᜄ.ᜁ(num3, 2), array, num4, ((num5 + A_0.\u171B) % num6 + num7) * num8) < 0)
						{
							num2 = 30;
							continue;
						}
						goto IL_0483;
					case 1:
						num9 = 4;
						goto IL_014E;
					case 2:
						num2 = 38;
						continue;
					case 3:
						if (A_0.ᜇ == ExtraSample.UNSPECIFIED)
						{
							num2 = 15;
							continue;
						}
						num2 = 10;
						continue;
					case 4:
					{
						int num10 = A_4 - 1;
						int num11 = -(A_3 + A_3);
						num2 = 43;
						continue;
					}
					case 5:
						num2 = 45;
						continue;
					case 6:
					{
						int num12;
						if (num12 >= A_4)
						{
							num2 = 46;
							continue;
						}
						int num13 = A_2 + num12 * A_3;
						int num14 = num13 + A_3 - 1;
						num2 = 53;
						continue;
					}
					case 7:
						goto IL_0603;
					case 8:
						flag = false;
						num2 = 25;
						continue;
					case 9:
						if (A_0.ᜄ.ᜃ(A_0.ᜄ.ᜁ(num3, 1), array, num15, ((num5 + A_0.\u171B) % num6 + num7) * num8) < 0)
						{
							num2 = 27;
							continue;
						}
						goto IL_0402;
					case 10:
						num16 = num4 + num;
						goto IL_01B4;
					case 11:
						if (A_0.ᜅ)
						{
							num2 = 50;
							continue;
						}
						goto IL_0545;
					case 12:
						num2 = 41;
						continue;
					case 13:
					{
						if ((num17 & 1) != 0)
						{
							goto IL_01D0;
						}
						int num10 = 0;
						int num11 = -(A_3 - A_3);
						num2 = 21;
						continue;
					}
					case 14:
					{
						int num12;
						num12++;
						num2 = 51;
						continue;
					}
					case 15:
						num2 = 22;
						continue;
					case 16:
						if (A_0.ᜅ)
						{
							num2 = 8;
							continue;
						}
						goto IL_0483;
					case 17:
						if (A_0.ᜇ != ExtraSample.UNSPECIFIED)
						{
							num2 = 37;
							continue;
						}
						goto IL_0545;
					case 18:
						goto IL_06BA;
					case 19:
						if ((num17 & 2) != 0)
						{
							num2 = 24;
							continue;
						}
						return flag;
					case 20:
						goto IL_05D8;
					case 21:
						goto IL_020F;
					case 22:
						num16 = -1;
						goto IL_01B4;
					case 23:
						if (A_0.ᜄ.ᜃ(A_0.ᜄ.ᜁ(num3, 0), array, num18, ((num5 + A_0.\u171B) % num6 + num7) * num8) < 0)
						{
							num2 = 5;
							continue;
						}
						goto IL_0382;
					case 24:
					{
						int num12 = 0;
						num2 = 18;
						continue;
					}
					case 25:
						goto IL_0603;
					case 26:
						flag = false;
						num2 = 56;
						continue;
					case 27:
						num2 = 40;
						continue;
					case 28:
						num19 = A_4 - num5;
						goto IL_02F5;
					case 29:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01D0;
						default:
							if (false)
							{
							}
							if (A_0.ᜄ.ᜃ(A_0.ᜄ.ᜁ(num3, 3), array, num20, ((num5 + A_0.\u171B) % num6 + num7) * num8) < 0)
							{
								num2 = 52;
								continue;
							}
							goto IL_0545;
						}
						break;
					case 30:
						num2 = 16;
						continue;
					case 31:
						num21 = 0;
						goto IL_0285;
					case 32:
					{
						int num10;
						int num11;
						A_0.\u1714(A_0, A_1, A_2 + num10 * A_3, num11, 0, num10, A_3, num7, array, num18 + num22, num15 + num22, num4 + num22, (A_0.ᜇ != ExtraSample.UNSPECIFIED) ? (num20 + num22) : (-1), num23);
						num2 = 36;
						continue;
					}
					case 33:
						goto IL_0686;
					case 34:
						num21 = A_0.ᜈ - A_3;
						goto IL_0285;
					case 35:
						goto IL_05D8;
					case 36:
					{
						int num10;
						num10 += (((num17 & 1) != 0) ? (-num7) : num7);
						num5 += num7;
						num2 = 20;
						continue;
					}
					case 37:
						num2 = 29;
						continue;
					case 38:
					{
						int num24;
						num19 = num24;
						goto IL_02F5;
					}
					case 39:
						goto IL_0603;
					case 40:
						if (A_0.ᜅ)
						{
							num2 = 26;
							continue;
						}
						goto IL_0402;
					case 41:
						num9 = 3;
						goto IL_014E;
					case 42:
						if (A_0.ᜇ == ExtraSample.UNSPECIFIED)
						{
							num2 = 12;
							continue;
						}
						num2 = 1;
						continue;
					case 43:
						goto IL_020F;
					case 44:
						num2 = 31;
						continue;
					case 45:
						if (A_0.ᜅ)
						{
							num2 = 48;
							continue;
						}
						goto IL_0382;
					case 46:
						return flag;
					case 47:
						if (A_3 >= A_0.ᜈ)
						{
							num2 = 44;
							continue;
						}
						num2 = 34;
						continue;
					case 48:
						flag = false;
						num2 = 54;
						continue;
					case 49:
					{
						int num24;
						if (num5 + num24 <= A_4)
						{
							num2 = 2;
							continue;
						}
						num2 = 28;
						continue;
					}
					case 50:
						flag = false;
						num2 = 39;
						continue;
					case 51:
						goto IL_06BA;
					case 52:
						num2 = 11;
						continue;
					case 53:
						goto IL_0686;
					case 54:
						goto IL_0603;
					case 55:
					{
						if (num5 >= A_4)
						{
							if (true)
							{
							}
							num2 = 7;
							continue;
						}
						int num24 = num6 - (num5 + A_0.\u171B) % num6;
						num2 = 49;
						continue;
					}
					case 56:
						goto IL_0603;
					case 57:
					{
						int num13;
						int num14;
						if (num13 >= num14)
						{
							num2 = 14;
							continue;
						}
						int num25 = A_1[num13];
						A_1[num13] = A_1[num14];
						A_1[num14] = num25;
						num13++;
						num14--;
						num2 = 33;
						continue;
					}
					}
					break;
					IL_014E:
					array = new byte[num9 * num];
					num18 = 0;
					num15 = num18 + num;
					num4 = num15 + num;
					num20 = num4 + num;
					num2 = 3;
					continue;
					IL_01B4:
					num20 = num16;
					num17 = A_0.ᜊ();
					num2 = 13;
					continue;
					IL_01D0:
					num2 = 4;
					continue;
					IL_020F:
					sprᨌ[] array2 = A_0.ᜄ.ᜄ(TiffTag.ROWSPERSTRIP);
					num6 = array2[0].ᜋ();
					num8 = A_0.ᜄ.ᜮ();
					num2 = 47;
					continue;
					IL_0285:
					num23 = num21;
					flag = true;
					num5 = 0;
					num2 = 35;
					continue;
					IL_02F5:
					num7 = num19;
					num3 = num5 + A_0.\u171B;
					num2 = 23;
					continue;
					IL_0382:
					num2 = 9;
					continue;
					IL_0402:
					num2 = 0;
					continue;
					IL_0483:
					num2 = 17;
					continue;
					IL_0545:
					num22 = (num5 + A_0.\u171B) % num6 * num8;
					num2 = 32;
					continue;
					IL_05D8:
					num2 = 55;
					continue;
					IL_0603:
					num2 = 19;
					continue;
					IL_0686:
					num2 = 57;
					continue;
					IL_06BA:
					num2 = 6;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x06001E15 RID: 7701 RVA: 0x00175540 File Offset: 0x00174540
	private bool ᜋ()
	{
		Compression compression;
		for (;;)
		{
			if (true)
			{
			}
			sprᨌ[] array = this.ᜄ.ᜃ(TiffTag.COMPRESSION);
			compression = (Compression)array[0].ᜋ();
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (compression == Compression.CCITTFAX3)
					{
						return true;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B2;
					default:
						if (false)
						{
						}
						num = 2;
						continue;
					}
					break;
				case 1:
					goto IL_00B2;
				case 2:
					num = 1;
					continue;
				case 3:
					num = 4;
					continue;
				case 4:
					if (compression != Compression.CCITTRLE)
					{
						num = 5;
						continue;
					}
					return true;
				case 5:
					goto IL_00A5;
				}
				break;
				IL_00B2:
				if (compression == Compression.CCITTFAX4)
				{
					return true;
				}
				num = 3;
			}
		}
		IL_00A5:
		return compression == Compression.CCITTRLEW;
	}

	// Token: 0x06001E16 RID: 7702 RVA: 0x00175614 File Offset: 0x00174614
	private int ᜊ()
	{
		for (;;)
		{
			Orientation orientation = this.ᜌ;
			int num = 43;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 42;
					continue;
				case 1:
					num = 36;
					continue;
				case 2:
					goto IL_034A;
				case 3:
					return 0;
				case 4:
					goto IL_0172;
				case 5:
					num = 34;
					continue;
				case 6:
					num = 38;
					continue;
				case 7:
					if (this.ᜍ != Orientation.BOTLEFT)
					{
						num = 0;
						continue;
					}
					return 1;
				case 8:
					if (this.ᜍ != Orientation.BOTLEFT)
					{
						num = 11;
						continue;
					}
					return 3;
				case 9:
					if (this.ᜍ != Orientation.TOPLEFT)
					{
						num = 30;
						continue;
					}
					return 3;
				case 10:
					num = 47;
					continue;
				case 11:
					num = 50;
					continue;
				case 12:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0468;
					default:
						goto IL_031D;
					}
					break;
				case 13:
					if (this.ᜍ != Orientation.TOPLEFT)
					{
						num = 32;
						continue;
					}
					return 1;
				case 14:
					goto IL_04FB;
				case 15:
					if (this.ᜍ == Orientation.LEFTTOP)
					{
						num = 17;
						continue;
					}
					num = 45;
					continue;
				case 16:
					num = 31;
					continue;
				case 17:
					goto IL_0375;
				case 18:
					goto IL_04A8;
				case 19:
					goto IL_0235;
				case 20:
					if (this.ᜍ != Orientation.TOPRIGHT)
					{
						num = 1;
						continue;
					}
					return 2;
				case 21:
					if (this.ᜍ != Orientation.TOPRIGHT)
					{
						num = 46;
						continue;
					}
					return 1;
				case 22:
					num = 3;
					continue;
				case 23:
					if (this.ᜍ == Orientation.RIGHTBOT)
					{
						num = 12;
						continue;
					}
					num = 8;
					continue;
				case 24:
					if (this.ᜍ != Orientation.TOPLEFT)
					{
						num = 6;
						continue;
					}
					return 2;
				case 25:
					if (this.ᜍ != Orientation.BOTLEFT)
					{
						num = 33;
						continue;
					}
					return 2;
				case 26:
					goto IL_014B;
				case 27:
					goto IL_04CE;
				case 28:
					num = 23;
					continue;
				case 29:
					if (this.ᜍ != Orientation.BOTRIGHT)
					{
						num = 10;
						continue;
					}
					return 3;
				case 30:
					num = 37;
					continue;
				case 31:
					if (this.ᜍ == Orientation.RIGHTBOT)
					{
						num = 18;
						continue;
					}
					return 0;
				case 32:
					num = 15;
					continue;
				case 33:
					num = 48;
					continue;
				case 34:
					if (this.ᜍ == Orientation.RIGHTTOP)
					{
						num = 19;
						continue;
					}
					num = 41;
					continue;
				case 35:
					goto IL_0399;
				case 36:
					if (this.ᜍ == Orientation.RIGHTTOP)
					{
						num = 27;
						continue;
					}
					num = 29;
					continue;
				case 37:
					if (this.ᜍ == Orientation.LEFTTOP)
					{
						num = 4;
						continue;
					}
					num = 21;
					continue;
				case 38:
					if (this.ᜍ == Orientation.LEFTTOP)
					{
						num = 35;
						continue;
					}
					num = 40;
					continue;
				case 39:
					goto IL_03E4;
				case 40:
					if (this.ᜍ != Orientation.BOTRIGHT)
					{
						num = 28;
						continue;
					}
					return 1;
				case 41:
					if (this.ᜍ != Orientation.BOTRIGHT)
					{
						num = 16;
						continue;
					}
					return 2;
				case 42:
					if (this.ᜍ == Orientation.LEFTBOT)
					{
						num = 44;
						continue;
					}
					return 0;
				case 43:
					switch (orientation)
					{
					case Orientation.TOPLEFT:
					case Orientation.LEFTTOP:
						num = 20;
						continue;
					case Orientation.TOPRIGHT:
					case Orientation.RIGHTTOP:
						num = 24;
						continue;
					case Orientation.BOTRIGHT:
					case Orientation.RIGHTBOT:
						num = 9;
						continue;
					case Orientation.BOTLEFT:
					case Orientation.LEFTBOT:
						num = 13;
						continue;
					default:
						if (true)
						{
						}
						num = 22;
						continue;
					}
					break;
				case 44:
					goto IL_0199;
				case 45:
					goto IL_0468;
				case 46:
					num = 49;
					continue;
				case 47:
					if (this.ᜍ == Orientation.RIGHTBOT)
					{
						num = 39;
						continue;
					}
					num = 7;
					continue;
				case 48:
					if (this.ᜍ == Orientation.LEFTBOT)
					{
						num = 26;
						continue;
					}
					return 0;
				case 49:
					if (this.ᜍ == Orientation.RIGHTTOP)
					{
						num = 2;
						continue;
					}
					num = 25;
					continue;
				case 50:
					if (this.ᜍ == Orientation.LEFTBOT)
					{
						num = 14;
						continue;
					}
					return 0;
				}
				break;
				IL_0468:
				if (this.ᜍ == Orientation.TOPRIGHT)
				{
					return 3;
				}
				num = 5;
			}
		}
		IL_014B:
		return 2;
		IL_0172:
		return 3;
		IL_0199:
		return 1;
		IL_0235:
		return 3;
		IL_031D:
		if (false)
		{
		}
		return 1;
		IL_034A:
		return 1;
		IL_0375:
		return 1;
		IL_0399:
		return 2;
		IL_03E4:
		return 3;
		IL_04A8:
		return 2;
		IL_04CE:
		return 2;
		IL_04FB:
		return 3;
	}

	// Token: 0x06001E17 RID: 7703 RVA: 0x00175B28 File Offset: 0x00174B28
	private bool ᜉ()
	{
		switch (0)
		{
		default:
		{
			int num = 6;
			for (;;)
			{
				Photometric photometric;
				switch (num)
				{
				case 0:
				{
					short num2;
					if (num2 != 8)
					{
						num = 19;
						continue;
					}
					num = 72;
					continue;
				}
				case 1:
					this.\u1713 = new sprᲕ.ᜂ(sprᲕ.ᜍ);
					num = 10;
					continue;
				case 2:
				{
					short num3;
					if (num3 != 8)
					{
						num = 25;
						continue;
					}
					this.\u1713 = new sprᲕ.ᜂ(sprᲕ.\u1714);
					num = 22;
					continue;
				}
				case 3:
				{
					short num3 = this.ᜊ;
					num = 39;
					continue;
				}
				case 4:
					goto IL_0939;
				case 5:
				{
					short num3;
					if (num3 == 16)
					{
						num = 50;
						continue;
					}
					goto IL_09BD;
				}
				case 7:
					goto IL_01EC;
				case 8:
					goto IL_09B8;
				case 9:
					if (this.ᜊ == 8)
					{
						num = 49;
						continue;
					}
					goto IL_09BD;
				case 10:
					goto IL_0356;
				case 11:
					goto IL_02AE;
				case 12:
					num = 70;
					continue;
				case 13:
					this.\u1713 = new sprᲕ.ᜂ(sprᲕ.ᜋ);
					num = 11;
					continue;
				case 14:
					goto IL_0675;
				case 15:
					num = 63;
					continue;
				case 16:
				{
					short num2;
					if (num2 != 16)
					{
						num = 46;
						continue;
					}
					num = 43;
					continue;
				}
				case 17:
					num = 2;
					continue;
				case 18:
					this.\u1713 = new sprᲕ.ᜂ(sprᲕ.ᜎ);
					num = 36;
					continue;
				case 19:
					num = 16;
					continue;
				case 20:
				{
					int num4;
					switch (num4)
					{
					case 33:
						this.\u1713 = new sprᲕ.ᜂ(sprᲕ.ᜆ);
						num = 33;
						continue;
					case 34:
						this.\u1713 = new sprᲕ.ᜂ(sprᲕ.ᜇ);
						num = 65;
						continue;
					default:
						num = 71;
						continue;
					}
					break;
				}
				case 21:
					if (this.ᜇ())
					{
						num = 29;
						continue;
					}
					goto IL_09BD;
				case 22:
					goto IL_045D;
				case 23:
					if (true)
					{
					}
					num = 74;
					continue;
				case 24:
					goto IL_08ED;
				case 25:
					num = 5;
					continue;
				case 26:
					goto IL_018B;
				case 27:
					if (this.ᜅ())
					{
						num = 32;
						continue;
					}
					goto IL_09BD;
				case 28:
				{
					int num4;
					switch (num4)
					{
					case 17:
						this.\u1713 = new sprᲕ.ᜂ(sprᲕ.ᜂ);
						num = 30;
						continue;
					case 18:
						this.\u1713 = new sprᲕ.ᜂ(sprᲕ.ᜁ);
						num = 47;
						continue;
					default:
						num = 45;
						continue;
					}
					break;
				}
				case 29:
				{
					sprᨌ[] array = this.ᜄ.ᜄ(TiffTag.YCBCRSUBSAMPLING);
					short num5 = array[0].ᜄ();
					short num6 = array[1].ᜄ();
					int num4 = ((int)((ushort)num5) << 4) | (int)((ushort)num6);
					goto IL_0603;
				}
				case 30:
					goto IL_0885;
				case 31:
					goto IL_0862;
				case 32:
					num = 40;
					continue;
				case 33:
					goto IL_03C5;
				case 34:
					goto IL_050F;
				case 35:
					goto IL_0220;
				case 36:
					goto IL_0379;
				case 37:
					if (this.ᜇ == ExtraSample.UNASSALPHA)
					{
						num = 1;
						continue;
					}
					this.\u1713 = new sprᲕ.ᜂ(sprᲕ.ᜏ);
					num = 7;
					continue;
				case 38:
					goto IL_04EC;
				case 39:
				{
					short num3;
					switch (num3)
					{
					case 1:
						this.\u1713 = new sprᲕ.ᜂ(sprᲕ.\u1712);
						num = 26;
						continue;
					case 2:
						this.\u1713 = new sprᲕ.ᜂ(sprᲕ.ᜑ);
						num = 48;
						continue;
					case 3:
						goto IL_09BD;
					case 4:
						this.\u1713 = new sprᲕ.ᜂ(sprᲕ.ᜐ);
						num = 8;
						continue;
					default:
						num = 17;
						continue;
					}
					break;
				}
				case 40:
					if (this.ᜊ == 8)
					{
						num = 55;
						continue;
					}
					goto IL_09BD;
				case 41:
				{
					int num4;
					switch (num4)
					{
					case 65:
						this.\u1713 = new sprᲕ.ᜂ(sprᲕ.ᜃ);
						num = 14;
						continue;
					case 66:
						this.\u1713 = new sprᲕ.ᜂ(sprᲕ.ᜄ);
						num = 61;
						continue;
					case 67:
						goto IL_09BD;
					case 68:
						this.\u1713 = new sprᲕ.ᜂ(sprᲕ.ᜅ);
						num = 69;
						continue;
					default:
						num = 15;
						continue;
					}
					break;
				}
				case 42:
					goto IL_0819;
				case 43:
					if (this.ᜇ == ExtraSample.ASSOCALPHA)
					{
						num = 13;
						continue;
					}
					num = 73;
					continue;
				case 44:
					if (this.ᜅ())
					{
						num = 3;
						continue;
					}
					goto IL_09BD;
				case 45:
					num = 20;
					continue;
				case 46:
					num = 35;
					continue;
				case 47:
					goto IL_0266;
				case 48:
					goto IL_0243;
				case 49:
					num = 21;
					continue;
				case 50:
					this.\u1713 = new sprᲕ.ᜂ(sprᲕ.\u1713);
					num = 4;
					continue;
				case 51:
					if (this.ᜅ())
					{
						num = 12;
						continue;
					}
					goto IL_09BD;
				case 52:
					goto IL_043A;
				case 53:
					this.\u1713 = new sprᲕ.ᜂ(sprᲕ.ᜉ);
					num = 52;
					continue;
				case 54:
					goto IL_055B;
				case 55:
					this.\u1713 = this.ᜆ();
					num = 24;
					continue;
				case 56:
				{
					short num7;
					if (num7 == 8)
					{
						num = 62;
						continue;
					}
					goto IL_09BD;
				}
				case 57:
					goto IL_058F;
				case 58:
					if (this.ᜅ())
					{
						num = 75;
						continue;
					}
					goto IL_09BD;
				case 59:
					num = 56;
					continue;
				case 60:
					num = 66;
					continue;
				case 61:
					goto IL_08D0;
				case 62:
					this.\u1713 = new sprᲕ.ᜂ(sprᲕ.\u1718);
					num = 42;
					continue;
				case 63:
					goto IL_04C9;
				case 64:
					goto IL_0417;
				case 65:
					goto IL_02D1;
				case 66:
					if (this.\u1715 == null)
					{
						num = 53;
						continue;
					}
					this.\u1713 = new sprᲕ.ᜂ(sprᲕ.ᜀ);
					num = 64;
					continue;
				case 67:
					this.\u1713 = new sprᲕ.ᜂ(sprᲕ.ᜊ);
					num = 34;
					continue;
				case 68:
				{
					short num7;
					switch (num7)
					{
					case 1:
						this.\u1713 = new sprᲕ.ᜂ(sprᲕ.\u1715);
						num = 54;
						continue;
					case 2:
						this.\u1713 = new sprᲕ.ᜂ(sprᲕ.\u1716);
						num = 57;
						continue;
					case 3:
						goto IL_09BD;
					case 4:
						this.\u1713 = new sprᲕ.ᜂ(sprᲕ.\u1717);
						num = 31;
						continue;
					default:
						num = 59;
						continue;
					}
					break;
				}
				case 69:
					goto IL_020F;
				case 70:
					if (this.ᜊ == 8)
					{
						num = 60;
						continue;
					}
					goto IL_09BD;
				case 71:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0603;
					default:
						if (false)
						{
						}
						num = 41;
						continue;
					}
					break;
				case 72:
					if (this.ᜇ == ExtraSample.ASSOCALPHA)
					{
						num = 18;
						continue;
					}
					num = 37;
					continue;
				case 73:
					if (this.ᜇ == ExtraSample.UNASSALPHA)
					{
						num = 67;
						continue;
					}
					this.\u1713 = new sprᲕ.ᜂ(sprᲕ.ᜌ);
					num = 38;
					continue;
				case 74:
					goto IL_0995;
				case 75:
				{
					short num7 = this.ᜊ;
					num = 68;
					continue;
				}
				case 76:
					switch (photometric)
					{
					case Photometric.MINISWHITE:
					case Photometric.MINISBLACK:
						num = 44;
						continue;
					case Photometric.RGB:
					{
						short num2 = this.ᜊ;
						num = 0;
						continue;
					}
					case Photometric.PALETTE:
						num = 58;
						continue;
					case Photometric.MASK:
					case (Photometric)7:
						goto IL_09BD;
					case Photometric.SEPARATED:
						num = 51;
						continue;
					case Photometric.YCBCR:
						num = 9;
						continue;
					case Photometric.CIELAB:
						num = 27;
						continue;
					default:
						num = 23;
						continue;
					}
					break;
				}
				this.\u1712 = (this.ᜄ.ᜧ() ? new sprᲕ.ᜀ(sprᲕ.ᜃ) : new sprᲕ.ᜀ(sprᲕ.ᜁ));
				this.\u1713 = null;
				photometric = this.ᜎ;
				num = 76;
				continue;
				IL_0603:
				num = 28;
			}
			IL_018B:
			IL_01EC:
			IL_020F:
			IL_0220:
			IL_0243:
			IL_0266:
			IL_02AE:
			IL_02D1:
			IL_0356:
			IL_0379:
			IL_03C5:
			IL_0417:
			IL_043A:
			IL_045D:
			IL_04C9:
			IL_04EC:
			IL_050F:
			IL_055B:
			IL_058F:
			IL_0675:
			IL_0819:
			IL_0862:
			IL_0885:
			IL_08D0:
			IL_08ED:
			IL_0939:
			IL_0995:
			IL_09B8:
			IL_09BD:
			return this.\u1713 != null;
		}
		}
	}

	// Token: 0x06001E18 RID: 7704 RVA: 0x00176500 File Offset: 0x00175500
	private bool ᜈ()
	{
		switch (0)
		{
		default:
		{
			int num = 19;
			for (;;)
			{
				Photometric photometric;
				switch (num)
				{
				case 0:
					if (this.ᜇ == ExtraSample.UNASSALPHA)
					{
						num = 18;
						continue;
					}
					this.\u1714 = new sprᲕ.ᜁ(sprᲕ.ᜆ);
					num = 29;
					continue;
				case 1:
					if (this.ᜇ == ExtraSample.ASSOCALPHA)
					{
						num = 11;
						continue;
					}
					num = 16;
					continue;
				case 2:
					this.\u1714 = new sprᲕ.ᜁ(sprᲕ.ᜁ);
					num = 26;
					continue;
				case 3:
				{
					sprᨌ[] array = this.ᜄ.ᜄ(TiffTag.YCBCRSUBSAMPLING);
					short num2 = array[0].ᜄ();
					short num3 = array[0].ᜄ();
					int num4 = ((int)((ushort)num2) << 4) | (int)((ushort)num3);
					num = 12;
					continue;
				}
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0212;
					default:
						if (false)
						{
						}
						if (this.ᜊ == 8)
						{
							num = 33;
							continue;
						}
						goto IL_043C;
					}
					break;
				case 5:
				{
					if (photometric != Photometric.RGB)
					{
						num = 13;
						continue;
					}
					short num5 = this.ᜊ;
					num = 20;
					continue;
				}
				case 6:
					goto IL_03EE;
				case 7:
					if (photometric != Photometric.YCBCR)
					{
						num = 25;
						continue;
					}
					num = 4;
					continue;
				case 8:
				{
					short num5;
					if (num5 != 16)
					{
						num = 14;
						continue;
					}
					num = 1;
					continue;
				}
				case 9:
					goto IL_0351;
				case 10:
					goto IL_0411;
				case 11:
					this.\u1714 = new sprᲕ.ᜁ(sprᲕ.ᜂ);
					num = 6;
					continue;
				case 12:
				{
					int num4;
					if (num4 == 17)
					{
						num = 30;
						continue;
					}
					goto IL_043C;
				}
				case 13:
					num = 7;
					continue;
				case 14:
					num = 15;
					continue;
				case 15:
					goto IL_032E;
				case 16:
					if (this.ᜇ == ExtraSample.UNASSALPHA)
					{
						num = 2;
						continue;
					}
					this.\u1714 = new sprᲕ.ᜁ(sprᲕ.ᜃ);
					num = 9;
					continue;
				case 17:
					goto IL_01E4;
				case 18:
					this.\u1714 = new sprᲕ.ᜁ(sprᲕ.ᜄ);
					num = 32;
					continue;
				case 20:
				{
					short num5;
					if (num5 != 8)
					{
						num = 23;
						continue;
					}
					goto IL_0212;
				}
				case 21:
					goto IL_0162;
				case 22:
					if (this.ᜋ == 3)
					{
						num = 28;
						continue;
					}
					goto IL_043C;
				case 23:
					num = 8;
					continue;
				case 24:
					this.\u1714 = new sprᲕ.ᜁ(sprᲕ.ᜅ);
					num = 17;
					continue;
				case 25:
					num = 21;
					continue;
				case 26:
					goto IL_03CE;
				case 27:
					if (this.ᜇ == ExtraSample.ASSOCALPHA)
					{
						num = 24;
						continue;
					}
					num = 0;
					continue;
				case 28:
					num = 31;
					continue;
				case 29:
					goto IL_018D;
				case 30:
					this.\u1714 = new sprᲕ.ᜁ(sprᲕ.ᜀ);
					num = 10;
					continue;
				case 31:
					if (this.ᜇ())
					{
						num = 3;
						continue;
					}
					goto IL_043C;
				case 32:
					goto IL_01C1;
				case 33:
					num = 22;
					continue;
				}
				this.\u1712 = (this.ᜄ.ᜧ() ? new sprᲕ.ᜀ(sprᲕ.ᜂ) : new sprᲕ.ᜀ(sprᲕ.ᜀ));
				this.\u1714 = null;
				photometric = this.ᜎ;
				num = 5;
				continue;
				IL_0212:
				num = 27;
			}
			IL_0162:
			if (true)
			{
			}
			IL_018D:
			IL_01C1:
			IL_01E4:
			IL_032E:
			IL_0351:
			IL_03CE:
			IL_03EE:
			IL_0411:
			IL_043C:
			return this.\u1714 != null;
		}
		}
	}

	// Token: 0x06001E19 RID: 7705 RVA: 0x00176958 File Offset: 0x00175958
	private bool ᜇ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				goto IL_006F;
			case 2:
				if (true)
				{
				}
				this.\u1718 = new spr\u1ACA();
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					num = 1;
					continue;
				}
				break;
			}
			if (this.\u1718 != null)
			{
				break;
			}
			num = 2;
		}
		IL_006F:
		sprᨌ[] array = this.ᜄ.ᜄ(TiffTag.YCBCRCOEFFICIENTS);
		float[] array2 = array[0].ᜈ();
		array = this.ᜄ.ᜄ(TiffTag.REFERENCEBLACKWHITE);
		float[] array3 = array[0].ᜈ();
		this.\u1718.ᜀ(array2, array3);
		return true;
	}

	// Token: 0x06001E1A RID: 7706 RVA: 0x00176A20 File Offset: 0x00175A20
	private sprᲕ.ᜂ ᜆ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (true)
				{
				}
				this.\u1719 = new spr\u21AC();
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					num = 1;
					continue;
				}
				break;
			case 1:
				goto IL_006F;
			}
			if (this.\u1719 != null)
			{
				break;
			}
			num = 0;
		}
		IL_006F:
		sprᨌ[] array = this.ᜄ.ᜄ(TiffTag.WHITEPOINT);
		float[] array2 = array[0].ᜈ();
		float[] array3 = new float[3];
		array3[1] = 100f;
		array3[0] = array2[0] / array2[1] * array3[1];
		array3[2] = (1f - array2[0] - array2[1]) / array2[1] * array3[1];
		this.\u1719.ᜀ(sprᲕ.\u171A, array3);
		return new sprᲕ.ᜂ(sprᲕ.ᜈ);
	}

	// Token: 0x06001E1B RID: 7707 RVA: 0x00176B10 File Offset: 0x00175B10
	private bool ᜅ()
	{
		int num = 2;
		for (;;)
		{
			Photometric photometric = this.ᜎ;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.ᜊ <= 8)
					{
						num2 = 8;
						continue;
					}
					return true;
				case 1:
					if (this.ᜊ != 8)
					{
						num2 = 12;
						continue;
					}
					return true;
				case 2:
					return false;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0136;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						switch (photometric)
						{
						case Photometric.MINISWHITE:
						case Photometric.MINISBLACK:
							num2 = 14;
							continue;
						case Photometric.RGB:
						case Photometric.SEPARATED:
						case Photometric.YCBCR:
							num2 = 1;
							continue;
						case Photometric.PALETTE:
							num2 = 15;
							continue;
						case Photometric.MASK:
							return true;
						default:
							num2 = 9;
							continue;
						}
						break;
					}
					break;
				case 4:
					goto IL_01D7;
				case 5:
					return true;
				case 6:
					this.ᜂ();
					num2 = 4;
					continue;
				case 7:
					goto IL_0136;
				case 8:
					num2 = 16;
					continue;
				case 9:
					num2 = 5;
					continue;
				case 10:
					return false;
				case 11:
					goto IL_01D7;
				case 12:
					num2 = 7;
					continue;
				case 13:
					return false;
				case 14:
					if (!this.ᜄ())
					{
						num2 = 13;
						continue;
					}
					return true;
				case 15:
					if (this.ᜃ() == 16)
					{
						num2 = 6;
						continue;
					}
					sprὋ.ᜀ(this.ᜄ, this.ᜄ.ᜮ, this.ᜄ.ᜏ(), PdfNamedAction.b("셿\uf181\uf783\uf385\ue587\ue389\ue28b\ue98d낏ꪑ릓\uf495\uf197\uee99벛ﶝ쾟캡쮣풥얧쮩\udcab", num), new object[0]);
					num2 = 11;
					continue;
				case 16:
					if (!this.ᜁ())
					{
						num2 = 2;
						continue;
					}
					return true;
				}
				break;
				IL_0136:
				if (!this.ᜄ())
				{
					num2 = 10;
					continue;
				}
				return true;
				IL_01D7:
				num2 = 0;
			}
		}
		return false;
	}

	// Token: 0x06001E1C RID: 7708 RVA: 0x00176D20 File Offset: 0x00175D20
	private bool ᜄ()
	{
		for (;;)
		{
			IL_0064:
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_022B:
				num = 9;
				break;
			case 1:
				goto IL_0084;
			default:
				goto IL_0084;
			}
			int num3;
			for (;;)
			{
				IL_0002:
				switch (num)
				{
				case 0:
					goto IL_0209;
				case 1:
				{
					if (true)
					{
					}
					int num2 = 0;
					num = 0;
					continue;
				}
				case 2:
					if (this.ᜊ == 16)
					{
						num = 16;
						continue;
					}
					goto IL_0138;
				case 3:
					num = 22;
					continue;
				case 4:
				{
					int num2;
					if (num2 > num3)
					{
						num = 13;
						continue;
					}
					this.\u1715[num2] = (byte)((num3 - num2) * 255 / num3);
					num2++;
					num = 8;
					continue;
				}
				case 5:
					goto IL_0115;
				case 6:
				{
					int num4;
					if (num4 > num3)
					{
						num = 18;
						continue;
					}
					this.\u1715[num4] = (byte)(num4 * 255 / num3);
					num4++;
					num = 12;
					continue;
				}
				case 7:
					return true;
				case 8:
					goto IL_0209;
				case 9:
					goto IL_0138;
				case 10:
					return false;
				case 11:
					if (!this.ᜀ())
					{
						num = 10;
						continue;
					}
					this.\u1715 = null;
					num = 7;
					continue;
				case 12:
					goto IL_00E4;
				case 13:
					num = 15;
					continue;
				case 14:
					goto IL_00E4;
				case 15:
					goto IL_016E;
				case 16:
					goto IL_00BB;
				case 17:
					num = 19;
					continue;
				case 18:
					goto IL_016E;
				case 19:
					if (this.ᜎ != Photometric.MINISBLACK)
					{
						num = 3;
						continue;
					}
					goto IL_0115;
				case 20:
					if (this.ᜊ <= 16)
					{
						num = 17;
						continue;
					}
					return true;
				case 21:
				{
					if (this.ᜎ == Photometric.MINISWHITE)
					{
						num = 1;
						continue;
					}
					int num4 = 0;
					num = 14;
					continue;
				}
				case 22:
					if (this.ᜎ == Photometric.MINISWHITE)
					{
						num = 5;
						continue;
					}
					return true;
				}
				goto IL_0064;
				IL_00E4:
				num = 6;
				continue;
				IL_0115:
				num = 11;
				continue;
				IL_0138:
				this.\u1715 = new byte[num3 + 1];
				num = 21;
				continue;
				IL_016E:
				num = 20;
				continue;
				IL_0209:
				num = 4;
			}
			IL_00BB:
			num3 = 255;
			goto IL_022B;
			IL_0084:
			if (false)
			{
			}
			num3 = (1 << (int)this.ᜊ) - 1;
			num = 2;
			goto IL_0002;
		}
		return false;
	}

	// Token: 0x06001E1D RID: 7709 RVA: 0x00176FA0 File Offset: 0x00175FA0
	private int ᜃ()
	{
		for (;;)
		{
			IL_0000:
			if (true)
			{
			}
			switch (0)
			{
			default:
				for (;;)
				{
					int num = 0;
					int num2 = 0;
					int num3 = 0;
					int num4 = 1 << (int)this.ᜊ;
					int num5 = 2;
					for (;;)
					{
						switch (num5)
						{
						case 0:
							num5 = 3;
							continue;
						case 1:
							if (this.ᜑ[num3] >= 256)
							{
								num5 = 9;
								continue;
							}
							num++;
							num2++;
							num3++;
							num5 = 8;
							continue;
						case 2:
							goto IL_00F6;
						case 3:
							if (this.ᜐ[num2] < 256)
							{
								num5 = 5;
								continue;
							}
							return 16;
						case 4:
							if (this.ᜏ[num] < 256)
							{
								num5 = 0;
								continue;
							}
							return 16;
						case 5:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0000;
							default:
								if (false)
								{
								}
								num5 = 1;
								continue;
							}
							break;
						case 6:
							return 8;
						case 7:
							if (num4-- <= 0)
							{
								num5 = 6;
								continue;
							}
							num5 = 4;
							continue;
						case 8:
							goto IL_00F6;
						case 9:
							goto IL_00CB;
						}
						break;
						IL_00F6:
						num5 = 7;
					}
				}
				break;
			}
		}
		IL_00CB:
		return 16;
	}

	// Token: 0x06001E1E RID: 7710 RVA: 0x001770F8 File Offset: 0x001760F8
	private void ᜂ()
	{
		for (;;)
		{
			int num = (1 << (int)this.ᜊ) - 1;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0038;
				case 1:
					if (true)
					{
					}
					goto IL_0038;
				case 2:
					if (num < 0)
					{
						num2 = 3;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						this.ᜏ[num] = (short)(this.ᜏ[num] >> 8);
						this.ᜐ[num] = (short)(this.ᜐ[num] >> 8);
						this.ᜑ[num] = (short)(this.ᜑ[num] >> 8);
						num--;
						num2 = 0;
						continue;
					}
					break;
				case 3:
					return;
				}
				break;
				IL_0038:
				num2 = 2;
			}
		}
	}

	// Token: 0x06001E1F RID: 7711 RVA: 0x001771C4 File Offset: 0x001761C4
	private bool ᜁ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = (int)(8 / this.ᜊ);
				this.\u1717 = new int[256][];
				int num2 = 0;
				int num3 = 9;
				for (;;)
				{
					int num4;
					switch (num3)
					{
					case 0:
						num4 = 0;
						num3 = 12;
						continue;
					case 1:
						goto IL_0157;
					case 2:
						goto IL_0157;
					case 3:
						goto IL_0157;
					case 4:
						goto IL_0169;
					case 5:
						goto IL_0157;
					case 6:
						if (num2 >= 256)
						{
							num3 = 0;
							continue;
						}
						this.\u1717[num2] = new int[num];
						num2++;
						num3 = 4;
						continue;
					case 7:
						num3 = 1;
						continue;
					case 8:
					{
						short num5;
						if (num5 != 8)
						{
							num3 = 7;
							continue;
						}
						int num6;
						this.ᜁ(num4, num4, ref num6);
						num3 = 3;
						continue;
					}
					case 9:
						goto IL_0169;
					case 10:
					{
						short num5;
						switch (num5)
						{
						case 1:
						{
							int num6;
							this.ᜁ(num4 >> 7, num4, ref num6);
							this.ᜁ((num4 >> 6) & 1, num4, ref num6);
							this.ᜁ((num4 >> 5) & 1, num4, ref num6);
							this.ᜁ((num4 >> 4) & 1, num4, ref num6);
							this.ᜁ((num4 >> 3) & 1, num4, ref num6);
							this.ᜁ((num4 >> 2) & 1, num4, ref num6);
							this.ᜁ((num4 >> 1) & 1, num4, ref num6);
							this.ᜁ(num4 & 1, num4, ref num6);
							num3 = 5;
							continue;
						}
						case 2:
						{
							int num6;
							this.ᜁ(num4 >> 6, num4, ref num6);
							this.ᜁ((num4 >> 4) & 3, num4, ref num6);
							this.ᜁ((num4 >> 2) & 3, num4, ref num6);
							this.ᜁ(num4 & 3, num4, ref num6);
							num3 = 16;
							continue;
						}
						case 3:
							goto IL_0157;
						case 4:
						{
							int num6;
							this.ᜁ(num4 >> 4, num4, ref num6);
							this.ᜁ(num4 & 15, num4, ref num6);
							num3 = 2;
							continue;
						}
						default:
							num3 = 15;
							continue;
						}
						break;
					}
					case 11:
					{
						if (num4 >= 256)
						{
							num3 = 14;
							continue;
						}
						if (true)
						{
						}
						int num6 = 0;
						short num5 = this.ᜊ;
						num3 = 10;
						continue;
					}
					case 12:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_015B;
						default:
							if (false)
							{
							}
							goto IL_01D0;
						}
						break;
					case 13:
						goto IL_01D0;
					case 14:
						return true;
					case 15:
						num3 = 8;
						continue;
					case 16:
						goto IL_0157;
					}
					break;
					IL_015B:
					num3 = 13;
					continue;
					IL_0157:
					num4++;
					goto IL_015B;
					IL_0169:
					num3 = 6;
					continue;
					IL_01D0:
					num3 = 11;
				}
			}
			return true;
		}
	}

	// Token: 0x06001E20 RID: 7712 RVA: 0x00177490 File Offset: 0x00176490
	private bool ᜀ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = (int)(8 / this.ᜊ);
				int num2 = 8;
				for (;;)
				{
					int num3;
					int num4;
					int num6;
					switch (num2)
					{
					case 0:
						goto IL_01D8;
					case 1:
						num2 = 15;
						continue;
					case 2:
					{
						if (num3 >= 256)
						{
							num2 = 4;
							continue;
						}
						num4 = 0;
						short num5 = this.ᜊ;
						num2 = 7;
						continue;
					}
					case 3:
						if (num6 >= 256)
						{
							num2 = 9;
							continue;
						}
						this.\u1716[num6] = new int[num];
						num6++;
						num2 = 14;
						continue;
					case 4:
						return true;
					case 5:
						goto IL_0225;
					case 6:
						goto IL_024A;
					case 7:
					{
						short num5;
						switch (num5)
						{
						case 1:
							this.ᜀ(num3 >> 7, num3, ref num4);
							this.ᜀ((num3 >> 6) & 1, num3, ref num4);
							this.ᜀ((num3 >> 5) & 1, num3, ref num4);
							this.ᜀ((num3 >> 4) & 1, num3, ref num4);
							this.ᜀ((num3 >> 3) & 1, num3, ref num4);
							this.ᜀ((num3 >> 2) & 1, num3, ref num4);
							this.ᜀ((num3 >> 1) & 1, num3, ref num4);
							this.ᜀ(num3 & 1, num3, ref num4);
							num2 = 13;
							continue;
						case 2:
							if (true)
							{
							}
							this.ᜀ(num3 >> 6, num3, ref num4);
							this.ᜀ((num3 >> 4) & 3, num3, ref num4);
							this.ᜀ((num3 >> 2) & 3, num3, ref num4);
							this.ᜀ(num3 & 3, num3, ref num4);
							num2 = 16;
							continue;
						case 3:
							goto IL_024A;
						case 4:
							this.ᜀ(num3 >> 4, num3, ref num4);
							this.ᜀ(num3 & 15, num3, ref num4);
							num2 = 10;
							continue;
						default:
							num2 = 1;
							continue;
						}
						break;
					}
					case 8:
						if (num == 0)
						{
							num2 = 18;
							continue;
						}
						goto IL_0131;
					case 9:
						num3 = 0;
						num2 = 0;
						continue;
					case 10:
						goto IL_024A;
					case 11:
						goto IL_01D8;
					case 12:
						num2 = 20;
						continue;
					case 13:
						goto IL_024A;
					case 14:
						goto IL_0225;
					case 15:
					{
						short num5;
						if (num5 != 8)
						{
							num2 = 12;
							continue;
						}
						goto IL_0116;
					}
					case 16:
						goto IL_024A;
					case 17:
						goto IL_0329;
					case 18:
						num = 1;
						num2 = 19;
						continue;
					case 19:
						goto IL_0131;
					case 20:
					{
						short num5;
						if (num5 == 16)
						{
							goto IL_0116;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0329;
						default:
							if (false)
							{
							}
							num2 = 17;
							continue;
						}
						break;
					}
					case 21:
						goto IL_024A;
					}
					break;
					IL_0116:
					this.ᜀ(num3, num3, ref num4);
					num2 = 21;
					continue;
					IL_0131:
					this.\u1716 = new int[256][];
					num6 = 0;
					num2 = 5;
					continue;
					IL_01D8:
					num2 = 2;
					continue;
					IL_0225:
					num2 = 3;
					continue;
					IL_024A:
					num3++;
					num2 = 11;
					continue;
					IL_0329:
					num2 = 6;
				}
			}
			return true;
		}
	}

	// Token: 0x06001E21 RID: 7713 RVA: 0x001777CC File Offset: 0x001767CC
	private void ᜀ(out int A_0, int A_1, int A_2, int A_3)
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
		int num;
		int num2;
		int num3;
		this.\u1718.ᜀ(A_1, A_2, A_3, out num, out num2, out num3);
		A_0 = sprᲕ.ᜀ(num, num2, num3);
	}

	// Token: 0x06001E22 RID: 7714 RVA: 0x00177828 File Offset: 0x00176828
	private static void \u1718(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, byte[] A_8, int A_9, int A_10)
	{
		for (;;)
		{
			int[][] u = A_0.\u1717;
			int num = (int)A_0.ᜋ;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0095;
				case 1:
					A_2 += A_3;
					A_9 += A_10;
					num2 = 3;
					continue;
				case 2:
					if (A_4-- <= 0)
					{
						num2 = 1;
						continue;
					}
					A_1[A_2] = u[(int)A_8[A_9]][0];
					A_2++;
					A_9 += num;
					num2 = 5;
					continue;
				case 3:
					goto IL_0095;
				case 4:
					if (A_7-- <= 0)
					{
						goto IL_00C6;
					}
					A_4 = A_6;
					num2 = 7;
					continue;
				case 5:
					goto IL_0060;
				case 6:
					return;
				case 7:
					if (true)
					{
					}
					goto IL_0060;
				}
				break;
				IL_0060:
				num2 = 2;
				continue;
				IL_0095:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00C6:
					num2 = 6;
					break;
				default:
					if (false)
					{
					}
					num2 = 4;
					break;
				}
			}
		}
	}

	// Token: 0x06001E23 RID: 7715 RVA: 0x00177930 File Offset: 0x00176930
	private static void \u1717(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, byte[] A_8, int A_9, int A_10)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int[][] u = A_0.\u1717;
				A_10 /= 2;
				int num = 14;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0092;
					case 1:
					{
						if (A_7-- <= 0)
						{
							num = 10;
							continue;
						}
						int[] array = null;
						int num2 = A_6;
						num = 7;
						continue;
					}
					case 2:
					{
						int num2;
						if (num2 < 2)
						{
							num = 3;
							continue;
						}
						int[] array = u[(int)A_8[A_9]];
						A_9++;
						int num3 = 0;
						num = 8;
						continue;
					}
					case 3:
						if (true)
						{
						}
						num = 5;
						continue;
					case 4:
						goto IL_0173;
					case 5:
					{
						int num2;
						if (num2 != 0)
						{
							num = 13;
							continue;
						}
						goto IL_00D1;
					}
					case 6:
					{
						int num3;
						if (num3 >= 2)
						{
							num = 12;
							continue;
						}
						int[] array;
						A_1[A_2] = array[num3];
						A_2++;
						num3++;
						num = 4;
						continue;
					}
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0092;
						default:
							if (false)
							{
							}
							goto IL_0092;
						}
						break;
					case 8:
						goto IL_0173;
					case 9:
						goto IL_0145;
					case 10:
						return;
					case 11:
						goto IL_00D1;
					case 12:
					{
						int num2;
						num2 -= 2;
						num = 0;
						continue;
					}
					case 13:
					{
						int[] array = u[(int)A_8[A_9]];
						A_9++;
						A_1[A_2] = array[0];
						A_2++;
						num = 11;
						continue;
					}
					case 14:
						goto IL_0145;
					}
					break;
					IL_0092:
					num = 2;
					continue;
					IL_00D1:
					A_2 += A_3;
					A_9 += A_10;
					num = 9;
					continue;
					IL_0145:
					num = 1;
					continue;
					IL_0173:
					num = 6;
				}
			}
			return;
		}
	}

	// Token: 0x06001E24 RID: 7716 RVA: 0x00177B00 File Offset: 0x00176B00
	private static void \u1716(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, byte[] A_8, int A_9, int A_10)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int[][] u = A_0.\u1717;
				A_10 /= 4;
				int num = 7;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						int num2 = 0;
						num = 12;
						continue;
					}
					case 1:
						goto IL_01BC;
					case 2:
					{
						int num3;
						if (num3 > 0)
						{
							num = 0;
							continue;
						}
						goto IL_01DD;
					}
					case 3:
					{
						int num2;
						int num3;
						if (num2 >= num3)
						{
							num = 15;
							continue;
						}
						int[] array;
						A_1[A_2] = array[num2];
						A_2++;
						num2++;
						num = 18;
						continue;
					}
					case 4:
						goto IL_0240;
					case 5:
						goto IL_023E;
					case 6:
					{
						int num4;
						if (num4 >= 4)
						{
							num = 21;
							continue;
						}
						int[] array;
						A_1[A_2] = array[num4];
						A_2++;
						num4++;
						num = 13;
						continue;
					}
					case 7:
						goto IL_0171;
					case 8:
					{
						int[] array = u[(int)A_8[A_9]];
						A_9++;
						num = 16;
						continue;
					}
					case 9:
					{
						if (A_7-- <= 0)
						{
							num = 14;
							continue;
						}
						int[] array = null;
						int num3 = A_6;
						num = 5;
						continue;
					}
					case 10:
					{
						int num3;
						if (num3 < 4)
						{
							num = 19;
							continue;
						}
						int[] array = u[(int)A_8[A_9]];
						A_9++;
						int num4 = 0;
						num = 1;
						continue;
					}
					case 11:
						goto IL_0171;
					case 12:
						goto IL_0109;
					case 13:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_023E;
						default:
							if (false)
							{
							}
							goto IL_01BC;
						}
						break;
					case 14:
						return;
					case 15:
						goto IL_01DD;
					case 16:
					{
						int num3;
						if (num3 <= 3)
						{
							num = 20;
							continue;
						}
						goto IL_01DD;
					}
					case 17:
					{
						int num3;
						if (num3 > 0)
						{
							num = 8;
							continue;
						}
						goto IL_01DD;
					}
					case 18:
						if (true)
						{
						}
						goto IL_0109;
					case 19:
						num = 17;
						continue;
					case 20:
						num = 2;
						continue;
					case 21:
					{
						int num3;
						num3 -= 4;
						num = 4;
						continue;
					}
					}
					break;
					IL_0109:
					num = 3;
					continue;
					IL_0171:
					num = 9;
					continue;
					IL_01BC:
					num = 6;
					continue;
					IL_01DD:
					A_2 += A_3;
					A_9 += A_10;
					num = 11;
					continue;
					IL_0240:
					num = 10;
					continue;
					IL_023E:
					goto IL_0240;
				}
			}
			return;
		}
	}

	// Token: 0x06001E25 RID: 7717 RVA: 0x00177D7C File Offset: 0x00176D7C
	private static void \u1715(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, byte[] A_8, int A_9, int A_10)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int[][] u = A_0.\u1717;
				A_10 /= 8;
				int num = 18;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0110;
					case 1:
						goto IL_024B;
					case 2:
					{
						if (A_7-- <= 0)
						{
							num = 17;
							continue;
						}
						int num2 = 0;
						int num3 = A_6;
						num = 1;
						continue;
					}
					case 3:
					{
						int num4;
						if (num4 >= 8)
						{
							num = 20;
							continue;
						}
						int num2;
						int[] array;
						A_1[A_2++] = array[num2++];
						num4++;
						num = 7;
						continue;
					}
					case 4:
					{
						int[] array = u[(int)A_8[A_9++]];
						int num2 = 0;
						num = 16;
						continue;
					}
					case 5:
						goto IL_0110;
					case 6:
						num = 21;
						continue;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_024B;
						default:
							if (false)
							{
							}
							goto IL_01C8;
						}
						break;
					case 8:
						goto IL_024D;
					case 9:
						goto IL_017D;
					case 10:
					{
						int num5 = 0;
						num = 5;
						continue;
					}
					case 11:
						if (true)
						{
						}
						goto IL_01EA;
					case 12:
					{
						int num3;
						if (num3 < 8)
						{
							num = 14;
							continue;
						}
						int[] array = u[(int)A_8[A_9++]];
						int num2 = 0;
						int num4 = 0;
						num = 19;
						continue;
					}
					case 13:
					{
						int num3;
						if (num3 > 0)
						{
							num = 4;
							continue;
						}
						goto IL_01EA;
					}
					case 14:
						num = 13;
						continue;
					case 15:
					{
						int num3;
						int num5;
						if (num5 >= num3)
						{
							num = 11;
							continue;
						}
						int num2;
						int[] array;
						A_1[A_2++] = array[num2++];
						num5++;
						num = 0;
						continue;
					}
					case 16:
					{
						int num3;
						if (num3 <= 7)
						{
							num = 6;
							continue;
						}
						goto IL_01EA;
					}
					case 17:
						return;
					case 18:
						goto IL_017D;
					case 19:
						goto IL_01C8;
					case 20:
					{
						int num3;
						num3 -= 8;
						num = 8;
						continue;
					}
					case 21:
					{
						int num3;
						if (num3 > 0)
						{
							num = 10;
							continue;
						}
						goto IL_01EA;
					}
					}
					break;
					IL_0110:
					num = 15;
					continue;
					IL_017D:
					num = 2;
					continue;
					IL_01C8:
					num = 3;
					continue;
					IL_01EA:
					A_2 += A_3;
					A_9 += A_10;
					num = 9;
					continue;
					IL_024D:
					num = 12;
					continue;
					IL_024B:
					goto IL_024D;
				}
			}
			return;
		}
	}

	// Token: 0x06001E26 RID: 7718 RVA: 0x00178004 File Offset: 0x00177004
	private static void \u1714(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, byte[] A_8, int A_9, int A_10)
	{
		for (;;)
		{
			int num = (int)A_0.ᜋ;
			int[][] u = A_0.\u1716;
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0095;
				case 1:
					return;
				case 2:
					goto IL_0060;
				case 3:
					A_2 += A_3;
					A_9 += A_10;
					num2 = 0;
					continue;
				case 4:
					goto IL_0060;
				case 5:
					goto IL_0095;
				case 6:
					if (A_7-- <= 0)
					{
						goto IL_00C6;
					}
					A_4 = A_6;
					num2 = 4;
					continue;
				case 7:
					if (true)
					{
					}
					if (A_4-- <= 0)
					{
						num2 = 3;
						continue;
					}
					A_1[A_2] = u[(int)A_8[A_9]][0];
					A_2++;
					A_9 += num;
					num2 = 2;
					continue;
				}
				break;
				IL_0060:
				num2 = 7;
				continue;
				IL_0095:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00C6:
					num2 = 1;
					break;
				default:
					if (false)
					{
					}
					num2 = 6;
					break;
				}
			}
		}
	}

	// Token: 0x06001E27 RID: 7719 RVA: 0x0017810C File Offset: 0x0017710C
	private static void \u1713(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, byte[] A_8, int A_9, int A_10)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = (int)A_0.ᜋ;
				int[][] u = A_0.\u1716;
				if (true)
				{
				}
				int num2 = 7;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0072;
					case 1:
						goto IL_0072;
					case 2:
						A_2 += A_3;
						A_9 += A_10;
						num2 = 3;
						continue;
					case 3:
						goto IL_00DB;
					case 4:
						return;
					case 5:
					{
						if (A_4-- <= 0)
						{
							num2 = 2;
							continue;
						}
						short[] array;
						int num3;
						A_1[A_2] = u[((int)array[num3] & 65535) >> 8][0];
						A_2++;
						A_9 += 2 * num;
						num3 += num;
						num2 = 1;
						continue;
					}
					case 6:
						if (A_7-- > 0)
						{
							short[] array = sprὋ.ᜂ(A_8, A_9, A_8.Length - A_9);
							int num3 = 0;
							A_4 = A_6;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								num2 = 0;
								continue;
							}
						}
						num2 = 4;
						continue;
					case 7:
						goto IL_00DB;
					}
					break;
					IL_0072:
					num2 = 5;
					continue;
					IL_00DB:
					num2 = 6;
				}
			}
			return;
		}
	}

	// Token: 0x06001E28 RID: 7720 RVA: 0x0017824C File Offset: 0x0017724C
	private static void \u1712(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, byte[] A_8, int A_9, int A_10)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int[][] u = A_0.\u1716;
				A_10 /= 8;
				int num = 6;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						int num2;
						if (num2 >= 8)
						{
							num = 10;
							continue;
						}
						int[] array;
						A_1[A_2] = array[num2];
						A_2++;
						num2++;
						num = 9;
						continue;
					}
					case 1:
						goto IL_0109;
					case 2:
					{
						int num3;
						if (num3 > 0)
						{
							num = 11;
							continue;
						}
						goto IL_01DD;
					}
					case 3:
					{
						int[] array = u[(int)A_8[A_9]];
						A_9++;
						num = 16;
						continue;
					}
					case 4:
						return;
					case 5:
					{
						int num3;
						if (num3 < 8)
						{
							num = 13;
							continue;
						}
						int[] array = u[(int)A_8[A_9]];
						A_9++;
						int num2 = 0;
						num = 17;
						continue;
					}
					case 6:
						goto IL_0171;
					case 7:
						if (true)
						{
						}
						goto IL_01DD;
					case 8:
						goto IL_0171;
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_023E;
						default:
							if (false)
							{
							}
							goto IL_01BC;
						}
						break;
					case 10:
					{
						int num3;
						num3 -= 8;
						num = 20;
						continue;
					}
					case 11:
					{
						int num4 = 0;
						num = 12;
						continue;
					}
					case 12:
						goto IL_0109;
					case 13:
						num = 18;
						continue;
					case 14:
					{
						int num3;
						int num4;
						if (num4 >= num3)
						{
							num = 7;
							continue;
						}
						int[] array;
						A_1[A_2] = array[num4];
						A_2++;
						num4++;
						num = 1;
						continue;
					}
					case 15:
						goto IL_023E;
					case 16:
					{
						int num3;
						if (num3 <= 7)
						{
							num = 21;
							continue;
						}
						goto IL_01DD;
					}
					case 17:
						goto IL_01BC;
					case 18:
					{
						int num3;
						if (num3 > 0)
						{
							num = 3;
							continue;
						}
						goto IL_01DD;
					}
					case 19:
					{
						if (A_7-- <= 0)
						{
							num = 4;
							continue;
						}
						int[] array = null;
						int num3 = A_6;
						num = 15;
						continue;
					}
					case 20:
						goto IL_0240;
					case 21:
						num = 2;
						continue;
					}
					break;
					IL_0109:
					num = 14;
					continue;
					IL_0171:
					num = 19;
					continue;
					IL_01BC:
					num = 0;
					continue;
					IL_01DD:
					A_2 += A_3;
					A_9 += A_10;
					num = 8;
					continue;
					IL_0240:
					num = 5;
					continue;
					IL_023E:
					goto IL_0240;
				}
			}
			return;
		}
	}

	// Token: 0x06001E29 RID: 7721 RVA: 0x001784C8 File Offset: 0x001774C8
	private static void ᜑ(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, byte[] A_8, int A_9, int A_10)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int[][] u = A_0.\u1716;
				A_10 /= 4;
				int num = 0;
				for (;;)
				{
					int num4;
					int[] array;
					switch (num)
					{
					case 0:
						goto IL_0173;
					case 1:
					{
						int num2;
						if (num2 <= 3)
						{
							num = 19;
							continue;
						}
						goto IL_01DF;
					}
					case 2:
					{
						int num2;
						if (num2 > 0)
						{
							num = 20;
							continue;
						}
						goto IL_01DF;
					}
					case 3:
						return;
					case 4:
					{
						int num3 = 0;
						num = 21;
						continue;
					}
					case 5:
					{
						int num2;
						num2 -= 4;
						num = 7;
						continue;
					}
					case 6:
						goto IL_01DF;
					case 7:
						goto IL_024A;
					case 8:
						if (num4 >= 4)
						{
							num = 5;
							continue;
						}
						A_1[A_2] = array[num4];
						A_2++;
						num4++;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0135;
						default:
							if (false)
							{
							}
							num = 9;
							continue;
						}
						break;
					case 9:
						goto IL_01BE;
					case 10:
					{
						int num2;
						int num3;
						if (num3 >= num2)
						{
							num = 6;
							continue;
						}
						A_1[A_2] = array[num3];
						A_2++;
						num3++;
						num = 17;
						continue;
					}
					case 11:
						goto IL_0173;
					case 12:
						num = 2;
						continue;
					case 13:
					{
						if (A_7-- <= 0)
						{
							num = 3;
							continue;
						}
						array = null;
						int num2 = A_6;
						num = 16;
						continue;
					}
					case 14:
						goto IL_01BE;
					case 15:
					{
						if (true)
						{
						}
						int num2;
						if (num2 > 0)
						{
							num = 4;
							continue;
						}
						goto IL_01DF;
					}
					case 16:
						goto IL_024A;
					case 17:
						goto IL_0109;
					case 18:
					{
						int num2;
						if (num2 < 4)
						{
							num = 12;
							continue;
						}
						goto IL_0135;
					}
					case 19:
						num = 15;
						continue;
					case 20:
						array = u[(int)A_8[A_9]];
						A_9++;
						num = 1;
						continue;
					case 21:
						goto IL_0109;
					}
					break;
					IL_0109:
					num = 10;
					continue;
					IL_0135:
					array = u[(int)A_8[A_9]];
					A_9++;
					num4 = 0;
					num = 14;
					continue;
					IL_0173:
					num = 13;
					continue;
					IL_01BE:
					num = 8;
					continue;
					IL_01DF:
					A_2 += A_3;
					A_9 += A_10;
					num = 11;
					continue;
					IL_024A:
					num = 18;
				}
			}
			return;
		}
	}

	// Token: 0x06001E2A RID: 7722 RVA: 0x00178744 File Offset: 0x00177744
	private static void ᜐ(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, byte[] A_8, int A_9, int A_10)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int[][] u = A_0.\u1716;
				A_10 /= 2;
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_009F;
					case 1:
						return;
					case 2:
						num = 10;
						continue;
					case 3:
						goto IL_0147;
					case 4:
					{
						int num2;
						if (num2 < 2)
						{
							num = 2;
							continue;
						}
						int[] array = u[(int)A_8[A_9]];
						A_9++;
						int num3 = 0;
						num = 9;
						continue;
					}
					case 5:
						goto IL_0147;
					case 6:
						goto IL_009F;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
						{
							if (false)
							{
							}
							int[] array = u[(int)A_8[A_9]];
							A_9++;
							A_1[A_2] = array[0];
							A_2++;
							num = 11;
							continue;
						}
						}
						break;
					case 8:
					{
						int num3;
						if (num3 >= 2)
						{
							num = 13;
							continue;
						}
						int[] array;
						A_1[A_2] = array[num3];
						A_2++;
						num3++;
						if (true)
						{
						}
						num = 14;
						continue;
					}
					case 9:
						goto IL_016B;
					case 10:
					{
						int num2;
						if (num2 != 0)
						{
							num = 7;
							continue;
						}
						goto IL_00DE;
					}
					case 11:
						goto IL_00DE;
					case 12:
					{
						if (A_7-- <= 0)
						{
							num = 1;
							continue;
						}
						int[] array = null;
						int num2 = A_6;
						num = 6;
						continue;
					}
					case 13:
					{
						int num2;
						num2 -= 2;
						num = 0;
						continue;
					}
					case 14:
						goto IL_016B;
					}
					break;
					IL_009F:
					num = 4;
					continue;
					IL_00DE:
					A_2 += A_3;
					A_9 += A_10;
					num = 5;
					continue;
					IL_0147:
					num = 12;
					continue;
					IL_016B:
					num = 8;
				}
			}
			return;
		}
	}

	// Token: 0x06001E2B RID: 7723 RVA: 0x00178914 File Offset: 0x00177914
	private static void ᜏ(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, byte[] A_8, int A_9, int A_10)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = (int)A_0.ᜋ;
				A_10 *= num;
				int num2 = 17;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 10;
						continue;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01FB;
						default:
							if (false)
							{
							}
							goto IL_0260;
						}
						break;
					case 2:
						goto IL_0103;
					case 3:
						goto IL_01E3;
					case 4:
					{
						int num4;
						int num3 = num4;
						num2 = 18;
						continue;
					}
					case 5:
					{
						int num4;
						if (num4 > 0)
						{
							num2 = 4;
							continue;
						}
						goto IL_01E3;
					}
					case 6:
						num2 = 5;
						continue;
					case 7:
					{
						int num4;
						num4 -= 8;
						num2 = 1;
						continue;
					}
					case 8:
						goto IL_0260;
					case 9:
						num2 = 13;
						continue;
					case 10:
					{
						int num4;
						if (num4 > 0)
						{
							num2 = 9;
							continue;
						}
						goto IL_01E3;
					}
					case 11:
						goto IL_01C2;
					case 12:
					{
						if (A_7-- <= 0)
						{
							num2 = 21;
							continue;
						}
						int num4 = A_6;
						num2 = 8;
						continue;
					}
					case 13:
					{
						int num4;
						if (num4 <= 7)
						{
							num2 = 6;
							continue;
						}
						goto IL_01E3;
					}
					case 14:
						goto IL_01FB;
					case 15:
					{
						int num3;
						if (num3 <= 0)
						{
							num2 = 3;
							continue;
						}
						A_1[A_2] = sprᲕ.ᜀ((int)A_8[A_9], (int)A_8[A_9 + 1], (int)A_8[A_9 + 2]);
						A_2++;
						A_9 += num;
						num3--;
						num2 = 2;
						continue;
					}
					case 16:
					{
						int num4;
						if (num4 < 8)
						{
							num2 = 0;
							continue;
						}
						int num5 = 0;
						num2 = 11;
						continue;
					}
					case 17:
						goto IL_016F;
					case 18:
						goto IL_0103;
					case 19:
					{
						int num5;
						if (num5 >= 8)
						{
							num2 = 7;
							continue;
						}
						A_1[A_2] = sprᲕ.ᜀ((int)A_8[A_9], (int)A_8[A_9 + 1], (int)A_8[A_9 + 2]);
						A_2++;
						A_9 += num;
						num5++;
						num2 = 20;
						continue;
					}
					case 20:
						goto IL_01C2;
					case 21:
						goto IL_0194;
					}
					break;
					IL_0103:
					num2 = 15;
					continue;
					IL_016F:
					num2 = 12;
					continue;
					IL_01FB:
					goto IL_016F;
					IL_01C2:
					num2 = 19;
					continue;
					IL_01E3:
					A_2 += A_3;
					A_9 += A_10;
					num2 = 14;
					continue;
					IL_0260:
					num2 = 16;
				}
			}
			IL_0194:
			if (true)
			{
			}
			return;
		}
	}

	// Token: 0x06001E2C RID: 7724 RVA: 0x00178BA8 File Offset: 0x00177BA8
	private static void ᜎ(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, byte[] A_8, int A_9, int A_10)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = (int)A_0.ᜋ;
				A_10 *= num;
				int num2 = 7;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_026E;
					case 1:
						return;
					case 2:
						goto IL_01F1;
					case 3:
					{
						int num3;
						if (num3 >= 8)
						{
							num2 = 10;
							continue;
						}
						A_1[A_2] = sprᲕ.ᜀ((int)A_8[A_9], (int)A_8[A_9 + 1], (int)A_8[A_9 + 2], (int)A_8[A_9 + 3]);
						A_2++;
						A_9 += num;
						num3++;
						num2 = 17;
						continue;
					}
					case 4:
					{
						int num5;
						int num4 = num5;
						num2 = 11;
						continue;
					}
					case 5:
						goto IL_0209;
					case 6:
						num2 = 18;
						continue;
					case 7:
						goto IL_0185;
					case 8:
					{
						int num5;
						if (num5 < 8)
						{
							num2 = 15;
							continue;
						}
						int num3 = 0;
						num2 = 9;
						continue;
					}
					case 9:
						goto IL_01D0;
					case 10:
					{
						int num5;
						num5 -= 8;
						num2 = 13;
						continue;
					}
					case 11:
						goto IL_0112;
					case 12:
					{
						int num5;
						if (num5 > 0)
						{
							num2 = 20;
							continue;
						}
						goto IL_01F1;
					}
					case 13:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0209;
						default:
							if (false)
							{
							}
							goto IL_026E;
						}
						break;
					case 14:
					{
						if (true)
						{
						}
						int num5;
						if (num5 <= 7)
						{
							num2 = 6;
							continue;
						}
						goto IL_01F1;
					}
					case 15:
						num2 = 12;
						continue;
					case 16:
					{
						if (A_7-- <= 0)
						{
							num2 = 1;
							continue;
						}
						int num5 = A_6;
						num2 = 0;
						continue;
					}
					case 17:
						goto IL_01D0;
					case 18:
					{
						int num5;
						if (num5 > 0)
						{
							num2 = 4;
							continue;
						}
						goto IL_01F1;
					}
					case 19:
					{
						int num4;
						if (num4 <= 0)
						{
							num2 = 2;
							continue;
						}
						A_1[A_2] = sprᲕ.ᜀ((int)A_8[A_9], (int)A_8[A_9 + 1], (int)A_8[A_9 + 2], (int)A_8[A_9 + 3]);
						A_2++;
						A_9 += num;
						num4--;
						num2 = 21;
						continue;
					}
					case 20:
						num2 = 14;
						continue;
					case 21:
						goto IL_0112;
					}
					break;
					IL_0112:
					num2 = 19;
					continue;
					IL_0185:
					num2 = 16;
					continue;
					IL_0209:
					goto IL_0185;
					IL_01D0:
					num2 = 3;
					continue;
					IL_01F1:
					A_2 += A_3;
					A_9 += A_10;
					num2 = 5;
					continue;
					IL_026E:
					num2 = 8;
				}
			}
			return;
		}
	}

	// Token: 0x06001E2D RID: 7725 RVA: 0x00178E48 File Offset: 0x00177E48
	private static void ᜍ(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, byte[] A_8, int A_9, int A_10)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = (int)A_0.ᜋ;
				A_10 *= num;
				int num2 = 6;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (A_7-- <= 0)
						{
							num2 = 3;
							continue;
						}
						A_4 = A_6;
						goto IL_0088;
					case 1:
						A_2 += A_3;
						A_9 += A_10;
						num2 = 2;
						continue;
					case 2:
						goto IL_0096;
					case 3:
						goto IL_00C2;
					case 4:
						goto IL_0066;
					case 5:
						goto IL_0066;
					case 6:
						goto IL_0096;
					case 7:
						if (A_4-- <= 0)
						{
							num2 = 1;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0088;
						default:
						{
							if (false)
							{
							}
							int num3 = (int)A_8[A_9 + 3];
							int num4 = ((int)A_8[A_9] * num3 + 127) / 255;
							int num5 = ((int)A_8[A_9 + 1] * num3 + 127) / 255;
							int num6 = ((int)A_8[A_9 + 2] * num3 + 127) / 255;
							A_1[A_2] = sprᲕ.ᜀ(num4, num5, num6, num3);
							A_2++;
							A_9 += num;
							num2 = 5;
							continue;
						}
						}
						break;
					}
					break;
					IL_0066:
					num2 = 7;
					continue;
					IL_0088:
					num2 = 4;
					continue;
					IL_0096:
					num2 = 0;
				}
			}
			IL_00C2:
			if (true)
			{
			}
			return;
		}
	}

	// Token: 0x06001E2E RID: 7726 RVA: 0x00178FAC File Offset: 0x00177FAC
	private static void ᜌ(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, byte[] A_8, int A_9, int A_10)
	{
		for (;;)
		{
			int num = (int)A_0.ᜋ;
			A_10 *= num;
			short[] array = sprὋ.ᜂ(A_8, A_9, A_8.Length);
			int num2 = 0;
			int num3 = 3;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					if (A_7-- <= 0)
					{
						num3 = 6;
						continue;
					}
					A_4 = A_6;
					if (true)
					{
					}
					num3 = 4;
					continue;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_009E;
					}
					if (false)
					{
					}
					goto IL_00C4;
				case 2:
					goto IL_0089;
				case 3:
					goto IL_00C4;
				case 4:
					goto IL_0089;
				case 5:
					if (A_4-- <= 0)
					{
						goto IL_009E;
					}
					A_1[A_2] = sprᲕ.ᜀ(array[num2], array[num2 + 1], array[num2 + 2]);
					A_2++;
					num2 += num;
					num3 = 2;
					continue;
				case 6:
					return;
				case 7:
					A_2 += A_3;
					num2 += A_10;
					num3 = 1;
					continue;
				}
				break;
				IL_0089:
				num3 = 5;
				continue;
				IL_009E:
				num3 = 7;
				continue;
				IL_00C4:
				num3 = 0;
			}
		}
	}

	// Token: 0x06001E2F RID: 7727 RVA: 0x001790D0 File Offset: 0x001780D0
	private static void ᜋ(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, byte[] A_8, int A_9, int A_10)
	{
		for (;;)
		{
			int num = (int)A_0.ᜋ;
			short[] array = sprὋ.ᜂ(A_8, A_9, A_8.Length);
			int num2 = 0;
			A_10 *= num;
			int num3 = 4;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					return;
				case 1:
					if (A_4-- <= 0)
					{
						goto IL_00A6;
					}
					A_1[A_2] = sprᲕ.ᜀ(array[num2], array[num2 + 1], array[num2 + 2], array[num2 + 3]);
					A_2++;
					num2 += num;
					num3 = 5;
					continue;
				case 2:
					goto IL_0089;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A6;
					}
					if (false)
					{
					}
					goto IL_00C4;
				case 4:
					goto IL_00C4;
				case 5:
					goto IL_0089;
				case 6:
					A_2 += A_3;
					num2 += A_10;
					num3 = 3;
					continue;
				case 7:
					if (A_7-- <= 0)
					{
						num3 = 0;
						continue;
					}
					A_4 = A_6;
					num3 = 2;
					continue;
				}
				break;
				IL_0089:
				if (true)
				{
				}
				num3 = 1;
				continue;
				IL_00A6:
				num3 = 6;
				continue;
				IL_00C4:
				num3 = 7;
			}
		}
	}

	// Token: 0x06001E30 RID: 7728 RVA: 0x001791F8 File Offset: 0x001781F8
	private static void ᜊ(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, byte[] A_8, int A_9, int A_10)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = (int)A_0.ᜋ;
				A_10 *= num;
				short[] array = sprὋ.ᜂ(A_8, A_9, A_8.Length);
				int num2 = 0;
				int num3 = 6;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						if (true)
						{
						}
						A_2 += A_3;
						num2 += A_10;
						num3 = 5;
						continue;
					case 1:
						return;
					case 2:
						goto IL_007F;
					case 3:
						if (A_4-- <= 0)
						{
							num3 = 0;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A4;
						default:
						{
							if (false)
							{
							}
							int num4 = sprᲕ.ᜀ(array[num2 + 3]);
							int num5 = (sprᲕ.ᜀ(array[num2]) * num4 + 127) / 255;
							int num6 = (sprᲕ.ᜀ(array[num2 + 1]) * num4 + 127) / 255;
							int num7 = (sprᲕ.ᜀ(array[num2 + 2]) * num4 + 127) / 255;
							A_1[A_2] = sprᲕ.ᜀ(num5, num6, num7, num4);
							A_2++;
							num2 += num;
							num3 = 2;
							continue;
						}
						}
						break;
					case 4:
						if (A_7-- <= 0)
						{
							num3 = 1;
							continue;
						}
						A_4 = A_6;
						goto IL_00A4;
					case 5:
						goto IL_00B2;
					case 6:
						goto IL_00B2;
					case 7:
						goto IL_007F;
					}
					break;
					IL_007F:
					num3 = 3;
					continue;
					IL_00A4:
					num3 = 7;
					continue;
					IL_00B2:
					num3 = 4;
				}
			}
			return;
		}
	}

	// Token: 0x06001E31 RID: 7729 RVA: 0x00179380 File Offset: 0x00178380
	private static void ᜉ(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, byte[] A_8, int A_9, int A_10)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_0077:
				int num;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_02F4:
					goto IL_0307;
				default:
					if (false)
					{
					}
					num = (int)A_0.ᜋ;
					A_10 *= num;
					num2 = 5;
					break;
				}
				for (;;)
				{
					IL_0010:
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
					{
						int num4;
						int num3 = num4;
						num2 = 13;
						continue;
					}
					case 1:
						goto IL_0234;
					case 2:
					{
						int num4;
						if (num4 > 0)
						{
							num2 = 0;
							continue;
						}
						goto IL_02A3;
					}
					case 3:
						num2 = 8;
						continue;
					case 4:
					{
						int num4;
						if (num4 > 0)
						{
							num2 = 3;
							continue;
						}
						goto IL_02A3;
					}
					case 5:
						goto IL_0234;
					case 6:
						goto IL_0305;
					case 7:
						return;
					case 8:
					{
						int num4;
						if (num4 <= 7)
						{
							num2 = 21;
							continue;
						}
						goto IL_02A3;
					}
					case 9:
						num2 = 4;
						continue;
					case 10:
						goto IL_0176;
					case 11:
						goto IL_02F4;
					case 12:
					{
						int num4;
						if (num4 < 8)
						{
							num2 = 9;
							continue;
						}
						int num5 = 0;
						num2 = 18;
						continue;
					}
					case 13:
						goto IL_0176;
					case 14:
						goto IL_02A3;
					case 15:
					{
						int num3;
						if (num3 <= 0)
						{
							num2 = 14;
							continue;
						}
						short num6 = (short)(byte.MaxValue - A_8[A_9 + 3]);
						short num7 = num6 * (short)(byte.MaxValue - A_8[A_9]) / 255;
						short num8 = num6 * (short)(byte.MaxValue - A_8[A_9 + 1]) / 255;
						short num9 = num6 * (short)(byte.MaxValue - A_8[A_9 + 2]) / 255;
						A_1[A_2] = sprᲕ.ᜀ((int)num7, (int)num8, (int)num9);
						A_2++;
						A_9 += num;
						num3--;
						num2 = 10;
						continue;
					}
					case 16:
					{
						int num5;
						if (num5 >= 8)
						{
							num2 = 17;
							continue;
						}
						short num10 = (short)(byte.MaxValue - A_8[A_9 + 3]);
						short num11 = num10 * (short)(byte.MaxValue - A_8[A_9]) / 255;
						short num12 = num10 * (short)(byte.MaxValue - A_8[A_9 + 1]) / 255;
						short num13 = num10 * (short)(byte.MaxValue - A_8[A_9 + 2]) / 255;
						A_1[A_2] = sprᲕ.ᜀ((int)num11, (int)num12, (int)num13);
						A_2++;
						A_9 += num;
						num5++;
						num2 = 20;
						continue;
					}
					case 17:
					{
						int num4;
						num4 -= 8;
						num2 = 11;
						continue;
					}
					case 18:
						goto IL_0282;
					case 19:
					{
						if (A_7-- <= 0)
						{
							num2 = 7;
							continue;
						}
						int num4 = A_6;
						num2 = 6;
						continue;
					}
					case 20:
						goto IL_0282;
					case 21:
						num2 = 2;
						continue;
					}
					goto IL_0077;
					IL_0176:
					num2 = 15;
					continue;
					IL_0234:
					num2 = 19;
					continue;
					IL_0282:
					num2 = 16;
					continue;
					IL_02A3:
					A_2 += A_3;
					A_9 += A_10;
					num2 = 1;
				}
				IL_0305:
				IL_0307:
				num2 = 12;
				goto IL_0010;
			}
			return;
		}
	}

	// Token: 0x06001E32 RID: 7730 RVA: 0x001796B8 File Offset: 0x001786B8
	private static void ᜈ(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, byte[] A_8, int A_9, int A_10)
	{
		switch (0)
		{
		default:
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00A6:
				goto IL_007B;
			default:
				if (false)
				{
				}
				goto IL_0053;
			}
			int num;
			for (;;)
			{
				IL_002C:
				switch (num)
				{
				case 0:
					A_2 += A_3;
					A_9 += A_10;
					num = 5;
					continue;
				case 1:
					if (A_7-- <= 0)
					{
						num = 3;
						continue;
					}
					A_4 = A_6;
					num = 4;
					continue;
				case 2:
				{
					if (A_4-- <= 0)
					{
						num = 0;
						continue;
					}
					if (true)
					{
					}
					float num2;
					float num3;
					float num4;
					A_0.\u1719.ᜀ((int)A_8[A_9], (int)((sbyte)A_8[A_9 + 1]), (int)((sbyte)A_8[A_9 + 2]), out num2, out num3, out num4);
					int num5;
					int num6;
					int num7;
					A_0.\u1719.ᜀ(num2, num3, num4, out num5, out num6, out num7);
					A_1[A_2] = sprᲕ.ᜀ(num5, num6, num7);
					A_2++;
					A_9 += 3;
					num = 6;
					continue;
				}
				case 3:
					return;
				case 4:
					goto IL_00A6;
				case 5:
					goto IL_00A8;
				case 6:
					goto IL_013C;
				case 7:
					goto IL_00A8;
				}
				goto IL_0053;
				IL_00A8:
				num = 1;
			}
			return;
			IL_013C:
			goto IL_007B;
			IL_0053:
			A_10 *= 3;
			num = 7;
			goto IL_002C;
			IL_007B:
			num = 2;
			goto IL_002C;
		}
		}
	}

	// Token: 0x06001E33 RID: 7731 RVA: 0x00179808 File Offset: 0x00178808
	private static void ᜇ(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, byte[] A_8, int A_9, int A_10)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				A_10 = A_10 / 2 * 6;
				int num = A_2 + A_6 + A_3;
				int num2 = 10;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 13;
						continue;
					case 1:
						A_4 = A_6;
						num2 = 5;
						continue;
					case 2:
						goto IL_00F6;
					case 3:
						goto IL_011B;
					case 4:
					{
						if (A_4 < 2)
						{
							num2 = 0;
							continue;
						}
						int num3 = (int)A_8[A_9 + 4];
						int num4 = (int)A_8[A_9 + 5];
						A_0.ᜀ(out A_1[A_2], (int)A_8[A_9], num3, num4);
						A_0.ᜀ(out A_1[A_2 + 1], (int)A_8[A_9 + 1], num3, num4);
						A_0.ᜀ(out A_1[num], (int)A_8[A_9 + 2], num3, num4);
						A_0.ᜀ(out A_1[num + 1], (int)A_8[A_9 + 3], num3, num4);
						A_2 += 2;
						num += 2;
						A_9 += 6;
						A_4 -= 2;
						num2 = 3;
						continue;
					}
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_029C;
						default:
							if (false)
							{
							}
							goto IL_02AF;
						}
						break;
					case 6:
						return;
					case 7:
						if (true)
						{
						}
						num2 = 14;
						continue;
					case 8:
					{
						if (A_4 < 2)
						{
							num2 = 12;
							continue;
						}
						int num5 = (int)A_8[A_9 + 4];
						int num6 = (int)A_8[A_9 + 5];
						A_0.ᜀ(out A_1[A_2], (int)A_8[A_9], num5, num6);
						A_0.ᜀ(out A_1[A_2 + 1], (int)A_8[A_9 + 1], num5, num6);
						A_2 += 2;
						num += 2;
						A_9 += 6;
						A_4 -= 2;
						num2 = 15;
						continue;
					}
					case 9:
					{
						int num7 = (int)A_8[A_9 + 4];
						int num8 = (int)A_8[A_9 + 5];
						A_0.ᜀ(out A_1[A_2], (int)A_8[A_9], num7, num8);
						A_0.ᜀ(out A_1[num], (int)A_8[A_9 + 2], num7, num8);
						A_2++;
						num++;
						A_9 += 6;
						num2 = 16;
						continue;
					}
					case 10:
						goto IL_00F6;
					case 11:
						goto IL_011B;
					case 12:
						num2 = 18;
						continue;
					case 13:
						goto IL_029C;
					case 14:
						if (A_7 == 1)
						{
							num2 = 1;
							continue;
						}
						return;
					case 15:
						goto IL_02AF;
					case 16:
						goto IL_025F;
					case 17:
					{
						int num9 = (int)A_8[A_9 + 4];
						int num10 = (int)A_8[A_9 + 5];
						A_0.ᜀ(out A_1[A_2], (int)A_8[A_9], num9, num10);
						num2 = 6;
						continue;
					}
					case 18:
						if (A_4 == 1)
						{
							num2 = 17;
							continue;
						}
						return;
					case 19:
						if (A_7 < 2)
						{
							num2 = 7;
							continue;
						}
						A_4 = A_6;
						num2 = 11;
						continue;
					}
					break;
					IL_00F6:
					num2 = 19;
					continue;
					IL_011B:
					num2 = 4;
					continue;
					IL_025F:
					A_2 += A_3 * 2 + A_6;
					num += A_3 * 2 + A_6;
					A_9 += A_10;
					A_7 -= 2;
					num2 = 2;
					continue;
					IL_029C:
					if (A_4 == 1)
					{
						num2 = 9;
						continue;
					}
					goto IL_025F;
					IL_02AF:
					num2 = 8;
				}
			}
			return;
		}
	}

	// Token: 0x06001E34 RID: 7732 RVA: 0x00179B88 File Offset: 0x00178B88
	private static void ᜆ(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, byte[] A_8, int A_9, int A_10)
	{
		switch (0)
		{
		default:
			if (true)
			{
			}
			for (;;)
			{
				IL_005F:
				A_10 = A_10 * 4 / 2;
				int num = 1;
				for (;;)
				{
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
						switch (num)
						{
						case 0:
							if ((A_6 & 1) != 0)
							{
								num = 3;
								continue;
							}
							goto IL_00ED;
						case 1:
							goto IL_00D9;
						case 2:
							if (--A_7 == 0)
							{
								num = 5;
								continue;
							}
							goto IL_00D9;
						case 3:
							goto IL_00D7;
						case 4:
							num = 0;
							continue;
						case 5:
							return;
						case 6:
							goto IL_011F;
						case 7:
							if (--A_4 == 0)
							{
								num = 4;
								continue;
							}
							goto IL_011F;
						case 8:
							goto IL_00ED;
						}
						goto IL_005F;
						IL_00D9:
						A_4 = A_6 >> 1;
						num = 6;
						continue;
						IL_00ED:
						A_2 += A_3;
						A_9 += A_10;
						num = 2;
						continue;
						IL_011F:
						int num2 = (int)A_8[A_9 + 2];
						int num3 = (int)A_8[A_9 + 3];
						A_0.ᜀ(out A_1[A_2], (int)A_8[A_9], num2, num3);
						A_0.ᜀ(out A_1[A_2 + 1], (int)A_8[A_9 + 1], num2, num3);
						A_2 += 2;
						A_9 += 4;
						num = 7;
						continue;
					}
					}
					IL_00D7:
					int num4 = (int)A_8[A_9 + 2];
					int num5 = (int)A_8[A_9 + 3];
					A_0.ᜀ(out A_1[A_2], (int)A_8[A_9], num4, num5);
					A_2++;
					A_9 += 4;
					num = 8;
				}
			}
			return;
		}
	}

	// Token: 0x06001E35 RID: 7733 RVA: 0x00179D24 File Offset: 0x00178D24
	private static void ᜅ(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, byte[] A_8, int A_9, int A_10)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = A_2 + A_6 + A_3;
				int num2 = num + A_6 + A_3;
				int num3 = num2 + A_6 + A_3;
				int num4 = 3 * A_6 + 4 * A_3;
				A_10 = A_10 * 18 / 4;
				int num5 = 25;
				for (;;)
				{
					bool flag;
					bool flag2;
					int num6;
					int num7;
					switch (num5)
					{
					case 0:
						if (A_7 <= 0)
						{
							num5 = 105;
							continue;
						}
						A_4 = A_6;
						num5 = 38;
						continue;
					case 1:
						goto IL_0C36;
					case 2:
						goto IL_0AD5;
					case 3:
						goto IL_0A4C;
					case 4:
						goto IL_08A8;
					case 5:
						goto IL_096E;
					case 6:
						if (flag)
						{
							num5 = 108;
							continue;
						}
						goto IL_05FC;
					case 7:
						goto IL_0539;
					case 8:
						num5 = 42;
						continue;
					case 9:
						if (A_7 != 3)
						{
							num5 = 57;
							continue;
						}
						goto IL_09B5;
					case 10:
						goto IL_0274;
					case 11:
						goto IL_096E;
					case 12:
						if (A_7 >= 1)
						{
							num5 = 8;
							continue;
						}
						goto IL_06F6;
					case 13:
						num5 = 45;
						continue;
					case 14:
						if (A_7 != 2)
						{
							num5 = 62;
							continue;
						}
						goto IL_0393;
					case 15:
						if (A_7 != 1)
						{
							num5 = 93;
							continue;
						}
						goto IL_0653;
					case 16:
						if (flag)
						{
							num5 = 66;
							continue;
						}
						goto IL_0621;
					case 17:
						goto IL_0B20;
					case 18:
						if (flag)
						{
							num5 = 37;
							continue;
						}
						goto IL_04AA;
					case 19:
						goto IL_08D6;
					case 20:
						goto IL_0E91;
					case 21:
						goto IL_05BB;
					case 22:
						if (A_7 < 4)
						{
							if (true)
							{
							}
							num5 = 80;
							continue;
						}
						A_4 = A_6 >> 2;
						num5 = 1;
						continue;
					case 23:
						if (flag2)
						{
							num5 = 106;
							continue;
						}
						goto IL_024F;
					case 24:
						goto IL_0B4B;
					case 25:
						if ((A_7 & 3) == 0)
						{
							num5 = 113;
							continue;
						}
						goto IL_0EBB;
					case 26:
						num5 = 33;
						continue;
					case 27:
						goto IL_06B6;
					case 28:
						if (A_4 != 2)
						{
							num5 = 43;
							continue;
						}
						goto IL_0EDD;
					case 29:
						num5 = 67;
						continue;
					case 30:
						if (A_7 != 1)
						{
							num5 = 115;
							continue;
						}
						goto IL_0B20;
					case 31:
						if (A_7 >= 1)
						{
							num5 = 81;
							continue;
						}
						goto IL_0274;
					case 32:
						if (A_4 < 4)
						{
							num5 = 94;
							continue;
						}
						A_2 += 4;
						num += 4;
						num2 += 4;
						num3 += 4;
						A_4 -= 4;
						num5 = 11;
						continue;
					case 33:
						if (flag2)
						{
							num5 = 3;
							continue;
						}
						goto IL_04CF;
					case 34:
						goto IL_02A3;
					case 35:
						goto IL_031B;
					case 36:
						goto IL_0856;
					case 37:
						goto IL_0393;
					case 38:
						goto IL_07B9;
					case 39:
						if (--A_4 == 0)
						{
							num5 = 83;
							continue;
						}
						goto IL_0C36;
					case 40:
						if (A_7 > 3)
						{
							num5 = 10;
							continue;
						}
						goto IL_036E;
					case 41:
						goto IL_07B9;
					case 42:
						if (A_7 > 3)
						{
							num5 = 47;
							continue;
						}
						goto IL_0E96;
					case 43:
						num5 = 23;
						continue;
					case 44:
						if (flag2)
						{
							num5 = 19;
							continue;
						}
						goto IL_0AD5;
					case 45:
						if (flag)
						{
							num5 = 4;
							continue;
						}
						goto IL_0BC0;
					case 46:
						if (flag)
						{
							num5 = 34;
							continue;
						}
						goto IL_05BB;
					case 47:
						goto IL_06F6;
					case 48:
						num5 = 78;
						continue;
					case 49:
						if (A_7 != 3)
						{
							num5 = 60;
							continue;
						}
						goto IL_02A3;
					case 50:
						num5 = 100;
						continue;
					case 51:
						goto IL_0EBB;
					case 52:
						num5 = 96;
						continue;
					case 53:
						if (A_7 != 2)
						{
							num5 = 118;
							continue;
						}
						goto IL_09E4;
					case 54:
						goto IL_06CA;
					case 55:
						goto IL_024F;
					case 56:
						if (A_4 != 3)
						{
							num5 = 117;
							continue;
						}
						goto IL_08D6;
					case 57:
						num5 = 61;
						continue;
					case 58:
						if (flag)
						{
							num5 = 17;
							continue;
						}
						goto IL_06B6;
					case 59:
						goto IL_08FE;
					case 60:
						num5 = 46;
						continue;
					case 61:
						if (flag)
						{
							num5 = 104;
							continue;
						}
						goto IL_0AFA;
					case 62:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							num5 = 18;
							continue;
						}
						break;
					case 63:
						if (flag)
						{
							num5 = 109;
							continue;
						}
						goto IL_08FE;
					case 64:
						if (flag)
						{
							num5 = 73;
							continue;
						}
						goto IL_04CF;
					case 65:
						goto IL_04CF;
					case 66:
						goto IL_0653;
					case 67:
						if (A_4 > 3)
						{
							num5 = 120;
							continue;
						}
						goto IL_0596;
					case 68:
						if (A_7 > 3)
						{
							num5 = 54;
							continue;
						}
						goto IL_0723;
					case 69:
						if (A_4 >= 1)
						{
							num5 = 29;
							continue;
						}
						goto IL_0802;
					case 70:
						if (A_7 != 3)
						{
							num5 = 77;
							continue;
						}
						goto IL_082A;
					case 71:
						goto IL_0883;
					case 72:
						goto IL_05FC;
					case 73:
						goto IL_03C1;
					case 74:
						goto IL_036E;
					case 75:
						goto IL_0BC0;
					case 76:
						goto IL_0596;
					case 77:
						num5 = 6;
						continue;
					case 78:
						if (flag)
						{
							num5 = 35;
							continue;
						}
						goto IL_024F;
					case 79:
						if (A_7 != 3)
						{
							num5 = 50;
							continue;
						}
						goto IL_0539;
					case 80:
						return;
					case 81:
						num5 = 40;
						continue;
					case 82:
						num5 = 36;
						continue;
					case 83:
						A_2 += num4;
						num += num4;
						num2 += num4;
						num3 += num4;
						A_9 += A_10;
						A_7 -= 4;
						num5 = 110;
						continue;
					case 84:
						goto IL_09E4;
					case 85:
						num5 = 63;
						continue;
					case 86:
						goto IL_0E96;
					case 87:
						goto IL_0621;
					case 88:
						num5 = 95;
						continue;
					case 89:
						goto IL_0723;
					case 90:
						num5 = 64;
						continue;
					case 91:
						if (A_7 != 2)
						{
							num5 = 13;
							continue;
						}
						goto IL_08A8;
					case 92:
						if (A_7 != 1)
						{
							num5 = 48;
							continue;
						}
						goto IL_031B;
					case 93:
						num5 = 16;
						continue;
					case 94:
						A_2 += A_4;
						num += A_4;
						num2 += A_4;
						num3 += A_4;
						A_4 = 0;
						num5 = 5;
						continue;
					case 95:
						if (A_7 <= 4)
						{
							num5 = 20;
							continue;
						}
						A_7 -= 4;
						A_2 += num4;
						num += num4;
						num2 += num4;
						num3 += num4;
						A_9 += A_10;
						num5 = 51;
						continue;
					case 96:
						if (A_7 > 3)
						{
							num5 = 107;
							continue;
						}
						goto IL_0883;
					case 97:
						if (A_4 != 1)
						{
							num5 = 26;
							continue;
						}
						goto IL_0A4C;
					case 98:
						num5 = 68;
						continue;
					case 99:
						if (A_7 >= 1)
						{
							num5 = 98;
							continue;
						}
						goto IL_06CA;
					case 100:
						if (flag)
						{
							num5 = 7;
							continue;
						}
						goto IL_0B4B;
					case 101:
						if (A_4 <= 0)
						{
							num5 = 88;
							continue;
						}
						num6 = (int)A_8[A_9 + 16];
						num7 = (int)A_8[A_9 + 17];
						flag = false;
						flag2 = false;
						num5 = 69;
						continue;
					case 102:
						if (A_7 != 2)
						{
							num5 = 85;
							continue;
						}
						goto IL_0B94;
					case 103:
						goto IL_0AB6;
					case 104:
						goto IL_09B5;
					case 105:
						return;
					case 106:
						goto IL_0EDD;
					case 107:
						goto IL_0986;
					case 108:
						goto IL_082A;
					case 109:
						goto IL_0B94;
					case 110:
						goto IL_0856;
					case 111:
						goto IL_04AA;
					case 112:
						if (A_7 >= 1)
						{
							num5 = 52;
							continue;
						}
						goto IL_0986;
					case 113:
						num5 = 121;
						continue;
					case 114:
						if (A_7 != 1)
						{
							num5 = 90;
							continue;
						}
						goto IL_03C1;
					case 115:
						num5 = 58;
						continue;
					case 116:
						if (flag)
						{
							num5 = 84;
							continue;
						}
						goto IL_0AB6;
					case 117:
						num5 = 44;
						continue;
					case 118:
						num5 = 116;
						continue;
					case 119:
						goto IL_0AFA;
					case 120:
						goto IL_0802;
					case 121:
						if ((A_6 & 3) == 0)
						{
							num5 = 82;
							continue;
						}
						goto IL_0EBB;
					}
					break;
					IL_024F:
					num5 = 97;
					continue;
					IL_0274:
					A_0.ᜀ(out A_1[num3 + 1], (int)A_8[A_9 + 13], num6, num7);
					flag = true;
					num5 = 74;
					continue;
					IL_02A3:
					A_0.ᜀ(out A_1[num2 + 3], (int)A_8[A_9 + 11], num6, num7);
					flag = true;
					num5 = 21;
					continue;
					IL_031B:
					A_0.ᜀ(out A_1[A_2 + 1], (int)A_8[A_9 + 1], num6, num7);
					num5 = 55;
					continue;
					IL_036E:
					num5 = 9;
					continue;
					IL_0393:
					A_0.ᜀ(out A_1[num + 3], (int)A_8[A_9 + 7], num6, num7);
					flag = true;
					num5 = 111;
					continue;
					IL_03C1:
					A_0.ᜀ(out A_1[A_2], (int)A_8[A_9], num6, num7);
					num5 = 65;
					continue;
					IL_04AA:
					num5 = 15;
					continue;
					IL_04CF:
					num5 = 32;
					continue;
					IL_0539:
					A_0.ᜀ(out A_1[num2 + 2], (int)A_8[A_9 + 10], num6, num7);
					flag = true;
					num5 = 24;
					continue;
					IL_0596:
					num5 = 56;
					continue;
					IL_05BB:
					num5 = 14;
					continue;
					IL_05FC:
					num5 = 102;
					continue;
					IL_0621:
					flag2 = true;
					num5 = 76;
					continue;
					IL_0653:
					A_0.ᜀ(out A_1[A_2 + 3], (int)A_8[A_9 + 3], num6, num7);
					num5 = 87;
					continue;
					IL_06B6:
					flag2 = true;
					num5 = 2;
					continue;
					IL_06CA:
					A_0.ᜀ(out A_1[num3 + 2], (int)A_8[A_9 + 14], num6, num7);
					flag = true;
					num5 = 89;
					continue;
					IL_06F6:
					A_0.ᜀ(out A_1[num3], (int)A_8[A_9 + 12], num6, num7);
					flag = true;
					num5 = 86;
					continue;
					IL_0723:
					num5 = 79;
					continue;
					IL_07B9:
					num5 = 101;
					continue;
					IL_0802:
					flag = false;
					num5 = 112;
					continue;
					IL_082A:
					A_0.ᜀ(out A_1[num2], (int)A_8[A_9 + 8], num6, num7);
					flag = true;
					num5 = 72;
					continue;
					IL_0856:
					num5 = 22;
					continue;
					IL_0883:
					num5 = 49;
					continue;
					IL_08A8:
					A_0.ᜀ(out A_1[num + 1], (int)A_8[A_9 + 5], num6, num7);
					flag = true;
					num5 = 75;
					continue;
					IL_08D6:
					flag = false;
					num5 = 99;
					continue;
					IL_08FE:
					num5 = 114;
					continue;
					IL_096E:
					A_9 += 18;
					num5 = 41;
					continue;
					IL_0986:
					A_0.ᜀ(out A_1[num3 + 3], (int)A_8[A_9 + 15], num6, num7);
					flag = true;
					num5 = 71;
					continue;
					IL_09B5:
					A_0.ᜀ(out A_1[num2 + 1], (int)A_8[A_9 + 9], num6, num7);
					flag = true;
					num5 = 119;
					continue;
					IL_09E4:
					A_0.ᜀ(out A_1[num + 2], (int)A_8[A_9 + 6], num6, num7);
					flag = true;
					num5 = 103;
					continue;
					IL_0A4C:
					flag = false;
					num5 = 12;
					continue;
					IL_0AB6:
					num5 = 30;
					continue;
					IL_0AD5:
					num5 = 28;
					continue;
					IL_0AFA:
					num5 = 91;
					continue;
					IL_0B20:
					A_0.ᜀ(out A_1[A_2 + 2], (int)A_8[A_9 + 2], num6, num7);
					num5 = 27;
					continue;
					IL_0B4B:
					num5 = 53;
					continue;
					IL_0B94:
					A_0.ᜀ(out A_1[num], (int)A_8[A_9 + 4], num6, num7);
					flag = true;
					num5 = 59;
					continue;
					IL_0BC0:
					num5 = 92;
					continue;
					IL_0C36:
					int num8 = (int)A_8[A_9 + 16];
					int num9 = (int)A_8[A_9 + 17];
					A_0.ᜀ(out A_1[A_2], (int)A_8[A_9], num8, num9);
					A_0.ᜀ(out A_1[A_2 + 1], (int)A_8[A_9 + 1], num8, num9);
					A_0.ᜀ(out A_1[A_2 + 2], (int)A_8[A_9 + 2], num8, num9);
					A_0.ᜀ(out A_1[A_2 + 3], (int)A_8[A_9 + 3], num8, num9);
					A_0.ᜀ(out A_1[num], (int)A_8[A_9 + 4], num8, num9);
					A_0.ᜀ(out A_1[num + 1], (int)A_8[A_9 + 5], num8, num9);
					A_0.ᜀ(out A_1[num + 2], (int)A_8[A_9 + 6], num8, num9);
					A_0.ᜀ(out A_1[num + 3], (int)A_8[A_9 + 7], num8, num9);
					A_0.ᜀ(out A_1[num2], (int)A_8[A_9 + 8], num8, num9);
					A_0.ᜀ(out A_1[num2 + 1], (int)A_8[A_9 + 9], num8, num9);
					A_0.ᜀ(out A_1[num2 + 2], (int)A_8[A_9 + 10], num8, num9);
					A_0.ᜀ(out A_1[num2 + 3], (int)A_8[A_9 + 11], num8, num9);
					A_0.ᜀ(out A_1[num3], (int)A_8[A_9 + 12], num8, num9);
					A_0.ᜀ(out A_1[num3 + 1], (int)A_8[A_9 + 13], num8, num9);
					A_0.ᜀ(out A_1[num3 + 2], (int)A_8[A_9 + 14], num8, num9);
					A_0.ᜀ(out A_1[num3 + 3], (int)A_8[A_9 + 15], num8, num9);
					A_2 += 4;
					num += 4;
					num2 += 4;
					num3 += 4;
					A_9 += 18;
					num5 = 39;
					continue;
					IL_0E96:
					num5 = 70;
					continue;
					IL_0EBB:
					num5 = 0;
					continue;
					IL_0EDD:
					flag = false;
					num5 = 31;
				}
			}
			return;
			IL_0E91:
			return;
		}
	}

	// Token: 0x06001E36 RID: 7734 RVA: 0x0017AC38 File Offset: 0x00179C38
	private static void ᜄ(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, byte[] A_8, int A_9, int A_10)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = A_2 + A_6 + A_3;
				int num2 = 2 * A_3 + A_6;
				A_10 = A_10 * 10 / 4;
				int num3 = 23;
				for (;;)
				{
					bool flag;
					int num4;
					int num5;
					switch (num3)
					{
					case 0:
						goto IL_0270;
					case 1:
						goto IL_0480;
					case 2:
						if (A_7 != 1)
						{
							num3 = 36;
							continue;
						}
						goto IL_0480;
					case 3:
						num3 = 53;
						continue;
					case 4:
						goto IL_0270;
					case 5:
						goto IL_0321;
					case 6:
						goto IL_0368;
					case 7:
						num3 = 17;
						continue;
					case 8:
						if (flag)
						{
							num3 = 50;
							continue;
						}
						goto IL_0643;
					case 9:
						if (A_7 <= 0)
						{
							num3 = 29;
							continue;
						}
						A_4 = A_6;
						num3 = 4;
						continue;
					case 10:
						if (A_7 != 1)
						{
							num3 = 18;
							continue;
						}
						goto IL_0717;
					case 11:
						num3 = 54;
						continue;
					case 12:
						if (A_7 != 1)
						{
							num3 = 48;
							continue;
						}
						goto IL_068A;
					case 13:
						if (--A_4 == 0)
						{
							num3 = 16;
							continue;
						}
						goto IL_04D0;
					case 14:
						if (A_4 >= 1)
						{
							num3 = 3;
							continue;
						}
						goto IL_0343;
					case 15:
						goto IL_03F2;
					case 16:
						A_2 += num2;
						num += num2;
						A_9 += A_10;
						A_7 -= 2;
						num3 = 5;
						continue;
					case 17:
						if (flag)
						{
							num3 = 22;
							continue;
						}
						goto IL_0380;
					case 18:
						A_0.ᜀ(out A_1[num], (int)A_8[A_9 + 4], num4, num5);
						num3 = 24;
						continue;
					case 19:
						return;
					case 20:
						if (A_7 <= 2)
						{
							num3 = 19;
							continue;
						}
						A_7 -= 2;
						A_2 += num2;
						num += num2;
						A_9 += A_10;
						num3 = 45;
						continue;
					case 21:
						if (A_4 < 4)
						{
							num3 = 30;
							continue;
						}
						A_2 += 4;
						num += 4;
						A_4 -= 4;
						num3 = 31;
						continue;
					case 22:
						goto IL_0137;
					case 23:
						if ((A_7 & 3) == 0)
						{
							num3 = 27;
							continue;
						}
						goto IL_0295;
					case 24:
						goto IL_0717;
					case 25:
						goto IL_04AB;
					case 26:
						if (A_4 != 2)
						{
							num3 = 11;
							continue;
						}
						goto IL_015C;
					case 27:
						num3 = 38;
						continue;
					case 28:
						num3 = 8;
						continue;
					case 29:
						return;
					case 30:
						A_2 += A_4;
						num += A_4;
						A_4 = 0;
						num3 = 6;
						continue;
					case 31:
						goto IL_0368;
					case 32:
						if (A_7 < 2)
						{
							num3 = 41;
							continue;
						}
						A_4 = A_6 >> 2;
						num3 = 49;
						continue;
					case 33:
						if (A_7 != 1)
						{
							num3 = 34;
							continue;
						}
						goto IL_05D4;
					case 34:
						A_0.ᜀ(out A_1[num + 1], (int)A_8[A_9 + 5], num4, num5);
						num3 = 42;
						continue;
					case 35:
						num3 = 39;
						continue;
					case 36:
						A_0.ᜀ(out A_1[num + 3], (int)A_8[A_9 + 7], num4, num5);
						num3 = 1;
						continue;
					case 37:
						if (A_4 != 3)
						{
							num3 = 28;
							continue;
						}
						goto IL_03A5;
					case 38:
						if ((A_6 & 1) == 0)
						{
							num3 = 35;
							continue;
						}
						goto IL_0295;
					case 39:
						if (true)
						{
						}
						goto IL_0321;
					case 40:
						if (A_4 != 1)
						{
							num3 = 7;
							continue;
						}
						goto IL_0137;
					case 41:
						return;
					case 42:
						goto IL_05D4;
					case 43:
						IL_045C:
						goto IL_0343;
					case 44:
						goto IL_068A;
					case 45:
						goto IL_0295;
					case 46:
						goto IL_0643;
					case 47:
						num3 = 20;
						continue;
					case 48:
						A_0.ᜀ(out A_1[num + 2], (int)A_8[A_9 + 6], num4, num5);
						num3 = 44;
						continue;
					case 49:
						goto IL_04D0;
					case 50:
						goto IL_03A5;
					case 51:
						goto IL_0380;
					case 52:
						if (A_4 <= 0)
						{
							num3 = 47;
							continue;
						}
						num4 = (int)A_8[A_9 + 8];
						num5 = (int)A_8[A_9 + 9];
						flag = false;
						num3 = 14;
						continue;
					case 53:
						if (A_4 > 3)
						{
							num3 = 43;
							continue;
						}
						goto IL_04AB;
					case 54:
						if (flag)
						{
							num3 = 55;
							continue;
						}
						goto IL_03F2;
					case 55:
						goto IL_015C;
					}
					break;
					IL_0137:
					num3 = 10;
					continue;
					IL_015C:
					num3 = 33;
					continue;
					IL_0270:
					num3 = 52;
					continue;
					IL_0295:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_045C;
					default:
						if (false)
						{
						}
						num3 = 9;
						continue;
					}
					IL_0321:
					num3 = 32;
					continue;
					IL_0343:
					num3 = 2;
					continue;
					IL_0368:
					A_9 += 10;
					num3 = 0;
					continue;
					IL_0380:
					num3 = 21;
					continue;
					IL_03A5:
					num3 = 12;
					continue;
					IL_03F2:
					num3 = 40;
					continue;
					IL_0480:
					A_0.ᜀ(out A_1[A_2 + 3], (int)A_8[A_9 + 3], num4, num5);
					flag = true;
					num3 = 25;
					continue;
					IL_04AB:
					num3 = 37;
					continue;
					IL_04D0:
					int num6 = (int)A_8[A_9 + 8];
					int num7 = (int)A_8[A_9 + 9];
					A_0.ᜀ(out A_1[A_2], (int)A_8[A_9], num6, num7);
					A_0.ᜀ(out A_1[A_2 + 1], (int)A_8[A_9 + 1], num6, num7);
					A_0.ᜀ(out A_1[A_2 + 2], (int)A_8[A_9 + 2], num6, num7);
					A_0.ᜀ(out A_1[A_2 + 3], (int)A_8[A_9 + 3], num6, num7);
					A_0.ᜀ(out A_1[num], (int)A_8[A_9 + 4], num6, num7);
					A_0.ᜀ(out A_1[num + 1], (int)A_8[A_9 + 5], num6, num7);
					A_0.ᜀ(out A_1[num + 2], (int)A_8[A_9 + 6], num6, num7);
					A_0.ᜀ(out A_1[num + 3], (int)A_8[A_9 + 7], num6, num7);
					A_2 += 4;
					num += 4;
					A_9 += 10;
					num3 = 13;
					continue;
					IL_05D4:
					A_0.ᜀ(out A_1[A_2 + 1], (int)A_8[A_9 + 1], num4, num5);
					flag = true;
					num3 = 15;
					continue;
					IL_0643:
					num3 = 26;
					continue;
					IL_068A:
					A_0.ᜀ(out A_1[A_2 + 2], (int)A_8[A_9 + 2], num4, num5);
					flag = true;
					num3 = 46;
					continue;
					IL_0717:
					A_0.ᜀ(out A_1[A_2], (int)A_8[A_9], num4, num5);
					num3 = 51;
				}
			}
			return;
		}
	}

	// Token: 0x06001E37 RID: 7735 RVA: 0x0017B384 File Offset: 0x0017A384
	private static void ᜃ(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, byte[] A_8, int A_9, int A_10)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				for (;;)
				{
					A_4 = A_6 >> 2;
					int num = 4;
					for (;;)
					{
						int num2;
						int num3;
						int num4;
						switch (num)
						{
						case 0:
							goto IL_0201;
						case 1:
							if (--A_4 == 0)
							{
								num = 22;
								continue;
							}
							goto IL_0264;
						case 2:
							num = 20;
							continue;
						case 3:
							A_0.ᜀ(out A_1[A_2 + 2], (int)A_8[A_9 + 2], num2, num3);
							num = 8;
							continue;
						case 4:
							if (true)
							{
							}
							goto IL_0264;
						case 5:
							if (num4 == 1)
							{
								num = 0;
								continue;
							}
							goto IL_0115;
						case 6:
							goto IL_0181;
						case 7:
							num = 5;
							continue;
						case 8:
							goto IL_0304;
						case 9:
							if (num4 == 3)
							{
								num = 3;
								continue;
							}
							goto IL_0304;
						case 10:
							if (num4 == 2)
							{
								num = 17;
								continue;
							}
							goto IL_0242;
						case 11:
							if (--A_7 == 0)
							{
								num = 13;
								continue;
							}
							break;
						case 12:
							if (num4 != 3)
							{
								num = 18;
								continue;
							}
							goto IL_00B1;
						case 13:
							return;
						case 14:
							if (num4 != 3)
							{
								num = 2;
								continue;
							}
							goto IL_0201;
						case 15:
							num2 = (int)A_8[A_9 + 4];
							num3 = (int)A_8[A_9 + 5];
							num4 = A_6 & 3;
							num = 9;
							continue;
						case 16:
							if ((A_6 & 3) != 0)
							{
								num = 15;
								continue;
							}
							goto IL_0181;
						case 17:
							goto IL_00B1;
						case 18:
							num = 10;
							continue;
						case 19:
							goto IL_0242;
						case 20:
							if (num4 != 2)
							{
								num = 7;
								continue;
							}
							goto IL_0201;
						case 21:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0304;
							default:
								if (false)
								{
								}
								goto IL_0115;
							}
							break;
						case 22:
							num = 16;
							continue;
						}
						break;
						IL_00B1:
						A_0.ᜀ(out A_1[A_2 + 1], (int)A_8[A_9 + 1], num2, num3);
						num = 19;
						continue;
						IL_0115:
						A_2 += num4;
						A_9 += 6;
						num = 6;
						continue;
						IL_0181:
						A_2 += A_3;
						A_9 += A_10;
						num = 11;
						continue;
						IL_0201:
						A_0.ᜀ(out A_1[A_2], (int)A_8[A_9], num2, num3);
						num = 21;
						continue;
						IL_0242:
						num = 14;
						continue;
						IL_0264:
						int num5 = (int)A_8[A_9 + 4];
						int num6 = (int)A_8[A_9 + 5];
						A_0.ᜀ(out A_1[A_2], (int)A_8[A_9], num5, num6);
						A_0.ᜀ(out A_1[A_2 + 1], (int)A_8[A_9 + 1], num5, num6);
						A_0.ᜀ(out A_1[A_2 + 2], (int)A_8[A_9 + 2], num5, num6);
						A_0.ᜀ(out A_1[A_2 + 3], (int)A_8[A_9 + 3], num5, num6);
						A_2 += 4;
						A_9 += 6;
						num = 1;
						continue;
						IL_0304:
						num = 12;
					}
				}
			}
			return;
		}
	}

	// Token: 0x06001E38 RID: 7736 RVA: 0x0017B6BC File Offset: 0x0017A6BC
	private static void ᜂ(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, byte[] A_8, int A_9, int A_10)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_005B:
			num = 4;
			break;
		default:
			if (false)
			{
			}
			goto IL_003C;
		}
		for (;;)
		{
			IL_001E:
			switch (num)
			{
			case 0:
				return;
			case 1:
				goto IL_00D6;
			case 2:
				goto IL_00DB;
			case 3:
				goto IL_0080;
			case 4:
				if (--A_7 == 0)
				{
					num = 0;
					continue;
				}
				goto IL_00DB;
			case 5:
				if (--A_4 == 0)
				{
					if (true)
					{
					}
					num = 1;
					continue;
				}
				goto IL_0080;
			}
			goto IL_003C;
			IL_0080:
			int num2 = (int)A_8[A_9 + 1];
			int num3 = (int)A_8[A_9 + 2];
			A_0.ᜀ(out A_1[A_2], (int)A_8[A_9], num2, num3);
			A_2++;
			A_9 += 3;
			num = 5;
			continue;
			IL_00DB:
			A_4 = A_6;
			num = 3;
		}
		return;
		IL_00D6:
		A_2 += A_3;
		A_9 += A_10;
		goto IL_005B;
		IL_003C:
		A_10 *= 3;
		num = 2;
		goto IL_001E;
	}

	// Token: 0x06001E39 RID: 7737 RVA: 0x0017B7B8 File Offset: 0x0017A7B8
	private static void ᜁ(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, byte[] A_8, int A_9, int A_10)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				A_10 = A_10 / 2 * 4;
				int num = A_2 + A_6 + A_3;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (--A_4 == 0)
						{
							num2 = 6;
							continue;
						}
						goto IL_012F;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_012D;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num2 = 9;
							continue;
						}
						break;
					case 2:
						goto IL_0080;
					case 3:
						goto IL_00C3;
					case 4:
						goto IL_0080;
					case 5:
						if (--A_4 == 0)
						{
							num2 = 11;
							continue;
						}
						goto IL_00C3;
					case 6:
						return;
					case 7:
						if (A_7 < 2)
						{
							num2 = 1;
							continue;
						}
						A_4 = A_6;
						num2 = 3;
						continue;
					case 8:
						A_4 = A_6;
						num2 = 10;
						continue;
					case 9:
						if (A_7 == 1)
						{
							num2 = 8;
							continue;
						}
						return;
					case 10:
						goto IL_012F;
					case 11:
						goto IL_012D;
					}
					break;
					IL_0080:
					num2 = 7;
					continue;
					IL_00C3:
					int num3 = (int)A_8[A_9 + 2];
					int num4 = (int)A_8[A_9 + 3];
					A_0.ᜀ(out A_1[A_2], (int)A_8[A_9], num3, num4);
					A_0.ᜀ(out A_1[num], (int)A_8[A_9 + 1], num3, num4);
					A_2++;
					num++;
					A_9 += 4;
					num2 = 5;
					continue;
					IL_012D:
					A_2 += A_3 * 2 + A_6;
					num += A_3 * 2 + A_6;
					A_9 += A_10;
					A_7 -= 2;
					num2 = 2;
					continue;
					IL_012F:
					int num5 = (int)A_8[A_9 + 2];
					int num6 = (int)A_8[A_9 + 3];
					A_0.ᜀ(out A_1[A_2], (int)A_8[A_9], num5, num6);
					A_2++;
					A_9 += 4;
					num2 = 0;
				}
			}
			return;
		}
	}

	// Token: 0x06001E3A RID: 7738 RVA: 0x0017B9AC File Offset: 0x0017A9AC
	private static void ᜆ(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, byte[] A_8, int A_9, int A_10, int A_11, int A_12, int A_13)
	{
		int num = 14;
		for (;;)
		{
			switch (num)
			{
			case 0:
			{
				if (A_7-- <= 0)
				{
					num = 5;
					continue;
				}
				int num2 = A_6;
				num = 18;
				continue;
			}
			case 1:
				goto IL_01C2;
			case 2:
				num = 11;
				continue;
			case 3:
				num = 13;
				continue;
			case 4:
			{
				int num3;
				if (num3 >= 8)
				{
					goto IL_01B5;
				}
				A_1[A_2] = sprᲕ.ᜀ((int)A_8[A_9], (int)A_8[A_10], (int)A_8[A_11]);
				A_2++;
				A_9++;
				A_10++;
				A_11++;
				num3++;
				num = 6;
				continue;
			}
			case 5:
				return;
			case 6:
				goto IL_01A3;
			case 7:
				goto IL_01A3;
			case 8:
				goto IL_00E2;
			case 9:
			{
				int num4;
				if (num4 <= 0)
				{
					num = 1;
					continue;
				}
				A_1[A_2] = sprᲕ.ᜀ((int)A_8[A_9], (int)A_8[A_10], (int)A_8[A_11]);
				A_2++;
				A_9++;
				A_10++;
				A_11++;
				num4--;
				num = 8;
				continue;
			}
			case 10:
			{
				int num2;
				num2 -= 8;
				num = 20;
				continue;
			}
			case 11:
			{
				int num2;
				if (num2 <= 7)
				{
					num = 3;
					continue;
				}
				goto IL_01C2;
			}
			case 12:
				num = 17;
				continue;
			case 13:
			{
				int num2;
				if (num2 > 0)
				{
					num = 19;
					continue;
				}
				goto IL_01C2;
			}
			case 15:
			{
				int num2;
				if (num2 < 8)
				{
					num = 12;
					continue;
				}
				int num3 = 0;
				num = 7;
				continue;
			}
			case 16:
				goto IL_00E2;
			case 17:
			{
				int num2;
				if (num2 > 0)
				{
					num = 2;
					continue;
				}
				goto IL_01C2;
			}
			case 18:
				goto IL_0248;
			case 19:
			{
				int num2;
				int num4 = num2;
				num = 16;
				continue;
			}
			case 20:
				goto IL_0248;
			case 21:
				goto IL_0152;
			}
			goto IL_0068;
			IL_00E2:
			num = 9;
			continue;
			IL_0152:
			num = 0;
			continue;
			IL_0068:
			if (true)
			{
			}
			goto IL_0152;
			IL_01A3:
			num = 4;
			continue;
			IL_01B5:
			num = 10;
			continue;
			IL_01C2:
			A_9 += A_13;
			A_10 += A_13;
			A_11 += A_13;
			A_2 += A_3;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_01B5;
			default:
				if (false)
				{
				}
				num = 21;
				continue;
			}
			IL_0248:
			num = 15;
		}
	}

	// Token: 0x06001E3B RID: 7739 RVA: 0x0017BC24 File Offset: 0x0017AC24
	private static void ᜅ(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, byte[] A_8, int A_9, int A_10, int A_11, int A_12, int A_13)
	{
		int num = 19;
		for (;;)
		{
			switch (num)
			{
			case 0:
			{
				int num2;
				if (num2 <= 7)
				{
					num = 1;
					continue;
				}
				goto IL_01D0;
			}
			case 1:
				num = 20;
				continue;
			case 2:
				goto IL_01B1;
			case 3:
				goto IL_00E5;
			case 4:
			{
				int num2;
				if (num2 < 8)
				{
					num = 5;
					continue;
				}
				int num3 = 0;
				num = 16;
				continue;
			}
			case 5:
				num = 18;
				continue;
			case 6:
			{
				int num2;
				int num4 = num2;
				num = 10;
				continue;
			}
			case 7:
				goto IL_01D0;
			case 8:
			{
				int num2;
				num2 -= 8;
				num = 14;
				continue;
			}
			case 9:
				num = 0;
				continue;
			case 10:
				goto IL_00E5;
			case 11:
			{
				int num4;
				if (num4 <= 0)
				{
					num = 7;
					continue;
				}
				A_1[A_2] = sprᲕ.ᜀ((int)A_8[A_9], (int)A_8[A_10], (int)A_8[A_11], (int)A_8[A_12]);
				A_2++;
				A_9++;
				A_10++;
				A_11++;
				A_12++;
				num4--;
				num = 3;
				continue;
			}
			case 12:
			{
				if (A_7-- <= 0)
				{
					num = 15;
					continue;
				}
				int num2 = A_6;
				num = 21;
				continue;
			}
			case 13:
			{
				int num3;
				if (num3 >= 8)
				{
					goto IL_01C3;
				}
				A_1[A_2] = sprᲕ.ᜀ((int)A_8[A_9], (int)A_8[A_10], (int)A_8[A_11], (int)A_8[A_12]);
				A_2++;
				A_9++;
				A_10++;
				A_11++;
				A_12++;
				num3++;
				num = 2;
				continue;
			}
			case 14:
				goto IL_0265;
			case 15:
				return;
			case 16:
				goto IL_01B1;
			case 18:
			{
				int num2;
				if (num2 > 0)
				{
					num = 9;
					continue;
				}
				goto IL_01D0;
			}
			case 20:
			{
				int num2;
				if (num2 > 0)
				{
					if (true)
					{
					}
					num = 6;
					continue;
				}
				goto IL_01D0;
			}
			case 21:
				goto IL_0265;
			}
			goto IL_0068;
			IL_00E5:
			num = 11;
			continue;
			IL_0160:
			num = 12;
			continue;
			IL_0068:
			goto IL_0160;
			IL_01B1:
			num = 13;
			continue;
			IL_01C3:
			num = 8;
			continue;
			IL_01D0:
			A_9 += A_13;
			A_10 += A_13;
			A_11 += A_13;
			A_12 += A_13;
			A_2 += A_3;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_01C3;
			default:
				if (false)
				{
				}
				num = 17;
				continue;
			}
			IL_0265:
			num = 4;
		}
	}

	// Token: 0x06001E3C RID: 7740 RVA: 0x0017BEB8 File Offset: 0x0017AEB8
	private static void ᜄ(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, byte[] A_8, int A_9, int A_10, int A_11, int A_12, int A_13)
	{
		for (;;)
		{
			IL_0000:
			switch (0)
			{
			default:
			{
				int num = 6;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0000;
						default:
							if (false)
							{
							}
							A_9 += A_13;
							A_10 += A_13;
							A_11 += A_13;
							A_12 += A_13;
							A_2 += A_3;
							num = 4;
							continue;
						}
						break;
					case 1:
						return;
					case 2:
						goto IL_0071;
					case 3:
					{
						if (A_4-- <= 0)
						{
							num = 0;
							continue;
						}
						int num2 = (int)A_8[A_12];
						int num3 = ((int)A_8[A_9] * num2 + 127) / 255;
						int num4 = ((int)A_8[A_10] * num2 + 127) / 255;
						int num5 = ((int)A_8[A_11] * num2 + 127) / 255;
						A_1[A_2] = sprᲕ.ᜀ(num3, num4, num5, num2);
						A_2++;
						A_9++;
						A_10++;
						A_11++;
						A_12++;
						num = 2;
						continue;
					}
					case 5:
						if (true)
						{
						}
						if (A_7-- <= 0)
						{
							num = 1;
							continue;
						}
						A_4 = A_6;
						num = 7;
						continue;
					case 7:
						goto IL_0071;
					}
					goto IL_0040;
					IL_0071:
					num = 3;
					continue;
					IL_00C7:
					num = 5;
					continue;
					IL_0040:
					goto IL_00C7;
				}
				break;
			}
			}
		}
	}

	// Token: 0x06001E3D RID: 7741 RVA: 0x0017C030 File Offset: 0x0017B030
	private static void ᜃ(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, byte[] A_8, int A_9, int A_10, int A_11, int A_12, int A_13)
	{
		for (;;)
		{
			for (;;)
			{
				short[] array = sprὋ.ᜂ(A_8, 0, A_8.Length);
				A_9 /= 2;
				A_10 /= 2;
				A_11 /= 2;
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0080;
					case 1:
						goto IL_00D4;
					case 2:
						goto IL_0080;
					case 3:
						if (A_4 >= A_6)
						{
							num = 5;
							continue;
						}
						A_1[A_2] = sprᲕ.ᜀ(array[A_9], array[A_10], array[A_11]);
						A_2++;
						A_9++;
						A_10++;
						A_11++;
						A_4++;
						num = 2;
						continue;
					case 4:
						goto IL_00D4;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							A_9 += A_13;
							A_10 += A_13;
							A_11 += A_13;
							A_2 += A_3;
							if (true)
							{
							}
							num = 1;
							continue;
						}
						break;
					case 6:
						if (A_7-- <= 0)
						{
							num = 7;
							continue;
						}
						A_4 = 0;
						num = 0;
						continue;
					case 7:
						return;
					}
					break;
					IL_0080:
					num = 3;
					continue;
					IL_00D4:
					num = 6;
				}
			}
		}
	}

	// Token: 0x06001E3E RID: 7742 RVA: 0x0017C174 File Offset: 0x0017B174
	private static void ᜂ(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, byte[] A_8, int A_9, int A_10, int A_11, int A_12, int A_13)
	{
		for (;;)
		{
			for (;;)
			{
				short[] array = sprὋ.ᜂ(A_8, 0, A_8.Length);
				A_9 /= 2;
				A_10 /= 2;
				A_11 /= 2;
				A_12 /= 2;
				int num = 7;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0088;
					case 1:
						goto IL_00E4;
					case 2:
						goto IL_0088;
					case 3:
						return;
					case 4:
						if (A_4 >= A_6)
						{
							num = 6;
							continue;
						}
						A_1[A_2] = sprᲕ.ᜀ(array[A_9], array[A_10], array[A_11], array[A_12]);
						A_2++;
						A_9++;
						A_10++;
						A_11++;
						A_12++;
						A_4++;
						num = 0;
						continue;
					case 5:
						if (A_7-- <= 0)
						{
							num = 3;
							continue;
						}
						A_4 = 0;
						num = 2;
						continue;
					case 6:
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
							A_9 += A_13;
							A_10 += A_13;
							A_11 += A_13;
							A_12 += A_13;
							A_2 += A_3;
							num = 1;
							continue;
						}
						break;
					case 7:
						goto IL_00E4;
					}
					break;
					IL_0088:
					num = 4;
					continue;
					IL_00E4:
					num = 5;
				}
			}
		}
	}

	// Token: 0x06001E3F RID: 7743 RVA: 0x0017C2D4 File Offset: 0x0017B2D4
	private static void ᜁ(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, byte[] A_8, int A_9, int A_10, int A_11, int A_12, int A_13)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				short[] array = sprὋ.ᜂ(A_8, 0, A_8.Length);
				A_9 /= 2;
				A_10 /= 2;
				A_11 /= 2;
				A_12 /= 2;
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00F5;
					case 1:
						return;
					case 2:
						goto IL_0099;
					case 3:
						goto IL_0099;
					case 4:
						goto IL_00F5;
					case 5:
					{
						if (A_4-- <= 0)
						{
							goto IL_00AF;
						}
						int num2 = sprᲕ.ᜀ(array[A_12]);
						int num3 = (sprᲕ.ᜀ(array[A_9]) * num2 + 127) / 255;
						int num4 = (sprᲕ.ᜀ(array[A_10]) * num2 + 127) / 255;
						int num5 = (sprᲕ.ᜀ(array[A_11]) * num2 + 127) / 255;
						A_1[A_2] = sprᲕ.ᜀ(num3, num4, num5, num2);
						A_2++;
						A_9++;
						A_10++;
						A_11++;
						A_12++;
						num = 3;
						continue;
					}
					case 6:
						if (A_7-- <= 0)
						{
							if (true)
							{
							}
							num = 1;
							continue;
						}
						A_4 = A_6;
						num = 2;
						continue;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00AF;
						}
						if (false)
						{
						}
						A_9 += A_13;
						A_10 += A_13;
						A_11 += A_13;
						A_12 += A_13;
						A_2 += A_3;
						num = 0;
						continue;
					}
					break;
					IL_0099:
					num = 5;
					continue;
					IL_00AF:
					num = 7;
					continue;
					IL_00F5:
					num = 6;
				}
			}
			return;
		}
	}

	// Token: 0x06001E40 RID: 7744 RVA: 0x0017C490 File Offset: 0x0017B490
	private static void ᜀ(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, byte[] A_8, int A_9, int A_10, int A_11, int A_12, int A_13)
	{
		if (true)
		{
		}
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0060;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00EC;
				default:
					if (false)
					{
					}
					A_9 += A_13;
					A_10 += A_13;
					A_11 += A_13;
					A_2 += A_3;
					num = 1;
					continue;
				}
				break;
			case 3:
				if (A_7-- <= 0)
				{
					num = 6;
					continue;
				}
				goto IL_00EC;
			case 5:
				if (--A_4 == 0)
				{
					num = 2;
					continue;
				}
				goto IL_0060;
			case 6:
				return;
			}
			goto IL_0034;
			IL_0060:
			int num2;
			int num3;
			int num4;
			A_0.\u1718.ᜀ((int)A_8[A_9], (int)A_8[A_10], (int)A_8[A_11], out num2, out num3, out num4);
			A_1[A_2] = sprᲕ.ᜀ(num2, num3, num4);
			A_2++;
			A_9++;
			A_10++;
			A_11++;
			num = 5;
			continue;
			IL_00EC:
			A_4 = A_6;
			num = 0;
			continue;
			IL_0100:
			num = 3;
			continue;
			IL_0034:
			goto IL_0100;
		}
	}

	// Token: 0x06001E41 RID: 7745 RVA: 0x0017C5C0 File Offset: 0x0017B5C0
	private static void ᜀ(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, byte[] A_8, int A_9, int A_10)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = (int)A_0.ᜋ;
				byte[] u = A_0.\u1715;
				A_10 *= num;
				int num2 = 6;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_0078;
					case 1:
						goto IL_00D1;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_008B;
						default:
							if (false)
							{
							}
							A_9 += A_10;
							A_2 += A_3;
							num2 = 1;
							continue;
						}
						break;
					case 3:
						if (A_7-- <= 0)
						{
							num2 = 4;
							continue;
						}
						A_4 = A_6;
						num2 = 0;
						continue;
					case 4:
						return;
					case 5:
					{
						if (A_4-- <= 0)
						{
							goto IL_008B;
						}
						short num3 = (short)(byte.MaxValue - A_8[A_9 + 3]);
						short num4 = num3 * (short)(byte.MaxValue - A_8[A_9]) / 255;
						short num5 = num3 * (short)(byte.MaxValue - A_8[A_9 + 1]) / 255;
						short num6 = num3 * (short)(byte.MaxValue - A_8[A_9 + 2]) / 255;
						A_1[A_2] = sprᲕ.ᜀ((int)u[(int)num4], (int)u[(int)num5], (int)u[(int)num6]);
						A_2++;
						A_9 += num;
						num2 = 7;
						continue;
					}
					case 6:
						goto IL_00D1;
					case 7:
						goto IL_0078;
					}
					break;
					IL_0078:
					num2 = 5;
					continue;
					IL_008B:
					num2 = 2;
					continue;
					IL_00D1:
					num2 = 3;
				}
			}
			return;
		}
	}

	// Token: 0x06001E42 RID: 7746 RVA: 0x0017C74C File Offset: 0x0017B74C
	// Note: this type is marked as 'beforefieldinit'.
	static sprᲕ()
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
		sprᲕ.\u171A = new spr\u239D(new float[] { 3.241f, -1.5374f, -0.4986f }, new float[] { -0.9692f, 1.876f, 0.0416f }, new float[] { 0.0556f, -0.204f, 1.057f }, 100f, 100f, 100f, 255, 255, 255, 1f, 1f, 1f, 2.4f, 2.4f, 2.4f);
	}

	// Token: 0x04001A4F RID: 6735
	internal const string ᜀ = "PhotometricInterpretation";

	// Token: 0x04001A50 RID: 6736
	private const int ᜁ = -16777216;

	// Token: 0x04001A51 RID: 6737
	private const int ᜂ = 1;

	// Token: 0x04001A52 RID: 6738
	private const int ᜃ = 2;

	// Token: 0x04001A53 RID: 6739
	private sprὋ ᜄ;

	// Token: 0x04001A54 RID: 6740
	private bool ᜅ;

	// Token: 0x04001A55 RID: 6741
	private bool ᜆ;

	// Token: 0x04001A56 RID: 6742
	private ExtraSample ᜇ;

	// Token: 0x04001A57 RID: 6743
	private int ᜈ;

	// Token: 0x04001A58 RID: 6744
	private int ᜉ;

	// Token: 0x04001A59 RID: 6745
	private short ᜊ;

	// Token: 0x04001A5A RID: 6746
	private short ᜋ;

	// Token: 0x04001A5B RID: 6747
	private Orientation ᜌ;

	// Token: 0x04001A5C RID: 6748
	private Orientation ᜍ;

	// Token: 0x04001A5D RID: 6749
	private Photometric ᜎ;

	// Token: 0x04001A5E RID: 6750
	private short[] ᜏ;

	// Token: 0x04001A5F RID: 6751
	private short[] ᜐ;

	// Token: 0x04001A60 RID: 6752
	private short[] ᜑ;

	// Token: 0x04001A61 RID: 6753
	private sprᲕ.ᜀ \u1712;

	// Token: 0x04001A62 RID: 6754
	private sprᲕ.ᜂ \u1713;

	// Token: 0x04001A63 RID: 6755
	private sprᲕ.ᜁ \u1714;

	// Token: 0x04001A64 RID: 6756
	private byte[] \u1715;

	// Token: 0x04001A65 RID: 6757
	private int[][] \u1716;

	// Token: 0x04001A66 RID: 6758
	private int[][] \u1717;

	// Token: 0x04001A67 RID: 6759
	private spr\u1ACA \u1718;

	// Token: 0x04001A68 RID: 6760
	private spr\u21AC \u1719;

	// Token: 0x04001A69 RID: 6761
	private static readonly spr\u239D \u171A;

	// Token: 0x04001A6A RID: 6762
	internal int \u171B;

	// Token: 0x04001A6B RID: 6763
	internal int \u171C;

	// Token: 0x0200047C RID: 1148
	// (Invoke) Token: 0x06001E44 RID: 7748
	public delegate void ᜂ(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, byte[] A_8, int A_9, int A_10);

	// Token: 0x0200047D RID: 1149
	// (Invoke) Token: 0x06001E48 RID: 7752
	public delegate void ᜁ(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, byte[] A_8, int A_9, int A_10, int A_11, int A_12, int A_13);

	// Token: 0x0200047E RID: 1150
	// (Invoke) Token: 0x06001E4C RID: 7756
	public delegate bool ᜀ(sprᲕ A_0, int[] A_1, int A_2, int A_3, int A_4);
}
