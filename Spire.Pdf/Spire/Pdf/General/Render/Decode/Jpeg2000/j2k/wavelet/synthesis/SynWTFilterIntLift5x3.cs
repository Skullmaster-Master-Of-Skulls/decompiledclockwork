using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.synthesis
{
	// Token: 0x02000E59 RID: 3673
	public class SynWTFilterIntLift5x3 : SynWTFilterInt
	{
		// Token: 0x170009C9 RID: 2505
		// (get) Token: 0x06006D13 RID: 27923 RVA: 0x00589E2C File Offset: 0x00588E2C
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
				return 2;
			}
		}

		// Token: 0x170009CA RID: 2506
		// (get) Token: 0x06006D14 RID: 27924 RVA: 0x00589E68 File Offset: 0x00588E68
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
				return 2;
			}
		}

		// Token: 0x170009CB RID: 2507
		// (get) Token: 0x06006D15 RID: 27925 RVA: 0x00589EA4 File Offset: 0x00588EA4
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
				return 1;
			}
		}

		// Token: 0x170009CC RID: 2508
		// (get) Token: 0x06006D16 RID: 27926 RVA: 0x00589EE0 File Offset: 0x00588EE0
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
				return 1;
			}
		}

		// Token: 0x170009CD RID: 2509
		// (get) Token: 0x06006D17 RID: 27927 RVA: 0x00589F1C File Offset: 0x00588F1C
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
				return 1;
			}
		}

		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x06006D18 RID: 27928 RVA: 0x00589F58 File Offset: 0x00588F58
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
				return 1;
			}
		}

		// Token: 0x170009CF RID: 2511
		// (get) Token: 0x06006D19 RID: 27929 RVA: 0x00589F94 File Offset: 0x00588F94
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
				return 2;
			}
		}

		// Token: 0x170009D0 RID: 2512
		// (get) Token: 0x06006D1A RID: 27930 RVA: 0x00589FD0 File Offset: 0x00588FD0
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
				return 2;
			}
		}

		// Token: 0x170009D1 RID: 2513
		// (get) Token: 0x06006D1B RID: 27931 RVA: 0x0058A00C File Offset: 0x0058900C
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
				return WaveletFilter_Fields.WT_FILTER_INT_LIFT;
			}
		}

		// Token: 0x170009D2 RID: 2514
		// (get) Token: 0x06006D1C RID: 27932 RVA: 0x0058A04C File Offset: 0x0058904C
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
				return true;
			}
		}

		// Token: 0x06006D1D RID: 27933 RVA: 0x0058A088 File Offset: 0x00589088
		public override void synthetize_lpf(int[] lowSig, int lowOff, int lowLen, int lowStep, int[] highSig, int highOff, int highLen, int highStep, int[] outSig, int outOff, int outStep)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					if (true)
					{
					}
					int num = lowLen + highLen;
					int num2 = 2 * outStep;
					int num3 = lowOff;
					int num4 = highOff;
					int num5 = outOff;
					int num6 = 4;
					for (;;)
					{
						int num7;
						switch (num6)
						{
						case 0:
							goto IL_0112;
						case 1:
							goto IL_0112;
						case 2:
							goto IL_01D3;
						case 3:
							return;
						case 4:
							if (num > 1)
							{
								num6 = 5;
								continue;
							}
							outSig[num5] = lowSig[num3];
							num6 = 1;
							continue;
						case 5:
							outSig[num5] = lowSig[num3] - (highSig[num4] + 1 >> 1);
							num6 = 0;
							continue;
						case 6:
							goto IL_0258;
						case 7:
							if (num > 2)
							{
								num6 = 2;
								continue;
							}
							goto IL_023B;
						case 8:
							goto IL_0172;
						case 9:
							num6 = 11;
							continue;
						case 10:
							num6 = 7;
							continue;
						case 11:
							if (num % 2 == 0)
							{
								num6 = 17;
								continue;
							}
							return;
						case 12:
							if (num7 >= num - 1)
							{
								num6 = 15;
								continue;
							}
							outSig[num5] = lowSig[num3] - (highSig[num4 - highStep] + highSig[num4] + 2 >> 2);
							num3 += lowStep;
							num4 += highStep;
							num5 += num2;
							num7 += 2;
							num6 = 19;
							continue;
						case 13:
							if (num7 >= num - 1)
							{
								num6 = 9;
								continue;
							}
							outSig[num5] = highSig[num4] + (outSig[num5 - outStep] + outSig[num5 + outStep] >> 1);
							num4 += highStep;
							num5 += num2;
							num7 += 2;
							num6 = 20;
							continue;
						case 14:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01D3;
							default:
								if (false)
								{
								}
								if (num % 2 == 1)
								{
									num6 = 10;
									continue;
								}
								goto IL_023B;
							}
							break;
						case 15:
							num6 = 14;
							continue;
						case 16:
							outSig[num5] = highSig[num4] + outSig[num5 - outStep];
							num6 = 3;
							continue;
						case 17:
							num6 = 18;
							continue;
						case 18:
							if (num > 1)
							{
								num6 = 16;
								continue;
							}
							return;
						case 19:
							goto IL_0258;
						case 20:
							goto IL_0172;
						case 21:
							goto IL_023B;
						}
						break;
						IL_0112:
						num3 += lowStep;
						num4 += highStep;
						num5 += num2;
						num7 = 2;
						num6 = 6;
						continue;
						IL_0172:
						num6 = 13;
						continue;
						IL_01D3:
						outSig[num5] = lowSig[num3] - (2 * highSig[num4 - highStep] + 2 >> 2);
						num6 = 21;
						continue;
						IL_023B:
						num4 = highOff;
						num5 = outOff + outStep;
						num7 = 1;
						num6 = 8;
						continue;
						IL_0258:
						num6 = 12;
					}
				}
				return;
			}
		}

		// Token: 0x06006D1E RID: 27934 RVA: 0x0058A380 File Offset: 0x00589380
		public override void synthetize_hpf(int[] lowSig, int lowOff, int lowLen, int lowStep, int[] highSig, int highOff, int highLen, int highStep, int[] outSig, int outOff, int outStep)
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
					int num5 = outOff + outStep;
					int num6 = 1;
					int num7 = 0;
					for (;;)
					{
						switch (num7)
						{
						case 0:
							goto IL_0142;
						case 1:
							goto IL_020F;
						case 2:
							if (num > 1)
							{
								num7 = 18;
								continue;
							}
							goto IL_0291;
						case 3:
							num7 = 10;
							continue;
						case 4:
							if (num % 2 == 0)
							{
								num7 = 5;
								continue;
							}
							goto IL_0291;
						case 5:
							outSig[num5] = lowSig[num3] - (2 * highSig[num4] + 2 >> 2);
							num7 = 16;
							continue;
						case 6:
							goto IL_0142;
						case 7:
							if (true)
							{
							}
							num7 = 11;
							continue;
						case 8:
							if (num6 >= num - 1)
							{
								num7 = 3;
								continue;
							}
							outSig[num5] = highSig[num4] + (outSig[num5 - outStep] + outSig[num5 + outStep] >> 1);
							num4 += highStep;
							num5 += num2;
							num6 += 2;
							num7 = 19;
							continue;
						case 9:
							goto IL_0165;
						case 10:
							if (num % 2 == 1)
							{
								num7 = 7;
								continue;
							}
							return;
						case 11:
							if (num > 1)
							{
								num7 = 14;
								continue;
							}
							return;
						case 12:
							return;
						case 13:
							goto IL_020F;
						case 14:
							outSig[num5] = highSig[num4] + outSig[num5 - outStep];
							num7 = 12;
							continue;
						case 15:
							num7 = 2;
							continue;
						case 16:
							goto IL_0291;
						case 17:
							outSig[num5] = highSig[num4] + outSig[num5 + outStep];
							num7 = 13;
							continue;
						case 18:
							goto IL_01C9;
						case 19:
							goto IL_0165;
						case 20:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01C9;
							default:
								if (false)
								{
								}
								if (num > 1)
								{
									num7 = 17;
									continue;
								}
								outSig[num5] = highSig[num4] >> 1;
								num7 = 1;
								continue;
							}
							break;
						case 21:
							if (num6 >= num - 1)
							{
								num7 = 15;
								continue;
							}
							outSig[num5] = lowSig[num3] - (highSig[num4] + highSig[num4 + highStep] + 2 >> 2);
							num3 += lowStep;
							num4 += highStep;
							num5 += num2;
							num6 += 2;
							num7 = 6;
							continue;
						}
						break;
						IL_0142:
						num7 = 21;
						continue;
						IL_0165:
						num7 = 8;
						continue;
						IL_01C9:
						num7 = 4;
						continue;
						IL_020F:
						num4 += highStep;
						num5 += num2;
						num6 = 2;
						num7 = 9;
						continue;
						IL_0291:
						num4 = highOff;
						num5 = outOff;
						num7 = 20;
					}
				}
				return;
			}
		}

		// Token: 0x06006D1F RID: 27935 RVA: 0x0058A670 File Offset: 0x00589670
		public override bool isSameAsFullWT(int tailOvrlp, int headOvrlp, int inLen)
		{
			int num = 7;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return true;
				case 1:
					if (true)
					{
					}
					if (tailOvrlp >= 2)
					{
						num = 5;
						continue;
					}
					return false;
				case 2:
					num = 4;
					continue;
				case 3:
					goto IL_00C5;
				case 4:
					if (tailOvrlp >= 2)
					{
						num = 3;
						continue;
					}
					return false;
				case 5:
					num = 9;
					continue;
				case 6:
					return true;
				case 8:
					if (headOvrlp < 1)
					{
						return false;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C5;
					default:
						if (false)
						{
						}
						num = 6;
						continue;
					}
					break;
				case 9:
					if (headOvrlp >= 2)
					{
						num = 0;
						continue;
					}
					return false;
				}
				if (inLen % 2 == 0)
				{
					num = 2;
					continue;
				}
				num = 1;
				continue;
				IL_00C5:
				num = 8;
			}
			return false;
		}

		// Token: 0x06006D20 RID: 27936 RVA: 0x0058A764 File Offset: 0x00589764
		public override string ToString()
		{
			int num = 11;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return PdfNamedAction.b("ﺈ뺊\uf58c벎놐뮒璉ﺖﾘ\uef9a\uf49c\uf19e욠誢", num);
		}
	}
}
