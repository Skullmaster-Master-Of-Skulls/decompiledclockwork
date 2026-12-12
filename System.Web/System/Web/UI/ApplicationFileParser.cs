using System;

namespace System.Web.UI
{
	// Token: 0x0200023C RID: 572
	internal sealed class ApplicationFileParser : TemplateParser
	{
		// Token: 0x06001ABB RID: 6843 RVA: 0x00053CC4 File Offset: 0x00051EC4
		internal ApplicationFileParser()
		{
		}

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x06001ABC RID: 6844 RVA: 0x00053CCC File Offset: 0x00051ECC
		internal override Type DefaultBaseType
		{
			get
			{
				return PageParser.DefaultApplicationBaseType ?? typeof(HttpApplication);
			}
		}

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x06001ABD RID: 6845 RVA: 0x000097B7 File Offset: 0x000079B7
		internal override bool FApplicationFile
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x06001ABE RID: 6846 RVA: 0x00053CE1 File Offset: 0x00051EE1
		internal override string DefaultDirectiveName
		{
			get
			{
				return "application";
			}
		}

		// Token: 0x06001ABF RID: 6847 RVA: 0x00053CE8 File Offset: 0x00051EE8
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

		// Token: 0x04001859 RID: 6233
		internal const string defaultDirectiveName = "application";
	}
}
