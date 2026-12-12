using System;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Types;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Tags
{
	// Token: 0x0200005E RID: 94
	public class ICCViewType : ICCTag
	{
		// Token: 0x06000235 RID: 565 RVA: 0x0006D6D4 File Offset: 0x0006C6D4
		protected internal ICCViewType(int signature, byte[] data, int offset, int length)
			: base(signature, data, offset, offset + 8)
		{
			this.type = ICCProfile.getInt(data, offset);
			this.reserved = ICCProfile.getInt(data, offset + 4);
			this.CIEilluminant = ICCProfile.getXYZNumber(data, offset + 4);
			this.CIEsurround = ICCProfile.getXYZNumber(data, offset + 12);
			this.illuminant = ICCProfile.getInt(data, offset + 12);
		}

		// Token: 0x04000464 RID: 1124
		private long \u2593\u00AB\u00B0\u0093;

		// Token: 0x04000465 RID: 1125
		public new int type;

		// Token: 0x04000466 RID: 1126
		public int reserved;

		// Token: 0x04000467 RID: 1127
		public XYZNumber CIEilluminant;

		// Token: 0x04000468 RID: 1128
		private long[] \u2609\u009A\u009D\u00AE;

		// Token: 0x04000469 RID: 1129
		private float[] \u25D9\u00AE\u00A9\u009E;

		// Token: 0x0400046A RID: 1130
		public XYZNumber CIEsurround;

		// Token: 0x0400046B RID: 1131
		public int illuminant;
	}
}
