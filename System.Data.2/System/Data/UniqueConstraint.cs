using System;
using System.ComponentModel;
using System.Diagnostics;

namespace System.Data
{
	/// <summary>Represents a restriction on a set of columns in which all values must be unique.</summary>
	// Token: 0x02000133 RID: 307
	[DefaultProperty("ConstraintName")]
	[Editor("Microsoft.VSDesigner.Data.Design.UniqueConstraintEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public class UniqueConstraint : Constraint
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.UniqueConstraint" /> class with the specified name and <see cref="T:System.Data.DataColumn" />.</summary>
		/// <param name="name">The name of the constraint.</param>
		/// <param name="column">The <see cref="T:System.Data.DataColumn" /> to constrain.</param>
		// Token: 0x06001209 RID: 4617 RVA: 0x0008A034 File Offset: 0x00089434
		public UniqueConstraint(string name, DataColumn column)
		{
			this.Create(name, new DataColumn[] { column });
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.UniqueConstraint" /> class with the specified <see cref="T:System.Data.DataColumn" />.</summary>
		/// <param name="column">The <see cref="T:System.Data.DataColumn" /> to constrain.</param>
		// Token: 0x0600120A RID: 4618 RVA: 0x0008A05C File Offset: 0x0008945C
		public UniqueConstraint(DataColumn column)
		{
			this.Create(null, new DataColumn[] { column });
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.UniqueConstraint" /> class with the specified name and array of <see cref="T:System.Data.DataColumn" /> objects.</summary>
		/// <param name="name">The name of the constraint.</param>
		/// <param name="columns">The array of <see cref="T:System.Data.DataColumn" /> objects to constrain.</param>
		// Token: 0x0600120B RID: 4619 RVA: 0x0008A084 File Offset: 0x00089484
		public UniqueConstraint(string name, DataColumn[] columns)
		{
			this.Create(name, columns);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.UniqueConstraint" /> class with the given array of <see cref="T:System.Data.DataColumn" /> objects.</summary>
		/// <param name="columns">The array of <see cref="T:System.Data.DataColumn" /> objects to constrain.</param>
		// Token: 0x0600120C RID: 4620 RVA: 0x0008A0A0 File Offset: 0x000894A0
		public UniqueConstraint(DataColumn[] columns)
		{
			this.Create(null, columns);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.UniqueConstraint" /> class with the specified name, an array of <see cref="T:System.Data.DataColumn" /> objects to constrain, and a value specifying whether the constraint is a primary key.</summary>
		/// <param name="name">The name of the constraint.</param>
		/// <param name="columnNames">An array of <see cref="T:System.Data.DataColumn" /> objects to constrain.</param>
		/// <param name="isPrimaryKey">
		///   <see langword="true" /> to indicate that the constraint is a primary key; otherwise, <see langword="false" />.</param>
		// Token: 0x0600120D RID: 4621 RVA: 0x0008A0BC File Offset: 0x000894BC
		[Browsable(false)]
		public UniqueConstraint(string name, string[] columnNames, bool isPrimaryKey)
		{
			this.constraintName = name;
			this.columnNames = columnNames;
			this.bPrimaryKey = isPrimaryKey;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.UniqueConstraint" /> class with the specified name, the <see cref="T:System.Data.DataColumn" /> to constrain, and a value specifying whether the constraint is a primary key.</summary>
		/// <param name="name">The name of the constraint.</param>
		/// <param name="column">The <see cref="T:System.Data.DataColumn" /> to constrain.</param>
		/// <param name="isPrimaryKey">
		///   <see langword="true" /> to indicate that the constraint is a primary key; otherwise, <see langword="false" />.</param>
		// Token: 0x0600120E RID: 4622 RVA: 0x0008A0E4 File Offset: 0x000894E4
		public UniqueConstraint(string name, DataColumn column, bool isPrimaryKey)
		{
			DataColumn[] array = new DataColumn[] { column };
			this.bPrimaryKey = isPrimaryKey;
			this.Create(name, array);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.UniqueConstraint" /> class with the <see cref="T:System.Data.DataColumn" /> to constrain, and a value specifying whether the constraint is a primary key.</summary>
		/// <param name="column">The <see cref="T:System.Data.DataColumn" /> to constrain.</param>
		/// <param name="isPrimaryKey">
		///   <see langword="true" /> to indicate that the constraint is a primary key; otherwise, <see langword="false" />.</param>
		// Token: 0x0600120F RID: 4623 RVA: 0x0008A114 File Offset: 0x00089514
		public UniqueConstraint(DataColumn column, bool isPrimaryKey)
		{
			DataColumn[] array = new DataColumn[] { column };
			this.bPrimaryKey = isPrimaryKey;
			this.Create(null, array);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.UniqueConstraint" /> class with the specified name, an array of <see cref="T:System.Data.DataColumn" /> objects to constrain, and a value specifying whether the constraint is a primary key.</summary>
		/// <param name="name">The name of the constraint.</param>
		/// <param name="columns">An array of <see cref="T:System.Data.DataColumn" /> objects to constrain.</param>
		/// <param name="isPrimaryKey">
		///   <see langword="true" /> to indicate that the constraint is a primary key; otherwise, <see langword="false" />.</param>
		// Token: 0x06001210 RID: 4624 RVA: 0x0008A144 File Offset: 0x00089544
		public UniqueConstraint(string name, DataColumn[] columns, bool isPrimaryKey)
		{
			this.bPrimaryKey = isPrimaryKey;
			this.Create(name, columns);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.UniqueConstraint" /> class with an array of <see cref="T:System.Data.DataColumn" /> objects to constrain, and a value specifying whether the constraint is a primary key.</summary>
		/// <param name="columns">An array of <see cref="T:System.Data.DataColumn" /> objects to constrain.</param>
		/// <param name="isPrimaryKey">
		///   <see langword="true" /> to indicate that the constraint is a primary key; otherwise, <see langword="false" />.</param>
		// Token: 0x06001211 RID: 4625 RVA: 0x0008A168 File Offset: 0x00089568
		public UniqueConstraint(DataColumn[] columns, bool isPrimaryKey)
		{
			this.bPrimaryKey = isPrimaryKey;
			this.Create(null, columns);
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06001212 RID: 4626 RVA: 0x0008A18C File Offset: 0x0008958C
		internal string[] ColumnNames
		{
			get
			{
				return this.key.GetColumnNames();
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06001213 RID: 4627 RVA: 0x0008A1A4 File Offset: 0x000895A4
		internal Index ConstraintIndex
		{
			get
			{
				return this._constraintIndex;
			}
		}

		// Token: 0x06001214 RID: 4628 RVA: 0x0008A1B8 File Offset: 0x000895B8
		[Conditional("DEBUG")]
		private void AssertConstraintAndKeyIndexes()
		{
			DataColumn[] array = new DataColumn[this._constraintIndex.IndexFields.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = this._constraintIndex.IndexFields[i].Column;
			}
		}

		// Token: 0x06001215 RID: 4629 RVA: 0x0008A200 File Offset: 0x00089600
		internal void ConstraintIndexClear()
		{
			if (this._constraintIndex != null)
			{
				this._constraintIndex.RemoveRef();
				this._constraintIndex = null;
			}
		}

		// Token: 0x06001216 RID: 4630 RVA: 0x0008A228 File Offset: 0x00089628
		internal void ConstraintIndexInitialize()
		{
			if (this._constraintIndex == null)
			{
				this._constraintIndex = this.key.GetSortIndex();
				this._constraintIndex.AddRef();
			}
		}

		// Token: 0x06001217 RID: 4631 RVA: 0x0008A25C File Offset: 0x0008965C
		internal override void CheckState()
		{
			this.NonVirtualCheckState();
		}

		// Token: 0x06001218 RID: 4632 RVA: 0x0008A270 File Offset: 0x00089670
		private void NonVirtualCheckState()
		{
			this.key.CheckState();
		}

		// Token: 0x06001219 RID: 4633 RVA: 0x0008A288 File Offset: 0x00089688
		internal override void CheckCanAddToCollection(ConstraintCollection constraints)
		{
		}

		// Token: 0x0600121A RID: 4634 RVA: 0x0008A298 File Offset: 0x00089698
		internal override bool CanBeRemovedFromCollection(ConstraintCollection constraints, bool fThrowException)
		{
			if (!this.Equals(constraints.Table.primaryKey))
			{
				ParentForeignKeyConstraintEnumerator parentForeignKeyConstraintEnumerator = new ParentForeignKeyConstraintEnumerator(this.Table.DataSet, this.Table);
				while (parentForeignKeyConstraintEnumerator.GetNext())
				{
					ForeignKeyConstraint foreignKeyConstraint = parentForeignKeyConstraintEnumerator.GetForeignKeyConstraint();
					if (this.key.ColumnsEqual(foreignKeyConstraint.ParentKey))
					{
						if (!fThrowException)
						{
							return false;
						}
						throw ExceptionBuilder.NeededForForeignKeyConstraint(this, foreignKeyConstraint);
					}
				}
				return true;
			}
			if (!fThrowException)
			{
				return false;
			}
			throw ExceptionBuilder.RemovePrimaryKey(constraints.Table);
		}

		// Token: 0x0600121B RID: 4635 RVA: 0x0008A314 File Offset: 0x00089714
		internal override bool CanEnableConstraint()
		{
			return !this.Table.EnforceConstraints || this.ConstraintIndex.CheckUnique();
		}

		// Token: 0x0600121C RID: 4636 RVA: 0x0008A33C File Offset: 0x0008973C
		internal override bool IsConstraintViolated()
		{
			bool flag = false;
			Index constraintIndex = this.ConstraintIndex;
			if (constraintIndex.HasDuplicates)
			{
				object[] uniqueKeyValues = constraintIndex.GetUniqueKeyValues();
				for (int i = 0; i < uniqueKeyValues.Length; i++)
				{
					Range range = constraintIndex.FindRecords((object[])uniqueKeyValues[i]);
					if (1 < range.Count)
					{
						DataRow[] rows = constraintIndex.GetRows(range);
						string text = ExceptionBuilder.UniqueConstraintViolationText(this.key.ColumnsReference, (object[])uniqueKeyValues[i]);
						for (int j = 0; j < rows.Length; j++)
						{
							rows[j].RowError = text;
							foreach (DataColumn dataColumn in this.key.ColumnsReference)
							{
								rows[j].SetColumnError(dataColumn, text);
							}
						}
						flag = true;
					}
				}
			}
			return flag;
		}

		// Token: 0x0600121D RID: 4637 RVA: 0x0008A40C File Offset: 0x0008980C
		internal override void CheckConstraint(DataRow row, DataRowAction action)
		{
			if (this.Table.EnforceConstraints && (action == DataRowAction.Add || action == DataRowAction.Change || (action == DataRowAction.Rollback && row.tempRecord != -1)) && row.HaveValuesChanged(this.ColumnsReference) && this.ConstraintIndex.IsKeyRecordInIndex(row.GetDefaultRecord()))
			{
				object[] columnValues = row.GetColumnValues(this.ColumnsReference);
				throw ExceptionBuilder.ConstraintViolation(this.ColumnsReference, columnValues);
			}
		}

		// Token: 0x0600121E RID: 4638 RVA: 0x0008A478 File Offset: 0x00089878
		internal override bool ContainsColumn(DataColumn column)
		{
			return this.key.ContainsColumn(column);
		}

		// Token: 0x0600121F RID: 4639 RVA: 0x0008A494 File Offset: 0x00089894
		internal override Constraint Clone(DataSet destination)
		{
			return this.Clone(destination, false);
		}

		// Token: 0x06001220 RID: 4640 RVA: 0x0008A4AC File Offset: 0x000898AC
		internal override Constraint Clone(DataSet destination, bool ignorNSforTableLookup)
		{
			int num;
			if (ignorNSforTableLookup)
			{
				num = destination.Tables.IndexOf(this.Table.TableName);
			}
			else
			{
				num = destination.Tables.IndexOf(this.Table.TableName, this.Table.Namespace, false);
			}
			if (num < 0)
			{
				return null;
			}
			DataTable dataTable = destination.Tables[num];
			int num2 = this.ColumnsReference.Length;
			DataColumn[] array = new DataColumn[num2];
			for (int i = 0; i < num2; i++)
			{
				DataColumn dataColumn = this.ColumnsReference[i];
				num = dataTable.Columns.IndexOf(dataColumn.ColumnName);
				if (num < 0)
				{
					return null;
				}
				array[i] = dataTable.Columns[num];
			}
			UniqueConstraint uniqueConstraint = new UniqueConstraint(this.ConstraintName, array);
			foreach (object obj in base.ExtendedProperties.Keys)
			{
				uniqueConstraint.ExtendedProperties[obj] = base.ExtendedProperties[obj];
			}
			return uniqueConstraint;
		}

		// Token: 0x06001221 RID: 4641 RVA: 0x0008A5E0 File Offset: 0x000899E0
		internal UniqueConstraint Clone(DataTable table)
		{
			int num = this.ColumnsReference.Length;
			DataColumn[] array = new DataColumn[num];
			for (int i = 0; i < num; i++)
			{
				DataColumn dataColumn = this.ColumnsReference[i];
				int num2 = table.Columns.IndexOf(dataColumn.ColumnName);
				if (num2 < 0)
				{
					return null;
				}
				array[i] = table.Columns[num2];
			}
			UniqueConstraint uniqueConstraint = new UniqueConstraint(this.ConstraintName, array);
			foreach (object obj in base.ExtendedProperties.Keys)
			{
				uniqueConstraint.ExtendedProperties[obj] = base.ExtendedProperties[obj];
			}
			return uniqueConstraint;
		}

		/// <summary>Gets the array of columns that this constraint affects.</summary>
		/// <returns>An array of <see cref="T:System.Data.DataColumn" /> objects.</returns>
		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06001222 RID: 4642 RVA: 0x0008A6C0 File Offset: 0x00089AC0
		[ReadOnly(true)]
		[ResCategory("DataCategory_Data")]
		[ResDescription("KeyConstraintColumnsDescr")]
		public virtual DataColumn[] Columns
		{
			get
			{
				return this.key.ToArray();
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06001223 RID: 4643 RVA: 0x0008A6D8 File Offset: 0x00089AD8
		internal DataColumn[] ColumnsReference
		{
			get
			{
				return this.key.ColumnsReference;
			}
		}

		/// <summary>Gets a value indicating whether or not the constraint is on a primary key.</summary>
		/// <returns>
		///   <see langword="true" />, if the constraint is on a primary key; otherwise, <see langword="false" />.</returns>
		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06001224 RID: 4644 RVA: 0x0008A6F0 File Offset: 0x00089AF0
		[ResCategory("DataCategory_Data")]
		[ResDescription("KeyConstraintIsPrimaryKeyDescr")]
		public bool IsPrimaryKey
		{
			get
			{
				return this.Table != null && this == this.Table.primaryKey;
			}
		}

		// Token: 0x06001225 RID: 4645 RVA: 0x0008A718 File Offset: 0x00089B18
		private void Create(string constraintName, DataColumn[] columns)
		{
			for (int i = 0; i < columns.Length; i++)
			{
				if (columns[i].Computed)
				{
					throw ExceptionBuilder.ExpressionInConstraint(columns[i]);
				}
			}
			this.key = new DataKey(columns, true);
			this.ConstraintName = constraintName;
			this.NonVirtualCheckState();
		}

		/// <summary>Compares this constraint to a second to determine if both are identical.</summary>
		/// <param name="key2">The object to which this <see cref="T:System.Data.UniqueConstraint" /> is compared.</param>
		/// <returns>
		///   <see langword="true" />, if the contraints are equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001226 RID: 4646 RVA: 0x0008A760 File Offset: 0x00089B60
		public override bool Equals(object key2)
		{
			return key2 is UniqueConstraint && this.Key.ColumnsEqual(((UniqueConstraint)key2).Key);
		}

		/// <summary>Gets the hash code of this instance of the <see cref="T:System.Data.UniqueConstraint" /> object.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06001227 RID: 4647 RVA: 0x0008A790 File Offset: 0x00089B90
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x170002BB RID: 699
		// (set) Token: 0x06001228 RID: 4648 RVA: 0x0008A7A4 File Offset: 0x00089BA4
		internal override bool InCollection
		{
			set
			{
				base.InCollection = value;
				if (this.key.ColumnsReference.Length == 1)
				{
					this.key.ColumnsReference[0].InternalUnique(value);
				}
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06001229 RID: 4649 RVA: 0x0008A7DC File Offset: 0x00089BDC
		internal DataKey Key
		{
			get
			{
				return this.key;
			}
		}

		/// <summary>Gets the table to which this constraint belongs.</summary>
		/// <returns>The <see cref="T:System.Data.DataTable" /> to which the constraint belongs.</returns>
		// Token: 0x170002BD RID: 701
		// (get) Token: 0x0600122A RID: 4650 RVA: 0x0008A7F0 File Offset: 0x00089BF0
		[ReadOnly(true)]
		[ResDescription("ConstraintTableDescr")]
		[ResCategory("DataCategory_Data")]
		public override DataTable Table
		{
			get
			{
				if (this.key.HasValue)
				{
					return this.key.Table;
				}
				return null;
			}
		}

		// Token: 0x04000649 RID: 1609
		private DataKey key;

		// Token: 0x0400064A RID: 1610
		private Index _constraintIndex;

		// Token: 0x0400064B RID: 1611
		internal bool bPrimaryKey;

		// Token: 0x0400064C RID: 1612
		internal string constraintName;

		// Token: 0x0400064D RID: 1613
		internal string[] columnNames;
	}
}
