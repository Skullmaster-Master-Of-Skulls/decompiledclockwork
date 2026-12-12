using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Represents a configuration element that contains a collection of protocols.</summary>
	// Token: 0x0200073C RID: 1852
	[ConfigurationCollection(typeof(ProtocolElement))]
	public sealed class ProtocolCollection : ConfigurationElementCollection
	{
		// Token: 0x170019DA RID: 6618
		// (get) Token: 0x0600593C RID: 22844 RVA: 0x00137293 File Offset: 0x00135493
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ProtocolCollection._properties;
			}
		}

		/// <summary>Gets all the keys of the <see cref="T:System.Web.Configuration.ProtocolCollection" /> instance.</summary>
		/// <returns>The array that contains the collection keys.</returns>
		// Token: 0x170019DB RID: 6619
		// (get) Token: 0x0600593D RID: 22845 RVA: 0x0013729A File Offset: 0x0013549A
		public string[] AllKeys
		{
			get
			{
				return (string[])base.BaseGetAllKeys();
			}
		}

		/// <summary>Adds a configuration element to the <see cref="T:System.Web.Configuration.ProtocolCollection" /> instance.</summary>
		/// <param name="protocolElement">The element to add.</param>
		// Token: 0x0600593E RID: 22846 RVA: 0x001179CC File Offset: 0x00115BCC
		public void Add(ProtocolElement protocolElement)
		{
			this.BaseAdd(protocolElement);
		}

		/// <summary>Removes the <see cref="T:System.Web.Configuration.ProtocolElement" /> object that has the specified key from the collection.</summary>
		/// <param name="name">The key of the <see cref="T:System.Web.Configuration.ProtocolElement" /> object to remove.</param>
		// Token: 0x0600593F RID: 22847 RVA: 0x001179D5 File Offset: 0x00115BD5
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		/// <summary>Removes the specified <see cref="T:System.Web.Configuration.ProtocolElement" /> object from the collection.</summary>
		/// <param name="protocolElement">The element to remove.</param>
		// Token: 0x06005940 RID: 22848 RVA: 0x001246C4 File Offset: 0x001228C4
		public void Remove(ProtocolElement protocolElement)
		{
			base.BaseRemove(this.GetElementKey(protocolElement));
		}

		/// <summary>Removes the <see cref="T:System.Web.Configuration.ProtocolElement" /> object at the specified index location.</summary>
		/// <param name="index">The index location of the element to remove. </param>
		// Token: 0x06005941 RID: 22849 RVA: 0x001179DE File Offset: 0x00115BDE
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		/// <summary>Gets the value of the first entry with the specified key.</summary>
		/// <param name="name">The key of the entry to get.</param>
		/// <returns>A <see cref="T:System.Web.Configuration.ProtocolElement" /> object that represents the value of the first entry with the specified key, if found; otherwise, <see langword="null" />.</returns>
		// Token: 0x170019DC RID: 6620
		public ProtocolElement this[string name]
		{
			get
			{
				return (ProtocolElement)base.BaseGet(name);
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.ProtocolElement" /> object at the specified index of the collection.</summary>
		/// <param name="index">The index of the <see cref="T:System.Web.Configuration.ProtocolElement" /> object in the <see cref="T:System.Web.Configuration.ProtocolCollection" /> instance.</param>
		/// <returns>A <see cref="T:System.Web.Configuration.ProtocolElement" /> object.</returns>
		// Token: 0x170019DD RID: 6621
		public ProtocolElement this[int index]
		{
			get
			{
				return (ProtocolElement)base.BaseGet(index);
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

		/// <summary>Removes all configuration element objects from the collection.</summary>
		// Token: 0x06005945 RID: 22853 RVA: 0x001179FB File Offset: 0x00115BFB
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06005946 RID: 22854 RVA: 0x001372C3 File Offset: 0x001354C3
		protected override ConfigurationElement CreateNewElement()
		{
			return new ProtocolElement();
		}

		// Token: 0x06005947 RID: 22855 RVA: 0x001372CC File Offset: 0x001354CC
		protected override object GetElementKey(ConfigurationElement element)
		{
			string name = ((ProtocolElement)element).Name;
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentException(SR.GetString("Config_collection_add_element_without_key"));
			}
			return name;
		}

		// Token: 0x04002F57 RID: 12119
		private static readonly ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
