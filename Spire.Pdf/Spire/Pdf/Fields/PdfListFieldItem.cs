using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Fields
{
	/// <summary>
	/// Represents an item of the list fields.
	/// </summary>
	// Token: 0x02000096 RID: 150
	public class PdfListFieldItem : sprℓ
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x0600052A RID: 1322 RVA: 0x000925F8 File Offset: 0x000915F8
		public PdfListFieldItem()
		{
			this.ᜀ(this.ᜂ, this.ᜃ);
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="text">The item text, it is displayed in the list.</param>
		/// <param name="value">The item value, it is exported when form content is exported.</param>
		// Token: 0x0600052B RID: 1323 RVA: 0x00092648 File Offset: 0x00091648
		public PdfListFieldItem(string text, string value)
		{
			this.ᜀ(text, value);
		}

		/// <summary>
		/// Gets or sets the text.
		/// </summary>
		/// <value>The text of the list item field.</value>
		// Token: 0x17000171 RID: 369
		// (get) Token: 0x0600052C RID: 1324 RVA: 0x0009268C File Offset: 0x0009168C
		// (set) Token: 0x0600052D RID: 1325 RVA: 0x000926D0 File Offset: 0x000916D0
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
				return this.ᜂ;
			}
			set
			{
				int num = 7;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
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
							this.ᜂ = value;
							sprᡧ sprᡧ = (sprᡧ)this.ᜄ.ᜂ(this.ᜀ);
							sprᡧ.ᜅ(this.ᜂ);
							num2 = 1;
							continue;
						}
						}
						break;
					case 1:
						return;
					case 2:
						goto IL_0038;
					case 4:
						if (this.ᜂ != value)
						{
							num2 = 0;
							continue;
						}
						return;
					}
					IL_002D:
					if (value == null)
					{
						num2 = 2;
						continue;
					}
					num2 = 4;
					continue;
					goto IL_002D;
				}
				IL_0038:
				if (true)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("톄\ue286\uf188ﾊ", num));
			}
		}

		/// <summary>
		/// Gets or sets the value.
		/// </summary>
		/// <value>The value of the list item field.</value>
		// Token: 0x17000172 RID: 370
		// (get) Token: 0x0600052E RID: 1326 RVA: 0x000927B4 File Offset: 0x000917B4
		// (set) Token: 0x0600052F RID: 1327 RVA: 0x000927F8 File Offset: 0x000917F8
		public string Value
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
				int num = 19;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_0038;
					case 2:
						if (true)
						{
						}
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
							this.ᜃ = value;
							sprᡧ sprᡧ = (sprᡧ)this.ᜄ.ᜂ(this.ᜁ);
							sprᡧ.ᜅ(this.ᜃ);
							num2 = 3;
							continue;
						}
						}
						break;
					case 3:
						return;
					case 4:
						if (this.ᜃ != value)
						{
							num2 = 2;
							continue;
						}
						return;
					}
					IL_002D:
					if (value == null)
					{
						num2 = 1;
						continue;
					}
					num2 = 4;
					continue;
					goto IL_002D;
				}
				IL_0038:
				throw new ArgumentNullException(PdfNamedAction.b("자\uf292璉\ue296ﲘ", num));
			}
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x000928D8 File Offset: 0x000918D8
		private void ᜀ(string A_0, string A_1)
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00C2;
				case 1:
					goto IL_0036;
				case 2:
					goto IL_0093;
				}
				if (this.ᜁ < this.ᜀ)
				{
					num = 1;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					this.ᜄ.ᜃ(new sprᡧ(A_0));
					this.ᜄ.ᜃ(new sprᡧ(A_1));
					if (true)
					{
					}
					num = 2;
					continue;
				}
				IL_0036:
				this.ᜄ.ᜃ(new sprᡧ(A_1));
				this.ᜄ.ᜃ(new sprᡧ(A_0));
				num = 0;
			}
			IL_0093:
			IL_00C2:
			this.ᜂ = A_0;
			this.ᜃ = A_1;
		}

		/// <summary>
		/// Gets the element.
		/// </summary>
		/// <value>The primitive.</value>
		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x000929B8 File Offset: 0x000919B8
		spr\u23E2 sprℓ.Element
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
		}

		// Token: 0x04000565 RID: 1381
		private int ᜀ = 1;

		// Token: 0x04000566 RID: 1382
		private string[] \u2609\u00B0\u008F\u00AF;

		// Token: 0x04000567 RID: 1383
		private bool \u2593\u008E\u0084\u00B0;

		// Token: 0x04000568 RID: 1384
		private int ᜁ;

		// Token: 0x04000569 RID: 1385
		private bool \u2593\u0080\u00AB\u0096;

		// Token: 0x0400056A RID: 1386
		private long[] \u25D8\u009F\u00AD\u0095;

		// Token: 0x0400056B RID: 1387
		private string ᜂ = string.Empty;

		// Token: 0x0400056C RID: 1388
		private string[] \u2593\u00A5\u0090\u0088;

		// Token: 0x0400056D RID: 1389
		private long[] \u2593\u0091ª\u007F;

		// Token: 0x0400056E RID: 1390
		private string ᜃ = string.Empty;

		// Token: 0x0400056F RID: 1391
		private spr\u2077 ᜄ = new spr\u2077();
	}
}
