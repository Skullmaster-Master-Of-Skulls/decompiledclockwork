using System;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// Represents a builder policy interface. Since there are no fixed requirements
	/// for policies, it acts as a marker interface from which to derive all other
	/// policy interfaces.
	/// </summary>
	// Token: 0x02000002 RID: 2
	[SuppressMessage("Microsoft.Design", "CA1040:AvoidEmptyInterfaces", Justification = "Marker interface")]
	public interface IBuilderPolicy
	{
	}
}
