using System;
using System.Data;

namespace System.Web.UI.Design
{
	/// <summary>The <see cref="T:System.Web.UI.Design.DataSetSchema" /> class represents the structure, or schema, of a data source. This class cannot be inherited.</summary>
	// Token: 0x02000028 RID: 40
	public sealed class DataSetSchema : IDataSourceSchema
	{
		/// <summary>Creates an instance of the <see cref="T:System.Web.UI.Design.DataSetSchema" /> class using a specified <see cref="T:System.Data.DataSet" />.</summary>
		/// <param name="dataSet">The <see cref="T:System.Data.DataSet" /> that the <see cref="T:System.Web.UI.Design.DataSetSchema" /> instance will describe.</param>
		// Token: 0x0600014A RID: 330 RVA: 0x0000C22D File Offset: 0x0000A42D
		public DataSetSchema(DataSet dataSet)
		{
			if (dataSet == null)
			{
				throw new ArgumentNullException("dataSet");
			}
			this._dataSet = dataSet;
		}

		/// <summary>Gets an array containing information about each view in the data source.</summary>
		/// <returns>An array of <see cref="T:System.Web.UI.Design.IDataSourceViewSchema" /> objects.</returns>
		// Token: 0x0600014B RID: 331 RVA: 0x0000C24C File Offset: 0x0000A44C
		public IDataSourceViewSchema[] GetViews()
		{
			DataTableCollection tables = this._dataSet.Tables;
			DataSetViewSchema[] array = new DataSetViewSchema[tables.Count];
			for (int i = 0; i < tables.Count; i++)
			{
				array[i] = new DataSetViewSchema(tables[i]);
			}
			return array;
		}

		// Token: 0x04000111 RID: 273
		private DataSet _dataSet;
	}
}
