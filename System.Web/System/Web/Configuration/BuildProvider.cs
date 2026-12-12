using System;
using System.Configuration;
using System.Globalization;
using System.Web.Compilation;
using System.Web.Util;

namespace System.Web.Configuration
{
	/// <summary>Provides functionality to parse a particular file type and generate code during compilation of a dynamic resource. This class cannot be inherited.</summary>
	// Token: 0x020006AD RID: 1709
	public sealed class BuildProvider : ConfigurationElement
	{
		// Token: 0x060052DF RID: 21215 RVA: 0x00123B28 File Offset: 0x00121D28
		static BuildProvider()
		{
			BuildProvider._properties.Add(BuildProvider._propExtension);
			BuildProvider._properties.Add(BuildProvider._propType);
		}

		/// <summary>Creates an instance of a <see cref="T:System.Web.Configuration.BuildProvider" /> class, initialized to the provided values.</summary>
		/// <param name="extension">The file extension of the dynamic resource used during compilation.</param>
		/// <param name="type">The type that represents the <see cref="T:System.Web.Configuration.BuildProvider" /> instance to use when parsing and compiling the given extension.</param>
		// Token: 0x060052E0 RID: 21216 RVA: 0x00123BA0 File Offset: 0x00121DA0
		public BuildProvider(string extension, string type)
			: this()
		{
			this.Extension = extension;
			this.Type = type;
		}

		// Token: 0x060052E1 RID: 21217 RVA: 0x00123BB6 File Offset: 0x00121DB6
		internal BuildProvider()
		{
			this._info = new BuildProvider.ConfigurationBuildProviderInfo(this);
		}

		// Token: 0x17001795 RID: 6037
		// (get) Token: 0x060052E2 RID: 21218 RVA: 0x00123BCA File Offset: 0x00121DCA
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return BuildProvider._properties;
			}
		}

		/// <summary>Determines whether the specified build provider object is equal to the current object.</summary>
		/// <param name="provider">The build provider object to compare with the current object.</param>
		/// <returns>
		///     <see langword="true" /> if the objects are equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x060052E3 RID: 21219 RVA: 0x00123BD4 File Offset: 0x00121DD4
		public override bool Equals(object provider)
		{
			BuildProvider buildProvider = provider as BuildProvider;
			return buildProvider != null && StringUtil.EqualsIgnoreCase(this.Extension, buildProvider.Extension) && this.Type == buildProvider.Type;
		}

		/// <summary>Generates the hash code for the build provider.</summary>
		/// <returns>An integer representing the hash code for the build provider.</returns>
		// Token: 0x060052E4 RID: 21220 RVA: 0x00123C11 File Offset: 0x00121E11
		public override int GetHashCode()
		{
			return HashCodeCombiner.CombineHashCodes(StringUtil.GetNonRandomizedHashCode(this.Extension.ToLower(CultureInfo.InvariantCulture), false), this.Type.GetHashCode());
		}

		/// <summary>Gets or sets the file extension to map to during compilation of a dynamic resource.</summary>
		/// <returns>A string specifying the file extension to map to during compilation of a dynamic resource.</returns>
		// Token: 0x17001796 RID: 6038
		// (get) Token: 0x060052E5 RID: 21221 RVA: 0x00123C39 File Offset: 0x00121E39
		// (set) Token: 0x060052E6 RID: 21222 RVA: 0x00123C4B File Offset: 0x00121E4B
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

		/// <summary>Gets or set the comma-separated class and assembly combination that indicates the <see cref="T:System.Web.Configuration.BuildProvider" /> instance to use.</summary>
		/// <returns>A comma-separated class and assembly combination that indicates the <see cref="T:System.Web.Configuration.BuildProvider" /> instance to use.</returns>
		// Token: 0x17001797 RID: 6039
		// (get) Token: 0x060052E7 RID: 21223 RVA: 0x00123C59 File Offset: 0x00121E59
		// (set) Token: 0x060052E8 RID: 21224 RVA: 0x00123C6B File Offset: 0x00121E6B
		[ConfigurationProperty("type", IsRequired = true, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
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

		// Token: 0x17001798 RID: 6040
		// (get) Token: 0x060052E9 RID: 21225 RVA: 0x00123C79 File Offset: 0x00121E79
		internal BuildProviderInfo BuildProviderInfo
		{
			get
			{
				return this._info;
			}
		}

		// Token: 0x04002B75 RID: 11125
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002B76 RID: 11126
		private static readonly ConfigurationProperty _propExtension = new ConfigurationProperty("extension", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002B77 RID: 11127
		private static readonly ConfigurationProperty _propType = new ConfigurationProperty("type", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsTypeStringTransformationRequired);

		// Token: 0x04002B78 RID: 11128
		private readonly BuildProviderInfo _info;

		// Token: 0x02000A3D RID: 2621
		private class ConfigurationBuildProviderInfo : BuildProviderInfo
		{
			// Token: 0x06006E76 RID: 28278 RVA: 0x001897FC File Offset: 0x001879FC
			public ConfigurationBuildProviderInfo(BuildProvider buildProvider)
			{
				this._buildProvider = buildProvider;
			}

			// Token: 0x17001E37 RID: 7735
			// (get) Token: 0x06006E77 RID: 28279 RVA: 0x00189818 File Offset: 0x00187A18
			internal override Type Type
			{
				get
				{
					if (this._type == null)
					{
						object @lock = this._lock;
						lock (@lock)
						{
							if (this._type == null)
							{
								this._type = CompilationUtil.LoadTypeWithChecks(this._buildProvider.Type, typeof(BuildProvider), null, this._buildProvider, "type");
							}
						}
					}
					return this._type;
				}
			}

			// Token: 0x04003AF5 RID: 15093
			private readonly BuildProvider _buildProvider;

			// Token: 0x04003AF6 RID: 15094
			private object _lock = new object();

			// Token: 0x04003AF7 RID: 15095
			private Type _type;
		}
	}
}
