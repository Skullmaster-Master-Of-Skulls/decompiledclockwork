using System;
using System.Collections.Generic;
using System.Web.Services.Protocols;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x0200010D RID: 269
	public abstract class ReceiveSecurityFilter : SoapFilter
	{
		// Token: 0x060008E5 RID: 2277 RVA: 0x00025925 File Offset: 0x00024925
		protected ReceiveSecurityFilter(string serviceActor, bool isClient)
			: this(serviceActor, isClient, string.Empty)
		{
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x00025934 File Offset: 0x00024934
		protected ReceiveSecurityFilter(string serviceActor, bool isClient, string clientActor)
		{
			this._serviceActor = serviceActor;
			this._localActor = (isClient ? clientActor : serviceActor);
		}

		// Token: 0x060008E7 RID: 2279 RVA: 0x00025950 File Offset: 0x00024950
		public virtual string GetServiceActor(Soap soapVersion)
		{
			return this._serviceActor;
		}

		// Token: 0x060008E8 RID: 2280 RVA: 0x00025958 File Offset: 0x00024958
		public virtual string GetLocalActor(Soap soapVersion)
		{
			return this._localActor;
		}

		// Token: 0x060008E9 RID: 2281 RVA: 0x00025960 File Offset: 0x00024960
		public virtual IEnumerable<SecurityToken> GetUnattachedTokens(SoapContext context)
		{
			return null;
		}

		// Token: 0x060008EA RID: 2282
		public abstract void ValidateMessageSecurity(SoapEnvelope envelope, Security security);

		// Token: 0x060008EB RID: 2283 RVA: 0x00025963 File Offset: 0x00024963
		public virtual SoapServerMethod RouteRequest(SoapEnvelope envelope)
		{
			return null;
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x00025968 File Offset: 0x00024968
		public override SoapFilterResult ProcessMessage(SoapEnvelope envelope)
		{
			if (envelope == null)
			{
				throw new ArgumentNullException("envelope");
			}
			IEnumerable<SecurityToken> unattachedTokens = this.GetUnattachedTokens(envelope.Context);
			if (unattachedTokens != null)
			{
				envelope.Context.MessageState.Set<UnattachedTokens>(new UnattachedTokens(unattachedTokens));
			}
			string localActor = this.GetLocalActor(envelope.CurrentSoap);
			string serviceActor = this.GetServiceActor(envelope.CurrentSoap);
			Security security = Security.CreateFrom(envelope, localActor, serviceActor);
			this.ValidateMessageSecurity(envelope, security);
			if (security != null)
			{
				envelope.Context.OperationState.Set<RequestSecurity>(new RequestSecurity(security), serviceActor);
			}
			SoapServerMethod soapServerMethod = this.RouteRequest(envelope);
			if (soapServerMethod == null)
			{
				return SoapFilterResult.Continue;
			}
			return new SoapFilterResult(soapServerMethod);
		}

		// Token: 0x04000668 RID: 1640
		private string _localActor;

		// Token: 0x04000669 RID: 1641
		private string _serviceActor;
	}
}
