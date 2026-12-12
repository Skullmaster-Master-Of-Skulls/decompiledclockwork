using System;
using System.IO;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001DE RID: 478
	public class DerSet : Asn1Set
	{
		// Token: 0x06000BE3 RID: 3043 RVA: 0x0002F90C File Offset: 0x0002E90C
		public static DerSet FromVector(Asn1EncodableVector v)
		{
			if (v.Count >= 1)
			{
				return new DerSet(v);
			}
			return DerSet.Empty;
		}

		// Token: 0x06000BE4 RID: 3044 RVA: 0x0002F930 File Offset: 0x0002E930
		internal static DerSet FromVector(Asn1EncodableVector v, bool needsSorting)
		{
			if (v.Count >= 1)
			{
				return new DerSet(v, needsSorting);
			}
			return DerSet.Empty;
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x0002F954 File Offset: 0x0002E954
		public DerSet()
			: base(0)
		{
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x0002F968 File Offset: 0x0002E968
		public DerSet(Asn1Encodable obj)
			: base(1)
		{
			base.AddObject(obj);
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x0002F984 File Offset: 0x0002E984
		public DerSet(params Asn1Encodable[] v)
			: base(v.Length)
		{
			foreach (Asn1Encodable asn1Encodable in v)
			{
				base.AddObject(asn1Encodable);
			}
			base.Sort();
		}

		// Token: 0x06000BE8 RID: 3048 RVA: 0x0002F9BC File Offset: 0x0002E9BC
		public DerSet(Asn1EncodableVector v)
			: this(v, true)
		{
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x0002F9D4 File Offset: 0x0002E9D4
		internal DerSet(Asn1EncodableVector v, bool needsSorting)
			: base(v.Count)
		{
			foreach (object obj in v)
			{
				Asn1Encodable asn1Encodable = (Asn1Encodable)obj;
				base.AddObject(asn1Encodable);
			}
			if (needsSorting)
			{
				base.Sort();
			}
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x0002FA4C File Offset: 0x0002EA4C
		internal override void Encode(DerOutputStream derOut)
		{
			MemoryStream memoryStream = new MemoryStream();
			DerOutputStream derOutputStream = new DerOutputStream(memoryStream);
			foreach (object obj in this)
			{
				Asn1Encodable asn1Encodable = (Asn1Encodable)obj;
				derOutputStream.WriteObject(asn1Encodable);
			}
			Platform.Dispose(derOutputStream);
			byte[] array = memoryStream.ToArray();
			derOut.WriteEncoded(49, array);
		}

		// Token: 0x040007AC RID: 1964
		public static readonly DerSet Empty = new DerSet();
	}
}
