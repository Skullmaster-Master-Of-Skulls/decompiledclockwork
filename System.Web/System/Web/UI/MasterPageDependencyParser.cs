using System;
using System.Collections;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x02000249 RID: 585
	internal class MasterPageDependencyParser : UserControlDependencyParser
	{
		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x06001B05 RID: 6917 RVA: 0x00054CBE File Offset: 0x00052EBE
		internal override string DefaultDirectiveName
		{
			get
			{
				return "master";
			}
		}

		// Token: 0x06001B06 RID: 6918 RVA: 0x00054CC8 File Offset: 0x00052EC8
		internal override void ProcessDirective(string directiveName, IDictionary directive)
		{
			base.ProcessDirective(directiveName, directive);
			if (StringUtil.EqualsIgnoreCase(directiveName, "masterType"))
			{
				VirtualPath andRemoveVirtualPathAttribute = Util.GetAndRemoveVirtualPathAttribute(directive, "virtualPath");
				if (andRemoveVirtualPathAttribute != null)
				{
					base.AddDependency(andRemoveVirtualPathAttribute);
				}
			}
		}
	}
}
