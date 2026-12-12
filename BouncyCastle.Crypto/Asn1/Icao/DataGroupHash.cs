using System;

namespace Org.BouncyCastle.Asn1.Icao
{
	// Token: 0x020000A9 RID: 169
	public class DataGroupHash : Asn1Encodable
	{
		// Token: 0x06000480 RID: 1152 RVA: 0x00012244 File Offset: 0x00011244
		public static DataGroupHash GetInstance(object obj)
		{
			if (obj is DataGroupHash)
			{
				return (DataGroupHash)obj;
			}
			if (obj != null)
			{
				return new DataGroupHash(Asn1Sequence.GetInstance(obj));
			}
			return null;
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x00012270 File Offset: 0x00011270
		private DataGroupHash(Asn1Sequence seq)
		{
			if (seq.Count != 2)
			{
				throw new ArgumentException("Wrong number of elements in sequence", "seq");
			}
			this.dataGroupNumber = DerInteger.GetInstance(seq[0]);
			this.dataGroupHashValue = Asn1OctetString.GetInstance(seq[1]);
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x000122C0 File Offset: 0x000112C0
		public DataGroupHash(int dataGroupNumber, Asn1OctetString dataGroupHashValue)
		{
			this.dataGroupNumber = new DerInteger(dataGroupNumber);
			this.dataGroupHashValue = dataGroupHashValue;
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000483 RID: 1155 RVA: 0x000122E8 File Offset: 0x000112E8
		public int DataGroupNumber
		{
			get
			{
				return this.dataGroupNumber.Value.IntValue;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000484 RID: 1156 RVA: 0x00012308 File Offset: 0x00011308
		public Asn1OctetString DataGroupHashValue
		{
			get
			{
				return this.dataGroupHashValue;
			}
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x0001231C File Offset: 0x0001131C
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.dataGroupNumber, this.dataGroupHashValue });
		}

		// Token: 0x04000293 RID: 659
		private readonly DerInteger dataGroupNumber;

		// Token: 0x04000294 RID: 660
		private readonly Asn1OctetString dataGroupHashValue;
	}
}
