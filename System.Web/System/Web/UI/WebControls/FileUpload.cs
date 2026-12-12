using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Web.UI.HtmlControls;

namespace System.Web.UI.WebControls
{
	/// <summary>Displays a text box control and a browse button that enable users to select a file to upload to the server.</summary>
	// Token: 0x020003F4 RID: 1012
	[ControlValueProperty("FileBytes")]
	[ValidationProperty("FileName")]
	[Designer("System.Web.UI.Design.WebControls.PreviewControlDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public class FileUpload : WebControl
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.FileUpload" /> class.</summary>
		// Token: 0x060030CF RID: 12495 RVA: 0x000879A4 File Offset: 0x00085BA4
		public FileUpload()
			: base(HtmlTextWriterTag.Input)
		{
		}

		/// <summary>Gets or sets a value that specifies whether multiple files can be selected for upload.</summary>
		/// <returns>
		///     <see langword="true" /> if multiple files can be selected; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000E0F RID: 3599
		// (get) Token: 0x060030D0 RID: 12496 RVA: 0x0009EB70 File Offset: 0x0009CD70
		// (set) Token: 0x060030D1 RID: 12497 RVA: 0x0009EB99 File Offset: 0x0009CD99
		[Browsable(true)]
		[DefaultValue(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("FileUpload_AllowMultiple")]
		public virtual bool AllowMultiple
		{
			get
			{
				object obj = this.ViewState["AllowMultiple"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["AllowMultiple"] = value;
			}
		}

		/// <summary>Gets an array of the bytes in a file that is specified by using a <see cref="T:System.Web.UI.WebControls.FileUpload" /> control.</summary>
		/// <returns>A <see cref="T:System.Byte" /> array that contains the contents of the specified file.</returns>
		/// <exception cref="T:System.Web.HttpException">The entire file was not read.</exception>
		// Token: 0x17000E10 RID: 3600
		// (get) Token: 0x060030D2 RID: 12498 RVA: 0x0009EBB4 File Offset: 0x0009CDB4
		[Bindable(true)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public byte[] FileBytes
		{
			get
			{
				Stream fileContent = this.FileContent;
				if (fileContent == null || fileContent == Stream.Null)
				{
					return new byte[0];
				}
				long length = fileContent.Length;
				BinaryReader binaryReader = new BinaryReader(fileContent);
				byte[] array = null;
				if (length > 2147483647L)
				{
					throw new HttpException(SR.GetString("FileUpload_StreamTooLong"));
				}
				if (!fileContent.CanSeek)
				{
					throw new HttpException(SR.GetString("FileUpload_StreamNotSeekable"));
				}
				int num = (int)fileContent.Position;
				int num2 = (int)length;
				try
				{
					fileContent.Seek(0L, SeekOrigin.Begin);
					array = binaryReader.ReadBytes(num2);
				}
				finally
				{
					fileContent.Seek((long)num, SeekOrigin.Begin);
				}
				if (array.Length != num2)
				{
					throw new HttpException(SR.GetString("FileUpload_StreamLengthNotReached"));
				}
				return array;
			}
		}

		/// <summary>Gets a <see cref="T:System.IO.Stream" /> object that points to a file to upload using the <see cref="T:System.Web.UI.WebControls.FileUpload" /> control.</summary>
		/// <returns>A <see cref="T:System.IO.Stream" /> that points to a file to upload using the <see cref="T:System.Web.UI.WebControls.FileUpload" />.</returns>
		// Token: 0x17000E11 RID: 3601
		// (get) Token: 0x060030D3 RID: 12499 RVA: 0x0009EC78 File Offset: 0x0009CE78
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Stream FileContent
		{
			get
			{
				HttpPostedFile postedFile = this.PostedFile;
				if (postedFile != null)
				{
					return this.PostedFile.InputStream;
				}
				return Stream.Null;
			}
		}

		/// <summary>Gets the name of a file on a client to upload using the <see cref="T:System.Web.UI.WebControls.FileUpload" /> control.</summary>
		/// <returns>A string that specifies the name of a file on a client to upload using the <see cref="T:System.Web.UI.WebControls.FileUpload" />.</returns>
		// Token: 0x17000E12 RID: 3602
		// (get) Token: 0x060030D4 RID: 12500 RVA: 0x0009ECA0 File Offset: 0x0009CEA0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string FileName
		{
			get
			{
				HttpPostedFile postedFile = this.PostedFile;
				string text = string.Empty;
				if (postedFile != null)
				{
					string fileName = postedFile.FileName;
					try
					{
						text = Path.GetFileName(fileName);
					}
					catch
					{
						text = fileName;
					}
				}
				return text;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.FileUpload" /> control contains a file.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.FileUpload" /> contains a file; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000E13 RID: 3603
		// (get) Token: 0x060030D5 RID: 12501 RVA: 0x0009ECE4 File Offset: 0x0009CEE4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool HasFile
		{
			get
			{
				HttpPostedFile postedFile = this.PostedFile;
				return postedFile != null && postedFile.ContentLength > 0;
			}
		}

		/// <summary>Gets a value that indicates whether any files have been uploaded.</summary>
		/// <returns>
		///     <see langword="true" /> if any files have been uploaded; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000E14 RID: 3604
		// (get) Token: 0x060030D6 RID: 12502 RVA: 0x0009ED06 File Offset: 0x0009CF06
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool HasFiles
		{
			get
			{
				return this.PostedFiles.Any<HttpPostedFile>((HttpPostedFile f) => f.ContentLength > 0);
			}
		}

		/// <summary>Gets the underlying <see cref="T:System.Web.HttpPostedFile" /> object for a file that is uploaded by using the <see cref="T:System.Web.UI.WebControls.FileUpload" /> control.</summary>
		/// <returns>An <see cref="T:System.Web.HttpPostedFile" /> for a file uploaded by using the <see cref="T:System.Web.UI.WebControls.FileUpload" />.</returns>
		// Token: 0x17000E15 RID: 3605
		// (get) Token: 0x060030D7 RID: 12503 RVA: 0x0009ED32 File Offset: 0x0009CF32
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public HttpPostedFile PostedFile
		{
			get
			{
				if (this.Page != null && this.Page.IsPostBack)
				{
					return this.Context.Request.Files[this.UniqueID];
				}
				return null;
			}
		}

		/// <summary>Gets the collection of uploaded files.</summary>
		/// <returns>The collection of uploaded files.</returns>
		// Token: 0x17000E16 RID: 3606
		// (get) Token: 0x060030D8 RID: 12504 RVA: 0x0009ED68 File Offset: 0x0009CF68
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IList<HttpPostedFile> PostedFiles
		{
			get
			{
				if (this._postedFiles == null)
				{
					IList<HttpPostedFile> list = FileUpload._emptyFileCollection;
					if (this.Page != null && this.Page.IsPostBack)
					{
						list = this.Context.Request.Files.GetMultiple(this.UniqueID);
					}
					this._postedFiles = list;
				}
				return this._postedFiles;
			}
		}

		/// <summary>Adds the HTML attributes and styles of a <see cref="T:System.Web.UI.WebControls.FileUpload" /> control to render to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client.</param>
		// Token: 0x060030D9 RID: 12505 RVA: 0x0009EDC4 File Offset: 0x0009CFC4
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Type, "file");
			if (this.AllowMultiple)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Multiple, "multiple");
			}
			string uniqueID = this.UniqueID;
			if (uniqueID != null)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Name, uniqueID);
			}
			base.AddAttributesToRender(writer);
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.PreRender" /> event for the <see cref="T:System.Web.UI.WebControls.FileUpload" /> control.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains the event data.</param>
		// Token: 0x060030DA RID: 12506 RVA: 0x0009EE10 File Offset: 0x0009D010
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			HtmlForm form = this.Page.Form;
			if (form != null && form.Enctype.Length == 0)
			{
				form.Enctype = "multipart/form-data";
			}
		}

		/// <summary>Sends the <see cref="T:System.Web.UI.WebControls.FileUpload" /> control content to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object, which writes the content to render on the client.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> object that receives the <see cref="T:System.Web.UI.WebControls.FileUpload" /> control content. </param>
		// Token: 0x060030DB RID: 12507 RVA: 0x0009EE4B File Offset: 0x0009D04B
		protected internal override void Render(HtmlTextWriter writer)
		{
			if (this.Page != null)
			{
				this.Page.VerifyRenderingInServerForm(this);
			}
			base.Render(writer);
		}

		/// <summary>Saves the contents of an uploaded file to a specified path on the Web server.</summary>
		/// <param name="filename">A string that specifies the full path of the location of the server on which to save the uploaded file. </param>
		/// <exception cref="T:System.Web.HttpException">
		///         <paramref name="filename" /> is not a full path.</exception>
		// Token: 0x060030DC RID: 12508 RVA: 0x0009EE68 File Offset: 0x0009D068
		public void SaveAs(string filename)
		{
			HttpPostedFile postedFile = this.PostedFile;
			if (postedFile != null)
			{
				postedFile.SaveAs(filename);
			}
		}

		// Token: 0x04002093 RID: 8339
		private static readonly IList<HttpPostedFile> _emptyFileCollection = new HttpPostedFile[0];

		// Token: 0x04002094 RID: 8340
		private IList<HttpPostedFile> _postedFiles;
	}
}
