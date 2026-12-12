using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001F6 RID: 502
	public class RevocationModeValidation : ConfigurationValidatorBase
	{
		// Token: 0x06000E84 RID: 3716 RVA: 0x00041604 File Offset: 0x00040604
		public override void Validate(object value)
		{
			string text = value as string;
			if (text != "Online" && text != "Offline" && text != "NoCheck")
			{
				throw new ConfigurationErrorsException(SR.GetString("WSE3005", new object[] { text }));
			}
		}

		// Token: 0x06000E85 RID: 3717 RVA: 0x0004165B File Offset: 0x0004065B
		public override bool CanValidate(Type type)
		{
			return type == typeof(string);
		}
	}
}
