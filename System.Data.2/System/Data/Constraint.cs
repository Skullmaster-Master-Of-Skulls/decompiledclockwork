using System;
using System.ComponentModel;
using System.Data.Common;
using System.Globalization;

namespace System.Data
{
	/// <summary>Represents a constraint that can be enforced on one or more <see cref="T:System.Data.DataColumn" /> objects.</summary>
	// Token: 0x0200009D RID: 157
	[DefaultProperty("ConstraintName")]
	[TypeConverter(typeof(ConstraintConverter))]
	public abstract class Constraint
	{
		/// <summary>The name of a constraint in the <see cref="T:System.Data.ConstraintCollection" />.</summary>
		/// <returns>The name of the <see cref="T:System.Data.Constraint" />.</returns>
		/// <exception cref="T:System.ArgumentException">The <see cref="T:System.Data.Constraint" /> name is a null value or empty string.</exception>
		/// <exception cref="T:System.Data.DuplicateNameException">The <see cref="T:System.Data.ConstraintCollection" /> already contains a <see cref="T:System.Data.Constraint" /> with the same name (The comparison is not case-sensitive.).</exception>
		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060007DF RID: 2015 RVA: 0x00056A50 File Offset: 0x00055E50
		// (set) Token: 0x060007E0 RID: 2016 RVA: 0x00056A64 File Offset: 0x00055E64
		[ResDescription("ConstraintNameDescr")]
		[ResCategory("DataCategory_Data")]
		[DefaultValue("")]
		public virtual string ConstraintName
		{
			get
			{
				return this.name;
			}
			set
			{
				if (value == null)
				{
					value = "";
				}
				if (ADP.IsEmpty(value) && this.Table != null && this.InCollection)
				{
					throw ExceptionBuilder.NoConstraintName();
				}
				CultureInfo cultureInfo = ((this.Table != null) ? this.Table.Locale : CultureInfo.CurrentCulture);
				if (string.Compare(this.name, value, true, cultureInfo) != 0)
				{
					if (this.Table != null && this.InCollection)
					{
						this.Table.Constraints.RegisterName(value);
						if (this.name.Length != 0)
						{
							this.Table.Constraints.UnregisterName(this.name);
						}
					}
					this.name = value;
					return;
				}
				if (string.Compare(this.name, value, false, cultureInfo) != 0)
				{
					this.name = value;
				}
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060007E1 RID: 2017 RVA: 0x00056B28 File Offset: 0x00055F28
		// (set) Token: 0x060007E2 RID: 2018 RVA: 0x00056B50 File Offset: 0x00055F50
		internal string SchemaName
		{
			get
			{
				if (ADP.IsEmpty(this._schemaName))
				{
					return this.ConstraintName;
				}
				return this._schemaName;
			}
			set
			{
				if (!ADP.IsEmpty(value))
				{
					this._schemaName = value;
				}
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060007E3 RID: 2019 RVA: 0x00056B6C File Offset: 0x00055F6C
		// (set) Token: 0x060007E4 RID: 2020 RVA: 0x00056B80 File Offset: 0x00055F80
		internal virtual bool InCollection
		{
			get
			{
				return this.inCollection;
			}
			set
			{
				this.inCollection = value;
				if (value)
				{
					this.dataSet = this.Table.DataSet;
					return;
				}
				this.dataSet = null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Data.DataTable" /> to which the constraint applies.</summary>
		/// <returns>A <see cref="T:System.Data.DataTable" /> to which the constraint applies.</returns>
		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060007E5 RID: 2021
		[ResDescription("ConstraintTableDescr")]
		public abstract DataTable Table { get; }

		/// <summary>Gets the collection of user-defined constraint properties.</summary>
		/// <returns>A <see cref="T:System.Data.PropertyCollection" /> of custom information.</returns>
		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060007E6 RID: 2022 RVA: 0x00056BB0 File Offset: 0x00055FB0
		[Browsable(false)]
		[ResCategory("DataCategory_Data")]
		[ResDescription("ExtendedPropertiesDescr")]
		public PropertyCollection ExtendedProperties
		{
			get
			{
				if (this.extendedProperties == null)
				{
					this.extendedProperties = new PropertyCollection();
				}
				return this.extendedProperties;
			}
		}

		// Token: 0x060007E7 RID: 2023
		internal abstract bool ContainsColumn(DataColumn column);

		// Token: 0x060007E8 RID: 2024
		internal abstract bool CanEnableConstraint();

		// Token: 0x060007E9 RID: 2025
		internal abstract Constraint Clone(DataSet destination);

		// Token: 0x060007EA RID: 2026
		internal abstract Constraint Clone(DataSet destination, bool ignoreNSforTableLookup);

		// Token: 0x060007EB RID: 2027 RVA: 0x00056BD8 File Offset: 0x00055FD8
		internal void CheckConstraint()
		{
			if (!this.CanEnableConstraint())
			{
				throw ExceptionBuilder.ConstraintViolation(this.ConstraintName);
			}
		}

		// Token: 0x060007EC RID: 2028
		internal abstract void CheckCanAddToCollection(ConstraintCollection constraint);

		// Token: 0x060007ED RID: 2029
		internal abstract bool CanBeRemovedFromCollection(ConstraintCollection constraint, bool fThrowException);

		// Token: 0x060007EE RID: 2030
		internal abstract void CheckConstraint(DataRow row, DataRowAction action);

		// Token: 0x060007EF RID: 2031
		internal abstract void CheckState();

		/// <summary>Gets the <see cref="T:System.Data.DataSet" /> to which this constraint belongs.</summary>
		// Token: 0x060007F0 RID: 2032 RVA: 0x00056BFC File Offset: 0x00055FFC
		protected void CheckStateForProperty()
		{
			try
			{
				this.CheckState();
			}
			catch (Exception ex)
			{
				if (!ADP.IsCatchableExceptionType(ex))
				{
					throw;
				}
				throw ExceptionBuilder.BadObjectPropertyAccess(ex.Message);
			}
		}

		/// <summary>Gets the <see cref="T:System.Data.DataSet" /> to which this constraint belongs.</summary>
		/// <returns>The <see cref="T:System.Data.DataSet" /> to which the constraint belongs.</returns>
		// Token: 0x17000121 RID: 289
		// (get) Token: 0x060007F1 RID: 2033 RVA: 0x00056C48 File Offset: 0x00056048
		[CLSCompliant(false)]
		protected virtual DataSet _DataSet
		{
			get
			{
				return this.dataSet;
			}
		}

		/// <summary>Sets the constraint's <see cref="T:System.Data.DataSet" />.</summary>
		/// <param name="dataSet">The <see cref="T:System.Data.DataSet" /> to which this constraint will belong.</param>
		// Token: 0x060007F2 RID: 2034 RVA: 0x00056C5C File Offset: 0x0005605C
		protected internal void SetDataSet(DataSet dataSet)
		{
			this.dataSet = dataSet;
		}

		// Token: 0x060007F3 RID: 2035
		internal abstract bool IsConstraintViolated();

		/// <summary>Gets the <see cref="P:System.Data.Constraint.ConstraintName" />, if there is one, as a string.</summary>
		/// <returns>The string value of the <see cref="P:System.Data.Constraint.ConstraintName" />.</returns>
		// Token: 0x060007F4 RID: 2036 RVA: 0x00056C70 File Offset: 0x00056070
		public override string ToString()
		{
			return this.ConstraintName;
		}

		// Token: 0x040002DD RID: 733
		internal string name = "";

		// Token: 0x040002DE RID: 734
		private string _schemaName = "";

		// Token: 0x040002DF RID: 735
		private bool inCollection;

		// Token: 0x040002E0 RID: 736
		private DataSet dataSet;

		// Token: 0x040002E1 RID: 737
		internal PropertyCollection extendedProperties;
	}
}
