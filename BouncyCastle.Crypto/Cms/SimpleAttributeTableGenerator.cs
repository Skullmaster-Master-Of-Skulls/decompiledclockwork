using System;
using System.Collections;
using Org.BouncyCastle.Asn1.Cms;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x020002A0 RID: 672
	public class SimpleAttributeTableGenerator : CmsAttributeTableGenerator
	{
		// Token: 0x06001077 RID: 4215 RVA: 0x00042A98 File Offset: 0x00041A98
		public SimpleAttributeTableGenerator(AttributeTable attributes)
		{
			this.attributes = attributes;
		}

		// Token: 0x06001078 RID: 4216 RVA: 0x00042AB4 File Offset: 0x00041AB4
		public virtual AttributeTable GetAttributes(IDictionary parameters)
		{
			return this.attributes;
		}

		// Token: 0x04000A13 RID: 2579
		private readonly AttributeTable attributes;
	}
}
