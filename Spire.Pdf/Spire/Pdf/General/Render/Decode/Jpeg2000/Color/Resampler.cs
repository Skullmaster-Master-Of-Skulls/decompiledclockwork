using System;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Color
{
	// Token: 0x02000F66 RID: 3942
	public class Resampler : ColorSpaceMapper
	{
		// Token: 0x060074EC RID: 29932 RVA: 0x005EA214 File Offset: 0x005E9214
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
			return new Resampler(src, csMap);
		}

		// Token: 0x060074ED RID: 29933 RVA: 0x005EA258 File Offset: 0x005E9258
		protected internal Resampler(BlkImgDataSrc src, ColorSpace csMap)
		{
			int num = 14;
			base..ctor(src, csMap);
			int num2 = src.getCompSubsX(0);
			int num3 = src.getCompSubsY(0);
			int num4 = num2;
			int num5 = num3;
			for (int i = 1; i < this.ncomps; i++)
			{
				num2 = Math.Min(num2, src.getCompSubsX(i));
				num3 = Math.Min(num3, src.getCompSubsY(i));
				num4 = Math.Max(num4, src.getCompSubsX(i));
				num5 = Math.Max(num5, src.getCompSubsY(i));
			}
			if (num4 != 1)
			{
				if (num4 != 2)
				{
					goto IL_0042;
				}
			}
			if (num5 == 1 || num5 == 2)
			{
				this.ᜀ = num2;
				this.ᜁ = num3;
				this.ᜂ = num4;
				this.ᜃ = num5;
				return;
			}
			IL_0042:
			throw new ColorSpaceException(PdfNamedAction.b("\ud98bﺍ\ue38f\uf391煉\ue695\uf497\uf399\uf29b劣肟삡\udda3蚥잧\udea9쒫쮭슯銱삳\udeb5\ud9b7풹鲻貽謹\uf3c1\ue4c3\ua8c5Ꟈ뻉\ueccb뷍ꗏꋑꓓ맕\uaad7껙맛뫝", num));
		}

		// Token: 0x060074EE RID: 29934 RVA: 0x005EA328 File Offset: 0x005E9328
		public override DataBlk getInternCompData(DataBlk outblk, int c)
		{
			int num = 1;
			switch (0)
			{
			default:
			{
				int num2 = 41;
				for (;;)
				{
					float[] array;
					int num3;
					int num4;
					int num5;
					int num6;
					int compSubsY;
					int num9;
					int uly;
					int num11;
					int[] array2;
					int num12;
					int compSubsX;
					int num13;
					int ulx;
					int dataType;
					int num14;
					int num15;
					int num16;
					switch (num2)
					{
					case 0:
						array[num3++] = this.dataFloat[c][num4];
						num2 = 12;
						continue;
					case 1:
					{
						if (num5 > num6)
						{
							num2 = 53;
							continue;
						}
						int num7 = num5 / compSubsY;
						DataBlkFloat dataBlkFloat;
						int num8 = dataBlkFloat.offset + (num7 - num9) * dataBlkFloat.scanw;
						int w = dataBlkFloat.w;
						int num10 = outblk.offset + (num5 - uly) * outblk.scanw;
						num11 = num10 + outblk.w;
						num4 = num8;
						num3 = num10;
						num2 = 45;
						continue;
					}
					case 2:
						goto IL_051F;
					case 3:
						goto IL_0257;
					case 4:
						if (array2.Length != outblk.w * outblk.h)
						{
							num2 = 9;
							continue;
						}
						goto IL_051F;
					case 5:
						if (num3 >= num11)
						{
							num2 = 44;
							continue;
						}
						array2[num3++] = this.dataInt[c][num4];
						array2[num3++] = this.dataInt[c][num4++];
						num2 = 34;
						continue;
					case 6:
						goto IL_0753;
					case 7:
						num2 = 40;
						continue;
					case 8:
						goto IL_083F;
					case 9:
						goto IL_040D;
					case 10:
						num2 = 56;
						continue;
					case 11:
						if ((num12 & 1) == 0)
						{
							num2 = 42;
							continue;
						}
						goto IL_072E;
					case 12:
						goto IL_0240;
					case 13:
						if (compSubsX != 2)
						{
							num2 = 15;
							continue;
						}
						goto IL_0207;
					case 14:
						num2 = 4;
						continue;
					case 15:
						num2 = 16;
						continue;
					case 16:
						if (compSubsX != 1)
						{
							goto IL_03F9;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01DD;
						default:
							if (false)
							{
							}
							num2 = 36;
							continue;
						}
						break;
					case 17:
						array[num3++] = this.dataFloat[c][num4++];
						num2 = 18;
						continue;
					case 18:
						goto IL_0460;
					case 19:
						goto IL_072E;
					case 20:
						return outblk;
					case 21:
						if (num3 >= num11)
						{
							num2 = 10;
							continue;
						}
						array[num3++] = this.dataFloat[c][num4];
						array[num3++] = this.dataFloat[c][num4++];
						num2 = 26;
						continue;
					case 22:
						goto IL_0553;
					case 23:
					{
						if (num13 > num6)
						{
							num2 = 38;
							continue;
						}
						int num7 = num13 / compSubsY;
						DataBlkInt dataBlkInt;
						int num8 = dataBlkInt.offset + (num7 - num9) * dataBlkInt.scanw;
						int w2 = dataBlkInt.w;
						int num10 = outblk.offset + (num13 - uly) * outblk.scanw;
						num11 = num10 + outblk.w;
						num4 = num8;
						num3 = num10;
						num2 = 27;
						continue;
					}
					case 24:
						if (this.src.getCompSubsY(c) == 1)
						{
							num2 = 46;
							continue;
						}
						goto IL_07C0;
					case 25:
						if (compSubsY != 2)
						{
							num2 = 7;
							continue;
						}
						goto IL_0358;
					case 26:
						goto IL_01E2;
					case 27:
						if ((ulx & 1) == 1)
						{
							num2 = 57;
							continue;
						}
						goto IL_0486;
					case 28:
						goto IL_022B;
					case 29:
						if (array.Length != outblk.w * outblk.h)
						{
							num2 = 8;
							continue;
						}
						goto IL_022B;
					case 30:
						goto IL_01AB;
					case 31:
						goto IL_01DD;
					case 32:
						num2 = 29;
						continue;
					case 33:
						if (array != null)
						{
							num2 = 32;
							continue;
						}
						goto IL_083F;
					case 34:
						goto IL_072E;
					case 35:
						num11--;
						num2 = 39;
						continue;
					case 36:
						goto IL_0207;
					case 37:
						array2[num3++] = this.dataInt[c][num4];
						num2 = 3;
						continue;
					case 38:
					{
						DataBlkInt dataBlkInt;
						outblk.progressive = dataBlkInt.progressive;
						num2 = 48;
						continue;
					}
					case 39:
						goto IL_01E2;
					case 40:
						if (compSubsY != 1)
						{
							num2 = 22;
							continue;
						}
						goto IL_0358;
					case 42:
						num11--;
						num2 = 19;
						continue;
					case 43:
						goto IL_01AB;
					case 44:
						num2 = 50;
						continue;
					case 45:
						if ((ulx & 1) == 1)
						{
							num2 = 17;
							continue;
						}
						goto IL_0460;
					case 46:
						goto IL_0353;
					case 47:
						num2 = 31;
						continue;
					case 48:
						return outblk;
					case 49:
						if ((num12 & 1) == 0)
						{
							num2 = 35;
							continue;
						}
						goto IL_01E2;
					case 50:
						if ((num12 & 1) == 0)
						{
							num2 = 37;
							continue;
						}
						goto IL_0257;
					case 51:
						if (true)
						{
						}
						num2 = 24;
						continue;
					case 52:
						if (array2 != null)
						{
							num2 = 14;
							continue;
						}
						goto IL_040D;
					case 53:
					{
						DataBlkFloat dataBlkFloat;
						outblk.progressive = dataBlkFloat.progressive;
						num2 = 20;
						continue;
					}
					case 54:
						goto IL_0486;
					case 55:
						switch (dataType)
						{
						case 0:
						case 1:
						case 2:
							goto IL_02F8;
						case 3:
						{
							DataBlkInt dataBlkInt = new DataBlkInt(num14, num9, num15, num16);
							dataBlkInt = (DataBlkInt)this.src.getInternCompData(dataBlkInt, c);
							this.dataInt[c] = dataBlkInt.DataInt;
							array2 = (int[])outblk.Data;
							num2 = 52;
							continue;
						}
						case 4:
						{
							DataBlkFloat dataBlkFloat = new DataBlkFloat(num14, num9, num15, num16);
							dataBlkFloat = (DataBlkFloat)this.src.getInternCompData(dataBlkFloat, c);
							this.dataFloat[c] = dataBlkFloat.DataFloat;
							array = (float[])outblk.Data;
							num2 = 33;
							continue;
						}
						default:
							num2 = 47;
							continue;
						}
						break;
					case 56:
						if ((num12 & 1) == 0)
						{
							num2 = 0;
							continue;
						}
						goto IL_0240;
					case 57:
						array2[num3++] = this.dataInt[c][num4++];
						num2 = 54;
						continue;
					case 58:
						goto IL_0753;
					}
					if (this.src.getCompSubsX(c) == 1)
					{
						num2 = 51;
						continue;
					}
					goto IL_07C0;
					IL_01AB:
					num2 = 23;
					continue;
					IL_01E2:
					num2 = 21;
					continue;
					IL_0207:
					num2 = 25;
					continue;
					IL_022B:
					num5 = uly;
					num2 = 6;
					continue;
					IL_0240:
					num5++;
					num2 = 58;
					continue;
					IL_0257:
					num13++;
					num2 = 43;
					continue;
					IL_0358:
					num11 = -1;
					uly = outblk.uly;
					num6 = uly + outblk.h - 1;
					ulx = outblk.ulx;
					num12 = ulx + outblk.w - 1;
					num9 = uly / compSubsY;
					int num17 = num6 / compSubsY;
					num14 = ulx / compSubsX;
					int num18 = num12 / compSubsX;
					num15 = num18 - num14 + 1;
					num16 = num17 - num9 + 1;
					num3 = -1;
					num4 = -1;
					dataType = outblk.DataType;
					num2 = 55;
					continue;
					IL_040D:
					array2 = new int[outblk.h * outblk.w];
					outblk.Data = array2;
					num2 = 2;
					continue;
					IL_0460:
					num2 = 49;
					continue;
					IL_0486:
					num2 = 11;
					continue;
					IL_051F:
					num13 = uly;
					num2 = 30;
					continue;
					IL_072E:
					num2 = 5;
					continue;
					IL_0753:
					num2 = 1;
					continue;
					IL_07C0:
					compSubsX = this.src.getCompSubsX(c);
					compSubsY = this.src.getCompSubsY(c);
					num2 = 13;
					continue;
					IL_083F:
					array = new float[outblk.h * outblk.w];
					outblk.Data = array;
					num2 = 28;
				}
				IL_01DD:
				IL_02F8:
				throw new ArgumentException(PdfNamedAction.b("ᙾ\uef80\uf582\ue484\ueb86\ue088\uef8a권ﲎﺐ\ue692\ue794\uf496ﲘ뮚列ﺞ햠슢잤쮦욨좪욬辮얰쪲어튶", num));
				IL_0353:
				return this.src.getInternCompData(outblk, c);
				IL_03F9:
				throw new ArgumentException(PdfNamedAction.b("⩾\uf180\uf082\ue484\uea86麗\ue78a\ue48c\ue18e\uf690뎒\uf794\uee96릘\uf49a\ue99c\uf79e쒠톢薤펦솨쪪쎬辮莰覲蒴鞶ힸ풺즼龾닀뛂뗄럆ꛈ맊만\uaace뗐", num));
				IL_0553:
				goto IL_03F9;
			}
			}
		}

		// Token: 0x060074EF RID: 29935 RVA: 0x005EABD0 File Offset: 0x005E9BD0
		public override string ToString()
		{
			int num = 8;
			StringBuilder stringBuilder;
			StringBuilder stringBuilder2;
			for (;;)
			{
				int num2;
				int num3;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_009F:
					num2 = 1;
					break;
				default:
					if (false)
					{
					}
					stringBuilder = new StringBuilder(PdfNamedAction.b("\udd85\uda87\uef89ﾋ\uef8dﶏ\ue291\uf893\uf395\uea97ꂙ벛\uf09d쎟춡즣횥\udba7鞩貫", num) + this.ncomps);
					stringBuilder2 = new StringBuilder(PdfNamedAction.b("ꚅꢇ", num));
					num3 = 0;
					num2 = 3;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (num3 >= this.ncomps)
						{
							goto IL_009F;
						}
						if (true)
						{
						}
						stringBuilder2.Append(ColorSpaceMapper.eol);
						stringBuilder2.Append(PdfNamedAction.b("\ue585\ue787\ue789ﲋ햍", num));
						stringBuilder2.Append(num3);
						stringBuilder2.Append(PdfNamedAction.b("\udb85ꢇ\uf289ﾋ\ued8d\uf18fﺑ\uf193ꮕ뢗", num));
						stringBuilder2.Append(this.imgdatasrc.getCompSubsX(num3));
						stringBuilder2.Append(PdfNamedAction.b("ꪅꢇ\uf389ﾋ\ued8d\uf18fﺑ\uf193ꮕ뢗", num));
						stringBuilder2.Append(this.imgdatasrc.getCompSubsY(num3));
						num3++;
						num2 = 2;
						continue;
					case 1:
						goto IL_00AA;
					case 2:
						goto IL_008B;
					case 3:
						goto IL_008B;
					}
					break;
					IL_008B:
					num2 = 0;
				}
			}
			IL_00AA:
			stringBuilder.Append(ColorSpace.indent(PdfNamedAction.b("ꚅꢇ", num), stringBuilder2));
			return stringBuilder.Append(PdfNamedAction.b("\udb85", num)).ToString();
		}

		// Token: 0x060074F0 RID: 29936 RVA: 0x005EAD58 File Offset: 0x005E9D58
		public override DataBlk getCompData(DataBlk outblk, int c)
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
			return this.getInternCompData(outblk, c);
		}

		// Token: 0x060074F1 RID: 29937 RVA: 0x005EAD9C File Offset: 0x005E9D9C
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
			return this.src.getCompImgHeight(c) * this.src.getCompSubsY(c);
		}

		// Token: 0x060074F2 RID: 29938 RVA: 0x005EADF0 File Offset: 0x005E9DF0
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
			return this.src.getCompImgWidth(c) * this.src.getCompSubsX(c);
		}

		// Token: 0x060074F3 RID: 29939 RVA: 0x005EAE44 File Offset: 0x005E9E44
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
			return 1;
		}

		// Token: 0x060074F4 RID: 29940 RVA: 0x005EAE80 File Offset: 0x005E9E80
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
			return 1;
		}

		// Token: 0x060074F5 RID: 29941 RVA: 0x005EAEBC File Offset: 0x005E9EBC
		public override int getTileCompHeight(int t, int c)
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
			return this.src.getTileCompHeight(t, c) * this.src.getCompSubsY(c);
		}

		// Token: 0x060074F6 RID: 29942 RVA: 0x005EAF14 File Offset: 0x005E9F14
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
			return this.src.getTileCompWidth(t, c) * this.src.getCompSubsX(c);
		}

		// Token: 0x04006094 RID: 24724
		private int ᜀ;

		// Token: 0x04006095 RID: 24725
		private int ᜁ;

		// Token: 0x04006096 RID: 24726
		private bool \u25D8\u0086\u0098\u00A2;

		// Token: 0x04006097 RID: 24727
		private int ᜂ;

		// Token: 0x04006098 RID: 24728
		private int[] \u25D9\u00A6\u0093\u0084;

		// Token: 0x04006099 RID: 24729
		private int ᜃ;

		// Token: 0x0400609A RID: 24730
		private byte \u2593ª\u0089\u00A7;

		// Token: 0x0400609B RID: 24731
		private byte \u2609\u008C\u009A\u007F;

		// Token: 0x0400609C RID: 24732
		internal int ᜄ;

		// Token: 0x0400609D RID: 24733
		private int[] \u2460\u00AD\u008F\u00A9;

		// Token: 0x0400609E RID: 24734
		internal int ᜅ;
	}
}
