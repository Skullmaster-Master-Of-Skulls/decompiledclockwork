using System;
using System.Collections;

namespace System.Web.UI.Design
{
	/// <summary>Provides a base class for accessing the types, directives, and controls in the current Web project document. This class must be inherited.</summary>
	// Token: 0x02000088 RID: 136
	public abstract class WebFormsReferenceManager
	{
		/// <summary>Gets the object type with the specified tag prefix and tag name.</summary>
		/// <param name="tagPrefix">The tag prefix of the type to retrieve.</param>
		/// <param name="tagName">The tag name of the type to retrieve.</param>
		/// <returns>The <see cref="T:System.Type" /> of the object with the specified tag prefix and name, if found; otherwise, <see langword="null" />.</returns>
		// Token: 0x0600040A RID: 1034
		public abstract Type GetType(string tagPrefix, string tagName);

		/// <summary>Gets the tag prefix for the specified object type.</summary>
		/// <param name="objectType">The type of the object.</param>
		/// <returns>The tag prefix for the specified object type, if found; otherwise, <see langword="null" />.</returns>
		// Token: 0x0600040B RID: 1035
		public abstract string GetTagPrefix(Type objectType);

		/// <summary>Adds a tag prefix for the specified type.</summary>
		/// <param name="objectType">The type to add a tag prefix for in the current document.</param>
		/// <returns>The tag prefix string.</returns>
		// Token: 0x0600040C RID: 1036
		public abstract string RegisterTagPrefix(Type objectType);

		/// <summary>Gets the register directives for the current project document.</summary>
		/// <returns>A collection of strings representing the register directives defined in the current document.</returns>
		// Token: 0x0600040D RID: 1037
		public abstract ICollection GetRegisterDirectives();

		/// <summary>Gets the relative URL path for the user control with the specified tag prefix and tag name.</summary>
		/// <param name="tagPrefix">The tag prefix of the user control to retrieve.</param>
		/// <param name="tagName">The tag name of the user control to retrieve.</param>
		/// <returns>A string representing the relative URL path for the specified user control, if found; otherwise, <see langword="null" />.</returns>
		// Token: 0x0600040E RID: 1038
		public abstract string GetUserControlPath(string tagPrefix, string tagName);
	}
}
