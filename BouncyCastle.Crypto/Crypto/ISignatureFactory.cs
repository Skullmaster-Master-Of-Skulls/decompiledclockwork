using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x02000384 RID: 900
	public interface ISignatureFactory
	{
		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x060018A5 RID: 6309
		object AlgorithmDetails { get; }

		// Token: 0x060018A6 RID: 6310
		IStreamCalculator CreateCalculator();
	}
}
