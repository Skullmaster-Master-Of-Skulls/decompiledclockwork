using System;
using System.Drawing;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents the loaded unique resource identifier annotation class.
	/// </summary>
	// Token: 0x020000C3 RID: 195
	public class PdfUriAnnotationWidget : PdfStyledAnnotationWidget
	{
		/// <summary>
		/// Gets or sets the unique resource identifier text of the annotation.
		/// </summary>
		// Token: 0x17000217 RID: 535
		// (get) Token: 0x0600070E RID: 1806 RVA: 0x000A07BC File Offset: 0x0009F7BC
		// (set) Token: 0x0600070F RID: 1807 RVA: 0x000A0800 File Offset: 0x0009F800
		public string Uri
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
				return this.ᜀ();
			}
			set
			{
				int num = 10;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						spr\u1C3E spr_u1C3E = this.ᜀ.ᜄ(base.Dictionary.ᜈ(PdfNamedAction.b("즇", num))) as spr\u1C3E;
						spr_u1C3E.ᜂ(PdfNamedAction.b("\udd87\ud889얋", num), this.ᜁ);
						base.Dictionary.\u1718();
						num2 = 2;
						continue;
					}
					case 1:
						goto IL_004B;
					case 2:
						goto IL_0144;
					case 3:
						if (base.Dictionary.ᜆ(PdfNamedAction.b("즇", num)))
						{
							num2 = 0;
							continue;
						}
						return;
					case 5:
						if (value.Length == 0)
						{
							num2 = 8;
							continue;
						}
						num2 = 6;
						continue;
					case 6:
						if (this.ᜁ != value)
						{
							num2 = 7;
							continue;
						}
						return;
					case 7:
						for (;;)
						{
							this.ᜁ = value;
							spr\u1C3E spr_u1C3E = base.Dictionary;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_007E;
							}
						}
						IL_007E:
						if (true)
						{
						}
						if (false)
						{
						}
						num2 = 3;
						continue;
					case 8:
						goto IL_0164;
					}
					if (value == null)
					{
						num2 = 1;
					}
					else
					{
						num2 = 5;
					}
				}
				IL_004B:
				throw new ArgumentNullException(PdfNamedAction.b("ﶇ\uf889\ue58b", num));
				IL_0144:
				return;
				IL_0164:
				throw new ArgumentException(PdfNamedAction.b("\udd87\uf889\ue58b꺍\uf38f\uf391望뚕\uf697\uf599\ue89b뺝슟잡蒣장욧誩즫쎭삯욱춳隵쮷캹캻ힽ꺿ꗁ", num));
			}
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x000A09A0 File Offset: 0x0009F9A0
		internal PdfUriAnnotationWidget(spr\u1C3E A_0, spr\u202B A_1, RectangleF A_2, string A_3)
		{
			int num = 12;
			base..ctor(A_0, A_1);
			if (A_3 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("ﺉ\ue98b\uf68d\ue48f", num));
			}
			base.Dictionary = A_0;
			this.ᜀ = A_1;
			base.Text = A_3;
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x000A09F0 File Offset: 0x0009F9F0
		private new string ᜀ()
		{
			int num = 12;
			string text;
			for (;;)
			{
				text = string.Empty;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						}
						goto Block_2;
					case 1:
					{
						spr\u1C3E spr_u1C3E = this.ᜀ.ᜄ(base.Dictionary.ᜈ(PdfNamedAction.b("쮉", num))) as spr\u1C3E;
						sprᡧ sprᡧ = spr_u1C3E.ᜈ(PdfNamedAction.b("\udf89\ude8b잍", num)) as sprᡧ;
						text = sprᡧ.ᜋ().ToString();
						num2 = 0;
						continue;
					}
					case 2:
						if (base.Dictionary.ᜆ(PdfNamedAction.b("쮉", num)))
						{
							num2 = 1;
							continue;
						}
						return text;
					}
					break;
				}
			}
			Block_2:
			if (true)
			{
			}
			if (false)
			{
			}
			return text;
		}

		// Token: 0x04000679 RID: 1657
		private int \u2460\u0086\u00AC\u0082;

		// Token: 0x0400067A RID: 1658
		private new spr\u202B ᜀ;

		// Token: 0x0400067B RID: 1659
		private bool \u25D8\u00A2\u0083\u00AF;

		// Token: 0x0400067C RID: 1660
		private long[] \u2609\u0098\u007F\u00A1;

		// Token: 0x0400067D RID: 1661
		private string[] \u2593\u00A3\u0090\u00A9;

		// Token: 0x0400067E RID: 1662
		private new string ᜁ;
	}
}
