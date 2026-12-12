using System;
using System.Data;

namespace Dapper
{
	// Token: 0x02000049 RID: 73
	internal class WrappedReader : IDataReader, IDisposable, IDataRecord, IWrappedDataReader
	{
		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060002FE RID: 766 RVA: 0x00011A34 File Offset: 0x0000FC34
		public IDataReader Reader
		{
			get
			{
				IDataReader dataReader = this.reader;
				if (dataReader == null)
				{
					throw new ObjectDisposedException(base.GetType().Name);
				}
				return dataReader;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060002FF RID: 767 RVA: 0x00011A54 File Offset: 0x0000FC54
		IDbCommand IWrappedDataReader.Command
		{
			get
			{
				IDbCommand dbCommand = this.cmd;
				if (dbCommand == null)
				{
					throw new ObjectDisposedException(base.GetType().Name);
				}
				return dbCommand;
			}
		}

		// Token: 0x06000300 RID: 768 RVA: 0x00011A74 File Offset: 0x0000FC74
		public WrappedReader(IDbCommand cmd, IDataReader reader)
		{
			this.cmd = cmd;
			this.reader = reader;
		}

		// Token: 0x06000301 RID: 769 RVA: 0x00011A8C File Offset: 0x0000FC8C
		void IDataReader.Close()
		{
			IDataReader dataReader = this.reader;
			if (dataReader == null)
			{
				return;
			}
			dataReader.Close();
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000302 RID: 770 RVA: 0x00011AA4 File Offset: 0x0000FCA4
		int IDataReader.Depth
		{
			get
			{
				return this.Reader.Depth;
			}
		}

		// Token: 0x06000303 RID: 771 RVA: 0x00011AB4 File Offset: 0x0000FCB4
		DataTable IDataReader.GetSchemaTable()
		{
			return this.Reader.GetSchemaTable();
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000304 RID: 772 RVA: 0x00011AC4 File Offset: 0x0000FCC4
		bool IDataReader.IsClosed
		{
			get
			{
				IDataReader dataReader = this.reader;
				return dataReader == null || dataReader.IsClosed;
			}
		}

		// Token: 0x06000305 RID: 773 RVA: 0x00011ADC File Offset: 0x0000FCDC
		bool IDataReader.NextResult()
		{
			return this.Reader.NextResult();
		}

		// Token: 0x06000306 RID: 774 RVA: 0x00011AEC File Offset: 0x0000FCEC
		bool IDataReader.Read()
		{
			return this.Reader.Read();
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000307 RID: 775 RVA: 0x00011AFC File Offset: 0x0000FCFC
		int IDataReader.RecordsAffected
		{
			get
			{
				return this.Reader.RecordsAffected;
			}
		}

		// Token: 0x06000308 RID: 776 RVA: 0x00011B0C File Offset: 0x0000FD0C
		void IDisposable.Dispose()
		{
			IDataReader dataReader = this.reader;
			if (dataReader != null)
			{
				dataReader.Close();
			}
			IDataReader dataReader2 = this.reader;
			if (dataReader2 != null)
			{
				dataReader2.Dispose();
			}
			this.reader = null;
			IDbCommand dbCommand = this.cmd;
			if (dbCommand != null)
			{
				dbCommand.Dispose();
			}
			this.cmd = null;
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000309 RID: 777 RVA: 0x00011B70 File Offset: 0x0000FD70
		int IDataRecord.FieldCount
		{
			get
			{
				return this.Reader.FieldCount;
			}
		}

		// Token: 0x0600030A RID: 778 RVA: 0x00011B80 File Offset: 0x0000FD80
		bool IDataRecord.GetBoolean(int i)
		{
			return this.Reader.GetBoolean(i);
		}

		// Token: 0x0600030B RID: 779 RVA: 0x00011B90 File Offset: 0x0000FD90
		byte IDataRecord.GetByte(int i)
		{
			return this.Reader.GetByte(i);
		}

		// Token: 0x0600030C RID: 780 RVA: 0x00011BA0 File Offset: 0x0000FDA0
		long IDataRecord.GetBytes(int i, long fieldOffset, byte[] buffer, int bufferoffset, int length)
		{
			return this.Reader.GetBytes(i, fieldOffset, buffer, bufferoffset, length);
		}

		// Token: 0x0600030D RID: 781 RVA: 0x00011BC4 File Offset: 0x0000FDC4
		char IDataRecord.GetChar(int i)
		{
			return this.Reader.GetChar(i);
		}

		// Token: 0x0600030E RID: 782 RVA: 0x00011BD4 File Offset: 0x0000FDD4
		long IDataRecord.GetChars(int i, long fieldoffset, char[] buffer, int bufferoffset, int length)
		{
			return this.Reader.GetChars(i, fieldoffset, buffer, bufferoffset, length);
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00011BF8 File Offset: 0x0000FDF8
		IDataReader IDataRecord.GetData(int i)
		{
			return this.Reader.GetData(i);
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00011C08 File Offset: 0x0000FE08
		string IDataRecord.GetDataTypeName(int i)
		{
			return this.Reader.GetDataTypeName(i);
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00011C18 File Offset: 0x0000FE18
		DateTime IDataRecord.GetDateTime(int i)
		{
			return this.Reader.GetDateTime(i);
		}

		// Token: 0x06000312 RID: 786 RVA: 0x00011C28 File Offset: 0x0000FE28
		decimal IDataRecord.GetDecimal(int i)
		{
			return this.Reader.GetDecimal(i);
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00011C38 File Offset: 0x0000FE38
		double IDataRecord.GetDouble(int i)
		{
			return this.Reader.GetDouble(i);
		}

		// Token: 0x06000314 RID: 788 RVA: 0x00011C48 File Offset: 0x0000FE48
		Type IDataRecord.GetFieldType(int i)
		{
			return this.Reader.GetFieldType(i);
		}

		// Token: 0x06000315 RID: 789 RVA: 0x00011C58 File Offset: 0x0000FE58
		float IDataRecord.GetFloat(int i)
		{
			return this.Reader.GetFloat(i);
		}

		// Token: 0x06000316 RID: 790 RVA: 0x00011C68 File Offset: 0x0000FE68
		Guid IDataRecord.GetGuid(int i)
		{
			return this.Reader.GetGuid(i);
		}

		// Token: 0x06000317 RID: 791 RVA: 0x00011C78 File Offset: 0x0000FE78
		short IDataRecord.GetInt16(int i)
		{
			return this.Reader.GetInt16(i);
		}

		// Token: 0x06000318 RID: 792 RVA: 0x00011C88 File Offset: 0x0000FE88
		int IDataRecord.GetInt32(int i)
		{
			return this.Reader.GetInt32(i);
		}

		// Token: 0x06000319 RID: 793 RVA: 0x00011C98 File Offset: 0x0000FE98
		long IDataRecord.GetInt64(int i)
		{
			return this.Reader.GetInt64(i);
		}

		// Token: 0x0600031A RID: 794 RVA: 0x00011CA8 File Offset: 0x0000FEA8
		string IDataRecord.GetName(int i)
		{
			return this.Reader.GetName(i);
		}

		// Token: 0x0600031B RID: 795 RVA: 0x00011CB8 File Offset: 0x0000FEB8
		int IDataRecord.GetOrdinal(string name)
		{
			return this.Reader.GetOrdinal(name);
		}

		// Token: 0x0600031C RID: 796 RVA: 0x00011CC8 File Offset: 0x0000FEC8
		string IDataRecord.GetString(int i)
		{
			return this.Reader.GetString(i);
		}

		// Token: 0x0600031D RID: 797 RVA: 0x00011CD8 File Offset: 0x0000FED8
		object IDataRecord.GetValue(int i)
		{
			return this.Reader.GetValue(i);
		}

		// Token: 0x0600031E RID: 798 RVA: 0x00011CE8 File Offset: 0x0000FEE8
		int IDataRecord.GetValues(object[] values)
		{
			return this.Reader.GetValues(values);
		}

		// Token: 0x0600031F RID: 799 RVA: 0x00011CF8 File Offset: 0x0000FEF8
		bool IDataRecord.IsDBNull(int i)
		{
			return this.Reader.IsDBNull(i);
		}

		// Token: 0x1700008F RID: 143
		object IDataRecord.this[string name]
		{
			get
			{
				return this.Reader[name];
			}
		}

		// Token: 0x17000090 RID: 144
		object IDataRecord.this[int i]
		{
			get
			{
				return this.Reader[i];
			}
		}

		// Token: 0x040000FE RID: 254
		private IDataReader reader;

		// Token: 0x040000FF RID: 255
		private IDbCommand cmd;
	}
}
