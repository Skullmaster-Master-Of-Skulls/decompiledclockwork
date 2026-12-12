using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using AutoComboBox;
using AutoComboBox.MyControls;
using MathCalc;

namespace DynamicScreens.Controls
{
	// Token: 0x02000046 RID: 70
	public partial class CalculationButton : UserControl, MyDynamicControl
	{
		// Token: 0x060003E4 RID: 996 RVA: 0x00033FA9 File Offset: 0x00032FA9
		public CalculationButton()
		{
			this.InitializeComponent();
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060003E5 RID: 997 RVA: 0x00033FD8 File Offset: 0x00032FD8
		// (set) Token: 0x060003E6 RID: 998 RVA: 0x00033FF0 File Offset: 0x00032FF0
		public int MyCid
		{
			get
			{
				return this.myCid;
			}
			set
			{
				this.myCid = value;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x060003E7 RID: 999 RVA: 0x00033FFC File Offset: 0x00032FFC
		// (set) Token: 0x060003E8 RID: 1000 RVA: 0x00034014 File Offset: 0x00033014
		public string LookupTable
		{
			get
			{
				return this.lookupTable;
			}
			set
			{
				this.lookupTable = value;
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x060003E9 RID: 1001 RVA: 0x00034020 File Offset: 0x00033020
		// (set) Token: 0x060003EA RID: 1002 RVA: 0x00034038 File Offset: 0x00033038
		public string Calculation
		{
			get
			{
				return this.calculation;
			}
			set
			{
				this.calculation = value;
			}
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x00034044 File Offset: 0x00033044
		public void SetupAutoRecalc()
		{
			List<CalcControl> list = this.ParseUniqueControls(this.calculation);
			foreach (CalcControl calcControl in list)
			{
				if (calcControl.Ctrl is ListViewEx)
				{
					ListViewEx listViewEx = (ListViewEx)calcControl.Ctrl;
					listViewEx.CalcButtonCid = this.myCid;
				}
				else if (calcControl.Ctrl is MyTextBox)
				{
					MyTextBox myTextBox = (MyTextBox)calcControl.Ctrl;
					myTextBox.CalcButtonCid = this.myCid;
				}
				else if (calcControl.Ctrl is global::AutoComboBox.AutoComboBox)
				{
					global::AutoComboBox.AutoComboBox autoComboBox = (global::AutoComboBox.AutoComboBox)calcControl.Ctrl;
					autoComboBox.CalcButtonCid = this.myCid;
				}
				else if (calcControl.Ctrl is MyDateTimePicker)
				{
					MyDateTimePicker myDateTimePicker = (MyDateTimePicker)calcControl.Ctrl;
					myDateTimePicker.CalcButtonCid = this.myCid;
				}
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x00034180 File Offset: 0x00033180
		// (set) Token: 0x060003ED RID: 1005 RVA: 0x00034198 File Offset: 0x00033198
		public override string Text
		{
			get
			{
				return base.Text;
			}
			set
			{
				base.Text = value;
				this.button1.Text = base.Text;
			}
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x000341B8 File Offset: 0x000331B8
		private Control GetParent()
		{
			Control control;
			for (control = base.Parent; control != null; control = control.Parent)
			{
				if (control.Parent == null)
				{
					break;
				}
				if (control.Parent is Form)
				{
					break;
				}
			}
			return control;
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00034214 File Offset: 0x00033214
		private Control FindControl(Control parent, int cid)
		{
			foreach (object obj in parent.Controls)
			{
				Control control = (Control)obj;
				Control control2 = this.FindControl(control, cid);
				if (control2 != null)
				{
					return control2;
				}
			}
			if (parent.Tag != null && parent.Tag is DataRow)
			{
				DataRow dataRow = (DataRow)parent.Tag;
				if (dataRow.Table.Columns.Contains("controlid"))
				{
					int num = (int)dataRow["controlid"];
					if (num == cid)
					{
						return parent;
					}
				}
			}
			return null;
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x00034314 File Offset: 0x00033314
		private void button1_Click(object sender, EventArgs e)
		{
			this.ReCalculate();
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x00034320 File Offset: 0x00033320
		public void ReCalculate()
		{
			string[] array = this.calculation.Split(new char[] { '`' });
			bool flag = false;
			DateTime? dateTime = null;
			foreach (string text in array)
			{
				if (!string.IsNullOrEmpty(text))
				{
					try
					{
						int num = text.IndexOf("=");
						string text2 = text.Substring(0, num);
						int num2;
						try
						{
							num2 = int.Parse(text2);
						}
						catch
						{
							num2 = 0;
						}
						string text3 = text.Substring(num + 1);
						bool flag2;
						if (text3.ToLower().IndexOf("lookup") == 0)
						{
							flag2 = true;
							text3 = text3.Substring(7, text3.Length - 8);
						}
						else
						{
							flag2 = false;
						}
						string text4 = "\\[(.*?)\\]";
						MatchCollection matchCollection = Regex.Matches(text3, text4);
						string text5 = text3;
						Control parent = this.GetParent();
						if (parent == null)
						{
							break;
						}
						foreach (object obj in matchCollection)
						{
							Match match = (Match)obj;
							string text6 = match.Value;
							string text7 = text6.Replace("[", "").Replace("]", "");
							int num3 = text7.IndexOf(".");
							string text9;
							int num4;
							if (num3 > 0)
							{
								string text8 = text7.Substring(0, num3);
								text9 = text7.Substring(num3 + 1);
								try
								{
									num4 = int.Parse(text8);
								}
								catch
								{
									num4 = 0;
								}
							}
							else
							{
								text9 = "";
								try
								{
									num4 = int.Parse(text7);
								}
								catch
								{
									num4 = 0;
								}
							}
							double num5 = 0.0;
							string text10 = "";
							if (num4 > 0)
							{
								Control control = this.FindControl(parent, num4);
								if (control != null)
								{
									if (control is ListView)
									{
										ListView listView = (ListView)control;
										string text11 = text9.Trim().ToLower();
										int num6 = -1;
										for (int j = 0; j < listView.Columns.Count; j++)
										{
											ColumnHeader columnHeader = listView.Columns[j];
											string text12 = columnHeader.Text.ToLower().Trim();
											int num7 = text12.IndexOf('`');
											if (num7 > 0)
											{
												text12 = text12.Substring(0, num7);
											}
											if (text12.Equals(text11))
											{
												num6 = j;
											}
										}
										if (num6 >= 0)
										{
											foreach (object obj2 in listView.Items)
											{
												ListViewItem listViewItem = (ListViewItem)obj2;
												text10 = listViewItem.SubItems[num6].Text;
												if (!string.IsNullOrEmpty(text10.Trim()))
												{
													double num8;
													if (!double.TryParse(text10, out num8))
													{
														num8 = 0.0;
													}
													num5 += num8;
												}
											}
										}
									}
									else if (control is TextBox)
									{
										TextBox textBox = (TextBox)control;
										text10 = textBox.Text.Trim();
										if (string.IsNullOrEmpty(text10.Trim()))
										{
											num5 = 0.0;
										}
										else if (!double.TryParse(text10, out num5))
										{
											num5 = 0.0;
										}
									}
									else if (control is DateTimePicker)
									{
										flag = true;
										dateTime = new DateTime?(((DateTimePicker)control).Value);
										num5 = 0.0;
									}
									else
									{
										text10 = control.Text;
										if (string.IsNullOrEmpty(text10.Trim()))
										{
											num5 = 0.0;
										}
										else if (!double.TryParse(text10, out num5))
										{
											num5 = 0.0;
										}
									}
								}
							}
							if (!flag2)
							{
								text5 = text5.Replace(text6, num5.ToString());
							}
							else
							{
								text5 = text5.Replace(text6, text10.Trim());
							}
						}
						string text13;
						if (!flag2)
						{
							mcCalc mcCalc = new mcCalc();
							text13 = mcCalc.evaluate(text5).ToString();
						}
						else
						{
							bool flag3 = (Control.ModifierKeys & Keys.Shift) == Keys.Shift;
							string[] array3 = this.lookupTable.Split(new char[] { ',' });
							string text14 = text5.ToLower().Trim().Replace("+", ".");
							text13 = "";
							foreach (string text6 in array3)
							{
								int num3 = text6.IndexOf('=');
								if (num3 > 0)
								{
									string text15 = text6.Substring(0, num3).ToLower();
									int num9 = text15.IndexOf("*");
									if (num9 >= 0)
									{
										text13 = text6.Substring(num3 + 1);
										break;
									}
									if (text15.Equals(text14))
									{
										text13 = text6.Substring(num3 + 1);
										break;
									}
								}
							}
						}
						Control control2 = this.FindControl(parent, num2);
						if (control2 != null)
						{
							bool flag4;
							if (control2.TopLevelControl != null && control2.TopLevelControl is Form)
							{
								Form form = (Form)control2.TopLevelControl;
								Control activeControl = form.ActiveControl;
								flag4 = activeControl == control2;
							}
							else
							{
								flag4 = false;
							}
							if (!flag4)
							{
								if (flag)
								{
									if (dateTime != null && dateTime.Value != DateTime.MinValue)
									{
										DateTime value = dateTime.Value;
										DateTime date = DateTime.Now.Date;
										int num10 = date.Year - value.Year;
										if (date.Month < value.Month || (date.Month == value.Month && date.Day < value.Day))
										{
											num10--;
										}
										text13 = ((num10 > 0) ? num10.ToString() : "-");
									}
									else
									{
										text13 = "-";
									}
									control2.Text = text13;
								}
								else
								{
									control2.Text = text13;
								}
								if (control2 is MyTextBox)
								{
									MyTextBox myTextBox = (MyTextBox)control2;
									if (myTextBox.IsCurrency)
									{
										myTextBox.FixCurrency();
									}
								}
							}
						}
					}
					catch (Exception ex)
					{
					}
				}
			}
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x00034B2C File Offset: 0x00033B2C
		private List<CalcControl> ParseUniqueControls(string calculation)
		{
			List<CalcControl> list = new List<CalcControl>();
			string[] array = calculation.Split(new char[] { '`' });
			foreach (string text in array)
			{
				if (!string.IsNullOrEmpty(text))
				{
					try
					{
						int num = text.IndexOf("=");
						string text2 = text.Substring(0, num);
						try
						{
							int num2 = int.Parse(text2);
						}
						catch
						{
						}
						string text3 = text.Substring(num + 1);
						string text4 = "\\[(.*?)\\]";
						MatchCollection matchCollection = Regex.Matches(text3, text4);
						Control parent = this.GetParent();
						if (parent == null)
						{
							return list;
						}
						foreach (object obj in matchCollection)
						{
							Match match = (Match)obj;
							string value = match.Value;
							string text5 = value.Replace("[", "").Replace("]", "");
							int num3 = text5.IndexOf(".");
							int num4;
							if (num3 > 0)
							{
								string text6 = text5.Substring(0, num3);
								string text7 = text5.Substring(num3 + 1);
								try
								{
									num4 = int.Parse(text6);
								}
								catch
								{
									num4 = 0;
								}
							}
							else
							{
								try
								{
									num4 = int.Parse(text5);
								}
								catch
								{
									num4 = 0;
								}
							}
							if (num4 > 0)
							{
								Control control = this.FindControl(parent, num4);
								if (control != null)
								{
									CalcControl calcControl = new CalcControl(num4, control);
									if (!CalcControl.Exists(list, calcControl))
									{
										list.Add(calcControl);
									}
								}
							}
						}
					}
					catch (Exception ex)
					{
					}
				}
			}
			return list;
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x060003F3 RID: 1011 RVA: 0x00034DC4 File Offset: 0x00033DC4
		public bool FilledIn
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x00034DD7 File Offset: 0x00033DD7
		public void FromString(string s)
		{
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x060003F5 RID: 1013 RVA: 0x00034DDC File Offset: 0x00033DDC
		public object ReportObject
		{
			get
			{
				return "";
			}
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x00034DF3 File Offset: 0x00033DF3
		public new void Refresh()
		{
			this.ReCalculate();
		}

		// Token: 0x040002C8 RID: 712
		private string calculation = "";

		// Token: 0x040002C9 RID: 713
		private int myCid;

		// Token: 0x040002CA RID: 714
		private string lookupTable = "";
	}
}
