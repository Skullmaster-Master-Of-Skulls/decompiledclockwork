using System;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     Minimal interface for a user with id and username
	/// </summary>
	/// <typeparam name="TKey"></typeparam>
	// Token: 0x02000042 RID: 66
	public interface IUser<out TKey>
	{
		/// <summary>
		///     Unique key for the user
		/// </summary>
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600012E RID: 302
		TKey Id { get; }

		/// <summary>
		///     Unique username
		/// </summary>
		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600012F RID: 303
		// (set) Token: 0x06000130 RID: 304
		string UserName { get; set; }
	}
}
