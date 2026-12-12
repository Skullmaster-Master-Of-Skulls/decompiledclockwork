using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using System.IO;
using System.Threading;
using System.Web;
using Spire.DataExport.CollectionEditors;
using Spire.DataExport.Collections;
using Spire.DataExport.Common;
using Spire.DataExport.Delegates;
using Spire.DataExport.Forms;
using Spire.DataExport.License;
using Spire.DataExport.PropEditors;
using Spire.DataExport.Utils;

namespace Spire.DataExport.TXT
{
	/// <summary>
	/// The TXTExport is the export component for data exporting into TXT, CSV, DIFF, SYLK file format.
	/// </summary>
	// Token: 0x0200020B RID: 523
	[LicenseProvider(typeof(DataExportLicenseProvider))]
	[ToolboxItem(true)]
	public class TXTExport : FormatTextExport
	{
		// Token: 0x06000FA9 RID: 4009 RVA: 0x000A7C24 File Offset: 0x000A6C24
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
			this.ᜂ = new CSVOption(this);
		}

		// Token: 0x06000FAA RID: 4010 RVA: 0x000A7C94 File Offset: 0x000A6C94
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
						if (this.ᜂ != null)
						{
							num = 4;
							continue;
						}
						goto IL_00B7;
					case 1:
						goto IL_00B7;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00B7;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 3:
						goto IL_0076;
					case 4:
						this.ᜂ.Dispose();
						this.ᜂ = null;
						num = 1;
						continue;
					case 5:
						this.ᜀ.Dispose();
						this.ᜀ = null;
						if (true)
						{
						}
						num = 3;
						continue;
					case 6:
						goto IL_00C2;
					}
					if (this.ᜀ != null)
					{
						num = 5;
						continue;
					}
					IL_0076:
					num = 0;
					continue;
					IL_00B7:
					num = 6;
				}
				IL_00C2:;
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
		// Token: 0x06000FAB RID: 4011 RVA: 0x000A7D88 File Offset: 0x000A6D88
		public override void SaveToFile()
		{
			for (;;)
			{
				IL_0042:
				spr\u2561.ᜀ = this.ᜁ;
				int num = 2;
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
							if (Environment.UserInteractive)
							{
								if (true)
								{
								}
								num = 3;
								continue;
							}
							goto IL_009C;
						case 1:
							num = 0;
							continue;
						case 2:
							if (this.ᜁ)
							{
								num = 1;
								continue;
							}
							goto IL_009C;
						case 3:
							AboutDataExport.ShowAbout(false);
							goto IL_006E;
						case 4:
							goto IL_0076;
						}
						goto IL_0042;
					}
					IL_006E:
					num = 4;
				}
			}
			IL_0076:
			IL_009C:
			base.SaveToFile();
		}

		// Token: 0x06000FAC RID: 4012 RVA: 0x000A7E38 File Offset: 0x000A6E38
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

		// Token: 0x06000FAD RID: 4013 RVA: 0x000A7E80 File Offset: 0x000A6E80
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
		// Token: 0x06000FAE RID: 4014 RVA: 0x000A7ED0 File Offset: 0x000A6ED0
		public void SaveToHttpResponse(string FileName, HttpResponse response, SaveType saveType)
		{
			int num = 5;
			spr\u2561.ᜀ = this.ᜁ;
			MemoryStream memoryStream = new MemoryStream();
			try
			{
				for (;;)
				{
					base.SaveToStream(memoryStream);
					TextExportType exportType = this.ExportType;
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_013F;
						case 1:
							switch (exportType)
							{
							case TextExportType.TXT:
								base.ExportToHttpResponse(FileName, memoryStream, HyperlinksCollectionEditor.b("䀠匢唤䬦䀨䠪䰬嬮堰尲嬴ᠶ䴸䌺䤼", num), response, saveType);
								num2 = 0;
								continue;
							case TextExportType.CSV:
								base.ExportToHttpResponse(FileName, memoryStream, HyperlinksCollectionEditor.b("䀠匢唤䬦䀨䠪䰬嬮堰尲嬴ᠶ娸䠺䬼", num), response, saveType);
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_013F;
								default:
									if (false)
									{
									}
									num2 = 5;
									continue;
								}
								break;
							case TextExportType.DIF:
								base.ExportToHttpResponse(FileName, memoryStream, HyperlinksCollectionEditor.b("䀠匢唤䬦䀨䠪䰬嬮堰尲嬴ᠶ崸刺嬼", num), response, saveType);
								num2 = 3;
								continue;
							case TextExportType.SYLK:
								base.ExportToHttpResponse(FileName, memoryStream, HyperlinksCollectionEditor.b("䀠匢唤䬦䀨䠪䰬嬮堰尲嬴ᠶ䨸䈺儼吾", num), response, saveType);
								num2 = 4;
								continue;
							default:
								num2 = 6;
								continue;
							}
							break;
						case 2:
							goto IL_013F;
						case 3:
							goto IL_013F;
						case 4:
							goto IL_013F;
						case 5:
							if (true)
							{
							}
							goto IL_013F;
						case 6:
							num2 = 2;
							continue;
						case 7:
							goto IL_014A;
						}
						break;
						IL_013F:
						num2 = 7;
					}
				}
				IL_014A:;
			}
			finally
			{
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0183;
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
				IL_0183:;
			}
		}

		/// <summary>
		/// Save export data to the http response.
		/// </summary>
		/// <param name="FileName">File Name</param>
		/// <param name="response">Http response</param>
		// Token: 0x06000FAF RID: 4015 RVA: 0x000A808C File Offset: 0x000A708C
		public void SaveToHttpResponse(string FileName, HttpResponse response)
		{
			int num = 9;
			spr\u2561.ᜀ = this.ᜁ;
			MemoryStream memoryStream = new MemoryStream();
			try
			{
				for (;;)
				{
					base.SaveToStream(memoryStream);
					TextExportType exportType = this.ExportType;
					int num2 = 5;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_014A;
						case 1:
							goto IL_013F;
						case 2:
							goto IL_013F;
						case 3:
							num2 = 4;
							continue;
						case 4:
							goto IL_013F;
						case 5:
							switch (exportType)
							{
							case TextExportType.TXT:
								base.ExportToHttpResponse(FileName, memoryStream, HyperlinksCollectionEditor.b("䐤圦夨䜪䐬䰮倰䜲尴堶圸ᐺ䤼䜾㕀", num), response, SaveType.Attachment);
								num2 = 2;
								continue;
							case TextExportType.CSV:
								base.ExportToHttpResponse(FileName, memoryStream, HyperlinksCollectionEditor.b("䐤圦夨䜪䐬䰮倰䜲尴堶圸ᐺ帼䰾㝀", num), response, SaveType.Attachment);
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_013F;
								default:
									if (false)
									{
									}
									num2 = 7;
									continue;
								}
								break;
							case TextExportType.DIF:
								base.ExportToHttpResponse(FileName, memoryStream, HyperlinksCollectionEditor.b("䐤圦夨䜪䐬䰮倰䜲尴堶圸ᐺ夼嘾❀", num), response, SaveType.Attachment);
								num2 = 1;
								continue;
							case TextExportType.SYLK:
								base.ExportToHttpResponse(FileName, memoryStream, HyperlinksCollectionEditor.b("䐤圦夨䜪䐬䰮倰䜲尴堶圸ᐺ丼䘾ⵀ⡂", num), response, SaveType.Attachment);
								num2 = 6;
								continue;
							default:
								num2 = 3;
								continue;
							}
							break;
						case 6:
							if (true)
							{
							}
							goto IL_013F;
						case 7:
							goto IL_013F;
						}
						break;
						IL_013F:
						num2 = 0;
					}
				}
				IL_014A:;
			}
			finally
			{
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						((IDisposable)memoryStream).Dispose();
						num2 = 2;
						continue;
					case 2:
						goto IL_0183;
					}
					if (memoryStream == null)
					{
						break;
					}
					num2 = 0;
				}
				IL_0183:;
			}
		}

		/// <summary>
		/// Save export data to the http response.
		/// </summary>
		/// <param name="response">Http response</param>
		// Token: 0x06000FB0 RID: 4016 RVA: 0x000A8248 File Offset: 0x000A7248
		public void SaveToHttpResponse(HttpResponse response)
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
			spr\u2561.ᜀ = this.ᜁ;
			this.SaveToHttpResponse(this.FileName, response);
		}

		// Token: 0x06000FB1 RID: 4017 RVA: 0x000A829C File Offset: 0x000A729C
		protected override void BeginDataExport()
		{
			int num = 11;
			switch (0)
			{
			default:
				for (;;)
				{
					base.BeginDataExport();
					this.AutoFitColWidth &= this.ExportType == TextExportType.TXT;
					TextExportType exportType = this.ExportType;
					int num2 = 4;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (base.DataSource == ExportSource.SqlCommand)
							{
								num2 = 10;
								continue;
							}
							goto IL_0135;
						case 1:
							goto IL_04C5;
						case 2:
							goto IL_0380;
						case 3:
							goto IL_03A9;
						case 4:
							switch (exportType)
							{
							case TextExportType.TXT:
								num2 = 8;
								continue;
							case TextExportType.CSV:
							{
								if (true)
								{
								}
								int num3 = 0;
								num2 = 7;
								continue;
							}
							case TextExportType.DIF:
								this.ᜅ = 0;
								base.ᜀ().ᜇ(HyperlinksCollectionEditor.b("猦栨椪愬樮", num));
								base.ᜀ().ᜇ(HyperlinksCollectionEditor.b("ᜦԨᨪ", num));
								base.ᜀ().ᜇ(HyperlinksCollectionEditor.b("Ԧ", num) + base.Title + HyperlinksCollectionEditor.b("Ԧ", num));
								base.ᜀ().ᜇ(HyperlinksCollectionEditor.b("焦氨株礬怮挰怲", num));
								base.ᜀ().ᜇ(HyperlinksCollectionEditor.b("ᜦԨ", num) + base.ColumnsExport.Count.ToString());
								base.ᜀ().ᜇ(HyperlinksCollectionEditor.b("Ԧନ", num));
								base.ᜀ().ᜇ(HyperlinksCollectionEditor.b("猦簨笪愬樮戰", num));
								this.ᜄ = ExportState.Fetching;
								num2 = 0;
								continue;
							case TextExportType.SYLK:
								goto IL_0515;
							default:
								num2 = 5;
								continue;
							}
							break;
						case 5:
							goto IL_00A2;
						case 6:
						{
							int num3;
							if (num3 >= base.Header.Count)
							{
								num2 = 3;
								continue;
							}
							base.ᜀ().ᜇ(base.Header[num3]);
							num3++;
							num2 = 2;
							continue;
						}
						case 7:
							goto IL_0380;
						case 8:
							if (base.Title.Length > 0)
							{
								num2 = 9;
								continue;
							}
							goto IL_04C5;
						case 9:
							goto IL_0301;
						case 10:
							Monitor.Enter(this);
							spr\u2059.ᜀ = base.SQLCommand.ExecuteReader();
							num2 = 11;
							continue;
						case 11:
							goto IL_0135;
						case 12:
							goto IL_04DD;
						}
						break;
						IL_0301:
						base.ᜀ().ᜇ(base.Title);
						base.ᜀ().ᜀ('-', 80);
						base.ᜀ().ᜌ();
						num2 = 1;
						continue;
						try
						{
							IL_0135:
							for (;;)
							{
								base.First();
								base.Skip(base.SkipRows);
								base.RowsCount = 0;
								num2 = 8;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										num2 = 3;
										continue;
									case 1:
										num2 = 4;
										continue;
									case 2:
										goto IL_0293;
									case 3:
										if (!base.CanContinue())
										{
											num2 = 6;
											continue;
										}
										goto IL_021A;
									case 4:
										if (base.MaxRows != 0)
										{
											num2 = 13;
											continue;
										}
										goto IL_0262;
									case 5:
										if (base.Stoped)
										{
											num2 = 0;
											continue;
										}
										goto IL_021A;
									case 6:
										num2 = 9;
										continue;
									case 7:
										goto IL_0240;
									case 8:
										goto IL_0240;
									case 9:
										goto IL_0215;
									case 10:
										goto IL_0287;
									case 11:
										if (!base.EndOfFile())
										{
											num2 = 1;
											continue;
										}
										goto IL_0287;
									case 12:
										if (base.RowsCount >= base.MaxRows)
										{
											num2 = 10;
											continue;
										}
										goto IL_0262;
									case 13:
										num2 = 12;
										continue;
									}
									break;
									IL_021A:
									base.Next();
									this.RaiseRecordFetched(base.RowsCount);
									Thread.Sleep(0);
									num2 = 7;
									continue;
									IL_0240:
									num2 = 11;
									continue;
									IL_0262:
									num2 = 5;
									continue;
									IL_0287:
									num2 = 2;
								}
							}
							IL_0215:
							return;
							IL_0293:
							goto IL_00A7;
						}
						finally
						{
							num2 = 2;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_02FE;
								case 1:
									spr\u2059.ᜀ.Close();
									Monitor.Exit(this);
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0300;
									default:
										if (false)
										{
										}
										num2 = 0;
										continue;
									}
									break;
								}
								if (base.DataSource != ExportSource.SqlCommand)
								{
									break;
								}
								num2 = 1;
							}
							IL_02FE:
							IL_0300:;
						}
						goto IL_0301;
						IL_0380:
						num2 = 6;
						continue;
						IL_04C5:
						IEnumerator enumerator = base.Header.GetEnumerator();
						num2 = 12;
					}
				}
				IL_00A2:
				return;
				IL_00A7:
				base.ᜀ().ᜇ(HyperlinksCollectionEditor.b("ᜦԨ", num) + this.ᜅ.ToString());
				base.ᜀ().ᜇ(HyperlinksCollectionEditor.b("Ԧନ", num));
				base.ᜀ().ᜇ(HyperlinksCollectionEditor.b("挦栨缪氬", num));
				base.ᜀ().ᜇ(HyperlinksCollectionEditor.b("ᜦԨᬪ", num));
				base.ᜀ().ᜇ(HyperlinksCollectionEditor.b("Ԧନ", num));
				return;
				IL_03A9:
				return;
				IL_04DD:
				try
				{
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 1:
						{
							IEnumerator enumerator;
							if (!enumerator.MoveNext())
							{
								num2 = 4;
								continue;
							}
							string text = (string)enumerator.Current;
							base.ᜀ().ᜇ(text);
							num2 = 0;
							continue;
						}
						case 2:
							goto IL_059F;
						case 4:
							num2 = 2;
							continue;
						}
						IL_057A:
						num2 = 1;
						continue;
						goto IL_057A;
					}
					IL_059F:
					return;
				}
				finally
				{
					for (;;)
					{
						IEnumerator enumerator;
						IDisposable disposable = enumerator as IDisposable;
						int num2 = 0;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								if (disposable != null)
								{
									num2 = 2;
									continue;
								}
								goto IL_05EB;
							case 1:
								goto IL_05E9;
							case 2:
								disposable.Dispose();
								num2 = 1;
								continue;
							}
							break;
						}
					}
					IL_05E9:
					IL_05EB:;
				}
				return;
				IL_0515:
				base.ᜀ().ᜇ(HyperlinksCollectionEditor.b("渦洨ဪ紬礮瀰怲瘴縶瀸縺攼漾เᅂᅄ", num));
				return;
			}
		}

		// Token: 0x06000FB2 RID: 4018 RVA: 0x000A88F4 File Offset: 0x000A78F4
		protected override string GetColumnTitle(int Index)
		{
			int num = 18;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					text = base.GetColumnTitle(Index);
					string text2 = string.Empty;
					TextExportType exportType = this.ExportType;
					int num2 = 13;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							ColumAlign colAlign;
							switch (colAlign)
							{
							case ColumAlign.Left:
								text = base.ᜀ().ᜁ(text, ' ', base.ColumnsExport[Index].Width);
								num2 = 1;
								continue;
							case ColumAlign.Center:
								if (true)
								{
								}
								text = base.ᜀ().ᜂ(text, ' ', base.ColumnsExport[Index].Width);
								num2 = 21;
								continue;
							case ColumAlign.Right:
								text = base.ᜀ().ᜀ(text, ' ', base.ColumnsExport[Index].Width);
								num2 = 11;
								continue;
							default:
								num2 = 9;
								continue;
							}
							break;
						}
						case 1:
							goto IL_02A2;
						case 2:
							if (this.ᜂ.AllowQuote)
							{
								num2 = 17;
								continue;
							}
							goto IL_032A;
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_009D;
							default:
								if (false)
								{
								}
								text = spr\u2059.ᜀ(text, this.ᜂ.Quote);
								num2 = 20;
								continue;
							}
							break;
						case 4:
							return text;
						case 5:
							goto IL_02A2;
						case 6:
							return text;
						case 7:
							return text;
						case 8:
							return text;
						case 9:
							num2 = 5;
							continue;
						case 10:
							if (Index == 0)
							{
								num2 = 18;
								continue;
							}
							goto IL_021A;
						case 11:
							goto IL_02A2;
						case 12:
							goto IL_021A;
						case 13:
							goto IL_009D;
						case 14:
							num2 = 7;
							continue;
						case 15:
							if (this.ᜃ > 0)
							{
								num2 = 19;
								continue;
							}
							return text;
						case 16:
							if (this.ᜂ.Quote != '\0')
							{
								num2 = 3;
								continue;
							}
							goto IL_032A;
						case 17:
							num2 = 16;
							continue;
						case 18:
							text2 = HyperlinksCollectionEditor.b("\u032dįḱг㬵㈷砹猻樽䴿䡁", num);
							num2 = 12;
							continue;
						case 19:
							text = base.ᜀ().ᜁ(text, ' ', text.Length + this.ᜃ);
							num2 = 4;
							continue;
						case 20:
							goto IL_032A;
						case 21:
							goto IL_02A2;
						case 22:
							return text;
						}
						break;
						IL_009D:
						switch (exportType)
						{
						case TextExportType.TXT:
						{
							ColumAlign colAlign = base.ColumnsExport[Index].ColAlign;
							num2 = 0;
							continue;
						}
						case TextExportType.CSV:
							num2 = 2;
							continue;
						case TextExportType.DIF:
							num2 = 10;
							continue;
						case TextExportType.SYLK:
							text = string.Concat(new string[]
							{
								HyperlinksCollectionEditor.b("洭ଯ樱", num),
								Convert.ToString(Index + 1),
								HyperlinksCollectionEditor.b("ᔭ椯\u0331༳紵ᨷ", num),
								text,
								HyperlinksCollectionEditor.b("భ㴯㠱", num)
							});
							num2 = 22;
							continue;
						default:
							num2 = 14;
							continue;
						}
						IL_021A:
						text = text2 + HyperlinksCollectionEditor.b("Ἥ\u1c2fȱ㤳㰵ᨷ", num) + text + HyperlinksCollectionEditor.b("భ㴯㠱", num);
						num2 = 6;
						continue;
						IL_02A2:
						num2 = 15;
						continue;
						IL_032A:
						text += this.ᜂ.Separator;
						num2 = 8;
					}
				}
				return text;
			}
			}
		}

		// Token: 0x06000FB3 RID: 4019 RVA: 0x000A8CB4 File Offset: 0x000A7CB4
		protected override string GetColumnValue(ColExport ExportColExport)
		{
			int num = 13;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					text = string.Empty;
					int columnIndex = ExportColExport.ColumnIndex;
					TextExportType exportType = this.ExportType;
					int num2 = 22;
					for (;;)
					{
						string text2;
						ColExportType colExportType;
						switch (num2)
						{
						case 0:
							num2 = 34;
							continue;
						case 1:
							goto IL_057D;
						case 2:
							if (text2 != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_02FC;
						case 3:
						{
							ColumAlign colAlign;
							switch (colAlign)
							{
							case ColumAlign.Left:
								text = base.ᜀ().ᜁ(text, ' ', base.ColumnsExport[columnIndex].Width);
								num2 = 33;
								continue;
							case ColumAlign.Center:
								text = base.ᜀ().ᜂ(text, ' ', base.ColumnsExport[columnIndex].Width);
								num2 = 1;
								continue;
							case ColumAlign.Right:
								text = base.ᜀ().ᜀ(text, ' ', base.ColumnsExport[columnIndex].Width);
								num2 = 26;
								continue;
							default:
								num2 = 0;
								continue;
							}
							break;
						}
						case 4:
							goto IL_017E;
						case 5:
							text += HyperlinksCollectionEditor.b("ШᨪĬἮ㰰㤲", num);
							text += HyperlinksCollectionEditor.b("欨搪礬∮㬰", num);
							num2 = 25;
							continue;
						case 6:
							return text;
						case 7:
							num2 = 24;
							continue;
						case 8:
						{
							string[] array;
							array[3] = Convert.ToString(base.RowsCount + 1 + (base.AddTitles ? 1 : 0) + (base.Options.InsertRowAfterTitle ? 1 : 0));
							array[4] = HyperlinksCollectionEditor.b("ረ怪༬", num);
							array[5] = base.GetColumnValue(ExportColExport);
							array[6] = HyperlinksCollectionEditor.b("ନ☪✬", num);
							text = string.Concat(array);
							num2 = 17;
							continue;
						}
						case 9:
							return text;
						case 10:
							text = text + string.Format(HyperlinksCollectionEditor.b("\u1928ܪ嘬Ἦ䰰", num), base.GetColumnValue(ExportColExport)) + HyperlinksCollectionEditor.b("␨K", num);
							text += HyperlinksCollectionEditor.b("缨☪✬", num);
							num2 = 29;
							continue;
						case 11:
							if (this.ᜂ.AllowQuote)
							{
								num2 = 28;
								continue;
							}
							goto IL_017E;
						case 12:
							return text;
						case 13:
							if (this.ᜂ.Quote != '\0')
							{
								goto IL_0150;
							}
							goto IL_017E;
						case 14:
							if (this.ᜃ > 0)
							{
								num2 = 32;
								continue;
							}
							return text;
						case 15:
							if (columnIndex == 0)
							{
								num2 = 5;
								continue;
							}
							goto IL_01F6;
						case 16:
							if (colExportType != ColExportType.Binary)
							{
								num2 = 31;
								continue;
							}
							text += HyperlinksCollectionEditor.b("ᠨܪᴬ∮㬰", num);
							text = text + HyperlinksCollectionEditor.b("ନ", num) + base.GetColumnValue(ExportColExport) + HyperlinksCollectionEditor.b("ନ☪✬", num);
							num2 = 12;
							continue;
						case 17:
							return text;
						case 18:
							if (colExportType != ColExportType.String)
							{
								num2 = 30;
								continue;
							}
							text += HyperlinksCollectionEditor.b("ᠨܪᴬ∮㬰", num);
							text2 = base.GetColumnValue(ExportColExport);
							num2 = 2;
							continue;
						case 19:
							num2 = 9;
							continue;
						case 20:
							text = spr\u2059.ᜀ(text, this.ᜂ.Quote);
							num2 = 4;
							continue;
						case 21:
							goto IL_02FC;
						case 22:
							switch (exportType)
							{
							case TextExportType.TXT:
							{
								text = base.GetColumnValue(ExportColExport);
								ColumAlign colAlign = base.ColumnsExport[columnIndex].ColAlign;
								num2 = 3;
								continue;
							}
							case TextExportType.CSV:
								text = base.GetColumnValue(ExportColExport);
								num2 = 11;
								continue;
							case TextExportType.DIF:
								num2 = 15;
								continue;
							case TextExportType.SYLK:
							{
								string[] array = new string[7];
								array[0] = HyperlinksCollectionEditor.b("樨ဪ甬", num);
								array[1] = Convert.ToString(columnIndex + 1);
								array[2] = HyperlinksCollectionEditor.b("ረ爪", num);
								num2 = 8;
								continue;
							}
							default:
								num2 = 19;
								continue;
							}
							break;
						case 23:
							return text;
						case 24:
							if (text2.Length > 0)
							{
								num2 = 27;
								continue;
							}
							goto IL_02FC;
						case 25:
							goto IL_01F6;
						case 26:
							goto IL_057D;
						case 27:
							text2 = text2.Replace(HyperlinksCollectionEditor.b("ନ", num), HyperlinksCollectionEditor.b("ନप", num));
							num2 = 21;
							continue;
						case 28:
							num2 = 13;
							continue;
						case 29:
							return text;
						case 30:
							num2 = 16;
							continue;
						case 31:
							num2 = 10;
							continue;
						case 32:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0150;
							default:
								if (false)
								{
								}
								text = base.ᜀ().ᜁ(text, ' ', text.Length + this.ᜃ);
								num2 = 35;
								continue;
							}
							break;
						case 33:
							goto IL_057D;
						case 34:
							goto IL_057D;
						case 35:
							return text;
						}
						break;
						IL_0150:
						num2 = 20;
						continue;
						IL_017E:
						text += this.ᜂ.Separator;
						num2 = 6;
						continue;
						IL_01F6:
						colExportType = base.ColumnsExport[columnIndex].ColExportType;
						if (true)
						{
						}
						num2 = 18;
						continue;
						IL_02FC:
						text = text + HyperlinksCollectionEditor.b("ନ", num) + text2 + HyperlinksCollectionEditor.b("ନ☪✬", num);
						num2 = 23;
						continue;
						IL_057D:
						num2 = 14;
					}
				}
				return text;
			}
			}
		}

		// Token: 0x06000FB4 RID: 4020 RVA: 0x000A92A8 File Offset: 0x000A82A8
		protected override string GetCaptionRow()
		{
			int num = 11;
			string text;
			for (;;)
			{
				text = base.GetCaptionRow();
				int num2 = 7;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 3;
						continue;
					case 1:
						text = text.Remove(text.Length - 1, 1);
						num2 = 2;
						continue;
					case 2:
						goto IL_0082;
					case 3:
						if (text.Length > 0)
						{
							num2 = 1;
							continue;
						}
						goto IL_0082;
					case 4:
						if (this.ᜁ != TextExportType.CSV)
						{
							if (true)
							{
							}
							num2 = 8;
							continue;
						}
						goto IL_00C9;
					case 5:
						goto IL_00C9;
					case 6:
						goto IL_010B;
					case 7:
						if (this.ᜁ == TextExportType.CSV)
						{
							num2 = 0;
							continue;
						}
						goto IL_0082;
					case 8:
						goto IL_0065;
					case 9:
						if (this.ᜁ == TextExportType.TXT)
						{
							num2 = 5;
							continue;
						}
						goto IL_010B;
					}
					break;
					IL_0065:
					num2 = 9;
					continue;
					IL_010B:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0065;
					default:
						goto IL_0121;
					}
					IL_0082:
					num2 = 4;
					continue;
					IL_00C9:
					text += HyperlinksCollectionEditor.b("⨦⌨", num);
					num2 = 6;
				}
			}
			IL_0121:
			if (false)
			{
			}
			return text;
		}

		// Token: 0x06000FB5 RID: 4021 RVA: 0x000A93E0 File Offset: 0x000A83E0
		protected override void WriteTitleRow()
		{
			if (true)
			{
			}
			for (;;)
			{
				string captionRow = this.GetCaptionRow();
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (captionRow != string.Empty)
						{
							num = 1;
							continue;
						}
						return;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							base.ᜀ().ᜆ(captionRow);
							num = 2;
							continue;
						}
						break;
					case 2:
						return;
					}
					break;
				}
			}
		}

		// Token: 0x06000FB6 RID: 4022 RVA: 0x000A946C File Offset: 0x000A846C
		protected override void WriteBlankRow()
		{
			int num = 4;
			for (;;)
			{
				TextExportType exportType = this.ExportType;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_007A;
					case 1:
						goto IL_007A;
					case 2:
						goto IL_009B;
					case 3:
					{
						int num3;
						if (num3 >= base.ExportRowExport.Count)
						{
							num2 = 2;
							continue;
						}
						base.ᜀ().ᜇ(HyperlinksCollectionEditor.b("ᄟมᐣ", num));
						base.ᜀ().ᜇ(HyperlinksCollectionEditor.b("ȟ!", num));
						num3++;
						num2 = 1;
						continue;
					}
					case 4:
						switch (exportType)
						{
						case TextExportType.TXT:
						case TextExportType.CSV:
							goto IL_012E;
						case TextExportType.DIF:
						{
							base.ᜀ().ᜇ(HyperlinksCollectionEditor.b("ടጡ\u0823ᘥ", num));
							base.ᜀ().ᜇ(HyperlinksCollectionEditor.b("戟洡瀣", num));
							int num3 = 0;
							num2 = 0;
							continue;
						}
						default:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_012E;
							default:
								if (false)
								{
								}
								num2 = 5;
								continue;
							}
							break;
						}
						break;
					case 5:
						return;
					}
					break;
					IL_007A:
					num2 = 3;
				}
			}
			return;
			IL_009B:
			if (true)
			{
			}
			return;
			IL_012E:
			base.ᜀ().ᜇ(string.Empty);
		}

		// Token: 0x06000FB7 RID: 4023 RVA: 0x000A95B8 File Offset: 0x000A85B8
		protected override string GetDataRow(bool NeedFormat)
		{
			int num = 11;
			string text;
			for (;;)
			{
				text = base.GetDataRow(NeedFormat);
				int num2 = 8;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.ᜁ == TextExportType.TXT)
						{
							if (true)
							{
							}
							num2 = 4;
							continue;
						}
						goto IL_010F;
					case 1:
						num2 = 7;
						continue;
					case 2:
						goto IL_0066;
					case 3:
						text = text.Remove(text.Length - 1, 1);
						num2 = 9;
						continue;
					case 4:
						goto IL_00CD;
					case 5:
						if (this.ᜁ != TextExportType.CSV)
						{
							num2 = 2;
							continue;
						}
						goto IL_00CD;
					case 6:
						goto IL_010F;
					case 7:
						if (text.Length > 0)
						{
							num2 = 3;
							continue;
						}
						goto IL_008B;
					case 8:
						if (this.ᜁ == TextExportType.CSV)
						{
							num2 = 1;
							continue;
						}
						goto IL_008B;
					case 9:
						goto IL_008B;
					}
					break;
					IL_0066:
					num2 = 0;
					continue;
					IL_010F:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0066;
					default:
						goto IL_0125;
					}
					IL_008B:
					num2 = 5;
					continue;
					IL_00CD:
					text += HyperlinksCollectionEditor.b("⨦⌨", num);
					num2 = 6;
				}
			}
			IL_0125:
			if (false)
			{
			}
			return text;
		}

		// Token: 0x06000FB8 RID: 4024 RVA: 0x000A96F4 File Offset: 0x000A86F4
		protected override void WriteRow()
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
			base.ᜀ().ᜆ(this.GetDataRow(true));
		}

		// Token: 0x06000FB9 RID: 4025 RVA: 0x000A9744 File Offset: 0x000A8744
		protected override void EndDataExport()
		{
			int num = 10;
			switch (0)
			{
			default:
				for (;;)
				{
					if (true)
					{
					}
					TextExportType exportType = this.ExportType;
					int num2 = 5;
					for (;;)
					{
						IEnumerator enumerator;
						switch (num2)
						{
						case 0:
							goto IL_01E3;
						case 1:
							goto IL_00D8;
						case 2:
							try
							{
								num2 = 4;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										num2 = 3;
										continue;
									case 2:
									{
										if (!enumerator.MoveNext())
										{
											num2 = 0;
											continue;
										}
										string text = (string)enumerator.Current;
										base.ᜀ().ᜇ(text);
										num2 = 1;
										continue;
									}
									case 3:
										goto IL_0258;
									}
									IL_0233:
									num2 = 2;
									continue;
									goto IL_0233;
								}
								IL_0258:
								goto IL_02DE;
							}
							finally
							{
								for (;;)
								{
									IDisposable disposable = enumerator as IDisposable;
									num2 = 0;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											if (disposable != null)
											{
												num2 = 1;
												continue;
											}
											goto IL_02C0;
										case 1:
											switch ((1 == 1) ? 1 : 0)
											{
											case 0:
											case 2:
												goto IL_02C0;
											default:
												if (false)
												{
												}
												disposable.Dispose();
												num2 = 2;
												continue;
											}
											break;
										case 2:
											goto IL_02BE;
										}
										break;
									}
								}
								IL_02BE:
								IL_02C0:;
							}
							goto IL_02C1;
						case 3:
							goto IL_01AD;
						case 4:
							goto IL_01B9;
						case 5:
							switch (exportType)
							{
							case TextExportType.TXT:
								goto IL_02C1;
							case TextExportType.CSV:
							{
								IEnumerator enumerator2 = base.Footer.GetEnumerator();
								num2 = 6;
								continue;
							}
							case TextExportType.DIF:
								base.ᜀ().ᜇ(HyperlinksCollectionEditor.b("ଥ\u1927ة\u1c2b", num));
								base.ᜀ().ᜇ(HyperlinksCollectionEditor.b("挥朧温", num));
								num2 = 1;
								continue;
							case TextExportType.SYLK:
								base.ᜀ().ᜇ(HyperlinksCollectionEditor.b("挥", num));
								num2 = 0;
								continue;
							default:
								num2 = 3;
								continue;
							}
							break;
						case 6:
							try
							{
								num2 = 0;
								for (;;)
								{
									switch (num2)
									{
									case 2:
										num2 = 3;
										continue;
									case 3:
										goto IL_015F;
									case 4:
									{
										IEnumerator enumerator2;
										if (!enumerator2.MoveNext())
										{
											num2 = 2;
											continue;
										}
										string text2 = (string)enumerator2.Current;
										base.ᜀ().ᜇ(text2 + this.ᜂ.Separator);
										num2 = 1;
										continue;
									}
									}
									IL_0105:
									num2 = 4;
									continue;
									goto IL_0105;
								}
								IL_015F:
								goto IL_02DE;
							}
							finally
							{
								for (;;)
								{
									IEnumerator enumerator2;
									IDisposable disposable2 = enumerator2 as IDisposable;
									num2 = 0;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											if (disposable2 != null)
											{
												num2 = 2;
												continue;
											}
											goto IL_01AC;
										case 1:
											goto IL_01AA;
										case 2:
											disposable2.Dispose();
											num2 = 1;
											continue;
										}
										break;
									}
								}
								IL_01AA:
								IL_01AC:;
							}
							goto IL_01AD;
						}
						break;
						IL_01AD:
						num2 = 4;
						continue;
						IL_02C1:
						enumerator = base.Footer.GetEnumerator();
						num2 = 2;
					}
				}
				IL_00D8:
				IL_01B9:
				IL_01E3:
				IL_02DE:
				base.EndDataExport();
				return;
			}
		}

		// Token: 0x06000FBA RID: 4026 RVA: 0x000A9A54 File Offset: 0x000A8A54
		protected virtual void RaiseRecordFetched(int RecNo)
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
			base.ᜂ(this, RecNo);
		}

		/// <summary>
		/// Stops the current process of Save method invocation.
		/// </summary>
		// Token: 0x06000FBB RID: 4027 RVA: 0x000A9A98 File Offset: 0x000A8A98
		public override void Stop()
		{
			int num = 15;
			switch (0)
			{
			default:
				for (;;)
				{
					TextExportType textExportType = this.ᜁ;
					int num2 = 9;
					for (;;)
					{
						ExportState exportState;
						switch (num2)
						{
						case 0:
							goto IL_0232;
						case 1:
							try
							{
								num2 = 1;
								for (;;)
								{
									switch (num2)
									{
									case 0:
									{
										IEnumerator enumerator;
										if (!enumerator.MoveNext())
										{
											num2 = 4;
											continue;
										}
										string text = (string)enumerator.Current;
										base.ᜀ().ᜇ(text);
										num2 = 3;
										continue;
									}
									case 2:
										goto IL_02A9;
									case 4:
										num2 = 2;
										continue;
									}
									IL_0283:
									num2 = 0;
									continue;
									goto IL_0283;
								}
								IL_02A9:
								goto IL_037E;
							}
							finally
							{
								for (;;)
								{
									IL_02C3:
									IEnumerator enumerator;
									IDisposable disposable = enumerator as IDisposable;
									for (;;)
									{
										num2 = 2;
										for (;;)
										{
											switch (num2)
											{
											case 0:
												goto IL_02F4;
											case 1:
												disposable.Dispose();
												num2 = 0;
												continue;
											case 2:
												if (disposable != null)
												{
													num2 = 1;
													continue;
												}
												goto IL_0312;
											}
											goto IL_02C3;
										}
										IL_02F4:
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											break;
										default:
											goto IL_030A;
										}
									}
								}
								IL_030A:
								if (false)
								{
								}
								IL_0312:;
							}
							goto IL_0313;
						case 2:
							base.ᜀ().ᜇ(HyperlinksCollectionEditor.b("渪", num));
							num2 = 0;
							continue;
						case 3:
							goto IL_0106;
						case 4:
							goto IL_0313;
						case 5:
							if (this.ᜄ == ExportState.Writting)
							{
								num2 = 2;
								continue;
							}
							goto IL_037E;
						case 6:
							goto IL_00CC;
						case 7:
							num2 = 3;
							continue;
						case 8:
							goto IL_031F;
						case 9:
							switch (textExportType)
							{
							case TextExportType.TXT:
								goto IL_01DB;
							case TextExportType.CSV:
							{
								if (true)
								{
								}
								base.ᜀ().ᜌ();
								IEnumerator enumerator2 = base.Footer.GetEnumerator();
								num2 = 10;
								continue;
							}
							case TextExportType.DIF:
								base.ᜀ().ᜇ(HyperlinksCollectionEditor.b("ت\u1c2c\u032eİ", num));
								base.ᜀ().ᜇ(HyperlinksCollectionEditor.b("渪戬欮", num));
								num2 = 6;
								continue;
							case TextExportType.SYLK:
								num2 = 5;
								continue;
							default:
								num2 = 4;
								continue;
							}
							break;
						case 10:
							try
							{
								num2 = 1;
								for (;;)
								{
									switch (num2)
									{
									case 2:
										goto IL_018D;
									case 3:
										num2 = 2;
										continue;
									case 4:
									{
										IEnumerator enumerator2;
										if (!enumerator2.MoveNext())
										{
											num2 = 3;
											continue;
										}
										string text2 = (string)enumerator2.Current;
										base.ᜀ().ᜇ(text2 + this.ᜂ.Separator);
										num2 = 0;
										continue;
									}
									}
									IL_0167:
									num2 = 4;
									continue;
									goto IL_0167;
								}
								IL_018D:
								goto IL_037E;
							}
							finally
							{
								for (;;)
								{
									IEnumerator enumerator2;
									IDisposable disposable2 = enumerator2 as IDisposable;
									num2 = 1;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											disposable2.Dispose();
											num2 = 2;
											continue;
										case 1:
											if (disposable2 != null)
											{
												num2 = 0;
												continue;
											}
											goto IL_01DA;
										case 2:
											goto IL_01D8;
										}
										break;
									}
								}
								IL_01D8:
								IL_01DA:;
							}
							goto IL_01DB;
						case 11:
							switch (exportState)
							{
							case ExportState.Fetching:
								goto IL_037E;
							case ExportState.Writting:
							{
								base.ᜀ().ᜌ();
								IEnumerator enumerator = base.Footer.GetEnumerator();
								num2 = 1;
								continue;
							}
							default:
								num2 = 7;
								continue;
							}
							break;
						}
						break;
						IL_01DB:
						exportState = this.ᜄ;
						num2 = 11;
						continue;
						IL_0313:
						num2 = 8;
					}
				}
				IL_00CC:
				IL_0106:
				IL_0232:
				IL_031F:
				IL_037E:
				base.Stop();
				return;
			}
		}

		// Token: 0x06000FBC RID: 4028 RVA: 0x000A9E48 File Offset: 0x000A8E48
		protected override void SaveProperties(XMLFile File)
		{
			int num = 16;
			int num2;
			int num3;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_02F3:
				File.RemoveSection(HyperlinksCollectionEditor.b("笫札琯昱簳", num));
				num2 = 0;
				num3 = 2;
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				switch (0)
				{
				default:
					goto IL_0064;
				}
				break;
			}
			int num4;
			for (;;)
			{
				IL_003D:
				switch (num3)
				{
				case 0:
					return;
				case 1:
					if (num2 >= this.ColumnsWidth.Count)
					{
						num3 = 0;
						continue;
					}
					File.WriteValue(HyperlinksCollectionEditor.b("笫札琯昱簳", num), string.Format(HyperlinksCollectionEditor.b("圫ḭ䴯䤱Գ䬵", num), HyperlinksCollectionEditor.b("䀫䜭帯圱", num), num2), this.ColumnsWidth[num2]);
					num2++;
					num3 = 5;
					continue;
				case 2:
					goto IL_029F;
				case 3:
					goto IL_02F3;
				case 4:
					goto IL_02CA;
				case 5:
					goto IL_029F;
				case 6:
					if (num4 >= this.ColumnsAlign.Count)
					{
						num3 = 3;
						continue;
					}
					File.WriteValue(HyperlinksCollectionEditor.b("洫戭礯由稳", num), string.Format(HyperlinksCollectionEditor.b("圫ḭ䴯䤱Գ䬵", num), HyperlinksCollectionEditor.b("䀫䜭帯圱", num), num4), this.ColumnsAlign[num4]);
					num4++;
					num3 = 7;
					continue;
				case 7:
					goto IL_02CA;
				}
				goto IL_0064;
				IL_029F:
				num3 = 1;
				continue;
				IL_02CA:
				num3 = 6;
			}
			return;
			IL_0064:
			base.SaveProperties(File);
			File.WriteValue(HyperlinksCollectionEditor.b("砫瘭搯", num), HyperlinksCollectionEditor.b("椫嘭䀯崱䘳䈵氷䌹䰻嬽", num), ((int)this.ExportType).ToString());
			File.WriteValue(HyperlinksCollectionEditor.b("砫瘭搯", num), HyperlinksCollectionEditor.b("漫䄭崯弱唳", num), this.CSVOption.Separator);
			File.WriteValue(HyperlinksCollectionEditor.b("砫瘭搯", num), HyperlinksCollectionEditor.b("紫嬭弯䘱儳", num), this.CSVOption.Quote.ToString());
			File.WriteValue(HyperlinksCollectionEditor.b("砫瘭搯", num), HyperlinksCollectionEditor.b("紫嬭弯䘱儳攵䰷䠹唻倽✿ㅁ", num), this.CSVOption.AllowQuote.ToString());
			File.WriteValue(HyperlinksCollectionEditor.b("砫瘭搯", num), HyperlinksCollectionEditor.b("缫席儯儱崳堵強", num), this.TXTSpacing.ToString());
			File.WriteValue(HyperlinksCollectionEditor.b("砫瘭搯", num), HyperlinksCollectionEditor.b("洫嬭䐯崱爳張䰷礹医刽\u173f⭁⁃㉅⁇", num), this.AutoFitColWidth.ToString());
			File.RemoveSection(HyperlinksCollectionEditor.b("洫戭礯由稳", num));
			num4 = 0;
			num3 = 4;
			goto IL_003D;
		}

		// Token: 0x06000FBD RID: 4029 RVA: 0x000AA150 File Offset: 0x000A9150
		protected override void LoadProperties(XMLFile File)
		{
			int num = 18;
			switch (0)
			{
			default:
				for (;;)
				{
					base.LoadProperties(File);
					this.ExportType = (TextExportType)Convert.ToInt32(File.ReadValue(HyperlinksCollectionEditor.b("稭栯昱", num), HyperlinksCollectionEditor.b("欭䠯䈱嬳䐵䰷渹䔻丽┿", num), ((int)this.ExportType).ToString()));
					this.CSVOption.Separator = File.ReadValue(HyperlinksCollectionEditor.b("稭栯昱", num), HyperlinksCollectionEditor.b("洭弯弱夳圵", num), this.CSVOption.Separator);
					this.CSVOption.Quote = Convert.ToChar(File.ReadValue(HyperlinksCollectionEditor.b("稭栯昱", num), HyperlinksCollectionEditor.b("缭䔯崱䀳匵", num), this.CSVOption.Quote.ToString()));
					this.CSVOption.AllowQuote = Convert.ToBoolean(File.ReadValue(HyperlinksCollectionEditor.b("稭栯昱", num), HyperlinksCollectionEditor.b("缭䔯崱䀳匵欷丹主圽⸿╁㝃", num), this.CSVOption.AllowQuote.ToString()));
					this.TXTSpacing = Convert.ToInt32(File.ReadValue(HyperlinksCollectionEditor.b("稭栯昱", num), HyperlinksCollectionEditor.b("紭䀯匱圳張嘷崹", num), this.TXTSpacing.ToString()));
					this.AutoFitColWidth = Convert.ToBoolean(File.ReadValue(HyperlinksCollectionEditor.b("稭栯昱", num), HyperlinksCollectionEditor.b("漭䔯䘱嬳瀵儷丹缻儽ⰿᕁⵃ≅㱇≉", num), this.AutoFitColWidth.ToString()));
					Array array = null;
					this.ColumnsAlign.Clear();
					File.ReadValues(HyperlinksCollectionEditor.b("漭簯笱猳砵", num), ref array);
					int num2 = 10;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							this.ColumnsAlign.SetStrings(array as string[]);
							int num3 = 0;
							num2 = 2;
							continue;
						}
						case 1:
						{
							int num4;
							if (num4 >= this.ColumnsWidth.Count)
							{
								num2 = 7;
								continue;
							}
							this.ColumnsWidth[num4] = File.ReadValue(HyperlinksCollectionEditor.b("礭礯瘱怳縵", num), this.ColumnsWidth[num4], string.Empty);
							num4++;
							num2 = 8;
							continue;
						}
						case 2:
							if (true)
							{
							}
							goto IL_037C;
						case 3:
						{
							int num3;
							if (num3 >= this.ColumnsAlign.Count)
							{
								num2 = 9;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_02E2;
							default:
								if (false)
								{
								}
								this.ColumnsAlign[num3] = File.ReadValue(HyperlinksCollectionEditor.b("漭簯笱猳砵", num), this.ColumnsAlign[num3], string.Empty);
								num3++;
								num2 = 6;
								continue;
							}
							break;
						}
						case 4:
						{
							this.ColumnsWidth.SetStrings(array as string[]);
							int num4 = 0;
							num2 = 11;
							continue;
						}
						case 5:
							if (array != null)
							{
								num2 = 4;
								continue;
							}
							return;
						case 6:
							goto IL_037C;
						case 7:
							return;
						case 8:
							goto IL_02E2;
						case 9:
							goto IL_023F;
						case 10:
							if (array != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_023F;
						case 11:
							goto IL_02E2;
						}
						break;
						IL_023F:
						this.ColumnsWidth.Clear();
						File.ReadValues(HyperlinksCollectionEditor.b("礭礯瘱怳縵", num), ref array);
						num2 = 5;
						continue;
						IL_02E2:
						num2 = 1;
						continue;
						IL_037C:
						num2 = 3;
					}
				}
				return;
			}
		}

		// Token: 0x06000FBE RID: 4030 RVA: 0x000AA508 File Offset: 0x000A9508
		private bool ᜂ()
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
			return string.Compare(this.ᜂ.Separator, spr\u1C2B.ᡜ) != 0;
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x000AA560 File Offset: 0x000A9560
		private new void ᜁ()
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
			this.ᜂ.Separator = spr\u1C2B.ᡜ;
		}

		/// <summary>
		/// Gets or sets the format of the output export file. 
		/// </summary>
		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000FC0 RID: 4032 RVA: 0x000AA5AC File Offset: 0x000A95AC
		// (set) Token: 0x06000FC1 RID: 4033 RVA: 0x000AA5F0 File Offset: 0x000A95F0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[DefaultValue(TextExportType.TXT)]
		[Description("Gets or sets the format of the output export file.")]
		public TextExportType ExportType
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
					switch (num)
					{
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						}
						if (false)
						{
						}
						if (true)
						{
						}
						this.ᜁ = value;
						num = 2;
						continue;
					case 2:
						return;
					}
					if (value == this.ᜁ)
					{
						break;
					}
					num = 1;
				}
			}
		}

		/// <summary>
		/// Gets or sets options of format if the format type equals CSV.
		/// </summary>
		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000FC2 RID: 4034 RVA: 0x000AA66C File Offset: 0x000A966C
		// (set) Token: 0x06000FC3 RID: 4035 RVA: 0x000AA6B0 File Offset: 0x000A96B0
		[Description("Gets or sets options of format if the format type equals CSV.")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(true)]
		public CSVOption CSVOption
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
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				this.ᜂ = value;
			}
		}

		/// <summary>
		/// Gets or sets internal columns spacing in the result file.
		/// </summary>
		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000FC4 RID: 4036 RVA: 0x000AA6F4 File Offset: 0x000A96F4
		// (set) Token: 0x06000FC5 RID: 4037 RVA: 0x000AA738 File Offset: 0x000A9738
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[DefaultValue(1)]
		[Description("Gets or sets internal columns spacing in the result file.")]
		public int TXTSpacing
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
				return this.ᜃ;
			}
			set
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						}
						if (false)
						{
						}
						if (true)
						{
						}
						this.ᜃ = value;
						num = 1;
						continue;
					case 1:
						return;
					}
					if (value == this.ᜃ)
					{
						break;
					}
					num = 0;
				}
			}
		}

		/// <summary>
		/// Gets or sets width of each column  in the result file is set automatically.
		/// </summary>
		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000FC6 RID: 4038 RVA: 0x000AA7B4 File Offset: 0x000A97B4
		// (set) Token: 0x06000FC7 RID: 4039 RVA: 0x000AA7F8 File Offset: 0x000A97F8
		[DefaultValue(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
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
		/// Gets or sets the aligments of the exproted columns.
		/// </summary>
		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000FC8 RID: 4040 RVA: 0x000AA83C File Offset: 0x000A983C
		// (set) Token: 0x06000FC9 RID: 4041 RVA: 0x000AA880 File Offset: 0x000A9880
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
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				base.ColumnsAlign = value;
			}
		}

		/// <summary>
		/// Gets or sets column width of result file.
		/// </summary>
		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000FCA RID: 4042 RVA: 0x000AA8C4 File Offset: 0x000A98C4
		// (set) Token: 0x06000FCB RID: 4043 RVA: 0x000AA908 File Offset: 0x000A9908
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Editor("System.Windows.Forms.Design.StringCollectionEditor, System.Design", typeof(UITypeEditor))]
		public new StringListCollection ColumnsWidth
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
				return base.ColumnsWidth;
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
				base.ColumnsWidth = value;
			}
		}

		/// <summary>
		/// Allows you to select string fields that will not be truncated by occurrences of carriage returns. 
		/// </summary>
		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000FCC RID: 4044 RVA: 0x000AA94C File Offset: 0x000A994C
		// (set) Token: 0x06000FCD RID: 4045 RVA: 0x000AA990 File Offset: 0x000A9990
		[Description("Allows you to select string fields that will not be truncated by occurrences of carriage returns.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Editor("System.Windows.Forms.Design.StringCollectionEditor, System.Design", typeof(UITypeEditor))]
		public new StringListCollection NotTruncatableColumns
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
				return base.NotTruncatableColumns;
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
				base.NotTruncatableColumns = value;
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000FCE RID: 4046 RVA: 0x000AA9D4 File Offset: 0x000A99D4
		// (set) Token: 0x06000FCF RID: 4047 RVA: 0x000AAA18 File Offset: 0x000A9A18
		[Editor(typeof(TXTFileNameEditor), typeof(UITypeEditor))]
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
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				base.FileName = value;
			}
		}

		/// <summary>
		/// Gets or sets the encoding type of result data exported.
		/// </summary>
		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000FD0 RID: 4048 RVA: 0x000AAA5C File Offset: 0x000A9A5C
		// (set) Token: 0x06000FD1 RID: 4049 RVA: 0x000AAAA0 File Offset: 0x000A9AA0
		[DefaultValue(EncodingType.UTF8)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public new EncodingType DataEncoding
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
				return base.DataEncoding;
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
				base.DataEncoding = value;
			}
		}

		/// <summary>
		/// Indicate whether export long char/binary column.
		/// </summary>
		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000FD2 RID: 4050 RVA: 0x000AAAE4 File Offset: 0x000A9AE4
		// (set) Token: 0x06000FD3 RID: 4051 RVA: 0x000AAB28 File Offset: 0x000A9B28
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[DefaultValue(false)]
		[Browsable(true)]
		[Description("Indicate whether export long char/binary column.")]
		public new bool ExportLongColumn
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

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x06000FD4 RID: 4052 RVA: 0x000AAB6C File Offset: 0x000A9B6C
		// (remove) Token: 0x06000FD5 RID: 4053 RVA: 0x000AABB0 File Offset: 0x000A9BB0
		public new event DataRowEventHandler FetchedRecord
		{
			add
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
				base.FetchedRecord += value;
			}
			remove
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
				base.FetchedRecord -= value;
			}
		}

		// Token: 0x04000B8C RID: 2956
		private string \u2609\u00AF\u00A6\u008B;

		// Token: 0x04000B8D RID: 2957
		private new License ᜀ;

		// Token: 0x04000B8E RID: 2958
		private bool \u25D9\u00A9\u009F\u00A9;

		// Token: 0x04000B8F RID: 2959
		private new TextExportType ᜁ;

		// Token: 0x04000B90 RID: 2960
		private new CSVOption ᜂ;

		// Token: 0x04000B91 RID: 2961
		private int[] \u2609\u008A\u00AB\u0085;

		// Token: 0x04000B92 RID: 2962
		private long[] \u25D9\u00A3\u0096\u00A4;

		// Token: 0x04000B93 RID: 2963
		private new int ᜃ = 1;

		// Token: 0x04000B94 RID: 2964
		private new ExportState ᜄ;

		// Token: 0x04000B95 RID: 2965
		private int ᜅ;
	}
}
