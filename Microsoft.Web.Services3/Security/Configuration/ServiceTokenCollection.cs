using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001EB RID: 491
	public class ServiceTokenCollection : ConfigurationElementCollection
	{
		// Token: 0x06000E5A RID: 3674 RVA: 0x00040D1A File Offset: 0x0003FD1A
		public ServiceTokenCollection()
		{
			this.Add(new ServiceTokenConfiguration());
		}

		// Token: 0x06000E5B RID: 3675 RVA: 0x00040D2D File Offset: 0x0003FD2D
		public void Add(ConfigurationElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			this.BaseAdd(element);
		}

		// Token: 0x06000E5C RID: 3676 RVA: 0x00040D44 File Offset: 0x0003FD44
		protected override ConfigurationElement CreateNewElement()
		{
			return new ServiceTokenConfiguration();
		}

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000E5D RID: 3677 RVA: 0x00040D4B File Offset: 0x0003FD4B
		protected override bool ThrowOnDuplicate
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000E5E RID: 3678 RVA: 0x00040D50 File Offset: 0x0003FD50
		protected override object GetElementKey(ConfigurationElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			ServiceTokenConfiguration serviceTokenConfiguration = (ServiceTokenConfiguration)element;
			return serviceTokenConfiguration.Uri;
		}
	}
}
