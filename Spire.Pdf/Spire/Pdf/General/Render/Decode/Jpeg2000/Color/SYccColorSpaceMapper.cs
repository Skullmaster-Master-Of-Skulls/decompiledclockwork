using System;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Color
{
	// Token: 0x02000F65 RID: 3941
	public class SYccColorSpaceMapper : ColorSpaceMapper
	{
		// Token: 0x060074E3 RID: 29923 RVA: 0x005E9660 File Offset: 0x005E8660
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
			return new SYccColorSpaceMapper(src, csMap);
		}

		// Token: 0x060074E4 RID: 29924 RVA: 0x005E96A4 File Offset: 0x005E86A4
		protected internal SYccColorSpaceMapper(BlkImgDataSrc src, ColorSpace csMap)
			: base(src, csMap)
		{
			this.ᜀ();
		}

		// Token: 0x060074E5 RID: 29925 RVA: 0x005E96C0 File Offset: 0x005E86C0
		private void ᜀ()
		{
			int num = 18;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0035;
					default:
						if (false)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				case 1:
					goto IL_00CC;
				case 3:
					if (this.ncomps != 3)
					{
						num2 = 1;
						continue;
					}
					return;
				}
				goto IL_0029;
				IL_0035:
				if (true)
				{
				}
				num2 = 0;
				continue;
				IL_0029:
				if (this.ncomps != 1)
				{
					goto IL_0035;
				}
				return;
			}
			IL_00CC:
			string text = PdfNamedAction.b("쎏쮑\uf793\uf595\udb97\uf599\uf09b\uf19d튟\uf1a1풣장쮧쾩\ue1ab쾭삯슱톳쒵芷骹얻\uddbdꎿ\ue2c1냃듅꧇\ua4c9뿋\ua8cd뿏ꃑ맓럕곗동돛냝샟뷡諣觥鳧뗩쳫迭胯英飳鿵鷷黹\udcfb諽濿∁", num) + this.ncomps + PdfNamedAction.b("낏\uf191ﮓﮕ\ue897\uf599\uf29bﮝ캟횡蒣쾥얧쮩쮫쮭", num);
			FacilityManager.getMsgLogger().printmsg(3, text);
			throw new ColorSpaceException(text);
		}

		// Token: 0x060074E6 RID: 29926 RVA: 0x005E979C File Offset: 0x005E879C
		public override DataBlk getCompData(DataBlk outblk, int c)
		{
			for (;;)
			{
				int dataType = outblk.DataType;
				int num = 0;
				int num2 = 13;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0145;
					}
					if (false)
					{
					}
					switch (num2)
					{
					case 0:
						if (dataType == 4)
						{
							num2 = 8;
							continue;
						}
						goto IL_0299;
					case 1:
						num2 = 11;
						continue;
					case 2:
						goto IL_00B3;
					case 3:
						if (dataType == 3)
						{
							num2 = 1;
							continue;
						}
						goto IL_0147;
					case 4:
						this.workInt[c] = this.inInt[c];
						num2 = 2;
						continue;
					case 5:
						goto IL_00B3;
					case 6:
						goto IL_0123;
					case 7:
						goto IL_0147;
					case 8:
						num2 = 16;
						continue;
					case 9:
						IL_0145:
						num2 = 3;
						continue;
					case 10:
						goto IL_019A;
					case 11:
						if (this.ncomps == 1)
						{
							num2 = 4;
							continue;
						}
						this.workInt = SYccColorSpaceMapper.ᜀ(this.inInt);
						num2 = 5;
						continue;
					case 12:
						goto IL_0169;
					case 13:
						goto IL_0123;
					case 14:
						if (num >= this.ncomps)
						{
							num2 = 9;
							continue;
						}
						ColorSpaceMapper.copyGeometry(this.workInt[num], outblk);
						ColorSpaceMapper.copyGeometry(this.workFloat[num], outblk);
						ColorSpaceMapper.copyGeometry(this.inInt[num], outblk);
						ColorSpaceMapper.copyGeometry(this.inFloat[num], outblk);
						this.inInt[num] = (DataBlkInt)this.src.getInternCompData(this.inInt[num], num);
						num++;
						num2 = 6;
						continue;
					case 15:
						goto IL_0169;
					case 16:
						if (this.ncomps == 1)
						{
							num2 = 17;
							continue;
						}
						this.workFloat = SYccColorSpaceMapper.ᜀ(this.inFloat);
						num2 = 15;
						continue;
					case 17:
						this.workFloat[c] = this.inFloat[c];
						if (true)
						{
						}
						num2 = 12;
						continue;
					}
					break;
					IL_00B3:
					outblk.progressive = this.inInt[c].progressive;
					outblk.Data = this.workInt[c].Data;
					num2 = 7;
					continue;
					IL_0123:
					num2 = 14;
					continue;
					IL_0147:
					num2 = 0;
					continue;
					IL_0169:
					outblk.progressive = this.inFloat[c].progressive;
					outblk.Data = this.workFloat[c].Data;
					num2 = 10;
				}
			}
			IL_019A:
			IL_0299:
			outblk.offset = 0;
			outblk.scanw = outblk.w;
			return outblk;
		}

		// Token: 0x060074E7 RID: 29927 RVA: 0x005E9A58 File Offset: 0x005E8A58
		public override DataBlk getInternCompData(DataBlk out_Renamed, int c)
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
			return this.getCompData(out_Renamed, c);
		}

		// Token: 0x060074E8 RID: 29928 RVA: 0x005E9A9C File Offset: 0x005E8A9C
		private static DataBlkFloat[] ᜀ(DataBlkFloat[] A_0)
		{
			int num = 12;
			switch (0)
			{
			default:
			{
				int num2 = 4;
				for (;;)
				{
					DataBlkFloat[] array;
					int num4;
					float[][] array2;
					float[][] array3;
					int num5;
					switch (num2)
					{
					case 0:
						return array;
					case 1:
						goto IL_00EF;
					case 2:
						goto IL_0060;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_026E;
						default:
						{
							if (false)
							{
							}
							int num3 = 0;
							num2 = 1;
							continue;
						}
						}
						break;
					case 5:
					{
						if (true)
						{
						}
						int num3;
						if (num3 >= num4)
						{
							num2 = 0;
							continue;
						}
						array2[0][num3] = SYccColorSpaceMapper.Matrix00 * array3[0][A_0[0].offset + num3] + SYccColorSpaceMapper.Matrix01 * array3[1][A_0[1].offset + num3] + SYccColorSpaceMapper.Matrix02 * array3[2][A_0[2].offset + num3];
						array2[1][num3] = SYccColorSpaceMapper.Matrix10 * array3[0][A_0[0].offset + num3] + SYccColorSpaceMapper.Matrix11 * array3[1][A_0[1].offset + num3] + SYccColorSpaceMapper.Matrix12 * array3[2][A_0[2].offset + num3];
						array2[2][num3] = SYccColorSpaceMapper.Matrix20 * array3[0][A_0[0].offset + num3] + SYccColorSpaceMapper.Matrix21 * array3[1][A_0[1].offset + num3] + SYccColorSpaceMapper.Matrix22 * array3[2][A_0[2].offset + num3];
						num3++;
						num2 = 6;
						continue;
					}
					case 6:
						goto IL_00EF;
					case 7:
						goto IL_026E;
					case 8:
						goto IL_0075;
					case 9:
						if (num5 >= 3)
						{
							num2 = 3;
							continue;
						}
						array3[num5] = A_0[num5].DataFloat;
						array[num5] = new DataBlkFloat();
						ColorSpaceMapper.copyGeometry(array[num5], A_0[num5]);
						array[num5].offset = A_0[num5].offset;
						array2[num5] = new float[num4];
						array[num5].Data = array2[num5];
						num5++;
						num2 = 7;
						continue;
					}
					if (A_0.Length != 3)
					{
						num2 = 2;
						continue;
					}
					num4 = A_0[0].h * A_0[0].w;
					array = new DataBlkFloat[3];
					array2 = new float[3][];
					array3 = new float[3][];
					num5 = 0;
					num2 = 8;
					continue;
					IL_0075:
					num2 = 9;
					continue;
					IL_026E:
					goto IL_0075;
					IL_00EF:
					num2 = 5;
				}
				IL_0060:
				throw new ArgumentException(PdfNamedAction.b("\ue889\ued8b\uea8d낏ﮑ望\ue695\ued97\uee99벛ﾝ튟킡얣\udfa5袧\ud9a9얫풭햯", num));
			}
			}
		}

		// Token: 0x060074E9 RID: 29929 RVA: 0x005E9D20 File Offset: 0x005E8D20
		private static DataBlkInt[] ᜀ(DataBlkInt[] A_0)
		{
			int num = 8;
			switch (0)
			{
			default:
			{
				int num2 = 6;
				for (;;)
				{
					int num4;
					int[][] array;
					int[][] array2;
					DataBlkInt[] array3;
					int num5;
					switch (num2)
					{
					case 0:
						goto IL_00F7;
					case 1:
						goto IL_007D;
					case 2:
					{
						int num3;
						if (num3 >= num4)
						{
							num2 = 4;
							continue;
						}
						array[0][num3] = (int)(SYccColorSpaceMapper.Matrix00 * (float)array2[0][A_0[0].offset + num3] + SYccColorSpaceMapper.Matrix01 * (float)array2[1][A_0[1].offset + num3] + SYccColorSpaceMapper.Matrix02 * (float)array2[2][A_0[2].offset + num3]);
						array[1][num3] = (int)(SYccColorSpaceMapper.Matrix10 * (float)array2[0][A_0[0].offset + num3] + SYccColorSpaceMapper.Matrix11 * (float)array2[1][A_0[1].offset + num3] + SYccColorSpaceMapper.Matrix12 * (float)array2[2][A_0[2].offset + num3]);
						array[2][num3] = (int)(SYccColorSpaceMapper.Matrix20 * (float)array2[0][A_0[0].offset + num3] + SYccColorSpaceMapper.Matrix21 * (float)array2[1][A_0[1].offset + num3] + SYccColorSpaceMapper.Matrix22 * (float)array2[2][A_0[2].offset + num3]);
						num3++;
						num2 = 0;
						continue;
					}
					case 3:
						if (true)
						{
						}
						goto IL_00F7;
					case 4:
						return array3;
					case 5:
						goto IL_0060;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_027A;
						default:
						{
							if (false)
							{
							}
							int num3 = 0;
							num2 = 3;
							continue;
						}
						}
						break;
					case 8:
						if (num5 >= 3)
						{
							num2 = 7;
							continue;
						}
						array2[num5] = A_0[num5].DataInt;
						array3[num5] = new DataBlkInt();
						ColorSpaceMapper.copyGeometry(array3[num5], A_0[num5]);
						array3[num5].offset = A_0[num5].offset;
						array[num5] = new int[num4];
						array3[num5].Data = array[num5];
						num5++;
						num2 = 9;
						continue;
					case 9:
						goto IL_027A;
					}
					if (A_0.Length != 3)
					{
						num2 = 5;
						continue;
					}
					num4 = A_0[0].h * A_0[0].w;
					array3 = new DataBlkInt[3];
					array = new int[3][];
					array2 = new int[3][];
					num5 = 0;
					num2 = 1;
					continue;
					IL_007D:
					num2 = 8;
					continue;
					IL_027A:
					goto IL_007D;
					IL_00F7:
					num2 = 2;
				}
				IL_0060:
				throw new ArgumentException(PdfNamedAction.b("\ue485\ue987\uee89겋\ue78dﺏ\ue291\ue193\ue295뢗ﮙ\uee9b\uec9d솟\udba1蒣향솧킩즫", num));
			}
			}
		}

		// Token: 0x060074EA RID: 29930 RVA: 0x005E9FB0 File Offset: 0x005E8FB0
		public override string ToString()
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				StringBuilder stringBuilder;
				StringBuilder stringBuilder2;
				for (;;)
				{
					IL_0030:
					stringBuilder = new StringBuilder(PdfNamedAction.b("\ue687\ue989\ue38b\ue38d\ue08f\ue191ꦓ뚕", num)).Append(Convert.ToString(this.ncomps));
					stringBuilder2 = new StringBuilder();
					int num2 = 0;
					if (true)
					{
					}
					int num3 = 0;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_006F;
						case 1:
							if (num2 >= this.ncomps)
							{
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0030;
								}
								if (false)
								{
								}
								num3 = 3;
								continue;
							}
							stringBuilder2.Append(PdfNamedAction.b("ꢇꪉ", num)).Append(PdfNamedAction.b("\ueb87\ue589\ue18bﺍﾏﲑ\uf193\uf895\uec97솙", num)).Append(Convert.ToString(num2))
								.Append(PdfNamedAction.b("햇ꪉ\ue48b\ueb8d憐\uf591ﲓ\ue295뒗몙\ueb9b\uf79d쒟횡첣蚥閧誩蒫", num))
								.Append(this.src.getCompImgHeight(num2))
								.Append(PdfNamedAction.b("ꒇꪉ", num))
								.Append(this.src.getCompImgWidth(num2))
								.Append(PdfNamedAction.b("ꆇ", num))
								.Append(ColorSpaceMapper.eol);
							num2++;
							num3 = 2;
							continue;
						case 2:
							goto IL_006F;
						case 3:
							goto IL_00B3;
						}
						break;
						IL_006F:
						num3 = 1;
					}
				}
				IL_00B3:
				StringBuilder stringBuilder3 = new StringBuilder(PdfNamedAction.b("펇\ud989햋\ued8d\uf38f톑ﮓ歹\uf797\ue899쾛\uee9d솟송솣\ueba5즧\udaa9\udcab쮭슯銱", num));
				stringBuilder3.Append(stringBuilder).Append(ColorSpaceMapper.eol);
				stringBuilder3.Append(stringBuilder2).Append(PdfNamedAction.b("ꢇꪉ", num));
				return stringBuilder3.Append(PdfNamedAction.b("햇", num)).ToString();
			}
			}
		}

		// Token: 0x060074EB RID: 29931 RVA: 0x005EA17C File Offset: 0x005E917C
		// Note: this type is marked as 'beforefieldinit'.
		static SYccColorSpaceMapper()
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
			SYccColorSpaceMapper.Matrix00 = 1f;
			SYccColorSpaceMapper.Matrix01 = 0f;
			SYccColorSpaceMapper.Matrix02 = 1.402f;
			SYccColorSpaceMapper.Matrix10 = 1f;
			SYccColorSpaceMapper.Matrix11 = -0.34413f;
			SYccColorSpaceMapper.Matrix12 = -0.71414f;
			SYccColorSpaceMapper.Matrix20 = 1f;
			SYccColorSpaceMapper.Matrix21 = 1.772f;
			SYccColorSpaceMapper.Matrix22 = 0f;
		}

		// Token: 0x0400608A RID: 24714
		protected internal static float Matrix00;

		// Token: 0x0400608B RID: 24715
		private string[] \u25D8\u00A2\u0095\u00A2;

		// Token: 0x0400608C RID: 24716
		protected internal static float Matrix01;

		// Token: 0x0400608D RID: 24717
		protected internal static float Matrix02;

		// Token: 0x0400608E RID: 24718
		protected internal static float Matrix10;

		// Token: 0x0400608F RID: 24719
		protected internal static float Matrix11;

		// Token: 0x04006090 RID: 24720
		protected internal static float Matrix12;

		// Token: 0x04006091 RID: 24721
		protected internal static float Matrix20;

		// Token: 0x04006092 RID: 24722
		protected internal static float Matrix21;

		// Token: 0x04006093 RID: 24723
		protected internal static float Matrix22;
	}
}
