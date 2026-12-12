using System;
using System.Data.Common;

namespace System.Data.ProviderBase
{
	// Token: 0x020002B6 RID: 694
	internal abstract class DataReaderContainer
	{
		// Token: 0x060029F8 RID: 10744 RVA: 0x00115E04 File Offset: 0x00115204
		internal static DataReaderContainer Create(IDataReader dataReader, bool returnProviderSpecificTypes)
		{
			if (returnProviderSpecificTypes)
			{
				DbDataReader dbDataReader = dataReader as DbDataReader;
				if (dbDataReader != null)
				{
					return new DataReaderContainer.ProviderSpecificDataReader(dataReader, dbDataReader);
				}
			}
			return new DataReaderContainer.CommonLanguageSubsetDataReader(dataReader);
		}

		// Token: 0x060029F9 RID: 10745 RVA: 0x00115E2C File Offset: 0x0011522C
		protected DataReaderContainer(IDataReader dataReader)
		{
			this._dataReader = dataReader;
		}

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x060029FA RID: 10746 RVA: 0x00115E48 File Offset: 0x00115248
		internal int FieldCount
		{
			get
			{
				return this._fieldCount;
			}
		}

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x060029FB RID: 10747
		internal abstract bool ReturnProviderSpecificTypes { get; }

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x060029FC RID: 10748
		protected abstract int VisibleFieldCount { get; }

		// Token: 0x060029FD RID: 10749
		internal abstract Type GetFieldType(int ordinal);

		// Token: 0x060029FE RID: 10750
		internal abstract object GetValue(int ordinal);

		// Token: 0x060029FF RID: 10751
		internal abstract int GetValues(object[] values);

		// Token: 0x06002A00 RID: 10752 RVA: 0x00115E5C File Offset: 0x0011525C
		internal string GetName(int ordinal)
		{
			string name = this._dataReader.GetName(ordinal);
			if (name == null)
			{
				return "";
			}
			return name;
		}

		// Token: 0x06002A01 RID: 10753 RVA: 0x00115E80 File Offset: 0x00115280
		internal DataTable GetSchemaTable()
		{
			return this._dataReader.GetSchemaTable();
		}

		// Token: 0x06002A02 RID: 10754 RVA: 0x00115E98 File Offset: 0x00115298
		internal bool NextResult()
		{
			this._fieldCount = 0;
			if (this._dataReader.NextResult())
			{
				this._fieldCount = this.VisibleFieldCount;
				return true;
			}
			return false;
		}

		// Token: 0x06002A03 RID: 10755 RVA: 0x00115EC8 File Offset: 0x001152C8
		internal bool Read()
		{
			return this._dataReader.Read();
		}

		// Token: 0x04001B0F RID: 6927
		protected readonly IDataReader _dataReader;

		// Token: 0x04001B10 RID: 6928
		protected int _fieldCount;

		// Token: 0x02000423 RID: 1059
		private sealed class ProviderSpecificDataReader : DataReaderContainer
		{
			// Token: 0x060035F5 RID: 13813 RVA: 0x00148150 File Offset: 0x00147550
			internal ProviderSpecificDataReader(IDataReader dataReader, DbDataReader dbDataReader)
				: base(dataReader)
			{
				this._providerSpecificDataReader = dbDataReader;
				this._fieldCount = this.VisibleFieldCount;
			}

			// Token: 0x17000869 RID: 2153
			// (get) Token: 0x060035F6 RID: 13814 RVA: 0x00148178 File Offset: 0x00147578
			internal override bool ReturnProviderSpecificTypes
			{
				get
				{
					return true;
				}
			}

			// Token: 0x1700086A RID: 2154
			// (get) Token: 0x060035F7 RID: 13815 RVA: 0x00148188 File Offset: 0x00147588
			protected override int VisibleFieldCount
			{
				get
				{
					int visibleFieldCount = this._providerSpecificDataReader.VisibleFieldCount;
					if (0 > visibleFieldCount)
					{
						return 0;
					}
					return visibleFieldCount;
				}
			}

			// Token: 0x060035F8 RID: 13816 RVA: 0x001481A8 File Offset: 0x001475A8
			internal override Type GetFieldType(int ordinal)
			{
				return this._providerSpecificDataReader.GetProviderSpecificFieldType(ordinal);
			}

			// Token: 0x060035F9 RID: 13817 RVA: 0x001481C4 File Offset: 0x001475C4
			internal override object GetValue(int ordinal)
			{
				return this._providerSpecificDataReader.GetProviderSpecificValue(ordinal);
			}

			// Token: 0x060035FA RID: 13818 RVA: 0x001481E0 File Offset: 0x001475E0
			internal override int GetValues(object[] values)
			{
				return this._providerSpecificDataReader.GetProviderSpecificValues(values);
			}

			// Token: 0x040022D6 RID: 8918
			private DbDataReader _providerSpecificDataReader;
		}

		// Token: 0x02000424 RID: 1060
		private sealed class CommonLanguageSubsetDataReader : DataReaderContainer
		{
			// Token: 0x060035FB RID: 13819 RVA: 0x001481FC File Offset: 0x001475FC
			internal CommonLanguageSubsetDataReader(IDataReader dataReader)
				: base(dataReader)
			{
				this._fieldCount = this.VisibleFieldCount;
			}

			// Token: 0x1700086B RID: 2155
			// (get) Token: 0x060035FC RID: 13820 RVA: 0x0014821C File Offset: 0x0014761C
			internal override bool ReturnProviderSpecificTypes
			{
				get
				{
					return false;
				}
			}

			// Token: 0x1700086C RID: 2156
			// (get) Token: 0x060035FD RID: 13821 RVA: 0x0014822C File Offset: 0x0014762C
			protected override int VisibleFieldCount
			{
				get
				{
					int fieldCount = this._dataReader.FieldCount;
					if (0 > fieldCount)
					{
						return 0;
					}
					return fieldCount;
				}
			}

			// Token: 0x060035FE RID: 13822 RVA: 0x0014824C File Offset: 0x0014764C
			internal override Type GetFieldType(int ordinal)
			{
				return this._dataReader.GetFieldType(ordinal);
			}

			// Token: 0x060035FF RID: 13823 RVA: 0x00148268 File Offset: 0x00147668
			internal override object GetValue(int ordinal)
			{
				return this._dataReader.GetValue(ordinal);
			}

			// Token: 0x06003600 RID: 13824 RVA: 0x00148284 File Offset: 0x00147684
			internal override int GetValues(object[] values)
			{
				return this._dataReader.GetValues(values);
			}
		}
	}
}
