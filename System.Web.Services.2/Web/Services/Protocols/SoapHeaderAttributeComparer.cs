using System;
using System.Collections;

namespace System.Web.Services.Protocols
{
	// Token: 0x02000114 RID: 276
	internal class SoapHeaderAttributeComparer : IComparer
	{
		// Token: 0x0600095E RID: 2398 RVA: 0x00040A77 File Offset: 0x0003EC77
		public int Compare(object x, object y)
		{
			return string.Compare(((SoapHeaderAttribute)x).MemberName, ((SoapHeaderAttribute)y).MemberName, StringComparison.Ordinal);
		}
	}
}
