using System;
using System.Web;

namespace Microsoft.Web.Services3
{
	// Token: 0x02000045 RID: 69
	public sealed class ResponseSoapContext
	{
		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000261 RID: 609 RVA: 0x00009A96 File Offset: 0x00008A96
		// (set) Token: 0x06000262 RID: 610 RVA: 0x00009ABE File Offset: 0x00008ABE
		public static SoapContext Current
		{
			get
			{
				if (HttpContext.Current != null)
				{
					return HttpContext.Current.Items["ResponseSoapContext"] as SoapContext;
				}
				return ResponseSoapContext._current;
			}
			set
			{
				if (HttpContext.Current != null)
				{
					HttpContext.Current.Items["ResponseSoapContext"] = value;
					return;
				}
				ResponseSoapContext._current = value;
			}
		}

		// Token: 0x06000263 RID: 611 RVA: 0x00009AE3 File Offset: 0x00008AE3
		private ResponseSoapContext()
		{
		}

		// Token: 0x040003B5 RID: 949
		[ThreadStatic]
		private static SoapContext _current;
	}
}
