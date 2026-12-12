using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web.Services.Diagnostics;

namespace System.Web.Services.Protocols
{
	/// <summary>Represents the data in a SOAP request or SOAP response at a specific <see cref="T:System.Web.Services.Protocols.SoapMessageStage" />.</summary>
	// Token: 0x0200010D RID: 269
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public abstract class SoapMessage
	{
		// Token: 0x06000935 RID: 2357 RVA: 0x000404FC File Offset: 0x0003E6FC
		internal SoapMessage()
		{
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x0004050F File Offset: 0x0003E70F
		internal void SetParameterValues(object[] parameterValues)
		{
			this.parameterValues = parameterValues;
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x00040518 File Offset: 0x0003E718
		internal object[] GetParameterValues()
		{
			return this.parameterValues;
		}

		/// <summary>Gets a value indicating the <see cref="P:System.Web.Services.Protocols.SoapDocumentMethodAttribute.OneWay" /> property of either the <see cref="T:System.Web.Services.Protocols.SoapDocumentMethodAttribute" /> or the <see cref="T:System.Web.Services.Protocols.SoapRpcMethodAttribute" /> attribute applied to the XML Web service method.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="P:System.Web.Services.Protocols.SoapDocumentMethodAttribute.OneWay" /> property of the <see cref="T:System.Web.Services.Protocols.SoapDocumentMethodAttribute" /> or <see cref="T:System.Web.Services.Protocols.SoapRpcMethodAttribute" /> applied to the XML Web service method is <see langword="true" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000938 RID: 2360
		public abstract bool OneWay { get; }

		/// <summary>Gets the parameter passed into the XML Web service method at the specified index.</summary>
		/// <param name="index">The zero-based index of the parameter in the array of parameters. </param>
		/// <returns>An <see cref="T:System.Object" /> representing the parameter at the specified index.</returns>
		/// <exception cref="T:System.IndexOutOfRangeException">The <paramref name="index" /> parameter is less than 0 or greater than the length of the parameters array. </exception>
		/// <exception cref="T:System.InvalidOperationException">Accessing this property when in parameters are not available. For details see the Remarks section. </exception>
		// Token: 0x06000939 RID: 2361 RVA: 0x00040520 File Offset: 0x0003E720
		public object GetInParameterValue(int index)
		{
			this.EnsureInStage();
			this.EnsureNoException();
			if (index < 0 || index >= this.parameterValues.Length)
			{
				throw new IndexOutOfRangeException(Res.GetString("indexMustBeBetweenAnd0Inclusive", new object[] { this.parameterValues.Length }));
			}
			return this.parameterValues[index];
		}

		/// <summary>Gets the out parameter passed into the XML Web service method at the specified index.</summary>
		/// <param name="index">The zero-based index of the parameter in the array of parameters. </param>
		/// <returns>An <see cref="T:System.Object" /> representing the parameter at the specified index.</returns>
		/// <exception cref="T:System.IndexOutOfRangeException">The <paramref name="index" /> parameter is greater than the length of the parameters array. </exception>
		/// <exception cref="T:System.InvalidOperationException">Accessing this property when out parameters are not available. For details see the Remarks section. </exception>
		// Token: 0x0600093A RID: 2362 RVA: 0x00040578 File Offset: 0x0003E778
		public object GetOutParameterValue(int index)
		{
			this.EnsureOutStage();
			this.EnsureNoException();
			if (!this.MethodInfo.IsVoid)
			{
				if (index == 2147483647)
				{
					throw new IndexOutOfRangeException(Res.GetString("indexMustBeBetweenAnd0Inclusive", new object[] { this.parameterValues.Length }));
				}
				index++;
			}
			if (index < 0 || index >= this.parameterValues.Length)
			{
				throw new IndexOutOfRangeException(Res.GetString("indexMustBeBetweenAnd0Inclusive", new object[] { this.parameterValues.Length }));
			}
			return this.parameterValues[index];
		}

		/// <summary>Gets the return value of an XML Web service method.</summary>
		/// <returns>An <see cref="T:System.Object" /> representing the return value of the XML Web service method.</returns>
		/// <exception cref="T:System.InvalidOperationException">The XML Web service method does not have a return value.OR The return value is not available. For details see the Remarks section </exception>
		// Token: 0x0600093B RID: 2363 RVA: 0x0004060E File Offset: 0x0003E80E
		public object GetReturnValue()
		{
			this.EnsureOutStage();
			this.EnsureNoException();
			if (this.MethodInfo.IsVoid)
			{
				throw new InvalidOperationException(Res.GetString("WebNoReturnValue"));
			}
			return this.parameterValues[0];
		}

		/// <summary>When overridden in a derived class, asserts that the current <see cref="T:System.Web.Services.Protocols.SoapMessageStage" /> stage is a stage where out parameters are available.</summary>
		/// <exception cref="T:System.InvalidOperationException">Out parameters are not available. </exception>
		// Token: 0x0600093C RID: 2364
		protected abstract void EnsureOutStage();

		/// <summary>When overridden in a derived class, asserts that the current <see cref="T:System.Web.Services.Protocols.SoapMessageStage" /> is a stage where in parameters are available.</summary>
		/// <exception cref="T:System.InvalidOperationException">In parameters are not available. </exception>
		// Token: 0x0600093D RID: 2365
		protected abstract void EnsureInStage();

		// Token: 0x0600093E RID: 2366 RVA: 0x00040641 File Offset: 0x0003E841
		private void EnsureNoException()
		{
			if (this.exception != null)
			{
				throw new InvalidOperationException(Res.GetString("WebCannotAccessValue"), this.exception);
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Services.Protocols.SoapException" /> from the call to the XML Web service method.</summary>
		/// <returns>The <see cref="T:System.Web.Services.Protocols.SoapException" /> that occurred in the call to the XML Web service method. <see langword="null" /> if no <see cref="T:System.Web.Services.Protocols.SoapException" /> has occurred during the call to the Web Sevice method.</returns>
		// Token: 0x17000272 RID: 626
		// (get) Token: 0x0600093F RID: 2367 RVA: 0x00040661 File Offset: 0x0003E861
		// (set) Token: 0x06000940 RID: 2368 RVA: 0x00040669 File Offset: 0x0003E869
		public SoapException Exception
		{
			get
			{
				return this.exception;
			}
			set
			{
				this.exception = value;
			}
		}

		/// <summary>When overridden in a derived class, gets a representation of the method prototype for the XML Web service method for which the SOAP request is intended.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" /> representing the XML Web service method for which the SOAP request is intended.</returns>
		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000941 RID: 2369
		public abstract LogicalMethodInfo MethodInfo { get; }

		/// <summary>Ensures that the <see cref="T:System.Web.Services.Protocols.SoapMessageStage" /> of the call to the XML Web service method is the stage or stages passed in. If the current processing stage is not one of the stages passed in, an exception is thrown.</summary>
		/// <param name="stage">The <see cref="T:System.Web.Services.Protocols.SoapMessageStage" /> asserted. </param>
		/// <exception cref="T:System.InvalidOperationException">The current <see cref="T:System.Web.Services.Protocols.SoapMessageStage" /> is not the asserted stage or stages. </exception>
		// Token: 0x06000942 RID: 2370 RVA: 0x00040672 File Offset: 0x0003E872
		protected void EnsureStage(SoapMessageStage stage)
		{
			if ((this.stage & stage) == (SoapMessageStage)0)
			{
				throw new InvalidOperationException(Res.GetString("WebCannotAccessValueStage", new object[] { this.stage.ToString() }));
			}
		}

		/// <summary>A collection of the SOAP headers applied to the current SOAP request or SOAP response.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Protocols.SoapHeaderCollection" /> of the SOAP headers applied to the current SOAP request or SOAP response. <see langword="null" />, if there are no SOAP headers.</returns>
		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000943 RID: 2371 RVA: 0x000406A8 File Offset: 0x0003E8A8
		public SoapHeaderCollection Headers
		{
			get
			{
				return this.headers;
			}
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x000406B0 File Offset: 0x0003E8B0
		internal void SetStream(Stream stream)
		{
			if (this.extensionStream != null)
			{
				this.extensionStream.SetInnerStream(stream);
				this.extensionStream.SetStreamReady();
				this.extensionStream = null;
				return;
			}
			this.stream = stream;
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x000406E0 File Offset: 0x0003E8E0
		internal void SetExtensionStream(SoapExtensionStream extensionStream)
		{
			this.extensionStream = extensionStream;
			this.stream = extensionStream;
		}

		/// <summary>Gets the data representing the SOAP request or SOAP response in the form of a <see cref="T:System.IO.Stream" />.</summary>
		/// <returns>A read-only instance of the <see cref="T:System.IO.Stream" /> class.</returns>
		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000946 RID: 2374 RVA: 0x000406F0 File Offset: 0x0003E8F0
		public Stream Stream
		{
			get
			{
				return this.stream;
			}
		}

		/// <summary>Gets or sets the HTTP <see langword="Content-Type" /> of the SOAP request or SOAP response.</summary>
		/// <returns>The HTTP <see langword="Content-Type" /> of the SOAP request or SOAP response. The default is "text/xml".</returns>
		/// <exception cref="T:System.InvalidOperationException">
		///         <see cref="P:System.Web.Services.Protocols.SoapMessage.ContentType" /> is accessed <see cref="F:System.Web.Services.Protocols.SoapMessageStage.AfterSerialize" /> or <see cref="F:System.Web.Services.Protocols.SoapMessageStage.AfterDeserialize" /> stages. </exception>
		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000947 RID: 2375 RVA: 0x000406F8 File Offset: 0x0003E8F8
		// (set) Token: 0x06000948 RID: 2376 RVA: 0x00040707 File Offset: 0x0003E907
		public string ContentType
		{
			get
			{
				this.EnsureStage((SoapMessageStage)5);
				return this.contentType;
			}
			set
			{
				this.EnsureStage((SoapMessageStage)5);
				this.contentType = value;
			}
		}

		/// <summary>Gets or sets the contents of the <see langword="Content-Encoding" /> HTTP header.</summary>
		/// <returns>The contents of the <see langword="Content-Encoding" /> HTTP header.</returns>
		/// <exception cref="T:System.InvalidOperationException">The current <see cref="T:System.Web.Services.Protocols.SoapMessageStage" /> is <see cref="F:System.Web.Services.Protocols.SoapMessageStage.AfterSerialize" /> or <see cref="F:System.Web.Services.Protocols.SoapMessageStage.AfterDeserialize" /> stages. </exception>
		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000949 RID: 2377 RVA: 0x00040717 File Offset: 0x0003E917
		// (set) Token: 0x0600094A RID: 2378 RVA: 0x00040726 File Offset: 0x0003E926
		public string ContentEncoding
		{
			get
			{
				this.EnsureStage((SoapMessageStage)5);
				return this.contentEncoding;
			}
			set
			{
				this.EnsureStage((SoapMessageStage)5);
				this.contentEncoding = value;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Services.Protocols.SoapMessageStage" /> of the <see cref="T:System.Web.Services.Protocols.SoapMessage" />.</summary>
		/// <returns>The <see cref="T:System.Web.Services.Protocols.SoapMessageStage" /> of the <see cref="T:System.Web.Services.Protocols.SoapMessage" />.</returns>
		// Token: 0x17000278 RID: 632
		// (get) Token: 0x0600094B RID: 2379 RVA: 0x00040736 File Offset: 0x0003E936
		public SoapMessageStage Stage
		{
			get
			{
				return this.stage;
			}
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x0004073E File Offset: 0x0003E93E
		internal void SetStage(SoapMessageStage stage)
		{
			this.stage = stage;
		}

		/// <summary>When overridden in a derived class, gets the base URL of the XML Web service.</summary>
		/// <returns>The base URL of the XML Web service.</returns>
		// Token: 0x17000279 RID: 633
		// (get) Token: 0x0600094D RID: 2381
		public abstract string Url { get; }

		/// <summary>When overridden in a derived class, gets the SOAPAction HTTP request header field for the SOAP request or SOAP response.</summary>
		/// <returns>The SOAPAction HTTP request header field for the SOAP request or SOAP response.</returns>
		// Token: 0x1700027A RID: 634
		// (get) Token: 0x0600094E RID: 2382
		public abstract string Action { get; }

		/// <summary>Gets the version of the SOAP protocol used to communicate with the XML Web service.</summary>
		/// <returns>One of the <see cref="T:System.Web.Services.Protocols.SoapProtocolVersion" /> values. The default is <see cref="F:System.Web.Services.Protocols.SoapProtocolVersion.Default" />.</returns>
		// Token: 0x1700027B RID: 635
		// (get) Token: 0x0600094F RID: 2383 RVA: 0x00007222 File Offset: 0x00005422
		[ComVisible(false)]
		[DefaultValue(SoapProtocolVersion.Default)]
		public virtual SoapProtocolVersion SoapVersion
		{
			get
			{
				return SoapProtocolVersion.Default;
			}
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x00040748 File Offset: 0x0003E948
		internal static SoapExtension[] InitializeExtensions(SoapReflectedExtension[] reflectedExtensions, object[] extensionInitializers)
		{
			if (reflectedExtensions == null)
			{
				return null;
			}
			SoapExtension[] array = new SoapExtension[reflectedExtensions.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = reflectedExtensions[i].CreateInstance(extensionInitializers[i]);
			}
			return array;
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x00040780 File Offset: 0x0003E980
		internal void InitExtensionStreamChain(SoapExtension[] extensions)
		{
			if (extensions == null)
			{
				return;
			}
			for (int i = 0; i < extensions.Length; i++)
			{
				this.stream = extensions[i].ChainStream(this.stream);
			}
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x000407B4 File Offset: 0x0003E9B4
		internal void RunExtensions(SoapExtension[] extensions, bool throwOnException)
		{
			if (extensions == null)
			{
				return;
			}
			TraceMethod traceMethod = (Tracing.On ? new TraceMethod(this, "RunExtensions", new object[] { extensions, throwOnException }) : null);
			if ((this.stage & (SoapMessageStage)12) != (SoapMessageStage)0)
			{
				for (int i = 0; i < extensions.Length; i++)
				{
					if (Tracing.On)
					{
						Tracing.Enter("SoapExtension", traceMethod, new TraceMethod(extensions[i], "ProcessMessage", new object[] { this.stage }));
					}
					extensions[i].ProcessMessage(this);
					if (Tracing.On)
					{
						Tracing.Exit("SoapExtension", traceMethod);
					}
					if (this.Exception != null)
					{
						if (throwOnException)
						{
							throw this.Exception;
						}
						if (Tracing.On)
						{
							Tracing.ExceptionIgnore(TraceEventType.Warning, traceMethod, this.Exception);
						}
					}
				}
				return;
			}
			for (int j = extensions.Length - 1; j >= 0; j--)
			{
				if (Tracing.On)
				{
					Tracing.Enter("SoapExtension", traceMethod, new TraceMethod(extensions[j], "ProcessMessage", new object[] { this.stage }));
				}
				extensions[j].ProcessMessage(this);
				if (Tracing.On)
				{
					Tracing.Exit("SoapExtension", traceMethod);
				}
				if (this.Exception != null)
				{
					if (throwOnException)
					{
						throw this.Exception;
					}
					if (Tracing.On)
					{
						Tracing.ExceptionIgnore(TraceEventType.Warning, traceMethod, this.Exception);
					}
				}
			}
		}

		// Token: 0x04000598 RID: 1432
		private SoapMessageStage stage;

		// Token: 0x04000599 RID: 1433
		private SoapHeaderCollection headers = new SoapHeaderCollection();

		// Token: 0x0400059A RID: 1434
		private Stream stream;

		// Token: 0x0400059B RID: 1435
		private SoapExtensionStream extensionStream;

		// Token: 0x0400059C RID: 1436
		private string contentType;

		// Token: 0x0400059D RID: 1437
		private string contentEncoding;

		// Token: 0x0400059E RID: 1438
		private object[] parameterValues;

		// Token: 0x0400059F RID: 1439
		private SoapException exception;
	}
}
