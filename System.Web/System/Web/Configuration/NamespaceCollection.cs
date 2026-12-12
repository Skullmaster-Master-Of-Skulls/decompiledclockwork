using System;
using System.Collections;
using System.Configuration;
using System.Web.UI;

namespace System.Web.Configuration
{
	/// <summary>Contains a collection of namespace objects. This class cannot be inherited.</summary>
	// Token: 0x0200071A RID: 1818
	[ConfigurationCollection(typeof(NamespaceInfo))]
	public sealed class NamespaceCollection : ConfigurationElementCollection
	{
		// Token: 0x06005785 RID: 22405 RVA: 0x00132B1A File Offset: 0x00130D1A
		static NamespaceCollection()
		{
			NamespaceCollection._properties.Add(NamespaceCollection._propAutoImportVBNamespace);
		}

		// Token: 0x1700193D RID: 6461
		// (get) Token: 0x06005786 RID: 22406 RVA: 0x00132B55 File Offset: 0x00130D55
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return NamespaceCollection._properties;
			}
		}

		/// <summary>Gets or sets a value that determines whether the Visual Basic namespace is imported without having to specify it.</summary>
		/// <returns>
		///     <see langword="true" /> if the Visual Basic namespace is imported automatically; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x1700193E RID: 6462
		// (get) Token: 0x06005787 RID: 22407 RVA: 0x00132B5C File Offset: 0x00130D5C
		// (set) Token: 0x06005788 RID: 22408 RVA: 0x00132B6E File Offset: 0x00130D6E
		[ConfigurationProperty("autoImportVBNamespace", DefaultValue = true)]
		public bool AutoImportVBNamespace
		{
			get
			{
				return (bool)base[NamespaceCollection._propAutoImportVBNamespace];
			}
			set
			{
				base[NamespaceCollection._propAutoImportVBNamespace] = value;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.Configuration.NamespaceInfo" /> object at the specified index in the collection.</summary>
		/// <param name="index">The index of a <see cref="T:System.Web.Configuration.NamespaceInfo" /> object in the collection.</param>
		/// <returns>
		///     <see cref="T:System.Web.Configuration.NamespaceInfo" /> object at the specified index, or <see langword="null" /> if there is no object at that index.</returns>
		// Token: 0x1700193F RID: 6463
		public NamespaceInfo this[int index]
		{
			get
			{
				return (NamespaceInfo)base.BaseGet(index);
			}
			set
			{
				if (base.BaseGet(index) != null)
				{
					base.BaseRemoveAt(index);
				}
				this.BaseAdd(index, value);
				this._namespaceEntries = null;
			}
		}

		/// <summary>Adds a <see cref="T:System.Web.Configuration.NamespaceInfo" /> object to the collection.</summary>
		/// <param name="namespaceInformation">A <see cref="T:System.Web.Configuration.NamespaceInfo" /> object to add to the collection.</param>
		/// <exception cref="T:System.Configuration.ConfigurationException">The <see cref="T:System.Web.Configuration.NamespaceInfo" /> object to add already exists in the collection or the collection is read-only.</exception>
		// Token: 0x0600578B RID: 22411 RVA: 0x00132BB0 File Offset: 0x00130DB0
		public void Add(NamespaceInfo namespaceInformation)
		{
			this.BaseAdd(namespaceInformation);
			this._namespaceEntries = null;
		}

		/// <summary>Removes the <see cref="T:System.Web.Configuration.NamespaceInfo" /> object with the specified key from the collection.</summary>
		/// <param name="s">The namespace of a <see cref="T:System.Web.Configuration.NamespaceInfo" /> object to remove from the collection.</param>
		/// <exception cref="T:System.Configuration.ConfigurationException">There is no <see cref="T:System.Web.Configuration.NamespaceInfo" /> object with the specified key in the collection.- or -The element has already been removed.- or -The collection is read-only.</exception>
		// Token: 0x0600578C RID: 22412 RVA: 0x00132BC0 File Offset: 0x00130DC0
		public void Remove(string s)
		{
			base.BaseRemove(s);
			this._namespaceEntries = null;
		}

		/// <summary>Removes a <see cref="T:System.Web.Configuration.ProfileGroupSettings" /> object from the specified index in the collection.</summary>
		/// <param name="index">The index of a <see cref="T:System.Web.Configuration.NamespaceInfo" /> object to remove from the collection.</param>
		/// <exception cref="T:System.Configuration.ConfigurationException">There is no <see cref="T:System.Web.Configuration.NamespaceInfo" /> object at the specified index in the collection.- or -The element has already been removed.- or -The collection is read-only.</exception>
		// Token: 0x0600578D RID: 22413 RVA: 0x00132BD0 File Offset: 0x00130DD0
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
			this._namespaceEntries = null;
		}

		// Token: 0x0600578E RID: 22414 RVA: 0x00132BE0 File Offset: 0x00130DE0
		protected override ConfigurationElement CreateNewElement()
		{
			return new NamespaceInfo();
		}

		// Token: 0x0600578F RID: 22415 RVA: 0x00132BE7 File Offset: 0x00130DE7
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((NamespaceInfo)element).Namespace;
		}

		/// <summary>Removes all <see cref="T:System.Web.Configuration.NamespaceInfo" /> objects from the collection.</summary>
		// Token: 0x06005790 RID: 22416 RVA: 0x00132BF4 File Offset: 0x00130DF4
		public void Clear()
		{
			base.BaseClear();
			this._namespaceEntries = null;
		}

		// Token: 0x17001940 RID: 6464
		// (get) Token: 0x06005791 RID: 22417 RVA: 0x00132C04 File Offset: 0x00130E04
		internal Hashtable NamespaceEntries
		{
			get
			{
				if (this._namespaceEntries == null)
				{
					lock (this)
					{
						if (this._namespaceEntries == null)
						{
							this._namespaceEntries = new Hashtable(StringComparer.OrdinalIgnoreCase);
							foreach (object obj in this)
							{
								NamespaceInfo namespaceInfo = (NamespaceInfo)obj;
								NamespaceEntry namespaceEntry = new NamespaceEntry();
								namespaceEntry.Namespace = namespaceInfo.Namespace;
								namespaceEntry.Line = namespaceInfo.ElementInformation.Properties["namespace"].LineNumber;
								namespaceEntry.VirtualPath = namespaceInfo.ElementInformation.Properties["namespace"].Source;
								if (namespaceEntry.Line == 0)
								{
									namespaceEntry.Line = 1;
								}
								this._namespaceEntries[namespaceInfo.Namespace] = namespaceEntry;
							}
						}
					}
				}
				return this._namespaceEntries;
			}
		}

		// Token: 0x04002E8E RID: 11918
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002E8F RID: 11919
		private static readonly ConfigurationProperty _propAutoImportVBNamespace = new ConfigurationProperty("autoImportVBNamespace", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04002E90 RID: 11920
		private Hashtable _namespaceEntries;
	}
}
