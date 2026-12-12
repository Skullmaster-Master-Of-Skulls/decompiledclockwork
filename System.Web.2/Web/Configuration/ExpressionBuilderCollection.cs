using System;
using System.Configuration;
using System.Security.Permissions;

namespace System.Web.Configuration
{
	// Token: 0x020001DA RID: 474
	[ConfigurationCollection(typeof(ExpressionBuilder))]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class ExpressionBuilderCollection : ConfigurationElementCollection
	{
		// Token: 0x06001A7E RID: 6782 RVA: 0x0007B7EE File Offset: 0x0007A7EE
		public ExpressionBuilderCollection()
			: base(StringComparer.OrdinalIgnoreCase)
		{
		}

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06001A7F RID: 6783 RVA: 0x0007B7FB File Offset: 0x0007A7FB
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ExpressionBuilderCollection._properties;
			}
		}

		// Token: 0x17000508 RID: 1288
		public ExpressionBuilder this[string name]
		{
			get
			{
				return (ExpressionBuilder)base.BaseGet(name);
			}
		}

		// Token: 0x17000509 RID: 1289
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

		// Token: 0x06001A83 RID: 6787 RVA: 0x0007B838 File Offset: 0x0007A838
		public void Add(ExpressionBuilder buildProvider)
		{
			this.BaseAdd(buildProvider);
		}

		// Token: 0x06001A84 RID: 6788 RVA: 0x0007B841 File Offset: 0x0007A841
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		// Token: 0x06001A85 RID: 6789 RVA: 0x0007B84A File Offset: 0x0007A84A
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x06001A86 RID: 6790 RVA: 0x0007B853 File Offset: 0x0007A853
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06001A87 RID: 6791 RVA: 0x0007B85B File Offset: 0x0007A85B
		protected override ConfigurationElement CreateNewElement()
		{
			return new ExpressionBuilder();
		}

		// Token: 0x06001A88 RID: 6792 RVA: 0x0007B862 File Offset: 0x0007A862
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((ExpressionBuilder)element).ExpressionPrefix;
		}

		// Token: 0x040017DD RID: 6109
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
