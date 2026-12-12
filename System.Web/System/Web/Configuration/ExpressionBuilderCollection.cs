using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Represents a collection of <see cref="T:System.Web.Configuration.ExpressionBuilder" /> objects. This class cannot be inherited.</summary>
	// Token: 0x020006D8 RID: 1752
	[ConfigurationCollection(typeof(ExpressionBuilder))]
	public sealed class ExpressionBuilderCollection : ConfigurationElementCollection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.ExpressionBuilderCollection" /> class.</summary>
		// Token: 0x06005451 RID: 21585 RVA: 0x00123C8D File Offset: 0x00121E8D
		public ExpressionBuilderCollection()
			: base(StringComparer.OrdinalIgnoreCase)
		{
		}

		// Token: 0x17001806 RID: 6150
		// (get) Token: 0x06005452 RID: 21586 RVA: 0x00127733 File Offset: 0x00125933
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ExpressionBuilderCollection._properties;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.ExpressionBuilder" /> object with the specified name.</summary>
		/// <param name="name">The name of an <see cref="T:System.Web.Configuration.ExpressionBuilder" /> object in the <see cref="T:System.Web.Configuration.ExpressionBuilderCollection" /> collection.</param>
		/// <returns>The <see cref="T:System.Web.Configuration.ExpressionBuilder" /> or <see langword="null" /> if there is no object with that name in the collection.</returns>
		// Token: 0x17001807 RID: 6151
		public ExpressionBuilder this[string name]
		{
			get
			{
				return (ExpressionBuilder)base.BaseGet(name);
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.Configuration.ExpressionBuilder" /> at the specified index in the <see cref="T:System.Web.Configuration.ExpressionBuilderCollection" /> collection.</summary>
		/// <param name="index">An integer value specifying an <see cref="T:System.Web.Configuration.ExpressionBuilder" /> object within the <see cref="T:System.Web.Configuration.ExpressionBuilderCollection" /> collection.</param>
		/// <returns>The <see cref="T:System.Web.Configuration.ExpressionBuilder" /> object at the specified index or <see langword="null" /> if there is no object at that index.</returns>
		// Token: 0x17001808 RID: 6152
		public ExpressionBuilder this[int index]
		{
			get
			{
				return (ExpressionBuilder)base.BaseGet(index);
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

		/// <summary>Adds an <see cref="T:System.Web.Configuration.ExpressionBuilder" /> object to the <see cref="T:System.Web.Configuration.ExpressionBuilderCollection" />.</summary>
		/// <param name="buildProvider">A string value specifying the <see cref="T:System.Web.Configuration.ExpressionBuilder" /> reference.</param>
		/// <exception cref="T:System.Configuration.ConfigurationException">The <see cref="T:System.Web.Configuration.ExpressionBuilder" /> object to add already exists in the collection, or the collection is read-only.</exception>
		// Token: 0x06005456 RID: 21590 RVA: 0x001179CC File Offset: 0x00115BCC
		public void Add(ExpressionBuilder buildProvider)
		{
			this.BaseAdd(buildProvider);
		}

		/// <summary>Removes an <see cref="T:System.Web.Configuration.ExpressionBuilder" /> object from the <see cref="T:System.Web.Configuration.ExpressionBuilderCollection" /> collection.</summary>
		/// <param name="name">A string value specifying the <see cref="T:System.Web.Configuration.ExpressionBuilder" /> reference.</param>
		// Token: 0x06005457 RID: 21591 RVA: 0x001179D5 File Offset: 0x00115BD5
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		/// <summary>Removes an <see cref="T:System.Web.Configuration.ExpressionBuilder" /> object from the <see cref="T:System.Web.Configuration.ExpressionBuilderCollection" /> collection.</summary>
		/// <param name="index">An integer value specifying a specific <see cref="T:System.Web.Configuration.ExpressionBuilder" /> object within the <see cref="T:System.Web.Configuration.ExpressionBuilderCollection" /> collection.</param>
		// Token: 0x06005458 RID: 21592 RVA: 0x001179DE File Offset: 0x00115BDE
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		/// <summary>Clears all the <see cref="T:System.Web.Configuration.ExpressionBuilder" /> objects from the <see cref="T:System.Web.Configuration.ExpressionBuilderCollection" /> collection.</summary>
		// Token: 0x06005459 RID: 21593 RVA: 0x001179FB File Offset: 0x00115BFB
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x0600545A RID: 21594 RVA: 0x00127756 File Offset: 0x00125956
		protected override ConfigurationElement CreateNewElement()
		{
			return new ExpressionBuilder();
		}

		// Token: 0x0600545B RID: 21595 RVA: 0x0012775D File Offset: 0x0012595D
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((ExpressionBuilder)element).ExpressionPrefix;
		}

		// Token: 0x04002C47 RID: 11335
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
