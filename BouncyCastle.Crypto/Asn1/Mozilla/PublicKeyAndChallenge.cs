using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Mozilla
{
	// Token: 0x020000C4 RID: 196
	public class PublicKeyAndChallenge : Asn1Encodable
	{
		// Token: 0x0600050F RID: 1295 RVA: 0x00014A18 File Offset: 0x00013A18
		public static PublicKeyAndChallenge GetInstance(object obj)
		{
			if (obj is PublicKeyAndChallenge)
			{
				return (PublicKeyAndChallenge)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new PublicKeyAndChallenge((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in 'PublicKeyAndChallenge' factory : " + Platform.GetTypeName(obj) + ".");
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x00014A64 File Offset: 0x00013A64
		public PublicKeyAndChallenge(Asn1Sequence seq)
		{
			this.pkacSeq = seq;
			this.spki = SubjectPublicKeyInfo.GetInstance(seq[0]);
			this.challenge = DerIA5String.GetInstance(seq[1]);
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x00014AA4 File Offset: 0x00013AA4
		public override Asn1Object ToAsn1Object()
		{
			return this.pkacSeq;
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000512 RID: 1298 RVA: 0x00014AB8 File Offset: 0x00013AB8
		public SubjectPublicKeyInfo SubjectPublicKeyInfo
		{
			get
			{
				return this.spki;
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000513 RID: 1299 RVA: 0x00014ACC File Offset: 0x00013ACC
		public DerIA5String Challenge
		{
			get
			{
				return this.challenge;
			}
		}

		// Token: 0x04000327 RID: 807
		private Asn1Sequence pkacSeq;

		// Token: 0x04000328 RID: 808
		private SubjectPublicKeyInfo spki;

		// Token: 0x04000329 RID: 809
		private DerIA5String challenge;
	}
}
