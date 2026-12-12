using System;

namespace Spire.Xls.Core
{
	/// <summary>
	/// Supports cloning, which creates a new instance of a class
	/// with the same value as an existing instance.
	/// </summary>
	// Token: 0x02000056 RID: 86
	public interface ICloneParent
	{
		/// <summary>
		/// Creates a new object that is a copy of the current instance.
		/// </summary>
		/// <param name="parent">Parent object for a copy of this instance.</param>
		/// <returns>A new object that is a copy of this instance.</returns>
		// Token: 0x06000846 RID: 2118
		object Clone(object parent);
	}
}
