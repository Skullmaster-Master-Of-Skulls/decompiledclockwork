using System;
using System.IO;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001D5 RID: 469
	public class BerOctetStringGenerator : BerGenerator
	{
		// Token: 0x06000BB4 RID: 2996 RVA: 0x0002F188 File Offset: 0x0002E188
		public BerOctetStringGenerator(Stream outStream)
			: base(outStream)
		{
			base.WriteBerHeader(36);
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x0002F1A4 File Offset: 0x0002E1A4
		public BerOctetStringGenerator(Stream outStream, int tagNo, bool isExplicit)
			: base(outStream, tagNo, isExplicit)
		{
			base.WriteBerHeader(36);
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x0002F1C4 File Offset: 0x0002E1C4
		public Stream GetOctetOutputStream()
		{
			return this.GetOctetOutputStream(new byte[1000]);
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x0002F1E4 File Offset: 0x0002E1E4
		public Stream GetOctetOutputStream(int bufSize)
		{
			if (bufSize >= 1)
			{
				return this.GetOctetOutputStream(new byte[bufSize]);
			}
			return this.GetOctetOutputStream();
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x0002F208 File Offset: 0x0002E208
		public Stream GetOctetOutputStream(byte[] buf)
		{
			return new BerOctetStringGenerator.BufferedBerOctetStream(this, buf);
		}

		// Token: 0x020001D7 RID: 471
		private class BufferedBerOctetStream : BaseOutputStream
		{
			// Token: 0x06000BC7 RID: 3015 RVA: 0x0002F34C File Offset: 0x0002E34C
			internal BufferedBerOctetStream(BerOctetStringGenerator gen, byte[] buf)
			{
				this._gen = gen;
				this._buf = buf;
				this._off = 0;
				this._derOut = new DerOutputStream(this._gen.Out);
			}

			// Token: 0x06000BC8 RID: 3016 RVA: 0x0002F38C File Offset: 0x0002E38C
			public override void WriteByte(byte b)
			{
				this._buf[this._off++] = b;
				if (this._off == this._buf.Length)
				{
					DerOctetString.Encode(this._derOut, this._buf, 0, this._off);
					this._off = 0;
				}
			}

			// Token: 0x06000BC9 RID: 3017 RVA: 0x0002F3E4 File Offset: 0x0002E3E4
			public override void Write(byte[] buf, int offset, int len)
			{
				while (len > 0)
				{
					int num = Math.Min(len, this._buf.Length - this._off);
					if (num == this._buf.Length)
					{
						DerOctetString.Encode(this._derOut, buf, offset, num);
					}
					else
					{
						Array.Copy(buf, offset, this._buf, this._off, num);
						this._off += num;
						if (this._off < this._buf.Length)
						{
							return;
						}
						DerOctetString.Encode(this._derOut, this._buf, 0, this._off);
						this._off = 0;
					}
					offset += num;
					len -= num;
				}
			}

			// Token: 0x06000BCA RID: 3018 RVA: 0x0002F48C File Offset: 0x0002E48C
			public override void Close()
			{
				if (this._off != 0)
				{
					DerOctetString.Encode(this._derOut, this._buf, 0, this._off);
				}
				this._gen.WriteBerEnd();
				base.Close();
			}

			// Token: 0x040007A4 RID: 1956
			private byte[] _buf;

			// Token: 0x040007A5 RID: 1957
			private int _off;

			// Token: 0x040007A6 RID: 1958
			private readonly BerOctetStringGenerator _gen;

			// Token: 0x040007A7 RID: 1959
			private readonly DerOutputStream _derOut;
		}
	}
}
