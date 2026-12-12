using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.synthesis
{
	// Token: 0x02000E56 RID: 3670
	public class SynWTFilterFloatLift9x7 : SynWTFilterFloat
	{
		// Token: 0x170009BE RID: 2494
		// (get) Token: 0x06006CF0 RID: 27888 RVA: 0x00586F40 File Offset: 0x00585F40
		public override int AnLowNegSupport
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
				return 4;
			}
		}

		// Token: 0x170009BF RID: 2495
		// (get) Token: 0x06006CF1 RID: 27889 RVA: 0x00586F7C File Offset: 0x00585F7C
		public override int AnLowPosSupport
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
				return 4;
			}
		}

		// Token: 0x170009C0 RID: 2496
		// (get) Token: 0x06006CF2 RID: 27890 RVA: 0x00586FB8 File Offset: 0x00585FB8
		public override int AnHighNegSupport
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
				return 3;
			}
		}

		// Token: 0x170009C1 RID: 2497
		// (get) Token: 0x06006CF3 RID: 27891 RVA: 0x00586FF4 File Offset: 0x00585FF4
		public override int AnHighPosSupport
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
				return 3;
			}
		}

		// Token: 0x170009C2 RID: 2498
		// (get) Token: 0x06006CF4 RID: 27892 RVA: 0x00587030 File Offset: 0x00586030
		public override int SynLowNegSupport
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
				return 3;
			}
		}

		// Token: 0x170009C3 RID: 2499
		// (get) Token: 0x06006CF5 RID: 27893 RVA: 0x0058706C File Offset: 0x0058606C
		public override int SynLowPosSupport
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
				return 3;
			}
		}

		// Token: 0x170009C4 RID: 2500
		// (get) Token: 0x06006CF6 RID: 27894 RVA: 0x005870A8 File Offset: 0x005860A8
		public override int SynHighNegSupport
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
				return 4;
			}
		}

		// Token: 0x170009C5 RID: 2501
		// (get) Token: 0x06006CF7 RID: 27895 RVA: 0x005870E4 File Offset: 0x005860E4
		public override int SynHighPosSupport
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
				return 4;
			}
		}

		// Token: 0x170009C6 RID: 2502
		// (get) Token: 0x06006CF8 RID: 27896 RVA: 0x00587120 File Offset: 0x00586120
		public override int ImplType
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
				return WaveletFilter_Fields.WT_FILTER_FLOAT_LIFT;
			}
		}

		// Token: 0x170009C7 RID: 2503
		// (get) Token: 0x06006CF9 RID: 27897 RVA: 0x00587160 File Offset: 0x00586160
		public override bool Reversible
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
				return false;
			}
		}

		// Token: 0x06006CFA RID: 27898 RVA: 0x0058719C File Offset: 0x0058619C
		public override void synthetize_lpf(float[] lowSig, int lowOff, int lowLen, int lowStep, float[] highSig, int highOff, int highLen, int highStep, float[] outSig, int outOff, int outStep)
		{
			int num;
			int num2;
			int num3;
			int num4;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_049B:
				outSig[num] = lowSig[num2] / 0.8128931f - 0.88701373f * highSig[num3 - highStep] / 1.2301741f;
				num4 = 18;
				break;
			default:
				if (false)
				{
				}
				switch (0)
				{
				default:
					goto IL_00D2;
				}
				break;
			}
			int num6;
			int num7;
			for (;;)
			{
				IL_002F:
				int num5;
				switch (num4)
				{
				case 0:
					goto IL_035C;
				case 1:
					goto IL_035C;
				case 2:
					return;
				case 3:
					outSig[num] = lowSig[num2] / 0.8128931f - 0.88701373f * highSig[num3] / 1.2301741f;
					num4 = 16;
					continue;
				case 4:
					goto IL_018D;
				case 5:
					num4 = 32;
					continue;
				case 6:
					if (num5 >= num6 - 1)
					{
						num4 = 5;
						continue;
					}
					outSig[num] = lowSig[num2] / 0.8128931f - 0.44350687f * (highSig[num3 - highStep] + highSig[num3]) / 1.2301741f;
					num5 += 2;
					num += num7;
					num2 += lowStep;
					num3 += highStep;
					num4 = 0;
					continue;
				case 7:
					num4 = 34;
					continue;
				case 8:
					goto IL_0220;
				case 9:
					if (num6 > 2)
					{
						num4 = 33;
						continue;
					}
					goto IL_018D;
				case 10:
					if (num5 >= num6 - 1)
					{
						num4 = 12;
						continue;
					}
					outSig[num] -= -1.5861343f * (outSig[num - outStep] + outSig[num + outStep]);
					num5 += 2;
					num += num7;
					num4 = 31;
					continue;
				case 11:
					num4 = 20;
					continue;
				case 12:
					num4 = 26;
					continue;
				case 13:
					goto IL_0484;
				case 14:
					goto IL_0461;
				case 15:
					if (num6 % 2 == 1)
					{
						num4 = 21;
						continue;
					}
					goto IL_018D;
				case 16:
					goto IL_01B0;
				case 17:
					goto IL_01D5;
				case 18:
					goto IL_03CC;
				case 19:
					goto IL_01D5;
				case 20:
					if (num6 > 2)
					{
						num4 = 37;
						continue;
					}
					goto IL_03CC;
				case 21:
					num4 = 9;
					continue;
				case 22:
					if (num6 > 1)
					{
						num4 = 23;
						continue;
					}
					goto IL_0484;
				case 23:
					outSig[num] -= -0.105960235f * outSig[num + outStep];
					num4 = 13;
					continue;
				case 24:
					outSig[num] = highSig[num3] / 1.2301741f - 1.7658222f * outSig[num - outStep];
					num4 = 8;
					continue;
				case 25:
					goto IL_04E8;
				case 26:
					if (num6 % 2 == 0)
					{
						num4 = 30;
						continue;
					}
					return;
				case 27:
					if (num5 >= num6 - 1)
					{
						num4 = 7;
						continue;
					}
					outSig[num] = highSig[num3] / 1.2301741f - 0.8829111f * (outSig[num - outStep] + outSig[num + outStep]);
					num5 += 2;
					num += num7;
					num3 += highStep;
					num2 += lowStep;
					num4 = 28;
					continue;
				case 28:
					goto IL_0461;
				case 29:
					if (num5 >= num6 - 1)
					{
						num4 = 35;
						continue;
					}
					outSig[num] -= -0.052980117f * (outSig[num - outStep] + outSig[num + outStep]);
					num5 += 2;
					num += num7;
					num4 = 17;
					continue;
				case 30:
					outSig[num] -= -3.1722686f * outSig[num - outStep];
					num4 = 2;
					continue;
				case 31:
					goto IL_04E8;
				case 32:
					if (num6 % 2 == 1)
					{
						num4 = 11;
						continue;
					}
					goto IL_03CC;
				case 33:
					outSig[num] -= -0.105960235f * outSig[num - outStep];
					num4 = 4;
					continue;
				case 34:
					if (num6 % 2 == 0)
					{
						num4 = 24;
						continue;
					}
					goto IL_0220;
				case 35:
					num4 = 15;
					continue;
				case 36:
					if (num6 > 1)
					{
						num4 = 3;
						continue;
					}
					outSig[num] = lowSig[num2];
					num4 = 38;
					continue;
				case 37:
					goto IL_0266;
				case 38:
					goto IL_01B0;
				}
				goto IL_00D2;
				IL_018D:
				num = outOff + outStep;
				num5 = 1;
				num4 = 25;
				continue;
				IL_01B0:
				num2 += lowStep;
				num3 += highStep;
				num += num7;
				num5 = 2;
				num4 = 1;
				continue;
				IL_01D5:
				num4 = 29;
				continue;
				IL_0220:
				num = outOff;
				num4 = 22;
				continue;
				IL_035C:
				num4 = 6;
				continue;
				IL_03CC:
				num2 = lowOff;
				num3 = highOff;
				num = outOff + outStep;
				num5 = 1;
				num4 = 14;
				continue;
				IL_0461:
				num4 = 27;
				continue;
				IL_0484:
				num += num7;
				num5 = 2;
				num4 = 19;
				continue;
				IL_04E8:
				num4 = 10;
			}
			IL_0266:
			goto IL_049B;
			IL_00D2:
			if (true)
			{
			}
			num6 = lowLen + highLen;
			num7 = 2 * outStep;
			num2 = lowOff;
			num3 = highOff;
			num = outOff;
			num4 = 36;
			goto IL_002F;
		}

		// Token: 0x06006CFB RID: 27899 RVA: 0x00587728 File Offset: 0x00586728
		public override void synthetize_hpf(float[] lowSig, int lowOff, int lowLen, int lowStep, float[] highSig, int highOff, int highLen, int highStep, float[] outSig, int outOff, int outStep)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int num = lowLen + highLen;
					int num2 = 2 * outStep;
					int num3 = lowOff;
					int num4 = highOff;
					int num5 = 15;
					for (;;)
					{
						int num6;
						int num7;
						switch (num5)
						{
						case 0:
							return;
						case 1:
							num5 = 18;
							continue;
						case 2:
							goto IL_03F3;
						case 3:
							if (num % 2 == 0)
							{
								num5 = 27;
								continue;
							}
							goto IL_0508;
						case 4:
							highSig[num4] /= 1.2301741f;
							num5 = 6;
							continue;
						case 5:
							goto IL_0654;
						case 6:
							goto IL_0387;
						case 7:
							outSig[num6] -= -3.1722686f * outSig[num6 - outStep];
							num5 = 0;
							continue;
						case 8:
							if (num7 >= num - 1)
							{
								num5 = 41;
								continue;
							}
							outSig[num6] -= -0.052980117f * (outSig[num6 - outStep] + outSig[num6 + outStep]);
							num6 += num2;
							num7 += 2;
							num5 = 46;
							continue;
						case 9:
							goto IL_0480;
						case 10:
							goto IL_0508;
						case 11:
							if (num > 1)
							{
								num5 = 30;
								continue;
							}
							goto IL_0508;
						case 12:
							num5 = 50;
							continue;
						case 13:
							goto IL_0289;
						case 14:
							num5 = 51;
							continue;
						case 15:
							if (num != 1)
							{
								num5 = 19;
								continue;
							}
							highSig[highOff] /= 2f;
							num5 = 35;
							continue;
						case 16:
							goto IL_03F3;
						case 17:
							if (num > 1)
							{
								num5 = 48;
								continue;
							}
							outSig[num6] = highSig[num4];
							num5 = 47;
							continue;
						case 18:
							if (num > 1)
							{
								num5 = 21;
								continue;
							}
							goto IL_04E1;
						case 19:
						{
							int num8 = num >> 1;
							num7 = 0;
							num5 = 34;
							continue;
						}
						case 20:
							if (num > 1)
							{
								num5 = 7;
								continue;
							}
							return;
						case 21:
							outSig[num6] -= -0.105960235f * outSig[num6 - outStep];
							num5 = 52;
							continue;
						case 22:
							goto IL_04BB;
						case 23:
							goto IL_0462;
						case 24:
							if (num7 < num - 1)
							{
								outSig[num6] = lowSig[num3] - 0.44350687f * (highSig[num4] + highSig[num4 + highStep]);
								num6 += num2;
								num3 += lowStep;
								num4 += highStep;
								num7 += 2;
								num5 = 13;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_04BB;
							default:
								if (false)
								{
								}
								num5 = 37;
								continue;
							}
							break;
						case 25:
							goto IL_067A;
						case 26:
							if (num % 2 == 1)
							{
								num5 = 14;
								continue;
							}
							goto IL_0480;
						case 27:
							num5 = 11;
							continue;
						case 28:
							goto IL_0654;
						case 29:
							if (num % 2 == 1)
							{
								num5 = 4;
								continue;
							}
							goto IL_0387;
						case 30:
							outSig[num6] = lowSig[num3] - 0.88701373f * highSig[num4];
							num5 = 10;
							continue;
						case 31:
						{
							int num8;
							if (num7 >= num8)
							{
								num5 = 22;
								continue;
							}
							lowSig[num3] /= 0.8128931f;
							highSig[num4] /= 1.2301741f;
							num3 += lowStep;
							num4 += highStep;
							num7++;
							num5 = 39;
							continue;
						}
						case 32:
							if (num > 1)
							{
								num5 = 40;
								continue;
							}
							goto IL_067A;
						case 33:
							outSig[num6] = highSig[num4] - 1.7658222f * outSig[num6 - outStep];
							num5 = 9;
							continue;
						case 34:
							goto IL_06D6;
						case 35:
							goto IL_0387;
						case 36:
							goto IL_0289;
						case 37:
							num5 = 3;
							continue;
						case 38:
							num5 = 20;
							continue;
						case 39:
							goto IL_06D6;
						case 40:
							outSig[num6] -= -3.1722686f * outSig[num6 + outStep];
							num5 = 25;
							continue;
						case 41:
							num5 = 49;
							continue;
						case 42:
							if (num7 >= num - 1)
							{
								num5 = 45;
								continue;
							}
							outSig[num6] = highSig[num4] - 0.8829111f * (outSig[num6 - outStep] + outSig[num6 + outStep]);
							num6 += num2;
							num4 += highStep;
							num7 += 2;
							num5 = 5;
							continue;
						case 43:
							if (num7 >= num - 1)
							{
								num5 = 12;
								continue;
							}
							if (true)
							{
							}
							outSig[num6] -= -1.5861343f * (outSig[num6 - outStep] + outSig[num6 + outStep]);
							num6 += num2;
							num7 += 2;
							num5 = 2;
							continue;
						case 44:
							goto IL_020D;
						case 45:
							num5 = 26;
							continue;
						case 46:
							goto IL_020D;
						case 47:
							goto IL_0462;
						case 48:
							outSig[num6] = highSig[num4] - 1.7658222f * outSig[num6 + outStep];
							num5 = 23;
							continue;
						case 49:
							if (num % 2 == 0)
							{
								num5 = 1;
								continue;
							}
							goto IL_04E1;
						case 50:
							if (num % 2 == 1)
							{
								num5 = 38;
								continue;
							}
							return;
						case 51:
							if (num > 1)
							{
								num5 = 33;
								continue;
							}
							goto IL_0480;
						case 52:
							goto IL_04E1;
						}
						break;
						IL_020D:
						num5 = 8;
						continue;
						IL_0289:
						num5 = 24;
						continue;
						IL_0387:
						num3 = lowOff;
						num4 = highOff;
						num6 = outOff + outStep;
						num7 = 1;
						num5 = 36;
						continue;
						IL_03F3:
						num5 = 43;
						continue;
						IL_0462:
						num6 += num2;
						num4 += highStep;
						num7 = 2;
						num5 = 28;
						continue;
						IL_0480:
						num6 = outOff + outStep;
						num7 = 1;
						num5 = 44;
						continue;
						IL_04BB:
						num5 = 29;
						continue;
						IL_04E1:
						num6 = outOff;
						num5 = 32;
						continue;
						IL_0508:
						num4 = highOff;
						num6 = outOff;
						num5 = 17;
						continue;
						IL_0654:
						num5 = 42;
						continue;
						IL_067A:
						num6 += num2;
						num7 = 2;
						num5 = 16;
						continue;
						IL_06D6:
						num5 = 31;
					}
				}
				return;
			}
		}

		// Token: 0x06006CFC RID: 27900 RVA: 0x00587E30 File Offset: 0x00586E30
		public override bool isSameAsFullWT(int tailOvrlp, int headOvrlp, int inLen)
		{
			int num = 6;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return true;
				case 1:
					if (headOvrlp >= 2)
					{
						num = 3;
						continue;
					}
					return false;
				case 2:
					num = 7;
					continue;
				case 3:
					return true;
				case 4:
					goto IL_006A;
				case 5:
					num = 1;
					continue;
				case 7:
					if (tailOvrlp >= 2)
					{
						num = 4;
						continue;
					}
					return false;
				case 8:
					if (true)
					{
					}
					if (tailOvrlp >= 2)
					{
						num = 5;
						continue;
					}
					return false;
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006A;
					default:
						if (false)
						{
						}
						if (headOvrlp >= 1)
						{
							num = 0;
							continue;
						}
						return false;
					}
					break;
				}
				if (inLen % 2 == 0)
				{
					num = 2;
					continue;
				}
				num = 8;
				continue;
				IL_006A:
				num = 9;
			}
			return false;
		}

		// Token: 0x06006CFD RID: 27901 RVA: 0x00587F24 File Offset: 0x00586F24
		public override string ToString()
		{
			int num = 17;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return PdfNamedAction.b("\uf88eꢐ\ueb92ꊔ랖놘\uf79a\uf49c咽햠쪢쮤삦肨", num);
		}

		// Token: 0x04005798 RID: 22424
		public const float ALPHA = -1.5861343f;

		// Token: 0x04005799 RID: 22425
		private long[] \u2609\u009D\u0098\u0089;

		// Token: 0x0400579A RID: 22426
		private long \u25D8\u0087\u00A1\u008B;

		// Token: 0x0400579B RID: 22427
		private float \u2609\u0080\u00AF\u00A3;

		// Token: 0x0400579C RID: 22428
		public const float BETA = -0.052980117f;

		// Token: 0x0400579D RID: 22429
		public const float GAMMA = 0.8829111f;

		// Token: 0x0400579E RID: 22430
		public const float DELTA = 0.44350687f;

		// Token: 0x0400579F RID: 22431
		public const float KL = 0.8128931f;

		// Token: 0x040057A0 RID: 22432
		private float \u2609\u0084\u009D\u00B0;

		// Token: 0x040057A1 RID: 22433
		public const float KH = 1.2301741f;
	}
}
