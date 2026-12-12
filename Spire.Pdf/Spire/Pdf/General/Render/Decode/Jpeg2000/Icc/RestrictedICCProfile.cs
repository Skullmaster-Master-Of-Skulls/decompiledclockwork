using System;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Tags;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc
{
	// Token: 0x02000D92 RID: 3474
	public abstract class RestrictedICCProfile
	{
		// Token: 0x17000867 RID: 2151
		// (get) Token: 0x06006836 RID: 26678
		public abstract int Type { get; }

		// Token: 0x06006837 RID: 26679 RVA: 0x00547A28 File Offset: 0x00546A28
		public static RestrictedICCProfile createInstance(ICCCurveType rcurve, ICCCurveType gcurve, ICCCurveType bcurve, ICCXYZType rcolorant, ICCXYZType gcolorant, ICCXYZType bcolorant)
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
			return MatrixBasedRestrictedProfile.createInstance(rcurve, gcurve, bcurve, rcolorant, gcolorant, bcolorant);
		}

		// Token: 0x06006838 RID: 26680 RVA: 0x00547A70 File Offset: 0x00546A70
		public static RestrictedICCProfile createInstance(ICCCurveType gcurve)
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
			return MonochromeInputRestrictedProfile.createInstance(gcurve);
		}

		// Token: 0x06006839 RID: 26681 RVA: 0x00547AB4 File Offset: 0x00546AB4
		protected internal RestrictedICCProfile(ICCCurveType gcurve)
		{
			this.trc = new ICCCurveType[1];
			this.colorant = null;
			this.trc[RestrictedICCProfile.GRAY] = gcurve;
		}

		// Token: 0x0600683A RID: 26682 RVA: 0x00547AE8 File Offset: 0x00546AE8
		protected internal RestrictedICCProfile(ICCCurveType rcurve, ICCCurveType gcurve, ICCCurveType bcurve, ICCXYZType rcolorant, ICCXYZType gcolorant, ICCXYZType bcolorant)
		{
			this.trc = new ICCCurveType[3];
			this.colorant = new ICCXYZType[3];
			this.trc[RestrictedICCProfile.RED] = rcurve;
			this.trc[RestrictedICCProfile.GREEN] = gcurve;
			this.trc[RestrictedICCProfile.BLUE] = bcurve;
			this.colorant[RestrictedICCProfile.RED] = rcolorant;
			this.colorant[RestrictedICCProfile.GREEN] = gcolorant;
			this.colorant[RestrictedICCProfile.BLUE] = bcolorant;
		}

		// Token: 0x0600683B RID: 26683 RVA: 0x00547B64 File Offset: 0x00546B64
		static RestrictedICCProfile()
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
			RestrictedICCProfile.eol = Environment.NewLine;
			RestrictedICCProfile.GRAY = 0;
			RestrictedICCProfile.RED = 0;
			RestrictedICCProfile.GREEN = 1;
			RestrictedICCProfile.BLUE = 2;
		}

		// Token: 0x04004F95 RID: 20373
		private long \u25D9\u00A8\u00A5\u007F;

		// Token: 0x04004F96 RID: 20374
		public const int kMonochromeInput = 0;

		// Token: 0x04004F97 RID: 20375
		public const int kThreeCompInput = 1;

		// Token: 0x04004F98 RID: 20376
		protected internal static readonly string eol;

		// Token: 0x04004F99 RID: 20377
		protected internal static readonly int GRAY;

		// Token: 0x04004F9A RID: 20378
		private float[] \u25D9\u00AE\u008E\u008A;

		// Token: 0x04004F9B RID: 20379
		private int \u2593\u0085\u008A\u00B0;

		// Token: 0x04004F9C RID: 20380
		private string[] \u25D8\u007F\u009D\u0083;

		// Token: 0x04004F9D RID: 20381
		protected internal static readonly int RED;

		// Token: 0x04004F9E RID: 20382
		protected internal static readonly int GREEN;

		// Token: 0x04004F9F RID: 20383
		protected internal static readonly int BLUE;

		// Token: 0x04004FA0 RID: 20384
		public ICCCurveType[] trc;

		// Token: 0x04004FA1 RID: 20385
		private int[] \u2593\u00A1\u008E\u00A8;

		// Token: 0x04004FA2 RID: 20386
		private int[] \u25D8\u0090\u00A3\u009B;

		// Token: 0x04004FA3 RID: 20387
		public ICCXYZType[] colorant;
	}
}
