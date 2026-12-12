using System;

namespace JetBrains.Annotations
{
	/// <summary>
	/// Razor attribute. Indicates that a parameter or a method is a Razor section.
	/// Use this attribute for custom wrappers similar to 
	/// <c>System.Web.WebPages.WebPageBase.RenderSection(String)</c>
	/// </summary>
	// Token: 0x02000021 RID: 33
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Parameter, Inherited = true)]
	internal sealed class RazorSectionAttribute : Attribute
	{
	}
}
