using System;
using NLog.Config;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// Designates a property of the class as an ambient property.
	/// </summary>
	/// <example>
	/// non-ambient:  ${uppercase:${level}} 
	/// ambient    :  ${level:uppercase} 
	/// </example>
	// Token: 0x020000C1 RID: 193
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
	public sealed class AmbientPropertyAttribute : NameBaseAttribute
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LayoutRenderers.AmbientPropertyAttribute" /> class.
		/// </summary>
		/// <param name="name">Ambient property name.</param>
		// Token: 0x060005AB RID: 1451 RVA: 0x0000CC8D File Offset: 0x0000AE8D
		public AmbientPropertyAttribute(string name)
			: base(name)
		{
		}
	}
}
