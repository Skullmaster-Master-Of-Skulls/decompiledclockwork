using System;
using System.Data;
using System.IO;

namespace ImportExportClassLibrary
{
	// Token: 0x0200003A RID: 58
	public class ImportData
	{
		// Token: 0x0600020C RID: 524 RVA: 0x00015F80 File Offset: 0x00014F80
		public static DataTable ImportDataTable(string filename, string tableName, out Exception ex)
		{
			string text = Path.GetExtension(filename).ToLower().Trim();
			DataTable dataTable2;
			try
			{
				DataTable dataTable = null;
				string text2;
				if ((text2 = text) == null || (!(text2 == ".xls") && !(text2 == ".mdb")))
				{
					dataTable = CsvParser.Parse(new StreamReader(filename));
				}
				ex = null;
				dataTable2 = dataTable;
			}
			catch (Exception ex2)
			{
				ex = ex2;
				dataTable2 = null;
			}
			return dataTable2;
		}
	}
}
