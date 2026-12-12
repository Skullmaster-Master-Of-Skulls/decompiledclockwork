using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Functions
{
	/// <summary>
	/// Implements the base class for all functions.
	/// </summary>
	// Token: 0x02000A7F RID: 2687
	public abstract class PdfFunction : sprℓ
	{
		// Token: 0x06005451 RID: 21585 RVA: 0x0043B158 File Offset: 0x0043A158
		internal PdfFunction(spr\u1C3E A_0)
		{
			this.ᜀ = A_0;
		}

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x06005452 RID: 21586 RVA: 0x0043B174 File Offset: 0x0043A174
		// (set) Token: 0x06005453 RID: 21587 RVA: 0x0043B1D8 File Offset: 0x0043A1D8
		internal spr\u2077 Domain
		{
			get
			{
				int num = 7;
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜀ.ᜈ(PdfNamedAction.b("솄\ue886\ue488\uea8a\ue48c\ue18e", num)) as spr\u2077;
			}
			set
			{
				int num = 0;
				if (value == null)
				{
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
						throw new ArgumentNullException(PdfNamedAction.b("㩽\uef7f\uef81\ue583\uef85\ue687", num));
					}
				}
				this.ᜀ.ᜁ(PdfNamedAction.b("㩽\uef7f\uef81\ue583\uef85\ue687", num), value);
			}
		}

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x06005454 RID: 21588 RVA: 0x0043B250 File Offset: 0x0043A250
		// (set) Token: 0x06005455 RID: 21589 RVA: 0x0043B2B4 File Offset: 0x0043A2B4
		internal spr\u2077 Range
		{
			get
			{
				int num = 19;
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return this.ᜀ.ᜈ(PdfNamedAction.b("쎐\uf292ﮔ\uf096ﲘ", num)) as spr\u2077;
			}
			set
			{
				int num = 0;
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜀ.ᜁ(PdfNamedAction.b("ⱽ\ue17f\uec81\ue383\ue385", num), value);
			}
		}

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x06005456 RID: 21590 RVA: 0x0043B314 File Offset: 0x0043A314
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
				return this.ᜀ;
			}
		}

		/// <summary>
		/// Gets the element.
		/// </summary>
		/// <value></value>
		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x06005457 RID: 21591 RVA: 0x0043B358 File Offset: 0x0043A358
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
				return this.ᜀ;
			}
		}

		// Token: 0x04003C3B RID: 15419
		private long \u2609\u00A8\u0086\u008E;

		// Token: 0x04003C3C RID: 15420
		private spr\u1C3E ᜀ;
	}
}
