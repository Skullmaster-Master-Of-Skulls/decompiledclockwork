using System;

namespace Org.BouncyCastle.Asn1.Misc
{
	// Token: 0x020000BE RID: 190
	public class IdeaCbcPar : Asn1Encodable
	{
		// Token: 0x060004F6 RID: 1270 RVA: 0x00014424 File Offset: 0x00013424
		public static IdeaCbcPar GetInstance(object o)
		{
			if (o is IdeaCbcPar)
			{
				return (IdeaCbcPar)o;
			}
			if (o is Asn1Sequence)
			{
				return new IdeaCbcPar((Asn1Sequence)o);
			}
			throw new ArgumentException("unknown object in IDEACBCPar factory");
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x00014460 File Offset: 0x00013460
		public IdeaCbcPar(byte[] iv)
		{
			this.iv = new DerOctetString(iv);
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x00014480 File Offset: 0x00013480
		private IdeaCbcPar(Asn1Sequence seq)
		{
			if (seq.Count == 1)
			{
				this.iv = (Asn1OctetString)seq[0];
			}
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x000144B0 File Offset: 0x000134B0
		public byte[] GetIV()
		{
			if (this.iv != null)
			{
				return this.iv.GetOctets();
			}
			return null;
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x000144D4 File Offset: 0x000134D4
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			if (this.iv != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.iv });
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x040002FD RID: 765
		internal Asn1OctetString iv;
	}
}
