using System;

namespace Microsoft.SqlServer.Server
{
	/// <summary>Used to mark a method definition in an assembly as a trigger in SQL Server. The properties on the attribute reflect the physical attributes used when the type is registered with SQL Server. This class cannot be inherited.</summary>
	// Token: 0x02000071 RID: 113
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
	[Serializable]
	public sealed class SqlTriggerAttribute : Attribute
	{
		/// <summary>An attribute on a method definition in an assembly, used to mark the method as a trigger in SQL Server.</summary>
		// Token: 0x0600054C RID: 1356 RVA: 0x00047804 File Offset: 0x00046C04
		public SqlTriggerAttribute()
		{
			this.m_fName = null;
			this.m_fTarget = null;
			this.m_fEvent = null;
		}

		/// <summary>The name of the trigger.</summary>
		/// <returns>A <see cref="T:System.String" /> value representing the name of the trigger.</returns>
		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600054D RID: 1357 RVA: 0x0004782C File Offset: 0x00046C2C
		// (set) Token: 0x0600054E RID: 1358 RVA: 0x00047840 File Offset: 0x00046C40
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

		/// <summary>The table to which the trigger applies.</summary>
		/// <returns>A <see cref="T:System.String" /> value representing the table name.</returns>
		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600054F RID: 1359 RVA: 0x00047854 File Offset: 0x00046C54
		// (set) Token: 0x06000550 RID: 1360 RVA: 0x00047868 File Offset: 0x00046C68
		public string Target
		{
			get
			{
				return this.m_fTarget;
			}
			set
			{
				this.m_fTarget = value;
			}
		}

		/// <summary>The type of trigger and what data manipulation language (DML) action activates the trigger.</summary>
		/// <returns>A <see cref="T:System.String" /> value representing the type of trigger and what data manipulation language (DML) action activates the trigger.</returns>
		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000551 RID: 1361 RVA: 0x0004787C File Offset: 0x00046C7C
		// (set) Token: 0x06000552 RID: 1362 RVA: 0x00047890 File Offset: 0x00046C90
		public string Event
		{
			get
			{
				return this.m_fEvent;
			}
			set
			{
				this.m_fEvent = value;
			}
		}

		// Token: 0x040001EE RID: 494
		private string m_fName;

		// Token: 0x040001EF RID: 495
		private string m_fTarget;

		// Token: 0x040001F0 RID: 496
		private string m_fEvent;
	}
}
