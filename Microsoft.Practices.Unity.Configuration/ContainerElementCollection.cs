using System;
using System.Configuration;
using Microsoft.Practices.Unity.Configuration.ConfigurationHelpers;

namespace Microsoft.Practices.Unity.Configuration
{
	/// <summary>
	/// Collection element for <see cref="T:Microsoft.Practices.Unity.Configuration.ContainerElement" />s.
	/// </summary>
	// Token: 0x02000040 RID: 64
	[ConfigurationCollection(typeof(ContainerElement), AddItemName = "container")]
	public class ContainerElementCollection : DeserializableConfigurationElementCollection<ContainerElement>
	{
		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000210 RID: 528 RVA: 0x00007465 File Offset: 0x00005665
		// (set) Token: 0x06000211 RID: 529 RVA: 0x0000746D File Offset: 0x0000566D
		internal UnityConfigurationSection ContainingSection { get; set; }

		/// <summary>
		/// Retrieve a stored <see cref="T:Microsoft.Practices.Unity.Configuration.ContainerElement" /> by name.
		/// </summary>
		/// <param name="name">Name to look up.</param>
		/// <returns>The stored container or null if not in the collection.</returns>
		// Token: 0x17000077 RID: 119
		public ContainerElement this[string name]
		{
			get
			{
				return this.GetElement(name);
			}
		}

		/// <summary>
		/// Return the default container in the collection. The default is the one without a name.
		/// </summary>
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000213 RID: 531 RVA: 0x0000747F File Offset: 0x0000567F
		public ContainerElement Default
		{
			get
			{
				return this.GetElement(string.Empty);
			}
		}

		/// <summary>
		/// Plug point to get objects out of the collection.
		/// </summary>
		/// <param name="index">Index in the collection to retrieve the item from.</param>
		/// <returns>Item at that index or null if not present.</returns>
		// Token: 0x06000214 RID: 532 RVA: 0x0000748C File Offset: 0x0000568C
		protected override ContainerElement GetElement(int index)
		{
			return this.PrepareElement(base.GetElement(index));
		}

		/// <summary>
		/// Plug point to get objects out of the collection.
		/// </summary>
		/// <param name="key">Key to look up the object by.</param>
		/// <returns>Item with that key or null if not present.</returns>
		// Token: 0x06000215 RID: 533 RVA: 0x0000749B File Offset: 0x0000569B
		protected override ContainerElement GetElement(object key)
		{
			return this.PrepareElement(base.GetElement(key));
		}

		// Token: 0x06000216 RID: 534 RVA: 0x000074AA File Offset: 0x000056AA
		private ContainerElement PrepareElement(ContainerElement element)
		{
			if (element != null)
			{
				element.ContainingSection = this.ContainingSection;
			}
			return element;
		}

		/// <summary>
		/// Gets the element key for a specified configuration element when overridden in a derived class.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Object" /> that acts as the key for the specified <see cref="T:System.Configuration.ConfigurationElement" />.
		/// </returns>
		/// <param name="element">The <see cref="T:System.Configuration.ConfigurationElement" /> to return the key for. </param>
		// Token: 0x06000217 RID: 535 RVA: 0x000074BC File Offset: 0x000056BC
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((ContainerElement)element).Name;
		}
	}
}
