using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.decoder;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.synthesis
{
	// Token: 0x02000E57 RID: 3671
	public class InvWTFull : InverseWT
	{
		// Token: 0x06006CFF RID: 27903 RVA: 0x00587F8C File Offset: 0x00586F8C
		public InvWTFull(CBlkWTDataSrcDec src, DecoderSpecs decSpec)
			: base(src, decSpec)
		{
			this.ᜃ = src;
			int numComps = src.NumComps;
			this.ᜅ = new DataBlk[numComps];
			this.ᜆ = new int[numComps];
			this.ᜀ = FacilityManager.ProgressWatch;
		}

		// Token: 0x06006D00 RID: 27904 RVA: 0x00587FE0 File Offset: 0x00586FE0
		private bool ᜀ(Subband A_0)
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					num = 6;
					continue;
				case 2:
					goto IL_00DB;
				case 3:
					num = 10;
					continue;
				case 4:
					if (this.ᜀ(A_0.HL))
					{
						num = 2;
						continue;
					}
					return false;
				case 5:
					if (this.ᜀ(A_0.LL))
					{
						num = 9;
						continue;
					}
					return false;
				case 6:
					if (((SubbandSyn)A_0).hFilter.Reversible)
					{
						if (true)
						{
						}
						num = 8;
						continue;
					}
					return false;
				case 7:
					num = 5;
					continue;
				case 8:
					goto IL_0082;
				case 9:
					num = 4;
					continue;
				case 10:
					if (this.ᜀ(A_0.HH))
					{
						num = 1;
						continue;
					}
					return false;
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00DB;
					default:
						if (false)
						{
						}
						if (this.ᜀ(A_0.LH))
						{
							num = 3;
							continue;
						}
						return false;
					}
					break;
				}
				if (A_0.isNode)
				{
					num = 7;
					continue;
				}
				return true;
				IL_00DB:
				num = 11;
			}
			IL_0082:
			return ((SubbandSyn)A_0).vFilter.Reversible;
		}

		// Token: 0x06006D01 RID: 27905 RVA: 0x0058814C File Offset: 0x0058714C
		public override bool isReversible(int t, int c)
		{
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0055;
				case 1:
				{
					if (true)
					{
					}
					this.ᜇ[t] = new bool[this.NumComps];
					int num2 = this.ᜇ[t].Length - 1;
					num = 2;
					continue;
				}
				case 2:
					goto IL_00EC;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00EC;
					default:
					{
						if (false)
						{
						}
						int num2;
						if (num2 < 0)
						{
							num = 5;
							continue;
						}
						this.ᜇ[t][num2] = this.ᜀ(this.ᜃ.getSynSubbandTree(t, num2));
						num2--;
						num = 0;
						continue;
					}
					}
					break;
				case 5:
					goto IL_0085;
				}
				if (this.ᜇ[t] == null)
				{
					num = 1;
					continue;
				}
				break;
				IL_0055:
				num = 3;
				continue;
				IL_00EC:
				goto IL_0055;
			}
			IL_0085:
			return this.ᜇ[t][c];
		}

		// Token: 0x06006D02 RID: 27906 RVA: 0x00588258 File Offset: 0x00587258
		public override int getNomRangeBits(int c)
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
			return this.ᜃ.getNomRangeBits(c);
		}

		// Token: 0x06006D03 RID: 27907 RVA: 0x005882A0 File Offset: 0x005872A0
		public override int getFixedPoint(int c)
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
			return this.ᜃ.getFixedPoint(c);
		}

		// Token: 0x06006D04 RID: 27908 RVA: 0x005882E8 File Offset: 0x005872E8
		public override DataBlk getInternCompData(DataBlk blk, int c)
		{
			for (;;)
			{
				int tileIdx = this.TileIdx;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00BB;
					case 1:
						if (this.ᜅ[c] == null)
						{
							num = 5;
							continue;
						}
						goto IL_0195;
					case 2:
						if (this.ᜃ.getSynSubbandTree(tileIdx, c).HorWFilter == null)
						{
							num = 17;
							continue;
						}
						this.ᜄ = this.ᜃ.getSynSubbandTree(tileIdx, c).HorWFilter.DataType;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02CA;
						default:
							if (false)
							{
							}
							num = 19;
							continue;
						}
						break;
					case 3:
						if (this.ᜀ != null)
						{
							num = 18;
							continue;
						}
						goto IL_0195;
					case 4:
						if (blk.DataType != this.ᜄ)
						{
							num = 9;
							continue;
						}
						goto IL_0309;
					case 5:
					{
						int num2 = this.ᜄ;
						num = 8;
						continue;
					}
					case 6:
						goto IL_0280;
					case 7:
						goto IL_00FD;
					case 8:
					{
						if (true)
						{
						}
						int num2;
						switch (num2)
						{
						case 3:
							this.ᜅ[c] = new DataBlkInt(0, 0, this.getTileCompWidth(tileIdx, c), this.getTileCompHeight(tileIdx, c));
							num = 10;
							continue;
						case 4:
							this.ᜅ[c] = new DataBlkFloat(0, 0, this.getTileCompWidth(tileIdx, c), this.getTileCompHeight(tileIdx, c));
							num = 0;
							continue;
						default:
							num = 11;
							continue;
						}
						break;
					}
					case 9:
						num = 13;
						continue;
					case 10:
						goto IL_00BB;
					case 11:
						num = 20;
						continue;
					case 12:
						this.ᜀ.terminateProgressWatch();
						num = 15;
						continue;
					case 13:
						if (this.ᜄ == 3)
						{
							num = 21;
							continue;
						}
						blk = new DataBlkFloat(blk.ulx, blk.uly, blk.w, blk.h);
						num = 16;
						continue;
					case 14:
						if (c == this.ᜃ.NumComps - 1)
						{
							num = 12;
							continue;
						}
						goto IL_0195;
					case 15:
						goto IL_0195;
					case 16:
						goto IL_01EB;
					case 17:
						this.ᜄ = 3;
						goto IL_02CA;
					case 18:
						num = 14;
						continue;
					case 19:
						goto IL_00FD;
					case 20:
						goto IL_00BB;
					case 21:
						blk = new DataBlkInt(blk.ulx, blk.uly, blk.w, blk.h);
						num = 6;
						continue;
					}
					break;
					IL_00BB:
					this.ᜀ(this.ᜅ[c], this.ᜃ.getSynSubbandTree(tileIdx, c), c);
					num = 3;
					continue;
					IL_00FD:
					num = 1;
					continue;
					IL_0195:
					num = 4;
					continue;
					IL_02CA:
					num = 7;
				}
			}
			IL_01EB:
			IL_0280:
			IL_0309:
			blk.Data = this.ᜅ[c].Data;
			blk.offset = this.ᜅ[c].w * blk.uly + blk.ulx;
			blk.scanw = this.ᜅ[c].w;
			blk.progressive = false;
			return blk;
		}

		// Token: 0x06006D05 RID: 27909 RVA: 0x00588650 File Offset: 0x00587650
		public override DataBlk getCompData(DataBlk blk, int c)
		{
			switch (0)
			{
			default:
			{
				object obj;
				for (;;)
				{
					obj = null;
					int dataType = blk.DataType;
					int num = 7;
					for (;;)
					{
						float[] array;
						int[] array2;
						switch (num)
						{
						case 0:
							goto IL_0122;
						case 1:
							num = 9;
							continue;
						case 2:
							if (array != null)
							{
								num = 1;
								continue;
							}
							goto IL_0103;
						case 3:
							if (array2 != null)
							{
								num = 10;
								continue;
							}
							goto IL_0171;
						case 4:
							goto IL_00C5;
						case 5:
							goto IL_00AF;
						case 6:
							goto IL_0103;
						case 7:
							switch (dataType)
							{
							case 3:
								array2 = (int[])blk.Data;
								num = 3;
								continue;
							case 4:
								array = (float[])blk.Data;
								num = 2;
								continue;
							default:
								num = 13;
								continue;
							}
							break;
						case 8:
							goto IL_0130;
						case 9:
							if (array.Length < blk.w * blk.h)
							{
								num = 6;
								continue;
							}
							goto IL_0161;
						case 10:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0122;
							default:
								if (false)
								{
								}
								num = 12;
								continue;
							}
							break;
						case 11:
							goto IL_016F;
						case 12:
							if (array2.Length < blk.w * blk.h)
							{
								num = 14;
								continue;
							}
							goto IL_00AF;
						case 13:
							num = 8;
							continue;
						case 14:
							goto IL_0171;
						}
						break;
						IL_00AF:
						obj = array2;
						if (true)
						{
						}
						num = 4;
						continue;
						IL_0103:
						array = new float[blk.w * blk.h];
						num = 0;
						continue;
						IL_0161:
						obj = array;
						num = 11;
						continue;
						IL_0122:
						goto IL_0161;
						IL_0171:
						array2 = new int[blk.w * blk.h];
						num = 5;
					}
				}
				IL_00C5:
				IL_0130:
				IL_016F:
				blk = this.getInternCompData(blk, c);
				blk.Data = obj;
				blk.offset = 0;
				blk.scanw = blk.w;
				return blk;
			}
			}
		}

		// Token: 0x06006D06 RID: 27910 RVA: 0x00588864 File Offset: 0x00587864
		private void ᜁ(DataBlk A_0, SubbandSyn A_1, int A_2)
		{
			switch (0)
			{
			default:
			{
				int num = 6;
				for (;;)
				{
					int num3;
					object obj;
					int ulx;
					int uly;
					int num5;
					int num6;
					int dataType2;
					switch (num)
					{
					case 0:
						goto IL_0147;
					case 1:
						goto IL_01A6;
					case 2:
						return;
					case 3:
					{
						int num2;
						int h;
						if (num2 >= h)
						{
							num = 8;
							continue;
						}
						object data;
						int w;
						Array.Copy((Array)data, num3, (Array)obj, 0, w);
						A_1.hFilter.synthetize_lpf(obj, 0, (w + 1) / 2, 1, obj, (w + 1) / 2, w / 2, 1, data, num3, 1);
						num2++;
						num3 += A_0.w;
						num = 10;
						continue;
					}
					case 4:
						num = 22;
						continue;
					case 5:
						goto IL_07D5;
					case 7:
						goto IL_0379;
					case 8:
						num = 7;
						continue;
					case 9:
					{
						if (A_1.h == 0)
						{
							num = 47;
							continue;
						}
						object data = A_0.Data;
						ulx = A_1.ulx;
						uly = A_1.uly;
						int w = A_1.w;
						int h = A_1.h;
						obj = null;
						int dataType = A_1.HorWFilter.DataType;
						num = 51;
						continue;
					}
					case 10:
						goto IL_048B;
					case 11:
						goto IL_03CE;
					case 12:
						goto IL_0562;
					case 13:
						return;
					case 14:
					{
						int num4 = 0;
						num = 5;
						continue;
					}
					case 15:
						goto IL_01A6;
					case 16:
					{
						int num2 = 0;
						if (true)
						{
						}
						num = 34;
						continue;
					}
					case 17:
					{
						int h;
						num5 = h;
						goto IL_042E;
					}
					case 18:
					{
						int num4 = 0;
						num = 38;
						continue;
					}
					case 19:
						return;
					case 20:
						goto IL_03CE;
					case 21:
						goto IL_0874;
					case 22:
					{
						int h;
						num6 = h;
						goto IL_030D;
					}
					case 23:
						goto IL_016D;
					case 24:
						goto IL_0147;
					case 25:
					{
						int h;
						object data;
						A_1.vFilter.synthetize_hpf(obj, 0, h / 2, 1, obj, h / 2, (h + 1) / 2, 1, data, num3, A_0.w);
						int num4;
						num4++;
						num3++;
						num = 0;
						continue;
					}
					case 26:
						goto IL_0835;
					case 27:
					{
						int h;
						object data;
						A_1.vFilter.synthetize_lpf(obj, 0, (h + 1) / 2, 1, obj, (h + 1) / 2, h / 2, 1, data, num3, A_0.w);
						int num4;
						num4++;
						num3++;
						goto IL_047A;
					}
					case 28:
					{
						int h;
						int w;
						if (w < h)
						{
							num = 4;
							continue;
						}
						num = 54;
						continue;
					}
					case 29:
						goto IL_0248;
					case 30:
						goto IL_0562;
					case 31:
					{
						if (A_1.ulcx % 2 == 0)
						{
							num = 16;
							continue;
						}
						int num2 = 0;
						num = 11;
						continue;
					}
					case 32:
						goto IL_0835;
					case 33:
						goto IL_0874;
					case 34:
						goto IL_048B;
					case 35:
						goto IL_07D5;
					case 36:
						goto IL_0697;
					case 37:
						return;
					case 38:
						goto IL_016D;
					case 39:
					{
						int num2;
						if (num2 < 0)
						{
							num = 62;
							continue;
						}
						float[] array;
						float[] array2;
						int num7;
						array[num2] = array2[num7];
						num2--;
						num7 -= A_0.w;
						num = 57;
						continue;
					}
					case 40:
						num = 29;
						continue;
					case 41:
					{
						int num2;
						if (num2 < 0)
						{
							num = 42;
							continue;
						}
						int num7;
						int[] array3;
						int[] array4;
						array3[num2] = array4[num7];
						num2--;
						num7 -= A_0.w;
						num = 30;
						continue;
					}
					case 42:
					{
						int h;
						object data;
						A_1.vFilter.synthetize_lpf(obj, 0, (h + 1) / 2, 1, obj, (h + 1) / 2, h / 2, 1, data, num3, A_0.w);
						int num4;
						num4++;
						num3++;
						num = 23;
						continue;
					}
					case 43:
					{
						if (A_1.ulcy % 2 == 0)
						{
							num = 18;
							continue;
						}
						int num4 = 0;
						num = 24;
						continue;
					}
					case 44:
						goto IL_0379;
					case 45:
						switch (dataType2)
						{
						case 3:
						{
							object data;
							int[] array4 = (int[])data;
							int[] array3 = (int[])obj;
							num = 43;
							continue;
						}
						case 4:
						{
							object data;
							float[] array2 = (float[])data;
							float[] array = (float[])obj;
							num = 53;
							continue;
						}
						default:
							num = 37;
							continue;
						}
						break;
					case 46:
					{
						int w;
						int num4;
						if (num4 >= w)
						{
							num = 2;
							continue;
						}
						int h;
						int num2 = h - 1;
						int num7 = num3 + num2 * A_0.w;
						num = 36;
						continue;
					}
					case 47:
						goto IL_02F5;
					case 48:
					{
						int w;
						num5 = w;
						goto IL_042E;
					}
					case 49:
						num = 17;
						continue;
					case 50:
						goto IL_0248;
					case 51:
					{
						int dataType;
						switch (dataType)
						{
						case 3:
							num = 28;
							continue;
						case 4:
							num = 63;
							continue;
						default:
							num = 40;
							continue;
						}
						break;
					}
					case 52:
					{
						int w;
						int num4;
						if (num4 >= w)
						{
							num = 59;
							continue;
						}
						int h;
						int num2 = h - 1;
						int num7 = num3 + num2 * A_0.w;
						num = 12;
						continue;
					}
					case 53:
					{
						if (A_1.ulcy % 2 == 0)
						{
							num = 14;
							continue;
						}
						int num4 = 0;
						num = 26;
						continue;
					}
					case 54:
					{
						int w;
						num6 = w;
						goto IL_030D;
					}
					case 55:
					{
						int w;
						int num4;
						if (num4 >= w)
						{
							num = 19;
							continue;
						}
						int h;
						int num2 = h - 1;
						int num7 = num3 + num2 * A_0.w;
						num = 15;
						continue;
					}
					case 56:
					{
						int num2;
						int h;
						if (num2 >= h)
						{
							num = 44;
							continue;
						}
						object data;
						int w;
						Array.Copy((Array)data, num3, (Array)obj, 0, w);
						A_1.hFilter.synthetize_hpf(obj, 0, w / 2, 1, obj, w / 2, (w + 1) / 2, 1, data, num3, 1);
						num2++;
						num3 += A_0.w;
						num = 20;
						continue;
					}
					case 57:
						goto IL_0697;
					case 58:
					{
						int num2;
						if (num2 < 0)
						{
							num = 27;
							continue;
						}
						float[] array;
						float[] array2;
						int num7;
						array[num2] = array2[num7];
						num2--;
						num7 -= A_0.w;
						num = 1;
						continue;
					}
					case 59:
						return;
					case 60:
					{
						int num2;
						if (num2 < 0)
						{
							num = 25;
							continue;
						}
						int num7;
						int[] array3;
						int[] array4;
						array3[num2] = array4[num7];
						num2--;
						num7 -= A_0.w;
						num = 33;
						continue;
					}
					case 61:
						num = 9;
						continue;
					case 62:
					{
						int h;
						object data;
						A_1.vFilter.synthetize_hpf(obj, 0, h / 2, 1, obj, h / 2, (h + 1) / 2, 1, data, num3, A_0.w);
						int num4;
						num4++;
						num3++;
						num = 32;
						continue;
					}
					case 63:
					{
						int h;
						int w;
						if (w < h)
						{
							num = 49;
							continue;
						}
						num = 48;
						continue;
					}
					case 64:
						goto IL_0248;
					case 65:
					{
						int w;
						int num4;
						if (num4 >= w)
						{
							num = 13;
							continue;
						}
						int h;
						int num2 = h - 1;
						int num7 = num3 + num2 * A_0.w;
						num = 21;
						continue;
					}
					}
					if (A_1.w != 0)
					{
						num = 61;
						continue;
					}
					return;
					IL_0147:
					num = 65;
					continue;
					IL_016D:
					num = 52;
					continue;
					IL_01A6:
					num = 58;
					continue;
					IL_0248:
					num3 = (uly - A_0.uly) * A_0.w + ulx - A_0.ulx;
					num = 31;
					continue;
					IL_030D:
					obj = new int[num6];
					num = 50;
					continue;
					IL_0379:
					num3 = (uly - A_0.uly) * A_0.w + ulx - A_0.ulx;
					dataType2 = A_1.VerWFilter.DataType;
					num = 45;
					continue;
					IL_03CE:
					num = 56;
					continue;
					IL_042E:
					obj = new float[num5];
					num = 64;
					continue;
					IL_047A:
					num = 35;
					continue;
					IL_0835:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_047A;
					default:
						if (false)
						{
						}
						num = 46;
						continue;
					}
					IL_048B:
					num = 3;
					continue;
					IL_0562:
					num = 41;
					continue;
					IL_0697:
					num = 39;
					continue;
					IL_07D5:
					num = 55;
					continue;
					IL_0874:
					num = 60;
				}
				return;
				IL_02F5:
				return;
			}
			}
		}

		// Token: 0x06006D07 RID: 27911 RVA: 0x00589154 File Offset: 0x00588154
		private void ᜀ(DataBlk A_0, SubbandSyn A_1, int A_2)
		{
			switch (0)
			{
			default:
			{
				int num = 12;
				for (;;)
				{
					DataBlk dataBlk;
					int num2;
					Coord numCb;
					int num4;
					object data2;
					switch (num)
					{
					case 0:
						goto IL_0381;
					case 1:
						if (A_1.h == 0)
						{
							num = 27;
							continue;
						}
						num = 18;
						continue;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0381;
						default:
							goto IL_0361;
						}
						break;
					case 3:
						num = 15;
						continue;
					case 4:
						goto IL_03E4;
					case 5:
						goto IL_02C5;
					case 6:
						goto IL_01AD;
					case 7:
						dataBlk = new DataBlkInt();
						num = 9;
						continue;
					case 8:
						if (A_1.resLvl <= this.reslvl - this.maxImgRes + this.ᜆ[A_2])
						{
							num = 17;
							continue;
						}
						return;
					case 9:
						goto IL_02C5;
					case 10:
						goto IL_0326;
					case 11:
						goto IL_0254;
					case 13:
						goto IL_03E4;
					case 14:
					{
						if (num2 >= numCb.y)
						{
							num = 2;
							continue;
						}
						int num3 = 0;
						num = 22;
						continue;
					}
					case 15:
						if (A_1.w != 0)
						{
							num = 29;
							continue;
						}
						return;
					case 16:
						goto IL_0326;
					case 17:
						this.ᜀ(A_0, (SubbandSyn)A_1.HL, A_2);
						this.ᜀ(A_0, (SubbandSyn)A_1.LH, A_2);
						this.ᜀ(A_0, (SubbandSyn)A_1.HH, A_2);
						this.ᜁ(A_0, A_1, A_2);
						num = 11;
						continue;
					case 18:
						if (this.ᜄ == 3)
						{
							if (true)
							{
							}
							num = 7;
							continue;
						}
						dataBlk = new DataBlkFloat();
						num = 5;
						continue;
					case 19:
						goto IL_00B7;
					case 20:
					{
						int num3;
						if (num3 >= numCb.x)
						{
							num = 28;
							continue;
						}
						dataBlk = this.ᜃ.getInternCodeBlock(A_2, num2, num3, A_1, dataBlk);
						object data = dataBlk.Data;
						num = 21;
						continue;
					}
					case 21:
						if (this.ᜀ != null)
						{
							num = 0;
							continue;
						}
						goto IL_01AD;
					case 22:
						goto IL_00B7;
					case 23:
					{
						int num3;
						num3++;
						num = 19;
						continue;
					}
					case 24:
					{
						if (num4 < 0)
						{
							num = 23;
							continue;
						}
						object data;
						Array.Copy((Array)data, dataBlk.offset + num4 * dataBlk.scanw, (Array)data2, (dataBlk.uly + num4) * A_0.w + dataBlk.ulx, dataBlk.w);
						num4--;
						num = 13;
						continue;
					}
					case 25:
						if (A_1.isNode)
						{
							num = 26;
							continue;
						}
						return;
					case 26:
						this.ᜀ(A_0, (SubbandSyn)A_1.LL, A_2);
						num = 8;
						continue;
					case 27:
						goto IL_03DF;
					case 28:
						num2++;
						num = 16;
						continue;
					case 29:
						num = 1;
						continue;
					}
					if (!A_1.isNode)
					{
						num = 3;
						continue;
					}
					num = 25;
					continue;
					IL_00B7:
					num = 20;
					continue;
					IL_01AD:
					num4 = dataBlk.h - 1;
					num = 4;
					continue;
					IL_02C5:
					numCb = A_1.numCb;
					data2 = A_0.Data;
					num2 = 0;
					num = 10;
					continue;
					IL_0326:
					num = 14;
					continue;
					IL_0381:
					this.ᜂ++;
					this.ᜀ.updateProgressWatch(this.ᜂ, null);
					num = 6;
					continue;
					IL_03E4:
					num = 24;
				}
				return;
				IL_0254:
				return;
				IL_0361:
				if (false)
				{
				}
				return;
				IL_03DF:
				return;
			}
			}
		}

		// Token: 0x06006D08 RID: 27912 RVA: 0x0058956C File Offset: 0x0058856C
		private void ᜀ(Array A_0)
		{
			int num = 19;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			string text = "";
			List<float> list = new List<float>((float[])A_0);
			if (InvWTFull.ᜈ == null)
			{
				InvWTFull.ᜈ = new Converter<float, string>(InvWTFull.ᜀ);
			}
			string text2 = string.Join(text, list.ConvertAll<string>(InvWTFull.ᜈ).ToArray());
			File.AppendAllText(this.GetHashCode() + PdfNamedAction.b("캐\uf792\uf094\uf596\uec98ﲚ뎜\ueb9e\ud9a0힢", num), text2);
		}

		// Token: 0x06006D09 RID: 27913 RVA: 0x00589618 File Offset: 0x00588618
		public override int getImplementationType(int c)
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
			return WaveletTransform_Fields.WT_IMPL_FULL;
		}

		// Token: 0x06006D0A RID: 27914 RVA: 0x00589658 File Offset: 0x00588658
		public override void setTile(int x, int y)
		{
			int num = 17;
			switch (0)
			{
			default:
				for (;;)
				{
					base.setTile(x, y);
					int numComps = this.ᜃ.NumComps;
					int tileIdx = this.ᜃ.TileIdx;
					int num2 = 0;
					int num3 = 20;
					for (;;)
					{
						SubbandSyn subbandSyn;
						SubbandSyn synSubbandTree;
						int num4;
						int num5;
						switch (num3)
						{
						case 0:
							this.ᜂ = 0;
							num3 = 33;
							continue;
						case 1:
							goto IL_0376;
						case 2:
							this.ᜁ += subbandSyn.numCb.x * subbandSyn.numCb.y;
							num3 = 31;
							continue;
						case 3:
							goto IL_0298;
						case 4:
							subbandSyn = (SubbandSyn)synSubbandTree.getSubbandByIdx(0, 0);
							num3 = 15;
							continue;
						case 5:
							goto IL_0274;
						case 6:
							return;
						case 7:
							goto IL_04E6;
						case 8:
							if (num4 > this.reslvl - this.maxImgRes + synSubbandTree.resLvl)
							{
								num3 = 21;
								continue;
							}
							num3 = 23;
							continue;
						case 9:
							num3 = 26;
							continue;
						case 10:
							goto IL_0298;
						case 11:
							if (subbandSyn != null)
							{
								num3 = 28;
								continue;
							}
							goto IL_04E6;
						case 12:
							this.ᜁ += subbandSyn.numCb.x * subbandSyn.numCb.y;
							num3 = 16;
							continue;
						case 13:
							if (num2 >= numComps)
							{
								num3 = 9;
								continue;
							}
							this.ᜆ[num2] = this.ᜃ.getSynSubbandTree(tileIdx, num2).resLvl;
							num2++;
							num3 = 17;
							continue;
						case 14:
							goto IL_0274;
						case 15:
							if (subbandSyn != null)
							{
								num3 = 30;
								continue;
							}
							goto IL_04E6;
						case 16:
							goto IL_048D;
						case 17:
							goto IL_04C2;
						case 18:
							goto IL_03B5;
						case 19:
							if (subbandSyn != null)
							{
								num3 = 12;
								continue;
							}
							goto IL_048D;
						case 20:
							if (true)
							{
							}
							goto IL_04C2;
						case 21:
							num5++;
							num3 = 3;
							continue;
						case 22:
						{
							int num6;
							if (num6 < 0)
							{
								num3 = 1;
								continue;
							}
							this.ᜅ[num6] = null;
							num6--;
							num3 = 5;
							continue;
						}
						case 23:
							if (num4 == 0)
							{
								num3 = 4;
								continue;
							}
							subbandSyn = (SubbandSyn)synSubbandTree.getSubbandByIdx(num4, 1);
							num3 = 19;
							continue;
						case 24:
							if (subbandSyn != null)
							{
								num3 = 2;
								continue;
							}
							goto IL_01B5;
						case 25:
							goto IL_04E6;
						case 26:
							if (this.ᜅ != null)
							{
								num3 = 34;
								continue;
							}
							goto IL_0376;
						case 27:
							if (num5 >= numComps)
							{
								num3 = 0;
								continue;
							}
							synSubbandTree = this.ᜃ.getSynSubbandTree(tileIdx, num5);
							num4 = 0;
							num3 = 29;
							continue;
						case 28:
							this.ᜁ += subbandSyn.numCb.x * subbandSyn.numCb.y;
							num3 = 7;
							continue;
						case 29:
							goto IL_03B5;
						case 30:
							this.ᜁ += subbandSyn.numCb.x * subbandSyn.numCb.y;
							num3 = 25;
							continue;
						case 31:
							goto IL_01B5;
						case 32:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_04C2;
							default:
								if (false)
								{
								}
								this.ᜀ.initProgressWatch(0, this.ᜁ, PdfNamedAction.b("쮎\uf490\uf092杖\uf396\uf098\uf59a煮뾞햠쪢즤슦覨", num) + tileIdx + PdfNamedAction.b("ꆎ뾐붒", num));
								num3 = 6;
								continue;
							}
							break;
						case 33:
							if (this.ᜀ != null)
							{
								num3 = 32;
								continue;
							}
							return;
						case 34:
						{
							int num6 = this.ᜅ.Length - 1;
							num3 = 14;
							continue;
						}
						}
						break;
						IL_01B5:
						subbandSyn = (SubbandSyn)synSubbandTree.getSubbandByIdx(num4, 3);
						num3 = 11;
						continue;
						IL_0274:
						num3 = 22;
						continue;
						IL_0298:
						num3 = 27;
						continue;
						IL_0376:
						this.ᜁ = 0;
						num5 = 0;
						num3 = 10;
						continue;
						IL_03B5:
						num3 = 8;
						continue;
						IL_048D:
						subbandSyn = (SubbandSyn)synSubbandTree.getSubbandByIdx(num4, 2);
						num3 = 24;
						continue;
						IL_04C2:
						num3 = 13;
						continue;
						IL_04E6:
						num4++;
						num3 = 18;
					}
				}
				return;
			}
		}

		// Token: 0x06006D0B RID: 27915 RVA: 0x00589B64 File Offset: 0x00588B64
		public override void nextTile()
		{
			switch (0)
			{
			default:
				for (;;)
				{
					base.nextTile();
					int numComps = this.ᜃ.NumComps;
					int tileIdx = this.ᜃ.TileIdx;
					int num = 0;
					int num2 = 7;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (true)
							{
							}
							num2 = 4;
							continue;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00E8;
							default:
							{
								if (false)
								{
								}
								int num3 = this.ᜅ.Length - 1;
								num2 = 5;
								continue;
							}
							}
							break;
						case 2:
							goto IL_0109;
						case 3:
							goto IL_00E8;
						case 4:
							if (this.ᜅ != null)
							{
								num2 = 1;
								continue;
							}
							return;
						case 5:
							goto IL_00E8;
						case 6:
						{
							int num3;
							if (num3 < 0)
							{
								num2 = 9;
								continue;
							}
							this.ᜅ[num3] = null;
							num3--;
							num2 = 3;
							continue;
						}
						case 7:
							goto IL_0109;
						case 8:
							if (num >= numComps)
							{
								num2 = 0;
								continue;
							}
							this.ᜆ[num] = this.ᜃ.getSynSubbandTree(tileIdx, num).resLvl;
							num++;
							num2 = 2;
							continue;
						case 9:
							return;
						}
						break;
						IL_00E8:
						num2 = 6;
						continue;
						IL_0109:
						num2 = 8;
					}
				}
				return;
			}
		}

		// Token: 0x06006D0C RID: 27916 RVA: 0x00589CD0 File Offset: 0x00588CD0
		[CompilerGenerated]
		private static string ᜀ(float A_0)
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
			return A_0.ToString();
		}

		// Token: 0x040057A2 RID: 22434
		private ProgressWatch ᜀ;

		// Token: 0x040057A3 RID: 22435
		private int ᜁ;

		// Token: 0x040057A4 RID: 22436
		private int ᜂ;

		// Token: 0x040057A5 RID: 22437
		private byte[] \u25D8\u009F\u0090\u009A;

		// Token: 0x040057A6 RID: 22438
		private byte \u2593\u0088\u0092\u009A;

		// Token: 0x040057A7 RID: 22439
		private CBlkWTDataSrcDec ᜃ;

		// Token: 0x040057A8 RID: 22440
		private bool[] \u25D8\u00A0\u00A9\u0094;

		// Token: 0x040057A9 RID: 22441
		private int ᜄ;

		// Token: 0x040057AA RID: 22442
		private byte \u25D9\u0085\u008F\u0090;

		// Token: 0x040057AB RID: 22443
		private DataBlk[] ᜅ;

		// Token: 0x040057AC RID: 22444
		private int[] ᜆ;

		// Token: 0x040057AD RID: 22445
		private string[] \u25D9\u00A0\u00A1\u0090;

		// Token: 0x040057AE RID: 22446
		private Dictionary<int, bool[]> ᜇ = new Dictionary<int, bool[]>();

		// Token: 0x040057AF RID: 22447
		[CompilerGenerated]
		private static Converter<float, string> ᜈ;
	}
}
