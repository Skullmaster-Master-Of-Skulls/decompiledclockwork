using System;
using System.Web.UI;

namespace System.Web.Compilation
{
	// Token: 0x02000867 RID: 2151
	[BuildProviderAppliesTo(BuildProviderAppliesTo.Web | BuildProviderAppliesTo.Code)]
	internal class UserControlBuildProvider : TemplateControlBuildProvider
	{
		// Token: 0x06006585 RID: 25989 RVA: 0x001656B4 File Offset: 0x001638B4
		internal override DependencyParser CreateDependencyParser()
		{
			return new UserControlDependencyParser();
		}

		// Token: 0x06006586 RID: 25990 RVA: 0x001656BB File Offset: 0x001638BB
		protected override TemplateParser CreateParser()
		{
			return new UserControlParser();
		}

		// Token: 0x06006587 RID: 25991 RVA: 0x001656C2 File Offset: 0x001638C2
		internal override BaseCodeDomTreeGenerator CreateCodeDomTreeGenerator(TemplateParser parser)
		{
			return new UserControlCodeDomTreeGenerator((UserControlParser)parser);
		}

		// Token: 0x06006588 RID: 25992 RVA: 0x001656CF File Offset: 0x001638CF
		internal override BuildResultNoCompileTemplateControl CreateNoCompileBuildResult()
		{
			return new BuildResultNoCompileUserControl(base.Parser.BaseType, base.Parser);
		}
	}
}
