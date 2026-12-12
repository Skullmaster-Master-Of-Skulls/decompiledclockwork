using System;
using System.IO;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001FE RID: 510
	internal class IndefiniteLengthInputStream : LimitedInputStream
	{
		// Token: 0x06000CCF RID: 3279 RVA: 0x0003270C File Offset: 0x0003170C
		internal IndefiniteLengthInputStream(Stream inStream, int limit)
			: base(inStream, limit)
		{
			this._lookAhead = this.RequireByte();
			this.CheckForEof();
		}

		// Token: 0x06000CD0 RID: 3280 RVA: 0x0003273C File Offset: 0x0003173C
		internal void SetEofOn00(bool eofOn00)
		{
			this._eofOn00 = eofOn00;
			if (this._eofOn00)
			{
				this.CheckForEof();
			}
		}

		// Token: 0x06000CD1 RID: 3281 RVA: 0x00032760 File Offset: 0x00031760
		private bool CheckForEof()
		{
			if (this._lookAhead != 0)
			{
				return this._lookAhead < 0;
			}
			int num = this.RequireByte();
			if (num != 0)
			{
				throw new IOException("malformed end-of-contents marker");
			}
			this._lookAhead = -1;
			this.SetParentEofDetect(true);
			return true;
		}

		// Token: 0x06000CD2 RID: 3282 RVA: 0x000327A4 File Offset: 0x000317A4
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this._eofOn00 || count <= 1)
			{
				return base.Read(buffer, offset, count);
			}
			if (this._lookAhead < 0)
			{
				return 0;
			}
			int num = this._in.Read(buffer, offset + 1, count - 1);
			if (num <= 0)
			{
				throw new EndOfStreamException();
			}
			buffer[offset] = (byte)this._lookAhead;
			this._lookAhead = this.RequireByte();
			return num + 1;
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x00032808 File Offset: 0x00031808
		public override int ReadByte()
		{
			if (this._eofOn00 && this.CheckForEof())
			{
				return -1;
			}
			int lookAhead = this._lookAhead;
			this._lookAhead = this.RequireByte();
			return lookAhead;
		}

		// Token: 0x06000CD4 RID: 3284 RVA: 0x0003283C File Offset: 0x0003183C
		private int RequireByte()
		{
			int num = this._in.ReadByte();
			if (num < 0)
			{
				throw new EndOfStreamException();
			}
			return num;
		}

		// Token: 0x040007D9 RID: 2009
		private int _lookAhead;

		// Token: 0x040007DA RID: 2010
		private bool _eofOn00 = true;
	}
}
