using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001F7 RID: 503
	public class SkiModeValidation : ConfigurationValidatorBase
	{
		// Token: 0x06000E87 RID: 3719 RVA: 0x00041674 File Offset: 0x00040674
		public override void Validate(object value)
		{
			string text = value as string;
			if (text != "ThumbprintSHA1" && text != "CAPI" && text != "RFC3280" && text != "IssuerSerial")
			{
				throw new ConfigurationErrorsException(SR.GetString("WSE579", new object[] { text }));
			}
		}

		// Token: 0x06000E88 RID: 3720 RVA: 0x000416D8 File Offset: 0x000406D8
		public override bool CanValidate(Type type)
		{
			return type == typeof(string);
		}
	}
}
