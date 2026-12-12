using System;

namespace Hangfire.Annotations
{
	/// <summary>
	/// Indicates that the marked method builds string by format pattern and (optional) arguments.
	/// Parameter, which contains format string, should be given in constructor. The format string
	/// should be in <see cref="M:System.String.Format(System.IFormatProvider,System.String,System.Object[])" />-like form
	/// </summary>
	/// <example><code>
	/// [StringFormatMethod("message")]
	/// public void ShowError(string message, params object[] args) { /* do something */ }
	///
	/// public void Foo() 
	/// {
	///     ShowError("Failed: {0}"); // Warning: Non-existing argument in format string
	/// }
	/// </code></example>
	// Token: 0x02000093 RID: 147
	[AttributeUsage(AttributeTargets.Constructor | AttributeTargets.Method)]
	public sealed class StringFormatMethodAttribute : Attribute
	{
		/// <param name="formatParameterName">
		/// Specifies which parameter of an annotated method should be treated as format-string
		/// </param>
		// Token: 0x06000446 RID: 1094 RVA: 0x0000B1D0 File Offset: 0x000093D0
		public StringFormatMethodAttribute(string formatParameterName)
		{
			this.FormatParameterName = formatParameterName;
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x0000B1E0 File Offset: 0x000093E0
		// (set) Token: 0x06000448 RID: 1096 RVA: 0x0000B1E8 File Offset: 0x000093E8
		public string FormatParameterName { get; private set; }
	}
}
