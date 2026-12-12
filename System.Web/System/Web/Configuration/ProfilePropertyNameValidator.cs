using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x02000732 RID: 1842
	internal sealed class ProfilePropertyNameValidator : ConfigurationValidatorBase
	{
		// Token: 0x060058CF RID: 22735 RVA: 0x001365EF File Offset: 0x001347EF
		public override bool CanValidate(Type type)
		{
			return type == typeof(string);
		}

		// Token: 0x060058D0 RID: 22736 RVA: 0x00136604 File Offset: 0x00134804
		public override void Validate(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			string text = value as string;
			if (text != null)
			{
				text = text.Trim();
			}
			if (string.IsNullOrEmpty(text))
			{
				throw new ArgumentException(SR.GetString("Profile_name_can_not_be_empty"));
			}
			if (text.Contains("."))
			{
				throw new ArgumentException(SR.GetString("Profile_name_can_not_contain_period"));
			}
		}

		// Token: 0x04002F2F RID: 12079
		internal static ProfilePropertyNameValidator SingletonInstance = new ProfilePropertyNameValidator();
	}
}
