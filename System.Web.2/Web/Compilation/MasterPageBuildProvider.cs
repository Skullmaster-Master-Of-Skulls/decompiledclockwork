using System;
using System.Web.UI;

namespace System.Web.Compilation
{
	// Token: 0x0200017C RID: 380
	[BuildProviderAppliesTo(BuildProviderAppliesTo.Web | BuildProviderAppliesTo.Code)]
	internal class MasterPageBuildProvider : UserControlBuildProvider
	{
		// Token: 0x06001090 RID: 4240 RVA: 0x000493CB File Offset: 0x000483CB
		internal override DependencyParser CreateDependencyParser()
		{
			return new MasterPageDependencyParser();
		}

		// Token: 0x06001091 RID: 4241 RVA: 0x000493D2 File Offset: 0x000483D2
		protected override TemplateParser CreateParser()
		{
			return new MasterPageParser();
		}

		// Token: 0x06001092 RID: 4242 RVA: 0x000493D9 File Offset: 0x000483D9
		internal override BaseCodeDomTreeGenerator CreateCodeDomTreeGenerator(TemplateParser parser)
		{
			return new MasterPageCodeDomTreeGenerator((MasterPageParser)parser);
		}

		// Token: 0x06001093 RID: 4243 RVA: 0x000493E6 File Offset: 0x000483E6
		internal override BuildResultNoCompileTemplateControl CreateNoCompileBuildResult()
		{
			return new BuildResultNoCompileMasterPage(base.Parser.BaseType, base.Parser);
		}
	}
}
