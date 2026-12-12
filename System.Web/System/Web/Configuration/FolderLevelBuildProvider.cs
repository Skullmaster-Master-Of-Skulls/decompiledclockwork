using System;
using System.Configuration;
using System.Globalization;
using System.Web.Compilation;
using System.Web.Util;

namespace System.Web.Configuration
{
	/// <summary>Represents configuration settings that enable use of the <see cref="T:System.Web.Compilation.BuildProvider" /> class for specific folders. </summary>
	// Token: 0x020006DA RID: 1754
	public sealed class FolderLevelBuildProvider : ConfigurationElement
	{
		// Token: 0x0600545F RID: 21599 RVA: 0x0012781C File Offset: 0x00125A1C
		static FolderLevelBuildProvider()
		{
			FolderLevelBuildProvider._properties.Add(FolderLevelBuildProvider._propName);
			FolderLevelBuildProvider._properties.Add(FolderLevelBuildProvider._propType);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.FolderLevelBuildProvider" /> class by using an identifier and the fully qualified name. </summary>
		/// <param name="name">The identifier for the <see cref="T:System.Web.Compilation.BuildProvider" /> to use.</param>
		/// <param name="type">The fully qualified name of the <see cref="T:System.Web.Compilation.BuildProvider" /> to use.</param>
		// Token: 0x06005460 RID: 21600 RVA: 0x00127894 File Offset: 0x00125A94
		public FolderLevelBuildProvider(string name, string type)
			: this()
		{
			this.Name = name;
			this.Type = type;
		}

		// Token: 0x06005461 RID: 21601 RVA: 0x00117A5A File Offset: 0x00115C5A
		internal FolderLevelBuildProvider()
		{
		}

		// Token: 0x17001809 RID: 6153
		// (get) Token: 0x06005462 RID: 21602 RVA: 0x001278AA File Offset: 0x00125AAA
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return FolderLevelBuildProvider._properties;
			}
		}

		/// <summary>Returns a value that indicates whether a specified object is equal to the current <see cref="T:System.Web.Configuration.FolderLevelBuildProvider" /> object.</summary>
		/// <param name="provider">The build provider object to compare.</param>
		/// <returns>
		///     <see langword="true" /> if the specified folder level build provider object is equal to the current object; otherwise, <see langword="false" />.</returns>
		// Token: 0x06005463 RID: 21603 RVA: 0x001278B4 File Offset: 0x00125AB4
		public override bool Equals(object provider)
		{
			FolderLevelBuildProvider folderLevelBuildProvider = provider as FolderLevelBuildProvider;
			return folderLevelBuildProvider != null && StringUtil.EqualsIgnoreCase(this.Name, folderLevelBuildProvider.Name) && this.Type == folderLevelBuildProvider.Type;
		}

		/// <summary>Generates a hash code for the <see cref="T:System.Web.Configuration.FolderLevelBuildProvider" /> object.</summary>
		/// <returns>The hash code for the <see cref="T:System.Web.Configuration.FolderLevelBuildProvider" /> object.</returns>
		// Token: 0x06005464 RID: 21604 RVA: 0x001278F1 File Offset: 0x00125AF1
		public override int GetHashCode()
		{
			return HashCodeCombiner.CombineHashCodes(StringUtil.GetNonRandomizedHashCode(this.Name.ToLower(CultureInfo.InvariantCulture), false), this.Type.GetHashCode());
		}

		/// <summary>Gets or sets the name of the <see cref="T:System.Web.Configuration.FolderLevelBuildProvider" /> object.</summary>
		/// <returns>The name of the build provider object.</returns>
		// Token: 0x1700180A RID: 6154
		// (get) Token: 0x06005465 RID: 21605 RVA: 0x00127919 File Offset: 0x00125B19
		// (set) Token: 0x06005466 RID: 21606 RVA: 0x0012792B File Offset: 0x00125B2B
		[ConfigurationProperty("name", IsRequired = true, IsKey = true, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
		public string Name
		{
			get
			{
				return (string)base[FolderLevelBuildProvider._propName];
			}
			set
			{
				base[FolderLevelBuildProvider._propName] = value;
			}
		}

		/// <summary>Gets or set the fully qualified name of the build provider class.</summary>
		/// <returns>The fully qualified name of the build provider class.</returns>
		// Token: 0x1700180B RID: 6155
		// (get) Token: 0x06005467 RID: 21607 RVA: 0x00127939 File Offset: 0x00125B39
		// (set) Token: 0x06005468 RID: 21608 RVA: 0x0012794B File Offset: 0x00125B4B
		[ConfigurationProperty("type", IsRequired = true, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
		public string Type
		{
			get
			{
				return (string)base[FolderLevelBuildProvider._propType];
			}
			set
			{
				base[FolderLevelBuildProvider._propType] = value;
			}
		}

		// Token: 0x1700180C RID: 6156
		// (get) Token: 0x06005469 RID: 21609 RVA: 0x0012795C File Offset: 0x00125B5C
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

		// Token: 0x1700180D RID: 6157
		// (get) Token: 0x0600546A RID: 21610 RVA: 0x001279D8 File Offset: 0x00125BD8
		internal FolderLevelBuildProviderAppliesTo AppliesToInternal
		{
			get
			{
				if (this._appliesToInternal != FolderLevelBuildProviderAppliesTo.None)
				{
					return this._appliesToInternal;
				}
				object[] customAttributes = this.TypeInternal.GetCustomAttributes(typeof(FolderLevelBuildProviderAppliesToAttribute), true);
				if (customAttributes != null && customAttributes.Length != 0)
				{
					this._appliesToInternal = ((FolderLevelBuildProviderAppliesToAttribute)customAttributes[0]).AppliesTo;
				}
				else
				{
					this._appliesToInternal = FolderLevelBuildProviderAppliesTo.None;
				}
				return this._appliesToInternal;
			}
		}

		// Token: 0x04002C4C RID: 11340
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002C4D RID: 11341
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002C4E RID: 11342
		private static readonly ConfigurationProperty _propType = new ConfigurationProperty("type", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsTypeStringTransformationRequired);

		// Token: 0x04002C4F RID: 11343
		private Type _type;

		// Token: 0x04002C50 RID: 11344
		private FolderLevelBuildProviderAppliesTo _appliesToInternal;
	}
}
