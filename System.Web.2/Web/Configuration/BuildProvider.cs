using System;
using System.Configuration;
using System.Globalization;
using System.Security.Permissions;
using System.Web.Compilation;
using System.Web.Util;

namespace System.Web.Configuration
{
	// Token: 0x020001AF RID: 431
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class BuildProvider : ConfigurationElement
	{
		// Token: 0x060018FC RID: 6396 RVA: 0x00077D70 File Offset: 0x00076D70
		static BuildProvider()
		{
			BuildProvider._properties.Add(BuildProvider._propExtension);
			BuildProvider._properties.Add(BuildProvider._propType);
		}

		// Token: 0x060018FD RID: 6397 RVA: 0x00077DE7 File Offset: 0x00076DE7
		public BuildProvider(string extension, string type)
			: this()
		{
			this.Extension = extension;
			this.Type = type;
		}

		// Token: 0x060018FE RID: 6398 RVA: 0x00077DFD File Offset: 0x00076DFD
		internal BuildProvider()
		{
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x060018FF RID: 6399 RVA: 0x00077E05 File Offset: 0x00076E05
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return BuildProvider._properties;
			}
		}

		// Token: 0x06001900 RID: 6400 RVA: 0x00077E0C File Offset: 0x00076E0C
		public override bool Equals(object provider)
		{
			BuildProvider buildProvider = provider as BuildProvider;
			return buildProvider != null && StringUtil.EqualsIgnoreCase(this.Extension, buildProvider.Extension) && this.Type == buildProvider.Type;
		}

		// Token: 0x06001901 RID: 6401 RVA: 0x00077E49 File Offset: 0x00076E49
		public override int GetHashCode()
		{
			return HashCodeCombiner.CombineHashCodes(this.Extension.ToLower(CultureInfo.InvariantCulture).GetHashCode(), this.Type.GetHashCode());
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06001902 RID: 6402 RVA: 0x00077E70 File Offset: 0x00076E70
		// (set) Token: 0x06001903 RID: 6403 RVA: 0x00077E82 File Offset: 0x00076E82
		[ConfigurationProperty("extension", IsRequired = true, IsKey = true, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
		public string Extension
		{
			get
			{
				return (string)base[BuildProvider._propExtension];
			}
			set
			{
				base[BuildProvider._propExtension] = value;
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06001904 RID: 6404 RVA: 0x00077E90 File Offset: 0x00076E90
		// (set) Token: 0x06001905 RID: 6405 RVA: 0x00077EA2 File Offset: 0x00076EA2
		[StringValidator(MinLength = 1)]
		[ConfigurationProperty("type", IsRequired = true, DefaultValue = "")]
		public string Type
		{
			get
			{
				return (string)base[BuildProvider._propType];
			}
			set
			{
				base[BuildProvider._propType] = value;
			}
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06001906 RID: 6406 RVA: 0x00077EB0 File Offset: 0x00076EB0
		internal Type TypeInternal
		{
			get
			{
				if (this._type == null)
				{
					lock (this)
					{
						if (this._type == null)
						{
							this._type = CompilationUtil.LoadTypeWithChecks(this.Type, typeof(BuildProvider), null, this, "type");
						}
					}
				}
				return this._type;
			}
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06001907 RID: 6407 RVA: 0x00077F18 File Offset: 0x00076F18
		internal BuildProviderAppliesTo AppliesToInternal
		{
			get
			{
				if (this._appliesToInternal != (BuildProviderAppliesTo)0)
				{
					return this._appliesToInternal;
				}
				object[] customAttributes = this.TypeInternal.GetCustomAttributes(typeof(BuildProviderAppliesToAttribute), true);
				if (customAttributes != null && customAttributes.Length > 0)
				{
					this._appliesToInternal = ((BuildProviderAppliesToAttribute)customAttributes[0]).AppliesTo;
				}
				else
				{
					this._appliesToInternal = BuildProviderAppliesTo.All;
				}
				return this._appliesToInternal;
			}
		}

		// Token: 0x040016FB RID: 5883
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x040016FC RID: 5884
		private static readonly ConfigurationProperty _propExtension = new ConfigurationProperty("extension", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x040016FD RID: 5885
		private static readonly ConfigurationProperty _propType = new ConfigurationProperty("type", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x040016FE RID: 5886
		private Type _type;

		// Token: 0x040016FF RID: 5887
		private BuildProviderAppliesTo _appliesToInternal;
	}
}
