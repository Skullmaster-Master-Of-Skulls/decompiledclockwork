using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Ocsp;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.X509;

namespace Org.BouncyCastle.Ocsp
{
	// Token: 0x02000580 RID: 1408
	public class RespID
	{
		// Token: 0x06002C0D RID: 11277 RVA: 0x000E7A10 File Offset: 0x000E6A10
		public RespID(ResponderID id)
		{
			this.id = id;
		}

		// Token: 0x06002C0E RID: 11278 RVA: 0x000E7A2C File Offset: 0x000E6A2C
		public RespID(X509Name name)
		{
			this.id = new ResponderID(name);
		}

		// Token: 0x06002C0F RID: 11279 RVA: 0x000E7A4C File Offset: 0x000E6A4C
		public RespID(AsymmetricKeyParameter publicKey)
		{
			try
			{
				SubjectPublicKeyInfo subjectPublicKeyInfo = SubjectPublicKeyInfoFactory.CreateSubjectPublicKeyInfo(publicKey);
				byte[] array = DigestUtilities.CalculateDigest("SHA1", subjectPublicKeyInfo.PublicKeyData.GetBytes());
				this.id = new ResponderID(new DerOctetString(array));
			}
			catch (Exception ex)
			{
				throw new OcspException("problem creating ID: " + ex, ex);
			}
		}

		// Token: 0x06002C10 RID: 11280 RVA: 0x000E7AC0 File Offset: 0x000E6AC0
		public ResponderID ToAsn1Object()
		{
			return this.id;
		}

		// Token: 0x06002C11 RID: 11281 RVA: 0x000E7AD4 File Offset: 0x000E6AD4
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			RespID respID = obj as RespID;
			return respID != null && this.id.Equals(respID.id);
		}

		// Token: 0x06002C12 RID: 11282 RVA: 0x000E7B04 File Offset: 0x000E6B04
		public override int GetHashCode()
		{
			return this.id.GetHashCode();
		}

		// Token: 0x0400161F RID: 5663
		internal readonly ResponderID id;
	}
}
