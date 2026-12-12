using System;

namespace System.Configuration.Internal
{
	/// <summary>Defines an interface used by the .NET Framework to support the initialization of configuration properties.</summary>
	// Token: 0x020000AE RID: 174
	public interface IConfigSystem
	{
		/// <summary>Initializes a configuration object.</summary>
		/// <param name="typeConfigHost">The type of configuration host.</param>
		/// <param name="hostInitParams">An array of configuration host parameters.</param>
		// Token: 0x060006EB RID: 1771
		void Init(Type typeConfigHost, params object[] hostInitParams);

		/// <summary>Gets the configuration host.</summary>
		/// <returns>An <see cref="T:System.Configuration.Internal.IInternalConfigHost" /> object that is used by the .NET Framework to initialize application configuration properties.</returns>
		// Token: 0x17000216 RID: 534
		// (get) Token: 0x060006EC RID: 1772
		IInternalConfigHost Host { get; }

		/// <summary>Gets the root of the configuration hierarchy.</summary>
		/// <returns>An <see cref="T:System.Configuration.Internal.IInternalConfigRoot" /> object.</returns>
		// Token: 0x17000217 RID: 535
		// (get) Token: 0x060006ED RID: 1773
		IInternalConfigRoot Root { get; }
	}
}
