using System;
using System.Web.UI;

namespace System.Web.Compilation
{
	// Token: 0x0200084F RID: 2127
	[BuildProviderAppliesTo(BuildProviderAppliesTo.Web)]
	internal class PageBuildProvider : TemplateControlBuildProvider
	{
		// Token: 0x060064E6 RID: 25830 RVA: 0x001617EA File Offset: 0x0015F9EA
		internal override DependencyParser CreateDependencyParser()
		{
			return new PageDependencyParser();
		}

		// Token: 0x060064E7 RID: 25831 RVA: 0x001617F1 File Offset: 0x0015F9F1
		protected override TemplateParser CreateParser()
		{
			return new PageParser();
		}

		// Token: 0x060064E8 RID: 25832 RVA: 0x001617F8 File Offset: 0x0015F9F8
		internal override BaseCodeDomTreeGenerator CreateCodeDomTreeGenerator(TemplateParser parser)
		{
			return new PageCodeDomTreeGenerator((PageParser)parser);
		}

		// Token: 0x060064E9 RID: 25833 RVA: 0x00161805 File Offset: 0x0015FA05
		internal override BuildResultNoCompileTemplateControl CreateNoCompileBuildResult()
		{
			return new BuildResultNoCompilePage(base.Parser.BaseType, base.Parser);
		}
	}
}
