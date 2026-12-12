using System;
using System.Collections;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000167 RID: 359
	public class NameConstraints : Asn1Encodable
	{
		// Token: 0x060008F7 RID: 2295 RVA: 0x000246E8 File Offset: 0x000236E8
		public static NameConstraints GetInstance(object obj)
		{
			if (obj == null || obj is NameConstraints)
			{
				return (NameConstraints)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new NameConstraints((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x00024738 File Offset: 0x00023738
		public NameConstraints(Asn1Sequence seq)
		{
			foreach (object obj in seq)
			{
				Asn1TaggedObject asn1TaggedObject = (Asn1TaggedObject)obj;
				switch (asn1TaggedObject.TagNo)
				{
				case 0:
					this.permitted = Asn1Sequence.GetInstance(asn1TaggedObject, false);
					break;
				case 1:
					this.excluded = Asn1Sequence.GetInstance(asn1TaggedObject, false);
					break;
				}
			}
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x000247CC File Offset: 0x000237CC
		public NameConstraints(ArrayList permitted, ArrayList excluded)
			: this(permitted, excluded)
		{
		}

		// Token: 0x060008FA RID: 2298 RVA: 0x000247E4 File Offset: 0x000237E4
		public NameConstraints(IList permitted, IList excluded)
		{
			if (permitted != null)
			{
				this.permitted = this.CreateSequence(permitted);
			}
			if (excluded != null)
			{
				this.excluded = this.CreateSequence(excluded);
			}
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x00024818 File Offset: 0x00023818
		private DerSequence CreateSequence(IList subtrees)
		{
			GeneralSubtree[] array = new GeneralSubtree[subtrees.Count];
			for (int i = 0; i < subtrees.Count; i++)
			{
				array[i] = (GeneralSubtree)subtrees[i];
			}
			return new DerSequence(array);
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x060008FC RID: 2300 RVA: 0x00024858 File Offset: 0x00023858
		public Asn1Sequence PermittedSubtrees
		{
			get
			{
				return this.permitted;
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x060008FD RID: 2301 RVA: 0x0002486C File Offset: 0x0002386C
		public Asn1Sequence ExcludedSubtrees
		{
			get
			{
				return this.excluded;
			}
		}

		// Token: 0x060008FE RID: 2302 RVA: 0x00024880 File Offset: 0x00023880
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			if (this.permitted != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 0, this.permitted)
				});
			}
			if (this.excluded != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 1, this.excluded)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x0400060E RID: 1550
		private Asn1Sequence permitted;

		// Token: 0x0400060F RID: 1551
		private Asn1Sequence excluded;
	}
}
