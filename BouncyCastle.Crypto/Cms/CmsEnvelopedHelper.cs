using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.IO;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000268 RID: 616
	internal class CmsEnvelopedHelper
	{
		// Token: 0x06000EDC RID: 3804 RVA: 0x0003AACC File Offset: 0x00039ACC
		static CmsEnvelopedHelper()
		{
			CmsEnvelopedHelper.KeySizes.Add(CmsEnvelopedGenerator.DesEde3Cbc, 192);
			CmsEnvelopedHelper.KeySizes.Add(CmsEnvelopedGenerator.Aes128Cbc, 128);
			CmsEnvelopedHelper.KeySizes.Add(CmsEnvelopedGenerator.Aes192Cbc, 192);
			CmsEnvelopedHelper.KeySizes.Add(CmsEnvelopedGenerator.Aes256Cbc, 256);
			CmsEnvelopedHelper.BaseCipherNames.Add(CmsEnvelopedGenerator.DesEde3Cbc, "DESEDE");
			CmsEnvelopedHelper.BaseCipherNames.Add(CmsEnvelopedGenerator.Aes128Cbc, "AES");
			CmsEnvelopedHelper.BaseCipherNames.Add(CmsEnvelopedGenerator.Aes192Cbc, "AES");
			CmsEnvelopedHelper.BaseCipherNames.Add(CmsEnvelopedGenerator.Aes256Cbc, "AES");
		}

		// Token: 0x06000EDD RID: 3805 RVA: 0x0003ABAC File Offset: 0x00039BAC
		private string GetAsymmetricEncryptionAlgName(string encryptionAlgOid)
		{
			if (PkcsObjectIdentifiers.RsaEncryption.Id.Equals(encryptionAlgOid))
			{
				return "RSA/ECB/PKCS1Padding";
			}
			return encryptionAlgOid;
		}

		// Token: 0x06000EDE RID: 3806 RVA: 0x0003ABD4 File Offset: 0x00039BD4
		internal IBufferedCipher CreateAsymmetricCipher(string encryptionOid)
		{
			string asymmetricEncryptionAlgName = this.GetAsymmetricEncryptionAlgName(encryptionOid);
			if (!asymmetricEncryptionAlgName.Equals(encryptionOid))
			{
				try
				{
					return CipherUtilities.GetCipher(asymmetricEncryptionAlgName);
				}
				catch (SecurityUtilityException)
				{
				}
			}
			return CipherUtilities.GetCipher(encryptionOid);
		}

		// Token: 0x06000EDF RID: 3807 RVA: 0x0003AC24 File Offset: 0x00039C24
		internal IWrapper CreateWrapper(string encryptionOid)
		{
			IWrapper wrapper;
			try
			{
				wrapper = WrapperUtilities.GetWrapper(encryptionOid);
			}
			catch (SecurityUtilityException)
			{
				wrapper = WrapperUtilities.GetWrapper(this.GetAsymmetricEncryptionAlgName(encryptionOid));
			}
			return wrapper;
		}

		// Token: 0x06000EE0 RID: 3808 RVA: 0x0003AC68 File Offset: 0x00039C68
		internal string GetRfc3211WrapperName(string oid)
		{
			if (oid == null)
			{
				throw new ArgumentNullException("oid");
			}
			string text = (string)CmsEnvelopedHelper.BaseCipherNames[oid];
			if (text == null)
			{
				throw new ArgumentException("no name for " + oid, "oid");
			}
			return text + "RFC3211Wrap";
		}

		// Token: 0x06000EE1 RID: 3809 RVA: 0x0003ACB8 File Offset: 0x00039CB8
		internal int GetKeySize(string oid)
		{
			if (!CmsEnvelopedHelper.KeySizes.Contains(oid))
			{
				throw new ArgumentException("no keysize for " + oid, "oid");
			}
			return (int)CmsEnvelopedHelper.KeySizes[oid];
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x0003ACFC File Offset: 0x00039CFC
		internal static RecipientInformationStore BuildRecipientInformationStore(Asn1Set recipientInfos, CmsSecureReadable secureReadable)
		{
			IList list = Platform.CreateArrayList();
			for (int num = 0; num != recipientInfos.Count; num++)
			{
				RecipientInfo instance = RecipientInfo.GetInstance(recipientInfos[num]);
				CmsEnvelopedHelper.ReadRecipientInfo(list, instance, secureReadable);
			}
			return new RecipientInformationStore(list);
		}

		// Token: 0x06000EE3 RID: 3811 RVA: 0x0003AD3C File Offset: 0x00039D3C
		private static void ReadRecipientInfo(IList infos, RecipientInfo info, CmsSecureReadable secureReadable)
		{
			Asn1Encodable info2 = info.Info;
			if (info2 is KeyTransRecipientInfo)
			{
				infos.Add(new KeyTransRecipientInformation((KeyTransRecipientInfo)info2, secureReadable));
				return;
			}
			if (info2 is KekRecipientInfo)
			{
				infos.Add(new KekRecipientInformation((KekRecipientInfo)info2, secureReadable));
				return;
			}
			if (info2 is KeyAgreeRecipientInfo)
			{
				KeyAgreeRecipientInformation.ReadRecipientInfo(infos, (KeyAgreeRecipientInfo)info2, secureReadable);
				return;
			}
			if (info2 is PasswordRecipientInfo)
			{
				infos.Add(new PasswordRecipientInformation((PasswordRecipientInfo)info2, secureReadable));
			}
		}

		// Token: 0x04000953 RID: 2387
		internal static readonly CmsEnvelopedHelper Instance = new CmsEnvelopedHelper();

		// Token: 0x04000954 RID: 2388
		private static readonly IDictionary KeySizes = Platform.CreateHashtable();

		// Token: 0x04000955 RID: 2389
		private static readonly IDictionary BaseCipherNames = Platform.CreateHashtable();

		// Token: 0x02000269 RID: 617
		internal class CmsAuthenticatedSecureReadable : CmsSecureReadable
		{
			// Token: 0x06000EE5 RID: 3813 RVA: 0x0003ADD0 File Offset: 0x00039DD0
			internal CmsAuthenticatedSecureReadable(AlgorithmIdentifier algorithm, CmsReadable readable)
			{
				this.algorithm = algorithm;
				this.readable = readable;
			}

			// Token: 0x17000339 RID: 825
			// (get) Token: 0x06000EE6 RID: 3814 RVA: 0x0003ADF4 File Offset: 0x00039DF4
			public AlgorithmIdentifier Algorithm
			{
				get
				{
					return this.algorithm;
				}
			}

			// Token: 0x1700033A RID: 826
			// (get) Token: 0x06000EE7 RID: 3815 RVA: 0x0003AE08 File Offset: 0x00039E08
			public object CryptoObject
			{
				get
				{
					return this.mac;
				}
			}

			// Token: 0x06000EE8 RID: 3816 RVA: 0x0003AE1C File Offset: 0x00039E1C
			public CmsReadable GetReadable(KeyParameter sKey)
			{
				string id = this.algorithm.Algorithm.Id;
				try
				{
					this.mac = MacUtilities.GetMac(id);
					this.mac.Init(sKey);
				}
				catch (SecurityUtilityException ex)
				{
					throw new CmsException("couldn't create cipher.", ex);
				}
				catch (InvalidKeyException ex2)
				{
					throw new CmsException("key invalid in message.", ex2);
				}
				catch (IOException ex3)
				{
					throw new CmsException("error decoding algorithm parameters.", ex3);
				}
				CmsReadable cmsReadable;
				try
				{
					cmsReadable = new CmsProcessableInputStream(new TeeInputStream(this.readable.GetInputStream(), new MacOutputStream(this.mac)));
				}
				catch (IOException ex4)
				{
					throw new CmsException("error reading content.", ex4);
				}
				return cmsReadable;
			}

			// Token: 0x04000956 RID: 2390
			private AlgorithmIdentifier algorithm;

			// Token: 0x04000957 RID: 2391
			private IMac mac;

			// Token: 0x04000958 RID: 2392
			private CmsReadable readable;
		}

		// Token: 0x0200026A RID: 618
		internal class CmsEnvelopedSecureReadable : CmsSecureReadable
		{
			// Token: 0x06000EE9 RID: 3817 RVA: 0x0003AF14 File Offset: 0x00039F14
			internal CmsEnvelopedSecureReadable(AlgorithmIdentifier algorithm, CmsReadable readable)
			{
				this.algorithm = algorithm;
				this.readable = readable;
			}

			// Token: 0x1700033B RID: 827
			// (get) Token: 0x06000EEA RID: 3818 RVA: 0x0003AF38 File Offset: 0x00039F38
			public AlgorithmIdentifier Algorithm
			{
				get
				{
					return this.algorithm;
				}
			}

			// Token: 0x1700033C RID: 828
			// (get) Token: 0x06000EEB RID: 3819 RVA: 0x0003AF4C File Offset: 0x00039F4C
			public object CryptoObject
			{
				get
				{
					return this.cipher;
				}
			}

			// Token: 0x06000EEC RID: 3820 RVA: 0x0003AF60 File Offset: 0x00039F60
			public CmsReadable GetReadable(KeyParameter sKey)
			{
				try
				{
					this.cipher = CipherUtilities.GetCipher(this.algorithm.Algorithm);
					Asn1Encodable parameters = this.algorithm.Parameters;
					Asn1Object asn1Object = ((parameters == null) ? null : parameters.ToAsn1Object());
					ICipherParameters cipherParameters = sKey;
					if (asn1Object != null && !(asn1Object is Asn1Null))
					{
						cipherParameters = ParameterUtilities.GetCipherParameters(this.algorithm.Algorithm, cipherParameters, asn1Object);
					}
					else
					{
						string id = this.algorithm.Algorithm.Id;
						if (id.Equals(CmsEnvelopedGenerator.DesEde3Cbc) || id.Equals("1.3.6.1.4.1.188.7.1.1.2") || id.Equals("1.2.840.113533.7.66.10"))
						{
							cipherParameters = new ParametersWithIV(cipherParameters, new byte[8]);
						}
					}
					this.cipher.Init(false, cipherParameters);
				}
				catch (SecurityUtilityException ex)
				{
					throw new CmsException("couldn't create cipher.", ex);
				}
				catch (InvalidKeyException ex2)
				{
					throw new CmsException("key invalid in message.", ex2);
				}
				catch (IOException ex3)
				{
					throw new CmsException("error decoding algorithm parameters.", ex3);
				}
				CmsReadable cmsReadable;
				try
				{
					cmsReadable = new CmsProcessableInputStream(new CipherStream(this.readable.GetInputStream(), this.cipher, null));
				}
				catch (IOException ex4)
				{
					throw new CmsException("error reading content.", ex4);
				}
				return cmsReadable;
			}

			// Token: 0x04000959 RID: 2393
			private AlgorithmIdentifier algorithm;

			// Token: 0x0400095A RID: 2394
			private IBufferedCipher cipher;

			// Token: 0x0400095B RID: 2395
			private CmsReadable readable;
		}
	}
}
