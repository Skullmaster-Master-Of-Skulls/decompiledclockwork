using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Owin.Security;

namespace Microsoft.Owin
{
	/// <summary>
	/// This wraps OWIN environment dictionary and provides strongly typed accessors.
	/// </summary>
	// Token: 0x0200000E RID: 14
	public interface IOwinContext
	{
		/// <summary>
		/// Gets a wrapper exposing request specific properties.
		/// </summary>
		/// <returns>A wrapper exposing request specific properties.</returns>
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000059 RID: 89
		IOwinRequest Request { get; }

		/// <summary>
		/// Gets a wrapper exposing response specific properties.
		/// </summary>
		/// <returns>A wrapper exposing response specific properties.</returns>
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600005A RID: 90
		IOwinResponse Response { get; }

		/// <summary>
		/// Gets the Authentication middleware functionality available on the current request.
		/// </summary>
		/// <returns>The authentication middleware functionality available on the current request.</returns>
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600005B RID: 91
		IAuthenticationManager Authentication { get; }

		/// <summary>
		/// Gets the OWIN environment.
		/// </summary>
		/// <returns>The OWIN environment.</returns>
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600005C RID: 92
		IDictionary<string, object> Environment { get; }

		/// <summary>
		/// Gets or sets the host.TraceOutput environment value.
		/// </summary>
		/// <returns>The host.TraceOutput TextWriter.</returns>
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600005D RID: 93
		// (set) Token: 0x0600005E RID: 94
		TextWriter TraceOutput { get; set; }

		/// <summary>
		/// Gets a value from the OWIN environment, or returns default(T) if not present.
		/// </summary>
		/// <typeparam name="T">The type of the value.</typeparam>
		/// <param name="key">The key of the value to get.</param>
		/// <returns>The value with the specified key or the default(T) if not present.</returns>
		// Token: 0x0600005F RID: 95
		T Get<T>(string key);

		/// <summary>
		/// Sets the given key and value in the OWIN environment.
		/// </summary>
		/// <typeparam name="T">The type of the value.</typeparam>
		/// <param name="key">The key of the value to set.</param>
		/// <param name="value">The value to set.</param>
		/// <returns>This instance.</returns>
		// Token: 0x06000060 RID: 96
		IOwinContext Set<T>(string key, T value);
	}
}
