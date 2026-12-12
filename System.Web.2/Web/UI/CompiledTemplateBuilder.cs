using System;
using System.Security.Permissions;

namespace System.Web.UI
{
	// Token: 0x02000471 RID: 1137
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class CompiledTemplateBuilder : ITemplate
	{
		// Token: 0x060035AE RID: 13742 RVA: 0x000E7E0E File Offset: 0x000E6E0E
		public CompiledTemplateBuilder(BuildTemplateMethod buildTemplateMethod)
		{
			this._buildTemplateMethod = buildTemplateMethod;
		}

		// Token: 0x060035AF RID: 13743 RVA: 0x000E7E1D File Offset: 0x000E6E1D
		public void InstantiateIn(Control container)
		{
			this._buildTemplateMethod(container);
		}

		// Token: 0x04002544 RID: 9540
		private BuildTemplateMethod _buildTemplateMethod;
	}
}
