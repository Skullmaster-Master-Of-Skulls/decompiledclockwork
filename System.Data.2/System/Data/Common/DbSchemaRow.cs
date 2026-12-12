using System;
using System.Globalization;

namespace System.Data.Common
{
	// Token: 0x020002FC RID: 764
	internal sealed class DbSchemaRow
	{
		// Token: 0x0600308F RID: 12431 RVA: 0x0012EE78 File Offset: 0x0012E278
		internal static DbSchemaRow[] GetSortedSchemaRows(DataTable dataTable, bool returnProviderSpecificTypes)
		{
			DataColumn dataColumn = dataTable.Columns["SchemaMapping Unsorted Index"];
			if (dataColumn == null)
			{
				dataColumn = new DataColumn("SchemaMapping Unsorted Index", typeof(int));
				dataTable.Columns.Add(dataColumn);
			}
			int count = dataTable.Rows.Count;
			for (int i = 0; i < count; i++)
			{
				dataTable.Rows[i][dataColumn] = i;
			}
			DbSchemaTable dbSchemaTable = new DbSchemaTable(dataTable, returnProviderSpecificTypes);
			DataRow[] array = dataTable.Select(null, "ColumnOrdinal ASC", DataViewRowState.CurrentRows);
			DbSchemaRow[] array2 = new DbSchemaRow[array.Length];
			for (int j = 0; j < array.Length; j++)
			{
				array2[j] = new DbSchemaRow(dbSchemaTable, array[j]);
			}
			return array2;
		}

		// Token: 0x06003090 RID: 12432 RVA: 0x0012EF2C File Offset: 0x0012E32C
		internal DbSchemaRow(DbSchemaTable schemaTable, DataRow dataRow)
		{
			this.schemaTable = schemaTable;
			this.dataRow = dataRow;
		}

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x06003091 RID: 12433 RVA: 0x0012EF50 File Offset: 0x0012E350
		internal DataRow DataRow
		{
			get
			{
				return this.dataRow;
			}
		}

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x06003092 RID: 12434 RVA: 0x0012EF64 File Offset: 0x0012E364
		internal string ColumnName
		{
			get
			{
				object obj = this.dataRow[this.schemaTable.ColumnName, DataRowVersion.Default];
				if (!Convert.IsDBNull(obj))
				{
					return Convert.ToString(obj, CultureInfo.InvariantCulture);
				}
				return "";
			}
		}

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x06003093 RID: 12435 RVA: 0x0012EFA8 File Offset: 0x0012E3A8
		internal int Size
		{
			get
			{
				object obj = this.dataRow[this.schemaTable.Size, DataRowVersion.Default];
				if (!Convert.IsDBNull(obj))
				{
					return Convert.ToInt32(obj, CultureInfo.InvariantCulture);
				}
				return 0;
			}
		}

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x06003094 RID: 12436 RVA: 0x0012EFE8 File Offset: 0x0012E3E8
		internal string BaseColumnName
		{
			get
			{
				if (this.schemaTable.BaseColumnName != null)
				{
					object obj = this.dataRow[this.schemaTable.BaseColumnName, DataRowVersion.Default];
					if (!Convert.IsDBNull(obj))
					{
						return Convert.ToString(obj, CultureInfo.InvariantCulture);
					}
				}
				return "";
			}
		}

		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x06003095 RID: 12437 RVA: 0x0012F038 File Offset: 0x0012E438
		internal string BaseServerName
		{
			get
			{
				if (this.schemaTable.BaseServerName != null)
				{
					object obj = this.dataRow[this.schemaTable.BaseServerName, DataRowVersion.Default];
					if (!Convert.IsDBNull(obj))
					{
						return Convert.ToString(obj, CultureInfo.InvariantCulture);
					}
				}
				return "";
			}
		}

		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x06003096 RID: 12438 RVA: 0x0012F088 File Offset: 0x0012E488
		internal string BaseCatalogName
		{
			get
			{
				if (this.schemaTable.BaseCatalogName != null)
				{
					object obj = this.dataRow[this.schemaTable.BaseCatalogName, DataRowVersion.Default];
					if (!Convert.IsDBNull(obj))
					{
						return Convert.ToString(obj, CultureInfo.InvariantCulture);
					}
				}
				return "";
			}
		}

		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x06003097 RID: 12439 RVA: 0x0012F0D8 File Offset: 0x0012E4D8
		internal string BaseSchemaName
		{
			get
			{
				if (this.schemaTable.BaseSchemaName != null)
				{
					object obj = this.dataRow[this.schemaTable.BaseSchemaName, DataRowVersion.Default];
					if (!Convert.IsDBNull(obj))
					{
						return Convert.ToString(obj, CultureInfo.InvariantCulture);
					}
				}
				return "";
			}
		}

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x06003098 RID: 12440 RVA: 0x0012F128 File Offset: 0x0012E528
		internal string BaseTableName
		{
			get
			{
				if (this.schemaTable.BaseTableName != null)
				{
					object obj = this.dataRow[this.schemaTable.BaseTableName, DataRowVersion.Default];
					if (!Convert.IsDBNull(obj))
					{
						return Convert.ToString(obj, CultureInfo.InvariantCulture);
					}
				}
				return "";
			}
		}

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x06003099 RID: 12441 RVA: 0x0012F178 File Offset: 0x0012E578
		internal bool IsAutoIncrement
		{
			get
			{
				if (this.schemaTable.IsAutoIncrement != null)
				{
					object obj = this.dataRow[this.schemaTable.IsAutoIncrement, DataRowVersion.Default];
					if (!Convert.IsDBNull(obj))
					{
						return Convert.ToBoolean(obj, CultureInfo.InvariantCulture);
					}
				}
				return false;
			}
		}

		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x0600309A RID: 12442 RVA: 0x0012F1C4 File Offset: 0x0012E5C4
		internal bool IsUnique
		{
			get
			{
				if (this.schemaTable.IsUnique != null)
				{
					object obj = this.dataRow[this.schemaTable.IsUnique, DataRowVersion.Default];
					if (!Convert.IsDBNull(obj))
					{
						return Convert.ToBoolean(obj, CultureInfo.InvariantCulture);
					}
				}
				return false;
			}
		}

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x0600309B RID: 12443 RVA: 0x0012F210 File Offset: 0x0012E610
		internal bool IsRowVersion
		{
			get
			{
				if (this.schemaTable.IsRowVersion != null)
				{
					object obj = this.dataRow[this.schemaTable.IsRowVersion, DataRowVersion.Default];
					if (!Convert.IsDBNull(obj))
					{
						return Convert.ToBoolean(obj, CultureInfo.InvariantCulture);
					}
				}
				return false;
			}
		}

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x0600309C RID: 12444 RVA: 0x0012F25C File Offset: 0x0012E65C
		internal bool IsKey
		{
			get
			{
				if (this.schemaTable.IsKey != null)
				{
					object obj = this.dataRow[this.schemaTable.IsKey, DataRowVersion.Default];
					if (!Convert.IsDBNull(obj))
					{
						return Convert.ToBoolean(obj, CultureInfo.InvariantCulture);
					}
				}
				return false;
			}
		}

		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x0600309D RID: 12445 RVA: 0x0012F2A8 File Offset: 0x0012E6A8
		internal bool IsExpression
		{
			get
			{
				if (this.schemaTable.IsExpression != null)
				{
					object obj = this.dataRow[this.schemaTable.IsExpression, DataRowVersion.Default];
					if (!Convert.IsDBNull(obj))
					{
						return Convert.ToBoolean(obj, CultureInfo.InvariantCulture);
					}
				}
				return false;
			}
		}

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x0600309E RID: 12446 RVA: 0x0012F2F4 File Offset: 0x0012E6F4
		internal bool IsHidden
		{
			get
			{
				if (this.schemaTable.IsHidden != null)
				{
					object obj = this.dataRow[this.schemaTable.IsHidden, DataRowVersion.Default];
					if (!Convert.IsDBNull(obj))
					{
						return Convert.ToBoolean(obj, CultureInfo.InvariantCulture);
					}
				}
				return false;
			}
		}

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x0600309F RID: 12447 RVA: 0x0012F340 File Offset: 0x0012E740
		internal bool IsLong
		{
			get
			{
				if (this.schemaTable.IsLong != null)
				{
					object obj = this.dataRow[this.schemaTable.IsLong, DataRowVersion.Default];
					if (!Convert.IsDBNull(obj))
					{
						return Convert.ToBoolean(obj, CultureInfo.InvariantCulture);
					}
				}
				return false;
			}
		}

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x060030A0 RID: 12448 RVA: 0x0012F38C File Offset: 0x0012E78C
		internal bool IsReadOnly
		{
			get
			{
				if (this.schemaTable.IsReadOnly != null)
				{
					object obj = this.dataRow[this.schemaTable.IsReadOnly, DataRowVersion.Default];
					if (!Convert.IsDBNull(obj))
					{
						return Convert.ToBoolean(obj, CultureInfo.InvariantCulture);
					}
				}
				return false;
			}
		}

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x060030A1 RID: 12449 RVA: 0x0012F3D8 File Offset: 0x0012E7D8
		internal Type DataType
		{
			get
			{
				if (this.schemaTable.DataType != null)
				{
					object obj = this.dataRow[this.schemaTable.DataType, DataRowVersion.Default];
					if (!Convert.IsDBNull(obj))
					{
						return (Type)obj;
					}
				}
				return null;
			}
		}

		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x060030A2 RID: 12450 RVA: 0x0012F420 File Offset: 0x0012E820
		internal bool AllowDBNull
		{
			get
			{
				if (this.schemaTable.AllowDBNull != null)
				{
					object obj = this.dataRow[this.schemaTable.AllowDBNull, DataRowVersion.Default];
					if (!Convert.IsDBNull(obj))
					{
						return Convert.ToBoolean(obj, CultureInfo.InvariantCulture);
					}
				}
				return true;
			}
		}

		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x060030A3 RID: 12451 RVA: 0x0012F46C File Offset: 0x0012E86C
		internal int UnsortedIndex
		{
			get
			{
				return (int)this.dataRow[this.schemaTable.UnsortedIndex, DataRowVersion.Default];
			}
		}

		// Token: 0x04001D4E RID: 7502
		internal const string SchemaMappingUnsortedIndex = "SchemaMapping Unsorted Index";

		// Token: 0x04001D4F RID: 7503
		private DbSchemaTable schemaTable;

		// Token: 0x04001D50 RID: 7504
		private DataRow dataRow;
	}
}
