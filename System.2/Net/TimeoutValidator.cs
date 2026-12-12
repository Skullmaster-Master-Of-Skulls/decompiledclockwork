using System;
using System.Configuration;

namespace System.Net
{
	// Token: 0x02000223 RID: 547
	internal sealed class TimeoutValidator : ConfigurationValidatorBase
	{
		// Token: 0x0600140D RID: 5133 RVA: 0x0006A694 File Offset: 0x00068894
		internal TimeoutValidator(bool zeroValid)
		{
			this._zeroValid = zeroValid;
		}

		// Token: 0x0600140E RID: 5134 RVA: 0x0006A6A3 File Offset: 0x000688A3
		public override bool CanValidate(Type type)
		{
			return type == typeof(int) || type == typeof(long);
		}

		// Token: 0x0600140F RID: 5135 RVA: 0x0006A6CC File Offset: 0x000688CC
		public override void Validate(object value)
		{
			if (value == null)
			{
				return;
			}
			int num = (int)value;
			if (this._zeroValid && num == 0)
			{
				return;
			}
			if (num <= 0 && num != -1)
			{
				throw new ConfigurationErrorsException(SR.GetString("net_io_timeout_use_gt_zero"));
			}
		}

		// Token: 0x04001603 RID: 5635
		private bool _zeroValid;
	}
}
