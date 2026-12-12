using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Represents a collection of <see cref="T:System.Web.Configuration.IgnoreDeviceFilterElement" /> objects. This class cannot be inherited. </summary>
	// Token: 0x02000709 RID: 1801
	[ConfigurationCollection(typeof(IgnoreDeviceFilterElement), AddItemName = "filter", CollectionType = ConfigurationElementCollectionType.BasicMap)]
	public sealed class IgnoreDeviceFilterElementCollection : ConfigurationElementCollection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.IgnoreDeviceFilterElementCollection" /> class.</summary>
		// Token: 0x060056EA RID: 22250 RVA: 0x00123C8D File Offset: 0x00121E8D
		public IgnoreDeviceFilterElementCollection()
			: base(StringComparer.OrdinalIgnoreCase)
		{
		}

		// Token: 0x17001920 RID: 6432
		// (get) Token: 0x060056EB RID: 22251 RVA: 0x0012FD9F File Offset: 0x0012DF9F
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return IgnoreDeviceFilterElementCollection._properties;
			}
		}

		/// <summary>Adds a <see cref="T:System.Web.Configuration.IgnoreDeviceFilterElement" /> object to the collection.</summary>
		/// <param name="deviceFilter">The object to add to the collection.</param>
		// Token: 0x060056EC RID: 22252 RVA: 0x001179CC File Offset: 0x00115BCC
		public void Add(IgnoreDeviceFilterElement deviceFilter)
		{
			this.BaseAdd(deviceFilter);
		}

		/// <summary>Removes the specified <see cref="T:System.Web.Configuration.IgnoreDeviceFilterElement" /> object from the collection, by using its name.</summary>
		/// <param name="name">The name of the object to remove.</param>
		// Token: 0x060056ED RID: 22253 RVA: 0x001179D5 File Offset: 0x00115BD5
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		/// <summary>Removes the specified <see cref="T:System.Web.Configuration.IgnoreDeviceFilterElement" /> object from the collection.</summary>
		/// <param name="deviceFilter">The object to remove. </param>
		// Token: 0x060056EE RID: 22254 RVA: 0x001246C4 File Offset: 0x001228C4
		public void Remove(IgnoreDeviceFilterElement deviceFilter)
		{
			base.BaseRemove(this.GetElementKey(deviceFilter));
		}

		/// <summary>Removes the <see cref="T:System.Web.Configuration.IgnoreDeviceFilterElement" /> object from the collection at the specified index.</summary>
		/// <param name="index">The index of the object to remove.</param>
		// Token: 0x060056EF RID: 22255 RVA: 0x001179DE File Offset: 0x00115BDE
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		/// <summary>Gets the specified <see cref="T:System.Web.Configuration.IgnoreDeviceFilterElement" /> object from the collection by using its name.</summary>
		/// <param name="name">The name of the filter object to get. </param>
		/// <returns>The specified filter object.</returns>
		// Token: 0x17001921 RID: 6433
		public IgnoreDeviceFilterElement this[string name]
		{
			get
			{
				return (IgnoreDeviceFilterElement)base.BaseGet(name);
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.IgnoreDeviceFilterElement" /> object from the collection at the specified index.</summary>
		/// <param name="index">The index of the filter object to get.</param>
		/// <returns>The specified filter object.</returns>
		// Token: 0x17001922 RID: 6434
		public IgnoreDeviceFilterElement this[int index]
		{
			get
			{
				return (IgnoreDeviceFilterElement)base.BaseGet(index);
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

		/// <summary>Removes all the <see cref="T:System.Web.Configuration.IgnoreDeviceFilterElement" /> objects from the collection.</summary>
		// Token: 0x060056F3 RID: 22259 RVA: 0x001179FB File Offset: 0x00115BFB
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x060056F4 RID: 22260 RVA: 0x0012FDC2 File Offset: 0x0012DFC2
		protected override ConfigurationElement CreateNewElement()
		{
			return new IgnoreDeviceFilterElement();
		}

		// Token: 0x060056F5 RID: 22261 RVA: 0x0012FDC9 File Offset: 0x0012DFC9
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((IgnoreDeviceFilterElement)element).Name;
		}

		// Token: 0x17001923 RID: 6435
		// (get) Token: 0x060056F6 RID: 22262 RVA: 0x0012FDD6 File Offset: 0x0012DFD6
		protected override string ElementName
		{
			get
			{
				return "filter";
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.IgnoreDeviceFilterElementCollection" /> type.</summary>
		/// <returns>The type of the collection.</returns>
		// Token: 0x17001924 RID: 6436
		// (get) Token: 0x060056F7 RID: 22263 RVA: 0x00007722 File Offset: 0x00005922
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.BasicMap;
			}
		}

		// Token: 0x04002E2F RID: 11823
		private static readonly ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
