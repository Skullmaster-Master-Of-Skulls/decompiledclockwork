using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Asn1.Pkcs
{
	// Token: 0x020000F0 RID: 240
	public class PrivateKeyInfo : Asn1Encodable
	{
		// Token: 0x06000635 RID: 1589 RVA: 0x00018E38 File Offset: 0x00017E38
		public static PrivateKeyInfo GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return PrivateKeyInfo.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x00018E54 File Offset: 0x00017E54
		public static PrivateKeyInfo GetInstance(object obj)
		{
			if (obj == null)
			{
				return null;
			}
			if (obj is PrivateKeyInfo)
			{
				return (PrivateKeyInfo)obj;
			}
			return new PrivateKeyInfo(Asn1Sequence.GetInstance(obj));
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x00018E80 File Offset: 0x00017E80
		public PrivateKeyInfo(AlgorithmIdentifier algID, Asn1Encodable privateKey)
			: this(algID, privateKey, null)
		{
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x00018E98 File Offset: 0x00017E98
		public PrivateKeyInfo(AlgorithmIdentifier algID, Asn1Encodable privateKey, Asn1Set attributes)
		{
			this.algID = algID;
			this.privKey = new DerOctetString(privateKey.GetEncoded("DER"));
			this.attributes = attributes;
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x00018ED0 File Offset: 0x00017ED0
		private PrivateKeyInfo(Asn1Sequence seq)
		{
			IEnumerator enumerator = seq.GetEnumerator();
			enumerator.MoveNext();
			BigInteger value = ((DerInteger)enumerator.Current).Value;
			if (value.IntValue != 0)
			{
				throw new ArgumentException("wrong version for private key info: " + value.IntValue);
			}
			enumerator.MoveNext();
			this.algID = AlgorithmIdentifier.GetInstance(enumerator.Current);
			enumerator.MoveNext();
			this.privKey = Asn1OctetString.GetInstance(enumerator.Current);
			if (enumerator.MoveNext())
			{
				this.attributes = Asn1Set.GetInstance((Asn1TaggedObject)enumerator.Current, false);
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x0600063A RID: 1594 RVA: 0x00018F74 File Offset: 0x00017F74
		public virtual AlgorithmIdentifier PrivateKeyAlgorithm
		{
			get
			{
				return this.algID;
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x0600063B RID: 1595 RVA: 0x00018F88 File Offset: 0x00017F88
		[Obsolete("Use 'PrivateKeyAlgorithm' property instead")]
		public virtual AlgorithmIdentifier AlgorithmID
		{
			get
			{
				return this.algID;
			}
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x00018F9C File Offset: 0x00017F9C
		public virtual Asn1Object ParsePrivateKey()
		{
			return Asn1Object.FromByteArray(this.privKey.GetOctets());
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x0600063D RID: 1597 RVA: 0x00018FBC File Offset: 0x00017FBC
		[Obsolete("Use 'ParsePrivateKey' instead")]
		public virtual Asn1Object PrivateKey
		{
			get
			{
				Asn1Object asn1Object;
				try
				{
					asn1Object = this.ParsePrivateKey();
				}
				catch (IOException)
				{
					throw new InvalidOperationException("unable to parse private key");
				}
				return asn1Object;
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x0600063E RID: 1598 RVA: 0x00018FFC File Offset: 0x00017FFC
		public virtual Asn1Set Attributes
		{
			get
			{
				return this.attributes;
			}
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x00019010 File Offset: 0x00018010
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[]
			{
				new DerInteger(0),
				this.algID,
				this.privKey
			});
			if (this.attributes != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 0, this.attributes)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000458 RID: 1112
		private readonly Asn1OctetString privKey;

		// Token: 0x04000459 RID: 1113
		private readonly AlgorithmIdentifier algID;

		// Token: 0x0400045A RID: 1114
		private readonly Asn1Set attributes;
	}
}
