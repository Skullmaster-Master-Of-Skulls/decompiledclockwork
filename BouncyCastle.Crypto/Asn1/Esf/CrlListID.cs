using System;
using System.Collections;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;

namespace Org.BouncyCastle.Asn1.Esf
{
	// Token: 0x0200008B RID: 139
	public class CrlListID : Asn1Encodable
	{
		// Token: 0x060003BE RID: 958 RVA: 0x0000EF0C File Offset: 0x0000DF0C
		public static CrlListID GetInstance(object obj)
		{
			if (obj == null || obj is CrlListID)
			{
				return (CrlListID)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new CrlListID((Asn1Sequence)obj);
			}
			throw new ArgumentException("Unknown object in 'CrlListID' factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060003BF RID: 959 RVA: 0x0000EF5C File Offset: 0x0000DF5C
		private CrlListID(Asn1Sequence seq)
		{
			if (seq == null)
			{
				throw new ArgumentNullException("seq");
			}
			if (seq.Count != 1)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count, "seq");
			}
			this.crls = (Asn1Sequence)seq[0].ToAsn1Object();
			foreach (object obj in this.crls)
			{
				Asn1Encodable asn1Encodable = (Asn1Encodable)obj;
				CrlValidatedID.GetInstance(asn1Encodable.ToAsn1Object());
			}
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x0000F01C File Offset: 0x0000E01C
		public CrlListID(params CrlValidatedID[] crls)
		{
			if (crls == null)
			{
				throw new ArgumentNullException("crls");
			}
			this.crls = new DerSequence(crls);
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x0000F04C File Offset: 0x0000E04C
		public CrlListID(IEnumerable crls)
		{
			if (crls == null)
			{
				throw new ArgumentNullException("crls");
			}
			if (!CollectionUtilities.CheckElementsAreOfType(crls, typeof(CrlValidatedID)))
			{
				throw new ArgumentException("Must contain only 'CrlValidatedID' objects", "crls");
			}
			this.crls = new DerSequence(Asn1EncodableVector.FromEnumerable(crls));
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x0000F0A0 File Offset: 0x0000E0A0
		public CrlValidatedID[] GetCrls()
		{
			CrlValidatedID[] array = new CrlValidatedID[this.crls.Count];
			for (int i = 0; i < this.crls.Count; i++)
			{
				array[i] = CrlValidatedID.GetInstance(this.crls[i].ToAsn1Object());
			}
			return array;
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x0000F0F0 File Offset: 0x0000E0F0
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(this.crls);
		}

		// Token: 0x04000231 RID: 561
		private readonly Asn1Sequence crls;
	}
}
