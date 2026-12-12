using System;
using Org.BouncyCastle.Asn1.Oiw;
using Org.BouncyCastle.Asn1.X509;

namespace Org.BouncyCastle.Asn1.Esf
{
	// Token: 0x02000093 RID: 147
	public class OtherHash : Asn1Encodable, IAsn1Choice
	{
		// Token: 0x060003EE RID: 1006 RVA: 0x0000FC08 File Offset: 0x0000EC08
		public static OtherHash GetInstance(object obj)
		{
			if (obj == null || obj is OtherHash)
			{
				return (OtherHash)obj;
			}
			if (obj is Asn1OctetString)
			{
				return new OtherHash((Asn1OctetString)obj);
			}
			return new OtherHash(OtherHashAlgAndValue.GetInstance(obj));
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x0000FC48 File Offset: 0x0000EC48
		public OtherHash(byte[] sha1Hash)
		{
			if (sha1Hash == null)
			{
				throw new ArgumentNullException("sha1Hash");
			}
			this.sha1Hash = new DerOctetString(sha1Hash);
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x0000FC78 File Offset: 0x0000EC78
		public OtherHash(Asn1OctetString sha1Hash)
		{
			if (sha1Hash == null)
			{
				throw new ArgumentNullException("sha1Hash");
			}
			this.sha1Hash = sha1Hash;
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0000FCA0 File Offset: 0x0000ECA0
		public OtherHash(OtherHashAlgAndValue otherHash)
		{
			if (otherHash == null)
			{
				throw new ArgumentNullException("otherHash");
			}
			this.otherHash = otherHash;
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x0000FCC8 File Offset: 0x0000ECC8
		public AlgorithmIdentifier HashAlgorithm
		{
			get
			{
				if (this.otherHash != null)
				{
					return this.otherHash.HashAlgorithm;
				}
				return new AlgorithmIdentifier(OiwObjectIdentifiers.IdSha1);
			}
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x0000FCF4 File Offset: 0x0000ECF4
		public byte[] GetHashValue()
		{
			if (this.otherHash != null)
			{
				return this.otherHash.GetHashValue();
			}
			return this.sha1Hash.GetOctets();
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x0000FD20 File Offset: 0x0000ED20
		public override Asn1Object ToAsn1Object()
		{
			if (this.otherHash != null)
			{
				return this.otherHash.ToAsn1Object();
			}
			return this.sha1Hash;
		}

		// Token: 0x0400024C RID: 588
		private readonly Asn1OctetString sha1Hash;

		// Token: 0x0400024D RID: 589
		private readonly OtherHashAlgAndValue otherHash;
	}
}
