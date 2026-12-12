using System;
using System.Threading.Tasks;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     Used to validate an item
	/// </summary>
	/// <typeparam name="T"></typeparam>
	// Token: 0x0200001D RID: 29
	public interface IIdentityValidator<in T>
	{
		/// <summary>
		///     Validate the item
		/// </summary>
		/// <param name="item"></param>
		/// <returns></returns>
		// Token: 0x0600004A RID: 74
		Task<IdentityResult> ValidateAsync(T item);
	}
}
