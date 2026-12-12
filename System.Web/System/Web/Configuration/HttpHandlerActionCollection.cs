using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Represents a collection of <see cref="T:System.Web.Configuration.HttpHandlerAction" /> elements. This class cannot be inherited.</summary>
	// Token: 0x020006F9 RID: 1785
	[ConfigurationCollection(typeof(HttpHandlerAction), CollectionType = ConfigurationElementCollectionType.AddRemoveClearMapAlternate)]
	public sealed class HttpHandlerActionCollection : ConfigurationElementCollection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.HttpHandlerActionCollection" /> class.</summary>
		// Token: 0x0600562F RID: 22063 RVA: 0x00123C8D File Offset: 0x00121E8D
		public HttpHandlerActionCollection()
			: base(StringComparer.OrdinalIgnoreCase)
		{
		}

		// Token: 0x170018E2 RID: 6370
		// (get) Token: 0x06005630 RID: 22064 RVA: 0x0012E040 File Offset: 0x0012C240
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return HttpHandlerActionCollection._properties;
			}
		}

		/// <summary>Gets the type of <see cref="T:System.Web.Configuration.HttpHandlerActionCollection" />.</summary>
		/// <returns>The <see cref="T:System.Configuration.ConfigurationElementCollectionType" /> of this collection.</returns>
		// Token: 0x170018E3 RID: 6371
		// (get) Token: 0x06005631 RID: 22065 RVA: 0x0012E047 File Offset: 0x0012C247
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.AddRemoveClearMapAlternate;
			}
		}

		// Token: 0x170018E4 RID: 6372
		// (get) Token: 0x06005632 RID: 22066 RVA: 0x00007722 File Offset: 0x00005922
		protected override bool ThrowOnDuplicate
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets or sets an item in this collection.</summary>
		/// <param name="index">The item index.</param>
		/// <returns>The <see cref="T:System.Web.Configuration.HttpHandlerAction" /> object selected.</returns>
		// Token: 0x170018E5 RID: 6373
		public HttpHandlerAction this[int index]
		{
			get
			{
				return (HttpHandlerAction)base.BaseGet(index);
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

		/// <summary>Gets the collection index of the specified <see cref="T:System.Web.Configuration.HttpHandlerAction" /> object.</summary>
		/// <param name="action">The <see cref="T:System.Web.Configuration.HttpHandlerAction" /> object for which to get the collection index. </param>
		/// <returns>The collection index value.</returns>
		// Token: 0x06005635 RID: 22069 RVA: 0x0012E058 File Offset: 0x0012C258
		public int IndexOf(HttpHandlerAction action)
		{
			return base.BaseIndexOf(action);
		}

		/// <summary>Adds an <see cref="T:System.Web.Configuration.HttpHandlerAction" /> object to the collection.</summary>
		/// <param name="httpHandlerAction">The <see cref="T:System.Web.Configuration.HttpHandlerAction" /> object to add to the collection. </param>
		/// <exception cref="T:System.Configuration.ConfigurationException">The <see cref="T:System.Web.Configuration.HttpHandlerAction" /> object to add already exists in the collection or the collection is read-only.</exception>
		// Token: 0x06005636 RID: 22070 RVA: 0x001267E2 File Offset: 0x001249E2
		public void Add(HttpHandlerAction httpHandlerAction)
		{
			base.BaseAdd(httpHandlerAction, false);
		}

		/// <summary>Removes an <see cref="T:System.Web.Configuration.HttpHandlerAction" /> object from the collection.</summary>
		/// <param name="action">The <see cref="T:System.Web.Configuration.HttpHandlerAction" /> object to remove. </param>
		/// <exception cref="T:System.Configuration.ConfigurationException">The passed <see cref="T:System.Web.Configuration.HttpHandlerAction" /> object does not exist in the collection, the element has already been removed, or the collection is read-only.</exception>
		// Token: 0x06005637 RID: 22071 RVA: 0x0012E061 File Offset: 0x0012C261
		public void Remove(HttpHandlerAction action)
		{
			base.BaseRemove(action.Key);
		}

		/// <summary>Removes an <see cref="T:System.Web.Configuration.HttpHandlerAction" /> object at the specified index location from the collection.</summary>
		/// <param name="index">The collection index of the object to remove.</param>
		/// <exception cref="T:System.Configuration.ConfigurationException">There is no <see cref="T:System.Web.Configuration.HttpHandlerAction" /> object at the specified index in the collection, the element has already been removed, or the collection is read-only.</exception>
		// Token: 0x06005638 RID: 22072 RVA: 0x001179DE File Offset: 0x00115BDE
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		/// <summary>Removes an <see cref="T:System.Web.Configuration.HttpHandlerAction" /> object with the specified <see cref="P:System.Web.Configuration.HttpHandlerAction.Verb" /> and <see cref="P:System.Web.Configuration.HttpHandlerAction.Path" /> properties from the collection.</summary>
		/// <param name="verb">The <see cref="P:System.Web.Configuration.HttpHandlerAction.Verb" /> property value that belongs to the handler to remove.</param>
		/// <param name="path">The <see cref="P:System.Web.Configuration.HttpHandlerAction.Path" /> property value that belongs to the handler to remove.</param>
		/// <exception cref="T:System.Configuration.ConfigurationException">There is no <see cref="T:System.Web.Configuration.HttpHandlerAction" /> object with the specified key in the collection, the element has already been removed, or the collection is read-only.</exception>
		// Token: 0x06005639 RID: 22073 RVA: 0x0012E06F File Offset: 0x0012C26F
		public void Remove(string verb, string path)
		{
			base.BaseRemove("verb=" + verb + " | path=" + path);
		}

		// Token: 0x0600563A RID: 22074 RVA: 0x0012E088 File Offset: 0x0012C288
		protected override ConfigurationElement CreateNewElement()
		{
			return new HttpHandlerAction();
		}

		// Token: 0x0600563B RID: 22075 RVA: 0x0012E08F File Offset: 0x0012C28F
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((HttpHandlerAction)element).Key;
		}

		/// <summary>Removes all <see cref="T:System.Web.Configuration.HttpHandlerAction" /> objects from the collection.</summary>
		// Token: 0x0600563C RID: 22076 RVA: 0x001179FB File Offset: 0x00115BFB
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x04002DCD RID: 11725
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
