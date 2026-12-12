using System;
using System.Collections;
using System.Collections.Specialized;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Configuration
{
	/// <summary>Represents a collection of <see cref="T:System.Configuration.ConfigurationSectionGroup" /> objects.</summary>
	// Token: 0x0200003B RID: 59
	[Serializable]
	public sealed class ConfigurationSectionGroupCollection : NameObjectCollectionBase
	{
		// Token: 0x060002C2 RID: 706 RVA: 0x00011DC0 File Offset: 0x0000FFC0
		internal ConfigurationSectionGroupCollection(MgmtConfigurationRecord configRecord, ConfigurationSectionGroup configSectionGroup)
			: base(StringComparer.Ordinal)
		{
			this._configRecord = configRecord;
			this._configSectionGroup = configSectionGroup;
			foreach (object obj in this._configRecord.SectionGroupFactories)
			{
				FactoryId factoryId = (FactoryId)((DictionaryEntry)obj).Value;
				if (factoryId.Group == this._configSectionGroup.SectionGroupName)
				{
					base.BaseAdd(factoryId.Name, factoryId.Name);
				}
			}
		}

		/// <summary>Used by the system during serialization.</summary>
		/// <param name="info">The applicable <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object.</param>
		/// <param name="context">The applicable <see cref="T:System.Runtime.Serialization.StreamingContext" /> object.</param>
		// Token: 0x060002C3 RID: 707 RVA: 0x000118DC File Offset: 0x0000FADC
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x00011E68 File Offset: 0x00010068
		internal void DetachFromConfigurationRecord()
		{
			this._configRecord = null;
			base.BaseClear();
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x00011E77 File Offset: 0x00010077
		private void VerifyIsAttachedToConfigRecord()
		{
			if (this._configRecord == null)
			{
				throw new InvalidOperationException(SR.GetString("Config_cannot_edit_configurationsectiongroup_when_not_attached"));
			}
		}

		/// <summary>Gets the <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object whose name is specified from the collection.</summary>
		/// <param name="name">The name of the <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object to be returned.</param>
		/// <returns>The <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object with the specified name.  
		///  In C#, this property is the indexer for the <see cref="T:System.Configuration.ConfigurationSectionCollection" /> class.</returns>
		// Token: 0x170000C3 RID: 195
		public ConfigurationSectionGroup this[string name]
		{
			get
			{
				return this.Get(name);
			}
		}

		/// <summary>Gets the <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object whose index is specified from the collection.</summary>
		/// <param name="index">The index of the <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object to be returned.</param>
		/// <returns>The <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object at the specified index.  
		///  In C#, this property is the indexer for the <see cref="T:System.Configuration.ConfigurationSectionCollection" /> class.</returns>
		// Token: 0x170000C4 RID: 196
		public ConfigurationSectionGroup this[int index]
		{
			get
			{
				return this.Get(index);
			}
		}

		/// <summary>Adds a <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object to this <see cref="T:System.Configuration.ConfigurationSectionGroupCollection" /> object.</summary>
		/// <param name="name">The name of the <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object to be added.</param>
		/// <param name="sectionGroup">The <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object to be added.</param>
		// Token: 0x060002C8 RID: 712 RVA: 0x00011EA3 File Offset: 0x000100A3
		public void Add(string name, ConfigurationSectionGroup sectionGroup)
		{
			this.VerifyIsAttachedToConfigRecord();
			this._configRecord.AddConfigurationSectionGroup(this._configSectionGroup.SectionGroupName, name, sectionGroup);
			base.BaseAdd(name, name);
		}

		/// <summary>Clears the collection.</summary>
		// Token: 0x060002C9 RID: 713 RVA: 0x00011ECC File Offset: 0x000100CC
		public void Clear()
		{
			this.VerifyIsAttachedToConfigRecord();
			if (this._configSectionGroup.IsRoot)
			{
				this._configRecord.RemoveLocationWriteRequirement();
			}
			string[] array = base.BaseGetAllKeys();
			foreach (string text in array)
			{
				this.Remove(text);
			}
		}

		/// <summary>Gets the number of section groups in the collection.</summary>
		/// <returns>An integer that represents the number of section groups in the collection.</returns>
		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060002CA RID: 714 RVA: 0x00011981 File Offset: 0x0000FB81
		public override int Count
		{
			get
			{
				return base.Count;
			}
		}

		/// <summary>Copies this <see cref="T:System.Configuration.ConfigurationSectionGroupCollection" /> object to an array.</summary>
		/// <param name="array">The array to copy the object to.</param>
		/// <param name="index">The index location at which to begin copying.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The length of <paramref name="array" /> is less than the value of <see cref="P:System.Configuration.ConfigurationSectionGroupCollection.Count" /> plus <paramref name="index" />.</exception>
		// Token: 0x060002CB RID: 715 RVA: 0x00011F1C File Offset: 0x0001011C
		public void CopyTo(ConfigurationSectionGroup[] array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			int count = this.Count;
			if (array.Length < count + index)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			int i = 0;
			int num = index;
			while (i < count)
			{
				array[num] = this.Get(i);
				i++;
				num++;
			}
		}

		/// <summary>Gets the specified <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object contained in the collection.</summary>
		/// <param name="index">The index of the <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object to be returned.</param>
		/// <returns>The <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object at the specified index.</returns>
		// Token: 0x060002CC RID: 716 RVA: 0x00011F6D File Offset: 0x0001016D
		public ConfigurationSectionGroup Get(int index)
		{
			return this.Get(this.GetKey(index));
		}

		/// <summary>Gets the specified <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object from the collection.</summary>
		/// <param name="name">The name of the <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object to be returned.</param>
		/// <returns>The <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object with the specified name.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="name" /> is null or an empty string ("").</exception>
		// Token: 0x060002CD RID: 717 RVA: 0x00011F7C File Offset: 0x0001017C
		public ConfigurationSectionGroup Get(string name)
		{
			this.VerifyIsAttachedToConfigRecord();
			if (string.IsNullOrEmpty(name))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("name");
			}
			if (name.IndexOf('/') >= 0)
			{
				return null;
			}
			string text = BaseConfigurationRecord.CombineConfigKey(this._configSectionGroup.SectionGroupName, name);
			return this._configRecord.GetSectionGroup(text);
		}

		/// <summary>Gets an enumerator that can iterate through the <see cref="T:System.Configuration.ConfigurationSectionGroupCollection" /> object.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that can be used to iterate through the <see cref="T:System.Configuration.ConfigurationSectionGroupCollection" /> object.</returns>
		// Token: 0x060002CE RID: 718 RVA: 0x00011FCD File Offset: 0x000101CD
		public override IEnumerator GetEnumerator()
		{
			int c = this.Count;
			int num;
			for (int i = 0; i < c; i = num + 1)
			{
				yield return this[i];
				num = i;
			}
			yield break;
		}

		/// <summary>Gets the key of the specified <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object contained in this <see cref="T:System.Configuration.ConfigurationSectionGroupCollection" /> object.</summary>
		/// <param name="index">The index of the section group whose key is to be returned.</param>
		/// <returns>The key of the <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object at the specified index.</returns>
		// Token: 0x060002CF RID: 719 RVA: 0x00011A51 File Offset: 0x0000FC51
		public string GetKey(int index)
		{
			return base.BaseGetKey(index);
		}

		/// <summary>Gets the keys to all <see cref="T:System.Configuration.ConfigurationSectionGroup" /> objects contained in this <see cref="T:System.Configuration.ConfigurationSectionGroupCollection" /> object.</summary>
		/// <returns>A <see cref="T:System.Collections.Specialized.NameObjectCollectionBase.KeysCollection" /> object that contains the names of all section groups in this collection.</returns>
		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060002D0 RID: 720 RVA: 0x00011A5A File Offset: 0x0000FC5A
		public override NameObjectCollectionBase.KeysCollection Keys
		{
			get
			{
				return base.Keys;
			}
		}

		/// <summary>Removes the <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object whose name is specified from this <see cref="T:System.Configuration.ConfigurationSectionGroupCollection" /> object.</summary>
		/// <param name="name">The name of the section group to be removed.</param>
		// Token: 0x060002D1 RID: 721 RVA: 0x00011FDC File Offset: 0x000101DC
		public void Remove(string name)
		{
			this.VerifyIsAttachedToConfigRecord();
			this._configRecord.RemoveConfigurationSectionGroup(this._configSectionGroup.SectionGroupName, name);
			string text = BaseConfigurationRecord.CombineConfigKey(this._configSectionGroup.SectionGroupName, name);
			if (!this._configRecord.SectionFactories.Contains(text))
			{
				base.BaseRemove(name);
			}
		}

		/// <summary>Removes the <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object whose index is specified from this <see cref="T:System.Configuration.ConfigurationSectionGroupCollection" /> object.</summary>
		/// <param name="index">The index of the section group to be removed.</param>
		// Token: 0x060002D2 RID: 722 RVA: 0x00012032 File Offset: 0x00010232
		public void RemoveAt(int index)
		{
			this.VerifyIsAttachedToConfigRecord();
			this.Remove(this.GetKey(index));
		}

		// Token: 0x04000212 RID: 530
		private MgmtConfigurationRecord _configRecord;

		// Token: 0x04000213 RID: 531
		private ConfigurationSectionGroup _configSectionGroup;
	}
}
