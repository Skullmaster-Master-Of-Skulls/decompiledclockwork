using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000294 RID: 660
	internal class PasswordRecipientInfoGenerator : RecipientInfoGenerator
	{
		// Token: 0x06001025 RID: 4133 RVA: 0x000411E0 File Offset: 0x000401E0
		internal PasswordRecipientInfoGenerator()
		{
		}

		// Token: 0x1700036F RID: 879
		// (set) Token: 0x06001026 RID: 4134 RVA: 0x000411F4 File Offset: 0x000401F4
		internal AlgorithmIdentifier KeyDerivationAlgorithm
		{
			set
			{
				this.keyDerivationAlgorithm = value;
			}
		}

		// Token: 0x17000370 RID: 880
		// (set) Token: 0x06001027 RID: 4135 RVA: 0x00041208 File Offset: 0x00040208
		internal KeyParameter KeyEncryptionKey
		{
			set
			{
				this.keyEncryptionKey = value;
			}
		}

		// Token: 0x17000371 RID: 881
		// (set) Token: 0x06001028 RID: 4136 RVA: 0x0004121C File Offset: 0x0004021C
		internal string KeyEncryptionKeyOID
		{
			set
			{
				this.keyEncryptionKeyOID = value;
			}
		}

		// Token: 0x06001029 RID: 4137 RVA: 0x00041230 File Offset: 0x00040230
		public RecipientInfo Generate(KeyParameter contentEncryptionKey, SecureRandom random)
		{
			byte[] key = contentEncryptionKey.GetKey();
			string rfc3211WrapperName = PasswordRecipientInfoGenerator.Helper.GetRfc3211WrapperName(this.keyEncryptionKeyOID);
			IWrapper wrapper = PasswordRecipientInfoGenerator.Helper.CreateWrapper(rfc3211WrapperName);
			int num = (Platform.StartsWith(rfc3211WrapperName, "DESEDE") ? 8 : 16);
			byte[] array = new byte[num];
			random.NextBytes(array);
			ICipherParameters cipherParameters = new ParametersWithIV(this.keyEncryptionKey, array);
			wrapper.Init(true, new ParametersWithRandom(cipherParameters, random));
			Asn1OctetString asn1OctetString = new DerOctetString(wrapper.Wrap(key, 0, key.Length));
			DerSequence derSequence = new DerSequence(new Asn1Encodable[]
			{
				new DerObjectIdentifier(this.keyEncryptionKeyOID),
				new DerOctetString(array)
			});
			AlgorithmIdentifier algorithmIdentifier = new AlgorithmIdentifier(PkcsObjectIdentifiers.IdAlgPwriKek, derSequence);
			return new RecipientInfo(new PasswordRecipientInfo(this.keyDerivationAlgorithm, algorithmIdentifier, asn1OctetString));
		}

		// Token: 0x040009F0 RID: 2544
		private static readonly CmsEnvelopedHelper Helper = CmsEnvelopedHelper.Instance;

		// Token: 0x040009F1 RID: 2545
		private AlgorithmIdentifier keyDerivationAlgorithm;

		// Token: 0x040009F2 RID: 2546
		private KeyParameter keyEncryptionKey;

		// Token: 0x040009F3 RID: 2547
		private string keyEncryptionKeyOID;
	}
}
