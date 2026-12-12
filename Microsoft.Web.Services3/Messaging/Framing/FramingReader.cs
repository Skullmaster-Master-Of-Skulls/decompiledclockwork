using System;
using System.IO;

namespace Microsoft.Web.Services3.Messaging.Framing
{
	// Token: 0x0200008E RID: 142
	public class FramingReader
	{
		// Token: 0x0600046D RID: 1133 RVA: 0x000121E4 File Offset: 0x000111E4
		public FramingReader(Stream stream)
			: this(stream, -1)
		{
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x000121F0 File Offset: 0x000111F0
		public FramingReader(Stream stream, int maxRequestLength)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			if (!stream.CanRead)
			{
				throw new ArgumentException(SR.GetString("WSE321"));
			}
			if (maxRequestLength <= 0 && maxRequestLength != -1)
			{
				throw new ArgumentOutOfRangeException("maxRequestLength");
			}
			this._stream = stream;
			this._maxRequestLength = maxRequestLength;
			this._totalBytesRead = ((maxRequestLength == -1) ? (-1) : 0);
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x0600046F RID: 1135 RVA: 0x00012258 File Offset: 0x00011258
		public bool CanRead
		{
			get
			{
				return !this._closed && (this._currentRecord == null || !this._currentRecord.MessageEnd);
			}
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x00012280 File Offset: 0x00011280
		public FramingRecord ReadRecord()
		{
			if (this._closed)
			{
				throw new InvalidOperationException(SR.GetString("WSE323"));
			}
			if (this._currentRecord == null)
			{
				this._currentRecord = new FramingRecord(this._stream, this.MaxRecordLength);
				if (!this._currentRecord.MessageBegin)
				{
					throw new FramingFormatException(SR.GetString("WSE328"));
				}
			}
			else
			{
				if (this._currentRecord.MessageEnd)
				{
					return null;
				}
				this._currentRecord.Close();
				this.UpdateTotalBytesRead(this._currentRecord);
				this._currentRecord = new FramingRecord(this._stream, this.MaxRecordLength);
				if (this._currentRecord.MessageBegin)
				{
					throw new FramingFormatException(SR.GetString("WSE330"));
				}
			}
			bool chunked = this._currentRecord.Chunked;
			if (this._currentRecord.TypeFormat == FramingTypeFormat.None && this._currentRecord.MessageEnd)
			{
				this._currentRecord.Close();
				this.UpdateTotalBytesRead(this._currentRecord);
				return null;
			}
			return this._currentRecord;
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000471 RID: 1137 RVA: 0x00012382 File Offset: 0x00011382
		private int MaxRecordLength
		{
			get
			{
				if (this._maxRequestLength != -1)
				{
					return this._maxRequestLength - this._totalBytesRead;
				}
				return -1;
			}
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x0001239C File Offset: 0x0001139C
		public void Close()
		{
			if (!this._closed)
			{
				if (this._currentRecord != null)
				{
					try
					{
						while (!this._currentRecord.MessageEnd)
						{
							if (this.ReadRecord() != null)
							{
								this._currentRecord.BodyStream.Close();
							}
						}
					}
					finally
					{
						if (this._currentRecord != null)
						{
							this._currentRecord.Close();
							this.UpdateTotalBytesRead(this._currentRecord);
							this._currentRecord.BodyStream.Close();
						}
					}
				}
				this._closed = true;
			}
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x0001242C File Offset: 0x0001142C
		private void UpdateTotalBytesRead(FramingRecord record)
		{
			if (this._maxRequestLength > 0)
			{
				this._totalBytesRead += record.TotalBytesRead;
			}
		}

		// Token: 0x0400046A RID: 1130
		private bool _closed;

		// Token: 0x0400046B RID: 1131
		private FramingRecord _currentRecord;

		// Token: 0x0400046C RID: 1132
		private Stream _stream;

		// Token: 0x0400046D RID: 1133
		private int _totalBytesRead;

		// Token: 0x0400046E RID: 1134
		private int _maxRequestLength;
	}
}
