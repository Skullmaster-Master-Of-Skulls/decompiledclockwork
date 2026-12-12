using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001D4 RID: 468
	public class BerOctetString : DerOctetString, IEnumerable
	{
		// Token: 0x06000BA9 RID: 2985 RVA: 0x0002EEE0 File Offset: 0x0002DEE0
		public static BerOctetString FromSequence(Asn1Sequence seq)
		{
			IList list = Platform.CreateArrayList();
			foreach (object obj in seq)
			{
				Asn1Encodable asn1Encodable = (Asn1Encodable)obj;
				list.Add(asn1Encodable);
			}
			return new BerOctetString(list);
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x0002EF50 File Offset: 0x0002DF50
		private static byte[] ToBytes(IEnumerable octs)
		{
			MemoryStream memoryStream = new MemoryStream();
			foreach (object obj in octs)
			{
				DerOctetString derOctetString = (DerOctetString)obj;
				byte[] octets = derOctetString.GetOctets();
				memoryStream.Write(octets, 0, octets.Length);
			}
			return memoryStream.ToArray();
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x0002EFCC File Offset: 0x0002DFCC
		public BerOctetString(byte[] str)
			: base(str)
		{
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x0002EFE0 File Offset: 0x0002DFE0
		public BerOctetString(IEnumerable octets)
			: base(BerOctetString.ToBytes(octets))
		{
			this.octs = octets;
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x0002F000 File Offset: 0x0002E000
		public BerOctetString(Asn1Object obj)
			: base(obj)
		{
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x0002F014 File Offset: 0x0002E014
		public BerOctetString(Asn1Encodable obj)
			: base(obj.ToAsn1Object())
		{
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x0002F030 File Offset: 0x0002E030
		public override byte[] GetOctets()
		{
			return this.str;
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x0002F044 File Offset: 0x0002E044
		public IEnumerator GetEnumerator()
		{
			if (this.octs == null)
			{
				return this.GenerateOcts().GetEnumerator();
			}
			return this.octs.GetEnumerator();
		}

		// Token: 0x06000BB1 RID: 2993 RVA: 0x0002F070 File Offset: 0x0002E070
		[Obsolete("Use GetEnumerator() instead")]
		public IEnumerator GetObjects()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000BB2 RID: 2994 RVA: 0x0002F084 File Offset: 0x0002E084
		private IList GenerateOcts()
		{
			IList list = Platform.CreateArrayList();
			for (int i = 0; i < this.str.Length; i += 1000)
			{
				int num = Math.Min(this.str.Length, i + 1000);
				byte[] array = new byte[num - i];
				Array.Copy(this.str, i, array, 0, array.Length);
				list.Add(new DerOctetString(array));
			}
			return list;
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x0002F0EC File Offset: 0x0002E0EC
		internal override void Encode(DerOutputStream derOut)
		{
			if (derOut is Asn1OutputStream || derOut is BerOutputStream)
			{
				derOut.WriteByte(36);
				derOut.WriteByte(128);
				foreach (object obj in this)
				{
					DerOctetString derOctetString = (DerOctetString)obj;
					derOut.WriteObject(derOctetString);
				}
				derOut.WriteByte(0);
				derOut.WriteByte(0);
				return;
			}
			base.Encode(derOut);
		}

		// Token: 0x040007A1 RID: 1953
		private const int MaxLength = 1000;

		// Token: 0x040007A2 RID: 1954
		private readonly IEnumerable octs;
	}
}
