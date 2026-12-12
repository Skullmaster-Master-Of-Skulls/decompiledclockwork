using System;
using System.Collections;
using System.ComponentModel;
using System.Data.ProviderBase;

namespace System.Data.Common
{
	/// <summary>Exposes the <see cref="M:System.Collections.IEnumerable.GetEnumerator" /> method, which supports a simple iteration over a collection by a .NET Framework data provider.</summary>
	// Token: 0x020002F2 RID: 754
	public class DbEnumerator : IEnumerator
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Common.DbEnumerator" /> class using the specified <see langword="DataReader" />.</summary>
		/// <param name="reader">The <see langword="DataReader" /> through which to iterate.</param>
		// Token: 0x06003022 RID: 12322 RVA: 0x0012DFD4 File Offset: 0x0012D3D4
		public DbEnumerator(IDataReader reader)
		{
			if (reader == null)
			{
				throw ADP.ArgumentNull("reader");
			}
			this._reader = reader;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Common.DbEnumerator" /> class using the specified <see langword="DataReader" />, and indicates whether to automatically close the <see langword="DataReader" /> after iterating through its data.</summary>
		/// <param name="reader">The <see langword="DataReader" /> through which to iterate.</param>
		/// <param name="closeReader">
		///   <see langword="true" /> to automatically close the <see langword="DataReader" /> after iterating through its data; otherwise, <see langword="false" />.</param>
		// Token: 0x06003023 RID: 12323 RVA: 0x0012DFFC File Offset: 0x0012D3FC
		public DbEnumerator(IDataReader reader, bool closeReader)
		{
			if (reader == null)
			{
				throw ADP.ArgumentNull("reader");
			}
			this._reader = reader;
			this.closeReader = closeReader;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Common.DbEnumerator" /> class with the give n data reader.</summary>
		/// <param name="reader">The DataReader through which to iterate.</param>
		// Token: 0x06003024 RID: 12324 RVA: 0x0012E02C File Offset: 0x0012D42C
		public DbEnumerator(DbDataReader reader)
			: this(reader)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Common.DbEnumerator" /> class using the specified reader and indicates whether to automatically close the reader after iterating through its data.</summary>
		/// <param name="reader">The DataReader through which to iterate.</param>
		/// <param name="closeReader">
		///   <see langword="true" /> to automatically close the DataReader after iterating through its data; otherwise, <see langword="false" />.</param>
		// Token: 0x06003025 RID: 12325 RVA: 0x0012E040 File Offset: 0x0012D440
		public DbEnumerator(DbDataReader reader, bool closeReader)
			: this(reader, closeReader)
		{
		}

		/// <summary>Gets the current element in the collection.</summary>
		/// <returns>The current element in the collection.</returns>
		/// <exception cref="T:System.InvalidOperationException">The enumerator is positioned before the first element of the collection or after the last element.</exception>
		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x06003026 RID: 12326 RVA: 0x0012E058 File Offset: 0x0012D458
		public object Current
		{
			get
			{
				return this._current;
			}
		}

		/// <summary>Advances the enumerator to the next element of the collection.</summary>
		/// <returns>
		///   <see langword="true" /> if the enumerator was successfully advanced to the next element; <see langword="false" /> if the enumerator has passed the end of the collection.</returns>
		/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
		// Token: 0x06003027 RID: 12327 RVA: 0x0012E06C File Offset: 0x0012D46C
		public bool MoveNext()
		{
			if (this._schemaInfo == null)
			{
				this.BuildSchemaInfo();
			}
			this._current = null;
			if (this._reader.Read())
			{
				object[] array = new object[this._schemaInfo.Length];
				this._reader.GetValues(array);
				this._current = new DataRecordInternal(this._schemaInfo, array, this._descriptors, this._fieldNameLookup);
				return true;
			}
			if (this.closeReader)
			{
				this._reader.Close();
			}
			return false;
		}

		/// <summary>Sets the enumerator to its initial position, which is before the first element in the collection.</summary>
		/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
		// Token: 0x06003028 RID: 12328 RVA: 0x0012E0EC File Offset: 0x0012D4EC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Reset()
		{
			throw ADP.NotSupported();
		}

		// Token: 0x06003029 RID: 12329 RVA: 0x0012E100 File Offset: 0x0012D500
		private void BuildSchemaInfo()
		{
			int fieldCount = this._reader.FieldCount;
			string[] array = new string[fieldCount];
			for (int i = 0; i < fieldCount; i++)
			{
				array[i] = this._reader.GetName(i);
			}
			ADP.BuildSchemaTableInfoTableNames(array);
			SchemaInfo[] array2 = new SchemaInfo[fieldCount];
			PropertyDescriptor[] array3 = new PropertyDescriptor[this._reader.FieldCount];
			for (int j = 0; j < array2.Length; j++)
			{
				SchemaInfo schemaInfo = default(SchemaInfo);
				schemaInfo.name = this._reader.GetName(j);
				schemaInfo.type = this._reader.GetFieldType(j);
				schemaInfo.typeName = this._reader.GetDataTypeName(j);
				array3[j] = new DbEnumerator.DbColumnDescriptor(j, array[j], schemaInfo.type);
				array2[j] = schemaInfo;
			}
			this._schemaInfo = array2;
			this._fieldNameLookup = new FieldNameLookup(this._reader, -1);
			this._descriptors = new PropertyDescriptorCollection(array3);
		}

		// Token: 0x04001D2C RID: 7468
		internal IDataReader _reader;

		// Token: 0x04001D2D RID: 7469
		internal DbDataRecord _current;

		// Token: 0x04001D2E RID: 7470
		internal SchemaInfo[] _schemaInfo;

		// Token: 0x04001D2F RID: 7471
		internal PropertyDescriptorCollection _descriptors;

		// Token: 0x04001D30 RID: 7472
		private FieldNameLookup _fieldNameLookup;

		// Token: 0x04001D31 RID: 7473
		private bool closeReader;

		// Token: 0x02000437 RID: 1079
		private sealed class DbColumnDescriptor : PropertyDescriptor
		{
			// Token: 0x0600363C RID: 13884 RVA: 0x00149624 File Offset: 0x00148A24
			internal DbColumnDescriptor(int ordinal, string name, Type type)
				: base(name, null)
			{
				this._ordinal = ordinal;
				this._type = type;
			}

			// Token: 0x1700087C RID: 2172
			// (get) Token: 0x0600363D RID: 13885 RVA: 0x00149648 File Offset: 0x00148A48
			public override Type ComponentType
			{
				get
				{
					return typeof(IDataRecord);
				}
			}

			// Token: 0x1700087D RID: 2173
			// (get) Token: 0x0600363E RID: 13886 RVA: 0x00149660 File Offset: 0x00148A60
			public override bool IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x1700087E RID: 2174
			// (get) Token: 0x0600363F RID: 13887 RVA: 0x00149670 File Offset: 0x00148A70
			public override Type PropertyType
			{
				get
				{
					return this._type;
				}
			}

			// Token: 0x06003640 RID: 13888 RVA: 0x00149684 File Offset: 0x00148A84
			public override bool CanResetValue(object component)
			{
				return false;
			}

			// Token: 0x06003641 RID: 13889 RVA: 0x00149694 File Offset: 0x00148A94
			public override object GetValue(object component)
			{
				return ((IDataRecord)component)[this._ordinal];
			}

			// Token: 0x06003642 RID: 13890 RVA: 0x001496B4 File Offset: 0x00148AB4
			public override void ResetValue(object component)
			{
				throw ADP.NotSupported();
			}

			// Token: 0x06003643 RID: 13891 RVA: 0x001496C8 File Offset: 0x00148AC8
			public override void SetValue(object component, object value)
			{
				throw ADP.NotSupported();
			}

			// Token: 0x06003644 RID: 13892 RVA: 0x001496DC File Offset: 0x00148ADC
			public override bool ShouldSerializeValue(object component)
			{
				return false;
			}

			// Token: 0x04002350 RID: 9040
			private int _ordinal;

			// Token: 0x04002351 RID: 9041
			private Type _type;
		}
	}
}
