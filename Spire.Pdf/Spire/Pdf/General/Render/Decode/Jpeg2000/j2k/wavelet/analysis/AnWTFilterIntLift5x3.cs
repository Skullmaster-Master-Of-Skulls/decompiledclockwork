using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.analysis
{
	// Token: 0x02000D15 RID: 3349
	public class AnWTFilterIntLift5x3 : AnWTFilterInt
	{
		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x06006554 RID: 25940 RVA: 0x0050A31C File Offset: 0x0050931C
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

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x06006555 RID: 25941 RVA: 0x0050A358 File Offset: 0x00509358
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

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x06006556 RID: 25942 RVA: 0x0050A394 File Offset: 0x00509394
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

		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x06006557 RID: 25943 RVA: 0x0050A3D0 File Offset: 0x005093D0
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

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x06006558 RID: 25944 RVA: 0x0050A40C File Offset: 0x0050940C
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

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x06006559 RID: 25945 RVA: 0x0050A448 File Offset: 0x00509448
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

		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x0600655A RID: 25946 RVA: 0x0050A484 File Offset: 0x00509484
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

		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x0600655B RID: 25947 RVA: 0x0050A4C0 File Offset: 0x005094C0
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

		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x0600655C RID: 25948 RVA: 0x0050A4FC File Offset: 0x005094FC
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

		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x0600655D RID: 25949 RVA: 0x0050A53C File Offset: 0x0050953C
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

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x0600655E RID: 25950 RVA: 0x0050A578 File Offset: 0x00509578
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
				return 1;
			}
		}

		// Token: 0x0600655F RID: 25951 RVA: 0x0050A5B4 File Offset: 0x005095B4
		public override void analyze_lpf(int[] inSig, int inOff, int inLen, int inStep, int[] lowSig, int lowOff, int lowStep, int[] highSig, int highOff, int highStep)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int num = 2 * inStep;
					int num2 = inOff + inStep;
					int num3 = highOff;
					int num4 = 1;
					int num5 = 3;
					for (;;)
					{
						int num6;
						switch (num5)
						{
						case 0:
							goto IL_0200;
						case 1:
							num5 = 5;
							continue;
						case 2:
							highSig[num3] = inSig[num2] - (2 * inSig[num2 - inStep] >> 1);
							num5 = 17;
							continue;
						case 3:
							goto IL_010E;
						case 4:
							if (true)
							{
							}
							if (inLen > 2)
							{
								num5 = 8;
								continue;
							}
							return;
						case 5:
							if (inLen % 2 == 0)
							{
								num5 = 2;
								continue;
							}
							goto IL_0281;
						case 6:
							goto IL_0200;
						case 7:
							if (num4 >= inLen - 1)
							{
								num5 = 1;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_015F;
							}
							if (false)
							{
							}
							highSig[num3] = inSig[num2] - (inSig[num2 - inStep] + inSig[num2 + inStep] >> 1);
							num2 += num;
							num3 += highStep;
							num4 += 2;
							num5 = 15;
							continue;
						case 8:
							lowSig[num6] = inSig[num2] + (2 * highSig[num3 - highStep] + 2 >> 2);
							num5 = 12;
							continue;
						case 9:
							goto IL_0085;
						case 10:
							num5 = 4;
							continue;
						case 11:
							if (num4 >= inLen - 1)
							{
								num5 = 18;
								continue;
							}
							lowSig[num6] = inSig[num2] + (highSig[num3 - highStep] + highSig[num3] + 2 >> 2);
							num2 += num;
							num6 += lowStep;
							num3 += highStep;
							num4 += 2;
							goto IL_015F;
						case 12:
							return;
						case 13:
							lowSig[num6] = inSig[num2] + (highSig[num3] + 1 >> 1);
							num5 = 0;
							continue;
						case 14:
							if (inLen % 2 == 1)
							{
								num5 = 10;
								continue;
							}
							return;
						case 15:
							goto IL_010E;
						case 16:
							goto IL_0085;
						case 17:
							goto IL_0281;
						case 18:
							num5 = 14;
							continue;
						case 19:
							if (inLen > 1)
							{
								num5 = 13;
								continue;
							}
							lowSig[num6] = inSig[num2];
							num5 = 6;
							continue;
						}
						break;
						IL_0085:
						num5 = 11;
						continue;
						IL_010E:
						num5 = 7;
						continue;
						IL_015F:
						num5 = 16;
						continue;
						IL_0200:
						num2 += num;
						num6 += lowStep;
						num3 += highStep;
						num4 = 2;
						num5 = 9;
						continue;
						IL_0281:
						num2 = inOff;
						num6 = lowOff;
						num3 = highOff;
						num5 = 19;
					}
				}
				return;
			}
		}

		// Token: 0x06006560 RID: 25952 RVA: 0x0050A870 File Offset: 0x00509870
		public override void analyze_hpf(int[] inSig, int inOff, int inLen, int inStep, int[] lowSig, int lowOff, int lowStep, int[] highSig, int highOff, int highStep)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int num = 2 * inStep;
					int num2 = inOff;
					int num3 = highOff;
					int num4 = 6;
					for (;;)
					{
						int num5;
						int num6;
						switch (num4)
						{
						case 0:
							goto IL_00FF;
						case 1:
							if (inLen > 1)
							{
								num4 = 20;
								continue;
							}
							return;
						case 2:
							num4 = 1;
							continue;
						case 3:
							if (num5 >= inLen - 1)
							{
								num4 = 7;
								continue;
							}
							highSig[num3] = inSig[num2] - (inSig[num2 - inStep] + inSig[num2 + inStep] >> 1);
							num2 += num;
							num3 += highStep;
							num5 += 2;
							num4 = 4;
							continue;
						case 4:
							goto IL_02B1;
						case 5:
							return;
						case 6:
							if (inLen > 1)
							{
								num4 = 19;
								continue;
							}
							highSig[num3] = inSig[num2] << 1;
							num4 = 16;
							continue;
						case 7:
							goto IL_01BF;
						case 8:
							num4 = 22;
							continue;
						case 9:
							num5 = 2;
							num4 = 13;
							continue;
						case 10:
							goto IL_0236;
						case 11:
							if (num5 >= inLen - 1)
							{
								num4 = 2;
								continue;
							}
							lowSig[num6] = inSig[num2] + (highSig[num3] + highSig[num3 + highStep] + 2 >> 2);
							num2 += num;
							num6 += lowStep;
							num3 += highStep;
							num5 += 2;
							num4 = 12;
							continue;
						case 12:
							goto IL_0236;
						case 13:
							goto IL_02B1;
						case 14:
							highSig[num3] = inSig[num2] - inSig[num2 - inStep];
							num4 = 23;
							continue;
						case 15:
							if (inLen % 2 == 0)
							{
								num4 = 18;
								continue;
							}
							return;
						case 16:
							goto IL_00FF;
						case 17:
							if (inLen > 3)
							{
								if (true)
								{
								}
								num4 = 9;
								continue;
							}
							goto IL_01BF;
						case 18:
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
							lowSig[num6] = inSig[num2] + (2 * highSig[num3] + 2 >> 2);
							num4 = 5;
							continue;
						case 19:
							highSig[num3] = inSig[num2] - inSig[num2 + inStep];
							num4 = 0;
							continue;
						case 20:
							num4 = 15;
							continue;
						case 21:
							if (inLen % 2 == 1)
							{
								num4 = 8;
								continue;
							}
							goto IL_017C;
						case 22:
							if (inLen > 1)
							{
								num4 = 14;
								continue;
							}
							goto IL_017C;
						case 23:
							goto IL_017C;
						}
						break;
						IL_00FF:
						num2 += num;
						num3 += highStep;
						num4 = 17;
						continue;
						IL_017C:
						num2 = inOff + inStep;
						num6 = lowOff;
						num3 = highOff;
						num5 = 1;
						num4 = 10;
						continue;
						IL_01BF:
						num4 = 21;
						continue;
						IL_0236:
						num4 = 11;
						continue;
						IL_02B1:
						num4 = 3;
					}
				}
				return;
			}
		}

		// Token: 0x06006561 RID: 25953 RVA: 0x0050AB78 File Offset: 0x00509B78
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
			return AnWTFilterIntLift5x3.ᜀ;
		}

		// Token: 0x06006562 RID: 25954 RVA: 0x0050ABB8 File Offset: 0x00509BB8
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
			return AnWTFilterIntLift5x3.ᜁ;
		}

		// Token: 0x06006563 RID: 25955 RVA: 0x0050ABF8 File Offset: 0x00509BF8
		public override bool isSameAsFullWT(int tailOvrlp, int headOvrlp, int inLen)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return true;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0087;
					default:
						goto IL_00C8;
					}
					break;
				case 2:
					if (true)
					{
					}
					break;
				case 3:
					num = 7;
					continue;
				case 4:
					if (headOvrlp >= 1)
					{
						num = 0;
						continue;
					}
					return false;
				case 5:
					num = 4;
					continue;
				case 6:
					if (tailOvrlp >= 2)
					{
						num = 8;
						continue;
					}
					return false;
				case 7:
					goto IL_0087;
				case 8:
					num = 9;
					continue;
				case 9:
					if (headOvrlp >= 2)
					{
						num = 1;
						continue;
					}
					return false;
				}
				if (inLen % 2 == 0)
				{
					num = 3;
					continue;
				}
				num = 6;
				continue;
				IL_0087:
				if (tailOvrlp < 2)
				{
					break;
				}
				num = 5;
			}
			return false;
			IL_00C8:
			if (false)
			{
			}
			return true;
		}

		// Token: 0x06006564 RID: 25956 RVA: 0x0050ACE4 File Offset: 0x00509CE4
		public override bool Equals(object obj)
		{
			while (obj == this)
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
					return true;
				}
			}
			return obj is AnWTFilterIntLift5x3;
		}

		// Token: 0x06006565 RID: 25957 RVA: 0x0050AD30 File Offset: 0x00509D30
		public override string ToString()
		{
			int num = 14;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return PdfNamedAction.b("ﮋ뮍\ue88fꆑ", num);
		}

		// Token: 0x06006566 RID: 25958 RVA: 0x0050AD84 File Offset: 0x00509D84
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

		// Token: 0x06006568 RID: 25960 RVA: 0x0050ADDC File Offset: 0x00509DDC
		// Note: this type is marked as 'beforefieldinit'.
		static AnWTFilterIntLift5x3()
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
			AnWTFilterIntLift5x3.ᜀ = new float[] { 0.5f, 1f, 0.5f };
			AnWTFilterIntLift5x3.ᜁ = new float[] { -0.125f, -0.25f, 0.75f, -0.25f, -0.125f };
		}

		// Token: 0x04004B72 RID: 19314
		private byte \u2460\u009E\u0094\u009D;

		// Token: 0x04004B73 RID: 19315
		private static readonly float[] ᜀ;

		// Token: 0x04004B74 RID: 19316
		private static readonly float[] ᜁ;
	}
}
