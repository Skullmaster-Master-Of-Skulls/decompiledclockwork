using System;

namespace Microsoft.Practices.Unity.Configuration.ConfigurationHelpers
{
	/// <summary>
	/// An element that has a child Value property.
	/// </summary>
	// Token: 0x0200002A RID: 42
	public interface IValueProvidingElement
	{
		/// <summary>
		/// String that will be deserialized to provide the value.
		/// </summary>
		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000145 RID: 325
		// (set) Token: 0x06000146 RID: 326
		ParameterValueElement Value { get; set; }

		/// <summary>
		/// A string describing where the value this element contains
		/// is being used. For example, if setting a property Prop1,
		/// this should return "property Prop1" (in english).
		/// </summary>
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000147 RID: 327
		string DestinationName { get; }
	}
}
