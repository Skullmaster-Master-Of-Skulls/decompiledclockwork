using System;
using System.IO;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General
{
	/// <summary>
	/// Represents specification of embedded file.
	/// </summary>
	// Token: 0x0200000B RID: 11
	public class PdfEmbeddedFileSpecification : PdfFileSpecificationBase
	{
		/// <param name="fileName">file name</param>
		// Token: 0x06000036 RID: 54 RVA: 0x00039E08 File Offset: 0x00038E08
		public PdfEmbeddedFileSpecification(string fileName)
		{
			this.ᜀ = string.Empty;
			this.ᜂ = new spr\u1C3E();
			base..ctor(fileName);
			this.ᜁ = new spr\u1BF2(fileName);
			this.Description = fileName;
		}

		/// <param name="fileName">Name of the file.</param>
		/// <param name="data">The data.</param>
		// Token: 0x06000037 RID: 55 RVA: 0x00039E48 File Offset: 0x00038E48
		public PdfEmbeddedFileSpecification(string fileName, byte[] data)
		{
			int num = 9;
			this.ᜀ = string.Empty;
			this.ᜂ = new spr\u1C3E();
			base..ctor(fileName);
			if (data == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue386\ue888ﾊ\uec8c", num));
			}
			this.ᜁ = new spr\u1BF2(fileName, data);
			this.Description = fileName;
		}

		/// <param name="fileName">Name of the file.</param>
		/// <param name="stream">The stream.</param>
		// Token: 0x06000038 RID: 56 RVA: 0x00039EA8 File Offset: 0x00038EA8
		public PdfEmbeddedFileSpecification(string fileName, Stream stream)
		{
			int num = 4;
			this.ᜀ = string.Empty;
			this.ᜂ = new spr\u1C3E();
			base..ctor(fileName);
			if (stream == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uf181\uf083\uf485\ued87\ueb89\ue18b", num));
			}
			this.ᜁ = new spr\u1BF2(fileName, stream);
			this.Description = fileName;
		}

		/// <value></value>
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000039 RID: 57 RVA: 0x00039F08 File Offset: 0x00038F08
		// (set) Token: 0x0600003A RID: 58 RVA: 0x00039F50 File Offset: 0x00038F50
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
				return this.ᜁ.ᜀ();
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
				this.ᜁ.ᜂ(value);
			}
		}

		/// <summary>
		/// Gets or sets the data.
		/// </summary>
		/// <value>The data.</value>
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600003B RID: 59 RVA: 0x00039F98 File Offset: 0x00038F98
		// (set) Token: 0x0600003C RID: 60 RVA: 0x00039FE0 File Offset: 0x00038FE0
		public byte[] Data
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
				return this.ᜁ.ᜃ();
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
				this.ᜁ.ᜀ(value);
			}
		}

		/// <summary>
		/// Gets or sets the description.
		/// </summary>
		/// <value>The description.</value>
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600003D RID: 61 RVA: 0x0003A028 File Offset: 0x00039028
		// (set) Token: 0x0600003E RID: 62 RVA: 0x0003A06C File Offset: 0x0003906C
		public string Description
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
				int num = 8;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						this.ᜀ = value;
						base.Dictionary.ᜂ(PdfNamedAction.b("슅\ued87黎\uef8b", num), this.ᜀ);
						num2 = 2;
						continue;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0053;
						}
						if (false)
						{
						}
						if (true)
						{
						}
						break;
					case 2:
						return;
					}
					IL_0053:
					if (!(this.ᜀ != value))
					{
						break;
					}
					num2 = 0;
				}
			}
		}

		/// <summary>
		/// Gets or sets the MIME type of the embedded file.
		/// </summary>
		/// <value>The MIME type of the embedded file.</value>
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600003F RID: 63 RVA: 0x0003A114 File Offset: 0x00039114
		// (set) Token: 0x06000040 RID: 64 RVA: 0x0003A15C File Offset: 0x0003915C
		public string MimeType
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
				return this.ᜁ.ᜇ();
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
				this.ᜁ.ᜁ(value);
			}
		}

		/// <summary>
		/// Gets or sets creation date.
		/// </summary>
		/// <value>Creation date.</value>
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000041 RID: 65 RVA: 0x0003A1A4 File Offset: 0x000391A4
		// (set) Token: 0x06000042 RID: 66 RVA: 0x0003A1F0 File Offset: 0x000391F0
		public DateTime CreationDate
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
				return this.ᜁ.ᜂ().ᜁ();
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
				this.ᜁ.ᜂ().ᜁ(value);
			}
		}

		/// <summary>
		/// Gets or sets modification date.
		/// </summary>
		/// <value>Modification date.</value>
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000043 RID: 67 RVA: 0x0003A23C File Offset: 0x0003923C
		// (set) Token: 0x06000044 RID: 68 RVA: 0x0003A288 File Offset: 0x00039288
		public DateTime ModificationDate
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
				return this.ᜁ.ᜂ().ᜀ();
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
				this.ᜁ.ᜂ().ᜀ(value);
			}
		}

		// Token: 0x06000045 RID: 69 RVA: 0x0003A2D4 File Offset: 0x000392D4
		protected override void Initialize()
		{
			int num = 2;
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
			base.Dictionary.ᜁ(PdfNamedAction.b("앿쒁", num), this.ᜂ);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x0003A340 File Offset: 0x00039340
		protected override void Save()
		{
			int num = 16;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜂ.ᜀ(PdfNamedAction.b("좍", num), new spr\u1736(this.ᜁ));
			sprᡧ sprᡧ = new sprᡧ(base.FormatFileName(Path.GetFileName(this.FileName), false));
			base.Dictionary.ᜁ(PdfNamedAction.b("좍", num), sprᡧ);
			base.Dictionary.ᜁ(PdfNamedAction.b("\udb8d횏", num), sprᡧ);
		}

		// Token: 0x0400002C RID: 44
		private string ᜀ;

		// Token: 0x0400002D RID: 45
		private byte[] \u2593\u0098\u007F\u00A7;

		// Token: 0x0400002E RID: 46
		private spr\u1BF2 ᜁ;

		// Token: 0x0400002F RID: 47
		private bool \u2609\u0084\u0094\u0089;

		// Token: 0x04000030 RID: 48
		private spr\u1C3E ᜂ;
	}
}
