using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001F1 RID: 497
	public class TtlInSecondsConfigElement : ConfigurationElement
	{
		// Token: 0x06000E73 RID: 3699 RVA: 0x0004120C File Offset: 0x0004020C
		public TtlInSecondsConfigElement()
		{
			this._properties.Add(this._value);
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06000E74 RID: 3700 RVA: 0x00041266 File Offset: 0x00040266
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06000E75 RID: 3701 RVA: 0x0004126E File Offset: 0x0004026E
		internal int Value
		{
			get
			{
				return (int)base[this._value];
			}
		}

		// Token: 0x04000914 RID: 2324
		private ConfigurationProperty _value = new ConfigurationProperty("value", typeof(int), 14400, null, new TtlInSecondsConfigElement.TtlInSecondsValidationAttribute(), ConfigurationPropertyOptions.IsRequired);

		// Token: 0x04000915 RID: 2325
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x020001F2 RID: 498
		public class TtlInSecondsValidationAttribute : ConfigurationValidatorBase
		{
			// Token: 0x06000E76 RID: 3702 RVA: 0x00041284 File Offset: 0x00040284
			public override void Validate(object value)
			{
				int num = (int)value;
				if (num < 0 && num != -1)
				{
					throw new ConfigurationErrorsException(SR.GetString("WSE034", new object[] { num }));
				}
			}

			// Token: 0x06000E77 RID: 3703 RVA: 0x000412C1 File Offset: 0x000402C1
			public override bool CanValidate(Type type)
			{
				return type == typeof(int);
			}
		}
	}
}
