using System;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x0200014C RID: 332
	internal class BuildResultCompiledTemplateType : BuildResultCompiledType
	{
		// Token: 0x06000F65 RID: 3941 RVA: 0x00044F80 File Offset: 0x00043F80
		public BuildResultCompiledTemplateType()
		{
		}

		// Token: 0x06000F66 RID: 3942 RVA: 0x00044F88 File Offset: 0x00043F88
		public BuildResultCompiledTemplateType(Type t)
			: base(t)
		{
		}

		// Token: 0x06000F67 RID: 3943 RVA: 0x00044F91 File Offset: 0x00043F91
		internal override BuildResultTypeCode GetCode()
		{
			return BuildResultTypeCode.BuildResultCompiledTemplateType;
		}

		// Token: 0x06000F68 RID: 3944 RVA: 0x00044F94 File Offset: 0x00043F94
		protected override void ComputeHashCode(HashCodeCombiner hashCodeCombiner)
		{
			base.ComputeHashCode(hashCodeCombiner);
			PagesSection pages = RuntimeConfig.GetConfig(base.VirtualPath).Pages;
			hashCodeCombiner.AddObject(Util.GetRecompilationHash(pages));
		}
	}
}
