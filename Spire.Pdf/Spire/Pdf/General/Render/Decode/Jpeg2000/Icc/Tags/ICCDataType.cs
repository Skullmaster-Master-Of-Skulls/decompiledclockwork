using System;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Tags
{
	// Token: 0x0200005B RID: 91
	public class ICCDataType : ICCTag
	{
		// Token: 0x0600022B RID: 555 RVA: 0x0006D298 File Offset: 0x0006C298
		protected internal ICCDataType(int signature, byte[] data, int offset, int length)
			: base(signature, data, offset, offset + 8)
		{
			this.type = ICCProfile.getInt(data, offset);
			this.reserved = ICCProfile.getInt(data, offset + 4);
			this.dataFlag = ICCProfile.getInt(data, offset + 4);
		}

		// Token: 0x04000449 RID: 1097
		private long \u25D8\u0095\u0082\u0080;

		// Token: 0x0400044A RID: 1098
		public new int type;

		// Token: 0x0400044B RID: 1099
		private byte[] \u2609\u008C\u0091\u0099;

		// Token: 0x0400044C RID: 1100
		private byte[] \u2609ª\u0096\u0083;

		// Token: 0x0400044D RID: 1101
		private int[] \u2609\u0092\u008C\u009F;

		// Token: 0x0400044E RID: 1102
		private string[] \u25D9\u009F\u00A2\u009B;

		// Token: 0x0400044F RID: 1103
		public int reserved;

		// Token: 0x04000450 RID: 1104
		public int dataFlag;
	}
}
