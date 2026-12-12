using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Misc
{
	// Token: 0x020000BD RID: 189
	public class Cast5CbcParameters : Asn1Encodable
	{
		// Token: 0x060004F0 RID: 1264 RVA: 0x00014300 File Offset: 0x00013300
		public static Cast5CbcParameters GetInstance(object o)
		{
			if (o is Cast5CbcParameters)
			{
				return (Cast5CbcParameters)o;
			}
			if (o is Asn1Sequence)
			{
				return new Cast5CbcParameters((Asn1Sequence)o);
			}
			throw new ArgumentException("unknown object in Cast5CbcParameters factory");
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x0001433C File Offset: 0x0001333C
		public Cast5CbcParameters(byte[] iv, int keyLength)
		{
			this.iv = new DerOctetString(iv);
			this.keyLength = new DerInteger(keyLength);
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x00014368 File Offset: 0x00013368
		private Cast5CbcParameters(Asn1Sequence seq)
		{
			if (seq.Count != 2)
			{
				throw new ArgumentException("Wrong number of elements in sequence", "seq");
			}
			this.iv = (Asn1OctetString)seq[0];
			this.keyLength = (DerInteger)seq[1];
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x000143B8 File Offset: 0x000133B8
		public byte[] GetIV()
		{
			return Arrays.Clone(this.iv.GetOctets());
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060004F4 RID: 1268 RVA: 0x000143D8 File Offset: 0x000133D8
		public int KeyLength
		{
			get
			{
				return this.keyLength.Value.IntValue;
			}
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x000143F8 File Offset: 0x000133F8
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.iv, this.keyLength });
		}

		// Token: 0x040002FB RID: 763
		private readonly DerInteger keyLength;

		// Token: 0x040002FC RID: 764
		private readonly Asn1OctetString iv;
	}
}
