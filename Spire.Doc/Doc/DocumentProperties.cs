using System;
using Spire.Doc.Documents;

namespace Spire.Doc
{
	// Token: 0x020000F4 RID: 244
	public class DocumentProperties
	{
		/// <summary>
		/// Specifies whether to apply shading on form fields.
		/// </summary>
		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060005F6 RID: 1526 RVA: 0x00040A0C File Offset: 0x0003FA0C
		// (set) Token: 0x060005F7 RID: 1527 RVA: 0x00040A54 File Offset: 0x0003FA54
		public bool FormFieldShading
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
				return this.ᜀ.ᜄ();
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
				this.ᜀ.ᜁ(value);
			}
		}

		/// <summary>
		/// Gets the document version.
		/// </summary>
		/// <value>The version.</value>
		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x00040A9C File Offset: 0x0003FA9C
		public DocumentVersion Version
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
				return this.ᜁ;
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060005F9 RID: 1529 RVA: 0x00040AE0 File Offset: 0x0003FAE0
		internal Hyphenation Hyphenation
		{
			get
			{
				int num = 1;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						switch (num)
						{
						case 0:
							goto IL_0075;
						case 2:
							goto IL_0054;
						}
						if (this.ᜂ == null)
						{
							num = 2;
							continue;
						}
						goto IL_0077;
					}
					IL_0054:
					this.ᜂ = new Hyphenation(this.ᜀ);
					if (true)
					{
					}
					num = 0;
				}
				IL_0075:
				IL_0077:
				return this.ᜂ;
			}
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x00040B6C File Offset: 0x0003FB6C
		internal DocumentProperties(spr\u202E A_0)
		{
			this.ᜀ = A_0;
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x00040B88 File Offset: 0x0003FB88
		internal void ᜀ(DocumentVersion A_0)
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
			this.ᜁ = A_0;
		}

		// Token: 0x04000D8E RID: 3470
		private spr\u202E ᜀ;

		// Token: 0x04000D8F RID: 3471
		private byte[] \u2460\u0089\u009A\u0089;

		// Token: 0x04000D90 RID: 3472
		private DocumentVersion ᜁ;

		// Token: 0x04000D91 RID: 3473
		private Hyphenation ᜂ;
	}
}
