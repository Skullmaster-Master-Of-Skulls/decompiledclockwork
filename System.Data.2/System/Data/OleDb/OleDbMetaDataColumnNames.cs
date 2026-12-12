using System;

namespace System.Data.OleDb
{
	/// <summary>Provides static values that are used for the column names in the <see cref="T:System.Data.OleDb.OleDbMetaDataCollectionNames" /> objects contained in the <see cref="T:System.Data.DataTable" />. The <see cref="T:System.Data.DataTable" /> is created by the GetSchema method.</summary>
	// Token: 0x02000257 RID: 599
	public static class OleDbMetaDataColumnNames
	{
		/// <summary>Used by the GetSchema method to create the BooleanFalseLiteral column.</summary>
		// Token: 0x0400174E RID: 5966
		public static readonly string BooleanFalseLiteral = "BooleanFalseLiteral";

		/// <summary>Used by the GetSchema method to create the BooleanTrueLiteral column.</summary>
		// Token: 0x0400174F RID: 5967
		public static readonly string BooleanTrueLiteral = "BooleanTrueLiteral";

		/// <summary>Used by the GetSchema method to create the NativeDataType column.</summary>
		// Token: 0x04001750 RID: 5968
		public static readonly string NativeDataType = "NativeDataType";

		/// <summary>Used by the GetSchema method to create the DateTimeDigits column.</summary>
		// Token: 0x04001751 RID: 5969
		public static readonly string DateTimeDigits = "DateTimeDigits";
	}
}
