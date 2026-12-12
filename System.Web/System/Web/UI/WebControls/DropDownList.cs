using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a control that allows the user to select a single item from a drop-down list. </summary>
	// Token: 0x020003EC RID: 1004
	[SupportsEventValidation]
	[ValidationProperty("SelectedItem")]
	public class DropDownList : ListControl, IPostBackDataHandler
	{
		/// <summary>Gets or sets the border color of the control.</summary>
		/// <returns>A <see cref="T:System.Drawing.Color" /> that represents the border color of the control.</returns>
		// Token: 0x17000DFD RID: 3581
		// (get) Token: 0x0600307D RID: 12413 RVA: 0x0009E49C File Offset: 0x0009C69C
		// (set) Token: 0x0600307E RID: 12414 RVA: 0x0009E4A4 File Offset: 0x0009C6A4
		[Browsable(false)]
		public override Color BorderColor
		{
			get
			{
				return base.BorderColor;
			}
			set
			{
				base.BorderColor = value;
			}
		}

		/// <summary>Gets or sets the border style of the control.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.BorderStyle" /> values.</returns>
		// Token: 0x17000DFE RID: 3582
		// (get) Token: 0x0600307F RID: 12415 RVA: 0x0009E4AD File Offset: 0x0009C6AD
		// (set) Token: 0x06003080 RID: 12416 RVA: 0x0009E4B5 File Offset: 0x0009C6B5
		[Browsable(false)]
		public override BorderStyle BorderStyle
		{
			get
			{
				return base.BorderStyle;
			}
			set
			{
				base.BorderStyle = value;
			}
		}

		/// <summary>Gets or sets the border width for the control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Unit" /> that represents the border width for the control.</returns>
		// Token: 0x17000DFF RID: 3583
		// (get) Token: 0x06003081 RID: 12417 RVA: 0x0009E4BE File Offset: 0x0009C6BE
		// (set) Token: 0x06003082 RID: 12418 RVA: 0x0009E4C6 File Offset: 0x0009C6C6
		[Browsable(false)]
		public override Unit BorderWidth
		{
			get
			{
				return base.BorderWidth;
			}
			set
			{
				base.BorderWidth = value;
			}
		}

		/// <summary>Gets a value that indicates whether the control should set the <see langword="disabled" /> attribute of the rendered HTML element to "disabled" when the control's <see cref="P:System.Web.UI.WebControls.WebControl.IsEnabled" /> property is <see langword="false" />.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="P:System.Web.UI.Control.RenderingCompatibility" /> property indicates an ASP.NET version lower than 4.0; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000E00 RID: 3584
		// (get) Token: 0x06003083 RID: 12419 RVA: 0x000097B7 File Offset: 0x000079B7
		public override bool SupportsDisabledAttribute
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets or sets the index of the selected item in the <see cref="T:System.Web.UI.WebControls.DropDownList" /> control.</summary>
		/// <returns>The index of the selected item in the <see cref="T:System.Web.UI.WebControls.DropDownList" /> control. The default value is 0, which selects the first item in the list.</returns>
		// Token: 0x17000E01 RID: 3585
		// (get) Token: 0x06003084 RID: 12420 RVA: 0x0009E4D0 File Offset: 0x0009C6D0
		// (set) Token: 0x06003085 RID: 12421 RVA: 0x0009E50B File Offset: 0x0009C70B
		[WebCategory("Behavior")]
		[DefaultValue(0)]
		[WebSysDescription("WebControl_SelectedIndex")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override int SelectedIndex
		{
			get
			{
				int num = base.SelectedIndex;
				if (num < 0 && this.Items.Count > 0)
				{
					this.Items[0].Selected = true;
					num = 0;
				}
				return num;
			}
			set
			{
				base.SelectedIndex = value;
			}
		}

		// Token: 0x17000E02 RID: 3586
		// (get) Token: 0x06003086 RID: 12422 RVA: 0x0009E514 File Offset: 0x0009C714
		internal override ArrayList SelectedIndicesInternal
		{
			get
			{
				int selectedIndex = this.SelectedIndex;
				return base.SelectedIndicesInternal;
			}
		}

		/// <summary>Adds HTML attributes and styles that need to be rendered to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream that renders HTML contents to the client.</param>
		// Token: 0x06003087 RID: 12423 RVA: 0x0009E530 File Offset: 0x0009C730
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			string uniqueID = this.UniqueID;
			if (uniqueID != null)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Name, uniqueID);
			}
			base.AddAttributesToRender(writer);
		}

		/// <summary>Creates a collection to store child controls.</summary>
		/// <returns>Always returns an <see cref="T:System.Web.UI.EmptyControlCollection" />.</returns>
		// Token: 0x06003088 RID: 12424 RVA: 0x0006080F File Offset: 0x0005EA0F
		protected override ControlCollection CreateControlCollection()
		{
			return new EmptyControlCollection(this);
		}

		/// <summary>Processes posted data for the <see cref="T:System.Web.UI.WebControls.DropDownList" /> control.</summary>
		/// <param name="postDataKey">The key value used to index an entry in the collection. </param>
		/// <param name="postCollection">A <see cref="T:System.Collections.Specialized.NameValueCollection" /> that contains post information.  </param>
		/// <returns>
		///     <see langword="true" /> if the posted content is different from the last posting; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003089 RID: 12425 RVA: 0x0009E557 File Offset: 0x0009C757
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		/// <summary>Processes postback data for the <see cref="T:System.Web.UI.WebControls.DropDownList" /> control.</summary>
		/// <param name="postDataKey">The index within the posted collection that references the content to load.</param>
		/// <param name="postCollection">The collection of all incoming name values posted to the server.</param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.DropDownList" /> control's state changes as a result of the postback event; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600308A RID: 12426 RVA: 0x0009E564 File Offset: 0x0009C764
		protected virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			string[] values = postCollection.GetValues(postDataKey);
			base.EnsureDataBoundInLoadPostData();
			if (values != null)
			{
				base.ValidateEvent(postDataKey, values[0]);
				int num = this.Items.FindByValueInternal(values[0], false);
				if (this.SelectedIndex != num)
				{
					base.SetPostDataSelection(num);
					return true;
				}
			}
			return false;
		}

		/// <summary>Raises events for the <see cref="T:System.Web.UI.WebControls.DropDownList" /> control on postback.</summary>
		// Token: 0x0600308B RID: 12427 RVA: 0x0009E5AF File Offset: 0x0009C7AF
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.RaisePostDataChangedEvent();
		}

		/// <summary>Raises events for the <see cref="T:System.Web.UI.WebControls.DropDownList" /> control when postback occurs.</summary>
		// Token: 0x0600308C RID: 12428 RVA: 0x0009E5B8 File Offset: 0x0009C7B8
		protected virtual void RaisePostDataChangedEvent()
		{
			if (this.AutoPostBack && !this.Page.IsPostBackEventControlRegistered)
			{
				this.Page.AutoPostBackControl = this;
				if (this.CausesValidation)
				{
					this.Page.Validate(this.ValidationGroup);
				}
			}
			this.OnSelectedIndexChanged(EventArgs.Empty);
		}

		/// <summary>Always throws an <see cref="T:System.Web.HttpException" /> exception because multiple selection is not supported for the <see cref="T:System.Web.UI.WebControls.DropDownList" /> control.</summary>
		/// <exception cref="T:System.Web.HttpException">In all cases.</exception>
		// Token: 0x0600308D RID: 12429 RVA: 0x0009E60A File Offset: 0x0009C80A
		protected internal override void VerifyMultiSelect()
		{
			throw new HttpException(SR.GetString("Cant_Multiselect", new object[] { "DropDownList" }));
		}
	}
}
