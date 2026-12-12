using System;
using System.Collections;
using System.Diagnostics;
using System.Xml;

namespace System.Configuration
{
	/// <summary>Represents a configuration element containing a collection of child elements.</summary>
	// Token: 0x02000025 RID: 37
	[DebuggerDisplay("Count = {Count}")]
	public abstract class ConfigurationElementCollection : ConfigurationElement, ICollection, IEnumerable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigurationElementCollection" /> class.</summary>
		// Token: 0x0600019E RID: 414 RVA: 0x0000D09F File Offset: 0x0000B29F
		protected ConfigurationElementCollection()
		{
		}

		/// <summary>Creates a new instance of the <see cref="T:System.Configuration.ConfigurationElementCollection" /> class.</summary>
		/// <param name="comparer">The <see cref="T:System.Collections.IComparer" /> comparer to use.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="comparer" /> is <see langword="null" />.</exception>
		// Token: 0x0600019F RID: 415 RVA: 0x0000D0E0 File Offset: 0x0000B2E0
		protected ConfigurationElementCollection(IComparer comparer)
		{
			if (comparer == null)
			{
				throw new ArgumentNullException("comparer");
			}
			this._comparer = comparer;
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x0000D13F File Offset: 0x0000B33F
		private ArrayList Items
		{
			get
			{
				return this._items;
			}
		}

		/// <summary>Gets or sets the name of the <see cref="T:System.Configuration.ConfigurationElement" /> to associate with the add operation in the <see cref="T:System.Configuration.ConfigurationElementCollection" /> when overridden in a derived class.</summary>
		/// <returns>The name of the element.</returns>
		/// <exception cref="T:System.ArgumentException">The selected value starts with the reserved prefix "config" or "lock".</exception>
		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x0000D147 File Offset: 0x0000B347
		// (set) Token: 0x060001A2 RID: 418 RVA: 0x0000D14F File Offset: 0x0000B34F
		protected internal string AddElementName
		{
			get
			{
				return this._addElement;
			}
			set
			{
				this._addElement = value;
				if (BaseConfigurationRecord.IsReservedAttributeName(value))
				{
					throw new ArgumentException(SR.GetString("Item_name_reserved", new object[] { "add", value }));
				}
			}
		}

		/// <summary>Gets or sets the name of the <see cref="T:System.Configuration.ConfigurationElement" /> to associate with the remove operation in the <see cref="T:System.Configuration.ConfigurationElementCollection" /> when overridden in a derived class.</summary>
		/// <returns>The name of the element.</returns>
		/// <exception cref="T:System.ArgumentException">The selected value starts with the reserved prefix "config" or "lock".</exception>
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x0000D182 File Offset: 0x0000B382
		// (set) Token: 0x060001A4 RID: 420 RVA: 0x0000D18A File Offset: 0x0000B38A
		protected internal string RemoveElementName
		{
			get
			{
				return this._removeElement;
			}
			set
			{
				if (BaseConfigurationRecord.IsReservedAttributeName(value))
				{
					throw new ArgumentException(SR.GetString("Item_name_reserved", new object[] { "remove", value }));
				}
				this._removeElement = value;
			}
		}

		/// <summary>Gets or sets the name for the <see cref="T:System.Configuration.ConfigurationElement" /> to associate with the clear operation in the <see cref="T:System.Configuration.ConfigurationElementCollection" /> when overridden in a derived class.</summary>
		/// <returns>The name of the element.</returns>
		/// <exception cref="T:System.ArgumentException">The selected value starts with the reserved prefix "config" or "lock".</exception>
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x0000D1BD File Offset: 0x0000B3BD
		// (set) Token: 0x060001A6 RID: 422 RVA: 0x0000D1C5 File Offset: 0x0000B3C5
		protected internal string ClearElementName
		{
			get
			{
				return this._clearElement;
			}
			set
			{
				if (BaseConfigurationRecord.IsReservedAttributeName(value))
				{
					throw new ArgumentException(SR.GetString("Item_name_reserved", new object[] { "clear", value }));
				}
				this._clearElement = value;
			}
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0000D1F8 File Offset: 0x0000B3F8
		internal override void AssociateContext(BaseConfigurationRecord configRecord)
		{
			base.AssociateContext(configRecord);
			foreach (object obj in this._items)
			{
				ConfigurationElementCollection.Entry entry = (ConfigurationElementCollection.Entry)obj;
				if (entry._value != null)
				{
					entry._value.AssociateContext(configRecord);
				}
			}
		}

		/// <summary>Indicates whether this <see cref="T:System.Configuration.ConfigurationElementCollection" /> has been modified since it was last saved or loaded when overridden in a derived class.</summary>
		/// <returns>
		///   <see langword="true" /> if any contained element has been modified; otherwise, <see langword="false" /></returns>
		// Token: 0x060001A8 RID: 424 RVA: 0x0000D268 File Offset: 0x0000B468
		protected internal override bool IsModified()
		{
			if (this.bModified)
			{
				return true;
			}
			if (base.IsModified())
			{
				return true;
			}
			foreach (object obj in this._items)
			{
				ConfigurationElementCollection.Entry entry = (ConfigurationElementCollection.Entry)obj;
				if (entry._entryType != ConfigurationElementCollection.EntryType.Removed)
				{
					ConfigurationElement value = entry._value;
					if (value.IsModified())
					{
						return true;
					}
				}
			}
			return false;
		}

		/// <summary>Resets the value of the <see cref="M:System.Configuration.ConfigurationElementCollection.IsModified" /> property to <see langword="false" /> when overridden in a derived class.</summary>
		// Token: 0x060001A9 RID: 425 RVA: 0x0000D2F0 File Offset: 0x0000B4F0
		protected internal override void ResetModified()
		{
			this.bModified = false;
			base.ResetModified();
			foreach (object obj in this._items)
			{
				ConfigurationElementCollection.Entry entry = (ConfigurationElementCollection.Entry)obj;
				if (entry._entryType != ConfigurationElementCollection.EntryType.Removed)
				{
					ConfigurationElement value = entry._value;
					value.ResetModified();
				}
			}
		}

		/// <summary>Indicates whether the <see cref="T:System.Configuration.ConfigurationElementCollection" /> object is read only.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Configuration.ConfigurationElementCollection" /> object is read only; otherwise, <see langword="false" />.</returns>
		// Token: 0x060001AA RID: 426 RVA: 0x0000D368 File Offset: 0x0000B568
		public override bool IsReadOnly()
		{
			return this.bReadOnly;
		}

		/// <summary>Sets the <see cref="M:System.Configuration.ConfigurationElementCollection.IsReadOnly" /> property for the <see cref="T:System.Configuration.ConfigurationElementCollection" /> object and for all sub-elements.</summary>
		// Token: 0x060001AB RID: 427 RVA: 0x0000D370 File Offset: 0x0000B570
		protected internal override void SetReadOnly()
		{
			this.bReadOnly = true;
			foreach (object obj in this._items)
			{
				ConfigurationElementCollection.Entry entry = (ConfigurationElementCollection.Entry)obj;
				if (entry._entryType != ConfigurationElementCollection.EntryType.Removed)
				{
					ConfigurationElement value = entry._value;
					value.SetReadOnly();
				}
			}
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0000D3E0 File Offset: 0x0000B5E0
		internal virtual IEnumerator GetEnumeratorImpl()
		{
			return new ConfigurationElementCollection.Enumerator(this._items, this);
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0000D3E0 File Offset: 0x0000B5E0
		internal IEnumerator GetElementsEnumerator()
		{
			return new ConfigurationElementCollection.Enumerator(this._items, this);
		}

		/// <summary>Compares the <see cref="T:System.Configuration.ConfigurationElementCollection" /> to the specified object.</summary>
		/// <param name="compareTo">The object to compare.</param>
		/// <returns>
		///   <see langword="true" /> if the object to compare with is equal to the current <see cref="T:System.Configuration.ConfigurationElementCollection" /> instance; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x060001AE RID: 430 RVA: 0x0000D3F0 File Offset: 0x0000B5F0
		public override bool Equals(object compareTo)
		{
			if (!(compareTo.GetType() == base.GetType()))
			{
				return false;
			}
			ConfigurationElementCollection configurationElementCollection = (ConfigurationElementCollection)compareTo;
			if (this.Count != configurationElementCollection.Count)
			{
				return false;
			}
			foreach (object obj in this.Items)
			{
				ConfigurationElementCollection.Entry entry = (ConfigurationElementCollection.Entry)obj;
				bool flag = false;
				foreach (object obj2 in configurationElementCollection.Items)
				{
					ConfigurationElementCollection.Entry entry2 = (ConfigurationElementCollection.Entry)obj2;
					if (object.Equals(entry._value, entry2._value))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return false;
				}
			}
			return true;
		}

		/// <summary>Gets a unique value representing the <see cref="T:System.Configuration.ConfigurationElementCollection" /> instance.</summary>
		/// <returns>A unique value representing the <see cref="T:System.Configuration.ConfigurationElementCollection" /> current instance.</returns>
		// Token: 0x060001AF RID: 431 RVA: 0x0000D4E4 File Offset: 0x0000B6E4
		public override int GetHashCode()
		{
			int num = 0;
			foreach (object obj in this.Items)
			{
				ConfigurationElementCollection.Entry entry = (ConfigurationElementCollection.Entry)obj;
				ConfigurationElement value = entry._value;
				num ^= value.GetHashCode();
			}
			return num;
		}

		/// <summary>Reverses the effect of merging configuration information from different levels of the configuration hierarchy.</summary>
		/// <param name="sourceElement">A <see cref="T:System.Configuration.ConfigurationElement" /> object at the current level containing a merged view of the properties.</param>
		/// <param name="parentElement">The parent <see cref="T:System.Configuration.ConfigurationElement" /> object of the current element, or <see langword="null" /> if this is the top level.</param>
		/// <param name="saveMode">One of the enumeration value that determines which property values to include.</param>
		// Token: 0x060001B0 RID: 432 RVA: 0x0000D54C File Offset: 0x0000B74C
		protected internal override void Unmerge(ConfigurationElement sourceElement, ConfigurationElement parentElement, ConfigurationSaveMode saveMode)
		{
			base.Unmerge(sourceElement, parentElement, saveMode);
			if (sourceElement != null)
			{
				ConfigurationElementCollection configurationElementCollection = parentElement as ConfigurationElementCollection;
				ConfigurationElementCollection configurationElementCollection2 = sourceElement as ConfigurationElementCollection;
				Hashtable hashtable = new Hashtable();
				this._lockedAllExceptAttributesList = sourceElement._lockedAllExceptAttributesList;
				this._lockedAllExceptElementsList = sourceElement._lockedAllExceptElementsList;
				this._fItemLocked = sourceElement._fItemLocked;
				this._lockedAttributesList = sourceElement._lockedAttributesList;
				this._lockedElementsList = sourceElement._lockedElementsList;
				this.AssociateContext(sourceElement._configRecord);
				if (parentElement != null)
				{
					if (parentElement._lockedAttributesList != null)
					{
						this._lockedAttributesList = base.UnMergeLockList(sourceElement._lockedAttributesList, parentElement._lockedAttributesList, saveMode);
					}
					if (parentElement._lockedElementsList != null)
					{
						this._lockedElementsList = base.UnMergeLockList(sourceElement._lockedElementsList, parentElement._lockedElementsList, saveMode);
					}
					if (parentElement._lockedAllExceptAttributesList != null)
					{
						this._lockedAllExceptAttributesList = base.UnMergeLockList(sourceElement._lockedAllExceptAttributesList, parentElement._lockedAllExceptAttributesList, saveMode);
					}
					if (parentElement._lockedAllExceptElementsList != null)
					{
						this._lockedAllExceptElementsList = base.UnMergeLockList(sourceElement._lockedAllExceptElementsList, parentElement._lockedAllExceptElementsList, saveMode);
					}
				}
				if (this.CollectionType == ConfigurationElementCollectionType.AddRemoveClearMap || this.CollectionType == ConfigurationElementCollectionType.AddRemoveClearMapAlternate)
				{
					this.bCollectionCleared = configurationElementCollection2.bCollectionCleared;
					this.EmitClear = (saveMode == ConfigurationSaveMode.Full && this._clearElement.Length != 0) || (saveMode == ConfigurationSaveMode.Modified && this.bCollectionCleared) || configurationElementCollection2.EmitClear;
					if (configurationElementCollection != null && !this.EmitClear)
					{
						foreach (object obj in configurationElementCollection.Items)
						{
							ConfigurationElementCollection.Entry entry = (ConfigurationElementCollection.Entry)obj;
							if (entry._entryType != ConfigurationElementCollection.EntryType.Removed)
							{
								hashtable[entry.GetKey(this)] = ConfigurationElementCollection.InheritedType.inParent;
							}
						}
					}
					foreach (object obj2 in configurationElementCollection2.Items)
					{
						ConfigurationElementCollection.Entry entry2 = (ConfigurationElementCollection.Entry)obj2;
						if (entry2._entryType != ConfigurationElementCollection.EntryType.Removed)
						{
							if (hashtable.Contains(entry2.GetKey(this)))
							{
								ConfigurationElementCollection.Entry entry3 = (ConfigurationElementCollection.Entry)configurationElementCollection.Items[configurationElementCollection.RealIndexOf(entry2._value)];
								ConfigurationElement value = entry2._value;
								if (value.Equals(entry3._value))
								{
									hashtable[entry2.GetKey(this)] = ConfigurationElementCollection.InheritedType.inBothSame;
									if (saveMode == ConfigurationSaveMode.Modified)
									{
										if (value.IsModified())
										{
											hashtable[entry2.GetKey(this)] = ConfigurationElementCollection.InheritedType.inBothDiff;
										}
										else if (value.ElementPresent)
										{
											hashtable[entry2.GetKey(this)] = ConfigurationElementCollection.InheritedType.inBothCopyNoRemove;
										}
									}
								}
								else
								{
									hashtable[entry2.GetKey(this)] = ConfigurationElementCollection.InheritedType.inBothDiff;
									if (this.CollectionType == ConfigurationElementCollectionType.AddRemoveClearMapAlternate && entry2._entryType == ConfigurationElementCollection.EntryType.Added)
									{
										hashtable[entry2.GetKey(this)] = ConfigurationElementCollection.InheritedType.inBothCopyNoRemove;
									}
								}
							}
							else
							{
								hashtable[entry2.GetKey(this)] = ConfigurationElementCollection.InheritedType.inSelf;
							}
						}
					}
					if (configurationElementCollection != null && !this.EmitClear)
					{
						foreach (object obj3 in configurationElementCollection.Items)
						{
							ConfigurationElementCollection.Entry entry4 = (ConfigurationElementCollection.Entry)obj3;
							if (entry4._entryType != ConfigurationElementCollection.EntryType.Removed)
							{
								ConfigurationElementCollection.InheritedType inheritedType = (ConfigurationElementCollection.InheritedType)hashtable[entry4.GetKey(this)];
								if (inheritedType == ConfigurationElementCollection.InheritedType.inParent || inheritedType == ConfigurationElementCollection.InheritedType.inBothDiff)
								{
									ConfigurationElement configurationElement = this.CallCreateNewElement(entry4.GetKey(this).ToString());
									configurationElement.Reset(entry4._value);
									this.BaseAdd(configurationElement, this.ThrowOnDuplicate, true);
									this.BaseRemove(entry4.GetKey(this), false);
								}
							}
						}
					}
					using (IEnumerator enumerator4 = configurationElementCollection2.Items.GetEnumerator())
					{
						while (enumerator4.MoveNext())
						{
							object obj4 = enumerator4.Current;
							ConfigurationElementCollection.Entry entry5 = (ConfigurationElementCollection.Entry)obj4;
							if (entry5._entryType != ConfigurationElementCollection.EntryType.Removed)
							{
								ConfigurationElementCollection.InheritedType inheritedType2 = (ConfigurationElementCollection.InheritedType)hashtable[entry5.GetKey(this)];
								if (inheritedType2 == ConfigurationElementCollection.InheritedType.inSelf || inheritedType2 == ConfigurationElementCollection.InheritedType.inBothDiff || inheritedType2 == ConfigurationElementCollection.InheritedType.inBothCopyNoRemove)
								{
									ConfigurationElement configurationElement2 = this.CallCreateNewElement(entry5.GetKey(this).ToString());
									configurationElement2.Unmerge(entry5._value, null, saveMode);
									if (inheritedType2 == ConfigurationElementCollection.InheritedType.inSelf)
									{
										configurationElement2.RemoveAllInheritedLocks();
									}
									this.BaseAdd(configurationElement2, this.ThrowOnDuplicate, true);
								}
							}
						}
						return;
					}
				}
				if (this.CollectionType == ConfigurationElementCollectionType.BasicMap || this.CollectionType == ConfigurationElementCollectionType.BasicMapAlternate)
				{
					foreach (object obj5 in configurationElementCollection2.Items)
					{
						ConfigurationElementCollection.Entry entry6 = (ConfigurationElementCollection.Entry)obj5;
						bool flag = false;
						ConfigurationElementCollection.Entry entry7 = null;
						if (entry6._entryType == ConfigurationElementCollection.EntryType.Added || entry6._entryType == ConfigurationElementCollection.EntryType.Replaced)
						{
							bool flag2 = false;
							if (configurationElementCollection != null)
							{
								foreach (object obj6 in configurationElementCollection.Items)
								{
									ConfigurationElementCollection.Entry entry8 = (ConfigurationElementCollection.Entry)obj6;
									if (object.Equals(entry6.GetKey(this), entry8.GetKey(this)) && !this.IsElementName(entry6.GetKey(this).ToString()))
									{
										flag = true;
										entry7 = entry8;
									}
									if (object.Equals(entry6._value, entry8._value))
									{
										flag = true;
										flag2 = true;
										entry7 = entry8;
										break;
									}
								}
							}
							ConfigurationElement configurationElement3 = this.CallCreateNewElement(entry6.GetKey(this).ToString());
							if (!flag)
							{
								configurationElement3.Unmerge(entry6._value, null, saveMode);
								this.BaseAdd(-1, configurationElement3, true);
							}
							else
							{
								ConfigurationElement value2 = entry6._value;
								if (!flag2 || (saveMode == ConfigurationSaveMode.Modified && value2.IsModified()) || saveMode == ConfigurationSaveMode.Full)
								{
									configurationElement3.Unmerge(entry6._value, entry7._value, saveMode);
									this.BaseAdd(-1, configurationElement3, true);
								}
							}
						}
					}
				}
			}
		}

		/// <summary>Resets the <see cref="T:System.Configuration.ConfigurationElementCollection" /> to its unmodified state when overridden in a derived class.</summary>
		/// <param name="parentElement">The <see cref="T:System.Configuration.ConfigurationElement" /> representing the collection parent element, if any; otherwise, <see langword="null" />.</param>
		// Token: 0x060001B1 RID: 433 RVA: 0x0000DBC0 File Offset: 0x0000BDC0
		protected internal override void Reset(ConfigurationElement parentElement)
		{
			ConfigurationElementCollection configurationElementCollection = parentElement as ConfigurationElementCollection;
			base.ResetLockLists(parentElement);
			if (configurationElementCollection != null)
			{
				foreach (object obj in configurationElementCollection.Items)
				{
					ConfigurationElementCollection.Entry entry = (ConfigurationElementCollection.Entry)obj;
					ConfigurationElement configurationElement = this.CallCreateNewElement(entry.GetKey(this).ToString());
					configurationElement.Reset(entry._value);
					if ((this.CollectionType == ConfigurationElementCollectionType.AddRemoveClearMap || this.CollectionType == ConfigurationElementCollectionType.AddRemoveClearMapAlternate) && (entry._entryType == ConfigurationElementCollection.EntryType.Added || entry._entryType == ConfigurationElementCollection.EntryType.Replaced))
					{
						this.BaseAdd(configurationElement, true, true);
					}
					else if (this.CollectionType == ConfigurationElementCollectionType.BasicMap || this.CollectionType == ConfigurationElementCollectionType.BasicMapAlternate)
					{
						this.BaseAdd(-1, configurationElement, true);
					}
				}
				this._inheritedCount = this.Count;
			}
		}

		/// <summary>Gets the number of elements in the collection.</summary>
		/// <returns>The number of elements in the collection.</returns>
		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x0000DCA0 File Offset: 0x0000BEA0
		public int Count
		{
			get
			{
				return this._items.Count - this._removedItemCount;
			}
		}

		/// <summary>Gets or sets a value that specifies whether the collection has been cleared.</summary>
		/// <returns>
		///   <see langword="true" /> if the collection has been cleared; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The configuration is read-only.</exception>
		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x0000DCB4 File Offset: 0x0000BEB4
		// (set) Token: 0x060001B4 RID: 436 RVA: 0x0000DCBC File Offset: 0x0000BEBC
		public bool EmitClear
		{
			get
			{
				return this.bEmitClearTag;
			}
			set
			{
				if (this.IsReadOnly())
				{
					throw new ConfigurationErrorsException(SR.GetString("Config_base_read_only"));
				}
				if (value)
				{
					base.CheckLockedElement(this._clearElement, null);
					base.CheckLockedElement(this._removeElement, null);
				}
				this.bModified = true;
				this.bEmitClearTag = value;
			}
		}

		/// <summary>Gets a value indicating whether access to the collection is synchronized.</summary>
		/// <returns>
		///   <see langword="true" /> if access to the <see cref="T:System.Configuration.ConfigurationElementCollection" /> is synchronized; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x0000871D File Offset: 0x0000691D
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets an object used to synchronize access to the <see cref="T:System.Configuration.ConfigurationElementCollection" />.</summary>
		/// <returns>An object used to synchronize access to the <see cref="T:System.Configuration.ConfigurationElementCollection" />.</returns>
		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x0000888E File Offset: 0x00006A8E
		public object SyncRoot
		{
			get
			{
				return null;
			}
		}

		/// <summary>Copies the contents of the <see cref="T:System.Configuration.ConfigurationElementCollection" /> to an array.</summary>
		/// <param name="array">Array to which to copy the contents of the <see cref="T:System.Configuration.ConfigurationElementCollection" />.</param>
		/// <param name="index">Index location at which to begin copying.</param>
		// Token: 0x060001B7 RID: 439 RVA: 0x0000DD0C File Offset: 0x0000BF0C
		public void CopyTo(ConfigurationElement[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		/// <summary>Copies the <see cref="T:System.Configuration.ConfigurationElementCollection" /> to an array.</summary>
		/// <param name="arr">Array to which to copy this <see cref="T:System.Configuration.ConfigurationElementCollection" />.</param>
		/// <param name="index">Index location at which to begin copying.</param>
		// Token: 0x060001B8 RID: 440 RVA: 0x0000DD18 File Offset: 0x0000BF18
		void ICollection.CopyTo(Array arr, int index)
		{
			foreach (object obj in this._items)
			{
				ConfigurationElementCollection.Entry entry = (ConfigurationElementCollection.Entry)obj;
				if (entry._entryType != ConfigurationElementCollection.EntryType.Removed)
				{
					arr.SetValue(entry._value, index++);
				}
			}
		}

		/// <summary>Gets an <see cref="T:System.Collections.IEnumerator" /> which is used to iterate through the <see cref="T:System.Configuration.ConfigurationElementCollection" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> which is used to iterate through the <see cref="T:System.Configuration.ConfigurationElementCollection" />.</returns>
		// Token: 0x060001B9 RID: 441 RVA: 0x0000DD88 File Offset: 0x0000BF88
		public IEnumerator GetEnumerator()
		{
			return this.GetEnumeratorImpl();
		}

		/// <summary>Adds a configuration element to the <see cref="T:System.Configuration.ConfigurationElementCollection" />.</summary>
		/// <param name="element">The <see cref="T:System.Configuration.ConfigurationElement" /> to add.</param>
		// Token: 0x060001BA RID: 442 RVA: 0x0000DD90 File Offset: 0x0000BF90
		protected virtual void BaseAdd(ConfigurationElement element)
		{
			this.BaseAdd(element, this.ThrowOnDuplicate);
		}

		/// <summary>Adds a configuration element to the configuration element collection.</summary>
		/// <param name="element">The <see cref="T:System.Configuration.ConfigurationElement" /> to add.</param>
		/// <param name="throwIfExists">
		///   <see langword="true" /> to throw an exception if the <see cref="T:System.Configuration.ConfigurationElement" /> specified is already contained in the <see cref="T:System.Configuration.ConfigurationElementCollection" />; otherwise, <see langword="false" />.</param>
		/// <exception cref="T:System.Exception">The <see cref="T:System.Configuration.ConfigurationElement" /> to add already exists in the <see cref="T:System.Configuration.ConfigurationElementCollection" /> and the <paramref name="throwIfExists" /> parameter is <see langword="true" />.</exception>
		// Token: 0x060001BB RID: 443 RVA: 0x0000DD9F File Offset: 0x0000BF9F
		protected internal void BaseAdd(ConfigurationElement element, bool throwIfExists)
		{
			this.BaseAdd(element, throwIfExists, false);
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0000DDAC File Offset: 0x0000BFAC
		private void BaseAdd(ConfigurationElement element, bool throwIfExists, bool ignoreLocks)
		{
			bool flag = false;
			bool flag2 = this.internalAddToEnd;
			if (this.IsReadOnly())
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_base_read_only"));
			}
			if (base.LockItem && !ignoreLocks)
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_base_element_locked", new object[] { this._addElement }));
			}
			object elementKeyInternal = this.GetElementKeyInternal(element);
			int num = -1;
			int i = 0;
			while (i < this._items.Count)
			{
				ConfigurationElementCollection.Entry entry = (ConfigurationElementCollection.Entry)this._items[i];
				if (this.CompareKeys(elementKeyInternal, entry.GetKey(this)))
				{
					if (entry._value != null && entry._value.LockItem && !ignoreLocks)
					{
						throw new ConfigurationErrorsException(SR.GetString("Config_base_collection_item_locked"));
					}
					if (entry._entryType != ConfigurationElementCollection.EntryType.Removed && throwIfExists)
					{
						if (!element.Equals(entry._value))
						{
							throw new ConfigurationErrorsException(SR.GetString("Config_base_collection_entry_already_exists", new object[] { elementKeyInternal }), element.PropertyFileName(""), element.PropertyLineNumber(""));
						}
						entry._value = element;
						return;
					}
					else
					{
						if (entry._entryType != ConfigurationElementCollection.EntryType.Added)
						{
							if ((this.CollectionType == ConfigurationElementCollectionType.AddRemoveClearMap || this.CollectionType == ConfigurationElementCollectionType.AddRemoveClearMapAlternate) && entry._entryType == ConfigurationElementCollection.EntryType.Removed && this._removedItemCount > 0)
							{
								this._removedItemCount--;
							}
							entry._entryType = ConfigurationElementCollection.EntryType.Replaced;
							flag = true;
						}
						if (!flag2 && this.CollectionType != ConfigurationElementCollectionType.AddRemoveClearMapAlternate)
						{
							if (!ignoreLocks)
							{
								element.HandleLockedAttributes(entry._value);
								element.MergeLocks(entry._value);
							}
							entry._value = element;
							this.bModified = true;
							return;
						}
						num = i;
						if (entry._entryType == ConfigurationElementCollection.EntryType.Added)
						{
							flag2 = true;
							break;
						}
						break;
					}
				}
				else
				{
					i++;
				}
			}
			if (num >= 0)
			{
				this._items.RemoveAt(num);
				if (this.CollectionType == ConfigurationElementCollectionType.AddRemoveClearMapAlternate && num > this.Count + this._removedItemCount - this._inheritedCount)
				{
					this._inheritedCount--;
				}
			}
			this.BaseAddInternal(flag2 ? (-1) : num, element, flag, ignoreLocks);
			this.bModified = true;
		}

		/// <summary>Indicates the index of the specified <see cref="T:System.Configuration.ConfigurationElement" />.</summary>
		/// <param name="element">The <see cref="T:System.Configuration.ConfigurationElement" /> for the specified index location.</param>
		/// <returns>The index of the specified <see cref="T:System.Configuration.ConfigurationElement" />; otherwise, -1.</returns>
		// Token: 0x060001BD RID: 445 RVA: 0x0000DFC0 File Offset: 0x0000C1C0
		protected int BaseIndexOf(ConfigurationElement element)
		{
			int num = 0;
			object elementKeyInternal = this.GetElementKeyInternal(element);
			foreach (object obj in this._items)
			{
				ConfigurationElementCollection.Entry entry = (ConfigurationElementCollection.Entry)obj;
				if (entry._entryType != ConfigurationElementCollection.EntryType.Removed)
				{
					if (this.CompareKeys(elementKeyInternal, entry.GetKey(this)))
					{
						return num;
					}
					num++;
				}
			}
			return -1;
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0000E048 File Offset: 0x0000C248
		internal int RealIndexOf(ConfigurationElement element)
		{
			int num = 0;
			object elementKeyInternal = this.GetElementKeyInternal(element);
			foreach (object obj in this._items)
			{
				ConfigurationElementCollection.Entry entry = (ConfigurationElementCollection.Entry)obj;
				if (this.CompareKeys(elementKeyInternal, entry.GetKey(this)))
				{
					return num;
				}
				num++;
			}
			return -1;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0000E0C4 File Offset: 0x0000C2C4
		private void BaseAddInternal(int index, ConfigurationElement element, bool flagAsReplaced, bool ignoreLocks)
		{
			element.AssociateContext(this._configRecord);
			if (element != null)
			{
				element.CallInit();
			}
			if (this.IsReadOnly())
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_base_read_only"));
			}
			if (!ignoreLocks)
			{
				if (this.CollectionType == ConfigurationElementCollectionType.BasicMap || this.CollectionType == ConfigurationElementCollectionType.BasicMapAlternate)
				{
					if (BaseConfigurationRecord.IsReservedAttributeName(this.ElementName))
					{
						throw new ArgumentException(SR.GetString("Basicmap_item_name_reserved", new object[] { this.ElementName }));
					}
					base.CheckLockedElement(this.ElementName, null);
				}
				if (this.CollectionType == ConfigurationElementCollectionType.AddRemoveClearMap || this.CollectionType == ConfigurationElementCollectionType.AddRemoveClearMapAlternate)
				{
					base.CheckLockedElement(this._addElement, null);
				}
			}
			if (this.CollectionType == ConfigurationElementCollectionType.BasicMapAlternate || this.CollectionType == ConfigurationElementCollectionType.AddRemoveClearMapAlternate)
			{
				if (index == -1)
				{
					index = this.Count + this._removedItemCount - this._inheritedCount;
				}
				else if (index > this.Count + this._removedItemCount - this._inheritedCount && !flagAsReplaced)
				{
					throw new ConfigurationErrorsException(SR.GetString("Config_base_cannot_add_items_below_inherited_items"));
				}
			}
			if (this.CollectionType == ConfigurationElementCollectionType.BasicMap && index >= 0 && index < this._inheritedCount)
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_base_cannot_add_items_above_inherited_items"));
			}
			ConfigurationElementCollection.EntryType entryType = ((!flagAsReplaced) ? ConfigurationElementCollection.EntryType.Added : ConfigurationElementCollection.EntryType.Replaced);
			object elementKeyInternal = this.GetElementKeyInternal(element);
			if (index >= 0)
			{
				if (index > this._items.Count)
				{
					throw new ConfigurationErrorsException(SR.GetString("IndexOutOfRange", new object[] { index }));
				}
				this._items.Insert(index, new ConfigurationElementCollection.Entry(entryType, elementKeyInternal, element));
			}
			else
			{
				this._items.Add(new ConfigurationElementCollection.Entry(entryType, elementKeyInternal, element));
			}
			this.bModified = true;
		}

		/// <summary>Adds a configuration element to the configuration element collection.</summary>
		/// <param name="index">The index location at which to add the specified <see cref="T:System.Configuration.ConfigurationElement" />.</param>
		/// <param name="element">The <see cref="T:System.Configuration.ConfigurationElement" /> to add.</param>
		// Token: 0x060001C0 RID: 448 RVA: 0x0000E25A File Offset: 0x0000C45A
		protected virtual void BaseAdd(int index, ConfigurationElement element)
		{
			this.BaseAdd(index, element, false);
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0000E268 File Offset: 0x0000C468
		private void BaseAdd(int index, ConfigurationElement element, bool ignoreLocks)
		{
			if (this.IsReadOnly())
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_base_read_only"));
			}
			if (index < -1)
			{
				throw new ConfigurationErrorsException(SR.GetString("IndexOutOfRange", new object[] { index }));
			}
			if (index != -1 && (this.CollectionType == ConfigurationElementCollectionType.AddRemoveClearMap || this.CollectionType == ConfigurationElementCollectionType.AddRemoveClearMapAlternate))
			{
				int num = 0;
				if (index > 0)
				{
					foreach (object obj in this._items)
					{
						ConfigurationElementCollection.Entry entry = (ConfigurationElementCollection.Entry)obj;
						if (entry._entryType != ConfigurationElementCollection.EntryType.Removed)
						{
							index--;
						}
						if (index == 0)
						{
							break;
						}
						num++;
					}
					num = (index = num + 1);
				}
				object elementKeyInternal = this.GetElementKeyInternal(element);
				foreach (object obj2 in this._items)
				{
					ConfigurationElementCollection.Entry entry2 = (ConfigurationElementCollection.Entry)obj2;
					if (this.CompareKeys(elementKeyInternal, entry2.GetKey(this)) && entry2._entryType != ConfigurationElementCollection.EntryType.Removed)
					{
						if (!element.Equals(entry2._value))
						{
							throw new ConfigurationErrorsException(SR.GetString("Config_base_collection_entry_already_exists", new object[] { elementKeyInternal }), element.PropertyFileName(""), element.PropertyLineNumber(""));
						}
						return;
					}
				}
			}
			this.BaseAddInternal(index, element, false, ignoreLocks);
		}

		/// <summary>Removes a <see cref="T:System.Configuration.ConfigurationElement" /> from the collection.</summary>
		/// <param name="key">The key of the <see cref="T:System.Configuration.ConfigurationElement" /> to remove.</param>
		/// <exception cref="T:System.Exception">No <see cref="T:System.Configuration.ConfigurationElement" /> with the specified key exists in the collection, the element has already been removed, or the element cannot be removed because the value of its <see cref="P:System.Configuration.ConfigurationProperty.Type" /> is not <see cref="F:System.Configuration.ConfigurationElementCollectionType.AddRemoveClearMap" />.</exception>
		// Token: 0x060001C2 RID: 450 RVA: 0x0000E3F0 File Offset: 0x0000C5F0
		protected internal void BaseRemove(object key)
		{
			this.BaseRemove(key, false);
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0000E3FC File Offset: 0x0000C5FC
		private void BaseRemove(object key, bool throwIfMissing)
		{
			if (this.IsReadOnly())
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_base_read_only"));
			}
			int num = 0;
			bool flag = false;
			foreach (object obj in this._items)
			{
				ConfigurationElementCollection.Entry entry = (ConfigurationElementCollection.Entry)obj;
				if (this.CompareKeys(key, entry.GetKey(this)))
				{
					flag = true;
					if (entry._value == null)
					{
						if (throwIfMissing)
						{
							throw new ConfigurationErrorsException(SR.GetString("Config_base_collection_entry_not_found", new object[] { key }));
						}
						return;
					}
					else
					{
						if (entry._value.LockItem)
						{
							throw new ConfigurationErrorsException(SR.GetString("Config_base_attribute_locked", new object[] { key }));
						}
						if (!entry._value.ElementPresent)
						{
							base.CheckLockedElement(this._removeElement, null);
						}
						ConfigurationElementCollection.EntryType entryType = entry._entryType;
						if (entryType != ConfigurationElementCollection.EntryType.Removed)
						{
							if (entryType == ConfigurationElementCollection.EntryType.Added)
							{
								if (this.CollectionType != ConfigurationElementCollectionType.AddRemoveClearMap && this.CollectionType != ConfigurationElementCollectionType.AddRemoveClearMapAlternate)
								{
									if (this.CollectionType == ConfigurationElementCollectionType.BasicMapAlternate && num >= this.Count - this._inheritedCount)
									{
										throw new ConfigurationErrorsException(SR.GetString("Config_base_cannot_remove_inherited_items"));
									}
									if (this.CollectionType == ConfigurationElementCollectionType.BasicMap && num < this._inheritedCount)
									{
										throw new ConfigurationErrorsException(SR.GetString("Config_base_cannot_remove_inherited_items"));
									}
									this._items.RemoveAt(num);
								}
								else
								{
									entry._entryType = ConfigurationElementCollection.EntryType.Removed;
									this._removedItemCount++;
								}
							}
							else
							{
								if (this.CollectionType != ConfigurationElementCollectionType.AddRemoveClearMap && this.CollectionType != ConfigurationElementCollectionType.AddRemoveClearMapAlternate)
								{
									throw new ConfigurationErrorsException(SR.GetString("Config_base_collection_elements_may_not_be_removed"));
								}
								entry._entryType = ConfigurationElementCollection.EntryType.Removed;
								this._removedItemCount++;
							}
						}
						else if (throwIfMissing)
						{
							throw new ConfigurationErrorsException(SR.GetString("Config_base_collection_entry_already_removed"));
						}
						this.bModified = true;
						return;
					}
				}
				else
				{
					num++;
				}
			}
			if (!flag)
			{
				if (throwIfMissing)
				{
					throw new ConfigurationErrorsException(SR.GetString("Config_base_collection_entry_not_found", new object[] { key }));
				}
				if (this.CollectionType == ConfigurationElementCollectionType.AddRemoveClearMap || this.CollectionType == ConfigurationElementCollectionType.AddRemoveClearMapAlternate)
				{
					if (this.CollectionType == ConfigurationElementCollectionType.AddRemoveClearMapAlternate)
					{
						this._items.Insert(this.Count + this._removedItemCount - this._inheritedCount, new ConfigurationElementCollection.Entry(ConfigurationElementCollection.EntryType.Removed, key, null));
					}
					else
					{
						this._items.Add(new ConfigurationElementCollection.Entry(ConfigurationElementCollection.EntryType.Removed, key, null));
					}
					this._removedItemCount++;
				}
			}
		}

		/// <summary>Returns the configuration element with the specified key.</summary>
		/// <param name="key">The key of the element to return.</param>
		/// <returns>The <see cref="T:System.Configuration.ConfigurationElement" /> with the specified key; otherwise, <see langword="null" />.</returns>
		// Token: 0x060001C4 RID: 452 RVA: 0x0000E67C File Offset: 0x0000C87C
		protected internal ConfigurationElement BaseGet(object key)
		{
			foreach (object obj in this._items)
			{
				ConfigurationElementCollection.Entry entry = (ConfigurationElementCollection.Entry)obj;
				if (entry._entryType != ConfigurationElementCollection.EntryType.Removed && this.CompareKeys(key, entry.GetKey(this)))
				{
					return entry._value;
				}
			}
			return null;
		}

		/// <summary>Indicates whether the <see cref="T:System.Configuration.ConfigurationElement" /> with the specified key has been removed from the <see cref="T:System.Configuration.ConfigurationElementCollection" />.</summary>
		/// <param name="key">The key of the element to check.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Configuration.ConfigurationElement" /> with the specified key has been removed; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x060001C5 RID: 453 RVA: 0x0000E6F4 File Offset: 0x0000C8F4
		protected internal bool BaseIsRemoved(object key)
		{
			foreach (object obj in this._items)
			{
				ConfigurationElementCollection.Entry entry = (ConfigurationElementCollection.Entry)obj;
				if (this.CompareKeys(key, entry.GetKey(this)))
				{
					if (entry._entryType == ConfigurationElementCollection.EntryType.Removed)
					{
						return true;
					}
					return false;
				}
			}
			return false;
		}

		/// <summary>Gets the configuration element at the specified index location.</summary>
		/// <param name="index">The index location of the <see cref="T:System.Configuration.ConfigurationElement" /> to return.</param>
		/// <returns>The <see cref="T:System.Configuration.ConfigurationElement" /> at the specified index.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">
		///   <paramref name="index" /> is less than <see langword="0" />.  
		/// -or-
		///  There is no <see cref="T:System.Configuration.ConfigurationElement" /> at the specified <paramref name="index" />.</exception>
		// Token: 0x060001C6 RID: 454 RVA: 0x0000E76C File Offset: 0x0000C96C
		protected internal ConfigurationElement BaseGet(int index)
		{
			if (index < 0)
			{
				throw new ConfigurationErrorsException(SR.GetString("IndexOutOfRange", new object[] { index }));
			}
			int num = 0;
			ConfigurationElementCollection.Entry entry = null;
			foreach (object obj in this._items)
			{
				ConfigurationElementCollection.Entry entry2 = (ConfigurationElementCollection.Entry)obj;
				if (num == index && entry2._entryType != ConfigurationElementCollection.EntryType.Removed)
				{
					entry = entry2;
					break;
				}
				if (entry2._entryType != ConfigurationElementCollection.EntryType.Removed)
				{
					num++;
				}
			}
			if (entry != null)
			{
				return entry._value;
			}
			throw new ConfigurationErrorsException(SR.GetString("IndexOutOfRange", new object[] { index }));
		}

		/// <summary>Returns an array of the keys for all of the configuration elements contained in the <see cref="T:System.Configuration.ConfigurationElementCollection" />.</summary>
		/// <returns>An array that contains the keys for all of the <see cref="T:System.Configuration.ConfigurationElement" /> objects contained in the <see cref="T:System.Configuration.ConfigurationElementCollection" />.</returns>
		// Token: 0x060001C7 RID: 455 RVA: 0x0000E830 File Offset: 0x0000CA30
		protected internal object[] BaseGetAllKeys()
		{
			object[] array = new object[this.Count];
			int num = 0;
			foreach (object obj in this._items)
			{
				ConfigurationElementCollection.Entry entry = (ConfigurationElementCollection.Entry)obj;
				if (entry._entryType != ConfigurationElementCollection.EntryType.Removed)
				{
					array[num] = entry.GetKey(this);
					num++;
				}
			}
			return array;
		}

		/// <summary>Gets the key for the <see cref="T:System.Configuration.ConfigurationElement" /> at the specified index location.</summary>
		/// <param name="index">The index location for the <see cref="T:System.Configuration.ConfigurationElement" />.</param>
		/// <returns>The key for the specified <see cref="T:System.Configuration.ConfigurationElement" />.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">
		///   <paramref name="index" /> is less than <see langword="0" />.  
		/// -or-
		///  There is no <see cref="T:System.Configuration.ConfigurationElement" /> at the specified <paramref name="index" />.</exception>
		// Token: 0x060001C8 RID: 456 RVA: 0x0000E8AC File Offset: 0x0000CAAC
		protected internal object BaseGetKey(int index)
		{
			int num = 0;
			ConfigurationElementCollection.Entry entry = null;
			if (index < 0)
			{
				throw new ConfigurationErrorsException(SR.GetString("IndexOutOfRange", new object[] { index }));
			}
			foreach (object obj in this._items)
			{
				ConfigurationElementCollection.Entry entry2 = (ConfigurationElementCollection.Entry)obj;
				if (num == index && entry2._entryType != ConfigurationElementCollection.EntryType.Removed)
				{
					entry = entry2;
					break;
				}
				if (entry2._entryType != ConfigurationElementCollection.EntryType.Removed)
				{
					num++;
				}
			}
			if (entry != null)
			{
				return entry.GetKey(this);
			}
			throw new ConfigurationErrorsException(SR.GetString("IndexOutOfRange", new object[] { index }));
		}

		/// <summary>Removes all configuration element objects from the collection.</summary>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The configuration is read-only.  
		/// -or-
		///  A collection item has been locked in a higher-level configuration.</exception>
		// Token: 0x060001C9 RID: 457 RVA: 0x0000E974 File Offset: 0x0000CB74
		protected internal void BaseClear()
		{
			if (this.IsReadOnly())
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_base_read_only"));
			}
			base.CheckLockedElement(this._clearElement, null);
			base.CheckLockedElement(this._removeElement, null);
			this.bModified = true;
			this.bCollectionCleared = true;
			if ((this.CollectionType == ConfigurationElementCollectionType.BasicMap || this.CollectionType == ConfigurationElementCollectionType.BasicMapAlternate) && this._inheritedCount > 0)
			{
				int num = 0;
				if (this.CollectionType == ConfigurationElementCollectionType.BasicMapAlternate)
				{
					num = 0;
				}
				if (this.CollectionType == ConfigurationElementCollectionType.BasicMap)
				{
					num = this._inheritedCount;
				}
				while (this.Count - this._inheritedCount > 0)
				{
					this._items.RemoveAt(num);
				}
				return;
			}
			int num2 = 0;
			int num3 = 0;
			int count = this.Count;
			for (int i = 0; i < this._items.Count; i++)
			{
				ConfigurationElementCollection.Entry entry = (ConfigurationElementCollection.Entry)this._items[i];
				if (entry._value != null && entry._value.LockItem)
				{
					throw new ConfigurationErrorsException(SR.GetString("Config_base_collection_item_locked_cannot_clear"));
				}
			}
			for (int j = this._items.Count - 1; j >= 0; j--)
			{
				ConfigurationElementCollection.Entry entry2 = (ConfigurationElementCollection.Entry)this._items[j];
				if ((this.CollectionType == ConfigurationElementCollectionType.AddRemoveClearMap && j < this._inheritedCount) || (this.CollectionType == ConfigurationElementCollectionType.AddRemoveClearMapAlternate && j >= count - this._inheritedCount))
				{
					num2++;
				}
				if (entry2._entryType == ConfigurationElementCollection.EntryType.Removed)
				{
					num3++;
				}
				this._items.RemoveAt(j);
			}
			this._inheritedCount -= num2;
			this._removedItemCount -= num3;
		}

		/// <summary>Removes the <see cref="T:System.Configuration.ConfigurationElement" /> at the specified index location.</summary>
		/// <param name="index">The index location of the <see cref="T:System.Configuration.ConfigurationElement" /> to remove.</param>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The configuration is read-only.  
		/// -or-
		///  <paramref name="index" /> is less than <see langword="0" /> or greater than the number of <see cref="T:System.Configuration.ConfigurationElement" /> objects in the collection.  
		/// -or-
		///  The <see cref="T:System.Configuration.ConfigurationElement" /> object has already been removed.  
		/// -or-
		///  The value of the <see cref="T:System.Configuration.ConfigurationElement" /> object has been locked at a higher level.  
		/// -or-
		///  The <see cref="T:System.Configuration.ConfigurationElement" /> object was inherited.  
		/// -or-
		///  The value of the <see cref="T:System.Configuration.ConfigurationElement" /> object's <see cref="P:System.Configuration.ConfigurationProperty.Type" /> is not <see cref="F:System.Configuration.ConfigurationElementCollectionType.AddRemoveClearMap" /> or <see cref="F:System.Configuration.ConfigurationElementCollectionType.AddRemoveClearMapAlternate" />.</exception>
		// Token: 0x060001CA RID: 458 RVA: 0x0000EB0C File Offset: 0x0000CD0C
		protected internal void BaseRemoveAt(int index)
		{
			if (this.IsReadOnly())
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_base_read_only"));
			}
			int num = 0;
			ConfigurationElementCollection.Entry entry = null;
			foreach (object obj in this._items)
			{
				ConfigurationElementCollection.Entry entry2 = (ConfigurationElementCollection.Entry)obj;
				if (num == index && entry2._entryType != ConfigurationElementCollection.EntryType.Removed)
				{
					entry = entry2;
					break;
				}
				if (entry2._entryType != ConfigurationElementCollection.EntryType.Removed)
				{
					num++;
				}
			}
			if (entry == null)
			{
				throw new ConfigurationErrorsException(SR.GetString("IndexOutOfRange", new object[] { index }));
			}
			if (entry._value.LockItem)
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_base_attribute_locked", new object[] { entry.GetKey(this) }));
			}
			if (!entry._value.ElementPresent)
			{
				base.CheckLockedElement(this._removeElement, null);
			}
			ConfigurationElementCollection.EntryType entryType = entry._entryType;
			if (entryType != ConfigurationElementCollection.EntryType.Removed)
			{
				if (entryType == ConfigurationElementCollection.EntryType.Added)
				{
					if (this.CollectionType != ConfigurationElementCollectionType.AddRemoveClearMap && this.CollectionType != ConfigurationElementCollectionType.AddRemoveClearMapAlternate)
					{
						if (this.CollectionType == ConfigurationElementCollectionType.BasicMapAlternate && index >= this.Count - this._inheritedCount)
						{
							throw new ConfigurationErrorsException(SR.GetString("Config_base_cannot_remove_inherited_items"));
						}
						if (this.CollectionType == ConfigurationElementCollectionType.BasicMap && index < this._inheritedCount)
						{
							throw new ConfigurationErrorsException(SR.GetString("Config_base_cannot_remove_inherited_items"));
						}
						this._items.RemoveAt(index);
					}
					else
					{
						if (!entry._value.ElementPresent)
						{
							base.CheckLockedElement(this._removeElement, null);
						}
						entry._entryType = ConfigurationElementCollection.EntryType.Removed;
						this._removedItemCount++;
					}
				}
				else
				{
					if (this.CollectionType != ConfigurationElementCollectionType.AddRemoveClearMap && this.CollectionType != ConfigurationElementCollectionType.AddRemoveClearMapAlternate)
					{
						throw new ConfigurationErrorsException(SR.GetString("Config_base_collection_elements_may_not_be_removed"));
					}
					entry._entryType = ConfigurationElementCollection.EntryType.Removed;
					this._removedItemCount++;
				}
				this.bModified = true;
				return;
			}
			throw new ConfigurationErrorsException(SR.GetString("Config_base_collection_entry_already_removed"));
		}

		/// <summary>Writes the configuration data to an XML element in the configuration file when overridden in a derived class.</summary>
		/// <param name="writer">Output stream that writes XML to the configuration file.</param>
		/// <param name="serializeCollectionKey">
		///   <see langword="true" /> to serialize the collection key; otherwise, <see langword="false" />.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Configuration.ConfigurationElementCollection" /> was written to the configuration file successfully.</returns>
		/// <exception cref="T:System.ArgumentException">One of the elements in the collection was added or replaced and starts with the reserved prefix "config" or "lock".</exception>
		// Token: 0x060001CB RID: 459 RVA: 0x0000ED08 File Offset: 0x0000CF08
		protected internal override bool SerializeElement(XmlWriter writer, bool serializeCollectionKey)
		{
			ConfigurationElementCollectionType collectionType = this.CollectionType;
			bool flag = false;
			flag |= base.SerializeElement(writer, serializeCollectionKey);
			if ((collectionType == ConfigurationElementCollectionType.AddRemoveClearMap || collectionType == ConfigurationElementCollectionType.AddRemoveClearMapAlternate) && this.bEmitClearTag && this._clearElement.Length != 0)
			{
				if (writer != null)
				{
					writer.WriteStartElement(this._clearElement);
					writer.WriteEndElement();
				}
				flag = true;
			}
			foreach (object obj in this._items)
			{
				ConfigurationElementCollection.Entry entry = (ConfigurationElementCollection.Entry)obj;
				if (collectionType == ConfigurationElementCollectionType.BasicMap || collectionType == ConfigurationElementCollectionType.BasicMapAlternate)
				{
					if (entry._entryType == ConfigurationElementCollection.EntryType.Added || entry._entryType == ConfigurationElementCollection.EntryType.Replaced)
					{
						if (this.ElementName != null && this.ElementName.Length != 0)
						{
							if (BaseConfigurationRecord.IsReservedAttributeName(this.ElementName))
							{
								throw new ArgumentException(SR.GetString("Basicmap_item_name_reserved", new object[] { this.ElementName }));
							}
							flag |= entry._value.SerializeToXmlElement(writer, this.ElementName);
						}
						else
						{
							flag |= entry._value.SerializeElement(writer, false);
						}
					}
				}
				else if (collectionType == ConfigurationElementCollectionType.AddRemoveClearMap || collectionType == ConfigurationElementCollectionType.AddRemoveClearMapAlternate)
				{
					if ((entry._entryType == ConfigurationElementCollection.EntryType.Removed || entry._entryType == ConfigurationElementCollection.EntryType.Replaced) && entry._value != null)
					{
						if (writer != null)
						{
							writer.WriteStartElement(this._removeElement);
						}
						flag |= entry._value.SerializeElement(writer, true);
						if (writer != null)
						{
							writer.WriteEndElement();
						}
						flag = true;
					}
					if (entry._entryType == ConfigurationElementCollection.EntryType.Added || entry._entryType == ConfigurationElementCollection.EntryType.Replaced)
					{
						flag |= entry._value.SerializeToXmlElement(writer, this._addElement);
					}
				}
			}
			return flag;
		}

		/// <summary>Causes the configuration system to throw an exception.</summary>
		/// <param name="elementName">The name of the unrecognized element.</param>
		/// <param name="reader">An input stream that reads XML from the configuration file.</param>
		/// <returns>
		///   <see langword="true" /> if the unrecognized element was deserialized successfully; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The element specified in <paramref name="elementName" /> is the <see langword="&lt;clear&gt;" /> element.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="elementName" /> starts with the reserved prefix "config" or "lock".</exception>
		// Token: 0x060001CC RID: 460 RVA: 0x0000EEB8 File Offset: 0x0000D0B8
		protected override bool OnDeserializeUnrecognizedElement(string elementName, XmlReader reader)
		{
			bool flag = false;
			if (this.CollectionType == ConfigurationElementCollectionType.AddRemoveClearMap || this.CollectionType == ConfigurationElementCollectionType.AddRemoveClearMapAlternate)
			{
				if (elementName == this._addElement)
				{
					ConfigurationElement configurationElement = this.CallCreateNewElement();
					configurationElement.ResetLockLists(this);
					configurationElement.DeserializeElement(reader, false);
					this.BaseAdd(configurationElement);
					flag = true;
				}
				else if (elementName == this._removeElement)
				{
					ConfigurationElement configurationElement2 = this.CallCreateNewElement();
					configurationElement2.ResetLockLists(this);
					configurationElement2.DeserializeElement(reader, true);
					if (this.IsElementRemovable(configurationElement2))
					{
						this.BaseRemove(this.GetElementKeyInternal(configurationElement2), false);
					}
					flag = true;
				}
				else if (elementName == this._clearElement)
				{
					if (reader.AttributeCount > 0 && reader.MoveToNextAttribute())
					{
						string name = reader.Name;
						throw new ConfigurationErrorsException(SR.GetString("Config_base_unrecognized_attribute", new object[] { name }), reader);
					}
					base.CheckLockedElement(elementName, reader);
					reader.MoveToElement();
					this.BaseClear();
					this.bEmitClearTag = true;
					flag = true;
				}
			}
			else if (elementName == this.ElementName)
			{
				if (BaseConfigurationRecord.IsReservedAttributeName(elementName))
				{
					throw new ArgumentException(SR.GetString("Basicmap_item_name_reserved", new object[] { elementName }));
				}
				ConfigurationElement configurationElement3 = this.CallCreateNewElement();
				configurationElement3.ResetLockLists(this);
				configurationElement3.DeserializeElement(reader, false);
				this.BaseAdd(configurationElement3);
				flag = true;
			}
			else if (this.IsElementName(elementName))
			{
				if (BaseConfigurationRecord.IsReservedAttributeName(elementName))
				{
					throw new ArgumentException(SR.GetString("Basicmap_item_name_reserved", new object[] { elementName }));
				}
				ConfigurationElement configurationElement4 = this.CallCreateNewElement(elementName);
				configurationElement4.ResetLockLists(this);
				configurationElement4.DeserializeElement(reader, false);
				this.BaseAdd(-1, configurationElement4);
				flag = true;
			}
			return flag;
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0000F060 File Offset: 0x0000D260
		private ConfigurationElement CallCreateNewElement(string elementName)
		{
			ConfigurationElement configurationElement = this.CreateNewElement(elementName);
			configurationElement.AssociateContext(this._configRecord);
			configurationElement.CallInit();
			return configurationElement;
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0000F088 File Offset: 0x0000D288
		private ConfigurationElement CallCreateNewElement()
		{
			ConfigurationElement configurationElement = this.CreateNewElement();
			configurationElement.AssociateContext(this._configRecord);
			configurationElement.CallInit();
			return configurationElement;
		}

		/// <summary>Creates a new <see cref="T:System.Configuration.ConfigurationElement" /> when overridden in a derived class.</summary>
		/// <param name="elementName">The name of the <see cref="T:System.Configuration.ConfigurationElement" /> to create.</param>
		/// <returns>A new <see cref="T:System.Configuration.ConfigurationElement" /> with a specified name.</returns>
		// Token: 0x060001CF RID: 463 RVA: 0x0000F0AF File Offset: 0x0000D2AF
		protected virtual ConfigurationElement CreateNewElement(string elementName)
		{
			return this.CreateNewElement();
		}

		/// <summary>When overridden in a derived class, creates a new <see cref="T:System.Configuration.ConfigurationElement" />.</summary>
		/// <returns>A newly created <see cref="T:System.Configuration.ConfigurationElement" />.</returns>
		// Token: 0x060001D0 RID: 464
		protected abstract ConfigurationElement CreateNewElement();

		/// <summary>Gets the element key for a specified configuration element when overridden in a derived class.</summary>
		/// <param name="element">The <see cref="T:System.Configuration.ConfigurationElement" /> to return the key for.</param>
		/// <returns>An <see cref="T:System.Object" /> that acts as the key for the specified <see cref="T:System.Configuration.ConfigurationElement" />.</returns>
		// Token: 0x060001D1 RID: 465
		protected abstract object GetElementKey(ConfigurationElement element);

		// Token: 0x060001D2 RID: 466 RVA: 0x0000F0B8 File Offset: 0x0000D2B8
		internal object GetElementKeyInternal(ConfigurationElement element)
		{
			object elementKey = this.GetElementKey(element);
			if (elementKey == null)
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_base_invalid_element_key"));
			}
			return elementKey;
		}

		/// <summary>Indicates whether the specified <see cref="T:System.Configuration.ConfigurationElement" /> can be removed from the <see cref="T:System.Configuration.ConfigurationElementCollection" />.</summary>
		/// <param name="element">The element to check.</param>
		/// <returns>
		///   <see langword="true" /> if the specified <see cref="T:System.Configuration.ConfigurationElement" /> can be removed from this <see cref="T:System.Configuration.ConfigurationElementCollection" />; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x060001D3 RID: 467 RVA: 0x0000871A File Offset: 0x0000691A
		protected virtual bool IsElementRemovable(ConfigurationElement element)
		{
			return true;
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0000F0E1 File Offset: 0x0000D2E1
		private bool CompareKeys(object key1, object key2)
		{
			if (this._comparer != null)
			{
				return this._comparer.Compare(key1, key2) == 0;
			}
			return key1.Equals(key2);
		}

		/// <summary>Gets the name used to identify this collection of elements in the configuration file when overridden in a derived class.</summary>
		/// <returns>The name of the collection; otherwise, an empty string. The default is an empty string.</returns>
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x0000F103 File Offset: 0x0000D303
		protected virtual string ElementName
		{
			get
			{
				return "";
			}
		}

		/// <summary>Indicates whether the specified <see cref="T:System.Configuration.ConfigurationElement" /> exists in the <see cref="T:System.Configuration.ConfigurationElementCollection" />.</summary>
		/// <param name="elementName">The name of the element to verify.</param>
		/// <returns>
		///   <see langword="true" /> if the element exists in the collection; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x060001D6 RID: 470 RVA: 0x0000871D File Offset: 0x0000691D
		protected virtual bool IsElementName(string elementName)
		{
			return false;
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0000F10C File Offset: 0x0000D30C
		internal bool IsLockableElement(string elementName)
		{
			if (this.CollectionType == ConfigurationElementCollectionType.AddRemoveClearMap || this.CollectionType == ConfigurationElementCollectionType.AddRemoveClearMapAlternate)
			{
				return elementName == this.AddElementName || elementName == this.RemoveElementName || elementName == this.ClearElementName;
			}
			return elementName == this.ElementName || this.IsElementName(elementName);
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x0000F170 File Offset: 0x0000D370
		internal string LockableElements
		{
			get
			{
				if (this.CollectionType == ConfigurationElementCollectionType.AddRemoveClearMap || this.CollectionType == ConfigurationElementCollectionType.AddRemoveClearMapAlternate)
				{
					string text = "'" + this.AddElementName + "'";
					if (this.RemoveElementName.Length != 0)
					{
						text = text + ", '" + this.RemoveElementName + "'";
					}
					if (this.ClearElementName.Length != 0)
					{
						text = text + ", '" + this.ClearElementName + "'";
					}
					return text;
				}
				if (!string.IsNullOrEmpty(this.ElementName))
				{
					return "'" + this.ElementName + "'";
				}
				return string.Empty;
			}
		}

		/// <summary>Gets a value indicating whether an attempt to add a duplicate <see cref="T:System.Configuration.ConfigurationElement" /> to the <see cref="T:System.Configuration.ConfigurationElementCollection" /> will cause an exception to be thrown.</summary>
		/// <returns>
		///   <see langword="true" /> if an attempt to add a duplicate <see cref="T:System.Configuration.ConfigurationElement" /> to this <see cref="T:System.Configuration.ConfigurationElementCollection" /> will cause an exception to be thrown; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x0000F217 File Offset: 0x0000D417
		protected virtual bool ThrowOnDuplicate
		{
			get
			{
				return this.CollectionType == ConfigurationElementCollectionType.AddRemoveClearMap || this.CollectionType == ConfigurationElementCollectionType.AddRemoveClearMapAlternate;
			}
		}

		/// <summary>Gets the type of the <see cref="T:System.Configuration.ConfigurationElementCollection" />.</summary>
		/// <returns>The <see cref="T:System.Configuration.ConfigurationElementCollectionType" /> of this collection.</returns>
		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060001DA RID: 474 RVA: 0x0000871A File Offset: 0x0000691A
		public virtual ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.AddRemoveClearMap;
			}
		}

		// Token: 0x040001AA RID: 426
		internal const string DefaultAddItemName = "add";

		// Token: 0x040001AB RID: 427
		internal const string DefaultRemoveItemName = "remove";

		// Token: 0x040001AC RID: 428
		internal const string DefaultClearItemsName = "clear";

		// Token: 0x040001AD RID: 429
		private int _removedItemCount;

		// Token: 0x040001AE RID: 430
		private int _inheritedCount;

		// Token: 0x040001AF RID: 431
		private ArrayList _items = new ArrayList();

		// Token: 0x040001B0 RID: 432
		private string _addElement = "add";

		// Token: 0x040001B1 RID: 433
		private string _removeElement = "remove";

		// Token: 0x040001B2 RID: 434
		private string _clearElement = "clear";

		// Token: 0x040001B3 RID: 435
		private bool bEmitClearTag;

		// Token: 0x040001B4 RID: 436
		private bool bCollectionCleared;

		// Token: 0x040001B5 RID: 437
		private bool bModified;

		// Token: 0x040001B6 RID: 438
		private bool bReadOnly;

		// Token: 0x040001B7 RID: 439
		private IComparer _comparer;

		// Token: 0x040001B8 RID: 440
		internal bool internalAddToEnd;

		// Token: 0x040001B9 RID: 441
		internal string internalElementTagName = string.Empty;

		// Token: 0x020000C9 RID: 201
		private enum InheritedType
		{
			// Token: 0x0400047C RID: 1148
			inNeither,
			// Token: 0x0400047D RID: 1149
			inParent,
			// Token: 0x0400047E RID: 1150
			inSelf,
			// Token: 0x0400047F RID: 1151
			inBothSame,
			// Token: 0x04000480 RID: 1152
			inBothDiff,
			// Token: 0x04000481 RID: 1153
			inBothCopyNoRemove
		}

		// Token: 0x020000CA RID: 202
		private enum EntryType
		{
			// Token: 0x04000483 RID: 1155
			Inherited,
			// Token: 0x04000484 RID: 1156
			Replaced,
			// Token: 0x04000485 RID: 1157
			Removed,
			// Token: 0x04000486 RID: 1158
			Added
		}

		// Token: 0x020000CB RID: 203
		private class Entry
		{
			// Token: 0x060007D9 RID: 2009 RVA: 0x000209EC File Offset: 0x0001EBEC
			internal object GetKey(ConfigurationElementCollection ThisCollection)
			{
				if (this._value != null)
				{
					return ThisCollection.GetElementKeyInternal(this._value);
				}
				return this._key;
			}

			// Token: 0x060007DA RID: 2010 RVA: 0x00020A09 File Offset: 0x0001EC09
			internal Entry(ConfigurationElementCollection.EntryType type, object key, ConfigurationElement value)
			{
				this._entryType = type;
				this._key = key;
				this._value = value;
			}

			// Token: 0x04000487 RID: 1159
			internal ConfigurationElementCollection.EntryType _entryType;

			// Token: 0x04000488 RID: 1160
			internal object _key;

			// Token: 0x04000489 RID: 1161
			internal ConfigurationElement _value;
		}

		// Token: 0x020000CC RID: 204
		private class Enumerator : IDictionaryEnumerator, IEnumerator
		{
			// Token: 0x060007DB RID: 2011 RVA: 0x00020A26 File Offset: 0x0001EC26
			internal Enumerator(ArrayList items, ConfigurationElementCollection collection)
			{
				this._itemsEnumerator = items.GetEnumerator();
				this.ThisCollection = collection;
			}

			// Token: 0x060007DC RID: 2012 RVA: 0x00020A44 File Offset: 0x0001EC44
			bool IEnumerator.MoveNext()
			{
				while (this._itemsEnumerator.MoveNext())
				{
					ConfigurationElementCollection.Entry entry = (ConfigurationElementCollection.Entry)this._itemsEnumerator.Current;
					if (entry._entryType != ConfigurationElementCollection.EntryType.Removed)
					{
						this._current.Key = ((entry.GetKey(this.ThisCollection) != null) ? entry.GetKey(this.ThisCollection) : "key");
						this._current.Value = entry._value;
						return true;
					}
				}
				return false;
			}

			// Token: 0x060007DD RID: 2013 RVA: 0x00020ABA File Offset: 0x0001ECBA
			void IEnumerator.Reset()
			{
				this._itemsEnumerator.Reset();
			}

			// Token: 0x17000247 RID: 583
			// (get) Token: 0x060007DE RID: 2014 RVA: 0x00020AC7 File Offset: 0x0001ECC7
			object IEnumerator.Current
			{
				get
				{
					return this._current.Value;
				}
			}

			// Token: 0x17000248 RID: 584
			// (get) Token: 0x060007DF RID: 2015 RVA: 0x00020AD4 File Offset: 0x0001ECD4
			DictionaryEntry IDictionaryEnumerator.Entry
			{
				get
				{
					return this._current;
				}
			}

			// Token: 0x17000249 RID: 585
			// (get) Token: 0x060007E0 RID: 2016 RVA: 0x00020ADC File Offset: 0x0001ECDC
			object IDictionaryEnumerator.Key
			{
				get
				{
					return this._current.Key;
				}
			}

			// Token: 0x1700024A RID: 586
			// (get) Token: 0x060007E1 RID: 2017 RVA: 0x00020AC7 File Offset: 0x0001ECC7
			object IDictionaryEnumerator.Value
			{
				get
				{
					return this._current.Value;
				}
			}

			// Token: 0x0400048A RID: 1162
			private IEnumerator _itemsEnumerator;

			// Token: 0x0400048B RID: 1163
			private DictionaryEntry _current;

			// Token: 0x0400048C RID: 1164
			private ConfigurationElementCollection ThisCollection;
		}
	}
}
