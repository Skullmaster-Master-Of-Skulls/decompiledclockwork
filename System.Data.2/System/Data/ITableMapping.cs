using System;

namespace System.Data
{
	/// <summary>Associates a source table with a table in a <see cref="T:System.Data.DataSet" />, and is implemented by the <see cref="T:System.Data.Common.DataTableMapping" /> class, which is used in common by .NET Framework data providers.</summary>
	// Token: 0x0200010B RID: 267
	public interface ITableMapping
	{
		/// <summary>Gets the derived <see cref="T:System.Data.Common.DataColumnMappingCollection" /> for the <see cref="T:System.Data.DataTable" />.</summary>
		/// <returns>A collection of data column mappings.</returns>
		// Token: 0x17000288 RID: 648
		// (get) Token: 0x060010CE RID: 4302
		IColumnMappingCollection ColumnMappings { get; }

		/// <summary>Gets or sets the case-insensitive name of the table within the <see cref="T:System.Data.DataSet" />.</summary>
		/// <returns>The case-insensitive name of the table within the <see cref="T:System.Data.DataSet" />.</returns>
		// Token: 0x17000289 RID: 649
		// (get) Token: 0x060010CF RID: 4303
		// (set) Token: 0x060010D0 RID: 4304
		string DataSetTable { get; set; }

		/// <summary>Gets or sets the case-sensitive name of the source table.</summary>
		/// <returns>The case-sensitive name of the source table.</returns>
		// Token: 0x1700028A RID: 650
		// (get) Token: 0x060010D1 RID: 4305
		// (set) Token: 0x060010D2 RID: 4306
		string SourceTable { get; set; }
	}
}
