using System;
using System.Reflection;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x0200019A RID: 410
	internal class SecurityContextTokenServiceAsmxShim
	{
		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000CFC RID: 3324 RVA: 0x0003AE18 File Offset: 0x00039E18
		public static SoapServerMethod IssueMethod
		{
			get
			{
				if (SecurityContextTokenServiceAsmxShim.issueMethod == null)
				{
					Type typeFromHandle = typeof(SecurityContextTokenServiceAsmxShim);
					LogicalMethodInfo logicalMethodInfo = LogicalMethodInfo.Create(new MethodInfo[] { typeFromHandle.GetMethod("IssueSecurityContextTokenRequest") })[0];
					SecurityContextTokenServiceAsmxShim.issueMethod = new SoapServerMethod(typeof(SecurityContextTokenServiceAsmxShim), logicalMethodInfo);
				}
				return SecurityContextTokenServiceAsmxShim.issueMethod;
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000CFD RID: 3325 RVA: 0x0003AE70 File Offset: 0x00039E70
		public static SoapServerMethod CancelMethod
		{
			get
			{
				if (SecurityContextTokenServiceAsmxShim.cancelMethod == null)
				{
					Type typeFromHandle = typeof(SecurityContextTokenServiceAsmxShim);
					LogicalMethodInfo logicalMethodInfo = LogicalMethodInfo.Create(new MethodInfo[] { typeFromHandle.GetMethod("CancelSecurityContextTokenRequest") })[0];
					SecurityContextTokenServiceAsmxShim.cancelMethod = new SoapServerMethod(typeof(SecurityContextTokenServiceAsmxShim), logicalMethodInfo);
				}
				return SecurityContextTokenServiceAsmxShim.cancelMethod;
			}
		}

		// Token: 0x06000CFE RID: 3326 RVA: 0x0003AEC8 File Offset: 0x00039EC8
		[SoapDocumentMethod(ParameterStyle = SoapParameterStyle.Bare)]
		[WebMethod]
		[return: XmlAnyElement]
		public XmlElement[] IssueSecurityContextTokenRequest([XmlAnyElement] XmlElement[] request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			if (request.Length != 1)
			{
				throw new ArgumentOutOfRangeException("request");
			}
			RequestSecurityToken requestSecurityToken = new RequestSecurityToken(request[0]);
			RequestSecurityTokenResponse requestSecurityTokenResponse = SecurityContextTokenServiceAsmxShim.sctService.IssueSecurityContextTokenRequest(requestSecurityToken);
			XmlElement xml = requestSecurityTokenResponse.GetXml(SecurityContextTokenServiceAsmxShim.document);
			ResponseSoapContext.Current.Addressing.Action = "http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/SCT";
			return new XmlElement[] { xml };
		}

		// Token: 0x06000CFF RID: 3327 RVA: 0x0003AF3C File Offset: 0x00039F3C
		[SoapDocumentMethod(ParameterStyle = SoapParameterStyle.Bare)]
		[WebMethod]
		[return: XmlAnyElement]
		public XmlElement[] CancelSecurityContextTokenRequest([XmlAnyElement] XmlElement[] request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			if (request.Length != 1)
			{
				throw new ArgumentOutOfRangeException("request");
			}
			RequestSecurityToken requestSecurityToken = new RequestSecurityToken(request[0]);
			RequestSecurityTokenResponse requestSecurityTokenResponse = SecurityContextTokenServiceAsmxShim.sctService.CancelSecurityContextTokenRequest(requestSecurityToken);
			XmlElement xml = requestSecurityTokenResponse.GetXml(SecurityContextTokenServiceAsmxShim.document);
			ResponseSoapContext.Current.Addressing.Action = "http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/SCT/Cancel";
			return new XmlElement[] { xml };
		}

		// Token: 0x040007CF RID: 1999
		private static SecurityContextTokenService sctService = new SecurityContextTokenService();

		// Token: 0x040007D0 RID: 2000
		private static XmlDocument document = new XmlDocument();

		// Token: 0x040007D1 RID: 2001
		private static SoapServerMethod issueMethod;

		// Token: 0x040007D2 RID: 2002
		private static SoapServerMethod cancelMethod;
	}
}
