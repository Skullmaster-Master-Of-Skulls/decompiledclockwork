using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Contains a collection of <see cref="T:System.Web.Configuration.TagPrefixInfo" /> objects.</summary>
	// Token: 0x0200075D RID: 1885
	[ConfigurationCollection(typeof(TagPrefixInfo), AddItemName = "add", CollectionType = ConfigurationElementCollectionType.BasicMap)]
	public sealed class TagPrefixCollection : ConfigurationElementCollection
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Web.Configuration.TagPrefixCollection" /> class.</summary>
		// Token: 0x06005AEC RID: 23276 RVA: 0x00123C8D File Offset: 0x00121E8D
		public TagPrefixCollection()
			: base(StringComparer.OrdinalIgnoreCase)
		{
		}

		// Token: 0x17001A9C RID: 6812
		// (get) Token: 0x06005AED RID: 23277 RVA: 0x0013BE13 File Offset: 0x0013A013
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return TagPrefixCollection._properties;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.Configuration.TagPrefixInfo" /> object at the specified index location.</summary>
		/// <param name="index">The index of a <see cref="T:System.Web.Configuration.TagPrefixInfo" /> object in the collection.</param>
		/// <returns>The <see cref="T:System.Web.Configuration.TagPrefixInfo" /> object at the specified index, or <see langword="null" /> if there is no object at that index.</returns>
		// Token: 0x17001A9D RID: 6813
		public TagPrefixInfo this[int index]
		{
			get
			{
				return (TagPrefixInfo)base.BaseGet(index);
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

		/// <summary>Gets the type of the configuration collection.</summary>
		/// <returns>The <see cref="T:System.Configuration.ConfigurationElementCollectionType" /> object of the collection.</returns>
		// Token: 0x17001A9E RID: 6814
		// (get) Token: 0x06005AF0 RID: 23280 RVA: 0x00007722 File Offset: 0x00005922
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.BasicMap;
			}
		}

		// Token: 0x17001A9F RID: 6815
		// (get) Token: 0x06005AF1 RID: 23281 RVA: 0x00007722 File Offset: 0x00005922
		protected override bool ThrowOnDuplicate
		{
			get
			{
				return false;
			}
		}

		/// <summary>Adds a <see cref="T:System.Web.Configuration.TagPrefixInfo" /> object to the collection.</summary>
		/// <param name="tagPrefixInformation">The <see cref="T:System.Web.Configuration.TagPrefixInfo" /> object to add to the collection.</param>
		/// <exception cref="T:System.Configuration.ConfigurationException">The <see cref="T:System.Web.Configuration.TagPrefixInfo" /> object to add already exists in the collection.- or -The collection is read-only. </exception>
		// Token: 0x06005AF2 RID: 23282 RVA: 0x001179CC File Offset: 0x00115BCC
		public void Add(TagPrefixInfo tagPrefixInformation)
		{
			this.BaseAdd(tagPrefixInformation);
		}

		/// <summary>Removes the specified object from the collection.</summary>
		/// <param name="tagPrefixInformation">A <see cref="T:System.Web.Configuration.TagPrefixInfo" /> object in the collection.</param>
		// Token: 0x06005AF3 RID: 23283 RVA: 0x001246C4 File Offset: 0x001228C4
		public void Remove(TagPrefixInfo tagPrefixInformation)
		{
			base.BaseRemove(this.GetElementKey(tagPrefixInformation));
		}

		/// <summary>Clears all object from the collection.</summary>
		// Token: 0x06005AF4 RID: 23284 RVA: 0x001179FB File Offset: 0x00115BFB
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06005AF5 RID: 23285 RVA: 0x0013BE28 File Offset: 0x0013A028
		protected override ConfigurationElement CreateNewElement()
		{
			return new TagPrefixInfo();
		}

		// Token: 0x17001AA0 RID: 6816
		// (get) Token: 0x06005AF6 RID: 23286 RVA: 0x00124960 File Offset: 0x00122B60
		protected override string ElementName
		{
			get
			{
				return "add";
			}
		}

		// Token: 0x06005AF7 RID: 23287 RVA: 0x0013BE30 File Offset: 0x0013A030
		protected override object GetElementKey(ConfigurationElement element)
		{
			TagPrefixInfo tagPrefixInfo = (TagPrefixInfo)element;
			if (string.IsNullOrEmpty(tagPrefixInfo.TagName))
			{
				return string.Concat(new string[]
				{
					tagPrefixInfo.TagPrefix,
					":",
					tagPrefixInfo.Namespace,
					":",
					string.IsNullOrEmpty(tagPrefixInfo.Assembly) ? string.Empty : tagPrefixInfo.Assembly
				});
			}
			return tagPrefixInfo.TagPrefix + ":" + tagPrefixInfo.TagName;
		}

		// Token: 0x0400300B RID: 12299
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
