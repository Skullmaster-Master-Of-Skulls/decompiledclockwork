using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Tsp
{
	// Token: 0x02000133 RID: 307
	public class Accuracy : Asn1Encodable
	{
		// Token: 0x06000756 RID: 1878 RVA: 0x0001D72C File Offset: 0x0001C72C
		public Accuracy(DerInteger seconds, DerInteger millis, DerInteger micros)
		{
			if (millis != null && (millis.Value.IntValue < 1 || millis.Value.IntValue > 999))
			{
				throw new ArgumentException("Invalid millis field : not in (1..999)");
			}
			if (micros != null && (micros.Value.IntValue < 1 || micros.Value.IntValue > 999))
			{
				throw new ArgumentException("Invalid micros field : not in (1..999)");
			}
			this.seconds = seconds;
			this.millis = millis;
			this.micros = micros;
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x0001D7B0 File Offset: 0x0001C7B0
		private Accuracy(Asn1Sequence seq)
		{
			for (int i = 0; i < seq.Count; i++)
			{
				if (seq[i] is DerInteger)
				{
					this.seconds = (DerInteger)seq[i];
				}
				else if (seq[i] is DerTaggedObject)
				{
					DerTaggedObject derTaggedObject = (DerTaggedObject)seq[i];
					switch (derTaggedObject.TagNo)
					{
					case 0:
						this.millis = DerInteger.GetInstance(derTaggedObject, false);
						if (this.millis.Value.IntValue < 1 || this.millis.Value.IntValue > 999)
						{
							throw new ArgumentException("Invalid millis field : not in (1..999).");
						}
						break;
					case 1:
						this.micros = DerInteger.GetInstance(derTaggedObject, false);
						if (this.micros.Value.IntValue < 1 || this.micros.Value.IntValue > 999)
						{
							throw new ArgumentException("Invalid micros field : not in (1..999).");
						}
						break;
					default:
						throw new ArgumentException("Invalig tag number");
					}
				}
			}
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x0001D8C8 File Offset: 0x0001C8C8
		public static Accuracy GetInstance(object o)
		{
			if (o == null || o is Accuracy)
			{
				return (Accuracy)o;
			}
			if (o is Asn1Sequence)
			{
				return new Accuracy((Asn1Sequence)o);
			}
			throw new ArgumentException("Unknown object in 'Accuracy' factory: " + Platform.GetTypeName(o));
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000759 RID: 1881 RVA: 0x0001D910 File Offset: 0x0001C910
		public DerInteger Seconds
		{
			get
			{
				return this.seconds;
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x0600075A RID: 1882 RVA: 0x0001D924 File Offset: 0x0001C924
		public DerInteger Millis
		{
			get
			{
				return this.millis;
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x0600075B RID: 1883 RVA: 0x0001D938 File Offset: 0x0001C938
		public DerInteger Micros
		{
			get
			{
				return this.micros;
			}
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x0001D94C File Offset: 0x0001C94C
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			if (this.seconds != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.seconds });
			}
			if (this.millis != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 0, this.millis)
				});
			}
			if (this.micros != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 1, this.micros)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000546 RID: 1350
		protected const int MinMillis = 1;

		// Token: 0x04000547 RID: 1351
		protected const int MaxMillis = 999;

		// Token: 0x04000548 RID: 1352
		protected const int MinMicros = 1;

		// Token: 0x04000549 RID: 1353
		protected const int MaxMicros = 999;

		// Token: 0x0400054A RID: 1354
		private readonly DerInteger seconds;

		// Token: 0x0400054B RID: 1355
		private readonly DerInteger millis;

		// Token: 0x0400054C RID: 1356
		private readonly DerInteger micros;
	}
}
