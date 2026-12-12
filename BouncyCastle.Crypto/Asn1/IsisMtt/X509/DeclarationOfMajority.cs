using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.IsisMtt.X509
{
	// Token: 0x020000B3 RID: 179
	public class DeclarationOfMajority : Asn1Encodable, IAsn1Choice
	{
		// Token: 0x060004B8 RID: 1208 RVA: 0x000130A4 File Offset: 0x000120A4
		public DeclarationOfMajority(int notYoungerThan)
		{
			this.declaration = new DerTaggedObject(false, 0, new DerInteger(notYoungerThan));
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x000130CC File Offset: 0x000120CC
		public DeclarationOfMajority(bool fullAge, string country)
		{
			if (country.Length > 2)
			{
				throw new ArgumentException("country can only be 2 characters");
			}
			DerPrintableString derPrintableString = new DerPrintableString(country, true);
			DerSequence derSequence;
			if (fullAge)
			{
				derSequence = new DerSequence(derPrintableString);
			}
			else
			{
				derSequence = new DerSequence(new Asn1Encodable[]
				{
					DerBoolean.False,
					derPrintableString
				});
			}
			this.declaration = new DerTaggedObject(false, 1, derSequence);
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x00013130 File Offset: 0x00012130
		public DeclarationOfMajority(DerGeneralizedTime dateOfBirth)
		{
			this.declaration = new DerTaggedObject(false, 2, dateOfBirth);
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00013154 File Offset: 0x00012154
		public static DeclarationOfMajority GetInstance(object obj)
		{
			if (obj == null || obj is DeclarationOfMajority)
			{
				return (DeclarationOfMajority)obj;
			}
			if (obj is Asn1TaggedObject)
			{
				return new DeclarationOfMajority((Asn1TaggedObject)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x000131A4 File Offset: 0x000121A4
		private DeclarationOfMajority(Asn1TaggedObject o)
		{
			if (o.TagNo > 2)
			{
				throw new ArgumentException("Bad tag number: " + o.TagNo);
			}
			this.declaration = o;
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x000131E4 File Offset: 0x000121E4
		public override Asn1Object ToAsn1Object()
		{
			return this.declaration;
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060004BE RID: 1214 RVA: 0x000131F8 File Offset: 0x000121F8
		public DeclarationOfMajority.Choice Type
		{
			get
			{
				return (DeclarationOfMajority.Choice)this.declaration.TagNo;
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060004BF RID: 1215 RVA: 0x00013210 File Offset: 0x00012210
		public virtual int NotYoungerThan
		{
			get
			{
				DeclarationOfMajority.Choice tagNo = (DeclarationOfMajority.Choice)this.declaration.TagNo;
				if (tagNo == DeclarationOfMajority.Choice.NotYoungerThan)
				{
					return DerInteger.GetInstance(this.declaration, false).Value.IntValue;
				}
				return -1;
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060004C0 RID: 1216 RVA: 0x00013248 File Offset: 0x00012248
		public virtual Asn1Sequence FullAgeAtCountry
		{
			get
			{
				DeclarationOfMajority.Choice tagNo = (DeclarationOfMajority.Choice)this.declaration.TagNo;
				if (tagNo == DeclarationOfMajority.Choice.FullAgeAtCountry)
				{
					return Asn1Sequence.GetInstance(this.declaration, false);
				}
				return null;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060004C1 RID: 1217 RVA: 0x00013274 File Offset: 0x00012274
		public virtual DerGeneralizedTime DateOfBirth
		{
			get
			{
				DeclarationOfMajority.Choice tagNo = (DeclarationOfMajority.Choice)this.declaration.TagNo;
				if (tagNo == DeclarationOfMajority.Choice.DateOfBirth)
				{
					return DerGeneralizedTime.GetInstance(this.declaration, false);
				}
				return null;
			}
		}

		// Token: 0x040002B5 RID: 693
		private readonly Asn1TaggedObject declaration;

		// Token: 0x020000B4 RID: 180
		public enum Choice
		{
			// Token: 0x040002B7 RID: 695
			NotYoungerThan,
			// Token: 0x040002B8 RID: 696
			FullAgeAtCountry,
			// Token: 0x040002B9 RID: 697
			DateOfBirth
		}
	}
}
