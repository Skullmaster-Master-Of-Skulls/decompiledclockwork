using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001D9 RID: 473
	public class FormatterCollection : ConfigurationElementCollection
	{
		// Token: 0x06000E10 RID: 3600 RVA: 0x0003FA2C File Offset: 0x0003EA2C
		public void Add(ConfigurationElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			this.BaseAdd(element);
		}

		// Token: 0x06000E11 RID: 3601 RVA: 0x0003FA43 File Offset: 0x0003EA43
		protected override ConfigurationElement CreateNewElement()
		{
			return new Formatter();
		}

		// Token: 0x06000E12 RID: 3602 RVA: 0x0003FA4C File Offset: 0x0003EA4C
		protected override object GetElementKey(ConfigurationElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			Formatter formatter = (Formatter)element;
			return formatter.Uri;
		}

		// Token: 0x06000E13 RID: 3603 RVA: 0x0003FA74 File Offset: 0x0003EA74
		internal bool Contains(string uri)
		{
			return this.Item(uri) != null;
		}

		// Token: 0x06000E14 RID: 3604 RVA: 0x0003FA84 File Offset: 0x0003EA84
		internal Formatter Item(string uri)
		{
			foreach (object obj in this)
			{
				Formatter formatter = (Formatter)obj;
				if (formatter.Uri == uri)
				{
					return formatter;
				}
			}
			return null;
		}
	}
}
