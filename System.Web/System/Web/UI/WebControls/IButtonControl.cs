using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Defines properties and events that must be implemented to allow a control to act like a button on a Web page.</summary>
	// Token: 0x02000439 RID: 1081
	public interface IButtonControl
	{
		/// <summary>Gets or sets a value indicating whether clicking the button causes page validation to occur.</summary>
		/// <returns>
		///     <see langword="true" /> if clicking the button causes page validation to occur; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000F30 RID: 3888
		// (get) Token: 0x0600346A RID: 13418
		// (set) Token: 0x0600346B RID: 13419
		bool CausesValidation { get; set; }

		/// <summary>Gets or sets an optional argument that is propagated to the <see cref="E:System.Web.UI.WebControls.IButtonControl.Command" /> event.</summary>
		/// <returns>The argument that is propagated to the <see cref="E:System.Web.UI.WebControls.IButtonControl.Command" /> event.</returns>
		// Token: 0x17000F31 RID: 3889
		// (get) Token: 0x0600346C RID: 13420
		// (set) Token: 0x0600346D RID: 13421
		string CommandArgument { get; set; }

		/// <summary>Gets or sets the command name that is propagated to the <see cref="E:System.Web.UI.WebControls.IButtonControl.Command" /> event.</summary>
		/// <returns>The name of the command that is propagated to the <see cref="E:System.Web.UI.WebControls.IButtonControl.Command" /> event.</returns>
		// Token: 0x17000F32 RID: 3890
		// (get) Token: 0x0600346E RID: 13422
		// (set) Token: 0x0600346F RID: 13423
		string CommandName { get; set; }

		/// <summary>Occurs when the button control is clicked.</summary>
		// Token: 0x140000A6 RID: 166
		// (add) Token: 0x06003470 RID: 13424
		// (remove) Token: 0x06003471 RID: 13425
		event EventHandler Click;

		/// <summary>Occurs when the button control is clicked.</summary>
		// Token: 0x140000A7 RID: 167
		// (add) Token: 0x06003472 RID: 13426
		// (remove) Token: 0x06003473 RID: 13427
		event CommandEventHandler Command;

		/// <summary>Gets or sets the URL of the Web page to post to from the current page when the button control is clicked.</summary>
		/// <returns>The URL of the Web page to post to from the current page when the button control is clicked.</returns>
		// Token: 0x17000F33 RID: 3891
		// (get) Token: 0x06003474 RID: 13428
		// (set) Token: 0x06003475 RID: 13429
		string PostBackUrl { get; set; }

		/// <summary>Gets or sets the text caption displayed for the button.</summary>
		/// <returns>The text caption displayed for the button.</returns>
		// Token: 0x17000F34 RID: 3892
		// (get) Token: 0x06003476 RID: 13430
		// (set) Token: 0x06003477 RID: 13431
		string Text { get; set; }

		/// <summary>Gets or sets the name for the group of controls for which the button control causes validation when it posts back to the server.</summary>
		/// <returns>The name for the group of controls for which the button control causes validation when it posts back to the server.</returns>
		// Token: 0x17000F35 RID: 3893
		// (get) Token: 0x06003478 RID: 13432
		// (set) Token: 0x06003479 RID: 13433
		string ValidationGroup { get; set; }
	}
}
