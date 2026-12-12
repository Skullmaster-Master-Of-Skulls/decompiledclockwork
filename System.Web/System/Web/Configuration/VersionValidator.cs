using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x0200076D RID: 1901
	internal sealed class VersionValidator : ConfigurationValidatorBase
	{
		// Token: 0x06005B96 RID: 23446 RVA: 0x0013D49E File Offset: 0x0013B69E
		public VersionValidator(Version minimumVersion)
		{
			this._minimumVersion = minimumVersion;
		}

		// Token: 0x06005B97 RID: 23447 RVA: 0x0013D4AD File Offset: 0x0013B6AD
		public override bool CanValidate(Type type)
		{
			return typeof(Version).Equals(type);
		}

		// Token: 0x06005B98 RID: 23448 RVA: 0x0013D4BF File Offset: 0x0013B6BF
		public override void Validate(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if ((Version)value < this._minimumVersion)
			{
				throw new ArgumentOutOfRangeException("value", SR.GetString("Config_control_rendering_compatibility_version_is_less_than_minimum_version"));
			}
		}

		// Token: 0x04003041 RID: 12353
		private readonly Version _minimumVersion;
	}
}
