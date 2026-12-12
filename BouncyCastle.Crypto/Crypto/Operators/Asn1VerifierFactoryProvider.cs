using System;
using System.Collections;
using Org.BouncyCastle.Asn1.X509;

namespace Org.BouncyCastle.Crypto.Operators
{
	// Token: 0x02000390 RID: 912
	public class Asn1VerifierFactoryProvider : IVerifierFactoryProvider
	{
		// Token: 0x060018C5 RID: 6341 RVA: 0x0008C048 File Offset: 0x0008B048
		public Asn1VerifierFactoryProvider(AsymmetricKeyParameter publicKey)
		{
			this.publicKey = publicKey;
		}

		// Token: 0x060018C6 RID: 6342 RVA: 0x0008C064 File Offset: 0x0008B064
		public IVerifierFactory CreateVerifierFactory(object algorithmDetails)
		{
			return new Asn1VerifierFactory((AlgorithmIdentifier)algorithmDetails, this.publicKey);
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x060018C7 RID: 6343 RVA: 0x0008C084 File Offset: 0x0008B084
		public IEnumerable SignatureAlgNames
		{
			get
			{
				return X509Utilities.GetAlgNames();
			}
		}

		// Token: 0x04000F61 RID: 3937
		private readonly AsymmetricKeyParameter publicKey;
	}
}
