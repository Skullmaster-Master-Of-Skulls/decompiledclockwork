using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001E1 RID: 481
	public class SecurityLimitsValidation : ConfigurationValidatorBase
	{
		// Token: 0x06000E32 RID: 3634 RVA: 0x000401EB File Offset: 0x0003F1EB
		public SecurityLimitsValidation(string name)
		{
			this._propName = name;
		}

		// Token: 0x06000E33 RID: 3635 RVA: 0x000401FC File Offset: 0x0003F1FC
		public override void Validate(object value)
		{
			int num = (int)value;
			if (num < 0 && num != -1)
			{
				throw new ConfigurationErrorsException(SR.GetString("WSE020", new object[] { "Security", this._propName, num }));
			}
		}

		// Token: 0x06000E34 RID: 3636 RVA: 0x0004024A File Offset: 0x0003F24A
		public override bool CanValidate(Type type)
		{
			return type == typeof(int);
		}

		// Token: 0x040008E9 RID: 2281
		private string _propName;
	}
}
