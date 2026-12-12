using System;
using System.Collections;
using System.IO;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Services.Protocols;
using System.Xml;
using Microsoft.Web.Services3.Addressing;
using Microsoft.Web.Services3.Design;
using Microsoft.Web.Services3.Diagnostics;
using Microsoft.Web.Services3.Mime;
using Microsoft.Web.Services3.Referral;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000B3 RID: 179
	public class SoapHttpRouter : IHttpAsyncHandler, IHttpHandler
	{
		// Token: 0x17000149 RID: 329
		// (get) Token: 0x0600059D RID: 1437 RVA: 0x000169D4 File Offset: 0x000159D4
		bool IHttpHandler.IsReusable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x000169D8 File Offset: 0x000159D8
		void IHttpHandler.ProcessRequest(HttpContext context)
		{
			((IHttpAsyncHandler)this).EndProcessRequest(((IHttpAsyncHandler)this).BeginProcessRequest(context, null, null));
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x000169F6 File Offset: 0x000159F6
		IAsyncResult IHttpAsyncHandler.BeginProcessRequest(HttpContext context, AsyncCallback callback, object extraData)
		{
			if (SoapHelper.GetAction(context) == null)
			{
				throw new NotSupportedException(SR.GetString("WSE003"));
			}
			return new SoapHttpRouter.RoutingAsyncResult(this, context, callback, extraData);
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x00016A19 File Offset: 0x00015A19
		void IHttpAsyncHandler.EndProcessRequest(IAsyncResult result)
		{
			AsyncResult.End(result);
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x00016A21 File Offset: 0x00015A21
		protected virtual Policy GetForwardRequestPolicy()
		{
			return null;
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x00016A24 File Offset: 0x00015A24
		protected virtual Policy GetRequestPolicy()
		{
			return null;
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x00016A28 File Offset: 0x00015A28
		protected virtual Pipeline CreateForwardRequestPipeline()
		{
			Policy forwardRequestPolicy = this.GetForwardRequestPolicy();
			Pipeline pipeline;
			if (forwardRequestPolicy != null)
			{
				pipeline = forwardRequestPolicy.CreateClientPipeline(new PipelineCreationContext(base.GetType()));
			}
			else
			{
				pipeline = Pipeline.TryCreateForClient(base.GetType());
				if (pipeline == null)
				{
					pipeline = new Pipeline(null, null);
				}
			}
			return pipeline;
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x00016A70 File Offset: 0x00015A70
		protected virtual Pipeline CreateRequestPipeline()
		{
			Policy requestPolicy = this.GetRequestPolicy();
			Pipeline pipeline;
			if (requestPolicy != null)
			{
				pipeline = requestPolicy.CreateServicePipeline(new PipelineCreationContext(base.GetType()));
			}
			else
			{
				pipeline = Pipeline.TryCreateForService(base.GetType());
				if (pipeline == null)
				{
					pipeline = new Pipeline(null, null);
				}
			}
			return pipeline;
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x00016AB5 File Offset: 0x00015AB5
		internal Pipeline GetForwardRequestPipeline()
		{
			if (this.forwardRequestPipeline == null)
			{
				this.forwardRequestPipeline = this.CreateForwardRequestPipeline();
			}
			return this.forwardRequestPipeline;
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x00016AD1 File Offset: 0x00015AD1
		internal Pipeline GetRequestPipeline()
		{
			if (this.requestPipeline == null)
			{
				this.requestPipeline = this.CreateRequestPipeline();
			}
			return this.requestPipeline;
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x00016AF0 File Offset: 0x00015AF0
		protected virtual Uri ProcessRequestMessage(SoapEnvelope message)
		{
			if (message.Context.Addressing.To == null)
			{
				throw new AddressingFault(AddressingFault.HeaderRequiredMessage, AddressingFault.HeaderRequiredCode);
			}
			Uri uri2;
			try
			{
				To to = message.Context.Addressing.To;
				Uri uri = ReferralCache.ResolvePath(to.Value);
				if (uri == null)
				{
					uri2 = to.Value;
				}
				else
				{
					uri2 = uri;
				}
			}
			catch (Exception ex)
			{
				EventLog.WriteLog(ex);
				throw new AddressingFault(AddressingFault.EndpointUnavailableMessage, AddressingFault.EndpointUnavailableCode, ex);
			}
			return uri2;
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x00016B84 File Offset: 0x00015B84
		protected virtual void ProcessResponseMessage(SoapEnvelope message)
		{
		}

		// Token: 0x040004DD RID: 1245
		internal const int DefaultCopyBufferSize = 4096;

		// Token: 0x040004DE RID: 1246
		private Pipeline forwardRequestPipeline;

		// Token: 0x040004DF RID: 1247
		private Pipeline requestPipeline;

		// Token: 0x020000B4 RID: 180
		private class RoutingContext
		{
			// Token: 0x060005AA RID: 1450 RVA: 0x00016B8E File Offset: 0x00015B8E
			internal RoutingContext(Uri actor, Pipeline readPipeline, Pipeline writePipeline, bool isRequest)
			{
				this._actor = actor;
				this._isRequest = isRequest;
				this._readPipeline = readPipeline;
				this._writePipeline = writePipeline;
			}

			// Token: 0x1700014A RID: 330
			// (get) Token: 0x060005AB RID: 1451 RVA: 0x00016BB3 File Offset: 0x00015BB3
			// (set) Token: 0x060005AC RID: 1452 RVA: 0x00016BBB File Offset: 0x00015BBB
			internal Pipeline WritePipeline
			{
				get
				{
					return this._writePipeline;
				}
				set
				{
					this._writePipeline = value;
				}
			}

			// Token: 0x060005AD RID: 1453 RVA: 0x00016BC4 File Offset: 0x00015BC4
			internal void Deserialize(Stream stream, string contentType)
			{
				this.Envelope = null;
				if (stream.CanSeek)
				{
					stream.Position = 0L;
				}
				string text = contentType;
				if (MtomHelper.IsXopContentType(contentType))
				{
					this.Envelope = new SoapEnvelope(SoapProtocolVersion.Default, null, true);
					text = this.Envelope.LoadFromXopPackage(contentType, stream);
					this._isMtom = true;
				}
				else
				{
					if (!SoapHelper.IsSoapContentType(contentType))
					{
						throw new WseSoapHeaderException(SR.GetString("WSE913", new object[] { contentType }), SoapException.ClientFaultCode);
					}
					this.Envelope = new SoapEnvelope();
					this.Envelope.Load(stream);
				}
				SoapContext context = this.Envelope.Context;
				context.SetContentType(text);
				context.SetIsInbound(true);
				context.IsRequest = this._isRequest;
			}

			// Token: 0x060005AE RID: 1454 RVA: 0x00016C80 File Offset: 0x00015C80
			internal void FilterInput()
			{
				this._readPipeline.Actor = this._actor;
				this._readPipeline.IsIntermediary = true;
				SoapServerMethod soapServerMethod = this._readPipeline.ProcessInputMessage(this.Envelope);
				if (soapServerMethod != null)
				{
					throw new InvalidOperationException(SR.GetString("WSE482"));
				}
			}

			// Token: 0x060005AF RID: 1455 RVA: 0x00016CD0 File Offset: 0x00015CD0
			private StateManager GetOrCreateSessionStateFromHttpContext()
			{
				StateManager stateManager = null;
				if (HttpContext.Current.Session != null)
				{
					stateManager = HttpContext.Current.Session["SoapHttpRouterPerSessionState"] as StateManager;
				}
				if (stateManager == null)
				{
					stateManager = new StateManager();
					if (HttpContext.Current.Session != null)
					{
						HttpContext.Current.Session["SoapHttpRouterPerSessionState"] = stateManager;
					}
				}
				return stateManager;
			}

			// Token: 0x060005B0 RID: 1456 RVA: 0x00016D30 File Offset: 0x00015D30
			internal void Serialize(Stream stream, object contentTypeContainer)
			{
				SoapContext context = this.Envelope.Context;
				context.SetIsInbound(false);
				context.SetProcessed(false);
				context.IsRequest = this._isRequest;
				context.Referrals.Clear();
				context.Security.Clear();
				this.Envelope.SetProcessed(false);
				this._writePipeline.IsIntermediary = true;
				this._writePipeline.ProcessOutputMessage(this.Envelope);
				if (this._isMtom)
				{
					this.SerializeMtom(contentTypeContainer, stream);
				}
				else
				{
					this.Envelope.Save(stream);
				}
				stream.Flush();
			}

			// Token: 0x060005B1 RID: 1457 RVA: 0x00016DC8 File Offset: 0x00015DC8
			private void SerializeMtom(object contentTypeContainer, Stream stream)
			{
				string text = MtomHelper.CreateBoundary();
				string contentIdForPart = MtomHelper.GetContentIdForPart(0);
				string contentType = this.Envelope.Context.ContentType;
				string text2 = MtomHelper.CreateMtomContentType(text, contentIdForPart, contentType);
				if (contentTypeContainer is WebRequest)
				{
					WebRequest webRequest = contentTypeContainer as WebRequest;
					webRequest.ContentType = text2;
				}
				else
				{
					if (!(contentTypeContainer is HttpResponse))
					{
						throw new InvalidOperationException();
					}
					HttpResponse httpResponse = contentTypeContainer as HttpResponse;
					httpResponse.ContentType = text2;
				}
				this.Envelope.SaveToXopPackage(stream, contentType, text, contentIdForPart);
			}

			// Token: 0x040004E0 RID: 1248
			private Uri _actor;

			// Token: 0x040004E1 RID: 1249
			private bool _isMtom;

			// Token: 0x040004E2 RID: 1250
			private bool _isRequest;

			// Token: 0x040004E3 RID: 1251
			private Pipeline _readPipeline;

			// Token: 0x040004E4 RID: 1252
			private Pipeline _writePipeline;

			// Token: 0x040004E5 RID: 1253
			internal SoapEnvelope Envelope;
		}

		// Token: 0x020000B5 RID: 181
		private class RoutingAsyncResult : AsyncResult
		{
			// Token: 0x060005B2 RID: 1458 RVA: 0x00016E48 File Offset: 0x00015E48
			public RoutingAsyncResult(SoapHttpRouter parent, HttpContext httpContext, AsyncCallback callback, object asyncState)
				: base(callback, asyncState)
			{
				this._httpContext = httpContext;
				this._parent = parent;
				bool flag = false;
				try
				{
					this._requestPipeline = parent.GetRequestPipeline();
					try
					{
						this._requestContext = new SoapHttpRouter.RoutingContext(this._httpContext.Request.Url, this._requestPipeline, this._forwardPipeline, true);
						this._requestContext.Deserialize(this._httpContext.Request.InputStream, this._httpContext.Request.ContentType);
					}
					catch
					{
						HttpContext.Current.Response.StatusCode = 400;
						HttpContext.Current.Response.Flush();
						base.Complete(true);
						return;
					}
					this.FilterRequest();
					this._forwardPipeline = parent.GetForwardRequestPipeline();
					this._requestContext.WritePipeline = this._forwardPipeline;
					WebRequest webRequest = this.ForwardRequest();
					IAsyncResult asyncResult = webRequest.BeginGetResponse(new AsyncCallback(this.OnGetForwardResponse), webRequest);
					if (asyncResult.CompletedSynchronously)
					{
						this.ReturnResponse(asyncResult);
					}
				}
				catch (AddressingFault addressingFault)
				{
					flag = true;
					this.SendRoutingFault(addressingFault);
				}
				catch (WebException ex)
				{
					flag = true;
					this.HandleWebException(ex);
				}
				catch (Exception ex2)
				{
					flag = true;
					this.HandleException(ex2);
				}
				finally
				{
					if (flag)
					{
						httpContext.Response.OutputStream.Flush();
						base.Complete(true);
					}
				}
			}

			// Token: 0x060005B3 RID: 1459 RVA: 0x00017040 File Offset: 0x00016040
			private void FilterRequest()
			{
				this._requestContext.FilterInput();
				this._receivingOperationState = this._requestContext.Envelope.Context.OperationState;
				this._receivingSessionState = this._requestContext.Envelope.Context.SessionState;
				this.ProcessHeaders(this._requestContext.Envelope);
			}

			// Token: 0x060005B4 RID: 1460 RVA: 0x000170A0 File Offset: 0x000160A0
			private WebRequest ForwardRequest()
			{
				this._nextReceiver = this._parent.ProcessRequestMessage(this._requestContext.Envelope);
				if (this._nextReceiver.Scheme != Uri.UriSchemeHttp && this._nextReceiver.Scheme != Uri.UriSchemeHttps)
				{
					throw new AddressingFault(AddressingFault.DestinationUnreachableMessage, AddressingFault.DestinationUnreachableCode);
				}
				if (this.IsThisActor(this._nextReceiver))
				{
					throw new AddressingFault(AddressingFault.DestinationUnreachableMessage, AddressingFault.DestinationUnreachableCode);
				}
				if (this._requestContext.Envelope.Context.Addressing.To != null && this._requestContext.Envelope.Context.Addressing.To.Value != this._nextReceiver)
				{
					this._requestContext.Envelope.Context.Addressing.Via = new Via(this._nextReceiver);
				}
				WebRequest webRequest = this.CreateForwardRequest(this._nextReceiver, this._httpContext);
				this.SendForwardRequest(webRequest, this._requestContext);
				return webRequest;
			}

			// Token: 0x060005B5 RID: 1461 RVA: 0x000171BC File Offset: 0x000161BC
			private HttpWebRequest CreateForwardRequest(Uri nextReceiver, HttpContext httpContext)
			{
				HttpWebRequest httpWebRequest = WebRequest.Create(nextReceiver) as HttpWebRequest;
				httpWebRequest.ContentType = httpContext.Request.ContentType;
				httpWebRequest.Method = httpContext.Request.HttpMethod;
				if (httpContext.Request.Headers["SOAPAction"] != null)
				{
					httpWebRequest.Headers.Add("SOAPAction", httpContext.Request.Headers["SOAPAction"]);
				}
				return httpWebRequest;
			}

			// Token: 0x060005B6 RID: 1462 RVA: 0x00017234 File Offset: 0x00016234
			private void SendForwardRequest(WebRequest request, SoapHttpRouter.RoutingContext routingContext)
			{
				Stream requestStream = request.GetRequestStream();
				try
				{
					routingContext.Serialize(requestStream, request);
					this._forwardingOperationState = routingContext.Envelope.Context.OperationState;
					this._forwardingSessionState = routingContext.Envelope.Context.SessionState;
					requestStream.Flush();
				}
				finally
				{
					requestStream.Close();
				}
			}

			// Token: 0x060005B7 RID: 1463 RVA: 0x0001729C File Offset: 0x0001629C
			private void HandleException(Exception ex)
			{
				SoapEnvelope soapEnvelope = null;
				if (this._requestContext != null)
				{
					soapEnvelope = this._requestContext.Envelope;
				}
				SoapEnvelope soapEnvelope2 = this.CreateResponseFault(ex, soapEnvelope);
				soapEnvelope2.Context.SetContentType(this._httpContext.Response.ContentType);
				if (this._requestPipeline != null)
				{
					soapEnvelope2 = this.FilterResponseFault(this._requestPipeline, soapEnvelope2, ex, soapEnvelope);
				}
				soapEnvelope2.Save(this._httpContext.Response.OutputStream);
			}

			// Token: 0x060005B8 RID: 1464 RVA: 0x00017314 File Offset: 0x00016314
			private SoapEnvelope CreateResponseFault(Exception ex, SoapEnvelope request)
			{
				SoapProtocolVersion soapProtocolVersion = ((request == null) ? SoapProtocolVersion.Soap11 : request.SoapVersion);
				SoapEnvelope soapEnvelope = new SoapEnvelope(ex, this._httpContext.Request.Url, soapProtocolVersion);
				this._httpContext.Response.StatusCode = 500;
				if (request != null)
				{
					this._httpContext.Response.ContentType = request.Context.ContentType;
				}
				else
				{
					this._httpContext.Response.ContentType = ContentType.Compose(soapEnvelope.CurrentSoap.ContentType, Encoding.UTF8);
				}
				soapEnvelope.SetEncoding(this._httpContext.Response.ContentType, false);
				if (request != null)
				{
					soapEnvelope.Context.Addressing.SetFaultResponseHeaders(request.Context.Addressing);
				}
				else
				{
					soapEnvelope.Context.Addressing.To = WSAddressing.AnonymousRole;
					soapEnvelope.Context.Addressing.Action = "http://schemas.xmlsoap.org/ws/2004/08/addressing/fault";
				}
				soapEnvelope.Context.IsRequest = false;
				return soapEnvelope;
			}

			// Token: 0x060005B9 RID: 1465 RVA: 0x00017418 File Offset: 0x00016418
			private SoapEnvelope FilterResponseFault(Pipeline pipeline, SoapEnvelope responseFault, Exception ex, SoapEnvelope request)
			{
				try
				{
					responseFault.Context.Addressing.GetXml(responseFault);
					pipeline.IsIntermediary = true;
					pipeline.ProcessOutputMessage(responseFault);
				}
				catch (Exception ex2)
				{
					EventLog.WriteFailedFaultProcessingEntry(pipeline, request.Context, ex, ex2);
					Exception ex3 = new ApplicationException(SR.GetString("WSE2128"));
					responseFault = this.CreateResponseFault(ex3, request);
				}
				return responseFault;
			}

			// Token: 0x060005BA RID: 1466 RVA: 0x00017488 File Offset: 0x00016488
			private void ReturnResponse(IAsyncResult result)
			{
				WebRequest webRequest = result.AsyncState as WebRequest;
				WebResponse webResponse = null;
				try
				{
					try
					{
						webResponse = webRequest.EndGetResponse(result);
					}
					catch (WebException ex)
					{
						if (ex.Response == null)
						{
							throw;
						}
						if (!this.IsSoapResponse(ex.Response))
						{
							this.TraceResponse(ex, this._forwardPipeline);
							throw;
						}
						webResponse = ex.Response;
						if (ex.Response is HttpWebResponse)
						{
							this._httpContext.Response.StatusCode = (int)((HttpWebResponse)ex.Response).StatusCode;
						}
						else
						{
							this._httpContext.Response.StatusCode = 500;
						}
					}
					if (this.IsOneWayResponse(webResponse))
					{
						this.SendOneWayResponse(webResponse);
					}
					else
					{
						this._responseContext = new SoapHttpRouter.RoutingContext(this._httpContext.Request.Url, this._forwardPipeline, this._requestPipeline, false);
						this._responseContext.Deserialize(webResponse.GetResponseStream(), webResponse.ContentType);
						this._responseContext.Envelope.Context.OperationState = this._forwardingOperationState;
						this._responseContext.Envelope.Context.SessionState = this._forwardingSessionState;
						this._responseContext.FilterInput();
						this._parent.ProcessResponseMessage(this._responseContext.Envelope);
						this._httpContext.Response.ContentType = webResponse.ContentType;
						this._responseContext.Envelope.Context.OperationState = this._receivingOperationState;
						this._responseContext.Envelope.Context.SessionState = this._receivingSessionState;
						this.SendResponse(this._responseContext, this._httpContext);
					}
				}
				catch (AddressingFault addressingFault)
				{
					this.SendRoutingFault(addressingFault);
				}
				catch (WebException ex2)
				{
					this.HandleWebException(ex2);
				}
				catch (Exception ex3)
				{
					this.HandleException(ex3);
				}
				finally
				{
					this._httpContext.Response.OutputStream.Flush();
					base.Complete(result.CompletedSynchronously);
				}
			}

			// Token: 0x060005BB RID: 1467 RVA: 0x000176F0 File Offset: 0x000166F0
			private void HandleWebException(WebException ex)
			{
				if (ex.Response != null)
				{
					if (ex.Response is HttpWebResponse)
					{
						this._httpContext.Response.StatusCode = (int)((HttpWebResponse)ex.Response).StatusCode;
					}
					else
					{
						this._httpContext.Response.StatusCode = 500;
					}
					this._httpContext.Response.ContentType = ex.Response.ContentType;
					StreamHelper.BinaryCopy(ex.Response.GetResponseStream(), this._httpContext.Response.OutputStream, 4096);
					return;
				}
				AddressingFault addressingFault;
				if (ex.Status == WebExceptionStatus.Timeout)
				{
					addressingFault = new AddressingFault(AddressingFault.DestinationUnreachableMessage, AddressingFault.DestinationUnreachableCode, ex);
				}
				else
				{
					EventLog.WriteLog(ex);
					addressingFault = new AddressingFault(AddressingFault.DestinationUnreachableMessage, AddressingFault.DestinationUnreachableCode, ex);
				}
				this.SendRoutingFault(addressingFault);
			}

			// Token: 0x060005BC RID: 1468 RVA: 0x000177C8 File Offset: 0x000167C8
			private void TraceResponse(WebException webException, Pipeline pipeline)
			{
			}

			// Token: 0x060005BD RID: 1469 RVA: 0x000177CC File Offset: 0x000167CC
			private bool IsOneWayResponse(WebResponse response)
			{
				HttpWebResponse httpWebResponse = response as HttpWebResponse;
				return httpWebResponse != null && (httpWebResponse.StatusCode == HttpStatusCode.Accepted && httpWebResponse.ContentLength == 0L);
			}

			// Token: 0x060005BE RID: 1470 RVA: 0x000177FF File Offset: 0x000167FF
			private bool IsSoapResponse(WebResponse response)
			{
				return SoapHelper.IsSoapContentType(response.ContentType) || ContentType.MatchesBase(response.ContentType, "application/framing");
			}

			// Token: 0x060005BF RID: 1471 RVA: 0x00017820 File Offset: 0x00016820
			private void OnGetForwardResponse(IAsyncResult result)
			{
				if (!result.CompletedSynchronously)
				{
					this.ReturnResponse(result);
				}
			}

			// Token: 0x060005C0 RID: 1472 RVA: 0x00017834 File Offset: 0x00016834
			private void SendResponse(SoapHttpRouter.RoutingContext routingContext, HttpContext httpContext)
			{
				Stream outputStream = httpContext.Response.OutputStream;
				routingContext.Serialize(outputStream, httpContext.Response);
				outputStream.Flush();
			}

			// Token: 0x060005C1 RID: 1473 RVA: 0x00017860 File Offset: 0x00016860
			private void SendOneWayResponse(WebResponse forwardResponse)
			{
				HttpResponse response = this._httpContext.Response;
				HttpWebResponse httpWebResponse = forwardResponse as HttpWebResponse;
				response.StatusCode = 202;
				response.ContentType = httpWebResponse.ContentType;
				response.ClearContent();
			}

			// Token: 0x060005C2 RID: 1474 RVA: 0x000178A0 File Offset: 0x000168A0
			private void SendRoutingFault(AddressingFault routingFault)
			{
				SoapEnvelope soapEnvelope = null;
				if (this._requestContext != null)
				{
					soapEnvelope = this._requestContext.Envelope;
				}
				SoapEnvelope soapEnvelope2 = this.CreateResponseFault(routingFault, soapEnvelope);
				if (this._requestPipeline != null)
				{
					soapEnvelope2 = this.FilterResponseFault(this._requestPipeline, soapEnvelope2, routingFault, soapEnvelope);
				}
				soapEnvelope2.Save(this._httpContext.Response.OutputStream);
			}

			// Token: 0x060005C3 RID: 1475 RVA: 0x000178FA File Offset: 0x000168FA
			private bool IsThisActor(Uri uri)
			{
				return !(uri == null) && uri.Equals(this._httpContext.Request.Url);
			}

			// Token: 0x060005C4 RID: 1476 RVA: 0x00017924 File Offset: 0x00016924
			private bool ProcessHeader(XmlElement header)
			{
				string actorAttribute = SoapHelper.GetActorAttribute(header);
				if (actorAttribute.Length != 0)
				{
					Uri uri = new Uri(actorAttribute);
					if (SoapHelper.IsActorNext(header, uri) || this.IsThisActor(uri))
					{
						bool mustUnderstand = SoapHelper.GetMustUnderstand(header);
						if (mustUnderstand)
						{
							throw new WseSoapHeaderException(SR.GetString("WSE011", new object[] { header.LocalName }), SoapException.MustUnderstandFaultCode);
						}
						if (!SoapHelper.GetRelay(header))
						{
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x060005C5 RID: 1477 RVA: 0x00017994 File Offset: 0x00016994
			private void ProcessHeaders(SoapEnvelope message)
			{
				if (message.Header != null)
				{
					ArrayList arrayList = new ArrayList();
					foreach (object obj in message.Header.ChildNodes)
					{
						XmlNode xmlNode = (XmlNode)obj;
						if (xmlNode is XmlElement)
						{
							XmlElement xmlElement = xmlNode as XmlElement;
							string namespaceURI = xmlElement.NamespaceURI;
							if (this.ProcessHeader(xmlElement))
							{
								arrayList.Add(xmlElement);
							}
						}
					}
					foreach (object obj2 in arrayList)
					{
						XmlElement xmlElement2 = (XmlElement)obj2;
						message.Header.RemoveChild(xmlElement2);
					}
				}
			}

			// Token: 0x040004E6 RID: 1254
			private HttpContext _httpContext;

			// Token: 0x040004E7 RID: 1255
			private Pipeline _requestPipeline;

			// Token: 0x040004E8 RID: 1256
			private Pipeline _forwardPipeline;

			// Token: 0x040004E9 RID: 1257
			private SoapHttpRouter _parent;

			// Token: 0x040004EA RID: 1258
			private Uri _nextReceiver;

			// Token: 0x040004EB RID: 1259
			private SoapHttpRouter.RoutingContext _requestContext;

			// Token: 0x040004EC RID: 1260
			private SoapHttpRouter.RoutingContext _responseContext;

			// Token: 0x040004ED RID: 1261
			private StateManager _receivingOperationState = new StateManager();

			// Token: 0x040004EE RID: 1262
			private StateManager _forwardingOperationState = new StateManager();

			// Token: 0x040004EF RID: 1263
			private StateManager _receivingSessionState = new StateManager();

			// Token: 0x040004F0 RID: 1264
			private StateManager _forwardingSessionState = new StateManager();
		}
	}
}
