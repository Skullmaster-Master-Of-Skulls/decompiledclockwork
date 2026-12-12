using System;

namespace System.Data
{
	// Token: 0x0200006D RID: 109
	internal sealed class DataError
	{
		// Token: 0x0600057D RID: 1405 RVA: 0x001ED158 File Offset: 0x001EC558
		internal DataError()
		{
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x001ED178 File Offset: 0x001EC578
		internal DataError(string rowError)
		{
			this.SetText(rowError);
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x0600057F RID: 1407 RVA: 0x001ED1A8 File Offset: 0x001EC5A8
		// (set) Token: 0x06000580 RID: 1408 RVA: 0x001ED1C8 File Offset: 0x001EC5C8
		internal string Text
		{
			get
			{
				return this.rowError;
			}
			set
			{
				this.SetText(value);
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000581 RID: 1409 RVA: 0x001ED1E8 File Offset: 0x001EC5E8
		internal bool HasErrors
		{
			get
			{
				return this.rowError.Length != 0 || this.count != 0;
			}
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x001ED218 File Offset: 0x001EC618
		internal void SetColumnError(DataColumn column, string error)
		{
			if (error == null || error.Length == 0)
			{
				this.Clear(column);
				return;
			}
			if (this.errorList == null)
			{
				this.errorList = new DataError.ColumnError[1];
			}
			int num = this.IndexOf(column);
			this.errorList[num].column = column;
			this.errorList[num].error = error;
			column.errors++;
			if (num == this.count)
			{
				this.count++;
			}
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x001ED2A8 File Offset: 0x001EC6A8
		internal string GetColumnError(DataColumn column)
		{
			for (int i = 0; i < this.count; i++)
			{
				if (this.errorList[i].column == column)
				{
					return this.errorList[i].error;
				}
			}
			return string.Empty;
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x001ED2F8 File Offset: 0x001EC6F8
		internal void Clear(DataColumn column)
		{
			if (this.count == 0)
			{
				return;
			}
			for (int i = 0; i < this.count; i++)
			{
				if (this.errorList[i].column == column)
				{
					Array.Copy(this.errorList, i + 1, this.errorList, i, this.count - i - 1);
					this.count--;
					column.errors--;
				}
			}
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x001ED378 File Offset: 0x001EC778
		internal void Clear()
		{
			for (int i = 0; i < this.count; i++)
			{
				this.errorList[i].column.errors--;
			}
			this.count = 0;
			this.rowError = string.Empty;
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x001ED3C8 File Offset: 0x001EC7C8
		internal DataColumn[] GetColumnsInError()
		{
			DataColumn[] array = new DataColumn[this.count];
			for (int i = 0; i < this.count; i++)
			{
				array[i] = this.errorList[i].column;
			}
			return array;
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x001ED408 File Offset: 0x001EC808
		private void SetText(string errorText)
		{
			if (errorText == null)
			{
				errorText = string.Empty;
			}
			this.rowError = errorText;
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x001ED428 File Offset: 0x001EC828
		internal int IndexOf(DataColumn column)
		{
			for (int i = 0; i < this.count; i++)
			{
				if (this.errorList[i].column == column)
				{
					return i;
				}
			}
			if (this.count >= this.errorList.Length)
			{
				int num = Math.Min(this.count * 2, column.Table.Columns.Count);
				DataError.ColumnError[] array = new DataError.ColumnError[num];
				Array.Copy(this.errorList, 0, array, 0, this.count);
				this.errorList = array;
			}
			return this.count;
		}

		// Token: 0x04000719 RID: 1817
		internal const int initialCapacity = 1;

		// Token: 0x0400071A RID: 1818
		private string rowError = string.Empty;

		// Token: 0x0400071B RID: 1819
		private int count;

		// Token: 0x0400071C RID: 1820
		private DataError.ColumnError[] errorList;

		// Token: 0x0200006E RID: 110
		internal struct ColumnError
		{
			// Token: 0x0400071D RID: 1821
			internal DataColumn column;

			// Token: 0x0400071E RID: 1822
			internal string error;
		}
	}
}
