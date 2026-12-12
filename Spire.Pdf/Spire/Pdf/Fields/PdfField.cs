using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Fields
{
	/// <summary>
	/// Represents field of the Pdf document's interactive form.
	/// </summary>
	// Token: 0x02000065 RID: 101
	public abstract class PdfField : sprℓ
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="page">The page where the field should be placed.</param>
		/// <param name="name">The name.</param>
		// Token: 0x0600026C RID: 620 RVA: 0x00070E0C File Offset: 0x0006FE0C
		public PdfField(PdfPageBase page, string name)
		{
			int num = 5;
			this.ᜀ = string.Empty;
			this.ᜄ = string.Empty;
			this.ᜅ = true;
			this.ᜈ = string.Empty;
			this.ᜉ = new spr\u1C3E();
			base..ctor();
			this.Initialize();
			this.ᜀ = name;
			this.ᜁ = page;
			this.ᜉ.ᜁ(PdfNamedAction.b("힂", num), new sprᡧ(name));
		}

		// Token: 0x0600026D RID: 621 RVA: 0x00070E90 File Offset: 0x0006FE90
		internal PdfField()
		{
			this.ᜀ = string.Empty;
			this.ᜄ = string.Empty;
			this.ᜅ = true;
			this.ᜈ = string.Empty;
			this.ᜉ = new spr\u1C3E();
			base..ctor();
			this.Initialize();
		}

		/// <summary>
		/// Gets the name.
		/// </summary>
		/// <value>The name.</value>
		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x0600026E RID: 622 RVA: 0x00070EDC File Offset: 0x0006FEDC
		public virtual string Name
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
		/// Gets the form.
		/// </summary>
		/// <value>The form.</value>
		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600026F RID: 623 RVA: 0x00070F20 File Offset: 0x0006FF20
		public virtual PdfForm Form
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
				return this.ᜃ;
			}
		}

		/// <summary>
		/// Gets or sets the mapping name to be used when exporting interactive form 
		/// field data from the document.
		/// </summary>
		/// <value>The mapping name.</value>
		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000270 RID: 624 RVA: 0x00070F64 File Offset: 0x0006FF64
		// (set) Token: 0x06000271 RID: 625 RVA: 0x00070FA8 File Offset: 0x0006FFA8
		public virtual string MappingName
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
				return this.ᜄ;
			}
			set
			{
				int num = 12;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (!(this.ᜄ != value))
						{
							return;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_006D;
						default:
							if (false)
							{
							}
							num2 = 2;
							continue;
						}
						break;
					case 1:
						goto IL_0038;
					case 2:
						if (true)
						{
						}
						this.ᜄ = value;
						this.ᜉ.ᜂ(PdfNamedAction.b("\ude89솋", num), this.ᜄ);
						num2 = 3;
						continue;
					case 3:
						return;
					}
					if (value == null)
					{
						num2 = 1;
						continue;
					}
					IL_006D:
					num2 = 0;
				}
				IL_0038:
				throw new ArgumentNullException(PdfNamedAction.b("잉\ued8bﺍ\ue08fﮑ望\uf195횗ﮙ\uf19bﮝ", num));
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether this  is export.
		/// </summary>
		/// <value><c>true</c> if export; otherwise, <c>false</c>.</value>
		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000272 RID: 626 RVA: 0x0007108C File Offset: 0x0007008C
		// (set) Token: 0x06000273 RID: 627 RVA: 0x000710D0 File Offset: 0x000700D0
		public virtual bool Export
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
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						if (this.ᜅ)
						{
							num = 2;
							continue;
						}
						this.Flags |= FieldFlags.NoExport;
						num = 4;
						continue;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0070;
						default:
							goto IL_00A5;
						}
						break;
					case 3:
						if (true)
						{
						}
						goto IL_0070;
					case 4:
						goto IL_005F;
					}
					if (this.ᜅ != value)
					{
						num = 3;
						continue;
					}
					break;
					IL_0070:
					this.ᜅ = value;
					num = 1;
				}
				IL_005F:
				return;
				IL_00A5:
				if (false)
				{
				}
				this.Flags -= 4;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether [read only].
		/// </summary>
		/// <value> if the field is read only, set to <c>true</c>.</value>
		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000274 RID: 628 RVA: 0x0007118C File Offset: 0x0007018C
		// (set) Token: 0x06000275 RID: 629 RVA: 0x000711D0 File Offset: 0x000701D0
		public virtual bool ReadOnly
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
				return this.ᜆ;
			}
			set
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
				this.ᜆ = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether this  is required.
		/// </summary>
		/// <value><c>true</c> if required; otherwise, <c>false</c>.</value>
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000276 RID: 630 RVA: 0x00071214 File Offset: 0x00070214
		// (set) Token: 0x06000277 RID: 631 RVA: 0x00071258 File Offset: 0x00070258
		public virtual bool Required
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
						if (this.ᜇ)
						{
							num = 4;
							continue;
						}
						this.Flags -= 2;
						num = 3;
						continue;
					case 2:
						goto IL_0068;
					case 3:
						goto IL_0057;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0068;
						default:
							goto IL_009D;
						}
						break;
					}
					if (this.ᜇ != value)
					{
						num = 2;
						continue;
					}
					break;
					IL_0068:
					this.ᜇ = value;
					num = 0;
				}
				IL_0057:
				return;
				IL_009D:
				if (true)
				{
				}
				if (false)
				{
				}
				this.Flags |= FieldFlags.Required;
			}
		}

		/// <summary>
		/// Gets or sets the tool tip.
		/// </summary>
		/// <value>The tool tip.</value>
		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000278 RID: 632 RVA: 0x00071314 File Offset: 0x00070314
		// (set) Token: 0x06000279 RID: 633 RVA: 0x00071358 File Offset: 0x00070358
		public virtual string ToolTip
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
				return this.ᜈ;
			}
			set
			{
				int num = 7;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						if (this.ᜈ != value)
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0072;
							}
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						return;
					case 2:
						goto IL_0038;
					case 3:
						this.ᜈ = value;
						this.ᜉ.ᜂ(PdfNamedAction.b("톄튆", num), this.ᜈ);
						num2 = 0;
						continue;
					}
					if (value == null)
					{
						num2 = 2;
						continue;
					}
					IL_0072:
					num2 = 1;
				}
				IL_0038:
				if (true)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("톄\ue886\ue688\ue78a\ud98c\ue68e\ue190", num));
			}
		}

		/// <summary>
		/// Gets the page.
		/// </summary>
		/// <value>The page.</value>
		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600027A RID: 634 RVA: 0x00071434 File Offset: 0x00070434
		public virtual PdfPageBase Page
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
				return this.ᜁ;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether this  is flatten.
		/// </summary>
		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600027B RID: 635 RVA: 0x00071478 File Offset: 0x00070478
		// (set) Token: 0x0600027C RID: 636 RVA: 0x00071504 File Offset: 0x00070504
		public bool Flatten
		{
			get
			{
				bool flag;
				for (;;)
				{
					flag = this.ᜊ;
					if (true)
					{
					}
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0055;
						case 1:
							IL_002B:
							if (this.Form != null)
							{
								num = 2;
								continue;
							}
							goto IL_0055;
						case 2:
							flag |= this.Form.IsFlatten;
							num = 0;
							continue;
						}
						break;
						IL_0055:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_002B;
						default:
							goto IL_0075;
						}
					}
				}
				IL_0075:
				if (false)
				{
				}
				return flag;
			}
			set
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
				this.ᜊ = value;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x0600027D RID: 637 RVA: 0x00071548 File Offset: 0x00070548
		// (set) Token: 0x0600027E RID: 638 RVA: 0x0007158C File Offset: 0x0007058C
		internal virtual FieldFlags Flags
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
				return this.ᜂ;
			}
			set
			{
				int num = 5;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						for (;;)
						{
							this.ᜂ = value;
							this.ᜉ.ᜀ(PdfNamedAction.b("얂\ue384", num), (int)this.ᜂ);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_0074;
							}
						}
						IL_0074:
						if (false)
						{
						}
						if (true)
						{
						}
						num2 = 2;
						continue;
					case 2:
						return;
					}
					if (this.ᜂ == value)
					{
						break;
					}
					num2 = 1;
				}
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600027F RID: 639 RVA: 0x00071634 File Offset: 0x00070634
		// (set) Token: 0x06000280 RID: 640 RVA: 0x00071678 File Offset: 0x00070678
		internal spr\u1C3E Dictionary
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
				return this.ᜉ;
			}
			set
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
				this.ᜉ = value;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000281 RID: 641 RVA: 0x000716BC File Offset: 0x000706BC
		// (set) Token: 0x06000282 RID: 642 RVA: 0x00071700 File Offset: 0x00070700
		internal int RotationAngle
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
				return this.ᜌ;
			}
			set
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
				this.ᜌ = value;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000283 RID: 643 RVA: 0x00071744 File Offset: 0x00070744
		// (set) Token: 0x06000284 RID: 644 RVA: 0x000717D0 File Offset: 0x000707D0
		internal bool DisableAutoFormat
		{
			get
			{
				bool flag;
				for (;;)
				{
					IL_003A:
					flag = this.ᜋ;
					int num = 2;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							switch (num)
							{
							case 0:
								flag |= this.Form.DisableAutoFormat;
								goto IL_0069;
							case 1:
								return flag;
							case 2:
								if (this.Form != null)
								{
									num = 0;
									continue;
								}
								return flag;
							}
							goto IL_003A;
						}
						IL_0069:
						if (true)
						{
						}
						num = 1;
					}
				}
				return flag;
			}
			set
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
				this.ᜋ = value;
			}
		}

		// Token: 0x06000285 RID: 645 RVA: 0x00071814 File Offset: 0x00070814
		internal void ᜀ(PdfForm A_0)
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
			this.ᜃ = A_0;
			this.DefineDefaultAppearance();
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0007185C File Offset: 0x0007085C
		internal virtual void Save()
		{
			int num = 5;
			for (;;)
			{
				bool flag;
				switch (num)
				{
				case 0:
					goto IL_007E;
				case 1:
					num = 6;
					continue;
				case 2:
					goto IL_0068;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0058;
					default:
						if (false)
						{
						}
						num = 7;
						continue;
					}
					break;
				case 4:
					if (!this.ᜆ)
					{
						num = 3;
						continue;
					}
					goto IL_0068;
				case 6:
					flag = this.Form.ReadOnly;
					goto IL_00A0;
				case 7:
					goto IL_0058;
				case 8:
					flag = false;
					goto IL_00A0;
				}
				if (this.Form != null)
				{
					num = 1;
					continue;
				}
				num = 8;
				continue;
				IL_0058:
				bool flag2;
				if (flag2)
				{
					num = 2;
					continue;
				}
				break;
				IL_0068:
				this.Flags |= FieldFlags.ReadOnly;
				num = 0;
				continue;
				IL_00A0:
				flag2 = flag;
				num = 4;
			}
			IL_007E:
			if (true)
			{
			}
		}

		// Token: 0x06000287 RID: 647
		internal abstract void Draw();

		// Token: 0x06000288 RID: 648 RVA: 0x00071954 File Offset: 0x00070954
		internal virtual void ApplyName(string name)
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
			this.ᜀ = name;
			this.Dictionary.ᜁ(PdfNamedAction.b("\ude89", num), new sprᡧ(name));
		}

		// Token: 0x06000289 RID: 649 RVA: 0x000719C0 File Offset: 0x000709C0
		internal virtual PdfField Clone(PdfPageBase page)
		{
			int num = 17;
			while (page != null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				if (false)
				{
				}
				PdfField pdfField = base.MemberwiseClone() as PdfField;
				pdfField.Dictionary = new spr\u1C3E(this.Dictionary);
				pdfField.ᜁ = page;
				pdfField.Dictionary.ᜀ(PdfNamedAction.b("\udf8e", num), new spr\u1736(page));
				return pdfField;
			}
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("ﾎ\uf090\uf492\uf094", num));
		}

		// Token: 0x0600028A RID: 650 RVA: 0x00071A64 File Offset: 0x00070A64
		protected virtual void DefineDefaultAppearance()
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
		}

		// Token: 0x0600028B RID: 651 RVA: 0x00071AA0 File Offset: 0x00070AA0
		protected virtual void Initialize()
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
			this.ᜉ.ᜁ(new sprỨ(this.ᜀ));
		}

		// Token: 0x0600028C RID: 652 RVA: 0x00071AF4 File Offset: 0x00070AF4
		private void ᜀ(object A_0, spr\u2353 A_1)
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
			this.Save();
		}

		/// <summary>
		/// Gets the element.
		/// </summary>
		/// <value></value>
		// Token: 0x170000AE RID: 174
		// (get) Token: 0x0600028D RID: 653 RVA: 0x00071B38 File Offset: 0x00070B38
		spr\u23E2 sprℓ.Element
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
		}

		// Token: 0x04000490 RID: 1168
		private string ᜀ;

		// Token: 0x04000491 RID: 1169
		private PdfPageBase ᜁ;

		// Token: 0x04000492 RID: 1170
		private FieldFlags ᜂ;

		// Token: 0x04000493 RID: 1171
		private PdfForm ᜃ;

		// Token: 0x04000494 RID: 1172
		private string ᜄ;

		// Token: 0x04000495 RID: 1173
		private bool ᜅ;

		// Token: 0x04000496 RID: 1174
		private bool ᜆ;

		// Token: 0x04000497 RID: 1175
		private bool ᜇ;

		// Token: 0x04000498 RID: 1176
		private string ᜈ;

		// Token: 0x04000499 RID: 1177
		private float[] \u2460\u008C\u00A2\u008E;

		// Token: 0x0400049A RID: 1178
		private spr\u1C3E ᜉ;

		// Token: 0x0400049B RID: 1179
		private bool ᜊ;

		// Token: 0x0400049C RID: 1180
		private byte \u2609\u00A2\u00AE\u0086;

		// Token: 0x0400049D RID: 1181
		private byte[] \u2593\u0083\u00AB\u009C;

		// Token: 0x0400049E RID: 1182
		private bool ᜋ;

		// Token: 0x0400049F RID: 1183
		private byte \u25D9\u0087\u00A9\u009F;

		// Token: 0x040004A0 RID: 1184
		private long \u2593\u008A\u00A0\u009A;

		// Token: 0x040004A1 RID: 1185
		private int ᜌ;
	}
}
