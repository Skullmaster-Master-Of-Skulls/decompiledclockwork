using System;
using NLog.Config;

namespace NLog.Filters
{
	/// <summary>
	/// Marks class as a layout renderer and assigns a name to it.
	/// </summary>
	// Token: 0x0200005E RID: 94
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class FilterAttribute : NameBaseAttribute
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Filters.FilterAttribute" /> class.
		/// </summary>
		/// <param name="name">Name of the filter.</param>
		// Token: 0x06000224 RID: 548 RVA: 0x000086E0 File Offset: 0x000068E0
		public FilterAttribute(string name)
			: base(name)
		{
		}
	}
}
