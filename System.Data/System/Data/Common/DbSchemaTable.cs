using System;

namespace System.Data.Common
{
	// Token: 0x02000145 RID: 325
	internal sealed class DbSchemaTable
	{
		// Token: 0x06001503 RID: 5379 RVA: 0x00242318 File Offset: 0x00241718
		internal DbSchemaTable(DataTable dataTable, bool returnProviderSpecificTypes)
		{
			this.dataTable = dataTable;
			this.columns = dataTable.Columns;
			this._returnProviderSpecificTypes = returnProviderSpecificTypes;
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06001504 RID: 5380 RVA: 0x00242358 File Offset: 0x00241758
		internal DataColumn ColumnName
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.ColumnName);
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06001505 RID: 5381 RVA: 0x00242378 File Offset: 0x00241778
		internal DataColumn Size
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.ColumnSize);
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06001506 RID: 5382 RVA: 0x00242398 File Offset: 0x00241798
		internal DataColumn BaseServerName
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.BaseServerName);
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06001507 RID: 5383 RVA: 0x002423B8 File Offset: 0x002417B8
		internal DataColumn BaseColumnName
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.BaseColumnName);
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06001508 RID: 5384 RVA: 0x002423D8 File Offset: 0x002417D8
		internal DataColumn BaseTableName
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.BaseTableName);
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06001509 RID: 5385 RVA: 0x002423F8 File Offset: 0x002417F8
		internal DataColumn BaseCatalogName
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.BaseCatalogName);
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x0600150A RID: 5386 RVA: 0x00242418 File Offset: 0x00241818
		internal DataColumn BaseSchemaName
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.BaseSchemaName);
			}
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x0600150B RID: 5387 RVA: 0x00242438 File Offset: 0x00241838
		internal DataColumn IsAutoIncrement
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.IsAutoIncrement);
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x0600150C RID: 5388 RVA: 0x00242458 File Offset: 0x00241858
		internal DataColumn IsUnique
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.IsUnique);
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x0600150D RID: 5389 RVA: 0x00242478 File Offset: 0x00241878
		internal DataColumn IsKey
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.IsKey);
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x0600150E RID: 5390 RVA: 0x00242498 File Offset: 0x00241898
		internal DataColumn IsRowVersion
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.IsRowVersion);
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x0600150F RID: 5391 RVA: 0x002424B8 File Offset: 0x002418B8
		internal DataColumn AllowDBNull
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.AllowDBNull);
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06001510 RID: 5392 RVA: 0x002424D8 File Offset: 0x002418D8
		internal DataColumn IsExpression
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.IsExpression);
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06001511 RID: 5393 RVA: 0x002424F8 File Offset: 0x002418F8
		internal DataColumn IsHidden
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.IsHidden);
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06001512 RID: 5394 RVA: 0x00242518 File Offset: 0x00241918
		internal DataColumn IsLong
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.IsLong);
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06001513 RID: 5395 RVA: 0x00242538 File Offset: 0x00241938
		internal DataColumn IsReadOnly
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.IsReadOnly);
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06001514 RID: 5396 RVA: 0x00242558 File Offset: 0x00241958
		internal DataColumn UnsortedIndex
		{
			get
			{
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.SchemaMappingUnsortedIndex);
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06001515 RID: 5397 RVA: 0x00242578 File Offset: 0x00241978
		internal DataColumn DataType
		{
			get
			{
				if (this._returnProviderSpecificTypes)
				{
					return this.CachedDataColumn(DbSchemaTable.ColumnEnum.ProviderSpecificDataType, DbSchemaTable.ColumnEnum.DataType);
				}
				return this.CachedDataColumn(DbSchemaTable.ColumnEnum.DataType);
			}
		}

		// Token: 0x06001516 RID: 5398 RVA: 0x002425A8 File Offset: 0x002419A8
		private DataColumn CachedDataColumn(DbSchemaTable.ColumnEnum column)
		{
			return this.CachedDataColumn(column, column);
		}

		// Token: 0x06001517 RID: 5399 RVA: 0x002425C8 File Offset: 0x002419C8
		private DataColumn CachedDataColumn(DbSchemaTable.ColumnEnum column, DbSchemaTable.ColumnEnum column2)
		{
			DataColumn dataColumn = this.columnCache[(int)column];
			if (dataColumn == null)
			{
				int num = this.columns.IndexOf(DbSchemaTable.DBCOLUMN_NAME[(int)column]);
				if (-1 == num && column != column2)
				{
					num = this.columns.IndexOf(DbSchemaTable.DBCOLUMN_NAME[(int)column2]);
				}
				if (-1 != num)
				{
					dataColumn = this.columns[num];
					this.columnCache[(int)column] = dataColumn;
				}
			}
			return dataColumn;
		}

		// Token: 0x04000C6C RID: 3180
		private static readonly string[] DBCOLUMN_NAME = new string[]
		{
			SchemaTableColumn.ColumnName,
			SchemaTableColumn.ColumnOrdinal,
			SchemaTableColumn.ColumnSize,
			SchemaTableOptionalColumn.BaseServerName,
			SchemaTableOptionalColumn.BaseCatalogName,
			SchemaTableColumn.BaseColumnName,
			SchemaTableColumn.BaseSchemaName,
			SchemaTableColumn.BaseTableName,
			SchemaTableOptionalColumn.IsAutoIncrement,
			SchemaTableColumn.IsUnique,
			SchemaTableColumn.IsKey,
			SchemaTableOptionalColumn.IsRowVersion,
			SchemaTableColumn.DataType,
			SchemaTableOptionalColumn.ProviderSpecificDataType,
			SchemaTableColumn.AllowDBNull,
			SchemaTableColumn.ProviderType,
			SchemaTableColumn.IsExpression,
			SchemaTableOptionalColumn.IsHidden,
			SchemaTableColumn.IsLong,
			SchemaTableOptionalColumn.IsReadOnly,
			"SchemaMapping Unsorted Index"
		};

		// Token: 0x04000C6D RID: 3181
		internal DataTable dataTable;

		// Token: 0x04000C6E RID: 3182
		private DataColumnCollection columns;

		// Token: 0x04000C6F RID: 3183
		private DataColumn[] columnCache = new DataColumn[DbSchemaTable.DBCOLUMN_NAME.Length];

		// Token: 0x04000C70 RID: 3184
		private bool _returnProviderSpecificTypes;

		// Token: 0x02000146 RID: 326
		private enum ColumnEnum
		{
			// Token: 0x04000C72 RID: 3186
			ColumnName,
			// Token: 0x04000C73 RID: 3187
			ColumnOrdinal,
			// Token: 0x04000C74 RID: 3188
			ColumnSize,
			// Token: 0x04000C75 RID: 3189
			BaseServerName,
			// Token: 0x04000C76 RID: 3190
			BaseCatalogName,
			// Token: 0x04000C77 RID: 3191
			BaseColumnName,
			// Token: 0x04000C78 RID: 3192
			BaseSchemaName,
			// Token: 0x04000C79 RID: 3193
			BaseTableName,
			// Token: 0x04000C7A RID: 3194
			IsAutoIncrement,
			// Token: 0x04000C7B RID: 3195
			IsUnique,
			// Token: 0x04000C7C RID: 3196
			IsKey,
			// Token: 0x04000C7D RID: 3197
			IsRowVersion,
			// Token: 0x04000C7E RID: 3198
			DataType,
			// Token: 0x04000C7F RID: 3199
			ProviderSpecificDataType,
			// Token: 0x04000C80 RID: 3200
			AllowDBNull,
			// Token: 0x04000C81 RID: 3201
			ProviderType,
			// Token: 0x04000C82 RID: 3202
			IsExpression,
			// Token: 0x04000C83 RID: 3203
			IsHidden,
			// Token: 0x04000C84 RID: 3204
			IsLong,
			// Token: 0x04000C85 RID: 3205
			IsReadOnly,
			// Token: 0x04000C86 RID: 3206
			SchemaMappingUnsortedIndex
		}
	}
}
