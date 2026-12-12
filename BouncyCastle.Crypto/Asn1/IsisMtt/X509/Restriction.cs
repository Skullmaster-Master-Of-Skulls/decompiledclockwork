using System;
using Org.BouncyCastle.Asn1.X500;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.IsisMtt.X509
{
	// Token: 0x020000B9 RID: 185
	public class Restriction : Asn1Encodable
	{
		// Token: 0x060004E5 RID: 1253 RVA: 0x00013F60 File Offset: 0x00012F60
		public static Restriction GetInstance(object obj)
		{
			if (obj is Restriction)
			{
				return (Restriction)obj;
			}
			if (obj is IAsn1String)
			{
				return new Restriction(DirectoryString.GetInstance(obj));
			}
			throw new ArgumentException("Unknown object in GetInstance: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x00013FAC File Offset: 0x00012FAC
		private Restriction(DirectoryString restriction)
		{
			this.restriction = restriction;
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x00013FC8 File Offset: 0x00012FC8
		public Restriction(string restriction)
		{
			this.restriction = new DirectoryString(restriction);
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060004E8 RID: 1256 RVA: 0x00013FE8 File Offset: 0x00012FE8
		public virtual DirectoryString RestrictionString
		{
			get
			{
				return this.restriction;
			}
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x00013FFC File Offset: 0x00012FFC
		public override Asn1Object ToAsn1Object()
		{
			return this.restriction.ToAsn1Object();
		}

		// Token: 0x040002DD RID: 733
		private readonly DirectoryString restriction;
	}
}
