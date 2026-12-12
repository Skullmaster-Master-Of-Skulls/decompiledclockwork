using System;

namespace Renci.SshNet.Security
{
	/// <summary>
	/// Represents the abstract base class from which all implementations of algorithms must inherit.
	/// </summary>
	// Token: 0x02000069 RID: 105
	public abstract class Algorithm
	{
		/// <summary>
		/// Gets algorithm name.
		/// </summary>
		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000648 RID: 1608
		public abstract string Name { get; }
	}
}
