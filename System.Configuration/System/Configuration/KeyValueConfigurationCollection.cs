using System;

namespace System.Configuration
{
	/// <summary>Contains a collection of <see cref="T:System.Configuration.KeyValueConfigurationElement" /> objects.</summary>
	// Token: 0x02000068 RID: 104
	[ConfigurationCollection(typeof(KeyValueConfigurationElement))]
	public class KeyValueConfigurationCollection : ConfigurationElementCollection
	{
		/// <summary>Gets a collection of configuration properties.</summary>
		/// <returns>A collection of configuration properties.</returns>
		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060003F1 RID: 1009 RVA: 0x000141F6 File Offset: 0x000123F6
		protected internal override ConfigurationPropertyCollection Properties
		{
			get
			{
				return KeyValueConfigurationCollection._properties;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.KeyValueConfigurationCollection" /> class.</summary>
		// Token: 0x060003F2 RID: 1010 RVA: 0x000141FD File Offset: 0x000123FD
		public KeyValueConfigurationCollection()
			: base(StringComparer.OrdinalIgnoreCase)
		{
			this.internalAddToEnd = true;
		}

		/// <summary>Gets a value indicating whether an attempt to add a duplicate <see cref="T:System.Configuration.KeyValueConfigurationElement" /> object to the <see cref="T:System.Configuration.KeyValueConfigurationCollection" /> collection will cause an exception to be thrown.</summary>
		/// <returns>
		///   <see langword="true" /> if an attempt to add a duplicate <see cref="T:System.Configuration.KeyValueConfigurationElement" /> to the <see cref="T:System.Configuration.KeyValueConfigurationCollection" /> will cause an exception to be thrown; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060003F3 RID: 1011 RVA: 0x0000871D File Offset: 0x0000691D
		protected override bool ThrowOnDuplicate
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets the <see cref="T:System.Configuration.KeyValueConfigurationElement" /> object based on the supplied parameter.</summary>
		/// <param name="key">The key of the <see cref="T:System.Configuration.KeyValueConfigurationElement" /> contained in the collection.</param>
		/// <returns>A configuration element, or <see langword="null" /> if the key does not exist in the collection.</returns>
		// Token: 0x17000121 RID: 289
		public KeyValueConfigurationElement this[string key]
		{
			get
			{
				return (KeyValueConfigurationElement)base.BaseGet(key);
			}
		}

		/// <summary>Gets the keys to all items contained in the <see cref="T:System.Configuration.KeyValueConfigurationCollection" /> collection.</summary>
		/// <returns>A string array.</returns>
		// Token: 0x17000122 RID: 290
		// (get) Token: 0x060003F5 RID: 1013 RVA: 0x0001421F File Offset: 0x0001241F
		public string[] AllKeys
		{
			get
			{
				return StringUtil.ObjectArrayToStringArray(base.BaseGetAllKeys());
			}
		}

		/// <summary>Adds a <see cref="T:System.Configuration.KeyValueConfigurationElement" /> object to the collection based on the supplied parameters.</summary>
		/// <param name="keyValue">A <see cref="T:System.Configuration.KeyValueConfigurationElement" />.</param>
		// Token: 0x060003F6 RID: 1014 RVA: 0x0001422C File Offset: 0x0001242C
		public void Add(KeyValueConfigurationElement keyValue)
		{
			keyValue.Init();
			KeyValueConfigurationElement keyValueConfigurationElement = (KeyValueConfigurationElement)base.BaseGet(keyValue.Key);
			if (keyValueConfigurationElement == null)
			{
				this.BaseAdd(keyValue);
				return;
			}
			KeyValueConfigurationElement keyValueConfigurationElement2 = keyValueConfigurationElement;
			keyValueConfigurationElement2.Value = keyValueConfigurationElement2.Value + "," + keyValue.Value;
			int num = base.BaseIndexOf(keyValueConfigurationElement);
			base.BaseRemoveAt(num);
			this.BaseAdd(num, keyValueConfigurationElement);
		}

		/// <summary>Adds a <see cref="T:System.Configuration.KeyValueConfigurationElement" /> object to the collection based on the supplied parameters.</summary>
		/// <param name="key">A string specifying the key.</param>
		/// <param name="value">A string specifying the value.</param>
		// Token: 0x060003F7 RID: 1015 RVA: 0x00014290 File Offset: 0x00012490
		public void Add(string key, string value)
		{
			KeyValueConfigurationElement keyValueConfigurationElement = new KeyValueConfigurationElement(key, value);
			this.Add(keyValueConfigurationElement);
		}

		/// <summary>Removes a <see cref="T:System.Configuration.KeyValueConfigurationElement" /> object from the collection.</summary>
		/// <param name="key">A string specifying the <paramref name="key" />.</param>
		// Token: 0x060003F8 RID: 1016 RVA: 0x000128DD File Offset: 0x00010ADD
		public void Remove(string key)
		{
			base.BaseRemove(key);
		}

		/// <summary>Clears the <see cref="T:System.Configuration.KeyValueConfigurationCollection" /> collection.</summary>
		// Token: 0x060003F9 RID: 1017 RVA: 0x000128FA File Offset: 0x00010AFA
		public void Clear()
		{
			base.BaseClear();
		}

		/// <summary>When overridden in a derived class, the <see cref="M:System.Configuration.KeyValueConfigurationCollection.CreateNewElement" /> method creates a new <see cref="T:System.Configuration.KeyValueConfigurationElement" /> object.</summary>
		/// <returns>A newly created <see cref="T:System.Configuration.KeyValueConfigurationElement" />.</returns>
		// Token: 0x060003FA RID: 1018 RVA: 0x000142AC File Offset: 0x000124AC
		protected override ConfigurationElement CreateNewElement()
		{
			return new KeyValueConfigurationElement();
		}

		/// <summary>Gets the element key for a specified configuration element when overridden in a derived class.</summary>
		/// <param name="element">The <see cref="T:System.Configuration.KeyValueConfigurationElement" /> to which the key should be returned.</param>
		/// <returns>An object that acts as the key for the specified <see cref="T:System.Configuration.KeyValueConfigurationElement" />.</returns>
		// Token: 0x060003FB RID: 1019 RVA: 0x000142B3 File Offset: 0x000124B3
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((KeyValueConfigurationElement)element).Key;
		}

		// Token: 0x0400028C RID: 652
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
