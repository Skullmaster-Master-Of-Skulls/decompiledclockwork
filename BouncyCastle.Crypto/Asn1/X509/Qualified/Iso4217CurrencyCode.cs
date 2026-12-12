using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509.Qualified
{
	// Token: 0x0200013E RID: 318
	public class Iso4217CurrencyCode : Asn1Encodable, IAsn1Choice
	{
		// Token: 0x060007AC RID: 1964 RVA: 0x0001F5E0 File Offset: 0x0001E5E0
		public static Iso4217CurrencyCode GetInstance(object obj)
		{
			if (obj == null || obj is Iso4217CurrencyCode)
			{
				return (Iso4217CurrencyCode)obj;
			}
			if (obj is DerInteger)
			{
				DerInteger instance = DerInteger.GetInstance(obj);
				int intValue = instance.Value.IntValue;
				return new Iso4217CurrencyCode(intValue);
			}
			if (obj is DerPrintableString)
			{
				DerPrintableString instance2 = DerPrintableString.GetInstance(obj);
				return new Iso4217CurrencyCode(instance2.GetString());
			}
			throw new ArgumentException("unknown object in GetInstance: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x0001F658 File Offset: 0x0001E658
		public Iso4217CurrencyCode(int numeric)
		{
			if (numeric > 999 || numeric < 1)
			{
				throw new ArgumentException(string.Concat(new object[] { "wrong size in numeric code : not in (", 1, "..", 999, ")" }));
			}
			this.obj = new DerInteger(numeric);
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x0001F6C4 File Offset: 0x0001E6C4
		public Iso4217CurrencyCode(string alphabetic)
		{
			if (alphabetic.Length > 3)
			{
				throw new ArgumentException("wrong size in alphabetic code : max size is " + 3);
			}
			this.obj = new DerPrintableString(alphabetic);
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x060007AF RID: 1967 RVA: 0x0001F704 File Offset: 0x0001E704
		public bool IsAlphabetic
		{
			get
			{
				return this.obj is DerPrintableString;
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060007B0 RID: 1968 RVA: 0x0001F720 File Offset: 0x0001E720
		public string Alphabetic
		{
			get
			{
				return ((DerPrintableString)this.obj).GetString();
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060007B1 RID: 1969 RVA: 0x0001F740 File Offset: 0x0001E740
		public int Numeric
		{
			get
			{
				return ((DerInteger)this.obj).Value.IntValue;
			}
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x0001F764 File Offset: 0x0001E764
		public override Asn1Object ToAsn1Object()
		{
			return this.obj.ToAsn1Object();
		}

		// Token: 0x0400056F RID: 1391
		internal const int AlphabeticMaxSize = 3;

		// Token: 0x04000570 RID: 1392
		internal const int NumericMinSize = 1;

		// Token: 0x04000571 RID: 1393
		internal const int NumericMaxSize = 999;

		// Token: 0x04000572 RID: 1394
		internal Asn1Encodable obj;
	}
}
