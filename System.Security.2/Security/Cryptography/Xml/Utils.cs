using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Xml;
using Microsoft.Win32;

namespace System.Security.Cryptography.Xml
{
	// Token: 0x02000065 RID: 101
	internal class Utils
	{
		// Token: 0x060003A4 RID: 932 RVA: 0x000044A9 File Offset: 0x000026A9
		private Utils()
		{
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00011A85 File Offset: 0x0000FC85
		private static bool HasNamespace(XmlElement element, string prefix, string value)
		{
			return Utils.IsCommittedNamespace(element, prefix, value) || (element.Prefix == prefix && element.NamespaceURI == value);
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00011AB4 File Offset: 0x0000FCB4
		internal static bool IsCommittedNamespace(XmlElement element, string prefix, string value)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			string text = ((prefix.Length > 0) ? ("xmlns:" + prefix) : "xmlns");
			return element.HasAttribute(text) && element.GetAttribute(text) == value;
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00011B08 File Offset: 0x0000FD08
		internal static bool IsRedundantNamespace(XmlElement element, string prefix, string value)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			for (XmlNode xmlNode = element.ParentNode; xmlNode != null; xmlNode = xmlNode.ParentNode)
			{
				XmlElement xmlElement = xmlNode as XmlElement;
				if (xmlElement != null && Utils.HasNamespace(xmlElement, prefix, value))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00011B50 File Offset: 0x0000FD50
		internal static string GetAttribute(XmlElement element, string localName, string namespaceURI)
		{
			string text = (element.HasAttribute(localName) ? element.GetAttribute(localName) : null);
			if (text == null && element.HasAttribute(localName, namespaceURI))
			{
				text = element.GetAttribute(localName, namespaceURI);
			}
			return text;
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x00011B88 File Offset: 0x0000FD88
		internal static bool HasAttribute(XmlElement element, string localName, string namespaceURI)
		{
			return element.HasAttribute(localName) || element.HasAttribute(localName, namespaceURI);
		}

		// Token: 0x060003AA RID: 938 RVA: 0x00011B9D File Offset: 0x0000FD9D
		internal static bool IsNamespaceNode(XmlNode n)
		{
			return n.NodeType == XmlNodeType.Attribute && (n.Prefix.Equals("xmlns") || (n.Prefix.Length == 0 && n.LocalName.Equals("xmlns")));
		}

		// Token: 0x060003AB RID: 939 RVA: 0x00011BDD File Offset: 0x0000FDDD
		internal static bool IsXmlNamespaceNode(XmlNode n)
		{
			return n.NodeType == XmlNodeType.Attribute && n.Prefix.Equals("xml");
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00011BFC File Offset: 0x0000FDFC
		internal static bool IsDefaultNamespaceNode(XmlNode n)
		{
			bool flag = n.NodeType == XmlNodeType.Attribute && n.Prefix.Length == 0 && n.LocalName.Equals("xmlns");
			bool flag2 = Utils.IsXmlNamespaceNode(n);
			return flag || flag2;
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00011C3D File Offset: 0x0000FE3D
		internal static bool IsEmptyDefaultNamespaceNode(XmlNode n)
		{
			return Utils.IsDefaultNamespaceNode(n) && n.Value.Length == 0;
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00011C57 File Offset: 0x0000FE57
		internal static string GetNamespacePrefix(XmlAttribute a)
		{
			if (a.Prefix.Length != 0)
			{
				return a.LocalName;
			}
			return string.Empty;
		}

		// Token: 0x060003AF RID: 943 RVA: 0x00011C72 File Offset: 0x0000FE72
		internal static bool HasNamespacePrefix(XmlAttribute a, string nsPrefix)
		{
			return Utils.GetNamespacePrefix(a).Equals(nsPrefix);
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00011C80 File Offset: 0x0000FE80
		internal static bool IsNonRedundantNamespaceDecl(XmlAttribute a, XmlAttribute nearestAncestorWithSamePrefix)
		{
			if (nearestAncestorWithSamePrefix == null)
			{
				return !Utils.IsEmptyDefaultNamespaceNode(a);
			}
			return !nearestAncestorWithSamePrefix.Value.Equals(a.Value);
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00004984 File Offset: 0x00002B84
		internal static bool IsXmlPrefixDefinitionNode(XmlAttribute a)
		{
			return false;
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x00011CA3 File Offset: 0x0000FEA3
		internal static string DiscardWhiteSpaces(string inputBuffer)
		{
			return Utils.DiscardWhiteSpaces(inputBuffer, 0, inputBuffer.Length);
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00011CB4 File Offset: 0x0000FEB4
		internal static string DiscardWhiteSpaces(string inputBuffer, int inputOffset, int inputCount)
		{
			int num = 0;
			for (int i = 0; i < inputCount; i++)
			{
				if (char.IsWhiteSpace(inputBuffer[inputOffset + i]))
				{
					num++;
				}
			}
			char[] array = new char[inputCount - num];
			num = 0;
			for (int i = 0; i < inputCount; i++)
			{
				if (!char.IsWhiteSpace(inputBuffer[inputOffset + i]))
				{
					array[num++] = inputBuffer[inputOffset + i];
				}
			}
			return new string(array);
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00011D20 File Offset: 0x0000FF20
		internal static void SBReplaceCharWithString(StringBuilder sb, char oldChar, string newString)
		{
			int i = 0;
			int length = newString.Length;
			while (i < sb.Length)
			{
				if (sb[i] == oldChar)
				{
					sb.Remove(i, 1);
					sb.Insert(i, newString);
					i += length;
				}
				else
				{
					i++;
				}
			}
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x00011D68 File Offset: 0x0000FF68
		internal static XmlReader PreProcessStreamInput(Stream inputStream, XmlResolver xmlResolver, string baseUri)
		{
			XmlReaderSettings secureXmlReaderSettings = Utils.GetSecureXmlReaderSettings(xmlResolver);
			return XmlReader.Create(inputStream, secureXmlReaderSettings, baseUri);
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x00011D88 File Offset: 0x0000FF88
		internal static XmlReaderSettings GetSecureXmlReaderSettings(XmlResolver xmlResolver)
		{
			return new XmlReaderSettings
			{
				XmlResolver = xmlResolver,
				DtdProcessing = DtdProcessing.Parse,
				MaxCharactersFromEntities = Utils.GetMaxCharactersFromEntities(),
				MaxCharactersInDocument = Utils.GetMaxCharactersInDocument()
			};
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00011DC0 File Offset: 0x0000FFC0
		[SecuritySafeCritical]
		[RegistryPermission(SecurityAction.Assert, Unrestricted = true)]
		internal static int GetXmlDsigSearchDepth()
		{
			if (Utils.xmlDsigSearchDepth != null)
			{
				return Utils.xmlDsigSearchDepth.Value;
			}
			long netFxSecurityRegistryValue = Utils.GetNetFxSecurityRegistryValue("SignedDigitalSignatureXmlMaxDepth", 20L);
			Utils.xmlDsigSearchDepth = new int?((int)netFxSecurityRegistryValue);
			return Utils.xmlDsigSearchDepth.Value;
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00011E08 File Offset: 0x00010008
		[SecuritySafeCritical]
		[RegistryPermission(SecurityAction.Assert, Unrestricted = true)]
		internal static long GetMaxCharactersFromEntities()
		{
			if (Utils.maxCharactersFromEntities != null)
			{
				return Utils.maxCharactersFromEntities.Value;
			}
			long netFxSecurityRegistryValue = Utils.GetNetFxSecurityRegistryValue("SignedXmlMaxCharactersFromEntities", 10000000L);
			Utils.maxCharactersFromEntities = new long?(netFxSecurityRegistryValue);
			return Utils.maxCharactersFromEntities.Value;
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00011E54 File Offset: 0x00010054
		[SecuritySafeCritical]
		[RegistryPermission(SecurityAction.Assert, Unrestricted = true)]
		internal static long GetMaxCharactersInDocument()
		{
			if (Utils.s_readMaxCharactersInDocument)
			{
				return Utils.s_maxCharactersInDocument;
			}
			long netFxSecurityRegistryValue = Utils.GetNetFxSecurityRegistryValue("SignedXmlMaxCharactersInDocument", 0L);
			Utils.s_maxCharactersInDocument = netFxSecurityRegistryValue;
			Thread.MemoryBarrier();
			Utils.s_readMaxCharactersInDocument = true;
			return Utils.s_maxCharactersInDocument;
		}

		// Token: 0x060003BA RID: 954 RVA: 0x00011E94 File Offset: 0x00010094
		[SecuritySafeCritical]
		[RegistryPermission(SecurityAction.Assert, Unrestricted = true)]
		internal static bool AllowAmbiguousReferenceTargets()
		{
			if (Utils.s_allowAmbiguousReferenceTarget != null)
			{
				return Utils.s_allowAmbiguousReferenceTarget.Value;
			}
			long netFxSecurityRegistryValue = Utils.GetNetFxSecurityRegistryValue("SignedXmlAllowAmbiguousReferenceTargets", 0L);
			bool flag = netFxSecurityRegistryValue != 0L;
			Utils.s_allowAmbiguousReferenceTarget = new bool?(flag);
			return Utils.s_allowAmbiguousReferenceTarget.Value;
		}

		// Token: 0x060003BB RID: 955 RVA: 0x00011EE0 File Offset: 0x000100E0
		[SecuritySafeCritical]
		[RegistryPermission(SecurityAction.Assert, Unrestricted = true)]
		internal static bool AllowDetachedSignature()
		{
			if (Utils.s_allowDetachedSignature != null)
			{
				return Utils.s_allowDetachedSignature.Value;
			}
			long netFxSecurityRegistryValue = Utils.GetNetFxSecurityRegistryValue("SignedXmlAllowDetachedSignature", 0L);
			bool flag = netFxSecurityRegistryValue != 0L;
			Utils.s_allowDetachedSignature = new bool?(flag);
			return Utils.s_allowDetachedSignature.Value;
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00011F2C File Offset: 0x0001012C
		[SecuritySafeCritical]
		[RegistryPermission(SecurityAction.Assert, Unrestricted = true)]
		internal static bool RequireNCNameIdentifier()
		{
			if (Utils.s_readRequireNCNameIdentifier)
			{
				return Utils.s_requireNCNameIdentifier;
			}
			long netFxSecurityRegistryValue = Utils.GetNetFxSecurityRegistryValue("SignedXmlRequireNCNameIdentifier", 1L);
			bool flag = netFxSecurityRegistryValue != 0L;
			Utils.s_requireNCNameIdentifier = flag;
			Thread.MemoryBarrier();
			Utils.s_readRequireNCNameIdentifier = true;
			return Utils.s_requireNCNameIdentifier;
		}

		// Token: 0x060003BD RID: 957 RVA: 0x00011F70 File Offset: 0x00010170
		[SecuritySafeCritical]
		[RegistryPermission(SecurityAction.Assert, Unrestricted = true)]
		internal static long GetMaxTransformsPerReference()
		{
			if (Utils.s_readMaxTransformsPerReference)
			{
				return Utils.s_maxTransformsPerReference;
			}
			long netFxSecurityRegistryValue = Utils.GetNetFxSecurityRegistryValue("SignedXmlMaxTransformsPerReference", 10L);
			Utils.s_maxTransformsPerReference = netFxSecurityRegistryValue;
			Thread.MemoryBarrier();
			Utils.s_readMaxTransformsPerReference = true;
			return Utils.s_maxTransformsPerReference;
		}

		// Token: 0x060003BE RID: 958 RVA: 0x00011FB0 File Offset: 0x000101B0
		[SecuritySafeCritical]
		[RegistryPermission(SecurityAction.Assert, Unrestricted = true)]
		internal static long GetMaxReferencesPerSignedInfo()
		{
			if (Utils.s_readMaxReferencesPerSignedInfo)
			{
				return Utils.s_maxReferencesPerSignedInfo;
			}
			long netFxSecurityRegistryValue = Utils.GetNetFxSecurityRegistryValue("SignedXmlMaxReferencesPerSignedInfo", 100L);
			Utils.s_maxReferencesPerSignedInfo = netFxSecurityRegistryValue;
			Thread.MemoryBarrier();
			Utils.s_readMaxReferencesPerSignedInfo = true;
			return Utils.s_maxReferencesPerSignedInfo;
		}

		// Token: 0x060003BF RID: 959 RVA: 0x00011FF0 File Offset: 0x000101F0
		[SecuritySafeCritical]
		[RegistryPermission(SecurityAction.Assert, Unrestricted = true)]
		internal static bool GetAllowAdditionalSignatureNodes()
		{
			if (Utils.s_readAllowAdditionalSignatureNodes)
			{
				return Utils.s_allowAdditionalSignatureNodes;
			}
			long netFxSecurityRegistryValue = Utils.GetNetFxSecurityRegistryValue("SignedXmlAllowAdditionalSignatureNodes", 0L);
			bool flag = netFxSecurityRegistryValue != 0L;
			Utils.s_allowAdditionalSignatureNodes = flag;
			Thread.MemoryBarrier();
			Utils.s_readAllowAdditionalSignatureNodes = true;
			return Utils.s_allowAdditionalSignatureNodes;
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x00012034 File Offset: 0x00010234
		[SecuritySafeCritical]
		[RegistryPermission(SecurityAction.Assert, Unrestricted = true)]
		internal static bool GetSkipSignatureAttributeEnforcement()
		{
			if (Utils.s_readSkipSignatureAttributeEnforcement)
			{
				return Utils.s_skipSignatureAttributeEnforcement;
			}
			long netFxSecurityRegistryValue = Utils.GetNetFxSecurityRegistryValue("SignedXmlSkipSignatureAttributeEnforcement", 0L);
			bool flag = netFxSecurityRegistryValue != 0L;
			Utils.s_skipSignatureAttributeEnforcement = flag;
			Thread.MemoryBarrier();
			Utils.s_readSkipSignatureAttributeEnforcement = true;
			return Utils.s_skipSignatureAttributeEnforcement;
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00012077 File Offset: 0x00010277
		internal static bool VerifyAttributes(XmlElement element, string expectedAttrName)
		{
			string[] array;
			if (expectedAttrName != null)
			{
				(array = new string[1])[0] = expectedAttrName;
			}
			else
			{
				array = null;
			}
			return Utils.VerifyAttributes(element, array);
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x00012090 File Offset: 0x00010290
		internal static bool VerifyAttributes(XmlElement element, string[] expectedAttrNames)
		{
			if (!Utils.GetSkipSignatureAttributeEnforcement())
			{
				foreach (object obj in element.Attributes)
				{
					XmlAttribute xmlAttribute = (XmlAttribute)obj;
					bool flag = xmlAttribute.Name == "xmlns" || xmlAttribute.Name.StartsWith("xmlns:") || xmlAttribute.Name == "xml:space" || xmlAttribute.Name == "xml:lang" || xmlAttribute.Name == "xml:base";
					int num = 0;
					while (!flag && expectedAttrNames != null && num < expectedAttrNames.Length)
					{
						flag = xmlAttribute.Name == expectedAttrNames[num];
						num++;
					}
					if (!flag)
					{
						return false;
					}
				}
				return true;
			}
			return true;
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x00012180 File Offset: 0x00010380
		[SecuritySafeCritical]
		[RegistryPermission(SecurityAction.Assert, Unrestricted = true)]
		internal static bool GetAllowBareTypeReference()
		{
			if (Utils.s_readAllowBareTypeReference)
			{
				return Utils.s_allowBareTypeReference;
			}
			long netFxSecurityRegistryValue = Utils.GetNetFxSecurityRegistryValue("CryptoXmlAllowBareTypeReference", 0L);
			bool flag = netFxSecurityRegistryValue != 0L;
			Utils.s_allowBareTypeReference = flag;
			Thread.MemoryBarrier();
			Utils.s_readAllowBareTypeReference = true;
			return Utils.s_allowBareTypeReference;
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x000121C4 File Offset: 0x000103C4
		[SecuritySafeCritical]
		[RegistryPermission(SecurityAction.Assert, Unrestricted = true)]
		internal static bool GetLeaveCipherValueUnchecked()
		{
			if (Utils.s_readLeaveCipherValueUnchecked)
			{
				return Utils.s_leaveCipherValueUnchecked;
			}
			long netFxSecurityRegistryValue = Utils.GetNetFxSecurityRegistryValue("EncryptedXmlLeaveCipherValueUnchecked", 0L);
			bool flag = netFxSecurityRegistryValue != 0L;
			Utils.s_leaveCipherValueUnchecked = flag;
			Thread.MemoryBarrier();
			Utils.s_readLeaveCipherValueUnchecked = true;
			return Utils.s_leaveCipherValueUnchecked;
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x00012208 File Offset: 0x00010408
		internal static T CreateFromName<T>(string key) where T : class
		{
			if (Utils.GetAllowBareTypeReference())
			{
				return CryptoConfig.CreateFromName(key) as T;
			}
			T t;
			if (key == null || key.IndexOfAny(Utils.s_invalidChars) >= 0)
			{
				t = default(T);
				return t;
			}
			try
			{
				t = CryptoConfig.CreateFromName(key) as T;
			}
			catch (Exception)
			{
				t = default(T);
			}
			return t;
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x0001227C File Offset: 0x0001047C
		private static long GetNetFxSecurityRegistryValue(string regValueName, long defaultValue)
		{
			try
			{
				using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\.NETFramework\\Security", false))
				{
					if (registryKey != null)
					{
						object value = registryKey.GetValue(regValueName);
						if (value != null)
						{
							RegistryValueKind valueKind = registryKey.GetValueKind(regValueName);
							if (valueKind == RegistryValueKind.DWord || valueKind == RegistryValueKind.QWord)
							{
								return Convert.ToInt64(value, CultureInfo.InvariantCulture);
							}
						}
					}
				}
			}
			catch (SecurityException)
			{
			}
			return defaultValue;
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x000122F8 File Offset: 0x000104F8
		internal static XmlDocument PreProcessDocumentInput(XmlDocument document, XmlResolver xmlResolver, string baseUri)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			MyXmlDocument myXmlDocument = new MyXmlDocument();
			myXmlDocument.PreserveWhitespace = document.PreserveWhitespace;
			using (TextReader textReader = new StringReader(document.OuterXml))
			{
				XmlReader xmlReader = XmlReader.Create(textReader, new XmlReaderSettings
				{
					XmlResolver = xmlResolver,
					DtdProcessing = DtdProcessing.Parse,
					MaxCharactersFromEntities = Utils.GetMaxCharactersFromEntities(),
					MaxCharactersInDocument = Utils.GetMaxCharactersInDocument()
				}, baseUri);
				myXmlDocument.Load(xmlReader);
			}
			return myXmlDocument;
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x00012388 File Offset: 0x00010588
		internal static XmlDocument PreProcessElementInput(XmlElement elem, XmlResolver xmlResolver, string baseUri)
		{
			if (elem == null)
			{
				throw new ArgumentNullException("elem");
			}
			MyXmlDocument myXmlDocument = new MyXmlDocument();
			myXmlDocument.PreserveWhitespace = true;
			using (TextReader textReader = new StringReader(elem.OuterXml))
			{
				XmlReader xmlReader = XmlReader.Create(textReader, new XmlReaderSettings
				{
					XmlResolver = xmlResolver,
					DtdProcessing = DtdProcessing.Parse,
					MaxCharactersFromEntities = Utils.GetMaxCharactersFromEntities(),
					MaxCharactersInDocument = Utils.GetMaxCharactersInDocument()
				}, baseUri);
				myXmlDocument.Load(xmlReader);
			}
			return myXmlDocument;
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x00012414 File Offset: 0x00010614
		internal static XmlDocument DiscardComments(XmlDocument document)
		{
			XmlNodeList xmlNodeList = document.SelectNodes("//comment()");
			if (xmlNodeList != null)
			{
				foreach (object obj in xmlNodeList)
				{
					XmlNode xmlNode = (XmlNode)obj;
					xmlNode.ParentNode.RemoveChild(xmlNode);
				}
			}
			return document;
		}

		// Token: 0x060003CA RID: 970 RVA: 0x00012480 File Offset: 0x00010680
		internal static XmlNodeList AllDescendantNodes(XmlNode node, bool includeComments)
		{
			CanonicalXmlNodeList canonicalXmlNodeList = new CanonicalXmlNodeList();
			CanonicalXmlNodeList canonicalXmlNodeList2 = new CanonicalXmlNodeList();
			CanonicalXmlNodeList canonicalXmlNodeList3 = new CanonicalXmlNodeList();
			CanonicalXmlNodeList canonicalXmlNodeList4 = new CanonicalXmlNodeList();
			int num = 0;
			canonicalXmlNodeList2.Add(node);
			do
			{
				XmlNode xmlNode = canonicalXmlNodeList2[num];
				XmlNodeList childNodes = xmlNode.ChildNodes;
				if (childNodes != null)
				{
					foreach (object obj in childNodes)
					{
						XmlNode xmlNode2 = (XmlNode)obj;
						if (includeComments || !(xmlNode2 is XmlComment))
						{
							canonicalXmlNodeList2.Add(xmlNode2);
						}
					}
				}
				XmlAttributeCollection attributes = xmlNode.Attributes;
				if (attributes != null)
				{
					foreach (object obj2 in xmlNode.Attributes)
					{
						XmlNode xmlNode3 = (XmlNode)obj2;
						if (xmlNode3.LocalName == "xmlns" || xmlNode3.Prefix == "xmlns")
						{
							canonicalXmlNodeList4.Add(xmlNode3);
						}
						else
						{
							canonicalXmlNodeList3.Add(xmlNode3);
						}
					}
				}
				num++;
			}
			while (num < canonicalXmlNodeList2.Count);
			foreach (object obj3 in canonicalXmlNodeList2)
			{
				XmlNode xmlNode4 = (XmlNode)obj3;
				canonicalXmlNodeList.Add(xmlNode4);
			}
			foreach (object obj4 in canonicalXmlNodeList3)
			{
				XmlNode xmlNode5 = (XmlNode)obj4;
				canonicalXmlNodeList.Add(xmlNode5);
			}
			foreach (object obj5 in canonicalXmlNodeList4)
			{
				XmlNode xmlNode6 = (XmlNode)obj5;
				canonicalXmlNodeList.Add(xmlNode6);
			}
			return canonicalXmlNodeList;
		}

		// Token: 0x060003CB RID: 971 RVA: 0x000126B4 File Offset: 0x000108B4
		internal static bool NodeInList(XmlNode node, XmlNodeList nodeList)
		{
			foreach (object obj in nodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode == node)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060003CC RID: 972 RVA: 0x0001270C File Offset: 0x0001090C
		internal static string GetIdFromLocalUri(string uri, out bool discardComments)
		{
			string text = uri.Substring(1);
			discardComments = true;
			if (text.StartsWith("xpointer(id(", StringComparison.Ordinal))
			{
				int num = text.IndexOf("id(", StringComparison.Ordinal);
				int num2 = text.IndexOf(")", StringComparison.Ordinal);
				if (num2 < 0 || num2 < num + 3)
				{
					throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_InvalidReference"));
				}
				text = text.Substring(num + 3, num2 - num - 3);
				text = text.Replace("'", "");
				text = text.Replace("\"", "");
				discardComments = false;
			}
			return text;
		}

		// Token: 0x060003CD RID: 973 RVA: 0x0001279C File Offset: 0x0001099C
		internal static string ExtractIdFromLocalUri(string uri)
		{
			string text = uri.Substring(1);
			if (text.StartsWith("xpointer(id(", StringComparison.Ordinal))
			{
				int num = text.IndexOf("id(", StringComparison.Ordinal);
				int num2 = text.IndexOf(")", StringComparison.Ordinal);
				if (num2 < 0 || num2 < num + 3)
				{
					throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_InvalidReference"));
				}
				text = text.Substring(num + 3, num2 - num - 3);
				text = text.Replace("'", "");
				text = text.Replace("\"", "");
			}
			return text;
		}

		// Token: 0x060003CE RID: 974 RVA: 0x00012828 File Offset: 0x00010A28
		internal static void RemoveAllChildren(XmlElement inputElement)
		{
			XmlNode nextSibling;
			for (XmlNode xmlNode = inputElement.FirstChild; xmlNode != null; xmlNode = nextSibling)
			{
				nextSibling = xmlNode.NextSibling;
				inputElement.RemoveChild(xmlNode);
			}
		}

		// Token: 0x060003CF RID: 975 RVA: 0x00012854 File Offset: 0x00010A54
		internal static long Pump(Stream input, Stream output)
		{
			MemoryStream memoryStream = input as MemoryStream;
			if (memoryStream != null && memoryStream.Position == 0L)
			{
				memoryStream.WriteTo(output);
				return memoryStream.Length;
			}
			byte[] array = new byte[4096];
			long num = 0L;
			int num2;
			while ((num2 = input.Read(array, 0, 4096)) > 0)
			{
				output.Write(array, 0, num2);
				num += (long)num2;
			}
			return num;
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x000128B4 File Offset: 0x00010AB4
		internal static Hashtable TokenizePrefixListString(string s)
		{
			Hashtable hashtable = new Hashtable();
			if (s != null)
			{
				string[] array = s.Split(null);
				foreach (string text in array)
				{
					if (text.Equals("#default"))
					{
						hashtable.Add(string.Empty, true);
					}
					else if (text.Length > 0)
					{
						hashtable.Add(text, true);
					}
				}
			}
			return hashtable;
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x00012924 File Offset: 0x00010B24
		internal static string EscapeWhitespaceData(string data)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(data);
			Utils.SBReplaceCharWithString(stringBuilder, '\r', "&#xD;");
			return stringBuilder.ToString();
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x00012954 File Offset: 0x00010B54
		internal static string EscapeTextData(string data)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(data);
			stringBuilder.Replace("&", "&amp;");
			stringBuilder.Replace("<", "&lt;");
			stringBuilder.Replace(">", "&gt;");
			Utils.SBReplaceCharWithString(stringBuilder, '\r', "&#xD;");
			return stringBuilder.ToString();
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x000129B5 File Offset: 0x00010BB5
		internal static string EscapeCData(string data)
		{
			return Utils.EscapeTextData(data);
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x000129C0 File Offset: 0x00010BC0
		internal static string EscapeAttributeValue(string value)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(value);
			stringBuilder.Replace("&", "&amp;");
			stringBuilder.Replace("<", "&lt;");
			stringBuilder.Replace("\"", "&quot;");
			Utils.SBReplaceCharWithString(stringBuilder, '\t', "&#x9;");
			Utils.SBReplaceCharWithString(stringBuilder, '\n', "&#xA;");
			Utils.SBReplaceCharWithString(stringBuilder, '\r', "&#xD;");
			return stringBuilder.ToString();
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x00012A3C File Offset: 0x00010C3C
		internal static XmlDocument GetOwnerDocument(XmlNodeList nodeList)
		{
			foreach (object obj in nodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.OwnerDocument != null)
				{
					return xmlNode.OwnerDocument;
				}
			}
			return null;
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x00012AA0 File Offset: 0x00010CA0
		internal static void AddNamespaces(XmlElement elem, CanonicalXmlNodeList namespaces)
		{
			if (namespaces != null)
			{
				foreach (object obj in namespaces)
				{
					XmlNode xmlNode = (XmlNode)obj;
					string text = ((xmlNode.Prefix.Length > 0) ? (xmlNode.Prefix + ":" + xmlNode.LocalName) : xmlNode.LocalName);
					if (!elem.HasAttribute(text) && (!text.Equals("xmlns") || elem.Prefix.Length != 0))
					{
						XmlAttribute xmlAttribute = elem.OwnerDocument.CreateAttribute(text);
						xmlAttribute.Value = xmlNode.Value;
						elem.SetAttributeNode(xmlAttribute);
					}
				}
			}
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x00012B6C File Offset: 0x00010D6C
		internal static void AddNamespaces(XmlElement elem, Hashtable namespaces)
		{
			if (namespaces != null)
			{
				foreach (object obj in namespaces.Keys)
				{
					string text = (string)obj;
					if (!elem.HasAttribute(text))
					{
						XmlAttribute xmlAttribute = elem.OwnerDocument.CreateAttribute(text);
						xmlAttribute.Value = namespaces[text] as string;
						elem.SetAttributeNode(xmlAttribute);
					}
				}
			}
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x00012BF4 File Offset: 0x00010DF4
		internal static CanonicalXmlNodeList GetPropagatedAttributes(XmlElement elem)
		{
			if (elem == null)
			{
				return null;
			}
			CanonicalXmlNodeList canonicalXmlNodeList = new CanonicalXmlNodeList();
			XmlNode xmlNode = elem;
			if (xmlNode == null)
			{
				return null;
			}
			bool flag = true;
			while (xmlNode != null)
			{
				XmlElement xmlElement = xmlNode as XmlElement;
				if (xmlElement == null)
				{
					xmlNode = xmlNode.ParentNode;
				}
				else
				{
					if (!Utils.IsCommittedNamespace(xmlElement, xmlElement.Prefix, xmlElement.NamespaceURI) && !Utils.IsRedundantNamespace(xmlElement, xmlElement.Prefix, xmlElement.NamespaceURI))
					{
						string text = ((xmlElement.Prefix.Length > 0) ? ("xmlns:" + xmlElement.Prefix) : "xmlns");
						XmlAttribute xmlAttribute = elem.OwnerDocument.CreateAttribute(text);
						xmlAttribute.Value = xmlElement.NamespaceURI;
						canonicalXmlNodeList.Add(xmlAttribute);
					}
					if (xmlElement.HasAttributes)
					{
						XmlAttributeCollection attributes = xmlElement.Attributes;
						foreach (object obj in attributes)
						{
							XmlAttribute xmlAttribute2 = (XmlAttribute)obj;
							if (flag && xmlAttribute2.LocalName == "xmlns")
							{
								XmlAttribute xmlAttribute3 = elem.OwnerDocument.CreateAttribute("xmlns");
								xmlAttribute3.Value = xmlAttribute2.Value;
								canonicalXmlNodeList.Add(xmlAttribute3);
								flag = false;
							}
							else if (xmlAttribute2.Prefix == "xmlns" || xmlAttribute2.Prefix == "xml")
							{
								canonicalXmlNodeList.Add(xmlAttribute2);
							}
							else if (xmlAttribute2.NamespaceURI.Length > 0 && !Utils.IsCommittedNamespace(xmlElement, xmlAttribute2.Prefix, xmlAttribute2.NamespaceURI) && !Utils.IsRedundantNamespace(xmlElement, xmlAttribute2.Prefix, xmlAttribute2.NamespaceURI))
							{
								string text2 = ((xmlAttribute2.Prefix.Length > 0) ? ("xmlns:" + xmlAttribute2.Prefix) : "xmlns");
								XmlAttribute xmlAttribute4 = elem.OwnerDocument.CreateAttribute(text2);
								xmlAttribute4.Value = xmlAttribute2.NamespaceURI;
								canonicalXmlNodeList.Add(xmlAttribute4);
							}
						}
					}
					xmlNode = xmlNode.ParentNode;
				}
			}
			return canonicalXmlNodeList;
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x00012E24 File Offset: 0x00011024
		internal static byte[] ConvertIntToByteArray(int dwInput)
		{
			byte[] array = new byte[8];
			int num = 0;
			if (dwInput == 0)
			{
				return new byte[1];
			}
			int i = dwInput;
			while (i > 0)
			{
				int num2 = i % 256;
				array[num] = (byte)num2;
				i = (i - num2) / 256;
				num++;
			}
			byte[] array2 = new byte[num];
			for (int j = 0; j < num; j++)
			{
				array2[j] = array[num - j - 1];
			}
			return array2;
		}

		// Token: 0x060003DA RID: 986 RVA: 0x00012E90 File Offset: 0x00011090
		internal static int GetHexArraySize(byte[] hex)
		{
			int num = hex.Length;
			while (num-- > 0 && hex[num] == 0)
			{
			}
			return num + 1;
		}

		// Token: 0x060003DB RID: 987 RVA: 0x00012EB4 File Offset: 0x000110B4
		[SecuritySafeCritical]
		internal static X509Certificate2Collection BuildBagOfCerts(KeyInfoX509Data keyInfoX509Data, CertUsageType certUsageType)
		{
			X509Certificate2Collection x509Certificate2Collection = new X509Certificate2Collection();
			ArrayList arrayList = ((certUsageType == CertUsageType.Decryption) ? new ArrayList() : null);
			if (keyInfoX509Data.Certificates != null)
			{
				foreach (object obj in keyInfoX509Data.Certificates)
				{
					X509Certificate2 x509Certificate = (X509Certificate2)obj;
					if (certUsageType != CertUsageType.Verification)
					{
						if (certUsageType == CertUsageType.Decryption)
						{
							arrayList.Add(new X509IssuerSerial(x509Certificate.IssuerName.Name, x509Certificate.SerialNumber));
						}
					}
					else
					{
						x509Certificate2Collection.Add(x509Certificate);
					}
				}
			}
			if (keyInfoX509Data.SubjectNames == null && keyInfoX509Data.IssuerSerials == null && keyInfoX509Data.SubjectKeyIds == null && arrayList == null)
			{
				return x509Certificate2Collection;
			}
			StorePermission storePermission = new StorePermission(StorePermissionFlags.OpenStore);
			storePermission.Assert();
			X509Store[] array = new X509Store[2];
			string text = ((certUsageType == CertUsageType.Verification) ? "AddressBook" : "My");
			array[0] = new X509Store(text, StoreLocation.CurrentUser);
			array[1] = new X509Store(text, StoreLocation.LocalMachine);
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] != null)
				{
					X509Certificate2Collection x509Certificate2Collection2 = null;
					try
					{
						array[i].Open(OpenFlags.OpenExistingOnly);
						x509Certificate2Collection2 = array[i].Certificates;
						array[i].Close();
						if (keyInfoX509Data.SubjectNames != null)
						{
							foreach (object obj2 in keyInfoX509Data.SubjectNames)
							{
								string text2 = (string)obj2;
								x509Certificate2Collection2 = x509Certificate2Collection2.Find(X509FindType.FindBySubjectDistinguishedName, text2, false);
							}
						}
						if (keyInfoX509Data.IssuerSerials != null)
						{
							foreach (object obj3 in keyInfoX509Data.IssuerSerials)
							{
								X509IssuerSerial x509IssuerSerial = (X509IssuerSerial)obj3;
								x509Certificate2Collection2 = x509Certificate2Collection2.Find(X509FindType.FindByIssuerDistinguishedName, x509IssuerSerial.IssuerName, false);
								x509Certificate2Collection2 = x509Certificate2Collection2.Find(X509FindType.FindBySerialNumber, x509IssuerSerial.SerialNumber, false);
							}
						}
						if (keyInfoX509Data.SubjectKeyIds != null)
						{
							foreach (object obj4 in keyInfoX509Data.SubjectKeyIds)
							{
								byte[] array2 = (byte[])obj4;
								string text3 = X509Utils.EncodeHexString(array2);
								x509Certificate2Collection2 = x509Certificate2Collection2.Find(X509FindType.FindBySubjectKeyIdentifier, text3, false);
							}
						}
						if (arrayList != null)
						{
							foreach (object obj5 in arrayList)
							{
								X509IssuerSerial x509IssuerSerial2 = (X509IssuerSerial)obj5;
								x509Certificate2Collection2 = x509Certificate2Collection2.Find(X509FindType.FindByIssuerDistinguishedName, x509IssuerSerial2.IssuerName, false);
								x509Certificate2Collection2 = x509Certificate2Collection2.Find(X509FindType.FindBySerialNumber, x509IssuerSerial2.SerialNumber, false);
							}
						}
					}
					catch (CryptographicException)
					{
					}
					if (x509Certificate2Collection2 != null)
					{
						x509Certificate2Collection.AddRange(x509Certificate2Collection2);
					}
				}
			}
			return x509Certificate2Collection;
		}

		// Token: 0x0400048D RID: 1165
		private static int? xmlDsigSearchDepth = null;

		// Token: 0x0400048E RID: 1166
		private static long? maxCharactersFromEntities = null;

		// Token: 0x0400048F RID: 1167
		private static bool s_readMaxCharactersInDocument = false;

		// Token: 0x04000490 RID: 1168
		private static long s_maxCharactersInDocument = 0L;

		// Token: 0x04000491 RID: 1169
		private static bool? s_allowAmbiguousReferenceTarget = null;

		// Token: 0x04000492 RID: 1170
		private static bool? s_allowDetachedSignature = null;

		// Token: 0x04000493 RID: 1171
		private static bool s_readRequireNCNameIdentifier = false;

		// Token: 0x04000494 RID: 1172
		private static bool s_requireNCNameIdentifier = true;

		// Token: 0x04000495 RID: 1173
		private static bool s_readMaxTransformsPerReference = false;

		// Token: 0x04000496 RID: 1174
		private static long s_maxTransformsPerReference = 10L;

		// Token: 0x04000497 RID: 1175
		private static bool s_readMaxReferencesPerSignedInfo = false;

		// Token: 0x04000498 RID: 1176
		private static long s_maxReferencesPerSignedInfo = 100L;

		// Token: 0x04000499 RID: 1177
		private static bool s_readAllowAdditionalSignatureNodes = false;

		// Token: 0x0400049A RID: 1178
		private static bool s_allowAdditionalSignatureNodes = false;

		// Token: 0x0400049B RID: 1179
		private static bool s_readSkipSignatureAttributeEnforcement = false;

		// Token: 0x0400049C RID: 1180
		private static bool s_skipSignatureAttributeEnforcement = false;

		// Token: 0x0400049D RID: 1181
		private static bool s_readAllowBareTypeReference = false;

		// Token: 0x0400049E RID: 1182
		private static bool s_allowBareTypeReference = false;

		// Token: 0x0400049F RID: 1183
		private static bool s_readLeaveCipherValueUnchecked = false;

		// Token: 0x040004A0 RID: 1184
		private static bool s_leaveCipherValueUnchecked = false;

		// Token: 0x040004A1 RID: 1185
		private static readonly char[] s_invalidChars = new char[] { ',', '`', '[', '*', '&' };
	}
}
