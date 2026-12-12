using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>A collection of <see cref="T:System.Web.Configuration.RuleSettings" /> objects. This class cannot be inherited.</summary>
	// Token: 0x0200074B RID: 1867
	[ConfigurationCollection(typeof(RuleSettings))]
	public sealed class RuleSettingsCollection : ConfigurationElementCollection
	{
		// Token: 0x17001A05 RID: 6661
		// (get) Token: 0x060059DC RID: 23004 RVA: 0x001399DF File Offset: 0x00137BDF
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return RuleSettingsCollection._properties;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.RuleSettings" /> object at the specified numeric index.</summary>
		/// <param name="index">The index of a <see cref="T:System.Web.Configuration.RuleSettings" /> object in the collection.</param>
		/// <returns>The <see cref="T:System.Web.Configuration.RuleSettings" /> object at the specified index.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">Index is out of range.</exception>
		// Token: 0x17001A06 RID: 6662
		public RuleSettings this[int index]
		{
			get
			{
				return (RuleSettings)base.BaseGet(index);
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

		/// <summary>Gets the <see cref="T:System.Web.Configuration.RuleSettings" /> object based on the specified key in the collection.</summary>
		/// <param name="key">The name of the <see cref="T:System.Web.Configuration.RuleSettings" /> object contained in the collection.</param>
		/// <returns>A <see cref="T:System.Web.Configuration.RuleSettings" /> object.</returns>
		// Token: 0x17001A07 RID: 6663
		public RuleSettings this[string key]
		{
			get
			{
				return (RuleSettings)base.BaseGet(key);
			}
		}

		// Token: 0x060059E1 RID: 23009 RVA: 0x00139A02 File Offset: 0x00137C02
		protected override ConfigurationElement CreateNewElement()
		{
			return new RuleSettings();
		}

		// Token: 0x060059E2 RID: 23010 RVA: 0x00139A09 File Offset: 0x00137C09
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((RuleSettings)element).Name;
		}

		/// <summary>Adds a <see cref="T:System.Web.Configuration.RuleSettings" /> object to the collection.</summary>
		/// <param name="ruleSettings">A <see cref="T:System.Web.Configuration.RuleSettings" /> object to add to the collection.</param>
		/// <exception cref="T:System.Configuration.ConfigurationException">The <see cref="T:System.Web.Configuration.RuleSettings" /> object to add already exists in the collection or the collection is read-only.</exception>
		// Token: 0x060059E3 RID: 23011 RVA: 0x001179CC File Offset: 0x00115BCC
		public void Add(RuleSettings ruleSettings)
		{
			this.BaseAdd(ruleSettings);
		}

		/// <summary>Removes all <see cref="T:System.Web.Configuration.RuleSettings" /> objects from the collection.</summary>
		// Token: 0x060059E4 RID: 23012 RVA: 0x001179FB File Offset: 0x00115BFB
		public void Clear()
		{
			base.BaseClear();
		}

		/// <summary>Removes a <see cref="T:System.Web.Configuration.RuleSettings" /> object at the specified index location from the collection.</summary>
		/// <param name="index">A valid index of a <see cref="T:System.Web.Configuration.RuleSettings" /> object in the collection.</param>
		/// <exception cref="T:System.Configuration.ConfigurationException">There is no <see cref="T:System.Web.Configuration.RuleSettings" /> object at the specified index in the collection, the element has already been removed, or the collection is read-only.</exception>
		// Token: 0x060059E5 RID: 23013 RVA: 0x001179DE File Offset: 0x00115BDE
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		/// <summary>Adds the specified <see cref="T:System.Web.Configuration.RuleSettings" /> object to the specified index point in the collection.</summary>
		/// <param name="index">A valid index of a <see cref="T:System.Web.Configuration.RuleSettings" /> object in the collection.</param>
		/// <param name="eventSettings">The <see cref="T:System.Web.Configuration.RuleSettings" /> object to insert into the collection.</param>
		/// <exception cref="T:System.Configuration.ConfigurationException">The <see cref="T:System.Web.Configuration.RuleSettings" /> object to add already exists in the collection, the index is invalid, or the collection is read only.</exception>
		// Token: 0x060059E6 RID: 23014 RVA: 0x00118A3E File Offset: 0x00116C3E
		public void Insert(int index, RuleSettings eventSettings)
		{
			this.BaseAdd(index, eventSettings);
		}

		/// <summary>Removes a <see cref="T:System.Web.Configuration.RuleSettings" /> object from the collection.</summary>
		/// <param name="name">The name of a <see cref="T:System.Web.Configuration.RuleSettings" /> object in the collection.</param>
		/// <exception cref="T:System.Configuration.ConfigurationException">There is no <see cref="T:System.Web.Configuration.RuleSettings" /> object with the specified key in the collection, the element has already been removed, or the collection is read-only.</exception>
		// Token: 0x060059E7 RID: 23015 RVA: 0x001179D5 File Offset: 0x00115BD5
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		/// <summary>Finds the index of a <see cref="T:System.Web.Configuration.RuleSettings" /> object in the collection with the specified name.</summary>
		/// <param name="name">The name of a <see cref="T:System.Web.Configuration.RuleSettings" /> object in the collection.</param>
		/// <returns>The index of a <see cref="T:System.Web.Configuration.RuleSettings" /> object in the collection with the specified name.</returns>
		// Token: 0x060059E8 RID: 23016 RVA: 0x00139A18 File Offset: 0x00137C18
		public int IndexOf(string name)
		{
			ConfigurationElement configurationElement = base.BaseGet(name);
			if (configurationElement == null)
			{
				return -1;
			}
			return base.BaseIndexOf(configurationElement);
		}

		/// <summary>Returns <see langword="true" /> if the collection contains a <see cref="T:System.Web.Configuration.RuleSettings" /> object with the specified name.</summary>
		/// <param name="name">The name of a <see cref="T:System.Web.Configuration.RuleSettings" /> object in the collection.</param>
		/// <returns>
		///     <see langword="true" /> if the collection contains a <see cref="T:System.Web.Configuration.RuleSettings" /> object with the specified name; otherwise, <see langword="false" />.</returns>
		// Token: 0x060059E9 RID: 23017 RVA: 0x00139A39 File Offset: 0x00137C39
		public bool Contains(string name)
		{
			return this.IndexOf(name) != -1;
		}

		// Token: 0x04002FB8 RID: 12216
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
