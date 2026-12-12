using System;
using System.Configuration;
using System.Web.Util;
using System.Xml;

namespace System.Web.Configuration
{
	/// <summary>Contains a set of <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> objects.</summary>
	// Token: 0x02000730 RID: 1840
	[ConfigurationCollection(typeof(ProfileGroupSettings), AddItemName = "group")]
	public sealed class ProfileGroupSettingsCollection : ConfigurationElementCollection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.ProfileGroupSettingsCollection" /> class.</summary>
		// Token: 0x060058B6 RID: 22710 RVA: 0x001363D1 File Offset: 0x001345D1
		public ProfileGroupSettingsCollection()
		{
			base.AddElementName = "group";
			base.ClearElementName = string.Empty;
			base.EmitClear = false;
		}

		// Token: 0x170019B2 RID: 6578
		// (get) Token: 0x060058B7 RID: 22711 RVA: 0x001363F6 File Offset: 0x001345F6
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ProfileGroupSettingsCollection._properties;
			}
		}

		/// <summary>Gets a string array of all the key values in the collection.</summary>
		/// <returns>A string array of all the key values in the collection.</returns>
		// Token: 0x170019B3 RID: 6579
		// (get) Token: 0x060058B8 RID: 22712 RVA: 0x001246A9 File Offset: 0x001228A9
		public string[] AllKeys
		{
			get
			{
				return StringUtil.ObjectArrayToStringArray(base.BaseGetAllKeys());
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> object with the specified name.</summary>
		/// <param name="name">The name of a <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> object in the collection.</param>
		/// <returns>The <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> object with the specified name, or <see langword="null" /> if there is no object with that name.</returns>
		// Token: 0x170019B4 RID: 6580
		public ProfileGroupSettings this[string name]
		{
			get
			{
				return (ProfileGroupSettings)base.BaseGet(name);
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> object at the specified index location.</summary>
		/// <param name="index">The index of a <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> object in the collection.</param>
		/// <returns>The <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> object at the specified index, or <see langword="null" /> if there is no object at that index.</returns>
		// Token: 0x170019B5 RID: 6581
		public ProfileGroupSettings this[int index]
		{
			get
			{
				return (ProfileGroupSettings)base.BaseGet(index);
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

		// Token: 0x060058BC RID: 22716 RVA: 0x001267E2 File Offset: 0x001249E2
		internal void AddOrReplace(ProfileGroupSettings groupSettings)
		{
			base.BaseAdd(groupSettings, false);
		}

		// Token: 0x060058BD RID: 22717 RVA: 0x00136419 File Offset: 0x00134619
		protected override ConfigurationElement CreateNewElement()
		{
			return new ProfileGroupSettings();
		}

		// Token: 0x060058BE RID: 22718 RVA: 0x00136420 File Offset: 0x00134620
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((ProfileGroupSettings)element).Name;
		}

		// Token: 0x060058BF RID: 22719 RVA: 0x0013642D File Offset: 0x0013462D
		internal bool InternalIsModified()
		{
			return this.IsModified();
		}

		// Token: 0x060058C0 RID: 22720 RVA: 0x00136435 File Offset: 0x00134635
		internal void InternalResetModified()
		{
			this.ResetModified();
		}

		// Token: 0x060058C1 RID: 22721 RVA: 0x0013643D File Offset: 0x0013463D
		internal void InternalReset(ConfigurationElement parentElement)
		{
			this.Reset(parentElement);
		}

		// Token: 0x060058C2 RID: 22722 RVA: 0x00136448 File Offset: 0x00134648
		internal void InternalUnMerge(ConfigurationElement sourceElement, ConfigurationElement parentElement, ConfigurationSaveMode saveMode)
		{
			this.Unmerge(sourceElement, parentElement, saveMode);
			base.BaseClear();
			ProfileGroupSettingsCollection profileGroupSettingsCollection = sourceElement as ProfileGroupSettingsCollection;
			ProfileGroupSettingsCollection profileGroupSettingsCollection2 = parentElement as ProfileGroupSettingsCollection;
			foreach (object obj in profileGroupSettingsCollection)
			{
				ProfileGroupSettings profileGroupSettings = (ProfileGroupSettings)obj;
				ProfileGroupSettings profileGroupSettings2 = profileGroupSettingsCollection2.Get(profileGroupSettings.Name);
				ProfileGroupSettings profileGroupSettings3 = new ProfileGroupSettings();
				profileGroupSettings3.InternalUnmerge(profileGroupSettings, profileGroupSettings2, saveMode);
				this.BaseAdd(profileGroupSettings3);
			}
		}

		// Token: 0x060058C3 RID: 22723 RVA: 0x001364E0 File Offset: 0x001346E0
		internal bool InternalSerialize(XmlWriter writer, bool serializeCollectionKey)
		{
			if (base.EmitClear)
			{
				throw new ConfigurationErrorsException(SR.GetString("Clear_not_valid"));
			}
			return this.SerializeElement(writer, serializeCollectionKey);
		}

		/// <summary>Adds a <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> object to the collection.</summary>
		/// <param name="group">A <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> object to add to the collection.</param>
		/// <exception cref="T:System.Configuration.ConfigurationException">The <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> object to add already exists in the collection, or the collection is read-only. </exception>
		// Token: 0x060058C4 RID: 22724 RVA: 0x001179CC File Offset: 0x00115BCC
		public void Add(ProfileGroupSettings group)
		{
			this.BaseAdd(group);
		}

		/// <summary>Returns the <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> object at the specified index.</summary>
		/// <param name="index">The index of the <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> object to get.</param>
		/// <returns>The <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> object at the specified index, or <see langword="null" /> if there is no object at that index.</returns>
		// Token: 0x060058C5 RID: 22725 RVA: 0x0013640B File Offset: 0x0013460B
		public ProfileGroupSettings Get(int index)
		{
			return (ProfileGroupSettings)base.BaseGet(index);
		}

		/// <summary>Returns the <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> object with the specified name.</summary>
		/// <param name="name">The name of the <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> object to get.</param>
		/// <returns>The <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> object with the specified name, or <see langword="null" /> if the name does not exist.</returns>
		// Token: 0x060058C6 RID: 22726 RVA: 0x001363FD File Offset: 0x001345FD
		public ProfileGroupSettings Get(string name)
		{
			return (ProfileGroupSettings)base.BaseGet(name);
		}

		/// <summary>Returns the name of the <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> object at the specified index.</summary>
		/// <param name="index">The index of a <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> object.</param>
		/// <returns>The name of the <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> object at the specified index, or <see langword="null" /> if there is no object at that index.</returns>
		// Token: 0x060058C7 RID: 22727 RVA: 0x001246B6 File Offset: 0x001228B6
		public string GetKey(int index)
		{
			return (string)base.BaseGetKey(index);
		}

		/// <summary>Adds the specified <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> object to the collection.</summary>
		/// <param name="group">A <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> object.</param>
		/// <exception cref="T:System.Configuration.ConfigurationException">The <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> object to add already exists in the collection, or the collection is read-only. </exception>
		// Token: 0x060058C8 RID: 22728 RVA: 0x001267E2 File Offset: 0x001249E2
		public void Set(ProfileGroupSettings group)
		{
			base.BaseAdd(group, false);
		}

		/// <summary>Returns the index of the specified <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> object.</summary>
		/// <param name="group">A <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> object in the collection.</param>
		/// <returns>The index of the specified <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> object, or -1 if the specified <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> object is not contained in the collection.</returns>
		// Token: 0x060058C9 RID: 22729 RVA: 0x0012E058 File Offset: 0x0012C258
		public int IndexOf(ProfileGroupSettings group)
		{
			return base.BaseIndexOf(group);
		}

		/// <summary>Removes a <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> object from the collection.</summary>
		/// <param name="name">The name of the <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> object to remove from the collection.</param>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">There is no <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> object at the specified index in the collection, the element has already been removed, or the collection is read-only.</exception>
		// Token: 0x060058CA RID: 22730 RVA: 0x00136504 File Offset: 0x00134704
		public void Remove(string name)
		{
			ConfigurationElement configurationElement = base.BaseGet(name);
			if (configurationElement == null)
			{
				return;
			}
			ElementInformation elementInformation = configurationElement.ElementInformation;
			if (elementInformation.IsPresent)
			{
				base.BaseRemove(name);
				return;
			}
			throw new ConfigurationErrorsException(SR.GetString("Config_base_cannot_remove_inherited_items"));
		}

		/// <summary>Removes a <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> object from the collection.</summary>
		/// <param name="index">The index of the <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> object to remove from the collection.</param>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">There is no <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> object at the specified index in the collection, the element has already been removed, or the collection is read-only. </exception>
		// Token: 0x060058CB RID: 22731 RVA: 0x00136544 File Offset: 0x00134744
		public void RemoveAt(int index)
		{
			ConfigurationElement configurationElement = base.BaseGet(index);
			if (configurationElement == null)
			{
				return;
			}
			ElementInformation elementInformation = configurationElement.ElementInformation;
			if (elementInformation.IsPresent)
			{
				base.BaseRemoveAt(index);
				return;
			}
			throw new ConfigurationErrorsException(SR.GetString("Config_base_cannot_remove_inherited_items"));
		}

		/// <summary>Removes all <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> objects from the collection.</summary>
		// Token: 0x060058CC RID: 22732 RVA: 0x00136584 File Offset: 0x00134784
		public void Clear()
		{
			int num = base.Count - 1;
			this.bModified = true;
			for (int i = num; i >= 0; i--)
			{
				ConfigurationElement configurationElement = base.BaseGet(i);
				if (configurationElement != null)
				{
					ElementInformation elementInformation = configurationElement.ElementInformation;
					if (elementInformation.IsPresent)
					{
						base.BaseRemoveAt(i);
					}
				}
			}
		}

		// Token: 0x060058CD RID: 22733 RVA: 0x001365CE File Offset: 0x001347CE
		protected override void ResetModified()
		{
			this.bModified = false;
			base.ResetModified();
		}

		// Token: 0x060058CE RID: 22734 RVA: 0x001365DD File Offset: 0x001347DD
		protected override bool IsModified()
		{
			return this.bModified || base.IsModified();
		}

		// Token: 0x04002F2A RID: 12074
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002F2B RID: 12075
		private bool bModified;
	}
}
