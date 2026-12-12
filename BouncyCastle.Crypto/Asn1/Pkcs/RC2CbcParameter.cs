using System;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Pkcs
{
	// Token: 0x020000F1 RID: 241
	public class RC2CbcParameter : Asn1Encodable
	{
		// Token: 0x06000640 RID: 1600 RVA: 0x00019074 File Offset: 0x00018074
		public static RC2CbcParameter GetInstance(object obj)
		{
			if (obj is Asn1Sequence)
			{
				return new RC2CbcParameter((Asn1Sequence)obj);
			}
			throw new ArgumentException("Unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x000190B0 File Offset: 0x000180B0
		public RC2CbcParameter(byte[] iv)
		{
			this.iv = new DerOctetString(iv);
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x000190D0 File Offset: 0x000180D0
		public RC2CbcParameter(int parameterVersion, byte[] iv)
		{
			this.version = new DerInteger(parameterVersion);
			this.iv = new DerOctetString(iv);
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x000190FC File Offset: 0x000180FC
		private RC2CbcParameter(Asn1Sequence seq)
		{
			if (seq.Count == 1)
			{
				this.iv = (Asn1OctetString)seq[0];
				return;
			}
			this.version = (DerInteger)seq[0];
			this.iv = (Asn1OctetString)seq[1];
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000644 RID: 1604 RVA: 0x00019150 File Offset: 0x00018150
		public BigInteger RC2ParameterVersion
		{
			get
			{
				if (this.version != null)
				{
					return this.version.Value;
				}
				return null;
			}
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x00019174 File Offset: 0x00018174
		public byte[] GetIV()
		{
			return Arrays.Clone(this.iv.GetOctets());
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x00019194 File Offset: 0x00018194
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			if (this.version != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.version });
			}
			asn1EncodableVector.Add(new Asn1Encodable[] { this.iv });
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x0400045B RID: 1115
		internal DerInteger version;

		// Token: 0x0400045C RID: 1116
		internal Asn1OctetString iv;
	}
}
