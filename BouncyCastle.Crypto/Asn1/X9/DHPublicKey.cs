using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X9
{
	// Token: 0x02000190 RID: 400
	public class DHPublicKey : Asn1Encodable
	{
		// Token: 0x06000A47 RID: 2631 RVA: 0x0002A150 File Offset: 0x00029150
		public static DHPublicKey GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			return DHPublicKey.GetInstance(DerInteger.GetInstance(obj, isExplicit));
		}

		// Token: 0x06000A48 RID: 2632 RVA: 0x0002A16C File Offset: 0x0002916C
		public static DHPublicKey GetInstance(object obj)
		{
			if (obj == null || obj is DHPublicKey)
			{
				return (DHPublicKey)obj;
			}
			if (obj is DerInteger)
			{
				return new DHPublicKey((DerInteger)obj);
			}
			throw new ArgumentException("Invalid DHPublicKey: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000A49 RID: 2633 RVA: 0x0002A1BC File Offset: 0x000291BC
		public DHPublicKey(DerInteger y)
		{
			if (y == null)
			{
				throw new ArgumentNullException("y");
			}
			this.y = y;
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000A4A RID: 2634 RVA: 0x0002A1E4 File Offset: 0x000291E4
		public DerInteger Y
		{
			get
			{
				return this.y;
			}
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x0002A1F8 File Offset: 0x000291F8
		public override Asn1Object ToAsn1Object()
		{
			return this.y;
		}

		// Token: 0x040006F2 RID: 1778
		private readonly DerInteger y;
	}
}
