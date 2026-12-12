using System;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Pkcs;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities.IO.Pem;

namespace Org.BouncyCastle.OpenSsl
{
	// Token: 0x020005C5 RID: 1477
	public class Pkcs8Generator : PemObjectGenerator
	{
		// Token: 0x06002E5F RID: 11871 RVA: 0x000F4A1C File Offset: 0x000F3A1C
		public Pkcs8Generator(AsymmetricKeyParameter privKey)
		{
			this.privKey = privKey;
		}

		// Token: 0x06002E60 RID: 11872 RVA: 0x000F4A38 File Offset: 0x000F3A38
		public Pkcs8Generator(AsymmetricKeyParameter privKey, string algorithm)
		{
			this.privKey = privKey;
			this.algorithm = algorithm;
			this.iterationCount = 2048;
		}

		// Token: 0x170007B2 RID: 1970
		// (set) Token: 0x06002E61 RID: 11873 RVA: 0x000F4A64 File Offset: 0x000F3A64
		public SecureRandom SecureRandom
		{
			set
			{
				this.random = value;
			}
		}

		// Token: 0x170007B3 RID: 1971
		// (set) Token: 0x06002E62 RID: 11874 RVA: 0x000F4A78 File Offset: 0x000F3A78
		public char[] Password
		{
			set
			{
				this.password = value;
			}
		}

		// Token: 0x170007B4 RID: 1972
		// (set) Token: 0x06002E63 RID: 11875 RVA: 0x000F4A8C File Offset: 0x000F3A8C
		public int IterationCount
		{
			set
			{
				this.iterationCount = value;
			}
		}

		// Token: 0x06002E64 RID: 11876 RVA: 0x000F4AA0 File Offset: 0x000F3AA0
		public PemObject Generate()
		{
			if (this.algorithm == null)
			{
				PrivateKeyInfo privateKeyInfo = PrivateKeyInfoFactory.CreatePrivateKeyInfo(this.privKey);
				return new PemObject("PRIVATE KEY", privateKeyInfo.GetEncoded());
			}
			byte[] array = new byte[20];
			if (this.random == null)
			{
				this.random = new SecureRandom();
			}
			this.random.NextBytes(array);
			PemObject pemObject;
			try
			{
				EncryptedPrivateKeyInfo encryptedPrivateKeyInfo = EncryptedPrivateKeyInfoFactory.CreateEncryptedPrivateKeyInfo(this.algorithm, this.password, array, this.iterationCount, this.privKey);
				pemObject = new PemObject("ENCRYPTED PRIVATE KEY", encryptedPrivateKeyInfo.GetEncoded());
			}
			catch (Exception ex)
			{
				throw new PemGenerationException("Couldn't encrypt private key", ex);
			}
			return pemObject;
		}

		// Token: 0x040016F7 RID: 5879
		public static readonly string PbeSha1_RC4_128 = PkcsObjectIdentifiers.PbeWithShaAnd128BitRC4.Id;

		// Token: 0x040016F8 RID: 5880
		public static readonly string PbeSha1_RC4_40 = PkcsObjectIdentifiers.PbeWithShaAnd40BitRC4.Id;

		// Token: 0x040016F9 RID: 5881
		public static readonly string PbeSha1_3DES = PkcsObjectIdentifiers.PbeWithShaAnd3KeyTripleDesCbc.Id;

		// Token: 0x040016FA RID: 5882
		public static readonly string PbeSha1_2DES = PkcsObjectIdentifiers.PbeWithShaAnd2KeyTripleDesCbc.Id;

		// Token: 0x040016FB RID: 5883
		public static readonly string PbeSha1_RC2_128 = PkcsObjectIdentifiers.PbeWithShaAnd128BitRC2Cbc.Id;

		// Token: 0x040016FC RID: 5884
		public static readonly string PbeSha1_RC2_40 = PkcsObjectIdentifiers.PbewithShaAnd40BitRC2Cbc.Id;

		// Token: 0x040016FD RID: 5885
		private char[] password;

		// Token: 0x040016FE RID: 5886
		private string algorithm;

		// Token: 0x040016FF RID: 5887
		private int iterationCount;

		// Token: 0x04001700 RID: 5888
		private AsymmetricKeyParameter privKey;

		// Token: 0x04001701 RID: 5889
		private SecureRandom random;
	}
}
