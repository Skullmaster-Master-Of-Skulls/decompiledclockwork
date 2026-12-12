using System;
using System.Collections;

namespace log4net.Util
{
	/// <summary>
	/// This class aggregates several PropertiesDictionary collections together.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Provides a dictionary style lookup over an ordered list of
	/// <see cref="T:log4net.Util.PropertiesDictionary" /> collections.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	// Token: 0x020000F0 RID: 240
	public sealed class CompositeProperties
	{
		/// <summary>
		/// Constructor
		/// </summary>
		/// <remarks>
		/// <para>
		/// Initializes a new instance of the <see cref="T:log4net.Util.CompositeProperties" /> class.
		/// </para>
		/// </remarks>
		// Token: 0x060006BE RID: 1726 RVA: 0x0001591D File Offset: 0x00013B1D
		internal CompositeProperties()
		{
		}

		/// <summary>
		/// Gets the value of a property
		/// </summary>
		/// <value>
		/// The value for the property with the specified key
		/// </value>
		/// <remarks>
		/// <para>
		/// Looks up the value for the <paramref name="key" /> specified.
		/// The <see cref="T:log4net.Util.PropertiesDictionary" /> collections are searched
		/// in the order in which they were added to this collection. The value
		/// returned is the value held by the first collection that contains
		/// the specified key.
		/// </para>
		/// <para>
		/// If none of the collections contain the specified key then
		/// <c>null</c> is returned.
		/// </para>
		/// </remarks>
		// Token: 0x1700015E RID: 350
		public object this[string key]
		{
			get
			{
				if (this.m_flattened != null)
				{
					return this.m_flattened[key];
				}
				foreach (object obj in this.m_nestedProperties)
				{
					ReadOnlyPropertiesDictionary readOnlyPropertiesDictionary = (ReadOnlyPropertiesDictionary)obj;
					if (readOnlyPropertiesDictionary.Contains(key))
					{
						return readOnlyPropertiesDictionary[key];
					}
				}
				return null;
			}
		}

		/// <summary>
		/// Add a Properties Dictionary to this composite collection
		/// </summary>
		/// <param name="properties">the properties to add</param>
		/// <remarks>
		/// <para>
		/// Properties dictionaries added first take precedence over dictionaries added
		/// later.
		/// </para>
		/// </remarks>
		// Token: 0x060006C0 RID: 1728 RVA: 0x000159B0 File Offset: 0x00013BB0
		public void Add(ReadOnlyPropertiesDictionary properties)
		{
			this.m_flattened = null;
			this.m_nestedProperties.Add(properties);
		}

		/// <summary>
		/// Flatten this composite collection into a single properties dictionary
		/// </summary>
		/// <returns>the flattened dictionary</returns>
		/// <remarks>
		/// <para>
		/// Reduces the collection of ordered dictionaries to a single dictionary
		/// containing the resultant values for the keys.
		/// </para>
		/// </remarks>
		// Token: 0x060006C1 RID: 1729 RVA: 0x000159C8 File Offset: 0x00013BC8
		public PropertiesDictionary Flatten()
		{
			if (this.m_flattened == null)
			{
				this.m_flattened = new PropertiesDictionary();
				int num = this.m_nestedProperties.Count;
				while (--num >= 0)
				{
					ReadOnlyPropertiesDictionary readOnlyPropertiesDictionary = (ReadOnlyPropertiesDictionary)this.m_nestedProperties[num];
					foreach (object obj in ((IEnumerable)readOnlyPropertiesDictionary))
					{
						DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
						this.m_flattened[(string)dictionaryEntry.Key] = dictionaryEntry.Value;
					}
				}
			}
			return this.m_flattened;
		}

		// Token: 0x0400029D RID: 669
		private PropertiesDictionary m_flattened;

		// Token: 0x0400029E RID: 670
		private ArrayList m_nestedProperties = new ArrayList();
	}
}
