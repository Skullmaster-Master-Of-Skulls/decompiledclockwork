using System;
using System.IO;

namespace Spire.Pdf.General.Render
{
	// Token: 0x02000034 RID: 52
	public class ImageRenderEventArgs : EventArgs
	{
		// Token: 0x060001C9 RID: 457 RVA: 0x0006A00C File Offset: 0x0006900C
		internal ImageRenderEventArgs(spr\u1DF1 A_0)
		{
			this.ᜃ = A_0.ᜈ();
			this.ᜂ = A_0.ᜇ();
			this.ᜄ = A_0.ᜌ();
			this.ᜁ = A_0.ᜎ();
			this.ᜀ = A_0.ᜆ();
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060001CA RID: 458 RVA: 0x0006A05C File Offset: 0x0006905C
		public string ImageFilter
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

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060001CB RID: 459 RVA: 0x0006A0A0 File Offset: 0x000690A0
		public string ColorSpace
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

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060001CC RID: 460 RVA: 0x0006A0E4 File Offset: 0x000690E4
		// (set) Token: 0x060001CD RID: 461 RVA: 0x0006A128 File Offset: 0x00069128
		public float Height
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
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜂ = value;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060001CE RID: 462 RVA: 0x0006A16C File Offset: 0x0006916C
		// (set) Token: 0x060001CF RID: 463 RVA: 0x0006A1B0 File Offset: 0x000691B0
		public Stream ImageStream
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
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜃ = value;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x0006A1F4 File Offset: 0x000691F4
		// (set) Token: 0x060001D1 RID: 465 RVA: 0x0006A238 File Offset: 0x00069238
		public float Width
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
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜄ = value;
			}
		}

		// Token: 0x0400022C RID: 556
		internal string ᜀ;

		// Token: 0x0400022D RID: 557
		internal string ᜁ;

		// Token: 0x0400022E RID: 558
		internal float ᜂ;

		// Token: 0x0400022F RID: 559
		private int[] \u2609\u00A6\u00AE\u00A2;

		// Token: 0x04000230 RID: 560
		internal Stream ᜃ;

		// Token: 0x04000231 RID: 561
		private bool[] \u25D9\u00A2\u0089\u0085;

		// Token: 0x04000232 RID: 562
		internal float ᜄ;
	}
}
