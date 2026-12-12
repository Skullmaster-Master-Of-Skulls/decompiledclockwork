using System;

namespace Telerik.Web.UI.ImageEditor
{
	/// <summary>
	/// Specifies the locations where a <see cref="T:Telerik.Web.UI.RadImageEditor" /> instance can store its intermediary <see cref="T:Telerik.Web.UI.ImageEditor.EditableImage" /> objects, resulting from server operations.
	/// </summary>
	// Token: 0x02000BA6 RID: 2982
	public enum ImageStorage
	{
		/// <summary>
		/// The <see cref="T:Telerik.Web.UI.ImageEditor.EditableImage" /> objects are stored in the <see cref="T:System.Web.Caching.Cache" /> of the current application.
		/// </summary>
		// Token: 0x04001E5C RID: 7772
		Cache,
		/// <summary>
		/// The <see cref="T:Telerik.Web.UI.ImageEditor.EditableImage" /> objects are stored in the <see cref="T:System.Web.SessionState.HttpSessionState" /> of the current HTTP Request.
		/// </summary>
		// Token: 0x04001E5D RID: 7773
		Session,
		/// <summary>
		/// The <see cref="T:Telerik.Web.UI.ImageEditor.EditableImage" /> objects are stored in the WebSerer's file system.
		/// </summary>
		// Token: 0x04001E5E RID: 7774
		FileSystem
	}
}
