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

namespace Spire.DataExport.RTF
{
	/// <summary>
	/// The RTFExport is the export component for data exporting into Rich Text Format file format.
	/// </summary>
	// Token: 0x02000175 RID: 373
	[ToolboxItem(true)]
	[LicenseProvider(typeof(DataExportLicenseProvider))]
	public class RTFExport : FormatTextExport
	{
		// Token: 0x060009BC RID: 2492 RVA: 0x00062C3C File Offset: 0x00061C3C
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
			this.ᜁ = new RTFOptions(this);
			this.m_currEncoding = Encoding.GetEncoding(base.Culture.TextInfo.ANSICodePage);
		}

		// Token: 0x060009BD RID: 2493 RVA: 0x00062CC0 File Offset: 0x00061CC0
		protected override void Dispose(bool disposing)
		{
			try
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_004E:
					this.ᜀ.Dispose();
					this.ᜀ = null;
					num = 3;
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
						goto IL_007A;
					case 2:
						goto IL_004C;
					case 3:
						if (true)
						{
						}
						goto IL_0072;
					}
					if (this.ᜀ != null)
					{
						num = 2;
						continue;
					}
					IL_0072:
					num = 1;
				}
				IL_004C:
				goto IL_004E;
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
		// Token: 0x060009BE RID: 2494 RVA: 0x00062D6C File Offset: 0x00061D6C
		public override void SaveToFile()
		{
			for (;;)
			{
				IL_0000:
				for (;;)
				{
					IL_0038:
					spr\u2561.ᜀ = this.ᜁ;
					int num = 4;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0000;
						default:
							if (false)
							{
							}
							switch (num)
							{
							case 0:
								AboutDataExport.ShowAbout(false);
								num = 3;
								continue;
							case 1:
								if (Environment.UserInteractive)
								{
									if (true)
									{
									}
									num = 0;
									continue;
								}
								goto IL_009C;
							case 2:
								num = 1;
								continue;
							case 3:
								goto IL_006C;
							case 4:
								if (this.ᜁ)
								{
									num = 2;
									continue;
								}
								goto IL_009C;
							}
							goto IL_0038;
						}
					}
				}
			}
			IL_006C:
			IL_009C:
			base.SaveToFile();
		}

		// Token: 0x060009BF RID: 2495 RVA: 0x00062E1C File Offset: 0x00061E1C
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
		// Token: 0x060009C0 RID: 2496 RVA: 0x00062E6C File Offset: 0x00061E6C
		public void SaveToHttpResponse(string FileName, HttpResponse response, SaveType saveType)
		{
			int num = 10;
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
				spr\u2561.ᜀ = this.ᜁ;
				MemoryStream memoryStream = new MemoryStream();
				try
				{
					base.SaveToStream(memoryStream);
					base.ExportToHttpResponse(FileName, memoryStream, HyperlinksCollectionEditor.b("䜥堧娩䀫䜭匯匱䀳張圷吹ጻ匽㌿㕁⭃㑅ⱇ", num), response, saveType);
				}
				finally
				{
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00A2;
						case 2:
							((IDisposable)memoryStream).Dispose();
							num2 = 0;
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
				break;
			}
			}
		}

		/// <summary>
		/// Save export data to the http response.
		/// </summary>
		/// <param name="FileName">File Name</param>
		/// <param name="response">Http response</param>
		// Token: 0x060009C1 RID: 2497 RVA: 0x00062F30 File Offset: 0x00061F30
		public void SaveToHttpResponse(string FileName, HttpResponse response)
		{
			int num = 13;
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
				spr\u2561.ᜀ = this.ᜁ;
				MemoryStream memoryStream = new MemoryStream();
				try
				{
					base.SaveToStream(memoryStream);
					base.ExportToHttpResponse(FileName, memoryStream, HyperlinksCollectionEditor.b("䠨嬪崬䌮堰倲吴䌶倸吺匼\u103eⱀあ㉄⡆㭈⽊", num), response, SaveType.Attachment);
				}
				finally
				{
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							((IDisposable)memoryStream).Dispose();
							num2 = 1;
							continue;
						case 1:
							goto IL_00A2;
						}
						if (memoryStream == null)
						{
							break;
						}
						num2 = 0;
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
		// Token: 0x060009C2 RID: 2498 RVA: 0x00062FF4 File Offset: 0x00061FF4
		public void SaveToHttpResponse(HttpResponse response)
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
			this.SaveToHttpResponse(this.FileName, response);
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x00063048 File Offset: 0x00062048
		private void ᜀ(RTFStyle A_0, ref string A_1, ref string A_2, ref string A_3, ref string A_4, ref string A_5, ref string A_6)
		{
			int num = 6;
			sprᢑ sprᢑ;
			for (;;)
			{
				RtfTextAlignment alignment = A_0.Alignment;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00DD;
					case 1:
						goto IL_0193;
					case 2:
						if ((A_0.Font.Style & FontStyle.Underline) == FontStyle.Underline)
						{
							num2 = 13;
							continue;
						}
						goto IL_0165;
					case 3:
						switch (alignment)
						{
						case RtfTextAlignment.Right:
							A_1 = HyperlinksCollectionEditor.b("縡唣吥", num);
							num2 = 5;
							continue;
						case RtfTextAlignment.Center:
							A_1 = HyperlinksCollectionEditor.b("縡唣䔥", num);
							num2 = 14;
							continue;
						case RtfTextAlignment.Fill:
							A_1 = HyperlinksCollectionEditor.b("縡唣䰥", num);
							num2 = 15;
							continue;
						default:
							num2 = 22;
							continue;
						}
						break;
					case 4:
						goto IL_01B4;
					case 5:
						goto IL_02A3;
					case 6:
						A_1 = HyperlinksCollectionEditor.b("縡唣䨥", num);
						num2 = 24;
						continue;
					case 7:
						if ((A_0.Font.Style & FontStyle.Strikeout) == FontStyle.Strikeout)
						{
							num2 = 11;
							continue;
						}
						goto IL_0329;
					case 8:
						A_4 += HyperlinksCollectionEditor.b("縡䴣", num);
						num2 = 0;
						continue;
					case 9:
						goto IL_0329;
					case 10:
						A_4 += HyperlinksCollectionEditor.b("縡䘣", num);
						num2 = 12;
						continue;
					case 11:
						A_4 += HyperlinksCollectionEditor.b("縡圣別娧䌩䜫䬭", num);
						num2 = 9;
						continue;
					case 12:
						goto IL_02FB;
					case 13:
						A_4 += HyperlinksCollectionEditor.b("縡儣䨥", num);
						num2 = 16;
						continue;
					case 14:
						goto IL_02A3;
					case 15:
						goto IL_02A3;
					case 16:
						goto IL_0165;
					case 17:
						if ((A_0.Font.Style & FontStyle.Bold) == FontStyle.Bold)
						{
							goto IL_02EB;
						}
						goto IL_02FB;
					case 18:
						A_5 = sprᢑ.ᜀ(A_0.BackgroundColor, RtfColorType.Background);
						num2 = 1;
						continue;
					case 19:
						if (A_0.AllowBackground)
						{
							num2 = 18;
							continue;
						}
						if (true)
						{
						}
						A_5 = string.Empty;
						num2 = 23;
						continue;
					case 20:
						if (A_0.AllowHighlight)
						{
							num2 = 4;
							continue;
						}
						goto IL_0377;
					case 21:
						if ((A_0.Font.Style & FontStyle.Italic) == FontStyle.Italic)
						{
							num2 = 8;
							continue;
						}
						goto IL_00DD;
					case 22:
						num2 = 6;
						continue;
					case 23:
						goto IL_0193;
					case 24:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02EB;
						default:
							if (false)
							{
							}
							goto IL_02A3;
						}
						break;
					}
					break;
					IL_00DD:
					num2 = 2;
					continue;
					IL_0165:
					num2 = 7;
					continue;
					IL_0193:
					num2 = 20;
					continue;
					IL_02A3:
					sprᢑ = this.ᜀ();
					sprᢑ.ᜀ(A_0.Font, false, ref A_2);
					A_3 = sprᢑ.ᜀ(A_0.FontColor, RtfColorType.Text);
					A_4 = string.Empty;
					num2 = 17;
					continue;
					IL_02EB:
					num2 = 10;
					continue;
					IL_02FB:
					num2 = 21;
					continue;
					IL_0329:
					num2 = 19;
				}
			}
			IL_01B4:
			A_6 = sprᢑ.ᜀ(A_0.HighlightColor, RtfColorType.Highlight);
			return;
			IL_0377:
			A_6 = string.Empty;
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x000633D4 File Offset: 0x000623D4
		protected override void BeginDataExport()
		{
			int num = 11;
			switch (0)
			{
			default:
				for (;;)
				{
					base.BeginDataExport();
					this.ᜀ().ᜂ();
					this.ᜀ().ᜀ();
					spr\u2266 spr_u = new spr\u2266(0, HyperlinksCollectionEditor.b("䤦䀨䜪", num), this.ᜁ.TitleStyle.Font.Name);
					this.ᜀ().ᜀ(spr_u);
					spr_u = new spr\u2266(1, HyperlinksCollectionEditor.b("䤦䀨䜪", num), this.ᜁ.DataStyle.Font.Name);
					this.ᜀ().ᜀ(spr_u);
					this.ᜀ().ᜆ();
					spr\u2495 spr_u2 = new spr\u2495(Color.Black);
					this.ᜀ().ᜀ(spr_u2);
					this.ᜀ().ᜅ();
					string empty = string.Empty;
					this.ᜀ().ᜀ(this.ᜁ.DataStyle.Font, true, ref empty);
					int num2 = 9;
					for (;;)
					{
						string empty2;
						string empty3;
						string empty4;
						string empty5;
						string text3;
						IEnumerator enumerator2;
						int num3;
						int num4;
						switch (num2)
						{
						case 0:
							if (base.Header.Count > 0)
							{
								num2 = 2;
								continue;
							}
							goto IL_033C;
						case 1:
							try
							{
								IEnumerator enumerator = base.Header.GetEnumerator();
								try
								{
									num2 = 5;
									for (;;)
									{
										string text;
										string text2;
										switch (num2)
										{
										case 0:
											if (!enumerator.MoveNext())
											{
												num2 = 6;
												continue;
											}
											text = (string)enumerator.Current;
											text2 = empty + empty2 + empty3;
											num2 = 1;
											continue;
										case 1:
											if (text2.Length > 0)
											{
												num2 = 2;
												continue;
											}
											goto IL_0502;
										case 2:
											text2 += ' ';
											num2 = 7;
											continue;
										case 4:
											goto IL_0587;
										case 6:
											num2 = 4;
											continue;
										case 7:
											goto IL_0502;
										}
										IL_04DF:
										num2 = 0;
										continue;
										goto IL_04DF;
										IL_0502:
										this.ᜀ().ᜇ(string.Concat(new object[] { '{', empty4, text2, text, '}' }));
										this.ᜀ().ᜃ();
										num2 = 3;
									}
									IL_0587:;
								}
								finally
								{
									IDisposable disposable;
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										IL_05DB:
										disposable.Dispose();
										num2 = 2;
										break;
									default:
										if (false)
										{
										}
										goto IL_05BA;
									}
									for (;;)
									{
										IL_05A7:
										switch (num2)
										{
										case 0:
											goto IL_05D9;
										case 1:
											if (disposable != null)
											{
												num2 = 0;
												continue;
											}
											goto IL_05ED;
										case 2:
											goto IL_05EB;
										}
										goto IL_05BA;
									}
									IL_05D9:
									goto IL_05DB;
									IL_05EB:
									IL_05ED:
									goto EndFinally_16;
									IL_05BA:
									disposable = enumerator as IDisposable;
									num2 = 1;
									goto IL_05A7;
									EndFinally_16:;
								}
								goto IL_033C;
							}
							finally
							{
								this.ᜀ().ᜇ(HyperlinksCollectionEditor.b("娦", num));
							}
							goto IL_060D;
						case 2:
							this.ᜀ().ᜇ('{' + empty5 + text3);
							num2 = 1;
							continue;
						case 3:
							goto IL_03AA;
						case 4:
							goto IL_03D8;
						case 5:
							goto IL_03D8;
						case 6:
							goto IL_02E0;
						case 7:
							if (text3.Length > 0)
							{
								if (true)
								{
								}
								num2 = 10;
								continue;
							}
							goto IL_03AA;
						case 8:
							try
							{
								num2 = 3;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_0292;
									case 1:
										num2 = 0;
										continue;
									case 2:
									{
										if (!enumerator2.MoveNext())
										{
											num2 = 1;
											continue;
										}
										ColumnExport columnExport = (ColumnExport)enumerator2.Current;
										num3 += columnExport.Width * num4 * 15 + 10;
										this.ᜀ().ᜇ(HyperlinksCollectionEditor.b("符䨨䜪伬崮唰䄲头欶嬸䤺夼䴾㕀⭂敄ᭆ⩈❊⽌㵎㕐⅒❔\u0b56㭘⥚㥜ⵞᕠ\u0b62䕤㭦੨ݪཬᵮᕰŲŴ⭶᭸ॺ\u197cൾ\uf580\ueb82ꖄ\udb86\uea88\ue78a\uef8cﶎ\uf590\ue192\uf794쮖ﮘ\ue99a列\ued9e햠쮢", num));
										this.ᜀ().ᜇ(HyperlinksCollectionEditor.b("符䨨个䄬䌮䤰", num) + num3.ToString());
										num2 = 4;
										continue;
									}
									}
									IL_0260:
									num2 = 2;
									continue;
									goto IL_0260;
								}
								IL_0292:
								return;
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
											disposable2.Dispose();
											num2 = 1;
											continue;
										case 1:
											goto IL_02DD;
										case 2:
											if (disposable2 != null)
											{
												num2 = 0;
												continue;
											}
											goto IL_02DF;
										}
										break;
									}
								}
								IL_02DD:
								IL_02DF:;
							}
							goto IL_02E0;
						case 9:
							if (this.ᜁ.PageOrientation == PageOrientation.Landscape)
							{
								num2 = 6;
								continue;
							}
							this.ᜀ().ᜇ(HyperlinksCollectionEditor.b("符夨䨪崬䨮䌰䐲дض8\u0b3a\u0b3c", num));
							this.ᜀ().ᜇ(HyperlinksCollectionEditor.b("符夨䨪崬䨮䌰嬲дĶĸ࠺Լ", num));
							num2 = 5;
							continue;
						case 10:
							goto IL_060D;
						}
						break;
						IL_02E0:
						this.ᜀ().ᜇ(HyperlinksCollectionEditor.b("符䔨䨪䌬䬮䈰倲吴䜶尸", num));
						this.ᜀ().ᜇ(HyperlinksCollectionEditor.b("符夨䨪崬䨮䌰䐲дĶĸ࠺Լ", num));
						this.ᜀ().ᜇ(HyperlinksCollectionEditor.b("符夨䨪崬䨮䌰嬲дض8\u0b3a\u0b3c", num));
						num2 = 4;
						continue;
						IL_033C:
						this.ᜀ().ᜃ();
						this.ᜀ().ᜇ(HyperlinksCollectionEditor.b("符崨太䈬堮唰漲䄴䔶䠸场愼䬾㍀⑂⑄㝆ⅈ筊ᅌ㭎⍐㽒ごㅖⵘ桚歜", num));
						num3 = 36;
						num4 = 0;
						num4 = spr\u2059.ᜀ(HyperlinksCollectionEditor.b("缦", num), this.ᜁ.TitleStyle.Font);
						enumerator2 = base.ColumnsExport.GetEnumerator();
						num2 = 8;
						continue;
						IL_03AA:
						num2 = 0;
						continue;
						IL_03D8:
						RTFStyle rtfstyle = this.ᜁ.HeaderStyle.Clone() as RTFStyle;
						this.ᜁ(this, rtfstyle);
						empty5 = string.Empty;
						empty2 = string.Empty;
						empty3 = string.Empty;
						text3 = string.Empty;
						empty4 = string.Empty;
						this.ᜀ(rtfstyle, ref empty5, ref empty, ref empty2, ref empty3, ref text3, ref empty4);
						num2 = 7;
						continue;
						IL_060D:
						text3 += ' ';
						num2 = 3;
					}
				}
				return;
			}
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x00063A5C File Offset: 0x00062A5C
		protected override void BeforeExport()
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
			string empty = string.Empty;
			this.ᜀ().ᜀ(this.ᜁ.DataStyle.Font, true, ref empty);
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x00063ABC File Offset: 0x00062ABC
		protected override string GetColumnTitle(int Index)
		{
			int num = 15;
			switch (0)
			{
			default:
			{
				string text;
				string text2;
				string text3;
				string empty4;
				string empty5;
				for (;;)
				{
					int num2;
					ColumAlign columAlign;
					RtfTextAlignment alignment;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_010A:
						num2 = 13;
						break;
					default:
						if (false)
						{
						}
						text = base.GetColumnTitle(Index);
						columAlign = ColumAlign.Center;
						alignment = this.ᜁ.TitleStyle.Alignment;
						num2 = 16;
						break;
					}
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (true)
							{
							}
							goto IL_02A4;
						case 1:
							goto IL_01EB;
						case 2:
							num2 = 12;
							continue;
						case 3:
						{
							int num3;
							if (num3 > -1)
							{
								num2 = 5;
								continue;
							}
							goto IL_01EB;
						}
						case 4:
							goto IL_01EB;
						case 5:
							num2 = 18;
							continue;
						case 6:
							columAlign = ColumAlign.Left;
							num2 = 1;
							continue;
						case 7:
							goto IL_01EB;
						case 8:
						{
							int num3 = this.ᜁ.TitleAligns.IndexOfName(base.ColumnsExport[Index].Name);
							num2 = 3;
							continue;
						}
						case 9:
						{
							char c = this.ᜁ.TitleAligns.GetValue(base.ColumnsExport[Index].Name).ToUpper()[0];
							num2 = 19;
							continue;
						}
						case 10:
							goto IL_0183;
						case 11:
							if (this.ᜁ.TitleAligns.Count > 0)
							{
								num2 = 8;
								continue;
							}
							goto IL_01EB;
						case 12:
							columAlign = ColumAlign.Left;
							num2 = 17;
							continue;
						case 13:
							num2 = 6;
							continue;
						case 14:
							goto IL_02A4;
						case 15:
						{
							char c;
							if (c != 'R')
							{
								goto IL_010A;
							}
							columAlign = ColumAlign.Right;
							num2 = 4;
							continue;
						}
						case 16:
							switch (alignment)
							{
							case RtfTextAlignment.Right:
								columAlign = ColumAlign.Right;
								num2 = 0;
								continue;
							case RtfTextAlignment.Center:
								columAlign = ColumAlign.Center;
								num2 = 14;
								continue;
							default:
								num2 = 2;
								continue;
							}
							break;
						case 17:
							goto IL_02A4;
						case 18:
							if (this.ᜁ.TitleAligns.GetValue(base.ColumnsExport[Index].Name).Length > 0)
							{
								num2 = 9;
								continue;
							}
							goto IL_01EB;
						case 19:
						{
							char c;
							if (c != 'C')
							{
								num2 = 21;
								continue;
							}
							columAlign = ColumAlign.Center;
							num2 = 7;
							continue;
						}
						case 20:
							if (text2.Length > 0)
							{
								num2 = 22;
								continue;
							}
							goto IL_037F;
						case 21:
							num2 = 15;
							continue;
						case 22:
							text2 += ' ';
							num2 = 10;
							continue;
						}
						break;
						IL_01EB:
						RTFStyle rtfstyle = this.ᜁ.TitleStyle.Clone() as RTFStyle;
						this.ᜀ(this, new RTFTitleStyleEventArgs(Index, rtfstyle));
						text3 = string.Empty;
						string empty = string.Empty;
						string empty2 = string.Empty;
						string empty3 = string.Empty;
						empty4 = string.Empty;
						empty5 = string.Empty;
						this.ᜀ(rtfstyle, ref text3, ref empty, ref empty2, ref empty3, ref empty4, ref empty5);
						text3 = this.ᜀ().ᜀ(columAlign);
						text2 = empty + empty2 + empty3;
						num2 = 20;
						continue;
						IL_02A4:
						num2 = 11;
					}
				}
				IL_0183:
				IL_037F:
				text = string.Concat(new object[]
				{
					HyperlinksCollectionEditor.b("眪崬丮䌰圲椴帶圸伺弼匾ᵀ⽂ⱄ瑆祈ᝊ㽌♎扐捒", num),
					empty4,
					text3,
					'{',
					empty5,
					text2,
					text,
					HyperlinksCollectionEditor.b("嘪焬䰮吰弲头", num)
				});
				return text;
			}
			}
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x00063EA8 File Offset: 0x00062EA8
		protected override void WriteTitleRow()
		{
			int num = 0;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			string empty = string.Empty;
			this.ᜀ().ᜀ(this.ᜁ.TitleStyle.Font, true, ref empty);
			this.ᜀ().ᜇ(this.GetCaptionRow() + HyperlinksCollectionEditor.b("䀛氝伟唡", num));
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x00063F34 File Offset: 0x00062F34
		protected override void WriteBlankRow()
		{
			int num = 1;
			StringBuilder stringBuilder;
			for (;;)
			{
				stringBuilder = new StringBuilder();
				int num2 = 0;
				int num3 = 0;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						if (true)
						{
						}
						goto IL_003B;
					case 1:
						goto IL_003B;
					case 2:
						if (num2 >= base.ExportRowExport.Count)
						{
							num3 = 3;
							continue;
						}
						stringBuilder.Append(HyperlinksCollectionEditor.b("䄜簞䐠伢䤤", num));
						num2++;
						num3 = 1;
						continue;
					case 3:
						goto IL_0059;
					}
					break;
					IL_003B:
					num3 = 2;
				}
			}
			for (;;)
			{
				IL_0059:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_009E;
				}
			}
			IL_009E:
			if (false)
			{
			}
			this.ᜀ().ᜇ(stringBuilder.ToString() + HyperlinksCollectionEditor.b("䄜洞丠吢", num));
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x0006400C File Offset: 0x0006300C
		protected override string GetColumnValue(ColExport ExportColExport)
		{
			int num = 8;
			switch (0)
			{
			default:
			{
				string text;
				string text2;
				string text3;
				string empty4;
				string empty5;
				for (;;)
				{
					text = base.GetColumnValue(ExportColExport);
					int columnIndex = ExportColExport.ColumnIndex;
					text = text.Replace(HyperlinksCollectionEditor.b("⤣Ⱕ", num), HyperlinksCollectionEditor.b("У稥堧䬩師อ", num));
					ColumAlign colAlign = base.ColumnsExport[columnIndex].ColAlign;
					RTFStyle rtfstyle = null;
					int num2 = 4;
					for (;;)
					{
						int num3;
						switch (num2)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0255;
							default:
								if (false)
								{
								}
								goto IL_01CC;
							}
							break;
						case 1:
							goto IL_0107;
						case 2:
							num3 = columnIndex % this.ᜁ.ItemStyles.Count;
							num2 = 5;
							continue;
						case 3:
							if (text2.Length > 0)
							{
								goto IL_0255;
							}
							goto IL_02B5;
						case 4:
							if (this.ᜁ.ItemType != RtfItemType.None)
							{
								num2 = 12;
								continue;
							}
							goto IL_00C4;
						case 5:
							goto IL_0107;
						case 6:
							if (this.ᜁ.ItemType == RtfItemType.Col)
							{
								num2 = 2;
								continue;
							}
							num3 = base.RowsCount % this.ᜁ.ItemStyles.Count;
							num2 = 1;
							continue;
						case 7:
							goto IL_0194;
						case 8:
							goto IL_01CC;
						case 9:
							if (this.ᜁ.ItemStyles.Count > 0)
							{
								num2 = 11;
								continue;
							}
							goto IL_00C4;
						case 10:
							text2 += ' ';
							num2 = 7;
							continue;
						case 11:
							num3 = 0;
							if (true)
							{
							}
							num2 = 6;
							continue;
						case 12:
							num2 = 9;
							continue;
						}
						break;
						IL_00C4:
						rtfstyle = this.ᜁ.DataStyle.Clone() as RTFStyle;
						num2 = 0;
						continue;
						IL_0107:
						rtfstyle = this.ᜁ.ItemStyles[num3].Clone() as RTFStyle;
						num2 = 8;
						continue;
						IL_01CC:
						this.ᜀ(this, new RTFDataStyleEventArgs(base.SkipRows + base.RowsCount, columnIndex, rtfstyle));
						text3 = string.Empty;
						string empty = string.Empty;
						string empty2 = string.Empty;
						string empty3 = string.Empty;
						empty4 = string.Empty;
						empty5 = string.Empty;
						this.ᜀ(rtfstyle, ref text3, ref empty, ref empty2, ref empty3, ref empty4, ref empty5);
						text3 = this.ᜀ().ᜀ(colAlign);
						text2 = empty + empty2 + empty3;
						num2 = 3;
						continue;
						IL_0255:
						num2 = 10;
					}
				}
				IL_0194:
				IL_02B5:
				return string.Concat(new string[]
				{
					HyperlinksCollectionEditor.b("砣嘥䤧堩䠫爭夯就䀳吵吷昹倻圽猿牁ᡃ㑅ⅇ祉籋", num),
					empty4,
					empty5,
					text3,
					HyperlinksCollectionEditor.b("弣", num),
					text2,
					text,
					HyperlinksCollectionEditor.b("夣稥䬧伩䀫䈭", num)
				});
			}
			}
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x00064334 File Offset: 0x00063334
		protected override void WriteRow()
		{
			int num = 14;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.ᜀ().ᜇ(this.GetDataRow(true) + HyperlinksCollectionEditor.b("瘩師䄭䜯", num));
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x000643A0 File Offset: 0x000633A0
		protected override void EndDataExport()
		{
			int num = 1;
			switch (0)
			{
			default:
				for (;;)
				{
					this.ᜀ().ᜇ(HyperlinksCollectionEditor.b("䄜漞䀠儢䄤", num));
					RTFStyle rtfstyle = this.ᜁ.FooterStyle.Clone() as RTFStyle;
					this.ᜀ(this, rtfstyle);
					string empty = string.Empty;
					string empty2 = string.Empty;
					string empty3 = string.Empty;
					string empty4 = string.Empty;
					string text = string.Empty;
					string empty5 = string.Empty;
					this.ᜀ(rtfstyle, ref empty, ref empty2, ref empty3, ref empty4, ref text, ref empty5);
					int num2 = 5;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (true)
							{
							}
							if (base.Footer.Count > 0)
							{
								num2 = 4;
								continue;
							}
							goto IL_0321;
						case 1:
							goto IL_02EB;
						case 2:
							try
							{
								IEnumerator enumerator = base.Footer.GetEnumerator();
								try
								{
									num2 = 3;
									for (;;)
									{
										string text2;
										string text3;
										switch (num2)
										{
										case 0:
											if (text2.Length > 0)
											{
												num2 = 2;
												continue;
											}
											goto IL_0119;
										case 2:
											text2 += ' ';
											num2 = 6;
											continue;
										case 4:
											if (!enumerator.MoveNext())
											{
												num2 = 5;
												continue;
											}
											text3 = (string)enumerator.Current;
											text2 = empty2 + empty3 + empty4;
											num2 = 0;
											continue;
										case 5:
											num2 = 7;
											continue;
										case 6:
											goto IL_0119;
										case 7:
											goto IL_0207;
										}
										goto IL_0114;
										IL_0119:
										this.ᜀ().ᜇ(string.Concat(new object[] { '{', empty5, text2, text3, '}' }));
										this.ᜀ().ᜃ();
										num2 = 1;
										continue;
										IL_01B4:
										num2 = 4;
										continue;
										IL_0114:
										goto IL_01B4;
									}
									IL_0207:;
								}
								finally
								{
									IDisposable disposable;
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										IL_025B:
										disposable.Dispose();
										num2 = 0;
										break;
									default:
										if (false)
										{
										}
										goto IL_023A;
									}
									for (;;)
									{
										IL_0227:
										switch (num2)
										{
										case 0:
											goto IL_026B;
										case 1:
											if (disposable != null)
											{
												num2 = 2;
												continue;
											}
											goto IL_026D;
										case 2:
											goto IL_0259;
										}
										goto IL_023A;
									}
									IL_0259:
									goto IL_025B;
									IL_026B:
									IL_026D:
									goto EndFinally_10;
									IL_023A:
									disposable = enumerator as IDisposable;
									num2 = 1;
									goto IL_0227;
									EndFinally_10:;
								}
								goto IL_0321;
							}
							finally
							{
								this.ᜀ().ᜇ(HyperlinksCollectionEditor.b("怜", num));
							}
							goto IL_028D;
						case 3:
							text += ' ';
							num2 = 1;
							continue;
						case 4:
							goto IL_028D;
						case 5:
							if (text.Length > 0)
							{
								num2 = 3;
								continue;
							}
							goto IL_02EB;
						}
						break;
						IL_028D:
						this.ᜀ().ᜃ();
						this.ᜀ().ᜇ('{' + empty + text);
						num2 = 2;
						continue;
						IL_02EB:
						num2 = 0;
					}
				}
				IL_0321:
				this.ᜀ().ᜄ();
				base.EndDataExport();
				return;
			}
		}

		// Token: 0x060009CC RID: 2508 RVA: 0x00064714 File Offset: 0x00063714
		internal new sprᢑ ᜀ()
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
			return base.ᜀ() as sprᢑ;
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x0006475C File Offset: 0x0006375C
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
			return typeof(sprᢑ);
		}

		/// <summary>
		/// Stops the current process of Save method invocation.
		/// </summary>
		// Token: 0x060009CE RID: 2510 RVA: 0x000647A4 File Offset: 0x000637A4
		public override void Stop()
		{
			int num = 13;
			if (true)
			{
			}
			this.ᜀ().ᜇ(HyperlinksCollectionEditor.b("用嬪䰬崮唰", num));
			this.ᜀ().ᜃ();
			IEnumerator enumerator = base.Footer.GetEnumerator();
			try
			{
				int num2 = 1;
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
						this.ᜀ().ᜃ();
						this.ᜀ().ᜇ(text);
						num2 = 4;
						continue;
					}
					case 3:
						goto IL_00B8;
					}
					IL_0096:
					num2 = 2;
					continue;
					goto IL_0096;
				}
				IL_00B8:;
			}
			finally
			{
				int num2;
				IDisposable disposable;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0106:
					disposable.Dispose();
					num2 = 2;
					break;
				default:
					if (false)
					{
					}
					goto IL_00EA;
				}
				for (;;)
				{
					IL_00D8:
					switch (num2)
					{
					case 0:
						if (disposable != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_0116;
					case 1:
						goto IL_0104;
					case 2:
						goto IL_0114;
					}
					goto IL_00EA;
				}
				IL_0104:
				goto IL_0106;
				IL_0114:
				IL_0116:
				goto EndFinally_5;
				IL_00EA:
				disposable = enumerator as IDisposable;
				num2 = 0;
				goto IL_00D8;
				EndFinally_5:;
			}
			base.Stop();
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x000648E8 File Offset: 0x000638E8
		internal override string NormalString(string S)
		{
			int num = 16;
			switch (0)
			{
			default:
			{
				StringBuilder stringBuilder;
				for (;;)
				{
					stringBuilder = new StringBuilder(S.Length);
					int num2 = 0;
					int num3 = 3;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_005B;
						case 1:
						{
							if (num2 >= S.Length)
							{
								num3 = 5;
								continue;
							}
							char c = S[num2];
							num3 = 7;
							continue;
						}
						case 2:
							goto IL_00CF;
						case 3:
							goto IL_00CF;
						case 4:
							goto IL_00F2;
						case 5:
							goto IL_00F0;
						case 6:
							goto IL_005B;
						case 7:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00F2;
							default:
							{
								if (false)
								{
								}
								if (true)
								{
								}
								char c;
								if (c == '\\')
								{
									num3 = 4;
									continue;
								}
								stringBuilder.Append(c);
								num3 = 6;
								continue;
							}
							}
							break;
						}
						break;
						IL_005B:
						num2++;
						num3 = 2;
						continue;
						IL_00CF:
						num3 = 1;
						continue;
						IL_00F2:
						stringBuilder.Append(HyperlinksCollectionEditor.b("瀫爭", num));
						num3 = 0;
					}
				}
				IL_00F0:
				return stringBuilder.ToString();
			}
			}
		}

		/// <summary>
		/// Gets or sets options of the result RTF document.
		/// </summary>
		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060009D0 RID: 2512 RVA: 0x00064A14 File Offset: 0x00063A14
		// (set) Token: 0x060009D1 RID: 2513 RVA: 0x00064A58 File Offset: 0x00063A58
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[Description("Gets or sets options of the result RTF document.")]
		public RTFOptions RTFOptions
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
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜁ = value;
						num = 2;
						continue;
					case 1:
						if (true)
						{
						}
						break;
					case 2:
						goto IL_006F;
					case 3:
						num = 4;
						continue;
					case 4:
						if (value != this.ᜁ)
						{
							num = 0;
							continue;
						}
						goto IL_006F;
					}
					IL_002C:
					if (value != null)
					{
						num = 3;
						continue;
					}
					IL_006F:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_002C;
					default:
						goto IL_0085;
					}
				}
				IL_0085:
				if (false)
				{
				}
			}
		}

		/// <summary>
		/// Gets or sets column width of result file.
		/// </summary>
		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060009D2 RID: 2514 RVA: 0x00064AF0 File Offset: 0x00063AF0
		// (set) Token: 0x060009D3 RID: 2515 RVA: 0x00064B34 File Offset: 0x00063B34
		[Editor("System.Windows.Forms.Design.StringCollectionEditor, System.Design", typeof(UITypeEditor))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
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
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060009D4 RID: 2516 RVA: 0x00064B78 File Offset: 0x00063B78
		// (set) Token: 0x060009D5 RID: 2517 RVA: 0x00064BBC File Offset: 0x00063BBC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Allows you to select string fields that will not be truncated by occurrences of carriage returns.")]
		[Editor("System.Windows.Forms.Design.StringCollectionEditor, System.Design", typeof(UITypeEditor))]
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
		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060009D6 RID: 2518 RVA: 0x00064C00 File Offset: 0x00063C00
		// (set) Token: 0x060009D7 RID: 2519 RVA: 0x00064C44 File Offset: 0x00063C44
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
				if (false)
				{
				}
				if (true)
				{
				}
				base.ColumnsAlign = value;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060009D8 RID: 2520 RVA: 0x00064C88 File Offset: 0x00063C88
		// (set) Token: 0x060009D9 RID: 2521 RVA: 0x00064CCC File Offset: 0x00063CCC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[DefaultValue("")]
		[Browsable(true)]
		[Editor(typeof(RTFFileNameEditor), typeof(UITypeEditor))]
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
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060009DA RID: 2522 RVA: 0x00064D10 File Offset: 0x00063D10
		// (set) Token: 0x060009DB RID: 2523 RVA: 0x00064D54 File Offset: 0x00063D54
		[Description("Determines the encoding type of the result file.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[DefaultValue(RTFEncodingType.ASCII)]
		public new RTFEncodingType DataEncoding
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
				for (;;)
				{
					this.ᜆ = value;
					if (true)
					{
					}
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							switch (value)
							{
							case RTFEncodingType.ASCII:
								goto IL_0065;
							case RTFEncodingType.OEM:
								goto IL_0049;
							case RTFEncodingType.UTF8:
								goto IL_00B4;
							default:
								num = 2;
								continue;
							}
							break;
						case 1:
							goto IL_00B2;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00C0;
							default:
								if (false)
								{
								}
								num = 1;
								continue;
							}
							break;
						}
						break;
					}
				}
				IL_0049:
				this.m_currEncoding = Encoding.GetEncoding(base.Culture.TextInfo.OEMCodePage);
				return;
				IL_0065:
				this.m_currEncoding = Encoding.GetEncoding(base.Culture.TextInfo.ANSICodePage);
				return;
				IL_00B2:
				goto IL_00C0;
				IL_00B4:
				this.m_currEncoding = Encoding.UTF8;
				return;
				IL_00C0:
				this.m_currEncoding = Encoding.GetEncoding(base.Culture.TextInfo.ANSICodePage);
			}
		}

		/// <summary>
		/// Indicate whether export long char/binary column.
		/// </summary>
		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060009DC RID: 2524 RVA: 0x00064E3C File Offset: 0x00063E3C
		// (set) Token: 0x060009DD RID: 2525 RVA: 0x00064E80 File Offset: 0x00063E80
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[DefaultValue(false)]
		[Description("Indicate whether export long char/binary column.")]
		[Browsable(true)]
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

		// Token: 0x060009DE RID: 2526 RVA: 0x00064EC4 File Offset: 0x00063EC4
		internal new void ᜁ(object A_0, RTFStyle A_1)
		{
			int num = 1;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					this.ᜂ(A_0, A_1);
					num = 2;
					continue;
				case 2:
					goto IL_004D;
				}
				goto IL_0024;
				IL_002C:
				num = 0;
				continue;
				IL_0024:
				if (this.ᜂ != null)
				{
					goto IL_002C;
				}
				IL_004D:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_002C;
				default:
					goto IL_0063;
				}
			}
			IL_0063:
			if (false)
			{
			}
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x00064F44 File Offset: 0x00063F44
		internal void ᜀ(object A_0, RTFTitleStyleEventArgs A_1)
		{
			int num = 4;
			int num2 = 3;
			for (;;)
			{
				IL_0013:
				switch (num2)
				{
				case 0:
					goto IL_0038;
				case 1:
					this.ᜃ(A_0, A_1);
					num2 = 2;
					continue;
				case 2:
					goto IL_004F;
				case 4:
					if (this.ᜃ != null)
					{
						num2 = 1;
						continue;
					}
					return;
				}
				while (A_1 != null)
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
						num2 = 4;
						goto IL_0013;
					}
				}
				num2 = 0;
			}
			IL_0038:
			throw new ArgumentNullException(HyperlinksCollectionEditor.b("ⴟ⠡瘣爥渧漩含席弯䀱䀳వȷ根崻圽㌿❁\u0343⍅㱇\u0949ⵋ㹍\u244f㭑㭓㡕\u0b57⹙╛㉝՟乡ባݥ\u1a67偩५", num));
			IL_004F:
			if (true)
			{
			}
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x00065000 File Offset: 0x00064000
		internal void ᜀ(object A_0, RTFDataStyleEventArgs A_1)
		{
			int num = 5;
			if (true)
			{
			}
			int num2 = 0;
			for (;;)
			{
				IL_001B:
				switch (num2)
				{
				case 1:
					this.ᜄ(A_0, A_1);
					num2 = 3;
					continue;
				case 2:
					goto IL_0040;
				case 3:
					return;
				case 4:
					if (this.ᜄ != null)
					{
						num2 = 1;
						continue;
					}
					return;
				}
				while (A_1 != null)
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
						num2 = 4;
						goto IL_001B;
					}
				}
				num2 = 2;
			}
			IL_0040:
			throw new ArgumentNullException(HyperlinksCollectionEditor.b("Ⱐ⤢眤猦漨渪唬弮帰䄲䄴ശ\u0338椺尼嘾㉀♂Ʉ≆㵈ཊⱌ㭎ぐR⅔⹖㕘㹚煜⥞`ᅢ彤ɦ", num));
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x000650BC File Offset: 0x000640BC
		internal void ᜀ(object A_0, RTFStyle A_1)
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					goto IL_004D;
				case 2:
					this.ᜅ(A_0, A_1);
					num = 1;
					continue;
				}
				goto IL_001C;
				IL_002C:
				num = 2;
				continue;
				IL_001C:
				if (true)
				{
				}
				if (this.ᜅ != null)
				{
					goto IL_002C;
				}
				IL_004D:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_002C;
				default:
					goto IL_0063;
				}
			}
			IL_0063:
			if (false)
			{
			}
		}

		/// <summary>
		/// Occur when the style of header changed.
		/// </summary>
		// Token: 0x1400000A RID: 10
		// (add) Token: 0x060009E2 RID: 2530 RVA: 0x0006513C File Offset: 0x0006413C
		// (remove) Token: 0x060009E3 RID: 2531 RVA: 0x000651A0 File Offset: 0x000641A0
		[Description("Occur when the style of header changed.")]
		public event RTFStyleEventHandler GetHeaderStyle
		{
			add
			{
				while (this.ᜂ == null)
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
						this.ᜂ = value;
						return;
					}
				}
				if (true)
				{
				}
				this.ᜂ = (RTFStyleEventHandler)Delegate.Combine(this.ᜂ, value);
			}
			remove
			{
				int num = 1;
				for (;;)
				{
					if (true)
					{
					}
					switch (num)
					{
					case 0:
						goto IL_0057;
					case 2:
						this.ᜂ = (RTFStyleEventHandler)Delegate.Remove(this.ᜂ, value);
						num = 0;
						continue;
					}
					goto IL_0024;
					IL_002C:
					num = 2;
					continue;
					IL_0024:
					if (this.ᜂ != null)
					{
						goto IL_002C;
					}
					IL_0057:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_002C;
					default:
						goto IL_006D;
					}
				}
				IL_006D:
				if (false)
				{
				}
			}
		}

		/// <summary>
		/// Occur when the style of the titles changed.
		/// </summary>
		// Token: 0x1400000B RID: 11
		// (add) Token: 0x060009E4 RID: 2532 RVA: 0x0006522C File Offset: 0x0006422C
		// (remove) Token: 0x060009E5 RID: 2533 RVA: 0x00065290 File Offset: 0x00064290
		[Description("Occur when the style of the titles changed.")]
		public event RTFTitleStyleEventHandler GetCaptionStyle
		{
			add
			{
				while (this.ᜃ == null)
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
						this.ᜃ = value;
						return;
					}
				}
				this.ᜃ = (RTFTitleStyleEventHandler)Delegate.Combine(this.ᜃ, value);
			}
			remove
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜃ = (RTFTitleStyleEventHandler)Delegate.Remove(this.ᜃ, value);
						if (true)
						{
						}
						num = 1;
						continue;
					case 1:
						goto IL_0057;
					}
					goto IL_001C;
					IL_0024:
					num = 0;
					continue;
					IL_001C:
					if (this.ᜃ != null)
					{
						goto IL_0024;
					}
					IL_0057:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0024;
					default:
						goto IL_006D;
					}
				}
				IL_006D:
				if (false)
				{
				}
			}
		}

		/// <summary>
		/// Occur when the data style changed.
		/// </summary>
		// Token: 0x1400000C RID: 12
		// (add) Token: 0x060009E6 RID: 2534 RVA: 0x0006531C File Offset: 0x0006431C
		// (remove) Token: 0x060009E7 RID: 2535 RVA: 0x00065380 File Offset: 0x00064380
		[Description("Occur when the data style changed.")]
		public event RTFDataStyleEventHandler GetDataStyle
		{
			add
			{
				while (this.ᜄ == null)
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
						if (true)
						{
						}
						this.ᜄ = value;
						return;
					}
				}
				this.ᜄ = (RTFDataStyleEventHandler)Delegate.Combine(this.ᜄ, value);
			}
			remove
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
						this.ᜄ = (RTFDataStyleEventHandler)Delegate.Remove(this.ᜄ, value);
						num = 1;
						continue;
					case 1:
						goto IL_0057;
					}
					goto IL_001C;
					IL_0024:
					num = 0;
					continue;
					IL_001C:
					if (this.ᜄ != null)
					{
						goto IL_0024;
					}
					IL_0057:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0024;
					default:
						goto IL_006D;
					}
				}
				IL_006D:
				if (false)
				{
				}
			}
		}

		/// <summary>
		/// Occur when the style of footer changed.
		/// </summary>
		// Token: 0x1400000D RID: 13
		// (add) Token: 0x060009E8 RID: 2536 RVA: 0x0006540C File Offset: 0x0006440C
		// (remove) Token: 0x060009E9 RID: 2537 RVA: 0x00065470 File Offset: 0x00064470
		[Description("Occur when the style of footer changed.")]
		public event RTFStyleEventHandler GetFooterStyle
		{
			add
			{
				while (this.ᜅ == null)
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
						this.ᜅ = value;
						return;
					}
				}
				this.ᜅ = (RTFStyleEventHandler)Delegate.Combine(this.ᜅ, value);
			}
			remove
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						this.ᜅ = (RTFStyleEventHandler)Delegate.Remove(this.ᜅ, value);
						num = 2;
						continue;
					case 2:
						goto IL_0057;
					}
					goto IL_001C;
					IL_0024:
					if (true)
					{
					}
					num = 1;
					continue;
					IL_001C:
					if (this.ᜅ != null)
					{
						goto IL_0024;
					}
					IL_0057:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0024;
					default:
						goto IL_006D;
					}
				}
				IL_006D:
				if (false)
				{
				}
			}
		}

		// Token: 0x0400076E RID: 1902
		private new License ᜀ;

		// Token: 0x0400076F RID: 1903
		private new RTFOptions ᜁ;

		// Token: 0x04000770 RID: 1904
		private new RTFStyleEventHandler ᜂ;

		// Token: 0x04000771 RID: 1905
		private new RTFTitleStyleEventHandler ᜃ;

		// Token: 0x04000772 RID: 1906
		private string \u25D8\u008D\u00AE\u00A6;

		// Token: 0x04000773 RID: 1907
		private new RTFDataStyleEventHandler ᜄ;

		// Token: 0x04000774 RID: 1908
		private RTFStyleEventHandler ᜅ;

		// Token: 0x04000775 RID: 1909
		private string \u2609\u0093\u0094\u00AF;

		// Token: 0x04000776 RID: 1910
		private string[] \u2609\u008B\u00A9\u0082;

		// Token: 0x04000777 RID: 1911
		private RTFEncodingType ᜆ;
	}
}
