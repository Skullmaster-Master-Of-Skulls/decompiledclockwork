using System;
using System.Data.Common;
using System.Data.SqlTypes;
using System.IO;

namespace Microsoft.SqlServer.Server
{
	// Token: 0x02000054 RID: 84
	internal class SqlClientWrapperSmiStreamChars : SqlStreamChars
	{
		// Token: 0x06000457 RID: 1111 RVA: 0x0004365C File Offset: 0x00042A5C
		internal SqlClientWrapperSmiStreamChars(SmiEventSink_Default sink, SmiStream stream)
		{
			this._sink = sink;
			this._stream = stream;
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000458 RID: 1112 RVA: 0x00043680 File Offset: 0x00042A80
		public override bool IsNull
		{
			get
			{
				return this._stream == null;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000459 RID: 1113 RVA: 0x00043698 File Offset: 0x00042A98
		public override bool CanRead
		{
			get
			{
				return this._stream.CanRead;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x000436B0 File Offset: 0x00042AB0
		public override bool CanSeek
		{
			get
			{
				return this._stream.CanSeek;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x0600045B RID: 1115 RVA: 0x000436C8 File Offset: 0x00042AC8
		public override bool CanWrite
		{
			get
			{
				return this._stream.CanWrite;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600045C RID: 1116 RVA: 0x000436E0 File Offset: 0x00042AE0
		public override long Length
		{
			get
			{
				long length = this._stream.GetLength(this._sink);
				this._sink.ProcessMessagesAndThrow();
				if (length > 0L)
				{
					return length / 2L;
				}
				return length;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600045D RID: 1117 RVA: 0x00043718 File Offset: 0x00042B18
		// (set) Token: 0x0600045E RID: 1118 RVA: 0x00043748 File Offset: 0x00042B48
		public override long Position
		{
			get
			{
				long num = this._stream.GetPosition(this._sink) / 2L;
				this._sink.ProcessMessagesAndThrow();
				return num;
			}
			set
			{
				if (value < 0L)
				{
					throw ADP.ArgumentOutOfRange("Position");
				}
				this._stream.SetPosition(this._sink, value * 2L);
				this._sink.ProcessMessagesAndThrow();
			}
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x00043788 File Offset: 0x00042B88
		public override void Flush()
		{
			this._stream.Flush(this._sink);
			this._sink.ProcessMessagesAndThrow();
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x000437B4 File Offset: 0x00042BB4
		public override long Seek(long offset, SeekOrigin origin)
		{
			long num = this._stream.Seek(this._sink, offset * 2L, origin);
			this._sink.ProcessMessagesAndThrow();
			return num;
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x000437E4 File Offset: 0x00042BE4
		public override void SetLength(long value)
		{
			if (value < 0L)
			{
				throw ADP.ArgumentOutOfRange("value");
			}
			this._stream.SetLength(this._sink, value * 2L);
			this._sink.ProcessMessagesAndThrow();
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x00043824 File Offset: 0x00042C24
		public override int Read(char[] buffer, int offset, int count)
		{
			int num = this._stream.Read(this._sink, buffer, offset * 2, count);
			this._sink.ProcessMessagesAndThrow();
			return num;
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x00043854 File Offset: 0x00042C54
		public override void Write(char[] buffer, int offset, int count)
		{
			this._stream.Write(this._sink, buffer, offset, count);
			this._sink.ProcessMessagesAndThrow();
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x00043880 File Offset: 0x00042C80
		internal int Read(byte[] buffer, int offset, int count)
		{
			int num = this._stream.Read(this._sink, buffer, offset, count);
			this._sink.ProcessMessagesAndThrow();
			return num;
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x000438B0 File Offset: 0x00042CB0
		internal void Write(byte[] buffer, int offset, int count)
		{
			this._stream.Write(this._sink, buffer, offset, count);
			this._sink.ProcessMessagesAndThrow();
		}

		// Token: 0x040001A1 RID: 417
		private SmiEventSink_Default _sink;

		// Token: 0x040001A2 RID: 418
		private SmiStream _stream;
	}
}
