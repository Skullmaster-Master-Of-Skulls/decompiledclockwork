using System;
using System.Runtime.InteropServices;

namespace System.Net
{
	// Token: 0x02000215 RID: 533
	internal class NegotiationInfoClass
	{
		// Token: 0x060013B3 RID: 5043 RVA: 0x000683E4 File Offset: 0x000665E4
		internal NegotiationInfoClass(SafeHandle safeHandle, int negotiationState)
		{
			if (safeHandle.IsInvalid)
			{
				return;
			}
			IntPtr intPtr = safeHandle.DangerousGetHandle();
			if (negotiationState == 0 || negotiationState == 1)
			{
				IntPtr intPtr2 = Marshal.ReadIntPtr(intPtr, SecurityPackageInfo.NameOffest);
				string text = null;
				if (intPtr2 != IntPtr.Zero)
				{
					text = Marshal.PtrToStringUni(intPtr2);
				}
				if (string.Compare(text, "Kerberos", StringComparison.OrdinalIgnoreCase) == 0)
				{
					this.AuthenticationPackage = "Kerberos";
					return;
				}
				if (string.Compare(text, "NTLM", StringComparison.OrdinalIgnoreCase) == 0)
				{
					this.AuthenticationPackage = "NTLM";
					return;
				}
				if (string.Compare(text, "WDigest", StringComparison.OrdinalIgnoreCase) == 0)
				{
					this.AuthenticationPackage = "WDigest";
					return;
				}
				this.AuthenticationPackage = text;
			}
		}

		// Token: 0x040015A3 RID: 5539
		internal const string NTLM = "NTLM";

		// Token: 0x040015A4 RID: 5540
		internal const string Kerberos = "Kerberos";

		// Token: 0x040015A5 RID: 5541
		internal const string WDigest = "WDigest";

		// Token: 0x040015A6 RID: 5542
		internal const string Negotiate = "Negotiate";

		// Token: 0x040015A7 RID: 5543
		internal string AuthenticationPackage;
	}
}
