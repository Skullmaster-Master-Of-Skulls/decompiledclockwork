using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000297 RID: 663
	public class Pkcs5Scheme2Utf8PbeKey : CmsPbeKey
	{
		// Token: 0x06001033 RID: 4147 RVA: 0x00041524 File Offset: 0x00040524
		[Obsolete("Use version taking 'char[]' instead")]
		public Pkcs5Scheme2Utf8PbeKey(string password, byte[] salt, int iterationCount)
			: this(password.ToCharArray(), salt, iterationCount)
		{
		}

		// Token: 0x06001034 RID: 4148 RVA: 0x00041540 File Offset: 0x00040540
		[Obsolete("Use version taking 'char[]' instead")]
		public Pkcs5Scheme2Utf8PbeKey(string password, AlgorithmIdentifier keyDerivationAlgorithm)
			: this(password.ToCharArray(), keyDerivationAlgorithm)
		{
		}

		// Token: 0x06001035 RID: 4149 RVA: 0x0004155C File Offset: 0x0004055C
		public Pkcs5Scheme2Utf8PbeKey(char[] password, byte[] salt, int iterationCount)
			: base(password, salt, iterationCount)
		{
		}

		// Token: 0x06001036 RID: 4150 RVA: 0x00041574 File Offset: 0x00040574
		public Pkcs5Scheme2Utf8PbeKey(char[] password, AlgorithmIdentifier keyDerivationAlgorithm)
			: base(password, keyDerivationAlgorithm)
		{
		}

		// Token: 0x06001037 RID: 4151 RVA: 0x0004158C File Offset: 0x0004058C
		internal override KeyParameter GetEncoded(string algorithmOid)
		{
			Pkcs5S2ParametersGenerator pkcs5S2ParametersGenerator = new Pkcs5S2ParametersGenerator();
			pkcs5S2ParametersGenerator.Init(PbeParametersGenerator.Pkcs5PasswordToUtf8Bytes(this.password), this.salt, this.iterationCount);
			return (KeyParameter)pkcs5S2ParametersGenerator.GenerateDerivedParameters(algorithmOid, CmsEnvelopedHelper.Instance.GetKeySize(algorithmOid));
		}
	}
}
