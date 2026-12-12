using System;
using System.ComponentModel;
using System.Linq;
using System.Web.ModelBinding;

namespace System.Web.UI.WebControls
{
	/// <summary>Displays the first model error for a given key from the page's model state.</summary>
	// Token: 0x0200036A RID: 874
	[ToolboxData("<{0}:ModelErrorMessage runat=\"server\" Key=\"ModelStateKey\"></{0}:ModelErrorMessage>")]
	[DefaultProperty("Key")]
	[ParseChildren(true)]
	[PersistChildren(false)]
	public class ModelErrorMessage : Label
	{
		/// <summary>Gets or sets the key for which the first error from the page's model state is to be displayed.</summary>
		/// <returns>The key.</returns>
		// Token: 0x17000B30 RID: 2864
		// (get) Token: 0x0600285B RID: 10331 RVA: 0x00082734 File Offset: 0x00080934
		// (set) Token: 0x0600285C RID: 10332 RVA: 0x00082761 File Offset: 0x00080961
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("ModelErrorMessage_ModelStateKey")]
		[DefaultValue("")]
		public string ModelStateKey
		{
			get
			{
				object obj = this.ViewState["ModelStateKey"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["ModelStateKey"] = value;
			}
		}

		/// <summary>Gets or sets the ID of the control that is associated with the error message.</summary>
		/// <returns>The ID of the control.</returns>
		// Token: 0x17000B31 RID: 2865
		// (get) Token: 0x0600285D RID: 10333 RVA: 0x00082774 File Offset: 0x00080974
		// (set) Token: 0x0600285E RID: 10334 RVA: 0x0008277C File Offset: 0x0008097C
		[DefaultValue("")]
		[IDReferenceProperty]
		[WebCategory("Behavior")]
		[WebSysDescription("ModelErrorMessage_AssociatedControlID")]
		[Themeable(false)]
		public override string AssociatedControlID
		{
			get
			{
				return base.AssociatedControlID;
			}
			set
			{
				base.AssociatedControlID = value;
			}
		}

		/// <summary>Gets or sets a value that specifies whether the focus should be set on the associated control when an error is displayed.</summary>
		/// <returns>
		///     <see langword="true" /> if the focus should be set; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000B32 RID: 2866
		// (get) Token: 0x0600285F RID: 10335 RVA: 0x00082788 File Offset: 0x00080988
		// (set) Token: 0x06002860 RID: 10336 RVA: 0x000827B1 File Offset: 0x000809B1
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue(false)]
		[WebSysDescription("ModelErrorMessage_SetFocusOnError")]
		public bool SetFocusOnError
		{
			get
			{
				object obj = this.ViewState["SetFocusOnError"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["SetFocusOnError"] = value;
			}
		}

		/// <summary>Gets or sets the text of the error message.</summary>
		/// <returns>The error message text.</returns>
		// Token: 0x17000B33 RID: 2867
		// (get) Token: 0x06002861 RID: 10337 RVA: 0x000827C9 File Offset: 0x000809C9
		// (set) Token: 0x06002862 RID: 10338 RVA: 0x000827D1 File Offset: 0x000809D1
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[PersistenceMode(PersistenceMode.Attribute)]
		public override string Text { get; set; }

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.PreRender" /> event of the base class and specifies additional processing.</summary>
		/// <param name="e">The event arguments.</param>
		// Token: 0x06002863 RID: 10339 RVA: 0x000827DC File Offset: 0x000809DC
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			ModelState modelState;
			if (this.Page != null && this.Page.ModelState.TryGetValue(this.ModelStateKey, out modelState))
			{
				ModelError modelError2 = modelState.Errors.FirstOrDefault<ModelError>((ModelError modelError) => !string.IsNullOrEmpty(modelError.ErrorMessage));
				if (modelError2 != null)
				{
					this.Text = HttpUtility.HtmlEncode(modelError2.ErrorMessage);
					if (this.SetFocusOnError)
					{
						string text = this.AssociatedControlID;
						if (!string.IsNullOrEmpty(text))
						{
							Control control = this.FindControl(text);
							if (control != null)
							{
								text = control.ClientID;
							}
							this.Page.SetValidatorInvalidControlFocus(text);
						}
					}
				}
			}
		}
	}
}
