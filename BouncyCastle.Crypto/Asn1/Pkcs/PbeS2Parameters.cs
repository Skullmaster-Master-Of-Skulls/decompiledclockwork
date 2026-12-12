using System;

namespace Org.BouncyCastle.Asn1.Pkcs
{
	// Token: 0x020000EB RID: 235
	public class PbeS2Parameters : Asn1Encodable
	{
		// Token: 0x06000615 RID: 1557 RVA: 0x000180C0 File Offset: 0x000170C0
		public static PbeS2Parameters GetInstance(object obj)
		{
			if (obj == null)
			{
				return null;
			}
			PbeS2Parameters pbeS2Parameters = obj as PbeS2Parameters;
			if (pbeS2Parameters != null)
			{
				return pbeS2Parameters;
			}
			return new PbeS2Parameters(Asn1Sequence.GetInstance(obj));
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x000180EC File Offset: 0x000170EC
		public PbeS2Parameters(KeyDerivationFunc keyDevFunc, EncryptionScheme encScheme)
		{
			this.func = keyDevFunc;
			this.scheme = encScheme;
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x00018110 File Offset: 0x00017110
		[Obsolete("Use GetInstance() instead")]
		public PbeS2Parameters(Asn1Sequence seq)
		{
			if (seq.Count != 2)
			{
				throw new ArgumentException("Wrong number of elements in sequence", "seq");
			}
			Asn1Sequence asn1Sequence = (Asn1Sequence)seq[0].ToAsn1Object();
			if (asn1Sequence[0].Equals(PkcsObjectIdentifiers.IdPbkdf2))
			{
				this.func = new KeyDerivationFunc(PkcsObjectIdentifiers.IdPbkdf2, Pbkdf2Params.GetInstance(asn1Sequence[1]));
			}
			else
			{
				this.func = new KeyDerivationFunc(asn1Sequence);
			}
			this.scheme = EncryptionScheme.GetInstance(seq[1].ToAsn1Object());
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000618 RID: 1560 RVA: 0x000181A4 File Offset: 0x000171A4
		public KeyDerivationFunc KeyDerivationFunc
		{
			get
			{
				return this.func;
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000619 RID: 1561 RVA: 0x000181B8 File Offset: 0x000171B8
		public EncryptionScheme EncryptionScheme
		{
			get
			{
				return this.scheme;
			}
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x000181CC File Offset: 0x000171CC
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.func, this.scheme });
		}

		// Token: 0x040003C6 RID: 966
		private readonly KeyDerivationFunc func;

		// Token: 0x040003C7 RID: 967
		private readonly EncryptionScheme scheme;
	}
}
