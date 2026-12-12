using System;

namespace Microsoft.SqlServer.Server
{
	/// <summary>Indicates the determinism and data access properties of a method or property on a user-defined type (UDT). The properties on the attribute reflect the physical characteristics that are used when the type is registered with SQL Server.</summary>
	// Token: 0x0200005C RID: 92
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
	[Serializable]
	public sealed class SqlMethodAttribute : SqlFunctionAttribute
	{
		/// <summary>An attribute on a user-defined type (UDT), used to indicate the determinism and data access properties of a method or a property on a UDT.</summary>
		// Token: 0x060004E2 RID: 1250 RVA: 0x000465F4 File Offset: 0x000459F4
		public SqlMethodAttribute()
		{
			this.m_fCallOnNullInputs = true;
			this.m_fMutator = false;
			this.m_fInvokeIfReceiverIsNull = false;
		}

		/// <summary>Indicates whether the method on a user-defined type (UDT) is called when <see langword="null" /> input arguments are specified in the method invocation.</summary>
		/// <returns>
		///   <see langword="true" /> if the method is called when <see langword="null" /> input arguments are specified in the method invocation; <see langword="false" /> if the method returns a <see langword="null" /> value when any of its input parameters are <see langword="null" />. If the method cannot be invoked (because of an attribute on the method), the SQL Server <see langword="DbNull" /> is returned.</returns>
		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060004E3 RID: 1251 RVA: 0x0004661C File Offset: 0x00045A1C
		// (set) Token: 0x060004E4 RID: 1252 RVA: 0x00046630 File Offset: 0x00045A30
		public bool OnNullCall
		{
			get
			{
				return this.m_fCallOnNullInputs;
			}
			set
			{
				this.m_fCallOnNullInputs = value;
			}
		}

		/// <summary>Indicates whether a method on a user-defined type (UDT) is a mutator.</summary>
		/// <returns>
		///   <see langword="true" /> if the method is a mutator; otherwise <see langword="false" />.</returns>
		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060004E5 RID: 1253 RVA: 0x00046644 File Offset: 0x00045A44
		// (set) Token: 0x060004E6 RID: 1254 RVA: 0x00046658 File Offset: 0x00045A58
		public bool IsMutator
		{
			get
			{
				return this.m_fMutator;
			}
			set
			{
				this.m_fMutator = value;
			}
		}

		/// <summary>Indicates whether SQL Server should invoke the method on null instances.</summary>
		/// <returns>
		///   <see langword="true" /> if SQL Server should invoke the method on null instances; otherwise, <see langword="false" />. If the method cannot be invoked (because of an attribute on the method), the SQL Server <see langword="DbNull" /> is returned.</returns>
		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060004E7 RID: 1255 RVA: 0x0004666C File Offset: 0x00045A6C
		// (set) Token: 0x060004E8 RID: 1256 RVA: 0x00046680 File Offset: 0x00045A80
		public bool InvokeIfReceiverIsNull
		{
			get
			{
				return this.m_fInvokeIfReceiverIsNull;
			}
			set
			{
				this.m_fInvokeIfReceiverIsNull = value;
			}
		}

		// Token: 0x040001DB RID: 475
		private bool m_fCallOnNullInputs;

		// Token: 0x040001DC RID: 476
		private bool m_fMutator;

		// Token: 0x040001DD RID: 477
		private bool m_fInvokeIfReceiverIsNull;
	}
}
