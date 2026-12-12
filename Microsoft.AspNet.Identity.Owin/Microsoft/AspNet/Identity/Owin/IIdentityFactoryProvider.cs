using System;
using Microsoft.Owin;

namespace Microsoft.AspNet.Identity.Owin
{
	/// <summary>
	///     Interface used to create objects per request
	/// </summary>
	/// <typeparam name="T"></typeparam>
	// Token: 0x02000005 RID: 5
	public interface IIdentityFactoryProvider<T> where T : IDisposable
	{
		/// <summary>
		///     Called once per request to create an object
		/// </summary>
		/// <param name="options"></param>
		/// <param name="context"></param>
		/// <returns></returns>
		// Token: 0x06000012 RID: 18
		T Create(IdentityFactoryOptions<T> options, IOwinContext context);

		/// <summary>
		///     Called at the end of the request to dispose the object created
		/// </summary>
		/// <param name="options"></param>
		/// <param name="instance"></param>
		// Token: 0x06000013 RID: 19
		void Dispose(IdentityFactoryOptions<T> options, T instance);
	}
}
