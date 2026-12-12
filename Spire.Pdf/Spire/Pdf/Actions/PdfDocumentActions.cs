using System;
using Spire.Pdf.Exceptions;

namespace Spire.Pdf.Actions
{
	/// <summary>
	/// Represents an action for the document.
	/// </summary>
	// Token: 0x02000F8A RID: 3978
	public class PdfDocumentActions : sprℓ
	{
		// Token: 0x06007588 RID: 30088 RVA: 0x005F0094 File Offset: 0x005EF094
		internal PdfDocumentActions(spr\u21D8 A_0)
		{
			int num = 16;
			this.ᜀ = new spr\u1C3E();
			base..ctor();
			if (A_0 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ued8d\uf18f\ue691\uf593歹\uf797ﶙ", num));
			}
			if (PdfNewDocument.ᜉ == PdfConformanceLevel.Pdf_A1B)
			{
				throw new PdfConformanceException(PdfNamedAction.b("쒍\uf18f\ue491\uf593\ue595ﮗ\ue899\uf59b\uee9d풟芡잣장욧誩슫솭쒯銱솳억\uddb7\udeb9鲻\udcbd릿\ue2c1냃껅귇\ueac9鳋諍雏\ufdd1闓\ue7d5\uf5d7飙ﳛ귝铟菡諣若觧飩裫", num));
			}
			this.ᜇ = A_0;
		}

		/// <summary>
		/// Gets or sets the action to execute when the document is opened. 
		/// </summary>
		/// <value>A  specifying the action to be executed when documents opens in the viewer. </value>
		// Token: 0x17000C61 RID: 3169
		// (get) Token: 0x06007589 RID: 30089 RVA: 0x005F00FC File Offset: 0x005EF0FC
		// (set) Token: 0x0600758A RID: 30090 RVA: 0x005F0140 File Offset: 0x005EF140
		public PdfAction AfterOpenAction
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
					IL_0009:
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							return;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0009;
							default:
								if (false)
								{
								}
								this.ᜁ = value;
								spr\u1C3E.ᜀ(this.ᜇ, PdfNamedAction.b("ㅽ\uf07f\ue781\uea83입\ueb87ﺉ\ue58b\ue18dﺏ", num), this.ᜁ);
								num2 = 0;
								continue;
							}
							break;
						}
						if (true)
						{
						}
						if (value == this.ᜁ)
						{
							return;
						}
						num2 = 2;
					}
				}
			}
		}

		/// <summary>
		/// Gets or sets the action to be performed before the document is closed.
		/// </summary>
		/// <value>A  object specifying the action to be executed before the document is closed. </value>
		// Token: 0x17000C62 RID: 3170
		// (get) Token: 0x0600758B RID: 30091 RVA: 0x005F01E8 File Offset: 0x005EF1E8
		// (set) Token: 0x0600758C RID: 30092 RVA: 0x005F022C File Offset: 0x005EF22C
		public PdfJavaScriptAction BeforeCloseAction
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
				return this.ᜂ;
			}
			set
			{
				int num = 12;
				for (;;)
				{
					IL_0009:
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0009;
							default:
								if (false)
								{
								}
								this.ᜂ = value;
								this.ᜀ.ᜀ(PdfNamedAction.b("\udd89쾋", num), this.ᜂ);
								if (true)
								{
								}
								num2 = 2;
								continue;
							}
							break;
						case 2:
							return;
						}
						if (value == this.ᜂ)
						{
							return;
						}
						num2 = 1;
					}
				}
			}
		}

		/// <summary>
		/// Gets or sets the java script action to be performed before the document is saved.
		/// </summary>
		/// <value>A  object specifying the action to be executed before the document is saved. </value>
		// Token: 0x17000C63 RID: 3171
		// (get) Token: 0x0600758D RID: 30093 RVA: 0x005F02D4 File Offset: 0x005EF2D4
		// (set) Token: 0x0600758E RID: 30094 RVA: 0x005F0318 File Offset: 0x005EF318
		public PdfJavaScriptAction BeforeSaveAction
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
			set
			{
				int num = 11;
				for (;;)
				{
					IL_0009:
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 1:
							return;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0009;
							default:
								if (false)
								{
								}
								this.ᜃ = value;
								this.ᜀ.ᜀ(PdfNamedAction.b("\ude88\ud88a", num), this.ᜃ);
								num2 = 1;
								continue;
							}
							break;
						}
						if (true)
						{
						}
						if (value == this.ᜃ)
						{
							return;
						}
						num2 = 2;
					}
				}
			}
		}

		/// <summary>
		/// Gets or sets the jave script action to be performed after the document is saved.
		/// </summary>
		/// <value>A  object specifying the action to be executed after the document is saved.</value>
		// Token: 0x17000C64 RID: 3172
		// (get) Token: 0x0600758F RID: 30095 RVA: 0x005F03C0 File Offset: 0x005EF3C0
		// (set) Token: 0x06007590 RID: 30096 RVA: 0x005F0404 File Offset: 0x005EF404
		public PdfJavaScriptAction AfterSaveAction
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
				int num = 1;
				for (;;)
				{
					IL_0009:
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0009;
							default:
								if (true)
								{
								}
								if (false)
								{
								}
								this.ᜄ = value;
								this.ᜀ.ᜀ(PdfNamedAction.b("㭾튀", num), this.ᜄ);
								num2 = 2;
								continue;
							}
							break;
						case 2:
							return;
						}
						if (value == this.ᜄ)
						{
							return;
						}
						num2 = 1;
					}
				}
			}
		}

		/// <summary>
		/// Gets or sets the action to be performed before the document is printed.
		/// </summary>
		/// <value>A  object specifying the action to be executed before the document is printed. </value>
		// Token: 0x17000C65 RID: 3173
		// (get) Token: 0x06007591 RID: 30097 RVA: 0x005F04AC File Offset: 0x005EF4AC
		// (set) Token: 0x06007592 RID: 30098 RVA: 0x005F04F0 File Offset: 0x005EF4F0
		public PdfJavaScriptAction BeforePrintAction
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
				int num = 10;
				for (;;)
				{
					IL_0009:
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							return;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0009;
							default:
								if (false)
								{
								}
								this.ᜅ = value;
								this.ᜀ.ᜀ(PdfNamedAction.b("\udf87\uda89", num), this.ᜅ);
								if (true)
								{
								}
								num2 = 0;
								continue;
							}
							break;
						}
						if (value == this.ᜅ)
						{
							return;
						}
						num2 = 2;
					}
				}
			}
		}

		/// <summary>
		/// Gets or sets the action to be performed after the document is printed.
		/// </summary>
		/// <value>A  object specifying the action to be executed after the document is printed. .</value>
		// Token: 0x17000C66 RID: 3174
		// (get) Token: 0x06007593 RID: 30099 RVA: 0x005F0598 File Offset: 0x005EF598
		// (set) Token: 0x06007594 RID: 30100 RVA: 0x005F05DC File Offset: 0x005EF5DC
		public PdfJavaScriptAction AfterPrintAction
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
				return this.ᜆ;
			}
			set
			{
				int num = 19;
				for (;;)
				{
					IL_0009:
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							return;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0009;
							default:
								if (false)
								{
								}
								this.ᜆ = value;
								this.ᜀ.ᜀ(PdfNamedAction.b("햐쎒", num), this.ᜆ);
								num2 = 0;
								continue;
							}
							break;
						}
						if (true)
						{
						}
						if (value == this.ᜆ)
						{
							return;
						}
						num2 = 2;
					}
				}
			}
		}

		/// <summary>
		/// Gets the element.
		/// </summary>
		/// <value></value>
		// Token: 0x17000C67 RID: 3175
		// (get) Token: 0x06007595 RID: 30101 RVA: 0x005F0684 File Offset: 0x005EF684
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

		// Token: 0x04006162 RID: 24930
		private spr\u1C3E ᜀ;

		// Token: 0x04006163 RID: 24931
		private float[] \u25D9\u0082\u00B0\u0088;

		// Token: 0x04006164 RID: 24932
		private PdfAction ᜁ;

		// Token: 0x04006165 RID: 24933
		private PdfJavaScriptAction ᜂ;

		// Token: 0x04006166 RID: 24934
		private PdfJavaScriptAction ᜃ;

		// Token: 0x04006167 RID: 24935
		private PdfJavaScriptAction ᜄ;

		// Token: 0x04006168 RID: 24936
		private string \u25D8\u008D\u0090\u008A;

		// Token: 0x04006169 RID: 24937
		private PdfJavaScriptAction ᜅ;

		// Token: 0x0400616A RID: 24938
		private PdfJavaScriptAction ᜆ;

		// Token: 0x0400616B RID: 24939
		private spr\u21D8 ᜇ;
	}
}
