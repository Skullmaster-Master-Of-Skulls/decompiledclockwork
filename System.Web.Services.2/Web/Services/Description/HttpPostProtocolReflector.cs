using System;
using System.Web.Services.Protocols;

namespace System.Web.Services.Description
{
	// Token: 0x02000033 RID: 51
	internal class HttpPostProtocolReflector : HttpProtocolReflector
	{
		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600015B RID: 347 RVA: 0x00005A17 File Offset: 0x00003C17
		public override string ProtocolName
		{
			get
			{
				return "HttpPost";
			}
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00005A88 File Offset: 0x00003C88
		protected override void BeginClass()
		{
			if (base.IsEmptyBinding)
			{
				return;
			}
			HttpBinding httpBinding = new HttpBinding();
			httpBinding.Verb = "POST";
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

		// Token: 0x0600015D RID: 349 RVA: 0x00005B1C File Offset: 0x00003D1C
		protected override bool ReflectMethod()
		{
			if (!base.ReflectMimeParameters())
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
