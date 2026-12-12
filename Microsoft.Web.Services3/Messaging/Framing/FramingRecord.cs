using System;
using System.IO;
using System.Text;

namespace Microsoft.Web.Services3.Messaging.Framing
{
	// Token: 0x0200008F RID: 143
	public class FramingRecord
	{
		// Token: 0x06000474 RID: 1140 RVA: 0x0001244A File Offset: 0x0001144A
		internal FramingRecord(Stream stream)
			: this(stream, -1)
		{
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x00012454 File Offset: 0x00011454
		internal FramingRecord(Stream stream, int maxRecordLength)
		{
			this.m_id = string.Empty;
			this.m_type = string.Empty;
			this._maxRecordLength = -1;
			base..ctor();
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			if (!stream.CanRead)
			{
				throw new ArgumentException(SR.GetString("WSE321"), "stream");
			}
			if (maxRecordLength <= 0 && maxRecordLength != -1)
			{
				throw new ArgumentOutOfRangeException("maxRecordLength");
			}
			this._mode = FileAccess.Read;
			this._stream = stream;
			this._maxRecordLength = maxRecordLength;
			this._totalBytesRead = ((maxRecordLength == -1) ? (-1) : 0);
			this.ReadHeader();
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x000124EC File Offset: 0x000114EC
		internal FramingRecord(Stream stream, string id, string type, FramingTypeFormat typeFormat, bool beginOfMessage, int contentLength, int chunkSize, bool endOfMessage)
		{
			this.m_id = string.Empty;
			this.m_type = string.Empty;
			this._maxRecordLength = -1;
			base..ctor();
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (!stream.CanWrite)
			{
				throw new ArgumentException(SR.GetString("WSE322"), "stream");
			}
			if (contentLength < -1)
			{
				throw new ArgumentException(SR.GetString("WSE325"), "contentLength");
			}
			this.SetType(type, typeFormat);
			this._mode = FileAccess.Write;
			this._stream = stream;
			this.m_id = ((id == null) ? string.Empty : id);
			this.m_beginOfMessage = beginOfMessage;
			this.m_endOfMessage = endOfMessage;
			this.m_contentLength = contentLength;
			this.m_chunked = contentLength == -1 || contentLength > chunkSize;
			this.m_firstChunk = this.m_chunked;
			this.m_chunkSize = chunkSize;
			if (this.m_chunked && typeFormat == FramingTypeFormat.Unchanged)
			{
				throw new ArgumentException(SR.GetString("WSE320"), "typeFormat");
			}
			this.m_bytesReadWritten = 0;
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x000125FF File Offset: 0x000115FF
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x0001260E File Offset: 0x0001160E
		private void Dispose(bool isDisposing)
		{
			if (!this.disposed && isDisposing)
			{
				this._payloadStream.Dispose();
				this._payloadBufferStream.Dispose();
			}
			this.disposed = true;
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000479 RID: 1145 RVA: 0x00012638 File Offset: 0x00011638
		public Stream BodyStream
		{
			get
			{
				if (this._payloadStream == null)
				{
					this._payloadStream = new FramingStream(this);
				}
				return this._payloadStream;
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x00012654 File Offset: 0x00011654
		internal bool CanRead
		{
			get
			{
				return this._mode == FileAccess.Read && !this.m_closed;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600047B RID: 1147 RVA: 0x00012670 File Offset: 0x00011670
		internal bool CanWrite
		{
			get
			{
				return this._mode == FileAccess.Write && !this.m_closed;
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x0001268C File Offset: 0x0001168C
		public bool Chunked
		{
			get
			{
				if (this.CanWrite)
				{
					throw new InvalidOperationException(SR.GetString("WSE326"));
				}
				return this.m_chunked;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x0600047D RID: 1149 RVA: 0x000126AC File Offset: 0x000116AC
		// (set) Token: 0x0600047E RID: 1150 RVA: 0x000126B4 File Offset: 0x000116B4
		public int ChunkSize
		{
			get
			{
				return this.m_chunkSize;
			}
			set
			{
				if (value <= 0)
				{
					throw new ArgumentException(SR.GetString("WSE327"));
				}
				if (!this.m_chunked && this.m_headerWritten)
				{
					throw new InvalidOperationException(SR.GetString("WSE302"));
				}
				if (this.m_closed)
				{
					throw new InvalidOperationException(SR.GetString("WSE301"));
				}
				if (this.m_contentLength > value)
				{
					this.m_chunked = true;
					this.m_firstChunk = this.m_chunked;
				}
				if (this._payloadBufferStream != null)
				{
					this.WriteChunkedPayload(false, this.m_endOfMessage);
					this._payloadBufferStream = null;
				}
				this.m_chunkSize = value;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x0600047F RID: 1151 RVA: 0x0001274C File Offset: 0x0001174C
		public int ContentLength
		{
			get
			{
				if (!this.m_chunked)
				{
					return this.m_contentLength;
				}
				return -1;
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000480 RID: 1152 RVA: 0x0001275E File Offset: 0x0001175E
		public bool MessageBegin
		{
			get
			{
				if (this.CanWrite)
				{
					throw new InvalidOperationException(SR.GetString("WSE326"));
				}
				return this.m_beginOfMessage;
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000481 RID: 1153 RVA: 0x0001277E File Offset: 0x0001177E
		public bool MessageEnd
		{
			get
			{
				if (this.CanWrite)
				{
					throw new InvalidOperationException(SR.GetString("WSE326"));
				}
				return this.m_endOfMessage;
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000482 RID: 1154 RVA: 0x0001279E File Offset: 0x0001179E
		internal int TotalBytesRead
		{
			get
			{
				return this._totalBytesRead;
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000483 RID: 1155 RVA: 0x000127A6 File Offset: 0x000117A6
		public string Type
		{
			get
			{
				return this.m_type;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000484 RID: 1156 RVA: 0x000127AE File Offset: 0x000117AE
		public FramingTypeFormat TypeFormat
		{
			get
			{
				return this.m_typeFormat;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000485 RID: 1157 RVA: 0x000127B6 File Offset: 0x000117B6
		public string Id
		{
			get
			{
				return this.m_id;
			}
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x000127BE File Offset: 0x000117BE
		public void Close()
		{
			this.Close(this.m_endOfMessage);
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x000127CC File Offset: 0x000117CC
		internal void Close(bool endOfMessage)
		{
			if (!this.m_closed)
			{
				this.m_closed = true;
				if (this._mode == FileAccess.Read)
				{
					if (this.m_bytesReadWritten != this.m_contentLength)
					{
						throw new FramingFormatException(SR.GetString("WSE350", new object[] { this.m_id, this.m_contentLength }));
					}
					if (!endOfMessage)
					{
						return;
					}
				}
				else if (this._mode == FileAccess.Write)
				{
					if (this.m_chunked)
					{
						this.WriteChunkedPayload(true, endOfMessage);
						return;
					}
					if (endOfMessage && !this.m_endOfMessage)
					{
						this.WriteMessageEndRecord();
						return;
					}
					if (this.m_contentLength == 0)
					{
						this.WriteHeader(true, 0L);
						return;
					}
				}
			}
			else if (endOfMessage && !this.m_endOfMessage && this._mode == FileAccess.Write)
			{
				this.WriteMessageEndRecord();
			}
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x00012890 File Offset: 0x00011890
		internal void ReadHeader()
		{
			byte[] array = new byte[12];
			this.ForceRead(this._stream, array, 12);
			this.UpdateTotalBytesRead(12);
			byte b = array[0] & 248;
			if (b != 8)
			{
				throw new FramingFormatException(SR.GetString("WSE306", new object[]
				{
					b >> 3,
					1
				}));
			}
			FramingRecord.FlagsEnum flagsEnum = (FramingRecord.FlagsEnum)(array[0] & 7);
			this.m_chunked = (byte)(flagsEnum & FramingRecord.FlagsEnum.ChunkFlag) != 0;
			this.m_beginOfMessage = (byte)(flagsEnum & FramingRecord.FlagsEnum.MessageBegin) != 0;
			this.m_endOfMessage = (byte)(flagsEnum & FramingRecord.FlagsEnum.MessageEnd) != 0;
			FramingTypeFormat framingTypeFormat = (FramingTypeFormat)(array[1] & 240);
			if (framingTypeFormat != FramingTypeFormat.Unchanged)
			{
				this.m_typeFormat = framingTypeFormat;
			}
			int num = (int)(array[1] & 15);
			if (num != 0)
			{
				throw new FramingFormatException(SR.GetString("WSE305"));
			}
			int num2 = ((int)array[2] << 8) + (int)array[3];
			int num3 = ((int)array[4] << 8) + (int)array[5];
			int num4 = ((int)array[6] << 8) + (int)array[7];
			this.m_contentLength = (int)array[8] << 24;
			this.m_contentLength += (int)array[9] << 16;
			this.m_contentLength += (int)array[10] << 8;
			this.m_contentLength += (int)array[11];
			this.m_chunkSize = this.m_contentLength;
			if (num2 > 0)
			{
				array = new byte[num2 + ((num2 % 4 > 0) ? (4 - num2 % 4) : 0)];
				this.ForceRead(this._stream, array, array.Length);
				for (int i = num2; i < array.Length; i++)
				{
					if (array[i] != 0)
					{
						throw new FramingFormatException(SR.GetString("WSE346", new object[] { array[i] }));
					}
				}
				this.UpdateTotalBytesRead(array.Length);
			}
			string text = string.Empty;
			if (num3 != 0)
			{
				array = new byte[num3 + ((num3 % 4 > 0) ? (4 - num3 % 4) : 0)];
				this.ForceRead(this._stream, array, array.Length);
				for (int j = num3; j < array.Length; j++)
				{
					if (array[j] != 0)
					{
						throw new FramingFormatException(SR.GetString("WSE347", new object[] { array[j] }));
					}
				}
				this.m_id = Encoding.ASCII.GetString(array, 0, num3);
				text = this.m_id;
				this.UpdateTotalBytesRead(array.Length);
			}
			string text2 = string.Empty;
			if (num4 != 0)
			{
				array = new byte[num4 + ((num4 % 4 > 0) ? (4 - num4 % 4) : 0)];
				this.ForceRead(this._stream, array, array.Length);
				for (int k = num4; k < array.Length; k++)
				{
					if (array[k] != 0)
					{
						throw new FramingFormatException(SR.GetString("WSE348", new object[] { array[k] }));
					}
				}
				this.m_type = Encoding.ASCII.GetString(array, 0, num4);
				text2 = this.m_type;
				this.UpdateTotalBytesRead(array.Length);
			}
			this.UpdateTotalBytesRead(this.m_contentLength);
			this.CheckValid(text2, text, framingTypeFormat);
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00012B9C File Offset: 0x00011B9C
		private void CheckValid(string type, string id, FramingTypeFormat typeFormat)
		{
			if (typeFormat <= FramingTypeFormat.MediaType)
			{
				if (typeFormat == FramingTypeFormat.Unchanged || typeFormat == FramingTypeFormat.MediaType)
				{
					goto IL_00A5;
				}
			}
			else if (typeFormat != FramingTypeFormat.AbsoluteUri)
			{
				if (typeFormat != FramingTypeFormat.Unknown)
				{
					if (typeFormat == FramingTypeFormat.None)
					{
						if ((type != null && type.Length != 0) || this.m_contentLength != 0)
						{
							throw new FramingFormatException(SR.GetString("WSE307"));
						}
						goto IL_00A5;
					}
				}
				else
				{
					if (type != null && type.Length != 0)
					{
						throw new FramingFormatException(SR.GetString("WSE308"));
					}
					goto IL_00A5;
				}
			}
			else
			{
				if (!GxaUri.IsAbsoluteUri(new Uri(type)))
				{
					throw new FramingFormatException(SR.GetString("WSE310"));
				}
				goto IL_00A5;
			}
			throw new FramingFormatException(SR.GetString("WSE304", new object[] { typeFormat }));
			IL_00A5:
			if (!this.m_chunked || this.m_startedChunk)
			{
				if (this.m_chunked)
				{
					if (this.m_endOfMessage)
					{
						throw new FramingFormatException(SR.GetString("WSE312"));
					}
					if (type != null && type.Length != 0)
					{
						throw new FramingFormatException(SR.GetString("WSE309"));
					}
					if (id != null && id.Length != 0)
					{
						throw new FramingFormatException(SR.GetString("WSE318"));
					}
					if (typeFormat != FramingTypeFormat.Unchanged)
					{
						throw new FramingFormatException(SR.GetString("WSE317"));
					}
				}
				else if (this.m_startedChunk)
				{
					if (type != null && type.Length != 0)
					{
						throw new FramingFormatException(SR.GetString("WSE316"));
					}
					if (id != null && id.Length != 0)
					{
						throw new FramingFormatException(SR.GetString("WSE315"));
					}
					if (typeFormat != FramingTypeFormat.Unchanged)
					{
						throw new FramingFormatException(SR.GetString("WSE314"));
					}
					this.m_startedChunk = false;
					return;
				}
				else if (typeFormat == FramingTypeFormat.Unchanged)
				{
					throw new FramingFormatException(SR.GetString("WSE311"));
				}
				return;
			}
			if (typeFormat == FramingTypeFormat.Unchanged)
			{
				throw new FramingFormatException(SR.GetString("WSE320"));
			}
			if (this.m_endOfMessage)
			{
				throw new FramingFormatException(SR.GetString("WSE319"));
			}
			this.m_startedChunk = true;
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00012D68 File Offset: 0x00011D68
		private void ForceRead(Stream stream, byte[] buffer, int length)
		{
			int num;
			for (int i = 0; i < length; i += num)
			{
				num = stream.Read(buffer, i, length - i);
				if (num == 0)
				{
					throw new FramingFormatException(SR.GetString("WSE342"));
				}
			}
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00012DA0 File Offset: 0x00011DA0
		internal int ReadBody(byte[] buffer, int offset, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (this.m_closed)
			{
				throw new InvalidOperationException(SR.GetString("WSE338"));
			}
			if (this._mode != FileAccess.Read)
			{
				throw new InvalidOperationException(SR.GetString("WSE341"));
			}
			int num = 0;
			int num2 = this.m_contentLength - this.m_bytesReadWritten;
			if (this.m_chunked && num2 == 0)
			{
				do
				{
					this.ReadHeader();
				}
				while (this.m_contentLength == 0 && this.m_chunked);
				num2 = this.m_contentLength;
				this.m_bytesReadWritten = 0;
			}
			if (num2 > 0)
			{
				num = this._stream.Read(buffer, offset, (num2 < count) ? num2 : count);
				this.m_bytesReadWritten += num;
				if (this.m_bytesReadWritten == this.m_contentLength)
				{
					this.ReadPadding(this._stream, this.m_bytesReadWritten);
				}
			}
			return num;
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x00012E94 File Offset: 0x00011E94
		internal void SetType(string type, FramingTypeFormat typeFormat)
		{
			if (typeFormat <= FramingTypeFormat.MediaType)
			{
				if (typeFormat == FramingTypeFormat.Unchanged)
				{
					throw new ArgumentException(SR.GetString("WSE335"), "typeFormat");
				}
				if (typeFormat == FramingTypeFormat.MediaType)
				{
					if (type == null || type.Length == 0)
					{
						throw new ArgumentException(SR.GetString("WSE336"), "type");
					}
				}
			}
			else
			{
				if (typeFormat != FramingTypeFormat.AbsoluteUri)
				{
					if (typeFormat == FramingTypeFormat.Unknown)
					{
						goto IL_00AD;
					}
					if (typeFormat != FramingTypeFormat.None)
					{
						goto IL_00AD;
					}
				}
				else
				{
					try
					{
						new Uri(type);
						goto IL_00AD;
					}
					catch (Exception ex)
					{
						throw new ArgumentException(SR.GetString("WSE334", new object[] { type }), "type", ex);
					}
				}
				if (type != null && type.Length != 0)
				{
					throw new ArgumentException(SR.GetString("WSE337"), "type");
				}
			}
			IL_00AD:
			this.m_typeFormat = typeFormat;
			this.m_type = type;
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00012F6C File Offset: 0x00011F6C
		internal void WriteHeader(bool endOfRecord, long contentLength)
		{
			FramingRecord.FlagsEnum flagsEnum = (FramingRecord.FlagsEnum)0;
			if (this.m_chunked && !endOfRecord)
			{
				flagsEnum = FramingRecord.FlagsEnum.ChunkFlag;
			}
			if (this.m_beginOfMessage)
			{
				flagsEnum |= FramingRecord.FlagsEnum.MessageBegin;
				this.m_beginOfMessage = false;
			}
			if (this.m_endOfMessage && endOfRecord)
			{
				flagsEnum |= FramingRecord.FlagsEnum.MessageEnd;
			}
			string text = this.m_type;
			FramingTypeFormat framingTypeFormat;
			string text2;
			if (!this.m_chunked || this.m_firstChunk)
			{
				framingTypeFormat = this.m_typeFormat;
				text2 = this.m_id;
			}
			else
			{
				framingTypeFormat = FramingTypeFormat.Unchanged;
				text2 = string.Empty;
				text = null;
			}
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			if (text2 != null && (num3 = text2.Length) > 0)
			{
				num = FramingRecord.PaddedCount(Encoding.ASCII.GetByteCount(text2));
				if (num > 65535)
				{
					throw new FramingFormatException(SR.GetString("WSE332"));
				}
			}
			if (text != null && (num4 = text.Length) > 0)
			{
				num2 = FramingRecord.PaddedCount(Encoding.ASCII.GetByteCount(text));
				if (num2 > 65535)
				{
					throw new FramingFormatException(SR.GetString("WSE333"));
				}
			}
			int num5 = 12 + num + num2;
			byte[] array = new byte[num5];
			array[0] = (byte)((FramingRecord.FlagsEnum)8 | flagsEnum);
			array[1] = (byte)framingTypeFormat;
			array[2] = 0;
			array[3] = 0;
			if (num > 0)
			{
				Encoding.ASCII.GetBytes(this.m_id, 0, num3, array, 12);
				byte[] array2 = array;
				int num6 = 4;
				array2[num6] |= (byte)(num3 >> 8);
				array[5] = (byte)num3;
			}
			if (num2 > 0)
			{
				Encoding.ASCII.GetBytes(this.m_type, 0, num4, array, 12 + num);
				byte[] array3 = array;
				int num7 = 6;
				array3[num7] |= (byte)(num4 >> 8);
				array[7] = (byte)num4;
			}
			if (contentLength > 0L)
			{
				array[8] = (byte)(contentLength >> 24);
				array[9] = (byte)(contentLength >> 16);
				array[10] = (byte)(contentLength >> 8);
				array[11] = (byte)contentLength;
			}
			this._stream.Write(array, 0, num5);
			this.m_firstChunk = false;
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x0001314C File Offset: 0x0001214C
		private static int PaddedCount(int byteCount)
		{
			int num = byteCount % 4;
			return byteCount + ((num > 0) ? (4 - num) : 0);
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x0001316C File Offset: 0x0001216C
		internal void WriteMessageEndRecord()
		{
			this._stream.WriteByte(10);
			this._stream.WriteByte(64);
			for (int i = 0; i < 10; i++)
			{
				this._stream.WriteByte(0);
			}
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x000131AC File Offset: 0x000121AC
		internal void WriteBody(byte[] buffer, int offset, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (this.m_closed)
			{
				throw new InvalidOperationException(SR.GetString("WSE338"));
			}
			if (this._mode != FileAccess.Write)
			{
				throw new InvalidOperationException(SR.GetString("WSE339"));
			}
			if (this.m_chunked)
			{
				if (this.m_contentLength != -1 && this.m_bytesReadWritten + count > this.m_contentLength)
				{
					throw new InvalidOperationException(SR.GetString("WSE340"));
				}
				if (this._payloadBufferStream == null)
				{
					this._payloadBufferStream = new MemoryStream((this.ChunkSize > count) ? count : this.ChunkSize);
				}
				while (this._payloadBufferStream.Length + (long)count >= (long)this.ChunkSize)
				{
					int num = this.ChunkSize - (int)this._payloadBufferStream.Length;
					this._payloadBufferStream.Write(buffer, offset, num);
					offset += num;
					count -= num;
					this.m_bytesReadWritten += num;
					this.WriteChunkedPayload(false, this.m_endOfMessage);
				}
				this._payloadBufferStream.Write(buffer, offset, count);
				this.m_bytesReadWritten += count;
				return;
			}
			else
			{
				if (this.m_bytesReadWritten + count > this.m_contentLength)
				{
					throw new InvalidOperationException(SR.GetString("WSE340"));
				}
				if (!this.m_headerWritten)
				{
					this.WriteHeader(true, (long)this.m_contentLength);
					this.m_headerWritten = true;
				}
				this._stream.Write(buffer, offset, count);
				this.m_bytesReadWritten += count;
				if (this.m_bytesReadWritten == this.m_contentLength)
				{
					this.WritePadding(this._stream, this.m_bytesReadWritten);
				}
				return;
			}
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x00013368 File Offset: 0x00012368
		private void WritePadding(Stream stream, int bytesWritten)
		{
			int num = FramingRecord.PaddedCount(bytesWritten) - bytesWritten;
			for (int i = 0; i < num; i++)
			{
				stream.WriteByte(0);
			}
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x00013394 File Offset: 0x00012394
		private void ReadPadding(Stream stream, int bytesRead)
		{
			int num = FramingRecord.PaddedCount(bytesRead) - bytesRead;
			for (int i = 0; i < num; i++)
			{
				int num2 = stream.ReadByte();
				if (num2 != 0)
				{
					throw new FramingFormatException(SR.GetString("WSE349", new object[] { this.m_id, num2 }));
				}
			}
			this.UpdateTotalBytesRead(num);
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x000133F4 File Offset: 0x000123F4
		internal void WriteChunkedPayload(bool endOfRecord, bool endOfMessage)
		{
			if (this._payloadBufferStream != null)
			{
				byte[] buffer = this._payloadBufferStream.GetBuffer();
				this.WriteChunkedPayload(endOfRecord, endOfMessage, buffer, 0, (int)this._payloadBufferStream.Length);
				this._payloadBufferStream.SetLength(0L);
				return;
			}
			this.WriteChunkedPayload(endOfRecord, endOfMessage, null, 0, 0);
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00013444 File Offset: 0x00012444
		internal void WriteChunkedPayload(bool endOfRecord, bool endOfMessage, byte[] bytes, int offset, int count)
		{
			this.m_endOfMessage = endOfMessage;
			this.WriteHeader(endOfRecord, (long)count);
			if (bytes != null)
			{
				this._stream.Write(bytes, offset, count);
				this.WritePadding(this._stream, count);
			}
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x00013478 File Offset: 0x00012478
		private void UpdateTotalBytesRead(int bytesRead)
		{
			if (this._maxRecordLength > 0)
			{
				int num = this._totalBytesRead + bytesRead;
				if (num < 0 || num > this._maxRecordLength)
				{
					throw new FramingFormatException(SR.GetString("WSE352", new object[] { this.Id, num, this._maxRecordLength }));
				}
				this._totalBytesRead = num;
			}
		}

		// Token: 0x0400046F RID: 1135
		private const int BaseHeaderSize = 12;

		// Token: 0x04000470 RID: 1136
		private const int MaxIdTypeLength = 65535;

		// Token: 0x04000471 RID: 1137
		private const int PaddingMultiple = 4;

		// Token: 0x04000472 RID: 1138
		private const byte Version = 8;

		// Token: 0x04000473 RID: 1139
		private const byte VersionMask = 248;

		// Token: 0x04000474 RID: 1140
		private const byte FlagMask = 7;

		// Token: 0x04000475 RID: 1141
		private FileAccess _mode;

		// Token: 0x04000476 RID: 1142
		private Stream _stream;

		// Token: 0x04000477 RID: 1143
		private FramingStream _payloadStream;

		// Token: 0x04000478 RID: 1144
		private MemoryStream _payloadBufferStream;

		// Token: 0x04000479 RID: 1145
		private bool m_chunked;

		// Token: 0x0400047A RID: 1146
		private bool m_firstChunk;

		// Token: 0x0400047B RID: 1147
		private bool m_startedChunk;

		// Token: 0x0400047C RID: 1148
		private bool m_headerWritten;

		// Token: 0x0400047D RID: 1149
		private bool m_beginOfMessage;

		// Token: 0x0400047E RID: 1150
		private bool m_endOfMessage;

		// Token: 0x0400047F RID: 1151
		private bool m_closed;

		// Token: 0x04000480 RID: 1152
		private int m_chunkSize;

		// Token: 0x04000481 RID: 1153
		private string m_id;

		// Token: 0x04000482 RID: 1154
		private string m_type;

		// Token: 0x04000483 RID: 1155
		private FramingTypeFormat m_typeFormat;

		// Token: 0x04000484 RID: 1156
		private int m_contentLength;

		// Token: 0x04000485 RID: 1157
		private int m_bytesReadWritten;

		// Token: 0x04000486 RID: 1158
		private int _totalBytesRead;

		// Token: 0x04000487 RID: 1159
		private int _maxRecordLength;

		// Token: 0x04000488 RID: 1160
		private bool disposed;

		// Token: 0x02000090 RID: 144
		[Flags]
		private enum FlagsEnum : byte
		{
			// Token: 0x0400048A RID: 1162
			MessageBegin = 4,
			// Token: 0x0400048B RID: 1163
			MessageEnd = 2,
			// Token: 0x0400048C RID: 1164
			ChunkFlag = 1
		}
	}
}
