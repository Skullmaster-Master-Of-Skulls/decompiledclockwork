using System;
using System.Text;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Tags
{
	// Token: 0x02000056 RID: 86
	public abstract class ICCTag
	{
		// Token: 0x06000214 RID: 532 RVA: 0x0006BE8C File Offset: 0x0006AE8C
		public static string typeString(int type)
		{
			int num = 1;
			int num2 = 12;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0213;
				default:
					if (false)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_0182;
					case 1:
						if (type == ICCTag.ᜮ)
						{
							num2 = 7;
							continue;
						}
						num2 = 10;
						continue;
					case 2:
						goto IL_01F0;
					case 3:
						if (type == ICCTag.ᜬ)
						{
							num2 = 6;
							continue;
						}
						num2 = 19;
						continue;
					case 4:
						if (true)
						{
						}
						if (type == ICCTag.ᜨ)
						{
							num2 = 17;
							continue;
						}
						num2 = 11;
						continue;
					case 5:
						if (type == ICCTag.ᜫ)
						{
							num2 = 0;
							continue;
						}
						num2 = 3;
						continue;
					case 6:
						goto IL_0275;
					case 7:
						goto IL_011E;
					case 8:
						goto IL_015F;
					case 9:
						goto IL_009B;
					case 10:
						if (type == ICCTag.ᜯ)
						{
							num2 = 8;
							continue;
						}
						goto IL_0289;
					case 11:
						if (type == ICCTag.ᜩ)
						{
							num2 = 2;
							continue;
						}
						num2 = 15;
						continue;
					case 13:
						goto IL_0243;
					case 14:
						goto IL_00BE;
					case 15:
						if (type == ICCTag.ᜪ)
						{
							num2 = 13;
							continue;
						}
						num2 = 5;
						continue;
					case 16:
						if (type == ICCTag.ᜧ)
						{
							num2 = 18;
							continue;
						}
						num2 = 4;
						continue;
					case 17:
						goto IL_00FB;
					case 18:
						goto IL_0213;
					case 19:
						if (type == ICCTag.ᜭ)
						{
							num2 = 14;
							continue;
						}
						num2 = 1;
						continue;
					}
					if (type == ICCTag.ᜦ)
					{
						num2 = 9;
					}
					else
					{
						num2 = 16;
					}
					break;
				}
			}
			IL_009B:
			return PdfNamedAction.b("᭾\ue480\uf082\ue684", num);
			IL_00BE:
			return PdfNamedAction.b("౾\ue880\ue482ꖄ", num);
			IL_00FB:
			return PdfNamedAction.b("᱾\uf480\uf182\uf384", num);
			IL_011E:
			return PdfNamedAction.b("ॾ\ue880\ue682\uf284", num);
			IL_015F:
			return PdfNamedAction.b("᭾\ue080\uf782\ue484", num);
			IL_0182:
			return PdfNamedAction.b("彾\udb80\uda82\udd84", num);
			IL_01F0:
			return PdfNamedAction.b("ॾ\uf380\uf682\ue684", num);
			IL_0213:
			return PdfNamedAction.b("᭾\ue480\uf082\ue684", num);
			IL_0243:
			return PdfNamedAction.b("❾\ud880\ud982ꖄ", num);
			IL_0275:
			return PdfNamedAction.b("ቾ\ue480\ue282\uf684", num);
			IL_0289:
			return PdfNamedAction.b("ᵾ\ue080\ue782ꖄ\uf386\ue888\uec8a권ﮎ\ue890\ue392\uf094", num);
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0006C130 File Offset: 0x0006B130
		public static string signatureString(int signature)
		{
			int num = 12;
			int num2 = 24;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (signature == ICCTag.ᜣ)
					{
						num2 = 21;
						continue;
					}
					num2 = 16;
					continue;
				case 1:
					if (signature == ICCTag.ᜡ)
					{
						num2 = 7;
						continue;
					}
					num2 = 14;
					continue;
				case 2:
					if (signature == ICCTag.\u171A)
					{
						num2 = 20;
						continue;
					}
					num2 = 6;
					continue;
				case 3:
					goto IL_0109;
				case 4:
					goto IL_0173;
				case 5:
					goto IL_01E6;
				case 6:
					if (signature == ICCTag.\u171B)
					{
						num2 = 15;
						continue;
					}
					num2 = 11;
					continue;
				case 7:
					goto IL_02C6;
				case 8:
					if (signature == ICCTag.\u171D)
					{
						num2 = 5;
						continue;
					}
					num2 = 12;
					continue;
				case 9:
					if (signature == ICCTag.\u1719)
					{
						goto IL_0307;
					}
					num2 = 2;
					continue;
				case 10:
					if (true)
					{
					}
					if (signature == ICCTag.ᜥ)
					{
						num2 = 4;
						continue;
					}
					goto IL_034C;
				case 11:
					if (signature == ICCTag.\u171C)
					{
						num2 = 18;
						continue;
					}
					num2 = 8;
					continue;
				case 12:
					if (signature == ICCTag.\u171E)
					{
						num2 = 19;
						continue;
					}
					num2 = 13;
					continue;
				case 13:
					if (signature == ICCTag.ᜠ)
					{
						num2 = 3;
						continue;
					}
					num2 = 1;
					continue;
				case 14:
					if (signature == ICCTag.ᜢ)
					{
						num2 = 22;
						continue;
					}
					num2 = 0;
					continue;
				case 15:
					goto IL_021B;
				case 16:
					if (signature == ICCTag.ᜤ)
					{
						num2 = 17;
						continue;
					}
					num2 = 10;
					continue;
				case 17:
					goto IL_01B1;
				case 18:
					goto IL_02EC;
				case 19:
					goto IL_02A0;
				case 20:
					goto IL_023E;
				case 21:
					goto IL_0338;
				case 22:
					goto IL_00E3;
				case 23:
					goto IL_00BD;
				case 24:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0307;
					}
					if (false)
					{
					}
					break;
				case 25:
					goto IL_0312;
				}
				if (signature == ICCTag.\u1718)
				{
					num2 = 23;
					continue;
				}
				num2 = 9;
				continue;
				IL_0307:
				num2 = 25;
			}
			IL_00BD:
			return PdfNamedAction.b("\ue989ﲋﲍ\ue48f", num);
			IL_00E3:
			return PdfNamedAction.b("\ue889\ud88b\udc8d펏", num);
			IL_0109:
			return PdfNamedAction.b("\uf889\ud88b\udc8d펏", num);
			IL_0173:
			return PdfNamedAction.b("\uee89\ue18b\uea8d\uf48f", num);
			IL_01B1:
			return PdfNamedAction.b("\uee89\ue18b\ue08d\uf48f", num);
			IL_01E6:
			return PdfNamedAction.b("\ued89풋힍쪏", num);
			IL_021B:
			return PdfNamedAction.b("\ue889\ue78bﺍ\ue48f", num);
			IL_023E:
			return PdfNamedAction.b("ﶉ\uf88bﺍ\ue48f", num);
			IL_02A0:
			return PdfNamedAction.b("\ue889풋힍쪏", num);
			IL_02C6:
			return PdfNamedAction.b("\ued89\ud88b\udc8d펏", num);
			IL_02EC:
			return PdfNamedAction.b("\uf889풋힍쪏", num);
			IL_0312:
			return PdfNamedAction.b("\uee89\ue98bﶍ\uf38f", num);
			IL_0338:
			return PdfNamedAction.b("\ue189\ud88b\udc8d펏", num);
			IL_034C:
			return PdfNamedAction.b("\ue889\ued8b\uea8d낏\ue691\uf593\uf195뢗\ue999\uf59b劣캟쎡킣펥\udaa7쾩", num);
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0006C498 File Offset: 0x0006B498
		public static ICCTag createInstance(int signature, byte[] data, int offset, int count)
		{
			int num = 10;
			int @int;
			for (;;)
			{
				@int = ICCProfile.getInt(data, offset);
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (@int == ICCTag.ᜫ)
						{
							num2 = 13;
							continue;
						}
						if (true)
						{
						}
						num2 = 12;
						continue;
					case 1:
						if (@int == ICCTag.ᜩ)
						{
							num2 = 10;
							continue;
						}
						num2 = 19;
						continue;
					case 2:
						goto IL_00A7;
					case 3:
						goto IL_01D3;
					case 4:
						if (@int == ICCTag.ᜦ)
						{
							num2 = 11;
							continue;
						}
						num2 = 14;
						continue;
					case 5:
						goto IL_021D;
					case 6:
						if (@int == ICCTag.ᜪ)
						{
							num2 = 18;
							continue;
						}
						num2 = 0;
						continue;
					case 7:
						goto IL_024A;
					case 8:
						if (@int == ICCTag.ᜮ)
						{
							num2 = 16;
							continue;
						}
						num2 = 15;
						continue;
					case 9:
						if (@int == ICCTag.ᜭ)
						{
							num2 = 2;
							continue;
						}
						num2 = 8;
						continue;
					case 10:
						goto IL_0151;
					case 11:
						goto IL_0084;
					case 12:
						if (@int == ICCTag.ᜨ)
						{
							num2 = 5;
							continue;
						}
						num2 = 1;
						continue;
					case 13:
						goto IL_01B0;
					case 14:
						if (@int == ICCTag.ᜧ)
						{
							num2 = 3;
							continue;
						}
						num2 = 6;
						continue;
					case 15:
						if (@int == ICCTag.ᜯ)
						{
							num2 = 17;
							continue;
						}
						goto IL_0259;
					case 16:
						goto IL_00F7;
					case 17:
						goto IL_012E;
					case 18:
						goto IL_00D7;
					case 19:
						if (@int == ICCTag.ᜬ)
						{
							num2 = 7;
							continue;
						}
						num2 = 9;
						continue;
					}
					break;
				}
			}
			IL_0084:
			return new ICCTextDescriptionType(signature, data, offset, count);
			IL_00A7:
			return new ICCSignatureType(signature, data, offset, count);
			IL_00D7:
			return new ICCXYZType(signature, data, offset, count);
			IL_00F7:
			return new ICCViewType(signature, data, offset, count);
			IL_012E:
			return new ICCDataType(signature, data, offset, count);
			IL_0151:
			return new ICCCurveTypeReverse(signature, data, offset, count);
			IL_01B0:
			return new ICCXYZTypeReverse(signature, data, offset, count);
			IL_01D3:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				break;
			}
			return new ICCTextType(signature, data, offset, count);
			IL_021D:
			return new ICCCurveType(signature, data, offset, count);
			IL_024A:
			return new ICCMeasurementType(signature, data, offset, count);
			IL_0259:
			throw new ArgumentException(string.Concat(new object[]
			{
				PdfNamedAction.b("\uea87\ueb89\ue88b꺍\ue48f\uf391\uf393뚕\uec97\ue399\uec9bﮝ骟芡", num),
				Encoding.ASCII.GetString(BitConverter.GetBytes(@int)),
				PdfNamedAction.b("ꂇ", num),
				@int,
				PdfNamedAction.b("ꆇ", num)
			}));
		}

		// Token: 0x06000217 RID: 535 RVA: 0x0006C760 File Offset: 0x0006B760
		protected internal ICCTag(int signature, byte[] data, int offset, int count)
		{
			this.signature = signature;
			this.data = data;
			this.offset = offset;
			this.count = count;
			this.type = ICCProfile.getInt(data, offset);
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0006C7A0 File Offset: 0x0006B7A0
		public override string ToString()
		{
			int num = 15;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return ICCTag.signatureString(this.signature) + PdfNamedAction.b("람", num) + ICCTag.typeString(this.type);
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0006C810 File Offset: 0x0006B810
		static ICCTag()
		{
			int num = 8;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			ICCTag.\u1718 = ICCTag.ᜀ(PdfNamedAction.b("\ue585\uf887\uf889\uf88b", num));
			ICCTag.\u1719 = ICCTag.ᜀ(PdfNamedAction.b("\ue285\ued87黎\uef8b", num));
			ICCTag.\u171A = ICCTag.ᜀ(PdfNamedAction.b("\uf185ﲇ憎\uf88b", num));
			ICCTag.\u171B = ICCTag.ᜀ(PdfNamedAction.b("\ue485\ue387憎\uf88b", num));
			ICCTag.\u171C = ICCTag.ᜀ(PdfNamedAction.b("\uf485킇펉횋", num));
			ICCTag.\u171D = ICCTag.ᜀ(PdfNamedAction.b("\ue185킇펉횋", num));
			ICCTag.\u171E = ICCTag.ᜀ(PdfNamedAction.b("\ue485킇펉횋", num));
			ICCTag.ᜟ = ICCTag.ᜀ(PdfNamedAction.b("\ued85킇펉횋", num));
			ICCTag.ᜠ = ICCTag.ᜀ(PdfNamedAction.b("\uf485\udc87\ud889쾋", num));
			ICCTag.ᜡ = ICCTag.ᜀ(PdfNamedAction.b("\ue185\udc87\ud889쾋", num));
			ICCTag.ᜢ = ICCTag.ᜀ(PdfNamedAction.b("\ue485\udc87\ud889쾋", num));
			ICCTag.ᜣ = ICCTag.ᜀ(PdfNamedAction.b("\ued85\udc87\ud889쾋", num));
			ICCTag.ᜤ = ICCTag.ᜀ(PdfNamedAction.b("\ue285\ue587\ue489\ue88b", num));
			ICCTag.ᜥ = ICCTag.ᜀ(PdfNamedAction.b("\ue285\ue587\uee89\ue88b", num));
			ICCTag.ᜦ = ICCTag.ᜀ(PdfNamedAction.b("\ue285\ued87黎\uef8b", num));
			ICCTag.ᜧ = ICCTag.ᜀ(PdfNamedAction.b("\uf285\ued87\uf289\uf88b", num));
			ICCTag.ᜨ = ICCTag.ᜀ(PdfNamedAction.b("\ue585ﶇ\uf889懲", num));
			ICCTag.ᜩ = ICCTag.ᜀ(PdfNamedAction.b("\uf085慎ﾉ\uef8b", num));
			ICCTag.ᜪ = ICCTag.ᜀ(PdfNamedAction.b("\ude85톇킉겋", num));
			ICCTag.ᜫ = ICCTag.ᜀ(PdfNamedAction.b("ꚅ튇펉풋", num));
			ICCTag.ᜬ = ICCTag.ᜀ(PdfNamedAction.b("\ueb85\ued87\ueb89ﾋ", num));
			ICCTag.ᜭ = ICCTag.ᜀ(PdfNamedAction.b("\uf585\ue187\ued89겋", num));
			ICCTag.ᜮ = ICCTag.ᜀ(PdfNamedAction.b("\uf085\ue187\uef89ﮋ", num));
			ICCTag.ᜯ = ICCTag.ᜀ(PdfNamedAction.b("\ue285\ue987ﺉ\ued8b", num));
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0006CA94 File Offset: 0x0006BA94
		private static int ᜀ(string A_0)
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
			byte[] bytes = Encoding.ASCII.GetBytes(A_0);
			Array.Reverse(bytes);
			return BitConverter.ToInt32(bytes, 0);
		}

		// Token: 0x040003F8 RID: 1016
		private const string ᜀ = "cprt";

		// Token: 0x040003F9 RID: 1017
		private int[] \u25D8\u0092\u0095\u0087;

		// Token: 0x040003FA RID: 1018
		private const string ᜁ = "desc";

		// Token: 0x040003FB RID: 1019
		private const string ᜂ = "wtpt";

		// Token: 0x040003FC RID: 1020
		private const string ᜃ = "bkpt";

		// Token: 0x040003FD RID: 1021
		private const string ᜄ = "rXYZ";

		// Token: 0x040003FE RID: 1022
		private const string ᜅ = "gXYZ";

		// Token: 0x040003FF RID: 1023
		private const string ᜆ = "bXYZ";

		// Token: 0x04000400 RID: 1024
		private const string ᜇ = "kXYZ";

		// Token: 0x04000401 RID: 1025
		private const string ᜈ = "rTRC";

		// Token: 0x04000402 RID: 1026
		private const string ᜉ = "gTRC";

		// Token: 0x04000403 RID: 1027
		private const string ᜊ = "bTRC";

		// Token: 0x04000404 RID: 1028
		private const string ᜋ = "kTRC";

		// Token: 0x04000405 RID: 1029
		private const string ᜌ = "dmnd";

		// Token: 0x04000406 RID: 1030
		private const string ᜍ = "dmdd";

		// Token: 0x04000407 RID: 1031
		private const string ᜎ = "desc";

		// Token: 0x04000408 RID: 1032
		private const string ᜏ = "text";

		// Token: 0x04000409 RID: 1033
		private const string ᜐ = "curv";

		// Token: 0x0400040A RID: 1034
		private const string ᜑ = "vruc";

		// Token: 0x0400040B RID: 1035
		private const string \u1712 = "XYZ ";

		// Token: 0x0400040C RID: 1036
		private const string \u1713 = " ZYX";

		// Token: 0x0400040D RID: 1037
		private const string \u1714 = "meas";

		// Token: 0x0400040E RID: 1038
		private const string \u1715 = "sig ";

		// Token: 0x0400040F RID: 1039
		private const string \u1716 = "view";

		// Token: 0x04000410 RID: 1040
		private const string \u1717 = "data";

		// Token: 0x04000411 RID: 1041
		private static readonly int \u1718;

		// Token: 0x04000412 RID: 1042
		private static readonly int \u1719;

		// Token: 0x04000413 RID: 1043
		private static readonly int \u171A;

		// Token: 0x04000414 RID: 1044
		private static readonly int \u171B;

		// Token: 0x04000415 RID: 1045
		private static readonly int \u171C;

		// Token: 0x04000416 RID: 1046
		private static readonly int \u171D;

		// Token: 0x04000417 RID: 1047
		private static readonly int \u171E;

		// Token: 0x04000418 RID: 1048
		private static readonly int ᜟ;

		// Token: 0x04000419 RID: 1049
		private static readonly int ᜠ;

		// Token: 0x0400041A RID: 1050
		private static readonly int ᜡ;

		// Token: 0x0400041B RID: 1051
		private static readonly int ᜢ;

		// Token: 0x0400041C RID: 1052
		private static readonly int ᜣ;

		// Token: 0x0400041D RID: 1053
		private static readonly int ᜤ;

		// Token: 0x0400041E RID: 1054
		private static readonly int ᜥ;

		// Token: 0x0400041F RID: 1055
		private static readonly int ᜦ;

		// Token: 0x04000420 RID: 1056
		private static readonly int ᜧ;

		// Token: 0x04000421 RID: 1057
		private static readonly int ᜨ;

		// Token: 0x04000422 RID: 1058
		private static readonly int ᜩ;

		// Token: 0x04000423 RID: 1059
		private float \u2460\u00A9\u009E\u0099;

		// Token: 0x04000424 RID: 1060
		private static readonly int ᜪ;

		// Token: 0x04000425 RID: 1061
		private static readonly int ᜫ;

		// Token: 0x04000426 RID: 1062
		private static readonly int ᜬ;

		// Token: 0x04000427 RID: 1063
		private static readonly int ᜭ;

		// Token: 0x04000428 RID: 1064
		private static readonly int ᜮ;

		// Token: 0x04000429 RID: 1065
		private static readonly int ᜯ;

		// Token: 0x0400042A RID: 1066
		public int signature;

		// Token: 0x0400042B RID: 1067
		public int type;

		// Token: 0x0400042C RID: 1068
		public byte[] data;

		// Token: 0x0400042D RID: 1069
		public int offset;

		// Token: 0x0400042E RID: 1070
		public int count;
	}
}
