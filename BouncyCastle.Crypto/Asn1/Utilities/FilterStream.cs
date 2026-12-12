using System;
using System.IO;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Utilities
{
	// Token: 0x0200013A RID: 314
	[Obsolete("Use Org.BouncyCastle.Utilities.IO.FilterStream")]
	public class FilterStream : Stream
	{
		// Token: 0x0600078C RID: 1932 RVA: 0x0001F0F8 File Offset: 0x0001E0F8
		[Obsolete("Use Org.BouncyCastle.Utilities.IO.FilterStream")]
		public FilterStream(Stream s)
		{
			this.s = s;
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x0600078D RID: 1933 RVA: 0x0001F114 File Offset: 0x0001E114
		public override bool CanRead
		{
			get
			{
				return this.s.CanRead;
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x0600078E RID: 1934 RVA: 0x0001F12C File Offset: 0x0001E12C
		public override bool CanSeek
		{
			get
			{
				return this.s.CanSeek;
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x0600078F RID: 1935 RVA: 0x0001F144 File Offset: 0x0001E144
		public override bool CanWrite
		{
			get
			{
				return this.s.CanWrite;
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000790 RID: 1936 RVA: 0x0001F15C File Offset: 0x0001E15C
		public override long Length
		{
			get
			{
				return this.s.Length;
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000791 RID: 1937 RVA: 0x0001F174 File Offset: 0x0001E174
		// (set) Token: 0x06000792 RID: 1938 RVA: 0x0001F18C File Offset: 0x0001E18C
		public override long Position
		{
			get
			{
				return this.s.Position;
			}
			set
			{
				this.s.Position = value;
			}
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x0001F1A8 File Offset: 0x0001E1A8
		public override void Close()
		{
			Platform.Dispose(this.s);
			base.Close();
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x0001F1C8 File Offset: 0x0001E1C8
		public override void Flush()
		{
			this.s.Flush();
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x0001F1E0 File Offset: 0x0001E1E0
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this.s.Seek(offset, origin);
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x0001F1FC File Offset: 0x0001E1FC
		public override void SetLength(long value)
		{
			this.s.SetLength(value);
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x0001F218 File Offset: 0x0001E218
		public override int Read(byte[] buffer, int offset, int count)
		{
			return this.s.Read(buffer, offset, count);
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x0001F234 File Offset: 0x0001E234
		public override int ReadByte()
		{
			return this.s.ReadByte();
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x0001F24C File Offset: 0x0001E24C
		public override void Write(byte[] buffer, int offset, int count)
		{
			this.s.Write(buffer, offset, count);
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x0001F268 File Offset: 0x0001E268
		public override void WriteByte(byte value)
		{
			this.s.WriteByte(value);
		}

		// Token: 0x04000564 RID: 1380
		protected readonly Stream s;
	}
}
