using System;

namespace Microsoft.Practices.Unity.Configuration
{
	/// <summary>
	/// Base class for Unity configuration section extensions.
	/// Derived classes are used to add custom elements and aliases
	/// into the configuration section being loaded.
	/// </summary>
	// Token: 0x02000038 RID: 56
	public abstract class SectionExtension
	{
		/// <summary>
		/// Add the extensions to the section via the context.
		/// </summary>
		/// <param name="context">Context object that can be used to add elements and aliases.</param>
		// Token: 0x060001C9 RID: 457
		public abstract void AddExtensions(SectionExtensionContext context);
	}
}
