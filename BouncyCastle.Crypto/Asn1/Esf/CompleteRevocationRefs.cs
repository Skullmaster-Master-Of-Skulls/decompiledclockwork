using System;
using System.Collections;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;

namespace Org.BouncyCastle.Asn1.Esf
{
	// Token: 0x02000089 RID: 137
	public class CompleteRevocationRefs : Asn1Encodable
	{
		// Token: 0x060003B0 RID: 944 RVA: 0x0000EB6C File Offset: 0x0000DB6C
		public static CompleteRevocationRefs GetInstance(object obj)
		{
			if (obj == null || obj is CompleteRevocationRefs)
			{
				return (CompleteRevocationRefs)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new CompleteRevocationRefs((Asn1Sequence)obj);
			}
			throw new ArgumentException("Unknown object in 'CompleteRevocationRefs' factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x0000EBBC File Offset: 0x0000DBBC
		private CompleteRevocationRefs(Asn1Sequence seq)
		{
			if (seq == null)
			{
				throw new ArgumentNullException("seq");
			}
			foreach (object obj in seq)
			{
				Asn1Encodable asn1Encodable = (Asn1Encodable)obj;
				CrlOcspRef.GetInstance(asn1Encodable.ToAsn1Object());
			}
			this.crlOcspRefs = seq;
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x0000EC3C File Offset: 0x0000DC3C
		public CompleteRevocationRefs(params CrlOcspRef[] crlOcspRefs)
		{
			if (crlOcspRefs == null)
			{
				throw new ArgumentNullException("crlOcspRefs");
			}
			this.crlOcspRefs = new DerSequence(crlOcspRefs);
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x0000EC6C File Offset: 0x0000DC6C
		public CompleteRevocationRefs(IEnumerable crlOcspRefs)
		{
			if (crlOcspRefs == null)
			{
				throw new ArgumentNullException("crlOcspRefs");
			}
			if (!CollectionUtilities.CheckElementsAreOfType(crlOcspRefs, typeof(CrlOcspRef)))
			{
				throw new ArgumentException("Must contain only 'CrlOcspRef' objects", "crlOcspRefs");
			}
			this.crlOcspRefs = new DerSequence(Asn1EncodableVector.FromEnumerable(crlOcspRefs));
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x0000ECC0 File Offset: 0x0000DCC0
		public CrlOcspRef[] GetCrlOcspRefs()
		{
			CrlOcspRef[] array = new CrlOcspRef[this.crlOcspRefs.Count];
			for (int i = 0; i < this.crlOcspRefs.Count; i++)
			{
				array[i] = CrlOcspRef.GetInstance(this.crlOcspRefs[i].ToAsn1Object());
			}
			return array;
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x0000ED10 File Offset: 0x0000DD10
		public override Asn1Object ToAsn1Object()
		{
			return this.crlOcspRefs;
		}

		// Token: 0x0400022D RID: 557
		private readonly Asn1Sequence crlOcspRefs;
	}
}
