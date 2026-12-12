using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Fields
{
	/// <summary>
	/// Represents base class form's list fields.
	/// </summary>
	// Token: 0x0200009E RID: 158
	public abstract class PdfListField : PdfAppearanceField
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="page">Page which the field to be placed on.</param>
		/// <param name="name">The name of the field.</param>
		// Token: 0x060005C5 RID: 1477 RVA: 0x00095DC8 File Offset: 0x00094DC8
		public PdfListField(PdfPageBase page, string name)
			: base(page, name)
		{
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x00095DE4 File Offset: 0x00094DE4
		internal PdfListField()
		{
		}

		/// <summary>
		/// Gets the items.
		/// </summary>
		/// <value>The items.</value>
		// Token: 0x170001AD RID: 429
		// (get) Token: 0x060005C7 RID: 1479 RVA: 0x00095E00 File Offset: 0x00094E00
		public PdfListFieldItemCollection Items
		{
			get
			{
				int num = 6;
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
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (true)
							{
							}
							break;
						case 1:
							goto IL_008D;
						case 2:
							this.ᜀ = new PdfListFieldItemCollection();
							base.Dictionary.ᜀ(PdfNamedAction.b("쮃\uf685ﲇ", num), this.ᜀ);
							num2 = 1;
							continue;
						}
						if (this.ᜀ != null)
						{
							break;
						}
						num2 = 2;
					}
					break;
				}
				}
				IL_008D:
				return this.ᜀ;
			}
		}

		/// <summary>
		/// Gets or sets the first selected item in the list. 
		/// </summary>
		/// <value>The index of the selected item.</value>
		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060005C8 RID: 1480 RVA: 0x00095EAC File Offset: 0x00094EAC
		// (set) Token: 0x060005C9 RID: 1481 RVA: 0x00095EF0 File Offset: 0x00094EF0
		public int SelectedIndex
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
				int num = 8;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00E3;
					case 1:
						this.ᜁ = value;
						base.Dictionary.ᜁ(PdfNamedAction.b("쾅", num), new spr\u2077(new int[] { this.ᜁ }));
						num2 = 0;
						continue;
					case 2:
						if (this.ᜁ != value)
						{
							num2 = 1;
							continue;
						}
						return;
					case 3:
						goto IL_00A0;
					case 5:
						num2 = 6;
						continue;
					case 6:
						if (value >= this.Items.Count)
						{
							num2 = 3;
							continue;
						}
						num2 = 2;
						continue;
					}
					if (value < 0)
					{
						break;
					}
					num2 = 5;
				}
				IL_0061:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("햅\ued87\ue689\ue98b\ued8d\ue48f\uf791\uf093\udf95\uf697ﺙ鍊\ue69d", num));
				IL_00A0:
				goto IL_0061;
				IL_00E3:
				if (true)
				{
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
					break;
				}
			}
		}

		/// <summary>
		/// Gets or sets the value of the first selected item in the list.
		/// </summary>
		/// <value>The selected value.</value>
		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060005CA RID: 1482 RVA: 0x00096008 File Offset: 0x00095008
		// (set) Token: 0x060005CB RID: 1483 RVA: 0x0009605C File Offset: 0x0009505C
		public string SelectedValue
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
				PdfListFieldItem pdfListFieldItem = this.ᜀ[this.ᜁ];
				return pdfListFieldItem.Value;
			}
			set
			{
				int num = 10;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 2:
					{
						PdfListFieldItem pdfListFieldItem;
						pdfListFieldItem.Value = value;
						num2 = 0;
						continue;
					}
					case 3:
					{
						PdfListFieldItem pdfListFieldItem;
						if (pdfListFieldItem.Value != value)
						{
							if (true)
							{
							}
							num2 = 2;
							continue;
						}
						return;
					}
					case 4:
						goto IL_0038;
					}
					if (value == null)
					{
						num2 = 4;
					}
					else
					{
						PdfListFieldItem pdfListFieldItem = this.ᜀ[this.ᜁ];
						num2 = 3;
					}
				}
				for (;;)
				{
					IL_0038:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_00A5;
					}
				}
				IL_00A5:
				if (false)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\udb87\uef89\ue08b\ueb8d\uf38f\ue691\uf193\uf295캗ﮙ\uf09b\ueb9d얟", num));
			}
		}

		/// <summary>
		/// Gets the first selected item in the list.
		/// </summary>
		/// <value>The selected item.</value>
		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x00096128 File Offset: 0x00095128
		public PdfListFieldItem SelectedItem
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
				return this.ᜀ[this.ᜁ];
			}
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x00096174 File Offset: 0x00095174
		internal override void Draw()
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
			base.Draw();
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x000961B8 File Offset: 0x000951B8
		protected override void Initialize()
		{
			int num = 12;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			base.Initialize();
			base.Dictionary.ᜁ(PdfNamedAction.b("첉\ud88b", num), new spr\u2017(PdfNamedAction.b("즉\ue48b", num)));
		}

		// Token: 0x04000598 RID: 1432
		private byte \u25D9\u00AB\u0092\u0086;

		// Token: 0x04000599 RID: 1433
		private new PdfListFieldItemCollection ᜀ;

		// Token: 0x0400059A RID: 1434
		private new int ᜁ = -1;
	}
}
