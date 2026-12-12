using System;
using System.Drawing;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003B8 RID: 952
	[SupportsEventValidation]
	internal class DataControlPagerLinkButton : DataControlLinkButton
	{
		// Token: 0x06002DF6 RID: 11766 RVA: 0x00095EFD File Offset: 0x000940FD
		internal DataControlPagerLinkButton(IPostBackContainer container)
			: base(container)
		{
		}

		// Token: 0x17000D19 RID: 3353
		// (get) Token: 0x06002DF7 RID: 11767 RVA: 0x00007722 File Offset: 0x00005922
		// (set) Token: 0x06002DF8 RID: 11768 RVA: 0x00095F06 File Offset: 0x00094106
		public override bool CausesValidation
		{
			get
			{
				return false;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("CannotSetValidationOnPagerButtons"));
			}
		}

		// Token: 0x06002DF9 RID: 11769 RVA: 0x00095F18 File Offset: 0x00094118
		protected override void SetForeColor()
		{
			if (!base.ControlStyle.IsSet(4))
			{
				Control control = this;
				for (int i = 0; i < 6; i++)
				{
					control = control.Parent;
					Color foreColor = ((WebControl)control).ForeColor;
					if (foreColor != Color.Empty)
					{
						this.ForeColor = foreColor;
						return;
					}
				}
			}
		}
	}
}
