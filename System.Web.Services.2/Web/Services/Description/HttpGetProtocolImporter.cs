using System;
using System.Web.Services.Protocols;

namespace System.Web.Services.Description
{
	// Token: 0x02000030 RID: 48
	internal class HttpGetProtocolImporter : HttpProtocolImporter
	{
		// Token: 0x0600014F RID: 335 RVA: 0x000058B4 File Offset: 0x00003AB4
		public HttpGetProtocolImporter()
			: base(false)
		{
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000150 RID: 336 RVA: 0x000058BD File Offset: 0x00003ABD
		public override string ProtocolName
		{
			get
			{
				return "HttpGet";
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000151 RID: 337 RVA: 0x000058C4 File Offset: 0x00003AC4
		internal override Type BaseClass
		{
			get
			{
				if (base.Style == ServiceDescriptionImportStyle.Client)
				{
					return typeof(HttpGetClientProtocol);
				}
				return typeof(WebService);
			}
		}

		// Token: 0x06000152 RID: 338 RVA: 0x000058E4 File Offset: 0x00003AE4
		protected override bool IsBindingSupported()
		{
			HttpBinding httpBinding = (HttpBinding)base.Binding.Extensions.Find(typeof(HttpBinding));
			return httpBinding != null && !(httpBinding.Verb != "GET");
		}
	}
}
