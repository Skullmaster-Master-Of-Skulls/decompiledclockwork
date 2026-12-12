using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x0200038A RID: 906
	public interface IVerifierFactory
	{
		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x060018B6 RID: 6326
		object AlgorithmDetails { get; }

		// Token: 0x060018B7 RID: 6327
		IStreamCalculator CreateCalculator();
	}
}
