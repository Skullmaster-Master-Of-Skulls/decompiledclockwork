using System;
using System.IO;

namespace Microsoft.Web.Services3.Messaging.Framing
{
	// Token: 0x02000091 RID: 145
	internal class FramingStream : Stream
	{
		// Token: 0x06000496 RID: 1174 RVA: 0x000134E3 File Offset: 0x000124E3
		internal FramingStream(FramingRecord dimeRecord)
		{
			this._dimeRecord = dimeRecord;
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x000134F2 File Offset: 0x000124F2
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int size, AsyncCallback callback, object state)
		{
			throw new NotSupportedException(SR.GetString("WSE2154"));
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x00013503 File Offset: 0x00012503
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int size, AsyncCallback callback, object state)
		{
			throw new NotSupportedException(SR.GetString("WSE2155"));
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000499 RID: 1177 RVA: 0x00013514 File Offset: 0x00012514
		public override bool CanRead
		{
			get
			{
				return this._dimeRecord.CanRead;
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x00013521 File Offset: 0x00012521
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x0600049B RID: 1179 RVA: 0x00013524 File Offset: 0x00012524
		public override bool CanWrite
		{
			get
			{
				return this._dimeRecord.CanWrite;
			}
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x00013531 File Offset: 0x00012531
		public override void Close()
		{
			this._dimeRecord.Close(false);
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x0001353F File Offset: 0x0001253F
		public override int EndRead(IAsyncResult asyncResult)
		{
			throw new NotSupportedException(SR.GetString("WSE2156"));
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x00013550 File Offset: 0x00012550
		public override void EndWrite(IAsyncResult asyncResult)
		{
			throw new NotSupportedException(SR.GetString("WSE2157"));
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x00013561 File Offset: 0x00012561
		public override void Flush()
		{
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060004A0 RID: 1184 RVA: 0x00013563 File Offset: 0x00012563
		public override long Length
		{
			get
			{
				throw new NotSupportedException(SR.GetString("WSE2158"));
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060004A1 RID: 1185 RVA: 0x00013574 File Offset: 0x00012574
		// (set) Token: 0x060004A2 RID: 1186 RVA: 0x00013585 File Offset: 0x00012585
		public override long Position
		{
			get
			{
				throw new NotSupportedException(SR.GetString("WSE2159"));
			}
			set
			{
				throw new NotSupportedException(SR.GetString("WSE2160"));
			}
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x00013596 File Offset: 0x00012596
		public override int Read(byte[] buffer, int offset, int count)
		{
			return this._dimeRecord.ReadBody(buffer, offset, count);
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x000135A6 File Offset: 0x000125A6
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException(SR.GetString("WSE2161"));
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x000135B7 File Offset: 0x000125B7
		public override void SetLength(long value)
		{
			throw new NotSupportedException(SR.GetString("WSE2162"));
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x000135C8 File Offset: 0x000125C8
		public override void Write(byte[] buffer, int offset, int count)
		{
			this._dimeRecord.WriteBody(buffer, offset, count);
		}

		// Token: 0x0400048D RID: 1165
		private FramingRecord _dimeRecord;
	}
}
