using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Represents a collection of <see cref="T:System.Web.Configuration.HttpModuleAction" /> objects. This class cannot be inherited.</summary>
	// Token: 0x020006FC RID: 1788
	[ConfigurationCollection(typeof(HttpModuleAction))]
	public sealed class HttpModuleActionCollection : ConfigurationElementCollection
	{
		// Token: 0x170018F0 RID: 6384
		// (get) Token: 0x06005654 RID: 22100 RVA: 0x0012E4BA File Offset: 0x0012C6BA
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return HttpModuleActionCollection._properties;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.HttpModuleActionCollection" /> class.</summary>
		// Token: 0x06005655 RID: 22101 RVA: 0x00123C8D File Offset: 0x00121E8D
		public HttpModuleActionCollection()
			: base(StringComparer.OrdinalIgnoreCase)
		{
		}

		/// <summary>Gets or sets an item in this collection.</summary>
		/// <param name="index">Module collection index.</param>
		/// <returns>The item at the specified <paramref name="index" />.</returns>
		// Token: 0x170018F1 RID: 6385
		public HttpModuleAction this[int index]
		{
			get
			{
				return (HttpModuleAction)base.BaseGet(index);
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

		/// <summary>Gets the collection index of the specified <see cref="T:System.Web.Configuration.HttpModuleAction" /> module.</summary>
		/// <param name="action">The <see cref="T:System.Web.Configuration.HttpModuleAction" /> module for which to get the collection index.</param>
		/// <returns>The collection index value for the specified module.</returns>
		// Token: 0x06005658 RID: 22104 RVA: 0x0012E058 File Offset: 0x0012C258
		public int IndexOf(HttpModuleAction action)
		{
			return base.BaseIndexOf(action);
		}

		/// <summary>Adds an <see cref="T:System.Web.Configuration.HttpModuleAction" /> object to the collection.</summary>
		/// <param name="httpModule">The <see cref="T:System.Web.Configuration.HttpModuleAction" /> module to add to the collection.</param>
		/// <exception cref="T:System.Configuration.ConfigurationException">An attempt was made to add an <see cref="T:System.Web.Configuration.HttpModuleAction" /> object that already exists in the collection. </exception>
		// Token: 0x06005659 RID: 22105 RVA: 0x001179CC File Offset: 0x00115BCC
		public void Add(HttpModuleAction httpModule)
		{
			this.BaseAdd(httpModule);
		}

		/// <summary>Removes an <see cref="T:System.Web.Configuration.HttpModuleAction" /> object from the collection.</summary>
		/// <param name="action">The <see cref="T:System.Web.Configuration.HttpModuleAction" /> module to remove.</param>
		/// <exception cref="T:System.Configuration.ConfigurationException">The passed <see cref="T:System.Web.Configuration.HttpModuleAction" /> object does not exist in the collection, the element has already been removed, or the collection is read-only.</exception>
		// Token: 0x0600565A RID: 22106 RVA: 0x0012E4CF File Offset: 0x0012C6CF
		public void Remove(HttpModuleAction action)
		{
			base.BaseRemove(action.Key);
		}

		/// <summary>Removes an <see cref="T:System.Web.Configuration.HttpModuleAction" /> object from the collection.</summary>
		/// <param name="name">The key that identifies the <see cref="T:System.Web.Configuration.HttpModuleAction" /> object to remove from the collection.</param>
		/// <exception cref="T:System.Configuration.ConfigurationException">There is no <see cref="T:System.Web.Configuration.HttpModuleAction" /> object with the specified key in the collection, the element has already been removed, or the collection is read-only.</exception>
		// Token: 0x0600565B RID: 22107 RVA: 0x001179D5 File Offset: 0x00115BD5
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		/// <summary>Removes an <see cref="T:System.Web.Configuration.HttpModuleAction" /> module at the specified index from the collection.</summary>
		/// <param name="index">The index of the <see cref="T:System.Web.Configuration.HttpModuleAction" /> module to remove.</param>
		/// <exception cref="T:System.Configuration.ConfigurationException">There is no <see cref="T:System.Web.Configuration.HttpModuleAction" /> object at the specified index in the collection, the element has already been removed, or the collection is read-only.</exception>
		// Token: 0x0600565C RID: 22108 RVA: 0x001179DE File Offset: 0x00115BDE
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x0600565D RID: 22109 RVA: 0x0012E4DD File Offset: 0x0012C6DD
		protected override ConfigurationElement CreateNewElement()
		{
			return new HttpModuleAction();
		}

		// Token: 0x0600565E RID: 22110 RVA: 0x0012E4E4 File Offset: 0x0012C6E4
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((HttpModuleAction)element).Key;
		}

		// Token: 0x0600565F RID: 22111 RVA: 0x0012E4F4 File Offset: 0x0012C6F4
		protected override bool IsElementRemovable(ConfigurationElement element)
		{
			HttpModuleAction httpModuleAction = (HttpModuleAction)element;
			if (base.BaseIndexOf(httpModuleAction) != -1)
			{
				return true;
			}
			if (HttpModuleAction.IsSpecialModuleName(httpModuleAction.Name))
			{
				throw new ConfigurationErrorsException(SR.GetString("Special_module_cannot_be_removed_manually", new object[] { httpModuleAction.Name }), httpModuleAction.FileName, httpModuleAction.LineNumber);
			}
			throw new ConfigurationErrorsException(SR.GetString("Module_not_in_app", new object[] { httpModuleAction.Name }), httpModuleAction.FileName, httpModuleAction.LineNumber);
		}

		/// <summary>Removes all <see cref="T:System.Web.Configuration.HttpModuleAction" /> objects from the collection.</summary>
		// Token: 0x06005660 RID: 22112 RVA: 0x001179FB File Offset: 0x00115BFB
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x04002DD6 RID: 11734
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
