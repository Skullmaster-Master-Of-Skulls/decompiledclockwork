using System;
using System.Configuration;
using System.Web.Util;

namespace System.Web.Configuration
{
	/// <summary>Represents a collection of <see cref="T:System.Web.Configuration.FormsAuthenticationUser" /> objects. This class cannot be inherited.</summary>
	// Token: 0x020006DF RID: 1759
	[ConfigurationCollection(typeof(FormsAuthenticationUser), AddItemName = "user", CollectionType = ConfigurationElementCollectionType.BasicMap)]
	public sealed class FormsAuthenticationUserCollection : ConfigurationElementCollection
	{
		/// <summary>Gets all the collection's keys.</summary>
		/// <returns>The <see langword="string" /> array containing the collection keys.</returns>
		// Token: 0x17001827 RID: 6183
		// (get) Token: 0x060054AB RID: 21675 RVA: 0x001246A9 File Offset: 0x001228A9
		public string[] AllKeys
		{
			get
			{
				return StringUtil.ObjectArrayToStringArray(base.BaseGetAllKeys());
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.FormsAuthenticationUser" /> with the specified name.</summary>
		/// <param name="name">The user's name. </param>
		/// <returns>A <see cref="T:System.Web.Configuration.FormsAuthenticationUser" /> object that contains the user name and password.</returns>
		// Token: 0x17001828 RID: 6184
		public FormsAuthenticationUser this[string name]
		{
			get
			{
				return (FormsAuthenticationUser)base.BaseGet(name);
			}
		}

		// Token: 0x17001829 RID: 6185
		// (get) Token: 0x060054AD RID: 21677 RVA: 0x0012842E File Offset: 0x0012662E
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return FormsAuthenticationUserCollection._properties;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.FormsAuthenticationUser" /> at the specified index.</summary>
		/// <param name="index">The collection user's index. </param>
		/// <returns>A <see cref="T:System.Web.Configuration.FormsAuthenticationUser" /> that contains the user name and password.</returns>
		// Token: 0x1700182A RID: 6186
		public FormsAuthenticationUser this[int index]
		{
			get
			{
				return (FormsAuthenticationUser)base.BaseGet(index);
			}
			set
			{
				this.BaseAdd(index, value);
			}
		}

		// Token: 0x060054B0 RID: 21680 RVA: 0x00128443 File Offset: 0x00126643
		protected override ConfigurationElement CreateNewElement()
		{
			return new FormsAuthenticationUser();
		}

		// Token: 0x060054B1 RID: 21681 RVA: 0x0012844A File Offset: 0x0012664A
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((FormsAuthenticationUser)element).Name;
		}

		// Token: 0x1700182B RID: 6187
		// (get) Token: 0x060054B2 RID: 21682 RVA: 0x00128457 File Offset: 0x00126657
		protected override string ElementName
		{
			get
			{
				return "user";
			}
		}

		// Token: 0x1700182C RID: 6188
		// (get) Token: 0x060054B3 RID: 21683 RVA: 0x000097B7 File Offset: 0x000079B7
		protected override bool ThrowOnDuplicate
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets the type of the <see cref="T:System.Web.Configuration.FormsAuthenticationUserCollection" />.</summary>
		/// <returns>The <see cref="T:System.Configuration.ConfigurationElementCollectionType" /> of this collection.</returns>
		// Token: 0x1700182D RID: 6189
		// (get) Token: 0x060054B4 RID: 21684 RVA: 0x00007722 File Offset: 0x00005922
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.BasicMap;
			}
		}

		/// <summary>Adds a <see cref="T:System.Web.Configuration.FormsAuthenticationUser" /> object to the collection.</summary>
		/// <param name="user">The <see cref="T:System.Web.Configuration.FormsAuthenticationUser" /> object to add to the collection. </param>
		/// <exception cref="T:System.Configuration.ConfigurationException">The <see cref="T:System.Web.Configuration.FormsAuthenticationUser" /> object already exists in the collection, or the collection is read-only.</exception>
		// Token: 0x060054B5 RID: 21685 RVA: 0x001179CC File Offset: 0x00115BCC
		public void Add(FormsAuthenticationUser user)
		{
			this.BaseAdd(user);
		}

		/// <summary>Removes all <see cref="T:System.Web.Configuration.FormsAuthenticationUser" /> objects from the collection.</summary>
		/// <exception cref="T:System.Configuration.ConfigurationException">The collection is read-only.</exception>
		// Token: 0x060054B6 RID: 21686 RVA: 0x001179FB File Offset: 0x00115BFB
		public void Clear()
		{
			base.BaseClear();
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.FormsAuthenticationUser" /> collection element at the specified index.</summary>
		/// <param name="index">The collection user's index. </param>
		/// <returns>A <see cref="T:System.Web.Configuration.FormsAuthenticationUser" /> that contains the user name and password.</returns>
		// Token: 0x060054B7 RID: 21687 RVA: 0x00128435 File Offset: 0x00126635
		public FormsAuthenticationUser Get(int index)
		{
			return (FormsAuthenticationUser)base.BaseGet(index);
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.FormsAuthenticationUser" /> collection element with the specified name.</summary>
		/// <param name="name">The user's name. </param>
		/// <returns>A <see cref="T:System.Web.Configuration.FormsAuthenticationUser" /> object that contains the user name and password.</returns>
		// Token: 0x060054B8 RID: 21688 RVA: 0x00128420 File Offset: 0x00126620
		public FormsAuthenticationUser Get(string name)
		{
			return (FormsAuthenticationUser)base.BaseGet(name);
		}

		/// <summary>Gets the key at the specified <see cref="T:System.Web.Configuration.FormsAuthenticationUserCollection" /> collection index.</summary>
		/// <param name="index">The index in the collection.</param>
		/// <returns>The key at the specified index of the <see cref="T:System.Web.Configuration.FormsAuthenticationUserCollection" />.</returns>
		// Token: 0x060054B9 RID: 21689 RVA: 0x001246B6 File Offset: 0x001228B6
		public string GetKey(int index)
		{
			return (string)base.BaseGetKey(index);
		}

		/// <summary>Removes a <see cref="T:System.Web.Configuration.FormsAuthenticationUser" /> object from the collection.</summary>
		/// <param name="name">The name of the <see cref="T:System.Web.Configuration.FormsAuthenticationUser" /> object to remove from the collection. </param>
		/// <exception cref="T:System.Configuration.ConfigurationException">There is no <see cref="T:System.Web.Configuration.FormsAuthenticationUser" /> object with the specified key in the collection, the element has already been removed, or the collection is read-only.</exception>
		// Token: 0x060054BA RID: 21690 RVA: 0x001179D5 File Offset: 0x00115BD5
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		/// <summary>Removes a <see cref="T:System.Web.Configuration.FormsAuthenticationUser" /> object at the specified index from the collection.</summary>
		/// <param name="index">The index of the <see cref="T:System.Web.Configuration.FormsAuthenticationUser" /> object to remove from the collection. </param>
		/// <exception cref="T:System.Configuration.ConfigurationException">There is no <see cref="T:System.Web.Configuration.FormsAuthenticationUser" /> object at the specified index in the collection, the element has already been removed, or the collection is read only.</exception>
		// Token: 0x060054BB RID: 21691 RVA: 0x001179DE File Offset: 0x00115BDE
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		/// <summary>Modifies the specified <see cref="T:System.Web.Configuration.FormsAuthenticationUser" /> object contained in the collection.</summary>
		/// <param name="user">The <see cref="T:System.Web.Configuration.FormsAuthenticationUserCollection" /> object that must be changed. </param>
		// Token: 0x060054BC RID: 21692 RVA: 0x001267E2 File Offset: 0x001249E2
		public void Set(FormsAuthenticationUser user)
		{
			base.BaseAdd(user, false);
		}

		// Token: 0x04002C6B RID: 11371
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
