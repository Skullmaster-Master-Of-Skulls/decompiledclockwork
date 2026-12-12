using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001F5 RID: 501
	public class VerificationModeValidation : ConfigurationValidatorBase
	{
		// Token: 0x06000E81 RID: 3713 RVA: 0x00041594 File Offset: 0x00040594
		public override void Validate(object value)
		{
			string text = value as string;
			if (text != "TrustedPeopleOrChain" && text != "TrustedPeopleOnly" && text != "ChainOnly")
			{
				throw new ConfigurationErrorsException(SR.GetString("WSE3006", new object[] { text }));
			}
		}

		// Token: 0x06000E82 RID: 3714 RVA: 0x000415EB File Offset: 0x000405EB
		public override bool CanValidate(Type type)
		{
			return type == typeof(string);
		}
	}
}
