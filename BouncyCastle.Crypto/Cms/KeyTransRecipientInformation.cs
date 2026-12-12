using System;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x0200028D RID: 653
	public class KeyTransRecipientInformation : RecipientInformation
	{
		// Token: 0x06000FEB RID: 4075 RVA: 0x000404F0 File Offset: 0x0003F4F0
		internal KeyTransRecipientInformation(KeyTransRecipientInfo info, CmsSecureReadable secureReadable)
			: base(info.KeyEncryptionAlgorithm, secureReadable)
		{
			this.info = info;
			this.rid = new RecipientID();
			RecipientIdentifier recipientIdentifier = info.RecipientIdentifier;
			try
			{
				if (recipientIdentifier.IsTagged)
				{
					Asn1OctetString instance = Asn1OctetString.GetInstance(recipientIdentifier.ID);
					this.rid.SubjectKeyIdentifier = instance.GetOctets();
				}
				else
				{
					Org.BouncyCastle.Asn1.Cms.IssuerAndSerialNumber instance2 = Org.BouncyCastle.Asn1.Cms.IssuerAndSerialNumber.GetInstance(recipientIdentifier.ID);
					this.rid.Issuer = instance2.Name;
					this.rid.SerialNumber = instance2.SerialNumber.Value;
				}
			}
			catch (IOException)
			{
				throw new ArgumentException("invalid rid in KeyTransRecipientInformation");
			}
		}

		// Token: 0x06000FEC RID: 4076 RVA: 0x000405A8 File Offset: 0x0003F5A8
		private string GetExchangeEncryptionAlgorithmName(DerObjectIdentifier oid)
		{
			if (PkcsObjectIdentifiers.RsaEncryption.Equals(oid))
			{
				return "RSA//PKCS1Padding";
			}
			return oid.Id;
		}

		// Token: 0x06000FED RID: 4077 RVA: 0x000405D0 File Offset: 0x0003F5D0
		internal KeyParameter UnwrapKey(ICipherParameters key)
		{
			byte[] octets = this.info.EncryptedKey.GetOctets();
			string exchangeEncryptionAlgorithmName = this.GetExchangeEncryptionAlgorithmName(this.keyEncAlg.Algorithm);
			KeyParameter keyParameter;
			try
			{
				IWrapper wrapper = WrapperUtilities.GetWrapper(exchangeEncryptionAlgorithmName);
				wrapper.Init(false, key);
				keyParameter = ParameterUtilities.CreateKeyParameter(base.GetContentAlgorithmName(), wrapper.Unwrap(octets, 0, octets.Length));
			}
			catch (SecurityUtilityException ex)
			{
				throw new CmsException("couldn't create cipher.", ex);
			}
			catch (InvalidKeyException ex2)
			{
				throw new CmsException("key invalid in message.", ex2);
			}
			catch (DataLengthException ex3)
			{
				throw new CmsException("illegal blocksize in message.", ex3);
			}
			catch (InvalidCipherTextException ex4)
			{
				throw new CmsException("bad padding in message.", ex4);
			}
			return keyParameter;
		}

		// Token: 0x06000FEE RID: 4078 RVA: 0x000406CC File Offset: 0x0003F6CC
		public override CmsTypedStream GetContentStream(ICipherParameters key)
		{
			KeyParameter keyParameter = this.UnwrapKey(key);
			return base.GetContentFromSessionKey(keyParameter);
		}

		// Token: 0x040009DD RID: 2525
		private KeyTransRecipientInfo info;
	}
}
