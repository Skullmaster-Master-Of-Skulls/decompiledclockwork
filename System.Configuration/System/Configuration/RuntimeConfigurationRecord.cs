using System;
using System.Configuration.Internal;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using System.Xml;

namespace System.Configuration
{
	// Token: 0x02000085 RID: 133
	internal sealed class RuntimeConfigurationRecord : BaseConfigurationRecord
	{
		// Token: 0x06000502 RID: 1282 RVA: 0x0001A4D0 File Offset: 0x000186D0
		internal static IInternalConfigRecord Create(InternalConfigRoot configRoot, IInternalConfigRecord parent, string configPath)
		{
			RuntimeConfigurationRecord runtimeConfigurationRecord = new RuntimeConfigurationRecord();
			runtimeConfigurationRecord.Init(configRoot, (BaseConfigurationRecord)parent, configPath, null);
			return runtimeConfigurationRecord;
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x000146F6 File Offset: 0x000128F6
		private RuntimeConfigurationRecord()
		{
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000504 RID: 1284 RVA: 0x0001A4F3 File Offset: 0x000186F3
		protected override SimpleBitVector32 ClassFlags
		{
			get
			{
				return RuntimeConfigurationRecord.RuntimeClassFlags;
			}
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x0001A4FA File Offset: 0x000186FA
		protected override object CreateSectionFactory(FactoryRecord factoryRecord)
		{
			return new RuntimeConfigurationRecord.RuntimeConfigurationFactory(this, factoryRecord);
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x0001A504 File Offset: 0x00018704
		protected override object CreateSection(bool inputIsTrusted, FactoryRecord factoryRecord, SectionRecord sectionRecord, SectionInput sectionInput, object parentConfig, ConfigXmlReader reader)
		{
			RuntimeConfigurationRecord.RuntimeConfigurationFactory runtimeConfigurationFactory = (RuntimeConfigurationRecord.RuntimeConfigurationFactory)factoryRecord.Factory;
			return runtimeConfigurationFactory.CreateSection(inputIsTrusted, this, factoryRecord, sectionRecord, sectionInput, parentConfig, reader);
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x0001A52F File Offset: 0x0001872F
		protected override object UseParentResult(string configKey, object parentResult, SectionRecord sectionRecord)
		{
			return parentResult;
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x0001A532 File Offset: 0x00018732
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		private object GetRuntimeObjectWithFullTrust(ConfigurationSection section)
		{
			return section.GetRuntimeObject();
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x0001A53C File Offset: 0x0001873C
		private object GetRuntimeObjectWithRestrictedPermissions(ConfigurationSection section)
		{
			bool flag = false;
			object runtimeObject;
			try
			{
				PermissionSet restrictedPermissions = base.GetRestrictedPermissions();
				if (restrictedPermissions != null)
				{
					restrictedPermissions.PermitOnly();
					flag = true;
				}
				runtimeObject = section.GetRuntimeObject();
			}
			finally
			{
				if (flag)
				{
					CodeAccessPermission.RevertPermitOnly();
				}
			}
			return runtimeObject;
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x0001A580 File Offset: 0x00018780
		protected override object GetRuntimeObject(object result)
		{
			ConfigurationSection configurationSection = result as ConfigurationSection;
			object obj;
			if (configurationSection == null)
			{
				obj = result;
			}
			else
			{
				try
				{
					using (base.Impersonate())
					{
						if (this._flags[8192])
						{
							obj = this.GetRuntimeObjectWithFullTrust(configurationSection);
						}
						else
						{
							obj = this.GetRuntimeObjectWithRestrictedPermissions(configurationSection);
						}
					}
				}
				catch (Exception ex)
				{
					throw new ConfigurationErrorsException(SR.GetString("Config_exception_in_config_section_handler", new object[] { configurationSection.SectionInformation.SectionName }), ex);
				}
			}
			return obj;
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x0001A618 File Offset: 0x00018818
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		protected override string CallHostDecryptSection(string encryptedXml, ProtectedConfigurationProvider protectionProvider, ProtectedConfigurationSection protectedConfig)
		{
			return base.CallHostDecryptSection(encryptedXml, protectionProvider, protectedConfig);
		}

		// Token: 0x040002E5 RID: 741
		private static readonly SimpleBitVector32 RuntimeClassFlags = new SimpleBitVector32(47);

		// Token: 0x020000D7 RID: 215
		private class RuntimeConfigurationFactory
		{
			// Token: 0x060007FC RID: 2044 RVA: 0x00020D19 File Offset: 0x0001EF19
			internal RuntimeConfigurationFactory(RuntimeConfigurationRecord configRecord, FactoryRecord factoryRecord)
			{
				if (factoryRecord.IsFromTrustedConfigRecord)
				{
					this.InitWithFullTrust(configRecord, factoryRecord);
					return;
				}
				this.InitWithRestrictedPermissions(configRecord, factoryRecord);
			}

			// Token: 0x060007FD RID: 2045 RVA: 0x00020D3C File Offset: 0x0001EF3C
			private void Init(RuntimeConfigurationRecord configRecord, FactoryRecord factoryRecord)
			{
				Type typeWithReflectionPermission = TypeUtil.GetTypeWithReflectionPermission(configRecord.Host, factoryRecord.FactoryTypeName, true);
				if (typeof(ConfigurationSection).IsAssignableFrom(typeWithReflectionPermission))
				{
					this._sectionCtor = TypeUtil.GetConstructorWithReflectionPermission(typeWithReflectionPermission, typeof(ConfigurationSection), true);
					return;
				}
				TypeUtil.VerifyAssignableType(typeof(IConfigurationSectionHandler), typeWithReflectionPermission, true);
				this._sectionHandler = (IConfigurationSectionHandler)TypeUtil.CreateInstanceWithReflectionPermission(typeWithReflectionPermission);
			}

			// Token: 0x060007FE RID: 2046 RVA: 0x00020DA9 File Offset: 0x0001EFA9
			[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
			private void InitWithFullTrust(RuntimeConfigurationRecord configRecord, FactoryRecord factoryRecord)
			{
				this.Init(configRecord, factoryRecord);
			}

			// Token: 0x060007FF RID: 2047 RVA: 0x00020DB4 File Offset: 0x0001EFB4
			private void InitWithRestrictedPermissions(RuntimeConfigurationRecord configRecord, FactoryRecord factoryRecord)
			{
				bool flag = false;
				try
				{
					PermissionSet restrictedPermissions = configRecord.GetRestrictedPermissions();
					if (restrictedPermissions != null)
					{
						restrictedPermissions.PermitOnly();
						flag = true;
					}
					this.Init(configRecord, factoryRecord);
				}
				finally
				{
					if (flag)
					{
						CodeAccessPermission.RevertPermitOnly();
					}
				}
			}

			// Token: 0x06000800 RID: 2048 RVA: 0x00020DF8 File Offset: 0x0001EFF8
			private static void CheckForLockAttributes(string sectionName, XmlNode xmlNode)
			{
				XmlAttributeCollection attributes = xmlNode.Attributes;
				if (attributes != null)
				{
					foreach (object obj in attributes)
					{
						XmlAttribute xmlAttribute = (XmlAttribute)obj;
						if (ConfigurationElement.IsLockAttributeName(xmlAttribute.Name))
						{
							throw new ConfigurationErrorsException(SR.GetString("Config_element_locking_not_supported", new object[] { sectionName }), xmlAttribute);
						}
					}
				}
				foreach (object obj2 in xmlNode.ChildNodes)
				{
					XmlNode xmlNode2 = (XmlNode)obj2;
					if (xmlNode.NodeType == XmlNodeType.Element)
					{
						RuntimeConfigurationRecord.RuntimeConfigurationFactory.CheckForLockAttributes(sectionName, xmlNode2);
					}
				}
			}

			// Token: 0x06000801 RID: 2049 RVA: 0x00020ED0 File Offset: 0x0001F0D0
			private object CreateSectionImpl(RuntimeConfigurationRecord configRecord, FactoryRecord factoryRecord, SectionRecord sectionRecord, SectionInput sectionInput, object parentConfig, ConfigXmlReader reader)
			{
				object obj;
				if (this._sectionCtor != null)
				{
					ConfigurationSection configurationSection = (ConfigurationSection)TypeUtil.InvokeCtorWithReflectionPermission(this._sectionCtor);
					configurationSection.SectionInformation.SetRuntimeConfigurationInformation(configRecord, factoryRecord, sectionRecord);
					configurationSection.CallInit();
					ConfigurationSection configurationSection2 = (ConfigurationSection)parentConfig;
					configurationSection.Reset(configurationSection2);
					if (reader != null)
					{
						configurationSection.DeserializeSection(reader);
					}
					if (configRecord != null && sectionInput != null && sectionInput.ConfigBuilder != null)
					{
						configurationSection = configRecord.CallHostProcessConfigurationSection(configurationSection, sectionInput.ConfigBuilder);
					}
					ConfigurationErrorsException errors = configurationSection.GetErrors();
					if (errors != null)
					{
						throw errors;
					}
					configurationSection.SetReadOnly();
					configurationSection.ResetModified();
					obj = configurationSection;
				}
				else if (reader != null)
				{
					XmlNode xmlNode = ErrorInfoXmlDocument.CreateSectionXmlNode(reader);
					RuntimeConfigurationRecord.RuntimeConfigurationFactory.CheckForLockAttributes(factoryRecord.ConfigKey, xmlNode);
					object obj2 = configRecord.Host.CreateDeprecatedConfigContext(configRecord.ConfigPath);
					obj = this._sectionHandler.Create(parentConfig, obj2, xmlNode);
				}
				else
				{
					obj = null;
				}
				return obj;
			}

			// Token: 0x06000802 RID: 2050 RVA: 0x00020FAA File Offset: 0x0001F1AA
			[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
			private object CreateSectionWithFullTrust(RuntimeConfigurationRecord configRecord, FactoryRecord factoryRecord, SectionRecord sectionRecord, SectionInput sectionInput, object parentConfig, ConfigXmlReader reader)
			{
				return this.CreateSectionImpl(configRecord, factoryRecord, sectionRecord, sectionInput, parentConfig, reader);
			}

			// Token: 0x06000803 RID: 2051 RVA: 0x00020FBC File Offset: 0x0001F1BC
			private object CreateSectionWithRestrictedPermissions(RuntimeConfigurationRecord configRecord, FactoryRecord factoryRecord, SectionRecord sectionRecord, SectionInput sectionInput, object parentConfig, ConfigXmlReader reader)
			{
				bool flag = false;
				object obj;
				try
				{
					PermissionSet restrictedPermissions = configRecord.GetRestrictedPermissions();
					if (restrictedPermissions != null)
					{
						restrictedPermissions.PermitOnly();
						flag = true;
					}
					obj = this.CreateSectionImpl(configRecord, factoryRecord, sectionRecord, sectionInput, parentConfig, reader);
				}
				finally
				{
					if (flag)
					{
						CodeAccessPermission.RevertPermitOnly();
					}
				}
				return obj;
			}

			// Token: 0x06000804 RID: 2052 RVA: 0x0002100C File Offset: 0x0001F20C
			internal object CreateSection(bool inputIsTrusted, RuntimeConfigurationRecord configRecord, FactoryRecord factoryRecord, SectionRecord sectionRecord, SectionInput sectionInput, object parentConfig, ConfigXmlReader reader)
			{
				if (inputIsTrusted)
				{
					return this.CreateSectionWithFullTrust(configRecord, factoryRecord, sectionRecord, sectionInput, parentConfig, reader);
				}
				return this.CreateSectionWithRestrictedPermissions(configRecord, factoryRecord, sectionRecord, sectionInput, parentConfig, reader);
			}

			// Token: 0x040004AB RID: 1195
			private ConstructorInfo _sectionCtor;

			// Token: 0x040004AC RID: 1196
			private IConfigurationSectionHandler _sectionHandler;
		}
	}
}
