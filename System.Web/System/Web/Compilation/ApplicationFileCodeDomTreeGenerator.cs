using System;
using System.Web.UI;

namespace System.Web.Compilation
{
	// Token: 0x020007F2 RID: 2034
	internal class ApplicationFileCodeDomTreeGenerator : BaseCodeDomTreeGenerator
	{
		// Token: 0x060060EE RID: 24814 RVA: 0x0014E316 File Offset: 0x0014C516
		internal ApplicationFileCodeDomTreeGenerator(ApplicationFileParser appParser)
			: base(appParser)
		{
			this._appParser = appParser;
		}

		// Token: 0x17001B91 RID: 7057
		// (get) Token: 0x060060EF RID: 24815 RVA: 0x000097B7 File Offset: 0x000079B7
		protected override bool IsGlobalAsaxGenerator
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04003268 RID: 12904
		protected ApplicationFileParser _appParser;
	}
}
