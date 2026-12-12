using System;
using System.Collections.Generic;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity
{
	/// <summary>
	/// Provides access to the names registered for a container.
	/// </summary>
	// Token: 0x02000003 RID: 3
	public interface IRegisteredNamesPolicy : IBuilderPolicy
	{
		/// <summary>
		/// Gets the names registered for a type.
		/// </summary>
		/// <param name="type">The type.</param>
		/// <returns>The names registered for <paramref name="type" />.</returns>
		// Token: 0x06000001 RID: 1
		IEnumerable<string> GetRegisteredNames(Type type);
	}
}
