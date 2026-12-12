using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Owin.Security;

namespace Microsoft.Owin
{
	/// <summary>
	/// This wraps OWIN environment dictionary and provides strongly typed accessors.
	/// </summary>
	// Token: 0x02000020 RID: 32
	public class OwinContext : IOwinContext
	{
		/// <summary>
		/// Create a new context with only request and response header collections.
		/// </summary>
		// Token: 0x060000CD RID: 205 RVA: 0x00003A00 File Offset: 0x00001C00
		public OwinContext()
		{
			IDictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.Ordinal);
			dictionary["owin.RequestHeaders"] = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
			dictionary["owin.ResponseHeaders"] = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
			this.Environment = dictionary;
			this.Request = new OwinRequest(dictionary);
			this.Response = new OwinResponse(dictionary);
		}

		/// <summary>
		/// Create a new wrapper.
		/// </summary>
		/// <param name="environment">OWIN environment dictionary which stores state information about the request, response and relevant server state.</param>
		// Token: 0x060000CE RID: 206 RVA: 0x00003A67 File Offset: 0x00001C67
		public OwinContext(IDictionary<string, object> environment)
		{
			if (environment == null)
			{
				throw new ArgumentNullException("environment");
			}
			this.Environment = environment;
			this.Request = new OwinRequest(environment);
			this.Response = new OwinResponse(environment);
		}

		/// <summary>
		/// Gets a wrapper exposing request specific properties.
		/// </summary>
		/// <returns>A wrapper exposing request specific properties.</returns>
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00003A9C File Offset: 0x00001C9C
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x00003AA4 File Offset: 0x00001CA4
		public virtual IOwinRequest Request { get; private set; }

		/// <summary>
		/// Gets a wrapper exposing response specific properties.
		/// </summary>
		/// <returns>A wrapper exposing response specific properties.</returns>
		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00003AAD File Offset: 0x00001CAD
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x00003AB5 File Offset: 0x00001CB5
		public virtual IOwinResponse Response { get; private set; }

		/// <summary>
		/// Gets the Authentication middleware functionality available on the current request.
		/// </summary>
		/// <returns>The authentication middleware functionality available on the current request.</returns>
		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00003ABE File Offset: 0x00001CBE
		public IAuthenticationManager Authentication
		{
			get
			{
				return new AuthenticationManager(this);
			}
		}

		/// <summary>
		/// Gets the OWIN environment.
		/// </summary>
		/// <returns>The OWIN environment.</returns>
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x00003AC6 File Offset: 0x00001CC6
		// (set) Token: 0x060000D5 RID: 213 RVA: 0x00003ACE File Offset: 0x00001CCE
		public virtual IDictionary<string, object> Environment { get; private set; }

		/// <summary>
		/// Gets or sets the host.TraceOutput environment value.
		/// </summary>
		/// <returns>The host.TraceOutput TextWriter.</returns>
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x00003AD7 File Offset: 0x00001CD7
		// (set) Token: 0x060000D7 RID: 215 RVA: 0x00003AE4 File Offset: 0x00001CE4
		public virtual TextWriter TraceOutput
		{
			get
			{
				return this.Get<TextWriter>("host.TraceOutput");
			}
			set
			{
				this.Set<TextWriter>("host.TraceOutput", value);
			}
		}

		/// <summary>
		/// Gets a value from the OWIN environment, or returns default(T) if not present.
		/// </summary>
		/// <typeparam name="T">The type of the value.</typeparam>
		/// <param name="key">The key of the value to get.</param>
		/// <returns>The value with the specified key or the default(T) if not present.</returns>
		// Token: 0x060000D8 RID: 216 RVA: 0x00003AF4 File Offset: 0x00001CF4
		public virtual T Get<T>(string key)
		{
			object obj;
			if (!this.Environment.TryGetValue(key, out obj))
			{
				return default(T);
			}
			return (T)((object)obj);
		}

		/// <summary>
		/// Sets the given key and value in the OWIN environment.
		/// </summary>
		/// <typeparam name="T">The type of the value.</typeparam>
		/// <param name="key">The key of the value to set.</param>
		/// <param name="value">The value to set.</param>
		/// <returns>This instance.</returns>
		// Token: 0x060000D9 RID: 217 RVA: 0x00003B21 File Offset: 0x00001D21
		public virtual IOwinContext Set<T>(string key, T value)
		{
			this.Environment[key] = value;
			return this;
		}
	}
}
