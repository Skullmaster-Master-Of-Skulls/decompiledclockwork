using System;
using System.Configuration;
using System.Threading;
using System.Web.Compilation;
using System.Web.Util;
using System.Xml;

namespace System.Web.Configuration
{
	// Token: 0x020006C6 RID: 1734
	internal class ConfigUtil
	{
		// Token: 0x060053BA RID: 21434 RVA: 0x000030B5 File Offset: 0x000012B5
		private ConfigUtil()
		{
		}

		// Token: 0x060053BB RID: 21435 RVA: 0x001261F8 File Offset: 0x001243F8
		internal static void CheckBaseType(Type expectedBaseType, Type userBaseType, string propertyName, ConfigurationElement configElement)
		{
			if (!expectedBaseType.IsAssignableFrom(userBaseType))
			{
				throw new ConfigurationErrorsException(SR.GetString("Invalid_type_to_inherit_from", new object[] { userBaseType.FullName, expectedBaseType.FullName }), configElement.ElementInformation.Properties[propertyName].Source, configElement.ElementInformation.Properties[propertyName].LineNumber);
			}
		}

		// Token: 0x060053BC RID: 21436 RVA: 0x00126264 File Offset: 0x00124464
		internal static Type GetType(string typeName, string propertyName, ConfigurationElement configElement, XmlNode node, bool checkAptcaBit, bool ignoreCase)
		{
			Type type;
			try
			{
				type = BuildManager.GetType(typeName, true, ignoreCase);
			}
			catch (Exception ex)
			{
				if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
				{
					throw;
				}
				if (node != null)
				{
					throw new ConfigurationErrorsException(ex.Message, ex, node);
				}
				if (configElement != null)
				{
					throw new ConfigurationErrorsException(ex.Message, ex, configElement.ElementInformation.Properties[propertyName].Source, configElement.ElementInformation.Properties[propertyName].LineNumber);
				}
				throw new ConfigurationErrorsException(ex.Message, ex);
			}
			if (checkAptcaBit)
			{
				if (node != null)
				{
					HttpRuntime.FailIfNoAPTCABit(type, node);
				}
				else
				{
					HttpRuntime.FailIfNoAPTCABit(type, (configElement != null) ? configElement.ElementInformation : null, propertyName);
				}
			}
			return type;
		}

		// Token: 0x060053BD RID: 21437 RVA: 0x00126328 File Offset: 0x00124528
		internal static Type GetType(string typeName, string propertyName, ConfigurationElement configElement)
		{
			return ConfigUtil.GetType(typeName, propertyName, configElement, true);
		}

		// Token: 0x060053BE RID: 21438 RVA: 0x00126333 File Offset: 0x00124533
		internal static Type GetType(string typeName, string propertyName, ConfigurationElement configElement, bool checkAptcaBit)
		{
			return ConfigUtil.GetType(typeName, propertyName, configElement, checkAptcaBit, false);
		}

		// Token: 0x060053BF RID: 21439 RVA: 0x0012633F File Offset: 0x0012453F
		internal static Type GetType(string typeName, string propertyName, ConfigurationElement configElement, bool checkAptcaBit, bool ignoreCase)
		{
			return ConfigUtil.GetType(typeName, propertyName, configElement, null, checkAptcaBit, ignoreCase);
		}

		// Token: 0x060053C0 RID: 21440 RVA: 0x0012634D File Offset: 0x0012454D
		internal static Type GetType(string typeName, XmlNode node)
		{
			return ConfigUtil.GetType(typeName, node, false);
		}

		// Token: 0x060053C1 RID: 21441 RVA: 0x00126357 File Offset: 0x00124557
		internal static Type GetType(string typeName, XmlNode node, bool ignoreCase)
		{
			return ConfigUtil.GetType(typeName, null, null, node, true, ignoreCase);
		}

		// Token: 0x060053C2 RID: 21442 RVA: 0x00126364 File Offset: 0x00124564
		internal static void CheckAssignableType(Type baseType, Type type, ConfigurationElement configElement, string propertyName)
		{
			if (!baseType.IsAssignableFrom(type))
			{
				throw new ConfigurationErrorsException(SR.GetString("Type_doesnt_inherit_from_type", new object[] { type.FullName, baseType.FullName }), configElement.ElementInformation.Properties[propertyName].Source, configElement.ElementInformation.Properties[propertyName].LineNumber);
			}
		}

		// Token: 0x060053C3 RID: 21443 RVA: 0x001263D0 File Offset: 0x001245D0
		internal static void CheckAssignableType(Type baseType, Type baseType2, Type type, ConfigurationElement configElement, string propertyName)
		{
			if (!baseType.IsAssignableFrom(type) && !baseType2.IsAssignableFrom(type))
			{
				throw new ConfigurationErrorsException(SR.GetString("Type_doesnt_inherit_from_type", new object[] { type.FullName, baseType.FullName }), configElement.ElementInformation.Properties[propertyName].Source, configElement.ElementInformation.Properties[propertyName].LineNumber);
			}
		}

		// Token: 0x060053C4 RID: 21444 RVA: 0x00126445 File Offset: 0x00124645
		internal static bool IsTypeHandlerOrFactory(Type t)
		{
			return typeof(IHttpHandler).IsAssignableFrom(t) || typeof(IHttpHandlerFactory).IsAssignableFrom(t);
		}

		// Token: 0x060053C5 RID: 21445 RVA: 0x0012646B File Offset: 0x0012466B
		internal static ConfigurationErrorsException MakeConfigurationErrorsException(string message, Exception innerException = null, PropertyInformation configProperty = null)
		{
			return new ConfigurationErrorsException(message, innerException, (configProperty != null) ? configProperty.Source : null, (configProperty != null) ? configProperty.LineNumber : 0);
		}

		// Token: 0x060053C6 RID: 21446 RVA: 0x0012648C File Offset: 0x0012468C
		internal static void SetFX45DefaultValue(ConfigurationSection configSection, ConfigurationProperty property, object newDefaultValue)
		{
			if (BinaryCompatibility.Current.TargetsAtLeastFramework45 && !configSection.IsReadOnly())
			{
				PropertyInformation propertyInformation = configSection.ElementInformation.Properties[property.Name];
				if (propertyInformation.ValueOrigin == PropertyValueOrigin.Default)
				{
					try
					{
						propertyInformation.Value = newDefaultValue;
					}
					catch (ConfigurationErrorsException)
					{
					}
				}
			}
		}
	}
}
