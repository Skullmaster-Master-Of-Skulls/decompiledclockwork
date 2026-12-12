using System;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000162 RID: 354
	public class IetfAttrSyntax : Asn1Encodable
	{
		// Token: 0x060008D7 RID: 2263 RVA: 0x00023C88 File Offset: 0x00022C88
		public IetfAttrSyntax(Asn1Sequence seq)
		{
			int num = 0;
			if (seq[0] is Asn1TaggedObject)
			{
				this.policyAuthority = GeneralNames.GetInstance((Asn1TaggedObject)seq[0], false);
				num++;
			}
			else if (seq.Count == 2)
			{
				this.policyAuthority = GeneralNames.GetInstance(seq[0]);
				num++;
			}
			if (!(seq[num] is Asn1Sequence))
			{
				throw new ArgumentException("Non-IetfAttrSyntax encoding");
			}
			seq = (Asn1Sequence)seq[num];
			foreach (object obj in seq)
			{
				Asn1Object asn1Object = (Asn1Object)obj;
				int num2;
				if (asn1Object is DerObjectIdentifier)
				{
					num2 = 2;
				}
				else if (asn1Object is DerUtf8String)
				{
					num2 = 3;
				}
				else
				{
					if (!(asn1Object is DerOctetString))
					{
						throw new ArgumentException("Bad value type encoding IetfAttrSyntax");
					}
					num2 = 1;
				}
				if (this.valueChoice < 0)
				{
					this.valueChoice = num2;
				}
				if (num2 != this.valueChoice)
				{
					throw new ArgumentException("Mix of value types in IetfAttrSyntax");
				}
				this.values.Add(new Asn1Encodable[] { asn1Object });
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x060008D8 RID: 2264 RVA: 0x00023DE8 File Offset: 0x00022DE8
		public GeneralNames PolicyAuthority
		{
			get
			{
				return this.policyAuthority;
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x060008D9 RID: 2265 RVA: 0x00023DFC File Offset: 0x00022DFC
		public int ValueType
		{
			get
			{
				return this.valueChoice;
			}
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x00023E10 File Offset: 0x00022E10
		public object[] GetValues()
		{
			if (this.ValueType == 1)
			{
				Asn1OctetString[] array = new Asn1OctetString[this.values.Count];
				for (int num = 0; num != array.Length; num++)
				{
					array[num] = (Asn1OctetString)this.values[num];
				}
				return array;
			}
			if (this.ValueType == 2)
			{
				DerObjectIdentifier[] array2 = new DerObjectIdentifier[this.values.Count];
				for (int num2 = 0; num2 != array2.Length; num2++)
				{
					array2[num2] = (DerObjectIdentifier)this.values[num2];
				}
				return array2;
			}
			DerUtf8String[] array3 = new DerUtf8String[this.values.Count];
			for (int num3 = 0; num3 != array3.Length; num3++)
			{
				array3[num3] = (DerUtf8String)this.values[num3];
			}
			return array3;
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x00023ED8 File Offset: 0x00022ED8
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			if (this.policyAuthority != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(0, this.policyAuthority)
				});
			}
			asn1EncodableVector.Add(new Asn1Encodable[]
			{
				new DerSequence(this.values)
			});
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x040005E9 RID: 1513
		public const int ValueOctets = 1;

		// Token: 0x040005EA RID: 1514
		public const int ValueOid = 2;

		// Token: 0x040005EB RID: 1515
		public const int ValueUtf8 = 3;

		// Token: 0x040005EC RID: 1516
		internal readonly GeneralNames policyAuthority;

		// Token: 0x040005ED RID: 1517
		internal readonly Asn1EncodableVector values = new Asn1EncodableVector(new Asn1Encodable[0]);

		// Token: 0x040005EE RID: 1518
		internal int valueChoice = -1;
	}
}
