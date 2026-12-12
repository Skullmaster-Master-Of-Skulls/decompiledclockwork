using System;
using System.Data;

namespace System.Web.UI.Design
{
	/// <summary>Represents the structure, or schema, of a data field.</summary>
	// Token: 0x02000027 RID: 39
	public sealed class DataSetFieldSchema : IDataSourceFieldSchema
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.DataSetFieldSchema" /> class using a specified <see cref="T:System.Data.DataColumn" />.</summary>
		/// <param name="column">A <see cref="T:System.Data.DataColumn" /> object that the <see cref="T:System.Web.UI.Design.DataSetFieldSchema" /> object  describes.</param>
		// Token: 0x0600013F RID: 319 RVA: 0x0000C155 File Offset: 0x0000A355
		public DataSetFieldSchema(DataColumn column)
		{
			if (column == null)
			{
				throw new ArgumentNullException("column");
			}
			this._column = column;
		}

		/// <summary>Gets the type of data stored in the data field.</summary>
		/// <returns>A <see cref="T:System.Type" /> object that represents the type of data the data field contains.</returns>
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000140 RID: 320 RVA: 0x0000C172 File Offset: 0x0000A372
		public Type DataType
		{
			get
			{
				return this._column.DataType;
			}
		}

		/// <summary>Gets a value indicating whether the value of the data field automatically increments for each new row added to the table or view.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="P:System.Web.UI.Design.DataSetFieldSchema.DataType" /> is numeric and the value of the column increments automatically as new rows are added to the <see cref="T:System.Data.DataTable" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000141 RID: 321 RVA: 0x0000C17F File Offset: 0x0000A37F
		public bool Identity
		{
			get
			{
				return this._column.AutoIncrement;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Data.DataColumn" /> is read-only.</summary>
		/// <returns>
		///   <see langword="true" /> if the data field is read-only; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000142 RID: 322 RVA: 0x0000C18C File Offset: 0x0000A38C
		public bool IsReadOnly
		{
			get
			{
				return this._column.ReadOnly;
			}
		}

		/// <summary>Gets a value indicating whether values in the data field are required to be unique.</summary>
		/// <returns>
		///   <see langword="true" /> if data in the data field is unique; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000143 RID: 323 RVA: 0x0000C199 File Offset: 0x0000A399
		public bool IsUnique
		{
			get
			{
				return this._column.Unique;
			}
		}

		/// <summary>Gets a value indicating the size of data that can be stored in the data field.</summary>
		/// <returns>The number of bytes the column can store.</returns>
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000144 RID: 324 RVA: 0x0000C1A6 File Offset: 0x0000A3A6
		public int Length
		{
			get
			{
				return this._column.MaxLength;
			}
		}

		/// <summary>Gets the name of the data field.</summary>
		/// <returns>The name of the data field.</returns>
		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000145 RID: 325 RVA: 0x0000C1B3 File Offset: 0x0000A3B3
		public string Name
		{
			get
			{
				return this._column.ColumnName;
			}
		}

		/// <summary>Gets a value indicating whether the data field can accept <see langword="null" /> values.</summary>
		/// <returns>
		///   <see langword="true" /> if the data field can accept <see langword="null" /> values; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000146 RID: 326 RVA: 0x0000C1C0 File Offset: 0x0000A3C0
		public bool Nullable
		{
			get
			{
				return this._column.AllowDBNull;
			}
		}

		/// <summary>Gets the maximum number of digits used to represent a numerical value in the data field.</summary>
		/// <returns>This property always returns <see langword="-1" />.</returns>
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000147 RID: 327 RVA: 0x0000C1CD File Offset: 0x0000A3CD
		public int Precision
		{
			get
			{
				return -1;
			}
		}

		/// <summary>Gets a value indicating whether the data field is in the primary key for the containing table or view.</summary>
		/// <returns>
		///   <see langword="true" /> if the data field is in the primary key; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000148 RID: 328 RVA: 0x0000C1D0 File Offset: 0x0000A3D0
		public bool PrimaryKey
		{
			get
			{
				if (this._column.Table == null || this._column.Table.PrimaryKey == null)
				{
					return false;
				}
				foreach (DataColumn dataColumn in this._column.Table.PrimaryKey)
				{
					if (dataColumn == this._column)
					{
						return true;
					}
				}
				return false;
			}
		}

		/// <summary>Gets the number of decimal places to which numerical values in the data field are resolved.</summary>
		/// <returns>This property always returns -1.</returns>
		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000149 RID: 329 RVA: 0x0000C1CD File Offset: 0x0000A3CD
		public int Scale
		{
			get
			{
				return -1;
			}
		}

		// Token: 0x04000110 RID: 272
		private DataColumn _column;
	}
}
