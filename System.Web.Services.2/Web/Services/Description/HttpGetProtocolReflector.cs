using System;
using System.Web.Services.Protocols;

namespace System.Web.Services.Description
{
	// Token: 0x02000031 RID: 49
	internal class HttpGetProtocolReflector : HttpProtocolReflector
	{
		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000153 RID: 339 RVA: 0x000058BD File Offset: 0x00003ABD
		public override string ProtocolName
		{
			get
			{
				return "HttpGet";
			}
		}

		// Token: 0x06000154 RID: 340 RVA: 0x0000592C File Offset: 0x00003B2C
		protected override void BeginClass()
		{
			if (base.IsEmptyBinding)
			{
				return;
			}
			HttpBinding httpBinding = new HttpBinding();
			httpBinding.Verb = "GET";
			base.Binding.Extensions.Add(httpBinding);
			HttpAddressBinding httpAddressBinding = new HttpAddressBinding();
			httpAddressBinding.Location = base.ServiceUrl;
			if (base.UriFixups != null)
			{
				base.UriFixups.Add(delegate(Uri current)
				{
					httpAddressBinding.Location = DiscoveryServerType.CombineUris(current, httpAddressBinding.Location);
				});
			}
			base.Port.Extensions.Add(httpAddressBinding);
		}

		// Token: 0x06000155 RID: 341 RVA: 0x000059C0 File Offset: 0x00003BC0
		protected override bool ReflectMethod()
		{
			if (!base.ReflectUrlParameters())
			{
				return false;
			}
			if (!base.ReflectMimeReturn())
			{
				return false;
			}
			HttpOperationBinding httpOperationBinding = new HttpOperationBinding();
			httpOperationBinding.Location = base.MethodUrl;
			base.OperationBinding.Extensions.Add(httpOperationBinding);
			return true;
		}
	}
}
