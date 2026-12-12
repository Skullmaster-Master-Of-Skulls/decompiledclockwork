using System;
using System.IO;

namespace Org.BouncyCastle.Utilities.IO
{
	// Token: 0x02000639 RID: 1593
	public class TeeInputStream : BaseInputStream
	{
		// Token: 0x06003210 RID: 12816 RVA: 0x0010D4B4 File Offset: 0x0010C4B4
		public TeeInputStream(Stream input, Stream tee)
		{
			this.input = input;
			this.tee = tee;
		}

		// Token: 0x06003211 RID: 12817 RVA: 0x0010D4D8 File Offset: 0x0010C4D8
		public override void Close()
		{
			Platform.Dispose(this.input);
			Platform.Dispose(this.tee);
			base.Close();
		}

		// Token: 0x06003212 RID: 12818 RVA: 0x0010D504 File Offset: 0x0010C504
		public override int Read(byte[] buf, int off, int len)
		{
			int num = this.input.Read(buf, off, len);
			if (num > 0)
			{
				this.tee.Write(buf, off, num);
			}
			return num;
		}

		// Token: 0x06003213 RID: 12819 RVA: 0x0010D534 File Offset: 0x0010C534
		public override int ReadByte()
		{
			int num = this.input.ReadByte();
			if (num >= 0)
			{
				this.tee.WriteByte((byte)num);
			}
			return num;
		}

		// Token: 0x0400184E RID: 6222
		private readonly Stream input;

		// Token: 0x0400184F RID: 6223
		private readonly Stream tee;
	}
}
