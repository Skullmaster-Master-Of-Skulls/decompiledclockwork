using System;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.synthesis
{
	// Token: 0x02000E58 RID: 3672
	public abstract class SynWTFilterInt : SynWTFilter
	{
		// Token: 0x170009C8 RID: 2504
		// (get) Token: 0x06006D0D RID: 27917 RVA: 0x00589D14 File Offset: 0x00588D14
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

		// Token: 0x06006D0E RID: 27918
		public abstract void synthetize_lpf(int[] lowSig, int lowOff, int lowLen, int lowStep, int[] highSig, int highOff, int highLen, int highStep, int[] outSig, int outOff, int outStep);

		// Token: 0x06006D0F RID: 27919 RVA: 0x00589D50 File Offset: 0x00588D50
		public override void synthetize_lpf(object lowSig, int lowOff, int lowLen, int lowStep, object highSig, int highOff, int highLen, int highStep, object outSig, int outOff, int outStep)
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
			this.synthetize_lpf((int[])lowSig, lowOff, lowLen, lowStep, (int[])highSig, highOff, highLen, highStep, (int[])outSig, outOff, outStep);
		}

		// Token: 0x06006D10 RID: 27920
		public abstract void synthetize_hpf(int[] lowSig, int lowOff, int lowLen, int lowStep, int[] highSig, int highOff, int highLen, int highStep, int[] outSig, int outOff, int outStep);

		// Token: 0x06006D11 RID: 27921 RVA: 0x00589DB4 File Offset: 0x00588DB4
		public override void synthetize_hpf(object lowSig, int lowOff, int lowLen, int lowStep, object highSig, int highOff, int highLen, int highStep, object outSig, int outOff, int outStep)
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
			this.synthetize_hpf((int[])lowSig, lowOff, lowLen, lowStep, (int[])highSig, highOff, highLen, highStep, (int[])outSig, outOff, outStep);
		}
	}
}
