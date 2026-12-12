using System;

namespace Microsoft.SqlServer.Server
{
	// Token: 0x02000287 RID: 647
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
	[Serializable]
	public sealed class SqlMethodAttribute : SqlFunctionAttribute
	{
		// Token: 0x0600220D RID: 8717 RVA: 0x0028AB28 File Offset: 0x00289F28
		public SqlMethodAttribute()
		{
			this.m_fCallOnNullInputs = true;
			this.m_fMutator = false;
			this.m_fInvokeIfReceiverIsNull = false;
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x0600220E RID: 8718 RVA: 0x0028AB58 File Offset: 0x00289F58
		// (set) Token: 0x0600220F RID: 8719 RVA: 0x0028AB78 File Offset: 0x00289F78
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

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06002210 RID: 8720 RVA: 0x0028AB98 File Offset: 0x00289F98
		// (set) Token: 0x06002211 RID: 8721 RVA: 0x0028ABB8 File Offset: 0x00289FB8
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

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06002212 RID: 8722 RVA: 0x0028ABD8 File Offset: 0x00289FD8
		// (set) Token: 0x06002213 RID: 8723 RVA: 0x0028ABF8 File Offset: 0x00289FF8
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

		// Token: 0x04001654 RID: 5716
		private bool m_fCallOnNullInputs;

		// Token: 0x04001655 RID: 5717
		private bool m_fMutator;

		// Token: 0x04001656 RID: 5718
		private bool m_fInvokeIfReceiverIsNull;
	}
}
