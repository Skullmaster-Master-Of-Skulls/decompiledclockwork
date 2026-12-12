using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.HtmlControls
{
	/// <summary>Allows programmatic access to the HTML <see langword="&lt;input type= file&gt;" /> element on the server.</summary>
	// Token: 0x0200034E RID: 846
	[ValidationProperty("Value")]
	public class HtmlInputFile : HtmlInputControl, IPostBackDataHandler
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlInputFile" /> class.</summary>
		// Token: 0x060026E6 RID: 9958 RVA: 0x0007F133 File Offset: 0x0007D333
		public HtmlInputFile()
			: base("file")
		{
		}

		/// <summary>Gets or sets a comma-separated list of MIME encodings used to constrain the file types the user can select.</summary>
		/// <returns>The comma-separated list of MIME encodings.</returns>
		// Token: 0x17000AC1 RID: 2753
		// (get) Token: 0x060026E7 RID: 9959 RVA: 0x0007F140 File Offset: 0x0007D340
		// (set) Token: 0x060026E8 RID: 9960 RVA: 0x0007F168 File Offset: 0x0007D368
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Accept
		{
			get
			{
				string text = base.Attributes["accept"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["accept"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		/// <summary>Gets or sets the maximum length of the file path for the file to upload from the client computer.</summary>
		/// <returns>The maximum length of the file path. The default value is -1, which indicates that the property has not been set.</returns>
		// Token: 0x17000AC2 RID: 2754
		// (get) Token: 0x060026E9 RID: 9961 RVA: 0x0007F180 File Offset: 0x0007D380
		// (set) Token: 0x060026EA RID: 9962 RVA: 0x0007F1AE File Offset: 0x0007D3AE
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int MaxLength
		{
			get
			{
				string text = base.Attributes["maxlength"];
				if (text == null)
				{
					return -1;
				}
				return int.Parse(text, CultureInfo.InvariantCulture);
			}
			set
			{
				base.Attributes["maxlength"] = HtmlControl.MapIntegerAttributeToString(value);
			}
		}

		/// <summary>Gets access to the uploaded file specified by a client.</summary>
		/// <returns>A <see cref="T:System.Web.HttpPostedFile" /> that accesses the file to be uploaded.</returns>
		// Token: 0x17000AC3 RID: 2755
		// (get) Token: 0x060026EB RID: 9963 RVA: 0x0007F1C6 File Offset: 0x0007D3C6
		[WebCategory("Default")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public HttpPostedFile PostedFile
		{
			get
			{
				return this.Context.Request.Files[this.RenderedNameAttribute];
			}
		}

		/// <summary>Gets or sets the width of the text box in which the file path is entered.</summary>
		/// <returns>The width of the file-path text box. The default value is -1, which indicates that the property has not been set.</returns>
		// Token: 0x17000AC4 RID: 2756
		// (get) Token: 0x060026EC RID: 9964 RVA: 0x0007F1E4 File Offset: 0x0007D3E4
		// (set) Token: 0x060026ED RID: 9965 RVA: 0x0007F212 File Offset: 0x0007D412
		[WebCategory("Appearance")]
		[DefaultValue(-1)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int Size
		{
			get
			{
				string text = base.Attributes["size"];
				if (text == null)
				{
					return -1;
				}
				return int.Parse(text, CultureInfo.InvariantCulture);
			}
			set
			{
				base.Attributes["size"] = HtmlControl.MapIntegerAttributeToString(value);
			}
		}

		/// <summary>Gets the full path of the file on the client's computer.</summary>
		/// <returns>The full path of the client's file.</returns>
		/// <exception cref="T:System.NotSupportedException">An attempt was made to assign a value to this property. </exception>
		// Token: 0x17000AC5 RID: 2757
		// (get) Token: 0x060026EE RID: 9966 RVA: 0x0007F22C File Offset: 0x0007D42C
		// (set) Token: 0x060026EF RID: 9967 RVA: 0x0007F24F File Offset: 0x0007D44F
		[Browsable(false)]
		public override string Value
		{
			get
			{
				HttpPostedFile postedFile = this.PostedFile;
				if (postedFile != null)
				{
					return postedFile.FileName;
				}
				return string.Empty;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("Value_Set_Not_Supported", new object[] { base.GetType().Name }));
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.IPostBackDataHandler.LoadPostData(System.String,System.Collections.Specialized.NameValueCollection)" />. </summary>
		/// <param name="postDataKey">The key identifier for the control.</param>
		/// <param name="postCollection">The collection of all incoming name values.</param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.HtmlControls.HtmlInputFile" /> control's state has changed as a result of the postback; otherwise, <see langword="false" />.</returns>
		// Token: 0x060026F0 RID: 9968 RVA: 0x0007F274 File Offset: 0x0007D474
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		/// <summary>Processes the postback data for the <see cref="T:System.Web.UI.HtmlControls.HtmlInputFile" /> control.</summary>
		/// <param name="postDataKey">The key identifier for the control.</param>
		/// <param name="postCollection">The collection of all incoming name values.</param>
		/// <returns>This method always returns <see langword="false" />.</returns>
		// Token: 0x060026F1 RID: 9969 RVA: 0x00007722 File Offset: 0x00005922
		protected virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return false;
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.IPostBackDataHandler.RaisePostDataChangedEvent" />.</summary>
		// Token: 0x060026F2 RID: 9970 RVA: 0x0007F27E File Offset: 0x0007D47E
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.RaisePostDataChangedEvent();
		}

		/// <summary>Notifies the <see cref="T:System.Web.UI.HtmlControls.HtmlInputFile" /> control that the state of the control has changed.</summary>
		// Token: 0x060026F3 RID: 9971 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void RaisePostDataChangedEvent()
		{
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.PreRender" /> event for the <see cref="T:System.Web.UI.HtmlControls.HtmlInputFile" /> control. </summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains event data. </param>
		// Token: 0x060026F4 RID: 9972 RVA: 0x0007F288 File Offset: 0x0007D488
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			HtmlForm form = this.Page.Form;
			if (form != null && form.Enctype.Length == 0)
			{
				form.Enctype = "multipart/form-data";
			}
		}
	}
}
