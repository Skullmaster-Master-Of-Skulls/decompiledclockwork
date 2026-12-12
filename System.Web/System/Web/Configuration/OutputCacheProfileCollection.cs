using System;
using System.Configuration;
using System.Web.Util;

namespace System.Web.Configuration
{
	/// <summary>Represents a collection of <see cref="T:System.Web.Configuration.OutputCacheProfile" /> objects. This class cannot be inherited.</summary>
	// Token: 0x0200071F RID: 1823
	[ConfigurationCollection(typeof(OutputCacheProfile))]
	public sealed class OutputCacheProfileCollection : ConfigurationElementCollection
	{
		// Token: 0x1700194F RID: 6479
		// (get) Token: 0x060057C4 RID: 22468 RVA: 0x001333BD File Offset: 0x001315BD
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return OutputCacheProfileCollection._properties;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.OutputCacheProfileCollection" /> class.</summary>
		// Token: 0x060057C5 RID: 22469 RVA: 0x00123C8D File Offset: 0x00121E8D
		public OutputCacheProfileCollection()
			: base(StringComparer.OrdinalIgnoreCase)
		{
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.OutputCacheProfileCollection" /> keys.</summary>
		/// <returns>The <see langword="string" /> array containing the collection keys.</returns>
		// Token: 0x17001950 RID: 6480
		// (get) Token: 0x060057C6 RID: 22470 RVA: 0x001246A9 File Offset: 0x001228A9
		public string[] AllKeys
		{
			get
			{
				return StringUtil.ObjectArrayToStringArray(base.BaseGetAllKeys());
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.OutputCacheProfile" /> with the specified name.</summary>
		/// <param name="name">The name of the <see cref="T:System.Web.Configuration.OutputCacheProfile" /> object.</param>
		/// <returns>The <see cref="T:System.Web.Configuration.OutputCacheProfile" /> with the specified name.</returns>
		// Token: 0x17001951 RID: 6481
		public OutputCacheProfile this[string name]
		{
			get
			{
				return (OutputCacheProfile)base.BaseGet(name);
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.Configuration.OutputCacheProfile" /> object at the specified index.</summary>
		/// <param name="index">The collection index of the <see cref="T:System.Web.Configuration.OutputCacheProfile" /> object </param>
		/// <returns>The <see cref="T:System.Web.Configuration.OutputCacheProfile" /> at the specified index.</returns>
		// Token: 0x17001952 RID: 6482
		public OutputCacheProfile this[int index]
		{
			get
			{
				return (OutputCacheProfile)base.BaseGet(index);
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

		// Token: 0x060057CA RID: 22474 RVA: 0x001333E0 File Offset: 0x001315E0
		protected override ConfigurationElement CreateNewElement()
		{
			return new OutputCacheProfile();
		}

		// Token: 0x060057CB RID: 22475 RVA: 0x001333E7 File Offset: 0x001315E7
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((OutputCacheProfile)element).Name;
		}

		/// <summary>Adds a <see cref="T:System.Web.Configuration.OutputCacheProfile" /> object to the collection.</summary>
		/// <param name="name">The name of the <see cref="T:System.Web.Configuration.OutputCacheProfile" /> object to add to the collection.</param>
		/// <exception cref="T:System.Configuration.ConfigurationException">The <see cref="T:System.Web.Configuration.OutputCacheProfile" /> object already exists in the collection or the collection is read only.</exception>
		// Token: 0x060057CC RID: 22476 RVA: 0x001179CC File Offset: 0x00115BCC
		public void Add(OutputCacheProfile name)
		{
			this.BaseAdd(name);
		}

		/// <summary>Removes all the  <see cref="T:System.Web.Configuration.OutputCacheProfile" /> objects from the collection.</summary>
		/// <exception cref="T:System.Configuration.ConfigurationException">The collection is read only.</exception>
		// Token: 0x060057CD RID: 22477 RVA: 0x001179FB File Offset: 0x00115BFB
		public void Clear()
		{
			base.BaseClear();
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.OutputCacheProfile" /> element at the specified index.</summary>
		/// <param name="index">The index of the <see cref="T:System.Web.Configuration.OutputCacheProfileCollection" /> element. </param>
		/// <returns>The <see cref="T:System.Web.Configuration.OutputCacheProfile" /> element at the specified index.</returns>
		// Token: 0x060057CE RID: 22478 RVA: 0x001333D2 File Offset: 0x001315D2
		public OutputCacheProfile Get(int index)
		{
			return (OutputCacheProfile)base.BaseGet(index);
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.OutputCacheProfile" /> element with the specified name.</summary>
		/// <param name="name">The name of the <see cref="T:System.Web.Configuration.OutputCacheProfileCollection" /> element.</param>
		/// <returns>The <see cref="T:System.Web.Configuration.OutputCacheProfile" /> element with the specified name.</returns>
		// Token: 0x060057CF RID: 22479 RVA: 0x001333C4 File Offset: 0x001315C4
		public OutputCacheProfile Get(string name)
		{
			return (OutputCacheProfile)base.BaseGet(name);
		}

		/// <summary>Gets the key at the specified <see cref="T:System.Web.Configuration.OutputCacheProfileCollection" /> index.</summary>
		/// <param name="index">The <see cref="T:System.Web.Configuration.OutputCacheProfileCollection" /> index of the key. </param>
		/// <returns>The key with the specified <see cref="T:System.Web.Configuration.OutputCacheProfileCollection" /> index.</returns>
		// Token: 0x060057D0 RID: 22480 RVA: 0x001246B6 File Offset: 0x001228B6
		public string GetKey(int index)
		{
			return (string)base.BaseGetKey(index);
		}

		/// <summary>Removes the <see cref="T:System.Web.Configuration.OutputCacheProfile" /> object with the specified name from the collection.</summary>
		/// <param name="name">The name of the <see cref="T:System.Web.Configuration.OutputCacheProfile" /> element to remove from the collection. </param>
		/// <exception cref="T:System.Configuration.ConfigurationException">There is no <see cref="T:System.Web.Configuration.OutputCacheProfile" /> object with the specified key in the collection, the element has already been removed, or the collection is read-only.</exception>
		// Token: 0x060057D1 RID: 22481 RVA: 0x001179D5 File Offset: 0x00115BD5
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		/// <summary>Removes the <see cref="T:System.Web.Configuration.OutputCacheProfile" /> object at the specified index from the collection.</summary>
		/// <param name="index">The index of the <see cref="T:System.Web.Configuration.OutputCacheProfile" /> element to remove from the collection.</param>
		/// <exception cref="T:System.Configuration.ConfigurationException">There is no <see cref="T:System.Web.Configuration.OutputCacheProfile" /> object with the specified key in the collection, the element has already been removed, or the collection is read-only.</exception>
		// Token: 0x060057D2 RID: 22482 RVA: 0x001179DE File Offset: 0x00115BDE
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		/// <summary>Sets the specified <see cref="T:System.Web.Configuration.OutputCacheProfile" /> object. </summary>
		/// <param name="user">The <see cref="T:System.Web.Configuration.OutputCacheProfileCollection" /> element to set.</param>
		/// <exception cref="T:System.Configuration.ConfigurationException">The <see cref="T:System.Web.Configuration.OutputCacheProfileCollection" /> is read-only.</exception>
		// Token: 0x060057D3 RID: 22483 RVA: 0x001267E2 File Offset: 0x001249E2
		public void Set(OutputCacheProfile user)
		{
			base.BaseAdd(user, false);
		}

		// Token: 0x04002EA0 RID: 11936
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
