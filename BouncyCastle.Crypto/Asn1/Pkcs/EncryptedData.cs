using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Pkcs
{
	// Token: 0x020000E3 RID: 227
	public class EncryptedData : Asn1Encodable
	{
		// Token: 0x060005E3 RID: 1507 RVA: 0x00017780 File Offset: 0x00016780
		public static EncryptedData GetInstance(object obj)
		{
			if (obj is EncryptedData)
			{
				return (EncryptedData)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new EncryptedData((Asn1Sequence)obj);
			}
			throw new ArgumentException("Unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x000177CC File Offset: 0x000167CC
		private EncryptedData(Asn1Sequence seq)
		{
			if (seq.Count != 2)
			{
				throw new ArgumentException("Wrong number of elements in sequence", "seq");
			}
			int intValue = ((DerInteger)seq[0]).Value.IntValue;
			if (intValue != 0)
			{
				throw new ArgumentException("sequence not version 0");
			}
			this.data = (Asn1Sequence)seq[1];
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x00017830 File Offset: 0x00016830
		public EncryptedData(DerObjectIdentifier contentType, AlgorithmIdentifier encryptionAlgorithm, Asn1Encodable content)
		{
			this.data = new BerSequence(new Asn1Encodable[]
			{
				contentType,
				encryptionAlgorithm.ToAsn1Object(),
				new BerTaggedObject(false, 0, content)
			});
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060005E6 RID: 1510 RVA: 0x00017870 File Offset: 0x00016870
		public DerObjectIdentifier ContentType
		{
			get
			{
				return (DerObjectIdentifier)this.data[0];
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060005E7 RID: 1511 RVA: 0x00017890 File Offset: 0x00016890
		public AlgorithmIdentifier EncryptionAlgorithm
		{
			get
			{
				return AlgorithmIdentifier.GetInstance(this.data[1]);
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x000178B0 File Offset: 0x000168B0
		public Asn1OctetString Content
		{
			get
			{
				if (this.data.Count == 3)
				{
					DerTaggedObject derTaggedObject = (DerTaggedObject)this.data[2];
					return Asn1OctetString.GetInstance(derTaggedObject, false);
				}
				return null;
			}
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x000178E8 File Offset: 0x000168E8
		public override Asn1Object ToAsn1Object()
		{
			return new BerSequence(new Asn1Encodable[]
			{
				new DerInteger(0),
				this.data
			});
		}

		// Token: 0x040003BA RID: 954
		private readonly Asn1Sequence data;
	}
}
