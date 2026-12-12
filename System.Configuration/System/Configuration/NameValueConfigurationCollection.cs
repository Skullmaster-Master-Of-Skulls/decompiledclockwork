using System;

namespace System.Configuration
{
	/// <summary>Contains a collection of <see cref="T:System.Configuration.NameValueConfigurationElement" /> objects. This class cannot be inherited.</summary>
	// Token: 0x02000071 RID: 113
	[ConfigurationCollection(typeof(NameValueConfigurationElement))]
	public sealed class NameValueConfigurationCollection : ConfigurationElementCollection
	{
		// Token: 0x17000141 RID: 321
		// (get) Token: 0x0600046F RID: 1135 RVA: 0x00018A25 File Offset: 0x00016C25
		protected internal override ConfigurationPropertyCollection Properties
		{
			get
			{
				return NameValueConfigurationCollection._properties;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Configuration.NameValueConfigurationElement" /> object based on the supplied parameter.</summary>
		/// <param name="name">The name of the <see cref="T:System.Configuration.NameValueConfigurationElement" /> contained in the collection.</param>
		/// <returns>A <see cref="T:System.Configuration.NameValueConfigurationElement" /> object.</returns>
		// Token: 0x17000142 RID: 322
		public NameValueConfigurationElement this[string name]
		{
			get
			{
				return (NameValueConfigurationElement)base.BaseGet(name);
			}
			set
			{
				int num = -1;
				NameValueConfigurationElement nameValueConfigurationElement = (NameValueConfigurationElement)base.BaseGet(name);
				if (nameValueConfigurationElement != null)
				{
					num = base.BaseIndexOf(nameValueConfigurationElement);
					base.BaseRemoveAt(num);
				}
				this.BaseAdd(num, value);
			}
		}

		/// <summary>Gets the keys to all items contained in the <see cref="T:System.Configuration.NameValueConfigurationCollection" />.</summary>
		/// <returns>A string array.</returns>
		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000473 RID: 1139 RVA: 0x0001421F File Offset: 0x0001241F
		public string[] AllKeys
		{
			get
			{
				return StringUtil.ObjectArrayToStringArray(base.BaseGetAllKeys());
			}
		}

		/// <summary>Adds a <see cref="T:System.Configuration.NameValueConfigurationElement" /> object to the collection.</summary>
		/// <param name="nameValue">A  <see cref="T:System.Configuration.NameValueConfigurationElement" /> object.</param>
		// Token: 0x06000474 RID: 1140 RVA: 0x000128B3 File Offset: 0x00010AB3
		public void Add(NameValueConfigurationElement nameValue)
		{
			this.BaseAdd(nameValue);
		}

		/// <summary>Removes a <see cref="T:System.Configuration.NameValueConfigurationElement" /> object from the collection based on the provided parameter.</summary>
		/// <param name="nameValue">A <see cref="T:System.Configuration.NameValueConfigurationElement" /> object.</param>
		// Token: 0x06000475 RID: 1141 RVA: 0x00018A7A File Offset: 0x00016C7A
		public void Remove(NameValueConfigurationElement nameValue)
		{
			if (base.BaseIndexOf(nameValue) >= 0)
			{
				base.BaseRemove(nameValue.Name);
			}
		}

		/// <summary>Removes a <see cref="T:System.Configuration.NameValueConfigurationElement" /> object from the collection based on the provided parameter.</summary>
		/// <param name="name">The name of the <see cref="T:System.Configuration.NameValueConfigurationElement" /> object.</param>
		// Token: 0x06000476 RID: 1142 RVA: 0x000128DD File Offset: 0x00010ADD
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		/// <summary>Clears the <see cref="T:System.Configuration.NameValueConfigurationCollection" />.</summary>
		// Token: 0x06000477 RID: 1143 RVA: 0x000128FA File Offset: 0x00010AFA
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x00018A92 File Offset: 0x00016C92
		protected override ConfigurationElement CreateNewElement()
		{
			return new NameValueConfigurationElement();
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00018A99 File Offset: 0x00016C99
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((NameValueConfigurationElement)element).Name;
		}

		// Token: 0x040002AE RID: 686
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
