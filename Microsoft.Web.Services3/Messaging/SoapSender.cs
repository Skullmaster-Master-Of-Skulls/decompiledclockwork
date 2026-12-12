using System;
using System.Globalization;
using Microsoft.Web.Services3.Addressing;
using Microsoft.Web.Services3.Configuration;
using Microsoft.Web.Services3.Design;
using Microsoft.Web.Services3.Messaging.Configuration;
using Microsoft.Web.Services3.Referral;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000AA RID: 170
	public class SoapSender : SoapPort
	{
		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000534 RID: 1332 RVA: 0x000150B6 File Offset: 0x000140B6
		internal bool IsDefaultPipeline
		{
			get
			{
				return this.defaultPipeline;
			}
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x000150BE File Offset: 0x000140BE
		public SoapSender()
		{
			this.InitializePipeline();
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x000150DF File Offset: 0x000140DF
		public SoapSender(Uri destination)
			: this(new EndpointReference(destination))
		{
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x000150ED File Offset: 0x000140ED
		public SoapSender(EndpointReference destination)
		{
			if (destination == null)
			{
				throw new ArgumentNullException("destination");
			}
			this.Destination = destination;
			this.InitializePipeline();
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x0001512C File Offset: 0x0001412C
		private void InitializePipeline()
		{
			Pipeline pipeline = Pipeline.TryCreateForClient(base.GetType());
			if (pipeline == null)
			{
				this.defaultPipeline = true;
				this.SetPolicy(Policy.CreateWse2PipelinePolicy());
				return;
			}
			this.Pipeline = pipeline;
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x00015162 File Offset: 0x00014162
		public void SetPolicy(Policy policy)
		{
			if (policy == null)
			{
				throw new ArgumentNullException("policy");
			}
			this.Pipeline = policy.CreateClientPipeline(new PipelineCreationContext(base.GetType()));
			this._sessionState = new StateManager();
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x00015194 File Offset: 0x00014194
		public void SetPolicy(string policyName)
		{
			if (policyName == null)
			{
				throw new ArgumentNullException("policyName");
			}
			if (Policies.Default.ContainsKey(policyName))
			{
				this.SetPolicy(Policies.Default[policyName]);
				return;
			}
			throw new ArgumentOutOfRangeException(string.Format(CultureInfo.CurrentCulture, "Policy '{0}' is not configured in the system", new object[] { policyName }));
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x000151F0 File Offset: 0x000141F0
		public virtual IAsyncResult BeginSend(SoapEnvelope envelope, AsyncCallback callback, object state)
		{
			if (envelope == null)
			{
				throw new ArgumentNullException("envelope");
			}
			if (envelope.Processed || envelope.Context.Processed)
			{
				throw new InvalidOperationException(SR.GetString("WSE810"));
			}
			if (this._destination == null)
			{
				throw new InvalidOperationException(SR.GetString("WSE809"));
			}
			if (this._channel == null)
			{
				throw new InvalidOperationException(SR.GetString("WSE809"));
			}
			AddressingHeaders addressing = envelope.Context.Addressing;
			if (addressing.Action == null && (addressing.RelatesTo == null || addressing.RelatesTo.RelationshipType != WSAddressing.AttributeValues.Reply))
			{
				throw new ArgumentException(SR.GetString("WSE811"));
			}
			addressing.Destination = this._destination;
			envelope.Context.Channel = this.Channel;
			if (this.FilterMessage(envelope))
			{
				return this._channel.BeginSend(envelope, callback, state);
			}
			return new CompletedAsyncResult(callback, state);
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x000152F1 File Offset: 0x000142F1
		public virtual void EndSend(IAsyncResult result)
		{
			if (result == null)
			{
				throw new ArgumentNullException("result");
			}
			if (result is CompletedAsyncResult)
			{
				AsyncResult.End(result);
				return;
			}
			this._channel.EndSend(result);
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x0001531C File Offset: 0x0001431C
		// (set) Token: 0x0600053E RID: 1342 RVA: 0x00015324 File Offset: 0x00014324
		public EndpointReference Destination
		{
			get
			{
				return this._destination;
			}
			set
			{
				if (value == null || value.Address == null || value.Address.Value == null)
				{
					throw new ArgumentNullException("Destination");
				}
				EndpointReference endpointReference = (EndpointReference)value.Clone();
				if (endpointReference.Via == null)
				{
					Uri uri = ReferralCache.ResolvePath((Uri)endpointReference.Address);
					if (uri != null)
					{
						endpointReference.Via = uri;
					}
				}
				ISoapOutputChannel soapOutputChannel = SoapTransport.StaticGetOutputChannel(endpointReference);
				if (soapOutputChannel == null)
				{
					throw new NotSupportedException(SR.GetString("WSE808", new object[] { endpointReference.TransportAddress.Scheme }));
				}
				this._destination = endpointReference;
				if (this._channel != null)
				{
					this._channel.Close();
				}
				this._channel = soapOutputChannel;
			}
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x000153F8 File Offset: 0x000143F8
		protected override bool FilterMessage(SoapEnvelope envelope)
		{
			if (envelope == null)
			{
				throw new ArgumentNullException("envelope");
			}
			envelope.Context.OperationState.Set<MessageOptimizationState>(new MessageOptimizationState(this._requireMtom));
			envelope.Context.SessionState = this.SessionState;
			return this.Pipeline.ProcessOutputMessage(envelope);
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000540 RID: 1344 RVA: 0x0001544C File Offset: 0x0001444C
		// (set) Token: 0x06000541 RID: 1345 RVA: 0x00015454 File Offset: 0x00014454
		public bool RequireMtom
		{
			get
			{
				return this._requireMtom;
			}
			set
			{
				this._requireMtom = value;
			}
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x00015460 File Offset: 0x00014460
		public virtual void Send(SoapEnvelope envelope)
		{
			if (envelope == null)
			{
				throw new ArgumentNullException("envelope");
			}
			if (envelope.Processed || envelope.Context.Processed)
			{
				throw new InvalidOperationException(SR.GetString("WSE810"));
			}
			if (this._destination == null)
			{
				throw new InvalidOperationException(SR.GetString("WSE809"));
			}
			if (this._channel == null)
			{
				throw new InvalidOperationException(SR.GetString("WSE809"));
			}
			AddressingHeaders addressing = envelope.Context.Addressing;
			if (addressing.Action == null && (addressing.RelatesTo == null || addressing.RelatesTo.RelationshipType != WSAddressing.AttributeValues.Reply))
			{
				throw new ArgumentException(SR.GetString("WSE811"));
			}
			addressing.Destination = this._destination;
			envelope.Context.Channel = this.Channel;
			if (this.FilterMessage(envelope))
			{
				this._channel.Send(envelope);
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000543 RID: 1347 RVA: 0x00015557 File Offset: 0x00014557
		// (set) Token: 0x06000544 RID: 1348 RVA: 0x00015572 File Offset: 0x00014572
		public StateManager SessionState
		{
			get
			{
				if (this._sessionState == null)
				{
					this._sessionState = new StateManager();
				}
				return this._sessionState;
			}
			set
			{
				this._sessionState = value;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000545 RID: 1349 RVA: 0x0001557B File Offset: 0x0001457B
		public ISoapOutputChannel Channel
		{
			get
			{
				return this._channel;
			}
		}

		// Token: 0x040004BA RID: 1210
		private EndpointReference _destination;

		// Token: 0x040004BB RID: 1211
		private ISoapOutputChannel _channel;

		// Token: 0x040004BC RID: 1212
		private bool defaultPipeline;

		// Token: 0x040004BD RID: 1213
		private bool _requireMtom = WebServicesConfiguration.MessagingConfiguration.MtomSendMode == MtomSendMode.On;

		// Token: 0x040004BE RID: 1214
		private StateManager _sessionState;
	}
}
