using System;
using Microsoft.Practices.Unity.Properties;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// This class records the information about which property value is currently
	/// being set, and is responsible for generating the error string required when
	/// an error has occurred.
	/// </summary>
	// Token: 0x02000061 RID: 97
	public class SettingPropertyOperation : PropertyOperation
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Practices.ObjectBuilder2.SettingPropertyOperation" /> class.
		/// </summary>
		/// <param name="typeBeingConstructed">Type property is on.</param>
		/// <param name="propertyName">Name of property being set.</param>
		// Token: 0x060001A9 RID: 425 RVA: 0x0000633B File Offset: 0x0000453B
		public SettingPropertyOperation(Type typeBeingConstructed, string propertyName)
			: base(typeBeingConstructed, propertyName)
		{
		}

		/// <summary>
		/// Get a format string used to create the description. Called by
		/// the base <see cref="M:Microsoft.Practices.ObjectBuilder2.PropertyOperation.ToString" /> method.
		/// </summary>
		/// <returns>The format string.</returns>
		// Token: 0x060001AA RID: 426 RVA: 0x00006345 File Offset: 0x00004545
		protected override string GetDescriptionFormat()
		{
			return Resources.SettingPropertyOperation;
		}
	}
}
