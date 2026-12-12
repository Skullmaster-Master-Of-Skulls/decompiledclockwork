using System;
using System.Diagnostics.CodeAnalysis;

namespace NLog.Config
{
	/// <summary>
	/// Marks the class or a member as advanced. Advanced classes and members are hidden by 
	/// default in generated documentation.
	/// </summary>
	// Token: 0x0200003F RID: 63
	[AttributeUsage(AttributeTargets.Property)]
	[ExcludeFromCodeCoverage]
	public sealed class AdvancedAttribute : Attribute
	{
	}
}
