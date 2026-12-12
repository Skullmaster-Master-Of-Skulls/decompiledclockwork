using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Specifies that the <see cref="T:Telerik.Web.UI.RadContextMenu">RadContextMenu</see> will be displayed
	///     when a right-click on the entire page occurs.
	/// </summary>
	// Token: 0x02001B37 RID: 6967
	public class ContextMenuDocumentTarget : ContextMenuTarget
	{
		// Token: 0x1700522A RID: 21034
		// (get) Token: 0x06010DAA RID: 69034 RVA: 0x003BD749 File Offset: 0x003BB949
		internal override ContextMenuTargetType Type
		{
			get
			{
				return ContextMenuTargetType.Document;
			}
		}
	}
}
