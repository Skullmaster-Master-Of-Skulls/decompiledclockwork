using System;
using System.IO;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001DA RID: 474
	public class DerSequence : Asn1Sequence
	{
		// Token: 0x06000BD0 RID: 3024 RVA: 0x0002F5BC File Offset: 0x0002E5BC
		public static DerSequence FromVector(Asn1EncodableVector v)
		{
			if (v.Count >= 1)
			{
				return new DerSequence(v);
			}
			return DerSequence.Empty;
		}

		// Token: 0x06000BD1 RID: 3025 RVA: 0x0002F5E0 File Offset: 0x0002E5E0
		public DerSequence()
			: base(0)
		{
		}

		// Token: 0x06000BD2 RID: 3026 RVA: 0x0002F5F4 File Offset: 0x0002E5F4
		public DerSequence(Asn1Encodable obj)
			: base(1)
		{
			base.AddObject(obj);
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x0002F610 File Offset: 0x0002E610
		public DerSequence(params Asn1Encodable[] v)
			: base(v.Length)
		{
			foreach (Asn1Encodable asn1Encodable in v)
			{
				base.AddObject(asn1Encodable);
			}
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x0002F644 File Offset: 0x0002E644
		public DerSequence(Asn1EncodableVector v)
			: base(v.Count)
		{
			foreach (object obj in v)
			{
				Asn1Encodable asn1Encodable = (Asn1Encodable)obj;
				base.AddObject(asn1Encodable);
			}
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x0002F6B0 File Offset: 0x0002E6B0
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
			derOut.WriteEncoded(48, array);
		}

		// Token: 0x040007A9 RID: 1961
		public static readonly DerSequence Empty = new DerSequence();
	}
}
