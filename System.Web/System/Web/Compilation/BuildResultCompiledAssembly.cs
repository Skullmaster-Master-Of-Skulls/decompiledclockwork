using System;
using System.Reflection;

namespace System.Web.Compilation
{
	// Token: 0x02000814 RID: 2068
	internal class BuildResultCompiledAssembly : BuildResultCompiledAssemblyBase
	{
		// Token: 0x0600631E RID: 25374 RVA: 0x0015B7A8 File Offset: 0x001599A8
		internal BuildResultCompiledAssembly()
		{
		}

		// Token: 0x0600631F RID: 25375 RVA: 0x0015B7B0 File Offset: 0x001599B0
		internal BuildResultCompiledAssembly(Assembly a)
		{
			this._assembly = a;
		}

		// Token: 0x06006320 RID: 25376 RVA: 0x000097B7 File Offset: 0x000079B7
		internal override BuildResultTypeCode GetCode()
		{
			return BuildResultTypeCode.BuildResultCompiledAssembly;
		}

		// Token: 0x17001C14 RID: 7188
		// (get) Token: 0x06006321 RID: 25377 RVA: 0x0015B7BF File Offset: 0x001599BF
		// (set) Token: 0x06006322 RID: 25378 RVA: 0x0015B7C7 File Offset: 0x001599C7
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

		// Token: 0x06006323 RID: 25379 RVA: 0x0015B7D0 File Offset: 0x001599D0
		internal override void GetPreservedAttributes(PreservationFileReader pfr)
		{
			base.GetPreservedAttributes(pfr);
			this.ResultAssembly = BuildResultCompiledAssemblyBase.GetPreservedAssembly(pfr);
		}

		// Token: 0x0400336E RID: 13166
		private Assembly _assembly;
	}
}
