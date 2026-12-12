using System;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	/// <summary>
	/// A camel case naming strategy.
	/// </summary>
	// Token: 0x02000067 RID: 103
	public class CamelCaseNamingStrategy : NamingStrategy
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Newtonsoft.Json.Serialization.CamelCaseNamingStrategy" /> class.
		/// </summary>
		/// <param name="processDictionaryKeys">
		/// A flag indicating whether dictionary keys should be processed.
		/// </param>
		/// <param name="overrideSpecifiedNames">
		/// A flag indicating whether explicitly specified property names should be processed,
		/// e.g. a property name customized with a <see cref="T:Newtonsoft.Json.JsonPropertyAttribute" />.
		/// </param>
		// Token: 0x060005D8 RID: 1496 RVA: 0x0001915D File Offset: 0x0001735D
		public CamelCaseNamingStrategy(bool processDictionaryKeys, bool overrideSpecifiedNames)
		{
			base.ProcessDictionaryKeys = processDictionaryKeys;
			base.OverrideSpecifiedNames = overrideSpecifiedNames;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Newtonsoft.Json.Serialization.CamelCaseNamingStrategy" /> class.
		/// </summary>
		/// <param name="processDictionaryKeys">
		/// A flag indicating whether dictionary keys should be processed.
		/// </param>
		/// <param name="overrideSpecifiedNames">
		/// A flag indicating whether explicitly specified property names should be processed,
		/// e.g. a property name customized with a <see cref="T:Newtonsoft.Json.JsonPropertyAttribute" />.
		/// </param>
		/// <param name="processExtensionDataNames">
		/// A flag indicating whether extension data names should be processed.
		/// </param>
		// Token: 0x060005D9 RID: 1497 RVA: 0x00019173 File Offset: 0x00017373
		public CamelCaseNamingStrategy(bool processDictionaryKeys, bool overrideSpecifiedNames, bool processExtensionDataNames)
			: this(processDictionaryKeys, overrideSpecifiedNames)
		{
			base.ProcessExtensionDataNames = processExtensionDataNames;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Newtonsoft.Json.Serialization.CamelCaseNamingStrategy" /> class.
		/// </summary>
		// Token: 0x060005DA RID: 1498 RVA: 0x00019184 File Offset: 0x00017384
		public CamelCaseNamingStrategy()
		{
		}

		/// <summary>
		/// Resolves the specified property name.
		/// </summary>
		/// <param name="name">The property name to resolve.</param>
		/// <returns>The resolved property name.</returns>
		// Token: 0x060005DB RID: 1499 RVA: 0x0001918C File Offset: 0x0001738C
		protected override string ResolvePropertyName(string name)
		{
			return StringUtils.ToCamelCase(name);
		}
	}
}
