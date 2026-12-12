using System;
using System.Data.Common;
using System.Text;

namespace System.Data.OleDb
{
	// Token: 0x0200023F RID: 575
	internal sealed class Bindings
	{
		// Token: 0x060023AD RID: 9133 RVA: 0x000F5B38 File Offset: 0x000F4F38
		private Bindings(int count)
		{
			this._count = count;
			this._dbbindings = new tagDBBINDING[count];
			for (int i = 0; i < this._dbbindings.Length; i++)
			{
				this._dbbindings[i] = new tagDBBINDING();
			}
			this._dbcolumns = new tagDBCOLUMNACCESS[count];
		}

		// Token: 0x060023AE RID: 9134 RVA: 0x000F5B8C File Offset: 0x000F4F8C
		internal Bindings(OleDbParameter[] parameters, int collectionChangeID)
			: this(parameters.Length)
		{
			this._bindInfo = new tagDBPARAMBINDINFO[parameters.Length];
			this._parameters = parameters;
			this._collectionChangeID = collectionChangeID;
			this._ifIRowsetElseIRow = true;
		}

		// Token: 0x060023AF RID: 9135 RVA: 0x000F5BC8 File Offset: 0x000F4FC8
		internal Bindings(OleDbDataReader dataReader, bool ifIRowsetElseIRow, int count)
			: this(count)
		{
			this._dataReader = dataReader;
			this._ifIRowsetElseIRow = ifIRowsetElseIRow;
		}

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x060023B0 RID: 9136 RVA: 0x000F5BEC File Offset: 0x000F4FEC
		internal tagDBPARAMBINDINFO[] BindInfo
		{
			get
			{
				return this._bindInfo;
			}
		}

		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x060023B1 RID: 9137 RVA: 0x000F5C00 File Offset: 0x000F5000
		internal tagDBCOLUMNACCESS[] DBColumnAccess
		{
			get
			{
				return this._dbcolumns;
			}
		}

		// Token: 0x170005BB RID: 1467
		// (set) Token: 0x060023B2 RID: 9138 RVA: 0x000F5C14 File Offset: 0x000F5014
		internal int CurrentIndex
		{
			set
			{
				this._index = value;
			}
		}

		// Token: 0x060023B3 RID: 9139 RVA: 0x000F5C28 File Offset: 0x000F5028
		internal ColumnBinding[] ColumnBindings()
		{
			return this._columnBindings;
		}

		// Token: 0x060023B4 RID: 9140 RVA: 0x000F5C3C File Offset: 0x000F503C
		internal OleDbParameter[] Parameters()
		{
			return this._parameters;
		}

		// Token: 0x060023B5 RID: 9141 RVA: 0x000F5C50 File Offset: 0x000F5050
		internal RowBinding RowBinding()
		{
			return this._rowBinding;
		}

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x060023B6 RID: 9142 RVA: 0x000F5C64 File Offset: 0x000F5064
		// (set) Token: 0x060023B7 RID: 9143 RVA: 0x000F5C78 File Offset: 0x000F5078
		internal bool ForceRebind
		{
			get
			{
				return this._forceRebind;
			}
			set
			{
				this._forceRebind = value;
			}
		}

		// Token: 0x170005BD RID: 1469
		// (set) Token: 0x060023B8 RID: 9144 RVA: 0x000F5C8C File Offset: 0x000F508C
		internal IntPtr DataSourceType
		{
			set
			{
				this._bindInfo[this._index].pwszDataSourceType = value;
			}
		}

		// Token: 0x170005BE RID: 1470
		// (set) Token: 0x060023B9 RID: 9145 RVA: 0x000F5CB0 File Offset: 0x000F50B0
		internal IntPtr Name
		{
			set
			{
				this._bindInfo[this._index].pwszName = value;
			}
		}

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x060023BA RID: 9146 RVA: 0x000F5CD4 File Offset: 0x000F50D4
		// (set) Token: 0x060023BB RID: 9147 RVA: 0x000F5D08 File Offset: 0x000F5108
		internal IntPtr ParamSize
		{
			get
			{
				if (this._bindInfo != null)
				{
					return this._bindInfo[this._index].ulParamSize;
				}
				return IntPtr.Zero;
			}
			set
			{
				this._bindInfo[this._index].ulParamSize = value;
			}
		}

		// Token: 0x170005C0 RID: 1472
		// (set) Token: 0x060023BC RID: 9148 RVA: 0x000F5D2C File Offset: 0x000F512C
		internal int Flags
		{
			set
			{
				this._bindInfo[this._index].dwFlags = value;
			}
		}

		// Token: 0x170005C1 RID: 1473
		// (set) Token: 0x060023BD RID: 9149 RVA: 0x000F5D50 File Offset: 0x000F5150
		internal IntPtr Ordinal
		{
			set
			{
				this._dbbindings[this._index].iOrdinal = value;
			}
		}

		// Token: 0x170005C2 RID: 1474
		// (set) Token: 0x060023BE RID: 9150 RVA: 0x000F5D70 File Offset: 0x000F5170
		internal int Part
		{
			set
			{
				this._dbbindings[this._index].dwPart = value;
			}
		}

		// Token: 0x170005C3 RID: 1475
		// (set) Token: 0x060023BF RID: 9151 RVA: 0x000F5D90 File Offset: 0x000F5190
		internal int ParamIO
		{
			set
			{
				this._dbbindings[this._index].eParamIO = value;
			}
		}

		// Token: 0x170005C4 RID: 1476
		// (set) Token: 0x060023C0 RID: 9152 RVA: 0x000F5DB0 File Offset: 0x000F51B0
		internal int MaxLen
		{
			set
			{
				this._dbbindings[this._index].obStatus = (IntPtr)this._dataBufferSize;
				this._dbbindings[this._index].obLength = (IntPtr)(this._dataBufferSize + ADP.PtrSize);
				this._dbbindings[this._index].obValue = (IntPtr)(this._dataBufferSize + ADP.PtrSize + ADP.PtrSize);
				this._dataBufferSize += ADP.PtrSize + ADP.PtrSize;
				int dbType = this.DbType;
				if (dbType <= 136)
				{
					if (dbType != 8 && dbType != 12 && dbType != 136)
					{
						goto IL_00D9;
					}
				}
				else if (dbType != 138 && dbType != 16512 && dbType != 16514)
				{
					goto IL_00D9;
				}
				this._dataBufferSize += global::System.Data.OleDb.RowBinding.AlignDataSize(value * 2);
				this._needToReset = true;
				goto IL_00EC;
				IL_00D9:
				this._dataBufferSize += global::System.Data.OleDb.RowBinding.AlignDataSize(value);
				IL_00EC:
				this._dbbindings[this._index].cbMaxLen = (IntPtr)value;
				this._dbcolumns[this._index].cbMaxLen = (IntPtr)value;
			}
		}

		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x060023C1 RID: 9153 RVA: 0x000F5EE0 File Offset: 0x000F52E0
		// (set) Token: 0x060023C2 RID: 9154 RVA: 0x000F5F00 File Offset: 0x000F5300
		internal int DbType
		{
			get
			{
				return (int)this._dbbindings[this._index].wType;
			}
			set
			{
				this._dbbindings[this._index].wType = (short)value;
				this._dbcolumns[this._index].wType = (short)value;
			}
		}

		// Token: 0x170005C6 RID: 1478
		// (set) Token: 0x060023C3 RID: 9155 RVA: 0x000F5F3C File Offset: 0x000F533C
		internal byte Precision
		{
			set
			{
				if (this._bindInfo != null)
				{
					this._bindInfo[this._index].bPrecision = value;
				}
				this._dbbindings[this._index].bPrecision = value;
				this._dbcolumns[this._index].bPrecision = value;
			}
		}

		// Token: 0x170005C7 RID: 1479
		// (set) Token: 0x060023C4 RID: 9156 RVA: 0x000F5F94 File Offset: 0x000F5394
		internal byte Scale
		{
			set
			{
				if (this._bindInfo != null)
				{
					this._bindInfo[this._index].bScale = value;
				}
				this._dbbindings[this._index].bScale = value;
				this._dbcolumns[this._index].bScale = value;
			}
		}

		// Token: 0x060023C5 RID: 9157 RVA: 0x000F5FEC File Offset: 0x000F53EC
		internal int AllocateForAccessor(OleDbDataReader dataReader, int indexStart, int indexForAccessor)
		{
			RowBinding rowBinding = global::System.Data.OleDb.RowBinding.CreateBuffer(this._count, this._dataBufferSize, this._needToReset);
			this._rowBinding = rowBinding;
			ColumnBinding[] array = rowBinding.SetBindings(dataReader, this, indexStart, indexForAccessor, this._parameters, this._dbbindings, this._ifIRowsetElseIRow);
			this._columnBindings = array;
			if (!this._ifIRowsetElseIRow)
			{
				for (int i = 0; i < array.Length; i++)
				{
					this._dbcolumns[i].pData = rowBinding.DangerousGetDataPtr(array[i].ValueOffset);
				}
			}
			return indexStart + array.Length;
		}

		// Token: 0x060023C6 RID: 9158 RVA: 0x000F6078 File Offset: 0x000F5478
		internal void ApplyInputParameters()
		{
			ColumnBinding[] array = this.ColumnBindings();
			OleDbParameter[] array2 = this.Parameters();
			this.RowBinding().StartDataBlock();
			for (int i = 0; i < array2.Length; i++)
			{
				if (ADP.IsDirection(array2[i], ParameterDirection.Input))
				{
					array[i].SetOffset(array2[i].Offset);
					array[i].Value(array2[i].GetCoercedValue());
				}
				else
				{
					array2[i].Value = null;
				}
			}
		}

		// Token: 0x060023C7 RID: 9159 RVA: 0x000F60E4 File Offset: 0x000F54E4
		internal void ApplyOutputParameters()
		{
			ColumnBinding[] array = this.ColumnBindings();
			OleDbParameter[] array2 = this.Parameters();
			for (int i = 0; i < array2.Length; i++)
			{
				if (ADP.IsDirection(array2[i], ParameterDirection.Output))
				{
					array2[i].Value = array[i].Value();
				}
			}
			this.CleanupBindings();
		}

		// Token: 0x060023C8 RID: 9160 RVA: 0x000F6130 File Offset: 0x000F5530
		internal bool AreParameterBindingsInvalid(OleDbParameterCollection collection)
		{
			ColumnBinding[] array = this.ColumnBindings();
			if (!this.ForceRebind && collection.ChangeID == this._collectionChangeID && this._parameters.Length == collection.Count)
			{
				for (int i = 0; i < array.Length; i++)
				{
					ColumnBinding columnBinding = array[i];
					if (columnBinding.IsParameterBindingInvalid(collection[i]))
					{
						return true;
					}
				}
				return false;
			}
			return true;
		}

		// Token: 0x060023C9 RID: 9161 RVA: 0x000F6190 File Offset: 0x000F5590
		internal void CleanupBindings()
		{
			RowBinding rowBinding = this.RowBinding();
			if (rowBinding != null)
			{
				rowBinding.ResetValues();
				foreach (ColumnBinding columnBinding in this.ColumnBindings())
				{
					if (columnBinding != null)
					{
						columnBinding.ResetValue();
					}
				}
			}
		}

		// Token: 0x060023CA RID: 9162 RVA: 0x000F61D0 File Offset: 0x000F55D0
		internal void CloseFromConnection()
		{
			if (this._rowBinding != null)
			{
				this._rowBinding.CloseFromConnection();
			}
			this.Dispose();
		}

		// Token: 0x060023CB RID: 9163 RVA: 0x000F61F8 File Offset: 0x000F55F8
		internal OleDbHResult CreateAccessor(UnsafeNativeMethods.IAccessor iaccessor, int flags)
		{
			return this._rowBinding.CreateAccessor(iaccessor, flags, this._columnBindings);
		}

		// Token: 0x060023CC RID: 9164 RVA: 0x000F6218 File Offset: 0x000F5618
		public void Dispose()
		{
			this._parameters = null;
			this._dataReader = null;
			this._columnBindings = null;
			RowBinding rowBinding = this._rowBinding;
			this._rowBinding = null;
			if (rowBinding != null)
			{
				rowBinding.Dispose();
			}
		}

		// Token: 0x060023CD RID: 9165 RVA: 0x000F6254 File Offset: 0x000F5654
		internal void GuidKindName(Guid guid, int eKind, IntPtr propid)
		{
			tagDBCOLUMNACCESS[] dbcolumnAccess = this.DBColumnAccess;
			dbcolumnAccess[this._index].columnid.uGuid = guid;
			dbcolumnAccess[this._index].columnid.eKind = eKind;
			dbcolumnAccess[this._index].columnid.ulPropid = propid;
		}

		// Token: 0x060023CE RID: 9166 RVA: 0x000F62B0 File Offset: 0x000F56B0
		internal void ParameterStatus(StringBuilder builder)
		{
			ColumnBinding[] array = this.ColumnBindings();
			for (int i = 0; i < array.Length; i++)
			{
				ODB.CommandParameterStatus(builder, i, array[i].StatusValue());
			}
		}

		// Token: 0x04001573 RID: 5491
		private readonly tagDBPARAMBINDINFO[] _bindInfo;

		// Token: 0x04001574 RID: 5492
		private readonly tagDBBINDING[] _dbbindings;

		// Token: 0x04001575 RID: 5493
		private readonly tagDBCOLUMNACCESS[] _dbcolumns;

		// Token: 0x04001576 RID: 5494
		private OleDbParameter[] _parameters;

		// Token: 0x04001577 RID: 5495
		private int _collectionChangeID;

		// Token: 0x04001578 RID: 5496
		private OleDbDataReader _dataReader;

		// Token: 0x04001579 RID: 5497
		private ColumnBinding[] _columnBindings;

		// Token: 0x0400157A RID: 5498
		private RowBinding _rowBinding;

		// Token: 0x0400157B RID: 5499
		private int _index;

		// Token: 0x0400157C RID: 5500
		private int _count;

		// Token: 0x0400157D RID: 5501
		private int _dataBufferSize;

		// Token: 0x0400157E RID: 5502
		private bool _ifIRowsetElseIRow;

		// Token: 0x0400157F RID: 5503
		private bool _forceRebind;

		// Token: 0x04001580 RID: 5504
		private bool _needToReset;
	}
}
