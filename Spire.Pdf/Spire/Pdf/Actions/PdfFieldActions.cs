using System;

namespace Spire.Pdf.Actions
{
	/// <summary>
	/// Represents actions to be performed as response to field events. 
	/// </summary>
	// Token: 0x02000F8B RID: 3979
	public class PdfFieldActions : sprℓ
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="annotationActrions">The annotation actions.</param>
		// Token: 0x06007596 RID: 30102 RVA: 0x005F06C8 File Offset: 0x005EF6C8
		public PdfFieldActions(PdfAnnotationActions annotationActions)
		{
			int num = 15;
			this.ᜁ = new spr\u1C3E();
			base..ctor();
			if (annotationActions == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uec8c\ue18eﾐﲒ\ue194\uf696\ued98\uf29a\uf29c\uf19e\ue0a0삢톤캦욨얪\udeac", num));
			}
			this.ᜀ = annotationActions;
		}

		/// <summary>
		/// Gets or sets the JavaScript action to be performed when the user types a keystroke 
		/// into a text field or combo box or modifies the selection in a scrollable list box. 
		/// This action can check the keystroke for validity and reject or modify it.
		/// </summary>
		/// <value>A  object specifying the action to be executed when the user types a keystroke.</value>
		// Token: 0x17000C68 RID: 3176
		// (get) Token: 0x06007597 RID: 30103 RVA: 0x005F0710 File Offset: 0x005EF710
		// (set) Token: 0x06007598 RID: 30104 RVA: 0x005F0754 File Offset: 0x005EF754
		public PdfJavaScriptAction KeyPressed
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
				int num = 17;
				for (;;)
				{
					IL_0009:
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							this.ᜂ = value;
							this.ᜁ.ᜀ(PdfNamedAction.b("쒎", num), this.ᜂ);
							num2 = 1;
							continue;
						case 1:
							return;
						}
						if (true)
						{
						}
						if (this.ᜂ == value)
						{
							return;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0009;
						default:
							if (false)
							{
							}
							num2 = 0;
							break;
						}
					}
				}
			}
		}

		/// <summary>
		/// Gets or sets the JavaScript action to be performed before the field is formatted 
		/// to display its current value.
		/// </summary>
		/// <value>A  object specifying the action to be executed for formating the field value.</value>
		// Token: 0x17000C69 RID: 3177
		// (get) Token: 0x06007599 RID: 30105 RVA: 0x005F07FC File Offset: 0x005EF7FC
		// (set) Token: 0x0600759A RID: 30106 RVA: 0x005F0840 File Offset: 0x005EF840
		public PdfJavaScriptAction Format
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
				int num = 17;
				for (;;)
				{
					IL_0009:
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 1:
							this.ᜃ = value;
							this.ᜁ.ᜀ(PdfNamedAction.b("즎", num), this.ᜃ);
							if (true)
							{
							}
							num2 = 2;
							continue;
						case 2:
							return;
						}
						if (this.ᜃ == value)
						{
							return;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0009;
						default:
							if (false)
							{
							}
							num2 = 1;
							break;
						}
					}
				}
			}
		}

		/// <summary>
		/// Gets or sets the JavaScript action to be performed
		/// This action can check the new value for validity.
		/// </summary>
		/// <value>A  object specifying the action to be executed for validating the field value.</value>
		// Token: 0x17000C6A RID: 3178
		// (get) Token: 0x0600759B RID: 30107 RVA: 0x005F08E8 File Offset: 0x005EF8E8
		// (set) Token: 0x0600759C RID: 30108 RVA: 0x005F092C File Offset: 0x005EF92C
		public PdfJavaScriptAction Validate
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
				int num = 4;
				for (;;)
				{
					IL_0009:
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							this.ᜄ = value;
							this.ᜁ.ᜀ(PdfNamedAction.b("풁", num), this.ᜄ);
							num2 = 1;
							continue;
						case 1:
							return;
						}
						if (true)
						{
						}
						if (this.ᜄ == value)
						{
							return;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0009;
						default:
							if (false)
							{
							}
							num2 = 0;
							break;
						}
					}
				}
			}
		}

		/// <summary>
		/// Gets or sets the JavaScript action to be performed to recalculate the value 
		/// of this field when that of another field changes.
		/// </summary>
		/// <value>A  object specifying the action to be executed for calculating the field value.</value>
		// Token: 0x17000C6B RID: 3179
		// (get) Token: 0x0600759D RID: 30109 RVA: 0x005F09D4 File Offset: 0x005EF9D4
		// (set) Token: 0x0600759E RID: 30110 RVA: 0x005F0A18 File Offset: 0x005EFA18
		public PdfJavaScriptAction Calculate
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
				int num = 7;
				for (;;)
				{
					IL_0009:
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							this.ᜅ = value;
							this.ᜁ.ᜀ(PdfNamedAction.b("욄", num), this.ᜅ);
							num2 = 2;
							continue;
						case 2:
							return;
						}
						if (this.ᜅ == value)
						{
							return;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0009;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num2 = 0;
							break;
						}
					}
				}
			}
		}

		// Token: 0x17000C6C RID: 3180
		// (get) Token: 0x0600759F RID: 30111 RVA: 0x005F0AC0 File Offset: 0x005EFAC0
		// (set) Token: 0x060075A0 RID: 30112 RVA: 0x005F0B08 File Offset: 0x005EFB08
		public PdfAction MouseEnter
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
				return this.ᜀ.MouseEnter;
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
				this.ᜀ.MouseEnter = value;
			}
		}

		// Token: 0x17000C6D RID: 3181
		// (get) Token: 0x060075A1 RID: 30113 RVA: 0x005F0B50 File Offset: 0x005EFB50
		// (set) Token: 0x060075A2 RID: 30114 RVA: 0x005F0B98 File Offset: 0x005EFB98
		public PdfAction MouseLeave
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
				return this.ᜀ.MouseLeave;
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
				this.ᜀ.MouseLeave = value;
			}
		}

		/// <summary>
		/// Gets or sets the action to be performed when the mouse button is released 
		/// inside the fields area.
		/// </summary>
		/// <value>A  descendant specifying the action to be executed when the mouse button is released inside the field's area.</value>
		// Token: 0x17000C6E RID: 3182
		// (get) Token: 0x060075A3 RID: 30115 RVA: 0x005F0BE0 File Offset: 0x005EFBE0
		// (set) Token: 0x060075A4 RID: 30116 RVA: 0x005F0C28 File Offset: 0x005EFC28
		public PdfAction MouseUp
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
				return this.ᜀ.MouseUp;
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
				this.ᜀ.MouseUp = value;
			}
		}

		/// <summary>
		/// Gets or sets the action to be performed when the mouse button is pressed inside the 
		/// fields area.
		/// </summary>
		/// <value>A  descendant specifying the action to be executed when the mouse button is pressed inside the field's area.</value>
		// Token: 0x17000C6F RID: 3183
		// (get) Token: 0x060075A5 RID: 30117 RVA: 0x005F0C70 File Offset: 0x005EFC70
		// (set) Token: 0x060075A6 RID: 30118 RVA: 0x005F0CB8 File Offset: 0x005EFCB8
		public PdfAction MouseDown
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
				return this.ᜀ.MouseDown;
			}
			set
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
				this.ᜀ.MouseDown = value;
			}
		}

		/// <summary>
		/// Gets or sets the action to be performed when the field receives the 
		/// input focus.
		/// </summary>
		/// <value>A  descendant specifying the action to be executed when the field receives the input focus.</value>
		// Token: 0x17000C70 RID: 3184
		// (get) Token: 0x060075A7 RID: 30119 RVA: 0x005F0D00 File Offset: 0x005EFD00
		// (set) Token: 0x060075A8 RID: 30120 RVA: 0x005F0D48 File Offset: 0x005EFD48
		public PdfAction GotFocus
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
				return this.ᜀ.GotFocus;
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
				this.ᜀ.GotFocus = value;
			}
		}

		/// <summary>
		/// Gets or sets the action to be performed when the field loses the 
		/// input focus.
		/// </summary>
		/// <value>A  descendant specifying the action to be executed when the field losts the input focus.</value>
		// Token: 0x17000C71 RID: 3185
		// (get) Token: 0x060075A9 RID: 30121 RVA: 0x005F0D90 File Offset: 0x005EFD90
		// (set) Token: 0x060075AA RID: 30122 RVA: 0x005F0DD8 File Offset: 0x005EFDD8
		public PdfAction LostFocus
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
				return this.ᜀ.LostFocus;
			}
			set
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
				this.ᜀ.LostFocus = value;
			}
		}

		/// <summary>
		/// Gets the element.
		/// </summary>
		/// <value></value>
		// Token: 0x17000C72 RID: 3186
		// (get) Token: 0x060075AB RID: 30123 RVA: 0x005F0E20 File Offset: 0x005EFE20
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
				return this.ᜁ;
			}
		}

		// Token: 0x0400616C RID: 24940
		private PdfAnnotationActions ᜀ;

		// Token: 0x0400616D RID: 24941
		private byte[] \u25D8\u0092\u008B\u00AE;

		// Token: 0x0400616E RID: 24942
		private spr\u1C3E ᜁ;

		// Token: 0x0400616F RID: 24943
		private PdfJavaScriptAction ᜂ;

		// Token: 0x04006170 RID: 24944
		private PdfJavaScriptAction ᜃ;

		// Token: 0x04006171 RID: 24945
		private long \u25D9\u0089\u00AD\u0083;

		// Token: 0x04006172 RID: 24946
		private PdfJavaScriptAction ᜄ;

		// Token: 0x04006173 RID: 24947
		private int \u25D9\u0095\u008D\u0097;

		// Token: 0x04006174 RID: 24948
		private PdfJavaScriptAction ᜅ;
	}
}
