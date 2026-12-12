using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Annotations.Appearance;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents a base class for file attachment annotation. 
	/// </summary>
	// Token: 0x020000B9 RID: 185
	public abstract class PdfFileAnnotation : PdfAnnotation
	{
		/// <summary>
		/// Gets or sets file name of the annotation.
		/// </summary>
		// Token: 0x170001ED RID: 493
		// (get) Token: 0x0600069B RID: 1691
		// (set) Token: 0x0600069C RID: 1692
		public abstract string FileName { get; set; }

		/// <summary>
		/// Gets or sets appearance of the annotation.
		/// </summary>
		// Token: 0x170001EE RID: 494
		// (get) Token: 0x0600069D RID: 1693 RVA: 0x0009D4A4 File Offset: 0x0009C4A4
		// (set) Token: 0x0600069E RID: 1694 RVA: 0x0009D52C File Offset: 0x0009C52C
		public PdfAppearance Appearance
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						IL_0034:
						this.ᜀ = new PdfAppearance(this);
						num = 1;
						continue;
					case 1:
						goto IL_004C;
					}
					if (true)
					{
					}
					if (this.ᜀ == null)
					{
						num = 0;
						continue;
					}
					IL_004C:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0034;
					default:
						goto IL_0062;
					}
				}
				IL_0062:
				if (false)
				{
				}
				return this.ᜀ;
			}
			set
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_0048;
					case 2:
						IL_0035:
						this.ᜀ = value;
						num = 1;
						continue;
					}
					if (true)
					{
					}
					if (this.ᜀ != value)
					{
						num = 2;
						continue;
					}
					IL_0048:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0035;
					default:
						goto IL_005E;
					}
				}
				IL_005E:
				if (false)
				{
				}
			}
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x0009D5A8 File Offset: 0x0009C5A8
		protected PdfFileAnnotation()
		{
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x0009D5BC File Offset: 0x0009C5BC
		protected PdfFileAnnotation(RectangleF rectangle)
			: base(rectangle)
		{
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x0009D5D0 File Offset: 0x0009C5D0
		protected override void Save()
		{
			int num = 11;
			for (;;)
			{
				base.Save();
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						base.Dictionary.ᜀ(PdfNamedAction.b("좈\udb8a", num), this.ᜀ);
						num2 = 4;
						continue;
					case 1:
						if (this.ᜀ != null)
						{
							num2 = 3;
							continue;
						}
						return;
					case 2:
						if (true)
						{
						}
						if (this.ᜀ.Normal != null)
						{
							num2 = 0;
							continue;
						}
						return;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							num2 = 2;
							continue;
						}
						break;
					case 4:
						return;
					}
					break;
				}
			}
		}

		// Token: 0x04000633 RID: 1587
		private byte \u2593\u00AC\u00A4\u00A5;

		// Token: 0x04000634 RID: 1588
		private string \u25D9\u0084\u00AE\u009E;

		// Token: 0x04000635 RID: 1589
		private bool \u25D9\u00B0\u00A2\u00A8;

		// Token: 0x04000636 RID: 1590
		private bool \u2609\u009A\u0099\u0086;

		// Token: 0x04000637 RID: 1591
		private float[] \u2609\u00AC\u0098\u008D;

		// Token: 0x04000638 RID: 1592
		private bool[] \u2609\u00AF\u0085\u009D;

		// Token: 0x04000639 RID: 1593
		private new PdfAppearance ᜀ;
	}
}
