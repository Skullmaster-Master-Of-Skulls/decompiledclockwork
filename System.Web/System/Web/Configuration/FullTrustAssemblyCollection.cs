using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Represents a collection of <see cref="T:System.Web.Configuration.FullTrustAssembly" /> objects. This class cannot be inherited. </summary>
	// Token: 0x020006E4 RID: 1764
	[ConfigurationCollection(typeof(string))]
	public sealed class FullTrustAssemblyCollection : ConfigurationElementCollection
	{
		// Token: 0x17001834 RID: 6196
		// (get) Token: 0x060054CD RID: 21709 RVA: 0x001285EB File Offset: 0x001267EB
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return FullTrustAssemblyCollection._properties;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.FullTrustAssembly" /> object from the collection at the specified index.</summary>
		/// <param name="index">The collection element index.</param>
		/// <returns>The element at the specified index.</returns>
		// Token: 0x17001835 RID: 6197
		public FullTrustAssembly this[int index]
		{
			get
			{
				return (FullTrustAssembly)base.BaseGet(index);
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

		/// <summary>Adds a <see cref="T:System.Web.Configuration.FullTrustAssembly" /> object to the collection.</summary>
		/// <param name="fullTrustAssembly">The object to add to the collection.</param>
		// Token: 0x060054D0 RID: 21712 RVA: 0x001179CC File Offset: 0x00115BCC
		public void Add(FullTrustAssembly fullTrustAssembly)
		{
			this.BaseAdd(fullTrustAssembly);
		}

		/// <summary>Removes the specified <see cref="T:System.Web.Configuration.FullTrustAssembly" /> object from the collection.</summary>
		/// <param name="key">The key of the element to remove from the collection.</param>
		// Token: 0x060054D1 RID: 21713 RVA: 0x001179D5 File Offset: 0x00115BD5
		public void Remove(string key)
		{
			base.BaseRemove(key);
		}

		/// <summary>Removes the <see cref="T:System.Web.Configuration.FullTrustAssembly" /> object from the collection at the specified index.</summary>
		/// <param name="index">The index of the element to remove from the collection.</param>
		// Token: 0x060054D2 RID: 21714 RVA: 0x001179DE File Offset: 0x00115BDE
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x060054D3 RID: 21715 RVA: 0x00128600 File Offset: 0x00126800
		protected override ConfigurationElement CreateNewElement()
		{
			return new FullTrustAssembly();
		}

		/// <summary>Removes all the <see cref="T:System.Web.Configuration.FullTrustAssembly" /> objects from the collection.</summary>
		// Token: 0x060054D4 RID: 21716 RVA: 0x001179FB File Offset: 0x00115BFB
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x060054D5 RID: 21717 RVA: 0x00128607 File Offset: 0x00126807
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((FullTrustAssembly)element).AssemblyName + ((FullTrustAssembly)element).Version;
		}

		// Token: 0x060054D6 RID: 21718 RVA: 0x00117A03 File Offset: 0x00115C03
		internal bool IsRemoved(string key)
		{
			return base.BaseIsRemoved(key);
		}

		// Token: 0x04002C7E RID: 11390
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
