using System;
using System.Drawing;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.General;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents an attachment annotation.
	/// </summary>
	// Token: 0x020000D3 RID: 211
	public class PdfAttachmentAnnotation : PdfFileAnnotation
	{
		/// <summary>
		/// Gets or Sets attachment's icon.
		/// </summary>
		/// <value>A  enumeration member specifying the icon for the annotation when it is displayed in closed state.</value>
		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000733 RID: 1843 RVA: 0x000A1C18 File Offset: 0x000A0C18
		// (set) Token: 0x06000734 RID: 1844 RVA: 0x000A1C5C File Offset: 0x000A0C5C
		public PdfAttachmentIcon Icon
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
				int num = 3;
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜀ = value;
				base.Dictionary.ᜀ(PdfNamedAction.b("쾀\ue282\ue884\ue286", num), this.ᜀ.ToString());
			}
		}

		/// <value>A string value specifying the full path to the file to be embedded in the PDF file.</value>
		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000735 RID: 1845 RVA: 0x000A1CD0 File Offset: 0x000A0CD0
		// (set) Token: 0x06000736 RID: 1846 RVA: 0x000A1D18 File Offset: 0x000A0D18
		public override string FileName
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
				return this.ᜁ.FileName;
			}
			set
			{
				int num = 1;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_0043;
					case 2:
						this.ᜁ.FileName = value;
						num2 = 5;
						continue;
					case 3:
						if (!(this.ᜁ.FileName != value))
						{
							return;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00FD;
						default:
							if (false)
							{
							}
							num2 = 2;
							continue;
						}
						break;
					case 4:
						goto IL_00FD;
					case 5:
						goto IL_00C8;
					case 6:
						if (true)
						{
						}
						if (value.Length == 0)
						{
							num2 = 4;
							continue;
						}
						num2 = 3;
						continue;
					}
					if (value == null)
					{
						num2 = 1;
					}
					else
					{
						num2 = 6;
					}
				}
				IL_0043:
				throw new ArgumentNullException(PdfNamedAction.b("㥾\ue880\uef82\ue084즆\ue888\ue68a\ue88c", num));
				IL_00C8:
				return;
				IL_00FD:
				throw new ArgumentException(PdfNamedAction.b("㥾\ue880\uef82\ue084즆\ue888\ue68a\ue88c꾎\uf290\uf292ﮔ랖\uf798\uf49a\ue99c뾞쎠욢薤슦쒨\udbaa\ud9ac횮", num));
			}
		}

		/// <param name="rectangle">Bounds of the annotation.</param>
		/// <param name="fileName">A string value specifying the full path to the file to be embedded in the PDF file.</param>
		// Token: 0x06000737 RID: 1847 RVA: 0x000A1E24 File Offset: 0x000A0E24
		public PdfAttachmentAnnotation(RectangleF rectangle, string fileName)
		{
			int num = 9;
			base..ctor(rectangle);
			if (fileName == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue186\ue088\ue78a\ue88c솎\uf090ﺒ\uf094", num));
			}
			this.ᜁ = new PdfEmbeddedFileSpecification(fileName);
		}

		/// <param name="rectangle">Bounds of the annotation.</param>
		/// <param name="fileName">A string value specifying the full path to the file to be embedded in the PDF file.</param>
		/// <param name="data">A byte array specifying the content of the annotation's embedded file. </param>
		/// <remarks>If both FileName and FileContent are specified, the FileContent takes precedence. </remarks>
		// Token: 0x06000738 RID: 1848 RVA: 0x000A1E68 File Offset: 0x000A0E68
		public PdfAttachmentAnnotation(RectangleF rectangle, string fileName, byte[] data)
		{
			int num = 7;
			base..ctor(rectangle);
			if (fileName == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue384\uee86\ue588\uee8a쎌\uee8eﲐ\uf692", num));
			}
			if (data == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue184\ue686ﶈ\uea8a", num));
			}
			this.ᜁ = new PdfEmbeddedFileSpecification(fileName, data);
		}

		/// <param name="rectangle">The rectangle.</param>
		/// <param name="fileName">A string value specifying the full path to the file to be embedded in the PDF file.</param>
		/// <param name="stream">The stream specifying the content of the annotation's embedded file. </param>
		/// <remarks>If both FileName and FileContent are specified, the FileContent takes precedence. </remarks>
		// Token: 0x06000739 RID: 1849 RVA: 0x000A1EC4 File Offset: 0x000A0EC4
		public PdfAttachmentAnnotation(RectangleF rectangle, string fileName, Stream stream)
		{
			int num = 10;
			base..ctor(rectangle);
			if (fileName == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uee87\ue389\ue08b\ueb8d\ude8f\uf391煉\uf395", num));
			}
			if (stream == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("ﮇﺉﺋ\ueb8d\uf18fﾑ", num));
			}
			this.ᜁ = new PdfEmbeddedFileSpecification(fileName, stream);
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x000A1F20 File Offset: 0x000A0F20
		protected override void Initialize()
		{
			int num = 12;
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
			base.Dictionary.ᜁ(PdfNamedAction.b("\ud989曆\uec8d\ue48f\ueb91\ue493\uf395", num), new spr\u2017(PdfNamedAction.b("첉\ue58b\ue28d\uf58f펑\ue093\ue295聯蓮\uf49b\uf39d얟첡킣", num)));
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x000A1F98 File Offset: 0x000A0F98
		protected override void Save()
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
			base.Save();
			base.Dictionary.ᜁ(PdfNamedAction.b("춊\ude8c", num), new spr\u1736(this.ᜁ));
		}

		// Token: 0x040006D6 RID: 1750
		private float \u2460\u0099\u0081\u007F;

		// Token: 0x040006D7 RID: 1751
		private string \u25D8\u00A6\u00A2\u00AE;

		// Token: 0x040006D8 RID: 1752
		private long \u2609\u0081\u008D\u007F;

		// Token: 0x040006D9 RID: 1753
		private string \u2460\u008C\u00A9\u0087;

		// Token: 0x040006DA RID: 1754
		private float[] \u2609\u0095\u0099\u0088;

		// Token: 0x040006DB RID: 1755
		private new PdfAttachmentIcon ᜀ;

		// Token: 0x040006DC RID: 1756
		private new PdfEmbeddedFileSpecification ᜁ;
	}
}
