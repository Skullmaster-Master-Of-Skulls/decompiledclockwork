using System;
using NLog.Config;

namespace NLog.Layouts
{
	/// <summary>
	/// Marks class as a layout renderer and assigns a format string to it.
	/// </summary>
	// Token: 0x02000117 RID: 279
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class LayoutAttribute : NameBaseAttribute
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Layouts.LayoutAttribute" /> class.
		/// </summary>
		/// <param name="name">Layout name.</param>
		// Token: 0x060007BD RID: 1981 RVA: 0x00010EEC File Offset: 0x0000F0EC
		public LayoutAttribute(string name)
			: base(name)
		{
		}
	}
}
