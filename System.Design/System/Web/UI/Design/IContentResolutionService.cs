using System;
using System.Collections;

namespace System.Web.UI.Design
{
	/// <summary>Provides an interface for access to a master page from a content page at design time, if provided by a design host, such as Visual Studio 2005.</summary>
	// Token: 0x02000047 RID: 71
	public interface IContentResolutionService
	{
		/// <summary>Retrieves the current state of the identified content place holder.</summary>
		/// <param name="identifier">The identifier for a content place holder.</param>
		/// <returns>The current state of the identified content placeholder.</returns>
		// Token: 0x0600026B RID: 619
		ContentDesignerState GetContentDesignerState(string identifier);

		/// <summary>Sets the current state of the identified content place holder.</summary>
		/// <param name="identifier">The identifier for a content place holder.</param>
		/// <param name="state">A <see cref="T:System.Web.UI.Design.ContentDesignerState" />.</param>
		// Token: 0x0600026C RID: 620
		void SetContentDesignerState(string identifier, ContentDesignerState state);

		/// <summary>Gets the <see cref="T:System.Web.UI.Design.ContentDefinition" /> objects for the content placeholders that are identified in the master page.</summary>
		/// <returns>An <see cref="T:System.Collections.IDictionary" /> containing identifiers and <see cref="T:System.Web.UI.Design.ContentDefinition" /> objects.</returns>
		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600026D RID: 621
		IDictionary ContentDefinitions { get; }
	}
}
