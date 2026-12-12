using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Contains a collection of <see cref="T:System.Web.Configuration.ProfileSettings" /> objects. This class cannot be inherited.</summary>
	// Token: 0x02000737 RID: 1847
	[ConfigurationCollection(typeof(ProfileSettings))]
	public sealed class ProfileSettingsCollection : ConfigurationElementCollection
	{
		// Token: 0x170019D5 RID: 6613
		// (get) Token: 0x06005922 RID: 22818 RVA: 0x00136F7F File Offset: 0x0013517F
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ProfileSettingsCollection._properties;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.Configuration.ProfileSettings" /> object at the specified numeric index in the collection.</summary>
		/// <param name="index">The index of a <see cref="T:System.Web.Configuration.ProfileSettings" /> object in the collection.</param>
		/// <returns>The <see cref="T:System.Web.Configuration.ProfileSettings" /> object at the specified index, or <see langword="null" /> if there is no object at that index.</returns>
		// Token: 0x170019D6 RID: 6614
		public ProfileSettings this[int index]
		{
			get
			{
				return (ProfileSettings)base.BaseGet(index);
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

		/// <summary>Gets the <see cref="T:System.Web.Configuration.ProfileSettings" /> object based on the specified key in the collection.</summary>
		/// <param name="key">The name of the <see cref="T:System.Web.Configuration.ProfileSettings" /> object contained in the collection.</param>
		/// <returns>A <see cref="T:System.Web.Configuration.ProfileSettings" /> object.</returns>
		// Token: 0x170019D7 RID: 6615
		public ProfileSettings this[string key]
		{
			get
			{
				return (ProfileSettings)base.BaseGet(key);
			}
		}

		// Token: 0x06005927 RID: 22823 RVA: 0x00136FA2 File Offset: 0x001351A2
		protected override ConfigurationElement CreateNewElement()
		{
			return new ProfileSettings();
		}

		// Token: 0x06005928 RID: 22824 RVA: 0x00136FA9 File Offset: 0x001351A9
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((ProfileSettings)element).Name;
		}

		/// <summary>Adds a <see cref="T:System.Web.Configuration.ProfileSettings" /> object to the collection.</summary>
		/// <param name="profilesSettings">A <see cref="T:System.Web.Configuration.ProfileSettings" /> object to add to the collection.</param>
		/// <exception cref="T:System.Configuration.ConfigurationException">The <see cref="T:System.Web.Configuration.ProfileSettings" /> object to add already exists in the collection, or the collection is read-only.</exception>
		// Token: 0x06005929 RID: 22825 RVA: 0x001179CC File Offset: 0x00115BCC
		public void Add(ProfileSettings profilesSettings)
		{
			this.BaseAdd(profilesSettings);
		}

		/// <summary>Removes all <see cref="T:System.Web.Configuration.ProfileSettings" /> objects from the collection.</summary>
		// Token: 0x0600592A RID: 22826 RVA: 0x001179FB File Offset: 0x00115BFB
		public void Clear()
		{
			base.BaseClear();
		}

		/// <summary>Removes a <see cref="T:System.Web.Configuration.ProfileSettings" /> object at the specified index location from the collection.</summary>
		/// <param name="index">The index of a <see cref="T:System.Web.Configuration.ProfileSettings" /> object in the collection.</param>
		/// <exception cref="T:System.Configuration.ConfigurationException">There is no <see cref="T:System.Web.Configuration.ProfileSettings" /> object at the specified index in the collection, the element has already been removed, or the collection is read-only.</exception>
		// Token: 0x0600592B RID: 22827 RVA: 0x001179DE File Offset: 0x00115BDE
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		/// <summary>Inserts the specified <see cref="T:System.Web.Configuration.ProfileSettings" /> object at the specified index in the collection.</summary>
		/// <param name="index">The index of a <see cref="T:System.Web.Configuration.ProfileSettings" /> object in the collection.</param>
		/// <param name="authorizationSettings">A <see cref="T:System.Web.Configuration.ProfileSettings" /> object to insert into the collection.</param>
		/// <exception cref="T:System.Configuration.ConfigurationException">The <see cref="T:System.Web.Configuration.ProfileSettings" /> object to add already exists in the collection, the index is invalid, or the collection is read-only.</exception>
		// Token: 0x0600592C RID: 22828 RVA: 0x00118A3E File Offset: 0x00116C3E
		public void Insert(int index, ProfileSettings authorizationSettings)
		{
			this.BaseAdd(index, authorizationSettings);
		}

		/// <summary>Returns the index of the specified <see cref="T:System.Web.Configuration.ProfileSettings" /> object.</summary>
		/// <param name="name">The name of a <see cref="T:System.Web.Configuration.ProfileSettings" /> object in the collection.</param>
		/// <returns>The index of the specified <see cref="T:System.Web.Configuration.ProfileSettings" /> object, or -1 if the object is not found in the collection.</returns>
		// Token: 0x0600592D RID: 22829 RVA: 0x00136FB8 File Offset: 0x001351B8
		public int IndexOf(string name)
		{
			ConfigurationElement configurationElement = base.BaseGet(name);
			if (configurationElement == null)
			{
				return -1;
			}
			return base.BaseIndexOf(configurationElement);
		}

		/// <summary>Removes a <see cref="T:System.Web.Configuration.BufferModeSettings" /> object from the collection.</summary>
		/// <param name="name">The name of a <see cref="T:System.Web.Configuration.ProfileSettings" /> object to remove from the collection.</param>
		/// <exception cref="T:System.Configuration.ConfigurationException">There is no <see cref="T:System.Web.Configuration.ProfileSettings" /> object with the specified key in the collection, the element has already been removed, or the collection is read-only.</exception>
		// Token: 0x0600592E RID: 22830 RVA: 0x001179D5 File Offset: 0x00115BD5
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		/// <summary>Indicates whether the collection contains a <see cref="T:System.Web.Configuration.ProfileSettings" /> object with the specified name.</summary>
		/// <param name="name">The name of a <see cref="T:System.Web.Configuration.ProfileSettings" /> object in the collection.</param>
		/// <returns>
		///     <see langword="true" /> if the collection contains a <see cref="T:System.Web.Configuration.ProfileSettings" /> object with the specified <paramref name="name" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600592F RID: 22831 RVA: 0x00136FD9 File Offset: 0x001351D9
		public bool Contains(string name)
		{
			return this.IndexOf(name) != -1;
		}

		// Token: 0x04002F4B RID: 12107
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
