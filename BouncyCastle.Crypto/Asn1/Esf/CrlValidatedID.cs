using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Esf
{
	// Token: 0x0200008D RID: 141
	public class CrlValidatedID : Asn1Encodable
	{
		// Token: 0x060003CB RID: 971 RVA: 0x0000F328 File Offset: 0x0000E328
		public static CrlValidatedID GetInstance(object obj)
		{
			if (obj == null || obj is CrlValidatedID)
			{
				return (CrlValidatedID)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new CrlValidatedID((Asn1Sequence)obj);
			}
			throw new ArgumentException("Unknown object in 'CrlValidatedID' factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060003CC RID: 972 RVA: 0x0000F378 File Offset: 0x0000E378
		private CrlValidatedID(Asn1Sequence seq)
		{
			if (seq == null)
			{
				throw new ArgumentNullException("seq");
			}
			if (seq.Count < 1 || seq.Count > 2)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count, "seq");
			}
			this.crlHash = OtherHash.GetInstance(seq[0].ToAsn1Object());
			if (seq.Count > 1)
			{
				this.crlIdentifier = CrlIdentifier.GetInstance(seq[1].ToAsn1Object());
			}
		}

		// Token: 0x060003CD RID: 973 RVA: 0x0000F404 File Offset: 0x0000E404
		public CrlValidatedID(OtherHash crlHash)
			: this(crlHash, null)
		{
		}

		// Token: 0x060003CE RID: 974 RVA: 0x0000F41C File Offset: 0x0000E41C
		public CrlValidatedID(OtherHash crlHash, CrlIdentifier crlIdentifier)
		{
			if (crlHash == null)
			{
				throw new ArgumentNullException("crlHash");
			}
			this.crlHash = crlHash;
			this.crlIdentifier = crlIdentifier;
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060003CF RID: 975 RVA: 0x0000F44C File Offset: 0x0000E44C
		public OtherHash CrlHash
		{
			get
			{
				return this.crlHash;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x0000F460 File Offset: 0x0000E460
		public CrlIdentifier CrlIdentifier
		{
			get
			{
				return this.crlIdentifier;
			}
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x0000F474 File Offset: 0x0000E474
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.crlHash.ToAsn1Object() });
			if (this.crlIdentifier != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.crlIdentifier.ToAsn1Object() });
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000235 RID: 565
		private readonly OtherHash crlHash;

		// Token: 0x04000236 RID: 566
		private readonly CrlIdentifier crlIdentifier;
	}
}
