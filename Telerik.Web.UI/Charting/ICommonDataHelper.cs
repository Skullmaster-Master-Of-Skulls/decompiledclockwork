using System;

namespace Telerik.Charting
{
	/// <summary>
	/// Contains common members that should be implemented in the data source helpers for supported data sources
	/// </summary>
	// Token: 0x020016EB RID: 5867
	internal interface ICommonDataHelper
	{
		/// <summary>
		/// Gets the data source rows count
		/// </summary>
		// Token: 0x1700458A RID: 17802
		// (get) Token: 0x0600E3BF RID: 58303
		int RowsCount { get; }

		/// <summary>
		/// Gets the data source columns count
		/// </summary>
		// Token: 0x1700458B RID: 17803
		// (get) Token: 0x0600E3C0 RID: 58304
		int ColumnsCount { get; }

		/// <summary>
		/// Gets the column index by column name in the Data Source object 
		/// </summary>
		/// <param name="columnName">Column name</param>
		/// <returns>Column index if column found or -1 if column not found</returns>
		/// <remarks>This method is not supported by all data sources</remarks>
		// Token: 0x0600E3C1 RID: 58305
		int GetColumnIndex(string columnName);

		/// <summary>
		/// Gets the column name if it is supported by data source
		/// </summary>
		/// <param name="columnIndex">Column index</param>
		/// <returns>Column name if found or an empty string</returns>
		// Token: 0x0600E3C2 RID: 58306
		string GetColumnName(int columnIndex);

		/// <summary>
		/// Returns true if data source supports columns naming or false in other cases
		/// </summary>
		// Token: 0x1700458C RID: 17804
		// (get) Token: 0x0600E3C3 RID: 58307
		bool ColumnNameSupported { get; }

		/// <summary>
		/// Return the double value at the given row and column
		/// </summary>
		/// <param name="rowIndex">Row position index</param>
		/// <param name="columnIndex">Column index</param>
		/// <returns>Double value at given column and row</returns>
		// Token: 0x0600E3C4 RID: 58308
		double GetDoubleValue(int rowIndex, int columnIndex);

		/// <summary>
		/// Return the object value at the given row and column
		/// </summary>
		/// <param name="rowIndex">Row position index</param>
		/// <param name="columnIndex">Column index</param>
		/// <returns>Object value at given column and row from data source</returns>
		// Token: 0x0600E3C5 RID: 58309
		object GetObjectValue(int rowIndex, int columnIndex);

		/// <summary>
		/// Return the string value at the given row and column
		/// </summary>
		/// <param name="rowIndex">Row position index</param>
		/// <param name="columnIndex">Column index</param>
		/// <returns>String value at given column and row of a data source</returns>
		// Token: 0x0600E3C6 RID: 58310
		string GetStringValue(int rowIndex, int columnIndex);

		/// <summary>
		/// Return unique column's content
		/// </summary>
		/// <param name="columnIndex">Column index</param>
		/// <returns>Objects array with unique column values</returns>
		// Token: 0x0600E3C7 RID: 58311
		object[] GetFilteredColumn(int columnIndex);

		/// <summary>
		/// Return sorted unique column's content
		/// </summary>
		/// <param name="columnIndex">Column index</param>
		/// <returns>Objects array with unique column values sorted ascending</returns>
		// Token: 0x0600E3C8 RID: 58312
		object[] GetSortedAndFilteredColumn(int columnIndex);

		/// <summary>
		/// Returns true if given column contains numeric values
		/// </summary>
		/// <param name="columnIndex">Column index</param>
		/// <returns>True if data source column contains numeric values</returns>
		// Token: 0x0600E3C9 RID: 58313
		bool IsColumnNumeric(int columnIndex);

		/// <summary>
		/// Returns true if given column contains string type values
		/// </summary>
		/// <param name="columnIndex">Column index</param>
		/// <returns>True if data source column contains string values</returns>
		// Token: 0x0600E3CA RID: 58314
		bool IsColumnString(int columnIndex);

		/// <summary>
		/// Returns true if value at the given position is numeric
		/// </summary>
		/// <param name="rowIndex">Row position index of data item in a data source</param>
		/// <param name="columnIndex">Column index of data item in a data source</param>
		/// <returns>True if data item contains numeric value at given row and column</returns>
		// Token: 0x0600E3CB RID: 58315
		bool IsItemNumeric(int rowIndex, int columnIndex);

		/// <summary>
		/// Returns possible groups column used for automatic data binding
		/// </summary>
		/// <returns>Automatically found possible column with repeating values for a data grouping</returns>
		/// <remarks>Only the first found numeric column will be checked. 
		/// If such column is not found or does not contain repeatable values the -1 will be returned
		/// </remarks>
		// Token: 0x0600E3CC RID: 58316
		int GetGroupsColumnIndex();

		/// <summary>
		/// Returns possible column used as labels source when group column present
		/// </summary>
		/// <param name="groupColumn">DataGroupColumn index in a data source</param>
		/// <returns>Column index that can be used as a series item labels source</returns>
		// Token: 0x0600E3CD RID: 58317
		int GetLabelsColumnIndex(int groupColumn);

		/// <summary>
		/// Returns possible series items X values column
		/// </summary>
		/// <returns>Possible series items X values column's index or -1 if no proper column found</returns>      
		// Token: 0x0600E3CE RID: 58318
		int GetValuesXColumnIndex();

		/// <summary>
		/// Returns possible series items Y values column
		/// </summary>
		/// <returns>Possible numeric columns array available for a data binding</returns>
		// Token: 0x0600E3CF RID: 58319
		int GetValuesYColumnIndex();

		/// <summary>
		/// Returns all possible series items Y values columns
		/// </summary>
		/// <returns>Possible numeric columns array available for a data binding</returns>
		// Token: 0x0600E3D0 RID: 58320
		int[] GetValuesYColumns();

		/// <summary>
		/// Returns possible Gantt series items values columns array
		/// </summary>
		/// <returns>Data source columns array available for a Gantt series data binding (X, Y, X2, Y2 values)</returns>
		// Token: 0x0600E3D1 RID: 58321
		int[] GetGanttValuesColumns();
	}
}
