using System;

namespace NLog.Config
{
	/// <summary>
	/// Indicates NLog should not scan this property during configuration.
	/// </summary>
	// Token: 0x02000054 RID: 84
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class NLogConfigurationIgnorePropertyAttribute : Attribute
	{
	}
}
