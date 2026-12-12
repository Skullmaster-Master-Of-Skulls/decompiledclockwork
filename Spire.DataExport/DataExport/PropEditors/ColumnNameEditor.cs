using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Spire.DataExport.CollectionEditors;
using Spire.DataExport.Common;
using Spire.DataExport.ResourceMgr;
using Spire.DataExport.XLS;

namespace Spire.DataExport.PropEditors
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x02000212 RID: 530
	public class ColumnNameEditor : ListComponentEditor
	{
		// Token: 0x06000FF2 RID: 4082 RVA: 0x000ABC48 File Offset: 0x000AAC48
		public override void AdditionalSettings()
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
		}

		// Token: 0x06000FF3 RID: 4083 RVA: 0x000ABC84 File Offset: 0x000AAC84
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			int num = 9;
			switch (0)
			{
			default:
			{
				CustomItem customItem2;
				for (;;)
				{
					this.m_listBox.Items.Clear();
					int num2 = 45;
					for (;;)
					{
						CustomItem customItem;
						IEnumerator enumerator;
						switch (num2)
						{
						case 0:
							goto IL_0B36;
						case 1:
							if (customItem.CellExport.Sheets.Count > 0)
							{
								num2 = 27;
								continue;
							}
							goto IL_0603;
						case 2:
							num2 = 15;
							continue;
						case 3:
							if (customItem.CellExport.Sheets != null)
							{
								num2 = 14;
								continue;
							}
							goto IL_0364;
						case 4:
							customItem2 = customItem;
							num2 = 53;
							continue;
						case 5:
						{
							int num3;
							customItem2.ExportSource = customItem.CellExport.Sheets[num3].DataSource;
							customItem2.DataTable = customItem.CellExport.Sheets[num3].DataTable;
							customItem2.Command = customItem.CellExport.Sheets[num3].SQLCommand;
							customItem2.ListView = customItem.CellExport.Sheets[num3].ListView;
							num2 = 17;
							continue;
						}
						case 6:
							goto IL_0947;
						case 7:
							num2 = 8;
							continue;
						case 8:
							if (context.Instance is CustomItem)
							{
								num2 = 40;
								continue;
							}
							return value;
						case 9:
							goto IL_01F8;
						case 10:
						{
							ExportSource exportSource;
							switch (exportSource)
							{
							case ExportSource.SqlCommand:
								goto IL_0924;
							case ExportSource.DataTable:
								num2 = 46;
								continue;
							case ExportSource.ListView:
								num2 = 30;
								continue;
							default:
								num2 = 34;
								continue;
							}
							break;
						}
						case 11:
							goto IL_0225;
						case 12:
							goto IL_05E0;
						case 13:
							if (customItem2.Command.Connection.State != ConnectionState.Open)
							{
								num2 = 41;
								continue;
							}
							goto IL_0225;
						case 14:
							num2 = 26;
							continue;
						case 15:
							if (customItem.CellExport.Sheets != null)
							{
								num2 = 42;
								continue;
							}
							goto IL_0603;
						case 16:
							if (provider != null)
							{
								num2 = 36;
								continue;
							}
							return value;
						case 17:
							goto IL_0715;
						case 18:
						{
							if (customItem2 == null)
							{
								num2 = 29;
								continue;
							}
							ExportSource exportSource = customItem2.ExportSource;
							num2 = 10;
							continue;
						}
						case 19:
							goto IL_0715;
						case 20:
							value = this.m_listBox.SelectedItem.ToString();
							num2 = 37;
							continue;
						case 21:
						{
							customItem2 = new ChartSeries();
							int num3 = (customItem as ChartSeries).CellExport.ᜁ((customItem as ChartSeries).DataRangeSheet);
							num2 = 43;
							continue;
						}
						case 22:
							if (customItem is ChartSeries)
							{
								num2 = 21;
								continue;
							}
							goto IL_05E0;
						case 23:
							this.m_edSvc.DropDownControl(this.m_listBox);
							num2 = 35;
							continue;
						case 24:
							if (customItem2.Command == null)
							{
								num2 = 6;
								continue;
							}
							num2 = 31;
							continue;
						case 25:
							try
							{
								num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_08D6;
									case 1:
									{
										if (!enumerator.MoveNext())
										{
											num2 = 3;
											continue;
										}
										DataColumn dataColumn = (DataColumn)enumerator.Current;
										this.m_listBox.Items.Add(dataColumn.ColumnName);
										num2 = 4;
										continue;
									}
									case 3:
										num2 = 0;
										continue;
									}
									IL_08B0:
									num2 = 1;
									continue;
									goto IL_08B0;
								}
								IL_08D6:
								goto IL_094C;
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
											goto IL_0923;
										case 1:
											goto IL_0921;
										case 2:
											disposable.Dispose();
											num2 = 1;
											continue;
										}
										break;
									}
								}
								IL_0921:
								IL_0923:;
							}
							goto IL_0924;
						case 26:
							if (customItem.CellExport.Sheets.Count > 0)
							{
								num2 = 5;
								continue;
							}
							goto IL_0364;
						case 27:
						{
							int num3;
							customItem2.ExportSource = customItem.CellExport.Sheets[num3].DataSource;
							customItem2.DataTable = customItem.CellExport.Sheets[num3].DataTable;
							customItem2.Command = customItem.CellExport.Sheets[num3].SQLCommand;
							customItem2.ListView = customItem.CellExport.Sheets[num3].ListView;
							num2 = 12;
							continue;
						}
						case 28:
						{
							int num3;
							if (num3 >= 0)
							{
								num2 = 38;
								continue;
							}
							goto IL_0715;
						}
						case 29:
							return value;
						case 30:
						{
							if (customItem2.ListView == null)
							{
								num2 = 9;
								continue;
							}
							IEnumerator enumerator2 = customItem2.ListView.Columns.GetEnumerator();
							num2 = 32;
							continue;
						}
						case 31:
							if (customItem2.Command.CommandText.Length == 0)
							{
								num2 = 33;
								continue;
							}
							goto IL_0337;
						case 32:
							try
							{
								num2 = 4;
								for (;;)
								{
									switch (num2)
									{
									case 0:
									{
										IEnumerator enumerator2;
										if (!enumerator2.MoveNext())
										{
											num2 = 3;
											continue;
										}
										ColumnHeader columnHeader = (ColumnHeader)enumerator2.Current;
										this.m_listBox.Items.Add(columnHeader.Text);
										num2 = 1;
										continue;
									}
									case 2:
										goto IL_056F;
									case 3:
										num2 = 2;
										continue;
									}
									IL_0549:
									num2 = 0;
									continue;
									goto IL_0549;
								}
								IL_056F:
								goto IL_094C;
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
											goto IL_05BC;
										case 2:
											goto IL_05BA;
										}
										break;
									}
								}
								IL_05BA:
								IL_05BC:;
							}
							goto IL_05BD;
						case 33:
							goto IL_07EB;
						case 34:
							num2 = 39;
							continue;
						case 35:
							if (this.m_listBox.SelectedIndex >= 0)
							{
								num2 = 20;
								continue;
							}
							return value;
						case 36:
							num2 = 47;
							continue;
						case 37:
							goto IL_03FA;
						case 38:
							num2 = 3;
							continue;
						case 39:
							goto IL_094C;
						case 40:
						{
							int num3 = 0;
							customItem2 = null;
							customItem = context.Instance as CustomItem;
							num2 = 55;
							continue;
						}
						case 41:
							customItem2.Command.Connection.Open();
							num2 = 11;
							continue;
						case 42:
							num2 = 1;
							continue;
						case 43:
						{
							int num3;
							if (num3 >= 0)
							{
								num2 = 2;
								continue;
							}
							goto IL_05E0;
						}
						case 44:
							goto IL_05E0;
						case 45:
							if (context != null)
							{
								num2 = 51;
								continue;
							}
							return value;
						case 46:
							if (customItem2.DataTable == null)
							{
								num2 = 0;
								continue;
							}
							goto IL_05BD;
						case 47:
							if (context.Instance != null)
							{
								num2 = 7;
								continue;
							}
							return value;
						case 48:
							if (this.m_edSvc != null)
							{
								num2 = 23;
								continue;
							}
							return value;
						case 49:
							if (customItem is Chart)
							{
								num2 = 52;
								continue;
							}
							goto IL_0715;
						case 50:
							if (customItem2.Command.Connection == null)
							{
								num2 = 54;
								continue;
							}
							num2 = 13;
							continue;
						case 51:
							num2 = 16;
							continue;
						case 52:
						{
							customItem2 = new Chart();
							int num3 = customItem.CellExport.ᜁ((customItem as Chart).DataRangeSheet);
							if (true)
							{
							}
							num2 = 28;
							continue;
						}
						case 53:
							goto IL_01FD;
						case 54:
							goto IL_035F;
						case 55:
							if (customItem is CellFormat)
							{
								num2 = 4;
								continue;
							}
							goto IL_01FD;
						}
						break;
						IL_01FD:
						num2 = 49;
						continue;
						IL_0337:
						num2 = 50;
						continue;
						try
						{
							IL_0225:
							lock (this)
							{
								IDataReader dataReader = customItem2.Command.ExecuteReader(CommandBehavior.SchemaOnly);
								try
								{
									for (;;)
									{
										int num4 = 0;
										num2 = 3;
										for (;;)
										{
											switch (num2)
											{
											case 0:
												goto IL_0294;
											case 1:
												num2 = 4;
												continue;
											case 2:
												if (num4 >= dataReader.FieldCount)
												{
													num2 = 1;
													continue;
												}
												this.m_listBox.Items.Add(dataReader.GetName(num4));
												num4++;
												num2 = 0;
												continue;
											case 3:
												goto IL_0294;
											case 4:
												goto IL_02BB;
											}
											break;
											IL_0294:
											num2 = 2;
										}
									}
									IL_02BB:;
								}
								finally
								{
									num2 = 1;
									for (;;)
									{
										switch (num2)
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
												break;
											}
											dataReader.Dispose();
											num2 = 2;
											continue;
										case 2:
											goto IL_0314;
										}
										if (dataReader == null)
										{
											break;
										}
										num2 = 0;
									}
									IL_0314:;
								}
							}
							goto IL_094C;
						}
						finally
						{
							customItem2.Command.Connection.Close();
						}
						goto IL_0337;
						IL_0364:
						customItem2.ExportSource = customItem.CellExport.DataSource;
						customItem2.DataTable = customItem.CellExport.DataTable;
						customItem2.Command = customItem.CellExport.SQLCommand;
						customItem2.ListView = customItem.CellExport.ListView;
						num2 = 19;
						continue;
						IL_05BD:
						enumerator = customItem2.DataTable.Columns.GetEnumerator();
						num2 = 25;
						continue;
						IL_05E0:
						num2 = 18;
						continue;
						IL_0603:
						customItem2.ExportSource = customItem.CellExport.DataSource;
						customItem2.DataTable = customItem.CellExport.DataTable;
						customItem2.Command = customItem.CellExport.SQLCommand;
						customItem2.ListView = customItem.CellExport.ListView;
						num2 = 44;
						continue;
						IL_0715:
						num2 = 22;
						continue;
						IL_0924:
						num2 = 24;
						continue;
						IL_094C:
						this.m_edSvc = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
						num2 = 48;
					}
				}
				IL_01F8:
				throw new Exception(string.Format(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("搤唦丨堪爬欮倰䜲吴搶嘸为似尾⑀ق⡄㝆㵈㉊", num)), spr\u2059.ᜀ(customItem2.ExportSource)));
				IL_035F:
				throw new Exception(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("搤唦丨堪爬氮帰帲場嘶圸强縼倾⽀ⵂ⁄⑆㵈≊≌ⅎ", num)));
				IL_03FA:
				return value;
				IL_07EB:
				throw new Exception(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("搤唦丨堪爬氮帰帲場嘶圸强椼娾㥀㝂D⩆㥈㽊㑌", num)));
				IL_0947:
				throw new Exception(string.Format(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("搤唦丨堪爬欮倰䜲吴搶嘸为似尾⑀ق⡄㝆㵈㉊", num)), spr\u2059.ᜀ(customItem2.ExportSource)));
				IL_0B36:
				throw new Exception(string.Format(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("搤唦丨堪爬欮倰䜲吴搶嘸为似尾⑀ق⡄㝆㵈㉊", num)), spr\u2059.ᜀ(customItem2.ExportSource)));
			}
			}
		}
	}
}
