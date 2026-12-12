using System;

namespace System.Web.UI.Design
{
	/// <summary>Provides an interface that can look up information about the types used in the current Web Forms project.</summary>
	// Token: 0x0200005D RID: 93
	[Obsolete("The recommended alternative is System.Web.UI.Design.WebFormsReferenceManager. The WebFormsReferenceManager contains additional functionality and allows for more extensibility. To get the WebFormsReferenceManager use the RootDesigner.ReferenceManager property from your ControlDesigner. http://go.microsoft.com/fwlink/?linkid=14202")]
	public interface IWebFormReferenceManager
	{
		/// <summary>Gets the type of the specified object.</summary>
		/// <param name="tagPrefix">The tag prefix for the type.</param>
		/// <param name="typeName">The name of the type.</param>
		/// <returns>The <see cref="T:System.Type" /> of the object, if it could be resolved.</returns>
		// Token: 0x060002DC RID: 732
		Type GetObjectType(string tagPrefix, string typeName);

		/// <summary>Gets the tag prefix for the specified type of object.</summary>
		/// <param name="objectType">The type of the object.</param>
		/// <returns>The tag prefix for the specified object type, if it could be located.</returns>
		// Token: 0x060002DD RID: 733
		string GetTagPrefix(Type objectType);

		/// <summary>Gets the register directives for the current project.</summary>
		/// <returns>The register directives for the current project.</returns>
		// Token: 0x060002DE RID: 734
		string GetRegisterDirectives();
	}
}
