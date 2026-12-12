using System;
using System.Collections;
using Org.BouncyCastle.Asn1.Cms;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000251 RID: 593
	public interface CmsAttributeTableGenerator
	{
		// Token: 0x06000E63 RID: 3683
		AttributeTable GetAttributes(IDictionary parameters);
	}
}
