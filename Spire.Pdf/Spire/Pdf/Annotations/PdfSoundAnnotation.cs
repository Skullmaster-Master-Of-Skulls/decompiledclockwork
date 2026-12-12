using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.General;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents the sound annotation.
	/// </summary>
	// Token: 0x020000C6 RID: 198
	public class PdfSoundAnnotation : PdfFileAnnotation
	{
		/// <summary>
		/// Gets or sets the icon to be used in displaying the annotation.
		/// </summary>
		/// <value>The  enumeration member specifying the icon for the annotation.</value>
		// Token: 0x1700021C RID: 540
		// (get) Token: 0x0600071E RID: 1822 RVA: 0x000A0F14 File Offset: 0x0009FF14
		// (set) Token: 0x0600071F RID: 1823 RVA: 0x000A0F58 File Offset: 0x0009FF58
		public PdfSoundIcon Icon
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
			set
			{
				int num = 6;
				int num2 = 0;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						switch (num2)
						{
						case 1:
							goto IL_0064;
						case 2:
							return;
						}
						if (this.ᜀ != value)
						{
							num2 = 1;
							continue;
						}
						return;
					}
					IL_0064:
					this.ᜀ = value;
					base.Dictionary.ᜀ(PdfNamedAction.b("쪃\ue785\ue587\uef89", num), this.ᜀ.ToString());
					num2 = 2;
				}
			}
		}

		/// <summary>
		/// Gets or sets the sound.
		/// </summary>
		/// <value>The  object specified a sound for the annotation.</value>
		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000720 RID: 1824 RVA: 0x000A1008 File Offset: 0x000A0008
		// (set) Token: 0x06000721 RID: 1825 RVA: 0x000A104C File Offset: 0x000A004C
		public PdfSound Sound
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
			set
			{
				int num = 12;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0071:
					num2 = 1;
					break;
				default:
					if (false)
					{
					}
					num2 = 3;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						if (value != this.ᜁ)
						{
							num2 = 4;
							continue;
						}
						return;
					case 2:
						goto IL_0054;
					case 4:
						if (true)
						{
						}
						this.ᜁ = value;
						num2 = 0;
						continue;
					}
					if (value != null)
					{
						goto IL_0071;
					}
					num2 = 2;
				}
				IL_0054:
				throw new ArgumentNullException(PdfNamedAction.b("\ud989\ue38bﮍﺏ\uf691", num));
			}
		}

		/// <value>The string specifies the file name of the sound annotation.</value>
		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000722 RID: 1826 RVA: 0x000A1104 File Offset: 0x000A0104
		// (set) Token: 0x06000723 RID: 1827 RVA: 0x000A114C File Offset: 0x000A014C
		public override string FileName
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
				return this.ᜁ.FileName;
			}
			set
			{
				int num = 8;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00BD:
					this.ᜁ.FileName = value;
					num2 = 0;
					break;
				default:
					if (false)
					{
					}
					num2 = 6;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00D4;
					case 1:
						goto IL_00F7;
					case 2:
						goto IL_0089;
					case 3:
						if (this.ᜁ.FileName != value)
						{
							num2 = 2;
							continue;
						}
						return;
					case 4:
						goto IL_0064;
					case 5:
						if (value.Length == 0)
						{
							num2 = 1;
							continue;
						}
						num2 = 3;
						continue;
					}
					if (true)
					{
					}
					if (value == null)
					{
						num2 = 4;
					}
					else
					{
						num2 = 5;
					}
				}
				IL_0064:
				throw new ArgumentNullException(PdfNamedAction.b("삅\ue187\ue689\ue98b삍\uf18fﾑ\uf193", num));
				IL_0089:
				goto IL_00BD;
				IL_00D4:
				return;
				IL_00F7:
				throw new ArgumentException(PdfNamedAction.b("삅\ue187\ue689\ue98b삍\uf18fﾑ\uf193뚕ﮗﮙ\uf29b뺝캟춡킣蚥쪧쾩貫쮭\uddaf슱삳쾵", num));
			}
		}

		/// <param name="rectangle">RectangleF structure that specifies the bounds of the annotation.</param>
		/// <param name="fileName">The string specifies the file name of the sound annotation.</param>
		// Token: 0x06000724 RID: 1828 RVA: 0x000A1254 File Offset: 0x000A0254
		public PdfSoundAnnotation(RectangleF rectangle, string fileName)
		{
			int num = 14;
			base..ctor(rectangle);
			if (fileName == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uea8b\ue78dﲏ\uf791\uda93\uf795\uf597ﾙ", num));
			}
			this.ᜁ = new PdfSound(fileName);
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x000A1298 File Offset: 0x000A0298
		protected override void Initialize()
		{
			int num = 17;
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
			base.Dictionary.ᜁ(PdfNamedAction.b("\udc8e\ue490\uf192\ue194\uee96\ue998ﺚ", num), new spr\u2017(PdfNamedAction.b("\udc8eﺐ\ue692ﮔ\uf396", num)));
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x000A1310 File Offset: 0x000A0310
		protected override void Save()
		{
			int num = 11;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			base.Save();
			base.Dictionary.ᜁ(PdfNamedAction.b("\uda88\ue48a\uf88c\ue18e\uf590", num), new spr\u1736(this.ᜁ));
		}

		// Token: 0x0400068A RID: 1674
		private long \u25D8\u0094\u00AB\u00A0;

		// Token: 0x0400068B RID: 1675
		private new PdfSoundIcon ᜀ;

		// Token: 0x0400068C RID: 1676
		private new PdfSound ᜁ;
	}
}
