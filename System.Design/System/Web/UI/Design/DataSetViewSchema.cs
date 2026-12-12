using System;
using System.Collections.Generic;
using System.Data;

namespace System.Web.UI.Design
{
	/// <summary>Represents the structure, or schema, of a <see cref="T:System.Data.DataTable" />. This class cannot be inherited.</summary>
	// Token: 0x02000029 RID: 41
	public sealed class DataSetViewSchema : IDataSourceViewSchema
	{
		/// <summary>Creates an instance of the <see cref="T:System.Web.UI.Design.DataSetViewSchema" /> class using a specified <see cref="T:System.Data.DataTable" />.</summary>
		/// <param name="dataTable">The <see cref="T:System.Data.DataTable" /> that the <see cref="T:System.Web.UI.Design.DataSetViewSchema" /> instance will describe.</param>
		// Token: 0x0600014C RID: 332 RVA: 0x0000C294 File Offset: 0x0000A494
		public DataSetViewSchema(DataTable dataTable)
		{
			if (dataTable == null)
			{
				throw new ArgumentNullException("dataTable");
			}
			this._dataTable = dataTable;
		}

		/// <summary>Gets the name of the view using its <see cref="P:System.Data.DataTable.TableName" /> property.</summary>
		/// <returns>The name of the view.</returns>
		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600014D RID: 333 RVA: 0x0000C2B1 File Offset: 0x0000A4B1
		public string Name
		{
			get
			{
				return this._dataTable.TableName;
			}
		}

		/// <summary>Gets an array representing the child views contained in the current view.</summary>
		/// <returns>
		///   <see langword="null" />.</returns>
		// Token: 0x0600014E RID: 334 RVA: 0x00003598 File Offset: 0x00001798
		public IDataSourceViewSchema[] GetChildren()
		{
			return null;
		}

		/// <summary>Gets an array containing information about each data field in the view.</summary>
		/// <returns>An array of <see cref="T:System.Web.UI.Design.IDataSourceFieldSchema" /> objects.</returns>
		// Token: 0x0600014F RID: 335 RVA: 0x0000C2C0 File Offset: 0x0000A4C0
		public IDataSourceFieldSchema[] GetFields()
		{
			List<DataSetFieldSchema> list = new List<DataSetFieldSchema>();
			foreach (object obj in this._dataTable.Columns)
			{
				DataColumn dataColumn = (DataColumn)obj;
				if (dataColumn.ColumnMapping != MappingType.Hidden)
				{
					list.Add(new DataSetFieldSchema(dataColumn));
				}
			}
			return list.ToArray();
		}

		// Token: 0x04000112 RID: 274
		private DataTable _dataTable;
	}
}
