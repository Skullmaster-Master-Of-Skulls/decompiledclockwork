using System;

namespace System.Web.Http.Services
{
	/// <summary> Defines a decorator that exposes the inner decorated object. </summary>
	/// <typeparam name="T">This type parameter is covariant. That is, you can use either the type you specified or any type that is more derived. For more information about covariance and contravariance, see .</typeparam>
	// Token: 0x020000A0 RID: 160
	public interface IDecorator<out T>
	{
		/// <summary> Gets the inner object. </summary>
		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060003D2 RID: 978
		T Inner { get; }
	}
}
