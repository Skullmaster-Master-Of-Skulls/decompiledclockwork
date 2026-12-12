using System;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Color.boxes;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Color
{
	// Token: 0x02000F67 RID: 3943
	public class PalettizedColorSpaceMapper : ColorSpaceMapper
	{
		// Token: 0x17000C3A RID: 3130
		// (get) Token: 0x060074F7 RID: 29943 RVA: 0x005EAF6C File Offset: 0x005E9F6C
		public override int NumComps
		{
			get
			{
				if (this.ᜂ != null)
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
						return this.ᜂ.NumColumns;
					}
				}
				return this.src.NumComps;
			}
		}

		// Token: 0x060074F8 RID: 29944 RVA: 0x005EAFC8 File Offset: 0x005E9FC8
		public new static BlkImgDataSrc createInstance(BlkImgDataSrc src, ColorSpace csMap)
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
			return new PalettizedColorSpaceMapper(src, csMap);
		}

		// Token: 0x060074F9 RID: 29945 RVA: 0x005EB00C File Offset: 0x005EA00C
		protected internal PalettizedColorSpaceMapper(BlkImgDataSrc src, ColorSpace csMap)
			: base(src, csMap)
		{
			this.ᜂ = csMap.PaletteBox;
			this.ᜀ();
		}

		// Token: 0x060074FA RID: 29946 RVA: 0x005EB034 File Offset: 0x005EA034
		private void ᜀ()
		{
			int num = 0;
			int num2 = 1;
			for (;;)
			{
				int num3;
				int numComps;
				switch (num2)
				{
				case 0:
					goto IL_00D7;
				case 2:
					goto IL_00D9;
				case 3:
					if (this.ncomps != 3)
					{
						num2 = 0;
						continue;
					}
					goto IL_008C;
				case 4:
					num2 = 3;
					continue;
				case 5:
					if (true)
					{
					}
					if (num3 >= numComps)
					{
						num2 = 7;
						continue;
					}
					this.ᜀ[num3] = 1 << this.getNomRangeBits(num3) - 1;
					num3++;
					num2 = 6;
					continue;
				case 6:
					goto IL_00D9;
				case 7:
					return;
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
					if (this.ncomps != 1)
					{
						num2 = 4;
						continue;
					}
					break;
				}
				IL_008C:
				numComps = this.NumComps;
				this.ᜀ = new int[numComps];
				num3 = 0;
				num2 = 2;
				continue;
				IL_00D9:
				num2 = 5;
			}
			IL_00D7:
			throw new ColorSpaceException(PdfNamedAction.b("ॽ\uf27f\ued81\uea83\ue185ꢇ\ue489曆\ue38d\uf28f\uf791\ue693뚕\uf797ﲙ벛ﶝ쾟쾡풣즥욧쾩슫\udaad쎯銱鲳", num) + this.ncomps + PdfNamedAction.b("坽ꁿ\ue481\ueb83\uf485ꢇ憎\ued8b\ue28d\uf58f\ue691\ue093ﾕ\ue297ﾙ\uf89b뺝즟쾡얣솥춧", num));
		}

		// Token: 0x060074FB RID: 29947 RVA: 0x005EB174 File Offset: 0x005EA174
		public override DataBlk getCompData(DataBlk out_Renamed, int c)
		{
			int num = 4;
			switch (0)
			{
			default:
			{
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_029D;
					case 1:
					{
						int num3;
						if (num3 >= out_Renamed.h)
						{
							num2 = 7;
							continue;
						}
						int num4 = this.inFloat[0].offset + num3 * this.inFloat[0].scanw;
						int num5 = num4 + this.inFloat[0].w;
						int num6 = out_Renamed.offset + num3 * out_Renamed.scanw;
						int w = out_Renamed.w;
						int num7 = num6;
						int num8 = num4;
						num2 = 10;
						continue;
					}
					case 2:
						goto IL_03E9;
					case 3:
					{
						int dataType;
						switch (dataType)
						{
						case 0:
						case 1:
						case 2:
							goto IL_02C4;
						case 3:
						{
							ColorSpaceMapper.copyGeometry(this.inInt[0], out_Renamed);
							this.inInt[0] = (DataBlkInt)this.src.getInternCompData(this.inInt[0], 0);
							this.dataInt[0] = (int[])this.inInt[0].Data;
							int[] dataInt = ((DataBlkInt)out_Renamed).DataInt;
							int num9 = 0;
							num2 = 24;
							continue;
						}
						case 4:
						{
							ColorSpaceMapper.copyGeometry(this.inFloat[0], out_Renamed);
							this.inFloat[0] = (DataBlkFloat)this.src.getInternCompData(this.inFloat[0], 0);
							this.dataFloat[0] = (float[])this.inFloat[0].Data;
							float[] dataFloat = ((DataBlkFloat)out_Renamed).DataFloat;
							int num3 = 0;
							num2 = 0;
							continue;
						}
						default:
							num2 = 13;
							continue;
						}
						break;
					}
					case 4:
					{
						int num5;
						int num8;
						if (num8 >= num5)
						{
							if (true)
							{
							}
							num2 = 9;
							continue;
						}
						int num7;
						float[] dataFloat;
						dataFloat[num7] = (float)(this.ᜂ.getEntry(c, (int)this.dataFloat[0][num8] + this.shiftValueArray[0]) - this.ᜀ[c]);
						num8++;
						num7++;
						num2 = 2;
						continue;
					}
					case 6:
						goto IL_03BF;
					case 7:
						out_Renamed.progressive = this.inFloat[0].progressive;
						num2 = 8;
						continue;
					case 8:
						goto IL_0270;
					case 9:
					{
						int num3;
						num3++;
						num2 = 22;
						continue;
					}
					case 10:
						goto IL_03E9;
					case 11:
						goto IL_00A1;
					case 12:
						goto IL_04FD;
					case 13:
						num2 = 14;
						continue;
					case 14:
						goto IL_0298;
					case 15:
						goto IL_00F3;
					case 16:
						out_Renamed.progressive = this.inInt[0].progressive;
						num2 = 12;
						continue;
					case 17:
					{
						int num5;
						int num8;
						if (num8 >= num5)
						{
							num2 = 23;
							continue;
						}
						int num7;
						int[] dataInt;
						dataInt[num7] = this.ᜂ.getEntry(c, this.dataInt[0][num8] + this.shiftValueArray[0]) - this.ᜀ[c];
						num8++;
						num7++;
						num2 = 19;
						continue;
					}
					case 18:
						goto IL_03C4;
					case 19:
						goto IL_03C4;
					case 20:
					{
						int num9;
						if (num9 < out_Renamed.h)
						{
							int num4 = this.inInt[0].offset + num9 * this.inInt[0].scanw;
							int num5 = num4 + this.inInt[0].w;
							int num6 = out_Renamed.offset + num9 * out_Renamed.scanw;
							int w2 = out_Renamed.w;
							int num7 = num6;
							int num8 = num4;
							num2 = 18;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_015D;
						default:
							if (false)
							{
							}
							num2 = 16;
							continue;
						}
						break;
					}
					case 21:
					{
						if (this.ncomps != 1)
						{
							num2 = 6;
							continue;
						}
						int num5 = -1;
						int num7 = -1;
						int num8 = -1;
						ColorSpaceMapper.InternalBuffer = out_Renamed;
						int dataType = out_Renamed.DataType;
						goto IL_015D;
					}
					case 22:
						goto IL_029D;
					case 23:
					{
						int num9;
						num9++;
						num2 = 15;
						continue;
					}
					case 24:
						goto IL_00F3;
					}
					if (this.ᜂ == null)
					{
						num2 = 11;
						continue;
					}
					num2 = 21;
					continue;
					IL_00F3:
					num2 = 20;
					continue;
					IL_015D:
					num2 = 3;
					continue;
					IL_029D:
					num2 = 1;
					continue;
					IL_03C4:
					num2 = 17;
					continue;
					IL_03E9:
					num2 = 4;
				}
				IL_00A1:
				return this.src.getCompData(out_Renamed, c);
				IL_0270:
				goto IL_0502;
				IL_0298:
				IL_02C4:
				throw new ArgumentException(PdfNamedAction.b("\ueb81\uea83\uf085\ue987\ue689\ue58b\uea8d낏\ue191ﮓ\ue395\uea97蓮鍊뺝쒟쎡킣장쪧용쎫춭\udbaf銱삳쾵좷\udfb9", num));
				IL_03BF:
				string text = PdfNamedAction.b("튁\ue583\uea85\ued87ﺉ\uf88b\ue78d\uea8f\uf791\uf093햕\uf797\uf699\uf39b\uec9d\uf39f튡얣얥춧\ue7a9춫\udead삯ힱ욳貵颷\ud9b9펻튽꾿냁\ue4c3뛅꧇ꛉ꧋뫍\ua4cf럑\uf4d3觕뛗뗙\ua8db臝샟菡铣雥蓧菩觫諭\udcef틱鷳飵鯷闹軻賽旿愁瀃★昇缉愋氍甏怑㐓㸕", num) + Convert.ToString(this.ncomps) + PdfNamedAction.b("ꮁꒃ\ue985\uee87ꪉ\uef8b\ue18dﶏ\ue291ﮓ\uf895ﶗ\uf499\ue89b\ued9d", num);
				FacilityManager.getMsgLogger().printmsg(2, text);
				return this.src.getCompData(out_Renamed, c);
				IL_04FD:
				IL_0502:
				out_Renamed.offset = 0;
				out_Renamed.scanw = out_Renamed.w;
				return out_Renamed;
			}
			}
		}

		// Token: 0x060074FC RID: 29948 RVA: 0x005EB698 File Offset: 0x005EA698
		public override string ToString()
		{
			int num = 0;
			StringBuilder stringBuilder;
			StringBuilder stringBuilder2;
			for (;;)
			{
				stringBuilder = new StringBuilder(PdfNamedAction.b("╽큿\ue381\ue883\ue385ﲇﺉ\ue58b\uf48d\uf58f\uf691힓秊\uf497\uf599\uee9b춝킟쎡잣쎥\ue5a7쮩\udcab\udead햯삱钳", num));
				stringBuilder2 = new StringBuilder(PdfNamedAction.b("幽ꁿ", num) + ColorSpaceMapper.eol);
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						int num3;
						if (num3 >= this.NumComps)
						{
							num2 = 3;
							continue;
						}
						num2 = 7;
						continue;
					}
					case 1:
						if (true)
						{
						}
						goto IL_01EA;
					case 2:
					{
						stringBuilder2.Append(PdfNamedAction.b("ၽ\ue37f\ued81\ue983\uf685ﮇ랉겋", num)).Append(this.NumComps).Append(PdfNamedAction.b("剽ꁿ\uf181\ue783\ue985\ue587憎놋꺍", num))
							.Append(this.ᜁ);
						int num3 = 0;
						num2 = 1;
						continue;
					}
					case 3:
						num2 = 6;
						continue;
					case 4:
						goto IL_0149;
					case 5:
						if (this.ᜂ != null)
						{
							num2 = 2;
							continue;
						}
						stringBuilder2.Append(PdfNamedAction.b("\u177d\ued7f\ue381\ue383\ue385ꢇ\uee89\ue38b\ueb8d\ue38f늑望秊\uec97몙ﾛ\uf19d캟횡얣쾥욧誩춫躭삯펱\ud8b3펵첷캹\ud9bb麽ꊿ귁볃", num));
						num2 = 4;
						continue;
					case 6:
						goto IL_0159;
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
							int num3;
							stringBuilder2.Append(ColorSpaceMapper.eol).Append(PdfNamedAction.b("ᵽ\uef7f\uee81\uf183\ueb85\ue687랉겋", num)).Append(num3)
								.Append(PdfNamedAction.b("剽ꁿ", num))
								.Append(this.ᜂ.getBitDepth(num3))
								.Append(PdfNamedAction.b("幽\ue27f\ueb81\uf083ꚅ", num))
								.Append(this.ᜂ.isSigned(num3) ? PdfNamedAction.b("ൽ\ue97f\ue581\uea83\ue385\uec87ꪉ\ue98b\ue08d\ue48f\ue091\ued93", num) : PdfNamedAction.b("\u0b7d\uee7f\uf181\ued83\ue185\ue687\uef89\ue88b꺍\uf58fﲑ\ue093\ue495\ue197", num));
							num3++;
							num2 = 8;
							continue;
						}
						}
						break;
					case 8:
						goto IL_01EA;
					}
					break;
					IL_01EA:
					num2 = 0;
				}
			}
			IL_0149:
			IL_0159:
			stringBuilder.Append(ColorSpace.indent(PdfNamedAction.b("幽ꁿ", num), stringBuilder2));
			return stringBuilder.Append(PdfNamedAction.b("⍽", num)).ToString();
		}

		// Token: 0x060074FD RID: 29949 RVA: 0x005EB8EC File Offset: 0x005EA8EC
		public override DataBlk getInternCompData(DataBlk out_Renamed, int c)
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
			return this.getCompData(out_Renamed, c);
		}

		// Token: 0x060074FE RID: 29950 RVA: 0x005EB930 File Offset: 0x005EA930
		public override int getNomRangeBits(int c)
		{
			if (this.ᜂ != null)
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
					return (int)this.ᜂ.getBitDepth(c);
				}
			}
			return this.src.getNomRangeBits(c);
		}

		// Token: 0x060074FF RID: 29951 RVA: 0x005EB990 File Offset: 0x005EA990
		public override int getCompSubsX(int c)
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
			return this.imgdatasrc.getCompSubsX(this.ᜁ);
		}

		// Token: 0x06007500 RID: 29952 RVA: 0x005EB9DC File Offset: 0x005EA9DC
		public override int getCompSubsY(int c)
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
			return this.imgdatasrc.getCompSubsY(this.ᜁ);
		}

		// Token: 0x06007501 RID: 29953 RVA: 0x005EBA28 File Offset: 0x005EAA28
		public override int getTileCompWidth(int t, int c)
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
			return this.imgdatasrc.getTileCompWidth(t, this.ᜁ);
		}

		// Token: 0x06007502 RID: 29954 RVA: 0x005EBA78 File Offset: 0x005EAA78
		public override int getTileCompHeight(int t, int c)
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
			return this.imgdatasrc.getTileCompHeight(t, this.ᜁ);
		}

		// Token: 0x06007503 RID: 29955 RVA: 0x005EBAC8 File Offset: 0x005EAAC8
		public override int getCompImgWidth(int c)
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
			return this.imgdatasrc.getCompImgWidth(this.ᜁ);
		}

		// Token: 0x06007504 RID: 29956 RVA: 0x005EBB14 File Offset: 0x005EAB14
		public override int getCompImgHeight(int c)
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
			return this.imgdatasrc.getCompImgHeight(this.ᜁ);
		}

		// Token: 0x06007505 RID: 29957 RVA: 0x005EBB60 File Offset: 0x005EAB60
		public override int getCompULX(int c)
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
			return this.imgdatasrc.getCompULX(this.ᜁ);
		}

		// Token: 0x06007506 RID: 29958 RVA: 0x005EBBAC File Offset: 0x005EABAC
		public override int getCompULY(int c)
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
			return this.imgdatasrc.getCompULY(this.ᜁ);
		}

		// Token: 0x0400609F RID: 24735
		private float \u25D9\u0091\u0098\u00A5;

		// Token: 0x040060A0 RID: 24736
		private float[] \u2593\u0091\u0092\u009B;

		// Token: 0x040060A1 RID: 24737
		internal int[] ᜀ;

		// Token: 0x040060A2 RID: 24738
		internal int ᜁ;

		// Token: 0x040060A3 RID: 24739
		private PaletteBox ᜂ;
	}
}
