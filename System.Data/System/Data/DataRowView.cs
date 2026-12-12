using System;
using System.ComponentModel;

namespace System.Data
{
	// Token: 0x02000092 RID: 146
	public class DataRowView : ICustomTypeDescriptor, IEditableObject, IDataErrorInfo, INotifyPropertyChanged
	{
		// Token: 0x0600083B RID: 2107 RVA: 0x001F7E58 File Offset: 0x001F7258
		internal DataRowView(DataView dataView, DataRow row)
		{
			this.dataView = dataView;
			this._row = row;
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x001F7E88 File Offset: 0x001F7288
		public override bool Equals(object other)
		{
			return object.ReferenceEquals(this, other);
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x001F7EA8 File Offset: 0x001F72A8
		public override int GetHashCode()
		{
			return this.Row.GetHashCode();
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x0600083E RID: 2110 RVA: 0x001F7EC8 File Offset: 0x001F72C8
		public DataView DataView
		{
			get
			{
				return this.dataView;
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x0600083F RID: 2111 RVA: 0x001F7EE8 File Offset: 0x001F72E8
		internal int ObjectID
		{
			get
			{
				return this._row.ObjectID;
			}
		}

		// Token: 0x17000101 RID: 257
		public object this[int ndx]
		{
			get
			{
				return this.Row[ndx, this.RowVersionDefault];
			}
			set
			{
				if (!this.dataView.AllowEdit && !this.IsNew)
				{
					throw ExceptionBuilder.CanNotEdit();
				}
				this.SetColumnValue(this.dataView.Table.Columns[ndx], value);
			}
		}

		// Token: 0x17000102 RID: 258
		public object this[string property]
		{
			get
			{
				DataColumn dataColumn = this.dataView.Table.Columns[property];
				if (dataColumn != null)
				{
					return this.Row[dataColumn, this.RowVersionDefault];
				}
				if (this.dataView.Table.DataSet != null && this.dataView.Table.DataSet.Relations.Contains(property))
				{
					return this.CreateChildView(property);
				}
				throw ExceptionBuilder.PropertyNotFound(property, this.dataView.Table.TableName);
			}
			set
			{
				DataColumn dataColumn = this.dataView.Table.Columns[property];
				if (dataColumn == null)
				{
					throw ExceptionBuilder.SetFailed(property);
				}
				if (!this.dataView.AllowEdit && !this.IsNew)
				{
					throw ExceptionBuilder.CanNotEdit();
				}
				this.SetColumnValue(dataColumn, value);
			}
		}

		// Token: 0x17000103 RID: 259
		string IDataErrorInfo.this[string colName]
		{
			get
			{
				return this.Row.GetColumnError(colName);
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000845 RID: 2117 RVA: 0x001F8088 File Offset: 0x001F7488
		string IDataErrorInfo.Error
		{
			get
			{
				return this.Row.RowError;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000846 RID: 2118 RVA: 0x001F80A8 File Offset: 0x001F74A8
		public DataRowVersion RowVersion
		{
			get
			{
				return this.RowVersionDefault & (DataRowVersion)(-1025);
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000847 RID: 2119 RVA: 0x001F80C8 File Offset: 0x001F74C8
		private DataRowVersion RowVersionDefault
		{
			get
			{
				return this.Row.GetDefaultRowVersion(this.dataView.RowStateFilter);
			}
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x001F80F8 File Offset: 0x001F74F8
		internal int GetRecord()
		{
			return this.Row.GetRecordFromVersion(this.RowVersionDefault);
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x001F8118 File Offset: 0x001F7518
		internal object GetColumnValue(DataColumn column)
		{
			return this.Row[column, this.RowVersionDefault];
		}

		// Token: 0x0600084A RID: 2122 RVA: 0x001F8138 File Offset: 0x001F7538
		internal void SetColumnValue(DataColumn column, object value)
		{
			if (this.delayBeginEdit)
			{
				this.delayBeginEdit = false;
				this.Row.BeginEdit();
			}
			if (DataRowVersion.Original == this.RowVersionDefault)
			{
				throw ExceptionBuilder.SetFailed(column.ColumnName);
			}
			this.Row[column] = value;
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x001F8188 File Offset: 0x001F7588
		public DataView CreateChildView(DataRelation relation)
		{
			if (relation == null || relation.ParentKey.Table != this.DataView.Table)
			{
				throw ExceptionBuilder.CreateChildView();
			}
			int record = this.GetRecord();
			object[] keyValues = relation.ParentKey.GetKeyValues(record);
			RelatedView relatedView = new RelatedView(relation.ChildColumnsReference, keyValues);
			relatedView.SetIndex("", DataViewRowState.CurrentRows, null);
			relatedView.SetDataViewManager(this.DataView.DataViewManager);
			return relatedView;
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x001F8208 File Offset: 0x001F7608
		public DataView CreateChildView(string relationName)
		{
			return this.CreateChildView(this.DataView.Table.ChildRelations[relationName]);
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x0600084D RID: 2125 RVA: 0x001F8238 File Offset: 0x001F7638
		public DataRow Row
		{
			get
			{
				return this._row;
			}
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x001F8258 File Offset: 0x001F7658
		public void BeginEdit()
		{
			this.delayBeginEdit = true;
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x001F8278 File Offset: 0x001F7678
		public void CancelEdit()
		{
			DataRow row = this.Row;
			if (this.IsNew)
			{
				this.dataView.FinishAddNew(false);
			}
			else
			{
				row.CancelEdit();
			}
			this.delayBeginEdit = false;
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x001F82B8 File Offset: 0x001F76B8
		public void EndEdit()
		{
			if (this.IsNew)
			{
				this.dataView.FinishAddNew(true);
			}
			else
			{
				this.Row.EndEdit();
			}
			this.delayBeginEdit = false;
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000851 RID: 2129 RVA: 0x001F82F8 File Offset: 0x001F76F8
		public bool IsNew
		{
			get
			{
				return this._row == this.dataView.addNewRow;
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000852 RID: 2130 RVA: 0x001F8318 File Offset: 0x001F7718
		public bool IsEdit
		{
			get
			{
				return this.Row.HasVersion(DataRowVersion.Proposed) || this.delayBeginEdit;
			}
		}

		// Token: 0x06000853 RID: 2131 RVA: 0x001F8348 File Offset: 0x001F7748
		public void Delete()
		{
			this.dataView.Delete(this.Row);
		}

		// Token: 0x06000854 RID: 2132 RVA: 0x001F8368 File Offset: 0x001F7768
		AttributeCollection ICustomTypeDescriptor.GetAttributes()
		{
			return new AttributeCollection(null);
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x001F8388 File Offset: 0x001F7788
		string ICustomTypeDescriptor.GetClassName()
		{
			return null;
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x001F8398 File Offset: 0x001F7798
		string ICustomTypeDescriptor.GetComponentName()
		{
			return null;
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x001F83A8 File Offset: 0x001F77A8
		TypeConverter ICustomTypeDescriptor.GetConverter()
		{
			return null;
		}

		// Token: 0x06000858 RID: 2136 RVA: 0x001F83B8 File Offset: 0x001F77B8
		EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
		{
			return null;
		}

		// Token: 0x06000859 RID: 2137 RVA: 0x001F83C8 File Offset: 0x001F77C8
		PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
		{
			return null;
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x001F83D8 File Offset: 0x001F77D8
		object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
		{
			return null;
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x001F83E8 File Offset: 0x001F77E8
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
		{
			return new EventDescriptorCollection(null);
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x001F8408 File Offset: 0x001F7808
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attributes)
		{
			return new EventDescriptorCollection(null);
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x001F8428 File Offset: 0x001F7828
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
		{
			return ((ICustomTypeDescriptor)this).GetProperties(null);
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x001F8448 File Offset: 0x001F7848
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attributes)
		{
			if (this.dataView.Table == null)
			{
				return DataRowView.zeroPropertyDescriptorCollection;
			}
			return this.dataView.Table.GetPropertyDescriptorCollection(attributes);
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x001F8488 File Offset: 0x001F7888
		object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
		{
			return this;
		}

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06000860 RID: 2144 RVA: 0x001F8498 File Offset: 0x001F7898
		// (remove) Token: 0x06000861 RID: 2145 RVA: 0x001F84C8 File Offset: 0x001F78C8
		public event PropertyChangedEventHandler PropertyChanged
		{
			add
			{
				this.onPropertyChanged = (PropertyChangedEventHandler)Delegate.Combine(this.onPropertyChanged, value);
			}
			remove
			{
				this.onPropertyChanged = (PropertyChangedEventHandler)Delegate.Remove(this.onPropertyChanged, value);
			}
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x001F84F8 File Offset: 0x001F78F8
		internal void RaisePropertyChangedEvent(string propName)
		{
			if (this.onPropertyChanged != null)
			{
				this.onPropertyChanged(this, new PropertyChangedEventArgs(propName));
			}
		}

		// Token: 0x04000793 RID: 1939
		private readonly DataView dataView;

		// Token: 0x04000794 RID: 1940
		private readonly DataRow _row;

		// Token: 0x04000795 RID: 1941
		private bool delayBeginEdit;

		// Token: 0x04000796 RID: 1942
		private static PropertyDescriptorCollection zeroPropertyDescriptorCollection = new PropertyDescriptorCollection(null);

		// Token: 0x04000797 RID: 1943
		private PropertyChangedEventHandler onPropertyChanged;
	}
}
