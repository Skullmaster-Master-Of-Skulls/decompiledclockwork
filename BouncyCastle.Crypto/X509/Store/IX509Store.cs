using System;
using System.Collections;

namespace Org.BouncyCastle.X509.Store
{
	// Token: 0x02000655 RID: 1621
	public interface IX509Store
	{
		// Token: 0x06003334 RID: 13108
		ICollection GetMatches(IX509Selector selector);
	}
}
