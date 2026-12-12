using System;
using System.ComponentModel;

namespace System.Data
{
	// Token: 0x020000D6 RID: 214
	internal sealed class DataTableReaderListener
	{
		// Token: 0x06000E10 RID: 3600 RVA: 0x00075538 File Offset: 0x00074938
		internal DataTableReaderListener(DataTableReader reader)
		{
			if (reader == null)
			{
				throw ExceptionBuilder.ArgumentNull("DataTableReader");
			}
			if (this.currentDataTable != null)
			{
				this.UnSubscribeEvents();
			}
			this.readerWeak = new WeakReference(reader);
			this.currentDataTable = reader.CurrentDataTable;
			if (this.currentDataTable != null)
			{
				this.SubscribeEvents();
			}
		}

		// Token: 0x06000E11 RID: 3601 RVA: 0x00075590 File Offset: 0x00074990
		internal void CleanUp()
		{
			this.UnSubscribeEvents();
		}

		// Token: 0x06000E12 RID: 3602 RVA: 0x000755A4 File Offset: 0x000749A4
		internal void UpdataTable(DataTable datatable)
		{
			if (datatable == null)
			{
				throw ExceptionBuilder.ArgumentNull("DataTable");
			}
			this.UnSubscribeEvents();
			this.currentDataTable = datatable;
			this.SubscribeEvents();
		}

		// Token: 0x06000E13 RID: 3603 RVA: 0x000755D4 File Offset: 0x000749D4
		private void SubscribeEvents()
		{
			if (this.currentDataTable == null)
			{
				return;
			}
			if (this.isSubscribed)
			{
				return;
			}
			this.currentDataTable.Columns.ColumnPropertyChanged += this.SchemaChanged;
			this.currentDataTable.Columns.CollectionChanged += this.SchemaChanged;
			this.currentDataTable.RowChanged += this.DataChanged;
			this.currentDataTable.RowDeleted += this.DataChanged;
			this.currentDataTable.TableCleared += this.DataTableCleared;
			this.isSubscribed = true;
		}

		// Token: 0x06000E14 RID: 3604 RVA: 0x00075678 File Offset: 0x00074A78
		private void UnSubscribeEvents()
		{
			if (this.currentDataTable == null)
			{
				return;
			}
			if (!this.isSubscribed)
			{
				return;
			}
			this.currentDataTable.Columns.ColumnPropertyChanged -= this.SchemaChanged;
			this.currentDataTable.Columns.CollectionChanged -= this.SchemaChanged;
			this.currentDataTable.RowChanged -= this.DataChanged;
			this.currentDataTable.RowDeleted -= this.DataChanged;
			this.currentDataTable.TableCleared -= this.DataTableCleared;
			this.isSubscribed = false;
		}

		// Token: 0x06000E15 RID: 3605 RVA: 0x0007571C File Offset: 0x00074B1C
		private void DataTableCleared(object sender, DataTableClearEventArgs e)
		{
			DataTableReader dataTableReader = (DataTableReader)this.readerWeak.Target;
			if (dataTableReader != null)
			{
				dataTableReader.DataTableCleared();
				return;
			}
			this.UnSubscribeEvents();
		}

		// Token: 0x06000E16 RID: 3606 RVA: 0x0007574C File Offset: 0x00074B4C
		private void SchemaChanged(object sender, CollectionChangeEventArgs e)
		{
			DataTableReader dataTableReader = (DataTableReader)this.readerWeak.Target;
			if (dataTableReader != null)
			{
				dataTableReader.SchemaChanged();
				return;
			}
			this.UnSubscribeEvents();
		}

		// Token: 0x06000E17 RID: 3607 RVA: 0x0007577C File Offset: 0x00074B7C
		private void DataChanged(object sender, DataRowChangeEventArgs args)
		{
			DataTableReader dataTableReader = (DataTableReader)this.readerWeak.Target;
			if (dataTableReader != null)
			{
				dataTableReader.DataChanged(args);
				return;
			}
			this.UnSubscribeEvents();
		}

		// Token: 0x04000415 RID: 1045
		private DataTable currentDataTable;

		// Token: 0x04000416 RID: 1046
		private bool isSubscribed;

		// Token: 0x04000417 RID: 1047
		private WeakReference readerWeak;
	}
}
