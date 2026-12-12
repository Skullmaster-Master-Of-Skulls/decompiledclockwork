using System;
using System.Collections;

namespace System.Net.Mail
{
	// Token: 0x02000277 RID: 631
	internal static class SmtpAuthenticationManager
	{
		// Token: 0x060017A2 RID: 6050 RVA: 0x000789AC File Offset: 0x00076BAC
		static SmtpAuthenticationManager()
		{
			SmtpAuthenticationManager.Register(new SmtpNegotiateAuthenticationModule());
			SmtpAuthenticationManager.Register(new SmtpNtlmAuthenticationModule());
			SmtpAuthenticationManager.Register(new SmtpDigestAuthenticationModule());
			SmtpAuthenticationManager.Register(new SmtpLoginAuthenticationModule());
		}

		// Token: 0x060017A3 RID: 6051 RVA: 0x000789E0 File Offset: 0x00076BE0
		internal static void Register(ISmtpAuthenticationModule module)
		{
			if (module == null)
			{
				throw new ArgumentNullException("module");
			}
			ArrayList arrayList = SmtpAuthenticationManager.modules;
			lock (arrayList)
			{
				SmtpAuthenticationManager.modules.Add(module);
			}
		}

		// Token: 0x060017A4 RID: 6052 RVA: 0x00078A34 File Offset: 0x00076C34
		internal static ISmtpAuthenticationModule[] GetModules()
		{
			ArrayList arrayList = SmtpAuthenticationManager.modules;
			ISmtpAuthenticationModule[] array2;
			lock (arrayList)
			{
				ISmtpAuthenticationModule[] array = new ISmtpAuthenticationModule[SmtpAuthenticationManager.modules.Count];
				SmtpAuthenticationManager.modules.CopyTo(0, array, 0, SmtpAuthenticationManager.modules.Count);
				array2 = array;
			}
			return array2;
		}

		// Token: 0x040017E5 RID: 6117
		private static ArrayList modules = new ArrayList();
	}
}
