using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.Owin.Host.SystemWeb.CallStreams
{
	// Token: 0x0200000A RID: 10
	internal abstract class DelegatingStream : Stream
	{
		// Token: 0x0600004E RID: 78 RVA: 0x00003921 File Offset: 0x00001B21
		protected DelegatingStream()
		{
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00003929 File Offset: 0x00001B29
		protected DelegatingStream(Stream stream)
		{
			this.Stream = stream;
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000050 RID: 80 RVA: 0x00003938 File Offset: 0x00001B38
		// (set) Token: 0x06000051 RID: 81 RVA: 0x00003940 File Offset: 0x00001B40
		protected virtual Stream Stream { get; set; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000052 RID: 82 RVA: 0x00003949 File Offset: 0x00001B49
		public override bool CanRead
		{
			get
			{
				return this.Stream.CanRead;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00003956 File Offset: 0x00001B56
		public override bool CanSeek
		{
			get
			{
				return this.Stream.CanSeek;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000054 RID: 84 RVA: 0x00003963 File Offset: 0x00001B63
		public override bool CanTimeout
		{
			get
			{
				return this.Stream.CanTimeout;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00003970 File Offset: 0x00001B70
		public override bool CanWrite
		{
			get
			{
				return this.Stream.CanWrite;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000056 RID: 86 RVA: 0x0000397D File Offset: 0x00001B7D
		public override long Length
		{
			get
			{
				return this.Stream.Length;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000057 RID: 87 RVA: 0x0000398A File Offset: 0x00001B8A
		// (set) Token: 0x06000058 RID: 88 RVA: 0x00003997 File Offset: 0x00001B97
		public override long Position
		{
			get
			{
				return this.Stream.Position;
			}
			set
			{
				this.Stream.Position = value;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000059 RID: 89 RVA: 0x000039A5 File Offset: 0x00001BA5
		// (set) Token: 0x0600005A RID: 90 RVA: 0x000039B2 File Offset: 0x00001BB2
		public override int ReadTimeout
		{
			get
			{
				return this.Stream.ReadTimeout;
			}
			set
			{
				this.Stream.ReadTimeout = value;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600005B RID: 91 RVA: 0x000039C0 File Offset: 0x00001BC0
		// (set) Token: 0x0600005C RID: 92 RVA: 0x000039CD File Offset: 0x00001BCD
		public override int WriteTimeout
		{
			get
			{
				return this.Stream.WriteTimeout;
			}
			set
			{
				this.Stream.WriteTimeout = value;
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x000039DC File Offset: 0x00001BDC
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
					this.Stream.Close();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003A14 File Offset: 0x00001C14
		public override void Close()
		{
			this.Stream.Close();
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00003A21 File Offset: 0x00001C21
		public override void Flush()
		{
			this.Stream.Flush();
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00003A2E File Offset: 0x00001C2E
		public override Task FlushAsync(CancellationToken cancellationToken)
		{
			return this.Stream.FlushAsync(cancellationToken);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00003A3C File Offset: 0x00001C3C
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return this.Stream.BeginRead(buffer, offset, count, callback, state);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00003A50 File Offset: 0x00001C50
		public override int EndRead(IAsyncResult asyncResult)
		{
			return this.Stream.EndRead(asyncResult);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00003A5E File Offset: 0x00001C5E
		public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return this.Stream.ReadAsync(buffer, offset, count, cancellationToken);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00003A70 File Offset: 0x00001C70
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return this.Stream.BeginWrite(buffer, offset, count, callback, state);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00003A84 File Offset: 0x00001C84
		public override void EndWrite(IAsyncResult asyncResult)
		{
			this.Stream.EndWrite(asyncResult);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00003A92 File Offset: 0x00001C92
		public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return this.Stream.WriteAsync(buffer, offset, count, cancellationToken);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003AA4 File Offset: 0x00001CA4
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this.Stream.Seek(offset, origin);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00003AB3 File Offset: 0x00001CB3
		public override void SetLength(long value)
		{
			this.Stream.SetLength(value);
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00003AC1 File Offset: 0x00001CC1
		public override int Read(byte[] buffer, int offset, int count)
		{
			return this.Stream.Read(buffer, offset, count);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00003AD1 File Offset: 0x00001CD1
		public override int ReadByte()
		{
			return this.Stream.ReadByte();
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00003ADE File Offset: 0x00001CDE
		public override void Write(byte[] buffer, int offset, int count)
		{
			this.Stream.Write(buffer, offset, count);
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00003AEE File Offset: 0x00001CEE
		public override void WriteByte(byte value)
		{
			this.Stream.WriteByte(value);
		}
	}
}
