using System;
using System.IO;

namespace Microsoft.Web.Services3.Mime
{
	// Token: 0x02000094 RID: 148
	internal class DelegatedStream : Stream
	{
		// Token: 0x060004B2 RID: 1202 RVA: 0x000137B5 File Offset: 0x000127B5
		protected DelegatedStream(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			this.stream = stream;
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x000137D2 File Offset: 0x000127D2
		protected Stream BaseStream
		{
			get
			{
				return this.stream;
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060004B4 RID: 1204 RVA: 0x000137DA File Offset: 0x000127DA
		public override bool CanRead
		{
			get
			{
				return this.stream.CanRead;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060004B5 RID: 1205 RVA: 0x000137E7 File Offset: 0x000127E7
		public override bool CanSeek
		{
			get
			{
				return this.stream.CanSeek;
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060004B6 RID: 1206 RVA: 0x000137F4 File Offset: 0x000127F4
		public override bool CanWrite
		{
			get
			{
				return this.stream.CanWrite;
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060004B7 RID: 1207 RVA: 0x00013801 File Offset: 0x00012801
		public override long Length
		{
			get
			{
				if (!this.CanSeek)
				{
					throw new NotSupportedException(SR.GetString("WSE2173"));
				}
				return this.stream.Length;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060004B8 RID: 1208 RVA: 0x00013826 File Offset: 0x00012826
		// (set) Token: 0x060004B9 RID: 1209 RVA: 0x0001384B File Offset: 0x0001284B
		public override long Position
		{
			get
			{
				if (!this.CanSeek)
				{
					throw new NotSupportedException(SR.GetString("WSE2173"));
				}
				return this.stream.Position;
			}
			set
			{
				if (!this.CanSeek)
				{
					throw new NotSupportedException(SR.GetString("WSE2173"));
				}
				this.stream.Position = value;
			}
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x00013871 File Offset: 0x00012871
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			if (!this.CanRead)
			{
				throw new NotSupportedException(SR.GetString("WSE2169"));
			}
			return this.stream.BeginRead(buffer, offset, count, callback, state);
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x0001389D File Offset: 0x0001289D
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			if (!this.CanWrite)
			{
				throw new NotSupportedException(SR.GetString("WSE2170"));
			}
			return this.stream.BeginWrite(buffer, offset, count, callback, state);
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x000138C9 File Offset: 0x000128C9
		public override void Close()
		{
			this.stream.Close();
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x000138D6 File Offset: 0x000128D6
		public override int EndRead(IAsyncResult asyncResult)
		{
			if (!this.CanRead)
			{
				throw new NotSupportedException(SR.GetString("WSE2169"));
			}
			return this.stream.EndRead(asyncResult);
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x000138FC File Offset: 0x000128FC
		public override void EndWrite(IAsyncResult asyncResult)
		{
			if (!this.CanWrite)
			{
				throw new NotSupportedException(SR.GetString("WSE2170"));
			}
			this.stream.EndWrite(asyncResult);
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x00013922 File Offset: 0x00012922
		public override void Flush()
		{
			this.stream.Flush();
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x0001392F File Offset: 0x0001292F
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (!this.CanRead)
			{
				throw new NotSupportedException(SR.GetString("WSE2169"));
			}
			return this.stream.Read(buffer, offset, count);
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x00013957 File Offset: 0x00012957
		public override long Seek(long offset, SeekOrigin origin)
		{
			if (!this.CanSeek)
			{
				throw new NotSupportedException(SR.GetString("WSE2173"));
			}
			return this.stream.Seek(offset, origin);
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x0001397E File Offset: 0x0001297E
		public override void SetLength(long value)
		{
			if (!this.CanSeek)
			{
				throw new NotSupportedException(SR.GetString("WSE2173"));
			}
			this.stream.SetLength(value);
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x000139A4 File Offset: 0x000129A4
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (!this.CanWrite)
			{
				throw new NotSupportedException(SR.GetString("WSE2170"));
			}
			this.stream.Write(buffer, offset, count);
		}

		// Token: 0x0400049B RID: 1179
		private Stream stream;
	}
}
