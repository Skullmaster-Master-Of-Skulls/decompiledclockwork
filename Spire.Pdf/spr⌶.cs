using System;
using System.Runtime.InteropServices;

// Token: 0x020009AD RID: 2477
internal sealed class spr\u2336
{
	// Token: 0x06004C7F RID: 19583 RVA: 0x003D94BC File Offset: 0x003D84BC
	private spr\u2336()
	{
	}

	// Token: 0x06004C80 RID: 19584
	[DllImport("crypt32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern IntPtr CertOpenStore([MarshalAs(UnmanagedType.LPStr)] string A_0, uint A_1, IntPtr A_2, uint A_3, string A_4);

	// Token: 0x06004C81 RID: 19585
	[DllImport("crypt32.dll", SetLastError = true)]
	public static extern IntPtr CertFindCertificateInStore(IntPtr A_0, uint A_1, uint A_2, uint A_3, [MarshalAs(UnmanagedType.LPWStr)] [In] string A_4, IntPtr A_5);

	// Token: 0x06004C82 RID: 19586
	[DllImport("crypt32.dll", SetLastError = true)]
	public static extern IntPtr CertEnumCertificatesInStore(IntPtr A_0, IntPtr A_1);

	// Token: 0x06004C83 RID: 19587
	[DllImport("crypt32.dll", SetLastError = true)]
	public static extern IntPtr CertDuplicateCertificateContext(IntPtr A_0);

	// Token: 0x06004C84 RID: 19588
	[DllImport("crypt32.dll", SetLastError = true)]
	public static extern bool CertFreeCertificateContext(IntPtr A_0);

	// Token: 0x06004C85 RID: 19589
	[DllImport("Crypt32.dll", CharSet = CharSet.Ansi)]
	public static extern bool CryptSignMessage(ref spr\u21F1 A_0, bool A_1, uint A_2, IntPtr[] A_3, int[] A_4, IntPtr A_5, ref uint A_6);

	// Token: 0x06004C86 RID: 19590
	[DllImport("CRYPT32.DLL", CharSet = CharSet.Auto, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool CertCloseStore(IntPtr A_0, int A_1);

	// Token: 0x06004C87 RID: 19591
	[DllImport("crypt32.dll")]
	public static extern bool CryptDecodeObject(uint A_0, uint A_1, IntPtr A_2, int A_3, uint A_4, IntPtr A_5, ref int A_6);

	// Token: 0x06004C88 RID: 19592
	[DllImport("crypt32.dll", SetLastError = true)]
	public static extern bool PFXIsPFXBlob(ref spr\u22F1 A_0);

	// Token: 0x06004C89 RID: 19593
	[DllImport("crypt32.dll", SetLastError = true)]
	public static extern IntPtr PFXImportCertStore(ref spr\u22F1 A_0, [MarshalAs(UnmanagedType.LPWStr)] string A_1, uint A_2);

	// Token: 0x06004C8A RID: 19594
	[DllImport("crypt32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern IntPtr CertOpenSystemStore(IntPtr A_0, string A_1);

	// Token: 0x06004C8B RID: 19595
	[DllImport("Cryptdll.dll", CharSet = CharSet.Ansi)]
	public static extern void MD5Init(ref spr\u23B5 A_0);

	// Token: 0x06004C8C RID: 19596
	[DllImport("Cryptdll.dll", CharSet = CharSet.Ansi)]
	public static extern void MD5Update(ref spr\u23B5 A_0, byte[] A_1, int A_2);

	// Token: 0x06004C8D RID: 19597
	[DllImport("Cryptdll.dll", CharSet = CharSet.Ansi)]
	public static extern void MD5Final(ref spr\u23B5 A_0);
}
