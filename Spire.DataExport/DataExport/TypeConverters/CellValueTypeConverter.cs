using System;
using System.ComponentModel;
using System.Globalization;
using Spire.DataExport.CollectionEditors;
using Spire.DataExport.XLS;

namespace Spire.DataExport.TypeConverters
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x020001A2 RID: 418
	public class CellValueTypeConverter : ExpandableObjectConverter
	{
		// Token: 0x06000B74 RID: 2932 RVA: 0x000792F4 File Offset: 0x000782F4
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			if (sourceType == typeof(string))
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
					break;
				}
				return true;
			}
			return base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06000B75 RID: 2933 RVA: 0x00079348 File Offset: 0x00078348
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			if (destinationType == typeof(string))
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
					break;
				}
				return true;
			}
			return base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06000B76 RID: 2934 RVA: 0x0007939C File Offset: 0x0007839C
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			int num = 19;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (context.Instance != null)
					{
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					goto IL_0088;
				case 1:
					num2 = 7;
					continue;
				case 3:
					num2 = 0;
					continue;
				case 4:
					num2 = 5;
					continue;
				case 5:
					if (context != null)
					{
						num2 = 3;
						continue;
					}
					goto IL_0088;
				case 6:
					goto IL_006E;
				case 7:
					if (context.Instance is Cell)
					{
						num2 = 6;
						continue;
					}
					goto IL_0088;
				}
				if (!(value is string))
				{
					goto IL_0088;
				}
				num2 = 4;
			}
			IL_006E:
			object obj;
			try
			{
				for (;;)
				{
					CellType cellType = (context.Instance as Cell).CellType;
					num2 = 8;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_019B;
						case 1:
							goto IL_01DA;
						case 2:
							goto IL_01CD;
						case 3:
							goto IL_013F;
						case 4:
							num2 = 6;
							continue;
						case 5:
							goto IL_015B;
						case 6:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_010C;
							default:
								if (false)
								{
								}
								num2 = 1;
								continue;
							}
							break;
						case 7:
							goto IL_01B4;
						case 8:
							goto IL_010C;
						}
						break;
						IL_010C:
						switch (cellType)
						{
						case CellType.Boolean:
							obj = Convert.ToBoolean(value);
							num2 = 2;
							break;
						case CellType.DateTime:
							obj = Convert.ToDateTime(value);
							num2 = 5;
							break;
						case CellType.Numeric:
							obj = Convert.ToDouble(value);
							num2 = 7;
							break;
						case CellType.String:
							obj = Convert.ToString(value);
							num2 = 0;
							break;
						case CellType.Formula:
							obj = Convert.ToString(value);
							num2 = 3;
							break;
						default:
							num2 = 4;
							break;
						}
					}
				}
				IL_013F:
				IL_015B:
				IL_019B:
				IL_01B4:
				IL_01CD:
				return obj;
				IL_01DA:
				goto IL_0088;
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message + HyperlinksCollectionEditor.b("∮㬰瀲倴嬶唸洺尼匾㑀♂ᅄ㹆㥈⹊\u0e4c⁎㽐╒ご╖ⵘ㹚⽜敞孠\u2062\u0a64०Ὠ\u0e6aὬ\u1b6e㝰Ų\u1a74\u1a76", num));
			}
			return obj;
			IL_0088:
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06000B77 RID: 2935 RVA: 0x000795C8 File Offset: 0x000785C8
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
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
						num2 = 7;
						continue;
					case 2:
						num2 = 4;
						continue;
					case 3:
						goto IL_0091;
					case 4:
						if (context.Instance != null)
						{
							num2 = 6;
							continue;
						}
						goto IL_00B0;
					case 5:
						if (context.Instance is Cell)
						{
							num2 = 3;
							continue;
						}
						goto IL_00B0;
					case 6:
						if (true)
						{
						}
						num2 = 5;
						continue;
					case 7:
						if (context != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_00B0;
					}
					if (destinationType != typeof(string))
					{
						goto IL_00B0;
					}
					num2 = 1;
				}
				IL_0091:
				object obj;
				try
				{
					for (;;)
					{
						Cell cell = context.Instance as Cell;
						CultureInfo cultureInfo = new CultureInfo(cell.CultureName);
						CellType cellType = cell.CellType;
						num2 = 0;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_013F;
							case 1:
								goto IL_0207;
							case 2:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_013F;
								default:
									if (false)
									{
									}
									num2 = 4;
									continue;
								}
								break;
							case 3:
								goto IL_01E2;
							case 4:
								goto IL_0234;
							case 5:
								goto IL_0178;
							case 6:
								goto IL_01A0;
							case 7:
								goto IL_0226;
							case 8:
								num2 = 2;
								continue;
							}
							break;
							IL_013F:
							switch (cellType)
							{
							case CellType.Boolean:
								obj = ((bool)value).ToString(cultureInfo);
								num2 = 7;
								break;
							case CellType.DateTime:
								obj = ((DateTime)value).ToString(cell.DateTimeFormat, cultureInfo);
								num2 = 6;
								break;
							case CellType.Numeric:
								obj = ((double)value).ToString(cell.NumericFormat, cultureInfo);
								num2 = 1;
								break;
							case CellType.String:
								obj = value.ToString();
								num2 = 3;
								break;
							case CellType.Formula:
								obj = value.ToString();
								num2 = 5;
								break;
							default:
								num2 = 8;
								break;
							}
						}
					}
					IL_0178:
					IL_01A0:
					IL_01E2:
					IL_0207:
					IL_0226:
					return obj;
					IL_0234:
					goto IL_00B0;
				}
				catch (Exception ex)
				{
					throw new Exception(ex.Message + HyperlinksCollectionEditor.b("Å\u242d猯圱堳娵渷嬹倻䬽┿ᙁ㵃㙅ⵇ\u0949⍋⁍♏㝑♓≕㵗⡙晛摝⍟ൡ\u0a63ၥ൧ᡩᡫ㩭Ὧ", num));
				}
				return obj;
				IL_00B0:
				return base.ConvertTo(context, culture, value, destinationType);
			}
			}
		}
	}
}
