using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Pkcs
{
	// Token: 0x020005C8 RID: 1480
	public sealed class EncryptedPrivateKeyInfoFactory
	{
		// Token: 0x06002E73 RID: 11891 RVA: 0x000F4E0C File Offset: 0x000F3E0C
		private EncryptedPrivateKeyInfoFactory()
		{
		}

		// Token: 0x06002E74 RID: 11892 RVA: 0x000F4E20 File Offset: 0x000F3E20
		public static EncryptedPrivateKeyInfo CreateEncryptedPrivateKeyInfo(DerObjectIdentifier algorithm, char[] passPhrase, byte[] salt, int iterationCount, AsymmetricKeyParameter key)
		{
			return EncryptedPrivateKeyInfoFactory.CreateEncryptedPrivateKeyInfo(algorithm.Id, passPhrase, salt, iterationCount, PrivateKeyInfoFactory.CreatePrivateKeyInfo(key));
		}

		// Token: 0x06002E75 RID: 11893 RVA: 0x000F4E44 File Offset: 0x000F3E44
		public static EncryptedPrivateKeyInfo CreateEncryptedPrivateKeyInfo(string algorithm, char[] passPhrase, byte[] salt, int iterationCount, AsymmetricKeyParameter key)
		{
			return EncryptedPrivateKeyInfoFactory.CreateEncryptedPrivateKeyInfo(algorithm, passPhrase, salt, iterationCount, PrivateKeyInfoFactory.CreatePrivateKeyInfo(key));
		}

		// Token: 0x06002E76 RID: 11894 RVA: 0x000F4E64 File Offset: 0x000F3E64
		public static EncryptedPrivateKeyInfo CreateEncryptedPrivateKeyInfo(string algorithm, char[] passPhrase, byte[] salt, int iterationCount, PrivateKeyInfo keyInfo)
		{
			IBufferedCipher bufferedCipher = PbeUtilities.CreateEngine(algorithm) as IBufferedCipher;
			if (bufferedCipher == null)
			{
				throw new Exception("Unknown encryption algorithm: " + algorithm);
			}
			Asn1Encodable asn1Encodable = PbeUtilities.GenerateAlgorithmParameters(algorithm, salt, iterationCount);
			ICipherParameters cipherParameters = PbeUtilities.GenerateCipherParameters(algorithm, passPhrase, asn1Encodable);
			bufferedCipher.Init(true, cipherParameters);
			byte[] array = bufferedCipher.DoFinal(keyInfo.GetEncoded());
			DerObjectIdentifier objectIdentifier = PbeUtilities.GetObjectIdentifier(algorithm);
			AlgorithmIdentifier algorithmIdentifier = new AlgorithmIdentifier(objectIdentifier, asn1Encodable);
			return new EncryptedPrivateKeyInfo(algorithmIdentifier, array);
		}
	}
}
