using System;

namespace Telerik.Web.UI.AsyncUpload
{
	/// <summary>
	/// An interface that provides API for a file filter object that could be passed
	/// to Silverlight/Flash file dialog.
	/// </summary>
	// Token: 0x0200006D RID: 109
	public interface IFilterFormatter
	{
		// Token: 0x06000475 RID: 1141
		string[] Format(FileFilterCollection filters);

		// Token: 0x06000476 RID: 1142
		string Serialize(FileFilterCollection filters, bool format);
	}
}
