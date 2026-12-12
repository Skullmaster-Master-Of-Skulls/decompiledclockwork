using System;
using System.IO;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General
{
	/// <summary>
	/// Represents sound embedded into pdf document.
	/// </summary>
	// Token: 0x02000E7B RID: 3707
	public class PdfSound : sprℓ
	{
		/// <param name="fileName">Name of the file.</param>
		// Token: 0x06006D4D RID: 27981 RVA: 0x0058D56C File Offset: 0x0058C56C
		public PdfSound(string fileName)
		{
			int num = 7;
			this.ᜀ = 22050;
			this.ᜂ = PdfSoundChannels.Mono;
			this.ᜃ = 8;
			this.ᜄ = string.Empty;
			this.ᜅ = new sprᩏ();
			base..ctor();
			if (fileName == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue384\uee86\ue588\uee8a쎌\uee8eﲐ\uf692", num));
			}
			spr\u1A63.ᜀ(fileName);
			this.FileName = fileName;
			this.ᜅ.ᜂ(PdfNamedAction.b("톄", num), fileName);
			this.ᜅ.ᜁ(PdfNamedAction.b("힄", num), new spr\u22BC(this.ᜀ));
			this.ᜅ.ᜁ(new sprỨ(this.ᜀ));
		}

		// Token: 0x06006D4E RID: 27982 RVA: 0x0058D634 File Offset: 0x0058C634
		internal PdfSound(string A_0, bool A_1)
		{
			int num = 17;
			this.ᜀ = 22050;
			this.ᜂ = PdfSoundChannels.Mono;
			this.ᜃ = 8;
			this.ᜄ = string.Empty;
			this.ᜅ = new sprᩏ();
			base..ctor();
			if (A_0 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue98e\uf890ﾒ\uf094\ud996\uf898\uf69a\uf89c", num));
			}
			this.FileName = A_0;
			this.ᜅ.ᜂ(PdfNamedAction.b("\udb8e", num), A_0);
			this.ᜅ.ᜁ(PdfNamedAction.b("\udd8e", num), new spr\u22BC(this.ᜀ));
			this.ᜅ.ᜁ(new sprỨ(this.ᜀ));
		}

		// Token: 0x06006D4F RID: 27983 RVA: 0x0058D6F4 File Offset: 0x0058C6F4
		internal PdfSound()
		{
			int num = 4;
			this.ᜀ = 22050;
			this.ᜂ = PdfSoundChannels.Mono;
			this.ᜃ = 8;
			this.ᜄ = string.Empty;
			this.ᜅ = new sprᩏ();
			base..ctor();
			this.ᜅ.ᜁ(PdfNamedAction.b("킁", num), new spr\u22BC(this.ᜀ));
			this.ᜅ.ᜁ(new sprỨ(this.ᜀ));
		}

		/// <summary>
		/// Gets or sets the sampling rate, in samples per second (in Hz).
		/// </summary>
		// Token: 0x170009DB RID: 2523
		// (get) Token: 0x06006D50 RID: 27984 RVA: 0x0058D77C File Offset: 0x0058C77C
		// (set) Token: 0x06006D51 RID: 27985 RVA: 0x0058D7C0 File Offset: 0x0058C7C0
		public int Rate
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
				int num = 4;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num2 = 2;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						this.ᜀ = value;
						this.ᜅ.ᜀ(PdfNamedAction.b("킁", num), this.ᜀ);
						num2 = 0;
						continue;
					case 2:
						if (true)
						{
						}
						break;
					}
					if (this.ᜀ == value)
					{
						break;
					}
					num2 = 1;
				}
			}
		}

		/// <summary>
		/// Gets or sets the number of bits per sample value per channel.
		/// </summary>
		// Token: 0x170009DC RID: 2524
		// (get) Token: 0x06006D52 RID: 27986 RVA: 0x0058D864 File Offset: 0x0058C864
		// (set) Token: 0x06006D53 RID: 27987 RVA: 0x0058D8A8 File Offset: 0x0058C8A8
		public int Bits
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
				int num = 15;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num2 = 0;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 1:
						return;
					case 2:
						this.ᜃ = value;
						this.ᜅ.ᜀ(PdfNamedAction.b("쾌", num), this.ᜃ);
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					if (this.ᜃ == value)
					{
						break;
					}
					num2 = 2;
				}
			}
		}

		/// <summary>
		/// Gets or sets the encoding format for the sample data.
		/// </summary>
		// Token: 0x170009DD RID: 2525
		// (get) Token: 0x06006D54 RID: 27988 RVA: 0x0058D94C File Offset: 0x0058C94C
		// (set) Token: 0x06006D55 RID: 27989 RVA: 0x0058D990 File Offset: 0x0058C990
		public PdfSoundEncoding Encoding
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
				int num = 10;
				int num2 = 2;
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
						case 0:
							return;
						case 1:
							this.ᜁ = value;
							this.ᜅ.ᜀ(PdfNamedAction.b("춇", num), this.ᜁ.ToString());
							num2 = 0;
							continue;
						}
						break;
					}
					if (this.ᜁ == value)
					{
						break;
					}
					num2 = 1;
				}
			}
		}

		/// <summary>
		/// Gets or sets the number of sound channels.
		/// </summary>
		// Token: 0x170009DE RID: 2526
		// (get) Token: 0x06006D56 RID: 27990 RVA: 0x0058DA40 File Offset: 0x0058CA40
		// (set) Token: 0x06006D57 RID: 27991 RVA: 0x0058DA84 File Offset: 0x0058CA84
		public PdfSoundChannels Channels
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
				int num = 11;
				int num2 = 2;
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
						switch (num2)
						{
						case 0:
							this.ᜂ = value;
							this.ᜅ.ᜀ(PdfNamedAction.b("쪈", num), (int)this.ᜂ);
							num2 = 1;
							continue;
						case 1:
							return;
						}
						break;
					}
					if (this.ᜂ == value)
					{
						break;
					}
					if (true)
					{
					}
					num2 = 0;
				}
			}
		}

		/// <value>The name of the file.</value>
		// Token: 0x170009DF RID: 2527
		// (get) Token: 0x06006D58 RID: 27992 RVA: 0x0058DB2C File Offset: 0x0058CB2C
		// (set) Token: 0x06006D59 RID: 27993 RVA: 0x0058DB70 File Offset: 0x0058CB70
		public string FileName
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
				int num = 14;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (false)
					{
					}
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 1:
							goto IL_0090;
						case 2:
							goto IL_005A;
						case 3:
							if (value.Length == 0)
							{
								if (true)
								{
								}
								num2 = 1;
								continue;
							}
							goto IL_00A6;
						}
						if (value == null)
						{
							num2 = 2;
						}
						else
						{
							num2 = 3;
						}
					}
					IL_005A:
					break;
					IL_0090:
					throw new ArithmeticException(PdfNamedAction.b("쪋\ue78dﲏ\uf791\uda93\uf795\uf597ﾙ벛ﶝ솟첡蒣좥잧\udea9貫청햯銱톳\udbb5좷캹얻麽뎿뛁뛃꿅ꛇ귉\ue2cb", num));
					IL_00A6:
					this.ᜄ = Path.GetFullPath(value);
					return;
				}
				}
				throw new ArgumentNullException(PdfNamedAction.b("쪋\ue78dﲏ\uf791\uda93\uf795\uf597ﾙ", num));
			}
		}

		// Token: 0x06006D5A RID: 27994 RVA: 0x0058DC30 File Offset: 0x0058CC30
		private void ᜀ(object A_0, spr\u2353 A_1)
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
			this.Save();
		}

		// Token: 0x06006D5B RID: 27995 RVA: 0x0058DC74 File Offset: 0x0058CC74
		protected void Save()
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				FileStream fileStream = new FileStream(this.FileName, FileMode.Open, FileAccess.Read);
				try
				{
					byte[] array = sprᩏ.ᜀ(fileStream);
					this.ᜅ.ᜋ();
					this.ᜅ.ᜆ().Write(array, 0, array.Length);
				}
				finally
				{
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							((IDisposable)fileStream).Dispose();
							num = 1;
							continue;
						case 1:
							goto IL_009E;
						}
						if (fileStream == null)
						{
							break;
						}
						num = 0;
					}
					IL_009E:;
				}
				break;
			}
			}
		}

		/// <summary>
		/// Gets the element.
		/// </summary>
		/// <value></value>
		// Token: 0x170009E0 RID: 2528
		// (get) Token: 0x06006D5C RID: 27996 RVA: 0x0058DD34 File Offset: 0x0058CD34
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
				return this.ᜅ;
			}
		}

		// Token: 0x04005A7E RID: 23166
		private int ᜀ;

		// Token: 0x04005A7F RID: 23167
		private PdfSoundEncoding ᜁ;

		// Token: 0x04005A80 RID: 23168
		private PdfSoundChannels ᜂ;

		// Token: 0x04005A81 RID: 23169
		private string[] \u2593\u008B\u00A7\u00A6;

		// Token: 0x04005A82 RID: 23170
		private int ᜃ;

		// Token: 0x04005A83 RID: 23171
		private string ᜄ;

		// Token: 0x04005A84 RID: 23172
		private byte \u2609\u0081\u0087\u0091;

		// Token: 0x04005A85 RID: 23173
		private string \u25D9\u00B0\u0084\u00A8;

		// Token: 0x04005A86 RID: 23174
		private sprᩏ ᜅ;
	}
}
