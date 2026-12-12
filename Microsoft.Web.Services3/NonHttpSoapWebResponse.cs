using System;
using System.IO;
using System.Net;

namespace Microsoft.Web.Services3
{
	// Token: 0x02000033 RID: 51
	internal class NonHttpSoapWebResponse : WebResponse
	{
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060001B8 RID: 440 RVA: 0x00007700 File Offset: 0x00006700
		public override long ContentLength
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x00007704 File Offset: 0x00006704
		public override string ContentType
		{
			get
			{
				return "text/xml";
			}
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0000770B File Offset: 0x0000670B
		public override Stream GetResponseStream()
		{
			return null;
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060001BB RID: 443 RVA: 0x0000770E File Offset: 0x0000670E
		public override WebHeaderCollection Headers
		{
			get
			{
				return new WebHeaderCollection();
			}
		}
	}
}
