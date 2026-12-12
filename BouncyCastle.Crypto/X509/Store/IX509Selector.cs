using System;

namespace Org.BouncyCastle.X509.Store
{
	// Token: 0x0200028F RID: 655
	public interface IX509Selector : ICloneable
	{
		// Token: 0x06000FF2 RID: 4082
		bool Match(object obj);
	}
}
