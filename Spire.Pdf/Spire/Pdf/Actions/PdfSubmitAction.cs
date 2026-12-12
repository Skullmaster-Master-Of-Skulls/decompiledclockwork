using System;
using Spire.Pdf.Fields;

namespace Spire.Pdf.Actions
{
	/// <summary>
	/// Represents Pdf form's submit action.
	/// </summary>
	/// <remarks>This type of action allows a user to go to a resource on the Internet, tipically a hypertext link. </remarks>
	// Token: 0x02000F89 RID: 3977
	public class PdfSubmitAction : PdfFormAction
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="url">The URL.</param>
		// Token: 0x06007570 RID: 30064 RVA: 0x005EF3D0 File Offset: 0x005EE3D0
		public PdfSubmitAction(string url)
		{
			int num = 11;
			this.ᜀ = string.Empty;
			this.ᜂ = HttpMethod.Post;
			this.ᜊ = SubmitDataFormat.Fdf;
			base..ctor();
			if (url == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("ﲈ力\ue18c", num));
			}
			if (url.Length <= 0)
			{
				throw new ArgumentException(PdfNamedAction.b("\udd88\ue38a\ue88c꾎쒐솒\ud994랖滛漢\uf39c뾞쾠첢톤螦쮨캪趬캮\udfb0鎲킴\udab6즸쾺쒼龾닀럂럄껆ꟈ곊\ue3cc", num), PdfNamedAction.b("ﲈ力\ue18c", num));
			}
			this.ᜀ = url;
			base.Dictionary.ᜁ(PdfNamedAction.b("쾈", num), new sprᡧ(this.ᜀ));
		}

		/// <value>An string value specifying the full URI for the internet resource. </value>
		// Token: 0x17000C56 RID: 3158
		// (get) Token: 0x06007571 RID: 30065 RVA: 0x005EF478 File Offset: 0x005EE478
		public string Url
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜀ;
			}
		}

		/// <summary>
		/// Gets or sets the HTTP method.
		/// </summary>
		/// <value>The HTTP method.</value>
		// Token: 0x17000C57 RID: 3159
		// (get) Token: 0x06007572 RID: 30066 RVA: 0x005EF4BC File Offset: 0x005EE4BC
		// (set) Token: 0x06007573 RID: 30067 RVA: 0x005EF500 File Offset: 0x005EE500
		public HttpMethod HttpMethod
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜂ;
			}
			set
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00B5;
					case 1:
						goto IL_005B;
					case 2:
						if (true)
						{
						}
						if (this.ᜂ == HttpMethod.Get)
						{
							num = 0;
							continue;
						}
						this.ᜁ &= ~PdfSubmitFormFlags.GetMethod;
						num = 1;
						continue;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00B5;
						default:
							if (false)
							{
							}
							this.ᜂ = value;
							num = 2;
							continue;
						}
						break;
					}
					if (this.ᜂ == value)
					{
						break;
					}
					num = 3;
				}
				IL_005B:
				return;
				IL_00B5:
				this.ᜁ |= PdfSubmitFormFlags.GetMethod;
			}
		}

		/// <summary>
		/// If set, any submitted field values representing dates are converted to the 
		/// standard format. The interpretation of a form field as a date is not specified 
		/// explicitly in the field itself but only in the JavaScript code that processes it.
		/// </summary>
		/// <value>
		/// <c>true</c> if use canonical date time format when submit data; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x17000C58 RID: 3160
		// (get) Token: 0x06007574 RID: 30068 RVA: 0x005EF5C4 File Offset: 0x005EE5C4
		// (set) Token: 0x06007575 RID: 30069 RVA: 0x005EF608 File Offset: 0x005EE608
		public bool CanonicalDateTimeFormat
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return this.ᜃ;
			}
			set
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00BC;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							this.ᜃ = value;
							num = 3;
							continue;
						}
						break;
					case 2:
						goto IL_00BC;
					case 3:
						if (this.ᜃ)
						{
							num = 2;
							continue;
						}
						this.ᜁ &= ~PdfSubmitFormFlags.CanonicalFormat;
						num = 4;
						continue;
					case 4:
						goto IL_005E;
					}
					if (this.ᜃ == value)
					{
						break;
					}
					num = 0;
				}
				IL_005E:
				return;
				IL_00BC:
				this.ᜁ |= PdfSubmitFormFlags.CanonicalFormat;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether to submit mouse pointer coordinates. If set, 
		/// the coordinates of the mouse click that caused the submit-form action are transmitted 
		/// as part of the form data. 
		/// </summary>
		/// <value><c>true</c> if submit coordinates; otherwise, <c>false</c>.</value>
		// Token: 0x17000C59 RID: 3161
		// (get) Token: 0x06007576 RID: 30070 RVA: 0x005EF6D4 File Offset: 0x005EE6D4
		// (set) Token: 0x06007577 RID: 30071 RVA: 0x005EF718 File Offset: 0x005EE718
		public bool SubmitCoordinates
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜄ;
			}
			set
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0063;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00B6;
						default:
							if (false)
							{
							}
							this.ᜄ = value;
							num = 4;
							continue;
						}
						break;
					case 3:
						goto IL_00B6;
					case 4:
						if (this.ᜄ)
						{
							num = 3;
							continue;
						}
						this.ᜁ &= ~PdfSubmitFormFlags.SubmitCoordinates;
						num = 0;
						continue;
					}
					if (this.ᜄ == value)
					{
						break;
					}
					if (true)
					{
					}
					num = 2;
				}
				IL_0063:
				return;
				IL_00B6:
				this.ᜁ |= PdfSubmitFormFlags.SubmitCoordinates;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether to submit fields without value.
		/// If set, all fields designated by the Fields collection and the 
		/// flag are submitted, regardless of whether they have a value. For fields without a 
		/// value, only the field name is transmitted.
		/// </summary>
		/// <value>
		/// <c>true</c> if submit fields without value or the empty ones; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x17000C5A RID: 3162
		// (get) Token: 0x06007578 RID: 30072 RVA: 0x005EF7E0 File Offset: 0x005EE7E0
		// (set) Token: 0x06007579 RID: 30073 RVA: 0x005EF824 File Offset: 0x005EE824
		public bool IncludeNoValueFields
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜅ;
			}
			set
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜅ)
						{
							num = 1;
							continue;
						}
						this.ᜁ &= ~PdfSubmitFormFlags.IncludeNoValueFields;
						num = 2;
						continue;
					case 1:
						goto IL_00B5;
					case 2:
						goto IL_0063;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00B5;
						default:
							if (false)
							{
							}
							this.ᜅ = value;
							num = 0;
							continue;
						}
						break;
					}
					if (this.ᜅ == value)
					{
						break;
					}
					if (true)
					{
					}
					num = 3;
				}
				IL_0063:
				return;
				IL_00B5:
				this.ᜁ |= PdfSubmitFormFlags.IncludeNoValueFields;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether to submit form's incremental updates.
		/// Meaningful only when the form is being submitted in Forms Data Format.
		/// If set, the submitted FDF file includes the contents of all incremental 
		/// updates to the underlying PDF document. If clear, the incremental updates are 
		/// not included.
		/// </summary>
		/// <value>
		/// <c>true</c> if incremental updates should be submitted; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x17000C5B RID: 3163
		// (get) Token: 0x0600757A RID: 30074 RVA: 0x005EF8E8 File Offset: 0x005EE8E8
		// (set) Token: 0x0600757B RID: 30075 RVA: 0x005EF92C File Offset: 0x005EE92C
		public bool IncludeIncrementalUpdates
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return this.ᜆ;
			}
			set
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00B6;
					case 1:
						if (this.ᜆ)
						{
							num = 0;
							continue;
						}
						this.ᜁ &= ~PdfSubmitFormFlags.IncludeAppendSaves;
						num = 3;
						continue;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00B6;
						default:
							if (false)
							{
							}
							this.ᜆ = value;
							num = 1;
							continue;
						}
						break;
					case 3:
						goto IL_0063;
					case 4:
						if (true)
						{
						}
						break;
					}
					if (this.ᜆ == value)
					{
						break;
					}
					num = 2;
				}
				IL_0063:
				return;
				IL_00B6:
				this.ᜁ |= PdfSubmitFormFlags.IncludeAppendSaves;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether to submit annotations.
		/// Meaningful only when the form is being submitted in Forms Data Format.
		/// If set, the submitted FDF file includes all markup annotations in the 
		/// underlying PDF document. If clear, markup annotations are not included.
		/// </summary>
		/// <value><c>true</c> if annotations should be submitted; otherwise, <c>false</c>.</value>
		// Token: 0x17000C5C RID: 3164
		// (get) Token: 0x0600757C RID: 30076 RVA: 0x005EF9F4 File Offset: 0x005EE9F4
		// (set) Token: 0x0600757D RID: 30077 RVA: 0x005EFA38 File Offset: 0x005EEA38
		public bool IncludeAnnotations
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜇ;
			}
			set
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0066;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00BC;
						default:
							if (false)
							{
							}
							this.ᜇ = value;
							num = 3;
							continue;
						}
						break;
					case 3:
						if (this.ᜇ)
						{
							num = 4;
							continue;
						}
						this.ᜁ &= ~PdfSubmitFormFlags.IncludeAnnotations;
						num = 0;
						continue;
					case 4:
						goto IL_00BC;
					}
					if (this.ᜇ == value)
					{
						break;
					}
					if (true)
					{
					}
					num = 2;
				}
				IL_0066:
				return;
				IL_00BC:
				this.ᜁ |= PdfSubmitFormFlags.IncludeAnnotations;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether to exclude non user annotations form submit 
		/// data stream. Meaningful only when the form is being submitted in Forms Data Format 
		/// and the  property is set to true.
		/// </summary>
		/// <value>
		/// <c>true</c> if non user annotations should be excluded; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x17000C5D RID: 3165
		// (get) Token: 0x0600757E RID: 30078 RVA: 0x005EFB04 File Offset: 0x005EEB04
		// (set) Token: 0x0600757F RID: 30079 RVA: 0x005EFB48 File Offset: 0x005EEB48
		public bool ExcludeNonUserAnnotations
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜈ;
			}
			set
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						if (this.ᜈ)
						{
							num = 3;
							continue;
						}
						this.ᜁ &= ~PdfSubmitFormFlags.ExclNonUserAnnots;
						num = 2;
						continue;
					case 2:
						goto IL_005E;
					case 3:
						goto IL_00BC;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00BC;
						default:
							if (false)
							{
							}
							this.ᜈ = value;
							num = 1;
							continue;
						}
						break;
					}
					if (this.ᜈ == value)
					{
						return;
					}
					num = 4;
				}
				IL_005E:
				if (true)
				{
				}
				return;
				IL_00BC:
				this.ᜁ |= PdfSubmitFormFlags.ExclNonUserAnnots;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether to include form to submit data stream.
		/// Meaningful only when the form is being submitted in Forms Data Format.
		/// If set, the  property is a file name containing an embedded file 
		/// stream representing the PDF file from which the FDF is being submitted.
		/// </summary>
		/// <value><c>true</c> if form should be embedded to submit stream; otherwise, <c>false</c>.</value>
		// Token: 0x17000C5E RID: 3166
		// (get) Token: 0x06007580 RID: 30080 RVA: 0x005EFC14 File Offset: 0x005EEC14
		// (set) Token: 0x06007581 RID: 30081 RVA: 0x005EFC58 File Offset: 0x005EEC58
		public bool EmbedForm
		{
			get
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				return this.ᜉ;
			}
			set
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_005E;
					case 1:
						if (true)
						{
						}
						if (this.ᜉ)
						{
							num = 3;
							continue;
						}
						this.ᜁ &= ~PdfSubmitFormFlags.EmbedForm;
						num = 0;
						continue;
					case 3:
						goto IL_00BC;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00BC;
						default:
							if (false)
							{
							}
							this.ᜉ = value;
							num = 1;
							continue;
						}
						break;
					}
					if (this.ᜉ == value)
					{
						break;
					}
					num = 4;
				}
				IL_005E:
				return;
				IL_00BC:
				this.ᜁ |= PdfSubmitFormFlags.EmbedForm;
			}
		}

		/// <summary>
		/// Gets or sets the submit data format.
		/// </summary>
		/// <value>The submit data format.</value>
		// Token: 0x17000C5F RID: 3167
		// (get) Token: 0x06007582 RID: 30082 RVA: 0x005EFD24 File Offset: 0x005EED24
		// (set) Token: 0x06007583 RID: 30083 RVA: 0x005EFD68 File Offset: 0x005EED68
		public SubmitDataFormat DataFormat
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜊ;
			}
			set
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						SubmitDataFormat submitDataFormat;
						switch (submitDataFormat)
						{
						case SubmitDataFormat.Html:
							goto IL_0056;
						case SubmitDataFormat.Pdf:
							goto IL_007D;
						case SubmitDataFormat.Fdf:
							this.ᜁ &= (PdfSubmitFormFlags)(-1);
							num = 4;
							continue;
						case SubmitDataFormat.Xfdf:
							goto IL_00F6;
						default:
							num = 3;
							continue;
						}
						break;
					}
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
						{
							if (false)
							{
							}
							this.ᜊ = value;
							SubmitDataFormat submitDataFormat = this.ᜊ;
							num = 0;
							continue;
						}
						}
						break;
					case 3:
						return;
					case 4:
						goto IL_00F3;
					}
					if (this.ᜊ == value)
					{
						goto IL_0114;
					}
					num = 1;
				}
				IL_0056:
				this.ᜁ |= PdfSubmitFormFlags.ExportFormat;
				this.ᜁ &= (PdfSubmitFormFlags)(-1);
				return;
				IL_007D:
				this.ᜁ |= PdfSubmitFormFlags.SubmitPdf;
				this.ᜁ &= (PdfSubmitFormFlags)(-1);
				return;
				IL_00F3:
				goto IL_0114;
				IL_00F6:
				this.ᜁ |= PdfSubmitFormFlags.Xfdf;
				this.ᜁ &= (PdfSubmitFormFlags)(-1);
				return;
				IL_0114:
				if (true)
				{
				}
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether fields contained in Fields
		/// collection will be included for submitting.
		/// </summary>
		/// <value><c>true</c> if include; otherwise, <c>false</c>.</value>
		/// <remarks>
		/// If Include property is true, only the fields in this collection will be submitted.
		/// If Include property is false, the fields in this collection are not submitted
		/// and only the remaining form fields are submitted.
		/// If the collection is null or empty, then all the form fields are reset
		/// and the Include property is ignored.
		/// If the field has Export property set to false it will be not included for 
		/// submitting in any case.
		/// </remarks>
		// Token: 0x17000C60 RID: 3168
		// (get) Token: 0x06007584 RID: 30084 RVA: 0x005EFE94 File Offset: 0x005EEE94
		// (set) Token: 0x06007585 RID: 30085 RVA: 0x005EFED8 File Offset: 0x005EEED8
		public override bool Include
		{
			get
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				return base.Include;
			}
			set
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_005A;
					case 1:
						goto IL_00B5;
					case 3:
						if (base.Include)
						{
							num = 1;
							continue;
						}
						this.ᜁ |= PdfSubmitFormFlags.IncludeExclude;
						num = 0;
						continue;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00B5;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							base.Include = value;
							num = 3;
							continue;
						}
						break;
					}
					if (base.Include == value)
					{
						break;
					}
					num = 4;
				}
				IL_005A:
				return;
				IL_00B5:
				this.ᜁ &= ~PdfSubmitFormFlags.IncludeExclude;
			}
		}

		// Token: 0x06007586 RID: 30086 RVA: 0x005EFF9C File Offset: 0x005EEF9C
		protected override void Initialize()
		{
			int num = 12;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			base.Initialize();
			base.Dictionary.ᜁ(new sprỨ(this.ᜀ));
			base.Dictionary.ᜁ(PdfNamedAction.b("\ud989", num), new spr\u2017(PdfNamedAction.b("\ud989曆\uec8dﶏﮑ\ue093킕\uf797\ue899\uf19b", num)));
		}

		// Token: 0x06007587 RID: 30087 RVA: 0x005F002C File Offset: 0x005EF02C
		private void ᜀ(object A_0, spr\u2353 A_1)
		{
			int num = 10;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			base.Dictionary.ᜁ(PdfNamedAction.b("캇\ue689\ued8b\ue98d\ue38f", num), new spr\u22BC((int)this.ᜁ));
		}

		// Token: 0x04006151 RID: 24913
		private float \u2593\u00AC\u00A0\u0097;

		// Token: 0x04006152 RID: 24914
		private long \u25D8\u0091\u0087\u008C;

		// Token: 0x04006153 RID: 24915
		private string ᜀ;

		// Token: 0x04006154 RID: 24916
		private PdfSubmitFormFlags ᜁ;

		// Token: 0x04006155 RID: 24917
		private byte \u2460\u009F\u00B0\u008A;

		// Token: 0x04006156 RID: 24918
		private HttpMethod ᜂ;

		// Token: 0x04006157 RID: 24919
		private bool ᜃ;

		// Token: 0x04006158 RID: 24920
		private bool ᜄ;

		// Token: 0x04006159 RID: 24921
		private float[] \u2609\u00A9\u0089\u00A7;

		// Token: 0x0400615A RID: 24922
		private bool ᜅ;

		// Token: 0x0400615B RID: 24923
		private int \u2609\u0092\u00AF\u00A3;

		// Token: 0x0400615C RID: 24924
		private int \u25D9\u0097\u00A3\u00AE;

		// Token: 0x0400615D RID: 24925
		private bool ᜆ;

		// Token: 0x0400615E RID: 24926
		private bool ᜇ;

		// Token: 0x0400615F RID: 24927
		private bool ᜈ;

		// Token: 0x04006160 RID: 24928
		private bool ᜉ;

		// Token: 0x04006161 RID: 24929
		private SubmitDataFormat ᜊ;
	}
}
