using System;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Defines additional management capabilities for the application and extraction of personalization state. </summary>
	// Token: 0x02000540 RID: 1344
	public interface IPersonalizable
	{
		/// <summary>Gets a value that indicates whether the custom data that a control manages has changed. </summary>
		/// <returns>
		///     <see langword="true" /> if the custom data managed with the <see cref="T:System.Web.UI.WebControls.WebParts.IPersonalizable" /> interface has changed; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001432 RID: 5170
		// (get) Token: 0x060044B9 RID: 17593
		bool IsDirty { get; }

		/// <summary>Loads custom data into a control. </summary>
		/// <param name="state">A <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationDictionary" /> that contains custom scoped data that was loaded from the underlying data store.</param>
		// Token: 0x060044BA RID: 17594
		void Load(PersonalizationDictionary state);

		/// <summary>Saves custom properties and internal state information in the control's <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationDictionary" /> object.</summary>
		/// <param name="state">A <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationDictionary" /> that contains custom scoped data that was loaded from the underlying data store.</param>
		// Token: 0x060044BB RID: 17595
		void Save(PersonalizationDictionary state);
	}
}
