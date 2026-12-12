using System;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.codestream.writer
{
	// Token: 0x0200001A RID: 26
	public abstract class CodestreamWriter
	{
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000078 RID: 120
		public abstract int MaxAvailableBytes { get; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000079 RID: 121
		public abstract int Length { get; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600007A RID: 122
		public abstract int OffLastROIPkt { get; }

		// Token: 0x0600007B RID: 123 RVA: 0x00046208 File Offset: 0x00045208
		protected internal CodestreamWriter(int mb)
		{
			this.maxBytes = mb;
		}

		// Token: 0x0600007C RID: 124
		public abstract int writePacketHead(byte[] head, int hlen, bool sim, bool sop, bool eph);

		// Token: 0x0600007D RID: 125
		public abstract int writePacketBody(byte[] body, int blen, bool sim, bool roiInPkt, int roiLen);

		// Token: 0x0600007E RID: 126
		public abstract void close();

		// Token: 0x0600007F RID: 127
		public abstract void commitBitstreamHeader(HeaderEncoder he);

		// Token: 0x040000EE RID: 238
		private float \u2593\u00A9\u00AC\u0097;

		// Token: 0x040000EF RID: 239
		private byte[] \u25D8\u009D\u0091\u0083;

		// Token: 0x040000F0 RID: 240
		private int \u2609\u0093\u0093\u0084;

		// Token: 0x040000F1 RID: 241
		protected internal int ndata;

		// Token: 0x040000F2 RID: 242
		private string \u2609\u009D\u0082\u00A5;

		// Token: 0x040000F3 RID: 243
		private int[] \u2593\u009C\u009A\u009A;

		// Token: 0x040000F4 RID: 244
		protected internal int maxBytes;
	}
}
