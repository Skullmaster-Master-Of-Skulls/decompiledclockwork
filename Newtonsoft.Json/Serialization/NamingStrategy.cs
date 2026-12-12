using System;

namespace Newtonsoft.Json.Serialization
{
	/// <summary>
	/// A base class for resolving how property names and dictionary keys are serialized.
	/// </summary>
	// Token: 0x02000091 RID: 145
	public abstract class NamingStrategy
	{
		/// <summary>
		/// A flag indicating whether dictionary keys should be processed.
		/// Defaults to <c>false</c>.
		/// </summary>
		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060007E0 RID: 2016 RVA: 0x000230AC File Offset: 0x000212AC
		// (set) Token: 0x060007E1 RID: 2017 RVA: 0x000230B4 File Offset: 0x000212B4
		public bool ProcessDictionaryKeys { get; set; }

		/// <summary>
		/// A flag indicating whether extension data names should be processed.
		/// Defaults to <c>false</c>.
		/// </summary>
		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060007E2 RID: 2018 RVA: 0x000230BD File Offset: 0x000212BD
		// (set) Token: 0x060007E3 RID: 2019 RVA: 0x000230C5 File Offset: 0x000212C5
		public bool ProcessExtensionDataNames { get; set; }

		/// <summary>
		/// A flag indicating whether explicitly specified property names,
		/// e.g. a property name customized with a <see cref="T:Newtonsoft.Json.JsonPropertyAttribute" />, should be processed.
		/// Defaults to <c>false</c>.
		/// </summary>
		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060007E4 RID: 2020 RVA: 0x000230CE File Offset: 0x000212CE
		// (set) Token: 0x060007E5 RID: 2021 RVA: 0x000230D6 File Offset: 0x000212D6
		public bool OverrideSpecifiedNames { get; set; }

		/// <summary>
		/// Gets the serialized name for a given property name.
		/// </summary>
		/// <param name="name">The initial property name.</param>
		/// <param name="hasSpecifiedName">A flag indicating whether the property has had a name explicitly specified.</param>
		/// <returns>The serialized property name.</returns>
		// Token: 0x060007E6 RID: 2022 RVA: 0x000230DF File Offset: 0x000212DF
		public virtual string GetPropertyName(string name, bool hasSpecifiedName)
		{
			if (hasSpecifiedName && !this.OverrideSpecifiedNames)
			{
				return name;
			}
			return this.ResolvePropertyName(name);
		}

		/// <summary>
		/// Gets the serialized name for a given extension data name.
		/// </summary>
		/// <param name="name">The initial extension data name.</param>
		/// <returns>The serialized extension data name.</returns>
		// Token: 0x060007E7 RID: 2023 RVA: 0x000230F5 File Offset: 0x000212F5
		public virtual string GetExtensionDataName(string name)
		{
			if (!this.ProcessExtensionDataNames)
			{
				return name;
			}
			return this.ResolvePropertyName(name);
		}

		/// <summary>
		/// Gets the serialized key for a given dictionary key.
		/// </summary>
		/// <param name="key">The initial dictionary key.</param>
		/// <returns>The serialized dictionary key.</returns>
		// Token: 0x060007E8 RID: 2024 RVA: 0x00023108 File Offset: 0x00021308
		public virtual string GetDictionaryKey(string key)
		{
			if (!this.ProcessDictionaryKeys)
			{
				return key;
			}
			return this.ResolvePropertyName(key);
		}

		/// <summary>
		/// Resolves the specified property name.
		/// </summary>
		/// <param name="name">The property name to resolve.</param>
		/// <returns>The resolved property name.</returns>
		// Token: 0x060007E9 RID: 2025
		protected abstract string ResolvePropertyName(string name);
	}
}
