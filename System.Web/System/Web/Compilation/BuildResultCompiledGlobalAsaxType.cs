using System;

namespace System.Web.Compilation
{
	// Token: 0x02000819 RID: 2073
	internal class BuildResultCompiledGlobalAsaxType : BuildResultCompiledType
	{
		// Token: 0x0600634B RID: 25419 RVA: 0x0015BBEB File Offset: 0x00159DEB
		public BuildResultCompiledGlobalAsaxType()
		{
		}

		// Token: 0x0600634C RID: 25420 RVA: 0x0015BBF3 File Offset: 0x00159DF3
		public BuildResultCompiledGlobalAsaxType(Type t)
			: base(t)
		{
		}

		// Token: 0x0600634D RID: 25421 RVA: 0x0015BC28 File Offset: 0x00159E28
		internal override BuildResultTypeCode GetCode()
		{
			return BuildResultTypeCode.BuildResultCompiledGlobalAsaxType;
		}

		// Token: 0x17001C1E RID: 7198
		// (get) Token: 0x0600634E RID: 25422 RVA: 0x0015BC2B File Offset: 0x00159E2B
		// (set) Token: 0x0600634F RID: 25423 RVA: 0x0015BC3D File Offset: 0x00159E3D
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
