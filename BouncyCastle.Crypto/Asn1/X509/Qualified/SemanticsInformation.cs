using System;
using System.Collections;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509.Qualified
{
	// Token: 0x02000142 RID: 322
	public class SemanticsInformation : Asn1Encodable
	{
		// Token: 0x060007C3 RID: 1987 RVA: 0x0001FA94 File Offset: 0x0001EA94
		public static SemanticsInformation GetInstance(object obj)
		{
			if (obj == null || obj is SemanticsInformation)
			{
				return (SemanticsInformation)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new SemanticsInformation(Asn1Sequence.GetInstance(obj));
			}
			throw new ArgumentException("unknown object in GetInstance: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060007C4 RID: 1988 RVA: 0x0001FAE4 File Offset: 0x0001EAE4
		public SemanticsInformation(Asn1Sequence seq)
		{
			if (seq.Count < 1)
			{
				throw new ArgumentException("no objects in SemanticsInformation");
			}
			IEnumerator enumerator = seq.GetEnumerator();
			enumerator.MoveNext();
			object obj = enumerator.Current;
			if (obj is DerObjectIdentifier)
			{
				this.semanticsIdentifier = DerObjectIdentifier.GetInstance(obj);
				if (enumerator.MoveNext())
				{
					obj = enumerator.Current;
				}
				else
				{
					obj = null;
				}
			}
			if (obj != null)
			{
				Asn1Sequence instance = Asn1Sequence.GetInstance(obj);
				this.nameRegistrationAuthorities = new GeneralName[instance.Count];
				for (int i = 0; i < instance.Count; i++)
				{
					this.nameRegistrationAuthorities[i] = GeneralName.GetInstance(instance[i]);
				}
			}
		}

		// Token: 0x060007C5 RID: 1989 RVA: 0x0001FB88 File Offset: 0x0001EB88
		public SemanticsInformation(DerObjectIdentifier semanticsIdentifier, GeneralName[] generalNames)
		{
			this.semanticsIdentifier = semanticsIdentifier;
			this.nameRegistrationAuthorities = generalNames;
		}

		// Token: 0x060007C6 RID: 1990 RVA: 0x0001FBAC File Offset: 0x0001EBAC
		public SemanticsInformation(DerObjectIdentifier semanticsIdentifier)
		{
			this.semanticsIdentifier = semanticsIdentifier;
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x0001FBC8 File Offset: 0x0001EBC8
		public SemanticsInformation(GeneralName[] generalNames)
		{
			this.nameRegistrationAuthorities = generalNames;
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060007C8 RID: 1992 RVA: 0x0001FBE4 File Offset: 0x0001EBE4
		public DerObjectIdentifier SemanticsIdentifier
		{
			get
			{
				return this.semanticsIdentifier;
			}
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x0001FBF8 File Offset: 0x0001EBF8
		public GeneralName[] GetNameRegistrationAuthorities()
		{
			return this.nameRegistrationAuthorities;
		}

		// Token: 0x060007CA RID: 1994 RVA: 0x0001FC0C File Offset: 0x0001EC0C
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			if (this.semanticsIdentifier != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.semanticsIdentifier });
			}
			if (this.nameRegistrationAuthorities != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerSequence(this.nameRegistrationAuthorities)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x0400057B RID: 1403
		private readonly DerObjectIdentifier semanticsIdentifier;

		// Token: 0x0400057C RID: 1404
		private readonly GeneralName[] nameRegistrationAuthorities;
	}
}
