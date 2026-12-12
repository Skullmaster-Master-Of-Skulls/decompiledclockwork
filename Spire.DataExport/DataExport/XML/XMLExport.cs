using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Design;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Web;
using Spire.DataExport.CollectionEditors;
using Spire.DataExport.Collections;
using Spire.DataExport.Common;
using Spire.DataExport.Forms;
using Spire.DataExport.License;
using Spire.DataExport.PropEditors;

namespace Spire.DataExport.XML
{
	/// <summary>
	/// The XMLExport is the export component for data exporting into XML file format.
	/// </summary>
	// Token: 0x02000185 RID: 389
	[LicenseProvider(typeof(DataExportLicenseProvider))]
	[ToolboxItem(true)]
	public class XMLExport : TextExport
	{
		// Token: 0x06000AAE RID: 2734 RVA: 0x0007019C File Offset: 0x0006F19C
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
			this.ExportNullField = true;
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x00070200 File Offset: 0x0006F200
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
						goto IL_007A;
					case 1:
						goto IL_004C;
					case 3:
						if (true)
						{
						}
						goto IL_0072;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_004C:
						this.ᜀ.Dispose();
						this.ᜀ = null;
						num = 3;
						continue;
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
					num = 0;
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
		// Token: 0x06000AB0 RID: 2736 RVA: 0x000702AC File Offset: 0x0006F2AC
		public override void SaveToFile()
		{
			for (;;)
			{
				spr\u2561.ᜀ = this.ᜁ;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0048;
						default:
							goto IL_0066;
						}
						break;
					case 1:
						if (this.ᜁ)
						{
							num = 3;
							continue;
						}
						goto IL_009C;
					case 2:
						if (Environment.UserInteractive)
						{
							if (true)
							{
							}
							num = 4;
							continue;
						}
						goto IL_009C;
					case 3:
						num = 2;
						continue;
					case 4:
						AboutDataExport.ShowAbout(false);
						goto IL_0048;
					}
					break;
					IL_0048:
					num = 0;
				}
			}
			IL_0066:
			if (false)
			{
			}
			IL_009C:
			base.SaveToFile();
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x0007035C File Offset: 0x0006F35C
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
		// Token: 0x06000AB2 RID: 2738 RVA: 0x000703AC File Offset: 0x0006F3AC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SaveToHttpResponse(string FileName, HttpResponse response, SaveType saveType)
		{
			int num = 11;
			spr\u2561.ᜀ = this.ᜁ;
			MemoryStream memoryStream = new MemoryStream();
			try
			{
				if (true)
				{
				}
				base.SaveToStream(memoryStream);
				base.ExportToHttpResponse(FileName, memoryStream, HyperlinksCollectionEditor.b("䘦夨嬪䄬䘮到刲䄴帶嘸唺ሼ䜾ⱀ⽂", num), response, saveType);
			}
			finally
			{
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0098;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0064;
						default:
							if (false)
							{
							}
							((IDisposable)memoryStream).Dispose();
							num2 = 0;
							continue;
						}
						break;
					}
					goto IL_0061;
					IL_0064:
					num2 = 2;
					continue;
					IL_0061:
					if (memoryStream != null)
					{
						goto IL_0064;
					}
					break;
				}
				IL_0098:;
			}
		}

		/// <summary>
		/// Save export data to the http response.
		/// </summary>
		/// <param name="FileName">File Name</param>
		/// <param name="response">Http response</param>
		// Token: 0x06000AB3 RID: 2739 RVA: 0x00070470 File Offset: 0x0006F470
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SaveToHttpResponse(string FileName, HttpResponse response)
		{
			int num = 14;
			spr\u2561.ᜀ = this.ᜁ;
			MemoryStream memoryStream = new MemoryStream();
			try
			{
				base.SaveToStream(memoryStream);
				base.ExportToHttpResponse(FileName, memoryStream, HyperlinksCollectionEditor.b("䬩尫席尯嬱圳圵䰷匹医倽漿㩁⥃⩅", num), response, SaveType.Attachment);
			}
			finally
			{
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0098;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0064;
						default:
							if (false)
							{
							}
							((IDisposable)memoryStream).Dispose();
							num2 = 0;
							continue;
						}
						break;
					}
					goto IL_0059;
					IL_0064:
					num2 = 1;
					continue;
					IL_0059:
					if (true)
					{
					}
					if (memoryStream != null)
					{
						goto IL_0064;
					}
					break;
				}
				IL_0098:;
			}
		}

		/// <summary>
		/// Save export data to the http response.
		/// </summary>
		/// <param name="response">Http response</param>
		// Token: 0x06000AB4 RID: 2740 RVA: 0x00070534 File Offset: 0x0006F534
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x06000AB5 RID: 2741 RVA: 0x00070588 File Offset: 0x0006F588
		protected override void BeginDataExport()
		{
			int num = 5;
			string text;
			string text2;
			for (;;)
			{
				base.BeginDataExport();
				text = string.Empty;
				int num2 = 4;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						text = HyperlinksCollectionEditor.b("堠䘢嘤", num);
						num2 = 6;
						continue;
					case 1:
						goto IL_00A3;
					case 2:
						text2 = string.Format(HyperlinksCollectionEditor.b("䐠䴢䘤䠦䴨䈪䌬䠮రᄲ临\u0736䐸\u193aᴼ", num), this.ᜁ.Encoding);
						num2 = 7;
						continue;
					case 3:
						goto IL_0120;
					case 4:
						if (this.ᜁ.StandAlone)
						{
							num2 = 0;
							continue;
						}
						text = HyperlinksCollectionEditor.b("传䰢", num);
						num2 = 1;
						continue;
					case 5:
						if (this.ᜁ.Encoding.Length > 0)
						{
							num2 = 2;
							continue;
						}
						text2 = string.Empty;
						num2 = 3;
						continue;
					case 6:
						IL_010D:
						goto IL_00A3;
					case 7:
						goto IL_009E;
					}
					break;
					IL_00A3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_010D;
					default:
						if (false)
						{
						}
						text2 = string.Empty;
						num2 = 5;
						break;
					}
				}
			}
			IL_009E:
			IL_0120:
			this.ᜀ().ᜇ(string.Format(HyperlinksCollectionEditor.b("ᴠᰢ崤䨦䔨ପ嬬䨮䌰䀲尴堶圸غἼ䐾煀㹂杄杆㉈穊が㱎═㉒㭔㍖㡘㝚㉜ㅞѠ幢䝤ᱦ孨ᙪ佬偮佰", num), this.ᜁ.Version, text2, text));
			this.ᜀ().ᜇ(HyperlinksCollectionEditor.b("ᴠ朢搤猦栨笪氬氮稰瘲愴᜶漸帺似䰾⡀ⱂ⭄穆歈祊捌罎獐浒", num));
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x0007071C File Offset: 0x0006F71C
		protected override void BeforeExport()
		{
			int num = 1;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜀ().ᜁ(HyperlinksCollectionEditor.b("伜倞瘠朢搤猦栨", num), string.Empty);
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x00070780 File Offset: 0x0006F780
		private string ᜀ(string A_0)
		{
			int num = 11;
			switch (0)
			{
			default:
			{
				StringBuilder stringBuilder;
				for (;;)
				{
					stringBuilder = new StringBuilder(A_0);
					char c = ' ';
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00AD;
						case 1:
							goto IL_01BD;
						case 2:
							goto IL_018D;
						case 3:
							if (true)
							{
							}
							goto IL_0075;
						case 4:
						{
							char c2;
							if (c2 > '\u007f')
							{
								num2 = 5;
								continue;
							}
							stringBuilder.Replace(c2.ToString(), string.Format(HyperlinksCollectionEditor.b("砦儨倪ᴬᔮ椰\u0732䠴栶", num), (ushort)c2));
							c2 += '\u0001';
							num2 = 14;
							continue;
						}
						case 5:
							goto IL_01B8;
						case 6:
						{
							char c3;
							if (c3 > '@')
							{
								num2 = 9;
								continue;
							}
							stringBuilder.Replace(c3.ToString(), string.Format(HyperlinksCollectionEditor.b("砦儨倪ᴬᔮ椰\u0732䠴栶", num), (ushort)c3));
							c3 += '\u0001';
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_024E;
							default:
								if (false)
								{
								}
								num2 = 15;
								continue;
							}
							break;
						}
						case 7:
							goto IL_0075;
						case 8:
							goto IL_00AD;
						case 9:
						{
							char c4 = '[';
							num2 = 3;
							continue;
						}
						case 10:
						{
							stringBuilder.Replace(HyperlinksCollectionEditor.b("䜦", num), string.Format(HyperlinksCollectionEditor.b("砦儨倪ᴬᔮ椰\u0732䠴栶", num), 96));
							char c2 = '{';
							num2 = 2;
							continue;
						}
						case 11:
						{
							stringBuilder.Replace(HyperlinksCollectionEditor.b("\u0826", num), string.Format(HyperlinksCollectionEditor.b("砦儨倪ᴬᔮ椰\u0732䠴栶", num), 47));
							char c3 = ';';
							num2 = 1;
							continue;
						}
						case 12:
							if (c > ',')
							{
								num2 = 11;
								continue;
							}
							stringBuilder.Replace(c.ToString(), string.Format(HyperlinksCollectionEditor.b("砦儨倪ᴬᔮ椰\u0732䠴栶", num), (ushort)c));
							c += '\u0001';
							num2 = 8;
							continue;
						case 13:
						{
							char c4;
							if (c4 > '^')
							{
								num2 = 10;
								continue;
							}
							stringBuilder.Replace(c4.ToString(), string.Format(HyperlinksCollectionEditor.b("砦儨倪ᴬᔮ椰\u0732䠴栶", num), (ushort)c4));
							c4 += '\u0001';
							goto IL_024E;
						}
						case 14:
							goto IL_018D;
						case 15:
							goto IL_01BD;
						}
						break;
						IL_0075:
						num2 = 13;
						continue;
						IL_00AD:
						num2 = 12;
						continue;
						IL_018D:
						num2 = 4;
						continue;
						IL_01BD:
						num2 = 6;
						continue;
						IL_024E:
						num2 = 7;
					}
				}
				IL_01B8:
				return stringBuilder.ToString();
			}
			}
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x00070A4C File Offset: 0x0006FA4C
		protected override string GetColumnTitle(int Index)
		{
			int num = 15;
			string text;
			for (;;)
			{
				IL_001D:
				text = this.ᜀ(base.ColumnsExport[Index].Name);
				ColExport colExport = base.ExportRowExport.ColByName(base.ColumnsExport[Index].Name);
				if (true)
				{
				}
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0081:
					num2 = 2;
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
					case 0:
						goto IL_007E;
					case 1:
						goto IL_00AA;
					case 2:
						colExport.XMLElementName = text;
						num2 = 1;
						continue;
					}
					goto IL_001D;
				}
				IL_007E:
				if (colExport != null)
				{
					goto IL_0081;
				}
				break;
			}
			IL_00AA:
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Format(HyperlinksCollectionEditor.b("洪䐬䨮崰圲笴嘶吸帺<ᴾ㩀獂㡄敆", num), text) + ' ');
			stringBuilder.Append(string.Format(HyperlinksCollectionEditor.b("漪䐬尮䄰弲吴丶甸娺弼娾ⵀ繂杄㱆祈㙊潌", num), text) + ' ');
			stringBuilder.Append(string.Format(HyperlinksCollectionEditor.b("洪䐬䨮崰圲愴丶䤸帺<ᴾ㩀獂㡄敆", num), spr\u2059.ᜀ(base.ColumnsExport[Index].ColExportType)) + ' ');
			stringBuilder.AppendFormat(HyperlinksCollectionEditor.b("洪䐬䨮崰圲瘴嬶堸䠺丼Ⱦ捀㡂畄㩆歈", num), HyperlinksCollectionEditor.b("漪䰬嬮倰瀲娴嬶䰸嘺匼", num));
			return stringBuilder.ToString();
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x00070BC0 File Offset: 0x0006FBC0
		protected override void WriteTitleRow()
		{
			int num = 14;
			for (;;)
			{
				this.ᜀ().ᜁ(HyperlinksCollectionEditor.b("朩椫稭焯瘱申戵礷", num), string.Empty);
				this.ᜀ().ᜁ(HyperlinksCollectionEditor.b("氩攫欭簯瘱朳", num), string.Empty);
				int num2 = 0;
				int num3 = 0;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_0069;
					case 1:
						goto IL_0069;
					case 2:
						goto IL_0092;
					case 3:
						if (true)
						{
						}
						if (num2 >= base.ColumnsExport.Count)
						{
							num3 = 2;
							continue;
						}
						for (;;)
						{
							this.ᜀ().ᜂ(HyperlinksCollectionEditor.b("氩攫欭簯瘱", num), this.GetColumnTitle(num2));
							num2++;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							}
							break;
						}
						IL_00D8:
						if (false)
						{
						}
						num3 = 1;
						continue;
						goto IL_00D8;
					}
					break;
					IL_0069:
					num3 = 3;
				}
			}
			IL_0092:
			this.ᜀ().ᜀ(HyperlinksCollectionEditor.b("氩攫欭簯瘱朳", num));
			this.ᜀ().ᜀ(HyperlinksCollectionEditor.b("朩椫稭焯瘱申戵礷", num));
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x00070CF0 File Offset: 0x0006FCF0
		protected override string GetDataRow(bool NeedFormat)
		{
			int num = 9;
			if (true)
			{
			}
			switch (0)
			{
			default:
			{
				StringBuilder stringBuilder = new StringBuilder(base.ExportRowExport.Count);
				IEnumerator enumerator = base.ExportRowExport.GetEnumerator();
				try
				{
					int num2 = 4;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_010C;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00D6;
							default:
								if (false)
								{
								}
								num2 = 0;
								continue;
							}
							break;
						case 3:
						{
							if (!enumerator.MoveNext())
							{
								goto IL_00D6;
							}
							ColExport colExport = (ColExport)enumerator.Current;
							string text = string.Format(HyperlinksCollectionEditor.b("帤ᜦ吨ᘪ༬吮0串\u1734", num), colExport.Name.Replace(' ', '_'), colExport.GetExportedValue(NeedFormat)) + ' ';
							stringBuilder.Append(text);
							num2 = 2;
							continue;
						}
						}
						IL_00C5:
						num2 = 3;
						continue;
						goto IL_00C5;
						IL_00D6:
						num2 = 1;
					}
					IL_010C:;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						int num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_0153;
							case 1:
								if (disposable != null)
								{
									num2 = 2;
									continue;
								}
								goto IL_0155;
							case 2:
								disposable.Dispose();
								num2 = 0;
								continue;
							}
							break;
						}
					}
					IL_0153:
					IL_0155:;
				}
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
				return stringBuilder.ToString();
			}
			}
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x00070E7C File Offset: 0x0006FE7C
		protected override void WriteRow()
		{
			int num = 2;
			switch (0)
			{
			default:
			{
				spr\u25E9 spr_u25E;
				for (;;)
				{
					bool flag = true;
					spr_u25E = this.ᜀ();
					List<ColExport> list = new List<ColExport>();
					StringBuilder stringBuilder = new StringBuilder(base.ExportRowExport.Count);
					IEnumerator enumerator = base.ExportRowExport.GetEnumerator();
					int num2 = 3;
					for (;;)
					{
						List<ColExport>.Enumerator enumerator2;
						switch (num2)
						{
						case 0:
							try
							{
								num2 = 8;
								for (;;)
								{
									switch (num2)
									{
									case 1:
										num2 = 4;
										continue;
									case 2:
									{
										if (!enumerator2.MoveNext())
										{
											num2 = 1;
											continue;
										}
										ColExport colExport = enumerator2.Current;
										string text = colExport.GetExportedValue(flag, false);
										num2 = 7;
										continue;
									}
									case 3:
									{
										ColExport colExport;
										spr_u25E.ᜀ(colExport.XMLElementName, null, true);
										string text;
										spr_u25E.ᜆ(text);
										spr_u25E.ᜀ(colExport.XMLElementName);
										num2 = 0;
										continue;
									}
									case 4:
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											continue;
										default:
											goto IL_01AD;
										}
										break;
									case 5:
									{
										string text = string.Empty;
										num2 = 10;
										continue;
									}
									case 6:
										if (this.ExportNullField)
										{
											num2 = 5;
											continue;
										}
										goto IL_00AF;
									case 7:
									{
										string text;
										if (text == null)
										{
											num2 = 11;
											continue;
										}
										goto IL_00AF;
									}
									case 9:
									{
										string text;
										if (text != null)
										{
											num2 = 3;
											continue;
										}
										break;
									}
									case 10:
										goto IL_00AF;
									case 11:
										num2 = 6;
										continue;
									}
									goto IL_00AD;
									IL_00AF:
									num2 = 9;
									continue;
									IL_00E6:
									num2 = 2;
									continue;
									IL_00AD:
									goto IL_00E6;
								}
								IL_01AD:
								if (false)
								{
								}
								goto IL_01F3;
							}
							finally
							{
								((IDisposable)enumerator2).Dispose();
							}
							goto IL_01C3;
						case 1:
							if (true)
							{
							}
							if (list.Count > 0)
							{
								num2 = 2;
								continue;
							}
							goto IL_0583;
						case 2:
							goto IL_01C3;
						case 3:
							try
							{
								num2 = 3;
								for (;;)
								{
									ColExport colExport2;
									string text2;
									switch (num2)
									{
									case 0:
									{
										bool flag2;
										if (flag2)
										{
											num2 = 26;
											continue;
										}
										text2 = colExport2.GetExportedValue(flag, false);
										num2 = 23;
										continue;
									}
									case 4:
										num2 = 21;
										continue;
									case 5:
										if (text2 != null)
										{
											num2 = 11;
											continue;
										}
										break;
									case 6:
										if (stringBuilder.Length > 0)
										{
											num2 = 16;
											continue;
										}
										goto IL_02FF;
									case 7:
										if (base.ColumnsExport[colExport2.ColumnIndex].ColExportType == ColExportType.Binary)
										{
											num2 = 17;
											continue;
										}
										text2 = null;
										num2 = 8;
										continue;
									case 8:
										if (base.ColumnsExport[colExport2.ColumnIndex].ColExportType == ColExportType.String)
										{
											num2 = 22;
											continue;
										}
										num2 = 0;
										continue;
									case 9:
										goto IL_04BF;
									case 10:
									{
										bool flag2;
										if (!flag2)
										{
											num2 = 19;
											continue;
										}
										break;
									}
									case 11:
										num2 = 6;
										continue;
									case 13:
										if (this.ExportNullField)
										{
											num2 = 18;
											continue;
										}
										num2 = 10;
										continue;
									case 14:
										text2 = string.Empty;
										num2 = 24;
										continue;
									case 15:
									{
										if (!enumerator.MoveNext())
										{
											num2 = 4;
											continue;
										}
										colExport2 = (ColExport)enumerator.Current;
										bool flag2 = colExport2.OriginalDataIsNull;
										num2 = 7;
										continue;
									}
									case 16:
										stringBuilder.Append(' ');
										num2 = 25;
										continue;
									case 17:
										num2 = 13;
										continue;
									case 18:
										list.Add(colExport2);
										num2 = 1;
										continue;
									case 19:
										list.Add(colExport2);
										num2 = 12;
										continue;
									case 20:
										if (this.ExportNullField)
										{
											num2 = 14;
											continue;
										}
										goto IL_04BF;
									case 21:
										goto IL_04EC;
									case 22:
										text2 = colExport2.GetExportedValue(flag, this.ExportNullField);
										num2 = 9;
										continue;
									case 23:
										goto IL_04BF;
									case 24:
										goto IL_04BF;
									case 25:
										goto IL_02FF;
									case 26:
										num2 = 20;
										continue;
									}
									goto IL_0286;
									IL_02FF:
									stringBuilder.AppendFormat(HyperlinksCollectionEditor.b("攝ဟ弡\u1923Х匧ᬩ儫భ", num), colExport2.XMLElementName, text2);
									num2 = 2;
									continue;
									IL_0499:
									num2 = 15;
									continue;
									IL_0286:
									goto IL_0499;
									IL_04BF:
									num2 = 5;
								}
								IL_04EC:;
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
											goto IL_0536;
										case 1:
											goto IL_0534;
										case 2:
											disposable.Dispose();
											num2 = 1;
											continue;
										}
										break;
									}
								}
								IL_0534:
								IL_0536:;
							}
							spr_u25E.ᜀ(HyperlinksCollectionEditor.b("䰝漟甡", num), stringBuilder.ToString(), false);
							num2 = 1;
							continue;
						}
						break;
						IL_01C3:
						spr_u25E.ᜀ(true);
						spr_u25E.ᜌ();
						enumerator2 = list.GetEnumerator();
						num2 = 0;
					}
				}
				IL_01F3:
				spr_u25E.ᜀ(HyperlinksCollectionEditor.b("䰝漟甡", num));
				return;
				IL_0583:
				spr_u25E.ᜀ(false);
				spr_u25E.ᜌ();
				return;
			}
			}
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x00071450 File Offset: 0x00070450
		protected override void AfterExport()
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
			this.ᜀ().ᜀ(HyperlinksCollectionEditor.b("縫愭术瘱申戵礷", num));
			this.ᜀ().ᜇ(HyperlinksCollectionEditor.b("\u102bĭ琯猱怳眵样笹缻甽Կᙁ穃", num));
			base.AfterExport();
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x000714CC File Offset: 0x000704CC
		internal new spr\u25E9 ᜀ()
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
			return base.ᜀ() as spr\u25E9;
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x00071514 File Offset: 0x00070514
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
			return typeof(spr\u25E9);
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x0007155C File Offset: 0x0007055C
		internal override string NormalString(string S)
		{
			int num = 7;
			switch (0)
			{
			default:
			{
				StringBuilder stringBuilder;
				for (;;)
				{
					stringBuilder = new StringBuilder(S.Length);
					int num2 = 0;
					int num3 = 0;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_0151;
						case 1:
							num3 = 15;
							continue;
						case 2:
						{
							if (num2 >= S.Length)
							{
								num3 = 10;
								continue;
							}
							if (true)
							{
							}
							char c = S[num2];
							num3 = 4;
							continue;
						}
						case 3:
							goto IL_00F9;
						case 4:
						{
							char c;
							if (!this.CharInSpecialCharacters(c))
							{
								stringBuilder.Append(c);
								num3 = 12;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_024F;
							default:
								if (false)
								{
								}
								num3 = 17;
								continue;
							}
							break;
						}
						case 5:
							num3 = 13;
							continue;
						case 6:
						{
							char c2;
							if (c2 != '&')
							{
								num3 = 5;
								continue;
							}
							stringBuilder.Append(HyperlinksCollectionEditor.b("Ԣ䐤䨦夨ဪ", num));
							num3 = 16;
							continue;
						}
						case 7:
							goto IL_00F9;
						case 8:
							goto IL_00F9;
						case 9:
						{
							char c2;
							if (c2 != '"')
							{
								num3 = 14;
								continue;
							}
							stringBuilder.Append(HyperlinksCollectionEditor.b("Ԣ吤刦䘨弪ᘬ", num));
							num3 = 7;
							continue;
						}
						case 10:
							goto IL_0175;
						case 11:
							goto IL_0151;
						case 12:
							goto IL_00F9;
						case 13:
						{
							char c2;
							switch (c2)
							{
							case '<':
								stringBuilder.Append(HyperlinksCollectionEditor.b("Ԣ䤤匦ረ", num));
								num3 = 8;
								continue;
							case '=':
								goto IL_00F9;
							case '>':
								stringBuilder.Append(HyperlinksCollectionEditor.b("Ԣ䈤匦ረ", num));
								num3 = 3;
								continue;
							default:
								num3 = 1;
								continue;
							}
							break;
						}
						case 14:
							num3 = 6;
							continue;
						case 15:
							goto IL_00F9;
						case 16:
							goto IL_00F9;
						case 17:
						{
							char c;
							char c2 = c;
							num3 = 9;
							continue;
						}
						}
						break;
						IL_00F9:
						num2++;
						num3 = 11;
						continue;
						IL_0151:
						num3 = 2;
					}
				}
				IL_0175:
				IL_024F:
				return stringBuilder.ToString();
			}
			}
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x000717C0 File Offset: 0x000707C0
		protected override bool CharInSpecialCharacters(char Char)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					char[] array = new char[] { '<', '>', '&', '"' };
					char[] array2 = array;
					int num = 0;
					int num2 = 5;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							bool flag;
							return flag;
						}
						case 1:
						{
							bool flag = true;
							num2 = 0;
							continue;
						}
						case 2:
							goto IL_006E;
						case 3:
						{
							char c;
							if (Char == c)
							{
								num2 = 1;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00CD;
							default:
								if (false)
								{
								}
								num++;
								num2 = 6;
								continue;
							}
							break;
						}
						case 4:
						{
							if (num >= array2.Length)
							{
								num2 = 2;
								continue;
							}
							char c = array2[num];
							num2 = 3;
							continue;
						}
						case 5:
							goto IL_0055;
						case 6:
							goto IL_0055;
						}
						break;
						IL_0055:
						num2 = 4;
					}
				}
				IL_006E:
				IL_00CD:
				if (true)
				{
				}
				return false;
			}
		}

		/// <summary>
		/// Allows you to select string fields that will not be truncated by occurrences of carriage returns. 
		/// </summary>
		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000AC1 RID: 2753 RVA: 0x000718B8 File Offset: 0x000708B8
		// (set) Token: 0x06000AC2 RID: 2754 RVA: 0x000718FC File Offset: 0x000708FC
		[Editor("System.Windows.Forms.Design.StringCollectionEditor, System.Design", typeof(UITypeEditor))]
		[Description("Allows you to select string fields that will not be truncated by occurrences of carriage returns.")]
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

		/// <summary>
		/// Gets or sets options of the result xml file.
		/// </summary>
		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000AC3 RID: 2755 RVA: 0x00071940 File Offset: 0x00070940
		// (set) Token: 0x06000AC4 RID: 2756 RVA: 0x00071984 File Offset: 0x00070984
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[Description("Gets or sets options of the result xml file.")]
		public XmlOptions XmlOptions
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
				int num = 0;
				for (;;)
				{
					IL_000A:
					switch (num)
					{
					case 1:
						return;
					case 2:
						if (value != this.ᜁ)
						{
							if (true)
							{
							}
							num = 3;
							continue;
						}
						return;
					case 3:
						this.ᜁ = value;
						num = 1;
						continue;
					case 4:
						num = 2;
						continue;
					}
					while (value != null)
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
							num = 4;
							goto IL_000A;
						}
					}
					break;
				}
			}
		}

		/// <summary>
		/// Gets or sets the column titles in the result file.
		/// </summary>
		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000AC5 RID: 2757 RVA: 0x00071A1C File Offset: 0x00070A1C
		// (set) Token: 0x06000AC6 RID: 2758 RVA: 0x00071A60 File Offset: 0x00070A60
		[Browsable(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Editor("System.Windows.Forms.Design.StringCollectionEditor, System.Design", typeof(UITypeEditor))]
		public new StringListCollection Titles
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
				return base.Titles;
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
				base.Titles = value;
			}
		}

		/// <summary>
		/// Gets or sets data format for data exported.
		/// </summary>
		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000AC7 RID: 2759 RVA: 0x00071AA4 File Offset: 0x00070AA4
		// (set) Token: 0x06000AC8 RID: 2760 RVA: 0x00071AE8 File Offset: 0x00070AE8
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[Browsable(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public new FormatsExport DataFormats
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
				return base.DataFormats;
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
				base.DataFormats = value;
			}
		}

		/// <summary>
		/// Gets or sets a special format for data exported.
		/// </summary>
		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000AC9 RID: 2761 RVA: 0x00071B2C File Offset: 0x00070B2C
		// (set) Token: 0x06000ACA RID: 2762 RVA: 0x00071B70 File Offset: 0x00070B70
		[Editor("System.Windows.Forms.Design.StringCollectionEditor, System.Design", typeof(UITypeEditor))]
		[Browsable(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public new StringListCollection CustomFormats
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
				return base.CustomFormats;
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
				base.CustomFormats = value;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000ACB RID: 2763 RVA: 0x00071BB4 File Offset: 0x00070BB4
		// (set) Token: 0x06000ACC RID: 2764 RVA: 0x00071BF8 File Offset: 0x00070BF8
		[Editor(typeof(XmlFileNameEditor), typeof(UITypeEditor))]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[Browsable(true)]
		public new string FileName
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
		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000ACD RID: 2765 RVA: 0x00071C3C File Offset: 0x00070C3C
		// (set) Token: 0x06000ACE RID: 2766 RVA: 0x00071C80 File Offset: 0x00070C80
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
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				base.DataEncoding = value;
			}
		}

		/// <summary>
		/// Indicate whether format exported value according to the dataformats property.
		/// </summary>
		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000ACF RID: 2767 RVA: 0x00071CC4 File Offset: 0x00070CC4
		// (set) Token: 0x06000AD0 RID: 2768 RVA: 0x00071D08 File Offset: 0x00070D08
		[DefaultValue(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[Description("Indicate whether export null data field.")]
		[Browsable(true)]
		public bool ExportNullField
		{
			[CompilerGenerated]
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
			[CompilerGenerated]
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
		/// Indicate whether export long char/binary column.
		/// </summary>
		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000AD1 RID: 2769 RVA: 0x00071D4C File Offset: 0x00070D4C
		// (set) Token: 0x06000AD2 RID: 2770 RVA: 0x00071D90 File Offset: 0x00070D90
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[Browsable(true)]
		[Description("Indicate whether export long char/binary column.")]
		[DefaultValue(false)]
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
				if (false)
				{
				}
				if (true)
				{
				}
				base.ExportLongColumn = value;
			}
		}

		// Token: 0x0400082A RID: 2090
		private new License ᜀ;

		// Token: 0x0400082B RID: 2091
		private byte[] \u2593\u00AB\u00A7\u009C;

		// Token: 0x0400082C RID: 2092
		private new XmlOptions ᜁ = new XmlOptions();

		// Token: 0x0400082D RID: 2093
		[CompilerGenerated]
		private new bool ᜂ;
	}
}
