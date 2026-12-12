using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Spire.DataExport.Access;
using Spire.DataExport.CollectionEditors;
using Spire.DataExport.Collections;
using Spire.DataExport.Common;
using Spire.DataExport.Delegates;
using Spire.DataExport.ResourceMgr;
using Spire.DataExport.Utils;
using Spire.DataExport.XLS;

// Token: 0x0200012A RID: 298
internal abstract class spr\u2059
{
	// Token: 0x06000715 RID: 1813
	[DllImport("user32")]
	public static extern int FindWindow(string A_0, string A_1);

	// Token: 0x06000716 RID: 1814 RVA: 0x00044AC4 File Offset: 0x00043AC4
	public static ColExportType ᜀ(Type A_0, bool A_1)
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (A_0 == typeof(TimeSpan))
				{
					num = 25;
					continue;
				}
				num = 43;
				continue;
			case 1:
				return ColExportType.Unknown;
			case 2:
				if (A_0 == typeof(double))
				{
					num = 7;
					continue;
				}
				num = 15;
				continue;
			case 3:
				goto IL_012A;
			case 5:
				if (A_0 != typeof(short))
				{
					num = 35;
					continue;
				}
				return ColExportType.Integer;
			case 6:
				num = 8;
				continue;
			case 7:
				goto IL_00FF;
			case 8:
				if (A_0 != typeof(int))
				{
					num = 38;
					continue;
				}
				return ColExportType.Integer;
			case 9:
				return ColExportType.Boolean;
			case 10:
				goto IL_037C;
			case 11:
				if (A_0 == typeof(char))
				{
					num = 18;
					continue;
				}
				num = 39;
				continue;
			case 12:
				num = 2;
				continue;
			case 13:
				if (A_0 == typeof(byte[]))
				{
					num = 40;
					continue;
				}
				num = 24;
				continue;
			case 14:
				return ColExportType.Guid;
			case 15:
				if (A_0 == typeof(decimal))
				{
					num = 26;
					continue;
				}
				num = 27;
				continue;
			case 16:
				num = 5;
				continue;
			case 17:
				if (!A_1)
				{
					goto IL_02C9;
				}
				return ColExportType.String;
			case 18:
				goto IL_0155;
			case 19:
				return ColExportType.DateTime;
			case 20:
				if (A_0 != typeof(ushort))
				{
					num = 21;
					continue;
				}
				return ColExportType.Integer;
			case 21:
				num = 28;
				continue;
			case 22:
				if (true)
				{
				}
				if (A_0 != typeof(float))
				{
					num = 12;
					continue;
				}
				return ColExportType.Float;
			case 23:
				num = 31;
				continue;
			case 24:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_02C9;
				}
				if (false)
				{
				}
				if (A_0 == typeof(string))
				{
					num = 42;
					continue;
				}
				goto IL_0290;
			case 25:
				return ColExportType.Time;
			case 26:
				return ColExportType.Currency;
			case 27:
				if (A_0 == typeof(DateTime))
				{
					num = 19;
					continue;
				}
				num = 0;
				continue;
			case 28:
				if (A_0 == typeof(uint))
				{
					num = 10;
					continue;
				}
				num = 29;
				continue;
			case 29:
				if (A_0 != typeof(long))
				{
					num = 32;
					continue;
				}
				return ColExportType.Bigint;
			case 30:
				if (A_0 == typeof(ulong))
				{
					num = 3;
					continue;
				}
				num = 34;
				continue;
			case 31:
				if (A_0 != typeof(sbyte))
				{
					num = 16;
					continue;
				}
				return ColExportType.Integer;
			case 32:
				num = 30;
				continue;
			case 33:
				goto IL_0290;
			case 34:
				if (A_0 == typeof(bool))
				{
					num = 9;
					continue;
				}
				num = 22;
				continue;
			case 35:
				num = 36;
				continue;
			case 36:
				if (A_0 != typeof(int))
				{
					num = 6;
					continue;
				}
				return ColExportType.Integer;
			case 37:
				if (A_0 != typeof(string))
				{
					num = 41;
					continue;
				}
				return ColExportType.String;
			case 38:
				num = 20;
				continue;
			case 39:
				if (A_0 != typeof(byte))
				{
					num = 23;
					continue;
				}
				return ColExportType.Integer;
			case 40:
				return ColExportType.Binary;
			case 41:
				num = 11;
				continue;
			case 42:
				num = 17;
				continue;
			case 43:
				if (A_0 == typeof(Guid))
				{
					num = 14;
					continue;
				}
				return ColExportType.Unknown;
			}
			if (A_0 == null)
			{
				num = 1;
				continue;
			}
			num = 13;
			continue;
			IL_0290:
			num = 37;
			continue;
			IL_02C9:
			num = 33;
		}
		return ColExportType.Unknown;
		IL_00FF:
		return ColExportType.Float;
		IL_012A:
		return ColExportType.Bigint;
		IL_0155:
		return ColExportType.String;
		IL_037C:
		return ColExportType.Integer;
	}

	// Token: 0x06000717 RID: 1815 RVA: 0x00044F50 File Offset: 0x00043F50
	public static string ᜀ(Type A_0, bool A_1, int A_2)
	{
		int num = 12;
		int num2 = 14;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0222;
			case 1:
				num2 = 31;
				continue;
			case 2:
				goto IL_0396;
			case 3:
				num2 = 38;
				continue;
			case 4:
				if (A_0 == typeof(decimal))
				{
					num2 = 5;
					continue;
				}
				num2 = 22;
				continue;
			case 5:
				goto IL_0162;
			case 6:
				if (A_1)
				{
					num2 = 29;
					continue;
				}
				num2 = 30;
				continue;
			case 7:
				num2 = 24;
				continue;
			case 8:
				if (A_0 == typeof(bool))
				{
					num2 = 25;
					continue;
				}
				num2 = 15;
				continue;
			case 9:
				num2 = 4;
				continue;
			case 10:
				num2 = 17;
				continue;
			case 11:
				if (A_0 == typeof(byte[]))
				{
					num2 = 39;
					continue;
				}
				num2 = 13;
				continue;
			case 12:
				num2 = 18;
				continue;
			case 13:
				if (A_0 == typeof(string))
				{
					num2 = 16;
					continue;
				}
				goto IL_026E;
			case 15:
				if (A_0 != typeof(float))
				{
					num2 = 12;
					continue;
				}
				goto IL_0227;
			case 16:
				goto IL_02A0;
			case 17:
				if (A_0 != typeof(ushort))
				{
					num2 = 2;
					continue;
				}
				goto IL_02F5;
			case 18:
				if (A_0 != typeof(double))
				{
					num2 = 9;
					continue;
				}
				goto IL_0227;
			case 19:
				if (A_0 != typeof(uint))
				{
					num2 = 32;
					continue;
				}
				goto IL_02F5;
			case 20:
				if (A_0 == typeof(char))
				{
					num2 = 21;
					continue;
				}
				num2 = 37;
				continue;
			case 21:
				goto IL_036B;
			case 22:
				if (A_0 != typeof(DateTime))
				{
					num2 = 36;
					continue;
				}
				goto IL_0236;
			case 23:
				if (A_0 == typeof(TimeSpan))
				{
					num2 = 28;
					continue;
				}
				goto IL_04DC;
			case 24:
				if (A_0 != typeof(short))
				{
					num2 = 1;
					continue;
				}
				goto IL_02F5;
			case 25:
				goto IL_0100;
			case 26:
				if (A_0 != typeof(ulong))
				{
					num2 = 40;
					continue;
				}
				goto IL_02F5;
			case 27:
				if (A_0 != typeof(string))
				{
					num2 = 34;
					continue;
				}
				goto IL_0245;
			case 28:
				goto IL_04A2;
			case 29:
				num2 = 11;
				continue;
			case 30:
				if (A_0 == typeof(byte[]))
				{
					num2 = 0;
					continue;
				}
				num2 = 27;
				continue;
			case 31:
				if (A_0 != typeof(int))
				{
					num2 = 33;
					continue;
				}
				goto IL_02F5;
			case 32:
				num2 = 26;
				continue;
			case 33:
				if (true)
				{
				}
				num2 = 41;
				continue;
			case 34:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0396;
				default:
					if (false)
					{
					}
					num2 = 20;
					continue;
				}
				break;
			case 35:
				goto IL_00D5;
			case 36:
				num2 = 23;
				continue;
			case 37:
				if (A_0 != typeof(byte))
				{
					num2 = 3;
					continue;
				}
				goto IL_02F5;
			case 38:
				if (A_0 != typeof(sbyte))
				{
					num2 = 7;
					continue;
				}
				goto IL_02F5;
			case 39:
				goto IL_03DB;
			case 40:
				num2 = 8;
				continue;
			case 41:
				if (A_0 != typeof(long))
				{
					num2 = 10;
					continue;
				}
				goto IL_02F5;
			}
			if (A_0 == null)
			{
				num2 = 35;
				continue;
			}
			num2 = 6;
			continue;
			IL_0396:
			num2 = 19;
		}
		IL_00D5:
		return HyperlinksCollectionEditor.b("紧搩末怭缯攱稳", num);
		IL_0100:
		goto IL_02F5;
		IL_0162:
		goto IL_0227;
		IL_0222:
		return string.Format(HyperlinksCollectionEditor.b("樧挩戫漭戯欱\u1c33䴵࠷䜹ᔻ", num), A_2);
		IL_0227:
		return HyperlinksCollectionEditor.b("氧攩礫氭簯眱ᐳ昵樷缹缻眽ጿ\u0b41\u0b43ࡅ", num);
		IL_0236:
		return HyperlinksCollectionEditor.b("氧欩砫欭", num);
		IL_0245:
		return string.Format(HyperlinksCollectionEditor.b("欧戩洫簭ᠯ䤱г䬵ᄷ", num), A_2);
		IL_026E:
		return HyperlinksCollectionEditor.b("紧搩末怭缯攱稳", num);
		IL_02A0:
		return HyperlinksCollectionEditor.b("樧昩挫洭", num);
		IL_02F5:
		return HyperlinksCollectionEditor.b("愧搩砫欭眯眱昳", num);
		IL_036B:
		goto IL_0245;
		IL_03DB:
		return HyperlinksCollectionEditor.b("樧昩挫氭", num);
		IL_04A2:
		goto IL_0236;
		IL_04DC:
		return HyperlinksCollectionEditor.b("紧搩末怭缯攱稳", num);
	}

	// Token: 0x06000718 RID: 1816 RVA: 0x00045448 File Offset: 0x00044448
	public static string ᜀ(ColumnExport A_0)
	{
		int num = 9;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0042;
			case 1:
			{
				ColExportType colExportType;
				switch (colExportType)
				{
				case ColExportType.Integer:
				case ColExportType.Bigint:
				case ColExportType.Boolean:
					goto IL_0056;
				case ColExportType.Float:
				case ColExportType.Currency:
					goto IL_0047;
				case ColExportType.DateTime:
				case ColExportType.Time:
					goto IL_00F9;
				case ColExportType.String:
					goto IL_00C3;
				default:
					num2 = 4;
					continue;
				}
				break;
			}
			case 3:
				goto IL_0113;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0047;
				default:
					if (false)
					{
					}
					num2 = 3;
					continue;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 0;
			}
			else
			{
				ColExportType colExportType = A_0.ColExportType;
				num2 = 1;
			}
		}
		IL_0042:
		if (true)
		{
		}
		return HyperlinksCollectionEditor.b("瀤椦戨攪戬砮缰", num);
		IL_0047:
		return HyperlinksCollectionEditor.b("愤栦簨椪愬樮ᄰ挲朴父稸爺渼氾ࡀ\u0c42\u0b44", num);
		IL_0056:
		return HyperlinksCollectionEditor.b("氤椦紨渪樬樮挰", num);
		IL_00C3:
		return string.Format(HyperlinksCollectionEditor.b("昤漦栨礪Ԭ吮İ串\u1c34", num), A_0.Length);
		IL_00F9:
		return HyperlinksCollectionEditor.b("愤昦紨渪", num);
		IL_0113:
		return HyperlinksCollectionEditor.b("瀤椦戨攪戬砮缰", num);
	}

	// Token: 0x06000719 RID: 1817 RVA: 0x00045578 File Offset: 0x00044578
	public static ColExportType ᜁ(string A_0, string A_1, string A_2)
	{
		int num = 3;
		for (;;)
		{
			IL_000A:
			switch (num)
			{
			case 0:
				if (string.Compare(A_0, A_2, true) == 0)
				{
					num = 5;
					continue;
				}
				try
				{
					Convert.ToInt32(A_0);
					return ColExportType.Integer;
				}
				catch
				{
					goto IL_00C6;
				}
				goto IL_0092;
			case 1:
				return ColExportType.String;
			case 2:
				if (string.Compare(A_0, A_1, true) != 0)
				{
					num = 4;
					continue;
				}
				return ColExportType.Boolean;
			case 4:
				goto IL_0092;
			case 5:
				goto IL_00B2;
			}
			while (A_0.Length != 0)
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
					num = 2;
					goto IL_000A;
				}
			}
			num = 1;
			continue;
			IL_0092:
			num = 0;
		}
		return ColExportType.String;
		IL_00B2:
		if (true)
		{
		}
		return ColExportType.Boolean;
		try
		{
			IL_00C6:
			Convert.ToDouble(A_0);
			return ColExportType.Float;
		}
		catch
		{
			goto IL_0074;
		}
		return ColExportType.Boolean;
		try
		{
			IL_0074:
			Convert.ToDateTime(A_0);
			return ColExportType.DateTime;
		}
		catch
		{
		}
		return ColExportType.String;
	}

	// Token: 0x0600071A RID: 1818 RVA: 0x00045684 File Offset: 0x00044684
	public static string ᜀ(string A_0, string A_1, IFormatProvider A_2, ColExportType A_3, NormalFunc A_4)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					goto IL_0049;
				case 2:
					goto IL_028F;
				case 3:
					if (A_0.Length == 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_004E;
				}
				if (A_4 == null)
				{
					num2 = 1;
				}
				else
				{
					num2 = 3;
				}
			}
			IL_0049:
			if (true)
			{
			}
			throw new NullReferenceException(HyperlinksCollectionEditor.b("Å\u242d甯䨱䐳夵䨷丹椻䨽⤿⹁㝃籅片\u0c49⍋㱍㵏㍑⁓ቕ㥗⹙㵛牝ᙟ\u0361ᙣ履♧թṫ\u036dᅯṱ㉳\u0375ᙷ\u1979", num));
			try
			{
				IL_004E:
				string text;
				for (;;)
				{
					num2 = 8;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0234;
						case 1:
							goto IL_0124;
						case 2:
							goto IL_01E0;
						case 3:
							goto IL_0153;
						case 4:
							goto IL_01B1;
						case 5:
							goto IL_00ED;
						case 6:
							text = A_0;
							num2 = 0;
							continue;
						case 7:
							goto IL_0220;
						case 8:
							switch (A_3)
							{
							case ColExportType.Integer:
								text = A_4(int.Parse(A_0, NumberStyles.Any).ToString(A_1, A_2));
								break;
							case ColExportType.Bigint:
								text = A_4(long.Parse(A_0, NumberStyles.Any).ToString(A_1, A_2));
								num2 = 7;
								continue;
							case ColExportType.Float:
								text = A_4(double.Parse(A_0, NumberStyles.Any).ToString(A_1, A_2));
								num2 = 3;
								continue;
							case ColExportType.Currency:
								text = A_4(decimal.Parse(A_0, NumberStyles.Any).ToString(A_1, A_2));
								num2 = 2;
								continue;
							case ColExportType.DateTime:
								text = A_4(DateTime.Parse(A_0, CultureInfo.CurrentCulture, DateTimeStyles.AllowLeadingWhite | DateTimeStyles.AllowTrailingWhite | DateTimeStyles.AllowInnerWhite | DateTimeStyles.NoCurrentDateDefault).ToString(A_1, A_2));
								num2 = 5;
								continue;
							case ColExportType.Time:
								text = A_4(TimeSpan.Parse(A_0).ToString());
								num2 = 4;
								continue;
							case ColExportType.String:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									text = A_4(A_0);
									num2 = 1;
									continue;
								}
								break;
							default:
								num2 = 10;
								continue;
							}
							num2 = 9;
							continue;
						case 9:
							goto IL_0182;
						case 10:
							num2 = 6;
							continue;
						}
						break;
					}
				}
				IL_00ED:
				IL_0124:
				IL_0153:
				IL_0182:
				IL_01B1:
				IL_01E0:
				IL_0220:
				IL_0234:
				return text;
			}
			catch
			{
				return string.Empty;
			}
			IL_0240:
			return string.Empty;
			IL_028F:
			goto IL_0240;
		}
		}
	}

	// Token: 0x0600071B RID: 1819 RVA: 0x00045940 File Offset: 0x00044940
	public static string ᜀ(ExportSource A_0)
	{
		int num = 8;
		for (;;)
		{
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					switch (A_0)
					{
					case ExportSource.SqlCommand:
						goto IL_0080;
					case ExportSource.DataTable:
						goto IL_0071;
					case ExportSource.ListView:
						goto IL_009C;
					default:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_009A;
						default:
							if (false)
							{
							}
							num2 = 2;
							continue;
						}
						break;
					}
					break;
				case 1:
					goto IL_009A;
				case 2:
					num2 = 1;
					continue;
				}
				break;
			}
		}
		IL_0071:
		return HyperlinksCollectionEditor.b("怣䜥尧䬩砫伭刯帱儳", num);
		IL_0080:
		return HyperlinksCollectionEditor.b("朣䤥䔧䜩䴫䀭启", num);
		IL_009A:
		return string.Empty;
		IL_009C:
		return HyperlinksCollectionEditor.b("栣伥嬧帩稫䜭唯䔱", num);
	}

	// Token: 0x0600071C RID: 1820 RVA: 0x00045A00 File Offset: 0x00044A00
	public static IComponent ᜂ(ExportSource A_0, IDbCommand A_1, DataTable A_2, ListView A_3)
	{
		for (;;)
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					switch (A_0)
					{
					case ExportSource.SqlCommand:
						goto IL_006A;
					case ExportSource.DataTable:
						return A_2;
					case ExportSource.ListView:
						return A_3;
					default:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0079;
						default:
							if (false)
							{
							}
							num = 2;
							continue;
						}
						break;
					}
					break;
				case 1:
					goto IL_0079;
				case 2:
					num = 1;
					continue;
				}
				break;
			}
		}
		return A_2;
		IL_006A:
		return (IComponent)A_1;
		IL_0079:
		return null;
	}

	// Token: 0x0600071D RID: 1821 RVA: 0x00045A8C File Offset: 0x00044A8C
	public static void ᜁ(ExportSource A_0, IDbCommand A_1, DataTable A_2, ListView A_3)
	{
		int num = 5;
		int num2 = 9;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0 == ExportSource.SqlCommand)
				{
					num2 = 1;
					continue;
				}
				goto IL_01CE;
			case 1:
				num2 = 19;
				continue;
			case 2:
				goto IL_0215;
			case 3:
				num2 = 8;
				continue;
			case 4:
				if (A_0 == ExportSource.SqlCommand)
				{
					num2 = 6;
					continue;
				}
				return;
			case 5:
				if (A_0 == ExportSource.ListView)
				{
					num2 = 3;
					continue;
				}
				goto IL_009A;
			case 6:
				num2 = 15;
				continue;
			case 7:
				goto IL_0104;
			case 8:
				if (true)
				{
				}
				if (A_3 != null)
				{
					goto IL_009A;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0077;
				default:
					if (false)
					{
					}
					num2 = 11;
					continue;
				}
				break;
			case 10:
				if (A_0 == ExportSource.DataTable)
				{
					num2 = 17;
					continue;
				}
				goto IL_0215;
			case 11:
				goto IL_01AE;
			case 12:
				goto IL_0077;
			case 13:
				goto IL_014B;
			case 14:
				if (A_2 != null)
				{
					num2 = 2;
					continue;
				}
				goto IL_01EC;
			case 15:
				if (A_1.Connection == null)
				{
					num2 = 7;
					continue;
				}
				return;
			case 16:
				if (A_1 != null)
				{
					num2 = 18;
					continue;
				}
				goto IL_01EC;
			case 17:
				num2 = 14;
				continue;
			case 18:
				goto IL_0106;
			case 19:
				if (A_1.CommandText.Length == 0)
				{
					num2 = 13;
					continue;
				}
				goto IL_01CE;
			}
			if (A_0 == ExportSource.SqlCommand)
			{
				num2 = 12;
				continue;
			}
			goto IL_0106;
			IL_0077:
			num2 = 16;
			continue;
			IL_009A:
			num2 = 0;
			continue;
			IL_0106:
			num2 = 10;
			continue;
			IL_01CE:
			num2 = 4;
			continue;
			IL_0215:
			num2 = 5;
		}
		IL_0104:
		throw new Exception(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("怠儢䈤否瘨株䈬䈮尰刲嬴匶稸吺匼儾⑀⁂ㅄ⹆♈╊", num)));
		IL_014B:
		throw new Exception(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("怠儢䈤否瘨株䈬䈮尰刲嬴匶洸帺䔼䬾р⹂㕄㍆え", num)));
		IL_01AE:
		IL_01EC:
		throw new Exception(string.Format(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("怠儢䈤否瘨漪䰬嬮倰怲娴䈶䬸堺堼稾ⱀ㍂ㅄ㹆", num)), spr\u2059.ᜀ(A_0)));
	}

	// Token: 0x0600071E RID: 1822 RVA: 0x00045CD0 File Offset: 0x00044CD0
	public static void ᜀ(ExportSource A_0, IDbCommand A_1, DataTable A_2, ListView A_3)
	{
		int num = 13;
		for (;;)
		{
			spr\u2059.ᜁ(A_0, A_1, A_2, A_3);
			if (true)
			{
			}
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00AF;
				case 1:
					if (A_0 != ExportSource.SqlCommand)
					{
						return;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A4;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				case 2:
					num2 = 3;
					continue;
				case 3:
					if (A_1.Connection.State != ConnectionState.Open)
					{
						goto IL_00A4;
					}
					return;
				}
				break;
				IL_00A4:
				num2 = 0;
			}
		}
		IL_00AF:
		throw new Exception(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("怨䔪嬬丮崰娲儴砶䤸帺似帾㕀⩂⩄⥆ᙈࡊ≌ⅎ㽐㙒㙔⍖じ㑚㍜ᱞൠ\u0c62ᙤɦ൨", num)));
	}

	// Token: 0x0600071F RID: 1823 RVA: 0x00045D90 File Offset: 0x00044D90
	public static void ᜁ(ExportSource A_0, ListView A_1)
	{
		int num = 12;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 3;
				continue;
			case 2:
				goto IL_0065;
			case 3:
				if (true)
				{
				}
				if (A_1 == null)
				{
					num2 = 4;
					continue;
				}
				A_1.BeginUpdate();
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0031;
				default:
					if (false)
					{
					}
					num2 = 2;
					continue;
				}
				break;
			case 4:
				goto IL_00A3;
			}
			goto IL_002D;
			IL_0031:
			num2 = 0;
			continue;
			IL_002D:
			if (A_0 == ExportSource.ListView)
			{
				goto IL_0031;
			}
			break;
		}
		IL_0065:
		return;
		IL_00A3:
		throw new ArgumentNullException(HyperlinksCollectionEditor.b("┧\u2029椫嘭䀯崱䘳䈵洷丹唻刽㌿硁繃Ʌⅇ㥉ⵋⱍ㱏㝑\u1753㥕㙗⹙⹛ㅝ\u0c5fᅡ䡣ၥ१ᡩ噫≭\u196fűs⁵ᅷό\u0b7b", num));
	}

	// Token: 0x06000720 RID: 1824 RVA: 0x00045E44 File Offset: 0x00044E44
	public static void ᜀ(ExportSource A_0, ListView A_1)
	{
		int num = 3;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				break;
			case 1:
				goto IL_00A3;
			case 2:
				goto IL_006D;
			case 3:
				num2 = 4;
				continue;
			case 4:
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				A_1.EndUpdate();
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0039;
				default:
					if (false)
					{
					}
					num2 = 2;
					continue;
				}
				break;
			}
			goto IL_0035;
			IL_0039:
			num2 = 3;
			continue;
			IL_0035:
			if (A_0 == ExportSource.ListView)
			{
				goto IL_0039;
			}
			break;
		}
		IL_006D:
		return;
		IL_00A3:
		throw new ArgumentNullException(HyperlinksCollectionEditor.b("ሞ⬠昢崤圦䘨太夬種䔰娲头䐶\u0338ĺ砼儾\u2040⅂⥄≆\u0a48⑊⍌㭎⍐㱒㥔\u2456畘ⵚ㱜ⵞ孠⽢\u0c64ᑦᵨ㵪Ѭ੮\u0670", num));
	}

	// Token: 0x06000721 RID: 1825 RVA: 0x00045EF8 File Offset: 0x00044EF8
	public static bool ᜁ(ExportSource A_0, DataTable A_1, ListView A_2)
	{
		int num = 14;
		for (;;)
		{
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch (A_0)
					{
					case ExportSource.SqlCommand:
						num2 = 3;
						continue;
					case ExportSource.DataTable:
						num2 = 2;
						continue;
					case ExportSource.ListView:
						num2 = 8;
						continue;
					default:
						num2 = 4;
						continue;
					}
					break;
				case 1:
					return true;
				case 2:
					if (A_1 != null)
					{
						goto IL_0066;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0100;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num2 = 10;
						continue;
					}
					break;
				case 3:
					if (spr\u2059.ᜀ == null)
					{
						num2 = 7;
						continue;
					}
					num2 = 6;
					continue;
				case 4:
					num2 = 1;
					continue;
				case 5:
					goto IL_0194;
				case 6:
					if (spr\u2059.ᜀ.IsClosed)
					{
						num2 = 5;
						continue;
					}
					goto IL_0164;
				case 7:
					goto IL_0100;
				case 8:
					if (A_2 == null)
					{
						num2 = 9;
						continue;
					}
					goto IL_0116;
				case 9:
					goto IL_015F;
				case 10:
					goto IL_00AF;
				}
				break;
			}
		}
		IL_0066:
		return A_1.Rows.Count == 0;
		IL_00AF:
		throw new ArgumentNullException(HyperlinksCollectionEditor.b("✩☫欭䠯䈱嬳䐵䰷漹䠻圽ⰿㅁ繃籅\u0e47⍉㹋㵍\u244f繑≓㝕⩗恙ᡛ㽝ᑟ\u0361っݥ੧٩५", num));
		IL_0100:
		throw new ArgumentNullException(HyperlinksCollectionEditor.b("✩☫欭䠯䈱嬳䐵䰷漹䠻圽ⰿㅁ繃籅\u0e47⍉㹋㵍\u244f繑≓㝕⩗恙ᡛ㽝ᑟ\u0361㙣\u0365१\u0e69५ᱭ", num));
		IL_0116:
		return A_2.Items.Count == 0;
		IL_015F:
		throw new ArgumentNullException(HyperlinksCollectionEditor.b("✩☫欭䠯䈱嬳䐵䰷漹䠻圽ⰿㅁ繃籅\u0e47⍉㹋㵍\u244f繑≓㝕⩗恙ၛ㝝\u135fᙡ㉣ཥ൧ᵩ", num));
		IL_0164:
		return !spr\u2059.ᜀ.Read();
		IL_0194:
		throw new ArgumentException(HyperlinksCollectionEditor.b("✩☫欭䠯䈱嬳䐵䰷漹䠻圽ⰿㅁ繃籅\u0e47⍉㹋㵍\u244f繑≓㝕⩗恙ᡛ㽝ᑟ\u0361㙣\u0365१\u0e69५ᱭ", num));
	}

	// Token: 0x06000722 RID: 1826 RVA: 0x0004609C File Offset: 0x0004509C
	public static void ᜀ(ExportSource A_0, DataTable A_1, ListView A_2)
	{
		int num = 13;
		for (;;)
		{
			int num2 = 8;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_2 != null)
					{
						A_2.Items[0].Selected = true;
						num2 = 6;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00E7;
					default:
						if (false)
						{
						}
						num2 = 12;
						continue;
					}
					break;
				case 1:
					if (A_1.Rows.Count > 0)
					{
						num2 = 5;
						continue;
					}
					return;
				case 2:
					return;
				case 3:
					goto IL_0174;
				case 4:
					goto IL_00F2;
				case 5:
					goto IL_011B;
				case 6:
					goto IL_013D;
				case 7:
					if (spr\u2059.ᜀ.IsClosed)
					{
						num2 = 3;
						continue;
					}
					goto IL_0142;
				case 8:
					switch (A_0)
					{
					case ExportSource.SqlCommand:
						num2 = 10;
						continue;
					case ExportSource.DataTable:
						num2 = 11;
						continue;
					case ExportSource.ListView:
						num2 = 0;
						continue;
					default:
						num2 = 2;
						continue;
					}
					break;
				case 9:
					goto IL_009E;
				case 10:
					if (spr\u2059.ᜀ == null)
					{
						goto IL_00E7;
					}
					num2 = 7;
					continue;
				case 11:
					if (A_1 == null)
					{
						if (true)
						{
						}
						num2 = 9;
						continue;
					}
					num2 = 1;
					continue;
				case 12:
					goto IL_01AB;
				}
				break;
				IL_00E7:
				num2 = 4;
			}
		}
		return;
		IL_009E:
		throw new ArgumentNullException(HyperlinksCollectionEditor.b("␨K栬圮䄰尲䜴䌶永伺吼匾㉀祂罄ņ⁈㥊㹌㭎結╒㑔╖捘\u1f5a㱜⭞`㝢Ѥզը\u0e6a", num));
		IL_00F2:
		throw new ArgumentNullException(HyperlinksCollectionEditor.b("␨K栬圮䄰尲䜴䌶永伺吼匾㉀祂罄ņ⁈㥊㹌㭎結╒㑔╖捘\u1f5a㱜⭞`ㅢd٦൨\u0e6aὬ", num));
		IL_011B:
		spr\u2059.ᜂ = A_1.Rows[0];
		return;
		IL_013D:
		return;
		IL_0142:
		spr\u2059.ᜁ = spr\u2059.ᜀ.Read();
		return;
		IL_0174:
		throw new ArgumentException(HyperlinksCollectionEditor.b("␨K栬圮䄰尲䜴䌶永伺吼匾㉀祂罄ņ⁈㥊㹌㭎結╒㑔╖捘\u1f5a㱜⭞`ㅢd٦൨\u0e6aὬ", num));
		IL_01AB:
		throw new ArgumentNullException(HyperlinksCollectionEditor.b("␨K栬圮䄰尲䜴䌶永伺吼匾㉀祂罄ņ⁈㥊㹌㭎結╒㑔╖捘\u175a㑜ⱞᕠ㕢\u0c64ɦṨ", num));
	}

	// Token: 0x06000723 RID: 1827 RVA: 0x00046284 File Offset: 0x00045284
	public static void ᜀ(ExportSource A_0, IDataReader A_1, DataTable A_2, int A_3, DataRowEventHandler A_4, object A_5, ref int A_6)
	{
		for (;;)
		{
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00A9;
				case 1:
					if (num >= A_3)
					{
						num2 = 3;
						continue;
					}
					num2 = 2;
					continue;
				case 2:
					if (spr\u2059.ᜁ)
					{
						num2 = 7;
						continue;
					}
					goto IL_0038;
				case 3:
					return;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_003C;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						goto IL_00A9;
					}
					break;
				case 5:
					A_4(A_5, A_6);
					num2 = 6;
					continue;
				case 6:
					goto IL_0038;
				case 7:
					spr\u2059.ᜀ(A_0, A_1, A_2, ref A_6);
					num2 = 8;
					continue;
				case 8:
					if (A_4 != null)
					{
						num2 = 5;
						continue;
					}
					goto IL_0038;
				}
				break;
				IL_003C:
				num2 = 4;
				continue;
				IL_0038:
				num++;
				goto IL_003C;
				IL_00A9:
				num2 = 1;
			}
		}
	}

	// Token: 0x06000724 RID: 1828 RVA: 0x00046384 File Offset: 0x00045384
	public static void ᜀ(ExportSource A_0, IDataReader A_1, DataTable A_2, ref int A_3)
	{
		int num = 19;
		for (;;)
		{
			A_3++;
			int num2 = 9;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00A4;
				case 1:
					if (A_1.IsClosed)
					{
						num2 = 8;
						continue;
					}
					goto IL_007C;
				case 2:
					if (A_3 < A_2.Rows.Count)
					{
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					return;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						spr\u2059.ᜂ = A_2.Rows[A_3];
						break;
					}
					num2 = 5;
					continue;
				case 4:
					if (A_2 == null)
					{
						num2 = 7;
						continue;
					}
					num2 = 2;
					continue;
				case 5:
					goto IL_013D;
				case 6:
					if (A_1 == null)
					{
						num2 = 0;
						continue;
					}
					num2 = 1;
					continue;
				case 7:
					goto IL_011B;
				case 8:
					goto IL_0160;
				case 9:
					switch (A_0)
					{
					case ExportSource.SqlCommand:
						num2 = 6;
						continue;
					case ExportSource.DataTable:
						num2 = 4;
						continue;
					default:
						num2 = 10;
						continue;
					}
					break;
				case 10:
					return;
				}
				break;
			}
		}
		return;
		IL_007C:
		spr\u2059.ᜁ = A_1.Read();
		return;
		IL_00A4:
		throw new ArgumentNullException(HyperlinksCollectionEditor.b("∮㬰瘲䴴䜶嘸䤺䤼樾㕀⩂⥄㑆獈煊\u034c⩎⥐❒祔⅖㡘⥚杜᭞`ᝢѤ㕦౨੪६੮Ͱ", num));
		IL_011B:
		throw new ArgumentNullException(HyperlinksCollectionEditor.b("∮㬰瘲䴴䜶嘸䤺䤼樾㕀⩂⥄㑆獈煊\u034c⩎⥐❒祔⅖㡘⥚杜᭞`ᝢѤ㍦ࡨ४Ŭ੮", num));
		IL_013D:
		return;
		IL_0160:
		throw new ArgumentException(HyperlinksCollectionEditor.b("∮㬰瘲䴴䜶嘸䤺䤼樾㕀⩂⥄㑆獈煊\u034c⩎⥐❒祔⅖㡘⥚杜᭞`ᝢѤ㕦౨੪६੮Ͱ", num));
	}

	// Token: 0x06000725 RID: 1829 RVA: 0x0004651C File Offset: 0x0004551C
	public static bool ᜀ(ExportSource A_0, DataTable A_1, ListView A_2, int A_3, int A_4, int A_5)
	{
		int num = 12;
		for (;;)
		{
			int num2 = 3;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					goto IL_00BC;
				case 1:
					num2 = 5;
					continue;
				case 2:
					goto IL_007E;
				case 3:
					switch (A_0)
					{
					case ExportSource.SqlCommand:
						goto IL_00BE;
					case ExportSource.DataTable:
						num2 = 7;
						continue;
					case ExportSource.ListView:
						num2 = 8;
						continue;
					default:
						num2 = 1;
						continue;
					}
					break;
				case 4:
					goto IL_014C;
				case 5:
					return false;
				case 6:
					if (A_4 > 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_0107;
				case 7:
					if (A_1 == null)
					{
						num2 = 4;
						continue;
					}
					goto IL_014E;
				case 8:
					if (A_2 != null)
					{
						num2 = 6;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00BE;
					default:
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					break;
				}
				break;
			}
		}
		IL_007E:
		return A_3 == Math.Max(Math.Min(A_4, A_2.Items.Count - A_5), 0);
		IL_00BC:
		throw new ArgumentNullException(HyperlinksCollectionEditor.b("┧\u2029椫嘭䀯崱䘳䈵洷丹唻刽㌿硁繃\u0345❇ⱉ恋㡍ㅏ⁑湓\u1a55ㅗ⥙⡛\u085dय़ݡ፣", num));
		IL_00BE:
		return !spr\u2059.ᜁ;
		IL_0107:
		return A_3 == Math.Max(A_2.Items.Count - A_5, 0);
		IL_014C:
		throw new ArgumentNullException(HyperlinksCollectionEditor.b("┧\u2029椫嘭䀯崱䘳䈵洷丹唻刽㌿硁繃\u0345❇ⱉ恋㡍ㅏ⁑湓ቕ㥗⹙㵛\u0a5dşaࡣ\u0365", num));
		IL_014E:
		return A_3 >= A_1.Rows.Count;
	}

	// Token: 0x06000726 RID: 1830 RVA: 0x0004668C File Offset: 0x0004568C
	public static string ᜀ(IDataReader A_0, int A_1)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			StringBuilder stringBuilder;
			for (;;)
			{
				byte[] array = new byte[8192];
				long num2 = 0L;
				long num3 = 0L;
				stringBuilder = new StringBuilder(8192);
				stringBuilder.Append(HyperlinksCollectionEditor.b("⼞夠", num));
				int num4 = 6;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						goto IL_013E;
					case 1:
						goto IL_009A;
					case 2:
					{
						int num5;
						if ((long)num5 >= num2)
						{
							num4 = 1;
							continue;
						}
						stringBuilder.Append(spr\u2059.ᜃ[(array[num5] >> 4) & 15]);
						stringBuilder.Append(spr\u2059.ᜃ[(int)(array[num5] & 15)]);
						num5++;
						num4 = 5;
						continue;
					}
					case 3:
						if ((num2 = A_0.GetBytes(A_1, num3, array, 0, array.Length)) > 0L)
						{
							num3 += num2;
							int num5 = 0;
							num4 = 4;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_009A;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num4 = 0;
							continue;
						}
						break;
					case 4:
						goto IL_0082;
					case 5:
						goto IL_0082;
					case 6:
						goto IL_00EF;
					}
					break;
					IL_0082:
					num4 = 2;
					continue;
					IL_00EF:
					num4 = 3;
					continue;
					IL_009A:
					goto IL_00EF;
				}
			}
			IL_013E:
			return stringBuilder.ToString();
		}
		}
	}

	// Token: 0x06000727 RID: 1831 RVA: 0x000467E0 File Offset: 0x000457E0
	public static string ᜀ(byte[] A_0)
	{
		int num = 16;
		StringBuilder stringBuilder;
		for (;;)
		{
			IL_0021:
			stringBuilder = new StringBuilder(A_0.Length * 2 + 2);
			stringBuilder.Append(HyperlinksCollectionEditor.b("\u1c2b嘭", num));
			int num2 = 0;
			int num3;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00CF:
				goto IL_0073;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				num3 = 3;
				break;
			}
			for (;;)
			{
				IL_000B:
				switch (num3)
				{
				case 0:
					goto IL_0096;
				case 1:
					goto IL_00CF;
				case 2:
					if (num2 >= A_0.Length)
					{
						num3 = 0;
						continue;
					}
					stringBuilder.Append(spr\u2059.ᜃ[(A_0[num2] >> 4) & 15]);
					stringBuilder.Append(spr\u2059.ᜃ[(int)(A_0[num2] & 15)]);
					num2++;
					num3 = 1;
					continue;
				case 3:
					goto IL_0071;
				}
				goto IL_0021;
			}
			IL_0071:
			IL_0073:
			num3 = 2;
			goto IL_000B;
		}
		IL_0096:
		return stringBuilder.ToString();
	}

	// Token: 0x06000728 RID: 1832 RVA: 0x000468C4 File Offset: 0x000458C4
	public static string ᜀ(ExportSource A_0, IDataReader A_1, ListView A_2, ColumnsExport A_3, CultureInfo A_4, NormalFunc A_5, int A_6, int A_7, int A_8, bool A_9)
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			int num2 = 16;
			ColumnExport columnExport;
			for (;;)
			{
				string text;
				switch (num2)
				{
				case 0:
					goto IL_04B7;
				case 1:
				{
					object obj;
					text = spr\u2059.ᜀ(obj as byte[]);
					num2 = 48;
					continue;
				}
				case 2:
					if (!(A_3.Holder is AccessExport))
					{
						num2 = 5;
						continue;
					}
					goto IL_02FC;
				case 3:
					text = string.Empty;
					num2 = 25;
					continue;
				case 4:
				{
					ColExportType colExportType;
					switch (colExportType)
					{
					case ColExportType.DateTime:
						text = ((DateTime)spr\u2059.ᜂ[columnExport.Number]).ToString(HyperlinksCollectionEditor.b("匩唫圭䤯ἱ礳笵ᔷ帹堻ḽ\u083f\u0a41繃⭅╇灉㽋㵍", num));
						num2 = 13;
						continue;
					case ColExportType.Time:
						text = spr\u2059.ᜂ[columnExport.Number].ToString();
						num2 = 38;
						continue;
					case ColExportType.String:
					case ColExportType.Boolean:
					case ColExportType.Guid:
						goto IL_0839;
					case ColExportType.Binary:
					{
						object obj = spr\u2059.ᜂ[columnExport.Number];
						goto IL_05B6;
					}
					case ColExportType.Unknown:
						text = DBNull.Value.ToString();
						num2 = 14;
						continue;
					default:
						num2 = 7;
						continue;
					}
					break;
				}
				case 5:
					text = text.Replace(HyperlinksCollectionEditor.b("✩☫", num), HyperlinksCollectionEditor.b("\u0a29", num)).TrimEnd(new char[] { ' ' });
					num2 = 24;
					continue;
				case 6:
					goto IL_0769;
				case 7:
					num2 = 43;
					continue;
				case 8:
					goto IL_02FC;
				case 9:
					num2 = 22;
					continue;
				case 10:
					num2 = 47;
					continue;
				case 11:
				{
					object obj;
					if (obj is byte[])
					{
						num2 = 1;
						continue;
					}
					goto IL_07A9;
				}
				case 12:
					if (A_1 == null)
					{
						num2 = 6;
						continue;
					}
					num2 = 18;
					continue;
				case 13:
					goto IL_04B7;
				case 14:
					goto IL_04B7;
				case 15:
				{
					if (A_2 == null)
					{
						num2 = 49;
						continue;
					}
					int number = columnExport.Number;
					num2 = 27;
					continue;
				}
				case 17:
				{
					ColExportType colExportType2;
					switch (colExportType2)
					{
					case ColExportType.DateTime:
						text = A_1.GetDateTime(columnExport.Number).ToString(HyperlinksCollectionEditor.b("匩唫圭䤯ἱ礳笵ᔷ帹堻ḽ\u083f\u0a41繃⭅╇灉㽋㵍", num));
						num2 = 32;
						continue;
					case ColExportType.Time:
						text = A_1.GetValue(columnExport.Number).ToString();
						num2 = 36;
						continue;
					case ColExportType.String:
					case ColExportType.Boolean:
					case ColExportType.Guid:
						goto IL_0486;
					case ColExportType.Binary:
						text = spr\u2059.ᜀ(A_1, columnExport.Number);
						num2 = 41;
						continue;
					case ColExportType.Unknown:
						text = DBNull.Value.ToString();
						num2 = 40;
						continue;
					default:
						num2 = 10;
						continue;
					}
					break;
				}
				case 18:
					if (A_1.IsClosed)
					{
						num2 = 34;
						continue;
					}
					num2 = 30;
					continue;
				case 19:
					goto IL_04B7;
				case 20:
				{
					if (spr\u2059.ᜂ.IsNull(columnExport.Number))
					{
						num2 = 53;
						continue;
					}
					ColExportType colExportType = columnExport.ColExportType;
					num2 = 4;
					continue;
				}
				case 21:
					if (spr\u2059.ᜂ == null)
					{
						num2 = 23;
						continue;
					}
					num2 = 20;
					continue;
				case 22:
					if (!(A_3.Holder is WorkSheet))
					{
						num2 = 59;
						continue;
					}
					goto IL_02FC;
				case 23:
					goto IL_0541;
				case 24:
					goto IL_02FC;
				case 25:
					goto IL_04B7;
				case 26:
					num2 = 3;
					continue;
				case 27:
				{
					int number;
					if (number == 0)
					{
						num2 = 39;
						continue;
					}
					text = A_2.Items[A_7 + A_8].SubItems[number].Text;
					num2 = 0;
					continue;
				}
				case 28:
					num2 = 54;
					continue;
				case 29:
					if (A_9)
					{
						num2 = 60;
						continue;
					}
					return text;
				case 30:
				{
					if (A_1.IsDBNull(columnExport.Number))
					{
						num2 = 33;
						continue;
					}
					ColExportType colExportType2 = columnExport.ColExportType;
					num2 = 17;
					continue;
				}
				case 31:
					return text;
				case 32:
					goto IL_04B7;
				case 33:
					text = DBNull.Value.ToString();
					num2 = 58;
					continue;
				case 34:
					goto IL_0222;
				case 35:
				{
					object obj;
					if (obj == null)
					{
						num2 = 50;
						continue;
					}
					num2 = 11;
					continue;
				}
				case 36:
					goto IL_04B7;
				case 37:
					if (columnExport.ColExportType == ColExportType.String)
					{
						num2 = 42;
						continue;
					}
					goto IL_02FC;
				case 38:
					goto IL_04B7;
				case 39:
					text = A_2.Items[A_7 + A_8].Text;
					num2 = 44;
					continue;
				case 40:
					goto IL_04B7;
				case 41:
					goto IL_04B7;
				case 42:
					num2 = 51;
					continue;
				case 43:
					goto IL_0839;
				case 44:
					goto IL_04B7;
				case 45:
					if (A_3.Holder != null)
					{
						num2 = 28;
						continue;
					}
					goto IL_02FC;
				case 46:
					text = spr\u2059.ᜀ(text, new char[] { '\r', '\n' });
					num2 = 8;
					continue;
				case 47:
					goto IL_0486;
				case 48:
					goto IL_04B7;
				case 49:
					goto IL_0245;
				case 50:
					text = DBNull.Value.ToString();
					num2 = 57;
					continue;
				case 51:
					if (!columnExport.NotTruncatable)
					{
						num2 = 46;
						continue;
					}
					num2 = 45;
					continue;
				case 52:
					goto IL_0136;
				case 53:
					text = DBNull.Value.ToString();
					num2 = 55;
					continue;
				case 54:
					if (!(A_3.Holder is CellExport))
					{
						num2 = 9;
						continue;
					}
					goto IL_02FC;
				case 55:
					goto IL_04B7;
				case 56:
					switch (A_0)
					{
					case ExportSource.SqlCommand:
						num2 = 12;
						continue;
					case ExportSource.DataTable:
						num2 = 21;
						continue;
					case ExportSource.ListView:
						num2 = 15;
						continue;
					default:
						num2 = 26;
						continue;
					}
					break;
				case 57:
					goto IL_04B7;
				case 58:
					goto IL_04B7;
				case 59:
					num2 = 2;
					continue;
				case 60:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_05B6;
					default:
						if (false)
						{
						}
						text = spr\u2059.ᜀ(text, columnExport.Format, A_4, columnExport.ColExportType, A_3.NormalFunc);
						num2 = 31;
						continue;
					}
					break;
				case 61:
					goto IL_04B7;
				}
				if (A_3 == null)
				{
					num2 = 52;
					continue;
				}
				columnExport = A_3[A_6];
				text = string.Empty;
				num2 = 56;
				continue;
				IL_02FC:
				num2 = 29;
				continue;
				IL_0486:
				text = A_1[columnExport.Number].ToString();
				num2 = 61;
				continue;
				IL_04B7:
				num2 = 37;
				continue;
				IL_05B6:
				num2 = 35;
				continue;
				IL_0839:
				text = spr\u2059.ᜂ[columnExport.Number].ToString();
				if (true)
				{
				}
				num2 = 19;
			}
			IL_0136:
			throw new ArgumentNullException(HyperlinksCollectionEditor.b("✩☫欭䠯䈱嬳䐵䰷漹䠻圽ⰿㅁ繃籅ཇ⽉㡋\u0d4d㽏㹑ၓ㝕ⱗ㭙灛⡝şၡ幣╥ݧ٩ᥫ\u036dṯű", num));
			IL_0222:
			throw new ArgumentException(HyperlinksCollectionEditor.b("✩☫欭䠯䈱嬳䐵䰷漹䠻圽ⰿㅁ繃籅ཇ⽉㡋\u0d4d㽏㹑ၓ㝕ⱗ㭙灛⡝şၡ幣≥१ṩ൫㱭ᕯ፱\u1073፵\u0a77", num));
			IL_0245:
			throw new ArgumentNullException(HyperlinksCollectionEditor.b("✩☫欭䠯䈱嬳䐵䰷漹䠻圽ⰿㅁ繃籅ཇ⽉㡋\u0d4d㽏㹑ၓ㝕ⱗ㭙灛⡝şၡ幣⩥ŧᥩᡫ㡭\u196f\u1771ͳ", num));
			IL_0541:
			throw new NullReferenceException(HyperlinksCollectionEditor.b("✩☫欭䠯䈱嬳䐵䰷漹䠻圽ⰿㅁ繃籅ཇ⽉㡋\u0d4d㽏㹑ၓ㝕ⱗ㭙灛⡝şၡ幣╥ᵧᡩṫ୭ṯٱ♳\u1975\u0f77", num));
			IL_0769:
			throw new ArgumentNullException(HyperlinksCollectionEditor.b("✩☫欭䠯䈱嬳䐵䰷漹䠻圽ⰿㅁ繃籅ཇ⽉㡋\u0d4d㽏㹑ၓ㝕ⱗ㭙灛⡝şၡ幣≥१ṩ൫㱭ᕯ፱\u1073፵\u0a77", num));
			IL_07A9:
			throw new InvalidOperationException(string.Format(HyperlinksCollectionEditor.b("温䴫娭儯ሱ嬳倵ᠷ夹医刽㔿⽁⩃ᵅ㍇穉ㅋፍ灏㭑❓㡕罗⹙籛㱝ᥟᙡţ㵥㕧䑩", num), columnExport.Number));
		}
		}
	}

	// Token: 0x06000729 RID: 1833 RVA: 0x0004713C File Offset: 0x0004613C
	public static string ᜀ(string A_0, char A_1)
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
		StringBuilder stringBuilder = new StringBuilder(A_0);
		stringBuilder.Replace(A_1.ToString(), A_1.ToString() + A_1.ToString());
		stringBuilder.Insert(0, A_1);
		stringBuilder.Append(A_1);
		return stringBuilder.ToString();
	}

	// Token: 0x0600072A RID: 1834 RVA: 0x000471B8 File Offset: 0x000461B8
	public static int ᜀ(Control A_0, string A_1)
	{
		int num = 2;
		Graphics graphics;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (graphics != null)
				{
					goto IL_0072;
				}
				goto IL_00C5;
			case 1:
				goto IL_007A;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0072;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 3:
				return 0;
			case 4:
				if (A_1.Length == 0)
				{
					num = 5;
					continue;
				}
				graphics = Graphics.FromHwnd(A_0.Handle);
				num = 0;
				continue;
			case 5:
				return 0;
			}
			if (A_0 == null)
			{
				num = 3;
				continue;
			}
			num = 4;
			continue;
			IL_0072:
			num = 1;
		}
		return 0;
		IL_007A:
		if (true)
		{
		}
		SizeF sizeF = graphics.MeasureString(A_1, A_0.Font);
		graphics.Dispose();
		return (int)sizeF.Width;
		IL_00C5:
		return A_1.Length * 8;
	}

	// Token: 0x0600072B RID: 1835 RVA: 0x00047294 File Offset: 0x00046294
	public static string ᜀ(string A_0, char[] A_1)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
			{
				int num2;
				if (num2 > -1)
				{
					if (true)
					{
					}
					num = 1;
					continue;
				}
				return A_0;
			}
			case 1:
			{
				int num2;
				A_0 = A_0.Remove(num2, A_0.Length - num2);
				num = 2;
				continue;
			}
			case 2:
				return A_0;
			case 4:
				goto IL_0034;
			}
			if (A_0.Length == 0)
			{
				num = 4;
			}
			else
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0034;
				default:
				{
					if (false)
					{
					}
					int num2 = A_0.IndexOfAny(A_1);
					num = 0;
					break;
				}
				}
			}
		}
		IL_0034:
		return string.Empty;
	}

	// Token: 0x0600072C RID: 1836 RVA: 0x00047348 File Offset: 0x00046348
	public static bool ᜀ(XMLFile A_0, string A_1)
	{
		Array array2;
		for (;;)
		{
			Array array = null;
			array2 = null;
			A_0.ReadSections(ref array);
			int num = 4;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					if (Array.BinarySearch(array, A_1) < 0)
					{
						return false;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005E;
					default:
						if (false)
						{
						}
						num = 2;
						continue;
					}
					break;
				case 1:
					return false;
				case 2:
					A_0.ReadValues(A_1, ref array2);
					goto IL_005E;
				case 3:
					return false;
				case 4:
					if (array == null)
					{
						num = 1;
						continue;
					}
					Array.Sort(array);
					num = 0;
					continue;
				case 5:
					if (array2 == null)
					{
						num = 3;
						continue;
					}
					goto IL_0075;
				}
				break;
				IL_005E:
				num = 5;
			}
		}
		return false;
		IL_0075:
		return array2.Length > 0;
	}

	// Token: 0x0600072D RID: 1837 RVA: 0x0004741C File Offset: 0x0004641C
	public static Font ᜀ()
	{
		int num = 6;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		return new Font(HyperlinksCollectionEditor.b("挡嘣伥䤧䘩", num), 10f, FontStyle.Regular, GraphicsUnit.World, 1);
	}

	// Token: 0x0600072E RID: 1838 RVA: 0x0004747C File Offset: 0x0004647C
	public static string ᜀ(string A_0, int A_1, int A_2)
	{
		switch (0)
		{
		default:
		{
			string text;
			string text2;
			StringBuilder stringBuilder;
			for (;;)
			{
				text = A_0;
				text2 = string.Empty;
				int num = 12;
				for (;;)
				{
					int num2;
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						goto IL_0153;
					case 1:
						goto IL_008E;
					case 2:
						if (num2 >= A_2)
						{
							num = 6;
							continue;
						}
						stringBuilder.Append('0');
						num2++;
						num = 7;
						continue;
					case 3:
					{
						text2 = Path.GetExtension(text);
						string directoryName = Path.GetDirectoryName(text);
						num = 10;
						continue;
					}
					case 4:
						goto IL_00E3;
					case 5:
						goto IL_0153;
					case 6:
						goto IL_0100;
					case 7:
						goto IL_00E3;
					case 8:
					{
						string directoryName;
						text = directoryName + '\\' + Path.GetFileNameWithoutExtension(text);
						num = 5;
						continue;
					}
					case 9:
						goto IL_0172;
					case 10:
					{
						string directoryName;
						if (directoryName.Length > 0)
						{
							num = 8;
							continue;
						}
						text = Path.GetFileNameWithoutExtension(text);
						num = 0;
						continue;
					}
					case 11:
						if (A_2 < 0)
						{
							num = 9;
							continue;
						}
						goto IL_008E;
					case 12:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0172;
						default:
							if (false)
							{
							}
							if (Path.HasExtension(text))
							{
								num = 3;
								continue;
							}
							goto IL_0153;
						}
						break;
					}
					break;
					IL_008E:
					stringBuilder = new StringBuilder(A_2);
					num2 = 0;
					num = 4;
					continue;
					IL_00E3:
					num = 2;
					continue;
					IL_0153:
					num = 11;
					continue;
					IL_0172:
					A_2 = 0;
					num = 1;
				}
			}
			IL_0100:
			return text + A_1.ToString(stringBuilder.ToString()) + text2;
		}
		}
	}

	// Token: 0x0600072F RID: 1839 RVA: 0x00047634 File Offset: 0x00046634
	public static int ᜀ(string A_0, Font A_1)
	{
		SizeF sizeF;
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
			sizeF = SizeF.Empty;
			Graphics graphics = Graphics.FromHwnd((IntPtr)0);
			try
			{
				sizeF = graphics.MeasureString(A_0, A_1);
			}
			finally
			{
				graphics.Dispose();
			}
			break;
		}
		}
		if (true)
		{
		}
		return (int)sizeF.Width;
	}

	// Token: 0x06000730 RID: 1840 RVA: 0x000476B0 File Offset: 0x000466B0
	public static string ᜀ(ColExportType A_0)
	{
		int num = 19;
		for (;;)
		{
			IL_0039:
			if (true)
			{
			}
			int num2 = 1;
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
						goto IL_00D4;
					case 1:
						switch (A_0)
						{
						case ColExportType.Integer:
						case ColExportType.Bigint:
							goto IL_00AB;
						case ColExportType.Float:
							goto IL_0103;
						case ColExportType.Currency:
							goto IL_00F4;
						case ColExportType.DateTime:
							goto IL_009C;
						case ColExportType.Time:
							goto IL_00D6;
						case ColExportType.String:
							goto IL_008D;
						case ColExportType.Boolean:
							goto IL_00BA;
						case ColExportType.Guid:
							goto IL_0112;
						case ColExportType.Binary:
							goto IL_00E5;
						default:
							num2 = 2;
							continue;
						}
						break;
					case 2:
						goto IL_00C9;
					}
					goto IL_0039;
				}
				IL_00C9:
				num2 = 0;
			}
		}
		IL_008D:
		return HyperlinksCollectionEditor.b("簮䔰䄲尴夶常", num);
		IL_009C:
		return HyperlinksCollectionEditor.b("欮倰䜲倴挶倸嘺堼", num);
		IL_00AB:
		return HyperlinksCollectionEditor.b("昮弰䜲倴倶尸䤺", num);
		IL_00BA:
		return HyperlinksCollectionEditor.b("洮帰尲头制堸唺", num);
		IL_00D4:
		goto IL_0112;
		IL_00D6:
		return HyperlinksCollectionEditor.b("笮堰帲倴", num);
		IL_00E5:
		return HyperlinksCollectionEditor.b("洮堰崲吴䔶䀸", num);
		IL_00F4:
		return HyperlinksCollectionEditor.b("氮䐰䄲䜴制圸堺䐼", num);
		IL_0103:
		return HyperlinksCollectionEditor.b("椮崰尲吴䌶", num);
		IL_0112:
		return HyperlinksCollectionEditor.b("種弰堲嬴堶丸唺", num);
	}

	// Token: 0x06000731 RID: 1841 RVA: 0x000477E0 File Offset: 0x000467E0
	public static object ᜀ(string A_0, string A_1, DataTable A_2)
	{
		int num = 11;
		for (;;)
		{
			switch (0)
			{
			default:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_002D;
				}
				break;
			}
		}
		IL_002D:
		if (false)
		{
		}
		IEnumerator enumerator = A_2.Rows.GetEnumerator();
		object obj;
		try
		{
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00F6;
				case 1:
				{
					DataRow dataRow;
					obj = dataRow[A_1];
					if (true)
					{
					}
					num2 = 0;
					continue;
				}
				case 2:
				{
					DataRow dataRow;
					if (string.Compare(dataRow[HyperlinksCollectionEditor.b("搦䘨䜪堬䈮弰紲吴娶尸", num)].ToString(), A_0) == 0)
					{
						num2 = 1;
						continue;
					}
					break;
				}
				case 3:
					goto IL_0104;
				case 4:
				{
					if (!enumerator.MoveNext())
					{
						num2 = 6;
						continue;
					}
					DataRow dataRow = (DataRow)enumerator.Current;
					num2 = 2;
					continue;
				}
				case 6:
					num2 = 3;
					continue;
				}
				IL_007D:
				num2 = 4;
				continue;
				goto IL_007D;
			}
			IL_00F6:
			return obj;
			IL_0104:
			goto IL_0041;
		}
		finally
		{
			for (;;)
			{
				IDisposable disposable = enumerator as IDisposable;
				int num2 = 0;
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
						goto IL_014D;
					case 1:
						disposable.Dispose();
						num2 = 2;
						continue;
					case 2:
						goto IL_014B;
					}
					break;
				}
			}
			IL_014B:
			IL_014D:;
		}
		return obj;
		IL_0041:
		return null;
	}

	// Token: 0x06000732 RID: 1842 RVA: 0x0004794C File Offset: 0x0004694C
	public static void ᜀ(ExportSource A_0, IDbCommand A_1, DataTable A_2, ListView A_3, StringListCollection A_4, ListDictionary A_5, ListDictionary A_6)
	{
		int num = 12;
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u2059.ᜁ(A_0, A_1, A_2, A_3);
				A_5.Clear();
				A_6.Clear();
				int num2 = 2;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						goto IL_0528;
					case 1:
						goto IL_0117;
					case 2:
						switch (A_0)
						{
						case ExportSource.SqlCommand:
							num2 = 10;
							continue;
						case ExportSource.DataTable:
							num2 = 16;
							continue;
						case ExportSource.ListView:
							num2 = 17;
							continue;
						default:
							num2 = 6;
							continue;
						}
						break;
					case 3:
						A_5.Remove(A_4[num3]);
						A_6.Add(A_4[num3], 0);
						num2 = 8;
						continue;
					case 4:
					{
						if (true)
						{
						}
						int num4;
						if (num4 >= A_3.Columns.Count)
						{
							num2 = 5;
							continue;
						}
						A_5.Add(A_3.Columns[num4].Text, 0);
						num4++;
						num2 = 13;
						continue;
					}
					case 5:
						goto IL_067F;
					case 6:
						num2 = 11;
						continue;
					case 7:
						if (num3 >= A_4.Count)
						{
							num2 = 18;
							continue;
						}
						goto IL_03E6;
					case 8:
						goto IL_046E;
					case 9:
						if (A_5.Contains(A_4[num3]))
						{
							num2 = 3;
							continue;
						}
						goto IL_046E;
					case 10:
						if (A_1.Connection.State != ConnectionState.Open)
						{
							num2 = 19;
							continue;
						}
						goto IL_011C;
					case 11:
						goto IL_067F;
					case 12:
						goto IL_011C;
					case 13:
						goto IL_00C2;
					case 14:
						try
						{
							num2 = 2;
							for (;;)
							{
								switch (num2)
								{
								case 0:
								{
									DataColumn dataColumn;
									if (dataColumn.DataType == typeof(byte[]))
									{
										num2 = 1;
										continue;
									}
									A_5.Add(dataColumn.ColumnName, 0);
									num2 = 6;
									continue;
								}
								case 1:
								{
									DataColumn dataColumn;
									A_5.Add(dataColumn.ColumnName, 1);
									num2 = 7;
									continue;
								}
								case 3:
									num2 = 5;
									continue;
								case 4:
								{
									IEnumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num2 = 3;
										continue;
									}
									DataColumn dataColumn = (DataColumn)enumerator.Current;
									num2 = 0;
									continue;
								}
								case 5:
									goto IL_0634;
								}
								IL_05E3:
								num2 = 4;
								continue;
								goto IL_05E3;
							}
							IL_0634:;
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
										goto IL_067C;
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
										goto IL_067E;
									}
									break;
								}
							}
							IL_067C:
							IL_067E:;
						}
						goto IL_067F;
					case 15:
						goto IL_04B6;
					case 16:
					{
						if (A_2 == null)
						{
							num2 = 0;
							continue;
						}
						IEnumerator enumerator = A_2.Columns.GetEnumerator();
						num2 = 14;
						continue;
					}
					case 17:
					{
						if (A_3 == null)
						{
							num2 = 1;
							continue;
						}
						int num4 = 0;
						num2 = 21;
						continue;
					}
					case 18:
						return;
					case 19:
						A_1.Connection.Open();
						num2 = 12;
						continue;
					case 20:
						goto IL_04B6;
					case 21:
						goto IL_00C2;
					}
					break;
					IL_00C2:
					num2 = 4;
					continue;
					IL_03E6:
					num2 = 9;
					continue;
					try
					{
						IL_011C:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							lock (A_1)
							{
								IDataReader dataReader = (spr\u2059.ᜀ = A_1.ExecuteReader(CommandBehavior.SchemaOnly));
								try
								{
									for (;;)
									{
										DataTable schemaTable = spr\u2059.ᜀ.GetSchemaTable();
										int num5 = 0;
										num2 = 2;
										for (;;)
										{
											bool flag;
											bool flag3;
											bool flag4;
											bool flag5;
											switch (num2)
											{
											case 0:
												goto IL_032A;
											case 1:
												flag = false;
												goto IL_0224;
											case 2:
												goto IL_0353;
											case 3:
											{
												bool flag2;
												flag = flag2;
												goto IL_0224;
											}
											case 4:
												if (!flag3)
												{
													num2 = 19;
													continue;
												}
												goto IL_032A;
											case 5:
												if (spr\u2059.ᜀ.GetFieldType(num5) == typeof(string))
												{
													num2 = 9;
													continue;
												}
												num2 = 1;
												continue;
											case 6:
											{
												if (num5 >= spr\u2059.ᜀ.FieldCount)
												{
													num2 = 13;
													continue;
												}
												bool flag2 = false;
												num2 = 8;
												continue;
											}
											case 7:
												goto IL_0246;
											case 8:
												try
												{
													bool flag2 = (bool)spr\u2059.ᜀ(spr\u2059.ᜀ.GetName(num5), HyperlinksCollectionEditor.b("愧天怫䄭帯唱", num), schemaTable);
													goto IL_025B;
												}
												catch
												{
													bool flag2 = false;
													goto IL_025B;
												}
												goto IL_032A;
												IL_025B:
												num2 = 14;
												continue;
											case 9:
												num2 = 3;
												continue;
											case 10:
												num2 = 15;
												continue;
											case 11:
												goto IL_0389;
											case 12:
												goto IL_0246;
											case 13:
												num2 = 11;
												continue;
											case 14:
												if (spr\u2059.ᜀ.GetFieldType(num5) == typeof(byte[]))
												{
													num2 = 10;
													continue;
												}
												num2 = 18;
												continue;
											case 15:
											{
												bool flag2;
												flag4 = flag2;
												goto IL_01F2;
											}
											case 16:
												if (flag5)
												{
													num2 = 0;
													continue;
												}
												A_5.Add(spr\u2059.ᜀ.GetName(num5), 0);
												num2 = 7;
												continue;
											case 17:
												goto IL_0353;
											case 18:
												flag4 = false;
												goto IL_01F2;
											case 19:
												num2 = 16;
												continue;
											}
											break;
											IL_01F2:
											flag3 = flag4;
											num2 = 5;
											continue;
											IL_0224:
											flag5 = flag;
											num2 = 4;
											continue;
											IL_0246:
											num5++;
											num2 = 17;
											continue;
											IL_032A:
											A_5.Add(spr\u2059.ᜀ.GetName(num5), 1);
											num2 = 12;
											continue;
											IL_0353:
											num2 = 6;
										}
									}
									IL_0389:;
								}
								finally
								{
									num2 = 1;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											dataReader.Dispose();
											num2 = 2;
											continue;
										case 2:
											goto IL_03C8;
										}
										if (dataReader == null)
										{
											break;
										}
										num2 = 0;
									}
									IL_03C8:;
								}
							}
							break;
						}
						goto IL_067F;
					}
					finally
					{
						A_1.Connection.Close();
					}
					goto IL_03E6;
					IL_046E:
					num3++;
					num2 = 15;
					continue;
					IL_04B6:
					num2 = 7;
					continue;
					IL_067F:
					num3 = 0;
					num2 = 20;
				}
			}
			IL_0117:
			throw new ArgumentNullException(HyperlinksCollectionEditor.b("┧\u2029椫嘭䀯崱䘳䈵洷丹唻刽㌿硁繃Ņⵇ㹉ཋ⅍㱏❑㥓㡕⭗癙⩛㽝\u125f塡⡣ཥ᭧ṩ㩫ݭᕯձ", num));
			IL_0528:
			throw new ArgumentNullException(HyperlinksCollectionEditor.b("┧\u2029椫嘭䀯崱䘳䈵洷丹唻刽㌿硁繃Ņⵇ㹉ཋ⅍㱏❑㥓㡕⭗癙⩛㽝\u125f塡\u2063ݥᱧ୩㡫\u0f6dቯṱᅳ", num));
		}
	}

	// Token: 0x06000733 RID: 1843 RVA: 0x000480A4 File Offset: 0x000470A4
	public static int ᜁ(Color A_0)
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
		int num = A_0.ToArgb();
		num &= 16777215;
		return (num & 65280) | (num % 256 * 65536) | (num / 65536 % 256);
	}

	// Token: 0x06000734 RID: 1844 RVA: 0x00048114 File Offset: 0x00047114
	public static void ᜀ(ListView A_0, ListItemProc A_1, bool A_2, bool A_3)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				try
				{
					num = 4;
					for (;;)
					{
						int num2;
						int num3;
						switch (num)
						{
						case 0:
							num2 = A_0.Items.Count - 1;
							num = 6;
							continue;
						case 1:
							if (!A_0.Items[num3].Selected)
							{
								num = 12;
								continue;
							}
							goto IL_0211;
						case 2:
							if (A_3)
							{
								num = 16;
								continue;
							}
							goto IL_0179;
						case 3:
							goto IL_0179;
						case 5:
							A_1(A_0.Items[num3]);
							num = 9;
							continue;
						case 6:
							goto IL_01F5;
						case 7:
							goto IL_0211;
						case 8:
							goto IL_014D;
						case 9:
							goto IL_00F3;
						case 10:
							goto IL_026D;
						case 11:
							goto IL_0278;
						case 12:
							num = 20;
							continue;
						case 13:
							num = 2;
							continue;
						case 14:
							goto IL_026D;
						case 15:
							if (num3 >= A_0.Items.Count)
							{
								num = 10;
								continue;
							}
							num = 1;
							continue;
						case 16:
							goto IL_0113;
						case 17:
							A_1(A_0.Items[num2]);
							num = 3;
							continue;
						case 18:
							goto IL_01F5;
						case 19:
							num = 14;
							continue;
						case 20:
							if (A_3)
							{
								num = 7;
								continue;
							}
							goto IL_00F3;
						case 21:
							if (!A_0.Items[num2].Selected)
							{
								num = 13;
								continue;
							}
							goto IL_0113;
						case 22:
							if (A_1 != null)
							{
								num = 5;
								continue;
							}
							goto IL_00F3;
						case 23:
							if (A_1 != null)
							{
								num = 17;
								continue;
							}
							goto IL_0179;
						case 24:
							if (num2 < 0)
							{
								num = 19;
								continue;
							}
							num = 21;
							continue;
						case 25:
							goto IL_014D;
						}
						if (A_2)
						{
							num = 0;
							continue;
						}
						num3 = 0;
						num = 8;
						continue;
						IL_00F3:
						num3++;
						num = 25;
						continue;
						IL_0113:
						num = 23;
						continue;
						IL_014D:
						num = 15;
						continue;
						IL_0179:
						num2--;
						num = 18;
						continue;
						IL_01F5:
						num = 24;
						continue;
						IL_0211:
						num = 22;
						continue;
						IL_026D:
						num = 11;
					}
					IL_0278:
					return;
				}
				finally
				{
					A_0.EndUpdate();
				}
				goto IL_0281;
			case 2:
				return;
			}
			if (A_0 == null)
			{
				num = 2;
				continue;
			}
			IL_0281:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				A_0.BeginUpdate();
				num = 0;
				break;
			}
		}
	}

	// Token: 0x06000735 RID: 1845 RVA: 0x00048404 File Offset: 0x00047404
	public static void ᜀ(ListView A_0, CustomItemProc A_1, bool A_2, bool A_3)
	{
		int num = 1;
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
					return;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					break;
				}
				break;
			case 2:
				try
				{
					num = 25;
					for (;;)
					{
						int num2;
						int num3;
						switch (num)
						{
						case 0:
							goto IL_035A;
						case 1:
							if (A_0.Items[num2].Tag != null)
							{
								num = 26;
								continue;
							}
							goto IL_014A;
						case 2:
							goto IL_014A;
						case 3:
							if (A_0.Items[num2].Tag is CustomItem)
							{
								num = 14;
								continue;
							}
							goto IL_014A;
						case 4:
							if (A_3)
							{
								num = 29;
								continue;
							}
							goto IL_014A;
						case 5:
							goto IL_01F2;
						case 6:
							goto IL_01C6;
						case 7:
							num = 24;
							continue;
						case 8:
							if (!A_0.Items[num2].Selected)
							{
								num = 9;
								continue;
							}
							goto IL_011C;
						case 9:
							num = 4;
							continue;
						case 10:
							goto IL_0278;
						case 11:
							goto IL_01C6;
						case 12:
							if (A_0.Items[num3].Tag is CustomItem)
							{
								num = 28;
								continue;
							}
							goto IL_01F2;
						case 13:
							num3 = A_0.Items.Count - 1;
							num = 10;
							continue;
						case 14:
							A_1((CustomItem)A_0.Items[num2].Tag);
							num = 2;
							continue;
						case 15:
							if (A_0.Items[num3].Tag != null)
							{
								num = 23;
								continue;
							}
							goto IL_01F2;
						case 16:
							if (num3 < 0)
							{
								num = 18;
								continue;
							}
							num = 17;
							continue;
						case 17:
							if (!A_0.Items[num3].Selected)
							{
								num = 7;
								continue;
							}
							goto IL_021E;
						case 18:
							num = 0;
							continue;
						case 19:
							goto IL_021E;
						case 20:
							goto IL_0278;
						case 21:
							if (num2 >= A_0.Items.Count)
							{
								num = 22;
								continue;
							}
							num = 8;
							continue;
						case 22:
							goto IL_035A;
						case 23:
							num = 12;
							continue;
						case 24:
							if (A_3)
							{
								num = 19;
								continue;
							}
							goto IL_01F2;
						case 26:
							num = 3;
							continue;
						case 27:
							goto IL_0365;
						case 28:
							A_1((CustomItem)A_0.Items[num3].Tag);
							num = 5;
							continue;
						case 29:
							goto IL_011C;
						}
						if (A_2)
						{
							num = 13;
							continue;
						}
						num2 = 0;
						num = 6;
						continue;
						IL_011C:
						num = 1;
						continue;
						IL_014A:
						num2++;
						num = 11;
						continue;
						IL_01C6:
						num = 21;
						continue;
						IL_01F2:
						num3--;
						num = 20;
						continue;
						IL_021E:
						num = 15;
						continue;
						IL_0278:
						num = 16;
						continue;
						IL_035A:
						num = 27;
					}
					IL_0365:
					return;
				}
				finally
				{
					A_0.EndUpdate();
				}
				goto IL_036E;
			}
			if (A_0 == null)
			{
				num = 0;
				continue;
			}
			IL_036E:
			A_0.BeginUpdate();
			num = 2;
		}
	}

	// Token: 0x06000736 RID: 1846 RVA: 0x000487B4 File Offset: 0x000477B4
	public static void ᜀ(CustomItem A_0, FontStyle A_1, bool A_2)
	{
		for (;;)
		{
			CellFont cellFont = null;
			ItemType itemType = A_0.ItemType;
			int num = 6;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 1:
					goto IL_010A;
				case 2:
					goto IL_010A;
				case 3:
					return;
				case 4:
					spr\u2059.ᜀ(cellFont, A_1, A_2);
					num = 3;
					continue;
				case 5:
					if (true)
					{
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
						goto IL_010A;
					}
					break;
				case 6:
					switch (itemType)
					{
					case ItemType.ItemFormat:
					case ItemType.FieldFormat:
						cellFont = ((CellFormat)A_0).Font;
						num = 5;
						continue;
					case ItemType.NoteFormat:
						cellFont = ((CellNoteFormat)A_0).Font;
						num = 8;
						continue;
					case ItemType.Hyperlink:
						cellFont = ((CellHyperlink)A_0).Format.Font;
						num = 7;
						continue;
					case ItemType.Note:
						cellFont = ((CellNote)A_0).Format.Font;
						num = 1;
						continue;
					default:
						num = 0;
						continue;
					}
					break;
				case 7:
					goto IL_010A;
				case 8:
					goto IL_010A;
				case 9:
					if (cellFont != null)
					{
						num = 4;
						continue;
					}
					return;
				}
				break;
				IL_010A:
				num = 9;
			}
		}
	}

	// Token: 0x06000737 RID: 1847 RVA: 0x00048900 File Offset: 0x00047900
	public static void ᜀ(CellFont A_0, FontStyle A_1, bool A_2)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				if (A_1 != FontStyle.Strikeout)
				{
					num = 5;
					continue;
				}
				goto IL_0129;
			case 2:
				num = 1;
				continue;
			case 3:
				switch (A_1)
				{
				case FontStyle.Bold:
					goto IL_0121;
				case FontStyle.Italic:
					goto IL_00EB;
				default:
					num = 9;
					continue;
				}
				break;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00F4;
				default:
					if (false)
					{
					}
					if (A_1 != FontStyle.Strikeout)
					{
						num = 6;
						continue;
					}
					goto IL_006B;
				}
				break;
			case 5:
				return;
			case 6:
				return;
			case 7:
				if (true)
				{
				}
				num = 3;
				continue;
			case 8:
				switch (A_1)
				{
				case FontStyle.Bold:
					goto IL_00A8;
				case FontStyle.Italic:
					goto IL_00E3;
				default:
					num = 2;
					continue;
				}
				break;
			case 9:
				num = 4;
				continue;
			}
			if (A_2)
			{
				num = 7;
				continue;
			}
			IL_00F4:
			num = 8;
		}
		return;
		IL_006B:
		A_0.Strikeout = true;
		return;
		IL_00A8:
		A_0.Bold = false;
		return;
		IL_00E3:
		A_0.Italic = false;
		return;
		IL_00EB:
		A_0.Italic = true;
		return;
		IL_0121:
		A_0.Bold = true;
		return;
		IL_0129:
		A_0.Strikeout = false;
	}

	// Token: 0x06000738 RID: 1848 RVA: 0x00048A40 File Offset: 0x00047A40
	private static Point ᜀ(Graphics A_0, Font A_1)
	{
		switch (0)
		{
		default:
		{
			char[] array;
			for (;;)
			{
				array = new char[52];
				int num = 0;
				if (true)
				{
				}
				int num2 = 6;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						int num3;
						if (num3 > 25)
						{
							num2 = 7;
							continue;
						}
						array[num3 + 26] = (char)(num3 + 97);
						num3++;
						num2 = 1;
						continue;
					}
					case 1:
						goto IL_00C1;
					case 2:
						goto IL_00E0;
					case 3:
						goto IL_00C1;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0052;
						default:
						{
							if (false)
							{
							}
							int num3 = 0;
							num2 = 3;
							continue;
						}
						}
						break;
					case 5:
						if (num > 25)
						{
							num2 = 4;
							continue;
						}
						array[num] = (char)(num + 65);
						num++;
						num2 = 2;
						continue;
					case 6:
						goto IL_0052;
					case 7:
						goto IL_00DE;
					}
					break;
					IL_00C1:
					num2 = 0;
					continue;
					IL_00E0:
					num2 = 5;
					continue;
					IL_0052:
					goto IL_00E0;
				}
			}
			IL_00DE:
			SizeF sizeF = A_0.MeasureString(new string(array), A_1);
			Point point = new Point(0, 0);
			point.X = (int)sizeF.Width;
			point.Y = (int)sizeF.Height;
			point.X /= 52;
			return point;
		}
		}
	}

	// Token: 0x06000739 RID: 1849 RVA: 0x00048B98 File Offset: 0x00047B98
	public static bool ᜀ(WorkSheet A_0, string A_1, string A_2, ref string A_3)
	{
		int num = 17;
		switch (0)
		{
		default:
			for (;;)
			{
				Form form = new Form();
				Graphics graphics = form.CreateGraphics();
				Point point = spr\u2059.ᜀ(graphics, form.Font);
				form.FormBorderStyle = FormBorderStyle.FixedDialog;
				form.MaximizeBox = false;
				form.MinimizeBox = false;
				form.ShowInTaskbar = false;
				form.Text = A_1;
				form.Width = (int)(Math.BigMul(180, point.X) / 4L);
				form.StartPosition = FormStartPosition.CenterScreen;
				Label label = new Label();
				label.Parent = form;
				label.Text = A_2;
				label.Left = (int)(Math.BigMul(8, point.X) / 4L);
				label.Top = (int)(Math.BigMul(8, point.Y) / 8L);
				label.Width = (int)(Math.BigMul(160, point.X) / 4L);
				label.Height = 16;
				int num2 = 0;
				TextBox textBox = null;
				ComboBox comboBox = null;
				int num3 = 14;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_0245;
					case 1:
						A_0.SQLCommand.Connection.Open();
						num3 = 10;
						continue;
					case 2:
						return true;
					case 3:
						if (A_0.SQLCommand != null)
						{
							num3 = 15;
							continue;
						}
						goto IL_0632;
					case 4:
						A_3 = textBox.Text;
						if (true)
						{
						}
						num3 = 2;
						continue;
					case 5:
						if (A_0.ListView != null)
						{
							num3 = 18;
							continue;
						}
						goto IL_0632;
					case 6:
						num3 = 13;
						continue;
					case 7:
						num3 = 25;
						continue;
					case 8:
					{
						IEnumerator enumerator = A_0.DataTable.Columns.GetEnumerator();
						num3 = 0;
						continue;
					}
					case 9:
						if (A_0.SQLCommand.CommandText.Length != 0)
						{
							num3 = 19;
							continue;
						}
						goto IL_0632;
					case 10:
						goto IL_0426;
					case 11:
						return true;
					case 12:
						if (A_0.DataTable != null)
						{
							num3 = 8;
							continue;
						}
						goto IL_0632;
					case 13:
						goto IL_0632;
					case 14:
					{
						if (A_0 == null)
						{
							num3 = 21;
							continue;
						}
						comboBox = new ComboBox();
						comboBox.Parent = form;
						comboBox.Left = label.Left;
						comboBox.Top = label.Top + label.Height + 5;
						comboBox.Width = (int)(Math.BigMul(160, point.X) / 4L);
						comboBox.MaxLength = 255;
						comboBox.Text = A_3;
						comboBox.SelectAll();
						num2 = comboBox.Top + comboBox.Height + 15;
						ExportSource dataSource = A_0.DataSource;
						num3 = 26;
						continue;
					}
					case 15:
						goto IL_030E;
					case 16:
						goto IL_0632;
					case 17:
						if (A_0.SQLCommand.Connection.State != ConnectionState.Open)
						{
							num3 = 1;
							continue;
						}
						goto IL_0426;
					case 18:
					{
						IEnumerator enumerator2 = A_0.ListView.Columns.GetEnumerator();
						num3 = 24;
						continue;
					}
					case 19:
						num3 = 23;
						continue;
					case 20:
						num3 = 17;
						continue;
					case 21:
						goto IL_052A;
					case 22:
						if (form.ShowDialog() == DialogResult.OK)
						{
							num3 = 7;
							continue;
						}
						return false;
					case 23:
						if (A_0.SQLCommand.Connection != null)
						{
							num3 = 20;
							continue;
						}
						goto IL_0632;
					case 24:
						try
						{
							num3 = 1;
							for (;;)
							{
								switch (num3)
								{
								case 2:
								{
									IEnumerator enumerator2;
									if (!enumerator2.MoveNext())
									{
										num3 = 4;
										continue;
									}
									ColumnHeader columnHeader = (ColumnHeader)enumerator2.Current;
									comboBox.Items.Add(columnHeader.Text);
									num3 = 0;
									continue;
								}
								case 3:
									goto IL_01F7;
								case 4:
									num3 = 3;
									continue;
								}
								IL_01A4:
								num3 = 2;
								continue;
								goto IL_01A4;
							}
							IL_01F7:
							goto IL_0632;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator2;
								IDisposable disposable = enumerator2 as IDisposable;
								num3 = 2;
								for (;;)
								{
									switch (num3)
									{
									case 0:
										disposable.Dispose();
										num3 = 1;
										continue;
									case 1:
										goto IL_0242;
									case 2:
										if (disposable != null)
										{
											num3 = 0;
											continue;
										}
										goto IL_0244;
									}
									break;
								}
							}
							IL_0242:
							IL_0244:;
						}
						goto Block_3;
					case 25:
						if (A_0 == null)
						{
							num3 = 4;
							continue;
						}
						A_3 = comboBox.Text;
						num3 = 11;
						continue;
					case 26:
					{
						ExportSource dataSource;
						switch (dataSource)
						{
						case ExportSource.SqlCommand:
							num3 = 3;
							continue;
						case ExportSource.DataTable:
							num3 = 12;
							continue;
						case ExportSource.ListView:
							num3 = 5;
							continue;
						default:
							num3 = 6;
							continue;
						}
						break;
					}
					}
					break;
					IL_030E:
					num3 = 9;
					continue;
					Block_3:
					try
					{
						IL_0245:
						num3 = 4;
						for (;;)
						{
							switch (num3)
							{
							case 1:
								num3 = 2;
								continue;
							case 2:
								goto IL_02C0;
							case 3:
							{
								IEnumerator enumerator;
								if (!enumerator.MoveNext())
								{
									num3 = 1;
									continue;
								}
								DataColumn dataColumn = (DataColumn)enumerator.Current;
								comboBox.Items.Add(dataColumn.ColumnName);
								num3 = 0;
								continue;
							}
							}
							IL_029A:
							num3 = 3;
							continue;
							goto IL_029A;
						}
						IL_02C0:
						goto IL_0632;
					}
					finally
					{
						for (;;)
						{
							IEnumerator enumerator;
							IDisposable disposable2 = enumerator as IDisposable;
							num3 = 1;
							for (;;)
							{
								switch (num3)
								{
								case 0:
									goto IL_030B;
								case 1:
									if (disposable2 != null)
									{
										num3 = 2;
										continue;
									}
									goto IL_030D;
								case 2:
									disposable2.Dispose();
									num3 = 0;
									continue;
								}
								break;
							}
						}
						IL_030B:
						IL_030D:;
					}
					goto IL_030E;
					IL_052A:
					textBox = new TextBox();
					textBox.Parent = form;
					textBox.Left = label.Left;
					textBox.Top = label.Top + label.Height + 5;
					textBox.Width = (int)(Math.BigMul(160, point.X) / 4L);
					textBox.MaxLength = 255;
					textBox.Text = A_3;
					textBox.SelectAll();
					num2 = textBox.Top + textBox.Height + 15;
					num3 = 16;
					continue;
					try
					{
						IL_0426:
						IDataReader dataReader = A_0.SQLCommand.ExecuteReader(CommandBehavior.SchemaOnly);
						try
						{
							for (;;)
							{
								int num4;
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									num4 = 0;
									break;
								}
								num3 = 0;
								for (;;)
								{
									switch (num3)
									{
									case 0:
										goto IL_04A4;
									case 1:
										goto IL_04A4;
									case 2:
										goto IL_04D2;
									case 3:
										if (num4 >= dataReader.FieldCount)
										{
											num3 = 4;
											continue;
										}
										comboBox.Items.Add(dataReader.GetName(num4));
										num4++;
										num3 = 1;
										continue;
									case 4:
										num3 = 2;
										continue;
									}
									break;
									IL_04A4:
									num3 = 3;
								}
							}
							IL_04D2:;
						}
						finally
						{
							num3 = 2;
							for (;;)
							{
								switch (num3)
								{
								case 0:
									goto IL_0511;
								case 1:
									dataReader.Dispose();
									num3 = 0;
									continue;
								}
								if (dataReader == null)
								{
									break;
								}
								num3 = 1;
							}
							IL_0511:;
						}
						goto IL_0632;
					}
					finally
					{
						A_0.SQLCommand.Connection.Close();
					}
					goto IL_052A;
					IL_0632:
					int num5 = (int)(Math.BigMul(50, point.X) / 4L);
					int num6 = (int)(Math.BigMul(14, point.Y) / 8L);
					Button button = new Button();
					button.Parent = form;
					button.Text = HyperlinksCollectionEditor.b("戬搮", num);
					button.DialogResult = DialogResult.OK;
					form.AcceptButton = button;
					button.Left = (int)(Math.BigMul(38, point.X) / 4L);
					button.Top = num2;
					button.Width = num5;
					button.Height = num6;
					Button button2 = new Button();
					button2.Parent = form;
					button2.Text = HyperlinksCollectionEditor.b("測丮弰倲倴嬶", num);
					button2.DialogResult = DialogResult.Cancel;
					form.CancelButton = button2;
					button2.Left = (int)(Math.BigMul(92, point.X) / 4L);
					button2.Top = num2;
					button2.Width = num5;
					button2.Height = num6;
					form.Height = form.Height - form.ClientSize.Height + button2.Top + button2.Height + 13;
					num3 = 22;
				}
			}
			return true;
		}
	}

	// Token: 0x0600073A RID: 1850 RVA: 0x00049464 File Offset: 0x00048464
	public static string ᜀ(string A_0, string A_1, string A_2)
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
		string text = A_2;
		spr\u2059.ᜀ(null, A_0, A_1, ref text);
		return text;
	}

	// Token: 0x0600073B RID: 1851 RVA: 0x000494B0 File Offset: 0x000484B0
	public static Color ᜀ(CellColor A_0)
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
		uint num = spr\u2009.᠑[(int)A_0];
		byte[] bytes = BitConverter.GetBytes(num);
		return Color.FromArgb((int)bytes[0], (int)bytes[1], (int)bytes[2]);
	}

	// Token: 0x0600073C RID: 1852 RVA: 0x00049508 File Offset: 0x00048508
	public static CellColor ᜀ(Color A_0)
	{
		int num;
		for (;;)
		{
			num = spr\u2009.᠑.GetLowerBound(0);
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return (CellColor)num;
				case 1:
					goto IL_006A;
				case 2:
					if ((ulong)spr\u2009.᠑[num] == (ulong)((long)A_0.ToArgb()))
					{
						num2 = 0;
						continue;
					}
					num++;
					num2 = 1;
					continue;
				case 3:
					goto IL_006A;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						if (num > spr\u2009.᠑.GetUpperBound(0))
						{
							if (true)
							{
							}
							num2 = 5;
							continue;
						}
						break;
					}
					num2 = 2;
					continue;
				case 5:
					return CellColor.Black;
				}
				break;
				IL_006A:
				num2 = 4;
			}
		}
		return (CellColor)num;
	}

	// Token: 0x0600073D RID: 1853 RVA: 0x000495D4 File Offset: 0x000485D4
	public static void ᜀ(CustomItem A_0, XlsFontUnderline A_1)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 2:
			{
				ItemType itemType;
				switch (itemType)
				{
				case ItemType.ItemFormat:
				case ItemType.FieldFormat:
					goto IL_00BC;
				case ItemType.NoteFormat:
					goto IL_003F;
				case ItemType.Hyperlink:
					goto IL_0053;
				case ItemType.Note:
					goto IL_00CE;
				default:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0053;
					default:
						if (false)
						{
						}
						num = 3;
						continue;
					}
					break;
				}
				break;
			}
			case 3:
				return;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num = 0;
			}
			else
			{
				ItemType itemType = A_0.ItemType;
				num = 2;
			}
		}
		return;
		IL_003F:
		((CellNoteFormat)A_0).Font.Underline = A_1;
		return;
		IL_0053:
		((CellHyperlink)A_0).Format.Font.Underline = A_1;
		return;
		IL_00BC:
		((CellFormat)A_0).Font.Underline = A_1;
		return;
		IL_00CE:
		((CellNote)A_0).Format.Font.Underline = A_1;
	}

	// Token: 0x0600073E RID: 1854 RVA: 0x000496C8 File Offset: 0x000486C8
	public static void ᜀ(CustomItem A_0, Spire.DataExport.XLS.HorizontalAlignment A_1)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				return;
			case 2:
				return;
			case 3:
			{
				ItemType itemType;
				switch (itemType)
				{
				case ItemType.ItemFormat:
				case ItemType.FieldFormat:
					goto IL_00BC;
				case ItemType.NoteFormat:
					goto IL_0037;
				case ItemType.Hyperlink:
					goto IL_004B;
				case ItemType.Note:
					goto IL_00CE;
				default:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004B;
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
			if (A_0 == null)
			{
				num = 2;
			}
			else
			{
				if (true)
				{
				}
				ItemType itemType = A_0.ItemType;
				num = 3;
			}
		}
		return;
		IL_0037:
		((CellNoteFormat)A_0).Alignment.Horizontal = A_1;
		return;
		IL_004B:
		((CellHyperlink)A_0).Format.Alignment.Horizontal = A_1;
		return;
		IL_00BC:
		((CellFormat)A_0).Alignment.Horizontal = A_1;
		return;
		IL_00CE:
		((CellNote)A_0).Format.Alignment.Horizontal = A_1;
	}

	// Token: 0x0600073F RID: 1855 RVA: 0x000497BC File Offset: 0x000487BC
	public static void ᜀ(CustomItem A_0, VerticalAlignment A_1)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
			{
				ItemType itemType;
				switch (itemType)
				{
				case ItemType.ItemFormat:
				case ItemType.FieldFormat:
					goto IL_00BC;
				case ItemType.NoteFormat:
					goto IL_0037;
				case ItemType.Hyperlink:
					goto IL_004B;
				case ItemType.Note:
					goto IL_00CE;
				default:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004B;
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
			case 1:
				return;
			case 2:
				return;
			}
			if (A_0 == null)
			{
				num = 2;
			}
			else
			{
				ItemType itemType = A_0.ItemType;
				if (true)
				{
				}
				num = 0;
			}
		}
		return;
		IL_0037:
		((CellNoteFormat)A_0).Alignment.Vertical = A_1;
		return;
		IL_004B:
		((CellHyperlink)A_0).Format.Alignment.Vertical = A_1;
		return;
		IL_00BC:
		((CellFormat)A_0).Alignment.Vertical = A_1;
		return;
		IL_00CE:
		((CellNote)A_0).Format.Alignment.Vertical = A_1;
	}

	// Token: 0x06000740 RID: 1856 RVA: 0x000498B0 File Offset: 0x000488B0
	private static int ᜀ(Graphics A_0, Pen A_1, int A_2, int A_3, int A_4, int A_5, int A_6)
	{
		int num;
		for (;;)
		{
			IL_0030:
			num = 0;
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
						goto IL_006A;
					case 1:
						goto IL_0052;
					case 2:
						if (true)
						{
						}
						if (A_4 >= A_6)
						{
							num2 = 1;
							continue;
						}
						goto IL_006C;
					}
					goto IL_0030;
				}
				IL_0052:
				A_4 = A_6;
				num = -1;
				num2 = 0;
			}
		}
		IL_006A:
		IL_006C:
		A_0.DrawLine(A_1, A_2, A_3, A_4, A_5);
		return num;
	}

	// Token: 0x06000741 RID: 1857 RVA: 0x00049938 File Offset: 0x00048938
	public static void ᜀ(CellBorderStyle A_0, Graphics A_1, Brush A_2, Pen A_3, Font A_4, Rectangle A_5)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			int num3;
			int num4;
			int num5;
			for (;;)
			{
				int num2 = 10;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 28;
						continue;
					case 1:
						goto IL_03D3;
					case 2:
						goto IL_027A;
					case 3:
						return;
					case 4:
						num2 = 27;
						continue;
					case 5:
						goto IL_01E4;
					case 6:
						if (spr\u2059.ᜀ(A_1, A_3, num3 + 18, num4, num3 + 21, num4, num5) != 0)
						{
							num2 = 14;
							continue;
						}
						num3 += 25;
						num2 = 5;
						continue;
					case 7:
						return;
					case 8:
						if (true)
						{
						}
						switch (A_0)
						{
						case CellBorderStyle.None:
							goto IL_0174;
						case CellBorderStyle.Thin:
						case CellBorderStyle.Medium:
						case CellBorderStyle.Thick:
							goto IL_03A6;
						case CellBorderStyle.Dashed:
						case CellBorderStyle.MediumDashed:
							goto IL_03D3;
						case CellBorderStyle.Dotted:
							goto IL_037B;
						case CellBorderStyle.Double:
							goto IL_014D;
						case CellBorderStyle.Hair:
							goto IL_0449;
						case CellBorderStyle.DashDot:
						case CellBorderStyle.MediumDashDot:
						case CellBorderStyle.SlantedDashDot:
							goto IL_033C;
						case CellBorderStyle.DashDotDot:
						case CellBorderStyle.MediumDashDotDot:
							goto IL_01E4;
						default:
							num2 = 18;
							continue;
						}
						break;
					case 9:
						goto IL_027A;
					case 10:
						if (A_0 != CellBorderStyle.Medium)
						{
							num2 = 4;
							continue;
						}
						goto IL_03B6;
					case 11:
						if (spr\u2059.ᜀ(A_1, A_3, num3 + 11, num4, num3 + 14, num4, num5) != 0)
						{
							num2 = 24;
							continue;
						}
						num3 += 18;
						num2 = 26;
						continue;
					case 12:
						if (spr\u2059.ᜀ(A_1, A_3, num3, num4, num3 + 2, num4, num5) != 0)
						{
							num2 = 3;
							continue;
						}
						num3 += 4;
						num2 = 17;
						continue;
					case 13:
						return;
					case 14:
						return;
					case 15:
						return;
					case 16:
						if (spr\u2059.ᜀ(A_1, A_3, num3, num4, num3 + 7, num4, num5) != 0)
						{
							num2 = 20;
							continue;
						}
						num3 += 14;
						num2 = 1;
						continue;
					case 17:
						goto IL_0449;
					case 18:
						return;
					case 19:
						goto IL_027A;
					case 20:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02A5;
						default:
							goto IL_022A;
						}
						break;
					case 21:
						if (spr\u2059.ᜀ(A_1, A_3, num3, num4, num3 + 7, num4, num5) != 0)
						{
							num2 = 15;
							continue;
						}
						num2 = 25;
						continue;
					case 22:
						return;
					case 23:
						goto IL_037B;
					case 24:
						return;
					case 25:
						if (spr\u2059.ᜀ(A_1, A_3, num3 + 11, num4, num3 + 14, num4, num5) != 0)
						{
							num2 = 7;
							continue;
						}
						num2 = 6;
						continue;
					case 26:
						goto IL_033C;
					case 27:
						switch (A_0)
						{
						case CellBorderStyle.Thick:
							A_3.Width = 3f;
							num2 = 2;
							continue;
						case CellBorderStyle.Double:
						case CellBorderStyle.Hair:
						case CellBorderStyle.DashDot:
						case CellBorderStyle.DashDotDot:
							goto IL_0309;
						case CellBorderStyle.MediumDashed:
						case CellBorderStyle.MediumDashDot:
						case CellBorderStyle.MediumDashDotDot:
						case CellBorderStyle.SlantedDashDot:
							goto IL_03B6;
						default:
							num2 = 0;
							continue;
						}
						break;
					case 28:
						goto IL_0309;
					case 29:
						if (spr\u2059.ᜀ(A_1, A_3, num3, num4, num3 + 3, num4, num5) != 0)
						{
							num2 = 22;
							continue;
						}
						num3 += 6;
						num2 = 23;
						continue;
					case 30:
						if (spr\u2059.ᜀ(A_1, A_3, num3, num4, num3 + 7, num4, num5) != 0)
						{
							num2 = 13;
							continue;
						}
						num2 = 11;
						continue;
					}
					break;
					IL_01E4:
					num2 = 21;
					continue;
					IL_02A5:
					num2 = 8;
					continue;
					IL_027A:
					num5 = A_5.Right - A_5.Left - 10;
					num4 = (A_5.Bottom + A_5.Top) / 2;
					num3 = 10;
					goto IL_02A5;
					IL_0309:
					A_3.Width = 1f;
					num2 = 19;
					continue;
					IL_033C:
					num2 = 30;
					continue;
					IL_037B:
					num2 = 29;
					continue;
					IL_03B6:
					A_3.Width = 2f;
					num2 = 9;
					continue;
					IL_03D3:
					num2 = 16;
					continue;
					IL_0449:
					num2 = 12;
				}
			}
			return;
			IL_014D:
			spr\u2059.ᜀ(A_1, A_3, num3, num4 - 1, num3 + num5, num4 - 1, num5);
			spr\u2059.ᜀ(A_1, A_3, num3, num4 + 1, num3 + num5, num4 + 1, num5);
			return;
			IL_0174:
			A_1.DrawString(HyperlinksCollectionEditor.b("欤䠦䜨个", num), A_4, A_2, (float)(A_5.Height + 5), (float)((A_5.Height - A_4.Height) % 2 + A_5.Top));
			return;
			IL_022A:
			if (false)
			{
			}
			return;
			IL_03A6:
			spr\u2059.ᜀ(A_1, A_3, num3, num4, num3 + num5, num4, num5);
			return;
		}
		}
	}

	// Token: 0x06000742 RID: 1858 RVA: 0x00049DD4 File Offset: 0x00048DD4
	public static void ᜀ(Graphics A_0, Pen A_1, int A_2, int A_3, int A_4)
	{
		switch (A_2)
		{
		case 2:
			if (true)
			{
			}
			A_0.DrawLine(A_1, A_3, A_4, A_3 + 1, A_4);
			A_0.DrawLine(A_1, A_3 + 2, A_4, A_3 + 3, A_4);
			A_0.DrawLine(A_1, A_3 + 1, A_4 + 1, A_3 + 2, A_4 + 1);
			A_0.DrawLine(A_1, A_3 + 3, A_4 + 1, A_3 + 4, A_4 + 1);
			A_0.DrawLine(A_1, A_3, A_4 + 2, A_3 + 1, A_4 + 2);
			A_0.DrawLine(A_1, A_3 + 2, A_4 + 2, A_3 + 3, A_4 + 2);
			A_0.DrawLine(A_1, A_3 + 1, A_4 + 3, A_3 + 2, A_4 + 3);
			A_0.DrawLine(A_1, A_3 + 3, A_4 + 3, A_3 + 4, A_4 + 3);
			return;
		case 3:
			A_0.DrawLine(A_1, A_3 + 1, A_4, A_3 + 4, A_4);
			A_0.DrawLine(A_1, A_3, A_4 + 1, A_3 + 2, A_4 + 1);
			A_0.DrawLine(A_1, A_3 + 3, A_4 + 1, A_3 + 4, A_4 + 1);
			A_0.DrawLine(A_1, A_3 + 1, A_4 + 2, A_3 + 4, A_4 + 2);
			A_0.DrawLine(A_1, A_3, A_4 + 3, A_3 + 2, A_4 + 3);
			A_0.DrawLine(A_1, A_3 + 3, A_4 + 3, A_3 + 4, A_4 + 3);
			return;
		case 4:
			A_0.DrawLine(A_1, A_3, A_4, A_3 + 1, A_4);
			A_0.DrawLine(A_1, A_3 + 2, A_4 + 1, A_3 + 3, A_4 + 1);
			A_0.DrawLine(A_1, A_3, A_4 + 2, A_3 + 1, A_4 + 2);
			A_0.DrawLine(A_1, A_3 + 2, A_4 + 3, A_3 + 3, A_4 + 3);
			return;
		case 5:
			A_0.DrawLine(A_1, A_3, A_4, A_3 + 4, A_4);
			A_0.DrawLine(A_1, A_3, A_4 + 1, A_3 + 4, A_4 + 1);
			return;
		case 6:
			A_0.DrawLine(A_1, A_3, A_4, A_3, A_4 + 4);
			A_0.DrawLine(A_1, A_3 + 1, A_4, A_3 + 1, A_4 + 4);
			return;
		case 7:
			A_0.DrawLine(A_1, A_3 + 1, A_4, A_3 + 5, A_4 + 4);
			A_0.DrawLine(A_1, A_3, A_4, A_3 + 4, A_4 + 4);
			return;
		case 8:
			A_0.DrawLine(A_1, A_3 + 3, A_4, A_3 - 1, A_4 + 4);
			A_0.DrawLine(A_1, A_3 + 4, A_4, A_3, A_4 + 4);
			return;
		case 9:
			A_0.DrawLine(A_1, A_3, A_4, A_3 + 2, A_4);
			A_0.DrawLine(A_1, A_3, A_4 + 1, A_3 + 2, A_4 + 1);
			A_0.DrawLine(A_1, A_3 + 2, A_4 + 2, A_3 + 4, A_4 + 2);
			A_0.DrawLine(A_1, A_3 + 2, A_4 + 3, A_3 + 4, A_4 + 3);
			return;
		case 10:
			A_0.DrawLine(A_1, A_3, A_4, A_3 + 4, A_4);
			A_0.DrawLine(A_1, A_3, A_4 + 1, A_3 + 2, A_4 + 1);
			A_0.DrawLine(A_1, A_3 + 2, A_4 + 2, A_3 + 4, A_4 + 2);
			A_0.DrawLine(A_1, A_3, A_4 + 3, A_3 + 4, A_4 + 3);
			return;
		case 11:
			A_0.DrawLine(A_1, A_3, A_4, A_3 + 4, A_4);
			return;
		case 12:
			A_0.DrawLine(A_1, A_3, A_4, A_3, A_4 + 4);
			return;
		case 13:
			A_0.DrawLine(A_1, A_3, A_4, A_3 + 4, A_4 + 4);
			return;
		case 14:
			A_0.DrawLine(A_1, A_3 + 4, A_4, A_3, A_4 + 4);
			return;
		case 15:
			A_0.DrawLine(A_1, A_3, A_4, A_3 + 4, A_4);
			A_0.DrawLine(A_1, A_3, A_4, A_3, A_4 + 4);
			return;
		case 16:
			A_0.DrawLine(A_1, A_3, A_4, A_3 + 4, A_4 + 4);
			A_0.DrawLine(A_1, A_3 + 2, A_4, A_3, A_4 + 2);
			return;
		case 17:
			A_0.DrawLine(A_1, A_3, A_4, A_3 + 1, A_4);
			A_0.DrawLine(A_1, A_3 + 2, A_4 + 2, A_3 + 3, A_4 + 2);
			return;
		case 18:
			A_0.DrawLine(A_1, A_3, A_4, A_3 + 1, A_4);
			A_0.DrawLine(A_1, A_3 + 4, A_4 + 2, A_3 + 5, A_4 + 2);
			return;
		default:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				break;
			}
			return;
		}
	}

	// Token: 0x06000744 RID: 1860 RVA: 0x0004A1D0 File Offset: 0x000491D0
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u2059()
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
		spr\u2059.ᜀ = null;
		spr\u2059.ᜁ = true;
		spr\u2059.ᜂ = null;
		spr\u2059.ᜃ = new char[]
		{
			'0', '1', '2', '3', '4', '5', '6', '7', '8', '9',
			'A', 'B', 'C', 'D', 'E', 'F'
		};
	}

	// Token: 0x040005DD RID: 1501
	public static IDataReader ᜀ;

	// Token: 0x040005DE RID: 1502
	public static bool ᜁ;

	// Token: 0x040005DF RID: 1503
	public static DataRow ᜂ;

	// Token: 0x040005E0 RID: 1504
	private static char[] ᜃ;
}
