using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Esf
{
	// Token: 0x02000091 RID: 145
	public class OcspResponsesID : Asn1Encodable
	{
		// Token: 0x060003E0 RID: 992 RVA: 0x0000F8C8 File Offset: 0x0000E8C8
		public static OcspResponsesID GetInstance(object obj)
		{
			if (obj == null || obj is OcspResponsesID)
			{
				return (OcspResponsesID)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new OcspResponsesID((Asn1Sequence)obj);
			}
			throw new ArgumentException("Unknown object in 'OcspResponsesID' factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x0000F918 File Offset: 0x0000E918
		private OcspResponsesID(Asn1Sequence seq)
		{
			if (seq == null)
			{
				throw new ArgumentNullException("seq");
			}
			if (seq.Count < 1 || seq.Count > 2)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count, "seq");
			}
			this.ocspIdentifier = OcspIdentifier.GetInstance(seq[0].ToAsn1Object());
			if (seq.Count > 1)
			{
				this.ocspRepHash = OtherHash.GetInstance(seq[1].ToAsn1Object());
			}
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x0000F9A4 File Offset: 0x0000E9A4
		public OcspResponsesID(OcspIdentifier ocspIdentifier)
			: this(ocspIdentifier, null)
		{
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x0000F9BC File Offset: 0x0000E9BC
		public OcspResponsesID(OcspIdentifier ocspIdentifier, OtherHash ocspRepHash)
		{
			if (ocspIdentifier == null)
			{
				throw new ArgumentNullException("ocspIdentifier");
			}
			this.ocspIdentifier = ocspIdentifier;
			this.ocspRepHash = ocspRepHash;
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060003E4 RID: 996 RVA: 0x0000F9EC File Offset: 0x0000E9EC
		public OcspIdentifier OcspIdentifier
		{
			get
			{
				return this.ocspIdentifier;
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060003E5 RID: 997 RVA: 0x0000FA00 File Offset: 0x0000EA00
		public OtherHash OcspRepHash
		{
			get
			{
				return this.ocspRepHash;
			}
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x0000FA14 File Offset: 0x0000EA14
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.ocspIdentifier.ToAsn1Object() });
			if (this.ocspRepHash != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.ocspRepHash.ToAsn1Object() });
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000248 RID: 584
		private readonly OcspIdentifier ocspIdentifier;

		// Token: 0x04000249 RID: 585
		private readonly OtherHash ocspRepHash;
	}
}
