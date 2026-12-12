using System;
using System.Collections;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Spire.DataExport.CollectionEditors;

namespace Spire.DataExport.Utils
{
	/// <summary>
	/// A utility class designed to work with the XmlSettings class.
	/// </summary>
	/// <remarks>
	/// Contains methods to perform control-specific tasks.
	/// </remarks>
	// Token: 0x02000236 RID: 566
	public class AppSettingsUtils
	{
		/// <summary>
		/// Maintains the property value automatically.
		/// </summary>
		/// <param name="control">The control</param>
		/// <param name="propertyName">Property name</param>
		/// <param name="XmlXmlSetting">The main AppSettings object.</param>
		/// <returns>True on success, False on failure.</returns>
		// Token: 0x06001130 RID: 4400 RVA: 0x000B86AC File Offset: 0x000B76AC
		public static bool AddPropertyToBag(XMLSetting XmlXmlSetting, Control control, string propertyName)
		{
			int num = 18;
			bool flag;
			try
			{
				switch (0)
				{
				default:
					for (;;)
					{
						IniSection iniSection = XmlXmlSetting.Sections.Add(HyperlinksCollectionEditor.b("縭䈯崱䐳匵䨷丹䔻簽ℿ╁", num));
						string text = AppSettingsUtils.ᜀ(control);
						int num2 = 5;
						for (;;)
						{
							IniSetting iniSetting;
							IniSettings iniSettings;
							switch (num2)
							{
							case 0:
								iniSetting.Value = control.GetType().GetProperty(propertyName).GetValue(control, null);
								num2 = 4;
								continue;
							case 1:
								goto IL_0083;
							case 2:
								if (iniSetting.Value != null)
								{
									goto IL_0144;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00D4;
								default:
									if (false)
									{
									}
									num2 = 0;
									continue;
								}
								break;
							case 3:
								iniSettings = iniSection.Settings.Add(text, new IniSettings(XmlXmlSetting));
								num2 = 6;
								continue;
							case 4:
								goto IL_0144;
							case 5:
								if (iniSection.Settings[text] == null)
								{
									num2 = 3;
									continue;
								}
								goto IL_00D4;
							case 6:
								goto IL_0083;
							case 7:
								goto IL_0153;
							}
							break;
							IL_0083:
							if (true)
							{
							}
							iniSetting = iniSettings.Add(propertyName);
							num2 = 2;
							continue;
							IL_00D4:
							iniSettings = iniSection.Settings[text];
							num2 = 1;
							continue;
							IL_0144:
							flag = true;
							num2 = 7;
						}
					}
					IL_0153:
					break;
				}
			}
			catch
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06001131 RID: 4401 RVA: 0x000B883C File Offset: 0x000B783C
		private static Control ᜀ(Control A_0, string A_1)
		{
			switch (0)
			{
			default:
			{
				Control control;
				for (;;)
				{
					IL_0035:
					string[] array = A_1.Split(new char[] { '.' });
					int num = array.Length;
					control = A_0;
					int num2 = 1;
					int num3;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0097:
						num3 = 0;
						break;
					default:
						if (false)
						{
						}
						num3 = 1;
						break;
					}
					IEnumerator enumerator;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							try
							{
								num3 = 0;
								for (;;)
								{
									switch (num3)
									{
									case 1:
										goto IL_015F;
									case 2:
									{
										Control control2;
										if (control2.Name == array[num2])
										{
											num3 = 4;
											continue;
										}
										break;
									}
									case 3:
										goto IL_016B;
									case 4:
									{
										Control control2;
										control = control2;
										num3 = 5;
										continue;
									}
									case 5:
										goto IL_015F;
									case 6:
									{
										if (!enumerator.MoveNext())
										{
											num3 = 1;
											continue;
										}
										Control control2 = (Control)enumerator.Current;
										num3 = 2;
										continue;
									}
									}
									IL_00FE:
									num3 = 6;
									continue;
									goto IL_00FE;
									IL_015F:
									num3 = 3;
								}
								IL_016B:
								goto IL_007B;
							}
							finally
							{
								for (;;)
								{
									IDisposable disposable = enumerator as IDisposable;
									num3 = 0;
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
											goto IL_01B8;
										case 1:
											goto IL_01B6;
										case 2:
											disposable.Dispose();
											num3 = 1;
											continue;
										}
										break;
									}
								}
								IL_01B6:
								IL_01B8:;
							}
							return control;
							IL_007B:
							num2++;
							num3 = 2;
							continue;
						case 1:
							goto IL_00A5;
						case 2:
							goto IL_00A5;
						case 3:
							if (num2 >= num)
							{
								if (true)
								{
								}
								num3 = 4;
								continue;
							}
							goto IL_008A;
						case 4:
							return control;
						}
						goto IL_0035;
						IL_00A5:
						num3 = 3;
					}
					IL_008A:
					enumerator = control.Controls.GetEnumerator();
					goto IL_0097;
				}
				return control;
			}
			}
		}

		// Token: 0x06001132 RID: 4402 RVA: 0x000B8A14 File Offset: 0x000B7A14
		private static string ᜀ(Control A_0)
		{
			int num = 17;
			StringBuilder stringBuilder;
			for (;;)
			{
				for (;;)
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
						stringBuilder = new StringBuilder(128);
						stringBuilder.Insert(0, A_0.Name);
						Control control = A_0;
						int num2 = 3;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_0084;
							case 1:
								goto IL_006C;
							case 2:
								if (control.Parent == null)
								{
									num2 = 0;
									continue;
								}
								control = control.Parent;
								stringBuilder.Insert(0, HyperlinksCollectionEditor.b("\u032c", num));
								stringBuilder.Insert(0, control.Name);
								if (true)
								{
								}
								num2 = 1;
								continue;
							case 3:
								goto IL_006C;
							}
							break;
							IL_006C:
							num2 = 2;
						}
						break;
					}
					}
				}
			}
			IL_0084:
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Loads properties for ANY persisted control properties on this parent control.
		/// </summary>
		/// <param name="context">The parent control.Usually a form.</param>
		/// <param name="XmlXmlSetting">The main AppSettings object.</param>
		/// <returns>True on success, False on failure.</returns>
		// Token: 0x06001133 RID: 4403 RVA: 0x000B8AF0 File Offset: 0x000B7AF0
		public static bool SetAllPropertiesFromBag(XMLSetting XmlXmlSetting, Control context)
		{
			int num = 6;
			bool flag;
			try
			{
				switch (0)
				{
				default:
				{
					IniSection iniSection = XmlXmlSetting.Sections[HyperlinksCollectionEditor.b("爡嘣䤥堧伩師娭䤯瀱唳儵", num)];
					AppSettingsUtils.ᜀ(context);
					IEnumerator enumerator = iniSection.Settings.GetEnumerator();
					try
					{
						int num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
							{
								if (!enumerator.MoveNext())
								{
									num2 = 5;
									continue;
								}
								IniSetting iniSetting = (IniSetting)enumerator.Current;
								num2 = 4;
								continue;
							}
							case 1:
								try
								{
									num2 = 4;
									for (;;)
									{
										switch (num2)
										{
										case 1:
										{
											PropertyInfo property;
											if (property.CanWrite)
											{
												num2 = 8;
												continue;
											}
											break;
										}
										case 2:
										{
											PropertyInfo property;
											Control control;
											IniSetting iniSetting2;
											property.SetValue(control, iniSetting2.Value, null);
											num2 = 0;
											continue;
										}
										case 3:
										{
											IniSetting iniSetting2;
											if (iniSetting2.Value != null)
											{
												num2 = 2;
												continue;
											}
											break;
										}
										case 5:
										{
											IEnumerator enumerator2;
											if (!enumerator2.MoveNext())
											{
												num2 = 7;
												continue;
											}
											IniSetting iniSetting2 = (IniSetting)enumerator2.Current;
											Type type;
											PropertyInfo property = type.GetProperty(iniSetting2.Name);
											num2 = 1;
											continue;
										}
										case 6:
											goto IL_01F7;
										case 7:
											num2 = 6;
											continue;
										case 8:
											num2 = 3;
											continue;
										}
										IL_01A2:
										num2 = 5;
										continue;
										goto IL_01A2;
									}
									IL_01F7:
									break;
								}
								finally
								{
									for (;;)
									{
										IEnumerator enumerator2;
										IDisposable disposable = enumerator2 as IDisposable;
										num2 = 1;
										for (;;)
										{
											switch (num2)
											{
											case 0:
												goto IL_0242;
											case 1:
												if (disposable != null)
												{
													num2 = 2;
													continue;
												}
												goto IL_0244;
											case 2:
												disposable.Dispose();
												num2 = 0;
												continue;
											}
											break;
										}
									}
									IL_0242:
									IL_0244:;
								}
								goto IL_0245;
							case 3:
							{
								IniSetting iniSetting;
								Control control = AppSettingsUtils.ᜀ(context, iniSetting.Name);
								Type type = control.GetType();
								IniSettings iniSettings = iniSetting;
								IEnumerator enumerator2 = iniSettings.GetEnumerator();
								num2 = 1;
								continue;
							}
							case 4:
							{
								IniSetting iniSetting;
								if (!(iniSetting.TypeName != HyperlinksCollectionEditor.b("次䨣伥笧伩堫娭夯就匳䔵", num)))
								{
									num2 = 3;
									continue;
								}
								break;
							}
							case 5:
								goto IL_0245;
							case 6:
								goto IL_0251;
							}
							IL_00AA:
							num2 = 0;
							continue;
							goto IL_00AA;
							IL_0245:
							num2 = 6;
						}
						IL_0251:;
					}
					finally
					{
						for (;;)
						{
							IDisposable disposable2 = enumerator as IDisposable;
							int num2 = 2;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_02B5;
								case 1:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_027E;
									default:
										if (false)
										{
										}
										disposable2.Dispose();
										num2 = 0;
										continue;
									}
									break;
								case 2:
									if (disposable2 != null)
									{
										goto IL_027E;
									}
									goto IL_02B7;
								}
								break;
								IL_027E:
								num2 = 1;
							}
						}
						IL_02B5:
						IL_02B7:;
					}
					flag = true;
					break;
				}
				}
			}
			catch
			{
				flag = false;
			}
			if (true)
			{
			}
			return flag;
		}

		/// <summary>
		/// Saves all persisted properties for this control.
		/// </summary>
		/// <param name="context">The parent control.Usually a form.</param>
		/// <param name="XmlXmlSetting">The main AppSettings object.</param>
		/// <returns>True on success, False on failure.</returns>
		// Token: 0x06001134 RID: 4404 RVA: 0x000B8E20 File Offset: 0x000B7E20
		public static bool SaveAllPropertiesInBag(XMLSetting XmlXmlSetting, Control context)
		{
			int num = 11;
			bool flag;
			try
			{
				switch (0)
				{
				default:
				{
					if (true)
					{
					}
					IniSection iniSection = XmlXmlSetting.Sections[HyperlinksCollectionEditor.b("眦嬨䐪崬䨮䌰䜲䰴甶堸尺", num)];
					AppSettingsUtils.ᜀ(context);
					IEnumerator enumerator = iniSection.Settings.GetEnumerator();
					try
					{
						int num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
							{
								if (!enumerator.MoveNext())
								{
									num2 = 2;
									continue;
								}
								IniSetting iniSetting = (IniSetting)enumerator.Current;
								num2 = 5;
								continue;
							}
							case 2:
								goto IL_021C;
							case 3:
								goto IL_0228;
							case 4:
								try
								{
									num2 = 0;
									for (;;)
									{
										switch (num2)
										{
										case 1:
										{
											IEnumerator enumerator2;
											if (!enumerator2.MoveNext())
											{
												num2 = 2;
												continue;
											}
											IniSetting iniSetting2 = (IniSetting)enumerator2.Current;
											Type type;
											PropertyInfo property = type.GetProperty(iniSetting2.Name);
											num2 = 6;
											continue;
										}
										case 2:
											num2 = 3;
											continue;
										case 3:
											goto IL_01CE;
										case 4:
										{
											IniSetting iniSetting2;
											PropertyInfo property;
											Control control;
											iniSetting2.Value = property.GetValue(control, null);
											num2 = 5;
											continue;
										}
										case 6:
										{
											PropertyInfo property;
											if (property.CanRead)
											{
												num2 = 4;
												continue;
											}
											break;
										}
										}
										IL_019F:
										num2 = 1;
										continue;
										goto IL_019F;
									}
									IL_01CE:
									break;
								}
								finally
								{
									for (;;)
									{
										IEnumerator enumerator2;
										IDisposable disposable = enumerator2 as IDisposable;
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
												goto IL_021B;
											case 1:
												disposable.Dispose();
												num2 = 2;
												continue;
											case 2:
												goto IL_0219;
											}
											break;
										}
									}
									IL_0219:
									IL_021B:;
								}
								goto IL_021C;
							case 5:
							{
								IniSetting iniSetting;
								if (!(iniSetting.TypeName != HyperlinksCollectionEditor.b("渦䜨䈪縬䨮䔰䜲尴夶常䠺", num)))
								{
									num2 = 6;
									continue;
								}
								break;
							}
							case 6:
							{
								IniSetting iniSetting;
								Control control = AppSettingsUtils.ᜀ(context, iniSetting.Name);
								Type type = control.GetType();
								IniSettings iniSettings = iniSetting;
								IEnumerator enumerator2 = iniSettings.GetEnumerator();
								num2 = 4;
								continue;
							}
							}
							IL_00B2:
							num2 = 0;
							continue;
							goto IL_00B2;
							IL_021C:
							num2 = 3;
						}
						IL_0228:;
					}
					finally
					{
						for (;;)
						{
							IDisposable disposable2 = enumerator as IDisposable;
							int num2 = 0;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									if (disposable2 != null)
									{
										goto IL_0255;
									}
									goto IL_028E;
								case 1:
									goto IL_028C;
								case 2:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0255;
									default:
										if (false)
										{
										}
										disposable2.Dispose();
										num2 = 1;
										continue;
									}
									break;
								}
								break;
								IL_0255:
								num2 = 2;
							}
						}
						IL_028C:
						IL_028E:;
					}
					flag = true;
					break;
				}
				}
			}
			catch
			{
				flag = false;
			}
			return flag;
		}

		/// <summary>
		/// Saves the contents and selection status of a control.
		/// </summary>
		/// <param name="cbo">The ComboBox control source</param>
		/// <param name="parentSection">The parent IniSection.</param>
		/// <returns>True on success, False on failure.</returns>
		// Token: 0x06001135 RID: 4405 RVA: 0x000B9120 File Offset: 0x000B8120
		public static bool SaveItemsAndValues(ComboBox cbo, IniSection parentSection)
		{
			int num = 15;
			bool flag;
			try
			{
				switch (0)
				{
				default:
					for (;;)
					{
						string text = cbo.Parent.Name + HyperlinksCollectionEditor.b("Ԫ", num) + cbo.Name;
						IniSettings settings = parentSection.Settings;
						int num2 = 11;
						for (;;)
						{
							IniSettings iniSettings;
							int num3;
							int count;
							IniSettings iniSettings2;
							switch (num2)
							{
							case 0:
								iniSettings = new IniSettings(parentSection.ᜄ);
								num2 = 4;
								continue;
							case 1:
								goto IL_0144;
							case 2:
								goto IL_0144;
							case 3:
								if (num3 >= count)
								{
									num2 = 7;
									continue;
								}
								iniSettings.Add(num3.ToString(), cbo.Items[num3]);
								num3++;
								num2 = 1;
								continue;
							case 4:
								goto IL_00C2;
							case 5:
								goto IL_00C2;
							case 6:
								goto IL_00A3;
							case 7:
								iniSettings2.Add(HyperlinksCollectionEditor.b("截夬䨮尰䀲", num), iniSettings);
								iniSettings2.Add(HyperlinksCollectionEditor.b("砪䠬䌮吰倲䄴制崸爺匼嬾⑀㭂", num), cbo.SelectedIndex);
								settings.Add(text, iniSettings2);
								flag = true;
								num2 = 10;
								continue;
							case 8:
								iniSettings2 = new IniSettings(parentSection.ᜄ);
								iniSettings = new IniSettings(parentSection.ᜄ);
								num2 = 6;
								continue;
							case 9:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00C2;
								default:
									if (false)
									{
									}
									goto IL_00A3;
								}
								break;
							case 10:
								goto IL_025F;
							case 11:
								if (settings[text] == null)
								{
									num2 = 8;
									continue;
								}
								iniSettings2 = settings[text];
								num2 = 12;
								continue;
							case 12:
								if (settings[text][HyperlinksCollectionEditor.b("截夬䨮尰䀲", num)] == null)
								{
									num2 = 0;
									continue;
								}
								iniSettings = settings[text][HyperlinksCollectionEditor.b("截夬䨮尰䀲", num)];
								num2 = 5;
								continue;
							}
							break;
							IL_00A3:
							count = cbo.Items.Count;
							num3 = 0;
							num2 = 2;
							continue;
							IL_00C2:
							iniSettings2.Clear();
							iniSettings.Clear();
							num2 = 9;
							continue;
							IL_0144:
							num2 = 3;
						}
					}
					IL_025F:
					break;
				}
			}
			catch
			{
				flag = false;
			}
			if (true)
			{
			}
			return flag;
		}

		/// <summary>
		/// Saves the contents and selection status of a control.
		/// </summary>
		/// <param name="lb">The ListBox control source</param>
		/// <param name="parentSection">The parent IniSection.</param>
		/// <returns>True on success, False on failure.</returns>
		// Token: 0x06001136 RID: 4406 RVA: 0x000B93C4 File Offset: 0x000B83C4
		public static bool SaveItemsAndValues(ListBox lb, IniSection parentSection)
		{
			int num = 10;
			bool flag;
			try
			{
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0137:
					num2 = 2;
					break;
				default:
					if (false)
					{
					}
					switch (0)
					{
					default:
						goto IL_0060;
					}
					break;
				}
				IniSettings settings;
				string text;
				for (;;)
				{
					IL_0035:
					int num3;
					int count;
					switch (num2)
					{
					case 0:
					{
						IniSettings iniSettings = new IniSettings(settings.ᜁ);
						settings.Add(text, iniSettings);
						num2 = 6;
						continue;
					}
					case 1:
						goto IL_00E3;
					case 2:
						flag = true;
						num2 = 4;
						continue;
					case 3:
						goto IL_0124;
					case 4:
						goto IL_017A;
					case 5:
					{
						if (settings[text] == null)
						{
							num2 = 0;
							continue;
						}
						IniSettings iniSettings = settings[text];
						iniSettings.Clear();
						num2 = 1;
						continue;
					}
					case 6:
						goto IL_00E3;
					case 7:
					{
						if (num3 >= count)
						{
							goto IL_0137;
						}
						IniSettings iniSettings;
						iniSettings.Add(lb.Items[num3].ToString(), lb.GetSelected(num3));
						num3++;
						num2 = 3;
						continue;
					}
					case 8:
						goto IL_0124;
					}
					goto IL_0060;
					IL_00E3:
					count = lb.Items.Count;
					num3 = 0;
					num2 = 8;
					continue;
					IL_0124:
					num2 = 7;
				}
				IL_017A:
				goto IL_0182;
				IL_0060:
				text = lb.Parent.Name + HyperlinksCollectionEditor.b("\u0825", num) + lb.Name;
				settings = parentSection.Settings;
				num2 = 5;
				goto IL_0035;
			}
			catch
			{
				flag = false;
			}
			IL_0182:
			if (true)
			{
			}
			return flag;
		}

		/// <summary>
		/// Saves the contents and checked status of a control
		/// </summary>
		/// <param name="tv">The TreeView control source</param>
		/// <param name="parentSection">The parent IniSection.</param>
		/// <returns>True on success, False on failure.</returns>
		// Token: 0x06001137 RID: 4407 RVA: 0x000B9584 File Offset: 0x000B8584
		public static bool SaveItemsAndValues(TreeView tv, IniSection parentSection)
		{
			int num = 12;
			bool flag;
			try
			{
				switch (0)
				{
				default:
					for (;;)
					{
						string text = tv.Parent.Name + HyperlinksCollectionEditor.b("ا", num) + tv.Name;
						IniSettings settings = parentSection.Settings;
						int num2 = 4;
						for (;;)
						{
							IniSettings iniSettings;
							switch (num2)
							{
							case 0:
								iniSettings = new IniSettings(parentSection.ᜄ);
								settings.Add(text, iniSettings);
								num2 = 3;
								continue;
							case 1:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0085;
								default:
									goto IL_00FA;
								}
								break;
							case 2:
								goto IL_00C9;
							case 3:
								goto IL_00C9;
							case 4:
								if (settings[text] == null)
								{
									if (true)
									{
									}
									num2 = 0;
									continue;
								}
								goto IL_0085;
							}
							break;
							IL_0085:
							iniSettings = settings[text];
							iniSettings.Clear();
							num2 = 2;
							continue;
							IL_00C9:
							AppSettingsUtils.ᜀ(tv.Nodes, ref iniSettings);
							flag = true;
							num2 = 1;
						}
					}
					IL_00FA:
					if (false)
					{
					}
					break;
				}
			}
			catch
			{
				flag = false;
			}
			return flag;
		}

		/// <summary>
		/// Loads the contents and selection status of a control
		/// </summary>
		/// <param name="cbo">The ComboBox control destination</param>
		/// <param name="parentSection">The IniSection source</param>
		/// <returns>True on success, False on failure.</returns>
		// Token: 0x06001138 RID: 4408 RVA: 0x000B96B4 File Offset: 0x000B86B4
		public static bool LoadItemsAndValues(ComboBox cbo, IniSection parentSection)
		{
			int num = 10;
			bool flag;
			try
			{
				for (;;)
				{
					IL_0009:
					switch (0)
					{
					default:
						for (;;)
						{
							string text = cbo.Parent.Name + HyperlinksCollectionEditor.b("\u0825", num) + cbo.Name;
							IniSettings iniSettings = parentSection.Settings[text];
							IniSettings iniSettings2 = iniSettings[HyperlinksCollectionEditor.b("漥尧伩䄫崭", num)];
							int count = iniSettings2.Count;
							cbo.BeginUpdate();
							cbo.Items.Clear();
							int num2 = 0;
							int num3 = 1;
							for (;;)
							{
								switch (num3)
								{
								case 0:
								{
									int num4;
									if (num4 < count)
									{
										num3 = 3;
										continue;
									}
									goto IL_01AC;
								}
								case 1:
									goto IL_018B;
								case 2:
									goto IL_018B;
								case 3:
									num3 = 5;
									continue;
								case 4:
									if (num2 >= count)
									{
										num3 = 9;
										continue;
									}
									cbo.Items.Add(iniSettings2[num2].Value);
									num2++;
									num3 = 2;
									continue;
								case 5:
								{
									int num4;
									if (num4 > -2)
									{
										num3 = 6;
										continue;
									}
									goto IL_01AC;
								}
								case 6:
									if (true)
									{
									}
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0009;
									default:
									{
										if (false)
										{
										}
										int num4;
										cbo.SelectedIndex = num4;
										num3 = 7;
										continue;
									}
									}
									break;
								case 7:
									goto IL_01AC;
								case 8:
									goto IL_01C1;
								case 9:
								{
									int num4 = iniSettings[HyperlinksCollectionEditor.b("甥䴧䘩䤫䴭䐯圱倳缵嘷帹夻䘽", num)];
									num3 = 0;
									continue;
								}
								}
								break;
								IL_018B:
								num3 = 4;
								continue;
								IL_01AC:
								cbo.EndUpdate();
								flag = true;
								num3 = 8;
							}
						}
						break;
					}
				}
				IL_01C1:;
			}
			catch
			{
				flag = false;
			}
			return flag;
		}

		/// <summary>
		/// Loads the contents and selection status of a control
		/// </summary>
		/// <param name="lb">The ListBox control destination</param>
		/// <param name="parentSection">The IniSection source</param>
		/// <returns>True on success, False on failure.</returns>
		// Token: 0x06001139 RID: 4409 RVA: 0x000B98B4 File Offset: 0x000B88B4
		public static bool LoadItemsAndValues(ListBox lb, IniSection parentSection)
		{
			int num = 19;
			bool flag;
			try
			{
				switch (0)
				{
				default:
					for (;;)
					{
						string text = lb.Parent.Name + HyperlinksCollectionEditor.b("Į", num) + lb.Name;
						IniSettings iniSettings = parentSection.Settings[text];
						int count = iniSettings.Count;
						lb.Items.Clear();
						lb.BeginUpdate();
						int num2 = 0;
						int num3 = 4;
						for (;;)
						{
							switch (num3)
							{
							case 0:
								if (num2 >= count)
								{
									num3 = 2;
									continue;
								}
								for (;;)
								{
									int num4 = lb.Items.Add(iniSettings[num2].Name);
									lb.SetSelected(num4, iniSettings[num2]);
									num2++;
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										goto IL_00F7;
									}
								}
								IL_00F7:
								if (false)
								{
								}
								num3 = 1;
								continue;
							case 1:
								goto IL_0092;
							case 2:
								lb.EndUpdate();
								flag = true;
								num3 = 3;
								continue;
							case 3:
								goto IL_0120;
							case 4:
								goto IL_0092;
							}
							break;
							IL_0092:
							num3 = 0;
						}
					}
					IL_0120:
					break;
				}
			}
			catch
			{
				flag = false;
			}
			if (true)
			{
			}
			return flag;
		}

		/// <summary>
		/// Loads the contents and checked status of a control
		/// </summary>
		/// <param name="tv">The TreeView control destination</param>
		/// <param name="parentSection">The IniSection source</param>
		/// <returns>True on success, False on failure.</returns>
		// Token: 0x0600113A RID: 4410 RVA: 0x000B9A1C File Offset: 0x000B8A1C
		public static bool LoadItemsAndValues(TreeView tv, IniSection parentSection)
		{
			int num = 0;
			bool flag;
			try
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				string text = tv.Parent.Name + HyperlinksCollectionEditor.b("㈛", num) + tv.Name;
				IniSettings iniSettings = parentSection.Settings[text];
				tv.Nodes.Clear();
				tv.BeginUpdate();
				AppSettingsUtils.ᜀ(tv.Nodes, iniSettings);
				tv.EndUpdate();
				flag = true;
			}
			catch
			{
				flag = false;
			}
			if (true)
			{
			}
			return flag;
		}

		// Token: 0x0600113B RID: 4411 RVA: 0x000B9AD4 File Offset: 0x000B8AD4
		private static void ᜀ(TreeNodeCollection A_0, ref IniSettings A_1)
		{
			int num = 4;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0045;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			switch (0)
			{
			default:
			{
				IL_0045:
				IEnumerator enumerator = A_0.GetEnumerator();
				try
				{
					int num2 = 9;
					for (;;)
					{
						string text;
						switch (num2)
						{
						case 0:
							goto IL_0167;
						case 2:
						{
							TreeNode treeNode;
							text = treeNode.Tag.ToString();
							num2 = 0;
							continue;
						}
						case 3:
							goto IL_01BA;
						case 4:
						{
							IniSettings iniSettings2;
							IniSettings iniSettings = iniSettings2.Add(HyperlinksCollectionEditor.b("挟䨡䴣䨥䰧堩䤫䀭", num), new IniSettings(A_1.ᜁ));
							TreeNode treeNode;
							A_1.Add(treeNode.Text, iniSettings2, text);
							AppSettingsUtils.ᜀ(treeNode.Nodes, ref iniSettings);
							num2 = 13;
							continue;
						}
						case 5:
						{
							if (!enumerator.MoveNext())
							{
								num2 = 17;
								continue;
							}
							TreeNode treeNode = (TreeNode)enumerator.Current;
							IniSettings iniSettings2 = new IniSettings(A_1.ᜁ);
							iniSettings2.Add(HyperlinksCollectionEditor.b("挟䨡䄣䔥䌧伩䠫", num), treeNode.Checked);
							iniSettings2.Add(HyperlinksCollectionEditor.b("椟儡爣伥嬧䌩丫䈭唯", num), treeNode.IsVisible);
							iniSettings2.Add(HyperlinksCollectionEditor.b("椟伡䔣䄥䴧挩䈫䨭唯䨱", num), treeNode.ImageIndex);
							Color foreColor = treeNode.ForeColor;
							num2 = 14;
							continue;
						}
						case 6:
						{
							TreeNode treeNode;
							IniSettings iniSettings2;
							iniSettings2.Add(HyperlinksCollectionEditor.b("渟䴡䀣䌥渧䔩䈫娭", num), treeNode.NodeFont);
							num2 = 7;
							continue;
						}
						case 7:
							goto IL_01BA;
						case 8:
						{
							TreeNode treeNode;
							if (treeNode.GetNodeCount(false) > 0)
							{
								num2 = 4;
								continue;
							}
							IniSettings iniSettings2;
							A_1.Add(treeNode.Text, iniSettings2, text);
							num2 = 1;
							continue;
						}
						case 10:
							goto IL_01E2;
						case 11:
						{
							TreeNode treeNode;
							if (treeNode.NodeFont != null)
							{
								num2 = 6;
								continue;
							}
							IniSettings iniSettings2;
							iniSettings2.Add(HyperlinksCollectionEditor.b("渟䴡䀣䌥渧䔩䈫娭", num), treeNode.TreeView.Font);
							num2 = 3;
							continue;
						}
						case 12:
						{
							TreeNode treeNode;
							if (treeNode.Tag != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_0167;
						}
						case 14:
						{
							Color foreColor;
							if (!foreColor.IsEmpty)
							{
								num2 = 16;
								continue;
							}
							TreeNode treeNode;
							IniSettings iniSettings2;
							iniSettings2.Add(HyperlinksCollectionEditor.b("星䴡嘣䌥欧䔩䀫䄭䈯", num), treeNode.TreeView.ForeColor);
							num2 = 18;
							continue;
						}
						case 15:
							goto IL_0359;
						case 16:
						{
							TreeNode treeNode;
							IniSettings iniSettings2;
							iniSettings2.Add(HyperlinksCollectionEditor.b("星䴡嘣䌥欧䔩䀫䄭䈯", num), treeNode.ForeColor);
							num2 = 10;
							continue;
						}
						case 17:
							num2 = 15;
							continue;
						case 18:
							goto IL_01E2;
						}
						goto IL_00AD;
						IL_0167:
						num2 = 8;
						continue;
						IL_0191:
						num2 = 5;
						continue;
						IL_00AD:
						goto IL_0191;
						IL_01BA:
						text = "";
						num2 = 12;
						continue;
						IL_01E2:
						num2 = 11;
					}
					IL_0359:;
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
									num2 = 2;
									continue;
								}
								goto IL_03A3;
							case 1:
								goto IL_03A1;
							case 2:
								disposable.Dispose();
								num2 = 1;
								continue;
							}
							break;
						}
					}
					IL_03A1:
					IL_03A3:;
				}
				return;
			}
			}
		}

		// Token: 0x0600113C RID: 4412 RVA: 0x000B9EA4 File Offset: 0x000B8EA4
		private static void ᜀ(TreeNodeCollection A_0, IniSettings A_1)
		{
			int num = 17;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_003D;
			}
			if (false)
			{
			}
			switch (0)
			{
			default:
			{
				IL_003D:
				IEnumerator enumerator = A_1.GetEnumerator();
				try
				{
					int num2 = 8;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							IniSettings iniSettings;
							if (iniSettings[HyperlinksCollectionEditor.b("搬䈮倰吲倴縶圸强堼䜾", num)] != null)
							{
								num2 = 12;
								continue;
							}
							goto IL_01D7;
						}
						case 1:
						{
							IniSettings iniSettings;
							TreeNode treeNode;
							AppSettingsUtils.ᜀ(treeNode.Nodes, iniSettings[HyperlinksCollectionEditor.b("測䜮堰弲儴䔶尸唺", num)]);
							num2 = 14;
							continue;
						}
						case 2:
							goto IL_02FC;
						case 3:
						{
							IniSettings iniSettings;
							if (iniSettings[HyperlinksCollectionEditor.b("挬䀮唰嘲猴堶圸伺", num)] != null)
							{
								num2 = 13;
								continue;
							}
							goto IL_020D;
						}
						case 4:
							goto IL_02BA;
						case 5:
						{
							IniSettings iniSettings;
							if (iniSettings[HyperlinksCollectionEditor.b("搬尮朰娲䘴帶嬸场堼", num)])
							{
								num2 = 18;
								continue;
							}
							goto IL_00A9;
						}
						case 6:
							num2 = 2;
							continue;
						case 7:
						{
							if (!enumerator.MoveNext())
							{
								num2 = 6;
								continue;
							}
							IniSetting iniSetting = (IniSetting)enumerator.Current;
							TreeNode treeNode = A_0.Add(iniSetting.Name);
							IniSettings iniSettings = iniSetting;
							treeNode.Checked = iniSettings[HyperlinksCollectionEditor.b("測䜮吰倲帴制崸", num)];
							num2 = 5;
							continue;
						}
						case 9:
						{
							IniSettings iniSettings;
							if (iniSettings[HyperlinksCollectionEditor.b("欬䀮䌰嘲瘴堶唸吺似", num)] != null)
							{
								num2 = 15;
								continue;
							}
							goto IL_02BA;
						}
						case 10:
							goto IL_020D;
						case 11:
							goto IL_01D7;
						case 12:
						{
							IniSettings iniSettings;
							TreeNode treeNode;
							treeNode.ImageIndex = iniSettings[HyperlinksCollectionEditor.b("搬䈮倰吲倴縶圸强堼䜾", num)];
							num2 = 11;
							continue;
						}
						case 13:
						{
							IniSettings iniSettings;
							TreeNode treeNode;
							treeNode.NodeFont = iniSettings[HyperlinksCollectionEditor.b("挬䀮唰嘲猴堶圸伺", num)];
							num2 = 10;
							continue;
						}
						case 15:
						{
							IniSettings iniSettings;
							TreeNode treeNode;
							treeNode.ForeColor = iniSettings[HyperlinksCollectionEditor.b("欬䀮䌰嘲瘴堶唸吺似", num)];
							num2 = 4;
							continue;
						}
						case 16:
						{
							IniSettings iniSettings;
							if (iniSettings[HyperlinksCollectionEditor.b("測䜮堰弲儴䔶尸唺", num)] != null)
							{
								num2 = 1;
								continue;
							}
							break;
						}
						case 17:
							goto IL_00A9;
						case 18:
						{
							TreeNode treeNode;
							treeNode.EnsureVisible();
							num2 = 17;
							continue;
						}
						}
						goto IL_00A4;
						IL_00A9:
						num2 = 9;
						continue;
						IL_0152:
						num2 = 7;
						continue;
						IL_00A4:
						goto IL_0152;
						IL_01D7:
						num2 = 16;
						continue;
						IL_020D:
						num2 = 0;
						continue;
						IL_02BA:
						num2 = 3;
					}
					IL_02FC:;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						int num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								disposable.Dispose();
								num2 = 1;
								continue;
							case 1:
								goto IL_0343;
							case 2:
								if (disposable != null)
								{
									num2 = 0;
									continue;
								}
								goto IL_0345;
							}
							break;
						}
					}
					IL_0343:
					IL_0345:;
				}
				if (true)
				{
				}
				return;
			}
			}
		}

		/// <summary>
		/// Performs a one-way encryption on the data and returns the result. Useful
		/// for protected authentication credentials.
		/// </summary>
		/// <param name="str">Data to be encrypted.</param>
		// Token: 0x0600113D RID: 4413 RVA: 0x000BA21C File Offset: 0x000B921C
		public static string CalcSHA512(string str)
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
			SHA512Managed sha512Managed = new SHA512Managed();
			Encoding.Default.GetByteCount(str);
			return Convert.ToBase64String(sha512Managed.ComputeHash(Encoding.Default.GetBytes(str)));
		}

		/// <summary>
		/// Encrypts a string using the KeyString.
		/// </summary>
		/// <remarks>
		/// The encrypted data may safely be written and read from plain text ASCII files.
		/// </remarks>
		/// <param name="str">String to be encrypted.</param>
		/// <param name="keyString">Key to use when encrypting the data.</param>
		// Token: 0x0600113E RID: 4414 RVA: 0x000BA280 File Offset: 0x000B9280
		public static string Encrypt(string str, string keyString)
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
			byte[] bytes = Encoding.Default.GetBytes(str);
			SymmetricAlgorithm symmetricAlgorithm = SymmetricAlgorithm.Create(HyperlinksCollectionEditor.b("䠛氝䤟刡䠣䌥氧漩缫", num));
			symmetricAlgorithm.Padding = PaddingMode.Zeros;
			symmetricAlgorithm.Key = Encoding.Default.GetBytes(AppSettingsUtils.ᜀ(keyString, symmetricAlgorithm));
			symmetricAlgorithm.GenerateIV();
			MemoryStream memoryStream = new MemoryStream();
			CryptoStream cryptoStream = new CryptoStream(memoryStream, symmetricAlgorithm.CreateEncryptor(), CryptoStreamMode.Write);
			cryptoStream.Write(bytes, 0, bytes.Length);
			cryptoStream.FlushFinalBlock();
			string text = Convert.ToBase64String(symmetricAlgorithm.IV);
			return text.Length.ToString(HyperlinksCollectionEditor.b("䐛Ⱍ", num)) + text + Convert.ToBase64String(memoryStream.ToArray());
		}

		/// <summary>
		/// Decrypts a string previously encoded with <see cref="M:Spire.DataExport.Utils.AppSettingsUtils.Encrypt(System.String,System.String)" /> using 
		/// the given KeyString.
		/// </summary>
		/// <param name="str">
		/// Data that was previously encrypted with <see cref="M:Spire.DataExport.Utils.AppSettingsUtils.Encrypt(System.String,System.String)" />.
		/// </param>
		/// <param name="keyString">
		/// 	Key used when the data was encrypted.
		/// </param>
		// Token: 0x0600113F RID: 4415 RVA: 0x000BA36C File Offset: 0x000B936C
		public static string Decrypt(string str, string keyString)
		{
			int num = 19;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			int num2 = int.Parse(str.Substring(0, 2), NumberStyles.HexNumber);
			byte[] array = Convert.FromBase64String(str.Substring(2, num2));
			byte[] array2 = Convert.FromBase64String(str.Substring(2 + num2));
			MemoryStream memoryStream = new MemoryStream();
			SymmetricAlgorithm symmetricAlgorithm = SymmetricAlgorithm.Create(HyperlinksCollectionEditor.b("笮䌰娲䔴嬶尸缺砼氾", num));
			symmetricAlgorithm.Padding = PaddingMode.Zeros;
			symmetricAlgorithm.Key = Encoding.Default.GetBytes(AppSettingsUtils.ᜀ(keyString, symmetricAlgorithm));
			symmetricAlgorithm.IV = array;
			CryptoStream cryptoStream = new CryptoStream(memoryStream, symmetricAlgorithm.CreateDecryptor(), CryptoStreamMode.Write);
			cryptoStream.Write(array2, 0, array2.Length);
			cryptoStream.FlushFinalBlock();
			symmetricAlgorithm.Clear();
			cryptoStream.Clear();
			return Encoding.Default.GetString(memoryStream.ToArray());
		}

		// Token: 0x06001140 RID: 4416 RVA: 0x000BA468 File Offset: 0x000B9468
		private static string ᜀ(string A_0, SymmetricAlgorithm A_1)
		{
			string text;
			for (;;)
			{
				if (true)
				{
				}
				text = A_0;
				int num = Encoding.Default.GetByteCount(A_0) * 8;
				int num2 = 12;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 3;
						continue;
					case 1:
						num2 = 10;
						continue;
					case 2:
						if (A_1.LegalKeySizes[0].SkipSize > 0)
						{
							num2 = 1;
							continue;
						}
						return text;
					case 3:
						if (num > A_1.LegalKeySizes[0].MaxSize)
						{
							num2 = 7;
							continue;
						}
						num2 = 4;
						continue;
					case 4:
						if (num < A_1.LegalKeySizes[0].MinSize)
						{
							num2 = 9;
							continue;
						}
						num2 = 2;
						continue;
					case 5:
					{
						int maxCharCount = Encoding.Default.GetMaxCharCount((A_1.LegalKeySizes[0].MaxSize - num) / 8);
						text = text.PadRight(text.Length + maxCharCount, 'X');
						num2 = 11;
						continue;
					}
					case 6:
						return text;
					case 7:
						goto IL_019B;
					case 8:
						return text;
					case 9:
						text = text.PadRight(text.Length + Encoding.Default.GetMaxCharCount((A_1.LegalKeySizes[0].MinSize - num) / 8));
						num2 = 8;
						continue;
					case 10:
						if (num % A_1.LegalKeySizes[0].SkipSize != 0)
						{
							num2 = 5;
							continue;
						}
						return text;
					case 11:
						return text;
					case 12:
						if (A_1.LegalKeySizes.Length <= 0)
						{
							return text;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_019B;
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
					IL_019B:
					text = text.Substring(0, Encoding.Default.GetMaxCharCount(A_1.LegalKeySizes[0].MaxSize / 8));
					num2 = 6;
				}
			}
			return text;
		}
	}
}
