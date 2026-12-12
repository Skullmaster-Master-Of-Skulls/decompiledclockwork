using System;
using System.IO;

namespace Org.BouncyCastle.Utilities.IO
{
	// Token: 0x0200063A RID: 1594
	public class TeeOutputStream : BaseOutputStream
	{
		// Token: 0x06003214 RID: 12820 RVA: 0x0010D560 File Offset: 0x0010C560
		public TeeOutputStream(Stream output, Stream tee)
		{
			this.output = output;
			this.tee = tee;
		}

		// Token: 0x06003215 RID: 12821 RVA: 0x0010D584 File Offset: 0x0010C584
		public override void Close()
		{
			Platform.Dispose(this.output);
			Platform.Dispose(this.tee);
			base.Close();
		}

		// Token: 0x06003216 RID: 12822 RVA: 0x0010D5B0 File Offset: 0x0010C5B0
		public override void Write(byte[] buffer, int offset, int count)
		{
			this.output.Write(buffer, offset, count);
			this.tee.Write(buffer, offset, count);
		}

		// Token: 0x06003217 RID: 12823 RVA: 0x0010D5DC File Offset: 0x0010C5DC
		public override void WriteByte(byte b)
		{
			this.output.WriteByte(b);
			this.tee.WriteByte(b);
		}

		// Token: 0x04001850 RID: 6224
		private readonly Stream output;

		// Token: 0x04001851 RID: 6225
		private readonly Stream tee;
	}
}
