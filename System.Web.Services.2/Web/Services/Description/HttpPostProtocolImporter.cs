using System;
using System.Web.Services.Protocols;

namespace System.Web.Services.Description
{
	// Token: 0x02000032 RID: 50
	internal class HttpPostProtocolImporter : HttpProtocolImporter
	{
		// Token: 0x06000157 RID: 343 RVA: 0x00005A0E File Offset: 0x00003C0E
		public HttpPostProtocolImporter()
			: base(true)
		{
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000158 RID: 344 RVA: 0x00005A17 File Offset: 0x00003C17
		public override string ProtocolName
		{
			get
			{
				return "HttpPost";
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000159 RID: 345 RVA: 0x00005A1E File Offset: 0x00003C1E
		internal override Type BaseClass
		{
			get
			{
				if (base.Style == ServiceDescriptionImportStyle.Client)
				{
					return typeof(HttpPostClientProtocol);
				}
				return typeof(WebService);
			}
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00005A40 File Offset: 0x00003C40
		protected override bool IsBindingSupported()
		{
			HttpBinding httpBinding = (HttpBinding)base.Binding.Extensions.Find(typeof(HttpBinding));
			return httpBinding != null && !(httpBinding.Verb != "POST");
		}
	}
}
