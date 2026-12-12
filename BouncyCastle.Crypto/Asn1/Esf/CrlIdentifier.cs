using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Esf
{
	// Token: 0x0200008A RID: 138
	public class CrlIdentifier : Asn1Encodable
	{
		// Token: 0x060003B6 RID: 950 RVA: 0x0000ED24 File Offset: 0x0000DD24
		public static CrlIdentifier GetInstance(object obj)
		{
			if (obj == null || obj is CrlIdentifier)
			{
				return (CrlIdentifier)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new CrlIdentifier((Asn1Sequence)obj);
			}
			throw new ArgumentException("Unknown object in 'CrlIdentifier' factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x0000ED74 File Offset: 0x0000DD74
		private CrlIdentifier(Asn1Sequence seq)
		{
			if (seq == null)
			{
				throw new ArgumentNullException("seq");
			}
			if (seq.Count < 2 || seq.Count > 3)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count, "seq");
			}
			this.crlIssuer = X509Name.GetInstance(seq[0]);
			this.crlIssuedTime = DerUtcTime.GetInstance(seq[1]);
			if (seq.Count > 2)
			{
				this.crlNumber = DerInteger.GetInstance(seq[2]);
			}
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x0000EE08 File Offset: 0x0000DE08
		public CrlIdentifier(X509Name crlIssuer, DateTime crlIssuedTime)
			: this(crlIssuer, crlIssuedTime, null)
		{
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x0000EE20 File Offset: 0x0000DE20
		public CrlIdentifier(X509Name crlIssuer, DateTime crlIssuedTime, BigInteger crlNumber)
		{
			if (crlIssuer == null)
			{
				throw new ArgumentNullException("crlIssuer");
			}
			this.crlIssuer = crlIssuer;
			this.crlIssuedTime = new DerUtcTime(crlIssuedTime);
			if (crlNumber != null)
			{
				this.crlNumber = new DerInteger(crlNumber);
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060003BA RID: 954 RVA: 0x0000EE64 File Offset: 0x0000DE64
		public X509Name CrlIssuer
		{
			get
			{
				return this.crlIssuer;
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060003BB RID: 955 RVA: 0x0000EE78 File Offset: 0x0000DE78
		public DateTime CrlIssuedTime
		{
			get
			{
				return this.crlIssuedTime.ToAdjustedDateTime();
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060003BC RID: 956 RVA: 0x0000EE90 File Offset: 0x0000DE90
		public BigInteger CrlNumber
		{
			get
			{
				if (this.crlNumber != null)
				{
					return this.crlNumber.Value;
				}
				return null;
			}
		}

		// Token: 0x060003BD RID: 957 RVA: 0x0000EEB4 File Offset: 0x0000DEB4
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[]
			{
				this.crlIssuer.ToAsn1Object(),
				this.crlIssuedTime
			});
			if (this.crlNumber != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.crlNumber });
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x0400022E RID: 558
		private readonly X509Name crlIssuer;

		// Token: 0x0400022F RID: 559
		private readonly DerUtcTime crlIssuedTime;

		// Token: 0x04000230 RID: 560
		private readonly DerInteger crlNumber;
	}
}
