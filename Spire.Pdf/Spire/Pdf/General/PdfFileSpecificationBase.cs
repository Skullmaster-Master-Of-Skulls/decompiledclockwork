using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General
{
	/// <summary>
	/// Represents base class for file specification objects.
	/// </summary>
	// Token: 0x020003D9 RID: 985
	public abstract class PdfFileSpecificationBase : sprℓ
	{
		/// <param name="fileName">Name of the file.</param>
		// Token: 0x0600175E RID: 5982 RVA: 0x001195B8 File Offset: 0x001185B8
		public PdfFileSpecificationBase(string fileName)
		{
			int num = 1;
			this.ᜀ = new spr\u1C3E();
			base..ctor();
			if (fileName == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\u197e\ue880\uef82\ue084즆\ue888\ue68a\ue88c", num));
			}
			this.Initialize();
		}

		/// <summary>
		/// Gets or sets the name of the file.
		/// </summary>
		/// <value>The name of the file.</value>
		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x0600175F RID: 5983
		// (set) Token: 0x06001760 RID: 5984
		public abstract string FileName { get; set; }

		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x06001761 RID: 5985 RVA: 0x00119600 File Offset: 0x00118600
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

		// Token: 0x06001762 RID: 5986 RVA: 0x00119644 File Offset: 0x00118644
		protected virtual void Initialize()
		{
			int num = 13;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜀ.ᜁ(PdfNamedAction.b("\udf8a\uf48cﾎ\uf490", num), new spr\u2017(PdfNamedAction.b("춊\ue48c\ue38e\uf490\ue092\ue594\uf296滛", num)));
			this.ᜀ.ᜁ(new sprỨ(this.ᜀ));
		}

		// Token: 0x06001763 RID: 5987
		protected abstract void Save();

		// Token: 0x06001764 RID: 5988 RVA: 0x001196CC File Offset: 0x001186CC
		protected string FormatFileName(string fileName, bool flag)
		{
			int num = 7;
			int num2 = 10;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					string text = PdfNamedAction.b("ꪄ", num) + text;
					num2 = 2;
					continue;
				}
				case 1:
				{
					string text = text.Remove(1, 1);
					num2 = 9;
					continue;
				}
				case 2:
				{
					string text;
					return text;
				}
				case 3:
				{
					string text;
					if (text.Substring(0, 1) != PdfNamedAction.b("ꪄ", num))
					{
						num2 = 8;
						continue;
					}
					return text;
				}
				case 4:
				{
					string text;
					if (text.Substring(0, 2) == PdfNamedAction.b("\ud984", num))
					{
						num2 = 1;
						continue;
					}
					goto IL_007F;
				}
				case 5:
					goto IL_00E8;
				case 6:
					goto IL_007A;
				case 7:
				{
					if (!flag)
					{
						goto IL_0137;
					}
					string text;
					return text;
				}
				case 8:
					num2 = 7;
					continue;
				case 9:
					goto IL_007F;
				case 11:
				{
					if (fileName.Length == 0)
					{
						num2 = 5;
						continue;
					}
					if (true)
					{
					}
					string text = fileName.Replace(PdfNamedAction.b("\ud984", num), PdfNamedAction.b("ꪄ", num));
					text = text.Replace(PdfNamedAction.b("뾄", num), string.Empty);
					num2 = 4;
					continue;
				}
				}
				if (fileName != null)
				{
					num2 = 11;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0137;
				default:
					if (false)
					{
					}
					num2 = 6;
					continue;
				}
				IL_007F:
				num2 = 3;
				continue;
				IL_0137:
				num2 = 0;
			}
			IL_007A:
			throw new ArgumentNullException(PdfNamedAction.b("\ue384\uee86\ue588\uee8a쎌\uee8eﲐ\uf692", num));
			IL_00E8:
			throw new ArgumentException(PdfNamedAction.b("\ue384\uee86\ue588\uee8a쎌\uee8eﲐ\uf692떔몖릘\ue89a\ue99c\ued9e좠춢스螦쪨쪪쎬辮\udfb0\udcb2솴鞶\udbb8\udeba鶼\udabe곀돂뇄뻆", num));
		}

		// Token: 0x06001765 RID: 5989 RVA: 0x001198B4 File Offset: 0x001188B4
		private void ᜀ(object A_0, spr\u2353 A_1)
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
			this.Save();
		}

		/// <summary>
		/// Gets the element.
		/// </summary>
		/// <value></value>
		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x06001766 RID: 5990 RVA: 0x001198F8 File Offset: 0x001188F8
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

		// Token: 0x04001777 RID: 6007
		private byte \u25D9\u0099\u00AD\u009B;

		// Token: 0x04001778 RID: 6008
		private bool[] \u2593\u00A0\u009F\u00A8;

		// Token: 0x04001779 RID: 6009
		private byte \u2460\u0099\u0099\u007F;

		// Token: 0x0400177A RID: 6010
		private string \u25D9\u00A3\u00AC\u0081;

		// Token: 0x0400177B RID: 6011
		private byte \u25D8\u00A6\u0090\u008B;

		// Token: 0x0400177C RID: 6012
		private spr\u1C3E ᜀ;
	}
}
