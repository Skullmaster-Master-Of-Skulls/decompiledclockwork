using System;
using System.IO;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x02000386 RID: 902
	public interface IStreamCalculator
	{
		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x060018AC RID: 6316
		Stream Stream { get; }

		// Token: 0x060018AD RID: 6317
		object GetResult();
	}
}
