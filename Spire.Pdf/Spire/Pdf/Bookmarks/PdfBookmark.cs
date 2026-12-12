using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Bookmarks
{
	/// <summary>
	/// Each instance of this class represents
	/// an bookmark node in the bookmark tree.
	/// </summary>
	// Token: 0x0200001F RID: 31
	public class PdfBookmark : PdfBookmarkCollection
	{
		// Token: 0x060000A7 RID: 167 RVA: 0x00049144 File Offset: 0x00048144
		internal PdfBookmark(string A_0, PdfBookmarkCollection A_1, PdfBookmark A_2, PdfBookmark A_3)
		{
			int num = 7;
			base..ctor();
			if (A_1 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uf584\ue686ﮈ\uee8a\ue38cﮎ", num));
			}
			if (A_0 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uf184\uee86ﶈ\ue78a\ue88c", num));
			}
			this.ᜅ = A_1;
			this.Previous = A_2;
			this.Next = A_3;
			this.Title = A_0;
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x000491B0 File Offset: 0x000481B0
		internal PdfBookmark(string A_0, PdfBookmarkCollection A_1, PdfBookmark A_2, PdfBookmark A_3, PdfDestination A_4)
		{
			int num = 17;
			this..ctor(A_0, A_1, A_2, A_3);
			if (A_4 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ueb8e\uf490\ue092\ue194", num));
			}
			this.Destination = A_4;
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x000491F4 File Offset: 0x000481F4
		internal PdfBookmark(spr\u1C3E A_0, spr\u202B A_1)
			: base(A_0, A_1)
		{
		}

		/// <summary>
		/// Gets or sets the outline destination.
		/// </summary>
		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000AA RID: 170 RVA: 0x0004920C File Offset: 0x0004820C
		// (set) Token: 0x060000AB RID: 171 RVA: 0x00049250 File Offset: 0x00048250
		public virtual PdfDestination Destination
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
			set
			{
				int num = 14;
				if (value == null)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						break;
					}
					throw new ArgumentNullException(PdfNamedAction.b("좋\ueb8d\ue38f\ue691ﶓ\uf895聯\uee99\uf59b\uf19d캟", num));
				}
				this.ᜀ = value;
				base.Dictionary.ᜀ(PdfNamedAction.b("좋\ueb8d\ue38f\ue691", num), value);
			}
		}

		/// <summary>
		/// Gets or sets the outline title.
		/// </summary>
		/// <remarks>The outline title is the text,
		/// which appears in the outline tree as a tree node.</remarks>
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000AC RID: 172 RVA: 0x000492D0 File Offset: 0x000482D0
		// (set) Token: 0x060000AD RID: 173 RVA: 0x00049378 File Offset: 0x00048378
		public virtual string Title
		{
			get
			{
				int num = 12;
				string text;
				for (;;)
				{
					spr\u1C3E spr_u1C3E = base.Dictionary;
					sprᡧ sprᡧ = spr_u1C3E.ᜈ(PdfNamedAction.b("\ude89\ue58b揄ﲏ\uf791", num)) as sprᡧ;
					text = null;
					int num2 = 0;
					for (;;)
					{
						IL_000B:
						switch (num2)
						{
						case 0:
							while (sprᡧ != null)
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
									num2 = 2;
									goto IL_000B;
								}
							}
							return text;
						case 1:
							return text;
						case 2:
							text = sprᡧ.ᜋ();
							if (true)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					}
				}
				return text;
			}
			set
			{
				int num = 15;
				if (value == null)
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
						break;
					}
					if (true)
					{
					}
					throw new ArgumentNullException(PdfNamedAction.b("\ud98c\ue68e\ue590ﾒ\uf094", num));
				}
				base.Dictionary.ᜂ(PdfNamedAction.b("\ud98c\ue68e\ue590ﾒ\uf094", num), value);
			}
		}

		/// <summary>
		/// Gets or sets the color.
		/// </summary>
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000AE RID: 174 RVA: 0x000493F0 File Offset: 0x000483F0
		// (set) Token: 0x060000AF RID: 175 RVA: 0x00049434 File Offset: 0x00048434
		public virtual PdfRGBColor Color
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
			set
			{
				int num = 0;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						switch (num)
						{
						case 1:
							this.ᜁ = value;
							this.ᜁ();
							num = 2;
							continue;
						case 2:
							return;
						}
						if (!(this.ᜁ != value))
						{
							return;
						}
						break;
					}
					num = 1;
				}
			}
		}

		/// <summary>
		/// Gets or sets the text style.
		/// </summary>
		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x000494BC File Offset: 0x000484BC
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x00049500 File Offset: 0x00048500
		public virtual PdfTextStyle DisplayStyle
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
				int num = 1;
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
							this.ᜂ = value;
							this.ᜀ();
							num = 2;
							continue;
						case 2:
							return;
						}
						if (this.ᜂ == value)
						{
							return;
						}
						break;
					}
					if (true)
					{
					}
					num = 0;
				}
			}
		}

		/// <summary>
		/// Gets or sets the Action for the Outline.
		/// </summary>        
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x00049584 File Offset: 0x00048584
		// (set) Token: 0x060000B3 RID: 179 RVA: 0x000495C8 File Offset: 0x000485C8
		public PdfAction Action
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
				int num = 8;
				int num2 = 1;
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
						switch (num2)
						{
						case 0:
							return;
						case 2:
							this.ᜆ = value;
							base.Dictionary.ᜁ(PdfNamedAction.b("입", num), new spr\u1736(this.ᜆ.Dictionary));
							if (true)
							{
							}
							num2 = 0;
							continue;
						}
						if (this.ᜆ == value)
						{
							return;
						}
						break;
					}
					num2 = 2;
				}
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x00049678 File Offset: 0x00048678
		// (set) Token: 0x060000B5 RID: 181 RVA: 0x000496BC File Offset: 0x000486BC
		internal virtual PdfBookmark Previous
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
				return this.ᜃ;
			}
			set
			{
				int num = 8;
				int num2 = 2;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						switch (num2)
						{
						case 0:
							this.ᜃ = value;
							base.Dictionary.ᜁ(PdfNamedAction.b("횅慎\uef89懲", num), new spr\u1736(value));
							num2 = 1;
							continue;
						case 1:
							return;
						}
						if (this.ᜃ == value)
						{
							return;
						}
						break;
					}
					num2 = 0;
				}
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00049764 File Offset: 0x00048764
		internal virtual PdfBookmarkCollection Parent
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
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x000497A8 File Offset: 0x000487A8
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x000497EC File Offset: 0x000487EC
		internal virtual PdfBookmark Next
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
				int num = 19;
				int num2 = 1;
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
						switch (num2)
						{
						case 0:
							this.ᜄ = value;
							base.Dictionary.ᜁ(PdfNamedAction.b("\udf90\uf692\ued94\ue396", num), new spr\u1736(value));
							num2 = 2;
							continue;
						case 2:
							return;
						}
						if (true)
						{
						}
						if (this.ᜄ == value)
						{
							return;
						}
						break;
					}
					num2 = 0;
				}
			}
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00049894 File Offset: 0x00048894
		internal void ᜀ(PdfBookmarkCollection A_0)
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
			this.ᜅ = A_0;
		}

		// Token: 0x060000BA RID: 186 RVA: 0x000498D8 File Offset: 0x000488D8
		private void ᜁ()
		{
			int num = 2;
			spr\u1C3E spr_u1C3E;
			for (;;)
			{
				spr_u1C3E = base.Dictionary;
				spr\u2077 spr_u = spr_u1C3E.ᜈ(PdfNamedAction.b("썿", num)) as spr\u2077;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (spr_u != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_00BF;
					case 1:
						goto IL_00BD;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0073;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					case 3:
						if (true)
						{
						}
						if (this.ᜁ.IsEmpty)
						{
							num2 = 1;
							continue;
						}
						goto IL_00BF;
					}
					break;
				}
			}
			IL_0073:
			spr_u1C3E.ᜇ(PdfNamedAction.b("썿", num));
			return;
			IL_00BD:
			goto IL_0073;
			IL_00BF:
			spr_u1C3E.ᜀ(PdfNamedAction.b("썿", num), this.ᜁ.ᜁ());
		}

		// Token: 0x060000BB RID: 187 RVA: 0x000499C4 File Offset: 0x000489C4
		private void ᜀ()
		{
			int num = 2;
			if (this.ᜂ == PdfTextStyle.Regular)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					break;
				}
				spr\u1C3E spr_u1C3E = base.Dictionary;
				spr_u1C3E.ᜇ(PdfNamedAction.b("왿", num));
				return;
			}
			base.Dictionary.ᜀ(PdfNamedAction.b("왿", num), (int)this.ᜂ);
		}

		// Token: 0x04000117 RID: 279
		private PdfDestination ᜀ;

		// Token: 0x04000118 RID: 280
		private string[] \u25D8\u009D\u00A5\u00AF;

		// Token: 0x04000119 RID: 281
		private PdfRGBColor ᜁ;

		// Token: 0x0400011A RID: 282
		private PdfTextStyle ᜂ;

		// Token: 0x0400011B RID: 283
		private PdfBookmark ᜃ;

		// Token: 0x0400011C RID: 284
		private PdfBookmark ᜄ;

		// Token: 0x0400011D RID: 285
		private PdfBookmarkCollection ᜅ;

		// Token: 0x0400011E RID: 286
		private PdfAction ᜆ;
	}
}
