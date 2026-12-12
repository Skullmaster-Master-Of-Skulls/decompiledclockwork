using System;
using System.Drawing;
using Spire.CompoundFile.Doc;
using Spire.Doc.Documents;
using Spire.Doc.Fields;
using Spire.Doc.Interface;

namespace Spire.Doc
{
	// Token: 0x020000F0 RID: 240
	public class PictureWatermark : WatermarkBase
	{
		/// <summary>
		/// Gets or sets picture scaling in percents.
		/// </summary>
		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000424 RID: 1060 RVA: 0x0002DB2C File Offset: 0x0002CB2C
		// (set) Token: 0x06000425 RID: 1061 RVA: 0x0002DB74 File Offset: 0x0002CB74
		public float Scaling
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
				return this.ᜀ.HeightScale;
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
				DocPicture docPicture = this.ᜀ;
				this.ᜀ.WidthScale = value;
				docPicture.HeightScale = value;
			}
		}

		/// <summary>
		/// Gets or sets washout property for Picture watermark.
		/// </summary>
		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000426 RID: 1062 RVA: 0x0002DBCC File Offset: 0x0002CBCC
		// (set) Token: 0x06000427 RID: 1063 RVA: 0x0002DC10 File Offset: 0x0002CC10
		public bool IsWashout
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
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜁ = value;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000428 RID: 1064 RVA: 0x0002DC54 File Offset: 0x0002CC54
		// (set) Token: 0x06000429 RID: 1065 RVA: 0x0002DC9C File Offset: 0x0002CC9C
		public Image Picture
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
				return this.ᜀ.Image;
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
				this.ᜂ = -1;
				this.ᜀ.LoadImage(value);
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x0600042A RID: 1066 RVA: 0x0002DCEC File Offset: 0x0002CCEC
		// (set) Token: 0x0600042B RID: 1067 RVA: 0x0002DD30 File Offset: 0x0002CD30
		internal DocPicture WordPicture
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
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x0600042C RID: 1068 RVA: 0x0002DD74 File Offset: 0x0002CD74
		// (set) Token: 0x0600042D RID: 1069 RVA: 0x0002DDB8 File Offset: 0x0002CDB8
		internal int OriginalPib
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

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Spire.Doc.PictureWatermark" /> class.
		/// </summary>
		// Token: 0x0600042E RID: 1070 RVA: 0x0002DDFC File Offset: 0x0002CDFC
		public PictureWatermark()
			: base(WatermarkType.PictureWatermark)
		{
			this.ᜀ = new DocPicture(null);
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Spire.Doc.PictureWatermark" /> class.
		/// </summary>
		/// <param name="image">Image for picture watermark</param>
		/// <param name="washout">IsWashout property</param>
		// Token: 0x0600042F RID: 1071 RVA: 0x0002DE2C File Offset: 0x0002CE2C
		public PictureWatermark(Image image, bool washout)
			: this()
		{
			this.Picture = image;
			this.ᜁ = washout;
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x0002DE50 File Offset: 0x0002CE50
		internal PictureWatermark(Document A_0)
			: base(A_0, WatermarkType.PictureWatermark)
		{
			this.ᜀ = new DocPicture(A_0);
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0002DE80 File Offset: 0x0002CE80
		protected override void InitXDLSHolder()
		{
			int num = 1;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			base.XDLSHolder.AddElement(ClipboardData.b("\u0e66Ѩ੪੬੮", num), this.ᜀ);
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x0002DEE4 File Offset: 0x0002CEE4
		protected override void WriteXmlAttributes(IXDLSAttributeWriter writer)
		{
			int num = 11;
			for (;;)
			{
				base.WriteXmlAttributes(writer);
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0038;
						default:
							if (false)
							{
							}
							goto IL_0076;
						}
						break;
					case 1:
						if (true)
						{
						}
						writer.WriteValue(ClipboardData.b("ⅰ\u1a72ᙴͶ౸ॺ\u187c⡾\ue080\uf082\ued84\ue886ﲈﾊ", num), this.ᜁ);
						num2 = 0;
						continue;
					case 2:
						return;
					case 3:
						if (this.ᜂ != -1)
						{
							num2 = 5;
							continue;
						}
						return;
					case 4:
						goto IL_0038;
					case 5:
						writer.WriteValue(ClipboardData.b("ⅰ\u1a72ᙴͶ౸ॺ\u187c⽾\ue880\ue182", num), this.ᜂ);
						num2 = 2;
						continue;
					}
					break;
					IL_0038:
					if (!this.ᜁ)
					{
						num2 = 1;
						continue;
					}
					IL_0076:
					num2 = 3;
				}
			}
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x0002DFD4 File Offset: 0x0002CFD4
		protected override void ReadXmlAttributes(IXDLSAttributeReader reader)
		{
			int num = 14;
			for (;;)
			{
				base.ReadXmlAttributes(reader);
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0038;
					case 1:
						return;
					case 2:
						this.ᜁ = reader.ReadBoolean(ClipboardData.b("⑳ή᭷\u0e79ॻ౽\ue57f햁\ue583\uf585\ue087\ue589曆揄", num));
						num2 = 5;
						continue;
					case 3:
						this.ᜂ = reader.ReadInt(ClipboardData.b("⑳ή᭷\u0e79ॻ౽\ue57f튁\ued83\ue485", num));
						num2 = 1;
						continue;
					case 4:
						if (reader.HasAttribute(ClipboardData.b("⑳ή᭷\u0e79ॻ౽\ue57f튁\ued83\ue485", num)))
						{
							num2 = 3;
							continue;
						}
						return;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0038;
						default:
							if (false)
							{
							}
							goto IL_0084;
						}
						break;
					}
					break;
					IL_0038:
					if (reader.HasAttribute(ClipboardData.b("⑳ή᭷\u0e79ॻ౽\ue57f햁\ue583\uf585\ue087\ue589曆揄", num)))
					{
						if (true)
						{
						}
						num2 = 2;
						continue;
					}
					IL_0084:
					num2 = 4;
				}
			}
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x0002E0E0 File Offset: 0x0002D0E0
		protected override object CloneImpl()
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
			PictureWatermark pictureWatermark = (PictureWatermark)base.CloneImpl();
			pictureWatermark.WordPicture = (DocPicture)this.WordPicture.Clone();
			return pictureWatermark;
		}

		// Token: 0x04000D0E RID: 3342
		private int \u25D9\u00A0\u009F\u00AB;

		// Token: 0x04000D0F RID: 3343
		private new DocPicture ᜀ;

		// Token: 0x04000D10 RID: 3344
		private float[] \u2609\u00A7\u0087\u00AF;

		// Token: 0x04000D11 RID: 3345
		private float[] \u2460\u009B\u0084\u008F;

		// Token: 0x04000D12 RID: 3346
		private new bool ᜁ = true;

		// Token: 0x04000D13 RID: 3347
		private byte[] \u2609ª\u0087\u00A2;

		// Token: 0x04000D14 RID: 3348
		private int ᜂ = -1;
	}
}
