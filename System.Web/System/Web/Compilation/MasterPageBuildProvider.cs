using System;
using System.Web.UI;

namespace System.Web.Compilation
{
	// Token: 0x02000849 RID: 2121
	[BuildProviderAppliesTo(BuildProviderAppliesTo.Web | BuildProviderAppliesTo.Code)]
	internal class MasterPageBuildProvider : UserControlBuildProvider
	{
		// Token: 0x060064AD RID: 25773 RVA: 0x0016085F File Offset: 0x0015EA5F
		internal override DependencyParser CreateDependencyParser()
		{
			return new MasterPageDependencyParser();
		}

		// Token: 0x060064AE RID: 25774 RVA: 0x00160866 File Offset: 0x0015EA66
		protected override TemplateParser CreateParser()
		{
			return new MasterPageParser();
		}

		// Token: 0x060064AF RID: 25775 RVA: 0x0016086D File Offset: 0x0015EA6D
		internal override BaseCodeDomTreeGenerator CreateCodeDomTreeGenerator(TemplateParser parser)
		{
			return new MasterPageCodeDomTreeGenerator((MasterPageParser)parser);
		}

		// Token: 0x060064B0 RID: 25776 RVA: 0x0016087A File Offset: 0x0015EA7A
		internal override BuildResultNoCompileTemplateControl CreateNoCompileBuildResult()
		{
			return new BuildResultNoCompileMasterPage(base.Parser.BaseType, base.Parser);
		}
	}
}
