using System;
using System.IO;

namespace Org.BouncyCastle.Utilities.IO
{
	// Token: 0x02000636 RID: 1590
	public class PushbackStream : FilterStream
	{
		// Token: 0x06003201 RID: 12801 RVA: 0x0010D27C File Offset: 0x0010C27C
		public PushbackStream(Stream s)
			: base(s)
		{
		}

		// Token: 0x06003202 RID: 12802 RVA: 0x0010D298 File Offset: 0x0010C298
		public override int ReadByte()
		{
			if (this.buf != -1)
			{
				int num = this.buf;
				this.buf = -1;
				return num;
			}
			return base.ReadByte();
		}

		// Token: 0x06003203 RID: 12803 RVA: 0x0010D2C4 File Offset: 0x0010C2C4
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this.buf != -1 && count > 0)
			{
				buffer[offset] = (byte)this.buf;
				this.buf = -1;
				return 1;
			}
			return base.Read(buffer, offset, count);
		}

		// Token: 0x06003204 RID: 12804 RVA: 0x0010D2FC File Offset: 0x0010C2FC
		public virtual void Unread(int b)
		{
			if (this.buf != -1)
			{
				throw new InvalidOperationException("Can only push back one byte");
			}
			this.buf = b & 255;
		}

		// Token: 0x0400184C RID: 6220
		private int buf = -1;
	}
}
