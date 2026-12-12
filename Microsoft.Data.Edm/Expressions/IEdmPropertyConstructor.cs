using System;

namespace Microsoft.Data.Edm.Expressions
{
	/// <summary>
	/// Represents an EDM property constructor specified as part of a EDM construction record expression.
	/// </summary>
	// Token: 0x02000086 RID: 134
	public interface IEdmPropertyConstructor : IEdmElement
	{
		/// <summary>
		/// Gets the name of the property.
		/// </summary>
		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000226 RID: 550
		string Name { get; }

		/// <summary>
		/// Gets the expression for the value of the property.
		/// </summary>
		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000227 RID: 551
		IEdmExpression Value { get; }
	}
}
