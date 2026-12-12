using System;

namespace Org.BouncyCastle.Asn1.BC
{
	// Token: 0x02000006 RID: 6
	public abstract class BCObjectIdentifiers
	{
		// Token: 0x04000007 RID: 7
		public static readonly DerObjectIdentifier bc = new DerObjectIdentifier("1.3.6.1.4.1.22554");

		// Token: 0x04000008 RID: 8
		public static readonly DerObjectIdentifier bc_pbe = new DerObjectIdentifier(BCObjectIdentifiers.bc + ".1");

		// Token: 0x04000009 RID: 9
		public static readonly DerObjectIdentifier bc_pbe_sha1 = new DerObjectIdentifier(BCObjectIdentifiers.bc_pbe + ".1");

		// Token: 0x0400000A RID: 10
		public static readonly DerObjectIdentifier bc_pbe_sha256 = new DerObjectIdentifier(BCObjectIdentifiers.bc_pbe + ".2.1");

		// Token: 0x0400000B RID: 11
		public static readonly DerObjectIdentifier bc_pbe_sha384 = new DerObjectIdentifier(BCObjectIdentifiers.bc_pbe + ".2.2");

		// Token: 0x0400000C RID: 12
		public static readonly DerObjectIdentifier bc_pbe_sha512 = new DerObjectIdentifier(BCObjectIdentifiers.bc_pbe + ".2.3");

		// Token: 0x0400000D RID: 13
		public static readonly DerObjectIdentifier bc_pbe_sha224 = new DerObjectIdentifier(BCObjectIdentifiers.bc_pbe + ".2.4");

		// Token: 0x0400000E RID: 14
		public static readonly DerObjectIdentifier bc_pbe_sha1_pkcs5 = new DerObjectIdentifier(BCObjectIdentifiers.bc_pbe_sha1 + ".1");

		// Token: 0x0400000F RID: 15
		public static readonly DerObjectIdentifier bc_pbe_sha1_pkcs12 = new DerObjectIdentifier(BCObjectIdentifiers.bc_pbe_sha1 + ".2");

		// Token: 0x04000010 RID: 16
		public static readonly DerObjectIdentifier bc_pbe_sha256_pkcs5 = new DerObjectIdentifier(BCObjectIdentifiers.bc_pbe_sha256 + ".1");

		// Token: 0x04000011 RID: 17
		public static readonly DerObjectIdentifier bc_pbe_sha256_pkcs12 = new DerObjectIdentifier(BCObjectIdentifiers.bc_pbe_sha256 + ".2");

		// Token: 0x04000012 RID: 18
		public static readonly DerObjectIdentifier bc_pbe_sha1_pkcs12_aes128_cbc = new DerObjectIdentifier(BCObjectIdentifiers.bc_pbe_sha1_pkcs12 + ".1.2");

		// Token: 0x04000013 RID: 19
		public static readonly DerObjectIdentifier bc_pbe_sha1_pkcs12_aes192_cbc = new DerObjectIdentifier(BCObjectIdentifiers.bc_pbe_sha1_pkcs12 + ".1.22");

		// Token: 0x04000014 RID: 20
		public static readonly DerObjectIdentifier bc_pbe_sha1_pkcs12_aes256_cbc = new DerObjectIdentifier(BCObjectIdentifiers.bc_pbe_sha1_pkcs12 + ".1.42");

		// Token: 0x04000015 RID: 21
		public static readonly DerObjectIdentifier bc_pbe_sha256_pkcs12_aes128_cbc = new DerObjectIdentifier(BCObjectIdentifiers.bc_pbe_sha256_pkcs12 + ".1.2");

		// Token: 0x04000016 RID: 22
		public static readonly DerObjectIdentifier bc_pbe_sha256_pkcs12_aes192_cbc = new DerObjectIdentifier(BCObjectIdentifiers.bc_pbe_sha256_pkcs12 + ".1.22");

		// Token: 0x04000017 RID: 23
		public static readonly DerObjectIdentifier bc_pbe_sha256_pkcs12_aes256_cbc = new DerObjectIdentifier(BCObjectIdentifiers.bc_pbe_sha256_pkcs12 + ".1.42");
	}
}
