using System;

namespace System.Configuration
{
	/// <summary>Represents a collection of <see cref="T:System.Configuration.ProviderSettings" /> objects.</summary>
	// Token: 0x02000081 RID: 129
	[ConfigurationCollection(typeof(ProviderSettings))]
	public sealed class ProviderSettingsCollection : ConfigurationElementCollection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ProviderSettingsCollection" /> class.</summary>
		// Token: 0x060004DF RID: 1247 RVA: 0x00012850 File Offset: 0x00010A50
		public ProviderSettingsCollection()
			: base(StringComparer.OrdinalIgnoreCase)
		{
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060004E0 RID: 1248 RVA: 0x00019DA9 File Offset: 0x00017FA9
		protected internal override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ProviderSettingsCollection._properties;
			}
		}

		/// <summary>Adds a <see cref="T:System.Configuration.ProviderSettings" /> object to the collection.</summary>
		/// <param name="provider">The <see cref="T:System.Configuration.ProviderSettings" /> object to add.</param>
		// Token: 0x060004E1 RID: 1249 RVA: 0x00019DB0 File Offset: 0x00017FB0
		public void Add(ProviderSettings provider)
		{
			if (provider != null)
			{
				provider.UpdatePropertyCollection();
				this.BaseAdd(provider);
			}
		}

		/// <summary>Removes an element from the collection.</summary>
		/// <param name="name">The name of the <see cref="T:System.Configuration.ProviderSettings" /> object to remove.</param>
		// Token: 0x060004E2 RID: 1250 RVA: 0x000128DD File Offset: 0x00010ADD
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		/// <summary>Clears the collection.</summary>
		// Token: 0x060004E3 RID: 1251 RVA: 0x000128FA File Offset: 0x00010AFA
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x00019DC3 File Offset: 0x00017FC3
		protected override ConfigurationElement CreateNewElement()
		{
			return new ProviderSettings();
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x00019DCA File Offset: 0x00017FCA
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((ProviderSettings)element).Name;
		}

		/// <summary>Gets an item from the collection.</summary>
		/// <param name="key">A string reference to the <see cref="T:System.Configuration.ProviderSettings" /> object within the collection.</param>
		/// <returns>A <see cref="T:System.Configuration.ProviderSettings" /> object contained in the collection.</returns>
		// Token: 0x17000171 RID: 369
		public ProviderSettings this[string key]
		{
			get
			{
				return (ProviderSettings)base.BaseGet(key);
			}
		}

		/// <summary>Gets or sets a value at the specified index in the <see cref="T:System.Configuration.ProviderSettingsCollection" /> collection.</summary>
		/// <param name="index">The index of the <see cref="T:System.Configuration.ProviderSettings" /> to return.</param>
		/// <returns>The specified <see cref="T:System.Configuration.ProviderSettings" />.</returns>
		// Token: 0x17000172 RID: 370
		public ProviderSettings this[int index]
		{
			get
			{
				return (ProviderSettings)base.BaseGet(index);
			}
			set
			{
				if (base.BaseGet(index) != null)
				{
					base.BaseRemoveAt(index);
				}
				this.BaseAdd(index, value);
			}
		}

		// Token: 0x040002D8 RID: 728
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
