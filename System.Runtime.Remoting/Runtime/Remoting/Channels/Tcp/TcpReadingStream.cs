using System;
using System.IO;

namespace System.Runtime.Remoting.Channels.Tcp
{
	// Token: 0x02000045 RID: 69
	internal abstract class TcpReadingStream : Stream
	{
		// Token: 0x06000250 RID: 592 RVA: 0x0000C024 File Offset: 0x0000B024
		public void ReadToEnd()
		{
			byte[] array = new byte[64];
			int num;
			do
			{
				num = this.Read(array, 0, 64);
			}
			while (num > 0);
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000251 RID: 593 RVA: 0x0000C048 File Offset: 0x0000B048
		public virtual bool FoundEnd
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000252 RID: 594 RVA: 0x0000C04B File Offset: 0x0000B04B
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000253 RID: 595 RVA: 0x0000C04E File Offset: 0x0000B04E
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000254 RID: 596 RVA: 0x0000C051 File Offset: 0x0000B051
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000255 RID: 597 RVA: 0x0000C054 File Offset: 0x0000B054
		public override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000256 RID: 598 RVA: 0x0000C05B File Offset: 0x0000B05B
		// (set) Token: 0x06000257 RID: 599 RVA: 0x0000C062 File Offset: 0x0000B062
		public override long Position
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

		// Token: 0x06000258 RID: 600 RVA: 0x0000C069 File Offset: 0x0000B069
		public override void Flush()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000C070 File Offset: 0x0000B070
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000C077 File Offset: 0x0000B077
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000C07E File Offset: 0x0000B07E
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}
	}
}
