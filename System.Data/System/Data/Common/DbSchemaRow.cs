using System;
using System.Globalization;

namespace System.Data.Common
{
	// Token: 0x02000144 RID: 324
	internal sealed class DbSchemaRow
	{
		// Token: 0x060014EE RID: 5358 RVA: 0x00241C98 File Offset: 0x00241098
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

		// Token: 0x060014EF RID: 5359 RVA: 0x00241D58 File Offset: 0x00241158
		internal DbSchemaRow(DbSchemaTable schemaTable, DataRow dataRow)
		{
			this.schemaTable = schemaTable;
			this.dataRow = dataRow;
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x060014F0 RID: 5360 RVA: 0x00241D88 File Offset: 0x00241188
		internal DataRow DataRow
		{
			get
			{
				return this.dataRow;
			}
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x060014F1 RID: 5361 RVA: 0x00241DA8 File Offset: 0x002411A8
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

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x060014F2 RID: 5362 RVA: 0x00241DF8 File Offset: 0x002411F8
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

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x060014F3 RID: 5363 RVA: 0x00241E38 File Offset: 0x00241238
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

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x060014F4 RID: 5364 RVA: 0x00241E88 File Offset: 0x00241288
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

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x060014F5 RID: 5365 RVA: 0x00241ED8 File Offset: 0x002412D8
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

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x060014F6 RID: 5366 RVA: 0x00241F28 File Offset: 0x00241328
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

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x060014F7 RID: 5367 RVA: 0x00241F78 File Offset: 0x00241378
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

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x060014F8 RID: 5368 RVA: 0x00241FC8 File Offset: 0x002413C8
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

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x060014F9 RID: 5369 RVA: 0x00242018 File Offset: 0x00241418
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

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x060014FA RID: 5370 RVA: 0x00242068 File Offset: 0x00241468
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

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x060014FB RID: 5371 RVA: 0x002420B8 File Offset: 0x002414B8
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

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x060014FC RID: 5372 RVA: 0x00242108 File Offset: 0x00241508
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

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x060014FD RID: 5373 RVA: 0x00242158 File Offset: 0x00241558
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

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x060014FE RID: 5374 RVA: 0x002421A8 File Offset: 0x002415A8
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

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x060014FF RID: 5375 RVA: 0x002421F8 File Offset: 0x002415F8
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

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06001500 RID: 5376 RVA: 0x00242248 File Offset: 0x00241648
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

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06001501 RID: 5377 RVA: 0x00242298 File Offset: 0x00241698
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

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06001502 RID: 5378 RVA: 0x002422E8 File Offset: 0x002416E8
		internal int UnsortedIndex
		{
			get
			{
				return (int)this.dataRow[this.schemaTable.UnsortedIndex, DataRowVersion.Default];
			}
		}

		// Token: 0x04000C69 RID: 3177
		internal const string SchemaMappingUnsortedIndex = "SchemaMapping Unsorted Index";

		// Token: 0x04000C6A RID: 3178
		private DbSchemaTable schemaTable;

		// Token: 0x04000C6B RID: 3179
		private DataRow dataRow;
	}
}
