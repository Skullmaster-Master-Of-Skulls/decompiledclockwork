using System;
using System.Data.SqlTypes;

namespace Microsoft.SqlServer.Server
{
	// Token: 0x02000030 RID: 48
	internal sealed class MemoryRecordBuffer : SmiRecordBuffer
	{
		// Token: 0x06000174 RID: 372 RVA: 0x001DAE28 File Offset: 0x001DA228
		internal MemoryRecordBuffer(SmiMetaData[] metaData)
		{
			this._buffer = new SqlRecordBuffer[metaData.Length];
			for (int i = 0; i < this._buffer.Length; i++)
			{
				this._buffer[i] = new SqlRecordBuffer(metaData[i]);
			}
		}

		// Token: 0x06000175 RID: 373 RVA: 0x001DAE78 File Offset: 0x001DA278
		public override bool IsDBNull(SmiEventSink sink, int ordinal)
		{
			return this._buffer[ordinal].IsNull;
		}

		// Token: 0x06000176 RID: 374 RVA: 0x001DAE98 File Offset: 0x001DA298
		public override SmiMetaData GetVariantType(SmiEventSink sink, int ordinal)
		{
			return this._buffer[ordinal].VariantType;
		}

		// Token: 0x06000177 RID: 375 RVA: 0x001DAEB8 File Offset: 0x001DA2B8
		public override bool GetBoolean(SmiEventSink sink, int ordinal)
		{
			return this._buffer[ordinal].Boolean;
		}

		// Token: 0x06000178 RID: 376 RVA: 0x001DAED8 File Offset: 0x001DA2D8
		public override byte GetByte(SmiEventSink sink, int ordinal)
		{
			return this._buffer[ordinal].Byte;
		}

		// Token: 0x06000179 RID: 377 RVA: 0x001DAEF8 File Offset: 0x001DA2F8
		public override long GetBytesLength(SmiEventSink sink, int ordinal)
		{
			return this._buffer[ordinal].BytesLength;
		}

		// Token: 0x0600017A RID: 378 RVA: 0x001DAF18 File Offset: 0x001DA318
		public override int GetBytes(SmiEventSink sink, int ordinal, long fieldOffset, byte[] buffer, int bufferOffset, int length)
		{
			return this._buffer[ordinal].GetBytes(fieldOffset, buffer, bufferOffset, length);
		}

		// Token: 0x0600017B RID: 379 RVA: 0x001DAF48 File Offset: 0x001DA348
		public override long GetCharsLength(SmiEventSink sink, int ordinal)
		{
			return this._buffer[ordinal].CharsLength;
		}

		// Token: 0x0600017C RID: 380 RVA: 0x001DAF68 File Offset: 0x001DA368
		public override int GetChars(SmiEventSink sink, int ordinal, long fieldOffset, char[] buffer, int bufferOffset, int length)
		{
			return this._buffer[ordinal].GetChars(fieldOffset, buffer, bufferOffset, length);
		}

		// Token: 0x0600017D RID: 381 RVA: 0x001DAF98 File Offset: 0x001DA398
		public override string GetString(SmiEventSink sink, int ordinal)
		{
			return this._buffer[ordinal].String;
		}

		// Token: 0x0600017E RID: 382 RVA: 0x001DAFB8 File Offset: 0x001DA3B8
		public override short GetInt16(SmiEventSink sink, int ordinal)
		{
			return this._buffer[ordinal].Int16;
		}

		// Token: 0x0600017F RID: 383 RVA: 0x001DAFD8 File Offset: 0x001DA3D8
		public override int GetInt32(SmiEventSink sink, int ordinal)
		{
			return this._buffer[ordinal].Int32;
		}

		// Token: 0x06000180 RID: 384 RVA: 0x001DAFF8 File Offset: 0x001DA3F8
		public override long GetInt64(SmiEventSink sink, int ordinal)
		{
			return this._buffer[ordinal].Int64;
		}

		// Token: 0x06000181 RID: 385 RVA: 0x001DB018 File Offset: 0x001DA418
		public override float GetSingle(SmiEventSink sink, int ordinal)
		{
			return this._buffer[ordinal].Single;
		}

		// Token: 0x06000182 RID: 386 RVA: 0x001DB038 File Offset: 0x001DA438
		public override double GetDouble(SmiEventSink sink, int ordinal)
		{
			return this._buffer[ordinal].Double;
		}

		// Token: 0x06000183 RID: 387 RVA: 0x001DB058 File Offset: 0x001DA458
		public override SqlDecimal GetSqlDecimal(SmiEventSink sink, int ordinal)
		{
			return this._buffer[ordinal].SqlDecimal;
		}

		// Token: 0x06000184 RID: 388 RVA: 0x001DB078 File Offset: 0x001DA478
		public override DateTime GetDateTime(SmiEventSink sink, int ordinal)
		{
			return this._buffer[ordinal].DateTime;
		}

		// Token: 0x06000185 RID: 389 RVA: 0x001DB098 File Offset: 0x001DA498
		public override Guid GetGuid(SmiEventSink sink, int ordinal)
		{
			return this._buffer[ordinal].Guid;
		}

		// Token: 0x06000186 RID: 390 RVA: 0x001DB0B8 File Offset: 0x001DA4B8
		public override TimeSpan GetTimeSpan(SmiEventSink sink, int ordinal)
		{
			return this._buffer[ordinal].TimeSpan;
		}

		// Token: 0x06000187 RID: 391 RVA: 0x001DB0D8 File Offset: 0x001DA4D8
		public override DateTimeOffset GetDateTimeOffset(SmiEventSink sink, int ordinal)
		{
			return this._buffer[ordinal].DateTimeOffset;
		}

		// Token: 0x06000188 RID: 392 RVA: 0x001DB0F8 File Offset: 0x001DA4F8
		public override void SetDBNull(SmiEventSink sink, int ordinal)
		{
			this._buffer[ordinal].SetNull();
		}

		// Token: 0x06000189 RID: 393 RVA: 0x001DB118 File Offset: 0x001DA518
		public override void SetBoolean(SmiEventSink sink, int ordinal, bool value)
		{
			this._buffer[ordinal].Boolean = value;
		}

		// Token: 0x0600018A RID: 394 RVA: 0x001DB138 File Offset: 0x001DA538
		public override void SetByte(SmiEventSink sink, int ordinal, byte value)
		{
			this._buffer[ordinal].Byte = value;
		}

		// Token: 0x0600018B RID: 395 RVA: 0x001DB158 File Offset: 0x001DA558
		public override int SetBytes(SmiEventSink sink, int ordinal, long fieldOffset, byte[] buffer, int bufferOffset, int length)
		{
			return this._buffer[ordinal].SetBytes(fieldOffset, buffer, bufferOffset, length);
		}

		// Token: 0x0600018C RID: 396 RVA: 0x001DB188 File Offset: 0x001DA588
		public override void SetBytesLength(SmiEventSink sink, int ordinal, long length)
		{
			this._buffer[ordinal].BytesLength = length;
		}

		// Token: 0x0600018D RID: 397 RVA: 0x001DB1A8 File Offset: 0x001DA5A8
		public override int SetChars(SmiEventSink sink, int ordinal, long fieldOffset, char[] buffer, int bufferOffset, int length)
		{
			return this._buffer[ordinal].SetChars(fieldOffset, buffer, bufferOffset, length);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x001DB1D8 File Offset: 0x001DA5D8
		public override void SetCharsLength(SmiEventSink sink, int ordinal, long length)
		{
			this._buffer[ordinal].CharsLength = length;
		}

		// Token: 0x0600018F RID: 399 RVA: 0x001DB1F8 File Offset: 0x001DA5F8
		public override void SetString(SmiEventSink sink, int ordinal, string value, int offset, int length)
		{
			this._buffer[ordinal].String = value.Substring(offset, length);
		}

		// Token: 0x06000190 RID: 400 RVA: 0x001DB228 File Offset: 0x001DA628
		public override void SetInt16(SmiEventSink sink, int ordinal, short value)
		{
			this._buffer[ordinal].Int16 = value;
		}

		// Token: 0x06000191 RID: 401 RVA: 0x001DB248 File Offset: 0x001DA648
		public override void SetInt32(SmiEventSink sink, int ordinal, int value)
		{
			this._buffer[ordinal].Int32 = value;
		}

		// Token: 0x06000192 RID: 402 RVA: 0x001DB268 File Offset: 0x001DA668
		public override void SetInt64(SmiEventSink sink, int ordinal, long value)
		{
			this._buffer[ordinal].Int64 = value;
		}

		// Token: 0x06000193 RID: 403 RVA: 0x001DB288 File Offset: 0x001DA688
		public override void SetSingle(SmiEventSink sink, int ordinal, float value)
		{
			this._buffer[ordinal].Single = value;
		}

		// Token: 0x06000194 RID: 404 RVA: 0x001DB2A8 File Offset: 0x001DA6A8
		public override void SetDouble(SmiEventSink sink, int ordinal, double value)
		{
			this._buffer[ordinal].Double = value;
		}

		// Token: 0x06000195 RID: 405 RVA: 0x001DB2C8 File Offset: 0x001DA6C8
		public override void SetSqlDecimal(SmiEventSink sink, int ordinal, SqlDecimal value)
		{
			this._buffer[ordinal].SqlDecimal = value;
		}

		// Token: 0x06000196 RID: 406 RVA: 0x001DB2E8 File Offset: 0x001DA6E8
		public override void SetDateTime(SmiEventSink sink, int ordinal, DateTime value)
		{
			this._buffer[ordinal].DateTime = value;
		}

		// Token: 0x06000197 RID: 407 RVA: 0x001DB308 File Offset: 0x001DA708
		public override void SetGuid(SmiEventSink sink, int ordinal, Guid value)
		{
			this._buffer[ordinal].Guid = value;
		}

		// Token: 0x06000198 RID: 408 RVA: 0x001DB328 File Offset: 0x001DA728
		public override void SetTimeSpan(SmiEventSink sink, int ordinal, TimeSpan value)
		{
			this._buffer[ordinal].TimeSpan = value;
		}

		// Token: 0x06000199 RID: 409 RVA: 0x001DB348 File Offset: 0x001DA748
		public override void SetDateTimeOffset(SmiEventSink sink, int ordinal, DateTimeOffset value)
		{
			this._buffer[ordinal].DateTimeOffset = value;
		}

		// Token: 0x0600019A RID: 410 RVA: 0x001DB368 File Offset: 0x001DA768
		public override void SetVariantMetaData(SmiEventSink sink, int ordinal, SmiMetaData metaData)
		{
			this._buffer[ordinal].VariantType = metaData;
		}

		// Token: 0x04000571 RID: 1393
		private SqlRecordBuffer[] _buffer;
	}
}
