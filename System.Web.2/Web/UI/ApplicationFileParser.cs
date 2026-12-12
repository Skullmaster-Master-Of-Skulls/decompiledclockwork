using System;

namespace System.Web.UI
{
	// Token: 0x02000385 RID: 901
	internal sealed class ApplicationFileParser : TemplateParser
	{
		// Token: 0x06002C20 RID: 11296 RVA: 0x000C5504 File Offset: 0x000C4504
		internal ApplicationFileParser()
		{
		}

		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x06002C21 RID: 11297 RVA: 0x000C550C File Offset: 0x000C450C
		internal override Type DefaultBaseType
		{
			get
			{
				return typeof(HttpApplication);
			}
		}

		// Token: 0x1700097F RID: 2431
		// (get) Token: 0x06002C22 RID: 11298 RVA: 0x000C5518 File Offset: 0x000C4518
		internal override bool FApplicationFile
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x06002C23 RID: 11299 RVA: 0x000C551B File Offset: 0x000C451B
		internal override string DefaultDirectiveName
		{
			get
			{
				return "application";
			}
		}

		// Token: 0x06002C24 RID: 11300 RVA: 0x000C5522 File Offset: 0x000C4522
		internal override void CheckObjectTagScope(ref ObjectTagScope scope)
		{
			if (scope == ObjectTagScope.Default)
			{
				scope = ObjectTagScope.AppInstance;
			}
			if (scope == ObjectTagScope.Page)
			{
				throw new HttpException(SR.GetString("Page_scope_in_global_asax"));
			}
		}

		// Token: 0x0400207D RID: 8317
		internal const string defaultDirectiveName = "application";
	}
}
