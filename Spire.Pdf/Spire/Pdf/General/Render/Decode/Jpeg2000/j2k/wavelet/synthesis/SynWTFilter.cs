using System;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.synthesis
{
	// Token: 0x02000E4E RID: 3662
	public abstract class SynWTFilter : WaveletFilter
	{
		// Token: 0x17000997 RID: 2455
		// (get) Token: 0x06006C8C RID: 27788
		public abstract int AnHighPosSupport { get; }

		// Token: 0x17000998 RID: 2456
		// (get) Token: 0x06006C8D RID: 27789
		public abstract int AnLowNegSupport { get; }

		// Token: 0x17000999 RID: 2457
		// (get) Token: 0x06006C8E RID: 27790
		public abstract int AnLowPosSupport { get; }

		// Token: 0x1700099A RID: 2458
		// (get) Token: 0x06006C8F RID: 27791
		public abstract bool Reversible { get; }

		// Token: 0x1700099B RID: 2459
		// (get) Token: 0x06006C90 RID: 27792
		public abstract int ImplType { get; }

		// Token: 0x1700099C RID: 2460
		// (get) Token: 0x06006C91 RID: 27793
		public abstract int SynHighNegSupport { get; }

		// Token: 0x1700099D RID: 2461
		// (get) Token: 0x06006C92 RID: 27794
		public abstract int SynHighPosSupport { get; }

		// Token: 0x1700099E RID: 2462
		// (get) Token: 0x06006C93 RID: 27795
		public abstract int AnHighNegSupport { get; }

		// Token: 0x1700099F RID: 2463
		// (get) Token: 0x06006C94 RID: 27796
		public abstract int DataType { get; }

		// Token: 0x170009A0 RID: 2464
		// (get) Token: 0x06006C95 RID: 27797
		public abstract int SynLowNegSupport { get; }

		// Token: 0x170009A1 RID: 2465
		// (get) Token: 0x06006C96 RID: 27798
		public abstract int SynLowPosSupport { get; }

		// Token: 0x06006C97 RID: 27799
		public abstract void synthetize_lpf(object lowSig, int lowOff, int lowLen, int lowStep, object highSig, int highOff, int highLen, int highStep, object outSig, int outOff, int outStep);

		// Token: 0x06006C98 RID: 27800
		public abstract void synthetize_hpf(object lowSig, int lowOff, int lowLen, int lowStep, object highSig, int highOff, int highLen, int highStep, object outSig, int outOff, int outStep);

		// Token: 0x06006C99 RID: 27801
		public abstract bool isSameAsFullWT(int param1, int param2, int param3);
	}
}
