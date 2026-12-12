using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x020006C7 RID: 1735
	[AttributeUsage(AttributeTargets.Property)]
	internal sealed class RegexMatchTimeoutValidatorAttribute : ConfigurationValidatorAttribute
	{
		// Token: 0x170017E4 RID: 6116
		// (get) Token: 0x060053C7 RID: 21447 RVA: 0x001264E8 File Offset: 0x001246E8
		public override ConfigurationValidatorBase ValidatorInstance
		{
			get
			{
				return new RegexMatchTimeoutValidator();
			}
		}
	}
}
