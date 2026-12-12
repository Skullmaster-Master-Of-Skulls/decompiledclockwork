using System;

namespace System.Configuration
{
	/// <summary>Declaratively instructs the .NET Framework to instantiate a configuration property. This class cannot be inherited.</summary>
	// Token: 0x02000033 RID: 51
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class ConfigurationPropertyAttribute : Attribute
	{
		/// <summary>Initializes a new instance of <see cref="T:System.Configuration.ConfigurationPropertyAttribute" /> class.</summary>
		/// <param name="name">Name of the <see cref="T:System.Configuration.ConfigurationProperty" /> object defined.</param>
		// Token: 0x0600026E RID: 622 RVA: 0x0001133B File Offset: 0x0000F53B
		public ConfigurationPropertyAttribute(string name)
		{
			this._Name = name;
		}

		/// <summary>Gets the name of the decorated configuration-element property.</summary>
		/// <returns>The name of the decorated configuration-element property.</returns>
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x0600026F RID: 623 RVA: 0x00011355 File Offset: 0x0000F555
		public string Name
		{
			get
			{
				return this._Name;
			}
		}

		/// <summary>Gets or sets the default value for the decorated property.</summary>
		/// <returns>The object representing the default value of the decorated configuration-element property.</returns>
		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000270 RID: 624 RVA: 0x0001135D File Offset: 0x0000F55D
		// (set) Token: 0x06000271 RID: 625 RVA: 0x00011365 File Offset: 0x0000F565
		public object DefaultValue
		{
			get
			{
				return this._DefaultValue;
			}
			set
			{
				this._DefaultValue = value;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Configuration.ConfigurationPropertyOptions" /> for the decorated configuration-element property.</summary>
		/// <returns>One of the <see cref="T:System.Configuration.ConfigurationPropertyOptions" /> enumeration values associated with the property.</returns>
		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000272 RID: 626 RVA: 0x0001136E File Offset: 0x0000F56E
		// (set) Token: 0x06000273 RID: 627 RVA: 0x00011376 File Offset: 0x0000F576
		public ConfigurationPropertyOptions Options
		{
			get
			{
				return this._Flags;
			}
			set
			{
				this._Flags = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether this is the default property collection for the decorated configuration property.</summary>
		/// <returns>
		///   <see langword="true" /> if the property represents the default collection of an element; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000274 RID: 628 RVA: 0x0001137F File Offset: 0x0000F57F
		// (set) Token: 0x06000275 RID: 629 RVA: 0x0001138C File Offset: 0x0000F58C
		public bool IsDefaultCollection
		{
			get
			{
				return (this.Options & ConfigurationPropertyOptions.IsDefaultCollection) > ConfigurationPropertyOptions.None;
			}
			set
			{
				if (value)
				{
					this.Options |= ConfigurationPropertyOptions.IsDefaultCollection;
					return;
				}
				this.Options &= ~ConfigurationPropertyOptions.IsDefaultCollection;
			}
		}

		/// <summary>Gets or sets a value indicating whether the decorated element property is required.</summary>
		/// <returns>
		///   <see langword="true" /> if the property is required; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000276 RID: 630 RVA: 0x000113AF File Offset: 0x0000F5AF
		// (set) Token: 0x06000277 RID: 631 RVA: 0x000113BC File Offset: 0x0000F5BC
		public bool IsRequired
		{
			get
			{
				return (this.Options & ConfigurationPropertyOptions.IsRequired) > ConfigurationPropertyOptions.None;
			}
			set
			{
				if (value)
				{
					this.Options |= ConfigurationPropertyOptions.IsRequired;
					return;
				}
				this.Options &= ~ConfigurationPropertyOptions.IsRequired;
			}
		}

		/// <summary>Gets or sets a value indicating whether this is a key property for the decorated element property.</summary>
		/// <returns>
		///   <see langword="true" /> if the property is a key property for an element of the collection; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000278 RID: 632 RVA: 0x000113DF File Offset: 0x0000F5DF
		// (set) Token: 0x06000279 RID: 633 RVA: 0x000113EC File Offset: 0x0000F5EC
		public bool IsKey
		{
			get
			{
				return (this.Options & ConfigurationPropertyOptions.IsKey) > ConfigurationPropertyOptions.None;
			}
			set
			{
				if (value)
				{
					this.Options |= ConfigurationPropertyOptions.IsKey;
					return;
				}
				this.Options &= ~ConfigurationPropertyOptions.IsKey;
			}
		}

		// Token: 0x040001F1 RID: 497
		internal static readonly string DefaultCollectionPropertyName = "";

		// Token: 0x040001F2 RID: 498
		private string _Name;

		// Token: 0x040001F3 RID: 499
		private object _DefaultValue = ConfigurationElement.s_nullPropertyValue;

		// Token: 0x040001F4 RID: 500
		private ConfigurationPropertyOptions _Flags;
	}
}
