using System;
using System.Collections;
using System.ComponentModel;

namespace System.Data
{
	/// <summary>Contains a read-only collection of <see cref="T:System.Data.DataViewSetting" /> objects for each <see cref="T:System.Data.DataTable" /> in a <see cref="T:System.Data.DataSet" />.</summary>
	// Token: 0x020000DE RID: 222
	[Editor("Microsoft.VSDesigner.Data.Design.DataViewSettingsCollectionEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public class DataViewSettingCollection : ICollection, IEnumerable
	{
		// Token: 0x06000EF9 RID: 3833 RVA: 0x00078B8C File Offset: 0x00077F8C
		internal DataViewSettingCollection(DataViewManager dataViewManager)
		{
			if (dataViewManager == null)
			{
				throw ExceptionBuilder.ArgumentNull("dataViewManager");
			}
			this.dataViewManager = dataViewManager;
		}

		/// <summary>Gets the <see cref="T:System.Data.DataViewSetting" /> objects of the specified <see cref="T:System.Data.DataTable" /> from the collection.</summary>
		/// <param name="table">The <see cref="T:System.Data.DataTable" /> to find.</param>
		/// <returns>A collection of <see cref="T:System.Data.DataViewSetting" /> objects.</returns>
		// Token: 0x1700023E RID: 574
		public virtual DataViewSetting this[DataTable table]
		{
			get
			{
				if (table == null)
				{
					throw ExceptionBuilder.ArgumentNull("table");
				}
				DataViewSetting dataViewSetting = (DataViewSetting)this.list[table];
				if (dataViewSetting == null)
				{
					dataViewSetting = new DataViewSetting();
					this[table] = dataViewSetting;
				}
				return dataViewSetting;
			}
			set
			{
				if (table == null)
				{
					throw ExceptionBuilder.ArgumentNull("table");
				}
				value.SetDataViewManager(this.dataViewManager);
				value.SetDataTable(table);
				this.list[table] = value;
			}
		}

		// Token: 0x06000EFC RID: 3836 RVA: 0x00078C3C File Offset: 0x0007803C
		private DataTable GetTable(string tableName)
		{
			DataTable dataTable = null;
			DataSet dataSet = this.dataViewManager.DataSet;
			if (dataSet != null)
			{
				dataTable = dataSet.Tables[tableName];
			}
			return dataTable;
		}

		// Token: 0x06000EFD RID: 3837 RVA: 0x00078C68 File Offset: 0x00078068
		private DataTable GetTable(int index)
		{
			DataTable dataTable = null;
			DataSet dataSet = this.dataViewManager.DataSet;
			if (dataSet != null)
			{
				dataTable = dataSet.Tables[index];
			}
			return dataTable;
		}

		/// <summary>Gets the <see cref="T:System.Data.DataViewSetting" /> of the <see cref="T:System.Data.DataTable" /> specified by its name.</summary>
		/// <param name="tableName">The name of the <see cref="T:System.Data.DataTable" /> to find.</param>
		/// <returns>A collection of <see cref="T:System.Data.DataViewSetting" /> objects.</returns>
		// Token: 0x1700023F RID: 575
		public virtual DataViewSetting this[string tableName]
		{
			get
			{
				DataTable table = this.GetTable(tableName);
				if (table != null)
				{
					return this[table];
				}
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Data.DataViewSetting" /> objects of the <see cref="T:System.Data.DataTable" /> specified by its index.</summary>
		/// <param name="index">The zero-based index of the <see cref="T:System.Data.DataTable" /> to find.</param>
		/// <returns>A collection of <see cref="T:System.Data.DataViewSetting" /> objects.</returns>
		// Token: 0x17000240 RID: 576
		public virtual DataViewSetting this[int index]
		{
			get
			{
				DataTable table = this.GetTable(index);
				if (table != null)
				{
					return this[table];
				}
				return null;
			}
			set
			{
				DataTable table = this.GetTable(index);
				if (table != null)
				{
					this[table] = value;
				}
			}
		}

		/// <summary>Copies the collection objects to a one-dimensional <see cref="T:System.Array" /> instance starting at the specified index.</summary>
		/// <param name="ar">The one-dimensional <see cref="T:System.Array" /> that is the destination of the values copied from the collection.</param>
		/// <param name="index">The index of the array at which to start inserting.</param>
		// Token: 0x06000F01 RID: 3841 RVA: 0x00078CFC File Offset: 0x000780FC
		public void CopyTo(Array ar, int index)
		{
			foreach (object obj in this)
			{
				ar.SetValue(obj, index++);
			}
		}

		/// <summary>Copies the collection objects to a one-dimensional <see cref="T:System.Array" /> instance starting at the specified index.</summary>
		/// <param name="ar">The one-dimensional <see cref="T:System.Array" /> that is the destination of the values copied from the collection.</param>
		/// <param name="index">The index of the array at which to start inserting.</param>
		// Token: 0x06000F02 RID: 3842 RVA: 0x00078D2C File Offset: 0x0007812C
		public void CopyTo(DataViewSetting[] ar, int index)
		{
			foreach (object obj in this)
			{
				ar.SetValue(obj, index++);
			}
		}

		/// <summary>Gets the number of <see cref="T:System.Data.DataViewSetting" /> objects in the <see cref="T:System.Data.DataViewSettingCollection" />.</summary>
		/// <returns>The number of <see cref="T:System.Data.DataViewSetting" /> objects in the collection.</returns>
		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000F03 RID: 3843 RVA: 0x00078D5C File Offset: 0x0007815C
		[Browsable(false)]
		public virtual int Count
		{
			get
			{
				DataSet dataSet = this.dataViewManager.DataSet;
				if (dataSet != null)
				{
					return dataSet.Tables.Count;
				}
				return 0;
			}
		}

		/// <summary>Gets an <see cref="T:System.Collections.IEnumerator" /> for the collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> object.</returns>
		// Token: 0x06000F04 RID: 3844 RVA: 0x00078D88 File Offset: 0x00078188
		public IEnumerator GetEnumerator()
		{
			return new DataViewSettingCollection.DataViewSettingsEnumerator(this.dataViewManager);
		}

		/// <summary>Gets a value that indicates whether the <see cref="T:System.Data.DataViewSettingCollection" /> is read-only.</summary>
		/// <returns>Always returns <see langword="true" /> to indicate the collection is read-only.</returns>
		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000F05 RID: 3845 RVA: 0x00078DA0 File Offset: 0x000781A0
		[Browsable(false)]
		public bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets a value that indicates whether access to the <see cref="T:System.Data.DataViewSettingCollection" /> is synchronized (thread-safe).</summary>
		/// <returns>This property is always <see langword="false" />, unless overridden by a derived class.</returns>
		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000F06 RID: 3846 RVA: 0x00078DB0 File Offset: 0x000781B0
		[Browsable(false)]
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Data.DataViewSettingCollection" />.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Data.DataViewSettingCollection" />.</returns>
		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000F07 RID: 3847 RVA: 0x00078DC0 File Offset: 0x000781C0
		[Browsable(false)]
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06000F08 RID: 3848 RVA: 0x00078DD0 File Offset: 0x000781D0
		internal void Remove(DataTable table)
		{
			this.list.Remove(table);
		}

		// Token: 0x04000453 RID: 1107
		private readonly DataViewManager dataViewManager;

		// Token: 0x04000454 RID: 1108
		private readonly Hashtable list = new Hashtable();

		// Token: 0x0200034F RID: 847
		private sealed class DataViewSettingsEnumerator : IEnumerator
		{
			// Token: 0x06003409 RID: 13321 RVA: 0x0013FEB8 File Offset: 0x0013F2B8
			public DataViewSettingsEnumerator(DataViewManager dvm)
			{
				DataSet dataSet = dvm.DataSet;
				if (dataSet != null)
				{
					this.dataViewSettings = dvm.DataViewSettings;
					this.tableEnumerator = dvm.DataSet.Tables.GetEnumerator();
					return;
				}
				this.dataViewSettings = null;
				this.tableEnumerator = DataSet.zeroTables.GetEnumerator();
			}

			// Token: 0x0600340A RID: 13322 RVA: 0x0013FF10 File Offset: 0x0013F310
			public bool MoveNext()
			{
				return this.tableEnumerator.MoveNext();
			}

			// Token: 0x0600340B RID: 13323 RVA: 0x0013FF28 File Offset: 0x0013F328
			public void Reset()
			{
				this.tableEnumerator.Reset();
			}

			// Token: 0x17000840 RID: 2112
			// (get) Token: 0x0600340C RID: 13324 RVA: 0x0013FF40 File Offset: 0x0013F340
			public object Current
			{
				get
				{
					return this.dataViewSettings[(DataTable)this.tableEnumerator.Current];
				}
			}

			// Token: 0x04001EBB RID: 7867
			private DataViewSettingCollection dataViewSettings;

			// Token: 0x04001EBC RID: 7868
			private IEnumerator tableEnumerator;
		}
	}
}
