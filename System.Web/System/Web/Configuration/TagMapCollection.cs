using System;
using System.Collections;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Contains a collection of <see cref="T:System.Web.Configuration.TagMapInfo" /> objects. </summary>
	// Token: 0x0200075B RID: 1883
	[ConfigurationCollection(typeof(TagMapInfo))]
	public sealed class TagMapCollection : ConfigurationElementCollection
	{
		// Token: 0x17001A96 RID: 6806
		// (get) Token: 0x06005AD6 RID: 23254 RVA: 0x0013BADE File Offset: 0x00139CDE
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return TagMapCollection._properties;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.Configuration.TagMapInfo" /> object at the specified index location.</summary>
		/// <param name="index">The index of a <see cref="T:System.Web.Configuration.TagMapInfo" /> object in the collection.</param>
		/// <returns>The <see cref="T:System.Web.Configuration.TagMapInfo" /> object at the specified index, or <see langword="null" /> if there is no object at that index.</returns>
		// Token: 0x17001A97 RID: 6807
		public TagMapInfo this[int index]
		{
			get
			{
				return (TagMapInfo)base.BaseGet(index);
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

		/// <summary>Adds a <see cref="T:System.Web.Configuration.TagMapInfo" /> object to the collection.</summary>
		/// <param name="tagMapInformation">A <see cref="T:System.Web.Configuration.TagMapInfo" /> object to add to the collection.</param>
		/// <exception cref="T:System.Configuration.ConfigurationException">The <see cref="T:System.Web.Configuration.TagMapInfo" /> object to add already exists in the collection.- or -The collection is read-only. </exception>
		// Token: 0x06005AD9 RID: 23257 RVA: 0x001179CC File Offset: 0x00115BCC
		public void Add(TagMapInfo tagMapInformation)
		{
			this.BaseAdd(tagMapInformation);
		}

		/// <summary>Removes the specified object from the collection.</summary>
		/// <param name="tagMapInformation">A <see cref="T:System.Web.Configuration.TagMapInfo" /> object in the collection.</param>
		// Token: 0x06005ADA RID: 23258 RVA: 0x001246C4 File Offset: 0x001228C4
		public void Remove(TagMapInfo tagMapInformation)
		{
			base.BaseRemove(this.GetElementKey(tagMapInformation));
		}

		/// <summary>Clears all object from the collection.</summary>
		// Token: 0x06005ADB RID: 23259 RVA: 0x001179FB File Offset: 0x00115BFB
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06005ADC RID: 23260 RVA: 0x0013BAF3 File Offset: 0x00139CF3
		protected override ConfigurationElement CreateNewElement()
		{
			return new TagMapInfo();
		}

		// Token: 0x06005ADD RID: 23261 RVA: 0x0013BAFA File Offset: 0x00139CFA
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((TagMapInfo)element).TagType;
		}

		// Token: 0x17001A98 RID: 6808
		// (get) Token: 0x06005ADE RID: 23262 RVA: 0x0013BB08 File Offset: 0x00139D08
		internal Hashtable TagTypeMappingInternal
		{
			get
			{
				if (this._tagMappings == null)
				{
					lock (this)
					{
						if (this._tagMappings == null)
						{
							Hashtable hashtable = new Hashtable(StringComparer.OrdinalIgnoreCase);
							foreach (object obj in this)
							{
								TagMapInfo tagMapInfo = (TagMapInfo)obj;
								Type type = ConfigUtil.GetType(tagMapInfo.TagType, "tagType", tagMapInfo);
								Type type2 = ConfigUtil.GetType(tagMapInfo.MappedTagType, "mappedTagType", tagMapInfo);
								if (!type.IsAssignableFrom(type2))
								{
									throw new ConfigurationErrorsException(SR.GetString("Mapped_type_must_inherit", new object[] { tagMapInfo.MappedTagType, tagMapInfo.TagType }), tagMapInfo.ElementInformation.Properties["mappedTagType"].Source, tagMapInfo.ElementInformation.Properties["mappedTagType"].LineNumber);
								}
								hashtable[type] = type2;
							}
							this._tagMappings = hashtable;
						}
					}
				}
				return this._tagMappings;
			}
		}

		// Token: 0x04003006 RID: 12294
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04003007 RID: 12295
		private Hashtable _tagMappings;
	}
}
