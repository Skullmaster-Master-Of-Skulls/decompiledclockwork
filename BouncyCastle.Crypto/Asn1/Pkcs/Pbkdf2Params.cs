using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Pkcs
{
	// Token: 0x020000EC RID: 236
	public class Pbkdf2Params : Asn1Encodable
	{
		// Token: 0x0600061B RID: 1563 RVA: 0x000181F8 File Offset: 0x000171F8
		public static Pbkdf2Params GetInstance(object obj)
		{
			if (obj == null || obj is Pbkdf2Params)
			{
				return (Pbkdf2Params)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new Pbkdf2Params((Asn1Sequence)obj);
			}
			throw new ArgumentException("Unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x00018248 File Offset: 0x00017248
		public Pbkdf2Params(Asn1Sequence seq)
		{
			if (seq.Count < 2 || seq.Count > 4)
			{
				throw new ArgumentException("Wrong number of elements in sequence", "seq");
			}
			this.octStr = (Asn1OctetString)seq[0];
			this.iterationCount = (DerInteger)seq[1];
			Asn1Encodable asn1Encodable = null;
			Asn1Encodable asn1Encodable2 = null;
			if (seq.Count > 3)
			{
				asn1Encodable = seq[2];
				asn1Encodable2 = seq[3];
			}
			else if (seq.Count > 2)
			{
				if (seq[2] is DerInteger)
				{
					asn1Encodable = seq[2];
				}
				else
				{
					asn1Encodable2 = seq[2];
				}
			}
			if (asn1Encodable != null)
			{
				this.keyLength = (DerInteger)asn1Encodable;
			}
			if (asn1Encodable2 != null)
			{
				this.prf = AlgorithmIdentifier.GetInstance(asn1Encodable2);
			}
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x00018308 File Offset: 0x00017308
		public Pbkdf2Params(byte[] salt, int iterationCount)
		{
			this.octStr = new DerOctetString(salt);
			this.iterationCount = new DerInteger(iterationCount);
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x00018334 File Offset: 0x00017334
		public Pbkdf2Params(byte[] salt, int iterationCount, int keyLength)
			: this(salt, iterationCount)
		{
			this.keyLength = new DerInteger(keyLength);
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x00018358 File Offset: 0x00017358
		public Pbkdf2Params(byte[] salt, int iterationCount, int keyLength, AlgorithmIdentifier prf)
			: this(salt, iterationCount, keyLength)
		{
			this.prf = prf;
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x00018378 File Offset: 0x00017378
		public Pbkdf2Params(byte[] salt, int iterationCount, AlgorithmIdentifier prf)
			: this(salt, iterationCount)
		{
			this.prf = prf;
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x00018394 File Offset: 0x00017394
		public byte[] GetSalt()
		{
			return this.octStr.GetOctets();
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000622 RID: 1570 RVA: 0x000183AC File Offset: 0x000173AC
		public BigInteger IterationCount
		{
			get
			{
				return this.iterationCount.Value;
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000623 RID: 1571 RVA: 0x000183C4 File Offset: 0x000173C4
		public BigInteger KeyLength
		{
			get
			{
				if (this.keyLength != null)
				{
					return this.keyLength.Value;
				}
				return null;
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000624 RID: 1572 RVA: 0x000183E8 File Offset: 0x000173E8
		public bool IsDefaultPrf
		{
			get
			{
				return this.prf == null || this.prf.Equals(Pbkdf2Params.algid_hmacWithSHA1);
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000625 RID: 1573 RVA: 0x00018410 File Offset: 0x00017410
		public AlgorithmIdentifier Prf
		{
			get
			{
				if (this.prf == null)
				{
					return Pbkdf2Params.algid_hmacWithSHA1;
				}
				return this.prf;
			}
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x00018434 File Offset: 0x00017434
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.octStr, this.iterationCount });
			if (this.keyLength != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.keyLength });
			}
			if (!this.IsDefaultPrf)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.prf });
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x040003C8 RID: 968
		private static AlgorithmIdentifier algid_hmacWithSHA1 = new AlgorithmIdentifier(PkcsObjectIdentifiers.IdHmacWithSha1, DerNull.Instance);

		// Token: 0x040003C9 RID: 969
		private readonly Asn1OctetString octStr;

		// Token: 0x040003CA RID: 970
		private readonly DerInteger iterationCount;

		// Token: 0x040003CB RID: 971
		private readonly DerInteger keyLength;

		// Token: 0x040003CC RID: 972
		private readonly AlgorithmIdentifier prf;
	}
}
