using System;

namespace System.Data.Common
{
	/// <summary>Represents a column within a data source.</summary>
	// Token: 0x020002DF RID: 735
	public abstract class DbColumn
	{
		/// <summary>Gets a nullable boolean value that indicates whether <see langword="DBNull" /> values are allowed in this column, or returns <see langword="null" /> if no value is set. Can be set to either <see langword="true" /> or <see langword="false" /> indicating whether <see langword="DBNull" /> values are allowed in this column, or <see langword="null" /> (<see langword="Nothing" /> in Visual Basic) when overridden in a derived class.</summary>
		/// <returns>Returns <see langword="true" /> if <see langword="DBNull" /> values are allowed in this column; otherwise, <see langword="false" />. If no value is set, returns a null reference (<see langword="Nothing" /> in Visual Basic).</returns>
		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x06002E0E RID: 11790 RVA: 0x00125B40 File Offset: 0x00124F40
		// (set) Token: 0x06002E0F RID: 11791 RVA: 0x00125B54 File Offset: 0x00124F54
		public bool? AllowDBNull { get; protected set; }

		/// <summary>Gets the catalog name associated with the data source; otherwise, <see langword="null" /> if no value is set. Can be set to either the catalog name or <see langword="null" /> when overridden in a derived class.</summary>
		/// <returns>The catalog name associated with the data source; otherwise, a null reference (<see langword="Nothing" /> in Visual Basic) if no value is set.</returns>
		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x06002E10 RID: 11792 RVA: 0x00125B68 File Offset: 0x00124F68
		// (set) Token: 0x06002E11 RID: 11793 RVA: 0x00125B7C File Offset: 0x00124F7C
		public string BaseCatalogName { get; protected set; }

		/// <summary>Gets the base column name; otherwise, <see langword="null" /> if no value is set. Can be set to either the column name or <see langword="null" /> when overridden in a derived class.</summary>
		/// <returns>The base column name; otherwise, a null reference (<see langword="Nothing" /> in Visual Basic) if no value is set.</returns>
		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x06002E12 RID: 11794 RVA: 0x00125B90 File Offset: 0x00124F90
		// (set) Token: 0x06002E13 RID: 11795 RVA: 0x00125BA4 File Offset: 0x00124FA4
		public string BaseColumnName { get; protected set; }

		/// <summary>Gets the schema name associated with the data source; otherwise, <see langword="null" /> if no value is set. Can be set to either the schema name or <see langword="null" /> when overridden in a derived class.</summary>
		/// <returns>The schema name associated with the data source; otherwise, a null reference (<see langword="Nothing" /> in Visual Basic) if no value is set.</returns>
		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x06002E14 RID: 11796 RVA: 0x00125BB8 File Offset: 0x00124FB8
		// (set) Token: 0x06002E15 RID: 11797 RVA: 0x00125BCC File Offset: 0x00124FCC
		public string BaseSchemaName { get; protected set; }

		/// <summary>Gets the server name associated with the column; otherwise, <see langword="null" /> if no value is set. Can be set to either the server name or <see langword="null" /> when overridden in a derived class.</summary>
		/// <returns>The server name associated with the column; otherwise, a null reference (<see langword="Nothing" /> in Visual Basic) if no value is set.</returns>
		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x06002E16 RID: 11798 RVA: 0x00125BE0 File Offset: 0x00124FE0
		// (set) Token: 0x06002E17 RID: 11799 RVA: 0x00125BF4 File Offset: 0x00124FF4
		public string BaseServerName { get; protected set; }

		/// <summary>Gets the table name in the schema; otherwise, <see langword="null" /> if no value is set. Can be set to either the table name or <see langword="null" /> when overridden in a derived class.</summary>
		/// <returns>The table name in the schema; otherwise, a null reference (<see langword="Nothing" /> in Visual Basic) if no value is set.</returns>
		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x06002E18 RID: 11800 RVA: 0x00125C08 File Offset: 0x00125008
		// (set) Token: 0x06002E19 RID: 11801 RVA: 0x00125C1C File Offset: 0x0012501C
		public string BaseTableName { get; protected set; }

		/// <summary>Gets the name of the column. Can be set to the column name when overridden in a derived class.</summary>
		/// <returns>The name of the column.</returns>
		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x06002E1A RID: 11802 RVA: 0x00125C30 File Offset: 0x00125030
		// (set) Token: 0x06002E1B RID: 11803 RVA: 0x00125C44 File Offset: 0x00125044
		public string ColumnName { get; protected set; }

		/// <summary>Gets the column position (ordinal) in the datasource row; otherwise, <see langword="null" /> if no value is set. Can be set to either an <see langword="int32" /> value to specify the column position or <see langword="null" /> when overridden in a derived class.</summary>
		/// <returns>An <see langword="int32" /> value for column ordinal; otherwise, a null reference (<see langword="Nothing" /> in Visual Basic) if no value is set.</returns>
		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x06002E1C RID: 11804 RVA: 0x00125C58 File Offset: 0x00125058
		// (set) Token: 0x06002E1D RID: 11805 RVA: 0x00125C6C File Offset: 0x0012506C
		public int? ColumnOrdinal { get; protected set; }

		/// <summary>Gets the column size; otherwise, <see langword="null" /> if no value is set. Can be set to either an <see langword="int32" /> value to specify the column size or <see langword="null" /> when overridden in a derived class.</summary>
		/// <returns>An <see langword="int32" /> value for column size; otherwise, a null reference (<see langword="Nothing" /> in Visual Basic) if no value is set.</returns>
		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x06002E1E RID: 11806 RVA: 0x00125C80 File Offset: 0x00125080
		// (set) Token: 0x06002E1F RID: 11807 RVA: 0x00125C94 File Offset: 0x00125094
		public int? ColumnSize { get; protected set; }

		/// <summary>Gets a nullable boolean value that indicates whether this column is aliased, or returns <see langword="null" /> if no value is set. Can be set to either <see langword="true" /> or <see langword="false" /> indicating whether this column is aliased, or <see langword="null" /> (<see langword="Nothing" /> in Visual Basic) when overridden in a derived class.</summary>
		/// <returns>Returns <see langword="true" /> if this column is aliased; otherwise, <see langword="false" />. If no value is set, returns a null reference (<see langword="Nothing" /> in Visual Basic).</returns>
		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x06002E20 RID: 11808 RVA: 0x00125CA8 File Offset: 0x001250A8
		// (set) Token: 0x06002E21 RID: 11809 RVA: 0x00125CBC File Offset: 0x001250BC
		public bool? IsAliased { get; protected set; }

		/// <summary>Gets a nullable boolean value that indicates whether values in this column are automatically incremented, or returns <see langword="null" /> if no value is set. Can be set to either <see langword="true" /> or <see langword="false" /> indicating whether values in this column are automatically incremented, or <see langword="null" /> (<see langword="Nothing" /> in Visual Basic) when overridden in a derived class.</summary>
		/// <returns>Returns <see langword="true" /> if values in this column are automatically incremented; otherwise, <see langword="false" />. If no value is set, returns a null reference (<see langword="Nothing" /> in Visual Basic).</returns>
		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x06002E22 RID: 11810 RVA: 0x00125CD0 File Offset: 0x001250D0
		// (set) Token: 0x06002E23 RID: 11811 RVA: 0x00125CE4 File Offset: 0x001250E4
		public bool? IsAutoIncrement { get; protected set; }

		/// <summary>Gets a nullable boolean value that indicates whether this column is an expression, or returns <see langword="null" /> if no value is set. Can be set to either <see langword="true" /> or <see langword="false" /> indicating whether this column is an expression, or <see langword="null" /> (<see langword="Nothing" /> in Visual Basic) when overridden in a derived class.</summary>
		/// <returns>Returns <see langword="true" /> if this column is an expression; otherwise, <see langword="false" />. If no value is set, returns a null reference (<see langword="Nothing" /> in Visual Basic).</returns>
		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x06002E24 RID: 11812 RVA: 0x00125CF8 File Offset: 0x001250F8
		// (set) Token: 0x06002E25 RID: 11813 RVA: 0x00125D0C File Offset: 0x0012510C
		public bool? IsExpression { get; protected set; }

		/// <summary>Gets a nullable boolean value that indicates whether this column is hidden, or returns <see langword="null" /> if no value is set. Can be set to either <see langword="true" /> or <see langword="false" /> indicating whether this column is hidden, or <see langword="null" /> (<see langword="Nothing" /> in Visual Basic) when overridden in a derived class.</summary>
		/// <returns>Returns <see langword="true" /> if this column is hidden; otherwise, <see langword="false" />. If no value is set, returns a null reference (<see langword="Nothing" /> in Visual Basic).</returns>
		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x06002E26 RID: 11814 RVA: 0x00125D20 File Offset: 0x00125120
		// (set) Token: 0x06002E27 RID: 11815 RVA: 0x00125D34 File Offset: 0x00125134
		public bool? IsHidden { get; protected set; }

		/// <summary>Gets a nullable boolean value that indicates whether this column is an identity, or returns <see langword="null" /> if no value is set. Can be set to either <see langword="true" /> or <see langword="false" /> indicating whether this column is an identity, or <see langword="null" /> (<see langword="Nothing" /> in Visual Basic) when overridden in a derived class.</summary>
		/// <returns>Returns <see langword="true" /> if this column is an identity; otherwise, <see langword="false" />. If no value is set, returns a null reference (<see langword="Nothing" /> in Visual Basic).</returns>
		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x06002E28 RID: 11816 RVA: 0x00125D48 File Offset: 0x00125148
		// (set) Token: 0x06002E29 RID: 11817 RVA: 0x00125D5C File Offset: 0x0012515C
		public bool? IsIdentity { get; protected set; }

		/// <summary>Gets a nullable boolean value that indicates whether this column is a key, or returns <see langword="null" /> if no value is set. Can be set to either <see langword="true" /> or <see langword="false" /> indicating whether this column is a key, or <see langword="null" /> (<see langword="Nothing" /> in Visual Basic) when overridden in a derived class.</summary>
		/// <returns>Returns <see langword="true" /> if this column is a key; otherwise, <see langword="false" />. If no value is set, returns a null reference (<see langword="Nothing" /> in Visual Basic).</returns>
		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x06002E2A RID: 11818 RVA: 0x00125D70 File Offset: 0x00125170
		// (set) Token: 0x06002E2B RID: 11819 RVA: 0x00125D84 File Offset: 0x00125184
		public bool? IsKey { get; protected set; }

		/// <summary>Gets a nullable boolean value that indicates whether this column contains long data, or returns <see langword="null" /> if no value is set. Can be set to either <see langword="true" /> or <see langword="false" /> indicating whether this column contains long data, or <see langword="null" /> (<see langword="Nothing" /> in Visual Basic) when overridden in a derived class.</summary>
		/// <returns>Returns <see langword="true" /> if this column contains long data; otherwise, <see langword="false" />. If no value is set, returns a null reference (<see langword="Nothing" /> in Visual Basic).</returns>
		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x06002E2C RID: 11820 RVA: 0x00125D98 File Offset: 0x00125198
		// (set) Token: 0x06002E2D RID: 11821 RVA: 0x00125DAC File Offset: 0x001251AC
		public bool? IsLong { get; protected set; }

		/// <summary>Gets a nullable boolean value that indicates whether this column is read-only, or returns <see langword="null" /> if no value is set. Can be set to either <see langword="true" /> or <see langword="false" /> indicating whether this column is read-only, or <see langword="null" /> (<see langword="Nothing" /> in Visual Basic) when overridden in a derived class.</summary>
		/// <returns>Returns <see langword="true" /> if this column is read-only; otherwise, <see langword="false" />. If no value is set, returns a null reference (<see langword="Nothing" /> in Visual Basic).</returns>
		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x06002E2E RID: 11822 RVA: 0x00125DC0 File Offset: 0x001251C0
		// (set) Token: 0x06002E2F RID: 11823 RVA: 0x00125DD4 File Offset: 0x001251D4
		public bool? IsReadOnly { get; protected set; }

		/// <summary>Gets a nullable boolean value that indicates whether a unique constraint applies to this column, or returns <see langword="null" /> if no value is set. Can be set to either <see langword="true" /> or <see langword="false" /> indicating whether a unique constraint applies to this column, or <see langword="null" /> (<see langword="Nothing" /> in Visual Basic) when overridden in a derived class.</summary>
		/// <returns>Returns <see langword="true" /> if a unique constraint applies to this column; otherwise, <see langword="false" />. If no value is set, returns a null reference (<see langword="Nothing" /> in Visual Basic).</returns>
		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x06002E30 RID: 11824 RVA: 0x00125DE8 File Offset: 0x001251E8
		// (set) Token: 0x06002E31 RID: 11825 RVA: 0x00125DFC File Offset: 0x001251FC
		public bool? IsUnique { get; protected set; }

		/// <summary>Gets the numeric precision of the column data; otherwise, <see langword="null" /> if no value is set. Can be set to either an <see langword="int32" /> value to specify the numeric precision of the column data or <see langword="null" /> when overridden in a derived class.</summary>
		/// <returns>An <see langword="int32" /> value that specifies the precision of the column data, if the data is numeric; otherwise, a null reference (<see langword="Nothing" /> in Visual Basic) if no value is set.</returns>
		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x06002E32 RID: 11826 RVA: 0x00125E10 File Offset: 0x00125210
		// (set) Token: 0x06002E33 RID: 11827 RVA: 0x00125E24 File Offset: 0x00125224
		public int? NumericPrecision { get; protected set; }

		/// <summary>Gets a nullable <see langword="int32" /> value that either returns <see langword="null" /> or the numeric scale of the column data. Can be set to either <see langword="null" /> or an <see langword="int32" /> value for the numeric scale of the column data when overridden in a derived class.</summary>
		/// <returns>A null reference (<see langword="Nothing" /> in Visual Basic) if no value is set; otherwise, a <see langword="int32" /> value that specifies the scale of the column data, if the data is numeric.</returns>
		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x06002E34 RID: 11828 RVA: 0x00125E38 File Offset: 0x00125238
		// (set) Token: 0x06002E35 RID: 11829 RVA: 0x00125E4C File Offset: 0x0012524C
		public int? NumericScale { get; protected set; }

		/// <summary>Gets the assembly-qualified name of the <see cref="T:System.Type" /> object that represents the type of data in the column; otherwise, <see langword="null" /> if no value is set. Can be set to either the assembly-qualified name or <see langword="null" /> when overridden in a derived class.</summary>
		/// <returns>The assembly-qualified name of the <see cref="T:System.Type" /> object that represents the type of data in the column; otherwise, a null reference (<see langword="Nothing" /> in Visual Basic) if no value is set.</returns>
		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x06002E36 RID: 11830 RVA: 0x00125E60 File Offset: 0x00125260
		// (set) Token: 0x06002E37 RID: 11831 RVA: 0x00125E74 File Offset: 0x00125274
		public string UdtAssemblyQualifiedName { get; protected set; }

		/// <summary>Gets the type of data stored in the column. Can be set to a <see cref="T:System.Type" /> object that represents the type of data in the column when overridden in a derived class.</summary>
		/// <returns>A <see cref="T:System.Type" /> object that represents the type of data the column contains.</returns>
		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x06002E38 RID: 11832 RVA: 0x00125E88 File Offset: 0x00125288
		// (set) Token: 0x06002E39 RID: 11833 RVA: 0x00125E9C File Offset: 0x0012529C
		public Type DataType { get; protected set; }

		/// <summary>Gets the name of the data type; otherwise, <see langword="null" /> if no value is set. Can be set to either the data type name or <see langword="null" /> when overridden in a derived class.</summary>
		/// <returns>The name of the data type; otherwise, a null reference (<see langword="Nothing" /> in Visual Basic) if no value is set.</returns>
		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x06002E3A RID: 11834 RVA: 0x00125EB0 File Offset: 0x001252B0
		// (set) Token: 0x06002E3B RID: 11835 RVA: 0x00125EC4 File Offset: 0x001252C4
		public string DataTypeName { get; protected set; }

		/// <summary>Gets the object based on the column property name.</summary>
		/// <param name="property">The column property name.</param>
		/// <returns>The object based on the column property name.</returns>
		// Token: 0x17000776 RID: 1910
		public virtual object this[string property]
		{
			get
			{
				uint num = <PrivateImplementationDetails><System_Data_netmodule>.ComputeStringHash(property);
				if (num <= 2477638934U)
				{
					if (num <= 1067318116U)
					{
						if (num <= 687909556U)
						{
							if (num != 405521230U)
							{
								if (num == 687909556U)
								{
									if (property == "ColumnOrdinal")
									{
										return this.ColumnOrdinal;
									}
								}
							}
							else if (property == "DataTypeName")
							{
								return this.DataTypeName;
							}
						}
						else if (num != 720006947U)
						{
							if (num != 1005639113U)
							{
								if (num == 1067318116U)
								{
									if (property == "ColumnName")
									{
										return this.ColumnName;
									}
								}
							}
							else if (property == "IsHidden")
							{
								return this.IsHidden;
							}
						}
						else if (property == "IsLong")
						{
							return this.IsLong;
						}
					}
					else if (num <= 2215472237U)
					{
						if (num != 1154057342U)
						{
							if (num != 1309233724U)
							{
								if (num == 2215472237U)
								{
									if (property == "DataType")
									{
										return this.DataType;
									}
								}
							}
							else if (property == "IsKey")
							{
								return this.IsKey;
							}
						}
						else if (property == "ColumnSize")
						{
							return this.ColumnSize;
						}
					}
					else if (num != 2239129947U)
					{
						if (num != 2380251540U)
						{
							if (num == 2477638934U)
							{
								if (property == "IsUnique")
								{
									return this.IsUnique;
								}
							}
						}
						else if (property == "NumericPrecision")
						{
							return this.NumericPrecision;
						}
					}
					else if (property == "IsExpression")
					{
						return this.IsExpression;
					}
				}
				else if (num <= 3042527364U)
				{
					if (num <= 2711511624U)
					{
						if (num != 2504653387U)
						{
							if (num != 2586490225U)
							{
								if (num == 2711511624U)
								{
									if (property == "BaseServerName")
									{
										return this.BaseServerName;
									}
								}
							}
							else if (property == "UdtAssemblyQualifiedName")
							{
								return this.UdtAssemblyQualifiedName;
							}
						}
						else if (property == "IsIdentity")
						{
							return this.IsIdentity;
						}
					}
					else if (num != 2741140585U)
					{
						if (num != 2757192823U)
						{
							if (num == 3042527364U)
							{
								if (property == "BaseCatalogName")
								{
									return this.BaseCatalogName;
								}
							}
						}
						else if (property == "BaseTableName")
						{
							return this.BaseTableName;
						}
					}
					else if (property == "BaseColumnName")
					{
						return this.BaseColumnName;
					}
				}
				else if (num <= 3656290791U)
				{
					if (num != 3115085976U)
					{
						if (num != 3173893005U)
						{
							if (num == 3656290791U)
							{
								if (property == "IsReadOnly")
								{
									return this.IsReadOnly;
								}
							}
						}
						else if (property == "AllowDBNull")
						{
							return this.AllowDBNull;
						}
					}
					else if (property == "BaseSchemaName")
					{
						return this.BaseSchemaName;
					}
				}
				else if (num != 3912158903U)
				{
					if (num != 3938522122U)
					{
						if (num == 4233439846U)
						{
							if (property == "IsAliased")
							{
								return this.IsAliased;
							}
						}
					}
					else if (property == "NumericScale")
					{
						return this.NumericScale;
					}
				}
				else if (property == "IsAutoIncrement")
				{
					return this.IsAutoIncrement;
				}
				return null;
			}
		}
	}
}
