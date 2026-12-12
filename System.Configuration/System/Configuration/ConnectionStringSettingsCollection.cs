using System;

namespace System.Configuration
{
	/// <summary>Contains a collection of <see cref="T:System.Configuration.ConnectionStringSettings" /> objects.</summary>
	// Token: 0x0200004B RID: 75
	[ConfigurationCollection(typeof(ConnectionStringSettings))]
	public sealed class ConnectionStringSettingsCollection : ConfigurationElementCollection
	{
		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000321 RID: 801 RVA: 0x00012849 File Offset: 0x00010A49
		protected internal override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ConnectionStringSettingsCollection._properties;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConnectionStringSettingsCollection" /> class.</summary>
		// Token: 0x06000322 RID: 802 RVA: 0x00012850 File Offset: 0x00010A50
		public ConnectionStringSettingsCollection()
			: base(StringComparer.OrdinalIgnoreCase)
		{
		}

		/// <summary>Gets or sets the connection string at the specified index in the collection.</summary>
		/// <param name="index">The index of a <see cref="T:System.Configuration.ConnectionStringSettings" /> object in the collection.</param>
		/// <returns>The <see cref="T:System.Configuration.ConnectionStringSettings" /> object at the specified index.</returns>
		// Token: 0x170000E6 RID: 230
		public ConnectionStringSettings this[int index]
		{
			get
			{
				return (ConnectionStringSettings)base.BaseGet(index);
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

		/// <summary>Gets or sets the <see cref="T:System.Configuration.ConnectionStringSettings" /> object with the specified name in the collection.</summary>
		/// <param name="name">The name of a <see cref="T:System.Configuration.ConnectionStringSettings" /> object in the collection.</param>
		/// <returns>The <see cref="T:System.Configuration.ConnectionStringSettings" /> object with the specified name; otherwise, <see langword="null" />.</returns>
		// Token: 0x170000E7 RID: 231
		public ConnectionStringSettings this[string name]
		{
			get
			{
				return (ConnectionStringSettings)base.BaseGet(name);
			}
		}

		/// <summary>Returns the collection index of the passed <see cref="T:System.Configuration.ConnectionStringSettings" /> object.</summary>
		/// <param name="settings">A <see cref="T:System.Configuration.ConnectionStringSettings" /> object in the collection.</param>
		/// <returns>The collection index of the specified <see cref="T:System.Configuration.ConnectionStringSettingsCollection" /> object.</returns>
		// Token: 0x06000326 RID: 806 RVA: 0x00012893 File Offset: 0x00010A93
		public int IndexOf(ConnectionStringSettings settings)
		{
			return base.BaseIndexOf(settings);
		}

		// Token: 0x06000327 RID: 807 RVA: 0x0001289C File Offset: 0x00010A9C
		protected override void BaseAdd(int index, ConfigurationElement element)
		{
			if (index == -1)
			{
				base.BaseAdd(element, false);
				return;
			}
			base.BaseAdd(index, element);
		}

		/// <summary>Adds a <see cref="T:System.Configuration.ConnectionStringSettings" /> object to the collection.</summary>
		/// <param name="settings">A <see cref="T:System.Configuration.ConnectionStringSettings" /> object to add to the collection.</param>
		// Token: 0x06000328 RID: 808 RVA: 0x000128B3 File Offset: 0x00010AB3
		public void Add(ConnectionStringSettings settings)
		{
			this.BaseAdd(settings);
		}

		/// <summary>Removes the specified <see cref="T:System.Configuration.ConnectionStringSettings" /> object from the collection.</summary>
		/// <param name="settings">A <see cref="T:System.Configuration.ConnectionStringSettings" /> object in the collection.</param>
		// Token: 0x06000329 RID: 809 RVA: 0x000128BC File Offset: 0x00010ABC
		public void Remove(ConnectionStringSettings settings)
		{
			if (base.BaseIndexOf(settings) >= 0)
			{
				base.BaseRemove(settings.Key);
			}
		}

		/// <summary>Removes the <see cref="T:System.Configuration.ConnectionStringSettings" /> object at the specified index in the collection.</summary>
		/// <param name="index">The index of a <see cref="T:System.Configuration.ConnectionStringSettings" /> object in the collection.</param>
		// Token: 0x0600032A RID: 810 RVA: 0x000128D4 File Offset: 0x00010AD4
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		/// <summary>Removes the specified <see cref="T:System.Configuration.ConnectionStringSettings" /> object from the collection.</summary>
		/// <param name="name">The name of a <see cref="T:System.Configuration.ConnectionStringSettings" /> object in the collection.</param>
		// Token: 0x0600032B RID: 811 RVA: 0x000128DD File Offset: 0x00010ADD
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		// Token: 0x0600032C RID: 812 RVA: 0x000128E6 File Offset: 0x00010AE6
		protected override ConfigurationElement CreateNewElement()
		{
			return new ConnectionStringSettings();
		}

		// Token: 0x0600032D RID: 813 RVA: 0x000128ED File Offset: 0x00010AED
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((ConnectionStringSettings)element).Key;
		}

		/// <summary>Removes all the <see cref="T:System.Configuration.ConnectionStringSettings" /> objects from the collection.</summary>
		// Token: 0x0600032E RID: 814 RVA: 0x000128FA File Offset: 0x00010AFA
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x0400023D RID: 573
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
