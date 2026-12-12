using System;
using Microsoft.Data.Edm.Expressions;

namespace Microsoft.Data.Edm.Annotations
{
	/// <summary>
	/// Represents a property binding specified as part of an EDM type annotation.
	/// </summary>
	// Token: 0x0200008A RID: 138
	public interface IEdmPropertyValueBinding : IEdmElement
	{
		/// <summary>
		/// Gets the property that is given a value by the annotation.
		/// </summary>
		// Token: 0x17000130 RID: 304
		// (get) Token: 0x0600023D RID: 573
		IEdmProperty BoundProperty { get; }

		/// <summary>
		/// Gets the expression producing the value of the annotation.
		/// </summary>
		// Token: 0x17000131 RID: 305
		// (get) Token: 0x0600023E RID: 574
		IEdmExpression Value { get; }
	}
}
