using System;

namespace System.Configuration
{
	/// <summary>Declaratively instructs the .NET Framework to perform time validation on a configuration property. This class cannot be inherited.</summary>
	// Token: 0x02000076 RID: 118
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class PositiveTimeSpanValidatorAttribute : ConfigurationValidatorAttribute
	{
		/// <summary>Gets an instance of the <see cref="T:System.Configuration.PositiveTimeSpanValidator" /> class.</summary>
		/// <returns>The <see cref="T:System.Configuration.ConfigurationValidatorBase" /> validator instance.</returns>
		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000497 RID: 1175 RVA: 0x00018FAF File Offset: 0x000171AF
		public override ConfigurationValidatorBase ValidatorInstance
		{
			get
			{
				return new PositiveTimeSpanValidator();
			}
		}
	}
}
