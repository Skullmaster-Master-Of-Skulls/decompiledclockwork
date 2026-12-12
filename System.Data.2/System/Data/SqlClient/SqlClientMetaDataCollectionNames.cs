using System;

namespace System.Data.SqlClient
{
	/// <summary>Provides a list of constants for use with the GetSchema method to retrieve metadata collections.</summary>
	// Token: 0x020001AF RID: 431
	public static class SqlClientMetaDataCollectionNames
	{
		/// <summary>A constant for use with the GetSchema method that represents the Columns collection.</summary>
		// Token: 0x04000EFD RID: 3837
		public static readonly string Columns = "Columns";

		/// <summary>A constant for use with the GetSchema method that represents the Databases collection.</summary>
		// Token: 0x04000EFE RID: 3838
		public static readonly string Databases = "Databases";

		/// <summary>A constant for use with the GetSchema method that represents the ForeignKeys collection.</summary>
		// Token: 0x04000EFF RID: 3839
		public static readonly string ForeignKeys = "ForeignKeys";

		/// <summary>A constant for use with the GetSchema method that represents the IndexColumns collection.</summary>
		// Token: 0x04000F00 RID: 3840
		public static readonly string IndexColumns = "IndexColumns";

		/// <summary>A constant for use with the GetSchema method that represents the Indexes collection.</summary>
		// Token: 0x04000F01 RID: 3841
		public static readonly string Indexes = "Indexes";

		/// <summary>A constant for use with the GetSchema method that represents the Parameters collection.</summary>
		// Token: 0x04000F02 RID: 3842
		public static readonly string Parameters = "Parameters";

		/// <summary>A constant for use with the GetSchema method that represents the ProcedureColumns collection.</summary>
		// Token: 0x04000F03 RID: 3843
		public static readonly string ProcedureColumns = "ProcedureColumns";

		/// <summary>A constant for use with the GetSchema method that represents the Procedures collection.</summary>
		// Token: 0x04000F04 RID: 3844
		public static readonly string Procedures = "Procedures";

		/// <summary>A constant for use with the GetSchema method that represents the Tables collection.</summary>
		// Token: 0x04000F05 RID: 3845
		public static readonly string Tables = "Tables";

		/// <summary>A constant for use with the GetSchema method that represents the UserDefinedTypes collection.</summary>
		// Token: 0x04000F06 RID: 3846
		public static readonly string UserDefinedTypes = "UserDefinedTypes";

		/// <summary>A constant for use with the GetSchema method that represents the Users collection.</summary>
		// Token: 0x04000F07 RID: 3847
		public static readonly string Users = "Users";

		/// <summary>A constant for use with the GetSchema method that represents the ViewColumns collection.</summary>
		// Token: 0x04000F08 RID: 3848
		public static readonly string ViewColumns = "ViewColumns";

		/// <summary>A constant for use with the GetSchema method that represents the Views collection.</summary>
		// Token: 0x04000F09 RID: 3849
		public static readonly string Views = "Views";
	}
}
