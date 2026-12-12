using System;

namespace JetBrains.Annotations
{
	/// <summary>
	/// ASP.NET MVC attribute. Indicates that a parameter is an MVC model type.
	/// Use this attribute for custom wrappers similar to
	/// <c>System.Web.Mvc.Controller.View(String, Object)</c>
	/// </summary>
	// Token: 0x02000017 RID: 23
	[AttributeUsage(AttributeTargets.Parameter)]
	internal sealed class AspMvcModelTypeAttribute : Attribute
	{
	}
}
