using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Represents a collection of <see cref="T:System.Web.Configuration.AssemblyInfo" /> objects. This class cannot be inherited.</summary>
	// Token: 0x02000699 RID: 1689
	[ConfigurationCollection(typeof(AssemblyInfo))]
	public sealed class AssemblyCollection : ConfigurationElementCollection
	{
		// Token: 0x17001751 RID: 5969
		// (get) Token: 0x06005145 RID: 20805 RVA: 0x0011798F File Offset: 0x00115B8F
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return AssemblyCollection._properties;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.Configuration.AssemblyInfo" /> at the specified index in the <see cref="T:System.Web.Configuration.AssemblyCollection" />.</summary>
		/// <param name="index">An integer value specifying a specific <see cref="T:System.Web.Configuration.AssemblyInfo" /> object within the <see cref="T:System.Web.Configuration.AssemblyCollection" /> collection.</param>
		/// <returns>A <see cref="T:System.Web.Configuration.AssemblyInfo" /> object.</returns>
		// Token: 0x17001752 RID: 5970
		public AssemblyInfo this[int index]
		{
			get
			{
				return (AssemblyInfo)base.BaseGet(index);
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

		/// <summary>Gets the item identified by the specified assembly name.</summary>
		/// <param name="assemblyName">The name identifying the assembly to retrieve.</param>
		/// <returns>The item identified by the specified assembly name.</returns>
		// Token: 0x17001753 RID: 5971
		public AssemblyInfo this[string assemblyName]
		{
			get
			{
				return (AssemblyInfo)base.BaseGet(assemblyName);
			}
		}

		/// <summary>Adds an <see cref="T:System.Web.Configuration.AssemblyInfo" /> object to the <see cref="T:System.Web.Configuration.AssemblyCollection" /> collection.</summary>
		/// <param name="assemblyInformation">A string value specifying the assembly reference.</param>
		// Token: 0x06005149 RID: 20809 RVA: 0x001179CC File Offset: 0x00115BCC
		public void Add(AssemblyInfo assemblyInformation)
		{
			this.BaseAdd(assemblyInformation);
		}

		/// <summary>Removes a <see cref="T:System.Web.Configuration.AssemblyInfo" /> object from the <see cref="T:System.Web.Configuration.AssemblyCollection" /> collection.</summary>
		/// <param name="key">A string value specifying the assembly reference.</param>
		// Token: 0x0600514A RID: 20810 RVA: 0x001179D5 File Offset: 0x00115BD5
		public void Remove(string key)
		{
			base.BaseRemove(key);
		}

		/// <summary>Removes an <see cref="T:System.Web.Configuration.AssemblyInfo" /> object from the <see cref="T:System.Web.Configuration.AssemblyCollection" /> collection.</summary>
		/// <param name="index">An integer value specifying an <see cref="T:System.Web.Configuration.AssemblyInfo" /> object within the <see cref="T:System.Web.Configuration.AssemblyCollection" /> collection.</param>
		// Token: 0x0600514B RID: 20811 RVA: 0x001179DE File Offset: 0x00115BDE
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x0600514C RID: 20812 RVA: 0x001179E7 File Offset: 0x00115BE7
		protected override ConfigurationElement CreateNewElement()
		{
			return new AssemblyInfo();
		}

		// Token: 0x0600514D RID: 20813 RVA: 0x001179EE File Offset: 0x00115BEE
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((AssemblyInfo)element).Assembly;
		}

		/// <summary>Clears all the <see cref="T:System.Web.Configuration.AssemblyInfo" /> objects from the <see cref="T:System.Web.Configuration.AssemblyCollection" /> collection.</summary>
		// Token: 0x0600514E RID: 20814 RVA: 0x001179FB File Offset: 0x00115BFB
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x0600514F RID: 20815 RVA: 0x00117A03 File Offset: 0x00115C03
		internal bool IsRemoved(string key)
		{
			return base.BaseIsRemoved(key);
		}

		// Token: 0x04002AF5 RID: 10997
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
