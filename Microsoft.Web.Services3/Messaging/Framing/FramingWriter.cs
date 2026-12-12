using System;
using System.IO;

namespace Microsoft.Web.Services3.Messaging.Framing
{
	// Token: 0x02000093 RID: 147
	public class FramingWriter
	{
		// Token: 0x060004A7 RID: 1191 RVA: 0x000135D8 File Offset: 0x000125D8
		public FramingWriter(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			if (!stream.CanWrite)
			{
				throw new ArgumentException(SR.GetString("WSE343"));
			}
			this._stream = stream;
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x0001362C File Offset: 0x0001262C
		public FramingRecord NewRecord()
		{
			return this.NewRecord("urn:uuid:" + Guid.NewGuid().ToString(), "application/octet-stream", FramingTypeFormat.MediaType, -1);
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x00013664 File Offset: 0x00012664
		public FramingRecord NewRecord(string id, string type, FramingTypeFormat typeFormat)
		{
			return this.NewRecord(id, type, typeFormat, -1);
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00013670 File Offset: 0x00012670
		public FramingRecord NewRecord(string id, string type, FramingTypeFormat typeFormat, int contentLength)
		{
			return this.CreateRecord(id, type, typeFormat, contentLength, false);
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x00013680 File Offset: 0x00012680
		public FramingRecord LastRecord()
		{
			return this.LastRecord("urn:uuid:" + Guid.NewGuid().ToString(), "application/octet-stream", FramingTypeFormat.MediaType, -1);
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x000136B8 File Offset: 0x000126B8
		public FramingRecord LastRecord(string id, string type, FramingTypeFormat typeFormat)
		{
			return this.LastRecord(id, type, typeFormat, -1);
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x000136C4 File Offset: 0x000126C4
		public FramingRecord LastRecord(string id, string type, FramingTypeFormat typeFormat, int contentLength)
		{
			return this.CreateRecord(id, type, typeFormat, contentLength, true);
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x000136D4 File Offset: 0x000126D4
		private FramingRecord CreateRecord(string id, string type, FramingTypeFormat typeFormat, int contentLength, bool lastRecord)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (this._closed)
			{
				throw new InvalidOperationException(SR.GetString("WSE344"));
			}
			if (this._lastRecordSeen)
			{
				throw new InvalidOperationException(SR.GetString("WSE303"));
			}
			if (this._currentRecord != null)
			{
				this._currentRecord.Close(false);
			}
			this._currentRecord = new FramingRecord(this._stream, id, type, typeFormat, this._messageBegin, contentLength, this._chunkSize, lastRecord);
			this._messageBegin = false;
			return this._currentRecord;
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060004AF RID: 1199 RVA: 0x00013764 File Offset: 0x00012764
		// (set) Token: 0x060004B0 RID: 1200 RVA: 0x0001376C File Offset: 0x0001276C
		public int ChunkSize
		{
			get
			{
				return this._chunkSize;
			}
			set
			{
				if (value <= 0)
				{
					throw new ArgumentException(SR.GetString("WSE345"));
				}
				this._chunkSize = value;
			}
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00013789 File Offset: 0x00012789
		public void Close()
		{
			if (!this._closed)
			{
				if (this._currentRecord != null)
				{
					this._currentRecord.Close(true);
					this._currentRecord = null;
				}
				this._closed = true;
			}
		}

		// Token: 0x04000494 RID: 1172
		private const int DefaultChunkSize = 2147483647;

		// Token: 0x04000495 RID: 1173
		private Stream _stream;

		// Token: 0x04000496 RID: 1174
		private FramingRecord _currentRecord;

		// Token: 0x04000497 RID: 1175
		private bool _closed;

		// Token: 0x04000498 RID: 1176
		private bool _messageBegin = true;

		// Token: 0x04000499 RID: 1177
		private bool _lastRecordSeen;

		// Token: 0x0400049A RID: 1178
		private int _chunkSize = int.MaxValue;
	}
}
