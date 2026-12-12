using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Web.UI;

namespace System.Web.Compilation
{
	// Token: 0x02000863 RID: 2147
	internal abstract class TemplateControlBuildProvider : BaseTemplateBuildProvider
	{
		// Token: 0x06006567 RID: 25959 RVA: 0x0000298D File Offset: 0x00000B8D
		internal virtual DependencyParser CreateDependencyParser()
		{
			return null;
		}

		// Token: 0x06006568 RID: 25960 RVA: 0x001649E4 File Offset: 0x00162BE4
		internal override ICollection GetBuildResultVirtualPathDependencies()
		{
			DependencyParser dependencyParser = this.CreateDependencyParser();
			if (dependencyParser == null)
			{
				return null;
			}
			dependencyParser.Init(base.VirtualPathObject);
			return dependencyParser.GetVirtualPathDependencies();
		}

		// Token: 0x06006569 RID: 25961 RVA: 0x00164A0F File Offset: 0x00162C0F
		internal override BuildResult CreateBuildResult(CompilerResults results)
		{
			if (base.Parser.RequiresCompilation)
			{
				return base.CreateBuildResult(results);
			}
			return this.CreateNoCompileBuildResult();
		}

		// Token: 0x0600656A RID: 25962 RVA: 0x00164A2C File Offset: 0x00162C2C
		public override Type GetGeneratedType(CompilerResults results)
		{
			return base.GetGeneratedType(results, true);
		}

		// Token: 0x0600656B RID: 25963
		internal abstract BuildResultNoCompileTemplateControl CreateNoCompileBuildResult();
	}
}
