using System;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Types;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Tags
{
	// Token: 0x0200005F RID: 95
	public class ICCMeasurementType : ICCTag
	{
		// Token: 0x06000236 RID: 566 RVA: 0x0006D738 File Offset: 0x0006C738
		protected internal ICCMeasurementType(int signature, byte[] data, int offset, int length)
			: base(signature, data, offset, offset + 8)
		{
			this.type = ICCProfile.getInt(data, offset);
			this.reserved = ICCProfile.getInt(data, offset + 4);
			this.observer = ICCProfile.getInt(data, offset + 4);
			this.backing = ICCProfile.getXYZNumber(data, offset + 4);
			this.geometry = ICCProfile.getInt(data, offset + 12);
			this.flare = ICCProfile.getInt(data, offset + 4);
			this.illuminant = ICCProfile.getInt(data, offset + 4);
		}

		// Token: 0x0400046C RID: 1132
		private string \u25D9\u00A5\u008D\u00AC;

		// Token: 0x0400046D RID: 1133
		public new int type;

		// Token: 0x0400046E RID: 1134
		public int reserved;

		// Token: 0x0400046F RID: 1135
		public int observer;

		// Token: 0x04000470 RID: 1136
		public XYZNumber backing;

		// Token: 0x04000471 RID: 1137
		public int geometry;

		// Token: 0x04000472 RID: 1138
		public int flare;

		// Token: 0x04000473 RID: 1139
		private byte[] \u2593\u00AE\u0094\u0087;

		// Token: 0x04000474 RID: 1140
		private string[] \u25D8\u009D\u0082\u0098;

		// Token: 0x04000475 RID: 1141
		private byte \u2609\u009B\u0097\u0093;

		// Token: 0x04000476 RID: 1142
		public int illuminant;
	}
}
