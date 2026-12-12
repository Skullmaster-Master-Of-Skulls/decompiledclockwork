using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000577 RID: 1399
	internal abstract class WebPartActionVerb : WebPartVerb
	{
		// Token: 0x170014FB RID: 5371
		// (get) Token: 0x06004728 RID: 18216 RVA: 0x00007722 File Offset: 0x00005922
		// (set) Token: 0x06004729 RID: 18217 RVA: 0x000EA409 File Offset: 0x000E8609
		[Bindable(false)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Checked
		{
			get
			{
				return false;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("WebPartActionVerb_CantSetChecked"));
			}
		}
	}
}
