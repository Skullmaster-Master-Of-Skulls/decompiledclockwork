using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000296 RID: 662
	public class Pkcs5Scheme2PbeKey : CmsPbeKey
	{
		// Token: 0x0600102E RID: 4142 RVA: 0x00041474 File Offset: 0x00040474
		[Obsolete("Use version taking 'char[]' instead")]
		public Pkcs5Scheme2PbeKey(string password, byte[] salt, int iterationCount)
			: this(password.ToCharArray(), salt, iterationCount)
		{
		}

		// Token: 0x0600102F RID: 4143 RVA: 0x00041490 File Offset: 0x00040490
		[Obsolete("Use version taking 'char[]' instead")]
		public Pkcs5Scheme2PbeKey(string password, AlgorithmIdentifier keyDerivationAlgorithm)
			: this(password.ToCharArray(), keyDerivationAlgorithm)
		{
		}

		// Token: 0x06001030 RID: 4144 RVA: 0x000414AC File Offset: 0x000404AC
		public Pkcs5Scheme2PbeKey(char[] password, byte[] salt, int iterationCount)
			: base(password, salt, iterationCount)
		{
		}

		// Token: 0x06001031 RID: 4145 RVA: 0x000414C4 File Offset: 0x000404C4
		public Pkcs5Scheme2PbeKey(char[] password, AlgorithmIdentifier keyDerivationAlgorithm)
			: base(password, keyDerivationAlgorithm)
		{
		}

		// Token: 0x06001032 RID: 4146 RVA: 0x000414DC File Offset: 0x000404DC
		internal override KeyParameter GetEncoded(string algorithmOid)
		{
			Pkcs5S2ParametersGenerator pkcs5S2ParametersGenerator = new Pkcs5S2ParametersGenerator();
			pkcs5S2ParametersGenerator.Init(PbeParametersGenerator.Pkcs5PasswordToBytes(this.password), this.salt, this.iterationCount);
			return (KeyParameter)pkcs5S2ParametersGenerator.GenerateDerivedParameters(algorithmOid, CmsEnvelopedHelper.Instance.GetKeySize(algorithmOid));
		}
	}
}
