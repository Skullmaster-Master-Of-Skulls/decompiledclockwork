using System;
using System.Configuration;
using System.Globalization;
using System.Text;
using System.Web.Util;
using System.Xml;

namespace System.Web.Configuration
{
	// Token: 0x020006E8 RID: 1768
	internal static class HandlerBase
	{
		// Token: 0x060054F5 RID: 21749 RVA: 0x00128F00 File Offset: 0x00127100
		private static XmlNode GetAndRemoveAttribute(XmlNode node, string attrib, bool fRequired)
		{
			XmlNode xmlNode = node.Attributes.RemoveNamedItem(attrib);
			if (fRequired && xmlNode == null)
			{
				throw new ConfigurationErrorsException(SR.GetString("Missing_required_attribute", new object[] { attrib, node.Name }), node);
			}
			return xmlNode;
		}

		// Token: 0x060054F6 RID: 21750 RVA: 0x00128F48 File Offset: 0x00127148
		private static XmlNode GetAndRemoveStringAttributeInternal(XmlNode node, string attrib, bool fRequired, ref string val)
		{
			XmlNode andRemoveAttribute = HandlerBase.GetAndRemoveAttribute(node, attrib, fRequired);
			if (andRemoveAttribute != null)
			{
				val = andRemoveAttribute.Value;
			}
			return andRemoveAttribute;
		}

		// Token: 0x060054F7 RID: 21751 RVA: 0x00128F6A File Offset: 0x0012716A
		internal static XmlNode GetAndRemoveStringAttribute(XmlNode node, string attrib, ref string val)
		{
			return HandlerBase.GetAndRemoveStringAttributeInternal(node, attrib, false, ref val);
		}

		// Token: 0x060054F8 RID: 21752 RVA: 0x00128F75 File Offset: 0x00127175
		internal static XmlNode GetAndRemoveRequiredStringAttribute(XmlNode node, string attrib, ref string val)
		{
			return HandlerBase.GetAndRemoveStringAttributeInternal(node, attrib, true, ref val);
		}

		// Token: 0x060054F9 RID: 21753 RVA: 0x00128F80 File Offset: 0x00127180
		internal static XmlNode GetAndRemoveNonEmptyStringAttribute(XmlNode node, string attrib, ref string val)
		{
			return HandlerBase.GetAndRemoveNonEmptyStringAttributeInternal(node, attrib, false, ref val);
		}

		// Token: 0x060054FA RID: 21754 RVA: 0x00128F8B File Offset: 0x0012718B
		internal static XmlNode GetAndRemoveRequiredNonEmptyStringAttribute(XmlNode node, string attrib, ref string val)
		{
			return HandlerBase.GetAndRemoveNonEmptyStringAttributeInternal(node, attrib, true, ref val);
		}

		// Token: 0x060054FB RID: 21755 RVA: 0x00128F98 File Offset: 0x00127198
		private static XmlNode GetAndRemoveNonEmptyStringAttributeInternal(XmlNode node, string attrib, bool fRequired, ref string val)
		{
			XmlNode andRemoveStringAttributeInternal = HandlerBase.GetAndRemoveStringAttributeInternal(node, attrib, fRequired, ref val);
			if (andRemoveStringAttributeInternal != null && val.Length == 0)
			{
				throw new ConfigurationErrorsException(SR.GetString("Empty_attribute", new object[] { attrib }), andRemoveStringAttributeInternal);
			}
			return andRemoveStringAttributeInternal;
		}

		// Token: 0x060054FC RID: 21756 RVA: 0x00128FD8 File Offset: 0x001271D8
		private static XmlNode GetAndRemoveBooleanAttributeInternal(XmlNode node, string attrib, bool fRequired, ref bool val)
		{
			XmlNode andRemoveAttribute = HandlerBase.GetAndRemoveAttribute(node, attrib, fRequired);
			if (andRemoveAttribute != null)
			{
				if (andRemoveAttribute.Value == "true")
				{
					val = true;
				}
				else
				{
					if (!(andRemoveAttribute.Value == "false"))
					{
						throw new ConfigurationErrorsException(SR.GetString("Invalid_boolean_attribute", new object[] { andRemoveAttribute.Name }), andRemoveAttribute);
					}
					val = false;
				}
			}
			return andRemoveAttribute;
		}

		// Token: 0x060054FD RID: 21757 RVA: 0x00129040 File Offset: 0x00127240
		internal static XmlNode GetAndRemoveBooleanAttribute(XmlNode node, string attrib, ref bool val)
		{
			return HandlerBase.GetAndRemoveBooleanAttributeInternal(node, attrib, false, ref val);
		}

		// Token: 0x060054FE RID: 21758 RVA: 0x0012904C File Offset: 0x0012724C
		private static XmlNode GetAndRemoveIntegerAttributeInternal(XmlNode node, string attrib, bool fRequired, ref int val)
		{
			XmlNode andRemoveAttribute = HandlerBase.GetAndRemoveAttribute(node, attrib, fRequired);
			if (andRemoveAttribute != null)
			{
				if (andRemoveAttribute.Value.Trim() != andRemoveAttribute.Value)
				{
					throw new ConfigurationErrorsException(SR.GetString("Invalid_integer_attribute", new object[] { andRemoveAttribute.Name }), andRemoveAttribute);
				}
				try
				{
					val = int.Parse(andRemoveAttribute.Value, CultureInfo.InvariantCulture);
				}
				catch (Exception ex)
				{
					throw new ConfigurationErrorsException(SR.GetString("Invalid_integer_attribute", new object[] { andRemoveAttribute.Name }), ex, andRemoveAttribute);
				}
			}
			return andRemoveAttribute;
		}

		// Token: 0x060054FF RID: 21759 RVA: 0x001290E8 File Offset: 0x001272E8
		private static XmlNode GetAndRemovePositiveAttributeInternal(XmlNode node, string attrib, bool fRequired, ref int val)
		{
			XmlNode andRemoveIntegerAttributeInternal = HandlerBase.GetAndRemoveIntegerAttributeInternal(node, attrib, fRequired, ref val);
			if (andRemoveIntegerAttributeInternal != null && val <= 0)
			{
				throw new ConfigurationErrorsException(SR.GetString("Invalid_positive_integer_attribute", new object[] { attrib }), andRemoveIntegerAttributeInternal);
			}
			return andRemoveIntegerAttributeInternal;
		}

		// Token: 0x06005500 RID: 21760 RVA: 0x00129123 File Offset: 0x00127323
		internal static XmlNode GetAndRemovePositiveIntegerAttribute(XmlNode node, string attrib, ref int val)
		{
			return HandlerBase.GetAndRemovePositiveAttributeInternal(node, attrib, false, ref val);
		}

		// Token: 0x06005501 RID: 21761 RVA: 0x00129130 File Offset: 0x00127330
		private static XmlNode GetAndRemoveTypeAttributeInternal(XmlNode node, string attrib, bool fRequired, ref Type val)
		{
			XmlNode andRemoveAttribute = HandlerBase.GetAndRemoveAttribute(node, attrib, fRequired);
			if (andRemoveAttribute != null)
			{
				val = ConfigUtil.GetType(andRemoveAttribute.Value, andRemoveAttribute);
			}
			return andRemoveAttribute;
		}

		// Token: 0x06005502 RID: 21762 RVA: 0x00129158 File Offset: 0x00127358
		internal static XmlNode GetAndRemoveTypeAttribute(XmlNode node, string attrib, ref Type val)
		{
			return HandlerBase.GetAndRemoveTypeAttributeInternal(node, attrib, false, ref val);
		}

		// Token: 0x06005503 RID: 21763 RVA: 0x00129164 File Offset: 0x00127364
		internal static void CheckForbiddenAttribute(XmlNode node, string attrib)
		{
			XmlAttribute xmlAttribute = node.Attributes[attrib];
			if (xmlAttribute != null)
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_base_unrecognized_attribute", new object[] { attrib }), xmlAttribute);
			}
		}

		// Token: 0x06005504 RID: 21764 RVA: 0x0012919C File Offset: 0x0012739C
		internal static void CheckForUnrecognizedAttributes(XmlNode node)
		{
			if (node.Attributes.Count != 0)
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_base_unrecognized_attribute", new object[] { node.Attributes[0].Name }), node.Attributes[0]);
			}
		}

		// Token: 0x06005505 RID: 21765 RVA: 0x001291EC File Offset: 0x001273EC
		internal static string RemoveAttribute(XmlNode node, string name)
		{
			XmlNode xmlNode = node.Attributes.RemoveNamedItem(name);
			if (xmlNode != null)
			{
				return xmlNode.Value;
			}
			return null;
		}

		// Token: 0x06005506 RID: 21766 RVA: 0x00129211 File Offset: 0x00127411
		internal static string RemoveRequiredAttribute(XmlNode node, string name)
		{
			return HandlerBase.RemoveRequiredAttribute(node, name, false);
		}

		// Token: 0x06005507 RID: 21767 RVA: 0x0012921C File Offset: 0x0012741C
		internal static string RemoveRequiredAttribute(XmlNode node, string name, bool allowEmpty)
		{
			XmlNode xmlNode = node.Attributes.RemoveNamedItem(name);
			if (xmlNode == null)
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_base_required_attribute_missing", new object[] { name }), node);
			}
			if (xmlNode.Value.Length == 0 && !allowEmpty)
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_base_required_attribute_empty", new object[] { name }), node);
			}
			return xmlNode.Value;
		}

		// Token: 0x06005508 RID: 21768 RVA: 0x00129288 File Offset: 0x00127488
		internal static void CheckForNonCommentChildNodes(XmlNode node)
		{
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType != XmlNodeType.Comment)
				{
					throw new ConfigurationErrorsException(SR.GetString("Config_base_no_child_nodes"), xmlNode);
				}
			}
		}

		// Token: 0x06005509 RID: 21769 RVA: 0x001292F4 File Offset: 0x001274F4
		internal static void ThrowUnrecognizedElement(XmlNode node)
		{
			throw new ConfigurationErrorsException(SR.GetString("Config_base_unrecognized_element"), node);
		}

		// Token: 0x0600550A RID: 21770 RVA: 0x00129306 File Offset: 0x00127506
		internal static void CheckAssignableType(XmlNode node, Type baseType, Type type)
		{
			if (!baseType.IsAssignableFrom(type))
			{
				throw new ConfigurationErrorsException(SR.GetString("Type_doesnt_inherit_from_type", new object[] { type.FullName, baseType.FullName }), node);
			}
		}

		// Token: 0x0600550B RID: 21771 RVA: 0x0012933A File Offset: 0x0012753A
		internal static void CheckAssignableType(string filename, int lineNumber, Type baseType, Type type)
		{
			if (!baseType.IsAssignableFrom(type))
			{
				throw new ConfigurationErrorsException(SR.GetString("Type_doesnt_inherit_from_type", new object[] { type.FullName, baseType.FullName }), filename, lineNumber);
			}
		}

		// Token: 0x0600550C RID: 21772 RVA: 0x0012936F File Offset: 0x0012756F
		internal static bool IsServerConfiguration(object context)
		{
			return context is HttpConfigurationContext;
		}

		// Token: 0x0600550D RID: 21773 RVA: 0x0012937C File Offset: 0x0012757C
		internal static bool CheckAndReadRegistryValue(ref string value, bool throwIfError)
		{
			if (value == null)
			{
				return true;
			}
			if (!StringUtil.StringStartsWithIgnoreCase(value, "registry:"))
			{
				return true;
			}
			StringBuilder stringBuilder = new StringBuilder(1024);
			if (UnsafeNativeMethods.GetCredentialFromRegistry(value, stringBuilder, 1024) == 0)
			{
				value = stringBuilder.ToString();
				return true;
			}
			if (throwIfError)
			{
				throw new ConfigurationErrorsException(SR.GetString("Invalid_registry_config"));
			}
			return false;
		}

		// Token: 0x0600550E RID: 21774 RVA: 0x001293DC File Offset: 0x001275DC
		internal static bool CheckAndReadConnectionString(ref string connectionString, bool throwIfError)
		{
			ConnectionStringSettings connectionStringSettings = RuntimeConfig.GetConfig().ConnectionStrings.ConnectionStrings[connectionString];
			if (connectionStringSettings != null && connectionStringSettings.ConnectionString != null && connectionStringSettings.ConnectionString.Length > 0)
			{
				connectionString = connectionStringSettings.ConnectionString;
			}
			return HandlerBase.CheckAndReadRegistryValue(ref connectionString, throwIfError);
		}
	}
}
