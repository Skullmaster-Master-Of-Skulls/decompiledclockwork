using System;
using System.Collections;
using System.Configuration;
using System.Xml;

namespace System.Web.Configuration
{
	// Token: 0x02000738 RID: 1848
	internal class ProtocolsConfiguration
	{
		// Token: 0x06005930 RID: 22832 RVA: 0x00136FE8 File Offset: 0x001351E8
		internal ProtocolsConfiguration(XmlNode section)
		{
			HandlerBase.CheckForUnrecognizedAttributes(section);
			foreach (object obj in section.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (!this.IsIgnorableAlsoCheckForNonElement(xmlNode))
				{
					if (xmlNode.Name == "add")
					{
						string text = HandlerBase.RemoveRequiredAttribute(xmlNode, "id");
						string text2 = HandlerBase.RemoveRequiredAttribute(xmlNode, "processHandlerType");
						string text3 = HandlerBase.RemoveRequiredAttribute(xmlNode, "appDomainHandlerType");
						bool flag = true;
						HandlerBase.GetAndRemoveBooleanAttribute(xmlNode, "validate", ref flag);
						HandlerBase.CheckForUnrecognizedAttributes(xmlNode);
						HandlerBase.CheckForNonCommentChildNodes(xmlNode);
						try
						{
							this._protocolEntries[text] = new ProtocolsConfigurationEntry(text, text2, text3, flag, ConfigurationErrorsException.GetFilename(xmlNode), ConfigurationErrorsException.GetLineNumber(xmlNode));
							continue;
						}
						catch
						{
							continue;
						}
					}
					HandlerBase.ThrowUnrecognizedElement(xmlNode);
				}
			}
		}

		// Token: 0x06005931 RID: 22833 RVA: 0x001370F4 File Offset: 0x001352F4
		private bool IsIgnorableAlsoCheckForNonElement(XmlNode node)
		{
			if (node.NodeType == XmlNodeType.Comment || node.NodeType == XmlNodeType.Whitespace)
			{
				return true;
			}
			if (node.NodeType != XmlNodeType.Element)
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_base_elements_only"), node);
			}
			return false;
		}

		// Token: 0x04002F4C RID: 12108
		private Hashtable _protocolEntries = new Hashtable();
	}
}
