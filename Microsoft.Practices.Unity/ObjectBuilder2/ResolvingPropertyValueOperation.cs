using System;
using Microsoft.Practices.Unity.Properties;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// This class records the information about which property value is currently
	/// being resolved, and is responsible for generating the error string required when
	/// an error has occurred.
	/// </summary>
	// Token: 0x0200005F RID: 95
	public class ResolvingPropertyValueOperation : PropertyOperation
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Object" /> class.
		/// </summary>
		// Token: 0x060001A1 RID: 417 RVA: 0x0000604D File Offset: 0x0000424D
		public ResolvingPropertyValueOperation(Type typeBeingConstructed, string propertyName)
			: base(typeBeingConstructed, propertyName)
		{
		}

		/// <summary>
		/// Get a format string used to create the description. Called by
		/// the base <see cref="M:Microsoft.Practices.ObjectBuilder2.PropertyOperation.ToString" /> method.
		/// </summary>
		/// <returns>The format string.</returns>
		// Token: 0x060001A2 RID: 418 RVA: 0x00006057 File Offset: 0x00004257
		protected override string GetDescriptionFormat()
		{
			return Resources.ResolvingPropertyValueOperation;
		}
	}
}
