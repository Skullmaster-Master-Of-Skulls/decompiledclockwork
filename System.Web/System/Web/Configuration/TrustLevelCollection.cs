using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Contains a collection of <see cref="T:System.Web.Configuration.TrustLevel" /> objects. This class cannot be inherited.</summary>
	// Token: 0x02000765 RID: 1893
	[ConfigurationCollection(typeof(TrustLevel), AddItemName = "trustLevel", CollectionType = ConfigurationElementCollectionType.BasicMap)]
	public sealed class TrustLevelCollection : ConfigurationElementCollection
	{
		// Token: 0x17001ABA RID: 6842
		// (get) Token: 0x06005B3D RID: 23357 RVA: 0x0013CB58 File Offset: 0x0013AD58
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return TrustLevelCollection._properties;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.Configuration.TrustLevel" /> item at the specified index within the <see cref="T:System.Web.Configuration.TrustLevelCollection" /> object.</summary>
		/// <param name="index">The numeric index of the <see cref="T:System.Web.Configuration.TrustLevel" />.</param>
		/// <returns>A <see cref="T:System.Web.Configuration.TrustLevel" /> at the specified index.</returns>
		// Token: 0x17001ABB RID: 6843
		public TrustLevel this[int index]
		{
			get
			{
				return (TrustLevel)base.BaseGet(index);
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

		/// <summary>Gets the <see cref="T:System.Web.Configuration.TrustLevel" /> object at the specified index.</summary>
		/// <param name="key">The index of the <see cref="T:System.Web.Configuration.TrustLevel" />.</param>
		/// <returns>A <see cref="T:System.Web.Configuration.TrustLevel" /> that exists at the specified index of the <see cref="T:System.Web.Configuration.TrustLevelCollection" />.</returns>
		// Token: 0x17001ABC RID: 6844
		public TrustLevel this[string key]
		{
			get
			{
				return (TrustLevel)base.BaseGet(key);
			}
		}

		// Token: 0x06005B41 RID: 23361 RVA: 0x0013CB7B File Offset: 0x0013AD7B
		protected override ConfigurationElement CreateNewElement()
		{
			return new TrustLevel();
		}

		// Token: 0x06005B42 RID: 23362 RVA: 0x0013CB82 File Offset: 0x0013AD82
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((TrustLevel)element).Name;
		}

		// Token: 0x17001ABD RID: 6845
		// (get) Token: 0x06005B43 RID: 23363 RVA: 0x0013CB8F File Offset: 0x0013AD8F
		protected override string ElementName
		{
			get
			{
				return "trustLevel";
			}
		}

		// Token: 0x17001ABE RID: 6846
		// (get) Token: 0x06005B44 RID: 23364 RVA: 0x000097B7 File Offset: 0x000079B7
		protected override bool ThrowOnDuplicate
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets the type of the <see cref="T:System.Web.Configuration.TrustLevelCollection" /> object.</summary>
		/// <returns>A value from the <see cref="T:System.Configuration.ConfigurationElementCollectionType" /> enumeration representing the type of the collection.</returns>
		// Token: 0x17001ABF RID: 6847
		// (get) Token: 0x06005B45 RID: 23365 RVA: 0x00007722 File Offset: 0x00005922
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.BasicMap;
			}
		}

		// Token: 0x06005B46 RID: 23366 RVA: 0x0013CB98 File Offset: 0x0013AD98
		protected override bool IsElementName(string elementname)
		{
			bool flag = false;
			if (elementname == "trustLevel")
			{
				flag = true;
			}
			return flag;
		}

		/// <summary>Adds a <see cref="T:System.Web.Configuration.TrustLevel" /> object to the collection.</summary>
		/// <param name="trustLevel">The <see cref="T:System.Web.Configuration.TrustLevel" /> to add to the collection.</param>
		// Token: 0x06005B47 RID: 23367 RVA: 0x001179CC File Offset: 0x00115BCC
		public void Add(TrustLevel trustLevel)
		{
			this.BaseAdd(trustLevel);
		}

		/// <summary>Removes all <see cref="T:System.Web.Configuration.TrustLevel" /> objects from the collection.</summary>
		// Token: 0x06005B48 RID: 23368 RVA: 0x001179FB File Offset: 0x00115BFB
		public void Clear()
		{
			base.BaseClear();
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.TrustLevel" /> object at the specified index.</summary>
		/// <param name="index">The index of the <see cref="T:System.Web.Configuration.TrustLevelCollection" />.</param>
		/// <returns>The <see cref="T:System.Web.Configuration.TrustLevel" /> at the specified index.</returns>
		// Token: 0x06005B49 RID: 23369 RVA: 0x0013CB5F File Offset: 0x0013AD5F
		public TrustLevel Get(int index)
		{
			return (TrustLevel)base.BaseGet(index);
		}

		/// <summary>Removes a <see cref="T:System.Web.Configuration.TrustLevel" /> object at the specified index location from the <see cref="T:System.Web.Configuration.TrustLevelCollection" /> object.</summary>
		/// <param name="index">The index location of the <see cref="T:System.Web.Configuration.TrustLevel" /> to remove from the <see cref="T:System.Web.Configuration.TrustLevelCollection" />.</param>
		// Token: 0x06005B4A RID: 23370 RVA: 0x001179DE File Offset: 0x00115BDE
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		/// <summary>Removes a <see cref="T:System.Web.Configuration.TrustLevel" /> object from the <see cref="T:System.Web.Configuration.TrustLevelCollection" /> object.</summary>
		/// <param name="trustLevel">The <see cref="T:System.Web.Configuration.TrustLevel" /> to remove from the <see cref="T:System.Web.Configuration.TrustLevelCollection" />.</param>
		// Token: 0x06005B4B RID: 23371 RVA: 0x001246C4 File Offset: 0x001228C4
		public void Remove(TrustLevel trustLevel)
		{
			base.BaseRemove(this.GetElementKey(trustLevel));
		}

		/// <summary>Adds the specified <see cref="T:System.Web.Configuration.TrustLevel" /> object to the <see cref="T:System.Web.Configuration.TrustLevelCollection" /> object at the specified index.</summary>
		/// <param name="index">The index location of the <see cref="T:System.Web.Configuration.TrustLevel" /> to be set within the <see cref="T:System.Web.Configuration.TrustLevelCollection" />.</param>
		/// <param name="trustLevel">The <see cref="T:System.Web.Configuration.TrustLevel" /> to be set within the <see cref="T:System.Web.Configuration.TrustLevelCollection" />.</param>
		// Token: 0x06005B4C RID: 23372 RVA: 0x00118A3E File Offset: 0x00116C3E
		public void Set(int index, TrustLevel trustLevel)
		{
			this.BaseAdd(index, trustLevel);
		}

		// Token: 0x0400302B RID: 12331
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
