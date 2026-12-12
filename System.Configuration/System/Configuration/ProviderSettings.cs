using System;
using System.Collections;
using System.Collections.Specialized;

namespace System.Configuration
{
	/// <summary>Represents the configuration elements associated with a provider.</summary>
	// Token: 0x02000080 RID: 128
	public sealed class ProviderSettings : ConfigurationElement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ProviderSettings" /> class.</summary>
		// Token: 0x060004CF RID: 1231 RVA: 0x000198C0 File Offset: 0x00017AC0
		public ProviderSettings()
		{
			this._properties = new ConfigurationPropertyCollection();
			this._properties.Add(this._propName);
			this._properties.Add(this._propType);
			this._PropertyNameCollection = null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ProviderSettings" /> class.</summary>
		/// <param name="name">The name of the provider to configure settings for.</param>
		/// <param name="type">The type of the provider to configure settings for.</param>
		// Token: 0x060004D0 RID: 1232 RVA: 0x0001994A File Offset: 0x00017B4A
		public ProviderSettings(string name, string type)
			: this()
		{
			this.Name = name;
			this.Type = type;
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060004D1 RID: 1233 RVA: 0x00019960 File Offset: 0x00017B60
		protected internal override ConfigurationPropertyCollection Properties
		{
			get
			{
				this.UpdatePropertyCollection();
				return this._properties;
			}
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x00019970 File Offset: 0x00017B70
		protected internal override void Unmerge(ConfigurationElement sourceElement, ConfigurationElement parentElement, ConfigurationSaveMode saveMode)
		{
			ProviderSettings providerSettings = parentElement as ProviderSettings;
			if (providerSettings != null)
			{
				providerSettings.UpdatePropertyCollection();
			}
			ProviderSettings providerSettings2 = sourceElement as ProviderSettings;
			if (providerSettings2 != null)
			{
				providerSettings2.UpdatePropertyCollection();
			}
			base.Unmerge(sourceElement, parentElement, saveMode);
			this.UpdatePropertyCollection();
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x000199B0 File Offset: 0x00017BB0
		protected internal override void Reset(ConfigurationElement parentElement)
		{
			ProviderSettings providerSettings = parentElement as ProviderSettings;
			if (providerSettings != null)
			{
				providerSettings.UpdatePropertyCollection();
			}
			base.Reset(parentElement);
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x000199D8 File Offset: 0x00017BD8
		internal bool UpdatePropertyCollection()
		{
			bool flag = false;
			ArrayList arrayList = null;
			if (this._PropertyNameCollection != null)
			{
				foreach (object obj in this._properties)
				{
					ConfigurationProperty configurationProperty = (ConfigurationProperty)obj;
					if (configurationProperty.Name != "name" && configurationProperty.Name != "type" && this._PropertyNameCollection.Get(configurationProperty.Name) == null)
					{
						if (arrayList == null)
						{
							arrayList = new ArrayList();
						}
						if ((base.Values.GetConfigValue(configurationProperty.Name).ValueFlags & ConfigurationValueFlags.Locked) == ConfigurationValueFlags.Default)
						{
							arrayList.Add(configurationProperty.Name);
							flag = true;
						}
					}
				}
				if (arrayList != null)
				{
					foreach (object obj2 in arrayList)
					{
						string text = (string)obj2;
						this._properties.Remove(text);
					}
				}
				foreach (object obj3 in this._PropertyNameCollection)
				{
					string text2 = (string)obj3;
					string text3 = this._PropertyNameCollection[text2];
					string property = this.GetProperty(text2);
					if (property == null || text3 != property)
					{
						this.SetProperty(text2, text3);
						flag = true;
					}
				}
			}
			this._PropertyNameCollection = null;
			return flag;
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x00019B80 File Offset: 0x00017D80
		protected internal override bool IsModified()
		{
			return this.UpdatePropertyCollection() || base.IsModified();
		}

		/// <summary>Gets or sets the name of the provider configured by this class.</summary>
		/// <returns>The name of the provider.</returns>
		// Token: 0x1700016D RID: 365
		// (get) Token: 0x060004D6 RID: 1238 RVA: 0x00019B92 File Offset: 0x00017D92
		// (set) Token: 0x060004D7 RID: 1239 RVA: 0x00019BA5 File Offset: 0x00017DA5
		[ConfigurationProperty("name", IsRequired = true, IsKey = true)]
		public string Name
		{
			get
			{
				return (string)base[this._propName];
			}
			set
			{
				base[this._propName] = value;
			}
		}

		/// <summary>Gets or sets the type of the provider configured by this class.</summary>
		/// <returns>The fully qualified namespace and class name for the type of provider configured by this <see cref="T:System.Configuration.ProviderSettings" /> instance.</returns>
		// Token: 0x1700016E RID: 366
		// (get) Token: 0x060004D8 RID: 1240 RVA: 0x00019BB4 File Offset: 0x00017DB4
		// (set) Token: 0x060004D9 RID: 1241 RVA: 0x00019BC7 File Offset: 0x00017DC7
		[ConfigurationProperty("type", IsRequired = true)]
		public string Type
		{
			get
			{
				return (string)base[this._propType];
			}
			set
			{
				base[this._propType] = value;
			}
		}

		/// <summary>Gets a collection of user-defined parameters for the provider.</summary>
		/// <returns>A <see cref="T:System.Collections.Specialized.NameValueCollection" /> of parameters for the provider.</returns>
		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060004DA RID: 1242 RVA: 0x00019BD8 File Offset: 0x00017DD8
		public NameValueCollection Parameters
		{
			get
			{
				if (this._PropertyNameCollection == null)
				{
					lock (this)
					{
						if (this._PropertyNameCollection == null)
						{
							this._PropertyNameCollection = new NameValueCollection(StringComparer.Ordinal);
							foreach (object obj in this._properties)
							{
								ConfigurationProperty configurationProperty = (ConfigurationProperty)obj;
								if (configurationProperty.Name != "name" && configurationProperty.Name != "type")
								{
									this._PropertyNameCollection.Add(configurationProperty.Name, (string)base[configurationProperty]);
								}
							}
						}
					}
				}
				return this._PropertyNameCollection;
			}
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x00019CC8 File Offset: 0x00017EC8
		private string GetProperty(string PropName)
		{
			if (this._properties.Contains(PropName))
			{
				ConfigurationProperty configurationProperty = this._properties[PropName];
				if (configurationProperty != null)
				{
					return (string)base[configurationProperty];
				}
			}
			return null;
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x00019D04 File Offset: 0x00017F04
		private bool SetProperty(string PropName, string value)
		{
			ConfigurationProperty configurationProperty;
			if (this._properties.Contains(PropName))
			{
				configurationProperty = this._properties[PropName];
			}
			else
			{
				configurationProperty = new ConfigurationProperty(PropName, typeof(string), null);
				this._properties.Add(configurationProperty);
			}
			if (configurationProperty != null)
			{
				base[configurationProperty] = value;
				return true;
			}
			return false;
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x00019D5C File Offset: 0x00017F5C
		protected override bool OnDeserializeUnrecognizedAttribute(string name, string value)
		{
			ConfigurationProperty configurationProperty = new ConfigurationProperty(name, typeof(string), value);
			this._properties.Add(configurationProperty);
			base[configurationProperty] = value;
			this.Parameters[name] = value;
			return true;
		}

		// Token: 0x040002D4 RID: 724
		private readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), null, null, ConfigurationProperty.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x040002D5 RID: 725
		private readonly ConfigurationProperty _propType = new ConfigurationProperty("type", typeof(string), "", ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsTypeStringTransformationRequired);

		// Token: 0x040002D6 RID: 726
		private ConfigurationPropertyCollection _properties;

		// Token: 0x040002D7 RID: 727
		private NameValueCollection _PropertyNameCollection;
	}
}
