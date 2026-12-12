using System;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x02000112 RID: 274
	public abstract class SendSecurityFilter : SoapFilter
	{
		// Token: 0x0600090B RID: 2315 RVA: 0x000264FD File Offset: 0x000254FD
		protected SendSecurityFilter(string serviceActor, bool isClient)
			: this(serviceActor, isClient, string.Empty)
		{
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x0002650C File Offset: 0x0002550C
		protected SendSecurityFilter(string serviceActor, bool isClient, string clientActor)
		{
			if (serviceActor == null)
			{
				throw new ArgumentNullException("serviceActor");
			}
			if (clientActor == null)
			{
				throw new ArgumentNullException("clientActor");
			}
			this._serviceActor = serviceActor;
			this._remoteActor = (isClient ? serviceActor : clientActor);
		}

		// Token: 0x0600090D RID: 2317 RVA: 0x00026544 File Offset: 0x00025544
		public virtual string GetServiceActor(Soap soapVersion)
		{
			return this._serviceActor;
		}

		// Token: 0x0600090E RID: 2318 RVA: 0x0002654C File Offset: 0x0002554C
		public virtual string GetRemoteActor(Soap soapVersion)
		{
			return this._remoteActor;
		}

		// Token: 0x0600090F RID: 2319
		public abstract void SecureMessage(SoapEnvelope envelope, Security security);

		// Token: 0x06000910 RID: 2320 RVA: 0x00026554 File Offset: 0x00025554
		public override SoapFilterResult ProcessMessage(SoapEnvelope envelope)
		{
			if (envelope == null)
			{
				throw new ArgumentNullException("envelope");
			}
			string serviceActor = this.GetServiceActor(envelope.CurrentSoap);
			string remoteActor = this.GetRemoteActor(envelope.CurrentSoap);
			Security security;
			if (remoteActor == null || remoteActor.Length == 0)
			{
				security = new Security();
			}
			else
			{
				security = new Security(remoteActor);
			}
			RequestSecurity requestSecurity = envelope.Context.OperationState.Get<RequestSecurity>(serviceActor);
			if (requestSecurity != null)
			{
				security.RequestSecurity = requestSecurity.Security;
			}
			envelope.Context.Security = security;
			this.SecureMessage(envelope, security);
			security.Execute(envelope);
			envelope.Context.OperationState.Set<RequestSecurity>(new RequestSecurity(security), serviceActor);
			return SoapFilterResult.Continue;
		}

		// Token: 0x04000674 RID: 1652
		private string _serviceActor;

		// Token: 0x04000675 RID: 1653
		private string _remoteActor;
	}
}
