using System;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     Mimimal set of data needed to persist role information
	/// </summary>
	/// <typeparam name="TKey"></typeparam>
	// Token: 0x0200003F RID: 63
	public interface IRole<out TKey>
	{
		/// <summary>
		///     Id of the role
		/// </summary>
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000126 RID: 294
		TKey Id { get; }

		/// <summary>
		///     Name of the role
		/// </summary>
		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000127 RID: 295
		// (set) Token: 0x06000128 RID: 296
		string Name { get; set; }
	}
}
