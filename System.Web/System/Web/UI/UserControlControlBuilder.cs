using System;

namespace System.Web.UI
{
	/// <summary>Supports the ASP.NET page parser in building an instance of a user control.</summary>
	// Token: 0x0200031D RID: 797
	public class UserControlControlBuilder : ControlBuilder
	{
		/// <summary>Builds an instance of the control identified by the <see cref="P:System.Web.UI.ControlBuilder.ControlType" /> property. </summary>
		/// <returns>An instance of a user control identified by <see cref="P:System.Web.UI.ControlBuilder.ControlType" />.</returns>
		// Token: 0x06002510 RID: 9488 RVA: 0x0007A4A0 File Offset: 0x000786A0
		public override object BuildObject()
		{
			object obj = base.BuildObject();
			if (base.InDesigner)
			{
				IUserControlDesignerAccessor userControlDesignerAccessor = (IUserControlDesignerAccessor)obj;
				userControlDesignerAccessor.TagName = base.TagName;
				if (this._innerText != null)
				{
					userControlDesignerAccessor.InnerText = this._innerText;
				}
			}
			return obj;
		}

		/// <summary>Determines whether the control builder needs to get the control's inner text. </summary>
		/// <returns>
		///     <see langword="true" /> if the control builder requires the control's inner text; otherwise, <see langword="false" />. </returns>
		// Token: 0x06002511 RID: 9489 RVA: 0x000757FE File Offset: 0x000739FE
		public override bool NeedsTagInnerText()
		{
			return base.InDesigner;
		}

		/// <summary>Provides the <see cref="T:System.Web.UI.UserControlControlBuilder" /> object with the inner text of the control tag.</summary>
		/// <param name="text">The text to be provided.</param>
		// Token: 0x06002512 RID: 9490 RVA: 0x0007A4E4 File Offset: 0x000786E4
		public override void SetTagInnerText(string text)
		{
			this._innerText = text;
		}

		// Token: 0x04001D6A RID: 7530
		private string _innerText;
	}
}
