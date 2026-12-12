using System;
using System.IO;

namespace Org.BouncyCastle.Utilities.IO
{
	// Token: 0x020001E5 RID: 485
	public abstract class BaseInputStream : Stream
	{
		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000C07 RID: 3079 RVA: 0x00030048 File Offset: 0x0002F048
		public sealed override bool CanRead
		{
			get
			{
				return !this.closed;
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000C08 RID: 3080 RVA: 0x00030060 File Offset: 0x0002F060
		public sealed override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06000C09 RID: 3081 RVA: 0x00030070 File Offset: 0x0002F070
		public sealed override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x00030080 File Offset: 0x0002F080
		public override void Close()
		{
			this.closed = true;
			base.Close();
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x0003009C File Offset: 0x0002F09C
		public sealed override void Flush()
		{
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000C0C RID: 3084 RVA: 0x000300AC File Offset: 0x0002F0AC
		public sealed override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000C0D RID: 3085 RVA: 0x000300C0 File Offset: 0x0002F0C0
		// (set) Token: 0x06000C0E RID: 3086 RVA: 0x000300D4 File Offset: 0x0002F0D4
		public sealed override long Position
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x000300E8 File Offset: 0x0002F0E8
		public override int Read(byte[] buffer, int offset, int count)
		{
			int i = offset;
			try
			{
				int num = offset + count;
				while (i < num)
				{
					int num2 = this.ReadByte();
					if (num2 == -1)
					{
						break;
					}
					buffer[i++] = (byte)num2;
				}
			}
			catch (IOException)
			{
				if (i == offset)
				{
					throw;
				}
			}
			return i - offset;
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x00030140 File Offset: 0x0002F140
		public sealed override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x00030154 File Offset: 0x0002F154
		public sealed override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000C12 RID: 3090 RVA: 0x00030168 File Offset: 0x0002F168
		public sealed override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x040007B2 RID: 1970
		private bool closed;
	}
}
