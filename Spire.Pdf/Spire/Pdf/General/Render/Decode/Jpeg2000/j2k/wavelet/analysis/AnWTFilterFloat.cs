using System;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.analysis
{
	// Token: 0x02000D0C RID: 3340
	public abstract class AnWTFilterFloat : AnWTFilter
	{
		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x060064FE RID: 25854 RVA: 0x005062B0 File Offset: 0x005052B0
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
				return 4;
			}
		}

		// Token: 0x060064FF RID: 25855
		public abstract void analyze_lpf(float[] inSig, int inOff, int inLen, int inStep, float[] lowSig, int lowOff, int lowStep, float[] highSig, int highOff, int highStep);

		// Token: 0x06006500 RID: 25856 RVA: 0x005062EC File Offset: 0x005052EC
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
			this.analyze_lpf((float[])inSig, inOff, inLen, inStep, (float[])lowSig, lowOff, lowStep, (float[])highSig, highOff, highStep);
		}

		// Token: 0x06006501 RID: 25857
		public abstract void analyze_hpf(float[] inSig, int inOff, int inLen, int inStep, float[] lowSig, int lowOff, int lowStep, float[] highSig, int highOff, int highStep);

		// Token: 0x06006502 RID: 25858 RVA: 0x00506350 File Offset: 0x00505350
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
			this.analyze_hpf((float[])inSig, inOff, inLen, inStep, (float[])lowSig, lowOff, lowStep, (float[])highSig, highOff, highStep);
		}
	}
}
