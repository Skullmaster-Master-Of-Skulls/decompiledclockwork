using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Operators
{
	// Token: 0x0200038B RID: 907
	public class Asn1VerifierFactory : IVerifierFactory
	{
		// Token: 0x060018B8 RID: 6328 RVA: 0x0008BEF4 File Offset: 0x0008AEF4
		public Asn1VerifierFactory(string algorithm, AsymmetricKeyParameter publicKey)
		{
			DerObjectIdentifier algorithmOid = X509Utilities.GetAlgorithmOid(algorithm);
			this.publicKey = publicKey;
			this.algID = X509Utilities.GetSigAlgID(algorithmOid, algorithm);
		}

		// Token: 0x060018B9 RID: 6329 RVA: 0x0008BF24 File Offset: 0x0008AF24
		public Asn1VerifierFactory(AlgorithmIdentifier algorithm, AsymmetricKeyParameter publicKey)
		{
			this.publicKey = publicKey;
			this.algID = algorithm;
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x060018BA RID: 6330 RVA: 0x0008BF48 File Offset: 0x0008AF48
		public object AlgorithmDetails
		{
			get
			{
				return this.algID;
			}
		}

		// Token: 0x060018BB RID: 6331 RVA: 0x0008BF5C File Offset: 0x0008AF5C
		public IStreamCalculator CreateCalculator()
		{
			ISigner signer = SignerUtilities.GetSigner(X509Utilities.GetSignatureName(this.algID));
			signer.Init(false, this.publicKey);
			return new VerifierCalculator(signer);
		}

		// Token: 0x04000F5C RID: 3932
		private readonly AlgorithmIdentifier algID;

		// Token: 0x04000F5D RID: 3933
		private readonly AsymmetricKeyParameter publicKey;
	}
}
