using System;
using System.Collections.Specialized;
using System.IO;
using System.Security.Permissions;

namespace System.Configuration
{
	/// <summary>Provides programmatic access to the <see langword="&lt;configBuilders&gt;" /> section. This class can't be inherited.</summary>
	// Token: 0x02000020 RID: 32
	public sealed class ConfigurationBuildersSection : ConfigurationSection
	{
		/// <summary>Returns a <see cref="T:System.Configuration.ConfigurationBuilder" /> object that has the provided configuration builder name.</summary>
		/// <param name="builderName">A configuration builder name or a comma-separated list of names. If <paramref name="builderName" /> is a comma-separated list of <see cref="T:System.Configuration.ConfigurationBuilder" /> names, a special aggregate <see cref="T:System.Configuration.ConfigurationBuilder" /> object that references and applies all named configuration builders is returned.</param>
		/// <returns>A <see cref="T:System.Configuration.ConfigurationBuilder" /> object that has the provided configuration <paramref name="builderName" />.</returns>
		/// <exception cref="T:System.Exception">A configuration provider type can't be instantiated under a partially trusted security policy (<see cref="T:System.Security.AllowPartiallyTrustedCallersAttribute" /> is not present on the target assembly).</exception>
		/// <exception cref="T:System.IO.FileNotFoundException">ConfigurationBuilders.IgnoreLoadFailure is disabled by default. If a bin-deployed configuration builder can't be found or instantiated for one of the sections read from the configuration file, a <see cref="T:System.IO.FileNotFoundException" /> is trapped and reported. If you wish to ignore load failures, enable ConfigurationBuilders.IgnoreLoadFailure.</exception>
		/// <exception cref="T:System.TypeLoadException">ConfigurationBuilders.IgnoreLoadFailure is disabled by default. While loading a configuration builder if a <see cref="T:System.TypeLoadException" /> occurs for one of the sections read from the configuration file, a <see cref="T:System.TypeLoadException" /> is trapped and reported. If you wish to ignore load failures, enable ConfigurationBuilders.IgnoreLoadFailure.</exception>
		// Token: 0x06000135 RID: 309 RVA: 0x00009500 File Offset: 0x00007700
		public ConfigurationBuilder GetBuilderFromName(string builderName)
		{
			string[] array = builderName.Split(new char[] { ',' });
			bool flag = AppDomain.CurrentDomain.GetData("ConfigurationBuilders.IgnoreLoadFailure") == null;
			if (array.Length == 1)
			{
				ProviderSettings providerSettings = this.Builders[builderName];
				if (providerSettings == null)
				{
					throw new ConfigurationErrorsException(SR.GetString("Config_builder_not_found", new object[] { builderName }));
				}
				try
				{
					return this.InstantiateBuilder(providerSettings);
				}
				catch (FileNotFoundException)
				{
					if (flag)
					{
						throw;
					}
				}
				catch (TypeLoadException)
				{
					if (flag)
					{
						throw;
					}
				}
				return null;
			}
			else
			{
				ConfigurationBuilderChain configurationBuilderChain = new ConfigurationBuilderChain();
				configurationBuilderChain.Initialize(builderName, null);
				foreach (string text in array)
				{
					ProviderSettings providerSettings2 = this.Builders[text.Trim()];
					if (providerSettings2 == null)
					{
						throw new ConfigurationErrorsException(SR.GetString("Config_builder_not_found", new object[] { text }));
					}
					try
					{
						configurationBuilderChain.Builders.Add(this.InstantiateBuilder(providerSettings2));
					}
					catch (FileNotFoundException)
					{
						if (flag)
						{
							throw;
						}
					}
					catch (TypeLoadException)
					{
						if (flag)
						{
							throw;
						}
					}
				}
				if (configurationBuilderChain.Builders.Count == 0)
				{
					return null;
				}
				return configurationBuilderChain;
			}
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00009650 File Offset: 0x00007850
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		private ConfigurationBuilder CreateAndInitializeBuilderWithAssert(Type t, ProviderSettings ps)
		{
			ConfigurationBuilder configurationBuilder = (ConfigurationBuilder)TypeUtil.CreateInstanceWithReflectionPermission(t);
			NameValueCollection parameters = ps.Parameters;
			NameValueCollection nameValueCollection = new NameValueCollection(parameters.Count);
			foreach (object obj in parameters)
			{
				string text = (string)obj;
				nameValueCollection[text] = parameters[text];
			}
			try
			{
				configurationBuilder.Initialize(ps.Name, nameValueCollection);
			}
			catch (Exception ex)
			{
				throw ExceptionUtil.WrapAsConfigException(SR.GetString("ConfigBuilder_init_error", new object[] { ps.Name }), ex, null);
			}
			return configurationBuilder;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00009714 File Offset: 0x00007914
		private ConfigurationBuilder InstantiateBuilder(ProviderSettings ps)
		{
			Type typeWithReflectionPermission = TypeUtil.GetTypeWithReflectionPermission(ps.Type, true);
			if (!typeof(ConfigurationBuilder).IsAssignableFrom(typeWithReflectionPermission))
			{
				throw new ConfigurationErrorsException("[" + ps.Name + "] - " + SR.GetString("WrongType_of_config_builder"));
			}
			if (!TypeUtil.IsTypeAllowedInConfig(typeWithReflectionPermission))
			{
				throw new ConfigurationErrorsException("[" + ps.Name + "] - " + SR.GetString("Type_from_untrusted_assembly", new object[] { typeWithReflectionPermission.FullName }));
			}
			return this.CreateAndInitializeBuilderWithAssert(typeWithReflectionPermission, ps);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x000097A9 File Offset: 0x000079A9
		static ConfigurationBuildersSection()
		{
			ConfigurationBuildersSection._properties.Add(ConfigurationBuildersSection._propBuilders);
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600013A RID: 314 RVA: 0x000097EB File Offset: 0x000079EB
		protected internal override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ConfigurationBuildersSection._properties;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600013B RID: 315 RVA: 0x000097F2 File Offset: 0x000079F2
		private ConfigurationBuilderSettings _Builders
		{
			get
			{
				return (ConfigurationBuilderSettings)base[ConfigurationBuildersSection._propBuilders];
			}
		}

		/// <summary>Gets a <see cref="T:System.Configuration.ConfigurationBuilderCollection" /> of all <see cref="T:System.Configuration.ConfigurationBuilder" /> objects in all participating configuration files.</summary>
		/// <returns>The <see cref="T:System.Configuration.ConfigurationBuilder" /> objects in all participating configuration files.</returns>
		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600013C RID: 316 RVA: 0x00009804 File Offset: 0x00007A04
		[ConfigurationProperty("builders")]
		public ProviderSettingsCollection Builders
		{
			get
			{
				return this._Builders.Builders;
			}
		}

		// Token: 0x04000184 RID: 388
		private const string _ignoreLoadFailuresSwitch = "ConfigurationBuilders.IgnoreLoadFailure";

		// Token: 0x04000185 RID: 389
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04000186 RID: 390
		private static readonly ConfigurationProperty _propBuilders = new ConfigurationProperty("builders", typeof(ConfigurationBuilderSettings), new ConfigurationBuilderSettings(), ConfigurationPropertyOptions.None);
	}
}
