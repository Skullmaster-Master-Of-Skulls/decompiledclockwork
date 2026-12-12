using System;

namespace System.Web.Compilation
{
	// Token: 0x0200014D RID: 333
	internal class BuildResultCompiledGlobalAsaxType : BuildResultCompiledType
	{
		// Token: 0x06000F69 RID: 3945 RVA: 0x00044FC5 File Offset: 0x00043FC5
		public BuildResultCompiledGlobalAsaxType()
		{
		}

		// Token: 0x06000F6A RID: 3946 RVA: 0x00044FCD File Offset: 0x00043FCD
		public BuildResultCompiledGlobalAsaxType(Type t)
			: base(t)
		{
		}

		// Token: 0x06000F6B RID: 3947 RVA: 0x00044FD6 File Offset: 0x00043FD6
		internal override BuildResultTypeCode GetCode()
		{
			return BuildResultTypeCode.BuildResultCompiledGlobalAsaxType;
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06000F6C RID: 3948 RVA: 0x00044FD9 File Offset: 0x00043FD9
		// (set) Token: 0x06000F6D RID: 3949 RVA: 0x00044FEB File Offset: 0x00043FEB
		internal bool HasAppOrSessionObjects
		{
			get
			{
				return this._flags[524288];
			}
			set
			{
				this._flags[524288] = value;
			}
		}
	}
}
