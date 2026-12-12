using System;
using System.Reflection;

namespace System.Web.Services.Protocols
{
	// Token: 0x02000111 RID: 273
	internal class SoapReflectedHeader
	{
		// Token: 0x040005AD RID: 1453
		internal Type headerType;

		// Token: 0x040005AE RID: 1454
		internal MemberInfo memberInfo;

		// Token: 0x040005AF RID: 1455
		internal SoapHeaderDirection direction;

		// Token: 0x040005B0 RID: 1456
		internal bool repeats;

		// Token: 0x040005B1 RID: 1457
		internal bool custom;
	}
}
