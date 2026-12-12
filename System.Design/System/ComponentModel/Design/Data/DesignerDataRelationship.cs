using System;
using System.Collections;

namespace System.ComponentModel.Design.Data
{
	/// <summary>Represents to the designer a relationship between two tables in the data source accessed through a data connection. This class cannot be inherited.</summary>
	// Token: 0x020001FE RID: 510
	public sealed class DesignerDataRelationship
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.Data.DesignerDataRelationship" /> class with the specified name, parent column, and child relationship.</summary>
		/// <param name="name">The name of the relationship.</param>
		/// <param name="parentColumns">The columns in the parent table that define the relationship.</param>
		/// <param name="childTable">The child table in the relationship.</param>
		/// <param name="childColumns">The columns in the child table that define the relationship.</param>
		// Token: 0x0600133E RID: 4926 RVA: 0x0006F302 File Offset: 0x0006D502
		public DesignerDataRelationship(string name, ICollection parentColumns, DesignerDataTable childTable, ICollection childColumns)
		{
			this._childColumns = childColumns;
			this._childTable = childTable;
			this._name = name;
			this._parentColumns = parentColumns;
		}

		/// <summary>Gets a collection of columns from the child table that are part of the relationship.</summary>
		/// <returns>A collection of <see cref="T:System.ComponentModel.Design.Data.DesignerDataColumn" /> objects that define the relationship in the child table.</returns>
		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x0600133F RID: 4927 RVA: 0x0006F327 File Offset: 0x0006D527
		public ICollection ChildColumns
		{
			get
			{
				return this._childColumns;
			}
		}

		/// <summary>Gets the child table referenced in the relationship.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.Design.Data.DesignerDataTable" /> object that represents the child table in the relationship.</returns>
		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06001340 RID: 4928 RVA: 0x0006F32F File Offset: 0x0006D52F
		public DesignerDataTable ChildTable
		{
			get
			{
				return this._childTable;
			}
		}

		/// <summary>Gets the name of the relationship.</summary>
		/// <returns>The name of the relationship.</returns>
		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06001341 RID: 4929 RVA: 0x0006F337 File Offset: 0x0006D537
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		/// <summary>Gets a collection of columns from the parent table that are part of the relationship between two tables.</summary>
		/// <returns>A collection of <see cref="T:System.ComponentModel.Design.Data.DesignerDataColumn" /> objects that define the relationship in the parent table.</returns>
		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06001342 RID: 4930 RVA: 0x0006F33F File Offset: 0x0006D53F
		public ICollection ParentColumns
		{
			get
			{
				return this._parentColumns;
			}
		}

		// Token: 0x04000A67 RID: 2663
		private ICollection _childColumns;

		// Token: 0x04000A68 RID: 2664
		private DesignerDataTable _childTable;

		// Token: 0x04000A69 RID: 2665
		private string _name;

		// Token: 0x04000A6A RID: 2666
		private ICollection _parentColumns;
	}
}
