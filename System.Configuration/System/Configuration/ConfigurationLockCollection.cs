using System;
using System.Collections;
using System.Collections.Specialized;
using System.Text;

namespace System.Configuration
{
	/// <summary>Contains a collection of locked configuration objects. This class cannot be inherited.</summary>
	// Token: 0x0200002C RID: 44
	public sealed class ConfigurationLockCollection : IEnumerable, ICollection
	{
		// Token: 0x06000211 RID: 529 RVA: 0x0000FA18 File Offset: 0x0000DC18
		internal ConfigurationLockCollection(ConfigurationElement thisElement)
			: this(thisElement, ConfigurationLockCollectionType.LockedAttributes)
		{
		}

		// Token: 0x06000212 RID: 530 RVA: 0x0000FA22 File Offset: 0x0000DC22
		internal ConfigurationLockCollection(ConfigurationElement thisElement, ConfigurationLockCollectionType lockType)
			: this(thisElement, lockType, string.Empty)
		{
		}

		// Token: 0x06000213 RID: 531 RVA: 0x0000FA31 File Offset: 0x0000DC31
		internal ConfigurationLockCollection(ConfigurationElement thisElement, ConfigurationLockCollectionType lockType, string ignoreName)
			: this(thisElement, lockType, ignoreName, null)
		{
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0000FA40 File Offset: 0x0000DC40
		internal ConfigurationLockCollection(ConfigurationElement thisElement, ConfigurationLockCollectionType lockType, string ignoreName, ConfigurationLockCollection parentCollection)
		{
			this._thisElement = thisElement;
			this._lockType = lockType;
			this.internalDictionary = new HybridDictionary();
			this.internalArraylist = new ArrayList();
			this._bModified = false;
			this._bExceptionList = this._lockType == ConfigurationLockCollectionType.LockedExceptionList || this._lockType == ConfigurationLockCollectionType.LockedElementsExceptionList;
			this._ignoreName = ignoreName;
			if (parentCollection != null)
			{
				foreach (object obj in parentCollection)
				{
					string text = (string)obj;
					this.Add(text, ConfigurationValueFlags.Inherited);
					if (this._bExceptionList)
					{
						if (this.SeedList.Length != 0)
						{
							this.SeedList += ",";
						}
						this.SeedList += text;
					}
				}
			}
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0000FB40 File Offset: 0x0000DD40
		internal void ClearSeedList()
		{
			this.SeedList = string.Empty;
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000216 RID: 534 RVA: 0x0000FB4D File Offset: 0x0000DD4D
		internal ConfigurationLockCollectionType LockType
		{
			get
			{
				return this._lockType;
			}
		}

		/// <summary>Locks a configuration object by adding it to the collection.</summary>
		/// <param name="name">The name of the configuration object.</param>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">Occurs when the <paramref name="name" /> does not match an existing configuration object within the collection.</exception>
		// Token: 0x06000217 RID: 535 RVA: 0x0000FB58 File Offset: 0x0000DD58
		public void Add(string name)
		{
			if ((this._thisElement.ItemLocked & ConfigurationValueFlags.Locked) != ConfigurationValueFlags.Default && (this._thisElement.ItemLocked & ConfigurationValueFlags.Inherited) != ConfigurationValueFlags.Default)
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_base_attribute_locked", new object[] { name }));
			}
			ConfigurationValueFlags configurationValueFlags = ConfigurationValueFlags.Modified;
			string text = name.Trim();
			ConfigurationProperty configurationProperty = this._thisElement.Properties[text];
			if (configurationProperty == null && text != "*")
			{
				ConfigurationElementCollection configurationElementCollection = this._thisElement as ConfigurationElementCollection;
				if (configurationElementCollection == null && this._thisElement.Properties.DefaultCollectionProperty != null)
				{
					configurationElementCollection = this._thisElement[this._thisElement.Properties.DefaultCollectionProperty] as ConfigurationElementCollection;
				}
				if (configurationElementCollection == null || this._lockType == ConfigurationLockCollectionType.LockedAttributes || this._lockType == ConfigurationLockCollectionType.LockedExceptionList)
				{
					this._thisElement.ReportInvalidLock(text, this._lockType, null, null);
				}
				else if (!configurationElementCollection.IsLockableElement(text))
				{
					this._thisElement.ReportInvalidLock(text, this._lockType, null, configurationElementCollection.LockableElements);
				}
			}
			else
			{
				if (configurationProperty != null && configurationProperty.IsRequired)
				{
					throw new ConfigurationErrorsException(SR.GetString("Config_base_required_attribute_lock_attempt", new object[] { configurationProperty.Name }));
				}
				if (text != "*")
				{
					if (this._lockType == ConfigurationLockCollectionType.LockedElements || this._lockType == ConfigurationLockCollectionType.LockedElementsExceptionList)
					{
						if (!typeof(ConfigurationElement).IsAssignableFrom(configurationProperty.Type))
						{
							this._thisElement.ReportInvalidLock(text, this._lockType, null, null);
						}
					}
					else if (typeof(ConfigurationElement).IsAssignableFrom(configurationProperty.Type))
					{
						this._thisElement.ReportInvalidLock(text, this._lockType, null, null);
					}
				}
			}
			if (this.internalDictionary.Contains(name))
			{
				configurationValueFlags = ConfigurationValueFlags.Modified | (ConfigurationValueFlags)this.internalDictionary[name];
				this.internalDictionary.Remove(name);
				this.internalArraylist.Remove(name);
			}
			this.internalDictionary.Add(name, configurationValueFlags);
			this.internalArraylist.Add(name);
			this._bModified = true;
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0000FD6C File Offset: 0x0000DF6C
		internal void Add(string name, ConfigurationValueFlags flags)
		{
			if (flags != ConfigurationValueFlags.Inherited && this.internalDictionary.Contains(name))
			{
				flags = ConfigurationValueFlags.Modified | (ConfigurationValueFlags)this.internalDictionary[name];
				this.internalDictionary.Remove(name);
				this.internalArraylist.Remove(name);
			}
			this.internalDictionary.Add(name, flags);
			this.internalArraylist.Add(name);
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0000FDD8 File Offset: 0x0000DFD8
		internal bool DefinedInParent(string name)
		{
			if (name == null)
			{
				return false;
			}
			if (this._bExceptionList)
			{
				string text = "," + this.SeedList + ",";
				if (name.Equals(this._ignoreName) || text.IndexOf("," + name + ",", StringComparison.Ordinal) >= 0)
				{
					return true;
				}
			}
			return this.internalDictionary.Contains(name) && ((ConfigurationValueFlags)this.internalDictionary[name] & ConfigurationValueFlags.Inherited) > ConfigurationValueFlags.Default;
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000FE58 File Offset: 0x0000E058
		internal bool IsValueModified(string name)
		{
			return this.internalDictionary.Contains(name) && ((ConfigurationValueFlags)this.internalDictionary[name] & ConfigurationValueFlags.Modified) > ConfigurationValueFlags.Default;
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0000FE80 File Offset: 0x0000E080
		internal void RemoveInheritedLocks()
		{
			StringCollection stringCollection = new StringCollection();
			foreach (object obj in this)
			{
				string text = (string)obj;
				if (this.DefinedInParent(text))
				{
					stringCollection.Add(text);
				}
			}
			foreach (string text2 in stringCollection)
			{
				this.internalDictionary.Remove(text2);
				this.internalArraylist.Remove(text2);
			}
		}

		/// <summary>Removes a configuration object from the collection.</summary>
		/// <param name="name">The name of the configuration object.</param>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">Occurs when the <paramref name="name" /> does not match an existing configuration object within the collection.</exception>
		// Token: 0x0600021C RID: 540 RVA: 0x0000FF3C File Offset: 0x0000E13C
		public void Remove(string name)
		{
			if (!this.internalDictionary.Contains(name))
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_base_collection_entry_not_found", new object[] { name }));
			}
			if (this._bExceptionList || ((ConfigurationValueFlags)this.internalDictionary[name] & ConfigurationValueFlags.Inherited) == ConfigurationValueFlags.Default)
			{
				this.internalDictionary.Remove(name);
				this.internalArraylist.Remove(name);
				this._bModified = true;
				return;
			}
			if (((ConfigurationValueFlags)this.internalDictionary[name] & ConfigurationValueFlags.Modified) != ConfigurationValueFlags.Default)
			{
				ConfigurationValueFlags configurationValueFlags = (ConfigurationValueFlags)this.internalDictionary[name];
				configurationValueFlags &= ~ConfigurationValueFlags.Modified;
				this.internalDictionary[name] = configurationValueFlags;
				this._bModified = true;
				return;
			}
			throw new ConfigurationErrorsException(SR.GetString("Config_base_attribute_locked", new object[] { name }));
		}

		/// <summary>Gets an <see cref="T:System.Collections.IEnumerator" /> object, which is used to iterate through this <see cref="T:System.Configuration.ConfigurationLockCollection" /> collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> object.</returns>
		// Token: 0x0600021D RID: 541 RVA: 0x0001000D File Offset: 0x0000E20D
		public IEnumerator GetEnumerator()
		{
			return this.internalArraylist.GetEnumerator();
		}

		// Token: 0x0600021E RID: 542 RVA: 0x0001001C File Offset: 0x0000E21C
		internal void ClearInternal(bool useSeedIfAvailble)
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in this.internalDictionary)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				if (((ConfigurationValueFlags)dictionaryEntry.Value & ConfigurationValueFlags.Inherited) == ConfigurationValueFlags.Default || this._bExceptionList)
				{
					arrayList.Add(dictionaryEntry.Key);
				}
			}
			foreach (object obj2 in arrayList)
			{
				this.internalDictionary.Remove(obj2);
				this.internalArraylist.Remove(obj2);
			}
			if (useSeedIfAvailble && !string.IsNullOrEmpty(this.SeedList))
			{
				string[] array = this.SeedList.Split(new char[] { ',' });
				foreach (string text in array)
				{
					this.Add(text, ConfigurationValueFlags.Inherited);
				}
			}
			this._bModified = true;
		}

		/// <summary>Clears all configuration objects from the collection.</summary>
		// Token: 0x0600021F RID: 543 RVA: 0x00010148 File Offset: 0x0000E348
		public void Clear()
		{
			this.ClearInternal(true);
		}

		/// <summary>Verifies whether a specific configuration object is locked.</summary>
		/// <param name="name">The name of the configuration object to verify.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Configuration.ConfigurationLockCollection" /> contains the specified configuration object; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000220 RID: 544 RVA: 0x00010151 File Offset: 0x0000E351
		public bool Contains(string name)
		{
			return (this._bExceptionList && name.Equals(this._ignoreName)) || this.internalDictionary.Contains(name);
		}

		/// <summary>Gets the number of locked configuration objects contained in the collection.</summary>
		/// <returns>The number of locked configuration objects contained in the collection.</returns>
		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000221 RID: 545 RVA: 0x00010177 File Offset: 0x0000E377
		public int Count
		{
			get
			{
				return this.internalDictionary.Count;
			}
		}

		/// <summary>Gets a value specifying whether the collection is synchronized.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Configuration.ConfigurationLockCollection" /> collection is synchronized; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000222 RID: 546 RVA: 0x0000871D File Offset: 0x0000691D
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets an object used to synchronize access to this <see cref="T:System.Configuration.ConfigurationLockCollection" /> collection.</summary>
		/// <returns>An object used to synchronize access to this <see cref="T:System.Configuration.ConfigurationLockCollection" /> collection.</returns>
		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000223 RID: 547 RVA: 0x00010184 File Offset: 0x0000E384
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		/// <summary>Copies the entire <see cref="T:System.Configuration.ConfigurationLockCollection" /> collection to a compatible one-dimensional <see cref="T:System.Array" />, starting at the specified index of the target array.</summary>
		/// <param name="array">A one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from the <see cref="T:System.Configuration.ConfigurationLockCollection" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		// Token: 0x06000224 RID: 548 RVA: 0x0000DD0C File Offset: 0x0000BF0C
		public void CopyTo(string[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		/// <summary>Copies the entire <see cref="T:System.Configuration.ConfigurationLockCollection" /> collection to a compatible one-dimensional <see cref="T:System.Array" />, starting at the specified index of the target array.</summary>
		/// <param name="array">A one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from the <see cref="T:System.Configuration.ConfigurationLockCollection" /> collection. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		// Token: 0x06000225 RID: 549 RVA: 0x00010187 File Offset: 0x0000E387
		void ICollection.CopyTo(Array array, int index)
		{
			this.internalArraylist.CopyTo(array, index);
		}

		/// <summary>Gets a value specifying whether the collection has been modified.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Configuration.ConfigurationLockCollection" /> collection has been modified; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000226 RID: 550 RVA: 0x00010196 File Offset: 0x0000E396
		public bool IsModified
		{
			get
			{
				return this._bModified;
			}
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0001019E File Offset: 0x0000E39E
		internal void ResetModified()
		{
			this._bModified = false;
		}

		/// <summary>Verifies whether a specific configuration object is read-only.</summary>
		/// <param name="name">The name of the configuration object to verify.</param>
		/// <returns>
		///   <see langword="true" /> if the specified configuration object in the <see cref="T:System.Configuration.ConfigurationLockCollection" /> collection is read-only; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The specified configuration object is not in the collection.</exception>
		// Token: 0x06000228 RID: 552 RVA: 0x000101A7 File Offset: 0x0000E3A7
		public bool IsReadOnly(string name)
		{
			if (!this.internalDictionary.Contains(name))
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_base_collection_entry_not_found", new object[] { name }));
			}
			return ((ConfigurationValueFlags)this.internalDictionary[name] & ConfigurationValueFlags.Inherited) > ConfigurationValueFlags.Default;
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000229 RID: 553 RVA: 0x000101E7 File Offset: 0x0000E3E7
		internal bool ExceptionList
		{
			get
			{
				return this._bExceptionList;
			}
		}

		/// <summary>Gets a list of configuration objects contained in the collection.</summary>
		/// <returns>A comma-delimited string that lists the lock configuration objects in the collection.</returns>
		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600022A RID: 554 RVA: 0x000101F0 File Offset: 0x0000E3F0
		public string AttributeList
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (object obj in this.internalDictionary)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					if (stringBuilder.Length != 0)
					{
						stringBuilder.Append(',');
					}
					stringBuilder.Append(dictionaryEntry.Key);
				}
				return stringBuilder.ToString();
			}
		}

		/// <summary>Locks a set of configuration objects based on the supplied list.</summary>
		/// <param name="attributeList">A comma-delimited string.</param>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">Occurs when an item in the <paramref name="attributeList" /> parameter is not a valid lockable configuration attribute.</exception>
		// Token: 0x0600022B RID: 555 RVA: 0x00010270 File Offset: 0x0000E470
		public void SetFromList(string attributeList)
		{
			string[] array = attributeList.Split(new char[] { ',', ';', ':' });
			this.Clear();
			foreach (string text in array)
			{
				string text2 = text.Trim();
				if (!this.Contains(text2))
				{
					this.Add(text2);
				}
			}
		}

		/// <summary>Gets a value specifying whether the collection of locked objects has parent elements.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Configuration.ConfigurationLockCollection" /> collection has parent elements; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600022C RID: 556 RVA: 0x000102CC File Offset: 0x0000E4CC
		public bool HasParentElements
		{
			get
			{
				bool flag = false;
				if (this.ExceptionList && this.internalDictionary.Count == 0 && !string.IsNullOrEmpty(this.SeedList))
				{
					return true;
				}
				foreach (object obj in this.internalDictionary)
				{
					if (((ConfigurationValueFlags)((DictionaryEntry)obj).Value & ConfigurationValueFlags.Inherited) != ConfigurationValueFlags.Default)
					{
						flag = true;
						break;
					}
				}
				return flag;
			}
		}

		// Token: 0x040001CC RID: 460
		private HybridDictionary internalDictionary;

		// Token: 0x040001CD RID: 461
		private ArrayList internalArraylist;

		// Token: 0x040001CE RID: 462
		private bool _bModified;

		// Token: 0x040001CF RID: 463
		private bool _bExceptionList;

		// Token: 0x040001D0 RID: 464
		private string _ignoreName = string.Empty;

		// Token: 0x040001D1 RID: 465
		private ConfigurationElement _thisElement;

		// Token: 0x040001D2 RID: 466
		private ConfigurationLockCollectionType _lockType;

		// Token: 0x040001D3 RID: 467
		private string SeedList = string.Empty;

		// Token: 0x040001D4 RID: 468
		private const string LockAll = "*";
	}
}
