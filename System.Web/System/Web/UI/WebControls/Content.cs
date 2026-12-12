using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Holds text, markup, and server controls to render to a <see cref="T:System.Web.UI.WebControls.ContentPlaceHolder" /> control in a master page.</summary>
	// Token: 0x020003A0 RID: 928
	[ControlBuilder(typeof(ContentBuilderInternal))]
	[Designer("System.Web.UI.Design.WebControls.ContentDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ToolboxItem(false)]
	public class Content : Control, INonBindingContainer, INamingContainer
	{
		/// <summary>Gets or sets the ID of the <see cref="T:System.Web.UI.WebControls.ContentPlaceHolder" /> control that is associated with the current content.</summary>
		/// <returns>A string containing the ID of the <see cref="T:System.Web.UI.WebControls.ContentPlaceHolder" /> associated with the current content. The default is an empty string ("").</returns>
		/// <exception cref="T:System.NotSupportedException">An attempt was made to set the property at run time.</exception>
		// Token: 0x17000C93 RID: 3219
		// (get) Token: 0x06002C51 RID: 11345 RVA: 0x00090849 File Offset: 0x0008EA49
		// (set) Token: 0x06002C52 RID: 11346 RVA: 0x0009085F File Offset: 0x0008EA5F
		[DefaultValue("")]
		[IDReferenceProperty(typeof(ContentPlaceHolder))]
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("Content_ContentPlaceHolderID")]
		public string ContentPlaceHolderID
		{
			get
			{
				if (this._contentPlaceHolderID == null)
				{
					return string.Empty;
				}
				return this._contentPlaceHolderID;
			}
			set
			{
				if (!base.DesignMode)
				{
					throw new NotSupportedException(SR.GetString("Property_Set_Not_Supported", new object[]
					{
						"ContentPlaceHolderID",
						base.GetType().ToString()
					}));
				}
				this._contentPlaceHolderID = value;
			}
		}

		/// <summary>Occurs when the control binds to a data source.</summary>
		// Token: 0x1400005B RID: 91
		// (add) Token: 0x06002C53 RID: 11347 RVA: 0x0009089C File Offset: 0x0008EA9C
		// (remove) Token: 0x06002C54 RID: 11348 RVA: 0x000908A5 File Offset: 0x0008EAA5
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new event EventHandler DataBinding
		{
			add
			{
				base.DataBinding += value;
			}
			remove
			{
				base.DataBinding -= value;
			}
		}

		/// <summary>Occurs when the control is released from memory.</summary>
		// Token: 0x1400005C RID: 92
		// (add) Token: 0x06002C55 RID: 11349 RVA: 0x000908AE File Offset: 0x0008EAAE
		// (remove) Token: 0x06002C56 RID: 11350 RVA: 0x000908B7 File Offset: 0x0008EAB7
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new event EventHandler Disposed
		{
			add
			{
				base.Disposed += value;
			}
			remove
			{
				base.Disposed -= value;
			}
		}

		/// <summary>Occurs when the control is initialized.</summary>
		// Token: 0x1400005D RID: 93
		// (add) Token: 0x06002C57 RID: 11351 RVA: 0x000908C0 File Offset: 0x0008EAC0
		// (remove) Token: 0x06002C58 RID: 11352 RVA: 0x000908C9 File Offset: 0x0008EAC9
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new event EventHandler Init
		{
			add
			{
				base.Init += value;
			}
			remove
			{
				base.Init -= value;
			}
		}

		/// <summary>Occurs when the server control is loaded into the <see cref="T:System.Web.UI.Page" /> control. </summary>
		// Token: 0x1400005E RID: 94
		// (add) Token: 0x06002C59 RID: 11353 RVA: 0x000908D2 File Offset: 0x0008EAD2
		// (remove) Token: 0x06002C5A RID: 11354 RVA: 0x000908DB File Offset: 0x0008EADB
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new event EventHandler Load
		{
			add
			{
				base.Load += value;
			}
			remove
			{
				base.Load -= value;
			}
		}

		/// <summary>Occurs when the server control is about to render to its containing <see cref="T:System.Web.UI.Page" /> control.</summary>
		// Token: 0x1400005F RID: 95
		// (add) Token: 0x06002C5B RID: 11355 RVA: 0x000908E4 File Offset: 0x0008EAE4
		// (remove) Token: 0x06002C5C RID: 11356 RVA: 0x000908ED File Offset: 0x0008EAED
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new event EventHandler PreRender
		{
			add
			{
				base.PreRender += value;
			}
			remove
			{
				base.PreRender -= value;
			}
		}

		/// <summary>Occurs when the server control is unloaded from memory.</summary>
		// Token: 0x14000060 RID: 96
		// (add) Token: 0x06002C5D RID: 11357 RVA: 0x000908F6 File Offset: 0x0008EAF6
		// (remove) Token: 0x06002C5E RID: 11358 RVA: 0x000908FF File Offset: 0x0008EAFF
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new event EventHandler Unload
		{
			add
			{
				base.Unload += value;
			}
			remove
			{
				base.Unload -= value;
			}
		}

		// Token: 0x04001F2F RID: 7983
		private string _contentPlaceHolderID;
	}
}
