using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.IO;
using System.Text;
using System.Web;
using Spire.DataExport.CollectionEditors;
using Spire.DataExport.Collections;
using Spire.DataExport.Common;
using Spire.DataExport.Delegates;
using Spire.DataExport.EventArgs;
using Spire.DataExport.Forms;
using Spire.DataExport.License;
using Spire.DataExport.PropEditors;

namespace Spire.DataExport.PDF
{
	/// <summary>
	/// The PDFExport is the export component for data exporting into PDF file format.
	/// </summary>
	// Token: 0x0200022C RID: 556
	[LicenseProvider(typeof(DataExportLicenseProvider))]
	[ToolboxItem(true)]
	public class PDFExport : FormatTextExport
	{
		// Token: 0x0600105E RID: 4190 RVA: 0x000B0170 File Offset: 0x000AF170
		protected override void InitializeVariables()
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
			this.ᜁ = !LicenseManager.IsValid(base.GetType(), this, out this.ᜀ);
			base.InitializeVariables();
			this.AutoFitColWidth = true;
			this.m_currEncoding = new ASCIIEncoding();
		}

		// Token: 0x0600105F RID: 4191 RVA: 0x000B01E0 File Offset: 0x000AF1E0
		protected override void Dispose(bool disposing)
		{
			try
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						goto IL_0072;
					case 1:
						this.ᜀ.Dispose();
						this.ᜀ = null;
						num = 0;
						continue;
					case 3:
						goto IL_007A;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007A;
					default:
						if (false)
						{
						}
						if (this.ᜀ != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0072:
					num = 3;
				}
				IL_007A:;
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		/// <summary>
		/// Execute performs the export of source data to file.
		/// </summary>
		/// <remarks>
		/// After calling Execute, the file with exported data will be created.
		/// </remarks>
		// Token: 0x06001060 RID: 4192 RVA: 0x000B028C File Offset: 0x000AF28C
		public override void SaveToFile()
		{
			for (;;)
			{
				spr\u2561.ᜀ = this.ᜁ;
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						AboutDataExport.ShowAbout(false);
						num = 1;
						continue;
					case 1:
						goto IL_0076;
					case 2:
						if (Environment.UserInteractive)
						{
							if (true)
							{
							}
							num = 0;
							continue;
						}
						goto IL_009C;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0078;
						default:
							if (false)
							{
							}
							if (this.ᜁ)
							{
								num = 4;
								continue;
							}
							goto IL_009C;
						}
						break;
					case 4:
						goto IL_0078;
					}
					break;
					IL_0078:
					num = 2;
				}
			}
			IL_0076:
			IL_009C:
			base.SaveToFile();
		}

		// Token: 0x06001061 RID: 4193 RVA: 0x000B033C File Offset: 0x000AF33C
		public void SaveToFile(string fileName)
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
			this.FileName = fileName;
			this.SaveToFile();
		}

		// Token: 0x06001062 RID: 4194 RVA: 0x000B0384 File Offset: 0x000AF384
		public override void SaveToStream(Stream Stream)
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
			spr\u2561.ᜀ = this.ᜁ;
			base.SaveToStream(Stream);
		}

		/// <summary>
		/// Save export data to the http response.
		/// </summary>
		/// <param name="FileName">File Name</param>
		/// <param name="response">Http response</param>
		/// <param name="saveType">Save type : attachment or inline mode</param>
		// Token: 0x06001063 RID: 4195 RVA: 0x000B03D4 File Offset: 0x000AF3D4
		public void SaveToHttpResponse(string FileName, HttpResponse response, SaveType saveType)
		{
			int num = 11;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			spr\u2561.ᜀ = this.ᜁ;
			MemoryStream memoryStream = new MemoryStream();
			try
			{
				base.SaveToStream(memoryStream);
				base.ExportToHttpResponse(FileName, memoryStream, HyperlinksCollectionEditor.b("䘦夨嬪䄬䘮到刲䄴帶嘸唺ሼ伾╀╂", num), response, saveType);
			}
			finally
			{
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_00A2;
					case 2:
						((IDisposable)memoryStream).Dispose();
						num2 = 1;
						continue;
					}
					if (memoryStream == null)
					{
						break;
					}
					num2 = 2;
				}
				IL_00A2:;
			}
		}

		/// <summary>
		/// Save export data to the http response.
		/// </summary>
		/// <param name="FileName">File Name</param>
		/// <param name="response">Http response</param>
		// Token: 0x06001064 RID: 4196 RVA: 0x000B0498 File Offset: 0x000AF498
		public void SaveToHttpResponse(string FileName, HttpResponse response)
		{
			int num = 3;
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
				spr\u2561.ᜀ = this.ᜁ;
				MemoryStream memoryStream = new MemoryStream();
				try
				{
					if (true)
					{
					}
					base.SaveToStream(memoryStream);
					base.ExportToHttpResponse(FileName, memoryStream, HyperlinksCollectionEditor.b("縞儠匢䤤並䨨䨪夬䘮帰崲ᨴ䜶崸崺", num), response, SaveType.Attachment);
				}
				finally
				{
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00A2;
						case 1:
							((IDisposable)memoryStream).Dispose();
							num2 = 0;
							continue;
						}
						if (memoryStream == null)
						{
							break;
						}
						num2 = 1;
					}
					IL_00A2:;
				}
				break;
			}
			}
		}

		/// <summary>
		/// Save export data to the http response.
		/// </summary>
		/// <param name="response">Http response</param>
		// Token: 0x06001065 RID: 4197 RVA: 0x000B055C File Offset: 0x000AF55C
		public void SaveToHttpResponse(HttpResponse response)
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
			spr\u2561.ᜀ = this.ᜁ;
			this.SaveToHttpResponse(this.FileName, response);
		}

		// Token: 0x06001066 RID: 4198 RVA: 0x000B05B0 File Offset: 0x000AF5B0
		private void ᜀ(int A_0, int A_1)
		{
			for (;;)
			{
				int num = 0;
				int num2 = 3;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						if (num > base.ColumnsExport.Count)
						{
							num2 = 1;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							this.ᜀ().ᜀ().ᜀ((double)((int)this.ᜂ[num]), (double)((float)A_0 + (float)this.ᜁ.GridLineWidth / 2f), (double)((int)this.ᜂ[num]), (double)((float)A_1 - (float)this.ᜁ.GridLineWidth / 2f), this.ᜁ.GridLineColor);
							num++;
							num2 = 2;
							continue;
						}
						break;
					case 1:
						return;
					case 2:
						goto IL_0036;
					case 3:
						goto IL_0036;
					}
					break;
					IL_0036:
					num2 = 0;
				}
			}
		}

		// Token: 0x06001067 RID: 4199 RVA: 0x000B06B4 File Offset: 0x000AF6B4
		protected override void BeginDataExport()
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
				base.BeginDataExport();
				this.ᜁ.HeaderFont.CalcFontWidth();
				this.ᜁ.FooterFont.CalcFontWidth();
				this.ᜁ.TitleFont.CalcFontWidth();
				this.ᜁ.DataFont.CalcFontWidth();
				this.ᜃ = this.ᜁ.PageOptions.TrimBox.ᜁ();
				this.ᜄ = this.ᜃ;
				this.ᜂ.Clear();
				this.ᜂ.Add(this.ᜁ.PageOptions.TrimBox.ᜃ());
				IEnumerator enumerator = base.ColumnsExport.GetEnumerator();
				try
				{
					int num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
							num = 6;
							continue;
						case 1:
						{
							if (!enumerator.MoveNext())
							{
								num = 0;
								continue;
							}
							ColumnExport columnExport = (ColumnExport)enumerator.Current;
							num = 5;
							continue;
						}
						case 4:
						{
							ColumnExport columnExport;
							this.ᜂ.Add((int)this.ᜂ[this.ᜂ.Count - 1] + sprᤓ.ᜀ((double)columnExport.Width + this.ᜁ.ColSpacing, this.ᜁ.DataFont));
							num = 7;
							continue;
						}
						case 5:
						{
							if (this.ᜁ.DataFont.AllowCustomFont)
							{
								num = 4;
								continue;
							}
							ColumnExport columnExport;
							this.ᜂ.Add((int)this.ᜂ[this.ᜂ.Count - 1] + sprᤓ.ᜀ((double)columnExport.Width + this.ᜁ.ColSpacing, this.ᜁ.DataFont.Size, (int)this.ᜁ.DataFont.PdfFontName));
							num = 2;
							continue;
						}
						case 6:
							goto IL_0243;
						}
						IL_0142:
						num = 1;
						continue;
						goto IL_0142;
					}
					IL_0243:;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (disposable != null)
								{
									num = 1;
									continue;
								}
								goto IL_0285;
							case 1:
								disposable.Dispose();
								num = 2;
								continue;
							case 2:
								goto IL_0283;
							}
							break;
						}
					}
					IL_0283:
					IL_0285:;
				}
				break;
			}
			}
			this.ᜀ().ᜀ().ᜁ(this.ᜁ.PageOptions.MediaBox.ᜂ() as sprᶆ);
			this.ᜀ().ᜀ().ᜀ(this.ᜁ.PageOptions.TrimBox.ᜂ() as sprᶆ);
			this.ᜀ().ᜀ().ᜇ();
			this.ᜀ().ᜀ().ᜈ();
			this.ᜀ().ᜀ().ᜁ((double)this.ᜁ.GridLineWidth);
			this.ᜀ().ᜀ().ᜀ(this.ᜁ.RowSpacing);
			this.ᜀ().ᜀ().ᜁ(this.ᜁ.GridLineColor);
			this.WriteHeader();
			this.ᜀ().ᜀ().ᜂ(this.ᜁ.DataFont);
			this.ᜀ().ᜀ().ᜂ(this.ᜁ.TitleFont);
			this.ᜀ().ᜀ().ᜂ(this.ᜁ.HeaderFont);
			this.ᜀ().ᜀ().ᜂ(this.ᜁ.FooterFont);
		}

		// Token: 0x06001068 RID: 4200 RVA: 0x000B0A9C File Offset: 0x000AFA9C
		protected override void WriteTitleRow()
		{
			switch (0)
			{
			default:
			{
				int num = 21;
				for (;;)
				{
					int num2;
					int num4;
					int num7;
					switch (num)
					{
					case 0:
						goto IL_04EA;
					case 1:
						if (num2 >= base.Columns.Count)
						{
							num = 23;
							continue;
						}
						num = 3;
						continue;
					case 2:
						goto IL_0791;
					case 3:
						if (this.ᜁ.TitleFont.AllowCustomFont)
						{
							num = 14;
							continue;
						}
						this.ᜀ().ᜀ().ᜀ((int)this.ᜂ[num2] + sprᤓ.ᜀ(this.ᜁ.ColSpacing / 2.0, this.ᜁ.TitleFont.Size, (int)this.ᜁ.TitleFont.PdfFontName), this.ᜃ, base.GetColumnTitle(num2), this.ᜁ.TitleFont.Color);
						num = 11;
						continue;
					case 4:
						goto IL_0407;
					case 5:
						goto IL_0303;
					case 6:
						this.ᜃ -= (int)((double)this.ᜁ.TitleFont.CustomFont.Size * this.ᜁ.RowSpacing / 2.0);
						num = 5;
						continue;
					case 7:
						goto IL_04EA;
					case 8:
						if (this.ᜁ.TitleFont.AllowCustomFont)
						{
							num = 6;
							continue;
						}
						this.ᜃ -= (int)((double)this.ᜁ.TitleFont.Size * this.ᜁ.RowSpacing / 2.0);
						num = 4;
						continue;
					case 9:
						num = 29;
						continue;
					case 10:
					{
						if (this.ᜁ.TitleFont.AllowCustomFont)
						{
							num = 31;
							continue;
						}
						int num3 = sprᤓ.ᜀ((double)base.GetColumnTitle(num4).Length + this.ᜁ.ColSpacing * 2.0, this.ᜁ.TitleFont.Size, (int)this.ᜁ.TitleFont.PdfFontName);
						num = 0;
						continue;
					}
					case 11:
						goto IL_01BA;
					case 12:
					{
						IEnumerator enumerator = base.ColumnsExport.GetEnumerator();
						num = 30;
						continue;
					}
					case 13:
					{
						int num3;
						int num5 = (int)this.ᜂ[num4] + num3 - (int)this.ᜂ[num4 + 1];
						int num6 = num4 + 1;
						num = 19;
						continue;
					}
					case 14:
						this.ᜀ().ᜀ().ᜀ((int)this.ᜂ[num2] + sprᤓ.ᜀ(this.ᜁ.ColSpacing / 2.0, this.ᜁ.TitleFont), this.ᜃ, base.GetColumnTitle(num2), this.ᜁ.TitleFont.CustomFontColor);
						num = 18;
						continue;
					case 15:
						this.ᜃ -= (int)((double)this.ᜁ.TitleFont.CustomFont.Size * this.ᜁ.RowSpacing / 2.0);
						num = 33;
						continue;
					case 16:
						this.ᜀ().ᜀ().ᜀ((double)((int)this.ᜂ[0]), (double)num7, (double)((int)this.ᜂ[this.ᜂ.Count - 1]), (double)num7, this.ᜁ.GridLineColor);
						num = 32;
						continue;
					case 17:
						goto IL_0397;
					case 18:
						goto IL_01BA;
					case 19:
						goto IL_0635;
					case 20:
					{
						int num6;
						if (num6 >= this.ᜂ.Count)
						{
							num = 2;
							continue;
						}
						int num5;
						this.ᜂ[num6] = (int)this.ᜂ[num6] + num5;
						num6++;
						num = 34;
						continue;
					}
					case 22:
					{
						if (num4 >= base.Columns.Count)
						{
							num = 16;
							continue;
						}
						int num3 = 0;
						int num5 = 0;
						num = 10;
						continue;
					}
					case 23:
						num = 8;
						continue;
					case 24:
						goto IL_0397;
					case 25:
						goto IL_0308;
					case 26:
						goto IL_0297;
					case 27:
					{
						int num3;
						if ((int)this.ᜂ[num4 + 1] < (int)this.ᜂ[num4] + num3)
						{
							num = 13;
							continue;
						}
						goto IL_0791;
					}
					case 28:
						goto IL_0308;
					case 29:
						if (base.ColumnsExport.Count > 0)
						{
							goto IL_0465;
						}
						goto IL_0476;
					case 30:
						try
						{
							num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
								{
									IEnumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num = 4;
										continue;
									}
									ColumnExport columnExport = (ColumnExport)enumerator.Current;
									base.Columns.Add(columnExport.Caption);
									num = 1;
									continue;
								}
								case 3:
									goto IL_0249;
								case 4:
									num = 3;
									continue;
								}
								IL_0223:
								num = 0;
								continue;
								goto IL_0223;
							}
							IL_0249:
							goto IL_0476;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator;
								IDisposable disposable = enumerator as IDisposable;
								num = 1;
								for (;;)
								{
									switch (num)
									{
									case 0:
										disposable.Dispose();
										num = 2;
										continue;
									case 1:
										if (disposable != null)
										{
											num = 0;
											continue;
										}
										goto IL_0296;
									case 2:
										goto IL_0294;
									}
									break;
								}
							}
							IL_0294:
							IL_0296:;
						}
						goto IL_0297;
					case 31:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0465;
						default:
						{
							if (false)
							{
							}
							int num3 = sprᤓ.ᜀ((double)base.GetColumnTitle(num4).Length + this.ᜁ.ColSpacing * 2.0, this.ᜁ.TitleFont);
							num = 7;
							continue;
						}
						}
						break;
					case 32:
						if (this.ᜁ.TitleFont.AllowCustomFont)
						{
							num = 15;
							continue;
						}
						this.ᜃ -= (int)((double)this.ᜁ.TitleFont.Size * this.ᜁ.RowSpacing / 2.0);
						num = 26;
						continue;
					case 33:
						goto IL_0297;
					case 34:
						goto IL_0635;
					}
					if (base.Columns.Count == 0)
					{
						num = 9;
						continue;
					}
					goto IL_0476;
					IL_01BA:
					num2++;
					num = 17;
					continue;
					IL_0297:
					if (true)
					{
					}
					num2 = 0;
					num = 24;
					continue;
					IL_0308:
					num = 22;
					continue;
					IL_0397:
					num = 1;
					continue;
					IL_0465:
					num = 12;
					continue;
					IL_0476:
					this.ᜀ().ᜀ().ᜁ(this.ᜁ.TitleFont);
					num7 = this.ᜃ;
					this.ᜃ -= (int)((double)this.ᜁ.TitleFont.Size * (1.0 + this.ᜁ.RowSpacing / 2.0));
					num4 = 0;
					num = 25;
					continue;
					IL_04EA:
					num = 27;
					continue;
					IL_0635:
					num = 20;
					continue;
					IL_0791:
					num4++;
					num = 28;
				}
				IL_0303:
				IL_0407:
				this.ᜀ().ᜀ().ᜀ((double)((int)this.ᜂ[0]), (double)this.ᜃ, (double)((int)this.ᜂ[this.ᜂ.Count - 1]), (double)this.ᜃ, this.ᜁ.GridLineColor);
				return;
			}
			}
		}

		// Token: 0x06001069 RID: 4201 RVA: 0x000B1300 File Offset: 0x000B0300
		protected override void WriteBlankRow()
		{
			for (;;)
			{
				for (;;)
				{
					this.ᜃ -= (int)((double)this.ᜁ.TitleFont.Size * (1.0 + this.ᜁ.RowSpacing / 2.0));
					int num = 0;
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (true)
							{
							}
							goto IL_0075;
						case 1:
							if (num >= base.ColumnsExport.Count)
							{
								num2 = 3;
								continue;
							}
							this.ᜀ().ᜀ().ᜀ((int)this.ᜂ[num] + sprᤓ.ᜀ(this.ᜁ.ColSpacing / 2.0, this.ᜁ.TitleFont), this.ᜃ, string.Empty, this.ᜁ.TitleFont.Color);
							num++;
							num2 = 2;
							continue;
						case 2:
							goto IL_0075;
						case 3:
							goto IL_0096;
						}
						break;
						IL_0075:
						num2 = 1;
					}
				}
				IL_0096:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0124;
				}
			}
			IL_0124:
			if (false)
			{
			}
			this.ᜃ -= (int)((double)this.ᜁ.TitleFont.Size * this.ᜁ.RowSpacing / 2.0);
			this.ᜀ().ᜀ().ᜀ((double)((int)this.ᜂ[0]), (double)this.ᜃ, (double)((int)this.ᜂ[this.ᜂ.Count - 1]), (double)this.ᜃ, this.ᜁ.GridLineColor);
		}

		// Token: 0x0600106A RID: 4202 RVA: 0x000B14C8 File Offset: 0x000B04C8
		protected override void WriteRow()
		{
			switch (0)
			{
			default:
				for (;;)
				{
					this.ᜀ().ᜀ().ᜁ(this.ᜁ.DataFont);
					bool flag = false;
					int num = 2;
					for (;;)
					{
						int num2;
						switch (num)
						{
						case 0:
							if (this.ᜁ.DataFont.AllowCustomFont)
							{
								num = 14;
								continue;
							}
							this.ᜃ -= (int)((double)this.ᜁ.DataFont.Size * this.ᜁ.RowSpacing / 2.0);
							num = 19;
							continue;
						case 1:
							this.ᜀ().ᜀ().ᜀ(this.ᜁ.DataFont.CustomFontColor);
							num = 20;
							continue;
						case 2:
							if (this.ᜁ.DataFont.AllowCustomFont)
							{
								num = 8;
								continue;
							}
							flag = this.ᜃ - (int)((double)this.ᜁ.DataFont.Size * (1.0 + this.ᜁ.RowSpacing)) < this.ᜁ.PageOptions.TrimBox.ᜀ();
							num = 17;
							continue;
						case 3:
							goto IL_01A8;
						case 4:
							this.ᜃ -= (int)((double)this.ᜁ.DataFont.CustomFont.Size * (1.0 + this.ᜁ.RowSpacing / 2.0));
							num = 16;
							continue;
						case 5:
							this.ᜀ(this.ᜄ, this.ᜃ);
							this.ᜃ = this.ᜁ.PageOptions.TrimBox.ᜁ();
							this.ᜄ = this.ᜃ;
							this.ᜀ().ᜀ().ᜈ();
							goto IL_0148;
						case 6:
						{
							if (num2 >= base.ExportRowExport.Count)
							{
								num = 18;
								continue;
							}
							string exportedValue = base.ExportRowExport[num2].GetExportedValue(true);
							Font font = spr\u2059.ᜀ();
							num = 12;
							continue;
						}
						case 7:
							goto IL_017A;
						case 8:
							flag = this.ᜃ - (int)((double)this.ᜁ.DataFont.CustomFont.Size * (1.0 + this.ᜁ.RowSpacing)) < this.ᜁ.PageOptions.TrimBox.ᜀ();
							num = 3;
							continue;
						case 9:
							goto IL_09F1;
						case 10:
							goto IL_017A;
						case 11:
							goto IL_08F0;
						case 12:
							try
							{
								for (;;)
								{
									Color color = Color.Empty;
									num = 1;
									for (;;)
									{
										string exportedValue;
										int num3;
										Color color2;
										ColumAlign columAlign;
										switch (num)
										{
										case 0:
											num = 9;
											continue;
										case 1:
											if (this.ᜁ.DataFont.AllowCustomFont)
											{
												num = 21;
												continue;
											}
											color = this.ᜁ.DataFont.Color;
											num = 3;
											continue;
										case 2:
											if (this.ᜁ.DataFont.AllowCustomFont)
											{
												num = 13;
												continue;
											}
											num3 = (int)this.ᜂ[num2 + 1] - sprᤓ.ᜀ(this.ᜁ.ColSpacing / 2.0, this.ᜁ.DataFont.Size, (int)this.ᜁ.DataFont.PdfFontName) - sprᤓ.ᜀ(exportedValue, this.ᜁ.DataFont.Size, (int)this.ᜁ.DataFont.PdfFontName, this);
											num = 14;
											continue;
										case 3:
											goto IL_04D1;
										case 4:
											goto IL_0877;
										case 5:
											if (color2 != Color.White)
											{
												num = 0;
												continue;
											}
											goto IL_0272;
										case 6:
											if (this.ᜁ.DataFont.AllowCustomFont)
											{
												num = 23;
												continue;
											}
											num3 += (int)Math.Ceiling((double)((float)((int)this.ᜂ[num2 + 1] - (int)this.ᜂ[num2] - sprᤓ.ᜀ(exportedValue, this.ᜁ.DataFont.Size, (int)this.ᜁ.DataFont.PdfFontName, this) - sprᤓ.ᜀ(this.ᜁ.ColSpacing, this.ᜁ.DataFont.Size, (int)this.ᜁ.DataFont.PdfFontName)) / 2f));
											num = 10;
											continue;
										case 7:
											goto IL_04D1;
										case 8:
											goto IL_0272;
										case 9:
											if (this.ᜁ.DataFont.AllowCustomFont)
											{
												num = 11;
												continue;
											}
											this.ᜀ().ᜀ().ᜁ((double)((int)this.ᜂ[num2]), (double)this.ᜃ - (double)this.ᜁ.DataFont.Size * this.ᜁ.RowSpacing / 2.0, (double)((int)this.ᜂ[num2 + 1] - (int)this.ᜂ[num2]), (double)this.ᜁ.DataFont.Size * (1.0 + this.ᜁ.RowSpacing) - (double)((float)this.ᜁ.GridLineWidth / 2f), color2);
											num = 17;
											continue;
										case 10:
											goto IL_0877;
										case 11:
											this.ᜀ().ᜀ().ᜁ((double)((int)this.ᜂ[num2]), (double)this.ᜃ - (double)this.ᜁ.DataFont.CustomFont.Size * this.ᜁ.RowSpacing / 2.0, (double)((int)this.ᜂ[num2 + 1] - (int)this.ᜂ[num2]), (double)this.ᜁ.DataFont.CustomFont.Size * (1.0 + this.ᜁ.RowSpacing) - (double)((float)this.ᜁ.GridLineWidth / 2f), color2);
											num = 8;
											continue;
										case 12:
											goto IL_06F7;
										case 13:
											num3 = (int)this.ᜂ[num2 + 1] - sprᤓ.ᜀ(this.ᜁ.ColSpacing / 2.0, this.ᜁ.DataFont) - sprᤓ.ᜀ(exportedValue, this.ᜁ.DataFont);
											num = 4;
											continue;
										case 14:
											goto IL_0877;
										case 15:
											if (this.ᜁ.DataFont.AllowCustomFont)
											{
												num = 22;
												continue;
											}
											num3 = (int)this.ᜂ[num2] + sprᤓ.ᜀ(this.ᜁ.ColSpacing / 2.0, this.ᜁ.DataFont.Size, (int)this.ᜁ.DataFont.PdfFontName);
											num = 12;
											continue;
										case 16:
											num = 20;
											continue;
										case 17:
											goto IL_0272;
										case 18:
											goto IL_0877;
										case 19:
											switch (columAlign)
											{
											case ColumAlign.Center:
												num = 6;
												continue;
											case ColumAlign.Right:
												num = 2;
												continue;
											default:
												num = 16;
												continue;
											}
											break;
										case 20:
											goto IL_0877;
										case 21:
											color = this.ᜁ.DataFont.CustomFontColor;
											num = 7;
											continue;
										case 22:
											num3 = (int)this.ᜂ[num2] + sprᤓ.ᜀ(this.ᜁ.ColSpacing / 2.0, this.ᜁ.DataFont);
											num = 24;
											continue;
										case 23:
											num3 += (int)Math.Ceiling((double)((float)((int)this.ᜂ[num2 + 1] - (int)this.ᜂ[num2] - sprᤓ.ᜀ(exportedValue, this.ᜁ.DataFont) - sprᤓ.ᜀ(this.ᜁ.ColSpacing, this.ᜁ.DataFont)) / 2f));
											num = 18;
											continue;
										case 24:
											goto IL_06F7;
										case 25:
											goto IL_089E;
										}
										break;
										IL_0272:
										num3 = 0;
										num = 15;
										continue;
										IL_04D1:
										ColumAlign columAlign2 = base.ColumnsExport[num2].ColAlign;
										color2 = Color.White;
										Font font;
										CellParamsEventArgs e = new CellParamsEventArgs(base.RowsCount, num2, exportedValue, columAlign2, font, color2);
										base.ᜀ(this, e);
										columAlign2 = e.Align;
										color2 = e.Background;
										num = 5;
										continue;
										IL_06F7:
										columAlign = columAlign2;
										num = 19;
										continue;
										IL_0877:
										this.ᜀ().ᜀ().ᜀ(num3, this.ᜃ, exportedValue, color);
										num = 25;
									}
								}
								IL_089E:
								goto IL_0B8D;
							}
							finally
							{
								Font font;
								font.Dispose();
							}
							goto IL_08AA;
							IL_0B8D:
							num2++;
							num = 7;
							continue;
						case 13:
							goto IL_00C6;
						case 14:
							goto IL_08AA;
						case 15:
							if (flag)
							{
								num = 5;
								continue;
							}
							goto IL_0B5E;
						case 16:
							goto IL_00C6;
						case 17:
							goto IL_01A8;
						case 18:
							num = 0;
							continue;
						case 19:
							goto IL_09EC;
						case 20:
							goto IL_09F1;
						case 21:
							if (this.ᜁ.DataFont.AllowCustomFont)
							{
								num = 1;
								continue;
							}
							this.ᜀ().ᜀ().ᜀ(this.ᜁ.DataFont.Color);
							num = 9;
							continue;
						case 22:
							if (this.ᜁ.DataFont.AllowCustomFont)
							{
								num = 4;
								continue;
							}
							if (true)
							{
							}
							this.ᜃ -= (int)((double)this.ᜁ.DataFont.Size * (1.0 + this.ᜁ.RowSpacing / 2.0));
							num = 13;
							continue;
						case 23:
							goto IL_0B5E;
						}
						break;
						IL_00C6:
						num2 = 0;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_0148:
							num = 21;
							continue;
						default:
							if (false)
							{
							}
							num = 10;
							continue;
						}
						IL_017A:
						num = 6;
						continue;
						IL_01A8:
						num = 15;
						continue;
						IL_08AA:
						this.ᜃ -= (int)((double)this.ᜁ.DataFont.CustomFont.Size * this.ᜁ.RowSpacing / 2.0);
						num = 11;
						continue;
						IL_09F1:
						this.ᜀ().ᜀ().ᜁ(this.ᜁ.GridLineColor);
						this.ᜀ().ᜀ().ᜀ((double)((int)this.ᜂ[0]), (double)this.ᜃ, (double)((int)this.ᜂ[this.ᜂ.Count - 1]), (double)this.ᜃ, this.ᜁ.GridLineColor);
						num = 23;
						continue;
						IL_0B5E:
						num = 22;
					}
				}
				IL_08F0:
				IL_09EC:
				this.ᜀ().ᜀ().ᜀ((double)((int)this.ᜂ[0]), (double)this.ᜃ, (double)((int)this.ᜂ[this.ᜂ.Count - 1]), (double)this.ᜃ, this.ᜁ.GridLineColor);
				return;
			}
		}

		// Token: 0x0600106B RID: 4203 RVA: 0x000B216C File Offset: 0x000B116C
		protected void WriteHeader()
		{
			int num = 5;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 0:
					this.ᜃ -= (int)((double)this.ᜁ.HeaderFont.CustomFont.Size * (1.0 + this.ᜁ.RowSpacing / 2.0));
					num = 10;
					continue;
				case 1:
					if (num2 >= base.Header.Count)
					{
						num = 13;
						continue;
					}
					num = 20;
					continue;
				case 2:
					this.ᜃ -= (int)((double)this.ᜁ.HeaderFont.CustomFont.Size * this.ᜁ.RowSpacing / 2.0);
					num = 4;
					continue;
				case 3:
					goto IL_0387;
				case 4:
					goto IL_0382;
				case 6:
					if (this.ᜁ.HeaderFont.AllowCustomFont)
					{
						num = 2;
						continue;
					}
					this.ᜃ -= (int)((double)this.ᜁ.HeaderFont.Size * this.ᜁ.RowSpacing / 2.0);
					num = 21;
					continue;
				case 7:
					this.ᜀ().ᜀ().ᜁ(this.ᜁ.HeaderFont);
					num2 = 0;
					num = 23;
					continue;
				case 8:
					if (this.ᜃ < this.ᜁ.PageOptions.TrimBox.ᜀ())
					{
						num = 19;
						continue;
					}
					goto IL_0099;
				case 9:
					goto IL_00F4;
				case 10:
					goto IL_041D;
				case 11:
					goto IL_011B;
				case 12:
					goto IL_0099;
				case 13:
					num = 6;
					continue;
				case 14:
					this.ᜀ().ᜀ().ᜀ(this.ᜁ.HeaderFont.CustomFontColor);
					num = 9;
					continue;
				case 15:
					goto IL_041D;
				case 16:
					if (this.ᜁ.HeaderFont.AllowCustomFont)
					{
						num = 14;
						continue;
					}
					this.ᜀ().ᜀ().ᜀ(this.ᜁ.HeaderFont.Color);
					num = 18;
					continue;
				case 17:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_011B;
					default:
						if (false)
						{
						}
						goto IL_0099;
					}
					break;
				case 18:
					goto IL_00F4;
				case 19:
					this.ᜀ().ᜀ().ᜈ();
					num = 16;
					continue;
				case 20:
					if (this.ᜁ.HeaderFont.AllowCustomFont)
					{
						num = 0;
						continue;
					}
					this.ᜃ -= (int)((double)this.ᜁ.HeaderFont.Size * (1.0 + this.ᜁ.RowSpacing / 2.0));
					num = 15;
					continue;
				case 21:
					goto IL_02B3;
				case 22:
					this.ᜃ = this.ᜁ.PageOptions.TrimBox.ᜁ() - (int)((double)this.ᜁ.HeaderFont.CustomFont.Size * (1.0 + this.ᜁ.RowSpacing / 2.0));
					num = 12;
					continue;
				case 23:
					goto IL_0387;
				}
				if (true)
				{
				}
				if (base.Header.Count > 0)
				{
					num = 7;
					continue;
				}
				break;
				IL_0099:
				this.ᜀ().ᜀ().ᜀ(this.ᜁ.PageOptions.TrimBox.ᜃ(), this.ᜃ, base.Header[num2], this.ᜁ.HeaderFont.Color);
				num2++;
				num = 3;
				continue;
				IL_00F4:
				this.ᜀ().ᜀ().ᜁ(this.ᜁ.GridLineColor);
				num = 11;
				continue;
				IL_011B:
				if (this.ᜁ.HeaderFont.AllowCustomFont)
				{
					num = 22;
					continue;
				}
				this.ᜃ = this.ᜁ.PageOptions.TrimBox.ᜁ() - (int)((double)this.ᜁ.HeaderFont.Size * (1.0 + this.ᜁ.RowSpacing / 2.0));
				num = 17;
				continue;
				IL_0387:
				num = 1;
				continue;
				IL_041D:
				num = 8;
			}
			IL_02B3:
			IL_0382:
			this.ᜄ = this.ᜃ;
		}

		// Token: 0x0600106C RID: 4204 RVA: 0x000B2674 File Offset: 0x000B1674
		protected void WriteFooter()
		{
			int num = 9;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 0:
					this.ᜀ().ᜀ().ᜀ(this.ᜁ.PageOptions.TrimBox.ᜃ(), this.ᜃ, base.Footer[num2], this.ᜁ.FooterFont.CustomFontColor);
					num = 11;
					continue;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_03BE;
					default:
						if (false)
						{
						}
						if (this.ᜁ.FooterFont.AllowCustomFont)
						{
							num = 18;
							continue;
						}
						if (true)
						{
						}
						this.ᜃ = this.ᜁ.PageOptions.TrimBox.ᜁ() - (int)((double)this.ᜁ.FooterFont.Size * (1.0 + this.ᜁ.RowSpacing / 2.0));
						num = 6;
						continue;
					}
					break;
				case 2:
					if (this.ᜁ.FooterFont.AllowCustomFont)
					{
						num = 10;
						continue;
					}
					this.ᜃ -= (int)((double)this.ᜁ.FooterFont.Size * (1.0 + this.ᜁ.RowSpacing / 2.0));
					num = 3;
					continue;
				case 3:
					goto IL_03BE;
				case 4:
					goto IL_018C;
				case 5:
					this.ᜀ().ᜀ().ᜁ(this.ᜁ.FooterFont);
					num2 = 0;
					num = 15;
					continue;
				case 6:
					goto IL_01CD;
				case 7:
					if (num2 >= base.Footer.Count)
					{
						num = 14;
						continue;
					}
					num = 2;
					continue;
				case 8:
					goto IL_03BE;
				case 10:
					this.ᜃ -= (int)((double)this.ᜁ.FooterFont.CustomFont.Size * (1.0 + this.ᜁ.RowSpacing / 2.0));
					num = 8;
					continue;
				case 11:
					goto IL_018C;
				case 12:
					this.ᜀ().ᜀ().ᜈ();
					num = 1;
					continue;
				case 13:
					goto IL_01CD;
				case 14:
					return;
				case 15:
					goto IL_01FD;
				case 16:
					if (this.ᜃ < this.ᜁ.PageOptions.TrimBox.ᜀ())
					{
						num = 12;
						continue;
					}
					goto IL_01CD;
				case 17:
					if (this.ᜁ.FooterFont.AllowCustomFont)
					{
						num = 0;
						continue;
					}
					this.ᜀ().ᜀ().ᜀ(this.ᜁ.PageOptions.TrimBox.ᜃ(), this.ᜃ, base.Footer[num2], this.ᜁ.FooterFont.Color);
					num = 4;
					continue;
				case 18:
					this.ᜃ = this.ᜁ.PageOptions.TrimBox.ᜁ() - (int)((double)this.ᜁ.FooterFont.CustomFont.Size * (1.0 + this.ᜁ.RowSpacing / 2.0));
					num = 13;
					continue;
				case 19:
					goto IL_01FD;
				}
				if (base.Footer.Count > 0)
				{
					num = 5;
					continue;
				}
				break;
				IL_018C:
				num2++;
				num = 19;
				continue;
				IL_01CD:
				num = 17;
				continue;
				IL_01FD:
				num = 7;
				continue;
				IL_03BE:
				num = 16;
			}
		}

		// Token: 0x0600106D RID: 4205 RVA: 0x000B2A84 File Offset: 0x000B1A84
		protected override void EndDataExport()
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜀ(this.ᜄ, this.ᜃ);
					num = 1;
					continue;
				case 1:
					goto IL_006F;
				}
				if (true)
				{
				}
				if (this.ᜃ == this.ᜁ.PageOptions.TrimBox.ᜁ())
				{
					break;
				}
				num = 0;
			}
			IL_006F:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_006F;
			default:
				if (false)
				{
				}
				this.WriteFooter();
				this.ᜀ().ᜀ().ᜋ();
				this.ᜀ().ᜀ().ᜉ();
				base.EndDataExport();
				return;
			}
		}

		// Token: 0x0600106E RID: 4206 RVA: 0x000B2B4C File Offset: 0x000B1B4C
		internal new spr\u2093 ᜀ()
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
			return base.ᜀ() as spr\u2093;
		}

		// Token: 0x0600106F RID: 4207 RVA: 0x000B2B94 File Offset: 0x000B1B94
		protected override Type GetWriterType()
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
			return typeof(spr\u2093);
		}

		// Token: 0x06001070 RID: 4208 RVA: 0x000B2BDC File Offset: 0x000B1BDC
		internal override string NormalString(string S)
		{
			int num = 10;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			StringBuilder stringBuilder = new StringBuilder(S);
			stringBuilder.Replace(HyperlinksCollectionEditor.b("稥", num), HyperlinksCollectionEditor.b("稥琧", num));
			stringBuilder.Replace(HyperlinksCollectionEditor.b("ล", num), HyperlinksCollectionEditor.b("稥'", num));
			stringBuilder.Replace(HyperlinksCollectionEditor.b("༥", num), HyperlinksCollectionEditor.b("稥ħ", num));
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Gets or sets options for the result PDF file.
		/// </summary>
		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06001071 RID: 4209 RVA: 0x000B2C98 File Offset: 0x000B1C98
		// (set) Token: 0x06001072 RID: 4210 RVA: 0x000B2CDC File Offset: 0x000B1CDC
		[Description("Gets or sets options for the result PDF file.")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public PDFOptions PDFOptions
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
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_002F;
						default:
							if (false)
							{
							}
							num = 3;
							continue;
						}
						break;
					case 2:
						this.ᜁ = value;
						num = 0;
						continue;
					case 3:
						if (value != this.ᜁ)
						{
							num = 2;
							continue;
						}
						return;
					case 4:
						if (true)
						{
						}
						break;
					}
					goto IL_002C;
					IL_002F:
					num = 1;
					continue;
					IL_002C:
					if (value != null)
					{
						goto IL_002F;
					}
					break;
				}
			}
		}

		/// <summary>
		/// Gets or sets column width of result file.
		/// </summary>
		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06001073 RID: 4211 RVA: 0x000B2D74 File Offset: 0x000B1D74
		// (set) Token: 0x06001074 RID: 4212 RVA: 0x000B2DB8 File Offset: 0x000B1DB8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Editor("System.Windows.Forms.Design.StringCollectionEditor, System.Design", typeof(UITypeEditor))]
		public new StringListCollection ColumnsWidth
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
				return base.ColumnsWidth;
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
				base.ColumnsWidth = value;
			}
		}

		/// <summary>
		/// Allows you to select string fields that will not be truncated by occurrences of carriage returns. 
		/// </summary>
		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06001075 RID: 4213 RVA: 0x000B2DFC File Offset: 0x000B1DFC
		// (set) Token: 0x06001076 RID: 4214 RVA: 0x000B2E40 File Offset: 0x000B1E40
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Editor("System.Windows.Forms.Design.StringCollectionEditor, System.Design", typeof(UITypeEditor))]
		[Description("Allows you to select string fields that will not be truncated by occurrences of carriage returns.")]
		public new StringListCollection NotTruncatableColumns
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
				return base.NotTruncatableColumns;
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
				base.NotTruncatableColumns = value;
			}
		}

		/// <summary>
		/// Gets or sets the aligments of the exproted columns.
		/// </summary>
		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06001077 RID: 4215 RVA: 0x000B2E84 File Offset: 0x000B1E84
		// (set) Token: 0x06001078 RID: 4216 RVA: 0x000B2EC8 File Offset: 0x000B1EC8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Editor("System.Windows.Forms.Design.StringCollectionEditor, System.Design", typeof(UITypeEditor))]
		public new StringListCollection ColumnsAlign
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
				return base.ColumnsAlign;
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
				base.ColumnsAlign = value;
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06001079 RID: 4217 RVA: 0x000B2F0C File Offset: 0x000B1F0C
		// (set) Token: 0x0600107A RID: 4218 RVA: 0x000B2F50 File Offset: 0x000B1F50
		[Editor(typeof(PDFFileNameEditor), typeof(UITypeEditor))]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[Browsable(true)]
		public new string FileName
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
				return base.FileName;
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
				base.FileName = value;
			}
		}

		/// <summary>
		/// Determines the encoding type of the result file.
		/// </summary>
		// Token: 0x17000247 RID: 583
		// (get) Token: 0x0600107B RID: 4219 RVA: 0x000B2F94 File Offset: 0x000B1F94
		// (set) Token: 0x0600107C RID: 4220 RVA: 0x000B2FD8 File Offset: 0x000B1FD8
		[Description("Determines the encoding type of the result file.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[DefaultValue(PDFEncodingType.ASCII)]
		public new PDFEncodingType DataEncoding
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
				for (;;)
				{
					IL_0014:
					this.ᜅ = value;
					for (;;)
					{
						IL_001D:
						if (true)
						{
						}
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_001D;
								default:
									if (false)
									{
									}
									switch (value)
									{
									case PDFEncodingType.ASCII:
										goto IL_008B;
									case PDFEncodingType.OEM:
										goto IL_006F;
									case PDFEncodingType.UTF8:
										goto IL_00A4;
									default:
										num = 1;
										continue;
									}
									break;
								}
								break;
							case 1:
								num = 2;
								continue;
							case 2:
								goto IL_00A2;
							}
							goto IL_0014;
						}
					}
				}
				IL_006F:
				this.m_currEncoding = Encoding.GetEncoding(base.Culture.TextInfo.OEMCodePage);
				return;
				IL_008B:
				this.m_currEncoding = new ASCIIEncoding();
				return;
				IL_00A2:
				this.m_currEncoding = new ASCIIEncoding();
				return;
				IL_00A4:
				this.m_currEncoding = new UTF8Encoding();
			}
		}

		/// <summary>
		/// Gets or sets width of each column  in the result file is set automatically.
		/// </summary>
		// Token: 0x17000248 RID: 584
		// (get) Token: 0x0600107D RID: 4221 RVA: 0x000B30A0 File Offset: 0x000B20A0
		// (set) Token: 0x0600107E RID: 4222 RVA: 0x000B30E4 File Offset: 0x000B20E4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[DefaultValue(true)]
		public new bool AutoFitColWidth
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
				return base.AutoFitColWidth;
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
				base.AutoFitColWidth = value;
			}
		}

		/// <summary>
		/// Indicate whether export long char/binary column.
		/// </summary>
		// Token: 0x17000249 RID: 585
		// (get) Token: 0x0600107F RID: 4223 RVA: 0x000B3128 File Offset: 0x000B2128
		// (set) Token: 0x06001080 RID: 4224 RVA: 0x000B316C File Offset: 0x000B216C
		[DefaultValue(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[Description("Indicate whether export long char/binary column.")]
		[Browsable(true)]
		public new bool ExportLongColumn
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
				return base.ExportLongColumn;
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
				base.ExportLongColumn = value;
			}
		}

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x06001081 RID: 4225 RVA: 0x000B31B0 File Offset: 0x000B21B0
		// (remove) Token: 0x06001082 RID: 4226 RVA: 0x000B31F4 File Offset: 0x000B21F4
		protected new event CellParamsEventHandler GetCellParams
		{
			add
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
				base.GetCellParams += value;
			}
			remove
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
				base.GetCellParams -= value;
			}
		}

		// Token: 0x04000BEE RID: 3054
		private new License ᜀ;

		// Token: 0x04000BEF RID: 3055
		private int[] \u2593\u008D\u0097\u0099;

		// Token: 0x04000BF0 RID: 3056
		private new PDFOptions ᜁ = new PDFOptions();

		// Token: 0x04000BF1 RID: 3057
		private byte[] \u2460\u00A4\u00A1\u0088;

		// Token: 0x04000BF2 RID: 3058
		private new ArrayList ᜂ = new ArrayList();

		// Token: 0x04000BF3 RID: 3059
		private long[] \u2609\u00AB\u0094\u00A1;

		// Token: 0x04000BF4 RID: 3060
		private long \u2593\u00A9\u0099\u00AE;

		// Token: 0x04000BF5 RID: 3061
		private new int ᜃ;

		// Token: 0x04000BF6 RID: 3062
		private new int ᜄ;

		// Token: 0x04000BF7 RID: 3063
		private PDFEncodingType ᜅ;
	}
}
