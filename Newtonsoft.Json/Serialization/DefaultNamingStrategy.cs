using System;

namespace Newtonsoft.Json.Serialization
{
	/// <summary>
	/// The default naming strategy. Property names and dictionary keys are unchanged.
	/// </summary>
	// Token: 0x0200006B RID: 107
	public class DefaultNamingStrategy : NamingStrategy
	{
		/// <summary>
		/// Resolves the specified property name.
		/// </summary>
		/// <param name="name">The property name to resolve.</param>
		/// <returns>The resolved property name.</returns>
		// Token: 0x0600061F RID: 1567 RVA: 0x0001B07C File Offset: 0x0001927C
		protected override string ResolvePropertyName(string name)
		{
			return name;
		}
	}
}
