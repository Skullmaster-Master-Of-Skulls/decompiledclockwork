using System;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.X509;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x0200028C RID: 652
	internal class KeyTransRecipientInfoGenerator : RecipientInfoGenerator
	{
		// Token: 0x06000FE5 RID: 4069 RVA: 0x0004037C File Offset: 0x0003F37C
		internal KeyTransRecipientInfoGenerator()
		{
		}

		// Token: 0x1700035C RID: 860
		// (set) Token: 0x06000FE6 RID: 4070 RVA: 0x00040390 File Offset: 0x0003F390
		internal X509Certificate RecipientCert
		{
			set
			{
				this.recipientTbsCert = CmsUtilities.GetTbsCertificateStructure(value);
				this.recipientPublicKey = value.GetPublicKey();
				this.info = this.recipientTbsCert.SubjectPublicKeyInfo;
			}
		}

		// Token: 0x1700035D RID: 861
		// (set) Token: 0x06000FE7 RID: 4071 RVA: 0x000403C8 File Offset: 0x0003F3C8
		internal AsymmetricKeyParameter RecipientPublicKey
		{
			set
			{
				this.recipientPublicKey = value;
				try
				{
					this.info = SubjectPublicKeyInfoFactory.CreateSubjectPublicKeyInfo(this.recipientPublicKey);
				}
				catch (IOException)
				{
					throw new ArgumentException("can't extract key algorithm from this key");
				}
			}
		}

		// Token: 0x1700035E RID: 862
		// (set) Token: 0x06000FE8 RID: 4072 RVA: 0x00040418 File Offset: 0x0003F418
		internal Asn1OctetString SubjectKeyIdentifier
		{
			set
			{
				this.subjectKeyIdentifier = value;
			}
		}

		// Token: 0x06000FE9 RID: 4073 RVA: 0x0004042C File Offset: 0x0003F42C
		public RecipientInfo Generate(KeyParameter contentEncryptionKey, SecureRandom random)
		{
			byte[] key = contentEncryptionKey.GetKey();
			AlgorithmIdentifier algorithmID = this.info.AlgorithmID;
			IWrapper wrapper = KeyTransRecipientInfoGenerator.Helper.CreateWrapper(algorithmID.Algorithm.Id);
			wrapper.Init(true, new ParametersWithRandom(this.recipientPublicKey, random));
			byte[] array = wrapper.Wrap(key, 0, key.Length);
			RecipientIdentifier recipientIdentifier;
			if (this.recipientTbsCert != null)
			{
				IssuerAndSerialNumber issuerAndSerialNumber = new IssuerAndSerialNumber(this.recipientTbsCert.Issuer, this.recipientTbsCert.SerialNumber.Value);
				recipientIdentifier = new RecipientIdentifier(issuerAndSerialNumber);
			}
			else
			{
				recipientIdentifier = new RecipientIdentifier(this.subjectKeyIdentifier);
			}
			return new RecipientInfo(new KeyTransRecipientInfo(recipientIdentifier, algorithmID, new DerOctetString(array)));
		}

		// Token: 0x040009D8 RID: 2520
		private static readonly CmsEnvelopedHelper Helper = CmsEnvelopedHelper.Instance;

		// Token: 0x040009D9 RID: 2521
		private TbsCertificateStructure recipientTbsCert;

		// Token: 0x040009DA RID: 2522
		private AsymmetricKeyParameter recipientPublicKey;

		// Token: 0x040009DB RID: 2523
		private Asn1OctetString subjectKeyIdentifier;

		// Token: 0x040009DC RID: 2524
		private SubjectPublicKeyInfo info;
	}
}
