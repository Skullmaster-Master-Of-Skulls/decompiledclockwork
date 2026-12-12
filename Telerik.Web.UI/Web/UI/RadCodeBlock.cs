using System;
using System.ComponentModel;
using System.Drawing;
using System.Web.UI;
using Telerik.Licensing;

namespace Telerik.Web.UI
{
	/// <summary>
	/// <see cref="T:Telerik.Web.UI.RadCodeBlock" /> should be used when you have server code blocks 
	/// placed within the markup (most often some JavaScript functions
	/// accessing server controls). <see cref="T:Telerik.Web.UI.RadCodeBlock" /> prevents the server error:
	/// </summary>
	// Token: 0x0200136D RID: 4973
	[ToolboxBitmap(typeof(RadCodeBlock), "Telerik.Web.UI.Ajax.png")]
	[TelerikToolboxCategory("Miscellaneous")]
	[LicenseProvider(typeof(TelerikLicenseProvider))]
	public class RadCodeBlock : Control
	{
	}
}
