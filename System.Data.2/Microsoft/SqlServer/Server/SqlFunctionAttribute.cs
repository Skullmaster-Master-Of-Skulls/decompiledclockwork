using System;

namespace Microsoft.SqlServer.Server
{
	/// <summary>Used to mark a method definition of a user-defined aggregate as a function in SQL Server. The properties on the attribute reflect the physical characteristics used when the type is registered with SQL Server.</summary>
	// Token: 0x0200005A RID: 90
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
	[Serializable]
	public class SqlFunctionAttribute : Attribute
	{
		/// <summary>An optional attribute on a user-defined aggregate, used to indicate that the method should be registered in SQL Server as a function. Also used to set the <see cref="P:Microsoft.SqlServer.Server.SqlFunctionAttribute.DataAccess" />, <see cref="P:Microsoft.SqlServer.Server.SqlFunctionAttribute.FillRowMethodName" />, <see cref="P:Microsoft.SqlServer.Server.SqlFunctionAttribute.IsDeterministic" />, <see cref="P:Microsoft.SqlServer.Server.SqlFunctionAttribute.IsPrecise" />, <see cref="P:Microsoft.SqlServer.Server.SqlFunctionAttribute.Name" />, <see cref="P:Microsoft.SqlServer.Server.SqlFunctionAttribute.SystemDataAccess" />, and <see cref="P:Microsoft.SqlServer.Server.SqlFunctionAttribute.TableDefinition" /> properties of the function attribute.</summary>
		// Token: 0x06000479 RID: 1145 RVA: 0x00043A88 File Offset: 0x00042E88
		public SqlFunctionAttribute()
		{
			this.m_fDeterministic = false;
			this.m_eDataAccess = DataAccessKind.None;
			this.m_eSystemDataAccess = SystemDataAccessKind.None;
			this.m_fPrecise = false;
			this.m_fName = null;
			this.m_fTableDefinition = null;
			this.m_FillRowMethodName = null;
		}

		/// <summary>Indicates whether the user-defined function is deterministic.</summary>
		/// <returns>
		///   <see langword="true" /> if the function is deterministic; otherwise <see langword="false" />.</returns>
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x00043ACC File Offset: 0x00042ECC
		// (set) Token: 0x0600047B RID: 1147 RVA: 0x00043AE0 File Offset: 0x00042EE0
		public bool IsDeterministic
		{
			get
			{
				return this.m_fDeterministic;
			}
			set
			{
				this.m_fDeterministic = value;
			}
		}

		/// <summary>Indicates whether the function involves access to user data stored in the local instance of SQL Server.</summary>
		/// <returns>
		///   <see cref="T:Microsoft.SqlServer.Server.DataAccessKind" />.<see langword="None" />: Does not access data. <see cref="T:Microsoft.SqlServer.Server.DataAccessKind" />.<see langword="Read" />: Only reads user data.</returns>
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x00043AF4 File Offset: 0x00042EF4
		// (set) Token: 0x0600047D RID: 1149 RVA: 0x00043B08 File Offset: 0x00042F08
		public DataAccessKind DataAccess
		{
			get
			{
				return this.m_eDataAccess;
			}
			set
			{
				this.m_eDataAccess = value;
			}
		}

		/// <summary>Indicates whether the function requires access to data stored in the system catalogs or virtual system tables of SQL Server.</summary>
		/// <returns>
		///   <see cref="T:Microsoft.SqlServer.Server.DataAccessKind" />.<see langword="None" />: Does not access system data. <see cref="T:Microsoft.SqlServer.Server.DataAccessKind" />.<see langword="Read" />: Only reads system data.</returns>
		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x00043B1C File Offset: 0x00042F1C
		// (set) Token: 0x0600047F RID: 1151 RVA: 0x00043B30 File Offset: 0x00042F30
		public SystemDataAccessKind SystemDataAccess
		{
			get
			{
				return this.m_eSystemDataAccess;
			}
			set
			{
				this.m_eSystemDataAccess = value;
			}
		}

		/// <summary>Indicates whether the function involves imprecise computations, such as floating point operations.</summary>
		/// <returns>
		///   <see langword="true" /> if the function involves precise computations; otherwise <see langword="false" />.</returns>
		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000480 RID: 1152 RVA: 0x00043B44 File Offset: 0x00042F44
		// (set) Token: 0x06000481 RID: 1153 RVA: 0x00043B58 File Offset: 0x00042F58
		public bool IsPrecise
		{
			get
			{
				return this.m_fPrecise;
			}
			set
			{
				this.m_fPrecise = value;
			}
		}

		/// <summary>The name under which the function should be registered in SQL Server.</summary>
		/// <returns>A <see cref="T:System.String" /> value representing the name under which the function should be registered.</returns>
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000482 RID: 1154 RVA: 0x00043B6C File Offset: 0x00042F6C
		// (set) Token: 0x06000483 RID: 1155 RVA: 0x00043B80 File Offset: 0x00042F80
		public string Name
		{
			get
			{
				return this.m_fName;
			}
			set
			{
				this.m_fName = value;
			}
		}

		/// <summary>A string that represents the table definition of the results, if the method is used as a table-valued function (TVF).</summary>
		/// <returns>A <see cref="T:System.String" /> value representing the table definition of the results.</returns>
		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000484 RID: 1156 RVA: 0x00043B94 File Offset: 0x00042F94
		// (set) Token: 0x06000485 RID: 1157 RVA: 0x00043BA8 File Offset: 0x00042FA8
		public string TableDefinition
		{
			get
			{
				return this.m_fTableDefinition;
			}
			set
			{
				this.m_fTableDefinition = value;
			}
		}

		/// <summary>The name of a method in the same class which is used to fill a row of data in the table returned by the table-valued function.</summary>
		/// <returns>A <see cref="T:System.String" /> value representing the name of a method in the same class which is used to fill a row of data in the table returned by the table-valued function.</returns>
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000486 RID: 1158 RVA: 0x00043BBC File Offset: 0x00042FBC
		// (set) Token: 0x06000487 RID: 1159 RVA: 0x00043BD0 File Offset: 0x00042FD0
		public string FillRowMethodName
		{
			get
			{
				return this.m_FillRowMethodName;
			}
			set
			{
				this.m_FillRowMethodName = value;
			}
		}

		// Token: 0x040001AE RID: 430
		private bool m_fDeterministic;

		// Token: 0x040001AF RID: 431
		private DataAccessKind m_eDataAccess;

		// Token: 0x040001B0 RID: 432
		private SystemDataAccessKind m_eSystemDataAccess;

		// Token: 0x040001B1 RID: 433
		private bool m_fPrecise;

		// Token: 0x040001B2 RID: 434
		private string m_fName;

		// Token: 0x040001B3 RID: 435
		private string m_fTableDefinition;

		// Token: 0x040001B4 RID: 436
		private string m_FillRowMethodName;
	}
}
