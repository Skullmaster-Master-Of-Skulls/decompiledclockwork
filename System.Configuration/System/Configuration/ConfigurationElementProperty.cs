using System;

namespace System.Configuration
{
	/// <summary>Specifies the property of a configuration element. This class cannot be inherited.</summary>
	// Token: 0x02000027 RID: 39
	public sealed class ConfigurationElementProperty
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigurationElementProperty" /> class, based on a supplied parameter.</summary>
		/// <param name="validator">A <see cref="T:System.Configuration.ConfigurationValidatorBase" /> object.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="validator" /> is <see langword="null" />.</exception>
		// Token: 0x060001DB RID: 475 RVA: 0x0000F22E File Offset: 0x0000D42E
		public ConfigurationElementProperty(ConfigurationValidatorBase validator)
		{
			if (validator == null)
			{
				throw new ArgumentNullException("validator");
			}
			this._validator = validator;
		}

		/// <summary>Gets a <see cref="T:System.Configuration.ConfigurationValidatorBase" /> object used to validate the <see cref="T:System.Configuration.ConfigurationElementProperty" /> object.</summary>
		/// <returns>A <see cref="T:System.Configuration.ConfigurationValidatorBase" /> object.</returns>
		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060001DC RID: 476 RVA: 0x0000F24B File Offset: 0x0000D44B
		public ConfigurationValidatorBase Validator
		{
			get
			{
				return this._validator;
			}
		}

		// Token: 0x040001BF RID: 447
		private ConfigurationValidatorBase _validator;
	}
}
