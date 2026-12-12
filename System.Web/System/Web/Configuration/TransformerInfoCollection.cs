using System;
using System.Collections;
using System.Configuration;
using System.Web.UI.WebControls.WebParts;

namespace System.Web.Configuration
{
	/// <summary>Contains a collection of <see cref="T:System.Web.Configuration.TransformerInfo" /> objects. This class cannot be inherited.</summary>
	// Token: 0x02000763 RID: 1891
	[ConfigurationCollection(typeof(TransformerInfo))]
	public sealed class TransformerInfoCollection : ConfigurationElementCollection
	{
		// Token: 0x17001AB3 RID: 6835
		// (get) Token: 0x06005B26 RID: 23334 RVA: 0x0013C601 File Offset: 0x0013A801
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return TransformerInfoCollection._properties;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.Configuration.TagMapInfo" /> object at the specified index location.</summary>
		/// <param name="index">The index of a <see cref="T:System.Web.Configuration.TransformerInfo" /> object in the collection.</param>
		/// <returns>The <see cref="T:System.Web.Configuration.TransformerInfo" /> object at the specified index, or <see langword="null" /> if there is no object at that index.</returns>
		// Token: 0x17001AB4 RID: 6836
		public TransformerInfo this[int index]
		{
			get
			{
				return (TransformerInfo)base.BaseGet(index);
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

		/// <summary>Adds a <see cref="T:System.Web.Configuration.TransformerInfo" /> object to the collection.</summary>
		/// <param name="transformerInfo">A <see cref="T:System.Web.Configuration.TransformerInfo" /> object to add to the collection.</param>
		/// <exception cref="T:System.Configuration.ConfigurationException">The <see cref="T:System.Web.Configuration.TransformerInfo" /> object to add already exists in the collection.- or -The collection is read-only. </exception>
		// Token: 0x06005B29 RID: 23337 RVA: 0x001179CC File Offset: 0x00115BCC
		public void Add(TransformerInfo transformerInfo)
		{
			this.BaseAdd(transformerInfo);
		}

		/// <summary>Removes all <see cref="T:System.Web.Configuration.TransformerInfo" /> objects from the collection.</summary>
		// Token: 0x06005B2A RID: 23338 RVA: 0x001179FB File Offset: 0x00115BFB
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06005B2B RID: 23339 RVA: 0x0013C616 File Offset: 0x0013A816
		protected override ConfigurationElement CreateNewElement()
		{
			return new TransformerInfo();
		}

		/// <summary>Removes the <see cref="T:System.Web.Configuration.TransformerInfo" /> object with the passed <see cref="P:System.Web.Configuration.TransformerInfo.Name" /> property value from the collection.</summary>
		/// <param name="s">The name of a <see cref="T:System.Web.Configuration.TransformerInfo" /> object to remove from the collection.</param>
		// Token: 0x06005B2C RID: 23340 RVA: 0x001179D5 File Offset: 0x00115BD5
		public void Remove(string s)
		{
			base.BaseRemove(s);
		}

		/// <summary>Removes the <see cref="T:System.Web.Configuration.TransformerInfo" /> object from the collection at the passed index.</summary>
		/// <param name="index">The index of a <see cref="T:System.Web.Configuration.TransformerInfo" /> object to remove from the collection.</param>
		// Token: 0x06005B2D RID: 23341 RVA: 0x001179DE File Offset: 0x00115BDE
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x06005B2E RID: 23342 RVA: 0x0013C61D File Offset: 0x0013A81D
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((TransformerInfo)element).Name;
		}

		// Token: 0x06005B2F RID: 23343 RVA: 0x0013C62C File Offset: 0x0013A82C
		internal Hashtable GetTransformerEntries()
		{
			if (this._transformerEntries == null)
			{
				lock (this)
				{
					if (this._transformerEntries == null)
					{
						this._transformerEntries = new Hashtable(StringComparer.OrdinalIgnoreCase);
						foreach (object obj in this)
						{
							TransformerInfo transformerInfo = (TransformerInfo)obj;
							Type type = ConfigUtil.GetType(transformerInfo.Type, "type", transformerInfo);
							if (!type.IsSubclassOf(typeof(WebPartTransformer)))
							{
								throw new ConfigurationErrorsException(SR.GetString("Type_doesnt_inherit_from_type", new object[]
								{
									transformerInfo.Type,
									typeof(WebPartTransformer).FullName
								}), transformerInfo.ElementInformation.Properties["type"].Source, transformerInfo.ElementInformation.Properties["type"].LineNumber);
							}
							Type consumerType;
							Type providerType;
							try
							{
								consumerType = WebPartTransformerAttribute.GetConsumerType(type);
								providerType = WebPartTransformerAttribute.GetProviderType(type);
							}
							catch (Exception ex)
							{
								throw new ConfigurationErrorsException(SR.GetString("Transformer_attribute_error", new object[] { ex.Message }), ex, transformerInfo.ElementInformation.Properties["type"].Source, transformerInfo.ElementInformation.Properties["type"].LineNumber);
							}
							if (this._transformerEntries.Count != 0)
							{
								foreach (object obj2 in this._transformerEntries)
								{
									DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
									Type type2 = (Type)dictionaryEntry.Value;
									Type consumerType2 = WebPartTransformerAttribute.GetConsumerType(type2);
									Type providerType2 = WebPartTransformerAttribute.GetProviderType(type2);
									if (consumerType == consumerType2 && providerType == providerType2)
									{
										throw new ConfigurationErrorsException(SR.GetString("Transformer_types_already_added", new object[]
										{
											(string)dictionaryEntry.Key,
											transformerInfo.Name
										}), transformerInfo.ElementInformation.Properties["type"].Source, transformerInfo.ElementInformation.Properties["type"].LineNumber);
									}
								}
							}
							this._transformerEntries[transformerInfo.Name] = type;
						}
					}
				}
			}
			return this._transformerEntries;
		}

		// Token: 0x04003024 RID: 12324
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04003025 RID: 12325
		private Hashtable _transformerEntries;
	}
}
