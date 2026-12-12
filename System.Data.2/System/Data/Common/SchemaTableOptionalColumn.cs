using System;

namespace System.Data.Common
{
	/// <summary>Describes optional column metadata of the schema for a database table.</summary>
	// Token: 0x02000311 RID: 785
	public static class SchemaTableOptionalColumn
	{
		/// <summary>Specifies the provider-specific data type of the column.</summary>
		// Token: 0x04001D9E RID: 7582
		public static readonly string ProviderSpecificDataType = "ProviderSpecificDataType";

		/// <summary>Specifies whether the column values in the column are automatically incremented.</summary>
		// Token: 0x04001D9F RID: 7583
		public static readonly string IsAutoIncrement = "IsAutoIncrement";

		/// <summary>Specifies whether this column is hidden.</summary>
		// Token: 0x04001DA0 RID: 7584
		public static readonly string IsHidden = "IsHidden";

		/// <summary>Specifies whether this column is read-only.</summary>
		// Token: 0x04001DA1 RID: 7585
		public static readonly string IsReadOnly = "IsReadOnly";

		/// <summary>Specifies whether this column contains row version information.</summary>
		// Token: 0x04001DA2 RID: 7586
		public static readonly string IsRowVersion = "IsRowVersion";

		/// <summary>The server name of the column.</summary>
		// Token: 0x04001DA3 RID: 7587
		public static readonly string BaseServerName = "BaseServerName";

		/// <summary>The name of the catalog associated with the results of the latest query.</summary>
		// Token: 0x04001DA4 RID: 7588
		public static readonly string BaseCatalogName = "BaseCatalogName";

		/// <summary>Specifies the value at which the series for new identity columns is assigned.</summary>
		// Token: 0x04001DA5 RID: 7589
		public static readonly string AutoIncrementSeed = "AutoIncrementSeed";

		/// <summary>Specifies the increment between values in the identity column.</summary>
		// Token: 0x04001DA6 RID: 7590
		public static readonly string AutoIncrementStep = "AutoIncrementStep";

		/// <summary>The default value for the column.</summary>
		// Token: 0x04001DA7 RID: 7591
		public static readonly string DefaultValue = "DefaultValue";

		/// <summary>The expression used to compute the column.</summary>
		// Token: 0x04001DA8 RID: 7592
		public static readonly string Expression = "Expression";

		/// <summary>The namespace for the table that contains the column.</summary>
		// Token: 0x04001DA9 RID: 7593
		public static readonly string BaseTableNamespace = "BaseTableNamespace";

		/// <summary>The namespace of the column.</summary>
		// Token: 0x04001DAA RID: 7594
		public static readonly string BaseColumnNamespace = "BaseColumnNamespace";

		/// <summary>Specifies the mapping for the column.</summary>
		// Token: 0x04001DAB RID: 7595
		public static readonly string ColumnMapping = "ColumnMapping";
	}
}
