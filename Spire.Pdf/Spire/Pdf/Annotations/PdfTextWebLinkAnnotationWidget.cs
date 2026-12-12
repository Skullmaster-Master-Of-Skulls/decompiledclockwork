using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents the loaded text web link annotation class.
	/// </summary>
	// Token: 0x020000BE RID: 190
	public class PdfTextWebLinkAnnotationWidget : PdfAnnotationWidget
	{
		/// <summary>
		/// Gets or sets the Url.
		/// </summary>
		// Token: 0x17000200 RID: 512
		// (get) Token: 0x060006CF RID: 1743 RVA: 0x0009EC10 File Offset: 0x0009DC10
		// (set) Token: 0x060006D0 RID: 1744 RVA: 0x0009EC54 File Offset: 0x0009DC54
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
				return this.ᜀ();
			}
			set
			{
				int num = 16;
				for (;;)
				{
					this.ᜁ = value;
					if (true)
					{
					}
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							spr\u1C3E spr_u1C3E = this.ᜀ.ᜄ(base.Dictionary.ᜈ(PdfNamedAction.b("쾍", num))) as spr\u1C3E;
							spr_u1C3E.ᜂ(PdfNamedAction.b("\udb8d슏\udb91", num), this.ᜁ);
							base.Dictionary.\u1718();
							num2 = 2;
							continue;
						}
						case 1:
							IL_003E:
							if (base.Dictionary.ᜆ(PdfNamedAction.b("쾍", num)))
							{
								num2 = 0;
								continue;
							}
							goto IL_00BF;
						case 2:
							goto IL_00BF;
						}
						break;
						IL_00BF:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_003E;
						default:
							goto IL_00D5;
						}
					}
				}
				IL_00D5:
				if (false)
				{
				}
			}
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x0009ED3C File Offset: 0x0009DD3C
		private new string ᜀ()
		{
			int num = 4;
			string text;
			for (;;)
			{
				text = string.Empty;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						IL_0035:
						if (base.Dictionary.ᜆ(PdfNamedAction.b("쎁", num)))
						{
							num2 = 1;
							continue;
						}
						goto IL_00B7;
					case 1:
					{
						spr\u1C3E spr_u1C3E = this.ᜀ.ᜄ(base.Dictionary.ᜈ(PdfNamedAction.b("쎁", num))) as spr\u1C3E;
						sprᡧ sprᡧ = spr_u1C3E.ᜈ(PdfNamedAction.b("힁횃쾅", num)) as sprᡧ;
						text = sprᡧ.ᜋ().ToString();
						num2 = 2;
						continue;
					}
					case 2:
						goto IL_00B7;
					}
					break;
					IL_00B7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0035;
					default:
						goto IL_00CD;
					}
				}
			}
			IL_00CD:
			if (true)
			{
			}
			if (false)
			{
			}
			return text;
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x0009EE28 File Offset: 0x0009DE28
		internal PdfTextWebLinkAnnotationWidget(spr\u1C3E A_0, spr\u202B A_1, string A_2)
		{
			int num = 9;
			base..ctor(A_0, A_1);
			if (A_2 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uf386\uec88\uf38a歷", num));
			}
			base.Dictionary = A_0;
			this.ᜀ = A_1;
		}

		// Token: 0x04000658 RID: 1624
		private new spr\u202B ᜀ;

		// Token: 0x04000659 RID: 1625
		private long[] \u2609\u0088\u0092\u007F;

		// Token: 0x0400065A RID: 1626
		private string \u2609\u00A0\u00A8\u00A4;

		// Token: 0x0400065B RID: 1627
		private new string ᜁ;
	}
}
