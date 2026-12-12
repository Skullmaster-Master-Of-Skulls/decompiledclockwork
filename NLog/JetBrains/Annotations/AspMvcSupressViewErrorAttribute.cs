using System;

namespace JetBrains.Annotations
{
	/// <summary>
	/// ASP.NET MVC attribute. Allows disabling all inspections
	/// for MVC views within a class or a method.
	/// </summary>
	// Token: 0x02000019 RID: 25
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
	internal sealed class AspMvcSupressViewErrorAttribute : Attribute
	{
	}
}
