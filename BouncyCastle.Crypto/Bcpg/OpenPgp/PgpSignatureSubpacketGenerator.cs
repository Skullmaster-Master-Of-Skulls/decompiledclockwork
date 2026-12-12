using System;
using System.Collections;
using Org.BouncyCastle.Bcpg.Sig;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x020005AE RID: 1454
	public class PgpSignatureSubpacketGenerator
	{
		// Token: 0x06002DCA RID: 11722 RVA: 0x000F1BBC File Offset: 0x000F0BBC
		public void SetRevocable(bool isCritical, bool isRevocable)
		{
			this.list.Add(new Revocable(isCritical, isRevocable));
		}

		// Token: 0x06002DCB RID: 11723 RVA: 0x000F1BDC File Offset: 0x000F0BDC
		public void SetExportable(bool isCritical, bool isExportable)
		{
			this.list.Add(new Exportable(isCritical, isExportable));
		}

		// Token: 0x06002DCC RID: 11724 RVA: 0x000F1BFC File Offset: 0x000F0BFC
		public void SetFeature(bool isCritical, byte feature)
		{
			this.list.Add(new Features(isCritical, feature));
		}

		// Token: 0x06002DCD RID: 11725 RVA: 0x000F1C1C File Offset: 0x000F0C1C
		public void SetTrust(bool isCritical, int depth, int trustAmount)
		{
			this.list.Add(new TrustSignature(isCritical, depth, trustAmount));
		}

		// Token: 0x06002DCE RID: 11726 RVA: 0x000F1C40 File Offset: 0x000F0C40
		public void SetKeyExpirationTime(bool isCritical, long seconds)
		{
			this.list.Add(new KeyExpirationTime(isCritical, seconds));
		}

		// Token: 0x06002DCF RID: 11727 RVA: 0x000F1C60 File Offset: 0x000F0C60
		public void SetSignatureExpirationTime(bool isCritical, long seconds)
		{
			this.list.Add(new SignatureExpirationTime(isCritical, seconds));
		}

		// Token: 0x06002DD0 RID: 11728 RVA: 0x000F1C80 File Offset: 0x000F0C80
		public void SetSignatureCreationTime(bool isCritical, DateTime date)
		{
			this.list.Add(new SignatureCreationTime(isCritical, date));
		}

		// Token: 0x06002DD1 RID: 11729 RVA: 0x000F1CA0 File Offset: 0x000F0CA0
		public void SetPreferredHashAlgorithms(bool isCritical, int[] algorithms)
		{
			this.list.Add(new PreferredAlgorithms(SignatureSubpacketTag.PreferredHashAlgorithms, isCritical, algorithms));
		}

		// Token: 0x06002DD2 RID: 11730 RVA: 0x000F1CC4 File Offset: 0x000F0CC4
		public void SetPreferredSymmetricAlgorithms(bool isCritical, int[] algorithms)
		{
			this.list.Add(new PreferredAlgorithms(SignatureSubpacketTag.PreferredSymmetricAlgorithms, isCritical, algorithms));
		}

		// Token: 0x06002DD3 RID: 11731 RVA: 0x000F1CE8 File Offset: 0x000F0CE8
		public void SetPreferredCompressionAlgorithms(bool isCritical, int[] algorithms)
		{
			this.list.Add(new PreferredAlgorithms(SignatureSubpacketTag.PreferredCompressionAlgorithms, isCritical, algorithms));
		}

		// Token: 0x06002DD4 RID: 11732 RVA: 0x000F1D0C File Offset: 0x000F0D0C
		public void SetKeyFlags(bool isCritical, int flags)
		{
			this.list.Add(new KeyFlags(isCritical, flags));
		}

		// Token: 0x06002DD5 RID: 11733 RVA: 0x000F1D2C File Offset: 0x000F0D2C
		public void SetSignerUserId(bool isCritical, string userId)
		{
			if (userId == null)
			{
				throw new ArgumentNullException("userId");
			}
			this.list.Add(new SignerUserId(isCritical, userId));
		}

		// Token: 0x06002DD6 RID: 11734 RVA: 0x000F1D5C File Offset: 0x000F0D5C
		public void SetSignerUserId(bool isCritical, byte[] rawUserId)
		{
			if (rawUserId == null)
			{
				throw new ArgumentNullException("rawUserId");
			}
			this.list.Add(new SignerUserId(isCritical, false, rawUserId));
		}

		// Token: 0x06002DD7 RID: 11735 RVA: 0x000F1D8C File Offset: 0x000F0D8C
		public void SetEmbeddedSignature(bool isCritical, PgpSignature pgpSignature)
		{
			byte[] encoded = pgpSignature.GetEncoded();
			byte[] array;
			if (encoded.Length - 1 > 256)
			{
				array = new byte[encoded.Length - 3];
			}
			else
			{
				array = new byte[encoded.Length - 2];
			}
			Array.Copy(encoded, encoded.Length - array.Length, array, 0, array.Length);
			this.list.Add(new EmbeddedSignature(isCritical, false, array));
		}

		// Token: 0x06002DD8 RID: 11736 RVA: 0x000F1DEC File Offset: 0x000F0DEC
		public void SetPrimaryUserId(bool isCritical, bool isPrimaryUserId)
		{
			this.list.Add(new PrimaryUserId(isCritical, isPrimaryUserId));
		}

		// Token: 0x06002DD9 RID: 11737 RVA: 0x000F1E0C File Offset: 0x000F0E0C
		public void SetNotationData(bool isCritical, bool isHumanReadable, string notationName, string notationValue)
		{
			this.list.Add(new NotationData(isCritical, isHumanReadable, notationName, notationValue));
		}

		// Token: 0x06002DDA RID: 11738 RVA: 0x000F1E30 File Offset: 0x000F0E30
		public void SetRevocationReason(bool isCritical, RevocationReasonTag reason, string description)
		{
			this.list.Add(new RevocationReason(isCritical, reason, description));
		}

		// Token: 0x06002DDB RID: 11739 RVA: 0x000F1E54 File Offset: 0x000F0E54
		public void SetRevocationKey(bool isCritical, PublicKeyAlgorithmTag keyAlgorithm, byte[] fingerprint)
		{
			this.list.Add(new RevocationKey(isCritical, RevocationKeyTag.ClassDefault, keyAlgorithm, fingerprint));
		}

		// Token: 0x06002DDC RID: 11740 RVA: 0x000F1E7C File Offset: 0x000F0E7C
		public void SetIssuerKeyID(bool isCritical, long keyID)
		{
			this.list.Add(new IssuerKeyId(isCritical, keyID));
		}

		// Token: 0x06002DDD RID: 11741 RVA: 0x000F1E9C File Offset: 0x000F0E9C
		public PgpSignatureSubpacketVector Generate()
		{
			SignatureSubpacket[] array = new SignatureSubpacket[this.list.Count];
			for (int i = 0; i < this.list.Count; i++)
			{
				array[i] = (SignatureSubpacket)this.list[i];
			}
			return new PgpSignatureSubpacketVector(array);
		}

		// Token: 0x040016CC RID: 5836
		private IList list = Platform.CreateArrayList();
	}
}
