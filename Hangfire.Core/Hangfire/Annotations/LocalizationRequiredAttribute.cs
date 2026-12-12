using System;

namespace Hangfire.Annotations
{
	/// <summary>
	/// Indicates that marked element should be localized or not
	/// </summary>
	/// <example><code>
	/// [LocalizationRequiredAttribute(true)]
	/// public class Foo 
	/// {
	///     private string str = "my string"; // Warning: Localizable string
	/// }
	/// </code></example>
	// Token: 0x02000097 RID: 151
	[AttributeUsage(AttributeTargets.All)]
	public sealed class LocalizationRequiredAttribute : Attribute
	{
		// Token: 0x06000454 RID: 1108 RVA: 0x0000B274 File Offset: 0x00009474
		public LocalizationRequiredAttribute()
			: this(true)
		{
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x0000B280 File Offset: 0x00009480
		public LocalizationRequiredAttribute(bool required)
		{
			this.Required = required;
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x0000B290 File Offset: 0x00009490
		// (set) Token: 0x06000457 RID: 1111 RVA: 0x0000B298 File Offset: 0x00009498
		public bool Required { get; private set; }
	}
}
