using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001F8 RID: 504
	public class StoreLocationValidation : ConfigurationValidatorBase
	{
		// Token: 0x06000E8A RID: 3722 RVA: 0x000416F0 File Offset: 0x000406F0
		public override void Validate(object value)
		{
			string text = value as string;
			if (text != "CurrentUser" && text != "LocalMachine")
			{
				throw new ConfigurationErrorsException(SR.GetString("WSE536", new object[] { text }));
			}
		}

		// Token: 0x06000E8B RID: 3723 RVA: 0x0004173A File Offset: 0x0004073A
		public override bool CanValidate(Type type)
		{
			return type == typeof(string);
		}
	}
}
