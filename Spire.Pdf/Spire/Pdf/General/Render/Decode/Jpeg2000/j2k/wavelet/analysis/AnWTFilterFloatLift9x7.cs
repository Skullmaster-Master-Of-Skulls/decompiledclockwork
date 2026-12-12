using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.analysis
{
	// Token: 0x02000D0D RID: 3341
	public class AnWTFilterFloatLift9x7 : AnWTFilterFloat
	{
		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x06006504 RID: 25860 RVA: 0x005063C8 File Offset: 0x005053C8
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

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x06006505 RID: 25861 RVA: 0x00506404 File Offset: 0x00505404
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

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x06006506 RID: 25862 RVA: 0x00506440 File Offset: 0x00505440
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

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x06006507 RID: 25863 RVA: 0x0050647C File Offset: 0x0050547C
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

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x06006508 RID: 25864 RVA: 0x005064B8 File Offset: 0x005054B8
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

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x06006509 RID: 25865 RVA: 0x005064F4 File Offset: 0x005054F4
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

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x0600650A RID: 25866 RVA: 0x00506530 File Offset: 0x00505530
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

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x0600650B RID: 25867 RVA: 0x0050656C File Offset: 0x0050556C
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

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x0600650C RID: 25868 RVA: 0x005065A8 File Offset: 0x005055A8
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

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x0600650D RID: 25869 RVA: 0x005065E8 File Offset: 0x005055E8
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

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x0600650E RID: 25870 RVA: 0x00506624 File Offset: 0x00505624
		public override int FilterType
		{
			get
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
				return 0;
			}
		}

		// Token: 0x0600650F RID: 25871 RVA: 0x00506660 File Offset: 0x00505660
		public override void analyze_lpf(float[] inSig, int inOff, int inLen, int inStep, float[] lowSig, int lowOff, int lowStep, float[] highSig, int highOff, int highStep)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int num = 2 * inStep;
					int num2 = inOff + inStep;
					int num3 = lowOff;
					int num4 = highOff;
					int num5 = 1;
					int num6 = inLen - 1;
					int num7 = 31;
					for (;;)
					{
						switch (num7)
						{
						case 0:
							goto IL_0389;
						case 1:
							goto IL_0249;
						case 2:
							goto IL_05F1;
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_05F1;
							default:
								if (false)
								{
								}
								num7 = 29;
								continue;
							}
							break;
						case 4:
							goto IL_035E;
						case 5:
							if (inLen % 2 == 0)
							{
								num7 = 19;
								continue;
							}
							goto IL_0657;
						case 6:
							if (true)
							{
							}
							lowSig[num3] *= 0.8128931f;
							num7 = 7;
							continue;
						case 7:
							return;
						case 8:
							goto IL_0249;
						case 9:
							if (inLen > 1)
							{
								num7 = 42;
								continue;
							}
							goto IL_05CC;
						case 10:
							goto IL_0103;
						case 11:
							num7 = 27;
							continue;
						case 12:
							if (inLen % 2 == 1)
							{
								num7 = 32;
								continue;
							}
							return;
						case 13:
							if (num5 >= inLen >> 1)
							{
								num7 = 30;
								continue;
							}
							lowSig[num3] *= 0.8128931f;
							highSig[num4] *= 1.2301741f;
							num3 += lowStep;
							num4 += highStep;
							num5++;
							num7 = 18;
							continue;
						case 14:
							goto IL_0103;
						case 15:
							if (inLen > 2)
							{
								num7 = 20;
								continue;
							}
							goto IL_0171;
						case 16:
							if (inLen % 2 == 0)
							{
								num7 = 45;
								continue;
							}
							goto IL_035E;
						case 17:
							if (num5 >= num6)
							{
								num7 = 44;
								continue;
							}
							lowSig[num3] = inSig[num2] + -0.052980117f * (highSig[num4 - highStep] + highSig[num4]);
							num2 += num;
							num3 += lowStep;
							num4 += highStep;
							num5 += 2;
							num7 = 28;
							continue;
						case 18:
							goto IL_0272;
						case 19:
							highSig[num4] += 1.7658222f * lowSig[num3];
							num7 = 46;
							continue;
						case 20:
							lowSig[num3] += 0.88701373f * highSig[num4 - highStep];
							num7 = 24;
							continue;
						case 21:
							num7 = 16;
							continue;
						case 22:
							num7 = 5;
							continue;
						case 23:
							goto IL_0272;
						case 24:
							goto IL_0171;
						case 25:
							if (num5 >= num6)
							{
								num7 = 22;
								continue;
							}
							highSig[num4] += 0.8829111f * (lowSig[num3] + lowSig[num3 + lowStep]);
							num3 += lowStep;
							num4 += highStep;
							num5 += 2;
							num7 = 38;
							continue;
						case 26:
							goto IL_0428;
						case 27:
							if (inLen > 2)
							{
								num7 = 40;
								continue;
							}
							goto IL_0428;
						case 28:
							goto IL_0389;
						case 29:
							if (inLen % 2 == 1)
							{
								num7 = 34;
								continue;
							}
							goto IL_0171;
						case 30:
							num7 = 12;
							continue;
						case 31:
							goto IL_05F1;
						case 32:
							num7 = 35;
							continue;
						case 33:
							goto IL_05A8;
						case 34:
							num7 = 15;
							continue;
						case 35:
							if (inLen != 1)
							{
								num7 = 6;
								continue;
							}
							return;
						case 36:
							if (num5 >= num6)
							{
								num7 = 3;
								continue;
							}
							lowSig[num3] += 0.44350687f * (highSig[num4 - highStep] + highSig[num4]);
							num3 += lowStep;
							num4 += highStep;
							num5 += 2;
							num7 = 14;
							continue;
						case 37:
							goto IL_05CC;
						case 38:
							goto IL_05A8;
						case 39:
							lowSig[num3] = inSig[num2] + -0.105960235f * highSig[num4];
							num7 = 8;
							continue;
						case 40:
							lowSig[num3] = inSig[num2] + -0.105960235f * highSig[num4 - highStep];
							num7 = 26;
							continue;
						case 41:
							if (num5 >= num6)
							{
								num7 = 21;
								continue;
							}
							highSig[num4] = inSig[num2] + -1.5861343f * (inSig[num2 - inStep] + inSig[num2 + inStep]);
							num2 += num;
							num4 += highStep;
							num5 += 2;
							num7 = 2;
							continue;
						case 42:
							lowSig[num3] += 0.88701373f * highSig[num4];
							num7 = 37;
							continue;
						case 43:
							if (inLen > 1)
							{
								num7 = 39;
								continue;
							}
							lowSig[num3] = inSig[num2];
							num7 = 1;
							continue;
						case 44:
							num7 = 47;
							continue;
						case 45:
							highSig[num4] = inSig[num2] + -3.1722686f * inSig[num2 - inStep];
							num7 = 4;
							continue;
						case 46:
							goto IL_0657;
						case 47:
							if (inLen % 2 == 1)
							{
								num7 = 11;
								continue;
							}
							goto IL_0428;
						}
						break;
						IL_0103:
						num7 = 36;
						continue;
						IL_0171:
						num3 = lowOff;
						num4 = highOff;
						num5 = 0;
						num7 = 23;
						continue;
						IL_0249:
						num2 += num;
						num3 += lowStep;
						num4 += highStep;
						num5 = 2;
						num6 = inLen - 1;
						num7 = 0;
						continue;
						IL_0272:
						num7 = 13;
						continue;
						IL_035E:
						num2 = inOff;
						num3 = lowOff;
						num4 = highOff;
						num7 = 43;
						continue;
						IL_0389:
						num7 = 17;
						continue;
						IL_0428:
						num3 = lowOff;
						num4 = highOff;
						num5 = 1;
						num6 = inLen - 1;
						num7 = 33;
						continue;
						IL_05A8:
						num7 = 25;
						continue;
						IL_05CC:
						num3 += lowStep;
						num4 += highStep;
						num5 = 2;
						num6 = inLen - 1;
						num7 = 10;
						continue;
						IL_05F1:
						num7 = 41;
						continue;
						IL_0657:
						num3 = lowOff;
						num4 = highOff;
						num7 = 9;
					}
				}
				return;
			}
		}

		// Token: 0x06006510 RID: 25872 RVA: 0x00506D14 File Offset: 0x00505D14
		public override void analyze_hpf(float[] inSig, int inOff, int inLen, int inStep, float[] lowSig, int lowOff, int lowStep, float[] highSig, int highOff, int highStep)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int num = 2 * inStep;
					int num2 = inOff;
					int num3 = lowOff;
					int num4 = highOff;
					int num5 = 49;
					for (;;)
					{
						int num6;
						switch (num5)
						{
						case 0:
							num5 = 29;
							continue;
						case 1:
							num5 = 3;
							continue;
						case 2:
							highSig[num4] = inSig[num2] + -3.1722686f * inSig[num2 + inStep];
							num5 = 48;
							continue;
						case 3:
							if (inLen > 1)
							{
								num5 = 46;
								continue;
							}
							goto IL_01AF;
						case 4:
							if (inLen % 2 == 0)
							{
								num5 = 44;
								continue;
							}
							goto IL_03FC;
						case 5:
							if (inLen % 2 == 0)
							{
								num5 = 32;
								continue;
							}
							goto IL_01AF;
						case 6:
							if (inLen > 1)
							{
								num5 = 33;
								continue;
							}
							goto IL_01EF;
						case 7:
							if (inLen % 2 == 1)
							{
								num5 = 0;
								continue;
							}
							return;
						case 8:
							num5 = 4;
							continue;
						case 9:
							goto IL_0577;
						case 10:
							goto IL_01EF;
						case 11:
							if (num6 >= inLen - 1)
							{
								num5 = 25;
								continue;
							}
							highSig[num4] = inSig[num2] + -1.5861343f * (inSig[num2 - inStep] + inSig[num2 + inStep]);
							num2 += num;
							num4 += highStep;
							num6 += 2;
							num5 = 12;
							continue;
						case 12:
							goto IL_01C9;
						case 13:
							num5 = 28;
							continue;
						case 14:
							goto IL_068C;
						case 15:
							num5 = 7;
							continue;
						case 16:
							goto IL_05D7;
						case 17:
							goto IL_0258;
						case 18:
							goto IL_0165;
						case 19:
							goto IL_05D7;
						case 20:
							if (num6 >= inLen - 1)
							{
								num5 = 1;
								continue;
							}
							lowSig[num3] += 0.44350687f * (highSig[num4] + highSig[num4 + highStep]);
							num3 += lowStep;
							num4 += highStep;
							num6 += 2;
							num5 = 19;
							continue;
						case 21:
							return;
						case 22:
							goto IL_038C;
						case 23:
							goto IL_0398;
						case 24:
							highSig[num4] = inSig[num2] + -3.1722686f * inSig[num2 - inStep];
							num5 = 17;
							continue;
						case 25:
							num5 = 51;
							continue;
						case 26:
							num5 = 6;
							continue;
						case 27:
							highSig[num4] += 1.7658222f * lowSig[num3];
							num5 = 10;
							continue;
						case 28:
							if (inLen > 1)
							{
								num5 = 24;
								continue;
							}
							goto IL_0258;
						case 29:
							if (inLen != 1)
							{
								num5 = 47;
								continue;
							}
							return;
						case 30:
							goto IL_03B2;
						case 31:
							goto IL_01C9;
						case 32:
							lowSig[num3] += 0.88701373f * highSig[num4];
							num5 = 34;
							continue;
						case 33:
							if (true)
							{
							}
							num5 = 39;
							continue;
						case 34:
							goto IL_01AF;
						case 35:
							num5 = 45;
							continue;
						case 36:
							goto IL_03FC;
						case 37:
							goto IL_038C;
						case 38:
							goto IL_03B2;
						case 39:
							if (inLen % 2 == 1)
							{
								num5 = 27;
								continue;
							}
							goto IL_01EF;
						case 40:
							if (num6 >= inLen >> 1)
							{
								num5 = 15;
								continue;
							}
							lowSig[num3] *= 0.8128931f;
							highSig[num4] *= 1.2301741f;
							num3 += lowStep;
							num4 += highStep;
							num6++;
							num5 = 38;
							continue;
						case 41:
							highSig[num4] += 1.7658222f * lowSig[num3];
							num5 = 14;
							continue;
						case 42:
							if (num6 >= inLen - 1)
							{
								num5 = 26;
								continue;
							}
							highSig[num4] += 0.8829111f * (lowSig[num3] + lowSig[num3 + lowStep]);
							num3 += lowStep;
							num4 += highStep;
							num6 += 2;
							num5 = 43;
							continue;
						case 43:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0398;
							default:
								if (false)
								{
								}
								goto IL_0165;
							}
							break;
						case 44:
							lowSig[num3] = inSig[num2] + -0.105960235f * highSig[num4];
							num5 = 36;
							continue;
						case 45:
							if (inLen > 1)
							{
								num5 = 8;
								continue;
							}
							goto IL_03FC;
						case 46:
							num5 = 5;
							continue;
						case 47:
							highSig[num4] *= 1.2301741f;
							num5 = 21;
							continue;
						case 48:
							goto IL_0577;
						case 49:
							if (inLen > 1)
							{
								num5 = 2;
								continue;
							}
							highSig[num4] = inSig[num2] * 2f;
							num5 = 9;
							continue;
						case 50:
							if (inLen > 1)
							{
								num5 = 41;
								continue;
							}
							goto IL_068C;
						case 51:
							if (inLen % 2 == 1)
							{
								num5 = 13;
								continue;
							}
							goto IL_0258;
						}
						break;
						IL_0165:
						num5 = 42;
						continue;
						IL_01AF:
						num3 = lowOff;
						num4 = highOff;
						num6 = 0;
						num5 = 30;
						continue;
						IL_01C9:
						num5 = 11;
						continue;
						IL_01EF:
						num3 = lowOff;
						num4 = highOff;
						num6 = 1;
						num5 = 16;
						continue;
						IL_0258:
						num2 = inOff + inStep;
						num3 = lowOff;
						num4 = highOff;
						num6 = 1;
						num5 = 22;
						continue;
						IL_038C:
						num5 = 23;
						continue;
						IL_0398:
						if (num6 >= inLen - 1)
						{
							num5 = 35;
							continue;
						}
						lowSig[num3] = inSig[num2] + -0.052980117f * (highSig[num4] + highSig[num4 + highStep]);
						num2 += num;
						num3 += lowStep;
						num4 += highStep;
						num6 += 2;
						num5 = 37;
						continue;
						IL_03B2:
						num5 = 40;
						continue;
						IL_03FC:
						num3 = lowOff;
						num4 = highOff;
						num5 = 50;
						continue;
						IL_0577:
						num2 += num;
						num4 += highStep;
						num6 = 2;
						num5 = 31;
						continue;
						IL_05D7:
						num5 = 20;
						continue;
						IL_068C:
						num4 += highStep;
						num6 = 2;
						num5 = 18;
					}
				}
				return;
			}
		}

		// Token: 0x06006511 RID: 25873 RVA: 0x005073EC File Offset: 0x005063EC
		public override float[] getLPSynthesisFilter()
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
			return AnWTFilterFloatLift9x7.ᜀ;
		}

		// Token: 0x06006512 RID: 25874 RVA: 0x0050742C File Offset: 0x0050642C
		public override float[] getHPSynthesisFilter()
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
			return AnWTFilterFloatLift9x7.ᜁ;
		}

		// Token: 0x06006513 RID: 25875 RVA: 0x0050746C File Offset: 0x0050646C
		public override bool isSameAsFullWT(int tailOvrlp, int headOvrlp, int inLen)
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C8;
					default:
						if (false)
						{
						}
						num = 7;
						continue;
					}
					break;
				case 1:
					if (tailOvrlp >= 4)
					{
						num = 8;
						continue;
					}
					return false;
				case 2:
					return true;
				case 3:
					if (true)
					{
					}
					break;
				case 4:
					if (tailOvrlp >= 4)
					{
						num = 0;
						continue;
					}
					return false;
				case 5:
					return true;
				case 6:
					num = 4;
					continue;
				case 7:
					if (headOvrlp >= 3)
					{
						num = 2;
						continue;
					}
					return false;
				case 8:
					num = 9;
					continue;
				case 9:
					goto IL_00C8;
				}
				if (inLen % 2 == 0)
				{
					num = 6;
					continue;
				}
				num = 1;
				continue;
				IL_00C8:
				if (headOvrlp < 4)
				{
					return false;
				}
				num = 5;
			}
			return false;
		}

		// Token: 0x06006514 RID: 25876 RVA: 0x00507560 File Offset: 0x00506560
		public override bool Equals(object obj)
		{
			if (obj != this)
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
					if (true)
					{
					}
					return obj is AnWTFilterFloatLift9x7;
				}
			}
			return true;
		}

		// Token: 0x06006515 RID: 25877 RVA: 0x005075AC File Offset: 0x005065AC
		public override string ToString()
		{
			int num = 5;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return PdfNamedAction.b("\uf482버ﾆ뺈", num);
		}

		// Token: 0x06006516 RID: 25878 RVA: 0x00507600 File Offset: 0x00506600
		public override int GetHashCode()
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
			return base.GetHashCode();
		}

		// Token: 0x06006518 RID: 25880 RVA: 0x00507658 File Offset: 0x00506658
		// Note: this type is marked as 'beforefieldinit'.
		static AnWTFilterFloatLift9x7()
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
			AnWTFilterFloatLift9x7.ᜀ = new float[] { -0.091272f, -0.057544f, 0.591272f, 1.115087f, 0.591272f, -0.057544f, -0.091272f };
			AnWTFilterFloatLift9x7.ᜁ = new float[] { 0.026749f, 0.016864f, -0.078223f, -0.266864f, 0.602949f, -0.266864f, -0.078223f, 0.016864f, 0.026749f };
		}

		// Token: 0x04004B4C RID: 19276
		public const float ALPHA = -1.5861343f;

		// Token: 0x04004B4D RID: 19277
		public const float BETA = -0.052980117f;

		// Token: 0x04004B4E RID: 19278
		private string \u25D8\u009D\u0085ª;

		// Token: 0x04004B4F RID: 19279
		public const float GAMMA = 0.8829111f;

		// Token: 0x04004B50 RID: 19280
		public const float DELTA = 0.44350687f;

		// Token: 0x04004B51 RID: 19281
		public const float KL = 0.8128931f;

		// Token: 0x04004B52 RID: 19282
		public const float KH = 1.2301741f;

		// Token: 0x04004B53 RID: 19283
		private bool[] \u25D8\u0082\u008B\u0083;

		// Token: 0x04004B54 RID: 19284
		private long \u2593\u009F\u0092\u00A0;

		// Token: 0x04004B55 RID: 19285
		private static readonly float[] ᜀ;

		// Token: 0x04004B56 RID: 19286
		private long[] \u25D9\u008B\u009B\u00AB;

		// Token: 0x04004B57 RID: 19287
		private float \u25D8\u008F\u00AE\u0095;

		// Token: 0x04004B58 RID: 19288
		private float[] \u25D9\u0084\u009C\u009A;

		// Token: 0x04004B59 RID: 19289
		private static readonly float[] ᜁ;
	}
}
