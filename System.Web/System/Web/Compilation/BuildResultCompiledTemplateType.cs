using System;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x02000818 RID: 2072
	internal class BuildResultCompiledTemplateType : BuildResultCompiledType
	{
		// Token: 0x06006347 RID: 25415 RVA: 0x0015BBEB File Offset: 0x00159DEB
		public BuildResultCompiledTemplateType()
		{
		}

		// Token: 0x06006348 RID: 25416 RVA: 0x0015BBF3 File Offset: 0x00159DF3
		public BuildResultCompiledTemplateType(Type t)
			: base(t)
		{
		}

		// Token: 0x06006349 RID: 25417 RVA: 0x0012E047 File Offset: 0x0012C247
		internal override BuildResultTypeCode GetCode()
		{
			return BuildResultTypeCode.BuildResultCompiledTemplateType;
		}

		// Token: 0x0600634A RID: 25418 RVA: 0x0015BBFC File Offset: 0x00159DFC
		protected override void ComputeHashCode(HashCodeCombiner hashCodeCombiner)
		{
			base.ComputeHashCode(hashCodeCombiner);
			PagesSection pagesConfig = MTConfigUtil.GetPagesConfig(base.VirtualPath);
			hashCodeCombiner.AddObject(Util.GetRecompilationHash(pagesConfig));
		}
	}
}
