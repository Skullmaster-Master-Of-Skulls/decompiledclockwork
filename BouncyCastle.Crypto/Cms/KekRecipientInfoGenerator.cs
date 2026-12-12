using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.Kisa;
using Org.BouncyCastle.Asn1.Nist;
using Org.BouncyCastle.Asn1.Ntt;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000287 RID: 647
	internal class KekRecipientInfoGenerator : RecipientInfoGenerator
	{
		// Token: 0x06000FC1 RID: 4033 RVA: 0x0003F6B8 File Offset: 0x0003E6B8
		internal KekRecipientInfoGenerator()
		{
		}

		// Token: 0x17000351 RID: 849
		// (set) Token: 0x06000FC2 RID: 4034 RVA: 0x0003F6CC File Offset: 0x0003E6CC
		internal KekIdentifier KekIdentifier
		{
			set
			{
				this.kekIdentifier = value;
			}
		}

		// Token: 0x17000352 RID: 850
		// (set) Token: 0x06000FC3 RID: 4035 RVA: 0x0003F6E0 File Offset: 0x0003E6E0
		internal KeyParameter KeyEncryptionKey
		{
			set
			{
				this.keyEncryptionKey = value;
				this.keyEncryptionAlgorithm = KekRecipientInfoGenerator.DetermineKeyEncAlg(this.keyEncryptionKeyOID, this.keyEncryptionKey);
			}
		}

		// Token: 0x17000353 RID: 851
		// (set) Token: 0x06000FC4 RID: 4036 RVA: 0x0003F70C File Offset: 0x0003E70C
		internal string KeyEncryptionKeyOID
		{
			set
			{
				this.keyEncryptionKeyOID = value;
			}
		}

		// Token: 0x06000FC5 RID: 4037 RVA: 0x0003F720 File Offset: 0x0003E720
		public RecipientInfo Generate(KeyParameter contentEncryptionKey, SecureRandom random)
		{
			byte[] key = contentEncryptionKey.GetKey();
			IWrapper wrapper = KekRecipientInfoGenerator.Helper.CreateWrapper(this.keyEncryptionAlgorithm.Algorithm.Id);
			wrapper.Init(true, new ParametersWithRandom(this.keyEncryptionKey, random));
			Asn1OctetString asn1OctetString = new DerOctetString(wrapper.Wrap(key, 0, key.Length));
			return new RecipientInfo(new KekRecipientInfo(this.kekIdentifier, this.keyEncryptionAlgorithm, asn1OctetString));
		}

		// Token: 0x06000FC6 RID: 4038 RVA: 0x0003F78C File Offset: 0x0003E78C
		private static AlgorithmIdentifier DetermineKeyEncAlg(string algorithm, KeyParameter key)
		{
			if (Platform.StartsWith(algorithm, "DES"))
			{
				return new AlgorithmIdentifier(PkcsObjectIdentifiers.IdAlgCms3DesWrap, DerNull.Instance);
			}
			if (Platform.StartsWith(algorithm, "RC2"))
			{
				return new AlgorithmIdentifier(PkcsObjectIdentifiers.IdAlgCmsRC2Wrap, new DerInteger(58));
			}
			if (Platform.StartsWith(algorithm, "AES"))
			{
				int num = key.GetKey().Length * 8;
				DerObjectIdentifier derObjectIdentifier;
				if (num == 128)
				{
					derObjectIdentifier = NistObjectIdentifiers.IdAes128Wrap;
				}
				else if (num == 192)
				{
					derObjectIdentifier = NistObjectIdentifiers.IdAes192Wrap;
				}
				else
				{
					if (num != 256)
					{
						throw new ArgumentException("illegal keysize in AES");
					}
					derObjectIdentifier = NistObjectIdentifiers.IdAes256Wrap;
				}
				return new AlgorithmIdentifier(derObjectIdentifier);
			}
			if (Platform.StartsWith(algorithm, "SEED"))
			{
				return new AlgorithmIdentifier(KisaObjectIdentifiers.IdNpkiAppCmsSeedWrap);
			}
			if (Platform.StartsWith(algorithm, "CAMELLIA"))
			{
				int num2 = key.GetKey().Length * 8;
				DerObjectIdentifier derObjectIdentifier2;
				if (num2 == 128)
				{
					derObjectIdentifier2 = NttObjectIdentifiers.IdCamellia128Wrap;
				}
				else if (num2 == 192)
				{
					derObjectIdentifier2 = NttObjectIdentifiers.IdCamellia192Wrap;
				}
				else
				{
					if (num2 != 256)
					{
						throw new ArgumentException("illegal keysize in Camellia");
					}
					derObjectIdentifier2 = NttObjectIdentifiers.IdCamellia256Wrap;
				}
				return new AlgorithmIdentifier(derObjectIdentifier2);
			}
			throw new ArgumentException("unknown algorithm");
		}

		// Token: 0x040009C7 RID: 2503
		private static readonly CmsEnvelopedHelper Helper = CmsEnvelopedHelper.Instance;

		// Token: 0x040009C8 RID: 2504
		private KeyParameter keyEncryptionKey;

		// Token: 0x040009C9 RID: 2505
		private string keyEncryptionKeyOID;

		// Token: 0x040009CA RID: 2506
		private KekIdentifier kekIdentifier;

		// Token: 0x040009CB RID: 2507
		private AlgorithmIdentifier keyEncryptionAlgorithm;
	}
}
