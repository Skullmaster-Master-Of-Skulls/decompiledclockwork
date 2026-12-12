using System;
using System.Configuration;
using System.Web.Util;

namespace System.Web.Configuration
{
	/// <summary>Represents a collection of <see cref="T:System.Web.Configuration.UrlMapping" /> objects. This class cannot be inherited.</summary>
	// Token: 0x02000769 RID: 1897
	[ConfigurationCollection(typeof(UrlMapping))]
	public sealed class UrlMappingCollection : ConfigurationElementCollection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.UrlMappingCollection" /> class.</summary>
		// Token: 0x06005B6F RID: 23407 RVA: 0x00123C8D File Offset: 0x00121E8D
		public UrlMappingCollection()
			: base(StringComparer.OrdinalIgnoreCase)
		{
		}

		// Token: 0x17001AD2 RID: 6866
		// (get) Token: 0x06005B70 RID: 23408 RVA: 0x0013CF75 File Offset: 0x0013B175
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return UrlMappingCollection._properties;
			}
		}

		/// <summary>Gets an array of the keys for all of the configuration elements contained in the <see cref="T:System.Web.Configuration.UrlMappingCollection" />.</summary>
		/// <returns>An array of the keys for all of the <see cref="T:System.Web.Configuration.UrlMapping" /> objects contained in the <see cref="T:System.Web.Configuration.UrlMappingCollection" />.</returns>
		// Token: 0x17001AD3 RID: 6867
		// (get) Token: 0x06005B71 RID: 23409 RVA: 0x001246A9 File Offset: 0x001228A9
		public string[] AllKeys
		{
			get
			{
				return StringUtil.ObjectArrayToStringArray(base.BaseGetAllKeys());
			}
		}

		/// <summary>Gets the collection key of the specified element.</summary>
		/// <param name="index">The collection index of the element to get.</param>
		/// <returns>A string representing the value of the key. </returns>
		// Token: 0x06005B72 RID: 23410 RVA: 0x001246B6 File Offset: 0x001228B6
		public string GetKey(int index)
		{
			return (string)base.BaseGetKey(index);
		}

		/// <summary>Adds the specified <see cref="T:System.Web.Configuration.UrlMapping" /> to the collection.</summary>
		/// <param name="urlMapping">The <see cref="T:System.Web.Configuration.UrlMapping" /> object to add to the collection.</param>
		// Token: 0x06005B73 RID: 23411 RVA: 0x001179CC File Offset: 0x00115BCC
		public void Add(UrlMapping urlMapping)
		{
			this.BaseAdd(urlMapping);
		}

		/// <summary>Removes the <see cref="T:System.Web.Configuration.UrlMapping" /> object with the specified name from the collection.</summary>
		/// <param name="name">The name of the <see cref="T:System.Web.Configuration.UrlMapping" /> object to remove from the collection.</param>
		// Token: 0x06005B74 RID: 23412 RVA: 0x001179D5 File Offset: 0x00115BD5
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		/// <summary>Removes the specified <see cref="T:System.Web.Configuration.UrlMapping" /> object from the collection.</summary>
		/// <param name="urlMapping">The <see cref="T:System.Web.Configuration.UrlMapping" /> object to remove from the collection.</param>
		// Token: 0x06005B75 RID: 23413 RVA: 0x001246C4 File Offset: 0x001228C4
		public void Remove(UrlMapping urlMapping)
		{
			base.BaseRemove(this.GetElementKey(urlMapping));
		}

		/// <summary>Removes the <see cref="T:System.Web.Configuration.UrlMapping" /> object with the specified index from the collection.</summary>
		/// <param name="index">The collection index of the <see cref="T:System.Web.Configuration.UrlMapping" /> object to remove.</param>
		// Token: 0x06005B76 RID: 23414 RVA: 0x001179DE File Offset: 0x00115BDE
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.UrlMapping" /> object with the specified name.</summary>
		/// <param name="name">The name of the collection object.</param>
		/// <returns>The collection object that has the specified name.</returns>
		// Token: 0x17001AD4 RID: 6868
		public UrlMapping this[string name]
		{
			get
			{
				return (UrlMapping)base.BaseGet(name);
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.Configuration.UrlMapping" /> object at the specified index.</summary>
		/// <param name="index">The index of the object to get.</param>
		/// <returns>The object at the specified index.</returns>
		// Token: 0x17001AD5 RID: 6869
		public UrlMapping this[int index]
		{
			get
			{
				return (UrlMapping)base.BaseGet(index);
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

		/// <summary>Removes all the <see cref="T:System.Web.Configuration.UrlMapping" /> objects from the collection.</summary>
		// Token: 0x06005B7A RID: 23418 RVA: 0x001179FB File Offset: 0x00115BFB
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06005B7B RID: 23419 RVA: 0x0013CF98 File Offset: 0x0013B198
		protected override ConfigurationElement CreateNewElement()
		{
			return new UrlMapping();
		}

		// Token: 0x06005B7C RID: 23420 RVA: 0x0013CF9F File Offset: 0x0013B19F
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((UrlMapping)element).Url;
		}

		// Token: 0x04003037 RID: 12343
		private static readonly ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
