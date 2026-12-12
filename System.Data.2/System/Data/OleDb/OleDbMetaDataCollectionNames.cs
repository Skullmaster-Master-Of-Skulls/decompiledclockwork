using System;

namespace System.Data.OleDb
{
	/// <summary>Provides a list of constants for use with the GetSchema method to retrieve metadata collections.</summary>
	// Token: 0x02000256 RID: 598
	public static class OleDbMetaDataCollectionNames
	{
		/// <summary>A constant for use with the GetSchema method that represents the Catalogs collection.</summary>
		// Token: 0x04001745 RID: 5957
		public static readonly string Catalogs = "Catalogs";

		/// <summary>A constant for use with the GetSchema method that represents the Collations collection.</summary>
		// Token: 0x04001746 RID: 5958
		public static readonly string Collations = "Collations";

		/// <summary>A constant for use with the GetSchema method that represents the Columns collection.</summary>
		// Token: 0x04001747 RID: 5959
		public static readonly string Columns = "Columns";

		/// <summary>A constant for use with the GetSchema method that represents the Indexes collection.</summary>
		// Token: 0x04001748 RID: 5960
		public static readonly string Indexes = "Indexes";

		/// <summary>A constant for use with the GetSchema method that represents the Procedures collection.</summary>
		// Token: 0x04001749 RID: 5961
		public static readonly string Procedures = "Procedures";

		/// <summary>A constant for use with the GetSchema method that represents the ProcedureColumns collection.</summary>
		// Token: 0x0400174A RID: 5962
		public static readonly string ProcedureColumns = "ProcedureColumns";

		/// <summary>A constant for use with the GetSchema method that represents the ProcedureParameters collection.</summary>
		// Token: 0x0400174B RID: 5963
		public static readonly string ProcedureParameters = "ProcedureParameters";

		/// <summary>A constant for use with the GetSchema method that represents the Tables collection.</summary>
		// Token: 0x0400174C RID: 5964
		public static readonly string Tables = "Tables";

		/// <summary>A constant for use with the GetSchema method that represents the Views collection.</summary>
		// Token: 0x0400174D RID: 5965
		public static readonly string Views = "Views";
	}
}
