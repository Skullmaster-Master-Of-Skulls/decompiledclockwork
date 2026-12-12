using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web.Services.Configuration;
using System.Xml;

namespace System.Web.Services.Protocols
{
	/// <summary>Represents the exception that is thrown when an XML Web service method is called over SOAP and an exception occurs.</summary>
	// Token: 0x02000100 RID: 256
	[Serializable]
	public class SoapException : SystemException
	{
		/// <summary>Returns a value that indicates whether the SOAP fault code is equivalent to the <see langword="Server" /> SOAP fault code regardless of the version of the SOAP protocol used.</summary>
		/// <param name="code">An <see cref="T:System.Xml.XmlQualifiedName" /> that contains a SOAP fault code. </param>
		/// <returns>
		///     <see langword="true" /> if <paramref name="code" /> is equivalent to the <see langword="Server" /> SOAP fault code; otherwise, <see langword="false" />.</returns>
		// Token: 0x060008B1 RID: 2225 RVA: 0x0003F093 File Offset: 0x0003D293
		public static bool IsServerFaultCode(XmlQualifiedName code)
		{
			return code == SoapException.ServerFaultCode || code == Soap12FaultCodes.ReceiverFaultCode;
		}

		/// <summary>Returns a value that indicates whether the SOAP fault code is equivalent to the <see langword="Client" /> SOAP fault code regardless of the version of the SOAP protocol used.</summary>
		/// <param name="code">An <see cref="T:System.Xml.XmlQualifiedName" /> that contains a SOAP fault code. </param>
		/// <returns>
		///     <see langword="true" /> if <paramref name="code" /> is equivalent to the <see langword="Client" /> SOAP fault code; otherwise, <see langword="false" />.</returns>
		// Token: 0x060008B2 RID: 2226 RVA: 0x0003F0AF File Offset: 0x0003D2AF
		public static bool IsClientFaultCode(XmlQualifiedName code)
		{
			return code == SoapException.ClientFaultCode || code == Soap12FaultCodes.SenderFaultCode;
		}

		/// <summary>Returns a value that indicates whether the SOAP fault code is equivalent to the <see langword="VersionMismatch" /> SOAP fault code regardless of the version of the SOAP protocol used.</summary>
		/// <param name="code">An <see cref="T:System.Xml.XmlQualifiedName" /> that contains a SOAP fault code. </param>
		/// <returns>
		///     <see langword="true" /> if <paramref name="code" /> is equivalent to the <see langword="VersionMismatch" /> SOAP fault code; otherwise, <see langword="false" />.</returns>
		// Token: 0x060008B3 RID: 2227 RVA: 0x0003F0CB File Offset: 0x0003D2CB
		public static bool IsVersionMismatchFaultCode(XmlQualifiedName code)
		{
			return code == SoapException.VersionMismatchFaultCode || code == Soap12FaultCodes.VersionMismatchFaultCode;
		}

		/// <summary>Returns a value that indicates whether the SOAP fault code is equivalent to <see langword="MustUnderstand" /> regardless of the version of the SOAP protocol used.</summary>
		/// <param name="code">An <see cref="T:System.Xml.XmlQualifiedName" /> that contains a SOAP fault code. </param>
		/// <returns>
		///     <see langword="true" /> if <paramref name="code" /> is equivalent to the <see langword="MustUnderstand" /> SOAP fault code; otherwise, <see langword="false" />.</returns>
		// Token: 0x060008B4 RID: 2228 RVA: 0x0003F0E7 File Offset: 0x0003D2E7
		public static bool IsMustUnderstandFaultCode(XmlQualifiedName code)
		{
			return code == SoapException.MustUnderstandFaultCode || code == Soap12FaultCodes.MustUnderstandFaultCode;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Protocols.SoapException" /> class.</summary>
		// Token: 0x060008B5 RID: 2229 RVA: 0x0003F103 File Offset: 0x0003D303
		public SoapException()
			: base(null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Protocols.SoapException" /> class with the specified exception message, exception code, and URI that identifies the piece of code that caused the exception.</summary>
		/// <param name="message">A message that identifies the reason the exception occurred. This parameter sets the <see cref="P:System.Exception.Message" /> property. </param>
		/// <param name="code">An <see cref="T:System.Xml.XmlQualifiedName" /> that specifies the type of error that occurred. This parameter sets the <see cref="P:System.Web.Services.Protocols.SoapException.Code" /> property. </param>
		/// <param name="actor">A URI that identifies the code that caused the exception. Typically, this is a URL to an XML Web service method. This parameter sets the <see cref="P:System.Web.Services.Protocols.SoapException.Actor" /> property. </param>
		// Token: 0x060008B6 RID: 2230 RVA: 0x0003F117 File Offset: 0x0003D317
		public SoapException(string message, XmlQualifiedName code, string actor)
			: base(message)
		{
			this.code = code;
			this.actor = actor;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Protocols.SoapException" /> class with the specified exception message, exception code, URI that identifies the code that caused the exception, and reference to the root cause of the exception.</summary>
		/// <param name="message">A message that identifies the reason the exception occurred. This parameter sets the <see cref="P:System.Exception.Message" /> property. </param>
		/// <param name="code">An <see cref="T:System.Xml.XmlQualifiedName" /> that specifies the type of error that occurred. This parameter sets the <see cref="P:System.Web.Services.Protocols.SoapException.Code" /> property. </param>
		/// <param name="actor">A URI that identifies the piece of code that caused the exception. Typically, this is a URL to an XML Web service method. This parameter sets the <see cref="P:System.Web.Services.Protocols.SoapException.Actor" /> property. </param>
		/// <param name="innerException">An exception that is the root cause of the exception. This parameter sets the <see cref="P:System.Exception.InnerException" /> property. </param>
		// Token: 0x060008B7 RID: 2231 RVA: 0x0003F139 File Offset: 0x0003D339
		public SoapException(string message, XmlQualifiedName code, string actor, Exception innerException)
			: base(message, innerException)
		{
			this.code = code;
			this.actor = actor;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Protocols.SoapException" /> class with the specified exception message and exception code.</summary>
		/// <param name="message">A message that identifies the reason the exception occurred. This parameter sets the <see cref="P:System.Exception.Message" /> property. </param>
		/// <param name="code">An <see cref="T:System.Xml.XmlQualifiedName" /> that specifies the type of error that occurred. This parameter sets the <see cref="P:System.Web.Services.Protocols.SoapException.Code" /> property. </param>
		// Token: 0x060008B8 RID: 2232 RVA: 0x0003F15D File Offset: 0x0003D35D
		public SoapException(string message, XmlQualifiedName code)
			: base(message)
		{
			this.code = code;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Protocols.SoapException" /> class with the specified exception message, exception code, and reference to the root cause of the exception.</summary>
		/// <param name="message">A message that identifies the reason the exception occurred. This parameter sets the <see cref="P:System.Exception.Message" /> property. </param>
		/// <param name="code">An <see cref="T:System.Xml.XmlQualifiedName" /> that specifies the type of error that occurred. This parameter sets the <see cref="P:System.Web.Services.Protocols.SoapException.Code" /> property. </param>
		/// <param name="innerException">An exception that is the root cause of the exception. This parameter sets the <see cref="P:System.Exception.InnerException" /> property. </param>
		// Token: 0x060008B9 RID: 2233 RVA: 0x0003F178 File Offset: 0x0003D378
		public SoapException(string message, XmlQualifiedName code, Exception innerException)
			: base(message, innerException)
		{
			this.code = code;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Protocols.SoapException" /> class with the specified exception message, exception code, URI that identifies the piece of code that caused the exception, and application specific exception information.</summary>
		/// <param name="message">A message that identifies the reason the exception occurred. This parameter sets the <see cref="P:System.Exception.Message" /> property. </param>
		/// <param name="code">An <see cref="T:System.Xml.XmlQualifiedName" /> that specifies the type of error that occurred. This parameter sets the <see cref="P:System.Web.Services.Protocols.SoapException.Code" /> property. </param>
		/// <param name="actor">A URI that identifies the piece of code that caused the exception. Typically, this is a URL to an XML Web service method. This parameter sets the <see cref="P:System.Web.Services.Protocols.SoapException.Actor" /> property. </param>
		/// <param name="detail">An <see cref="T:System.Xml.XmlNode" /> that contains application specific exception information. This parameter sets the <see cref="P:System.Web.Services.Protocols.SoapException.Detail" /> property. </param>
		// Token: 0x060008BA RID: 2234 RVA: 0x0003F194 File Offset: 0x0003D394
		public SoapException(string message, XmlQualifiedName code, string actor, XmlNode detail)
			: base(message)
		{
			this.code = code;
			this.actor = actor;
			this.detail = detail;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Protocols.SoapException" /> class with the specified exception message, exception code, URI that identifies the piece of code that caused the exception, application-specific exception information, and reference to the root cause of the exception.</summary>
		/// <param name="message">A message that identifies the reason the exception occurred. This parameter sets the <see cref="P:System.Exception.Message" /> property. </param>
		/// <param name="code">An <see cref="T:System.Xml.XmlQualifiedName" /> that specifies the type of error that occurred. This parameter sets the <see cref="P:System.Web.Services.Protocols.SoapException.Code" /> property. </param>
		/// <param name="actor">A URI that identifies the piece of code that caused the exception. Typically, this is a URL to an XML Web service method. This parameter sets the <see cref="P:System.Web.Services.Protocols.SoapException.Actor" /> property. </param>
		/// <param name="detail">An <see cref="T:System.Xml.XmlNode" /> that contains application specific exception information. This parameter sets the <see cref="P:System.Web.Services.Protocols.SoapException.Detail" /> property. </param>
		/// <param name="innerException">An exception that is the root cause of the exception. This parameter sets the <see cref="P:System.Exception.InnerException" /> property. </param>
		// Token: 0x060008BB RID: 2235 RVA: 0x0003F1BE File Offset: 0x0003D3BE
		public SoapException(string message, XmlQualifiedName code, string actor, XmlNode detail, Exception innerException)
			: base(message, innerException)
		{
			this.code = code;
			this.actor = actor;
			this.detail = detail;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Protocols.SoapException" /> class with the specified exception message, exception code, and subcode.</summary>
		/// <param name="message">A message that identifies the reason the exception occurred. This parameter sets the <see cref="P:System.Exception.Message" /> property.</param>
		/// <param name="code">An <see cref="T:System.Xml.XmlQualifiedName" /> that specifies the type of error that occurred. This parameter sets the <see cref="P:System.Web.Services.Protocols.SoapException.Code" /> property.</param>
		/// <param name="subCode">An optional subcode for the SOAP fault. This parameter sets the <see cref="P:System.Web.Services.Protocols.SoapException.SubCode" /> property.</param>
		// Token: 0x060008BC RID: 2236 RVA: 0x0003F1EA File Offset: 0x0003D3EA
		public SoapException(string message, XmlQualifiedName code, SoapFaultSubCode subCode)
			: base(message)
		{
			this.code = code;
			this.subCode = subCode;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Protocols.SoapException" /> class with the specified exception message, exception code, URI that identifies the piece of code that caused the exception, application-specific exception information, and reference to the root cause of the exception.</summary>
		/// <param name="message">A message that identifies the reason the exception occurred. This parameter sets the <see cref="P:System.Exception.Message" /> property.</param>
		/// <param name="code">An <see cref="T:System.Xml.XmlQualifiedName" /> that specifies the type of error that occurred. This parameter sets the <see cref="P:System.Web.Services.Protocols.SoapException.Code" /> property.</param>
		/// <param name="actor">A URI that identifies the piece of code that caused the exception. Typically, this is a URL to an XML Web service method. This parameter sets the <see cref="P:System.Web.Services.Protocols.SoapException.Actor" /> property.</param>
		/// <param name="role">A URI that represents the XML Web service's function in processing the SOAP message. This parameter sets the <see cref="P:System.Web.Services.Protocols.SoapException.Role" /> property.</param>
		/// <param name="detail">An <see cref="T:System.Xml.XmlNode" /> that contains application specific exception information. This parameter sets the <see cref="P:System.Web.Services.Protocols.SoapException.Detail" /> property.</param>
		/// <param name="subCode">An optional subcode for the SOAP fault. This parameter sets the <see cref="P:System.Web.Services.Protocols.SoapException.SubCode" /> property.</param>
		/// <param name="innerException">An exception that is the root cause of the exception. This parameter sets the <see cref="P:System.Exception.InnerException" /> property.</param>
		// Token: 0x060008BD RID: 2237 RVA: 0x0003F20C File Offset: 0x0003D40C
		public SoapException(string message, XmlQualifiedName code, string actor, string role, XmlNode detail, SoapFaultSubCode subCode, Exception innerException)
			: base(message, innerException)
		{
			this.code = code;
			this.actor = actor;
			this.role = role;
			this.detail = detail;
			this.subCode = subCode;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Protocols.SoapException" /> class with the specified exception message, exception code, URI that identifies the piece of code that caused the exception, URI that represents the XML Web service's function in processing the SOAP message, the human language associated with the exception, the application-specific exception information, the subcode for the SOAP fault and reference to the root cause of the exception.</summary>
		/// <param name="message">A message that identifies the reason the exception occurred. This parameter sets the <see cref="P:System.Exception.Message" /> property.</param>
		/// <param name="code">An <see cref="T:System.Xml.XmlQualifiedName" /> that specifies the type of error that occurred. This parameter sets the <see cref="P:System.Web.Services.Protocols.SoapException.Code" /> property.</param>
		/// <param name="actor">A URI that identifies the piece of code that caused the exception. Typically, this is a URL to an XML Web service method. This parameter sets the <see cref="P:System.Web.Services.Protocols.SoapException.Actor" /> property.</param>
		/// <param name="role">A URI that represents the XML Web service's function in processing the SOAP message. This parameter sets the <see cref="P:System.Web.Services.Protocols.SoapException.Role" /> property.</param>
		/// <param name="lang">A human language associated with the exception. This parameter sets the <see cref="P:System.Web.Services.Protocols.SoapException.Lang" /> property.</param>
		/// <param name="detail">An <see cref="T:System.Xml.XmlNode" /> that contains application specific exception information. This parameter sets the <see cref="P:System.Web.Services.Protocols.SoapException.Detail" /> property.</param>
		/// <param name="subCode">An optional subcode for the SOAP fault. This parameter sets the <see cref="P:System.Web.Services.Protocols.SoapException.SubCode" /> property.</param>
		/// <param name="innerException">An exception that is the root cause of the exception. This parameter sets the <see cref="P:System.Exception.InnerException" /> property.</param>
		// Token: 0x060008BE RID: 2238 RVA: 0x0003F248 File Offset: 0x0003D448
		public SoapException(string message, XmlQualifiedName code, string actor, string role, string lang, XmlNode detail, SoapFaultSubCode subCode, Exception innerException)
			: base(message, innerException)
		{
			this.code = code;
			this.actor = actor;
			this.role = role;
			this.detail = detail;
			this.lang = lang;
			this.subCode = subCode;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Protocols.SoapException" /> class with serialized data.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The T:System.Runtime.Serialization.StreamingContext  that contains contextual information about the source or destination.</param>
		// Token: 0x060008BF RID: 2239 RVA: 0x0003F298 File Offset: 0x0003D498
		protected SoapException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			IDictionary data = base.Data;
			this.code = (XmlQualifiedName)data["code"];
			this.actor = (string)data["actor"];
			this.role = (string)data["role"];
			this.subCode = (SoapFaultSubCode)data["subCode"];
			this.lang = (string)data["lang"];
		}

		/// <summary>Gets the piece of code that caused the exception.</summary>
		/// <returns>The piece of code that caused the exception.</returns>
		// Token: 0x1700024C RID: 588
		// (get) Token: 0x060008C0 RID: 2240 RVA: 0x0003F32D File Offset: 0x0003D52D
		public string Actor
		{
			get
			{
				if (this.actor != null)
				{
					return this.actor;
				}
				return string.Empty;
			}
		}

		/// <summary>Gets the type of SOAP fault code.</summary>
		/// <returns>An <see cref="T:System.Xml.XmlQualifiedName" /> that specifies the SOAP fault code that occurred.</returns>
		// Token: 0x1700024D RID: 589
		// (get) Token: 0x060008C1 RID: 2241 RVA: 0x0003F343 File Offset: 0x0003D543
		public XmlQualifiedName Code
		{
			get
			{
				return this.code;
			}
		}

		/// <summary>Gets an <see cref="T:System.Xml.XmlNode" /> that represents the application-specific error information details.</summary>
		/// <returns>The application-specific error information.</returns>
		// Token: 0x1700024E RID: 590
		// (get) Token: 0x060008C2 RID: 2242 RVA: 0x0003F34B File Offset: 0x0003D54B
		public XmlNode Detail
		{
			get
			{
				return this.detail;
			}
		}

		/// <summary>Gets the human language associated with the exception.</summary>
		/// <returns>A <see cref="T:System.String" /> value that identifies the human language associated with the exception.</returns>
		// Token: 0x1700024F RID: 591
		// (get) Token: 0x060008C3 RID: 2243 RVA: 0x0003F353 File Offset: 0x0003D553
		[ComVisible(false)]
		public string Lang
		{
			get
			{
				if (this.lang != null)
				{
					return this.lang;
				}
				return string.Empty;
			}
		}

		/// <summary>Gets a URI that represents the piece of code that caused the exception.</summary>
		/// <returns>The piece of code that caused the exception.</returns>
		// Token: 0x17000250 RID: 592
		// (get) Token: 0x060008C4 RID: 2244 RVA: 0x0003F32D File Offset: 0x0003D52D
		[ComVisible(false)]
		public string Node
		{
			get
			{
				if (this.actor != null)
				{
					return this.actor;
				}
				return string.Empty;
			}
		}

		/// <summary>Gets a URI that represents the XML Web service's function in processing the SOAP message.</summary>
		/// <returns>The role of the XML Web service throwing the <see cref="T:System.Web.Services.Protocols.SoapException" />. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000251 RID: 593
		// (get) Token: 0x060008C5 RID: 2245 RVA: 0x0003F369 File Offset: 0x0003D569
		[ComVisible(false)]
		public string Role
		{
			get
			{
				if (this.role != null)
				{
					return this.role;
				}
				return string.Empty;
			}
		}

		/// <summary>Gets the optional error information contained in the <see langword="subcode" /> XML element of a SOAP fault.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Protocols.SoapFaultSubCode" /> that represents the contents of the <see langword="subcode" /> XML element of a SOAP fault.</returns>
		// Token: 0x17000252 RID: 594
		// (get) Token: 0x060008C6 RID: 2246 RVA: 0x0003F37F File Offset: 0x0003D57F
		[ComVisible(false)]
		public SoapFaultSubCode SubCode
		{
			get
			{
				return this.subCode;
			}
		}

		// Token: 0x060008C7 RID: 2247 RVA: 0x0003F387 File Offset: 0x0003D587
		internal void ClearSubCode()
		{
			if (this.subCode != null)
			{
				this.subCode = this.subCode.SubCode;
			}
		}

		/// <summary>Sets the <see cref="T:System.Runtime.Serialization." /><see cref="SerializationInfo" /> with information about the exception.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		// Token: 0x060008C8 RID: 2248 RVA: 0x0003F3A4 File Offset: 0x0003D5A4
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			IDictionary data = this.Data;
			data["code"] = this.Code;
			data["actor"] = this.Actor;
			data["role"] = this.Role;
			data["subCode"] = this.SubCode;
			data["lang"] = this.Lang;
			base.GetObjectData(info, context);
		}

		// Token: 0x060008C9 RID: 2249 RVA: 0x0003F415 File Offset: 0x0003D615
		private static SoapException CreateSuppressedException(SoapProtocolVersion soapVersion, string message, Exception innerException)
		{
			return new SoapException(Res.GetString("WebSuppressedExceptionMessage"), (soapVersion == SoapProtocolVersion.Soap12) ? new XmlQualifiedName("Receiver", "http://www.w3.org/2003/05/soap-envelope") : new XmlQualifiedName("Server", "http://schemas.xmlsoap.org/soap/envelope/"));
		}

		// Token: 0x060008CA RID: 2250 RVA: 0x0003F44A File Offset: 0x0003D64A
		internal static SoapException Create(SoapProtocolVersion soapVersion, string message, XmlQualifiedName code, string actor, string role, XmlNode detail, SoapFaultSubCode subCode, Exception innerException)
		{
			if (WebServicesSection.Current.Diagnostics.SuppressReturningExceptions)
			{
				return SoapException.CreateSuppressedException(soapVersion, Res.GetString("WebSuppressedExceptionMessage"), innerException);
			}
			return new SoapException(message, code, actor, role, detail, subCode, innerException);
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x0003F480 File Offset: 0x0003D680
		internal static SoapException Create(SoapProtocolVersion soapVersion, string message, XmlQualifiedName code, Exception innerException)
		{
			if (WebServicesSection.Current.Diagnostics.SuppressReturningExceptions)
			{
				return SoapException.CreateSuppressedException(soapVersion, Res.GetString("WebSuppressedExceptionMessage"), innerException);
			}
			return new SoapException(message, code, innerException);
		}

		// Token: 0x04000567 RID: 1383
		private XmlQualifiedName code = XmlQualifiedName.Empty;

		// Token: 0x04000568 RID: 1384
		private string actor;

		// Token: 0x04000569 RID: 1385
		private string role;

		// Token: 0x0400056A RID: 1386
		private XmlNode detail;

		// Token: 0x0400056B RID: 1387
		private SoapFaultSubCode subCode;

		// Token: 0x0400056C RID: 1388
		private string lang;

		/// <summary>Specifies that a SOAP fault code that represents an error occurred during the processing of a client call on the server, where the problem is not due to the message contents.</summary>
		// Token: 0x0400056D RID: 1389
		public static readonly XmlQualifiedName ServerFaultCode = new XmlQualifiedName("Server", "http://schemas.xmlsoap.org/soap/envelope/");

		/// <summary>Specifies a SOAP fault code that represents a client call that is not formatted correctly or does not contain the appropriate information.</summary>
		// Token: 0x0400056E RID: 1390
		public static readonly XmlQualifiedName ClientFaultCode = new XmlQualifiedName("Client", "http://schemas.xmlsoap.org/soap/envelope/");

		/// <summary>A SOAP fault code that represents an invalid namespace for a SOAP envelope was found during the processing of the SOAP message.</summary>
		// Token: 0x0400056F RID: 1391
		public static readonly XmlQualifiedName VersionMismatchFaultCode = new XmlQualifiedName("VersionMismatch", "http://schemas.xmlsoap.org/soap/envelope/");

		/// <summary>A SOAP Fault Code that represents a SOAP element marked with the <see langword="MustUnderstand" /> attribute was not processed.</summary>
		// Token: 0x04000570 RID: 1392
		public static readonly XmlQualifiedName MustUnderstandFaultCode = new XmlQualifiedName("MustUnderstand", "http://schemas.xmlsoap.org/soap/envelope/");

		/// <summary>Gets an <see cref="T:System.Xml.XmlQualifiedName" /> that represents the <see cref="P:System.Web.Services.Protocols.SoapException.Detail" /> element of a SOAP Fault code.</summary>
		// Token: 0x04000571 RID: 1393
		public static readonly XmlQualifiedName DetailElementName = new XmlQualifiedName("detail", "");
	}
}
