using System;
using System.Reflection;

namespace System.Web.Compilation
{
	// Token: 0x02000145 RID: 325
	internal class BuildResultCompiledAssembly : BuildResultCompiledAssemblyBase
	{
		// Token: 0x06000F3A RID: 3898 RVA: 0x00044B8D File Offset: 0x00043B8D
		internal BuildResultCompiledAssembly()
		{
		}

		// Token: 0x06000F3B RID: 3899 RVA: 0x00044B95 File Offset: 0x00043B95
		internal BuildResultCompiledAssembly(Assembly a)
		{
			this._assembly = a;
		}

		// Token: 0x06000F3C RID: 3900 RVA: 0x00044BA4 File Offset: 0x00043BA4
		internal override BuildResultTypeCode GetCode()
		{
			return BuildResultTypeCode.BuildResultCompiledAssembly;
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06000F3D RID: 3901 RVA: 0x00044BA7 File Offset: 0x00043BA7
		// (set) Token: 0x06000F3E RID: 3902 RVA: 0x00044BAF File Offset: 0x00043BAF
		internal override Assembly ResultAssembly
		{
			get
			{
				return this._assembly;
			}
			set
			{
				this._assembly = value;
			}
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x00044BB8 File Offset: 0x00043BB8
		internal override void GetPreservedAttributes(PreservationFileReader pfr)
		{
			base.GetPreservedAttributes(pfr);
			this.ResultAssembly = BuildResultCompiledAssemblyBase.GetPreservedAssembly(pfr);
		}

		// Token: 0x040015DF RID: 5599
		private Assembly _assembly;
	}
}
