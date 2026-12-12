using System;
using System.Collections;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Operators
{
	// Token: 0x02000385 RID: 901
	public class Asn1SignatureFactory : ISignatureFactory
	{
		// Token: 0x060018A7 RID: 6311 RVA: 0x0008BD7C File Offset: 0x0008AD7C
		public Asn1SignatureFactory(string algorithm, AsymmetricKeyParameter privateKey)
			: this(algorithm, privateKey, null)
		{
		}

		// Token: 0x060018A8 RID: 6312 RVA: 0x0008BD94 File Offset: 0x0008AD94
		public Asn1SignatureFactory(string algorithm, AsymmetricKeyParameter privateKey, SecureRandom random)
		{
			DerObjectIdentifier algorithmOid = X509Utilities.GetAlgorithmOid(algorithm);
			this.algorithm = algorithm;
			this.privateKey = privateKey;
			this.random = random;
			this.algID = X509Utilities.GetSigAlgID(algorithmOid, algorithm);
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x060018A9 RID: 6313 RVA: 0x0008BDD0 File Offset: 0x0008ADD0
		public object AlgorithmDetails
		{
			get
			{
				return this.algID;
			}
		}

		// Token: 0x060018AA RID: 6314 RVA: 0x0008BDE4 File Offset: 0x0008ADE4
		public IStreamCalculator CreateCalculator()
		{
			ISigner signer = SignerUtilities.GetSigner(this.algorithm);
			if (this.random != null)
			{
				signer.Init(true, new ParametersWithRandom(this.privateKey, this.random));
			}
			else
			{
				signer.Init(true, this.privateKey);
			}
			return new SigCalculator(signer);
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x060018AB RID: 6315 RVA: 0x0008BE34 File Offset: 0x0008AE34
		public static IEnumerable SignatureAlgNames
		{
			get
			{
				return X509Utilities.GetAlgNames();
			}
		}

		// Token: 0x04000F55 RID: 3925
		private readonly AlgorithmIdentifier algID;

		// Token: 0x04000F56 RID: 3926
		private readonly string algorithm;

		// Token: 0x04000F57 RID: 3927
		private readonly AsymmetricKeyParameter privateKey;

		// Token: 0x04000F58 RID: 3928
		private readonly SecureRandom random;
	}
}
