using System;
using System.Web.UI;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Interface implemented by <see cref="T:Telerik.Web.UI.RadAjaxPage" /> which
	/// forces implementation of AttachOnRender event.
	/// </summary>
	// Token: 0x02000FDF RID: 4063
	public interface IRadAjaxPage
	{
		// Token: 0x06009E15 RID: 40469
		void AttachOnRender(RenderMethod renderMethod);
	}
}
