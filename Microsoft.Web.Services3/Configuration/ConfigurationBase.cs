using System;
using System.Collections;
using System.Configuration;
using System.Globalization;
using System.Xml;

namespace Microsoft.Web.Services3.Configuration
{
	// Token: 0x02000064 RID: 100
	internal class ConfigurationBase
	{
		// Token: 0x060003A3 RID: 931 RVA: 0x0000E773 File Offset: 0x0000D773
		private ConfigurationBase()
		{
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x0000E77C File Offset: 0x0000D77C
		public static bool CheckForChildElements(XmlNode node)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			if (node.HasChildNodes)
			{
				for (int i = 0; i < node.ChildNodes.Count; i++)
				{
					if (node.ChildNodes[i] is XmlElement)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x0000E7CC File Offset: 0x0000D7CC
		public static void CheckForChildNodes(XmlNode node)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode is XmlElement)
				{
					throw new ConfigurationErrorsException(SR.GetString("WSE021", new object[] { node.LocalName }), node);
				}
			}
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x0000E858 File Offset: 0x0000D858
		public static void CheckForDuplicateChildNodes(XmlNode node)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			XmlElement xmlElement = node as XmlElement;
			Hashtable hashtable = new Hashtable();
			foreach (object obj in xmlElement.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					if (hashtable.Contains(xmlNode.LocalName))
					{
						throw new ConfigurationErrorsException(SR.GetString("WSE001", new object[] { node.LocalName, xmlNode.LocalName }), node);
					}
					hashtable.Add(xmlNode.LocalName, xmlNode);
				}
			}
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x0000E91C File Offset: 0x0000D91C
		public static void CheckForUnrecognizedAttributes(XmlNode node)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			if (node.Attributes.Count != 0)
			{
				throw new ConfigurationErrorsException(SR.GetString("WSE022", new object[]
				{
					node.LocalName,
					node.Attributes[0].Name
				}), node);
			}
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x0000E97C File Offset: 0x0000D97C
		public static void ThrowIfElement(XmlNode node)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			if (node.NodeType == XmlNodeType.Element)
			{
				throw new ConfigurationErrorsException(SR.GetString("WSE028", new object[] { node.LocalName }), node);
			}
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x0000E9C4 File Offset: 0x0000D9C4
		public static void ThrowIfNotComment(XmlNode node)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			if (node.NodeType != XmlNodeType.Comment)
			{
				throw new ConfigurationErrorsException(SR.GetString("WSE028", new object[] { node.LocalName }), node);
			}
		}

		// Token: 0x060003AA RID: 938 RVA: 0x0000EA0C File Offset: 0x0000DA0C
		public static XmlNode GetAndRemoveAttribute(XmlNode node, string attrib, bool fRequired)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			XmlNode xmlNode = node.Attributes.RemoveNamedItem(attrib);
			if (fRequired && xmlNode == null)
			{
				throw new ConfigurationErrorsException(SR.GetString("WSE023", new object[] { node.LocalName, attrib }), node);
			}
			return xmlNode;
		}

		// Token: 0x060003AB RID: 939 RVA: 0x0000EA64 File Offset: 0x0000DA64
		public static XmlNode GetAndRemoveStringAttribute(XmlNode node, string attrib, bool fRequired, ref string val)
		{
			XmlNode andRemoveAttribute = ConfigurationBase.GetAndRemoveAttribute(node, attrib, fRequired);
			if (andRemoveAttribute != null)
			{
				val = andRemoveAttribute.Value;
			}
			return andRemoveAttribute;
		}

		// Token: 0x060003AC RID: 940 RVA: 0x0000EA88 File Offset: 0x0000DA88
		public static XmlNode GetAndRemoveIntegerAttribute(XmlNode node, string attrib, bool fRequired, ref int val)
		{
			XmlNode andRemoveAttribute = ConfigurationBase.GetAndRemoveAttribute(node, attrib, fRequired);
			if (andRemoveAttribute != null)
			{
				val = Convert.ToInt32(andRemoveAttribute.Value, CultureInfo.CurrentCulture);
			}
			return andRemoveAttribute;
		}

		// Token: 0x060003AD RID: 941 RVA: 0x0000EAB4 File Offset: 0x0000DAB4
		public static XmlNode GetAndRemoveBoolAttribute(XmlNode node, string attrib, bool fRequired, ref bool val)
		{
			XmlNode andRemoveAttribute = ConfigurationBase.GetAndRemoveAttribute(node, attrib, fRequired);
			if (andRemoveAttribute != null)
			{
				val = Convert.ToBoolean(andRemoveAttribute.Value, CultureInfo.CurrentCulture);
			}
			return andRemoveAttribute;
		}

		// Token: 0x060003AE RID: 942 RVA: 0x0000EAE0 File Offset: 0x0000DAE0
		protected static bool ImplementsInterface(Type type, Type interfaceType)
		{
			return Utility.ImplementsInterface(type, interfaceType);
		}
	}
}
