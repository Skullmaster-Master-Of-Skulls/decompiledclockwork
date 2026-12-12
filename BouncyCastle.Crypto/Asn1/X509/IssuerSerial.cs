using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000163 RID: 355
	public class IssuerSerial : Asn1Encodable
	{
		// Token: 0x060008DC RID: 2268 RVA: 0x00023F38 File Offset: 0x00022F38
		public static IssuerSerial GetInstance(object obj)
		{
			if (obj == null || obj is IssuerSerial)
			{
				return (IssuerSerial)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new IssuerSerial((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060008DD RID: 2269 RVA: 0x00023F88 File Offset: 0x00022F88
		public static IssuerSerial GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return IssuerSerial.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x00023FA4 File Offset: 0x00022FA4
		private IssuerSerial(Asn1Sequence seq)
		{
			if (seq.Count != 2 && seq.Count != 3)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count);
			}
			this.issuer = GeneralNames.GetInstance(seq[0]);
			this.serial = DerInteger.GetInstance(seq[1]);
			if (seq.Count == 3)
			{
				this.issuerUid = DerBitString.GetInstance(seq[2]);
			}
		}

		// Token: 0x060008DF RID: 2271 RVA: 0x00024024 File Offset: 0x00023024
		public IssuerSerial(GeneralNames issuer, DerInteger serial)
		{
			this.issuer = issuer;
			this.serial = serial;
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x060008E0 RID: 2272 RVA: 0x00024048 File Offset: 0x00023048
		public GeneralNames Issuer
		{
			get
			{
				return this.issuer;
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x060008E1 RID: 2273 RVA: 0x0002405C File Offset: 0x0002305C
		public DerInteger Serial
		{
			get
			{
				return this.serial;
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x060008E2 RID: 2274 RVA: 0x00024070 File Offset: 0x00023070
		public DerBitString IssuerUid
		{
			get
			{
				return this.issuerUid;
			}
		}

		// Token: 0x060008E3 RID: 2275 RVA: 0x00024084 File Offset: 0x00023084
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.issuer, this.serial });
			if (this.issuerUid != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.issuerUid });
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x040005EF RID: 1519
		internal readonly GeneralNames issuer;

		// Token: 0x040005F0 RID: 1520
		internal readonly DerInteger serial;

		// Token: 0x040005F1 RID: 1521
		internal readonly DerBitString issuerUid;
	}
}
