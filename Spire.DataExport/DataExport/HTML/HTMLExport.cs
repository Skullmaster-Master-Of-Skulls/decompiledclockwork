using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.IO;
using System.Text;
using Spire.DataExport.CollectionEditors;
using Spire.DataExport.Collections;
using Spire.DataExport.Common;
using Spire.DataExport.Delegates;
using Spire.DataExport.EventArgs;
using Spire.DataExport.Forms;
using Spire.DataExport.License;
using Spire.DataExport.PropEditors;
using Spire.DataExport.ResourceMgr;
using Spire.DataExport.Utils;

namespace Spire.DataExport.HTML
{
	/// <summary>
	/// The HTMLExport is the export component for data exporting into HTML file format.
	/// </summary>
	// Token: 0x0200017C RID: 380
	[LicenseProvider(typeof(DataExportLicenseProvider))]
	[ToolboxItem(true)]
	public class HTMLExport : FormatTextExport
	{
		// Token: 0x06000A21 RID: 2593 RVA: 0x0006747C File Offset: 0x0006647C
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
			this.ᜁ = !LicenseManager.IsValid(base.GetType(), this, out this.ᜁ);
			base.InitializeVariables();
			this.ᜀ(HtmlExportStyles.DOS);
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x000674E4 File Offset: 0x000664E4
		protected override void Dispose(bool Disposing)
		{
			if (!this.ᜀ)
			{
				if (true)
				{
				}
				try
				{
					int num = 4;
					for (;;)
					{
						switch (num)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								if (this.ᜁ != null)
								{
									num = 5;
									continue;
								}
								goto IL_00BD;
							}
							break;
						case 1:
							goto IL_00BD;
						case 2:
							this.ᜂ();
							num = 3;
							continue;
						case 3:
							goto IL_0084;
						case 5:
							this.ᜁ.Dispose();
							this.ᜁ = null;
							num = 1;
							continue;
						case 6:
							goto IL_00CF;
						}
						IL_004B:
						if (Disposing)
						{
							num = 2;
							continue;
						}
						goto IL_0084;
						goto IL_004B;
						IL_0084:
						num = 0;
						continue;
						IL_00BD:
						this.ᜀ = true;
						num = 6;
					}
					IL_00CF:;
				}
				finally
				{
					base.Dispose(Disposing);
				}
			}
		}

		/// <summary>
		/// Execute performs the export of source data to file.
		/// </summary>
		/// <remarks>
		/// After calling Execute, the file with exported data will be created.
		/// </remarks>
		// Token: 0x06000A23 RID: 2595 RVA: 0x000675DC File Offset: 0x000665DC
		public override void SaveToFile()
		{
			for (;;)
			{
				for (;;)
				{
					spr\u2561.ᜀ = this.ᜁ;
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
								break;
							default:
								if (true)
								{
								}
								if (false)
								{
								}
								AboutDataExport.ShowAbout(false);
								num = 4;
								continue;
							}
							break;
						case 1:
							if (Environment.UserInteractive)
							{
								num = 0;
								continue;
							}
							goto IL_0099;
						case 2:
							if (this.ᜁ)
							{
								num = 3;
								continue;
							}
							goto IL_0099;
						case 3:
							num = 1;
							continue;
						case 4:
							goto IL_0050;
						}
						break;
					}
				}
			}
			IL_0050:
			IL_0099:
			base.SaveToFile();
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x00067688 File Offset: 0x00066688
		public void SaveToFile(string fileName)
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
			this.FileName = fileName;
			this.SaveToFile();
		}

		/// <summary>
		/// Save export data to the memory stream
		/// </summary>
		/// <param name="Stream">Stream object</param>
		// Token: 0x06000A25 RID: 2597 RVA: 0x000676D0 File Offset: 0x000666D0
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

		// Token: 0x06000A26 RID: 2598 RVA: 0x00067720 File Offset: 0x00066720
		private void ᜀ(HtmlExportStyles.RHTMLTemplate A_0)
		{
			for (;;)
			{
				IL_0014:
				this.ᜇ.BackgroundColor = A_0.RBackgroundColor;
				this.ᜇ.LinkColor = A_0.RLinkColor;
				this.ᜇ.LinkVisitedColor = A_0.RVLinkColor;
				this.ᜇ.LinkActiveColor = A_0.RALinkColor;
				this.ᜇ.FontColor = A_0.RDefaultTextColor;
				if (true)
				{
				}
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜇ.Font != null)
						{
							num = 2;
							continue;
						}
						goto IL_00DB;
					case 1:
						goto IL_00B3;
					case 2:
						this.ᜇ.Font.Dispose();
						num = 1;
						continue;
					}
					goto IL_0014;
				}
				IL_00B3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_00C9;
				}
			}
			IL_00C9:
			if (false)
			{
			}
			IL_00DB:
			this.ᜇ.Font = new Font(A_0.RTextFontName, 8f);
			this.ᜉ.HeadersBackColor = A_0.RHeadersRowBgColor;
			this.ᜉ.HeadersFontColor = A_0.RHeadersRowFontColor;
			this.ᜉ.BackColor = A_0.RTableBgColor;
			this.ᜉ.FontColor = A_0.RTableFontColor;
			this.ᜉ.OddBackColor = A_0.ROddRowBgColor;
		}

		// Token: 0x06000A27 RID: 2599 RVA: 0x00067880 File Offset: 0x00066880
		private int ᜀ(StringListCollection A_0)
		{
			int num = 6;
			switch (0)
			{
			default:
			{
				if (true)
				{
				}
				int num2 = 0;
				IEnumerator enumerator = A_0.GetEnumerator();
				try
				{
					int num3 = 1;
					for (;;)
					{
						switch (num3)
						{
						case 0:
						{
							if (!enumerator.MoveNext())
							{
								num3 = 3;
								continue;
							}
							string text = (string)enumerator.Current;
							num2 += text.Length + HyperlinksCollectionEditor.b("⼡⸣", num).Length;
							num3 = 2;
							continue;
						}
						case 3:
							num3 = 4;
							continue;
						case 4:
							goto IL_00B5;
						}
						IL_0090:
						num3 = 0;
						continue;
						goto IL_0090;
					}
					IL_00B5:;
				}
				finally
				{
					for (;;)
					{
						IL_00CC:
						IDisposable disposable = enumerator as IDisposable;
						int num3 = 0;
						for (;;)
						{
							switch (num3)
							{
							case 0:
								if (disposable != null)
								{
									num3 = 2;
									continue;
								}
								goto IL_0117;
							case 1:
								goto IL_00F9;
							case 2:
								disposable.Dispose();
								num3 = 1;
								continue;
							}
							goto IL_00CC;
						}
						IL_00F9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_010F;
						}
					}
					IL_010F:
					if (false)
					{
					}
					IL_0117:;
				}
				return num2;
			}
			}
		}

		// Token: 0x06000A28 RID: 2600 RVA: 0x000679B8 File Offset: 0x000669B8
		private void ᜃ()
		{
			int num = 16;
			switch (0)
			{
			default:
			{
				string text = this.FileName;
				FileStream fileStream = new FileStream(text, FileMode.Create);
				StreamWriter streamWriter = new StreamWriter(fileStream, base.CurrentEncoding);
				spr\u217F spr_u217F = new spr\u217F(this, fileStream, streamWriter);
				try
				{
					for (;;)
					{
						spr_u217F.ᜂ();
						spr_u217F.ᜈ();
						int num2 = 3;
						for (;;)
						{
							string text2;
							int num3;
							switch (num2)
							{
							case 0:
								spr_u217F.ᜉ();
								spr_u217F.ᜄ();
								spr_u217F.ᜊ();
								num2 = 9;
								continue;
							case 1:
							{
								spr_u217F.ᜇ();
								IEnumerator enumerator = this.ᜋ.GetEnumerator();
								num2 = 11;
								continue;
							}
							case 2:
								goto IL_01FC;
							case 3:
								if (this.ᜊ == UsingCSS.Internal)
								{
									num2 = 1;
									continue;
								}
								spr_u217F.ᜅ(this.ᜆ);
								num2 = 15;
								continue;
							case 4:
								goto IL_0237;
							case 5:
								if (this.ᜅ.LinkTemplate.Length == 0)
								{
									num2 = 16;
									continue;
								}
								spr_u217F.ᜇ(string.Format(HyperlinksCollectionEditor.b("\u102b伭\u102f娱䘳匵帷\u0739ḻ䔽瀿㽁晃硅㍇等ㅋ牍罏㍑橓", num), Path.GetFileNameWithoutExtension(text) + text2 + Path.GetExtension(text), this.ᜅ.LinkTemplate + text2));
								num2 = 10;
								continue;
							case 6:
								if (num3 < 10)
								{
									num2 = 13;
									continue;
								}
								text2 = num3.ToString();
								num2 = 12;
								continue;
							case 7:
								if (num3 > this.ᜌ)
								{
									num2 = 0;
									continue;
								}
								spr_u217F.ᜃ();
								num2 = 6;
								continue;
							case 8:
								goto IL_02E8;
							case 9:
								goto IL_03B4;
							case 10:
								goto IL_0287;
							case 11:
								goto IL_0123;
								try
								{
									for (;;)
									{
										IL_0123:
										num2 = 0;
										for (;;)
										{
											switch (num2)
											{
											case 1:
												goto IL_01AE;
											case 2:
												switch ((1 == 1) ? 1 : 0)
												{
												case 0:
												case 2:
													goto IL_0123;
												default:
													if (false)
													{
													}
													num2 = 1;
													continue;
												}
												break;
											case 4:
											{
												IEnumerator enumerator;
												if (!enumerator.MoveNext())
												{
													num2 = 2;
													continue;
												}
												string text3 = (string)enumerator.Current;
												spr_u217F.ᜇ(text3);
												num2 = 3;
												continue;
											}
											}
											IL_014B:
											num2 = 4;
											continue;
											goto IL_014B;
										}
									}
									IL_01AE:
									goto IL_00BD;
								}
								finally
								{
									for (;;)
									{
										IEnumerator enumerator;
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
												goto IL_01FB;
											case 1:
												disposable.Dispose();
												num2 = 2;
												continue;
											case 2:
												goto IL_01F9;
											}
											break;
										}
									}
									IL_01F9:
									IL_01FB:;
								}
								goto IL_01FC;
								IL_00BD:
								spr_u217F.ᜅ();
								num2 = 8;
								continue;
							case 12:
								goto IL_01FC;
							case 13:
								text2 = '0' + num3.ToString();
								num2 = 2;
								continue;
							case 14:
								goto IL_0237;
							case 15:
								goto IL_02E8;
							case 16:
								spr_u217F.ᜇ(string.Format(HyperlinksCollectionEditor.b("\u102b伭\u102f娱䘳匵帷\u0739ḻ䔽瀿㽁晃硅㍇等ㅋ牍罏㍑橓", num), Path.GetFileNameWithoutExtension(text) + text2 + Path.GetExtension(text), Path.GetFileNameWithoutExtension(text) + text2 + Path.GetExtension(text)));
								num2 = 17;
								continue;
							case 17:
								goto IL_0287;
							}
							break;
							IL_01FC:
							text = Path.GetFileName(this.FileName);
							num2 = 5;
							continue;
							IL_0237:
							num2 = 7;
							continue;
							IL_0287:
							num3++;
							num2 = 14;
							continue;
							IL_02E8:
							spr_u217F.ᜀ();
							spr_u217F.ᜁ();
							spr_u217F.ᜆ();
							text2 = string.Empty;
							num3 = 1;
							num2 = 4;
						}
					}
					IL_03B4:;
				}
				finally
				{
					if (true)
					{
					}
					streamWriter.Close();
					fileStream.Close();
				}
				return;
			}
			}
		}

		// Token: 0x06000A29 RID: 2601 RVA: 0x00067DD0 File Offset: 0x00066DD0
		private void ᜂ()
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
			this.\u1712.Clear();
		}

		// Token: 0x06000A2A RID: 2602 RVA: 0x00067E18 File Offset: 0x00066E18
		private new bool ᜁ()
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
			return File.Exists(this.ᜉ.BackImageUrl);
		}

		// Token: 0x06000A2B RID: 2603 RVA: 0x00067E64 File Offset: 0x00066E64
		private void ᜀ(string A_0)
		{
			int num = 16;
			switch (0)
			{
			default:
				for (;;)
				{
					this.ᜀ().ᜂ();
					this.ᜀ().ᜈ();
					this.ᜀ().ᜁ(this.Title);
					int num2 = 17;
					for (;;)
					{
						FileStream fileStream;
						IEnumerator enumerator3;
						switch (num2)
						{
						case 0:
							try
							{
								num2 = 3;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_0655;
									case 2:
										num2 = 0;
										continue;
									case 4:
									{
										IEnumerator enumerator;
										if (!enumerator.MoveNext())
										{
											num2 = 2;
											continue;
										}
										string text = (string)enumerator.Current;
										this.ᜀ().ᜇ(text);
										num2 = 1;
										continue;
									}
									}
									IL_062F:
									num2 = 4;
									continue;
									goto IL_062F;
								}
								IL_0655:
								goto IL_04B8;
							}
							finally
							{
								for (;;)
								{
									IEnumerator enumerator;
									IDisposable disposable = enumerator as IDisposable;
									num2 = 2;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											goto IL_06A0;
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
											goto IL_06A2;
										}
										break;
									}
								}
								IL_06A0:
								IL_06A2:;
							}
							return;
							IL_04B8:
							this.ᜀ().ᜅ();
							num2 = 9;
							continue;
						case 1:
							num2 = 16;
							continue;
						case 2:
							if (File.Exists(this.ᜆ))
							{
								num2 = 18;
								continue;
							}
							goto IL_05C6;
						case 3:
							if (this.\u1712[this.ᜌ - 1] != null)
							{
								num2 = 11;
								continue;
							}
							goto IL_0449;
						case 4:
							if (this.ᜀ().ᜍ() is FileStream)
							{
								num2 = 1;
								continue;
							}
							goto IL_0449;
						case 5:
							if (this.ᜄ > 0)
							{
								if (true)
								{
								}
								num2 = 23;
								continue;
							}
							goto IL_0449;
						case 6:
							if (this.ᜎ)
							{
								num2 = 10;
								continue;
							}
							goto IL_02DB;
						case 7:
							if (this.ᜆ.Length == 0)
							{
								num2 = 21;
								continue;
							}
							goto IL_04FC;
						case 8:
							goto IL_05C6;
						case 9:
							goto IL_02DB;
						case 10:
							goto IL_0592;
						case 11:
						{
							int num3 = (int)this.ᜀ().ᜍ().Position;
							(this.\u1712[this.ᜌ - 1] as sprᾐ).ᜁ(num3);
							num2 = 25;
							continue;
						}
						case 12:
							try
							{
								StreamWriter streamWriter = new StreamWriter(fileStream, base.CurrentEncoding);
								try
								{
									IEnumerator enumerator2 = this.ᜋ.GetEnumerator();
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
												if (!enumerator2.MoveNext())
												{
													num2 = 0;
													continue;
												}
												string text2 = (string)enumerator2.Current;
												streamWriter.WriteLine(text2);
												num2 = 1;
												continue;
											}
											case 3:
												goto IL_0198;
											}
											IL_0172:
											num2 = 2;
											continue;
											goto IL_0172;
										}
										IL_0198:;
									}
									finally
									{
										for (;;)
										{
											IDisposable disposable2 = enumerator2 as IDisposable;
											num2 = 0;
											for (;;)
											{
												switch (num2)
												{
												case 0:
													if (disposable2 != null)
													{
														num2 = 1;
														continue;
													}
													goto IL_01E2;
												case 1:
													disposable2.Dispose();
													num2 = 2;
													continue;
												case 2:
													goto IL_01E0;
												}
												break;
											}
										}
										IL_01E0:
										IL_01E2:;
									}
								}
								finally
								{
									num2 = 2;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											goto IL_0220;
										case 1:
											((IDisposable)streamWriter).Dispose();
											num2 = 0;
											continue;
										}
										if (streamWriter == null)
										{
											break;
										}
										num2 = 1;
									}
									IL_0220:;
								}
								goto IL_02DB;
							}
							finally
							{
								num2 = 1;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_0263;
									case 2:
										((IDisposable)fileStream).Dispose();
										num2 = 0;
										continue;
									}
									if (fileStream == null)
									{
										break;
									}
									num2 = 2;
								}
								IL_0263:;
							}
							goto IL_0266;
						case 13:
							num2 = 6;
							continue;
						case 14:
						{
							this.ᜀ().ᜇ();
							IEnumerator enumerator = this.ᜋ.GetEnumerator();
							num2 = 0;
							continue;
						}
						case 15:
							if (this.ᜀ().ᜍ() is FileStream)
							{
								num2 = 22;
								continue;
							}
							goto IL_02DB;
						case 16:
							if (this.ᜌ > 0)
							{
								num2 = 20;
								continue;
							}
							goto IL_0449;
						case 17:
							if (this.ᜊ == UsingCSS.Internal)
							{
								num2 = 14;
								continue;
							}
							goto IL_0266;
						case 18:
							goto IL_0400;
						case 19:
							goto IL_04FC;
						case 20:
							num2 = 3;
							continue;
						case 21:
							this.ᜆ = Path.ChangeExtension(A_0, HyperlinksCollectionEditor.b("ȫ䴭䌯䄱", num));
							num2 = 19;
							continue;
						case 22:
							num2 = 7;
							continue;
						case 23:
							num2 = 4;
							continue;
						case 24:
							try
							{
								num2 = 0;
								for (;;)
								{
									switch (num2)
									{
									case 2:
										goto IL_0396;
									case 3:
									{
										if (!enumerator3.MoveNext())
										{
											num2 = 4;
											continue;
										}
										string text3 = (string)enumerator3.Current;
										this.ᜀ().ᜇ(text3);
										num2 = 1;
										continue;
									}
									case 4:
										num2 = 2;
										continue;
									}
									IL_0370:
									num2 = 3;
									continue;
									goto IL_0370;
								}
								IL_0396:
								return;
							}
							finally
							{
								for (;;)
								{
									IDisposable disposable3 = enumerator3 as IDisposable;
									num2 = 0;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											if (disposable3 != null)
											{
												goto IL_03C6;
											}
											goto IL_03FF;
										case 1:
											goto IL_03FD;
										case 2:
											disposable3.Dispose();
											switch ((1 == 1) ? 1 : 0)
											{
											case 0:
											case 2:
												goto IL_03C6;
											default:
												if (false)
												{
												}
												num2 = 1;
												continue;
											}
											break;
										}
										break;
										IL_03C6:
										num2 = 2;
									}
								}
								IL_03FD:
								IL_03FF:;
							}
							goto IL_0400;
						case 25:
							goto IL_0449;
						case 26:
							if (File.Exists(this.ᜆ))
							{
								num2 = 13;
								continue;
							}
							goto IL_0592;
						}
						break;
						IL_0266:
						num2 = 15;
						continue;
						IL_02DB:
						this.ᜀ().ᜀ();
						this.ᜀ().ᜁ();
						num2 = 5;
						continue;
						IL_0400:
						File.Delete(this.ᜆ);
						num2 = 8;
						continue;
						IL_0449:
						enumerator3 = base.Header.GetEnumerator();
						num2 = 24;
						continue;
						IL_04FC:
						this.ᜀ().ᜅ(this.ᜆ);
						num2 = 26;
						continue;
						IL_0592:
						num2 = 2;
						continue;
						IL_05C6:
						fileStream = File.Create(this.ᜆ);
						num2 = 12;
					}
				}
				return;
			}
		}

		// Token: 0x06000A2C RID: 2604 RVA: 0x00068590 File Offset: 0x00067590
		protected override void WriteRow()
		{
			int num = 4;
			switch (0)
			{
			default:
			{
				int num2 = 37;
				IEnumerator enumerator2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (base.Options.InsertRowAfterTitle)
						{
							num2 = 42;
							continue;
						}
						goto IL_0264;
					case 1:
						num2 = 9;
						continue;
					case 2:
						num2 = 32;
						continue;
					case 3:
						goto IL_049E;
					case 4:
						(this.\u1712[this.ᜌ - 1] as sprᾐ).ᜀ((int)this.ᜑ.Position);
						num2 = 12;
						continue;
					case 5:
						goto IL_0264;
					case 6:
						goto IL_0513;
					case 7:
						this.ᜀ().ᜇ(HyperlinksCollectionEditor.b("\u001fȡᠣथ尧堩ራ", num));
						num2 = 0;
						continue;
					case 8:
						if (this.ᜌ > 0)
						{
							num2 = 28;
							continue;
						}
						goto IL_03CD;
					case 9:
						if (this.ᜄ > 0)
						{
							num2 = 36;
							continue;
						}
						goto IL_0264;
					case 10:
						goto IL_01FE;
					case 11:
						goto IL_074A;
					case 12:
						goto IL_03CD;
					case 13:
					{
						this.ᜀ().ᜇ(HyperlinksCollectionEditor.b("\u001fȡᠣ別娧ᐩ", num));
						int num3 = 0;
						num2 = 31;
						continue;
					}
					case 14:
						if (this.\u1712[this.ᜌ - 1] != null)
						{
							num2 = 4;
							continue;
						}
						goto IL_03CD;
					case 15:
						this.ᜀ().ᜋ().Close();
						num2 = 27;
						continue;
					case 16:
						if (base.AddTitles)
						{
							num2 = 13;
							continue;
						}
						goto IL_0264;
					case 17:
						if (base.RowsCount % this.ᜄ == 0)
						{
							num2 = 34;
							continue;
						}
						goto IL_0264;
					case 18:
						this.ᜀ().ᜍ().Close();
						if (true)
						{
						}
						num2 = 30;
						continue;
					case 19:
						try
						{
							num2 = 2;
							for (;;)
							{
								switch (num2)
								{
								case 0:
								{
									IEnumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num2 = 3;
										continue;
									}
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
										string text = (string)enumerator.Current;
										this.ᜀ().ᜇ(text);
										num2 = 1;
										continue;
									}
									}
									break;
								}
								case 3:
									num2 = 4;
									continue;
								case 4:
									goto IL_0355;
								}
								IL_032C:
								num2 = 0;
								continue;
								IL_02EA:
								goto IL_032C;
								goto IL_02EA;
							}
							IL_0355:
							goto IL_0475;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator;
								IDisposable disposable = enumerator as IDisposable;
								num2 = 1;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_03A0;
									case 1:
										if (disposable != null)
										{
											num2 = 2;
											continue;
										}
										goto IL_03A2;
									case 2:
										disposable.Dispose();
										num2 = 0;
										continue;
									}
									break;
								}
							}
							IL_03A0:
							IL_03A2:;
						}
						goto IL_03A3;
						IL_0475:
						num2 = 8;
						continue;
					case 20:
					{
						int num3;
						if (num3 >= base.ColumnsExport.Count)
						{
							num2 = 7;
							continue;
						}
						this.ᜀ().ᜀ(this.GetColumnTitle(num3));
						num3++;
						num2 = 11;
						continue;
					}
					case 21:
						goto IL_049E;
					case 22:
						if (this.ᜍ)
						{
							num2 = 26;
							continue;
						}
						goto IL_06B5;
					case 23:
						if (this.ᜀ().ᜍ() is FileStream)
						{
							num2 = 2;
							continue;
						}
						goto IL_0778;
					case 24:
						if (this.ᜄ > 0)
						{
							num2 = 29;
							continue;
						}
						goto IL_0778;
					case 25:
						if (this.ᜀ().ᜍ() is FileStream)
						{
							num2 = 10;
							continue;
						}
						goto IL_0264;
					case 26:
						this.ᜀ().ᜇ(HyperlinksCollectionEditor.b("ᰟ嘡䔣䐥䐧伩ఫ䴭唯帱堳䔵䠷嬹弻圽⸿╁祃癅桇⥉⥋≍㱏≑㕓㉕㱗㍙㉛㥝嵟剡䑣եѧ୩Ὣᵭ䵯偱\u2073ѵ㩷㥹幻䁽", num));
						this.ᜀ().ᜇ(HyperlinksCollectionEditor.b("ᰟ嘡嘣ᠥᐧ帩䠫\u102d", num));
						num2 = 33;
						continue;
					case 27:
						goto IL_0688;
					case 28:
						num2 = 14;
						continue;
					case 29:
						num2 = 23;
						continue;
					case 30:
						goto IL_0123;
					case 31:
						goto IL_074A;
					case 32:
						if (this.ᜌ > 0)
						{
							num2 = 38;
							continue;
						}
						goto IL_0513;
					case 33:
						goto IL_06B5;
					case 34:
						num2 = 25;
						continue;
					case 35:
						if (this.ᜀ().ᜋ() != null)
						{
							num2 = 15;
							continue;
						}
						goto IL_0688;
					case 36:
						num2 = 17;
						continue;
					case 38:
					{
						this.ᜀ().ᜇ(HyperlinksCollectionEditor.b("ᰟഡ倣䜥䨧䘩䤫\u102d", num));
						IEnumerator enumerator = base.Footer.GetEnumerator();
						num2 = 19;
						continue;
					}
					case 39:
						if (this.ᜀ().ᜍ() != null)
						{
							num2 = 18;
							continue;
						}
						goto IL_0123;
					case 40:
						goto IL_0778;
					case 41:
						goto IL_03A3;
					case 42:
					{
						this.ᜀ().ᜇ(HyperlinksCollectionEditor.b("\u001fȡᠣ別娧ᐩ", num));
						int num4 = 0;
						num2 = 3;
						continue;
					}
					case 43:
					{
						int num4;
						if (num4 >= base.ColumnsExport.Count)
						{
							num2 = 41;
							continue;
						}
						this.ᜀ().ᜂ(HyperlinksCollectionEditor.b("؟䰡䘣唥堧ᄩ", num));
						num4++;
						num2 = 21;
						continue;
					}
					case 44:
						goto IL_0296;
					}
					if (base.RowsCount != 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_01FE;
					IL_0123:
					string text2;
					this.ᜑ = new FileStream(text2, FileMode.Create);
					this.ᜀ().ᜀ(this.ᜑ);
					this.ᜀ().ᜀ(new StreamWriter(this.ᜑ, base.CurrentEncoding));
					(this.ᜀ().ᜋ() as StreamWriter).AutoFlush = true;
					sprᾐ sprᾐ = new sprᾐ();
					this.\u1712.Add(sprᾐ);
					num2 = 40;
					continue;
					IL_01FE:
					text2 = this.FileName;
					num2 = 24;
					continue;
					IL_0264:
					this.ᜀ().ᜇ(HyperlinksCollectionEditor.b("\u001fȡᠣ別娧ᐩ", num));
					enumerator2 = base.ExportRowExport.GetEnumerator();
					num2 = 44;
					continue;
					IL_03A3:
					this.ᜀ().ᜇ(HyperlinksCollectionEditor.b("\u001fȡᠣथ尧堩ራ", num));
					num2 = 5;
					continue;
					IL_03CD:
					this.ᜀ().ᜄ();
					this.ᜀ().ᜊ();
					num2 = 6;
					continue;
					IL_049E:
					num2 = 43;
					continue;
					IL_0513:
					this.ᜌ++;
					text2 = spr\u2059.ᜀ(text2, this.ᜌ, 2);
					num2 = 35;
					continue;
					IL_0688:
					num2 = 39;
					continue;
					IL_06B5:
					this.ᜀ().ᜀ(this.ᜉ.BorderWidth, this.ᜉ.CellPadding, this.ᜉ.CellSpacing, this.ᜉ.BackImageUrl);
					this.ᜐ = true;
					num2 = 16;
					continue;
					IL_074A:
					num2 = 20;
					continue;
					IL_0778:
					this.ᜀ(text2);
					num2 = 22;
				}
				IL_0296:
				try
				{
					num2 = 7;
					for (;;)
					{
						ColExport colExport;
						switch (num2)
						{
						case 0:
							this.ᜀ().ᜃ(colExport.GetExportedValue(true));
							num2 = 14;
							continue;
						case 1:
							num2 = 5;
							continue;
						case 2:
							num2 = 8;
							continue;
						case 3:
							if ((base.RowsCount + 1) % this.ᜄ == 0)
							{
								num2 = 15;
								continue;
							}
							goto IL_0929;
						case 5:
							if ((((base.RowsCount + 1) % this.ᜄ) & 1) != 1)
							{
								num2 = 2;
								continue;
							}
							goto IL_0905;
						case 8:
							if ((this.ᜄ & 1) == 1)
							{
								num2 = 9;
								continue;
							}
							goto IL_0929;
						case 9:
							num2 = 3;
							continue;
						case 10:
							goto IL_09A7;
						case 11:
							num2 = 10;
							continue;
						case 12:
							if (this.ᜄ > 0)
							{
								num2 = 1;
								continue;
							}
							num2 = 17;
							continue;
						case 15:
							goto IL_0905;
						case 16:
							if (!enumerator2.MoveNext())
							{
								num2 = 11;
								continue;
							}
							colExport = (ColExport)enumerator2.Current;
							num2 = 12;
							continue;
						case 17:
							if (((base.RowsCount + 1) & 1) == 1)
							{
								num2 = 0;
								continue;
							}
							this.ᜀ().ᜄ(colExport.GetExportedValue(true));
							num2 = 6;
							continue;
						}
						IL_0868:
						num2 = 16;
						continue;
						goto IL_0868;
						IL_0905:
						this.ᜀ().ᜃ(colExport.GetExportedValue(true));
						num2 = 13;
						continue;
						IL_0929:
						this.ᜀ().ᜄ(colExport.GetExportedValue(true));
						num2 = 4;
					}
					IL_09A7:;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable2 = enumerator2 as IDisposable;
						num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_09EF;
							case 1:
								disposable2.Dispose();
								num2 = 0;
								continue;
							case 2:
								if (disposable2 != null)
								{
									num2 = 1;
									continue;
								}
								goto IL_09F1;
							}
							break;
						}
					}
					IL_09EF:
					IL_09F1:;
				}
				this.ᜀ().ᜇ(HyperlinksCollectionEditor.b("\u001fȡᠣथ尧堩ራ", num));
				return;
			}
			}
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x00068FDC File Offset: 0x00067FDC
		private void ᜀ(ref string A_0, ref bool A_1)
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
			A_0 += ' ';
			A_1 = true;
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x0006902C File Offset: 0x0006802C
		protected override string GetColumnValue(ColExport ExportColExport)
		{
			int num = 9;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					text = base.GetColumnValue(ExportColExport);
					int columnIndex = ExportColExport.ColumnIndex;
					string text2 = string.Empty;
					ColumAlign colAlign = base.ColumnsExport[columnIndex].ColAlign;
					string text3 = string.Empty;
					bool flag = false;
					Color color = Color.Empty;
					int num2 = 1;
					for (;;)
					{
						Font font;
						Color fontColor;
						switch (num2)
						{
						case 0:
							text = HyperlinksCollectionEditor.b("\u0324䤦䬨堪崬ᐮ", num);
							num2 = 7;
							continue;
						case 1:
							if (text.Length == 0)
							{
								num2 = 0;
								continue;
							}
							goto IL_00F6;
						case 2:
							goto IL_0097;
						case 3:
							goto IL_0097;
						case 4:
							goto IL_099F;
						case 5:
							try
							{
								for (;;)
								{
									base.ᜀ(this, new CellParamsEventArgs(base.RowsCount, columnIndex, text, colAlign, font, color));
									text2 = ' ' + string.Format(HyperlinksCollectionEditor.b("䐤䬦䀨䰪䌬ሮጰ䠲Դ䨶\u1b38", num), this.ᜀ().ᜀ(colAlign));
									num2 = 50;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											if (string.Compare(font.Name, this.ᜇ.Font.Name, true) != 0)
											{
												num2 = 13;
												continue;
											}
											goto IL_03AA;
										case 1:
											if ((this.ᜇ.Font.Style & FontStyle.Underline) == FontStyle.Underline)
											{
												num2 = 16;
												continue;
											}
											goto IL_02FE;
										case 2:
											if ((font.Style & FontStyle.Italic) != FontStyle.Italic)
											{
												num2 = 18;
												continue;
											}
											goto IL_0900;
										case 3:
											goto IL_0322;
										case 4:
											num2 = 30;
											continue;
										case 5:
											num2 = 22;
											continue;
										case 6:
											goto IL_034A;
										case 7:
											num2 = 8;
											continue;
										case 8:
											if ((this.ᜇ.Font.Style & FontStyle.Italic) != FontStyle.Italic)
											{
												num2 = 20;
												continue;
											}
											goto IL_028F;
										case 9:
											if (fontColor != this.ᜇ.FontColor)
											{
												num2 = 36;
												continue;
											}
											goto IL_05C4;
										case 10:
											if ((font.Style & FontStyle.Italic) == FontStyle.Italic)
											{
												num2 = 7;
												continue;
											}
											goto IL_028F;
										case 11:
											text3 = string.Format(HyperlinksCollectionEditor.b("䜤䘦䨨䀪䨬崮帰䘲嬴匶ᐸ堺刼匾⹀ㅂ罄杆㉈筊が瑎", num), spr\u2089.ᜀ(color));
											this.ᜀ(ref text3, ref flag);
											num2 = 15;
											continue;
										case 12:
											text3 += string.Format(HyperlinksCollectionEditor.b("儤䈦儨弪,䬮吰倲娴䔶堸伺吼倾⽀祂敄㱆祈㙊癌", num), HyperlinksCollectionEditor.b("値䤦䴨个弬䌮堰崲倴", num));
											this.ᜀ(ref text3, ref flag);
											num2 = 32;
											continue;
										case 13:
											text3 += string.Format(HyperlinksCollectionEditor.b("䌤䠦䜨弪,䤮倰帲尴嬶䀸ĺᴼ䐾煀㹂繄", num), font.Name);
											this.ᜀ(ref text3, ref flag);
											num2 = 43;
											continue;
										case 14:
											goto IL_05ED;
										case 15:
											goto IL_05ED;
										case 16:
											text3 += string.Format(HyperlinksCollectionEditor.b("儤䈦儨弪,䬮吰倲娴䔶堸伺吼倾⽀祂敄㱆祈㙊癌", num), HyperlinksCollectionEditor.b("䬤䠦䜨个", num));
											this.ᜀ(ref text3, ref flag);
											num2 = 26;
											continue;
										case 17:
											text3 += string.Format(HyperlinksCollectionEditor.b("䌤䠦䜨弪,尮䔰䨲头制\u0338\u1b3a䘼\u0f3e㱀硂", num), HyperlinksCollectionEditor.b("䬤䠦嬨䘪䰬䌮", num));
											this.ᜀ(ref text3, ref flag);
											num2 = 42;
											continue;
										case 18:
											num2 = 25;
											continue;
										case 19:
											text3 = string.Format(HyperlinksCollectionEditor.b("䜤䘦䨨䀪䨬崮帰䘲嬴匶ᐸ堺刼匾⹀ㅂ罄杆㉈筊が瑎", num), spr\u2089.ᜀ(color));
											this.ᜀ(ref text3, ref flag);
											num2 = 14;
											continue;
										case 20:
											text3 += string.Format(HyperlinksCollectionEditor.b("䌤䠦䜨弪,尮䔰䨲头制\u0338\u1b3a䘼\u0f3e㱀硂", num), HyperlinksCollectionEditor.b("䰤匦䠨䜪䐬䰮", num));
											this.ᜀ(ref text3, ref flag);
											num2 = 31;
											continue;
										case 21:
											goto IL_0696;
										case 22:
											if (text3.Length >= 2)
											{
												num2 = 44;
												continue;
											}
											goto IL_0322;
										case 23:
											num2 = 53;
											continue;
										case 24:
											if ((font.Style & FontStyle.Bold) != FontStyle.Bold)
											{
												num2 = 4;
												continue;
											}
											goto IL_07C0;
										case 25:
											if ((this.ᜇ.Font.Style & FontStyle.Italic) == FontStyle.Italic)
											{
												num2 = 17;
												continue;
											}
											goto IL_0900;
										case 26:
											goto IL_02FE;
										case 27:
											switch ((1 == 1) ? 1 : 0)
											{
											case 0:
											case 2:
												goto IL_06CA;
											default:
												if (false)
												{
												}
												if (font.Size != this.ᜇ.Font.Size)
												{
													num2 = 34;
													continue;
												}
												goto IL_0696;
											}
											break;
										case 28:
											goto IL_06CA;
										case 29:
											text3 += string.Format(HyperlinksCollectionEditor.b("䌤䠦䜨弪,堮吰娲刴弶䴸ĺᴼ䐾煀㹂繄", num), HyperlinksCollectionEditor.b("䜤䠦䔨伪", num));
											this.ᜀ(ref text3, ref flag);
											num2 = 6;
											continue;
										case 30:
											if ((this.ᜇ.Font.Style & FontStyle.Bold) == FontStyle.Bold)
											{
												num2 = 28;
												continue;
											}
											goto IL_07C0;
										case 31:
											goto IL_028F;
										case 32:
											goto IL_07E9;
										case 33:
											if ((font.Style & FontStyle.Underline) == FontStyle.Underline)
											{
												num2 = 45;
												continue;
											}
											goto IL_07E9;
										case 34:
											text3 += string.Format(HyperlinksCollectionEditor.b("䌤䠦䜨弪,尮堰䤲倴ശ\u1938䀺\u0d3c䈾ㅀ㝂繄", num), font.Size);
											this.ᜀ(ref text3, ref flag);
											num2 = 21;
											continue;
										case 35:
											if (flag)
											{
												num2 = 5;
												continue;
											}
											goto IL_095E;
										case 36:
											text3 += string.Format(HyperlinksCollectionEditor.b("䘤䠦䔨䐪弬ᔮᄰ䠲Դ䨶ȸ", num), spr\u2089.ᜀ(fontColor));
											this.ᜀ(ref text3, ref flag);
											num2 = 47;
											continue;
										case 37:
											num2 = 39;
											continue;
										case 38:
											if ((this.ᜇ.Font.Style & FontStyle.Underline) != FontStyle.Underline)
											{
												num2 = 12;
												continue;
											}
											goto IL_07E9;
										case 39:
											if ((this.ᜇ.Font.Style & FontStyle.Bold) != FontStyle.Bold)
											{
												num2 = 29;
												continue;
											}
											goto IL_034A;
										case 40:
											if ((font.Style & FontStyle.Underline) != FontStyle.Underline)
											{
												num2 = 46;
												continue;
											}
											goto IL_02FE;
										case 41:
											goto IL_07C0;
										case 42:
											goto IL_0900;
										case 43:
											goto IL_03AA;
										case 44:
											text3 = text3.Remove(text3.Length - 2, 2);
											num2 = 3;
											continue;
										case 45:
											num2 = 38;
											continue;
										case 46:
											num2 = 1;
											continue;
										case 47:
											goto IL_05C4;
										case 48:
											goto IL_0995;
										case 49:
											if ((font.Style & FontStyle.Bold) == FontStyle.Bold)
											{
												num2 = 37;
												continue;
											}
											goto IL_034A;
										case 50:
											if ((base.RowsCount & 1) == 1)
											{
												num2 = 23;
												continue;
											}
											num2 = 51;
											continue;
										case 51:
											if (color != this.ᜉ.OddBackColor)
											{
												num2 = 19;
												continue;
											}
											goto IL_05ED;
										case 52:
											goto IL_095E;
										case 53:
											if (color != this.ᜉ.BackColor)
											{
												num2 = 11;
												continue;
											}
											goto IL_05ED;
										}
										break;
										IL_028F:
										num2 = 2;
										continue;
										IL_02FE:
										num2 = 35;
										continue;
										IL_0322:
										text3 = string.Format(HyperlinksCollectionEditor.b("Ԥ否崨刪䄬䨮రᄲ临\u0736䐸\u193a", num), text3);
										num2 = 52;
										continue;
										IL_034A:
										num2 = 24;
										continue;
										IL_03AA:
										num2 = 27;
										continue;
										IL_05C4:
										num2 = 49;
										continue;
										IL_05ED:
										num2 = 0;
										continue;
										IL_0696:
										num2 = 9;
										continue;
										IL_06CA:
										text3 += string.Format(HyperlinksCollectionEditor.b("䌤䠦䜨弪,堮吰娲刴弶䴸ĺᴼ䐾煀㹂繄", num), HyperlinksCollectionEditor.b("䬤䠦嬨䘪䰬䌮", num));
										this.ᜀ(ref text3, ref flag);
										num2 = 41;
										continue;
										IL_07C0:
										num2 = 10;
										continue;
										IL_07E9:
										num2 = 40;
										continue;
										IL_0900:
										num2 = 33;
										continue;
										IL_095E:
										text = string.Concat(new object[] { text2, text3, '>', text });
										num2 = 48;
									}
								}
								IL_0995:
								return text;
							}
							finally
							{
								font.Dispose();
							}
							goto IL_099F;
						case 6:
							if ((base.RowsCount & 1) == 1)
							{
								num2 = 4;
								continue;
							}
							color = this.ᜉ.OddBackColor;
							if (true)
							{
							}
							num2 = 2;
							continue;
						case 7:
							goto IL_00F6;
						}
						break;
						IL_0097:
						font = this.ᜇ.Font.Clone() as Font;
						fontColor = this.ᜇ.FontColor;
						num2 = 5;
						continue;
						IL_00F6:
						num2 = 6;
						continue;
						IL_099F:
						color = this.ᜉ.BackColor;
						num2 = 3;
					}
				}
				return text;
			}
			}
		}

		// Token: 0x06000A2F RID: 2607 RVA: 0x00069A14 File Offset: 0x00068A14
		protected override void WriteTitleRow()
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
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x00069A50 File Offset: 0x00068A50
		protected override bool CharInSpecialCharacters(char Char)
		{
			switch (0)
			{
			default:
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00A5:
					goto IL_007B;
				default:
					if (false)
					{
					}
					goto IL_0059;
				}
				int num;
				int num2;
				char[] array;
				for (;;)
				{
					IL_0036:
					switch (num)
					{
					case 0:
						goto IL_00A5;
					case 1:
						goto IL_0094;
					case 2:
					{
						bool flag = true;
						num = 6;
						continue;
					}
					case 3:
					{
						if (num2 >= array.Length)
						{
							num = 1;
							continue;
						}
						char c = array[num2];
						num = 5;
						continue;
					}
					case 4:
						goto IL_0079;
					case 5:
					{
						char c;
						if (Char == c)
						{
							num = 2;
							continue;
						}
						num2++;
						num = 0;
						continue;
					}
					case 6:
					{
						bool flag;
						return flag;
					}
					}
					goto IL_0059;
				}
				IL_0079:
				goto IL_007B;
				IL_0094:
				if (true)
				{
				}
				return false;
				IL_0059:
				char[] array2 = new char[] { '<', '>', '&', '"' };
				array = array2;
				num2 = 0;
				num = 4;
				goto IL_0036;
				IL_007B:
				num = 3;
				goto IL_0036;
			}
			}
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x00069B40 File Offset: 0x00068B40
		internal new spr\u217F ᜀ()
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
			return base.ᜀ() as spr\u217F;
		}

		// Token: 0x06000A32 RID: 2610 RVA: 0x00069B88 File Offset: 0x00068B88
		protected override Type GetWriterType()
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
			return typeof(spr\u217F);
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x00069BD0 File Offset: 0x00068BD0
		private void ᜀ(int A_0)
		{
			int num = 18;
			for (;;)
			{
				if (true)
				{
				}
				string text = new string(' ', A_0);
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0053;
						default:
							if (false)
							{
							}
							this.ᜋ.Add(string.Concat(new object[]
							{
								text,
								HyperlinksCollectionEditor.b("䠭弯就䀳\u1b35帷嬹儻圽ⰿ㭁繃晅", num),
								this.ᜇ.Font.Name,
								';'
							}));
							num2 = 3;
							continue;
						}
						break;
					case 1:
						this.ᜋ.Add(string.Format(text + HyperlinksCollectionEditor.b("䠭弯就䀳\u1b35䬷匹䘻嬽稿扁㽃癅㕇㩉㡋畍", num), this.ᜇ.Font.Size));
						num2 = 5;
						continue;
					case 2:
						if ((byte)(this.ᜇ.DefaultOptions & DefaultOptions.FontName) != 1)
						{
							goto IL_0053;
						}
						goto IL_00A7;
					case 3:
						goto IL_00A7;
					case 4:
						if ((byte)(this.ᜇ.DefaultOptions & DefaultOptions.FontSize) != 2)
						{
							num2 = 1;
							continue;
						}
						return;
					case 5:
						return;
					}
					break;
					IL_0053:
					num2 = 0;
					continue;
					IL_00A7:
					num2 = 4;
				}
			}
		}

		// Token: 0x06000A34 RID: 2612 RVA: 0x00069D34 File Offset: 0x00068D34
		protected override void BeginDataExport()
		{
			int num = 12;
			for (;;)
			{
				base.BeginDataExport();
				this.ᜂ();
				this.ᜋ.Clear();
				this.ᜋ.Add(string.Concat(new object[]
				{
					HyperlinksCollectionEditor.b("\u0827\u0a29渫愭琯欱ᐳ䴵ᠷ堹崻崽⬿╁㙃⥅㵇⑉⡋瑍灏", num),
					spr\u2089.ᜀ(this.ᜇ.BackgroundColor),
					';',
					HyperlinksCollectionEditor.b("\u0827䤩䌫䈭弯䀱ำᘵ", num),
					spr\u2089.ᜀ(this.ᜇ.FontColor),
					';'
				}));
				this.ᜀ(9);
				int num2 = 13;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.ᜍ)
						{
							num2 = 7;
							continue;
						}
						goto IL_05A2;
					case 1:
						this.ᜋ.Add(string.Format(HyperlinksCollectionEditor.b("䨧䬩伫䔭圯䀱嬳䌵嘷帹ᄻ圽ⴿ⍁⍃⍅片橉㥋㱍㱏穑⽓晕╗獙", num), this.ᜇ.BackImageUrl));
						num2 = 16;
						continue;
					case 2:
						goto IL_0467;
					case 3:
						goto IL_031D;
					case 4:
						if (base.AddTitles)
						{
							num2 = 14;
							continue;
						}
						goto IL_01CB;
					case 5:
						goto IL_01CB;
					case 6:
						this.ᜋ.Add(string.Format(HyperlinksCollectionEditor.b("\u0827\u0a29ఫอ\u102fሱᐳᘵᠷᨹ᰻ḽ∿⍁❃ⵅ⽇㡉⍋㭍㹏㙑祓㕕㝗㙙㍛ⱝ婟䉡ὣ噥ᕧ兩", num), spr\u2089.ᜀ(this.ᜉ.OddBackColor)));
						if (true)
						{
						}
						num2 = 3;
						continue;
					case 7:
						this.ᜋ.Add(HyperlinksCollectionEditor.b("\u0827\u0a29ȫ稭䈯瀱眳ᘵ䌷ᨹ帻弽⌿⥁⍃㑅❇㽉≋⩍絏ㅑ㭓㩕㝗⡙晛繝", num) + spr\u2089.ᜀ(this.ᜉ.BorderColor) + HyperlinksCollectionEditor.b("\u0827圩", num));
						num2 = 2;
						continue;
					case 8:
						this.ᜋ.Add(string.Format(HyperlinksCollectionEditor.b("\u0827\u0a29ఫอ\u102fሱᐳᘵᠷᨹ᰻ḽ∿⍁❃ⵅ⽇㡉⍋㭍㹏㙑祓㕕㝗㙙㍛ⱝ婟䉡ὣ噥ᕧ兩", num), spr\u2089.ᜀ(this.ᜉ.HeadersBackColor)));
						num2 = 15;
						continue;
					case 9:
						if (!this.ᜁ())
						{
							num2 = 10;
							continue;
						}
						goto IL_013A;
					case 10:
						this.ᜋ.Add(string.Format(HyperlinksCollectionEditor.b("\u0827\u0a29ఫอ\u102fሱᐳᘵᠷᨹ᰻ḽ∿⍁❃ⵅ⽇㡉⍋㭍㹏㙑祓㕕㝗㙙㍛ⱝ婟䉡ὣ噥ᕧ兩", num), spr\u2089.ᜀ(this.ᜉ.BackColor)));
						num2 = 17;
						continue;
					case 11:
						if (!this.ᜁ())
						{
							num2 = 8;
							continue;
						}
						goto IL_046C;
					case 12:
						if (!this.ᜁ())
						{
							num2 = 6;
							continue;
						}
						goto IL_031D;
					case 13:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							if (this.ᜇ.BackImageUrl.Length <= 0)
							{
								goto IL_020B;
							}
							break;
						}
						num2 = 1;
						continue;
					case 14:
						this.ᜋ.Add(HyperlinksCollectionEditor.b("\u0827\u0a29ȫ稭堯怱嬳䄵䬷ᨹ䜻ḽ", num));
						num2 = 11;
						continue;
					case 15:
						goto IL_046C;
					case 16:
						goto IL_020B;
					case 17:
						goto IL_013A;
					}
					break;
					IL_013A:
					this.ᜋ.Add(string.Format(HyperlinksCollectionEditor.b("\u0827\u0a29ఫอ\u102fሱᐳᘵᠷᨹ᰻ḽ⌿ⵁ⡃⥅㩇灉汋㕍恏⽑潓", num), spr\u2089.ᜀ(this.ᜉ.FontColor)));
					this.ᜀ(12);
					this.ᜋ.Add(HyperlinksCollectionEditor.b("\u0827\u0a29儫", num));
					this.ᜋ.Add(HyperlinksCollectionEditor.b("\u0827\u0a29ȫ稭䈯紱倳刵ᠷᨹ䜻", num));
					num2 = 12;
					continue;
					IL_01CB:
					this.ᜋ.Add(HyperlinksCollectionEditor.b("\u0827\u0a29ȫ稭䈯怱嬳䄵䬷ᨹ䜻", num));
					num2 = 9;
					continue;
					IL_020B:
					this.ᜋ.Add(HyperlinksCollectionEditor.b("\u0827\u0a29儫", num));
					this.ᜋ.Add(HyperlinksCollectionEditor.b("\u0827\u0a29洫ᐭ尯嬱娳崵ᠷ䄹᰻崽⼿⹁⭃㑅片橉", num) + spr\u2089.ᜀ(this.ᜇ.LinkColor) + HyperlinksCollectionEditor.b("\u0827圩", num));
					this.ᜋ.Add(HyperlinksCollectionEditor.b("\u0827\u0a29洫ᐭ䘯嬱䜳張䰷弹堻ḽ㬿扁❃⥅⑇╉㹋瑍灏", num) + spr\u2089.ᜀ(this.ᜇ.LinkVisitedColor) + HyperlinksCollectionEditor.b("\u0827圩", num));
					this.ᜋ.Add(HyperlinksCollectionEditor.b("\u0827\u0a29洫ᐭ儯儱䀳張丷弹᰻䔽怿⅁⭃⩅❇㡉癋湍", num) + spr\u2089.ᜀ(this.ᜇ.LinkActiveColor) + HyperlinksCollectionEditor.b("\u0827圩", num));
					this.ᜍ = this.ᜉ.BorderColor != Color.White;
					num2 = 4;
					continue;
					IL_031D:
					this.ᜋ.Add(string.Format(HyperlinksCollectionEditor.b("\u0827\u0a29ఫอ\u102fሱᐳᘵᠷᨹ᰻ḽ⌿ⵁ⡃⥅㩇灉汋㕍恏⽑潓", num), spr\u2089.ᜀ(this.ᜉ.FontColor)));
					this.ᜀ(12);
					this.ᜋ.Add(HyperlinksCollectionEditor.b("\u0827\u0a29儫", num));
					num2 = 0;
					continue;
					IL_046C:
					this.ᜋ.Add(string.Format(HyperlinksCollectionEditor.b("\u0827\u0a29ఫอ\u102fሱᐳᘵᠷᨹ᰻ḽ⌿ⵁ⡃⥅㩇灉汋㕍恏⽑潓", num), spr\u2089.ᜀ(this.ᜉ.HeadersFontColor)));
					this.ᜋ.Add(HyperlinksCollectionEditor.b("\u0827\u0a29ఫอ\u102fሱᐳᘵᠷᨹ᰻ḽ☿ⵁ⩃㉅敇㵉⥋❍㝏㩑⁓汕硗㡙㍛㉝џ奡䑣ብ൧ቩᡫ䍭ᅯṱᵳᅵᙷ䁹屻ᵽ\ue57f\uec81\uf083\ue385慎놉", num));
					this.ᜀ(12);
					this.ᜋ.Add(HyperlinksCollectionEditor.b("\u0827\u0a29儫", num));
					num2 = 5;
				}
			}
			IL_0467:
			IL_05A2:
			this.ᜌ = 0;
		}

		// Token: 0x06000A35 RID: 2613 RVA: 0x0006A2EC File Offset: 0x000692EC
		protected override void AfterExport()
		{
			int num = 2;
			int num2 = 12;
			for (;;)
			{
				IEnumerator enumerator;
				switch (num2)
				{
				case 0:
					goto IL_0181;
				case 1:
					if (this.ᜄ > 0)
					{
						num2 = 6;
						continue;
					}
					goto IL_00E1;
				case 2:
					goto IL_00C5;
				case 3:
					if (this.ᜌ > 0)
					{
						num2 = 9;
						continue;
					}
					goto IL_00E1;
				case 4:
					try
					{
						num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_0223;
							case 1:
							{
								if (!enumerator.MoveNext())
								{
									goto IL_0233;
								}
								string text = (string)enumerator.Current;
								this.ᜀ().ᜇ(text);
								num2 = 0;
								continue;
							}
							case 3:
								num2 = 4;
								continue;
							case 4:
								goto IL_0245;
							}
							goto IL_01E3;
							IL_0223:
							num2 = 1;
							continue;
							IL_01E3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								IL_0233:
								num2 = 3;
								break;
							default:
								if (false)
								{
								}
								goto IL_0223;
							}
						}
						IL_0245:
						goto IL_0186;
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
										num2 = 2;
										continue;
									}
									goto IL_028A;
								case 1:
									goto IL_0288;
								case 2:
									disposable.Dispose();
									num2 = 1;
									continue;
								}
								break;
							}
						}
						IL_0288:
						IL_028A:;
					}
					goto IL_028B;
					IL_0186:
					num2 = 1;
					continue;
				case 5:
					this.ᜀ().ᜄ();
					this.ᜀ().ᜊ();
					num2 = 0;
					continue;
				case 6:
					if (true)
					{
					}
					num2 = 15;
					continue;
				case 7:
					this.ᜀ().ᜇ(HyperlinksCollectionEditor.b("∝༟嘡䔣䐥䐧伩ራ", num));
					num2 = 2;
					continue;
				case 8:
					goto IL_028B;
				case 9:
					num2 = 13;
					continue;
				case 10:
					if (this.ᜐ)
					{
						num2 = 5;
						continue;
					}
					goto IL_02B2;
				case 11:
					goto IL_00E1;
				case 13:
					if (this.\u1712[this.ᜌ - 1] != null)
					{
						num2 = 14;
						continue;
					}
					goto IL_00E1;
				case 14:
					(this.\u1712[this.ᜌ - 1] as sprᾐ).ᜀ((int)this.ᜑ.Position);
					num2 = 11;
					continue;
				case 15:
					if (this.ᜀ().ᜍ() is FileStream)
					{
						num2 = 8;
						continue;
					}
					goto IL_00E1;
				}
				if (this.ᜐ)
				{
					num2 = 7;
					continue;
				}
				IL_00C5:
				enumerator = base.Footer.GetEnumerator();
				num2 = 4;
				continue;
				IL_00E1:
				num2 = 10;
				continue;
				IL_028B:
				num2 = 3;
			}
			IL_0181:
			IL_02B2:
			base.AfterExport();
		}

		// Token: 0x06000A36 RID: 2614 RVA: 0x0006A5C4 File Offset: 0x000695C4
		protected override void EndDataExport()
		{
			int num = 15;
			switch (0)
			{
			default:
			{
				int num2 = 3;
				for (;;)
				{
					if (true)
					{
					}
					byte[] array;
					MemoryStream memoryStream;
					switch (num2)
					{
					case 0:
						num2 = 12;
						continue;
					case 1:
						num2 = 2;
						continue;
					case 2:
						if (this.ᜀ().ᜋ() != null)
						{
							num2 = 7;
							continue;
						}
						goto IL_08D3;
					case 4:
						this.ᜃ();
						num2 = 9;
						continue;
					case 5:
						goto IL_08D3;
					case 6:
						if (this.ᜀ().ᜍ() is FileStream)
						{
							num2 = 4;
							continue;
						}
						goto IL_098E;
					case 7:
						this.ᜀ().ᜋ().Close();
						num2 = 5;
						continue;
					case 8:
						if (this.ᜃ)
						{
							num2 = 16;
							continue;
						}
						goto IL_098E;
					case 9:
						goto IL_098E;
					case 10:
						try
						{
							for (;;)
							{
								StringListCollection stringListCollection = new StringListCollection();
								int num3 = 1;
								num2 = 4;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										num2 = 5;
										continue;
									case 1:
									{
										if (num3 > this.ᜌ)
										{
											num2 = 0;
											continue;
										}
										string text = spr\u2059.ᜀ(this.FileName, num3, 2);
										FileStream fileStream = new FileStream(text, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
										this.ᜀ().ᜀ(fileStream);
										this.ᜀ().ᜀ(new StreamWriter(fileStream, base.CurrentEncoding));
										num2 = 2;
										continue;
									}
									case 2:
										try
										{
											num2 = 1;
											for (;;)
											{
												FileStream fileStream;
												IEnumerator enumerator;
												switch (num2)
												{
												case 0:
													if (this.\u1712[num3 - 1] != null)
													{
														num2 = 22;
														continue;
													}
													goto IL_057E;
												case 2:
													if (fileStream.Read(array, 0, array.Length) != array.Length)
													{
														num2 = 6;
														continue;
													}
													goto IL_0360;
												case 3:
													goto IL_0822;
												case 4:
													if (memoryStream.Read(array, 0, array.Length) != array.Length)
													{
														num2 = 8;
														continue;
													}
													fileStream.Write(array, 0, array.Length);
													num2 = 3;
													continue;
												case 5:
													if (memoryStream.Read(array, 0, array.Length) != array.Length)
													{
														num2 = 12;
														continue;
													}
													fileStream.Write(array, 0, array.Length);
													num2 = 16;
													continue;
												case 6:
													goto IL_067C;
												case 7:
													fileStream.Seek((long)(this.\u1712[num3 - 1] as sprᾐ).ᜀ(), SeekOrigin.Begin);
													array = new byte[fileStream.Length - fileStream.Position];
													num2 = 21;
													continue;
												case 8:
													goto IL_043D;
												case 9:
												{
													sprᾐ sprᾐ = this.\u1712[num3 - 1] as sprᾐ;
													sprᾐ.ᜀ(sprᾐ.ᜀ() + this.ᜀ(stringListCollection));
													num2 = 10;
													continue;
												}
												case 10:
													goto IL_057E;
												case 11:
													memoryStream.SetLength(0L);
													num2 = 13;
													continue;
												case 12:
													goto IL_0482;
												case 13:
													if (this.\u1712[num3 - 1] != null)
													{
														num2 = 7;
														continue;
													}
													goto IL_0822;
												case 14:
													memoryStream.SetLength(0L);
													num2 = 0;
													continue;
												case 15:
													goto IL_0509;
												case 16:
													if (this.ᜅ.NavigationAlign == NavigationAlign.Bottom)
													{
														num2 = 9;
														continue;
													}
													goto IL_057E;
												case 17:
													goto IL_082E;
												case 18:
													try
													{
														num2 = 2;
														for (;;)
														{
															switch (num2)
															{
															case 0:
															{
																if (!enumerator.MoveNext())
																{
																	num2 = 4;
																	continue;
																}
																string text2 = (string)enumerator.Current;
																array = base.CurrentEncoding.GetBytes(text2 + HyperlinksCollectionEditor.b("☪✬", num));
																fileStream.Write(array, 0, array.Length);
																num2 = 1;
																continue;
															}
															case 3:
																goto IL_0312;
															case 4:
																num2 = 3;
																continue;
															}
															IL_02E9:
															num2 = 0;
															continue;
															goto IL_02E9;
														}
														IL_0312:
														goto IL_0442;
													}
													finally
													{
														for (;;)
														{
															IDisposable disposable = enumerator as IDisposable;
															num2 = 1;
															for (;;)
															{
																switch (num2)
																{
																case 0:
																	disposable.Dispose();
																	num2 = 2;
																	continue;
																case 1:
																	if (disposable != null)
																	{
																		num2 = 0;
																		continue;
																	}
																	goto IL_035F;
																case 2:
																	goto IL_035D;
																}
																break;
															}
														}
														IL_035D:
														IL_035F:;
													}
													goto IL_0360;
													IL_0442:
													memoryStream.Position = 0L;
													array = new byte[memoryStream.Length];
													num2 = 5;
													continue;
												case 19:
													try
													{
														num2 = 4;
														for (;;)
														{
															IL_0726:
															switch (num2)
															{
															case 0:
																num2 = 2;
																continue;
															case 2:
																goto IL_07D4;
															case 3:
															{
																IEnumerator enumerator2;
																while (enumerator2.MoveNext())
																{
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
																		string text3 = (string)enumerator2.Current;
																		array = base.CurrentEncoding.GetBytes(text3 + HyperlinksCollectionEditor.b("☪✬", num));
																		fileStream.Write(array, 0, array.Length);
																		num2 = 1;
																		goto IL_0726;
																	}
																	}
																}
																num2 = 0;
																continue;
															}
															}
															IL_0743:
															num2 = 3;
															continue;
															goto IL_0743;
														}
														IL_07D4:
														goto IL_03FD;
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
																	goto IL_0821;
																case 2:
																	goto IL_081F;
																}
																break;
															}
														}
														IL_081F:
														IL_0821:;
													}
													goto IL_0822;
													IL_03FD:
													memoryStream.Position = 0L;
													array = new byte[memoryStream.Length];
													num2 = 4;
													continue;
												case 20:
													if (this.ᜅ.NavigationAlign == NavigationAlign.Bottom)
													{
														num2 = 11;
														continue;
													}
													goto IL_0822;
												case 21:
												{
													if (fileStream.Read(array, 0, array.Length) != array.Length)
													{
														num2 = 15;
														continue;
													}
													memoryStream.Write(array, 0, array.Length);
													fileStream.Seek((long)(this.\u1712[num3 - 1] as sprᾐ).ᜀ(), SeekOrigin.Begin);
													this.ᜀ().ᜀ(this.ᜅ.PageTitle, this.ᜅ.FirstDisplayCaption, this.ᜅ.PriorDisplayCaption, this.ᜅ.NextDisplayCaption, this.ᜅ.LastDisplayCaption, this.FileName, this.ᜌ, num3, false, this.ᜃ, stringListCollection);
													IEnumerator enumerator2 = stringListCollection.GetEnumerator();
													num2 = 19;
													continue;
												}
												case 22:
													fileStream.Seek((long)(this.\u1712[num3 - 1] as sprᾐ).ᜁ(), SeekOrigin.Begin);
													array = new byte[fileStream.Length - fileStream.Position];
													num2 = 2;
													continue;
												}
												if (this.ᜅ.NavigationAlign == NavigationAlign.Top)
												{
													num2 = 14;
													continue;
												}
												goto IL_057E;
												IL_0360:
												memoryStream.Write(array, 0, array.Length);
												fileStream.Seek((long)(this.\u1712[num3 - 1] as sprᾐ).ᜁ(), SeekOrigin.Begin);
												this.ᜀ().ᜀ(this.ᜅ.PageTitle, this.ᜅ.FirstDisplayCaption, this.ᜅ.PriorDisplayCaption, this.ᜅ.NextDisplayCaption, this.ᜅ.LastDisplayCaption, this.FileName, this.ᜌ, num3, true, this.ᜃ, stringListCollection);
												enumerator = stringListCollection.GetEnumerator();
												num2 = 18;
												continue;
												IL_057E:
												num2 = 20;
												continue;
												IL_0822:
												num2 = 17;
											}
											IL_043D:
											throw new Exception(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("截䌬央倰弲尴匶瘸䬺堼䴾\u2040㝂ⱄ⡆❈ᑊὌ⩎ぐ㝒㱔㥖㹘\u085a⥜ⵞѠɢࡤ", num)));
											IL_0482:
											throw new Exception(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("截䌬央倰弲尴匶瘸䬺堼䴾\u2040㝂ⱄ⡆❈ᑊὌ⩎ぐ㝒㱔㥖㹘\u085a⥜ⵞѠɢࡤ", num)));
											IL_0509:
											throw new Exception(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("截䌬央倰弲尴匶瘸䬺堼䴾\u2040㝂ⱄ⡆❈ᑊὌ⩎ぐ㝒㱔㥖㹘\u085a⥜ⵞѠɢࡤ", num)));
											IL_067C:
											throw new Exception(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("截䌬央倰弲尴匶瘸䬺堼䴾\u2040㝂ⱄ⡆❈ᑊὌ⩎ぐ㝒㱔㥖㹘\u085a⥜ⵞѠɢࡤ", num)));
											IL_082E:;
										}
										finally
										{
											this.ᜀ().ᜋ().Close();
											this.ᜀ().ᜍ().Close();
										}
										num3++;
										num2 = 3;
										continue;
									case 3:
										goto IL_0863;
									case 4:
										goto IL_0863;
									case 5:
										goto IL_0895;
									}
									break;
									IL_0863:
									num2 = 1;
								}
							}
							IL_0895:
							goto IL_09BB;
						}
						finally
						{
							memoryStream.Close();
						}
						goto IL_08A1;
					case 11:
						if (this.ᜅ.NavigationAlign != NavigationAlign.None)
						{
							num2 = 0;
							continue;
						}
						goto IL_09BB;
					case 12:
						if (this.ᜌ > 1)
						{
							num2 = 1;
							continue;
						}
						goto IL_09BB;
					case 13:
						this.ᜀ().ᜍ().Close();
						num2 = 14;
						continue;
					case 14:
						goto IL_0948;
					case 15:
						num2 = 8;
						continue;
					case 16:
						goto IL_08A1;
					case 17:
						if (this.ᜀ().ᜍ() != null)
						{
							num2 = 13;
							continue;
						}
						goto IL_0948;
					}
					if (this.ᜄ > 0)
					{
						num2 = 15;
						continue;
					}
					break;
					IL_08A1:
					num2 = 6;
					continue;
					IL_08D3:
					num2 = 17;
					continue;
					IL_0948:
					array = null;
					memoryStream = new MemoryStream();
					num2 = 10;
					continue;
					IL_098E:
					num2 = 11;
				}
				IL_09BB:
				base.EndDataExport();
				return;
			}
			}
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x0006AFF8 File Offset: 0x00069FF8
		protected override string GetShowedFileName()
		{
			string text;
			for (;;)
			{
				text = base.GetShowedFileName();
				string text2 = spr\u2059.ᜀ(text, 1, 2);
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0075;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							text = text2;
							num = 4;
							continue;
						}
						break;
					case 1:
						num = 2;
						continue;
					case 2:
						if (!this.ᜃ)
						{
							num = 6;
							continue;
						}
						return text;
					case 3:
						if (this.ᜄ > 0)
						{
							num = 1;
							continue;
						}
						return text;
					case 4:
						return text;
					case 5:
						if (File.Exists(text2))
						{
							goto IL_0075;
						}
						return text;
					case 6:
						num = 5;
						continue;
					}
					break;
					IL_0075:
					num = 0;
				}
			}
			return text;
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x0006B0CC File Offset: 0x0006A0CC
		protected override string GetPrintedFileName()
		{
			string text;
			for (;;)
			{
				text = base.GetShowedFileName();
				string text2 = spr\u2059.ᜀ(text, 1, 2);
				int num = 6;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 4;
						continue;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0075;
						default:
							if (false)
							{
							}
							text = text2;
							num = 3;
							continue;
						}
						break;
					case 2:
						num = 5;
						continue;
					case 3:
						goto IL_0063;
					case 4:
						if (File.Exists(text2))
						{
							goto IL_0075;
						}
						goto IL_00BB;
					case 5:
						if (!this.ᜃ)
						{
							num = 0;
							continue;
						}
						goto IL_00BB;
					case 6:
						if (this.ᜄ > 0)
						{
							num = 2;
							continue;
						}
						goto IL_00BB;
					}
					break;
					IL_0075:
					num = 1;
				}
			}
			IL_0063:
			IL_00BB:
			if (true)
			{
			}
			return text;
		}

		/// <summary>
		/// Stops the current process of Save method invocation.
		/// </summary>
		// Token: 0x06000A39 RID: 2617 RVA: 0x0006B1A0 File Offset: 0x0006A1A0
		public override void Stop()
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
		}

		// Token: 0x06000A3A RID: 2618 RVA: 0x0006B1DC File Offset: 0x0006A1DC
		internal override string NormalString(string S)
		{
			int num = 13;
			switch (0)
			{
			default:
			{
				StringBuilder stringBuilder;
				for (;;)
				{
					stringBuilder = new StringBuilder((int)((double)S.Length * 1.25));
					int num2 = 0;
					int num3 = 18;
					for (;;)
					{
						char c;
						switch (num3)
						{
						case 0:
							if (this.InterpretTags)
							{
								num3 = 30;
								continue;
							}
							stringBuilder.Append(c);
							num3 = 3;
							continue;
						case 1:
							stringBuilder.Append(HyperlinksCollectionEditor.b("༨娪堬䀮䔰࠲", num));
							num3 = 20;
							continue;
						case 2:
						{
							char c2;
							if (c2 != '\n')
							{
								num3 = 12;
								continue;
							}
							stringBuilder.Append(HyperlinksCollectionEditor.b("ᔨ䤪弬ᄮ", num));
							num3 = 35;
							continue;
						}
						case 3:
							goto IL_01E5;
						case 4:
							if (true)
							{
							}
							num3 = 27;
							continue;
						case 5:
							num3 = 2;
							continue;
						case 6:
						{
							if (num2 >= S.Length)
							{
								num3 = 19;
								continue;
							}
							c = S[num2];
							char c2 = c;
							num3 = 10;
							continue;
						}
						case 7:
							num3 = 15;
							continue;
						case 8:
							goto IL_01E5;
						case 9:
							goto IL_0179;
						case 10:
						{
							char c2;
							if (c2 <= '\r')
							{
								num3 = 5;
								continue;
							}
							num3 = 11;
							continue;
						}
						case 11:
						{
							char c2;
							switch (c2)
							{
							case ' ':
								stringBuilder.Append(HyperlinksCollectionEditor.b("༨䔪伬尮䄰࠲", num));
								num3 = 22;
								continue;
							case '!':
								goto IL_034F;
							case '"':
								num3 = 24;
								continue;
							default:
								num3 = 9;
								continue;
							}
							break;
						}
						case 12:
							num3 = 21;
							continue;
						case 13:
							goto IL_01E5;
						case 14:
							goto IL_01E5;
						case 15:
						{
							char c2;
							switch (c2)
							{
							case '<':
								num3 = 36;
								continue;
							case '=':
								goto IL_034F;
							case '>':
								num3 = 33;
								continue;
							default:
								num3 = 26;
								continue;
							}
							break;
						}
						case 16:
							stringBuilder.Append(HyperlinksCollectionEditor.b("༨䜪夬ᐮ", num));
							num3 = 31;
							continue;
						case 17:
							goto IL_0273;
						case 18:
							goto IL_0273;
						case 19:
							goto IL_0297;
						case 20:
							goto IL_01E5;
						case 21:
						{
							char c2;
							if (c2 != '\r')
							{
								num3 = 4;
								continue;
							}
							goto IL_01E5;
						}
						case 22:
							goto IL_01E5;
						case 23:
							goto IL_01E5;
						case 24:
							if (this.InterpretTags)
							{
								num3 = 1;
								continue;
							}
							stringBuilder.Append(c);
							num3 = 8;
							continue;
						case 25:
							goto IL_01E5;
						case 26:
							num3 = 34;
							continue;
						case 27:
							goto IL_034F;
						case 28:
							stringBuilder.Append(HyperlinksCollectionEditor.b("༨䰪夬ᐮ", num));
							num3 = 25;
							continue;
						case 29:
						{
							char c2;
							if (c2 != '&')
							{
								num3 = 7;
								continue;
							}
							num3 = 0;
							continue;
						}
						case 30:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0179;
							default:
								if (false)
								{
								}
								stringBuilder.Append(HyperlinksCollectionEditor.b("༨䨪䀬弮ਰ", num));
								num3 = 14;
								continue;
							}
							break;
						case 31:
							goto IL_01E5;
						case 32:
							goto IL_01E5;
						case 33:
							if (this.InterpretTags)
							{
								num3 = 28;
								continue;
							}
							stringBuilder.Append(c);
							num3 = 32;
							continue;
						case 34:
							goto IL_034F;
						case 35:
							goto IL_01E5;
						case 36:
							if (this.InterpretTags)
							{
								num3 = 16;
								continue;
							}
							stringBuilder.Append(c);
							num3 = 23;
							continue;
						}
						break;
						IL_0179:
						num3 = 29;
						continue;
						IL_01E5:
						num2++;
						num3 = 17;
						continue;
						IL_0273:
						num3 = 6;
						continue;
						IL_034F:
						stringBuilder.Append(c);
						num3 = 13;
					}
				}
				IL_0297:
				return stringBuilder.ToString();
			}
			}
		}

		// Token: 0x06000A3B RID: 2619 RVA: 0x0006B65C File Offset: 0x0006A65C
		protected override void ExportToFile()
		{
			FileStream fileStream = (this.ᜑ = new FileStream(this.FileName, FileMode.Create));
			try
			{
				StreamWriter streamWriter = new StreamWriter(this.ᜑ, base.CurrentEncoding);
				try
				{
					this.SaveToMemoryStream(this.ᜑ, streamWriter);
				}
				finally
				{
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							((IDisposable)streamWriter).Dispose();
							num = 2;
							continue;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								goto IL_0092;
							}
							break;
						}
						if (streamWriter == null)
						{
							goto IL_009A;
						}
						num = 0;
					}
					IL_0092:
					if (false)
					{
					}
					IL_009A:;
				}
			}
			finally
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						((IDisposable)fileStream).Dispose();
						num = 2;
						continue;
					case 2:
						goto IL_00D4;
					}
					if (fileStream == null)
					{
						goto IL_00DE;
					}
					num = 0;
				}
				IL_00D4:
				if (true)
				{
				}
				IL_00DE:;
			}
		}

		/// <summary>
		/// This method saves the current value of the TableOptions and HtmlOptions properties to the file 
		/// specified by the FileName parameter. The saved template can be loaded later using the 
		/// LoadTemplateFromFile() method.
		/// </summary>
		/// <param name="FileName">File name</param>
		// Token: 0x06000A3C RID: 2620 RVA: 0x0006B764 File Offset: 0x0006A764
		public void SaveTemplateToFile(string FileName)
		{
			int num = 13;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			XMLFile xmlfile = new XMLFile(FileName);
			xmlfile.WriteValue(HyperlinksCollectionEditor.b("愨缪怬挮ᄰ尲䔴䌶倸吺匼䰾", num), HyperlinksCollectionEditor.b("欨䨪丬䐮嘰䄲娴䈶圸强\u103c尾⹀⽂⩄㕆", num), this.ᜇ.BackgroundColor.ToArgb().ToString(HyperlinksCollectionEditor.b("焨", num)));
			xmlfile.WriteValue(HyperlinksCollectionEditor.b("愨缪怬挮ᄰ尲䔴䌶倸吺匼䰾", num), HyperlinksCollectionEditor.b("漨䐪䌬嬮\u1c30倲娴嬶嘸䤺", num), this.ᜇ.FontColor.ToArgb().ToString(HyperlinksCollectionEditor.b("焨", num)));
			xmlfile.WriteValue(HyperlinksCollectionEditor.b("愨缪怬挮ᄰ尲䔴䌶倸吺匼䰾", num), HyperlinksCollectionEditor.b("漨䐪䌬嬮\u1c30唲吴娶倸场䐼", num), this.ᜇ.Font.Name);
			xmlfile.WriteValue(HyperlinksCollectionEditor.b("愨缪怬挮ᄰ尲䔴䌶倸吺匼䰾", num), HyperlinksCollectionEditor.b("攨䈪䌬䐮爰尲头堶䬸", num), this.ᜇ.LinkColor.ToArgb().ToString(HyperlinksCollectionEditor.b("焨", num)));
			xmlfile.WriteValue(HyperlinksCollectionEditor.b("愨缪怬挮ᄰ尲䔴䌶倸吺匼䰾", num), HyperlinksCollectionEditor.b("缨未䐬䄮娰瀲娴嬶嘸䤺", num), this.ᜇ.LinkVisitedColor.ToArgb().ToString(HyperlinksCollectionEditor.b("焨", num)));
			xmlfile.WriteValue(HyperlinksCollectionEditor.b("愨缪怬挮ᄰ尲䔴䌶倸吺匼䰾", num), HyperlinksCollectionEditor.b("栨未䐬䄮娰瀲娴嬶嘸䤺", num), this.ᜇ.LinkActiveColor.ToArgb().ToString(HyperlinksCollectionEditor.b("焨", num)));
			xmlfile.WriteValue(HyperlinksCollectionEditor.b("紨䨪伬䌮吰ጲ娴䜶䴸刺刼儾㉀", num), HyperlinksCollectionEditor.b("愨个䰬䬮吰䄲ᠴ唶常堺刼匾⹀ㅂ", num), this.ᜉ.HeadersBackColor.ToArgb().ToString(HyperlinksCollectionEditor.b("焨", num)));
			xmlfile.WriteValue(HyperlinksCollectionEditor.b("紨䨪伬䌮吰ጲ娴䜶䴸刺刼儾㉀", num), HyperlinksCollectionEditor.b("愨个䰬䬮吰䄲ᠴ吶嘸场刼䴾", num), this.ᜉ.HeadersFontColor.ToArgb().ToString(HyperlinksCollectionEditor.b("焨", num)));
			xmlfile.WriteValue(HyperlinksCollectionEditor.b("紨䨪伬䌮吰ጲ娴䜶䴸刺刼儾㉀", num), HyperlinksCollectionEditor.b("紨䨪伬䌮吰Ḳ嘴堶唸吺似", num), this.ᜉ.FontColor.ToArgb().ToString(HyperlinksCollectionEditor.b("焨", num)));
			xmlfile.WriteValue(HyperlinksCollectionEditor.b("紨䨪伬䌮吰ጲ娴䜶䴸刺刼儾㉀", num), HyperlinksCollectionEditor.b("氨崪䠬䄮渰䄲娴䀶ᐸ夺娼尾⹀⽂⩄㕆", num), this.ᜉ.BackColor.ToArgb().ToString(HyperlinksCollectionEditor.b("焨", num)));
			xmlfile.WriteValue(HyperlinksCollectionEditor.b("紨䨪伬䌮吰ጲ娴䜶䴸刺刼儾㉀", num), HyperlinksCollectionEditor.b("昨伪䤬瀮䌰尲䈴ᨶ嬸尺帼倾ⵀⱂ㝄", num), this.ᜉ.OddBackColor.ToArgb().ToString(HyperlinksCollectionEditor.b("焨", num)));
			xmlfile.WriteValue(HyperlinksCollectionEditor.b("紨䨪伬䌮吰ጲ娴䜶䴸刺刼儾㉀", num), HyperlinksCollectionEditor.b("欨䐪弬䬮吰䄲ᠴ吶嘸场刼䴾", num), this.ᜉ.BorderColor.ToArgb().ToString(HyperlinksCollectionEditor.b("焨", num)));
			xmlfile.SaveToFile(FileName);
		}

		/// <summary>
		/// This method loads from the FileName file the template previously saved by the SaveTemplateToFile() procedure.
		/// </summary>
		/// <param name="FileName">File name</param>
		// Token: 0x06000A3D RID: 2621 RVA: 0x0006BB38 File Offset: 0x0006AB38
		public void LoadTemplateFromFile(string FileName)
		{
			int num = 2;
			if (true)
			{
			}
			switch (0)
			{
			default:
			{
				XMLFile xmlfile;
				string text;
				for (;;)
				{
					IL_0034:
					xmlfile = new XMLFile(FileName);
					this.ᜇ.BackgroundColor = Color.FromArgb(Convert.ToInt32(xmlfile.ReadValue(HyperlinksCollectionEditor.b("嘝琟漡栣إ䜧娩堫䜭弯就䜳", num), HyperlinksCollectionEditor.b("尝䄟䄡伣䄥娧䔩夫䀭启ἱ圳夵吷唹主", num), this.ᜇ.BackgroundColor.ToArgb().ToString(HyperlinksCollectionEditor.b("䘝", num))), 16));
					this.ᜇ.FontColor = Color.FromArgb(Convert.ToInt32(xmlfile.ReadValue(HyperlinksCollectionEditor.b("嘝琟漡栣إ䜧娩堫䜭弯就䜳", num), HyperlinksCollectionEditor.b("堝伟䰡倣ଥ䬧䔩䀫䄭䈯", num), this.ᜇ.FontColor.ToArgb().ToString(HyperlinksCollectionEditor.b("䘝", num))), 16));
					text = xmlfile.ReadValue(HyperlinksCollectionEditor.b("嘝琟漡栣إ䜧娩堫䜭弯就䜳", num), HyperlinksCollectionEditor.b("堝伟䰡倣ଥ丧䬩䄫䜭尯䬱", num), this.ᜇ.Font.Name);
					for (;;)
					{
						IL_0134:
						int num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0134;
								default:
									if (false)
									{
									}
									this.ᜇ.Font.Dispose();
									num2 = 2;
									continue;
								}
								break;
							case 1:
								if (this.ᜇ.Font != null)
								{
									num2 = 0;
									continue;
								}
								goto IL_019F;
							case 2:
								goto IL_019D;
							}
							goto IL_0034;
						}
					}
				}
				IL_019D:
				IL_019F:
				this.ᜇ.Font = new Font(text, 8f);
				this.ᜇ.LinkColor = Color.FromArgb(Convert.ToInt32(xmlfile.ReadValue(HyperlinksCollectionEditor.b("嘝琟漡栣إ䜧娩堫䜭弯就䜳", num), HyperlinksCollectionEditor.b("初䤟䰡伣攥䜧䘩䌫尭", num), this.ᜇ.LinkColor.ToArgb().ToString(HyperlinksCollectionEditor.b("䘝", num))), 16));
				this.ᜇ.LinkVisitedColor = Color.FromArgb(Convert.ToInt32(xmlfile.ReadValue(HyperlinksCollectionEditor.b("嘝琟漡栣إ䜧娩堫䜭弯就䜳", num), HyperlinksCollectionEditor.b("䠝氟䬡䨣䴥欧䔩䀫䄭䈯", num), this.ᜇ.LinkVisitedColor.ToArgb().ToString(HyperlinksCollectionEditor.b("䘝", num))), 16));
				this.ᜇ.LinkActiveColor = Color.FromArgb(Convert.ToInt32(xmlfile.ReadValue(HyperlinksCollectionEditor.b("嘝琟漡栣إ䜧娩堫䜭弯就䜳", num), HyperlinksCollectionEditor.b("弝氟䬡䨣䴥欧䔩䀫䄭䈯", num), this.ᜇ.LinkActiveColor.ToArgb().ToString(HyperlinksCollectionEditor.b("䘝", num))), 16));
				this.ᜉ.HeadersBackColor = Color.FromArgb(Convert.ToInt32(xmlfile.ReadValue(HyperlinksCollectionEditor.b("䨝䄟䀡䠣䌥\u0827䔩尫娭夯崱娳䔵", num), HyperlinksCollectionEditor.b("嘝䔟䌡䀣䌥娧ܩ丫䤭匯崱堳夵䨷", num), this.ᜉ.HeadersBackColor.ToArgb().ToString(HyperlinksCollectionEditor.b("䘝", num))), 16));
				this.ᜉ.HeadersFontColor = Color.FromArgb(Convert.ToInt32(xmlfile.ReadValue(HyperlinksCollectionEditor.b("䨝䄟䀡䠣䌥\u0827䔩尫娭夯崱娳䔵", num), HyperlinksCollectionEditor.b("嘝䔟䌡䀣䌥娧ܩ伫䄭尯崱䘳", num), this.ᜉ.HeadersFontColor.ToArgb().ToString(HyperlinksCollectionEditor.b("䘝", num))), 16));
				this.ᜉ.FontColor = Color.FromArgb(Convert.ToInt32(xmlfile.ReadValue(HyperlinksCollectionEditor.b("䨝䄟䀡䠣䌥\u0827䔩尫娭夯崱娳䔵", num), HyperlinksCollectionEditor.b("䨝䄟䀡䠣䌥ԧ䤩䌫䈭弯䀱", num), this.ᜉ.FontColor.ToArgb().ToString(HyperlinksCollectionEditor.b("䘝", num))), 16));
				this.ᜉ.BackColor = Color.FromArgb(Convert.ToInt32(xmlfile.ReadValue(HyperlinksCollectionEditor.b("䨝䄟䀡䠣䌥\u0827䔩尫娭夯崱娳䔵", num), HyperlinksCollectionEditor.b("嬝嘟䜡䨣礥娧䔩嬫\u032d刯唱圳夵吷唹主", num), this.ᜉ.BackColor.ToArgb().ToString(HyperlinksCollectionEditor.b("䘝", num))), 16));
				this.ᜉ.OddBackColor = Color.FromArgb(Convert.ToInt32(xmlfile.ReadValue(HyperlinksCollectionEditor.b("䨝䄟䀡䠣䌥\u0827䔩尫娭夯崱娳䔵", num), HyperlinksCollectionEditor.b("儝䐟䘡笣吥䜧崩ī䰭圯儱嬳娵圷䠹", num), this.ᜉ.OddBackColor.ToArgb().ToString(HyperlinksCollectionEditor.b("䘝", num))), 16));
				this.ᜉ.BorderColor = Color.FromArgb(Convert.ToInt32(xmlfile.ReadValue(HyperlinksCollectionEditor.b("䨝䄟䀡䠣䌥\u0827䔩尫娭夯崱娳䔵", num), HyperlinksCollectionEditor.b("尝伟倡䀣䌥娧ܩ伫䄭尯崱䘳", num), this.ᜉ.BorderColor.ToArgb().ToString(HyperlinksCollectionEditor.b("䘝", num))), 16));
				return;
			}
			}
		}

		/// <summary>
		/// Gets or sets whether use CSS file.
		/// </summary>
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000A3E RID: 2622 RVA: 0x0006C080 File Offset: 0x0006B080
		// (set) Token: 0x06000A3F RID: 2623 RVA: 0x0006C0C4 File Offset: 0x0006B0C4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[DefaultValue(UsingCSS.Internal)]
		[Description("Gets or sets whether use CSS file.")]
		public UsingCSS UsingCSS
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
				return this.ᜊ;
			}
			set
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					num = 1;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 2:
						this.ᜊ = value;
						num = 0;
						continue;
					}
					if (value == this.ᜊ)
					{
						break;
					}
					num = 2;
				}
			}
		}

		/// <summary>
		/// Gets or sets css file name.
		/// </summary>
		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000A40 RID: 2624 RVA: 0x0006C140 File Offset: 0x0006B140
		// (set) Token: 0x06000A41 RID: 2625 RVA: 0x0006C184 File Offset: 0x0006B184
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[DefaultValue("")]
		[Description("Gets or sets css file name.")]
		public string CSSFileName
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
				return this.ᜆ;
			}
			set
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num = 1;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜆ = value;
						num = 2;
						continue;
					case 2:
						return;
					}
					if (true)
					{
					}
					if (!(value != this.ᜆ))
					{
						break;
					}
					num = 0;
				}
			}
		}

		/// <summary>
		/// Indicates whether override css file if the file already exists.
		/// </summary>
		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000A42 RID: 2626 RVA: 0x0006C204 File Offset: 0x0006B204
		// (set) Token: 0x06000A43 RID: 2627 RVA: 0x0006C248 File Offset: 0x0006B248
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[Description("Indicates whether override css file if the file already exists.")]
		[DefaultValue(true)]
		public bool OverwriteCSSFile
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
				return this.ᜎ;
			}
			set
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num = 0;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 1:
						this.ᜎ = value;
						num = 2;
						continue;
					case 2:
						return;
					}
					if (true)
					{
					}
					if (value == this.ᜎ)
					{
						break;
					}
					num = 1;
				}
			}
		}

		/// <summary>
		/// Gets or sets table element options of html document in result html file.
		/// </summary>
		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000A44 RID: 2628 RVA: 0x0006C2C4 File Offset: 0x0006B2C4
		// (set) Token: 0x06000A45 RID: 2629 RVA: 0x0006C308 File Offset: 0x0006B308
		[Description("Gets or sets table element options of html page in result html file.")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public HtmlTableOptions HtmlTableOptions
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
				return this.ᜉ;
			}
			set
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜉ = value;
						num = 2;
						continue;
					case 1:
						if (value == this.ᜉ)
						{
							return;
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
							num = 0;
							continue;
						}
						break;
					case 2:
						return;
					case 4:
						if (true)
						{
						}
						num = 1;
						continue;
					}
					if (value == null)
					{
						break;
					}
					num = 4;
				}
			}
		}

		/// <summary>
		/// Gets or sets text element options of html document in result html file.
		/// </summary>
		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000A46 RID: 2630 RVA: 0x0006C3A0 File Offset: 0x0006B3A0
		// (set) Token: 0x06000A47 RID: 2631 RVA: 0x0006C3E4 File Offset: 0x0006B3E4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Gets or sets text element options of html document in result html file.")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public HtmlTextOptions HtmlTextOptions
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
				return this.ᜇ;
			}
			set
			{
				int num = 3;
				for (;;)
				{
					if (true)
					{
					}
					switch (num)
					{
					case 0:
						return;
					case 1:
						if (value == this.ᜇ)
						{
							return;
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
							num = 2;
							continue;
						}
						break;
					case 2:
						this.ᜇ = value;
						num = 0;
						continue;
					case 4:
						num = 1;
						continue;
					}
					if (value == null)
					{
						break;
					}
					num = 4;
				}
			}
		}

		/// <summary>
		/// Gets or sets template style of html document.
		/// </summary>
		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000A48 RID: 2632 RVA: 0x0006C47C File Offset: 0x0006B47C
		// (set) Token: 0x06000A49 RID: 2633 RVA: 0x0006C4C0 File Offset: 0x0006B4C0
		[Description("Gets or sets template style of html document.")]
		[DefaultValue(HtmlStyle.DOS)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public HtmlStyle HtmlStyle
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
				return this.ᜈ;
			}
			set
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						this.ᜈ = value;
						num = 4;
						continue;
					case 2:
						goto IL_00D5;
					case 3:
						return;
					case 4:
						switch (value)
						{
						case HtmlStyle.Desert:
							goto IL_01A0;
						case HtmlStyle.Silver:
							goto IL_006D;
						case HtmlStyle.DOS:
							goto IL_0055;
						case HtmlStyle.Yellow:
							goto IL_00A7;
						case HtmlStyle.Gray:
							goto IL_017B;
						case HtmlStyle.MSMoney:
							goto IL_00DA;
						case HtmlStyle.Murky:
							goto IL_0188;
						case HtmlStyle.Olive:
							goto IL_01AC;
						case HtmlStyle.Plain:
							goto IL_0091;
						case HtmlStyle.Brick:
							goto IL_0079;
						case HtmlStyle.Eggplant:
							return;
						case HtmlStyle.Lilac:
							goto IL_003D;
						case HtmlStyle.Maple:
							goto IL_0194;
						case HtmlStyle.Marine:
							goto IL_0061;
						case HtmlStyle.Rose:
							goto IL_00B3;
						case HtmlStyle.Green:
							goto IL_0085;
						case HtmlStyle.Wheat:
							this.ᜀ(HtmlExportStyles.Wheat);
							num = 2;
							continue;
						case HtmlStyle.Normal:
							goto IL_0049;
						default:
							num = 3;
							continue;
						}
						break;
					}
					if (this.ᜈ == value)
					{
						return;
					}
					num = 1;
				}
				IL_003D:
				this.ᜀ(HtmlExportStyles.Lilac);
				return;
				IL_0049:
				this.ᜀ(HtmlExportStyles.Normal);
				return;
				IL_0055:
				this.ᜀ(HtmlExportStyles.DOS);
				return;
				IL_0061:
				this.ᜀ(HtmlExportStyles.Marine);
				return;
				IL_006D:
				this.ᜀ(HtmlExportStyles.Silver);
				return;
				IL_0079:
				this.ᜀ(HtmlExportStyles.Brick);
				return;
				IL_0085:
				this.ᜀ(HtmlExportStyles.Green);
				return;
				IL_0091:
				this.ᜀ(HtmlExportStyles.Plain);
				return;
				IL_00A7:
				this.ᜀ(HtmlExportStyles.Yellow);
				return;
				IL_00B3:
				this.ᜀ(HtmlExportStyles.Rose);
				return;
				IL_00D5:
				return;
				IL_00DA:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0194:
					this.ᜀ(HtmlExportStyles.Maple);
					return;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					this.ᜀ(HtmlExportStyles.MSMoney);
					return;
				}
				return;
				IL_017B:
				this.ᜀ(HtmlExportStyles.Gray);
				return;
				IL_0188:
				this.ᜀ(HtmlExportStyles.Murky);
				return;
				IL_01A0:
				this.ᜀ(HtmlExportStyles.Desert);
				return;
				IL_01AC:
				this.ᜀ(HtmlExportStyles.Olive);
			}
		}

		/// <summary>
		/// Gets or sets maximum number of result records in the result html file.
		/// </summary>
		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000A4A RID: 2634 RVA: 0x0006C688 File Offset: 0x0006B688
		// (set) Token: 0x06000A4B RID: 2635 RVA: 0x0006C6CC File Offset: 0x0006B6CC
		[Description("Gets or sets maximum number of result records in the result html file.")]
		[DefaultValue(0)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public int PageRecords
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
							if (value < 0)
							{
								goto IL_008A;
							}
							this.ᜄ = value;
							num = 4;
							continue;
						case 2:
							if (true)
							{
							}
							num = 0;
							continue;
						case 3:
							goto IL_0095;
						case 4:
							goto IL_0074;
						}
						if (this.ᜄ != value)
						{
							num = 2;
							continue;
						}
						return;
					}
					IL_008A:
					num = 3;
				}
				IL_0074:
				return;
				IL_0095:
				this.ᜄ = 0;
			}
		}

		/// <summary>
		/// Indicates whether create the Html index file automatically.
		/// </summary>
		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000A4C RID: 2636 RVA: 0x0006C770 File Offset: 0x0006B770
		// (set) Token: 0x06000A4D RID: 2637 RVA: 0x0006C7B4 File Offset: 0x0006B7B4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[Description("Indicates whether create the Html index file automatically.")]
		[DefaultValue(false)]
		public bool GenerateIndex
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
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num = 2;
					break;
				}
				for (;;)
				{
					if (true)
					{
					}
					switch (num)
					{
					case 0:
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
		/// Gets or sets the options of navigation links.
		/// </summary>
		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000A4E RID: 2638 RVA: 0x0006C830 File Offset: 0x0006B830
		// (set) Token: 0x06000A4F RID: 2639 RVA: 0x0006C874 File Offset: 0x0006B874
		[Description("Gets or sets the options of navigation links.")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public HtmlExportIndexOption HtmlIndexOption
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
				return this.ᜅ;
			}
			set
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						if (true)
						{
						}
						this.ᜅ = value;
						num = 0;
						continue;
					case 3:
						num = 4;
						continue;
					case 4:
						if (value == this.ᜅ)
						{
							return;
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
							num = 1;
							continue;
						}
						break;
					}
					if (value == null)
					{
						break;
					}
					num = 3;
				}
			}
		}

		/// <summary>
		/// Indicates whether boolean columns are exported as checkboxs.
		/// </summary>
		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000A50 RID: 2640 RVA: 0x0006C90C File Offset: 0x0006B90C
		// (set) Token: 0x06000A51 RID: 2641 RVA: 0x0006C950 File Offset: 0x0006B950
		[DefaultValue(false)]
		[Description("Indicates whether boolean columns are exported as checkboxs.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public bool BoolAsCheckBox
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
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num = 2;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜂ = value;
						num = 1;
						continue;
					case 1:
						goto IL_005A;
					}
					if (value == this.ᜂ)
					{
						return;
					}
					num = 0;
				}
				IL_005A:
				if (true)
				{
				}
			}
		}

		/// <summary>
		/// Indicates whether all special symbols &lt; &gt; " &amp; found in exported data (text) will be replaced with corresponding &lt; &gt; " &amp; ones.
		/// </summary>
		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000A52 RID: 2642 RVA: 0x0006C9CC File Offset: 0x0006B9CC
		// (set) Token: 0x06000A53 RID: 2643 RVA: 0x0006CA10 File Offset: 0x0006BA10
		[Description("Indicates whether all special symbols &lt; &gt; &quot; &amp; found in exported data (text) will be replaced with corresponding &lt; &gt; &quot; &amp; ones.")]
		[DefaultValue(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public bool InterpretTags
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
				return this.ᜏ;
			}
			set
			{
				int num;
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
					num = 1;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜏ = value;
						num = 2;
						continue;
					case 2:
						return;
					}
					if (value == this.ᜏ)
					{
						break;
					}
					num = 0;
				}
			}
		}

		/// <summary>
		/// Gets or sets the title of result file.
		/// </summary>
		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000A54 RID: 2644 RVA: 0x0006CA8C File Offset: 0x0006BA8C
		// (set) Token: 0x06000A55 RID: 2645 RVA: 0x0006CAD0 File Offset: 0x0006BAD0
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public new string Title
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
				return base.Title;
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
				base.Title = value;
			}
		}

		/// <summary>
		/// Gets or sets the aligments of the exproted columns.
		/// </summary>
		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000A56 RID: 2646 RVA: 0x0006CB14 File Offset: 0x0006BB14
		// (set) Token: 0x06000A57 RID: 2647 RVA: 0x0006CB58 File Offset: 0x0006BB58
		[Editor("System.Windows.Forms.Design.StringCollectionEditor, System.Design", typeof(UITypeEditor))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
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
				if (true)
				{
				}
				if (false)
				{
				}
				base.ColumnsAlign = value;
			}
		}

		/// <summary>
		/// Allows you to select string fields that will not be truncated by occurrences of carriage returns. 
		/// </summary>
		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000A58 RID: 2648 RVA: 0x0006CB9C File Offset: 0x0006BB9C
		// (set) Token: 0x06000A59 RID: 2649 RVA: 0x0006CBE0 File Offset: 0x0006BBE0
		[Description("Allows you to select string fields that will not be truncated by occurrences of carriage returns.")]
		[Editor("System.Windows.Forms.Design.StringCollectionEditor, System.Design", typeof(UITypeEditor))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public new StringListCollection NotTruncatableColumns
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

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000A5A RID: 2650 RVA: 0x0006CC24 File Offset: 0x0006BC24
		// (set) Token: 0x06000A5B RID: 2651 RVA: 0x0006CC68 File Offset: 0x0006BC68
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[DefaultValue("")]
		[Browsable(true)]
		[Editor(typeof(HtmlFileNameEditor), typeof(UITypeEditor))]
		public new string FileName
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
		/// Gets or sets the encoding type of result data exported.
		/// </summary>
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000A5C RID: 2652 RVA: 0x0006CCAC File Offset: 0x0006BCAC
		// (set) Token: 0x06000A5D RID: 2653 RVA: 0x0006CCF0 File Offset: 0x0006BCF0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[DefaultValue(EncodingType.UTF8)]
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
				if (false)
				{
				}
				if (true)
				{
				}
				base.DataEncoding = value;
			}
		}

		/// <summary>
		/// Indicate whether export long char/binary column.
		/// </summary>
		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000A5E RID: 2654 RVA: 0x0006CD34 File Offset: 0x0006BD34
		// (set) Token: 0x06000A5F RID: 2655 RVA: 0x0006CD78 File Offset: 0x0006BD78
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[DefaultValue(false)]
		[Browsable(true)]
		[Description("Indicate whether export long char/binary column.")]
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
				if (false)
				{
				}
				if (true)
				{
				}
				base.ExportLongColumn = value;
			}
		}

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06000A60 RID: 2656 RVA: 0x0006CDBC File Offset: 0x0006BDBC
		// (remove) Token: 0x06000A61 RID: 2657 RVA: 0x0006CE00 File Offset: 0x0006BE00
		protected new event CellParamsEventHandler GetCellParams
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
				base.GetCellParams += value;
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
				base.GetCellParams -= value;
			}
		}

		// Token: 0x040007BD RID: 1981
		private string \u2460\u008B\u0081\u0084;

		// Token: 0x040007BE RID: 1982
		private new bool ᜀ;

		// Token: 0x040007BF RID: 1983
		private new License ᜁ;

		// Token: 0x040007C0 RID: 1984
		private new bool ᜂ;

		// Token: 0x040007C1 RID: 1985
		private new bool ᜃ;

		// Token: 0x040007C2 RID: 1986
		private new int ᜄ;

		// Token: 0x040007C3 RID: 1987
		private HtmlExportIndexOption ᜅ = new HtmlExportIndexOption();

		// Token: 0x040007C4 RID: 1988
		private string ᜆ = string.Empty;

		// Token: 0x040007C5 RID: 1989
		private HtmlTextOptions ᜇ = new HtmlTextOptions();

		// Token: 0x040007C6 RID: 1990
		private HtmlStyle ᜈ = HtmlStyle.DOS;

		// Token: 0x040007C7 RID: 1991
		private HtmlTableOptions ᜉ = new HtmlTableOptions();

		// Token: 0x040007C8 RID: 1992
		private UsingCSS ᜊ;

		// Token: 0x040007C9 RID: 1993
		private StringListCollection ᜋ = new StringListCollection();

		// Token: 0x040007CA RID: 1994
		private int ᜌ;

		// Token: 0x040007CB RID: 1995
		private bool ᜍ;

		// Token: 0x040007CC RID: 1996
		private float[] \u2460\u00A2\u00A1\u00A8;

		// Token: 0x040007CD RID: 1997
		private bool ᜎ = true;

		// Token: 0x040007CE RID: 1998
		private bool ᜏ = true;

		// Token: 0x040007CF RID: 1999
		private bool ᜐ;

		// Token: 0x040007D0 RID: 2000
		private FileStream ᜑ;

		// Token: 0x040007D1 RID: 2001
		private ArrayList \u1712 = new ArrayList();
	}
}
