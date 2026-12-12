using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Represents a collection of <see cref="T:System.Web.Configuration.PartialTrustVisibleAssembly" /> objects. This class cannot be inherited. </summary>
	// Token: 0x02000726 RID: 1830
	[ConfigurationCollection(typeof(string))]
	public sealed class PartialTrustVisibleAssemblyCollection : ConfigurationElementCollection
	{
		// Token: 0x17001986 RID: 6534
		// (get) Token: 0x06005838 RID: 22584 RVA: 0x00134A7C File Offset: 0x00132C7C
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return PartialTrustVisibleAssemblyCollection._properties;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.PartialTrustVisibleAssembly" /> object at the specified index.</summary>
		/// <param name="index">The index of the element to get.</param>
		/// <returns>The collection object at the specified index.</returns>
		// Token: 0x17001987 RID: 6535
		public PartialTrustVisibleAssembly this[int index]
		{
			get
			{
				return (PartialTrustVisibleAssembly)base.BaseGet(index);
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

		/// <summary>Adds a <see cref="T:System.Web.Configuration.PartialTrustVisibleAssembly" /> object to the collection.</summary>
		/// <param name="partialTrustVisibleAssembly">The object to add to the collection.</param>
		// Token: 0x0600583B RID: 22587 RVA: 0x001179CC File Offset: 0x00115BCC
		public void Add(PartialTrustVisibleAssembly partialTrustVisibleAssembly)
		{
			this.BaseAdd(partialTrustVisibleAssembly);
		}

		/// <summary>Removes the specified <see cref="T:System.Web.Configuration.PartialTrustVisibleAssembly" /> object from the collection </summary>
		/// <param name="key">The key of the element to remove.</param>
		// Token: 0x0600583C RID: 22588 RVA: 0x001179D5 File Offset: 0x00115BD5
		public void Remove(string key)
		{
			base.BaseRemove(key);
		}

		/// <summary>Removes the <see cref="T:System.Web.Configuration.PartialTrustVisibleAssembly" /> object from the collection at the specified index.</summary>
		/// <param name="index">The index of the element to remove.</param>
		// Token: 0x0600583D RID: 22589 RVA: 0x001179DE File Offset: 0x00115BDE
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x0600583E RID: 22590 RVA: 0x00134A91 File Offset: 0x00132C91
		protected override ConfigurationElement CreateNewElement()
		{
			return new PartialTrustVisibleAssembly();
		}

		/// <summary>Removes all the <see cref="T:System.Web.Configuration.PartialTrustVisibleAssembly" /> objects from the collection.</summary>
		// Token: 0x0600583F RID: 22591 RVA: 0x001179FB File Offset: 0x00115BFB
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06005840 RID: 22592 RVA: 0x00134A98 File Offset: 0x00132C98
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((PartialTrustVisibleAssembly)element).AssemblyName;
		}

		// Token: 0x06005841 RID: 22593 RVA: 0x00117A03 File Offset: 0x00115C03
		internal bool IsRemoved(string key)
		{
			return base.BaseIsRemoved(key);
		}

		// Token: 0x04002EE5 RID: 12005
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
