using System;

namespace System.Runtime.InteropServices
{
	/// <summary>Sets the default value of a parameter when called from a language that supports default parameters. This class cannot be inherited.</summary>
	// Token: 0x020003DA RID: 986
	[AttributeUsage(AttributeTargets.Parameter)]
	[global::__DynamicallyInvokable]
	public sealed class DefaultParameterValueAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.InteropServices.DefaultParameterValueAttribute" /> class with the default value of a parameter.</summary>
		/// <param name="value">An object that represents the default value of a parameter.</param>
		// Token: 0x060025E6 RID: 9702 RVA: 0x000B01B0 File Offset: 0x000AE3B0
		[global::__DynamicallyInvokable]
		public DefaultParameterValueAttribute(object value)
		{
			this.value = value;
		}

		/// <summary>Gets the default value of a parameter.</summary>
		/// <returns>An object that represents the default value of a parameter.</returns>
		// Token: 0x1700096E RID: 2414
		// (get) Token: 0x060025E7 RID: 9703 RVA: 0x000B01BF File Offset: 0x000AE3BF
		[global::__DynamicallyInvokable]
		public object Value
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this.value;
			}
		}

		// Token: 0x04002069 RID: 8297
		private object value;
	}
}
