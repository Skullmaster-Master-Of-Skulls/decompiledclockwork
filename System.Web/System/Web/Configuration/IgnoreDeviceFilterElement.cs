using System;
using System.Configuration;
using System.Web.UI;

namespace System.Web.Configuration
{
	/// <summary>Configures a device filter element. </summary>
	// Token: 0x02000708 RID: 1800
	public sealed class IgnoreDeviceFilterElement : ConfigurationElement
	{
		// Token: 0x060056E2 RID: 22242 RVA: 0x0012FCB4 File Offset: 0x0012DEB4
		static IgnoreDeviceFilterElement()
		{
			IgnoreDeviceFilterElement._properties.Add(IgnoreDeviceFilterElement._propName);
		}

		// Token: 0x060056E3 RID: 22243 RVA: 0x00117A5A File Offset: 0x00115C5A
		internal IgnoreDeviceFilterElement()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.IgnoreDeviceFilterElement" /> class.</summary>
		/// <param name="name">The name of the element to ignore.</param>
		// Token: 0x060056E4 RID: 22244 RVA: 0x0012FD20 File Offset: 0x0012DF20
		public IgnoreDeviceFilterElement(string name)
		{
			base[IgnoreDeviceFilterElement._propName] = name;
		}

		// Token: 0x1700191D RID: 6429
		// (get) Token: 0x060056E5 RID: 22245 RVA: 0x0012FD34 File Offset: 0x0012DF34
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return IgnoreDeviceFilterElement._properties;
			}
		}

		/// <summary>Gets the name of the element to ignore.</summary>
		/// <returns>The name of the element to ignore.</returns>
		// Token: 0x1700191E RID: 6430
		// (get) Token: 0x060056E6 RID: 22246 RVA: 0x0012FD3B File Offset: 0x0012DF3B
		[ConfigurationProperty("name", IsRequired = true, IsKey = true)]
		[StringValidator(MinLength = 1)]
		public string Name
		{
			get
			{
				return (string)base[IgnoreDeviceFilterElement._propName];
			}
		}

		// Token: 0x1700191F RID: 6431
		// (get) Token: 0x060056E7 RID: 22247 RVA: 0x0012FD4D File Offset: 0x0012DF4D
		protected override ConfigurationElementProperty ElementProperty
		{
			get
			{
				return IgnoreDeviceFilterElement.s_elemProperty;
			}
		}

		// Token: 0x060056E8 RID: 22248 RVA: 0x0012FD54 File Offset: 0x0012DF54
		private static void ValidateElement(object value)
		{
			IgnoreDeviceFilterElement ignoreDeviceFilterElement = (IgnoreDeviceFilterElement)value;
			if (Util.ContainsWhiteSpace(ignoreDeviceFilterElement.Name))
			{
				throw new ConfigurationErrorsException(SR.GetString("Space_attribute", new object[] { "name" }));
			}
		}

		// Token: 0x04002E2C RID: 11820
		private static readonly ConfigurationElementProperty s_elemProperty = new ConfigurationElementProperty(new CallbackValidator(typeof(IgnoreDeviceFilterElement), new ValidatorCallback(IgnoreDeviceFilterElement.ValidateElement)));

		// Token: 0x04002E2D RID: 11821
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002E2E RID: 11822
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);
	}
}
