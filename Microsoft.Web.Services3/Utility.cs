using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Web;
using System.Xml;
using Microsoft.Web.Services3.Configuration;
using Microsoft.Web.Services3.Messaging;
using Microsoft.Web.Services3.Security;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3
{
	// Token: 0x0200005A RID: 90
	internal class Utility
	{
		// Token: 0x06000331 RID: 817 RVA: 0x0000C4F3 File Offset: 0x0000B4F3
		public static void AddToken(SecurityToken token, SecurityTokenCollection tokens)
		{
			if (token is DerivedKeyToken)
			{
				Utility.AddToken(((DerivedKeyToken)token).Parent as SecurityToken, tokens);
			}
			if (!tokens.Contains(token))
			{
				tokens.Add(token);
			}
		}

		// Token: 0x06000332 RID: 818 RVA: 0x0000C524 File Offset: 0x0000B524
		public static bool CompareArray(byte[] a, byte[] b)
		{
			if (a == b)
			{
				return true;
			}
			if (a != null && b != null && a.Length == b.Length)
			{
				int num = a.Length;
				while (--num > -1)
				{
					if (a[num] != b[num])
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000333 RID: 819 RVA: 0x0000C560 File Offset: 0x0000B560
		public static bool CompareXmlQualifiedName(XmlQualifiedName a, XmlQualifiedName b)
		{
			return a == b || (a.Name == b.Name && a.Namespace == b.Namespace);
		}

		// Token: 0x06000334 RID: 820 RVA: 0x0000C594 File Offset: 0x0000B594
		public static int CompareXmlAttribute(XmlAttribute attribute1, XmlAttribute attribute2)
		{
			if (attribute1 == attribute2)
			{
				return 0;
			}
			if (attribute1 != null && attribute2 == null)
			{
				return 1;
			}
			if (attribute1 == null && attribute2 != null)
			{
				return -1;
			}
			int num = attribute1.LocalName.CompareTo(attribute2.LocalName);
			if (num != 0)
			{
				return num;
			}
			num = attribute1.NamespaceURI.CompareTo(attribute2.NamespaceURI);
			if (num != 0)
			{
				return num;
			}
			num = attribute1.InnerText.CompareTo(attribute2.InnerText);
			if (num != 0)
			{
				return num;
			}
			return 0;
		}

		// Token: 0x06000335 RID: 821 RVA: 0x0000C5FD File Offset: 0x0000B5FD
		public static int CompareXmlElement(XmlElement element1, XmlElement element2)
		{
			return Utility.CompareXmlElement(element1, element2, null);
		}

		// Token: 0x06000336 RID: 822 RVA: 0x0000C608 File Offset: 0x0000B608
		public static int CompareXmlElement(XmlElement element1, XmlElement element2, XmlQualifiedName[] excludedAttributes)
		{
			if (element1 == element2)
			{
				return 0;
			}
			if (element1 != null && element2 == null)
			{
				return 1;
			}
			if (element1 == null && element2 != null)
			{
				return -1;
			}
			int num = element1.LocalName.CompareTo(element2.LocalName);
			if (num != 0)
			{
				return num;
			}
			num = element1.NamespaceURI.CompareTo(element2.NamespaceURI);
			if (num != 0)
			{
				return num;
			}
			num = element1.InnerText.CompareTo(element2.InnerText);
			if (num != 0)
			{
				return num;
			}
			ArrayList significantAttributes = Utility.GetSignificantAttributes(element1.Attributes, excludedAttributes);
			ArrayList significantAttributes2 = Utility.GetSignificantAttributes(element2.Attributes, excludedAttributes);
			if (significantAttributes.Count > 0 || significantAttributes2.Count > 0)
			{
				if (significantAttributes.Count > significantAttributes2.Count)
				{
					return 1;
				}
				if (significantAttributes2.Count > significantAttributes.Count)
				{
					return -1;
				}
				for (int i = 0; i < significantAttributes.Count; i++)
				{
					num = Utility.CompareXmlAttribute(significantAttributes[i] as XmlAttribute, significantAttributes2[i] as XmlAttribute);
					if (num != 0)
					{
						return num;
					}
				}
			}
			if (element1.ChildNodes.Count > 0 || element2.ChildNodes.Count > 0)
			{
				if (element1.ChildNodes.Count > element2.ChildNodes.Count)
				{
					return 1;
				}
				if (element2.ChildNodes.Count > element1.ChildNodes.Count)
				{
					return -1;
				}
				for (int j = 0; j < element1.ChildNodes.Count; j++)
				{
					num = Utility.CompareXmlElement(element1.ChildNodes[j] as XmlElement, element2.ChildNodes[j] as XmlElement);
					if (num != 0)
					{
						return num;
					}
				}
			}
			return 0;
		}

		// Token: 0x06000337 RID: 823 RVA: 0x0000C78C File Offset: 0x0000B78C
		public static XmlAttribute GetAttribute(XmlAttributeCollection attributes, string name, string @namespace)
		{
			XmlAttribute xmlAttribute;
			if (@namespace == null)
			{
				xmlAttribute = attributes[name];
			}
			else
			{
				xmlAttribute = attributes.GetNamedItem(name, @namespace) as XmlAttribute;
			}
			return xmlAttribute;
		}

		// Token: 0x06000338 RID: 824 RVA: 0x0000C7B8 File Offset: 0x0000B7B8
		public static string GetDomainFromWindowsName(string name)
		{
			int num = name.IndexOf('\\');
			if (num > 0)
			{
				return name.Substring(0, num);
			}
			return null;
		}

		// Token: 0x06000339 RID: 825 RVA: 0x0000C7DC File Offset: 0x0000B7DC
		public static string GetDomainFromPrincipalName(string name)
		{
			int num = name.IndexOf('@');
			if (num > 0)
			{
				return name.Substring(num + 1, name.Length - num - 1);
			}
			return null;
		}

		// Token: 0x0600033A RID: 826 RVA: 0x0000C80C File Offset: 0x0000B80C
		public static XmlElement GetIdElement(XmlDocument document, string idValue)
		{
			if (document == null || idValue == null || idValue.Length == 0)
			{
				return null;
			}
			Hashtable hashtable = new Hashtable();
			Utility.FindIdElements(document.DocumentElement, hashtable);
			return hashtable[idValue] as XmlElement;
		}

		// Token: 0x0600033B RID: 827 RVA: 0x0000C848 File Offset: 0x0000B848
		public static string GetFaultString(Exception e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				if (WebServicesConfiguration.DiagnosticsConfiguration.SendDetailedErrors)
				{
					stringBuilder.Append(e.ToString());
				}
				else
				{
					stringBuilder.Append(e.Message);
				}
			}
			catch (Exception)
			{
				if (HttpContext.Current != null && !HttpContext.Current.IsCustomErrorEnabled)
				{
					stringBuilder.Append(e.ToString());
				}
				else
				{
					stringBuilder.Append(e.Message);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600033C RID: 828 RVA: 0x0000C8D0 File Offset: 0x0000B8D0
		internal static void FindIdElements(XmlElement element, Hashtable idElements)
		{
			string text = string.Empty;
			string namespaceURI;
			if ((namespaceURI = element.NamespaceURI) != null)
			{
				if (namespaceURI == "http://www.w3.org/2000/09/xmldsig#" || namespaceURI == "http://www.w3.org/2001/04/xmlenc#")
				{
					text = element.GetAttribute("Id");
					goto IL_0081;
				}
				if (namespaceURI == "urn:oasis:names:tc:SAML:1.0:assertion")
				{
					text = element.GetAttribute("AssertionID");
					goto IL_0081;
				}
				if (namespaceURI == "urn:mpeg:mpeg21:2003:01-REL-R-NS")
				{
					text = element.GetAttribute("licenseId");
					goto IL_0081;
				}
			}
			text = element.GetAttribute("Id", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd");
			IL_0081:
			if (text.Length != 0)
			{
				if (idElements.Contains(text))
				{
					throw new Exception(SR.GetString("WSE009", new object[] { text }));
				}
				idElements[text] = element;
			}
			for (int i = 0; i < element.ChildNodes.Count; i++)
			{
				XmlElement xmlElement = element.ChildNodes[i] as XmlElement;
				if (xmlElement != null)
				{
					Utility.FindIdElements(xmlElement, idElements);
				}
			}
		}

		// Token: 0x0600033D RID: 829 RVA: 0x0000C9C8 File Offset: 0x0000B9C8
		public static int GetHashCode(byte[] data)
		{
			if (data == null)
			{
				return 0;
			}
			int num = Math.Max(data.Length, 16);
			int num2 = 0;
			while (--num > -1)
			{
				num2 = num2 * 65599 + (int)data[num];
			}
			return num2;
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0000C9FE File Offset: 0x0000B9FE
		public static string GetNodeText(XmlElement element)
		{
			return Utility.GetNodeText(element, false);
		}

		// Token: 0x0600033F RID: 831 RVA: 0x0000CA08 File Offset: 0x0000BA08
		public static string GetNodeText(XmlElement element, bool throwOnChildElement)
		{
			string text = null;
			if (element.HasChildNodes)
			{
				if (element.ChildNodes.Count == 1)
				{
					if (element.ChildNodes[0].NodeType == XmlNodeType.Text || element.ChildNodes[0].NodeType == XmlNodeType.CDATA)
					{
						text = element.ChildNodes[0].Value.Trim();
					}
					else if (throwOnChildElement && element.ChildNodes[0] is XmlElement)
					{
						throw new ArgumentException(SR.GetString("WSE443", new object[] { element.Name }));
					}
				}
				else
				{
					StringBuilder stringBuilder = new StringBuilder();
					foreach (object obj in element.ChildNodes)
					{
						XmlNode xmlNode = (XmlNode)obj;
						if (throwOnChildElement && xmlNode is XmlElement)
						{
							throw new ArgumentException(SR.GetString("WSE443", new object[] { element.Name }));
						}
						if (xmlNode.NodeType == XmlNodeType.Text || xmlNode.NodeType == XmlNodeType.CDATA)
						{
							stringBuilder.Append(xmlNode.Value);
						}
					}
					text = stringBuilder.ToString().Trim();
				}
			}
			return text;
		}

		// Token: 0x06000340 RID: 832 RVA: 0x0000CB64 File Offset: 0x0000BB64
		public static XmlElement GetSoapBody(XmlDocument document)
		{
			XmlElement documentElement = document.DocumentElement;
			if (SoapHelper.IsEnvelopeElement(documentElement))
			{
				foreach (object obj in documentElement.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode is XmlElement)
					{
						XmlElement xmlElement = xmlNode as XmlElement;
						if (SoapHelper.IsBodyElement(xmlElement))
						{
							return xmlElement;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x06000341 RID: 833 RVA: 0x0000CBEC File Offset: 0x0000BBEC
		public static bool ImplementsInterface(Type type, Type interfaceType)
		{
			Type[] interfaces = type.GetInterfaces();
			for (int i = 0; i < interfaces.Length; i++)
			{
				if (interfaces[i].IsAssignableFrom(interfaceType))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000342 RID: 834 RVA: 0x0000CC1C File Offset: 0x0000BC1C
		private static bool IsExcluded(XmlAttribute attr, XmlQualifiedName[] excludedAttributes)
		{
			if (excludedAttributes == null)
			{
				return false;
			}
			for (int i = 0; i < excludedAttributes.Length; i++)
			{
				if (attr.LocalName == excludedAttributes[i].Name && attr.NamespaceURI == excludedAttributes[i].Namespace)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000343 RID: 835 RVA: 0x0000CC6C File Offset: 0x0000BC6C
		private static ArrayList GetSignificantAttributes(XmlAttributeCollection attrs, XmlQualifiedName[] excludedAttributes)
		{
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < attrs.Count; i++)
			{
				XmlAttribute xmlAttribute = attrs[i];
				if (xmlAttribute.Prefix != "xmlns" && xmlAttribute.Name != "xmlns" && !Utility.IsExcluded(xmlAttribute, excludedAttributes))
				{
					arrayList.Add(xmlAttribute);
				}
			}
			arrayList.Sort(Utility.AttributeComparer);
			return arrayList;
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0000CCD9 File Offset: 0x0000BCD9
		public static SecurityToken GetRootToken(SecurityToken token)
		{
			if (token is DerivedKeyToken)
			{
				return ((DerivedKeyToken)token).Root;
			}
			return token;
		}

		// Token: 0x06000345 RID: 837 RVA: 0x0000CCF0 File Offset: 0x0000BCF0
		public static SecurityTokenReference GetSecurityTokenReference(KeyInfo ki)
		{
			if (ki == null)
			{
				return null;
			}
			foreach (object obj in ki)
			{
				KeyInfoClause keyInfoClause = (KeyInfoClause)obj;
				if (keyInfoClause is SecurityTokenReference)
				{
					return keyInfoClause as SecurityTokenReference;
				}
			}
			return null;
		}

		// Token: 0x06000346 RID: 838 RVA: 0x0000CD58 File Offset: 0x0000BD58
		public static string GetTransportUri(Uri location)
		{
			ISoapTransport transport = WebServicesConfiguration.MessagingConfiguration.GetTransport(location.Scheme);
			if (transport != null)
			{
				return transport.SoapBindingTransportUri;
			}
			return string.Empty;
		}

		// Token: 0x06000347 RID: 839 RVA: 0x0000CD88 File Offset: 0x0000BD88
		public static SecurityTokenReference GetTokenReference(XmlDocument document, SecurityToken token)
		{
			if (document is SoapEnvelope)
			{
				SoapEnvelope soapEnvelope = document as SoapEnvelope;
				if (soapEnvelope.Context.Security.Tokens.Contains(token))
				{
					return token.AttachedReference;
				}
			}
			return token.UnattachedReference;
		}

		// Token: 0x06000348 RID: 840 RVA: 0x0000CDD4 File Offset: 0x0000BDD4
		public static KeyInfo GetKeyInfo(SecurityTokenReference str)
		{
			KeyInfo keyInfo = new KeyInfo();
			if (str != null)
			{
				keyInfo.AddClause(str);
			}
			return keyInfo;
		}

		// Token: 0x06000349 RID: 841 RVA: 0x0000CDF4 File Offset: 0x0000BDF4
		internal static bool IsLocalPath(string path)
		{
			if (path != null && path.Length <= Utility.MAX_PATH && path.EndsWith(Convert.ToString(Path.DirectorySeparatorChar, CultureInfo.InvariantCulture), StringComparison.Ordinal))
			{
				DriveInfo driveInfo = new DriveInfo(path);
				return driveInfo.DriveType == DriveType.Fixed;
			}
			return false;
		}

		// Token: 0x040003DD RID: 989
		public const string UrnScheme = "urn:uuid:";

		// Token: 0x040003DE RID: 990
		public const string UuidScheme = "uuid:";

		// Token: 0x040003DF RID: 991
		public static readonly char[] WhitespaceChars = new char[] { ' ', '\t', '\n', '\r' };

		// Token: 0x040003E0 RID: 992
		public static readonly IComparer QNameComparer = new Utility.QNameComparerImpl();

		// Token: 0x040003E1 RID: 993
		public static readonly IComparer AttributeComparer = new Utility.XmlAttributeComparer();

		// Token: 0x040003E2 RID: 994
		private static readonly int MAX_PATH = 260;

		// Token: 0x0200005B RID: 91
		private class XmlAttributeComparer : IComparer
		{
			// Token: 0x0600034C RID: 844 RVA: 0x0000CE88 File Offset: 0x0000BE88
			public int Compare(object x, object y)
			{
				XmlAttribute xmlAttribute = x as XmlAttribute;
				XmlAttribute xmlAttribute2 = y as XmlAttribute;
				if (xmlAttribute == null || xmlAttribute2 == null)
				{
					throw new ArgumentException(SR.GetString("WSE2117"));
				}
				if (xmlAttribute.NamespaceURI == xmlAttribute2.NamespaceURI)
				{
					return xmlAttribute.LocalName.CompareTo(xmlAttribute2.LocalName);
				}
				return xmlAttribute.NamespaceURI.CompareTo(xmlAttribute2.NamespaceURI);
			}
		}

		// Token: 0x0200005C RID: 92
		private class QNameComparerImpl : IComparer
		{
			// Token: 0x0600034E RID: 846 RVA: 0x0000CEF8 File Offset: 0x0000BEF8
			public int Compare(object x, object y)
			{
				XmlQualifiedName xmlQualifiedName = x as XmlQualifiedName;
				XmlQualifiedName xmlQualifiedName2 = y as XmlQualifiedName;
				if (xmlQualifiedName == null || xmlQualifiedName2 == null)
				{
					throw new ArgumentException(SR.GetString("WSE2116"));
				}
				if (xmlQualifiedName.Name == xmlQualifiedName2.Name)
				{
					return xmlQualifiedName.Namespace.CompareTo(xmlQualifiedName2.Namespace);
				}
				return xmlQualifiedName.Name.CompareTo(xmlQualifiedName2.Name);
			}
		}
	}
}
