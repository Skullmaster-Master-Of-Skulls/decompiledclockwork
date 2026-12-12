using System;
using System.Security.Principal;
using System.Text;

namespace System.Web.DataAccess
{
	// Token: 0x02000276 RID: 630
	internal static class DataConnectionHelper
	{
		// Token: 0x060020C2 RID: 8386 RVA: 0x0008E620 File Offset: 0x0008D620
		internal static string GetCurrentName()
		{
			string text = "NETWORK SERVICE";
			string text2 = "NT AUTHORITY";
			IntPtr zero = IntPtr.Zero;
			try
			{
				if (UnsafeNativeMethods.ConvertStringSidToSid("S-1-5-20", out zero) != 0 && zero != IntPtr.Zero)
				{
					int num = 256;
					int num2 = 256;
					int num3 = 0;
					StringBuilder stringBuilder = new StringBuilder(num);
					StringBuilder stringBuilder2 = new StringBuilder(num2);
					if (UnsafeNativeMethods.LookupAccountSid(null, zero, stringBuilder, ref num, stringBuilder2, ref num2, ref num3) != 0)
					{
						text = stringBuilder.ToString();
						text2 = stringBuilder2.ToString();
					}
				}
				WindowsIdentity current = WindowsIdentity.GetCurrent();
				if (current != null && current.Name != null)
				{
					if (string.Compare(current.Name, text2 + "\\" + text, StringComparison.OrdinalIgnoreCase) == 0)
					{
						return text;
					}
					return current.Name;
				}
			}
			catch
			{
			}
			finally
			{
				if (zero != IntPtr.Zero)
				{
					UnsafeNativeMethods.LocalFree(zero);
				}
			}
			return string.Empty;
		}
	}
}
