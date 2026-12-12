using System;

namespace Telerik.Web
{
	/// <summary>
	/// Specifies this property is an element reference and should be converted during serialization.
	/// The default (e.g. cases without this attribute) will generate the element's ID
	/// </summary>
	// Token: 0x02000F5E RID: 3934
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class ElementReferenceAttribute : Attribute
	{
	}
}
