using System;
using System.IO;

namespace Org.BouncyCastle.Utilities.IO
{
	// Token: 0x020001B8 RID: 440
	public class FilterStream : Stream
	{
		// Token: 0x06000AFB RID: 2811 RVA: 0x0002CA80 File Offset: 0x0002BA80
		public FilterStream(Stream s)
		{
			this.s = s;
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000AFC RID: 2812 RVA: 0x0002CA9C File Offset: 0x0002BA9C
		public override bool CanRead
		{
			get
			{
				return this.s.CanRead;
			}
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000AFD RID: 2813 RVA: 0x0002CAB4 File Offset: 0x0002BAB4
		public override bool CanSeek
		{
			get
			{
				return this.s.CanSeek;
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000AFE RID: 2814 RVA: 0x0002CACC File Offset: 0x0002BACC
		public override bool CanWrite
		{
			get
			{
				return this.s.CanWrite;
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000AFF RID: 2815 RVA: 0x0002CAE4 File Offset: 0x0002BAE4
		public override long Length
		{
			get
			{
				return this.s.Length;
			}
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000B00 RID: 2816 RVA: 0x0002CAFC File Offset: 0x0002BAFC
		// (set) Token: 0x06000B01 RID: 2817 RVA: 0x0002CB14 File Offset: 0x0002BB14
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

		// Token: 0x06000B02 RID: 2818 RVA: 0x0002CB30 File Offset: 0x0002BB30
		public override void Close()
		{
			Platform.Dispose(this.s);
			base.Close();
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x0002CB50 File Offset: 0x0002BB50
		public override void Flush()
		{
			this.s.Flush();
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x0002CB68 File Offset: 0x0002BB68
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this.s.Seek(offset, origin);
		}

		// Token: 0x06000B05 RID: 2821 RVA: 0x0002CB84 File Offset: 0x0002BB84
		public override void SetLength(long value)
		{
			this.s.SetLength(value);
		}

		// Token: 0x06000B06 RID: 2822 RVA: 0x0002CBA0 File Offset: 0x0002BBA0
		public override int Read(byte[] buffer, int offset, int count)
		{
			return this.s.Read(buffer, offset, count);
		}

		// Token: 0x06000B07 RID: 2823 RVA: 0x0002CBBC File Offset: 0x0002BBBC
		public override int ReadByte()
		{
			return this.s.ReadByte();
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x0002CBD4 File Offset: 0x0002BBD4
		public override void Write(byte[] buffer, int offset, int count)
		{
			this.s.Write(buffer, offset, count);
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x0002CBF0 File Offset: 0x0002BBF0
		public override void WriteByte(byte value)
		{
			this.s.WriteByte(value);
		}

		// Token: 0x04000768 RID: 1896
		protected readonly Stream s;
	}
}
