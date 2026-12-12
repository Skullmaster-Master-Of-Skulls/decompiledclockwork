using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image
{
	// Token: 0x02000136 RID: 310
	public class ImgDataConverter : ImgDataAdapter, BlkImgDataSrc
	{
		// Token: 0x060009DA RID: 2522 RVA: 0x000B2E48 File Offset: 0x000B1E48
		public ImgDataConverter(BlkImgDataSrc imgSrc, int fp)
			: base(imgSrc)
		{
			this.ᜁ = imgSrc;
			this.ᜂ = fp;
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x000B2E78 File Offset: 0x000B1E78
		public ImgDataConverter(BlkImgDataSrc imgSrc)
			: base(imgSrc)
		{
			this.ᜁ = imgSrc;
			this.ᜂ = 0;
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x000B2EA8 File Offset: 0x000B1EA8
		public virtual int getFixedPoint(int c)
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
			return this.ᜂ;
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x000B2EEC File Offset: 0x000B1EEC
		public virtual DataBlk getCompData(DataBlk blk, int c)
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
			return this.ᜀ(blk, c, false);
		}

		// Token: 0x060009DE RID: 2526 RVA: 0x000B2F30 File Offset: 0x000B1F30
		public DataBlk getInternCompData(DataBlk blk, int c)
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
			return this.ᜀ(blk, c, true);
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x000B2F74 File Offset: 0x000B1F74
		private DataBlk ᜀ(DataBlk A_0, int A_1, bool A_2)
		{
			int num = 13;
			switch (0)
			{
			default:
				for (;;)
				{
					int dataType = A_0.DataType;
					int num2 = 25;
					for (;;)
					{
						int num5;
						int w;
						int h;
						int num6;
						int num7;
						int[] array;
						float[] array2;
						float[] array3;
						int[] array4;
						switch (num2)
						{
						case 0:
							goto IL_021E;
						case 1:
						{
							int num3;
							if (num3 < 0)
							{
								if (true)
								{
								}
								num2 = 21;
								continue;
							}
							int num4 = num5 - w;
							num2 = 48;
							continue;
						}
						case 2:
						{
							if (this.ᜂ != 0)
							{
								num2 = 28;
								continue;
							}
							int num3 = h - 1;
							num5 = w * h - 1;
							num6 = this.ᜀ.offset + (h - 1) * this.ᜀ.scanw + w - 1;
							num2 = 64;
							continue;
						}
						case 3:
							goto IL_0817;
						case 4:
							switch (num7)
							{
							case 3:
								array = (int[])A_0.Data;
								num2 = 36;
								continue;
							case 4:
								array2 = (float[])A_0.Data;
								num2 = 6;
								continue;
							default:
								num2 = 55;
								continue;
							}
							break;
						case 5:
						{
							DataBlk dataBlk = A_0;
							num2 = 32;
							continue;
						}
						case 6:
							if (array2 != null)
							{
								num2 = 40;
								continue;
							}
							goto IL_0463;
						case 7:
							goto IL_0613;
						case 8:
						{
							int num3;
							if (num3 < 0)
							{
								num2 = 42;
								continue;
							}
							int num4 = num5 - w;
							num2 = 23;
							continue;
						}
						case 9:
							goto IL_06CF;
						case 10:
							goto IL_0935;
						case 11:
							goto IL_0681;
						case 12:
						{
							if (this.ᜂ != 0)
							{
								num2 = 57;
								continue;
							}
							int num3 = h - 1;
							num5 = w * h - 1;
							num6 = this.ᜀ.offset + (h - 1) * this.ᜀ.scanw + w - 1;
							num2 = 50;
							continue;
						}
						case 13:
							goto IL_0681;
						case 14:
							goto IL_03BF;
						case 15:
							goto IL_06F3;
						case 16:
							goto IL_060E;
						case 17:
						{
							num6 -= this.ᜀ.scanw - w;
							int num3;
							num3--;
							num2 = 15;
							continue;
						}
						case 18:
							num2 = 47;
							continue;
						case 19:
							num2 = 14;
							continue;
						case 20:
						{
							int num3;
							if (num3 < 0)
							{
								num2 = 18;
								continue;
							}
							int num4 = num5 - w;
							num2 = 35;
							continue;
						}
						case 21:
							num2 = 63;
							continue;
						case 22:
							goto IL_088C;
						case 23:
							goto IL_0441;
						case 24:
						{
							float num8;
							array[num5] = (int)(array3[num6] * num8 + 0.5f);
							num2 = 49;
							continue;
						}
						case 25:
						{
							if (dataType == this.ᜀ.DataType)
							{
								num2 = 5;
								continue;
							}
							DataBlk dataBlk = this.ᜀ;
							dataBlk.ulx = A_0.ulx;
							dataBlk.uly = A_0.uly;
							dataBlk.w = A_0.w;
							dataBlk.h = A_0.h;
							num2 = 29;
							continue;
						}
						case 26:
							goto IL_018F;
						case 27:
							goto IL_06F3;
						case 28:
						{
							float num8 = 1f / (float)(1 << this.ᜂ);
							int num3 = h - 1;
							num5 = w * h - 1;
							num6 = this.ᜀ.offset + (h - 1) * this.ᜀ.scanw + w - 1;
							num2 = 27;
							continue;
						}
						case 29:
							goto IL_06AC;
						case 30:
							if (array.Length < w * h)
							{
								num2 = 26;
								continue;
							}
							goto IL_0935;
						case 31:
						{
							int num4;
							if (num5 <= num4)
							{
								num2 = 17;
								continue;
							}
							float num8;
							array2[num5] = (float)array4[num6] * num8;
							num5--;
							num6--;
							num2 = 41;
							continue;
						}
						case 32:
							goto IL_06AC;
						case 33:
						{
							num6 -= this.ᜀ.scanw - w;
							int num3;
							num3--;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0717;
							default:
								if (false)
								{
								}
								num2 = 3;
								continue;
							}
							break;
						}
						case 34:
						{
							DataBlk dataBlk;
							this.ᜀ = this.ᜁ.getInternCompData(dataBlk, A_1);
							num2 = 11;
							continue;
						}
						case 35:
							goto IL_021E;
						case 36:
							if (array != null)
							{
								num2 = 53;
								continue;
							}
							goto IL_018F;
						case 37:
							array[num5] = (int)(array3[num6] + 0.5f);
							num2 = 66;
							continue;
						case 38:
							goto IL_0613;
						case 39:
							goto IL_037C;
						case 40:
							num2 = 70;
							continue;
						case 41:
							goto IL_0441;
						case 42:
							num2 = 16;
							continue;
						case 43:
						{
							int num4;
							if (num5 <= num4)
							{
								num2 = 45;
								continue;
							}
							num2 = 51;
							continue;
						}
						case 44:
						{
							int num4;
							if (num5 <= num4)
							{
								num2 = 52;
								continue;
							}
							num2 = 59;
							continue;
						}
						case 45:
						{
							num6 -= this.ᜀ.scanw - w;
							int num3;
							num3--;
							num2 = 38;
							continue;
						}
						case 46:
							goto IL_06A7;
						case 47:
							goto IL_0310;
						case 48:
							goto IL_0637;
						case 49:
							goto IL_0174;
						case 50:
							goto IL_06CF;
						case 51:
						{
							if (array3[num6] > 0f)
							{
								num2 = 24;
								continue;
							}
							float num8;
							array[num5] = (int)(array3[num6] * num8 - 0.5f);
							num2 = 62;
							continue;
						}
						case 52:
						{
							num6 -= this.ᜀ.scanw - w;
							int num3;
							num3--;
							num2 = 9;
							continue;
						}
						case 53:
							num2 = 30;
							continue;
						case 54:
							if (this.ᜀ.DataType == dataType)
							{
								num2 = 46;
								continue;
							}
							goto IL_0717;
						case 55:
							num2 = 39;
							continue;
						case 56:
						{
							if (A_2)
							{
								num2 = 34;
								continue;
							}
							DataBlk dataBlk;
							this.ᜀ = this.ᜁ.getCompData(dataBlk, A_1);
							num2 = 13;
							continue;
						}
						case 57:
						{
							float num8 = (float)(1 << this.ᜂ);
							int num3 = h - 1;
							num5 = w * h - 1;
							num6 = this.ᜀ.offset + (h - 1) * this.ᜀ.scanw + w - 1;
							num2 = 7;
							continue;
						}
						case 58:
						{
							int num3;
							if (num3 < 0)
							{
								num2 = 19;
								continue;
							}
							int num4 = num5 - w;
							num2 = 68;
							continue;
						}
						case 59:
							if (array3[num6] > 0f)
							{
								num2 = 37;
								continue;
							}
							array[num5] = (int)(array3[num6] - 0.5f);
							num2 = 65;
							continue;
						case 60:
							goto IL_026E;
						case 61:
							goto IL_0637;
						case 62:
							goto IL_0174;
						case 63:
							goto IL_05FD;
						case 64:
							goto IL_0817;
						case 65:
							goto IL_0398;
						case 66:
							goto IL_0398;
						case 67:
						{
							int num4;
							if (num5 <= num4)
							{
								num2 = 33;
								continue;
							}
							array2[num5] = (float)array4[num6];
							num5--;
							num6--;
							num2 = 61;
							continue;
						}
						case 68:
							goto IL_088C;
						case 69:
							goto IL_0463;
						case 70:
							if (array2.Length < w * h)
							{
								num2 = 69;
								continue;
							}
							goto IL_026E;
						}
						break;
						IL_0174:
						num5--;
						num6--;
						num2 = 22;
						continue;
						IL_018F:
						array = new int[w * h];
						A_0.Data = array;
						num2 = 10;
						continue;
						IL_021E:
						num2 = 44;
						continue;
						IL_026E:
						A_0.scanw = this.ᜀ.w;
						A_0.offset = 0;
						A_0.progressive = this.ᜀ.progressive;
						array4 = (int[])this.ᜀ.Data;
						this.ᜂ = this.ᜁ.getFixedPoint(A_1);
						num2 = 2;
						continue;
						IL_0398:
						num5--;
						num6--;
						num2 = 0;
						continue;
						IL_0441:
						num2 = 31;
						continue;
						IL_0463:
						array2 = new float[w * h];
						A_0.Data = array2;
						num2 = 60;
						continue;
						IL_0613:
						num2 = 58;
						continue;
						IL_0637:
						num2 = 67;
						continue;
						IL_0681:
						num2 = 54;
						continue;
						IL_06AC:
						num2 = 56;
						continue;
						IL_06CF:
						num2 = 20;
						continue;
						IL_06F3:
						num2 = 8;
						continue;
						IL_0717:
						w = this.ᜀ.w;
						h = this.ᜀ.h;
						num7 = dataType;
						num2 = 4;
						continue;
						IL_0817:
						num2 = 1;
						continue;
						IL_088C:
						num2 = 43;
						continue;
						IL_0935:
						A_0.scanw = this.ᜀ.w;
						A_0.offset = 0;
						A_0.progressive = this.ᜀ.progressive;
						array3 = (float[])this.ᜀ.Data;
						num2 = 12;
					}
				}
				IL_0310:
				return A_0;
				IL_037C:
				throw new ArgumentException(PdfNamedAction.b("쒊\ue38c\ue38e\ue890뎒ﲔ練\ued98ﺚ煮爵펠莢쒤즦춨讪쮬쎮\udeb0튲솴鞶\uddb8\udaba즼\udebe\ue1c0ꋂ럄ꋆ\ue9c8룊료뿎ꇐ볒\ua7d4ꏖ볘뿚\ufddc뷞飠쏢꿤귦\udbe8\udbea\uddec\udfee", num));
				IL_03BF:
				IL_05FD:
				IL_060E:
				return A_0;
				IL_06A7:
				return this.ᜀ;
			}
		}

		// Token: 0x0400092C RID: 2348
		private string \u25D9\u0081\u00A3\u00A0;

		// Token: 0x0400092D RID: 2349
		private string \u2593ª\u0091\u00B0;

		// Token: 0x0400092E RID: 2350
		private DataBlk ᜀ = new DataBlkInt();

		// Token: 0x0400092F RID: 2351
		private BlkImgDataSrc ᜁ;

		// Token: 0x04000930 RID: 2352
		private int \u2593\u0088\u009Bª;

		// Token: 0x04000931 RID: 2353
		private int ᜂ;
	}
}
