using System;
using System.ComponentModel.Design;
using System.Security.Permissions;
using System.Web.UI.WebControls;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides design-time support in a visual designer for the <see cref="T:System.Web.UI.WebControls.HyperLink" /> Web server control.</summary>
	// Token: 0x020000D3 RID: 211
	[SupportsPreviewControl(true)]
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class HyperLinkDesigner : TextControlDesigner
	{
		/// <summary>Gets the markup that is used to render the associated control at design time.</summary>
		/// <returns>A string containing the markup used to render the associated hyperlink control at design time.</returns>
		// Token: 0x06000732 RID: 1842 RVA: 0x000279A4 File Offset: 0x00025BA4
		public override string GetDesignTimeHtml()
		{
			HyperLink hyperLink = (HyperLink)base.Component;
			string text = hyperLink.Text;
			string imageUrl = hyperLink.ImageUrl;
			string navigateUrl = hyperLink.NavigateUrl;
			bool flag = text.Trim().Length == 0 && imageUrl.Trim().Length == 0;
			bool flag2 = navigateUrl.Trim().Length == 0;
			bool flag3 = hyperLink.HasControls();
			Control[] array = null;
			if (flag)
			{
				if (flag3)
				{
					array = new Control[hyperLink.Controls.Count];
					hyperLink.Controls.CopyTo(array, 0);
				}
				hyperLink.Text = "[" + hyperLink.ID + "]";
			}
			if (flag2)
			{
				hyperLink.NavigateUrl = "url";
			}
			string designTimeHtml;
			try
			{
				designTimeHtml = base.GetDesignTimeHtml();
			}
			finally
			{
				if (flag)
				{
					hyperLink.Text = text;
					if (flag3)
					{
						foreach (Control control in array)
						{
							hyperLink.Controls.Add(control);
						}
					}
				}
				if (flag2)
				{
					hyperLink.NavigateUrl = navigateUrl;
				}
			}
			return designTimeHtml;
		}

		/// <summary>Called when there is a change to the associated control.</summary>
		/// <param name="sender">The object that is the source of the event.</param>
		/// <param name="ce">A <see cref="T:System.ComponentModel.Design.ComponentChangedEventArgs" /> object that contains the event data.</param>
		// Token: 0x06000733 RID: 1843 RVA: 0x00027AC4 File Offset: 0x00025CC4
		public override void OnComponentChanged(object sender, ComponentChangedEventArgs ce)
		{
			base.OnComponentChanged(sender, new ComponentChangedEventArgs(ce.Component, null, null, null));
		}
	}
}
