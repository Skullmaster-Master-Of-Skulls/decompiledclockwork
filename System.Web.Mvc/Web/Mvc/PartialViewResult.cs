using System;
using System.Globalization;
using System.Text;
using System.Web.Mvc.Properties;

namespace System.Web.Mvc
{
	/// <summary>Represents a base class that is used to send a partial view to the response.</summary>
	// Token: 0x020001CC RID: 460
	public class PartialViewResult : ViewResultBase
	{
		/// <summary>Returns the <see cref="T:System.Web.Mvc.ViewEngineResult" /> object that is used to render the view.</summary>
		/// <returns>The view engine result.</returns>
		/// <param name="context">The controller context.</param>
		/// <exception cref="T:System.InvalidOperationException">An error occurred while the method was attempting to find the view.</exception>
		// Token: 0x06000D9A RID: 3482 RVA: 0x00023CC4 File Offset: 0x00021EC4
		protected override ViewEngineResult FindView(ControllerContext context)
		{
			ViewEngineResult viewEngineResult = base.ViewEngineCollection.FindPartialView(context, base.ViewName);
			if (viewEngineResult.View != null)
			{
				return viewEngineResult;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text in viewEngineResult.SearchedLocations)
			{
				stringBuilder.AppendLine();
				stringBuilder.Append(text);
			}
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, MvcResources.Common_PartialViewNotFound, new object[] { base.ViewName, stringBuilder }));
		}
	}
}
