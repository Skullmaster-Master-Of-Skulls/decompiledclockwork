using System;
using System.Configuration;
using System.Web.Util;
using System.Xml;

namespace System.Web.Configuration
{
	/// <summary>Acts as the top of a two-level named hierarchy of <see cref="T:System.Web.Configuration.ProfilePropertySettingsCollection" /> collections.</summary>
	// Token: 0x02000744 RID: 1860
	[ConfigurationCollection(typeof(ProfilePropertySettings))]
	public sealed class RootProfilePropertySettingsCollection : ProfilePropertySettingsCollection
	{
		// Token: 0x170019F8 RID: 6648
		// (get) Token: 0x060059B6 RID: 22966 RVA: 0x00139438 File Offset: 0x00137638
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return RootProfilePropertySettingsCollection._properties;
			}
		}

		// Token: 0x170019F9 RID: 6649
		// (get) Token: 0x060059B8 RID: 22968 RVA: 0x000097B7 File Offset: 0x000079B7
		protected override bool AllowClear
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170019FA RID: 6650
		// (get) Token: 0x060059B9 RID: 22969 RVA: 0x000097B7 File Offset: 0x000079B7
		protected override bool ThrowOnDuplicate
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060059BA RID: 22970 RVA: 0x00139454 File Offset: 0x00137654
		protected override bool OnDeserializeUnrecognizedElement(string elementName, XmlReader reader)
		{
			bool flag;
			if (elementName == "group")
			{
				ProfileGroupSettings profileGroupSettings = null;
				string attribute = reader.GetAttribute("name");
				ProfileGroupSettingsCollection groupSettings = this.GroupSettings;
				if (attribute != null)
				{
					profileGroupSettings = groupSettings[attribute];
				}
				ProfileGroupSettings profileGroupSettings2 = new ProfileGroupSettings();
				profileGroupSettings2.InternalReset(profileGroupSettings);
				profileGroupSettings2.InternalDeserialize(reader, false);
				groupSettings.AddOrReplace(profileGroupSettings2);
				flag = true;
			}
			else
			{
				if (elementName == "clear")
				{
					this.GroupSettings.Clear();
				}
				flag = base.OnDeserializeUnrecognizedElement(elementName, reader);
			}
			return flag;
		}

		// Token: 0x060059BB RID: 22971 RVA: 0x001394D5 File Offset: 0x001376D5
		protected override bool IsModified()
		{
			return base.IsModified() || this.GroupSettings.InternalIsModified();
		}

		// Token: 0x060059BC RID: 22972 RVA: 0x001394EC File Offset: 0x001376EC
		protected override void ResetModified()
		{
			base.ResetModified();
			this.GroupSettings.InternalResetModified();
		}

		/// <summary>Compares the current <see cref="T:System.Web.Configuration.RootProfilePropertySettingsCollection" /> object to another A <see cref="T:System.Web.Configuration.RootProfilePropertySettingsCollection" /> object.</summary>
		/// <param name="rootProfilePropertySettingsCollection">A <see cref="T:System.Web.Configuration.RootProfilePropertySettingsCollection" /> object to compare to.</param>
		/// <returns>
		///     <see langword="true" /> if the passed <see cref="T:System.Web.Configuration.RootProfilePropertySettingsCollection" /> object is equal to the current object; otherwise, <see langword="false" />.</returns>
		// Token: 0x060059BD RID: 22973 RVA: 0x00139500 File Offset: 0x00137700
		public override bool Equals(object rootProfilePropertySettingsCollection)
		{
			RootProfilePropertySettingsCollection rootProfilePropertySettingsCollection2 = rootProfilePropertySettingsCollection as RootProfilePropertySettingsCollection;
			return rootProfilePropertySettingsCollection2 != null && object.Equals(this, rootProfilePropertySettingsCollection2) && object.Equals(this.GroupSettings, rootProfilePropertySettingsCollection2.GroupSettings);
		}

		/// <summary>Generates a hash code for the collection.</summary>
		/// <returns>Unique integer hash code for the current object.</returns>
		// Token: 0x060059BE RID: 22974 RVA: 0x00139533 File Offset: 0x00137733
		public override int GetHashCode()
		{
			return HashCodeCombiner.CombineHashCodes(base.GetHashCode(), this.GroupSettings.GetHashCode());
		}

		// Token: 0x060059BF RID: 22975 RVA: 0x0013954C File Offset: 0x0013774C
		protected override void Reset(ConfigurationElement parentElement)
		{
			RootProfilePropertySettingsCollection rootProfilePropertySettingsCollection = parentElement as RootProfilePropertySettingsCollection;
			base.Reset(parentElement);
			this.GroupSettings.InternalReset(rootProfilePropertySettingsCollection.GroupSettings);
		}

		// Token: 0x060059C0 RID: 22976 RVA: 0x00139578 File Offset: 0x00137778
		protected override void Unmerge(ConfigurationElement sourceElement, ConfigurationElement parentElement, ConfigurationSaveMode saveMode)
		{
			RootProfilePropertySettingsCollection rootProfilePropertySettingsCollection = parentElement as RootProfilePropertySettingsCollection;
			RootProfilePropertySettingsCollection rootProfilePropertySettingsCollection2 = sourceElement as RootProfilePropertySettingsCollection;
			base.Unmerge(sourceElement, parentElement, saveMode);
			this.GroupSettings.InternalUnMerge(rootProfilePropertySettingsCollection2.GroupSettings, (rootProfilePropertySettingsCollection != null) ? rootProfilePropertySettingsCollection.GroupSettings : null, saveMode);
		}

		// Token: 0x060059C1 RID: 22977 RVA: 0x001395BC File Offset: 0x001377BC
		protected override bool SerializeElement(XmlWriter writer, bool serializeCollectionKey)
		{
			bool flag = false;
			if (base.SerializeElement(null, false) || this.GroupSettings.InternalSerialize(null, false))
			{
				flag |= base.SerializeElement(writer, false);
				flag |= this.GroupSettings.InternalSerialize(writer, false);
			}
			return flag;
		}

		/// <summary>Gets a <see cref="T:System.Web.Configuration.ProfileGroupSettingsCollection" /> containing a collection of <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> objects.</summary>
		/// <returns>A <see cref="T:System.Web.Configuration.ProfileGroupSettingsCollection" /> collection.</returns>
		// Token: 0x170019FB RID: 6651
		// (get) Token: 0x060059C2 RID: 22978 RVA: 0x00139600 File Offset: 0x00137800
		[ConfigurationProperty("group")]
		public ProfileGroupSettingsCollection GroupSettings
		{
			get
			{
				return this._propGroups;
			}
		}

		// Token: 0x04002F88 RID: 12168
		private ProfileGroupSettingsCollection _propGroups = new ProfileGroupSettingsCollection();

		// Token: 0x04002F89 RID: 12169
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
