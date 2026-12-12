using System;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.analysis
{
	// Token: 0x02000D13 RID: 3347
	public abstract class AnWTFilterInt : AnWTFilter
	{
		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x06006548 RID: 25928 RVA: 0x0050A0A0 File Offset: 0x005090A0
		public override int DataType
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

		// Token: 0x06006549 RID: 25929
		public abstract void analyze_lpf(int[] inSig, int inOff, int inLen, int inStep, int[] lowSig, int lowOff, int lowStep, int[] highSig, int highOff, int highStep);

		// Token: 0x0600654A RID: 25930 RVA: 0x0050A0DC File Offset: 0x005090DC
		public override void analyze_lpf(object inSig, int inOff, int inLen, int inStep, object lowSig, int lowOff, int lowStep, object highSig, int highOff, int highStep)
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
			this.analyze_lpf((int[])inSig, inOff, inLen, inStep, (int[])lowSig, lowOff, lowStep, (int[])highSig, highOff, highStep);
		}

		// Token: 0x0600654B RID: 25931
		public abstract void analyze_hpf(int[] inSig, int inOff, int inLen, int inStep, int[] lowSig, int lowOff, int lowStep, int[] highSig, int highOff, int highStep);

		// Token: 0x0600654C RID: 25932 RVA: 0x0050A140 File Offset: 0x00509140
		public override void analyze_hpf(object inSig, int inOff, int inLen, int inStep, object lowSig, int lowOff, int lowStep, object highSig, int highOff, int highStep)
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
			this.analyze_hpf((int[])inSig, inOff, inLen, inStep, (int[])lowSig, lowOff, lowStep, (int[])highSig, highOff, highStep);
		}
	}
}
