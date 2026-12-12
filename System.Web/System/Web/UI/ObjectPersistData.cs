using System;
using System.Collections;
using System.Collections.Specialized;

namespace System.Web.UI
{
	/// <summary>During the build process, retains information about property entries.</summary>
	// Token: 0x020002C9 RID: 713
	public class ObjectPersistData
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.ObjectPersistData" /> class. </summary>
		/// <param name="builder">The object for building the control.</param>
		/// <param name="builtObjects">A collection of objects that have been built by this builder.</param>
		// Token: 0x06002014 RID: 8212 RVA: 0x00066138 File Offset: 0x00064338
		public ObjectPersistData(ControlBuilder builder, IDictionary builtObjects)
		{
			this._objectType = builder.ControlType;
			this._localize = builder.Localize;
			this._resourceKey = builder.GetResourceKey();
			this._builtObjects = builtObjects;
			if (typeof(ICollection).IsAssignableFrom(this._objectType))
			{
				this._isCollection = true;
			}
			this._collectionItems = new ArrayList();
			this._propertyTableByFilter = new HybridDictionary(true);
			this._propertyTableByProperty = new HybridDictionary(true);
			this._allPropertyEntries = new ArrayList();
			this._eventEntries = new ArrayList();
			foreach (object obj in builder.SimplePropertyEntries)
			{
				PropertyEntry propertyEntry = (PropertyEntry)obj;
				this.AddPropertyEntry(propertyEntry);
			}
			foreach (object obj2 in builder.ComplexPropertyEntries)
			{
				PropertyEntry propertyEntry2 = (PropertyEntry)obj2;
				this.AddPropertyEntry(propertyEntry2);
			}
			foreach (object obj3 in builder.TemplatePropertyEntries)
			{
				PropertyEntry propertyEntry3 = (PropertyEntry)obj3;
				this.AddPropertyEntry(propertyEntry3);
			}
			foreach (object obj4 in builder.BoundPropertyEntries)
			{
				PropertyEntry propertyEntry4 = (PropertyEntry)obj4;
				this.AddPropertyEntry(propertyEntry4);
			}
			foreach (object obj5 in builder.EventEntries)
			{
				EventEntry eventEntry = (EventEntry)obj5;
				this.AddEventEntry(eventEntry);
			}
		}

		/// <summary>Gets all the property entries for the control being built.</summary>
		/// <returns>An <see cref="T:System.Collections.ArrayList" /> containing the property entries for the control.</returns>
		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x06002015 RID: 8213 RVA: 0x00066350 File Offset: 0x00064550
		public ICollection AllPropertyEntries
		{
			get
			{
				return this._allPropertyEntries;
			}
		}

		/// <summary>Gets a collection of the objects that have been built by the control builder.</summary>
		/// <returns>An <see cref="T:System.Collections.IDictionary" /> containing the items that have been built by the control builder.</returns>
		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x06002016 RID: 8214 RVA: 0x00066358 File Offset: 0x00064558
		public IDictionary BuiltObjects
		{
			get
			{
				return this._builtObjects;
			}
		}

		/// <summary>Gets items that are collection types.</summary>
		/// <returns>An <see cref="T:System.Collections.ArrayList" /> containing items of type <see cref="T:System.Collections.ICollection" />.</returns>
		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x06002017 RID: 8215 RVA: 0x00066360 File Offset: 0x00064560
		public ICollection CollectionItems
		{
			get
			{
				return this._collectionItems;
			}
		}

		/// <summary>Gets event entries for the control being built.</summary>
		/// <returns>An <see cref="T:System.Collections.ArrayList" /> containing the event entries.</returns>
		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x06002018 RID: 8216 RVA: 0x00066368 File Offset: 0x00064568
		public ICollection EventEntries
		{
			get
			{
				return this._eventEntries;
			}
		}

		/// <summary>Gets a value that indicates whether the persisted data is for a collection.</summary>
		/// <returns>
		///     <see langword="true" /> if this persisted data is for a collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x06002019 RID: 8217 RVA: 0x00066370 File Offset: 0x00064570
		public bool IsCollection
		{
			get
			{
				return this._isCollection;
			}
		}

		/// <summary>Gets a value indicating whether the control created by the control builder object is localized.</summary>
		/// <returns>
		///     <see langword="true" /> if the control created by the control builder object is localized; otherwise, <see langword="false" />.</returns>
		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x0600201A RID: 8218 RVA: 0x00066378 File Offset: 0x00064578
		public bool Localize
		{
			get
			{
				return this._localize;
			}
		}

		/// <summary>Gets the type of the object associated with the persisted properties.</summary>
		/// <returns>The <see cref="T:System.Type" /> of the object being built.</returns>
		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x0600201B RID: 8219 RVA: 0x00066380 File Offset: 0x00064580
		public Type ObjectType
		{
			get
			{
				return this._objectType;
			}
		}

		/// <summary>Gets the resource key for the control builder object.</summary>
		/// <returns>A <see cref="T:System.String" /> representing the resource key for the control builder.</returns>
		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x0600201C RID: 8220 RVA: 0x00066388 File Offset: 0x00064588
		public string ResourceKey
		{
			get
			{
				return this._resourceKey;
			}
		}

		// Token: 0x0600201D RID: 8221 RVA: 0x00066390 File Offset: 0x00064590
		private void AddPropertyEntry(PropertyEntry entry)
		{
			if (this._isCollection && entry is ComplexPropertyEntry && ((ComplexPropertyEntry)entry).IsCollectionItem)
			{
				this._collectionItems.Add(entry);
			}
			else
			{
				IDictionary dictionary = (IDictionary)this._propertyTableByFilter[entry.Filter];
				if (dictionary == null)
				{
					dictionary = new HybridDictionary(true);
					this._propertyTableByFilter[entry.Filter] = dictionary;
				}
				dictionary[entry.Name] = entry;
				ArrayList arrayList = (ArrayList)this._propertyTableByProperty[entry.Name];
				if (arrayList == null)
				{
					arrayList = new ArrayList();
					this._propertyTableByProperty[entry.Name] = arrayList;
				}
				arrayList.Add(entry);
			}
			this._allPropertyEntries.Add(entry);
		}

		// Token: 0x0600201E RID: 8222 RVA: 0x00066450 File Offset: 0x00064650
		private void AddEventEntry(EventEntry entry)
		{
			this._eventEntries.Add(entry);
		}

		/// <summary>Adds built objects to a collection.</summary>
		/// <param name="table">A collection for the control builder.</param>
		// Token: 0x0600201F RID: 8223 RVA: 0x00066460 File Offset: 0x00064660
		public void AddToObjectControlBuilderTable(IDictionary table)
		{
			if (this._builtObjects != null)
			{
				foreach (object obj in this._builtObjects)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					table[dictionaryEntry.Key] = dictionaryEntry.Value;
				}
			}
		}

		/// <summary>Gets all property entries for the specified filter and property name.</summary>
		/// <param name="filter">The <see cref="P:System.Web.UI.PropertyEntry.Filter" /> on an expression.</param>
		/// <param name="name">The <see cref="P:System.Web.UI.PropertyEntry.Name" /> on an expression.</param>
		/// <returns>All property entries for the specified filter and property name.</returns>
		// Token: 0x06002020 RID: 8224 RVA: 0x000664D0 File Offset: 0x000646D0
		public PropertyEntry GetFilteredProperty(string filter, string name)
		{
			IDictionary filteredProperties = this.GetFilteredProperties(filter);
			if (filteredProperties != null)
			{
				return (PropertyEntry)filteredProperties[name];
			}
			return null;
		}

		/// <summary>Gets the property entries with the specified filter.</summary>
		/// <param name="filter">The <see cref="P:System.Web.UI.PropertyEntry.Filter" /> on an expression.</param>
		/// <returns>The property entries with the specified filter.</returns>
		// Token: 0x06002021 RID: 8225 RVA: 0x000664F6 File Offset: 0x000646F6
		public IDictionary GetFilteredProperties(string filter)
		{
			return (IDictionary)this._propertyTableByFilter[filter];
		}

		/// <summary>Returns all filtered property entries for a specified property name.</summary>
		/// <param name="name">The <see cref="P:System.Web.UI.PropertyEntry.Name" /> on an expression.</param>
		/// <returns>All filtered property entries for a specified property name.</returns>
		// Token: 0x06002022 RID: 8226 RVA: 0x0006650C File Offset: 0x0006470C
		public ICollection GetPropertyAllFilters(string name)
		{
			ICollection collection = (ICollection)this._propertyTableByProperty[name];
			if (collection == null)
			{
				return new ArrayList();
			}
			return collection;
		}

		// Token: 0x04001ACD RID: 6861
		private Type _objectType;

		// Token: 0x04001ACE RID: 6862
		private bool _isCollection;

		// Token: 0x04001ACF RID: 6863
		private ArrayList _collectionItems;

		// Token: 0x04001AD0 RID: 6864
		private bool _localize;

		// Token: 0x04001AD1 RID: 6865
		private string _resourceKey;

		// Token: 0x04001AD2 RID: 6866
		private IDictionary _propertyTableByFilter;

		// Token: 0x04001AD3 RID: 6867
		private IDictionary _propertyTableByProperty;

		// Token: 0x04001AD4 RID: 6868
		private ArrayList _allPropertyEntries;

		// Token: 0x04001AD5 RID: 6869
		private ArrayList _eventEntries;

		// Token: 0x04001AD6 RID: 6870
		private IDictionary _builtObjects;
	}
}
