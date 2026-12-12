using System;
using System.Collections;

namespace Telerik.Charting
{
	/// <summary>
	/// Helper class for data binding on the strongly typed lists of objects that can be accessed by index
	/// </summary>
	// Token: 0x020016FB RID: 5883
	internal class ListDataHelper : DataHelper
	{
		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="list">Data source that implements IList interface</param>
		// Token: 0x0600E47E RID: 58494 RVA: 0x0032B5EB File Offset: 0x003297EB
		public ListDataHelper(IList list)
		{
			this.data = list;
			if (this.data != null)
			{
				this.rowsCount = this.data.Count;
			}
		}

		/// <summary>
		/// Gets the data source rows count
		/// </summary>
		// Token: 0x170045BB RID: 17851
		// (get) Token: 0x0600E47F RID: 58495 RVA: 0x0032B61A File Offset: 0x0032981A
		public override int RowsCount
		{
			get
			{
				return this.rowsCount;
			}
		}

		/// <summary>
		/// Gets the data source columns count
		/// </summary>
		// Token: 0x170045BC RID: 17852
		// (get) Token: 0x0600E480 RID: 58496 RVA: 0x0032B622 File Offset: 0x00329822
		public override int ColumnsCount
		{
			get
			{
				return this.columnsCount;
			}
		}

		/// <summary>
		/// Return the object value at the given row and column
		/// </summary>
		/// <param name="rowIndex">Row position index</param>
		/// <param name="columnIndex">Column index</param>
		/// <returns>Object value at given column and row from data source</returns>
		// Token: 0x0600E481 RID: 58497 RVA: 0x0032B62C File Offset: 0x0032982C
		public override object GetObjectValue(int rowIndex, int columnIndex)
		{
			object obj = null;
			if (rowIndex >= 0 && rowIndex < this.RowsCount && columnIndex >= 0 && columnIndex < this.ColumnsCount)
			{
				obj = this.data[rowIndex];
			}
			if (obj == DBNull.Value)
			{
				obj = null;
			}
			return obj;
		}

		/// <summary>
		/// Returns true if given column contains numeric values
		/// </summary>
		/// <param name="columnIndex">Column index</param>
		/// <returns>True if data source column contains numeric values</returns>
		// Token: 0x0600E482 RID: 58498 RVA: 0x0032B670 File Offset: 0x00329870
		public override bool IsColumnNumeric(int columnIndex)
		{
			return columnIndex >= 0 && columnIndex < this.ColumnsCount && this.data[columnIndex] != null && (DataHelper.IsTypeNumeric(this.data[columnIndex].GetType()) || DataHelper.IsValueNumeric(this.data[columnIndex]));
		}

		/// <summary>
		/// Returns true if given column contains string type values
		/// </summary>
		/// <param name="columnIndex">Column index</param>
		/// <returns>True if data source column contains string values</returns>
		// Token: 0x0600E483 RID: 58499 RVA: 0x0032B6C5 File Offset: 0x003298C5
		public override bool IsColumnString(int columnIndex)
		{
			return columnIndex >= 0 && columnIndex < this.ColumnsCount && this.data[columnIndex] != null && DataHelper.IsTypeString(this.data[columnIndex].GetType());
		}

		/// <summary>
		/// Returns column index in a data list by column name
		/// </summary>
		/// <param name="columnName">Column name in data list</param>
		/// <remarks>Unsupported by current DataHelper</remarks>
		/// <returns>Always returns -1</returns>
		// Token: 0x0600E484 RID: 58500 RVA: 0x0032B6FA File Offset: 0x003298FA
		public override int GetColumnIndex(string columnName)
		{
			return -1;
		}

		/// <summary>
		/// Returns column name in a data list by column index
		/// </summary>
		/// <param name="columnIndex">Column index</param>
		/// <returns>Empty string, because it is unsupported by current DataHelper</returns>
		// Token: 0x0600E485 RID: 58501 RVA: 0x0032B6FD File Offset: 0x003298FD
		public override string GetColumnName(int columnIndex)
		{
			return string.Empty;
		}

		/// <summary>
		/// Returns false, because current data source does not support columns naming
		/// </summary>
		// Token: 0x170045BD RID: 17853
		// (get) Token: 0x0600E486 RID: 58502 RVA: 0x0032B704 File Offset: 0x00329904
		public override bool ColumnNameSupported
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040041F1 RID: 16881
		internal IList data;

		// Token: 0x040041F2 RID: 16882
		private int rowsCount;

		// Token: 0x040041F3 RID: 16883
		private int columnsCount = 1;
	}
}
