using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Xml;
using NLog.Common;
using NLog.Internal;

namespace NLog.Targets
{
	/// <summary>
	/// Calls the specified web service on each log message.
	/// </summary>
	/// <seealso href="https://github.com/nlog/nlog/wiki/WebService-target">Documentation on NLog Wiki</seealso>
	/// <remarks>
	/// The web service must implement a method that accepts a number of string parameters.
	/// </remarks>
	/// <example>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/WebService/NLog.config" />
	/// <p>
	/// This assumes just one target and a single rule. More configuration
	/// options are described <a href="config.html">here</a>.
	/// </p>
	/// <p>
	/// To set up the log target programmatically use code like this:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/WebService/Simple/Example.cs" />
	/// <p>The example web service that works with this example is shown below</p>
	/// <code lang="C#" source="examples/targets/Configuration API/WebService/Simple/WebService1/Service1.asmx.cs" />
	/// </example>
	// Token: 0x02000171 RID: 369
	[Target("WebService")]
	public sealed class WebServiceTarget : MethodCallTargetBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.WebServiceTarget" /> class.
		/// </summary>
		// Token: 0x06000DDE RID: 3550 RVA: 0x00021762 File Offset: 0x0001F962
		public WebServiceTarget()
		{
			this.Protocol = WebServiceProtocol.Soap11;
			this.Encoding = new UTF8Encoding(false);
			this.IncludeBOM = new bool?(false);
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.WebServiceTarget" /> class.
		/// </summary>
		/// <param name="name">Name of the target</param>
		// Token: 0x06000DDF RID: 3551 RVA: 0x00021789 File Offset: 0x0001F989
		public WebServiceTarget(string name)
			: this()
		{
			base.Name = name;
		}

		/// <summary>
		/// Gets or sets the web service URL.
		/// </summary>
		/// <docgen category="Web Service Options" order="10" />
		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000DE0 RID: 3552 RVA: 0x00021798 File Offset: 0x0001F998
		// (set) Token: 0x06000DE1 RID: 3553 RVA: 0x000217A0 File Offset: 0x0001F9A0
		public Uri Url { get; set; }

		/// <summary>
		/// Gets or sets the Web service method name. Only used with Soap.
		/// </summary>
		/// <docgen category="Web Service Options" order="10" />
		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000DE2 RID: 3554 RVA: 0x000217A9 File Offset: 0x0001F9A9
		// (set) Token: 0x06000DE3 RID: 3555 RVA: 0x000217B1 File Offset: 0x0001F9B1
		public string MethodName { get; set; }

		/// <summary>
		/// Gets or sets the Web service namespace. Only used with Soap.
		/// </summary>
		/// <docgen category="Web Service Options" order="10" />
		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000DE4 RID: 3556 RVA: 0x000217BA File Offset: 0x0001F9BA
		// (set) Token: 0x06000DE5 RID: 3557 RVA: 0x000217C2 File Offset: 0x0001F9C2
		public string Namespace { get; set; }

		/// <summary>
		/// Gets or sets the protocol to be used when calling web service.
		/// </summary>
		/// <docgen category="Web Service Options" order="10" />
		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000DE6 RID: 3558 RVA: 0x000217CB File Offset: 0x0001F9CB
		// (set) Token: 0x06000DE7 RID: 3559 RVA: 0x000217D3 File Offset: 0x0001F9D3
		[DefaultValue("Soap11")]
		public WebServiceProtocol Protocol { get; set; }

		/// <summary>
		/// Should we include the BOM (Byte-order-mark) for UTF? Influences the <see cref="P:NLog.Targets.WebServiceTarget.Encoding" /> property.
		///
		/// This will only work for UTF-8.
		/// </summary>
		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000DE8 RID: 3560 RVA: 0x000217DC File Offset: 0x0001F9DC
		// (set) Token: 0x06000DE9 RID: 3561 RVA: 0x000217E4 File Offset: 0x0001F9E4
		public bool? IncludeBOM { get; set; }

		/// <summary>
		/// Gets or sets the encoding.
		/// </summary>
		/// <docgen category="Web Service Options" order="10" />
		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000DEA RID: 3562 RVA: 0x000217ED File Offset: 0x0001F9ED
		// (set) Token: 0x06000DEB RID: 3563 RVA: 0x000217F5 File Offset: 0x0001F9F5
		public Encoding Encoding { get; set; }

		/// <summary>
		/// Calls the target method. Must be implemented in concrete classes.
		/// </summary>
		/// <param name="parameters">Method call parameters.</param>
		// Token: 0x06000DEC RID: 3564 RVA: 0x000217FE File Offset: 0x0001F9FE
		protected override void DoInvoke(object[] parameters)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Invokes the web service method.
		/// </summary>
		/// <param name="parameters">Parameters to be passed.</param>
		/// <param name="continuation">The continuation.</param>
		// Token: 0x06000DED RID: 3565 RVA: 0x0002181C File Offset: 0x0001FA1C
		protected override void DoInvoke(object[] parameters, AsyncContinuation continuation)
		{
			HttpWebRequest request = (HttpWebRequest)WebRequest.Create(this.BuildWebServiceUrl(parameters));
			Func<AsyncCallback, IAsyncResult> func = (AsyncCallback r) => request.BeginGetRequestStream(r, null);
			Func<IAsyncResult, Stream> func2 = new Func<IAsyncResult, Stream>(request.EndGetRequestStream);
			this.DoInvoke(parameters, continuation, request, func, func2);
		}

		// Token: 0x06000DEE RID: 3566 RVA: 0x000219CC File Offset: 0x0001FBCC
		internal void DoInvoke(object[] parameters, AsyncContinuation continuation, HttpWebRequest request, Func<AsyncCallback, IAsyncResult> beginFunc, Func<IAsyncResult, Stream> getStreamFunc)
		{
			Stream postPayload = null;
			switch (this.Protocol)
			{
			case WebServiceProtocol.Soap11:
				postPayload = this.PrepareSoap11Request(request, parameters);
				break;
			case WebServiceProtocol.Soap12:
				postPayload = this.PrepareSoap12Request(request, parameters);
				break;
			case WebServiceProtocol.HttpPost:
				postPayload = this.PreparePostRequest(request, parameters);
				break;
			case WebServiceProtocol.HttpGet:
				this.PrepareGetRequest(request);
				break;
			}
			AsyncContinuation sendContinuation = delegate(Exception ex)
			{
				if (ex != null)
				{
					continuation(ex);
					return;
				}
				request.BeginGetResponse(delegate(IAsyncResult r)
				{
					try
					{
						using (request.EndGetResponse(r))
						{
						}
						continuation(null);
					}
					catch (Exception ex)
					{
						InternalLogger.Error(ex, "Error when sending to Webservice.");
						if (ex.MustBeRethrown())
						{
							throw;
						}
						continuation(ex);
					}
				}, null);
			};
			if (postPayload != null && postPayload.Length > 0L)
			{
				postPayload.Position = 0L;
				beginFunc(delegate(IAsyncResult result)
				{
					try
					{
						using (Stream stream = getStreamFunc(result))
						{
							WebServiceTarget.WriteStreamAndFixPreamble(postPayload, stream, this.IncludeBOM, this.Encoding);
							postPayload.Dispose();
						}
						sendContinuation(null);
					}
					catch (Exception ex2)
					{
						postPayload.Dispose();
						InternalLogger.Error(ex2, "Error when sending to Webservice.");
						if (ex2.MustBeRethrown())
						{
							throw;
						}
						continuation(ex2);
					}
				});
				return;
			}
			sendContinuation(null);
		}

		/// <summary>
		/// Builds the URL to use when calling the web service for a message, depending on the WebServiceProtocol.
		/// </summary>
		/// <param name="parameterValues"></param>
		/// <returns></returns>
		// Token: 0x06000DEF RID: 3567 RVA: 0x00021ACC File Offset: 0x0001FCCC
		private Uri BuildWebServiceUrl(object[] parameterValues)
		{
			if (this.Protocol != WebServiceProtocol.HttpGet)
			{
				return this.Url;
			}
			StringBuilder stringBuilder = new StringBuilder();
			string text = string.Empty;
			for (int i = 0; i < base.Parameters.Count; i++)
			{
				stringBuilder.Append(text);
				stringBuilder.Append(base.Parameters[i].Name);
				stringBuilder.Append("=");
				stringBuilder.Append(UrlHelper.UrlEncode(Convert.ToString(parameterValues[i], CultureInfo.InvariantCulture), false));
				text = "&";
			}
			UriBuilder uriBuilder = new UriBuilder(this.Url);
			if (uriBuilder.Query != null && uriBuilder.Query.Length > 1)
			{
				uriBuilder.Query = uriBuilder.Query.Substring(1) + "&" + stringBuilder.ToString();
			}
			else
			{
				uriBuilder.Query = stringBuilder.ToString();
			}
			return uriBuilder.Uri;
		}

		// Token: 0x06000DF0 RID: 3568 RVA: 0x00021BB0 File Offset: 0x0001FDB0
		private MemoryStream PrepareSoap11Request(HttpWebRequest request, object[] parameterValues)
		{
			string text;
			if (this.Namespace.EndsWith("/", StringComparison.Ordinal))
			{
				text = this.Namespace + this.MethodName;
			}
			else
			{
				text = this.Namespace + "/" + this.MethodName;
			}
			request.Headers["SOAPAction"] = text;
			return this.PrepareSoapRequestPost(request, parameterValues, "http://schemas.xmlsoap.org/soap/envelope/", "soap");
		}

		// Token: 0x06000DF1 RID: 3569 RVA: 0x00021C1E File Offset: 0x0001FE1E
		private MemoryStream PrepareSoap12Request(HttpWebRequest request, object[] parameterValues)
		{
			return this.PrepareSoapRequestPost(request, parameterValues, "http://www.w3.org/2003/05/soap-envelope", "soap12");
		}

		/// <summary>
		/// Helper for creating soap POST-XML request
		/// </summary>
		/// <param name="request"></param>
		/// <param name="parameterValues"></param>
		/// <param name="soapEnvelopeNamespace"></param>
		/// <param name="soapname"></param>
		/// <returns></returns>
		// Token: 0x06000DF2 RID: 3570 RVA: 0x00021C34 File Offset: 0x0001FE34
		private MemoryStream PrepareSoapRequestPost(WebRequest request, object[] parameterValues, string soapEnvelopeNamespace, string soapname)
		{
			request.Method = "POST";
			request.ContentType = "text/xml; charset=" + this.Encoding.WebName;
			MemoryStream memoryStream = new MemoryStream();
			XmlWriter xmlWriter = XmlWriter.Create(memoryStream, new XmlWriterSettings
			{
				Encoding = this.Encoding
			});
			xmlWriter.WriteStartElement(soapname, "Envelope", soapEnvelopeNamespace);
			xmlWriter.WriteStartElement("Body", soapEnvelopeNamespace);
			xmlWriter.WriteStartElement(this.MethodName, this.Namespace);
			int num = 0;
			foreach (MethodCallParameter methodCallParameter in base.Parameters)
			{
				xmlWriter.WriteElementString(methodCallParameter.Name, Convert.ToString(parameterValues[num], CultureInfo.InvariantCulture));
				num++;
			}
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.Flush();
			return memoryStream;
		}

		// Token: 0x06000DF3 RID: 3571 RVA: 0x00021D2C File Offset: 0x0001FF2C
		private MemoryStream PreparePostRequest(HttpWebRequest request, object[] parameterValues)
		{
			request.Method = "POST";
			return this.PrepareHttpRequest(request, parameterValues);
		}

		// Token: 0x06000DF4 RID: 3572 RVA: 0x00021D41 File Offset: 0x0001FF41
		private void PrepareGetRequest(HttpWebRequest request)
		{
			request.Method = "GET";
		}

		// Token: 0x06000DF5 RID: 3573 RVA: 0x00021D50 File Offset: 0x0001FF50
		private MemoryStream PrepareHttpRequest(HttpWebRequest request, object[] parameterValues)
		{
			request.ContentType = "application/x-www-form-urlencoded; charset=" + this.Encoding.WebName;
			MemoryStream memoryStream = new MemoryStream();
			string text = string.Empty;
			StreamWriter streamWriter = new StreamWriter(memoryStream, this.Encoding);
			streamWriter.Write(string.Empty);
			int num = 0;
			foreach (MethodCallParameter methodCallParameter in base.Parameters)
			{
				streamWriter.Write(text);
				streamWriter.Write(methodCallParameter.Name);
				streamWriter.Write("=");
				streamWriter.Write(UrlHelper.UrlEncode(Convert.ToString(parameterValues[num], CultureInfo.InvariantCulture), true));
				text = "&";
				num++;
			}
			streamWriter.Flush();
			return memoryStream;
		}

		/// <summary>
		/// Write from input to output. Fix the UTF-8 bom
		/// </summary>
		/// <param name="input"></param>
		/// <param name="output"></param>
		/// <param name="writeUtf8BOM"></param>
		/// <param name="encoding"></param>
		// Token: 0x06000DF6 RID: 3574 RVA: 0x00021E28 File Offset: 0x00020028
		private static void WriteStreamAndFixPreamble(Stream input, Stream output, bool? writeUtf8BOM, Encoding encoding)
		{
			bool flag = writeUtf8BOM == null || !(encoding is UTF8Encoding);
			if (!flag)
			{
				bool flag2 = encoding.GetPreamble().Length == 3;
				flag = (writeUtf8BOM.Value && flag2) || (!writeUtf8BOM.Value && !flag2);
			}
			int num = (flag ? 0 : 3);
			input.CopyWithOffset(output, num);
		}

		// Token: 0x040003D2 RID: 978
		private const string SoapEnvelopeNamespace = "http://schemas.xmlsoap.org/soap/envelope/";

		// Token: 0x040003D3 RID: 979
		private const string Soap12EnvelopeNamespace = "http://www.w3.org/2003/05/soap-envelope";
	}
}
