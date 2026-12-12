using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X500
{
	// Token: 0x0200013B RID: 315
	public class DirectoryString : Asn1Encodable, IAsn1Choice, IAsn1String
	{
		// Token: 0x0600079B RID: 1947 RVA: 0x0001F284 File Offset: 0x0001E284
		public static DirectoryString GetInstance(object obj)
		{
			if (obj is DirectoryString)
			{
				return (DirectoryString)obj;
			}
			if (obj is DerStringBase && (obj is DerT61String || obj is DerPrintableString || obj is DerUniversalString || obj is DerUtf8String || obj is DerBmpString))
			{
				return new DirectoryString((DerStringBase)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x0001F2F8 File Offset: 0x0001E2F8
		public static DirectoryString GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			if (!isExplicit)
			{
				throw new ArgumentException("choice item must be explicitly tagged");
			}
			return DirectoryString.GetInstance(obj.GetObject());
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x0001F320 File Offset: 0x0001E320
		private DirectoryString(DerStringBase str)
		{
			this.str = str;
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x0001F33C File Offset: 0x0001E33C
		public DirectoryString(string str)
		{
			this.str = new DerUtf8String(str);
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x0001F35C File Offset: 0x0001E35C
		public string GetString()
		{
			return this.str.GetString();
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x0001F374 File Offset: 0x0001E374
		public override Asn1Object ToAsn1Object()
		{
			return this.str.ToAsn1Object();
		}

		// Token: 0x04000565 RID: 1381
		private readonly DerStringBase str;
	}
}
