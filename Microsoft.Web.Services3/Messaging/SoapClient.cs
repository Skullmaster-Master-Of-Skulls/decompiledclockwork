using System;
using System.Collections.Specialized;
using System.Reflection;
using System.Web.Services.Protocols;
using Microsoft.Web.Services3.Addressing;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000AB RID: 171
	public abstract class SoapClient : SoapSender
	{
		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000546 RID: 1350 RVA: 0x00015583 File Offset: 0x00014583
		// (set) Token: 0x06000547 RID: 1351 RVA: 0x0001558A File Offset: 0x0001458A
		public static int DefaultTimeout
		{
			get
			{
				return SoapClient._defaultTimeout;
			}
			set
			{
				if (value <= 0 && value != -1)
				{
					throw new ArgumentOutOfRangeException("DefaultTimeout");
				}
				SoapClient._defaultTimeout = value;
			}
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x000155A8 File Offset: 0x000145A8
		protected SoapClient()
		{
			Type type = base.GetType();
			this.BuildActionTable(type);
			this._soapServiceAttribute = (SoapServiceAttribute)MemberInfoHelper.GetCustomAttribute(type, typeof(SoapServiceAttribute));
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x000155EF File Offset: 0x000145EF
		protected SoapClient(Uri destination)
			: this(new EndpointReference(destination))
		{
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x00015600 File Offset: 0x00014600
		protected SoapClient(EndpointReference destination)
			: base(destination)
		{
			Type type = base.GetType();
			this.BuildActionTable(type);
			this._soapServiceAttribute = (SoapServiceAttribute)MemberInfoHelper.GetCustomAttribute(type, typeof(SoapServiceAttribute));
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x00015648 File Offset: 0x00014648
		protected IAsyncResult BeginSendOneWay(string methodname, object obj, AsyncCallback callback, object state)
		{
			SoapEnvelope soapEnvelope = new SoapEnvelope(this._soapVersion);
			this.SetBodyObject(soapEnvelope, obj);
			return this.BeginSendOneWay(methodname, soapEnvelope, callback, state);
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x00015674 File Offset: 0x00014674
		protected IAsyncResult BeginSendOneWay(string methodname, SoapEnvelope envelope, AsyncCallback callback, object state)
		{
			if (methodname == null)
			{
				throw new ArgumentNullException("methodname");
			}
			if (envelope == null)
			{
				throw new ArgumentNullException("envelope");
			}
			this.VerifyRequestSoapVersion(envelope);
			if (this._actionTable.Contains(methodname))
			{
				envelope.Context.Addressing.Action = this._actionTable[methodname] as string;
			}
			else if (envelope.Context.Addressing.Action == null)
			{
				envelope.Context.Addressing.Action = methodname;
			}
			if (base.Channel is SoapHttpOutputChannel)
			{
				((SoapHttpOutputChannel)base.Channel).Options.Timeout = this.Timeout;
			}
			return this.BeginSend(envelope, callback, state);
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x0001573C File Offset: 0x0001473C
		protected IAsyncResult BeginSendRequestResponse(string methodname, object obj, AsyncCallback callback, object state)
		{
			SoapEnvelope soapEnvelope = new SoapEnvelope(this._soapVersion);
			this.SetBodyObject(soapEnvelope, obj);
			return this.BeginSendRequestResponse(methodname, soapEnvelope, callback, state);
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x00015768 File Offset: 0x00014768
		protected IAsyncResult BeginSendRequestResponse(string methodname, SoapEnvelope envelope, AsyncCallback callback, object state)
		{
			if (methodname == null)
			{
				throw new ArgumentNullException("methodname");
			}
			if (envelope == null)
			{
				throw new ArgumentNullException("envelope");
			}
			this.VerifyRequestSoapVersion(envelope);
			AddressingHeaders addressing = envelope.Context.Addressing;
			if (addressing.ReplyTo == null)
			{
				addressing.ReplyTo = WSAddressing.AnonymousRole;
			}
			if (addressing.FaultTo != null)
			{
				throw new ApplicationException(SR.GetString("WSE818"));
			}
			if (addressing.MessageID == null)
			{
				addressing.SetMessageID(new Uri("urn:uuid:" + Guid.NewGuid()));
			}
			return new SoapClient.SoapClientAsyncResult(this, methodname, envelope, callback, state);
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x00015820 File Offset: 0x00014820
		private void BuildActionTable(Type soapClientType)
		{
			this._actionTable = new HybridDictionary();
			this._responseActionTable = new HybridDictionary();
			foreach (MethodInfo methodInfo in soapClientType.GetMethods(BindingFlags.Instance | BindingFlags.Public))
			{
				object[] customAttributes = methodInfo.GetCustomAttributes(true);
				int j = 0;
				while (j < customAttributes.Length)
				{
					object obj = customAttributes[j];
					SoapMethodAttribute soapMethodAttribute = obj as SoapMethodAttribute;
					if (soapMethodAttribute != null)
					{
						if (soapMethodAttribute.UniqueMethodName != null)
						{
							this._actionTable.Add(soapMethodAttribute.UniqueMethodName, soapMethodAttribute.SoapAction);
							this._responseActionTable.Add(soapMethodAttribute.UniqueMethodName, soapMethodAttribute.ResponseAction);
							break;
						}
						this._actionTable.Add(methodInfo.Name, soapMethodAttribute.SoapAction);
						this._responseActionTable.Add(methodInfo.Name, soapMethodAttribute.ResponseAction);
						break;
					}
					else
					{
						j++;
					}
				}
			}
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x00015900 File Offset: 0x00014900
		protected void EndSendOneWay(IAsyncResult result)
		{
			this.EndSend(result);
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x0001590C File Offset: 0x0001490C
		protected SoapEnvelope EndSendRequestResponse(IAsyncResult result)
		{
			SoapClient.SoapClientAsyncResult soapClientAsyncResult = result as SoapClient.SoapClientAsyncResult;
			SoapEnvelope soapEnvelope = null;
			try
			{
				if (soapClientAsyncResult != null)
				{
					AsyncResult.End(soapClientAsyncResult);
					if (soapClientAsyncResult.Response != null)
					{
						try
						{
							soapEnvelope = soapClientAsyncResult.Response;
							this.Pipeline.ProcessInputMessage(soapClientAsyncResult.Response);
							goto IL_0072;
						}
						catch (Exception ex)
						{
							throw new ResponseProcessingException(SR.GetString("WSE910"), ex, soapEnvelope);
						}
						goto IL_0048;
					}
					IL_0072:
					goto IL_007E;
				}
				IL_0048:
				throw new InvalidOperationException(SR.GetString("WSE105", new object[] { typeof(SoapClient.SoapClientAsyncResult).FullName }));
			}
			finally
			{
				if (soapClientAsyncResult != null)
				{
					soapClientAsyncResult.Dispose();
				}
			}
			IL_007E:
			if (soapEnvelope.Fault != null)
			{
				throw soapEnvelope.Fault;
			}
			this.VerifyResponseAction(soapClientAsyncResult.MethodName, soapEnvelope);
			return soapEnvelope;
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x000159D0 File Offset: 0x000149D0
		protected void SendOneWay(string methodname, object obj)
		{
			SoapEnvelope soapEnvelope = new SoapEnvelope(this._soapVersion);
			this.SetBodyObject(soapEnvelope, obj);
			this.SendOneWay(methodname, soapEnvelope);
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x000159FC File Offset: 0x000149FC
		protected void SendOneWay(string methodname, SoapEnvelope envelope)
		{
			if (methodname == null)
			{
				throw new ArgumentNullException("methodname");
			}
			if (envelope == null)
			{
				throw new ArgumentNullException("envelope");
			}
			this.VerifyRequestSoapVersion(envelope);
			if (this._actionTable.Contains(methodname))
			{
				envelope.Context.Addressing.Action = this._actionTable[methodname] as string;
			}
			else if (envelope.Context.Addressing.Action == null)
			{
				envelope.Context.Addressing.Action = methodname;
			}
			if (base.Channel is SoapHttpOutputChannel)
			{
				((SoapHttpOutputChannel)base.Channel).Options.Timeout = this.Timeout;
			}
			envelope.Context.IsOneWay = true;
			this.Send(envelope);
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x00015ACC File Offset: 0x00014ACC
		protected SoapEnvelope SendRequestResponse(string methodname, object obj)
		{
			SoapEnvelope soapEnvelope = new SoapEnvelope(this._soapVersion);
			this.SetBodyObject(soapEnvelope, obj);
			return this.SendRequestResponse(methodname, soapEnvelope);
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x00015AF8 File Offset: 0x00014AF8
		protected SoapEnvelope SendRequestResponse(string methodname, SoapEnvelope envelope)
		{
			if (methodname == null)
			{
				throw new ArgumentNullException("methodname");
			}
			if (envelope == null)
			{
				throw new ArgumentNullException("envelope");
			}
			this.VerifyRequestSoapVersion(envelope);
			AddressingHeaders addressing = envelope.Context.Addressing;
			if (addressing.ReplyTo == null)
			{
				addressing.ReplyTo = WSAddressing.AnonymousRole;
			}
			if (addressing.FaultTo != null)
			{
				throw new ApplicationException(SR.GetString("WSE818"));
			}
			if (addressing.MessageID == null)
			{
				addressing.SetMessageID(new Uri("urn:uuid:" + Guid.NewGuid()));
			}
			SoapClient.SoapClientAsyncResult soapClientAsyncResult = new SoapClient.SoapClientAsyncResult(this, methodname, envelope);
			SoapEnvelope soapEnvelope = null;
			try
			{
				if (soapClientAsyncResult.AsyncWaitHandle.WaitOne(this.Timeout, false))
				{
					AsyncResult.End(soapClientAsyncResult);
					if (soapClientAsyncResult.Response != null)
					{
						try
						{
							soapEnvelope = soapClientAsyncResult.Response;
							this.Pipeline.ProcessInputMessage(soapClientAsyncResult.Response);
							goto IL_0108;
						}
						catch (Exception ex)
						{
							throw new ResponseProcessingException(SR.GetString("WSE910"), ex, soapEnvelope);
						}
						goto IL_00F8;
					}
					IL_0108:
					goto IL_0114;
				}
				IL_00F8:
				throw new TimeoutException(SR.GetString("WSE2127"));
			}
			finally
			{
				if (soapClientAsyncResult != null)
				{
					soapClientAsyncResult.Dispose();
				}
			}
			IL_0114:
			if (soapEnvelope.Fault != null)
			{
				throw soapEnvelope.Fault;
			}
			this.VerifyResponseAction(methodname, soapEnvelope);
			return soapEnvelope;
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x00015C50 File Offset: 0x00014C50
		private void SetBodyObject(SoapEnvelope envelope, object obj)
		{
			if (this._soapServiceAttribute != null)
			{
				envelope.SetBodyObject(obj, this._soapServiceAttribute.TargetNamespace);
				return;
			}
			envelope.SetBodyObject(obj);
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000557 RID: 1367 RVA: 0x00015C74 File Offset: 0x00014C74
		protected SoapServiceAttribute SoapServiceAttribute
		{
			get
			{
				return this._soapServiceAttribute;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000558 RID: 1368 RVA: 0x00015C7C File Offset: 0x00014C7C
		// (set) Token: 0x06000559 RID: 1369 RVA: 0x00015C84 File Offset: 0x00014C84
		public SoapProtocolVersion SoapVersion
		{
			get
			{
				return this._soapVersion;
			}
			set
			{
				this._soapVersion = value;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x0600055A RID: 1370 RVA: 0x00015C8D File Offset: 0x00014C8D
		// (set) Token: 0x0600055B RID: 1371 RVA: 0x00015C95 File Offset: 0x00014C95
		public int Timeout
		{
			get
			{
				return this._timeout;
			}
			set
			{
				if (value <= 0 && value != -1)
				{
					throw new ArgumentOutOfRangeException("Timeout");
				}
				this._timeout = value;
			}
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x00015CB4 File Offset: 0x00014CB4
		private void VerifyRequestSoapVersion(SoapEnvelope request)
		{
			if (request.SoapVersion == SoapProtocolVersion.Default)
			{
				if (this._soapVersion == SoapProtocolVersion.Soap12)
				{
					if (base.RequireMtom)
					{
						throw new InvalidOperationException(SR.GetString("WSE1620"));
					}
					request.SetSoapVersion(this._soapVersion);
					return;
				}
			}
			else if (this._soapVersion != SoapProtocolVersion.Default && request.SoapVersion != this._soapVersion)
			{
				throw new ArgumentException(SR.GetString("WSE836", new object[] { request.SoapVersion, this._soapVersion }), "envelope");
			}
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x00015D48 File Offset: 0x00014D48
		private void VerifyResponseAction(string methodname, SoapEnvelope response)
		{
			string text = this._responseActionTable[methodname] as string;
			if (text != null && response.Context.Addressing.Action != null && text != response.Context.Addressing.Action.Value)
			{
				throw new InvalidOperationException(SR.GetString("WSE838", new object[]
				{
					response.Context.Addressing.Action.Value,
					text
				}));
			}
		}

		// Token: 0x040004BF RID: 1215
		private static int _defaultTimeout = 120000;

		// Token: 0x040004C0 RID: 1216
		private SoapProtocolVersion _soapVersion;

		// Token: 0x040004C1 RID: 1217
		private int _timeout = SoapClient._defaultTimeout;

		// Token: 0x040004C2 RID: 1218
		private HybridDictionary _actionTable;

		// Token: 0x040004C3 RID: 1219
		private HybridDictionary _responseActionTable;

		// Token: 0x040004C4 RID: 1220
		private SoapServiceAttribute _soapServiceAttribute;

		// Token: 0x020000AC RID: 172
		private class SoapClientAsyncResult : AsyncResult, IDisposable
		{
			// Token: 0x0600055F RID: 1375 RVA: 0x00015DDF File Offset: 0x00014DDF
			public SoapClientAsyncResult(SoapClient client, string methodname, SoapEnvelope envelope)
				: this(client, methodname, envelope, null, null)
			{
			}

			// Token: 0x06000560 RID: 1376 RVA: 0x00015DEC File Offset: 0x00014DEC
			public SoapClientAsyncResult(SoapClient client, string methodname, SoapEnvelope envelope, AsyncCallback callback, object state)
				: base(callback, state)
			{
				AddressingHeaders addressing = envelope.Context.Addressing;
				EndpointReference endpointReference = new EndpointReference(addressing.ReplyTo);
				if (endpointReference.ReferenceProperties == null)
				{
					endpointReference.ReferenceProperties = new ReferenceProperties();
				}
				endpointReference.ReferenceProperties.RelatesTo = new RelatesTo(addressing.MessageID.Value);
				ISoapTransport transport = SoapTransport.GetTransport(client.Destination);
				this._channel = transport.GetInputChannel(endpointReference, SoapChannelCapabilities.None);
				this._request = envelope;
				this._methodName = methodname;
				try
				{
					client.BeginSendOneWay(methodname, envelope, new AsyncCallback(this.OnSendComplete), client);
				}
				catch
				{
					if (this._channel != null && !this._channel.IsClosed)
					{
						this._channel.Close();
					}
					throw;
				}
			}

			// Token: 0x06000561 RID: 1377 RVA: 0x00015EC4 File Offset: 0x00014EC4
			~SoapClientAsyncResult()
			{
				this.Dispose(false);
			}

			// Token: 0x06000562 RID: 1378 RVA: 0x00015EF4 File Offset: 0x00014EF4
			public void Dispose()
			{
				this.Dispose(true);
			}

			// Token: 0x06000563 RID: 1379 RVA: 0x00015EFD File Offset: 0x00014EFD
			private void Dispose(bool disposing)
			{
				if (this._channel != null && !this._channel.IsClosed)
				{
					this._channel.Close();
				}
				if (disposing)
				{
					GC.SuppressFinalize(this);
				}
			}

			// Token: 0x06000564 RID: 1380 RVA: 0x00015F28 File Offset: 0x00014F28
			private void OnReceiveComplete(IAsyncResult result)
			{
				try
				{
					this._response = this._channel.EndReceive(result);
					if (this._response != null)
					{
						this._response.Context.IsRequest = false;
						this._response.Context.IsOneWay = true;
						this._response.Context.SetIsInbound(true);
						this._response.Context.SessionState = this._request.Context.SessionState;
						this._response.Context.OperationState = this._request.Context.OperationState;
						base.Complete(result.CompletedSynchronously);
					}
				}
				catch (Exception ex)
				{
					base.Complete(result.CompletedSynchronously, ex);
				}
				finally
				{
					if (this._channel != null && !this._channel.IsClosed)
					{
						this._channel.Close();
					}
				}
			}

			// Token: 0x06000565 RID: 1381 RVA: 0x00016020 File Offset: 0x00015020
			private void OnSendComplete(IAsyncResult result)
			{
				SoapClient soapClient = result.AsyncState as SoapClient;
				try
				{
					soapClient.EndSendOneWay(result);
					this._channel.BeginReceive(new AsyncCallback(this.OnReceiveComplete), null);
				}
				catch (Exception ex)
				{
					if (this._channel != null && !this._channel.IsClosed)
					{
						this._channel.Close();
					}
					base.Complete(result.CompletedSynchronously, ex);
				}
			}

			// Token: 0x17000136 RID: 310
			// (get) Token: 0x06000566 RID: 1382 RVA: 0x0001609C File Offset: 0x0001509C
			public SoapEnvelope Request
			{
				get
				{
					return this._request;
				}
			}

			// Token: 0x17000137 RID: 311
			// (get) Token: 0x06000567 RID: 1383 RVA: 0x000160A4 File Offset: 0x000150A4
			public SoapEnvelope Response
			{
				get
				{
					return this._response;
				}
			}

			// Token: 0x17000138 RID: 312
			// (get) Token: 0x06000568 RID: 1384 RVA: 0x000160AC File Offset: 0x000150AC
			public string MethodName
			{
				get
				{
					return this._methodName;
				}
			}

			// Token: 0x040004C5 RID: 1221
			private ISoapInputChannel _channel;

			// Token: 0x040004C6 RID: 1222
			private SoapEnvelope _response;

			// Token: 0x040004C7 RID: 1223
			private SoapEnvelope _request;

			// Token: 0x040004C8 RID: 1224
			private string _methodName;
		}
	}
}
