using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Represents a collection of <see cref="T:System.Web.Configuration.BuildProvider" /> objects. This class cannot be inherited.</summary>
	// Token: 0x020006AE RID: 1710
	[ConfigurationCollection(typeof(BuildProvider))]
	public sealed class BuildProviderCollection : ConfigurationElementCollection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.BuildProviderCollection" /> class.</summary>
		// Token: 0x060052EB RID: 21227 RVA: 0x00123C8D File Offset: 0x00121E8D
		public BuildProviderCollection()
			: base(StringComparer.OrdinalIgnoreCase)
		{
		}

		// Token: 0x17001799 RID: 6041
		// (get) Token: 0x060052EC RID: 21228 RVA: 0x00123C9A File Offset: 0x00121E9A
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return BuildProviderCollection._properties;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.BuildProvider" /> collection element based on the specified name.</summary>
		/// <param name="name">The name of the <see cref="T:System.Web.Configuration.BuildProvider" /> object to return from the collection.</param>
		/// <returns>A <see cref="T:System.Web.Configuration.BuildProvider" /> object.</returns>
		// Token: 0x1700179A RID: 6042
		public BuildProvider this[string name]
		{
			get
			{
				return (BuildProvider)base.BaseGet(name);
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.BuildProvider" /> object at the specified index of the collection.</summary>
		/// <param name="index">An integer value specifying a particular <see cref="T:System.Web.Configuration.BuildProvider" /> object within the <see cref="T:System.Web.Configuration.BuildProviderCollection" />.</param>
		/// <returns>A <see cref="T:System.Web.Configuration.BuildProvider" /> object.</returns>
		// Token: 0x1700179B RID: 6043
		public BuildProvider this[int index]
		{
			get
			{
				return (BuildProvider)base.BaseGet(index);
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

		/// <summary>Adds a <see cref="T:System.Web.Configuration.BuildProvider" /> object to the <see cref="T:System.Web.Configuration.BuildProviderCollection" />.</summary>
		/// <param name="buildProvider">A <see cref="T:System.Web.Configuration.BuildProvider" /> object.</param>
		// Token: 0x060052F0 RID: 21232 RVA: 0x001179CC File Offset: 0x00115BCC
		public void Add(BuildProvider buildProvider)
		{
			this.BaseAdd(buildProvider);
		}

		/// <summary>Removes a <see cref="T:System.Web.Configuration.BuildProvider" /> object from the <see cref="T:System.Web.Configuration.BuildProviderCollection" />.</summary>
		/// <param name="name">A string value specifying the <see cref="T:System.Web.Configuration.BuildProvider" /> reference.</param>
		// Token: 0x060052F1 RID: 21233 RVA: 0x001179D5 File Offset: 0x00115BD5
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		/// <summary>Removes the <see cref="T:System.Web.Configuration.BuildProvider" /> object at the specified index from the <see cref="T:System.Web.Configuration.BuildProviderCollection" />.</summary>
		/// <param name="index">An integer value specifying the location of a specific <see cref="T:System.Web.Configuration.BuildProvider" /> object within the <see cref="T:System.Web.Configuration.BuildProviderCollection" />.</param>
		// Token: 0x060052F2 RID: 21234 RVA: 0x001179DE File Offset: 0x00115BDE
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		/// <summary>Clears all <see cref="T:System.Web.Configuration.BuildProvider" /> objects from the <see cref="T:System.Web.Configuration.BuildProviderCollection" />.</summary>
		// Token: 0x060052F3 RID: 21235 RVA: 0x001179FB File Offset: 0x00115BFB
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x060052F4 RID: 21236 RVA: 0x00123CBD File Offset: 0x00121EBD
		protected override ConfigurationElement CreateNewElement()
		{
			return new BuildProvider();
		}

		// Token: 0x060052F5 RID: 21237 RVA: 0x00123CC4 File Offset: 0x00121EC4
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((BuildProvider)element).Extension;
		}

		// Token: 0x04002B79 RID: 11129
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
