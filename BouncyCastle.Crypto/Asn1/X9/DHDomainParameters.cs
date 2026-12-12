using System;
using System.Collections;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X9
{
	// Token: 0x0200018F RID: 399
	public class DHDomainParameters : Asn1Encodable
	{
		// Token: 0x06000A3C RID: 2620 RVA: 0x00029EC4 File Offset: 0x00028EC4
		public static DHDomainParameters GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			return DHDomainParameters.GetInstance(Asn1Sequence.GetInstance(obj, isExplicit));
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x00029EE0 File Offset: 0x00028EE0
		public static DHDomainParameters GetInstance(object obj)
		{
			if (obj == null || obj is DHDomainParameters)
			{
				return (DHDomainParameters)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new DHDomainParameters((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid DHDomainParameters: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x00029F30 File Offset: 0x00028F30
		public DHDomainParameters(DerInteger p, DerInteger g, DerInteger q, DerInteger j, DHValidationParms validationParms)
		{
			if (p == null)
			{
				throw new ArgumentNullException("p");
			}
			if (g == null)
			{
				throw new ArgumentNullException("g");
			}
			if (q == null)
			{
				throw new ArgumentNullException("q");
			}
			this.p = p;
			this.g = g;
			this.q = q;
			this.j = j;
			this.validationParms = validationParms;
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x00029F94 File Offset: 0x00028F94
		private DHDomainParameters(Asn1Sequence seq)
		{
			if (seq.Count < 3 || seq.Count > 5)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count, "seq");
			}
			IEnumerator enumerator = seq.GetEnumerator();
			this.p = DerInteger.GetInstance(DHDomainParameters.GetNext(enumerator));
			this.g = DerInteger.GetInstance(DHDomainParameters.GetNext(enumerator));
			this.q = DerInteger.GetInstance(DHDomainParameters.GetNext(enumerator));
			Asn1Encodable asn1Encodable = DHDomainParameters.GetNext(enumerator);
			if (asn1Encodable != null && asn1Encodable is DerInteger)
			{
				this.j = DerInteger.GetInstance(asn1Encodable);
				asn1Encodable = DHDomainParameters.GetNext(enumerator);
			}
			if (asn1Encodable != null)
			{
				this.validationParms = DHValidationParms.GetInstance(asn1Encodable.ToAsn1Object());
			}
		}

		// Token: 0x06000A40 RID: 2624 RVA: 0x0002A04C File Offset: 0x0002904C
		private static Asn1Encodable GetNext(IEnumerator e)
		{
			if (!e.MoveNext())
			{
				return null;
			}
			return (Asn1Encodable)e.Current;
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000A41 RID: 2625 RVA: 0x0002A070 File Offset: 0x00029070
		public DerInteger P
		{
			get
			{
				return this.p;
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000A42 RID: 2626 RVA: 0x0002A084 File Offset: 0x00029084
		public DerInteger G
		{
			get
			{
				return this.g;
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000A43 RID: 2627 RVA: 0x0002A098 File Offset: 0x00029098
		public DerInteger Q
		{
			get
			{
				return this.q;
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000A44 RID: 2628 RVA: 0x0002A0AC File Offset: 0x000290AC
		public DerInteger J
		{
			get
			{
				return this.j;
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06000A45 RID: 2629 RVA: 0x0002A0C0 File Offset: 0x000290C0
		public DHValidationParms ValidationParms
		{
			get
			{
				return this.validationParms;
			}
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x0002A0D4 File Offset: 0x000290D4
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.p, this.g, this.q });
			if (this.j != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.j });
			}
			if (this.validationParms != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.validationParms });
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x040006ED RID: 1773
		private readonly DerInteger p;

		// Token: 0x040006EE RID: 1774
		private readonly DerInteger g;

		// Token: 0x040006EF RID: 1775
		private readonly DerInteger q;

		// Token: 0x040006F0 RID: 1776
		private readonly DerInteger j;

		// Token: 0x040006F1 RID: 1777
		private readonly DHValidationParms validationParms;
	}
}
