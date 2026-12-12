using System;
using NLog.Config;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// Marks class as a layout renderer and assigns a name to it.
	/// </summary>
	/// <remarks>This attribute is not required when registering the layout in the API.</remarks>
	// Token: 0x020000D7 RID: 215
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class LayoutRendererAttribute : NameBaseAttribute
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LayoutRenderers.LayoutRendererAttribute" /> class.
		/// </summary>
		/// <param name="name">Name of the layout renderer, without the `${ }`</param>
		// Token: 0x06000644 RID: 1604 RVA: 0x0000DFB1 File Offset: 0x0000C1B1
		public LayoutRendererAttribute(string name)
			: base(name)
		{
		}
	}
}
