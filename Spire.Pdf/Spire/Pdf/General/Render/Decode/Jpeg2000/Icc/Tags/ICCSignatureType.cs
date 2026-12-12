using System;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Tags
{
	// Token: 0x02000062 RID: 98
	public class ICCSignatureType : ICCTag
	{
		// Token: 0x0600023E RID: 574 RVA: 0x0006DCD0 File Offset: 0x0006CCD0
		protected internal ICCSignatureType(int signature, byte[] data, int offset, int length)
			: base(signature, data, offset, offset + 8)
		{
			this.type = ICCProfile.getInt(data, offset);
			this.reserved = ICCProfile.getInt(data, offset + 4);
			signature = ICCProfile.getInt(data, offset + 4);
		}

		// Token: 0x04000480 RID: 1152
		public new int type;

		// Token: 0x04000481 RID: 1153
		private string[] \u25D8\u008A\u007F\u008F;

		// Token: 0x04000482 RID: 1154
		private byte \u2609\u0087\u00AC\u0093;

		// Token: 0x04000483 RID: 1155
		private byte[] \u25D8\u00A4\u00A1\u009C;

		// Token: 0x04000484 RID: 1156
		public int reserved;

		// Token: 0x04000485 RID: 1157
		private long[] \u2593\u008A\u00AF\u0095;

		// Token: 0x04000486 RID: 1158
		private bool[] \u2460\u0099\u0093\u0092;

		// Token: 0x04000487 RID: 1159
		public new int signature;
	}
}
