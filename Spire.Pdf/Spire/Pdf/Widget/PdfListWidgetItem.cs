using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Widget
{
	/// <summary>
	/// Represents loaded list item.
	/// </summary>
	// Token: 0x02000072 RID: 114
	public class PdfListWidgetItem
	{
		/// <summary>
		/// Gets or sets the text.
		/// </summary>
		/// <value>A string value representing the display text of the item. </value>
		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000333 RID: 819 RVA: 0x0007C01C File Offset: 0x0007B01C
		// (set) Token: 0x06000334 RID: 820 RVA: 0x0007C060 File Offset: 0x0007B060
		public string Text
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
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜁ(value);
			}
		}

		/// <summary>
		/// Gets or sets the value.
		/// </summary>
		/// <value>A string value representing the value of the item. </value>
		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000335 RID: 821 RVA: 0x0007C0A4 File Offset: 0x0007B0A4
		// (set) Token: 0x06000336 RID: 822 RVA: 0x0007C124 File Offset: 0x0007B124
		public string Value
		{
			get
			{
				string text;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return text;
					default:
					{
						if (false)
						{
						}
						text = this.ᜁ;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (text == null)
								{
									num = 1;
									continue;
								}
								return text;
							case 1:
								text = this.Text;
								if (true)
								{
								}
								num = 2;
								continue;
							case 2:
								return text;
							}
							break;
						}
						break;
					}
					}
				}
				return text;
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
				this.ᜀ(value);
			}
		}

		// Token: 0x06000337 RID: 823 RVA: 0x0007C168 File Offset: 0x0007B168
		internal PdfListWidgetItem(string A_0, string A_1, PdfChoiceWidgetFieldWidget A_2, spr\u202B A_3)
			: this(A_0, A_1)
		{
			this.ᜂ = A_2;
			this.ᜃ = A_3;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="text">The text.</param>
		/// <param name="value">The value.</param>
		// Token: 0x06000338 RID: 824 RVA: 0x0007C18C File Offset: 0x0007B18C
		public PdfListWidgetItem(string text, string value)
		{
			int num = 3;
			base..ctor();
			if (text == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uf580\ue682ﶄ\uf386", num));
			}
			this.ᜀ = text;
			this.ᜁ = value;
		}

		// Token: 0x06000339 RID: 825 RVA: 0x0007C1D0 File Offset: 0x0007B1D0
		private void ᜁ(string A_0)
		{
			int num = 7;
			switch (0)
			{
			default:
			{
				int num2 = 11;
				for (;;)
				{
					spr\u2077 spr_u;
					int num3;
					sprᡧ sprᡧ;
					switch (num2)
					{
					case 0:
					{
						spr\u1C3E spr_u1C3E;
						if (spr_u1C3E.ᜆ(PdfNamedAction.b("쪄\uf786ﶈ", num)))
						{
							num2 = 6;
							continue;
						}
						return;
					}
					case 1:
						goto IL_0139;
					case 2:
					{
						this.ᜀ = A_0;
						spr_u.ᜁ(num3);
						spr\u2077 spr_u2;
						spr_u.ᜀ(num3, spr_u2);
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					case 3:
						goto IL_0075;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0087;
						default:
							if (false)
							{
							}
							if (sprᡧ.ᜋ() == this.ᜀ)
							{
								num2 = 2;
								continue;
							}
							goto IL_0075;
						}
						break;
					case 5:
						goto IL_0070;
					case 6:
					{
						spr\u1C3E spr_u1C3E;
						spr_u = this.ᜃ.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("쪄\uf786ﶈ", num))) as spr\u2077;
						spr\u2077 spr_u2 = new spr\u2077();
						spr_u2.ᜃ(new sprᡧ(this.ᜁ));
						spr_u2.ᜃ(new sprᡧ(A_0));
						num3 = 0;
						int num4 = spr_u.ᜈ();
						num2 = 1;
						continue;
					}
					case 7:
					{
						spr\u1C3E spr_u1C3E;
						spr_u1C3E.ᜁ(PdfNamedAction.b("쪄\uf786ﶈ", num), spr_u);
						this.ᜂ.Changed = true;
						num2 = 13;
						continue;
					}
					case 8:
						if (this.ᜀ != A_0)
						{
							num2 = 10;
							continue;
						}
						return;
					case 9:
					{
						int num4;
						if (num3 >= num4)
						{
							num2 = 7;
							continue;
						}
						goto IL_0087;
					}
					case 10:
					{
						spr\u1C3E spr_u1C3E = this.ᜂ.Dictionary;
						num2 = 0;
						continue;
					}
					case 12:
						goto IL_0139;
					case 13:
						return;
					}
					if (A_0 == null)
					{
						num2 = 5;
						continue;
					}
					num2 = 8;
					continue;
					IL_0075:
					num3++;
					num2 = 12;
					continue;
					IL_0087:
					spr\u23E2 spr_u23E = this.ᜃ.ᜄ(spr_u.ᜂ(num3));
					spr\u2077 spr_u3 = spr_u23E as spr\u2077;
					sprᡧ = this.ᜃ.ᜄ(spr_u3.ᜂ(1)) as sprᡧ;
					num2 = 4;
					continue;
					IL_0139:
					num2 = 9;
				}
				IL_0070:
				throw new ArgumentNullException(PdfNamedAction.b("\uf184\ue286\uf188ﾊ", num));
			}
			}
		}

		// Token: 0x0600033A RID: 826 RVA: 0x0007C45C File Offset: 0x0007B45C
		private void ᜀ(string A_0)
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				int num2 = 6;
				for (;;)
				{
					spr\u2077 spr_u;
					int num3;
					sprᡧ sprᡧ;
					switch (num2)
					{
					case 0:
						goto IL_0075;
					case 1:
					{
						this.ᜁ = A_0;
						spr_u.ᜁ(num3);
						spr\u2077 spr_u2;
						spr_u.ᜀ(num3, spr_u2);
						num2 = 0;
						continue;
					}
					case 2:
						goto IL_0070;
					case 3:
						if (this.ᜁ != A_0)
						{
							num2 = 8;
							continue;
						}
						return;
					case 4:
					{
						spr\u1C3E spr_u1C3E;
						spr_u = this.ᜃ.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("잇憎\uf88b", num))) as spr\u2077;
						spr\u2077 spr_u2 = new spr\u2077();
						spr_u2.ᜃ(new sprᡧ(A_0));
						spr_u2.ᜃ(new sprᡧ(this.ᜀ));
						num3 = 0;
						int num4 = spr_u.ᜈ();
						num2 = 13;
						continue;
					}
					case 5:
					{
						int num4;
						if (num3 >= num4)
						{
							num2 = 9;
							continue;
						}
						goto IL_0087;
					}
					case 7:
					{
						spr\u1C3E spr_u1C3E;
						if (spr_u1C3E.ᜆ(PdfNamedAction.b("잇憎\uf88b", num)))
						{
							num2 = 4;
							continue;
						}
						return;
					}
					case 8:
					{
						spr\u1C3E spr_u1C3E = this.ᜂ.Dictionary;
						num2 = 7;
						continue;
					}
					case 9:
					{
						spr\u1C3E spr_u1C3E;
						spr_u1C3E.ᜁ(PdfNamedAction.b("잇憎\uf88b", num), spr_u);
						this.ᜂ.Changed = true;
						num2 = 12;
						continue;
					}
					case 10:
						goto IL_0141;
					case 11:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0087;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							if (sprᡧ.ᜋ() == this.ᜁ)
							{
								num2 = 1;
								continue;
							}
							goto IL_0075;
						}
						break;
					case 12:
						return;
					case 13:
						goto IL_0141;
					}
					if (A_0 == null)
					{
						num2 = 2;
						continue;
					}
					num2 = 3;
					continue;
					IL_0075:
					num3++;
					num2 = 10;
					continue;
					IL_0087:
					spr\u23E2 spr_u23E = this.ᜃ.ᜄ(spr_u.ᜂ(num3));
					spr\u2077 spr_u3 = spr_u23E as spr\u2077;
					sprᡧ = this.ᜃ.ᜄ(spr_u3.ᜂ(1)) as sprᡧ;
					num2 = 11;
					continue;
					IL_0141:
					num2 = 5;
				}
				IL_0070:
				throw new ArgumentNullException(PdfNamedAction.b("ﺇ\ueb89\ue08bﮍ\uf58f", num));
			}
			}
		}

		// Token: 0x040004CC RID: 1228
		private int \u2460\u0090\u009C\u0089;

		// Token: 0x040004CD RID: 1229
		private string ᜀ;

		// Token: 0x040004CE RID: 1230
		private string ᜁ;

		// Token: 0x040004CF RID: 1231
		private float \u2593\u008F\u0092\u009B;

		// Token: 0x040004D0 RID: 1232
		private float[] \u2609\u009C\u0097\u0095;

		// Token: 0x040004D1 RID: 1233
		private string[] \u2609\u00AE\u008A\u009E;

		// Token: 0x040004D2 RID: 1234
		private PdfChoiceWidgetFieldWidget ᜂ;

		// Token: 0x040004D3 RID: 1235
		private spr\u202B ᜃ;
	}
}
