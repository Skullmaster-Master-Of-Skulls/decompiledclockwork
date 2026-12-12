using System;
using System.Web.Script.Serialization;

namespace Telerik.Web.UI.HtmlChart.JavaScriptConverters
{
	/// <summary>
	/// Defines a class that supports serialization to JavaScirpt through JavaScriptConverter-s. This is a form of dependency injection pattern.
	/// </summary>
	// Token: 0x0200004D RID: 77
	internal interface IJsConvertable
	{
		/// <summary>
		/// Registers the required JavaScriptConverter classes.
		/// </summary>
		/// <param name="serializer">The serializer that will use the converters.</param>
		// Token: 0x06000266 RID: 614
		void RegisterJSConverters(JavaScriptSerializer serializer);
	}
}
