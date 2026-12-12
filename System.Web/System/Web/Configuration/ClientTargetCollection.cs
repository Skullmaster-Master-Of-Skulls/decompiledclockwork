using System;
using System.Configuration;
using System.Web.Util;

namespace System.Web.Configuration
{
	/// <summary>Represents a collection of <see cref="T:System.Web.Configuration.ClientTarget" /> objects. This class cannot be inherited.</summary>
	// Token: 0x020006B9 RID: 1721
	[ConfigurationCollection(typeof(ClientTarget))]
	public sealed class ClientTargetCollection : ConfigurationElementCollection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.ClientTargetCollection" /> class.</summary>
		// Token: 0x0600532E RID: 21294 RVA: 0x00123C8D File Offset: 0x00121E8D
		public ClientTargetCollection()
			: base(StringComparer.OrdinalIgnoreCase)
		{
		}

		// Token: 0x170017AD RID: 6061
		// (get) Token: 0x0600532F RID: 21295 RVA: 0x001246A2 File Offset: 0x001228A2
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ClientTargetCollection._properties;
			}
		}

		/// <summary>Returns an array of the keys for all the configuration elements contained in the <see cref="T:System.Web.Configuration.ClientTargetCollection" /> collection.</summary>
		/// <returns>The array of the keys for all of the <see cref="T:System.Web.Configuration.ClientTarget" /> objects contained in the <see cref="T:System.Web.Configuration.ClientTargetCollection" />.</returns>
		// Token: 0x170017AE RID: 6062
		// (get) Token: 0x06005330 RID: 21296 RVA: 0x001246A9 File Offset: 0x001228A9
		public string[] AllKeys
		{
			get
			{
				return StringUtil.ObjectArrayToStringArray(base.BaseGetAllKeys());
			}
		}

		/// <summary>Gets the collection key for the specified element.</summary>
		/// <param name="index">The collection index of the element to get.</param>
		/// <returns>A string containing the value of the key.</returns>
		// Token: 0x06005331 RID: 21297 RVA: 0x001246B6 File Offset: 0x001228B6
		public string GetKey(int index)
		{
			return (string)base.BaseGetKey(index);
		}

		/// <summary>Adds the specified <see cref="T:System.Web.Configuration.ClientTarget" /> object to the collection.</summary>
		/// <param name="clientTarget">The <see cref="T:System.Web.Configuration.ClientTarget" /> to add to the collection.</param>
		// Token: 0x06005332 RID: 21298 RVA: 0x001179CC File Offset: 0x00115BCC
		public void Add(ClientTarget clientTarget)
		{
			this.BaseAdd(clientTarget);
		}

		/// <summary>Removes the <see cref="T:System.Web.Configuration.ClientTarget" /> object with the specified alias from the collection.</summary>
		/// <param name="name">The alias of the <see cref="T:System.Web.Configuration.ClientTarget" /> to remove.</param>
		// Token: 0x06005333 RID: 21299 RVA: 0x001179D5 File Offset: 0x00115BD5
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		/// <summary>Removes the specified <see cref="T:System.Web.Configuration.ClientTarget" /> object from the collection.</summary>
		/// <param name="clientTarget">The <see cref="T:System.Web.Configuration.ClientTarget" /> to remove.</param>
		// Token: 0x06005334 RID: 21300 RVA: 0x001246C4 File Offset: 0x001228C4
		public void Remove(ClientTarget clientTarget)
		{
			base.BaseRemove(this.GetElementKey(clientTarget));
		}

		/// <summary>Removes the <see cref="T:System.Web.Configuration.ClientTarget" /> object with the specified collection index.</summary>
		/// <param name="index">The collection index of the <see cref="T:System.Web.Configuration.ClientTarget" /> to remove.</param>
		// Token: 0x06005335 RID: 21301 RVA: 0x001179DE File Offset: 0x00115BDE
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.ClientTarget" /> object with the specified name.</summary>
		/// <param name="name">The user agent's name.</param>
		/// <returns>The <see cref="T:System.Web.Configuration.ClientTarget" /> object with the specified name.</returns>
		// Token: 0x170017AF RID: 6063
		public ClientTarget this[string name]
		{
			get
			{
				return (ClientTarget)base.BaseGet(name);
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.ClientTarget" /> object at the specified index.</summary>
		/// <param name="index">The collection index of the object.</param>
		/// <returns>The <see cref="T:System.Web.Configuration.ClientTarget" /> object at the specified index.</returns>
		// Token: 0x170017B0 RID: 6064
		public ClientTarget this[int index]
		{
			get
			{
				return (ClientTarget)base.BaseGet(index);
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

		/// <summary>Removes all the <see cref="T:System.Web.Configuration.ClientTarget" /> objects from the collection.</summary>
		// Token: 0x06005339 RID: 21305 RVA: 0x001179FB File Offset: 0x00115BFB
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x0600533A RID: 21306 RVA: 0x001246EF File Offset: 0x001228EF
		protected override ConfigurationElement CreateNewElement()
		{
			return new ClientTarget();
		}

		// Token: 0x0600533B RID: 21307 RVA: 0x001246F6 File Offset: 0x001228F6
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((ClientTarget)element).Alias;
		}

		// Token: 0x04002BA5 RID: 11173
		private static readonly ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
