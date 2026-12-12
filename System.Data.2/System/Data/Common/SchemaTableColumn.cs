using System;

namespace System.Data.Common
{
	/// <summary>Describes the column metadata of the schema for a database table.</summary>
	// Token: 0x02000310 RID: 784
	public static class SchemaTableColumn
	{
		/// <summary>Specifies the name of the column in the schema table.</summary>
		// Token: 0x04001D8D RID: 7565
		public static readonly string ColumnName = "ColumnName";

		/// <summary>Specifies the ordinal of the column.</summary>
		// Token: 0x04001D8E RID: 7566
		public static readonly string ColumnOrdinal = "ColumnOrdinal";

		/// <summary>Specifies the size of the column.</summary>
		// Token: 0x04001D8F RID: 7567
		public static readonly string ColumnSize = "ColumnSize";

		/// <summary>Specifies the precision of the column data, if the data is numeric.</summary>
		// Token: 0x04001D90 RID: 7568
		public static readonly string NumericPrecision = "NumericPrecision";

		/// <summary>Specifies the scale of the column data, if the data is numeric.</summary>
		// Token: 0x04001D91 RID: 7569
		public static readonly string NumericScale = "NumericScale";

		/// <summary>Specifies the type of data in the column.</summary>
		// Token: 0x04001D92 RID: 7570
		public static readonly string DataType = "DataType";

		/// <summary>Specifies the provider-specific data type of the column.</summary>
		// Token: 0x04001D93 RID: 7571
		public static readonly string ProviderType = "ProviderType";

		/// <summary>Specifies the non-versioned provider-specific data type of the column.</summary>
		// Token: 0x04001D94 RID: 7572
		public static readonly string NonVersionedProviderType = "NonVersionedProviderType";

		/// <summary>Specifies whether this column contains long data.</summary>
		// Token: 0x04001D95 RID: 7573
		public static readonly string IsLong = "IsLong";

		/// <summary>Specifies whether value <see langword="DBNull" /> is allowed.</summary>
		// Token: 0x04001D96 RID: 7574
		public static readonly string AllowDBNull = "AllowDBNull";

		/// <summary>Specifies whether this column is aliased.</summary>
		// Token: 0x04001D97 RID: 7575
		public static readonly string IsAliased = "IsAliased";

		/// <summary>Specifies whether this column is an expression.</summary>
		// Token: 0x04001D98 RID: 7576
		public static readonly string IsExpression = "IsExpression";

		/// <summary>Specifies whether this column is a key for the table.</summary>
		// Token: 0x04001D99 RID: 7577
		public static readonly string IsKey = "IsKey";

		/// <summary>Specifies whether a unique constraint applies to this column.</summary>
		// Token: 0x04001D9A RID: 7578
		public static readonly string IsUnique = "IsUnique";

		/// <summary>Specifies the name of the schema in the schema table.</summary>
		// Token: 0x04001D9B RID: 7579
		public static readonly string BaseSchemaName = "BaseSchemaName";

		/// <summary>Specifies the name of the table in the schema table.</summary>
		// Token: 0x04001D9C RID: 7580
		public static readonly string BaseTableName = "BaseTableName";

		/// <summary>Specifies the name of the column in the schema table.</summary>
		// Token: 0x04001D9D RID: 7581
		public static readonly string BaseColumnName = "BaseColumnName";
	}
}
