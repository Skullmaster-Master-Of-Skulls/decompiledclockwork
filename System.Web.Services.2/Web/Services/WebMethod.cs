using System;
using System.Reflection;

namespace System.Web.Services
{
	// Token: 0x0200000A RID: 10
	internal class WebMethod
	{
		// Token: 0x0600002D RID: 45 RVA: 0x0000270C File Offset: 0x0000090C
		internal WebMethod(MethodInfo declaration, WebServiceBindingAttribute binding, WebMethodAttribute attribute)
		{
			this.declaration = declaration;
			this.binding = binding;
			this.attribute = attribute;
		}

		// Token: 0x04000046 RID: 70
		internal MethodInfo declaration;

		// Token: 0x04000047 RID: 71
		internal WebServiceBindingAttribute binding;

		// Token: 0x04000048 RID: 72
		internal WebMethodAttribute attribute;
	}
}
