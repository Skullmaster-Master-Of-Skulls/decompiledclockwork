using System;
using System.Collections;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;

namespace Org.BouncyCastle.Asn1.Esf
{
	// Token: 0x02000090 RID: 144
	public class OcspListID : Asn1Encodable
	{
		// Token: 0x060003DA RID: 986 RVA: 0x0000F6CC File Offset: 0x0000E6CC
		public static OcspListID GetInstance(object obj)
		{
			if (obj == null || obj is OcspListID)
			{
				return (OcspListID)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new OcspListID((Asn1Sequence)obj);
			}
			throw new ArgumentException("Unknown object in 'OcspListID' factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060003DB RID: 987 RVA: 0x0000F71C File Offset: 0x0000E71C
		private OcspListID(Asn1Sequence seq)
		{
			if (seq == null)
			{
				throw new ArgumentNullException("seq");
			}
			if (seq.Count != 1)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count, "seq");
			}
			this.ocspResponses = (Asn1Sequence)seq[0].ToAsn1Object();
			foreach (object obj in this.ocspResponses)
			{
				Asn1Encodable asn1Encodable = (Asn1Encodable)obj;
				OcspResponsesID.GetInstance(asn1Encodable.ToAsn1Object());
			}
		}

		// Token: 0x060003DC RID: 988 RVA: 0x0000F7DC File Offset: 0x0000E7DC
		public OcspListID(params OcspResponsesID[] ocspResponses)
		{
			if (ocspResponses == null)
			{
				throw new ArgumentNullException("ocspResponses");
			}
			this.ocspResponses = new DerSequence(ocspResponses);
		}

		// Token: 0x060003DD RID: 989 RVA: 0x0000F80C File Offset: 0x0000E80C
		public OcspListID(IEnumerable ocspResponses)
		{
			if (ocspResponses == null)
			{
				throw new ArgumentNullException("ocspResponses");
			}
			if (!CollectionUtilities.CheckElementsAreOfType(ocspResponses, typeof(OcspResponsesID)))
			{
				throw new ArgumentException("Must contain only 'OcspResponsesID' objects", "ocspResponses");
			}
			this.ocspResponses = new DerSequence(Asn1EncodableVector.FromEnumerable(ocspResponses));
		}

		// Token: 0x060003DE RID: 990 RVA: 0x0000F860 File Offset: 0x0000E860
		public OcspResponsesID[] GetOcspResponses()
		{
			OcspResponsesID[] array = new OcspResponsesID[this.ocspResponses.Count];
			for (int i = 0; i < this.ocspResponses.Count; i++)
			{
				array[i] = OcspResponsesID.GetInstance(this.ocspResponses[i].ToAsn1Object());
			}
			return array;
		}

		// Token: 0x060003DF RID: 991 RVA: 0x0000F8B0 File Offset: 0x0000E8B0
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(this.ocspResponses);
		}

		// Token: 0x04000247 RID: 583
		private readonly Asn1Sequence ocspResponses;
	}
}
