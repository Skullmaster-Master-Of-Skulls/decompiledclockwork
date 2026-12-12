using System;
using System.Web;

namespace Microsoft.Web.Services3
{
	// Token: 0x02000044 RID: 68
	public sealed class RequestSoapContext
	{
		// Token: 0x1700008B RID: 139
		// (get) Token: 0x0600025D RID: 605 RVA: 0x00009A3F File Offset: 0x00008A3F
		// (set) Token: 0x0600025E RID: 606 RVA: 0x00009A67 File Offset: 0x00008A67
		public static SoapContext Current
		{
			get
			{
				if (HttpContext.Current != null)
				{
					return HttpContext.Current.Items["RequestSoapContext"] as SoapContext;
				}
				return RequestSoapContext._current;
			}
			set
			{
				if (HttpContext.Current != null)
				{
					HttpContext.Current.Items["RequestSoapContext"] = value;
					return;
				}
				RequestSoapContext._current = value;
			}
		}

		// Token: 0x0600025F RID: 607 RVA: 0x00009A8C File Offset: 0x00008A8C
		private RequestSoapContext()
		{
		}

		// Token: 0x040003B4 RID: 948
		[ThreadStatic]
		private static SoapContext _current;
	}
}
