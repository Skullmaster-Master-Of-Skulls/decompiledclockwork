using System;
using Org.BouncyCastle.Asn1.X500;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509.SigI
{
	// Token: 0x02000144 RID: 324
	public class NameOrPseudonym : Asn1Encodable, IAsn1Choice
	{
		// Token: 0x060007D2 RID: 2002 RVA: 0x0001FDAC File Offset: 0x0001EDAC
		public static NameOrPseudonym GetInstance(object obj)
		{
			if (obj == null || obj is NameOrPseudonym)
			{
				return (NameOrPseudonym)obj;
			}
			if (obj is IAsn1String)
			{
				return new NameOrPseudonym(DirectoryString.GetInstance(obj));
			}
			if (obj is Asn1Sequence)
			{
				return new NameOrPseudonym((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x0001FE10 File Offset: 0x0001EE10
		public NameOrPseudonym(DirectoryString pseudonym)
		{
			this.pseudonym = pseudonym;
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x0001FE2C File Offset: 0x0001EE2C
		private NameOrPseudonym(Asn1Sequence seq)
		{
			if (seq.Count != 2)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count);
			}
			if (!(seq[0] is IAsn1String))
			{
				throw new ArgumentException("Bad object encountered: " + Platform.GetTypeName(seq[0]));
			}
			this.surname = DirectoryString.GetInstance(seq[0]);
			this.givenName = Asn1Sequence.GetInstance(seq[1]);
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x0001FEB4 File Offset: 0x0001EEB4
		public NameOrPseudonym(string pseudonym)
			: this(new DirectoryString(pseudonym))
		{
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x0001FED0 File Offset: 0x0001EED0
		public NameOrPseudonym(DirectoryString surname, Asn1Sequence givenName)
		{
			this.surname = surname;
			this.givenName = givenName;
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x060007D7 RID: 2007 RVA: 0x0001FEF4 File Offset: 0x0001EEF4
		public DirectoryString Pseudonym
		{
			get
			{
				return this.pseudonym;
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x060007D8 RID: 2008 RVA: 0x0001FF08 File Offset: 0x0001EF08
		public DirectoryString Surname
		{
			get
			{
				return this.surname;
			}
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x0001FF1C File Offset: 0x0001EF1C
		public DirectoryString[] GetGivenName()
		{
			DirectoryString[] array = new DirectoryString[this.givenName.Count];
			int num = 0;
			foreach (object obj in this.givenName)
			{
				array[num++] = DirectoryString.GetInstance(obj);
			}
			return array;
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x0001FF9C File Offset: 0x0001EF9C
		public override Asn1Object ToAsn1Object()
		{
			if (this.pseudonym != null)
			{
				return this.pseudonym.ToAsn1Object();
			}
			return new DerSequence(new Asn1Encodable[] { this.surname, this.givenName });
		}

		// Token: 0x04000580 RID: 1408
		private readonly DirectoryString pseudonym;

		// Token: 0x04000581 RID: 1409
		private readonly DirectoryString surname;

		// Token: 0x04000582 RID: 1410
		private readonly Asn1Sequence givenName;
	}
}
