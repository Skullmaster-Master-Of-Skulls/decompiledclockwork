using System;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000289 RID: 649
	public class KekRecipientInformation : RecipientInformation
	{
		// Token: 0x06000FD2 RID: 4050 RVA: 0x0003FA6C File Offset: 0x0003EA6C
		internal KekRecipientInformation(KekRecipientInfo info, CmsSecureReadable secureReadable)
			: base(info.KeyEncryptionAlgorithm, secureReadable)
		{
			this.info = info;
			this.rid = new RecipientID();
			KekIdentifier kekID = info.KekID;
			this.rid.KeyIdentifier = kekID.KeyIdentifier.GetOctets();
		}

		// Token: 0x06000FD3 RID: 4051 RVA: 0x0003FAB8 File Offset: 0x0003EAB8
		public override CmsTypedStream GetContentStream(ICipherParameters key)
		{
			CmsTypedStream contentFromSessionKey;
			try
			{
				byte[] octets = this.info.EncryptedKey.GetOctets();
				IWrapper wrapper = WrapperUtilities.GetWrapper(this.keyEncAlg.Algorithm.Id);
				wrapper.Init(false, key);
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

		// Token: 0x040009D0 RID: 2512
		private KekRecipientInfo info;
	}
}
