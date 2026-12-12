using System;
using System.Configuration;
using System.Web.Util;
using System.Xml;

namespace System.Web.Configuration
{
	/// <summary>Contains a set of <see cref="T:System.Web.Configuration.ProfilePropertySettingsCollection" /> objects.</summary>
	// Token: 0x02000734 RID: 1844
	[ConfigurationCollection(typeof(ProfilePropertySettings))]
	public class ProfilePropertySettingsCollection : ConfigurationElementCollection
	{
		/// <summary>Gets a collection of configuration properties.</summary>
		/// <returns>A collection of configuration properties.</returns>
		// Token: 0x170019C1 RID: 6593
		// (get) Token: 0x060058ED RID: 22765 RVA: 0x001369AC File Offset: 0x00134BAC
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ProfilePropertySettingsCollection._properties;
			}
		}

		/// <summary>Gets a value indicating whether the &lt;clear&gt; element is valid as a <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> object.</summary>
		/// <returns>
		///     <see langword="false" /> in all cases.</returns>
		// Token: 0x170019C2 RID: 6594
		// (get) Token: 0x060058EF RID: 22767 RVA: 0x00007722 File Offset: 0x00005922
		protected virtual bool AllowClear
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value indicating whether an error should be thrown if an attempt to create a duplicate object is made.</summary>
		/// <returns>
		///     <see langword="true" /> in all cases.</returns>
		// Token: 0x170019C3 RID: 6595
		// (get) Token: 0x060058F0 RID: 22768 RVA: 0x000097B7 File Offset: 0x000079B7
		protected override bool ThrowOnDuplicate
		{
			get
			{
				return true;
			}
		}

		/// <summary>Handles the reading of unrecognized configuration elements from a configuration file and causes the configuration system to throw an exception if the element cannot be handled.</summary>
		/// <param name="elementName">The name of the unrecognized element.</param>
		/// <param name="reader">An input stream that reads XML from the configuration file.</param>
		/// <returns>
		///     <see langword="true" /> if the unrecognized element was deserialized successfully; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">
		///         <paramref name="elementName" /> equals "clear"- or -
		///         <paramref name="elementName" /> equals "group".</exception>
		// Token: 0x060058F1 RID: 22769 RVA: 0x001369B4 File Offset: 0x00134BB4
		protected override bool OnDeserializeUnrecognizedElement(string elementName, XmlReader reader)
		{
			if (!this.AllowClear && elementName == "clear")
			{
				throw new ConfigurationErrorsException(SR.GetString("Clear_not_valid"), reader);
			}
			if (elementName == "group")
			{
				throw new ConfigurationErrorsException(SR.GetString("Nested_group_not_valid"), reader);
			}
			return base.OnDeserializeUnrecognizedElement(elementName, reader);
		}

		/// <summary>Returns an array containing the names of all the <see cref="T:System.Web.Configuration.ProfileSection" /> objects contained in the collection.</summary>
		/// <returns>An array containing the names of all the <see cref="T:System.Web.Configuration.ProfileSection" /> objects contained in the collection or an empty array if the collection is empty.</returns>
		// Token: 0x170019C4 RID: 6596
		// (get) Token: 0x060058F2 RID: 22770 RVA: 0x001246A9 File Offset: 0x001228A9
		public string[] AllKeys
		{
			get
			{
				return StringUtil.ObjectArrayToStringArray(base.BaseGetAllKeys());
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> object with the specified name.</summary>
		/// <param name="name">The name of a <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> object in the collection. </param>
		/// <returns>The <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> object with the specified name.</returns>
		// Token: 0x170019C5 RID: 6597
		public ProfilePropertySettings this[string name]
		{
			get
			{
				return (ProfilePropertySettings)base.BaseGet(name);
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> object at the specified index location.</summary>
		/// <param name="index">The index of a <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> object in the collection.</param>
		/// <returns>The <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> object at the specified index location.</returns>
		// Token: 0x170019C6 RID: 6598
		public ProfilePropertySettings this[int index]
		{
			get
			{
				return (ProfilePropertySettings)base.BaseGet(index);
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

		/// <summary>When overridden in a derived class, creates a new <see cref="T:System.Configuration.ConfigurationElement" />.</summary>
		/// <returns>A new <see cref="T:System.Configuration.ConfigurationElement" />.</returns>
		// Token: 0x060058F6 RID: 22774 RVA: 0x00136A29 File Offset: 0x00134C29
		protected override ConfigurationElement CreateNewElement()
		{
			return new ProfilePropertySettings();
		}

		/// <summary>Gets the key for the specified configuration element.</summary>
		/// <param name="element">A <see cref="T:System.Configuration.ConfigurationElement" /> in the collection.</param>
		/// <returns>The name of the element.</returns>
		// Token: 0x060058F7 RID: 22775 RVA: 0x00136A30 File Offset: 0x00134C30
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((ProfilePropertySettings)element).Name;
		}

		/// <summary>Adds a <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> object to the collection.</summary>
		/// <param name="propertySettings">A <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> object to add to the collection.</param>
		/// <exception cref="T:System.Configuration.ConfigurationException">The <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> object to add already exists in the collection or the collection is read only.</exception>
		// Token: 0x060058F8 RID: 22776 RVA: 0x001179CC File Offset: 0x00115BCC
		public void Add(ProfilePropertySettings propertySettings)
		{
			this.BaseAdd(propertySettings);
		}

		/// <summary>Returns the <see cref="T:System.Web.Configuration.ProfileSection" /> object at the specified index.</summary>
		/// <param name="index">The index of the <see cref="T:System.Web.Configuration.ProfileSection" /> to get.</param>
		/// <returns>The <see cref="T:System.Web.Configuration.ProfileSection" /> object at the specified index, or <see langword="null" /> if there is no object at that index.</returns>
		// Token: 0x060058F9 RID: 22777 RVA: 0x00136A1B File Offset: 0x00134C1B
		public ProfilePropertySettings Get(int index)
		{
			return (ProfilePropertySettings)base.BaseGet(index);
		}

		/// <summary>Returns the <see cref="T:System.Web.Configuration.ProfileSection" /> object with the specified name.</summary>
		/// <param name="name">The name of the <see cref="T:System.Web.Configuration.ProfileSection" /> to get.</param>
		/// <returns>The <see cref="T:System.Web.Configuration.ProfileSection" /> object with the specified name, or <see langword="null" /> if the name does not exist.</returns>
		// Token: 0x060058FA RID: 22778 RVA: 0x00136A0D File Offset: 0x00134C0D
		public ProfilePropertySettings Get(string name)
		{
			return (ProfilePropertySettings)base.BaseGet(name);
		}

		/// <summary>Gets the name of the <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> at the specified index location.</summary>
		/// <param name="index">The index of a <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> in the collection.</param>
		/// <returns>The name of the <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> at the specified index location.</returns>
		// Token: 0x060058FB RID: 22779 RVA: 0x001246B6 File Offset: 0x001228B6
		public string GetKey(int index)
		{
			return (string)base.BaseGetKey(index);
		}

		/// <summary>Removes a <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> object from the collection.</summary>
		/// <param name="name">The name of a <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> object to remove from the collection.</param>
		/// <exception cref="T:System.Configuration.ConfigurationException">There is no <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> object with the specified key in the collection.- or -The element has already been removed.- or -The collection is read-only.</exception>
		// Token: 0x060058FC RID: 22780 RVA: 0x001179D5 File Offset: 0x00115BD5
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		/// <summary>Removes a <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> object at the specified index location from the collection.</summary>
		/// <param name="index">The index of a <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> object in the collection.</param>
		/// <exception cref="T:System.IndexOutOfRangeException">There is no <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> object at the specified index in the collection.- or -The element has already been removed.- or -The collection is read-only. </exception>
		// Token: 0x060058FD RID: 22781 RVA: 0x001179DE File Offset: 0x00115BDE
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		/// <summary>Adds the specified <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> object to the collection.</summary>
		/// <param name="propertySettings">A <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> object.</param>
		/// <exception cref="T:System.Configuration.ConfigurationException">The <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> object to add already exists in the collection, or the collection is read-only.</exception>
		// Token: 0x060058FE RID: 22782 RVA: 0x001267E2 File Offset: 0x001249E2
		public void Set(ProfilePropertySettings propertySettings)
		{
			base.BaseAdd(propertySettings, false);
		}

		/// <summary>Returns the index of the specified <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> object.</summary>
		/// <param name="propertySettings">A <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> object in the collection.</param>
		/// <returns>The index of the specified <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> object, or -1 if the object is not found in the collection.</returns>
		// Token: 0x060058FF RID: 22783 RVA: 0x0012E058 File Offset: 0x0012C258
		public int IndexOf(ProfilePropertySettings propertySettings)
		{
			return base.BaseIndexOf(propertySettings);
		}

		/// <summary>Removes all <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> objects from the collection.</summary>
		// Token: 0x06005900 RID: 22784 RVA: 0x001179FB File Offset: 0x00115BFB
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x04002F3B RID: 12091
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
