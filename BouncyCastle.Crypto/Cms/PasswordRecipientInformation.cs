using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000295 RID: 661
	public class PasswordRecipientInformation : RecipientInformation
	{
		// Token: 0x0600102B RID: 4139 RVA: 0x0004131C File Offset: 0x0004031C
		internal PasswordRecipientInformation(PasswordRecipientInfo info, CmsSecureReadable secureReadable)
			: base(info.KeyEncryptionAlgorithm, secureReadable)
		{
			this.info = info;
			this.rid = new RecipientID();
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x0600102C RID: 4140 RVA: 0x00041348 File Offset: 0x00040348
		public virtual AlgorithmIdentifier KeyDerivationAlgorithm
		{
			get
			{
				return this.info.KeyDerivationAlgorithm;
			}
		}

		// Token: 0x0600102D RID: 4141 RVA: 0x00041360 File Offset: 0x00040360
		public override CmsTypedStream GetContentStream(ICipherParameters key)
		{
			CmsTypedStream contentFromSessionKey;
			try
			{
				AlgorithmIdentifier instance = AlgorithmIdentifier.GetInstance(this.info.KeyEncryptionAlgorithm);
				Asn1Sequence asn1Sequence = (Asn1Sequence)instance.Parameters;
				byte[] octets = this.info.EncryptedKey.GetOctets();
				string id = DerObjectIdentifier.GetInstance(asn1Sequence[0]).Id;
				string rfc3211WrapperName = CmsEnvelopedHelper.Instance.GetRfc3211WrapperName(id);
				IWrapper wrapper = WrapperUtilities.GetWrapper(rfc3211WrapperName);
				byte[] octets2 = Asn1OctetString.GetInstance(asn1Sequence[1]).GetOctets();
				ICipherParameters cipherParameters = ((CmsPbeKey)key).GetEncoded(id);
				cipherParameters = new ParametersWithIV(cipherParameters, octets2);
				wrapper.Init(false, cipherParameters);
				KeyParameter keyParameter = ParameterUtilities.CreateKeyParameter(base.GetContentAlgorithmName(), wrapper.Unwrap(octets, 0, octets.Length));
				contentFromSessionKey = base.GetContentFromSessionKey(keyParameter);
			}
			catch (SecurityUtilityException ex)
			{
				throw new CmsException("couldn't create cipher.", ex);
			}
			catch (InvalidKeyException ex2)
			{
				throw new CmsException("key invalid in message.", ex2);
			}
			return contentFromSessionKey;
		}

		// Token: 0x040009F4 RID: 2548
		private readonly PasswordRecipientInfo info;
	}
}
