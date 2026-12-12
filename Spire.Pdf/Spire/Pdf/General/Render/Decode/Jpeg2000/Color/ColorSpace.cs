using System;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Color.boxes;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Icc;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.codestream.reader;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.io;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Color
{
	// Token: 0x02000F6B RID: 3947
	public class ColorSpace
	{
		// Token: 0x17000C3B RID: 3131
		// (get) Token: 0x06007514 RID: 29972 RVA: 0x005EC4F4 File Offset: 0x005EB4F4
		public virtual byte[] ICCProfile
		{
			get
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
				return this.ᜆ.ICCProfile;
			}
		}

		// Token: 0x17000C3C RID: 3132
		// (get) Token: 0x06007515 RID: 29973 RVA: 0x005EC53C File Offset: 0x005EB53C
		public virtual ColorSpace.MethodEnum Method
		{
			get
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
				return this.ᜆ.Method;
			}
		}

		// Token: 0x17000C3D RID: 3133
		// (get) Token: 0x06007516 RID: 29974 RVA: 0x005EC584 File Offset: 0x005EB584
		public virtual PaletteBox PaletteBox
		{
			get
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
				return this.ᜄ;
			}
		}

		// Token: 0x17000C3E RID: 3134
		// (get) Token: 0x06007517 RID: 29975 RVA: 0x005EC5C8 File Offset: 0x005EB5C8
		public virtual int PaletteChannels
		{
			get
			{
				if (this.ᜄ != null)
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
						break;
					}
					if (true)
					{
					}
					return this.ᜄ.NumColumns;
				}
				return 0;
			}
		}

		// Token: 0x17000C3F RID: 3135
		// (get) Token: 0x06007518 RID: 29976 RVA: 0x005EC61C File Offset: 0x005EB61C
		public virtual bool Palettized
		{
			get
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
				return this.ᜄ != null;
			}
		}

		// Token: 0x06007519 RID: 29977 RVA: 0x005EC664 File Offset: 0x005EB664
		public static string indent(string ident, StringBuilder instr)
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
			return ColorSpace.indent(ident, instr.ToString());
		}

		// Token: 0x0600751A RID: 29978 RVA: 0x005EC6AC File Offset: 0x005EB6AC
		public static string indent(string ident, string instr)
		{
			StringBuilder stringBuilder;
			for (;;)
			{
				stringBuilder = new StringBuilder(instr);
				char c = ColorSpace.eol[0];
				int num = stringBuilder.Length;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (--num <= 0)
						{
							num2 = 3;
							continue;
						}
						goto IL_009A;
					case 1:
						goto IL_0044;
					case 2:
						if (stringBuilder[num] == c)
						{
							num2 = 5;
							continue;
						}
						goto IL_0044;
					case 3:
						goto IL_0064;
					case 4:
						goto IL_0044;
					case 5:
						stringBuilder.Insert(num + 1, ident);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_009A;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					}
					break;
					IL_0044:
					if (true)
					{
					}
					num2 = 0;
					continue;
					IL_009A:
					num2 = 2;
				}
			}
			IL_0064:
			return ident + stringBuilder.ToString();
		}

		// Token: 0x0600751B RID: 29979 RVA: 0x005EC78C File Offset: 0x005EB78C
		public ColorSpace(RandomAccessIO in_Renamed, HeaderDecoder hd, ParameterList pl)
		{
			this.pl = pl;
			this.ᜉ = in_Renamed;
			this.hd = hd;
			this.getBoxes();
		}

		// Token: 0x0600751C RID: 29980 RVA: 0x005EC7BC File Offset: 0x005EB7BC
		protected internal void getBoxes()
		{
			int num = 14;
			switch (0)
			{
			default:
				for (;;)
				{
					long num2 = 0L;
					int num3 = 0;
					byte[] array = new byte[16];
					int num4 = 0;
					int num5 = 36;
					for (;;)
					{
						int num7;
						switch (num5)
						{
						case 0:
							goto IL_054D;
						case 1:
							goto IL_05AD;
						case 2:
							num5 = 49;
							continue;
						case 3:
							goto IL_035E;
						case 4:
							if (this.ᜄ == null)
							{
								num5 = 11;
								continue;
							}
							goto IL_061F;
						case 5:
						{
							int num6;
							if (num6 != 1885564018)
							{
								num5 = 21;
								continue;
							}
							this.ᜄ = new PaletteBox(this.ᜉ, num3);
							num5 = 40;
							continue;
						}
						case 6:
							if (this.ᜅ == null)
							{
								num5 = 14;
								continue;
							}
							goto IL_0270;
						case 7:
							if (num7 != 1783636000)
							{
								num5 = 26;
								continue;
							}
							goto IL_0416;
						case 8:
							goto IL_054D;
						case 9:
							goto IL_043B;
						case 10:
							if (this.ᜈ == null)
							{
								num5 = 53;
								continue;
							}
							num5 = 4;
							continue;
						case 11:
							num5 = 6;
							continue;
						case 12:
							goto IL_02C8;
						case 13:
							if (this.ᜄ != null)
							{
								num5 = 47;
								continue;
							}
							return;
						case 14:
							goto IL_061F;
						case 15:
							goto IL_043B;
						case 16:
							num5 = 22;
							continue;
						case 17:
							num5 = 5;
							continue;
						case 18:
							goto IL_0339;
						case 19:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0414;
							default:
								if (false)
								{
								}
								if (num4 == 0)
								{
									num5 = 43;
									continue;
								}
								goto IL_0416;
							}
							break;
						case 20:
						{
							int num6;
							if (num6 <= 1668112752)
							{
								num5 = 35;
								continue;
							}
							num5 = 52;
							continue;
						}
						case 21:
							num5 = 33;
							continue;
						case 22:
						{
							int num6;
							if (num6 != 1668112752)
							{
								num5 = 31;
								continue;
							}
							this.ᜅ = new ComponentMappingBox(this.ᜉ, num3);
							num5 = 8;
							continue;
						}
						case 23:
							num4++;
							num3 = (int)((long)num3 + num2);
							num5 = 25;
							continue;
						case 24:
						{
							int num6;
							if (num6 != 1667523942)
							{
								num5 = 16;
								continue;
							}
							this.ᜇ = new ChannelDefinitionBox(this.ᜉ, num3);
							num5 = 0;
							continue;
						}
						case 25:
							goto IL_02CD;
						case 26:
							goto IL_061A;
						case 27:
							goto IL_05B2;
						case 28:
							num2 = Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.ICCProfile.getLong(array, 8);
							num5 = 27;
							continue;
						case 29:
						{
							if (num2 == 1L)
							{
								num5 = 12;
								continue;
							}
							num7 = Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.ICCProfile.getInt(array, 4);
							int num6 = num7;
							num5 = 20;
							continue;
						}
						case 30:
							if (num7 != 1718909296)
							{
								num5 = 3;
								continue;
							}
							goto IL_0316;
						case 31:
							num5 = 42;
							continue;
						case 32:
							if (this.ᜅ == null)
							{
								num5 = 1;
								continue;
							}
							return;
						case 33:
							goto IL_054D;
						case 34:
							num5 = 30;
							continue;
						case 35:
							num5 = 24;
							continue;
						case 36:
							goto IL_02CD;
						case 37:
							goto IL_03CB;
						case 38:
							goto IL_054D;
						case 39:
						{
							if (num7 != 1785737832)
							{
								if (true)
								{
								}
								num5 = 23;
								continue;
							}
							long num8 = (long)num3 + num2;
							num5 = 45;
							continue;
						}
						case 40:
							goto IL_054D;
						case 41:
							if (num7 == 1785737827)
							{
								num5 = 18;
								continue;
							}
							num5 = 39;
							continue;
						case 42:
							goto IL_054D;
						case 43:
							num5 = 7;
							continue;
						case 44:
							if (num2 == 1L)
							{
								num5 = 28;
								continue;
							}
							goto IL_05B2;
						case 45:
							if (num2 == 1L)
							{
								num5 = 51;
								continue;
							}
							goto IL_03CB;
						case 46:
							if (num4 == 1)
							{
								num5 = 34;
								continue;
							}
							goto IL_0316;
						case 47:
							num5 = 32;
							continue;
						case 48:
							num5 = 10;
							continue;
						case 49:
						{
							int num6;
							if (num6 != 1768449138)
							{
								num5 = 17;
								continue;
							}
							this.ᜈ = new ImageHeaderBox(this.ᜉ, num3);
							num5 = 54;
							continue;
						}
						case 50:
						{
							long num8;
							if ((long)num3 >= num8)
							{
								num5 = 48;
								continue;
							}
							this.ᜉ.seek(num3);
							this.ᜉ.readFully(array, 0, 16);
							num2 = (long)Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.ICCProfile.getInt(array, 0);
							num5 = 29;
							continue;
						}
						case 51:
							goto IL_0414;
						case 52:
						{
							int num6;
							if (num6 != 1668246642)
							{
								num5 = 2;
								continue;
							}
							this.ᜆ = new ColorSpecificationBox(this.ᜉ, num3);
							num5 = 38;
							continue;
						}
						case 53:
							goto IL_01AA;
						case 54:
							goto IL_054D;
						}
						break;
						IL_02CD:
						this.ᜉ.seek(num3);
						this.ᜉ.readFully(array, 0, 16);
						num2 = (long)Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.ICCProfile.getInt(array, 0);
						num5 = 44;
						continue;
						IL_0316:
						num5 = 41;
						continue;
						IL_03CB:
						num3 += 8;
						num5 = 15;
						continue;
						IL_0414:
						num3 += 8;
						num5 = 37;
						continue;
						IL_0416:
						num5 = 46;
						continue;
						IL_043B:
						num5 = 50;
						continue;
						IL_054D:
						num3 = (int)((long)num3 + num2);
						num5 = 9;
						continue;
						IL_05B2:
						num7 = Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.ICCProfile.getInt(array, 4);
						num5 = 19;
						continue;
						IL_061F:
						num5 = 13;
					}
				}
				IL_01AA:
				throw new ColorSpaceException(PdfNamedAction.b("\ue58b\ue38d\uf18f\uf591\uf193뚕\uf097ﾙﶛ瞧얟킡蒣쒥잧튩貫삭\udfaf욱钳킵ힷ쾹튻\udabd", num));
				IL_0270:
				throw new ColorSpaceException(PdfNamedAction.b("ﲋ\uef8dﲏ\uf791\ue093\ue295ﶗ몙ﺛ\uf19d\ud89f芡얣좥첧誩쾫솭\uddaf슱\udbb3\ud8b5\uddb7풹좻麽궿ꏁ듃뛅ꇇ\ua4c9ꯋ\ueecd닏뷑곓\uf6d5뇗듙뿛뇝軟釡跣闥鳧迩苫跭觯", num));
				IL_02C8:
				throw new ColorSpaceException(PdfNamedAction.b("즋\uf68d\ue48f\uf791望\uf295ﶗﺙ벛\uf29d얟첡쎣튥삧誩캫솭좯ힱ잳隵횷햹좻麽뎿럁듃뛅Ꟈ룉룋ꯍ듏", num));
				IL_0339:
				throw new ColorSpaceException(PdfNamedAction.b("\ue48b\ueb8d\uf18f\uf691\uf193\ue495뢗\uf899\uf39b\ue69d肟첡쮣튥袧첩쎫\udbad\udeaf횱钳\udfb5횷骹햻펽ꆿꗁꇃ", num));
				IL_035E:
				throw new ColorSpaceException(PdfNamedAction.b("ﾋ\ueb8d\uf38f\ufd91望\uf295뢗\uf899\uf39b\ue69d肟쮡쪣蚥솧잩춫즭햯銱\udab3\ud9b5첷骹\udabbힽ겿ꟁ", num));
				IL_05AD:
				goto IL_0270;
				IL_061A:
				throw new ColorSpaceException(PdfNamedAction.b("\uea8b\ue78d\ue28f\ue191\ue093뚕流\uf599\ue49b뺝즟첡蒣쾥얧쮩쮫쮭邯\udcb1\udbb3습颷즹햻\ud9bd꺿ꏁ냃독뫇꿉", num));
			}
		}

		// Token: 0x0600751D RID: 29981 RVA: 0x005ECE54 File Offset: 0x005EBE54
		public virtual int getChannelDefinition(int c)
		{
			if (this.ᜇ == null)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					return c;
				}
			}
			return this.ᜇ.getCn(c + 1);
		}

		// Token: 0x0600751E RID: 29982 RVA: 0x005ECEAC File Offset: 0x005EBEAC
		public virtual ColorSpace.CSEnum getColorSpace()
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
			return this.ᜆ.ColorSpace;
		}

		// Token: 0x0600751F RID: 29983 RVA: 0x005ECEF4 File Offset: 0x005EBEF4
		public virtual int getPaletteChannelBits(int c)
		{
			if (true)
			{
			}
			if (this.ᜄ != null)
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
					return (int)this.ᜄ.getBitDepth(c);
				}
			}
			return 0;
		}

		// Token: 0x06007520 RID: 29984 RVA: 0x005ECF48 File Offset: 0x005EBF48
		public virtual int getPalettizedSample(int channel, int index)
		{
			if (this.ᜄ != null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					return this.ᜄ.getEntry(channel, index);
				}
			}
			return 0;
		}

		// Token: 0x06007521 RID: 29985 RVA: 0x005ECF9C File Offset: 0x005EBF9C
		public virtual bool isOutputSigned(int channel)
		{
			if (this.ᜄ == null)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					return this.hd.isOriginalSigned(channel);
				}
			}
			return this.ᜄ.isSigned(channel);
		}

		// Token: 0x06007522 RID: 29986 RVA: 0x005ECFFC File Offset: 0x005EBFFC
		public override string ToString()
		{
			int num = 1;
			int num2 = 9;
			StringBuilder stringBuilder;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0134;
				case 1:
					if (this.ᜅ != null)
					{
						num2 = 14;
						continue;
					}
					goto IL_02CA;
				case 2:
					if (this.ᜄ != null)
					{
						num2 = 11;
						continue;
					}
					goto IL_026E;
				case 3:
					if (true)
					{
					}
					stringBuilder.Append(ColorSpace.eol).Append(ColorSpace.indent(PdfNamedAction.b("彾ꆀꎂꖄ", num), this.ᜈ.ToString()));
					num2 = 0;
					continue;
				case 4:
					goto IL_026E;
				case 5:
					goto IL_02C8;
				case 6:
					if (this.ᜆ == null)
					{
						goto IL_0208;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0154;
					default:
						if (false)
						{
						}
						num2 = 7;
						continue;
					}
					break;
				case 7:
					stringBuilder.Append(ColorSpace.eol).Append(ColorSpace.indent(PdfNamedAction.b("彾ꆀꎂꖄ", num), this.ᜆ.ToString()));
					num2 = 15;
					continue;
				case 8:
					goto IL_0190;
				case 10:
					goto IL_0154;
				case 11:
					stringBuilder.Append(ColorSpace.eol).Append(ColorSpace.indent(PdfNamedAction.b("彾ꆀꎂꖄ", num), this.ᜄ.ToString()));
					num2 = 4;
					continue;
				case 12:
					if (this.ᜈ != null)
					{
						num2 = 3;
						continue;
					}
					goto IL_0134;
				case 13:
					if (this.ᜇ != null)
					{
						num2 = 10;
						continue;
					}
					goto IL_0190;
				case 14:
					stringBuilder.Append(ColorSpace.eol).Append(ColorSpace.indent(PdfNamedAction.b("彾ꆀꎂꖄ", num), this.ᜅ.ToString()));
					num2 = 5;
					continue;
				case 15:
					goto IL_0208;
				}
				stringBuilder = new StringBuilder(PdfNamedAction.b("⑾슀\uec82\ue984\ue886ﮈ\ud88aﶌ\uee8e\uf290\uf692떔ﺖ\uea98뮚", num)).Append(this.ᜆ.MethodString).Append(this.Palettized ? PdfNamedAction.b("彾ꆀ\ue282\ueb84\ue386ꦈﮊ\uec8c\ue38e\uf490\ue792\ue194ﺖ\ue398ﺚ列뾞", num) : PdfNamedAction.b("彾", num)).Append((this.Method == ColorSpace.MethodEnum.ENUMERATED) ? this.ᜆ.ColorSpaceString : "");
				num2 = 12;
				continue;
				IL_0134:
				num2 = 13;
				continue;
				IL_0154:
				stringBuilder.Append(ColorSpace.eol).Append(ColorSpace.indent(PdfNamedAction.b("彾ꆀꎂꖄ", num), this.ᜇ.ToString()));
				num2 = 8;
				continue;
				IL_0190:
				num2 = 6;
				continue;
				IL_0208:
				num2 = 2;
				continue;
				IL_026E:
				num2 = 1;
			}
			IL_02C8:
			IL_02CA:
			return stringBuilder.Append(PdfNamedAction.b("≾", num)).ToString();
		}

		// Token: 0x06007523 RID: 29987 RVA: 0x005ED2EC File Offset: 0x005EC2EC
		public virtual bool debugging()
		{
			int num = 18;
			if (this.pl.Get(PdfNamedAction.b("\uf38f\ufd91\uf893秊\uea97\ue999\uec9bﾝ쎟잡ﮣ슥춧좩\ud9ab즭", num)) != null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					return this.pl.Get(PdfNamedAction.b("\uf38f\ufd91\uf893秊\uea97\ue999\uec9bﾝ쎟잡ﮣ슥춧좩\ud9ab즭", num)).ToUpper().Equals(PdfNamedAction.b("ﾏﲑ", num).ToUpper());
				}
			}
			return false;
		}

		// Token: 0x06007524 RID: 29988 RVA: 0x005ED388 File Offset: 0x005EC388
		// Note: this type is marked as 'beforefieldinit'.
		static ColorSpace()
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
			ColorSpace.eol = Environment.NewLine;
		}

		// Token: 0x040060A4 RID: 24740
		internal const int ᜀ = 0;

		// Token: 0x040060A5 RID: 24741
		internal const int ᜁ = 1;

		// Token: 0x040060A6 RID: 24742
		internal const int ᜂ = 2;

		// Token: 0x040060A7 RID: 24743
		internal const int ᜃ = 3;

		// Token: 0x040060A8 RID: 24744
		public static readonly string eol;

		// Token: 0x040060A9 RID: 24745
		public ParameterList pl;

		// Token: 0x040060AA RID: 24746
		public HeaderDecoder hd;

		// Token: 0x040060AB RID: 24747
		private PaletteBox ᜄ;

		// Token: 0x040060AC RID: 24748
		private ComponentMappingBox ᜅ;

		// Token: 0x040060AD RID: 24749
		private ColorSpecificationBox ᜆ;

		// Token: 0x040060AE RID: 24750
		private ChannelDefinitionBox ᜇ;

		// Token: 0x040060AF RID: 24751
		private ImageHeaderBox ᜈ;

		// Token: 0x040060B0 RID: 24752
		private RandomAccessIO ᜉ;

		// Token: 0x02000F6C RID: 3948
		public enum MethodEnum
		{
			// Token: 0x040060B2 RID: 24754
			ICC_PROFILED,
			// Token: 0x040060B3 RID: 24755
			ENUMERATED
		}

		// Token: 0x02000F6D RID: 3949
		public enum CSEnum
		{
			// Token: 0x040060B5 RID: 24757
			sRGB,
			// Token: 0x040060B6 RID: 24758
			GreyScale,
			// Token: 0x040060B7 RID: 24759
			sYCC,
			// Token: 0x040060B8 RID: 24760
			esRGB,
			// Token: 0x040060B9 RID: 24761
			Illegal,
			// Token: 0x040060BA RID: 24762
			Unknown
		}
	}
}
