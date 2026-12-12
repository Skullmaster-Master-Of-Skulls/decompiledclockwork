using System;
using System.Configuration;
using System.Web.Configuration.Common;
using System.Web.Security;
using System.Web.Util;

namespace System.Web.Configuration
{
	/// <summary>Configures the <see cref="T:System.Web.Configuration.HttpModulesSection" /> modules. This class cannot be inherited.</summary>
	// Token: 0x020006FB RID: 1787
	public sealed class HttpModuleAction : ConfigurationElement
	{
		// Token: 0x06005643 RID: 22083 RVA: 0x0012E1C8 File Offset: 0x0012C3C8
		static HttpModuleAction()
		{
			HttpModuleAction._properties.Add(HttpModuleAction._propName);
			HttpModuleAction._properties.Add(HttpModuleAction._propType);
		}

		// Token: 0x06005644 RID: 22084 RVA: 0x00117A5A File Offset: 0x00115C5A
		internal HttpModuleAction()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.HttpModuleAction" /> class using the passed parameters.</summary>
		/// <param name="name">The module name.</param>
		/// <param name="type">A comma-separated list containing the module type name and the assembly information. </param>
		// Token: 0x06005645 RID: 22085 RVA: 0x0012E263 File Offset: 0x0012C463
		public HttpModuleAction(string name, string type)
			: this()
		{
			this.Name = name;
			this.Type = type;
			this._modualEntry = null;
		}

		// Token: 0x170018E8 RID: 6376
		// (get) Token: 0x06005646 RID: 22086 RVA: 0x0012E280 File Offset: 0x0012C480
		internal string Key
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x170018E9 RID: 6377
		// (get) Token: 0x06005647 RID: 22087 RVA: 0x0012E288 File Offset: 0x0012C488
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return HttpModuleAction._properties;
			}
		}

		/// <summary>Gets or sets the module name.</summary>
		/// <returns>The module name.</returns>
		// Token: 0x170018EA RID: 6378
		// (get) Token: 0x06005648 RID: 22088 RVA: 0x0012E28F File Offset: 0x0012C48F
		// (set) Token: 0x06005649 RID: 22089 RVA: 0x0012E2A1 File Offset: 0x0012C4A1
		[ConfigurationProperty("name", IsRequired = true, IsKey = true, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
		public string Name
		{
			get
			{
				return (string)base[HttpModuleAction._propName];
			}
			set
			{
				base[HttpModuleAction._propName] = value;
			}
		}

		/// <summary>Gets or sets the module type.</summary>
		/// <returns>A comma-separated list containing the module type name and the assembly information. </returns>
		// Token: 0x170018EB RID: 6379
		// (get) Token: 0x0600564A RID: 22090 RVA: 0x0012E2AF File Offset: 0x0012C4AF
		// (set) Token: 0x0600564B RID: 22091 RVA: 0x0012E2C1 File Offset: 0x0012C4C1
		[ConfigurationProperty("type", IsRequired = true, DefaultValue = "")]
		public string Type
		{
			get
			{
				return (string)base[HttpModuleAction._propType];
			}
			set
			{
				base[HttpModuleAction._propType] = value;
			}
		}

		// Token: 0x170018EC RID: 6380
		// (get) Token: 0x0600564C RID: 22092 RVA: 0x0012E2CF File Offset: 0x0012C4CF
		internal string FileName
		{
			get
			{
				return base.ElementInformation.Properties["name"].Source;
			}
		}

		// Token: 0x170018ED RID: 6381
		// (get) Token: 0x0600564D RID: 22093 RVA: 0x0012E2EB File Offset: 0x0012C4EB
		internal int LineNumber
		{
			get
			{
				return base.ElementInformation.Properties["name"].LineNumber;
			}
		}

		// Token: 0x170018EE RID: 6382
		// (get) Token: 0x0600564E RID: 22094 RVA: 0x0012E308 File Offset: 0x0012C508
		internal ModulesEntry Entry
		{
			get
			{
				ModulesEntry modualEntry;
				try
				{
					if (this._modualEntry == null)
					{
						this._modualEntry = new ModulesEntry(this.Name, this.Type, HttpModuleAction._propType.Name, this);
					}
					modualEntry = this._modualEntry;
				}
				catch (Exception ex)
				{
					throw new ConfigurationErrorsException(ex.Message, base.ElementInformation.Properties[HttpModuleAction._propType.Name].Source, base.ElementInformation.Properties[HttpModuleAction._propType.Name].LineNumber);
				}
				return modualEntry;
			}
		}

		// Token: 0x0600564F RID: 22095 RVA: 0x0012E3A4 File Offset: 0x0012C5A4
		internal static bool IsSpecialModule(string className)
		{
			return ModulesEntry.IsTypeMatch(typeof(DefaultAuthenticationModule), className);
		}

		// Token: 0x06005650 RID: 22096 RVA: 0x0012E3B6 File Offset: 0x0012C5B6
		internal static bool IsSpecialModuleName(string name)
		{
			return StringUtil.EqualsIgnoreCase(name, "DefaultAuthentication");
		}

		// Token: 0x170018EF RID: 6383
		// (get) Token: 0x06005651 RID: 22097 RVA: 0x0012E3C3 File Offset: 0x0012C5C3
		protected override ConfigurationElementProperty ElementProperty
		{
			get
			{
				return HttpModuleAction.s_elemProperty;
			}
		}

		// Token: 0x06005652 RID: 22098 RVA: 0x0012E3CC File Offset: 0x0012C5CC
		private static void Validate(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("httpModule");
			}
			HttpModuleAction httpModuleAction = (HttpModuleAction)value;
			if (HttpModuleAction.IsSpecialModule(httpModuleAction.Type))
			{
				throw new ConfigurationErrorsException(SR.GetString("Special_module_cannot_be_added_manually", new object[] { httpModuleAction.Type }), httpModuleAction.ElementInformation.Properties["type"].Source, httpModuleAction.ElementInformation.Properties["type"].LineNumber);
			}
			if (HttpModuleAction.IsSpecialModuleName(httpModuleAction.Name))
			{
				throw new ConfigurationErrorsException(SR.GetString("Special_module_cannot_be_added_manually", new object[] { httpModuleAction.Name }), httpModuleAction.ElementInformation.Properties["name"].Source, httpModuleAction.ElementInformation.Properties["name"].LineNumber);
			}
		}

		// Token: 0x04002DD1 RID: 11729
		private static readonly ConfigurationElementProperty s_elemProperty = new ConfigurationElementProperty(new CallbackValidator(typeof(HttpModuleAction), new ValidatorCallback(HttpModuleAction.Validate)));

		// Token: 0x04002DD2 RID: 11730
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002DD3 RID: 11731
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002DD4 RID: 11732
		private static readonly ConfigurationProperty _propType = new ConfigurationProperty("type", typeof(string), string.Empty, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsTypeStringTransformationRequired);

		// Token: 0x04002DD5 RID: 11733
		private ModulesEntry _modualEntry;
	}
}
