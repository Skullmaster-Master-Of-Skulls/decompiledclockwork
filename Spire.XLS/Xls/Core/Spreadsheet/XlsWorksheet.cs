using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using Spire.Xls.Calculation;
using Spire.Xls.Collections;
using Spire.Xls.Core.Interfaces;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Parser.Biff_Records.Formula;
using Spire.Xls.Core.Spreadsheet.Charts;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Security;
using Spire.Xls.Core.Spreadsheet.Shapes;
using Spire.Xls.Core.Spreadsheet.Tables;

namespace Spire.Xls.Core.Spreadsheet
{
	// Token: 0x0200004D RID: 77
	public class XlsWorksheet : XlsWorksheetBase, spr\u252A, spr\u1D46, ICloneParent, IInternalWorksheet
	{
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000549 RID: 1353 RVA: 0x0002AFE0 File Offset: 0x00029FE0
		// (remove) Token: 0x0600054A RID: 1354 RVA: 0x0002B074 File Offset: 0x0002A074
		public event XlsRange.CellValueChangedEventHandler CellValueChanged
		{
			add
			{
				for (;;)
				{
					IL_0042:
					XlsRange.CellValueChangedEventHandler cellValueChangedEventHandler = this.ᜇ;
					int num = 1;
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
							if (true)
							{
							}
							XlsRange.CellValueChangedEventHandler cellValueChangedEventHandler2;
							switch (num)
							{
							case 0:
								if (cellValueChangedEventHandler == cellValueChangedEventHandler2)
								{
									goto IL_007C;
								}
								goto IL_0053;
							case 1:
								goto IL_0053;
							case 2:
								return;
							}
							goto IL_0042;
							IL_0053:
							cellValueChangedEventHandler2 = cellValueChangedEventHandler;
							XlsRange.CellValueChangedEventHandler cellValueChangedEventHandler3 = (XlsRange.CellValueChangedEventHandler)Delegate.Combine(cellValueChangedEventHandler2, value);
							cellValueChangedEventHandler = Interlocked.CompareExchange<XlsRange.CellValueChangedEventHandler>(ref this.ᜇ, cellValueChangedEventHandler3, cellValueChangedEventHandler2);
							num = 0;
							continue;
						}
						}
						IL_007C:
						num = 2;
					}
				}
			}
			remove
			{
				for (;;)
				{
					IL_0042:
					XlsRange.CellValueChangedEventHandler cellValueChangedEventHandler = this.ᜇ;
					int num = 0;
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
							if (true)
							{
							}
							XlsRange.CellValueChangedEventHandler cellValueChangedEventHandler2;
							switch (num)
							{
							case 0:
								goto IL_0053;
							case 1:
								return;
							case 2:
								if (cellValueChangedEventHandler == cellValueChangedEventHandler2)
								{
									goto IL_007C;
								}
								goto IL_0053;
							}
							goto IL_0042;
							IL_0053:
							cellValueChangedEventHandler2 = cellValueChangedEventHandler;
							XlsRange.CellValueChangedEventHandler cellValueChangedEventHandler3 = (XlsRange.CellValueChangedEventHandler)Delegate.Remove(cellValueChangedEventHandler2, value);
							cellValueChangedEventHandler = Interlocked.CompareExchange<XlsRange.CellValueChangedEventHandler>(ref this.ᜇ, cellValueChangedEventHandler3, cellValueChangedEventHandler2);
							num = 2;
							continue;
						}
						}
						IL_007C:
						num = 1;
					}
				}
			}
		}

		/// <summary>
		/// Event raised when missing function is occured.
		/// </summary>
		// Token: 0x14000003 RID: 3
		// (add) Token: 0x0600054B RID: 1355 RVA: 0x0002B108 File Offset: 0x0002A108
		// (remove) Token: 0x0600054C RID: 1356 RVA: 0x0002B19C File Offset: 0x0002A19C
		public event XlsWorksheet.ErrorFunctionEventHandler MissingFunction
		{
			add
			{
				for (;;)
				{
					IL_003A:
					XlsWorksheet.ErrorFunctionEventHandler errorFunctionEventHandler = this.ᜋ;
					int num = 0;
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
							XlsWorksheet.ErrorFunctionEventHandler errorFunctionEventHandler2;
							switch (num)
							{
							case 0:
								goto IL_004B;
							case 1:
								return;
							case 2:
								if (errorFunctionEventHandler == errorFunctionEventHandler2)
								{
									goto IL_0074;
								}
								goto IL_004B;
							}
							goto IL_003A;
							IL_004B:
							errorFunctionEventHandler2 = errorFunctionEventHandler;
							XlsWorksheet.ErrorFunctionEventHandler errorFunctionEventHandler3 = (XlsWorksheet.ErrorFunctionEventHandler)Delegate.Combine(errorFunctionEventHandler2, value);
							errorFunctionEventHandler = Interlocked.CompareExchange<XlsWorksheet.ErrorFunctionEventHandler>(ref this.ᜋ, errorFunctionEventHandler3, errorFunctionEventHandler2);
							num = 2;
							continue;
						}
						}
						IL_0074:
						if (true)
						{
						}
						num = 1;
					}
				}
			}
			remove
			{
				for (;;)
				{
					IL_003A:
					XlsWorksheet.ErrorFunctionEventHandler errorFunctionEventHandler = this.ᜋ;
					int num = 0;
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
							XlsWorksheet.ErrorFunctionEventHandler errorFunctionEventHandler2;
							switch (num)
							{
							case 0:
								goto IL_004B;
							case 1:
								return;
							case 2:
								if (errorFunctionEventHandler == errorFunctionEventHandler2)
								{
									goto IL_0074;
								}
								goto IL_004B;
							}
							goto IL_003A;
							IL_004B:
							errorFunctionEventHandler2 = errorFunctionEventHandler;
							XlsWorksheet.ErrorFunctionEventHandler errorFunctionEventHandler3 = (XlsWorksheet.ErrorFunctionEventHandler)Delegate.Remove(errorFunctionEventHandler2, value);
							errorFunctionEventHandler = Interlocked.CompareExchange<XlsWorksheet.ErrorFunctionEventHandler>(ref this.ᜋ, errorFunctionEventHandler3, errorFunctionEventHandler2);
							num = 2;
							continue;
						}
						}
						IL_0074:
						if (true)
						{
						}
						num = 1;
					}
				}
			}
		}

		/// <summary>
		/// Returns or sets the a Formula Engine object.
		/// </summary>
		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x0600054D RID: 1357 RVA: 0x0002B230 File Offset: 0x0002A230
		// (set) Token: 0x0600054E RID: 1358 RVA: 0x0002B274 File Offset: 0x0002A274
		public FormulaEngine FormulaEngine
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
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜈ = value;
			}
		}

		/// <summary>
		/// Gets a value indicating whether this instance has sheet calculation.
		/// </summary>
		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x0600054F RID: 1359 RVA: 0x0002B2B8 File Offset: 0x0002A2B8
		public bool HasSheetCalculation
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
				return this.ᜉ;
			}
		}

		/// <summary>
		/// Enables calculation support.
		/// </summary>
		/// <param name="enabled"></param>
		// Token: 0x06000550 RID: 1360 RVA: 0x0002B2FC File Offset: 0x0002A2FC
		public void EnableSheetEnvalution(bool enabled)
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
				if (!enabled)
				{
					this.ᜑ();
					return;
				}
				if (true)
				{
				}
				break;
			}
			this.\u1713();
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x0002B34C File Offset: 0x0002A34C
		internal void \u1713()
		{
			int num = 17;
			switch (0)
			{
			default:
			{
				int num2 = 5;
				for (;;)
				{
					IEnumerator enumerator;
					Hashtable hashtable;
					Hashtable hashtable2;
					switch (num2)
					{
					case 0:
						try
						{
							num2 = 2;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_010D;
								case 1:
								{
									if (!enumerator.MoveNext())
									{
										num2 = 3;
										continue;
									}
									IWorksheet worksheet = (IWorksheet)enumerator.Current;
									worksheet.FormulaEngine.ᜀ.ᜀ(hashtable);
									num2 = 4;
									continue;
								}
								case 3:
									num2 = 0;
									continue;
								}
								IL_00E7:
								num2 = 1;
								continue;
								goto IL_00E7;
							}
							IL_010D:
							goto IL_02D5;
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
										goto IL_015A;
									case 2:
										goto IL_0158;
									}
									break;
								}
							}
							IL_0158:
							IL_015A:;
						}
						goto Block_3;
						IL_02D5:
						this.ᜉ = true;
						num2 = 6;
						continue;
					case 1:
						if (hashtable2 != null)
						{
							num2 = 8;
							continue;
						}
						goto IL_02B2;
					case 2:
						goto IL_0611;
					case 3:
						goto IL_042F;
					case 4:
						try
						{
							num2 = 3;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									num2 = 2;
									continue;
								case 1:
									goto IL_03D3;
								case 2:
									goto IL_03E1;
								case 4:
								{
									IEnumerator enumerator2;
									if (!enumerator2.MoveNext())
									{
										num2 = 0;
										continue;
									}
									string text = (string)enumerator2.Current;
									hashtable.Add(text.ToUpper(CultureInfo.InvariantCulture), hashtable2[text]);
									num2 = 1;
									continue;
								}
								}
								goto IL_0363;
								IL_0381:
								num2 = 4;
								continue;
								IL_0363:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									IL_03D3:
									goto IL_0381;
								default:
									if (false)
									{
									}
									goto IL_0381;
								}
							}
							IL_03E1:
							goto IL_02B2;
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
											num2 = 1;
											continue;
										}
										goto IL_042E;
									case 1:
										disposable2.Dispose();
										num2 = 2;
										continue;
									case 2:
										goto IL_042C;
									}
									break;
								}
							}
							IL_042C:
							IL_042E:;
						}
						goto Block_6;
					case 6:
						return;
					case 7:
						goto IL_015B;
					case 8:
					{
						IEnumerator enumerator2 = hashtable2.Keys.GetEnumerator();
						if (true)
						{
						}
						num2 = 4;
						continue;
					}
					}
					if (this.FormulaEngine == null)
					{
						num2 = 2;
						continue;
					}
					break;
					IL_02B2:
					enumerator = base.ParentWorkbook.Worksheets.GetEnumerator();
					num2 = 0;
					continue;
					Block_3:
					IEnumerator enumerator3;
					int num3;
					string text2;
					try
					{
						IL_015B:
						num2 = 0;
						for (;;)
						{
							IWorksheet worksheet2;
							switch (num2)
							{
							case 1:
								goto IL_01AF;
							case 2:
								num2 = 3;
								continue;
							case 3:
								goto IL_0264;
							case 4:
								if (worksheet2.FormulaEngine == null)
								{
									num2 = 7;
									continue;
								}
								goto IL_01AF;
							case 6:
								if (!enumerator3.MoveNext())
								{
									num2 = 2;
									continue;
								}
								worksheet2 = (IWorksheet)enumerator3.Current;
								num2 = 4;
								continue;
							case 7:
								worksheet2.FormulaEngine = new FormulaEngine(worksheet2);
								num2 = 1;
								continue;
							}
							IL_018F:
							num2 = 6;
							continue;
							goto IL_018F;
							IL_01AF:
							this.FormulaEngine.ᜀ.ᜀ(worksheet2.Name, worksheet2, num3);
							worksheet2.FormulaEngine.ᜀ.ᜁ(new spr\u21C1(this.ᜀ));
							text2 = text2 + worksheet2.Name + RecordTableEnumerator.b("晆", num);
							num2 = 5;
						}
						IL_0264:
						goto IL_0314;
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
										num2 = 1;
										continue;
									}
									goto IL_02B1;
								case 1:
									disposable3.Dispose();
									num2 = 2;
									continue;
								case 2:
									goto IL_02AF;
								}
								break;
							}
						}
						IL_02AF:
						IL_02B1:;
					}
					goto IL_02B2;
					IL_0314:
					hashtable2 = new Hashtable();
					IEnumerator enumerator4 = base.ParentWorkbook.Names.GetEnumerator();
					num2 = 3;
					continue;
					Block_6:
					try
					{
						IL_042F:
						num2 = 5;
						for (;;)
						{
							INamedRange namedRange;
							switch (num2)
							{
							case 0:
								goto IL_05C3;
							case 1:
								if (!enumerator4.MoveNext())
								{
									num2 = 3;
									continue;
								}
								namedRange = (INamedRange)enumerator4.Current;
								num2 = 4;
								continue;
							case 2:
								hashtable2.Add((namedRange.Scope + RecordTableEnumerator.b("晆", num) + namedRange.Name).ToUpper(), namedRange.Value.Replace(RecordTableEnumerator.b("恆", num), ""));
								num2 = 7;
								continue;
							case 3:
								num2 = 0;
								continue;
							case 4:
								if (namedRange.Scope.Length > 0)
								{
									num2 = 8;
									continue;
								}
								goto IL_0575;
							case 8:
								num2 = 9;
								continue;
							case 9:
								if (text2.IndexOf(RecordTableEnumerator.b("晆", num) + namedRange.Scope + RecordTableEnumerator.b("晆", num)) > -1)
								{
									num2 = 2;
									continue;
								}
								goto IL_0575;
							}
							IL_04B6:
							num2 = 1;
							continue;
							goto IL_04B6;
							IL_0575:
							hashtable2.Add(namedRange.Name.ToUpper(), namedRange.Value.Replace(RecordTableEnumerator.b("恆", num), ""));
							num2 = 6;
						}
						IL_05C3:
						goto IL_02ED;
					}
					finally
					{
						for (;;)
						{
							IDisposable disposable4 = enumerator4 as IDisposable;
							num2 = 1;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_060E;
								case 1:
									if (disposable4 != null)
									{
										num2 = 2;
										continue;
									}
									goto IL_0610;
								case 2:
									disposable4.Dispose();
									num2 = 0;
									continue;
								}
								break;
							}
						}
						IL_060E:
						IL_0610:;
					}
					goto IL_0611;
					IL_02ED:
					hashtable = new Hashtable();
					num2 = 1;
					continue;
					IL_0611:
					this.FormulaEngine = new FormulaEngine(this);
					this.FormulaEngine.ᜀ.ᜍ(true);
					num3 = FormulaEngine.ᜁ();
					text2 = RecordTableEnumerator.b("晆", num);
					enumerator3 = base.ParentWorkbook.Worksheets.GetEnumerator();
					num2 = 7;
				}
				return;
			}
			}
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x0002BA24 File Offset: 0x0002AA24
		private new void ᜀ(object A_0, spr\u2623 A_1)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					XlsWorksheet.ErrorFunctionEventArgs e = new XlsWorksheet.ErrorFunctionEventArgs();
					e.FunctionName = A_1.ᜁ();
					e.CellRange = A_1.ᜀ();
					this.ᜋ(this, e);
					num = 3;
					continue;
				}
				case 2:
					if (this.FormulaEngine == null)
					{
						return;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0037;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num = 0;
						continue;
					}
					break;
				case 3:
					return;
				case 4:
					goto IL_0037;
				}
				if (this.ᜋ != null)
				{
					num = 4;
					continue;
				}
				break;
				IL_0037:
				num = 2;
			}
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x0002BAEC File Offset: 0x0002AAEC
		internal void ᜑ()
		{
			int num = 7;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					IEnumerator enumerator = base.ParentWorkbook.Worksheets.GetEnumerator();
					num = 3;
					continue;
				}
				case 1:
					if (base.ParentWorkbook != null)
					{
						num = 6;
						continue;
					}
					return;
				case 2:
					num = 1;
					continue;
				case 3:
					try
					{
						num = 0;
						for (;;)
						{
							IWorksheet worksheet;
							switch (num)
							{
							case 1:
							{
								IEnumerator enumerator;
								if (!enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								worksheet = (IWorksheet)enumerator.Current;
								num = 6;
								continue;
							}
							case 2:
								worksheet.FormulaEngine.ᜀ.ᜀ(new spr\u21C1(this.ᜀ));
								worksheet.FormulaEngine.Dispose();
								num = 5;
								continue;
							case 3:
								num = 4;
								continue;
							case 4:
								goto IL_01BB;
							case 5:
								goto IL_0199;
							case 6:
								if (worksheet.FormulaEngine != null)
								{
									num = 2;
									continue;
								}
								goto IL_0199;
							}
							IL_0122:
							num = 1;
							continue;
							goto IL_0122;
							IL_0199:
							worksheet.FormulaEngine = null;
							num = 7;
						}
						IL_01BB:
						goto IL_00A4;
					}
					finally
					{
						for (;;)
						{
							IEnumerator enumerator;
							IDisposable disposable = enumerator as IDisposable;
							num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									disposable.Dispose();
									num = 1;
									continue;
								case 1:
									goto IL_01FE;
								case 2:
									if (disposable != null)
									{
										num = 0;
										continue;
									}
									goto IL_0200;
								}
								break;
							}
						}
						IL_01FE:
						IL_0200:;
					}
					return;
					IL_00A4:
					this.ᜉ = false;
					num = 4;
					continue;
				case 4:
					return;
				case 5:
					if (base.ParentWorkbook.Worksheets != null)
					{
						num = 0;
						continue;
					}
					return;
				case 6:
					goto IL_00A2;
				case 7:
					if (true)
					{
					}
					break;
				}
				if (this.FormulaEngine == null)
				{
					break;
				}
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
					continue;
				}
				IL_00A2:
				num = 5;
			}
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x0002BD0C File Offset: 0x0002AD0C
		public object GetCaculateValue(int row, int col)
		{
			IXLSRange ixlsrange;
			for (;;)
			{
				ixlsrange = this[row, col];
				if (!ixlsrange.HasFormula)
				{
					goto IL_0048;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0027;
				}
			}
			IL_0027:
			if (true)
			{
			}
			if (false)
			{
			}
			return ixlsrange.Formula;
			IL_0048:
			return ixlsrange.Value;
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x0002BD68 File Offset: 0x0002AD68
		public void SetCaculateValue(object value, int row, int col)
		{
			int num = 2;
			for (;;)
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
					switch (num)
					{
					case 0:
						this.SetValue(row, col, value.ToString());
						goto IL_005B;
					case 1:
						return;
					}
					if (value != null)
					{
						num = 0;
						continue;
					}
					return;
				}
				IL_005B:
				num = 1;
			}
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x0002BDE4 File Offset: 0x0002ADE4
		internal void ᜯ()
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

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000557 RID: 1367 RVA: 0x0002BE20 File Offset: 0x0002AE20
		// (remove) Token: 0x06000558 RID: 1368 RVA: 0x0002BEB8 File Offset: 0x0002AEB8
		public event ValueChangedEventHandler CaculateValueChanged
		{
			add
			{
				for (;;)
				{
					ValueChangedEventHandler valueChangedEventHandler = this.ᜌ;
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
						num = 0;
						break;
					}
					for (;;)
					{
						ValueChangedEventHandler valueChangedEventHandler2;
						switch (num)
						{
						case 0:
							goto IL_0049;
						case 1:
							if (valueChangedEventHandler == valueChangedEventHandler2)
							{
								num = 2;
								continue;
							}
							goto IL_0049;
						case 2:
							return;
						}
						break;
						IL_0049:
						valueChangedEventHandler2 = valueChangedEventHandler;
						ValueChangedEventHandler valueChangedEventHandler3 = (ValueChangedEventHandler)Delegate.Combine(valueChangedEventHandler2, value);
						valueChangedEventHandler = Interlocked.CompareExchange<ValueChangedEventHandler>(ref this.ᜌ, valueChangedEventHandler3, valueChangedEventHandler2);
						num = 1;
					}
				}
			}
			remove
			{
				if (true)
				{
				}
				for (;;)
				{
					ValueChangedEventHandler valueChangedEventHandler = this.ᜌ;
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
						ValueChangedEventHandler valueChangedEventHandler2;
						switch (num)
						{
						case 0:
							goto IL_0049;
						case 1:
							return;
						case 2:
							if (valueChangedEventHandler == valueChangedEventHandler2)
							{
								num = 1;
								continue;
							}
							goto IL_0049;
						}
						break;
						IL_0049:
						valueChangedEventHandler2 = valueChangedEventHandler;
						ValueChangedEventHandler valueChangedEventHandler3 = (ValueChangedEventHandler)Delegate.Remove(valueChangedEventHandler2, value);
						valueChangedEventHandler = Interlocked.CompareExchange<ValueChangedEventHandler>(ref this.ᜌ, valueChangedEventHandler3, valueChangedEventHandler2);
						num = 2;
					}
				}
			}
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x0002BF4C File Offset: 0x0002AF4C
		public void OnCaculateValueChanged(int row, int col, string value)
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
						return;
					case 2:
					{
						ValueChangedEventArgs e = new ValueChangedEventArgs(row, col, value);
						this.ᜌ(this, e);
						goto IL_0060;
					}
					}
					if (this.ᜌ != null)
					{
						num = 2;
						continue;
					}
					return;
				}
				IL_0060:
				if (true)
				{
				}
				num = 0;
			}
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x0002BFD8 File Offset: 0x0002AFD8
		static XlsWorksheet()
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
			XlsWorksheet.ᜍ = new TBIFFRecord[]
			{
				TBIFFRecord.AutoFilter,
				TBIFFRecord.AutoFilterInfo,
				TBIFFRecord.FilterMode
			};
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x0002C038 File Offset: 0x0002B038
		internal XlsWorksheet(spr\u1DF5 A_0, object A_1)
			: base(A_0, A_1)
		{
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x0002C0A0 File Offset: 0x0002B0A0
		internal XlsWorksheet(spr\u1DF5 A_0, object A_1, sprἛ A_2, ExcelParseOptions A_3, bool A_4, Dictionary<int, int> A_5, IDecryptor A_6)
			: base(A_0, A_1, A_2, A_3, A_4, A_5, A_6)
		{
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x0002C114 File Offset: 0x0002B114
		protected override void InitializeCollections()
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
			base.InitializeCollections();
			this.\u171E = new XlsName.NameIndexChangedEventHandler(this.ᜀ);
			spr\u2158 spr_u = (spr\u2158)base.ReservedHandle;
			this.ᜏ = new XlsCellRecordCollection(spr_u, this);
			this.\u1712 = new PageSetup(spr_u, this);
			this.\u1718 = new spr\u25EF(spr_u, this);
			this.ᜠ = new AutoFiltersCollection(spr_u, this);
			this.ᜪ = new WorksheetConditionalFormats(spr_u, this);
			this.ᜮ = new spr\u2622(base.AppImplementation, this);
			this.ᜐ = new spr\u216E[this.m_book.MaxColumnCount + 2];
			this.\u173D = base.AppImplementation.ᜣ();
			base.Index = this.m_book.Worksheets.Count;
			this.\u1716 = new List<spr\u21A4>();
			this.DefaultColumnWidth = spr_u.\u1713();
			this.DefaultRowHeight = spr_u.\u1718();
			this.StandardHeightFlag = spr_u.ᜰ();
			this.AttachEvents();
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x0002C23C File Offset: 0x0002B23C
		protected void ClearAll()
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
			this.ClearAll(WorksheetCopyType.CopyAll);
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x0002C284 File Offset: 0x0002B284
		internal override void ClearAll(WorksheetCopyType flags)
		{
			for (;;)
			{
				this.ᜏ.Clear();
				this.\u1716.Clear();
				int num = 11;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00A3;
					case 1:
						this.ᜢ.Clear();
						num = 5;
						continue;
					case 2:
						if (this.ᜠ != null)
						{
							num = 8;
							continue;
						}
						goto IL_0080;
					case 3:
						if (this.ᜫ != null)
						{
							goto IL_0141;
						}
						return;
					case 4:
						if (this.ᜢ != null)
						{
							num = 1;
							continue;
						}
						goto IL_012E;
					case 5:
						goto IL_012E;
					case 6:
						goto IL_0080;
					case 7:
						this.\u1718.ᜂ();
						num = 0;
						continue;
					case 8:
						this.ᜠ.Clear();
						num = 6;
						continue;
					case 9:
						return;
					case 10:
						this.ᜫ.Clear();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0141;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num = 9;
							continue;
						}
						break;
					case 11:
						if ((flags & WorksheetCopyType.CopyNames) != WorksheetCopyType.None)
						{
							num = 7;
							continue;
						}
						goto IL_00A3;
					}
					break;
					IL_0080:
					num = 4;
					continue;
					IL_00A3:
					base.ClearAll(flags);
					num = 2;
					continue;
					IL_012E:
					num = 3;
					continue;
					IL_0141:
					num = 10;
				}
			}
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x0002C400 File Offset: 0x0002B400
		protected void CopyNames(XlsWorksheet basedOn, Dictionary<string, string> hashNewSheetNames, Dictionary<int, int> hashNewNameIndexes, Dictionary<int, int> hashExternSheetIndexes)
		{
			int num = 4;
			switch (0)
			{
			default:
			{
				int num2 = 3;
				for (;;)
				{
					IXLSRange refersToRange;
					XlsName xlsName;
					sprឦ sprឦ;
					int index;
					int num3;
					sprឦ sprឦ2;
					int num5;
					int num6;
					switch (num2)
					{
					case 0:
						if (refersToRange == null)
						{
							num2 = 5;
							continue;
						}
						num2 = 9;
						continue;
					case 1:
						goto IL_00F8;
					case 2:
						hashNewSheetNames = new Dictionary<string, string>();
						hashNewSheetNames.Add(base.Name, basedOn.Name);
						num2 = 7;
						continue;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_031B;
						default:
							if (false)
							{
							}
							goto IL_03CE;
						}
						break;
					case 5:
						num2 = 22;
						continue;
					case 6:
					{
						sprῚ sprῚ = (sprῚ)xlsName.Record.Clone();
						sprᤗ.ᜀ(sprῚ, xlsName.Workbook, hashNewSheetNames, hashExternSheetIndexes, this.m_book);
						INamedRange namedRange = sprឦ.ᜀ(sprῚ);
						hashNewNameIndexes[index] = namedRange.Index;
						num2 = 4;
						continue;
					}
					case 7:
						goto IL_02D8;
					case 8:
						goto IL_00F8;
					case 9:
						if (refersToRange.Worksheet == basedOn)
						{
							num2 = 20;
							continue;
						}
						goto IL_03CE;
					case 10:
						goto IL_02B2;
					case 11:
						if (hashNewSheetNames == null)
						{
							num2 = 2;
							continue;
						}
						goto IL_02D8;
					case 12:
						goto IL_03CE;
					case 13:
						goto IL_02B2;
					case 14:
						if (!xlsName.IsLocal)
						{
							if (true)
							{
							}
							num2 = 23;
							continue;
						}
						goto IL_03CE;
					case 15:
						if (num3 < 0)
						{
							num2 = 21;
							continue;
						}
						this.\u1718[num3].Delete();
						num3--;
						num2 = 1;
						continue;
					case 16:
						try
						{
							num2 = 1;
							for (;;)
							{
								switch (num2)
								{
								case 0:
								{
									int num4;
									xlsName = (XlsName)sprឦ2.ᜁ(num4);
									INamedRange namedRange = sprឦ.ᜀ(xlsName, this, hashExternSheetIndexes, hashNewSheetNames);
									hashNewNameIndexes[num4] = namedRange.Index;
									num2 = 4;
									continue;
								}
								case 2:
									goto IL_0241;
								case 3:
								{
									Dictionary<int, object>.KeyCollection.Enumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num2 = 6;
										continue;
									}
									int num4 = enumerator.Current;
									num2 = 5;
									continue;
								}
								case 5:
								{
									int num4;
									if (!hashNewNameIndexes.ContainsKey(num4))
									{
										num2 = 0;
										continue;
									}
									break;
								}
								case 6:
									num2 = 2;
									continue;
								}
								IL_0212:
								num2 = 3;
								continue;
								goto IL_0212;
							}
							IL_0241:
							return;
						}
						finally
						{
							Dictionary<int, object>.KeyCollection.Enumerator enumerator;
							((IDisposable)enumerator).Dispose();
						}
						goto IL_0254;
					case 17:
						if (num5 >= num6)
						{
							num2 = 19;
							continue;
						}
						xlsName = (XlsName)sprឦ2.ᜁ(num5);
						num2 = 14;
						continue;
					case 18:
						goto IL_0098;
					case 19:
					{
						Dictionary<int, object> dictionary = basedOn.ᜉ();
						Dictionary<int, object>.KeyCollection.Enumerator enumerator = dictionary.Keys.GetEnumerator();
						num2 = 16;
						continue;
					}
					case 20:
					{
						INamedRange namedRange = sprឦ.ᜀ(xlsName, this, hashExternSheetIndexes, hashNewSheetNames);
						hashNewNameIndexes[index] = namedRange.Index;
						num2 = 12;
						continue;
					}
					case 21:
						num2 = 11;
						continue;
					case 22:
						if (!sprឦ.ᜄ(xlsName.Name))
						{
							num2 = 6;
							continue;
						}
						goto IL_03CE;
					case 23:
						goto IL_0254;
					}
					if (basedOn == null)
					{
						num2 = 18;
						continue;
					}
					num3 = this.\u1718.Count - 1;
					num2 = 8;
					continue;
					IL_00F8:
					num2 = 15;
					continue;
					IL_0254:
					refersToRange = xlsName.RefersToRange;
					index = xlsName.Index;
					num2 = 0;
					continue;
					IL_02B2:
					num2 = 17;
					continue;
					IL_031B:
					num2 = 10;
					continue;
					IL_02D8:
					this.\u1718.ᜀ(basedOn.\u1718, hashNewSheetNames, hashNewNameIndexes, NamesMergeOptionsType.MakeLocal, hashExternSheetIndexes);
					sprឦ2 = basedOn.Workbook.Names as sprឦ;
					sprឦ = base.Workbook.Names as sprឦ;
					num5 = 0;
					num6 = sprឦ2.ᜊ();
					goto IL_031B;
					IL_03CE:
					num5++;
					num2 = 13;
				}
				IL_0098:
				throw new ArgumentNullException(RecordTableEnumerator.b("堹崻䴽┿♁\u0b43⡅", num));
			}
			}
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x0002C870 File Offset: 0x0002B870
		private Dictionary<int, object> ᜉ()
		{
			switch (0)
			{
			default:
			{
				if (true)
				{
				}
				Dictionary<int, object> dictionary;
				for (;;)
				{
					spr\u223C spr_u223C = this.ᜏ.Table.ᜄ();
					dictionary = new Dictionary<int, object>();
					int num = this.m_iFirstRow;
					int num2 = 4;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0062;
							default:
								goto IL_00EB;
							}
							break;
						case 1:
							goto IL_0064;
						case 2:
						{
							sprᱧ sprᱧ;
							if (sprᱧ != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_0064;
						}
						case 3:
						{
							sprᱧ sprᱧ;
							sprᱧ.ᜀ(dictionary);
							num2 = 1;
							continue;
						}
						case 4:
							goto IL_0062;
						case 5:
							goto IL_00B4;
						case 6:
						{
							if (num > this.m_iLastRow)
							{
								num2 = 0;
								continue;
							}
							sprᱧ sprᱧ = spr_u223C.ᜁ(num);
							num2 = 2;
							continue;
						}
						}
						break;
						IL_0064:
						num++;
						num2 = 5;
						continue;
						IL_00B4:
						num2 = 6;
						continue;
						IL_0062:
						goto IL_00B4;
					}
				}
				IL_00EB:
				if (false)
				{
				}
				return dictionary;
			}
			}
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x0002C974 File Offset: 0x0002B974
		protected void CopyRowHeight(XlsWorksheet sourceSheet, Dictionary<int, int> hashExtFormatIndexes)
		{
			int num = 10;
			if (sourceSheet == null)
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
					break;
				}
				if (true)
				{
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("㌿ⵁㅃ㑅⭇⽉Ὃ♍㕏㝑⁓", num));
			}
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x0002C9D4 File Offset: 0x0002B9D4
		protected void CopyConditionalFormats(XlsWorksheet sourceSheet)
		{
			int num = 5;
			if (sourceSheet == null)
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
					break;
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("䠺刼䨾㍀⁂⁄ᑆⅈ⹊⡌㭎", num));
			}
			if (true)
			{
			}
			sourceSheet.\u171A();
			this.ᜪ.CopyFrom(sourceSheet.ᜪ);
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x0002CA48 File Offset: 0x0002BA48
		protected void CopyAutoFilters(XlsWorksheet sourceSheet)
		{
			int num = 8;
			switch (0)
			{
			default:
			{
				int num2 = 3;
				for (;;)
				{
					List<BiffRecordRaw> u171B;
					switch (num2)
					{
					case 0:
					{
						List<BiffRecordRaw> list = this.AutoFilterRecords;
						int num3 = 0;
						int count = u171B.Count;
						num2 = 9;
						continue;
					}
					case 1:
						goto IL_011E;
					case 2:
						if (true)
						{
						}
						this.ᜠ = sourceSheet.ᜠ.Clone(this);
						num2 = 4;
						continue;
					case 4:
						return;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00D9;
						default:
						{
							if (false)
							{
							}
							int num3;
							int count;
							if (num3 >= count)
							{
								num2 = 1;
								continue;
							}
							List<BiffRecordRaw> list;
							list.Add((BiffRecordRaw)spr\u1CD3.ᜀ(u171B[num3]));
							num3++;
							num2 = 6;
							continue;
						}
						}
						break;
					case 6:
						goto IL_0066;
					case 7:
						goto IL_00D9;
					case 8:
						goto IL_0061;
					case 9:
						goto IL_0066;
					case 10:
						if (sourceSheet.\u171B != null)
						{
							num2 = 2;
							continue;
						}
						return;
					}
					if (sourceSheet == null)
					{
						num2 = 8;
						continue;
					}
					u171B = sourceSheet.\u171B;
					num2 = 7;
					continue;
					IL_0066:
					num2 = 5;
					continue;
					IL_00D9:
					if (u171B != null)
					{
						num2 = 0;
						continue;
					}
					IL_011E:
					num2 = 10;
				}
				IL_0061:
				throw new ArgumentNullException(RecordTableEnumerator.b("䴽⼿㝁㙃╅ⵇ᥉\u244b⭍㕏♑", num));
			}
			}
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x0002CBC8 File Offset: 0x0002BBC8
		protected void CopyDataValidations(XlsWorksheet sourceSheet)
		{
			int num = 12;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					return;
				case 2:
				{
					XlsDataValidationTable xlsDataValidationTable;
					if (xlsDataValidationTable != null)
					{
						num2 = 3;
						continue;
					}
					return;
				}
				case 3:
				{
					XlsDataValidationTable xlsDataValidationTable;
					this.ᜟ = (XlsDataValidationTable)xlsDataValidationTable.Clone(this);
					num2 = 1;
					continue;
				}
				case 4:
					goto IL_005C;
				}
				if (sourceSheet == null)
				{
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005C;
					default:
						if (false)
						{
						}
						num2 = 4;
						break;
					}
				}
				else
				{
					XlsDataValidationTable xlsDataValidationTable = sourceSheet.ᜟ;
					num2 = 2;
				}
			}
			IL_005C:
			throw new ArgumentNullException(RecordTableEnumerator.b("ㅁ⭃㍅㩇⥉⥋ᵍ㡏㝑ㅓ≕", num));
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x0002CC8C File Offset: 0x0002BC8C
		protected void CopyColumnWidth(XlsWorksheet sourceSheet, Dictionary<int, int> hashExtFormatIndexes)
		{
			int num = 13;
			switch (0)
			{
			default:
			{
				int num2 = 17;
				for (;;)
				{
					int num3;
					int num5;
					int num6;
					double num7;
					int num9;
					switch (num2)
					{
					case 0:
						num2 = 1;
						continue;
					case 1:
					{
						if (num3 < 0)
						{
							num2 = 9;
							continue;
						}
						spr\u216E spr_u216E;
						spr_u216E.ᜅ((ushort)num3);
						num2 = 20;
						continue;
					}
					case 2:
					{
						int defaultXFIndex;
						int num4;
						if (hashExtFormatIndexes.TryGetValue(defaultXFIndex, out num4))
						{
							num2 = 18;
							continue;
						}
						return;
					}
					case 3:
						goto IL_025F;
					case 4:
						num2 = 23;
						continue;
					case 5:
						goto IL_01D4;
					case 6:
					{
						spr\u216E spr_u216E;
						if (spr_u216E != null)
						{
							num2 = 4;
							continue;
						}
						goto IL_025F;
					}
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01E9;
						default:
						{
							if (false)
							{
							}
							int defaultXFIndex = sourceSheet.ParentWorkbook.DefaultXFIndex;
							num2 = 2;
							continue;
						}
						}
						break;
					case 8:
						goto IL_025F;
					case 9:
					{
						spr\u216E spr_u216E;
						spr_u216E.ᜉ();
						int columnWidthPixels = sourceSheet.GetColumnWidthPixels(num5);
						this.SetColumnWidthInPixels(num5, columnWidthPixels);
						num3 = (int)spr_u216E.ᜉ();
						num2 = 3;
						continue;
					}
					case 10:
						goto IL_02B7;
					case 11:
					{
						if (num5 >= num6)
						{
							goto IL_01E9;
						}
						spr\u216E spr_u216E = this.ᜐ[num5];
						num2 = 6;
						continue;
					}
					case 12:
						return;
					case 13:
						goto IL_025F;
					case 14:
					{
						int num4;
						List<int> list = this.ᜀ(this.ᜐ, num4);
						num2 = 10;
						continue;
					}
					case 15:
					{
						if (num7 < 0.0)
						{
							num2 = 19;
							continue;
						}
						spr\u216E spr_u216E;
						spr_u216E.ᜅ((ushort)((double)spr_u216E.ᜉ() * num7));
						num2 = 8;
						continue;
					}
					case 16:
						if (hashExtFormatIndexes != null)
						{
							num2 = 7;
							continue;
						}
						return;
					case 18:
					{
						List<int> list = null;
						num2 = 22;
						continue;
					}
					case 19:
					{
						if (true)
						{
						}
						spr\u216E spr_u216E;
						int num8 = (int)spr_u216E.ᜉ();
						int columnWidthPixels2 = sourceSheet.GetColumnWidthPixels(num5);
						this.SetColumnWidthInPixels(num5, columnWidthPixels2);
						num7 = (double)spr_u216E.ᜉ() / (double)num8;
						num2 = 13;
						continue;
					}
					case 20:
						goto IL_025F;
					case 21:
						goto IL_01D4;
					case 22:
					{
						int defaultXFIndex;
						int num4;
						if (num4 != defaultXFIndex)
						{
							num2 = 14;
							continue;
						}
						goto IL_02B7;
					}
					case 23:
					{
						List<int> list;
						if (this.ᜀ(list, ref num9, num5))
						{
							num2 = 0;
							continue;
						}
						num2 = 15;
						continue;
					}
					case 24:
						goto IL_009C;
					}
					if (sourceSheet == null)
					{
						num2 = 24;
						continue;
					}
					spr\u216E[] array = spr\u1CD3.ᜀ(sourceSheet.ᜐ);
					int num10 = Math.Min(array.Length, this.ᜐ.Length);
					Array.Copy(array, this.ᜐ, num10);
					this.ᜀ(this.ᜐ, sourceSheet, hashExtFormatIndexes);
					num2 = 16;
					continue;
					IL_01D4:
					num2 = 11;
					continue;
					IL_01E9:
					num2 = 12;
					continue;
					IL_025F:
					num5++;
					num2 = 21;
					continue;
					IL_02B7:
					num7 = -1.0;
					num3 = -1;
					num9 = 0;
					num5 = 1;
					num6 = this.ᜐ.Length;
					num2 = 5;
				}
				IL_009C:
				throw new ArgumentNullException(RecordTableEnumerator.b("あ⩄㉆㭈⡊⡌ᱎ㥐㙒ご⍖", num));
			}
			}
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x0002D018 File Offset: 0x0002C018
		private new bool ᜀ(List<int> A_0, ref int A_1, int A_2)
		{
			int num = 11;
			for (;;)
			{
				int count;
				switch (num)
				{
				case 0:
					goto IL_00D0;
				case 1:
				{
					if (A_1 >= count)
					{
						num = 10;
						continue;
					}
					int num2 = A_0[A_1];
					num = 3;
					continue;
				}
				case 2:
					return false;
				case 3:
					goto IL_00D0;
				case 4:
					return true;
				case 5:
				{
					int num2;
					if (num2 < A_2)
					{
						A_1++;
						num = 1;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return false;
					default:
						if (false)
						{
						}
						num = 12;
						continue;
					}
					break;
				}
				case 6:
				{
					int num2;
					if (num2 == A_2)
					{
						num = 4;
						continue;
					}
					return false;
				}
				case 7:
					return false;
				case 8:
					return false;
				case 9:
				{
					if (A_1 >= count)
					{
						num = 8;
						continue;
					}
					if (true)
					{
					}
					int num2 = A_0[A_1];
					num = 0;
					continue;
				}
				case 10:
					return false;
				case 12:
					num = 6;
					continue;
				case 13:
					if (count == 0)
					{
						num = 7;
						continue;
					}
					num = 9;
					continue;
				}
				if (A_0 == null)
				{
					num = 2;
					continue;
				}
				count = A_0.Count;
				num = 13;
				continue;
				IL_00D0:
				num = 5;
			}
			return false;
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x0002D17C File Offset: 0x0002C17C
		private new void ᜀ(ICollection A_0, XlsWorksheet A_1, Dictionary<int, int> A_2)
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
			this.ᜀ(A_0, A_1, A_2, true);
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x0002D1C4 File Offset: 0x0002C1C4
		private new void ᜀ(ICollection A_0, XlsWorksheet A_1, Dictionary<int, int> A_2, bool A_3)
		{
			int num = 6;
			switch (0)
			{
			default:
			{
				if (true)
				{
				}
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (A_1.Workbook == base.Workbook)
						{
							num2 = 2;
							continue;
						}
						XlsWorkbook parentWorkbook = A_1.ParentWorkbook;
						int defaultXFIndex = this.m_book.DefaultXFIndex;
						IEnumerator enumerator = A_0.GetEnumerator();
						num2 = 4;
						continue;
					}
					case 1:
						goto IL_005E;
					case 2:
						goto IL_01FC;
					case 4:
						goto IL_0224;
					}
					if (A_0 == null)
					{
						num2 = 1;
					}
					else
					{
						num2 = 0;
					}
				}
				IL_005E:
				throw new ArgumentNullException(RecordTableEnumerator.b("弻儽ⰿ⹁⅃╅㱇⍉⍋⁍", num));
				IL_01FC:
				return;
				IL_0224:
				try
				{
					num2 = 6;
					for (;;)
					{
						spr\u2502 spr_u;
						int num3;
						switch (num2)
						{
						case 0:
							if (spr_u != null)
							{
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0168;
								default:
									if (false)
									{
									}
									num2 = 9;
									continue;
								}
							}
							break;
						case 1:
							num2 = 2;
							continue;
						case 2:
						{
							int defaultXFIndex;
							if (num3 == defaultXFIndex)
							{
								num2 = 3;
								continue;
							}
							break;
						}
						case 3:
							goto IL_011F;
						case 5:
							if (!A_3)
							{
								num2 = 1;
								continue;
							}
							goto IL_011F;
						case 7:
						{
							IEnumerator enumerator;
							if (!enumerator.MoveNext())
							{
								num2 = 8;
								continue;
							}
							spr_u = (spr\u2502)enumerator.Current;
							num2 = 0;
							continue;
						}
						case 8:
							goto IL_0168;
						case 9:
							num3 = (int)spr_u.ᜃ();
							num3 = A_2[num3];
							num2 = 5;
							continue;
						case 10:
							goto IL_0174;
						}
						IL_00A3:
						num2 = 7;
						continue;
						goto IL_00A3;
						IL_011F:
						spr_u.ᜁ((ushort)num3);
						num2 = 4;
						continue;
						IL_0168:
						num2 = 10;
					}
					IL_0174:
					return;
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
									num2 = 2;
									continue;
								}
								goto IL_01C0;
							case 1:
								goto IL_01BE;
							case 2:
								disposable.Dispose();
								num2 = 1;
								continue;
							}
							break;
						}
					}
					IL_01BE:
					IL_01C0:;
				}
				return;
			}
			}
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x0002D418 File Offset: 0x0002C418
		private new void ᜀ(ICollection A_0, int[] A_1)
		{
			int num = 15;
			switch (0)
			{
			default:
			{
				int num2 = 2;
				for (;;)
				{
					IEnumerator enumerator;
					switch (num2)
					{
					case 0:
						try
						{
							num2 = 4;
							for (;;)
							{
								spr\u2502 spr_u;
								switch (num2)
								{
								case 0:
									goto IL_00C0;
								case 1:
									goto IL_010B;
								case 3:
									if (!enumerator.MoveNext())
									{
										num2 = 5;
										continue;
									}
									spr_u = (spr\u2502)enumerator.Current;
									num2 = 6;
									continue;
								case 5:
									num2 = 1;
									continue;
								case 6:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_00C0;
									default:
										if (false)
										{
										}
										if (spr_u != null)
										{
											num2 = 0;
											continue;
										}
										break;
									}
									break;
								}
								goto IL_0081;
								IL_00C0:
								int num3 = (int)spr_u.ᜃ();
								num3 = A_1[num3];
								spr_u.ᜁ((ushort)num3);
								num2 = 2;
								continue;
								IL_00C2:
								num2 = 3;
								continue;
								IL_0081:
								goto IL_00C2;
							}
							IL_010B:
							return;
						}
						finally
						{
							for (;;)
							{
								if (true)
								{
								}
								IDisposable disposable = enumerator as IDisposable;
								num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										disposable.Dispose();
										num2 = 1;
										continue;
									case 1:
										goto IL_0157;
									case 2:
										if (disposable != null)
										{
											num2 = 0;
											continue;
										}
										goto IL_0159;
									}
									break;
								}
							}
							IL_0157:
							IL_0159:;
						}
						goto IL_015A;
					case 1:
						goto IL_0044;
					}
					if (A_0 == null)
					{
						num2 = 1;
						continue;
					}
					IL_015A:
					enumerator = A_0.GetEnumerator();
					num2 = 0;
				}
				IL_0044:
				throw new ArgumentNullException(RecordTableEnumerator.b("♄⡆╈❊⡌ⱎ═㩒㩔㥖", num));
			}
			}
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x0002D5BC File Offset: 0x0002C5BC
		private new List<int> ᜀ(spr\u216E[] A_0, int A_1)
		{
			int num = 3;
			switch (0)
			{
			default:
			{
				int num2 = 4;
				List<int> list;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						return list;
					case 1:
						if (num3 > this.m_book.MaxColumnCount)
						{
							num2 = 0;
							continue;
						}
						num2 = 3;
						continue;
					case 2:
					{
						spr\u216E spr_u216E = (spr\u216E)spr\u175E.ᜀ(TBIFFRecord.ColumnInfo);
						spr\u216E spr_u216E2 = spr_u216E;
						ushort num4;
						spr_u216E.ᜀ(num4 = (ushort)(num3 - 1));
						spr_u216E2.ᜄ(num4);
						spr_u216E.ᜃ((ushort)A_1);
						A_0[num3] = spr_u216E;
						list.Add(num3);
						num2 = 5;
						continue;
					}
					case 3:
						if (A_0[num3] == null)
						{
							num2 = 2;
							continue;
						}
						goto IL_005E;
					case 5:
						goto IL_005E;
					case 6:
						goto IL_00CB;
					case 7:
						goto IL_00CB;
					case 8:
						goto IL_005C;
					}
					if (A_0 == null)
					{
						num2 = 8;
						continue;
					}
					list = new List<int>();
					num3 = 1;
					num2 = 6;
					continue;
					IL_005E:
					num3++;
					num2 = 7;
					continue;
					IL_00CB:
					num2 = 1;
				}
				IL_005C:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return list;
				default:
					if (false)
					{
					}
					throw new ArgumentNullException(RecordTableEnumerator.b("娸吺儼䨾ⱀⵂ㙄", num));
				}
				break;
			}
			}
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x0002D718 File Offset: 0x0002C718
		protected void CopyMerges(XlsWorksheet sourceSheet)
		{
			int num = 3;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					spr\u1FBC spr_u1FBC;
					if (spr_u1FBC != null)
					{
						num2 = 4;
						continue;
					}
					return;
				}
				case 1:
					return;
				case 2:
					goto IL_0054;
				case 4:
				{
					spr\u1FBC spr_u1FBC;
					this.\u1714 = (spr\u1FBC)spr\u1CD3.ᜀ(spr_u1FBC, this);
					if (true)
					{
					}
					num2 = 1;
					continue;
				}
				}
				if (sourceSheet == null)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0054;
					default:
						if (false)
						{
						}
						num2 = 2;
						break;
					}
				}
				else
				{
					spr\u1FBC spr_u1FBC = sourceSheet.MergeCells;
					num2 = 0;
				}
			}
			IL_0054:
			throw new ArgumentNullException(RecordTableEnumerator.b("䨸吺䠼䴾≀♂ᙄ⽆ⱈ⹊㥌", num));
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x0002D7DC File Offset: 0x0002C7DC
		protected void AttachEvents()
		{
			int num = 12;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 1;
					continue;
				case 1:
					if (this.m_book.Loading)
					{
						num2 = 2;
						continue;
					}
					goto IL_00A4;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005B;
					default:
						goto IL_007B;
					}
					break;
				}
				goto IL_0029;
				IL_005B:
				num2 = 0;
				continue;
				IL_0029:
				if (true)
				{
				}
				if (!this.m_book.Styles.Contains(RecordTableEnumerator.b("\u0c41⭃㑅╇⭉⁋", num)))
				{
					goto IL_005B;
				}
				goto IL_00A4;
			}
			IL_007B:
			if (false)
			{
			}
			return;
			IL_00A4:
			(this.m_book.Styles[RecordTableEnumerator.b("\u0c41⭃㑅╇⭉⁋", num)].Font as FontWrapper).AfterChangeEvent += this.ᜀ;
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x0002D8C8 File Offset: 0x0002C8C8
		protected void DetachEvents()
		{
			int num = 1;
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
						(this.m_book.Styles[RecordTableEnumerator.b("礶嘸䤺值帾ⵀ", num)].Font as FontWrapper).AfterChangeEvent -= this.ᜀ;
						num2 = 1;
						continue;
					case 1:
						return;
					}
					break;
				}
				if (true)
				{
				}
				if (!this.m_book.Styles.Contains(RecordTableEnumerator.b("礶嘸䤺值帾ⵀ", num)))
				{
					break;
				}
				num2 = 0;
			}
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x0002D998 File Offset: 0x0002C998
		protected override void OnDispose()
		{
			if (true)
			{
			}
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					if (this.ᜏ != null)
					{
						num = 7;
						continue;
					}
					goto IL_00C6;
				case 2:
					goto IL_00C6;
				case 4:
					if (!this.m_bIsDisposed)
					{
						num = 6;
						continue;
					}
					goto IL_00C6;
				case 5:
					num = 4;
					continue;
				case 6:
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
				case 7:
					this.ᜏ.Dispose();
					this.ᜏ = null;
					num = 2;
					continue;
				}
				if (!this.m_bIsDisposed)
				{
					num = 5;
					continue;
				}
				break;
				IL_00C6:
				this.ᝈ = null;
				this.ᝇ = null;
				base.OnDispose();
				this.DetachEvents();
				num = 0;
			}
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x0002DA94 File Offset: 0x0002CA94
		protected void CopyPageSetup(XlsWorksheet sourceSheet)
		{
			int num = 19;
			if (sourceSheet == null)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					throw new ArgumentNullException(RecordTableEnumerator.b("㩈⑊㡌㵎㉐㙒\u0654㽖㱘㹚⥜", num));
				}
			}
			this.\u1712 = sourceSheet.\u1712.Clone(this);
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0002DB04 File Offset: 0x0002CB04
		protected int ImportExtendedFormat(int iXFIndex, XlsWorkbook basedOn, Dictionary<int, int> hashExtFormatIndexes)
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
			return this.m_book.InnerExtFormats.ᜀ(basedOn.InnerExtFormats.ᜁ(iXFIndex), hashExtFormatIndexes);
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x0002DB5C File Offset: 0x0002CB5C
		protected internal override void UpdateStyleIndexes(int[] styleIndexes)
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
			this.ᜀ(this.ᜐ, styleIndexes);
			this.ᜏ.UpdateExtendedFormatIndex(styleIndexes);
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000573 RID: 1395 RVA: 0x0002DBB0 File Offset: 0x0002CBB0
		internal spr\u1FBC MergeCells
		{
			get
			{
				for (;;)
				{
					base.ParseData();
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
								goto IL_0081;
							default:
								if (true)
								{
								}
								if (false)
								{
								}
								this.\u1714 = new spr\u1FBC((spr\u2158)base.ReservedHandle, this);
								num = 2;
								continue;
							}
							break;
						case 1:
							if (this.\u1714 == null)
							{
								num = 0;
								continue;
							}
							goto IL_0083;
						case 2:
							goto IL_0081;
						}
						break;
					}
				}
				IL_0081:
				IL_0083:
				return this.\u1714;
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000574 RID: 1396 RVA: 0x0002DC48 File Offset: 0x0002CC48
		internal spr\u216E[] ColumnInformation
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
				base.ParseData();
				return this.ᜐ;
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000575 RID: 1397 RVA: 0x0002DC90 File Offset: 0x0002CC90
		// (set) Token: 0x06000576 RID: 1398 RVA: 0x0002DCE8 File Offset: 0x0002CCE8
		public int VerticalSplit
		{
			get
			{
				base.ParseData();
				if (this.\u1717 == null)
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
						return 0;
					}
				}
				return this.\u1717.ᜃ();
			}
			set
			{
				for (;;)
				{
					base.ParseData();
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0070;
							default:
								if (false)
								{
								}
								this.CreateEmptyPane();
								num = 1;
								continue;
							}
							break;
						case 1:
							goto IL_0070;
						case 2:
							if (this.\u1717 == null)
							{
								num = 0;
								continue;
							}
							goto IL_0072;
						}
						break;
					}
				}
				IL_0070:
				IL_0072:
				this.\u1717.ᜀ((int)((ushort)value));
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000577 RID: 1399 RVA: 0x0002DD74 File Offset: 0x0002CD74
		// (set) Token: 0x06000578 RID: 1400 RVA: 0x0002DDCC File Offset: 0x0002CDCC
		public int HorizontalSplit
		{
			get
			{
				base.ParseData();
				if (this.\u1717 == null)
				{
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						return 0;
					}
				}
				return this.\u1717.ᜄ();
			}
			set
			{
				for (;;)
				{
					base.ParseData();
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (true)
							{
							}
							if (this.\u1717 == null)
							{
								num = 1;
								continue;
							}
							goto IL_0072;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0070;
							default:
								if (false)
								{
								}
								this.CreateEmptyPane();
								num = 2;
								continue;
							}
							break;
						case 2:
							goto IL_0070;
						}
						break;
					}
				}
				IL_0070:
				IL_0072:
				this.\u1717.ᜁ((int)((ushort)value));
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000579 RID: 1401 RVA: 0x0002DE58 File Offset: 0x0002CE58
		// (set) Token: 0x0600057A RID: 1402 RVA: 0x0002DEB0 File Offset: 0x0002CEB0
		public int FirstVisibleRow
		{
			get
			{
				base.ParseData();
				if (this.\u1717 == null)
				{
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						return 0;
					}
				}
				return this.\u1717.ᜀ();
			}
			set
			{
				for (;;)
				{
					base.ParseData();
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (true)
							{
							}
							if (this.\u1717 == null)
							{
								num = 1;
								continue;
							}
							goto IL_0072;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0070;
							default:
								if (false)
								{
								}
								this.CreateEmptyPane();
								num = 2;
								continue;
							}
							break;
						case 2:
							goto IL_0070;
						}
						break;
					}
				}
				IL_0070:
				IL_0072:
				this.\u1717.ᜂ((int)((ushort)value));
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x0002DF3C File Offset: 0x0002CF3C
		// (set) Token: 0x0600057C RID: 1404 RVA: 0x0002DF94 File Offset: 0x0002CF94
		public int FirstVisibleColumn
		{
			get
			{
				base.ParseData();
				if (this.\u1717 == null)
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
						return 0;
					}
				}
				return this.\u1717.ᜅ();
			}
			set
			{
				for (;;)
				{
					base.ParseData();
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
								goto IL_0068;
							default:
								if (false)
								{
								}
								this.CreateEmptyPane();
								num = 2;
								continue;
							}
							break;
						case 1:
							if (this.\u1717 == null)
							{
								num = 0;
								continue;
							}
							goto IL_0072;
						case 2:
							goto IL_0068;
						}
						break;
					}
				}
				IL_0068:
				if (true)
				{
				}
				IL_0072:
				this.\u1717.ᜃ((int)((ushort)value));
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x0002E020 File Offset: 0x0002D020
		protected internal IXLSRange PrintArea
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
				return this.AllocatedRange;
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x0600057E RID: 1406 RVA: 0x0002E064 File Offset: 0x0002D064
		public int SelectionCount
		{
			get
			{
				int num;
				for (;;)
				{
					base.ParseData();
					num = 1;
					if (true)
					{
					}
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (this.\u1717 != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_00B5;
						case 1:
							if (this.\u1717.ᜄ() != 0)
							{
								num2 = 6;
								continue;
							}
							goto IL_00B5;
						case 2:
							goto IL_0052;
						case 3:
							goto IL_00B5;
						case 4:
							if (this.\u1717.ᜃ() != 0)
							{
								num2 = 7;
								continue;
							}
							goto IL_0052;
						case 5:
							IL_0050:
							num2 = 4;
							continue;
						case 6:
							num *= 2;
							num2 = 3;
							continue;
						case 7:
							num *= 2;
							num2 = 2;
							continue;
						}
						break;
						IL_00B5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0050;
						default:
							goto IL_00CB;
						}
						IL_0052:
						num2 = 1;
					}
				}
				IL_00CB:
				if (false)
				{
				}
				return num;
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x0600057F RID: 1407 RVA: 0x0002E150 File Offset: 0x0002D150
		public XlsDataValidationTable DVTable
		{
			get
			{
				for (;;)
				{
					base.ParseData();
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (this.ᜟ == null)
							{
								num = 2;
								continue;
							}
							goto IL_0076;
						case 1:
							goto IL_0074;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0074;
							default:
								if (false)
								{
								}
								this.ᜟ = new XlsDataValidationTable(base.ReservedHandle, this);
								num = 1;
								continue;
							}
							break;
						}
						break;
					}
				}
				IL_0074:
				IL_0076:
				if (true)
				{
				}
				return this.ᜟ;
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000580 RID: 1408 RVA: 0x0002E1E4 File Offset: 0x0002D1E4
		public IAutoFilters AutoFilters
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
				base.ParseData();
				return this.ᜠ;
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000581 RID: 1409 RVA: 0x0002E22C File Offset: 0x0002D22C
		protected internal XlsHyperLinksCollection InnerHyperLinks
		{
			get
			{
				for (;;)
				{
					base.ParseData();
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (this.ᜢ == null)
							{
								if (true)
								{
								}
								num = 2;
								continue;
							}
							goto IL_0083;
						case 1:
							goto IL_0081;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0081;
							default:
								if (false)
								{
								}
								this.ᜢ = new HyperLinksCollection((spr\u2158)base.ReservedHandle, this);
								num = 1;
								continue;
							}
							break;
						}
						break;
					}
				}
				IL_0081:
				IL_0083:
				return this.ᜢ;
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000582 RID: 1410 RVA: 0x0002E2C4 File Offset: 0x0002D2C4
		internal XlsHyperLinksCollection InnerHyperLinksOrNull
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
				base.ParseData();
				return this.ᜢ;
			}
		}

		/// <summary>
		/// Gets or sets the view mode of the sheet.
		/// </summary>
		/// <value></value>
		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000583 RID: 1411 RVA: 0x0002E30C File Offset: 0x0002D30C
		// (set) Token: 0x06000584 RID: 1412 RVA: 0x0002E350 File Offset: 0x0002D350
		public ViewMode ViewMode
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
				return this.m_view;
			}
			set
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						try
						{
							for (;;)
							{
								num = 8;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_016D;
									case 1:
										base.Zoom = this.\u173F;
										num = 7;
										continue;
									case 2:
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_013D;
										default:
											goto IL_018E;
										}
										break;
									case 3:
										if (this.ᝁ != 0)
										{
											num = 4;
											continue;
										}
										goto IL_016D;
									case 4:
										base.Zoom = this.ᝁ;
										num = 10;
										continue;
									case 5:
										if (this.\u173F != 0)
										{
											goto IL_013D;
										}
										goto IL_016D;
									case 6:
										goto IL_016D;
									case 7:
										goto IL_016D;
									case 8:
										switch (value)
										{
										case ViewMode.Normal:
											num = 5;
											continue;
										case ViewMode.Preview:
											num = 11;
											continue;
										case ViewMode.Layout:
											num = 3;
											continue;
										default:
											num = 9;
											continue;
										}
										break;
									case 9:
										num = 6;
										continue;
									case 10:
										goto IL_016D;
									case 11:
										if (this.ᝀ != 0)
										{
											num = 12;
											continue;
										}
										goto IL_016D;
									case 12:
										base.Zoom = this.ᝀ;
										num = 0;
										continue;
									}
									break;
									IL_013D:
									num = 1;
									continue;
									IL_016D:
									num = 2;
								}
							}
							IL_018E:
							if (false)
							{
							}
							goto IL_0032;
						}
						catch (Exception)
						{
							goto IL_0032;
						}
						goto IL_019F;
						IL_0032:
						this.m_view = value;
						num = 2;
						continue;
					case 2:
						goto IL_004B;
					}
					if (this.m_view == value)
					{
						break;
					}
					num = 1;
				}
				IL_004B:
				IL_019F:
				if (true)
				{
				}
			}
		}

		/// <summary>
		/// Zoom factor of document.
		/// </summary>
		/// <remarks> Value of zoom should be between 10 and 400.</remarks>
		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000585 RID: 1413 RVA: 0x0002E520 File Offset: 0x0002D520
		// (set) Token: 0x06000586 RID: 1414 RVA: 0x0002E564 File Offset: 0x0002D564
		public override int Zoom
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
				return base.Zoom;
			}
			set
			{
				for (;;)
				{
					base.Zoom = value;
					ViewMode viewMode = this.ViewMode;
					int num = 7;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_007E;
						case 1:
							if (this.ᝀ != 0)
							{
								num = 0;
								continue;
							}
							goto IL_00EF;
						case 2:
							goto IL_009E;
						case 3:
							this.ᝁ = value;
							goto IL_00AF;
						case 4:
							if (this.\u173F != 0)
							{
								num = 2;
								continue;
							}
							goto IL_00EF;
						case 5:
							if (this.ᝁ != 0)
							{
								num = 3;
								continue;
							}
							goto IL_00EF;
						case 6:
							return;
						case 7:
							switch (viewMode)
							{
							case ViewMode.Normal:
								num = 4;
								continue;
							case ViewMode.Preview:
								num = 1;
								continue;
							case ViewMode.Layout:
								num = 5;
								continue;
							default:
								num = 6;
								continue;
							}
							break;
						case 8:
							goto IL_00EF;
						}
						break;
						IL_00AF:
						num = 8;
						continue;
						IL_00EF:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00AF;
						default:
							goto IL_0105;
						}
					}
				}
				return;
				IL_007E:
				this.ᝀ = value;
				return;
				IL_009E:
				if (true)
				{
				}
				this.\u173F = value;
				return;
				IL_0105:
				if (false)
				{
				}
			}
		}

		/// <summary>
		/// Gets or sets the zoom scale of normal view of the sheet.
		/// </summary>
		/// <value></value>
		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x0002E67C File Offset: 0x0002D67C
		// (set) Token: 0x06000588 RID: 1416 RVA: 0x0002E710 File Offset: 0x0002D710
		public int ZoomScaleNormal
		{
			get
			{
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
							break;
						default:
							if (false)
							{
							}
							num = 2;
							continue;
						}
						break;
					case 1:
						goto IL_007F;
					case 2:
						if (true)
						{
						}
						if (this.ViewMode == ViewMode.Normal)
						{
							num = 1;
							continue;
						}
						goto IL_0081;
					}
					if (this.\u173F != 0)
					{
						goto IL_0081;
					}
					num = 0;
				}
				IL_007F:
				return this.Zoom;
				IL_0081:
				return this.\u173F;
			}
			set
			{
				int num = 3;
				int num2 = 0;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 1:
						if (this.ViewMode == ViewMode.Normal)
						{
							num2 = 6;
							continue;
						}
						return;
					case 2:
						num2 = 4;
						continue;
					case 3:
						goto IL_00D6;
					case 4:
						if (value > 400)
						{
							num2 = 3;
							continue;
						}
						this.\u173F = value;
						num2 = 1;
						continue;
					case 5:
						return;
					case 6:
						base.Zoom = value;
						num2 = 5;
						continue;
					}
					if (value < 10)
					{
						break;
					}
					num2 = 2;
				}
				IL_0070:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00D6:
					goto IL_0070;
				}
				if (false)
				{
				}
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("挸吺刼刾ቀ⁂⑄⭆ⱈՊ≌㵎㱐㉒㥔", num), RecordTableEnumerator.b("洸区堼Ἶ⽀㙂⡄╆ⱈ㥊浌≎\u2450⁒⅔睖㭘㹚絜㵞Ѡᝢቤɦ౨ժ䵬幮䅰卲ᑴ\u1976ᵸ孺䥼佾놀궂", num));
			}
		}

		/// <summary>
		/// Gets or sets the zoom scale of page break preview of the sheet.
		/// </summary>
		/// <value></value>
		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000589 RID: 1417 RVA: 0x0002E80C File Offset: 0x0002D80C
		// (set) Token: 0x0600058A RID: 1418 RVA: 0x0002E8A4 File Offset: 0x0002D8A4
		public int ZoomScalePageBreakView
		{
			get
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						if (true)
						{
						}
						if (this.ViewMode == ViewMode.Preview)
						{
							num = 3;
							continue;
						}
						goto IL_0082;
					case 2:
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
							continue;
						}
						break;
					case 3:
						goto IL_0080;
					}
					if (this.ᝀ != 0)
					{
						goto IL_0082;
					}
					num = 2;
				}
				IL_0080:
				return this.Zoom;
				IL_0082:
				return this.ᝀ;
			}
			set
			{
				int num = 1;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						if (this.ViewMode == ViewMode.Preview)
						{
							if (true)
							{
							}
							num2 = 4;
							continue;
						}
						return;
					case 2:
						if (value > 400)
						{
							num2 = 5;
							continue;
						}
						this.ᝀ = value;
						num2 = 1;
						continue;
					case 4:
						base.Zoom = value;
						num2 = 0;
						continue;
					case 5:
						goto IL_00DA;
					case 6:
						num2 = 2;
						continue;
					}
					if (value < 10)
					{
						break;
					}
					num2 = 6;
				}
				IL_0071:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00DA:
					goto IL_0071;
				}
				if (false)
				{
				}
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("洶嘸吺值氾≀≂⥄≆᥈⩊⩌⩎ፐ⅒ご㙖㉘൚㑜㩞ᙠ", num), RecordTableEnumerator.b("挶儸帺ᴼ儾㑀⹂❄≆㭈歊⁌㩎≐❒畔㕖㱘筚㽜㩞ᕠᑢdɦݨ䭪屬彮兰ቲ᭴፶奸佺䵼佾꾀", num));
			}
		}

		/// <summary>
		/// Gets or sets the zoom scale of page layout view of the sheet.
		/// </summary>
		/// <value></value>
		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x0600058B RID: 1419 RVA: 0x0002E9A4 File Offset: 0x0002D9A4
		// (set) Token: 0x0600058C RID: 1420 RVA: 0x0002EA3C File Offset: 0x0002DA3C
		public int ZoomScalePageLayoutView
		{
			get
			{
				if (true)
				{
				}
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ViewMode == ViewMode.Layout)
						{
							num = 2;
							continue;
						}
						goto IL_0082;
					case 2:
						goto IL_0080;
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
							num = 0;
							continue;
						}
						break;
					}
					if (this.ᝁ != 0)
					{
						goto IL_0082;
					}
					num = 3;
				}
				IL_0080:
				return this.Zoom;
				IL_0082:
				return this.ᝁ;
			}
			set
			{
				int num = 10;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.ViewMode == ViewMode.Layout)
						{
							num2 = 4;
							continue;
						}
						return;
					case 1:
						num2 = 2;
						continue;
					case 2:
						if (value > 400)
						{
							if (true)
							{
							}
							num2 = 6;
							continue;
						}
						this.ᝁ = value;
						num2 = 0;
						continue;
					case 4:
						base.Zoom = value;
						num2 = 5;
						continue;
					case 5:
						return;
					case 6:
						goto IL_00D7;
					}
					if (value < 10)
					{
						break;
					}
					num2 = 1;
				}
				IL_0069:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00D7:
					goto IL_0069;
				default:
					if (false)
					{
					}
					throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ᨿⵁ⭃⭅ᭇ⥉ⵋ≍㕏ɑ㕓ㅕ㵗ᙙ㵛❝ཟᝡ\u1063づŧཀྵ\u1b6b", num), RecordTableEnumerator.b("ᐿ⩁⅃晅♇㽉⅋ⱍ㕏⁑瑓㭕ⵗ⥙⡛繝ɟݡ䑣ѥ൧ṩ\u1b6b୭ᕯᱱ味䝵䡷婹ᵻၽ\ue47fꊁ낃뚅뢇ꒉ", num));
				}
			}
		}

		/// <summary>
		/// Gets or sets the real zoom scale of normal view of the sheet.
		/// </summary>
		/// <value></value>
		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x0002EB38 File Offset: 0x0002DB38
		internal int RealZoomScaleNormal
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
				return this.\u173F;
			}
		}

		/// <summary>
		/// Gets or sets the real zoom scale of page break preview of the sheet.
		/// </summary>
		/// <value></value>
		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x0600058E RID: 1422 RVA: 0x0002EB7C File Offset: 0x0002DB7C
		internal int RealZoomScalePageBreakView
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
				return this.ᝀ;
			}
		}

		/// <summary>
		/// Gets or sets the real zoom scale of page layout view of the sheet.
		/// </summary>
		/// <value></value>
		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x0600058F RID: 1423 RVA: 0x0002EBC0 File Offset: 0x0002DBC0
		internal int RealZoomScalePageLayoutView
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
				return this.ᝁ;
			}
		}

		/// <summary>
		/// Gets the zoom scale for excel 2007.
		/// </summary>
		/// <value></value>
		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000590 RID: 1424 RVA: 0x0002EC04 File Offset: 0x0002DC04
		internal int Excel2007ZoomScale
		{
			get
			{
				for (;;)
				{
					ViewMode viewMode = this.ViewMode;
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							switch (viewMode)
							{
							case ViewMode.Normal:
								num = 6;
								continue;
							case ViewMode.Preview:
								num = 4;
								continue;
							case ViewMode.Layout:
								num = 8;
								continue;
							default:
								num = 3;
								continue;
							}
							break;
						case 1:
							goto IL_00B7;
						case 2:
							goto IL_0079;
						case 3:
							num = 1;
							continue;
						case 4:
							if (this.ᝀ != 0)
							{
								num = 2;
								continue;
							}
							goto IL_0104;
						case 5:
							goto IL_00D7;
						case 6:
							if (this.\u173F != 0)
							{
								num = 7;
								continue;
							}
							goto IL_0104;
						case 7:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00CC;
							default:
								goto IL_00F7;
							}
							break;
						case 8:
							if (this.ᝁ != 0)
							{
								goto IL_00CC;
							}
							goto IL_0104;
						}
						break;
						IL_00CC:
						num = 5;
					}
				}
				IL_0079:
				return this.ᝀ;
				IL_00B7:
				goto IL_0104;
				IL_00D7:
				if (true)
				{
				}
				return this.ᝁ;
				IL_00F7:
				if (false)
				{
				}
				return this.\u173F;
				IL_0104:
				return base.Zoom;
			}
		}

		/// <summary>
		/// Return default row height in pixel.
		/// </summary>
		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000591 RID: 1425 RVA: 0x0002ED1C File Offset: 0x0002DD1C
		// (set) Token: 0x06000592 RID: 1426 RVA: 0x0002ED68 File Offset: 0x0002DD68
		public int DefaultPrintRowHeight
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
				base.ParseData();
				return this.\u1712.DefaultRowHeight;
			}
			set
			{
				for (;;)
				{
					base.ParseData();
					if (true)
					{
					}
					int num = 11;
					for (;;)
					{
						int num2;
						int defaultRowHeight;
						switch (num)
						{
						case 0:
							if (this.DefaultRowHeight != this.m_book.StandardRowHeight * 20.0)
							{
								num = 10;
								continue;
							}
							goto IL_00D8;
						case 1:
							goto IL_016C;
						case 2:
						{
							sprᱧ sprᱧ;
							if (!sprᱧ.\u1713())
							{
								num = 5;
								continue;
							}
							goto IL_01F6;
						}
						case 3:
						{
							if (num2 > this.m_iLastRow)
							{
								num = 1;
								continue;
							}
							sprᱧ sprᱧ = sprᜑ.ᜀ(this, num2, false);
							num = 17;
							continue;
						}
						case 4:
							goto IL_00D8;
						case 5:
							num = 19;
							continue;
						case 6:
							return;
						case 7:
							goto IL_0108;
						case 8:
							num = 0;
							continue;
						case 9:
							num = 2;
							continue;
						case 10:
							this.\u1712.DefaultRowHeightFlag = true;
							num = 4;
							continue;
						case 11:
							if (this.\u1712.DefaultRowHeight != value)
							{
								num = 8;
								continue;
							}
							return;
						case 12:
							goto IL_01F6;
						case 13:
							num = 15;
							continue;
						case 14:
							num2 = this.m_iFirstRow;
							num = 16;
							continue;
						case 15:
							if (this.m_iLastRow >= 0)
							{
								num = 14;
								continue;
							}
							goto IL_016C;
						case 16:
							goto IL_0108;
						case 17:
						{
							sprᱧ sprᱧ;
							if (sprᱧ != null)
							{
								num = 9;
								continue;
							}
							goto IL_01F6;
						}
						case 18:
							if (this.m_iFirstRow >= 0)
							{
								num = 13;
								continue;
							}
							goto IL_016C;
						case 19:
						{
							sprᱧ sprᱧ;
							if ((int)sprᱧ.\u1718() == defaultRowHeight)
							{
								num = 20;
								continue;
							}
							goto IL_01F6;
						}
						case 20:
						{
							sprᱧ sprᱧ;
							sprᱧ.ᜃ((ushort)value);
							num = 12;
							continue;
						}
						}
						break;
						IL_00D8:
						defaultRowHeight = this.\u1712.DefaultRowHeight;
						num = 18;
						continue;
						IL_0108:
						num = 3;
						continue;
						IL_016C:
						this.\u1712.DefaultRowHeight = value;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							num = 6;
							continue;
						}
						IL_01F6:
						num2++;
						num = 7;
					}
				}
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x0002EFD0 File Offset: 0x0002DFD0
		internal sprᤗ InnerNames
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
				return this.\u1718;
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000594 RID: 1428 RVA: 0x0002F014 File Offset: 0x0002E014
		internal XlsDataValidationTable InnerDVTable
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
				return this.ᜟ;
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000595 RID: 1429 RVA: 0x0002F058 File Offset: 0x0002E058
		public XlsCellRecordCollection CellRecords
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
				base.ParseData();
				return this.ᜏ;
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000596 RID: 1430 RVA: 0x0002F0A0 File Offset: 0x0002E0A0
		internal override XlsPageSetupBase PageSetupBase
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
				base.ParseData();
				return this.\u1712;
			}
		}

		/// <summary>
		/// Returns collection with all conditional formats in the worksheet. Read-only.
		/// </summary>
		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000597 RID: 1431 RVA: 0x0002F0E8 File Offset: 0x0002E0E8
		public XlsWorksheetConditionalFormats ConditionalFormats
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
				base.ParseData();
				return this.ᜪ;
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000598 RID: 1432 RVA: 0x0002F130 File Offset: 0x0002E130
		internal spr\u2408 Pane
		{
			get
			{
				for (;;)
				{
					base.ParseData();
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_007C;
						case 1:
							if (this.\u1717 == null)
							{
								num = 2;
								continue;
							}
							goto IL_007E;
						case 2:
							if (true)
							{
							}
							this.\u1717 = (spr\u2408)spr\u175E.ᜀ(TBIFFRecord.Pane);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								if (false)
								{
								}
								num = 0;
								continue;
							}
							break;
						}
						break;
					}
				}
				IL_007C:
				IL_007E:
				return this.\u1717;
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000599 RID: 1433 RVA: 0x0002F1C4 File Offset: 0x0002E1C4
		internal List<spr\u21A4> Selections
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
				base.ParseData();
				return this.\u1716;
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x0600059A RID: 1434 RVA: 0x0002F20C File Offset: 0x0002E20C
		internal spr\u256D InnerCustomProperties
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
				base.ParseData();
				return this.ᜫ;
			}
		}

		/// <summary>
		/// Indicates whether all created range objects should be cached. Default value is true.
		/// </summary>
		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x0600059B RID: 1435 RVA: 0x0002F254 File Offset: 0x0002E254
		// (set) Token: 0x0600059C RID: 1436 RVA: 0x0002F2A0 File Offset: 0x0002E2A0
		public bool UseRangesCache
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
				base.ParseData();
				return this.ᜏ.UseCache;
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
				base.ParseData();
				this.ᜏ.UseCache = value;
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x0600059D RID: 1437 RVA: 0x0002F2F0 File Offset: 0x0002E2F0
		private List<BiffRecordRaw> AutoFilterRecords
		{
			get
			{
				for (;;)
				{
					base.ParseData();
					if (true)
					{
					}
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (this.\u171B == null)
							{
								num = 1;
								continue;
							}
							goto IL_0077;
						case 1:
							this.\u171B = new List<BiffRecordRaw>();
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								if (false)
								{
								}
								num = 2;
								continue;
							}
							break;
						case 2:
							goto IL_0075;
						}
						break;
					}
				}
				IL_0075:
				IL_0077:
				return this.\u171B;
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x0600059E RID: 1438 RVA: 0x0002F37C File Offset: 0x0002E37C
		private List<BiffRecordRaw> DConRecords
		{
			get
			{
				for (;;)
				{
					base.ParseData();
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (this.ᜩ == null)
							{
								num = 2;
								continue;
							}
							goto IL_0077;
						case 1:
							goto IL_0075;
						case 2:
							if (true)
							{
							}
							this.ᜩ = new List<BiffRecordRaw>();
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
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
				IL_0075:
				IL_0077:
				return this.ᜩ;
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x0002F408 File Offset: 0x0002E408
		private List<BiffRecordRaw> SortRecords
		{
			get
			{
				for (;;)
				{
					base.ParseData();
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0075;
						case 1:
							this.ᜣ = new List<BiffRecordRaw>();
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								if (false)
								{
								}
								num = 0;
								continue;
							}
							break;
						case 2:
							if (this.ᜣ == null)
							{
								if (true)
								{
								}
								num = 1;
								continue;
							}
							goto IL_0077;
						}
						break;
					}
				}
				IL_0075:
				IL_0077:
				return this.ᜣ;
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060005A0 RID: 1440 RVA: 0x0002F494 File Offset: 0x0002E494
		internal spr\u2622 ErrorIndicators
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
				base.ParseData();
				return this.ᜮ;
			}
		}

		/// <summary>
		/// Returns quoted name of the worksheet.
		/// </summary>
		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x0002F4DC File Offset: 0x0002E4DC
		public string QuotedName
		{
			get
			{
				int num = 15;
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				base.ParseData();
				return RecordTableEnumerator.b("扄", num) + base.Name.Replace(RecordTableEnumerator.b("扄", num), RecordTableEnumerator.b("扄恆", num)) + RecordTableEnumerator.b("扄", num);
			}
		}

		/// <summary>
		/// Gets or sets excel file version.
		/// </summary>
		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060005A2 RID: 1442 RVA: 0x0002F570 File Offset: 0x0002E570
		// (set) Token: 0x060005A3 RID: 1443 RVA: 0x0002F5B8 File Offset: 0x0002E5B8
		public ExcelVersion Version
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
				return this.m_book.Version;
			}
			set
			{
				switch (0)
				{
				default:
				{
					int num = 37;
					for (;;)
					{
						sprᤗ sprᤗ;
						XlsHPageBreaksCollection xlsHPageBreaksCollection;
						spr\u1D9B spr_u1D9B;
						sprវ sprវ;
						XlsVPageBreaksCollection xlsVPageBreaksCollection;
						spr\u216E[] array;
						switch (num)
						{
						case 0:
							goto IL_032B;
						case 1:
							try
							{
								num = 1;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_019D;
									case 2:
										num = 0;
										continue;
									case 3:
									{
										IEnumerator<XlsConditionalFormats> enumerator;
										if (!enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										XlsConditionalFormats xlsConditionalFormats = enumerator.Current;
										xlsConditionalFormats.ᜂ();
										num = 4;
										continue;
									}
									}
									IL_015C:
									num = 3;
									continue;
									goto IL_015C;
								}
								IL_019D:
								goto IL_04EE;
							}
							finally
							{
								num = 1;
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
										IEnumerator<XlsConditionalFormats> enumerator;
										switch (num)
										{
										case 0:
											enumerator.Dispose();
											num = 2;
											continue;
										case 2:
											goto IL_01FB;
										}
										if (enumerator == null)
										{
											goto IL_01FD;
										}
										break;
									}
									}
									num = 0;
								}
								IL_01FB:
								IL_01FD:;
							}
							goto IL_01FE;
						case 2:
							goto IL_07C9;
						case 3:
							goto IL_06CE;
						case 4:
							goto IL_056B;
						case 5:
							num = 11;
							continue;
						case 6:
							if (this.m_iLastColumn != 2147483647)
							{
								num = 17;
								continue;
							}
							goto IL_0230;
						case 7:
							this.ᜅ();
							num = 56;
							continue;
						case 8:
							goto IL_0230;
						case 9:
							this.m_iFirstColumn = Math.Min(this.m_iFirstColumn, this.m_book.MaxColumnCount);
							num = 40;
							continue;
						case 10:
							goto IL_0757;
						case 11:
							if (this.\u1717.ᜀ() <= this.m_book.MaxRowCount - 1)
							{
								num = 46;
								continue;
							}
							goto IL_03AC;
						case 12:
							sprᤗ.ᜀ(value);
							num = 19;
							continue;
						case 13:
							num = 44;
							continue;
						case 14:
							num = 41;
							continue;
						case 15:
							if (value == ExcelVersion.Version97to2003)
							{
								num = 13;
								continue;
							}
							goto IL_0357;
						case 16:
							goto IL_0357;
						case 17:
							this.m_iLastColumn = Math.Min(this.m_iLastColumn, this.m_book.MaxColumnCount);
							num = 8;
							continue;
						case 18:
							goto IL_051A;
						case 19:
							goto IL_05F5;
						case 20:
							goto IL_061D;
						case 21:
							if (xlsHPageBreaksCollection != null)
							{
								num = 23;
								continue;
							}
							goto IL_051A;
						case 22:
							spr_u1D9B.ᜀ(value);
							num = 52;
							continue;
						case 23:
							num = 25;
							continue;
						case 24:
							if (value == ExcelVersion.Version97to2003)
							{
								num = 55;
								continue;
							}
							goto IL_04EE;
						case 25:
							if (value == ExcelVersion.Version97to2003)
							{
								num = 38;
								continue;
							}
							goto IL_051A;
						case 26:
							if (sprᤗ != null)
							{
								num = 12;
								continue;
							}
							goto IL_05F5;
						case 27:
							goto IL_03AC;
						case 28:
							goto IL_05A0;
						case 29:
							if (sprវ != null)
							{
								num = 47;
								continue;
							}
							goto IL_04EE;
						case 30:
							goto IL_05A0;
						case 31:
							this.m_iFirstRow = Math.Min(this.m_iFirstRow, this.m_book.MaxRowCount);
							num = 2;
							continue;
						case 32:
							if (this.m_iFirstColumn != 2147483647)
							{
								if (true)
								{
								}
								num = 9;
								continue;
							}
							goto IL_05C8;
						case 33:
							xlsVPageBreaksCollection.ᜂ();
							num = 10;
							continue;
						case 34:
							if (xlsVPageBreaksCollection != null)
							{
								num = 60;
								continue;
							}
							goto IL_0757;
						case 35:
						{
							int num2 = array.Length;
							num = 30;
							continue;
						}
						case 36:
							num = 42;
							continue;
						case 38:
							xlsHPageBreaksCollection.ᜂ();
							num = 18;
							continue;
						case 39:
							if (this.AutoFilters.Count != 0)
							{
								num = 45;
								continue;
							}
							goto IL_056B;
						case 40:
							goto IL_05C8;
						case 41:
							if (array[array.Length - 1] != null)
							{
								num = 36;
								continue;
							}
							goto IL_061D;
						case 42:
							if (this.\u173C != null)
							{
								num = 35;
								continue;
							}
							goto IL_061D;
						case 43:
							if (this.\u1717.ᜅ() > this.m_book.MaxColumnCount - 1)
							{
								num = 27;
								continue;
							}
							goto IL_032B;
						case 44:
							if (this.\u1714 != null)
							{
								num = 57;
								continue;
							}
							goto IL_0357;
						case 45:
						{
							XlsAutoFiltersCollection xlsAutoFiltersCollection = (XlsAutoFiltersCollection)this.AutoFilters;
							xlsAutoFiltersCollection.ᜀ(this.m_book.MaxRowCount, this.m_book.MaxColumnCount, value);
							num = 4;
							continue;
						}
						case 46:
							num = 43;
							continue;
						case 47:
						{
							this.ᜀ(sprវ);
							XlsWorksheetConditionalFormats conditionalFormats = this.ConditionalFormats;
							IEnumerator<XlsConditionalFormats> enumerator = conditionalFormats.GetEnumerator();
							num = 1;
							continue;
						}
						case 48:
							if (this.\u1717 != null)
							{
								num = 5;
								continue;
							}
							goto IL_032B;
						case 49:
							if (this.m_book.IsConverted)
							{
								num = 14;
								continue;
							}
							goto IL_061D;
						case 50:
							if (value == ExcelVersion.Version97to2003)
							{
								num = 33;
								continue;
							}
							goto IL_0757;
						case 51:
							if (this.m_iFirstRow != -1)
							{
								num = 31;
								continue;
							}
							goto IL_07C9;
						case 52:
							goto IL_0777;
						case 53:
							if (this.Version == ExcelVersion.Version97to2003)
							{
								num = 7;
								continue;
							}
							return;
						case 54:
						{
							int num2;
							if (num2 >= this.ᜐ.Length)
							{
								num = 20;
								continue;
							}
							spr\u216E spr_u216E = this.\u173C.Clone() as spr\u216E;
							spr_u216E.ᜄ((ushort)num2);
							spr_u216E.ᜀ((ushort)num2);
							this.ᜐ[num2] = spr_u216E;
							num2++;
							num = 28;
							continue;
						}
						case 55:
							num = 29;
							continue;
						case 56:
							return;
						case 57:
							goto IL_01FE;
						case 58:
							if (spr_u1D9B != null)
							{
								num = 22;
								continue;
							}
							goto IL_0777;
						case 59:
							this.m_iLastRow = Math.Min(this.m_iLastRow, this.m_book.MaxRowCount);
							num = 3;
							continue;
						case 60:
							num = 50;
							continue;
						}
						if (this.m_iLastRow != -1)
						{
							num = 59;
							continue;
						}
						goto IL_06CE;
						IL_01FE:
						this.\u1714.ᜂ(this.m_book.MaxRowCount, this.m_book.MaxColumnCount);
						num = 16;
						continue;
						IL_0230:
						array = this.ᜐ;
						this.ᜐ = new spr\u216E[this.m_book.MaxColumnCount + 2];
						Array.Copy(array, 0, this.ᜐ, 0, Math.Min(array.Length, this.ᜐ.Length));
						num = 49;
						continue;
						IL_032B:
						spr_u1D9B = base.InnerShapes;
						num = 58;
						continue;
						IL_0357:
						num = 39;
						continue;
						IL_03AC:
						this.\u1717 = null;
						num = 0;
						continue;
						IL_04EE:
						sprᤗ = this.InnerNames;
						num = 26;
						continue;
						IL_051A:
						xlsVPageBreaksCollection = (XlsVPageBreaksCollection)this.VPageBreaks;
						num = 34;
						continue;
						IL_056B:
						sprវ = ((XlsWorkbook)base.Workbook).DataHolder;
						num = 24;
						continue;
						IL_05A0:
						num = 54;
						continue;
						IL_05C8:
						num = 6;
						continue;
						IL_05F5:
						num = 48;
						continue;
						IL_061D:
						this.ᜏ.Version = value;
						xlsHPageBreaksCollection = (XlsHPageBreaksCollection)this.HPageBreaks;
						num = 21;
						continue;
						IL_06CE:
						num = 51;
						continue;
						IL_0757:
						num = 15;
						continue;
						IL_0777:
						num = 53;
						continue;
						IL_07C9:
						num = 32;
					}
					return;
				}
				}
			}
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x0002FE10 File Offset: 0x0002EE10
		private new void ᜅ()
		{
			int num = 0;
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
					case 1:
						this.ᜡ.Clear();
						num = 2;
						continue;
					case 2:
						return;
					}
					if (true)
					{
					}
					if (this.ᜡ == null)
					{
						return;
					}
					break;
				}
				num = 1;
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x0002FE90 File Offset: 0x0002EE90
		internal RecordExtractor RecordExtractor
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
				return this.CellRecords.RecordExtractor;
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060005A6 RID: 1446 RVA: 0x0002FED8 File Offset: 0x0002EED8
		internal sprᱥ RowHeightHelper
		{
			get
			{
				int num = 0;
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
						case 1:
							goto IL_007B;
						case 2:
							this.ᜱ = new sprᱥ(new sprᱥ.ᜀ(this.GetRowHeightPixels));
							num = 1;
							continue;
						}
						if (true)
						{
						}
						if (this.ᜱ != null)
						{
							goto IL_007D;
						}
						break;
					}
					num = 2;
				}
				IL_007B:
				IL_007D:
				return this.ᜱ;
			}
		}

		/// <summary>
		/// Indicates whether IsHidden property is set.
		/// </summary>
		// Token: 0x170001FB RID: 507
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x0002FF68 File Offset: 0x0002EF68
		// (set) Token: 0x060005A8 RID: 1448 RVA: 0x0002FFAC File Offset: 0x0002EFAC
		internal bool IsVisible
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
				return this.\u1734;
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
				this.\u1734 = value;
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x0002FFF0 File Offset: 0x0002EFF0
		// (set) Token: 0x060005AA RID: 1450 RVA: 0x00030034 File Offset: 0x0002F034
		internal bool IsZeroHeight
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
				return this.\u1735;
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
				this.\u1735 = value;
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x00030078 File Offset: 0x0002F078
		// (set) Token: 0x060005AC RID: 1452 RVA: 0x000300BC File Offset: 0x0002F0BC
		internal int BaseColumnWidth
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
				return this.\u1736;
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
				this.\u1736 = value;
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x00030100 File Offset: 0x0002F100
		// (set) Token: 0x060005AE RID: 1454 RVA: 0x00030144 File Offset: 0x0002F144
		internal bool IsThickBottom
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
				return this.\u1737;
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
				this.\u1737 = value;
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x060005AF RID: 1455 RVA: 0x00030188 File Offset: 0x0002F188
		// (set) Token: 0x060005B0 RID: 1456 RVA: 0x000301CC File Offset: 0x0002F1CC
		internal bool IsThickTop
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
				return this.\u1738;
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
				this.\u1738 = value;
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x060005B1 RID: 1457 RVA: 0x00030210 File Offset: 0x0002F210
		// (set) Token: 0x060005B2 RID: 1458 RVA: 0x00030254 File Offset: 0x0002F254
		internal byte OutlineLevelColumn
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
				return this.\u1739;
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
				this.\u1739 = value;
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x060005B3 RID: 1459 RVA: 0x00030298 File Offset: 0x0002F298
		// (set) Token: 0x060005B4 RID: 1460 RVA: 0x000302DC File Offset: 0x0002F2DC
		internal byte OutlineLevelRow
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
				return this.\u173A;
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
				this.\u173A = value;
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x060005B5 RID: 1461 RVA: 0x00030320 File Offset: 0x0002F320
		// (set) Token: 0x060005B6 RID: 1462 RVA: 0x00030364 File Offset: 0x0002F364
		internal bool CustomHeight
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
				return this.\u173B;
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
				this.\u173B = value;
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x060005B7 RID: 1463 RVA: 0x000303A8 File Offset: 0x0002F3A8
		public bool HasMergedCells
		{
			get
			{
				if (this.\u1714 != null)
				{
					for (;;)
					{
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0032;
						}
					}
					IL_0032:
					if (false)
					{
					}
					return this.\u1714.ᜅ() > 0;
				}
				return false;
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060005B8 RID: 1464 RVA: 0x00030400 File Offset: 0x0002F400
		internal ListObjectCollection InnerListObjects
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
				return this.\u1732;
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x00030444 File Offset: 0x0002F444
		protected override SheetProtectionType DefaultProtectionOptions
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
				return SheetProtectionType.LockedCells | SheetProtectionType.UnLockedCells;
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060005BA RID: 1466 RVA: 0x00030484 File Offset: 0x0002F484
		protected override SheetProtectionType UnprotectedOptions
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
				return SheetProtectionType.Content;
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060005BB RID: 1467 RVA: 0x000304C4 File Offset: 0x0002F4C4
		internal Dictionary<string, string> InlineStrings
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᝄ = new Dictionary<string, string>();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_006F;
						default:
							if (false)
							{
							}
							num = 1;
							continue;
						}
						break;
					case 1:
						goto IL_006F;
					}
					if (true)
					{
					}
					if (this.ᝄ != null)
					{
						break;
					}
					num = 0;
				}
				IL_006F:
				return this.ᝄ;
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060005BC RID: 1468 RVA: 0x00030548 File Offset: 0x0002F548
		internal List<BiffRecordRaw> PreserveExternalConnection
		{
			get
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						this.ᝅ = new List<BiffRecordRaw>();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0067;
						default:
							if (false)
							{
							}
							num = 2;
							continue;
						}
						break;
					case 2:
						goto IL_0067;
					}
					if (this.ᝅ != null)
					{
						break;
					}
					num = 1;
				}
				IL_0067:
				if (true)
				{
				}
				return this.ᝅ;
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x060005BD RID: 1469 RVA: 0x000305CC File Offset: 0x0002F5CC
		internal List<Stream> PreservePivotTables
		{
			get
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᝆ = new List<Stream>();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_006F;
						default:
							if (false)
							{
							}
							num = 2;
							continue;
						}
						break;
					case 2:
						goto IL_006F;
					}
					if (true)
					{
					}
					if (this.ᝆ != null)
					{
						break;
					}
					num = 0;
				}
				IL_006F:
				return this.ᝆ;
			}
		}

		// Token: 0x1700020A RID: 522
		public IXLSRange this[int row, int column]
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
				return this.AllocatedRange[row, column];
			}
		}

		// Token: 0x1700020B RID: 523
		public IXLSRange this[int row, int column, int lastRow, int lastColumn]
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
				return this.AllocatedRange[row, column, lastRow, lastColumn];
			}
		}

		// Token: 0x1700020C RID: 524
		public IXLSRange this[string name]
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
				return this[name, false];
			}
		}

		// Token: 0x1700020D RID: 525
		internal IXLSRange this[string A_0, bool A_1]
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
				return this.AllocatedRange[A_0, A_1];
			}
		}

		/// <summary>
		/// Gets or sets index of the active pane.
		/// </summary>
		// Token: 0x1700020E RID: 526
		// (get) Token: 0x060005C2 RID: 1474 RVA: 0x00030770 File Offset: 0x0002F770
		// (set) Token: 0x060005C3 RID: 1475 RVA: 0x000307CC File Offset: 0x0002F7CC
		public int ActivePane
		{
			get
			{
				base.ParseData();
				if (this.\u1717 == null)
				{
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0030;
						}
					}
					IL_0030:
					if (false)
					{
					}
					if (true)
					{
					}
					return int.MinValue;
				}
				return (int)this.\u1717.ᜆ();
			}
			set
			{
				for (;;)
				{
					base.ParseData();
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							this.CreateEmptyPane();
							goto IL_0060;
						case 1:
							goto IL_0068;
						case 2:
							if (this.\u1717 != null)
							{
								goto IL_0072;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0060;
							default:
								if (false)
								{
								}
								num = 0;
								continue;
							}
							break;
						}
						break;
						IL_0060:
						num = 1;
					}
				}
				IL_0068:
				if (true)
				{
				}
				IL_0072:
				this.\u1717.ᜀ((ushort)value);
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x060005C4 RID: 1476 RVA: 0x00030858 File Offset: 0x0002F858
		public IXLSRange[] Cells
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
				return this.AllocatedRange.Cells;
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x060005C5 RID: 1477 RVA: 0x000308A0 File Offset: 0x0002F8A0
		public IXLSRange[] Columns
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
				return this.AllocatedRange.Columns;
			}
		}

		/// <summary>
		/// True if page breaks (both automatic and manual) on the specified
		/// worksheet are displayed.
		/// </summary>
		// Token: 0x17000211 RID: 529
		// (get) Token: 0x060005C6 RID: 1478 RVA: 0x000308E8 File Offset: 0x0002F8E8
		// (set) Token: 0x060005C7 RID: 1479 RVA: 0x00030930 File Offset: 0x0002F930
		public bool DisplayPageBreaks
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
				base.ParseData();
				return this.ᜑ;
			}
			set
			{
				for (;;)
				{
					base.ParseData();
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (true)
							{
							}
							base.SetChanged();
							this.ᜑ = value;
							goto IL_0070;
						case 1:
							if (this.ᜑ == value)
							{
								return;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0070;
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
						}
						break;
						IL_0070:
						num = 2;
					}
				}
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x060005C8 RID: 1480 RVA: 0x000309B8 File Offset: 0x0002F9B8
		public IOleObjects OleObjects
		{
			get
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						this.ᝂ = new sprᜭ(this);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0070;
						default:
							if (false)
							{
							}
							num = 2;
							continue;
						}
						break;
					case 2:
						goto IL_0070;
					}
					if (this.ᝂ != null)
					{
						break;
					}
					num = 0;
				}
				IL_0070:
				return this.ᝂ;
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x060005C9 RID: 1481 RVA: 0x00030A40 File Offset: 0x0002FA40
		public bool HasOleObjects
		{
			get
			{
				if (this.ᝂ != null)
				{
					for (;;)
					{
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0032;
						}
					}
					IL_0032:
					if (false)
					{
					}
					return this.ᝂ.Count > 0;
				}
				return false;
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x060005CA RID: 1482 RVA: 0x00030A98 File Offset: 0x0002FA98
		public SparklineGroupCollection SparklineGroups
		{
			get
			{
				int num = 4;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						this.ᝃ = new SparklineGroupCollection(this.m_book);
						num2 = 1;
						continue;
					case 1:
						goto IL_0071;
					case 2:
						num2 = 9;
						continue;
					case 3:
						this.m_book.Version = ExcelVersion.Version2010;
						num2 = 5;
						continue;
					case 5:
						goto IL_007D;
					case 6:
						if (this.Version == ExcelVersion.Version2010)
						{
							goto IL_0091;
						}
						goto IL_0126;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0091;
						default:
							if (false)
							{
							}
							num2 = 8;
							continue;
						}
						break;
					case 8:
						if (this.ᝃ == null)
						{
							num2 = 0;
							continue;
						}
						goto IL_00C7;
					case 9:
						if (this.Version == ExcelVersion.Version2010)
						{
							num2 = 3;
							continue;
						}
						goto IL_007D;
					}
					if (this.m_book.Loading)
					{
						num2 = 2;
						continue;
					}
					IL_007D:
					num2 = 6;
					continue;
					IL_0091:
					if (true)
					{
					}
					num2 = 7;
				}
				IL_0071:
				IL_00C7:
				return this.ᝃ;
				IL_0126:
				throw new NotSupportedException(RecordTableEnumerator.b("椹䰻弽㈿⥁⡃⽅♇⽉汋ⵍㅏ㱑瑓㡕㝗⹙籛㱝՟䉡ᝣ፥ᡧ\u1a69\u036bᱭѯ\u1771\u1073噵ṷᕹ\u0e7b幽\ue37f\uf781\uf683\uf485\ued87\ue489\uf88b꺍\uf58f\uea91\uf793\uf395\uf497몙\uea9bﮝ튟톡춣즥욧蒩", num));
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x060005CB RID: 1483 RVA: 0x00030BE0 File Offset: 0x0002FBE0
		public IHPageBreaks HPageBreaks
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
				base.ParseData();
				return this.\u1712.HPageBreaks;
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x00030C2C File Offset: 0x0002FC2C
		public IHyperLinks HyperLinks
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
				return this.InnerHyperLinks;
			}
		}

		/// <summary>
		/// Indicates whether zero values to be displayed
		/// </summary>
		// Token: 0x17000217 RID: 535
		// (get) Token: 0x060005CD RID: 1485 RVA: 0x00030C70 File Offset: 0x0002FC70
		// (set) Token: 0x060005CE RID: 1486 RVA: 0x00030CBC File Offset: 0x0002FCBC
		public bool IsDisplayZeros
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
				base.ParseData();
				return base.WindowTwo.ᜄ();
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
				base.ParseData();
				base.WindowTwo.ᜂ(value);
			}
		}

		/// <summary>
		/// True if gridlines are visible;
		/// False otherwise.
		/// </summary>
		// Token: 0x17000218 RID: 536
		// (get) Token: 0x060005CF RID: 1487 RVA: 0x00030D0C File Offset: 0x0002FD0C
		// (set) Token: 0x060005D0 RID: 1488 RVA: 0x00030D58 File Offset: 0x0002FD58
		public bool GridLinesVisible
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
				base.ParseData();
				return base.WindowTwo.\u1713();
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
				base.ParseData();
				base.WindowTwo.ᜁ(value);
			}
		}

		/// <summary>
		/// True if row and column headers are visible.
		/// False otherwise.
		/// </summary>
		// Token: 0x17000219 RID: 537
		// (get) Token: 0x060005D1 RID: 1489 RVA: 0x00030DA8 File Offset: 0x0002FDA8
		// (set) Token: 0x060005D2 RID: 1490 RVA: 0x00030DF4 File Offset: 0x0002FDF4
		public bool RowColumnHeadersVisible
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
				base.ParseData();
				return base.WindowTwo.ᜏ();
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
				base.ParseData();
				base.WindowTwo.ᜀ(value);
			}
		}

		/// <summary>
		/// Indicates if all values in the workbook are preserved as strings.
		/// </summary>
		// Token: 0x1700021A RID: 538
		// (get) Token: 0x060005D3 RID: 1491 RVA: 0x00030E44 File Offset: 0x0002FE44
		// (set) Token: 0x060005D4 RID: 1492 RVA: 0x00030E8C File Offset: 0x0002FE8C
		public bool IsStringsPreserved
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
				base.ParseData();
				return this.\u171A;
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
				base.ParseData();
				this.ᜰ.ᜀ();
				this.\u171A = value;
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x060005D5 RID: 1493 RVA: 0x00030EE0 File Offset: 0x0002FEE0
		public IXLSRange[] MergedCells
		{
			get
			{
				switch (0)
				{
				default:
				{
					if (true)
					{
					}
					IXLSRange[] array2;
					for (;;)
					{
						base.ParseData();
						int num = 11;
						for (;;)
						{
							IXLSRange[] array;
							int num2;
							int num4;
							switch (num)
							{
							case 0:
								goto IL_0157;
							case 1:
								goto IL_0157;
							case 2:
								array = null;
								goto IL_0133;
							case 3:
								return array2;
							case 4:
								if (array2 != null)
								{
									num = 6;
									continue;
								}
								return array2;
							case 5:
								num2 = 0;
								goto IL_0187;
							case 6:
							{
								List<Rectangle> list = this.\u1714.ᜄ();
								int num3 = 0;
								num = 1;
								continue;
							}
							case 7:
								num2 = this.\u1714.ᜅ();
								goto IL_0187;
							case 8:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									return array2;
								default:
									if (false)
									{
									}
									if (num4 <= 0)
									{
										num = 10;
										continue;
									}
									num = 12;
									continue;
								}
								break;
							case 9:
							{
								int num3;
								if (num3 >= num4)
								{
									num = 3;
									continue;
								}
								List<Rectangle> list;
								Rectangle rectangle = list[num3];
								XlsRange xlsRange = base.AppImplementation.ᜀ(this, rectangle.X + 1, rectangle.Y + 1, rectangle.Right + 1, rectangle.Bottom + 1);
								array2[num3] = xlsRange;
								num3++;
								num = 0;
								continue;
							}
							case 10:
								num = 2;
								continue;
							case 11:
								if (this.\u1714 == null)
								{
									num = 13;
									continue;
								}
								num = 7;
								continue;
							case 12:
								array = new IXLSRange[num4];
								goto IL_0133;
							case 13:
								num = 5;
								continue;
							}
							break;
							IL_0133:
							array2 = array;
							num = 4;
							continue;
							IL_0157:
							num = 9;
							continue;
							IL_0187:
							num4 = num2;
							num = 8;
						}
					}
					return array2;
				}
				}
			}
		}

		/// <summary>
		/// Name range used by macros to access to workbook items.
		/// </summary>
		// Token: 0x1700021C RID: 540
		// (get) Token: 0x060005D6 RID: 1494 RVA: 0x000310B4 File Offset: 0x000300B4
		public INameRanges Names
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
				return this.\u1718;
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x060005D7 RID: 1495 RVA: 0x000310F8 File Offset: 0x000300F8
		public IPageSetup PageSetup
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
				base.ParseData();
				return this.\u1712;
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x060005D8 RID: 1496 RVA: 0x00031140 File Offset: 0x00030140
		// (set) Token: 0x060005D9 RID: 1497 RVA: 0x000311A0 File Offset: 0x000301A0
		internal IXLSRange PaneFirstVisible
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
				base.ParseData();
				return base.AppImplementation.ᜀ(this, this.FirstVisibleColumn + 1, this.FirstVisibleRow + 1);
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
				base.ParseData();
				this.FirstVisibleRow = value.Row - 1;
				this.FirstVisibleColumn = value.Column - 1;
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x060005DA RID: 1498 RVA: 0x00031200 File Offset: 0x00030200
		public IXLSRange AllocatedRange
		{
			[DebuggerStepThrough]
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
				return this.Range;
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x060005DB RID: 1499 RVA: 0x00031244 File Offset: 0x00030244
		public IXLSRange[] Rows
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
				return this.AllocatedRange.Rows;
			}
		}

		/// <summary>
		/// Indicates whether freezed panes are applied.
		/// </summary>
		// Token: 0x17000221 RID: 545
		// (get) Token: 0x060005DC RID: 1500 RVA: 0x0003128C File Offset: 0x0003028C
		public bool IsFreezePanes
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
				return base.WindowTwo.ᜁ();
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x060005DD RID: 1501 RVA: 0x000312D4 File Offset: 0x000302D4
		// (set) Token: 0x060005DE RID: 1502 RVA: 0x00031334 File Offset: 0x00030334
		protected internal IXLSRange SplitCell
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
				base.ParseData();
				return base.AppImplementation.ᜀ(this, this.VerticalSplit + 1, this.HorizontalSplit + 1);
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
				base.ParseData();
				this.VerticalSplit = value.Column - 1;
				this.HorizontalSplit = value.Row - 1;
				base.WindowTwo.ᜊ(true);
				base.WindowTwo.ᜈ(true);
			}
		}

		/// <summary>
		/// Gets or sets default height of all the rows in the worksheet,
		/// in points. Double.
		/// </summary>
		// Token: 0x17000223 RID: 547
		// (get) Token: 0x060005DF RID: 1503 RVA: 0x000313AC File Offset: 0x000303AC
		// (set) Token: 0x060005E0 RID: 1504 RVA: 0x000313F8 File Offset: 0x000303F8
		public double DefaultRowHeight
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
				return (double)this.DefaultPrintRowHeight / 20.0;
			}
			set
			{
				int num = 18;
				if (true)
				{
				}
				if (value < 0.0)
				{
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_003F;
						}
					}
					IL_003F:
					if (false)
					{
					}
					throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("\u0c47⽉⩋⽍╏㹑⁓ѕ㝗ⵙᑛ㭝य़ա\u0c63ብ", num), RecordTableEnumerator.b("\u0c47⽉⩋⽍╏㹑⁓ѕ㝗ⵙᑛ㭝य़ա\u0c63ብ䡧ᥩѫŭկṱ\u1073噵\u1a77ό屻\u197d\uf27f\ue781\ue583\uf285\ued87\uf889겋揄\uf88f\uf391望뚕\ue297ﾙ\uee9b\uf19d躟", num));
				}
				this.DefaultPrintRowHeight = (int)(value * 20.0);
			}
		}

		/// <summary>
		/// Gets or sets the standard (default) height option flag, which defines that
		/// standard (default) row height and book default font height do not match. Bool.
		/// </summary>
		// Token: 0x17000224 RID: 548
		// (get) Token: 0x060005E1 RID: 1505 RVA: 0x00031480 File Offset: 0x00030480
		// (set) Token: 0x060005E2 RID: 1506 RVA: 0x000314CC File Offset: 0x000304CC
		public bool StandardHeightFlag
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
				base.ParseData();
				return this.\u1712.DefaultRowHeightFlag;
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
				base.ParseData();
				this.\u1712.DefaultRowHeightFlag = value;
			}
		}

		/// <summary>
		/// Returns or sets the default  width of all the columns in the
		/// worksheet. Read/write Double.
		/// </summary>
		// Token: 0x17000225 RID: 549
		// (get) Token: 0x060005E3 RID: 1507 RVA: 0x0003151C File Offset: 0x0003051C
		// (set) Token: 0x060005E4 RID: 1508 RVA: 0x00031564 File Offset: 0x00030564
		public double DefaultColumnWidth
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
				base.ParseData();
				return this.\u1713;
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
				base.ParseData();
				this.\u1713 = value;
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x060005E5 RID: 1509 RVA: 0x000315AC File Offset: 0x000305AC
		// (set) Token: 0x060005E6 RID: 1510 RVA: 0x000315F0 File Offset: 0x000305F0
		public ExcelSheetType Type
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
				return this.\u1719;
			}
			set
			{
				for (;;)
				{
					this.\u1719 = value;
					int num = 4;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_004E;
						case 1:
							base.IsSupported = true;
							num = 2;
							continue;
						case 2:
							return;
						case 3:
							if (this.\u1719 != ExcelSheetType.NormalWorksheet)
							{
								return;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_004E;
							default:
								if (true)
								{
								}
								if (false)
								{
								}
								num = 1;
								continue;
							}
							break;
						case 4:
							if (!base.IsSupported)
							{
								num = 0;
								continue;
							}
							return;
						}
						break;
						IL_004E:
						num = 3;
					}
				}
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x060005E7 RID: 1511 RVA: 0x00031698 File Offset: 0x00030698
		public XlsRange Range
		{
			get
			{
				switch (0)
				{
				default:
					for (;;)
					{
						base.ParseData();
						int num = 3;
						for (;;)
						{
							switch (num)
							{
							case 0:
								num = 10;
								continue;
							case 1:
								goto IL_009C;
							case 2:
								if (this.m_iFirstRow == this.m_iLastRow)
								{
									num = 4;
									continue;
								}
								goto IL_00EC;
							case 3:
								if (this.m_iFirstColumn == this.m_iLastColumn)
								{
									num = 0;
									continue;
								}
								goto IL_00C1;
							case 4:
								num = 11;
								continue;
							case 5:
								goto IL_012C;
							case 6:
								this.ᜎ.Dispose();
								goto IL_008B;
							case 7:
								goto IL_015E;
							case 8:
								goto IL_00C1;
							case 9:
								goto IL_01A0;
							case 10:
								if (this.m_iFirstColumn != 2147483647)
								{
									num = 8;
									continue;
								}
								goto IL_009C;
							case 11:
								if (this.m_iFirstRow < 0)
								{
									num = 1;
									continue;
								}
								goto IL_00EC;
							case 12:
								if (this.ᜎ != null)
								{
									num = 6;
									continue;
								}
								goto IL_015E;
							}
							break;
							IL_008B:
							num = 7;
							continue;
							IL_015E:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_008B;
							default:
								if (true)
								{
								}
								if (false)
								{
								}
								this.ᜎ = base.AppImplementation.ᜂ(this);
								num = 9;
								continue;
							}
							IL_009C:
							num = 12;
							continue;
							IL_00C1:
							num = 2;
							continue;
							IL_00EC:
							int iFirstRow = this.m_iFirstRow;
							int iFirstColumn = this.m_iFirstColumn;
							int iLastRow = this.m_iLastRow;
							int iLastColumn = this.m_iLastColumn;
							this.ᜀ(ref iFirstRow, ref iFirstColumn, ref iLastRow, ref iLastColumn);
							this.ᜀ(iFirstRow, iFirstColumn, iLastRow, iLastColumn);
							num = 5;
						}
					}
					IL_012C:
					IL_01A0:
					return this.ᜎ;
				}
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x00031878 File Offset: 0x00030878
		internal IXLSRange[] UsedCells
		{
			get
			{
				if (true)
				{
				}
				switch (0)
				{
				default:
				{
					base.ParseData();
					List<IXLSRange> list = new List<IXLSRange>();
					int num = 0;
					IDictionaryEnumerator enumerator = this.ᜏ.GetEnumerator();
					try
					{
						int num2 = 3;
						for (;;)
						{
							DictionaryEntry dictionaryEntry;
							switch (num2)
							{
							case 0:
								goto IL_00C9;
							case 1:
								if (dictionaryEntry.Value != null)
								{
									num2 = 0;
									continue;
								}
								goto IL_00A9;
							case 2:
								if (!enumerator.MoveNext())
								{
									num2 = 5;
									continue;
								}
								dictionaryEntry = (DictionaryEntry)enumerator.Current;
								num2 = 1;
								continue;
							case 4:
								goto IL_0110;
							case 5:
								num2 = 4;
								continue;
							case 6:
								goto IL_00A9;
							}
							goto IL_0061;
							IL_00A9:
							num2 = 2;
							continue;
							IL_0061:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
							{
								IL_00C9:
								spr\u23A5 spr_u23A = dictionaryEntry.Value as spr\u23A5;
								list.Add(this.InnerGetCell(spr_u23A.ᜅ() + 1, spr_u23A.ᜄ() + 1));
								num++;
								num2 = 6;
								break;
							}
							default:
								if (false)
								{
								}
								goto IL_00A9;
							}
						}
						IL_0110:;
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
									goto IL_015A;
								case 1:
									goto IL_0158;
								case 2:
									disposable.Dispose();
									num2 = 1;
									continue;
								}
								break;
							}
						}
						IL_0158:
						IL_015A:;
					}
					return list.ToArray();
				}
				}
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x060005E9 RID: 1513 RVA: 0x00031A00 File Offset: 0x00030A00
		public IVPageBreaks VPageBreaks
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
				base.ParseData();
				return this.\u1712.VPageBreaks;
			}
		}

		/// <summary>
		/// Indicates whether worksheet is empty. Read-only.
		/// </summary>
		// Token: 0x1700022A RID: 554
		// (get) Token: 0x060005EA RID: 1514 RVA: 0x00031A4C File Offset: 0x00030A4C
		public bool IsEmpty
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
				base.ParseData();
				return this.m_iFirstRow == -1;
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x060005EB RID: 1515 RVA: 0x00031A98 File Offset: 0x00030A98
		protected internal IWorksheetCustomProperties CustomProperties
		{
			get
			{
				for (;;)
				{
					for (;;)
					{
						base.ParseData();
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (this.ᜫ == null)
								{
									num = 2;
									continue;
								}
								goto IL_0077;
							case 1:
								goto IL_0075;
							case 2:
								this.ᜫ = new spr\u256D();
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
									continue;
								}
								break;
							}
							break;
						}
					}
				}
				IL_0075:
				IL_0077:
				return this.ᜫ;
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x060005EC RID: 1516 RVA: 0x00031B24 File Offset: 0x00030B24
		internal IMigrantRange MigrantRange
		{
			get
			{
				for (;;)
				{
					for (;;)
					{
						base.ParseData();
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (true)
								{
								}
								this.ᜃ();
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
									continue;
								}
								break;
							case 1:
								goto IL_0070;
							case 2:
								if (this.ᜬ == null)
								{
									num = 0;
									continue;
								}
								goto IL_0072;
							}
							break;
						}
					}
				}
				IL_0070:
				IL_0072:
				return this.ᜬ;
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x060005ED RID: 1517 RVA: 0x00031BAC File Offset: 0x00030BAC
		// (set) Token: 0x060005EE RID: 1518 RVA: 0x00031BF0 File Offset: 0x00030BF0
		public bool AllocatedRangeIncludesFormatting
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
				return this.ᜯ;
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
				this.ᜯ = value;
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x060005EF RID: 1519 RVA: 0x00031C34 File Offset: 0x00030C34
		public PivotTablesCollection PivotTables
		{
			get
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
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 1:
							this.ᜡ = new PivotTablesCollection((spr\u2158)base.AppImplementation, this);
							num = 2;
							continue;
						case 2:
							goto IL_0071;
						}
						if (this.ᜡ != null)
						{
							break;
						}
						num = 1;
					}
					IL_0071:
					break;
				}
				}
				return this.ᜡ;
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x060005F0 RID: 1520 RVA: 0x00031CC4 File Offset: 0x00030CC4
		internal PivotTablesCollection InnerPivotTables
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
				return this.ᜡ;
			}
		}

		/// <summary>
		/// Returns all list objects in the worksheet.
		/// </summary>
		// Token: 0x17000230 RID: 560
		// (get) Token: 0x060005F1 RID: 1521 RVA: 0x00031D08 File Offset: 0x00030D08
		public IListObjects ListObjects
		{
			get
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
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							this.\u1732 = new ListObjectCollection();
							num = 2;
							continue;
						case 2:
							goto IL_0065;
						}
						if (this.\u1732 != null)
						{
							break;
						}
						num = 0;
					}
					IL_0065:
					break;
				}
				}
				return this.\u1732;
			}
		}

		/// <summary>
		/// Indicates whether current sheet is protected.
		/// </summary>
		// Token: 0x17000231 RID: 561
		// (get) Token: 0x060005F2 RID: 1522 RVA: 0x00031D8C File Offset: 0x00030D8C
		// (set) Token: 0x060005F3 RID: 1523 RVA: 0x00031DD8 File Offset: 0x00030DD8
		public override bool ProtectContents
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
				return (this.InnerProtection & SheetProtectionType.Content) == SheetProtectionType.None;
			}
			internal set
			{
				if (!value)
				{
					if (true)
					{
					}
				}
				else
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
						this.InnerProtection &= ~SheetProtectionType.Content;
						return;
					}
				}
				this.InnerProtection |= SheetProtectionType.Content;
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x060005F4 RID: 1524 RVA: 0x00031E40 File Offset: 0x00030E40
		// (remove) Token: 0x060005F5 RID: 1525 RVA: 0x00031ED4 File Offset: 0x00030ED4
		public event XlsEventHandler ColumnWidthChanged
		{
			add
			{
				for (;;)
				{
					for (;;)
					{
						XlsEventHandler xlsEventHandler = this.ᝇ;
						int num = 2;
						for (;;)
						{
							XlsEventHandler xlsEventHandler2;
							switch (num)
							{
							case 0:
								goto IL_0072;
							case 1:
								if (xlsEventHandler != xlsEventHandler2)
								{
									goto IL_0025;
								}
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
									continue;
								}
								break;
							case 2:
								goto IL_0025;
							}
							break;
							IL_0025:
							xlsEventHandler2 = xlsEventHandler;
							XlsEventHandler xlsEventHandler3 = (XlsEventHandler)Delegate.Combine(xlsEventHandler2, value);
							xlsEventHandler = Interlocked.CompareExchange<XlsEventHandler>(ref this.ᝇ, xlsEventHandler3, xlsEventHandler2);
							num = 1;
						}
					}
				}
				IL_0072:
				if (true)
				{
				}
			}
			remove
			{
				for (;;)
				{
					for (;;)
					{
						XlsEventHandler xlsEventHandler = this.ᝇ;
						int num = 0;
						for (;;)
						{
							XlsEventHandler xlsEventHandler2;
							switch (num)
							{
							case 0:
								goto IL_0025;
							case 1:
								if (xlsEventHandler != xlsEventHandler2)
								{
									goto IL_0025;
								}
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
									continue;
								}
								break;
							case 2:
								goto IL_0072;
							}
							break;
							IL_0025:
							xlsEventHandler2 = xlsEventHandler;
							XlsEventHandler xlsEventHandler3 = (XlsEventHandler)Delegate.Remove(xlsEventHandler2, value);
							xlsEventHandler = Interlocked.CompareExchange<XlsEventHandler>(ref this.ᝇ, xlsEventHandler3, xlsEventHandler2);
							num = 1;
						}
					}
				}
				IL_0072:
				if (true)
				{
				}
			}
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x060005F6 RID: 1526 RVA: 0x00031F68 File Offset: 0x00030F68
		// (remove) Token: 0x060005F7 RID: 1527 RVA: 0x00032000 File Offset: 0x00031000
		public event XlsEventHandler RowHeightChanged
		{
			add
			{
				for (;;)
				{
					for (;;)
					{
						XlsEventHandler xlsEventHandler = this.ᝈ;
						int num = 1;
						for (;;)
						{
							XlsEventHandler xlsEventHandler2;
							switch (num)
							{
							case 0:
								if (true)
								{
								}
								if (xlsEventHandler != xlsEventHandler2)
								{
									goto IL_0025;
								}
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
									continue;
								}
								break;
							case 1:
								goto IL_0025;
							case 2:
								return;
							}
							break;
							IL_0025:
							xlsEventHandler2 = xlsEventHandler;
							XlsEventHandler xlsEventHandler3 = (XlsEventHandler)Delegate.Combine(xlsEventHandler2, value);
							xlsEventHandler = Interlocked.CompareExchange<XlsEventHandler>(ref this.ᝈ, xlsEventHandler3, xlsEventHandler2);
							num = 0;
						}
					}
				}
			}
			remove
			{
				for (;;)
				{
					for (;;)
					{
						if (true)
						{
						}
						XlsEventHandler xlsEventHandler = this.ᝈ;
						int num = 0;
						for (;;)
						{
							XlsEventHandler xlsEventHandler2;
							switch (num)
							{
							case 0:
								goto IL_002D;
							case 1:
								if (xlsEventHandler != xlsEventHandler2)
								{
									goto IL_002D;
								}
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
									continue;
								}
								break;
							case 2:
								return;
							}
							break;
							IL_002D:
							xlsEventHandler2 = xlsEventHandler;
							XlsEventHandler xlsEventHandler3 = (XlsEventHandler)Delegate.Remove(xlsEventHandler2, value);
							xlsEventHandler = Interlocked.CompareExchange<XlsEventHandler>(ref this.ᝈ, xlsEventHandler3, xlsEventHandler2);
							num = 1;
						}
					}
				}
			}
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x00032098 File Offset: 0x00031098
		public IInternalWorksheet GetClonedObject(Dictionary<string, string> hashNewNames, XlsWorkbook book)
		{
			string text;
			for (;;)
			{
				text = base.Name;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0044;
					case 1:
					{
						string text2;
						if (!hashNewNames.TryGetValue(text, out text2))
						{
							goto IL_0092;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0044;
						default:
							if (false)
							{
							}
							num = 3;
							continue;
						}
						break;
					}
					case 2:
						if (hashNewNames != null)
						{
							num = 0;
							continue;
						}
						goto IL_0092;
					case 3:
					{
						string text2;
						text = text2;
						num = 4;
						continue;
					}
					case 4:
						goto IL_0042;
					}
					break;
					IL_0044:
					if (true)
					{
					}
					num = 1;
				}
			}
			IL_0042:
			IL_0092:
			return book.Worksheets[text] as IInternalWorksheet;
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x00032148 File Offset: 0x00031148
		internal new void ᜀ(sprវ A_0)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0041;
				case 1:
				{
					sprᡟ sprᡟ;
					List<spr\u21A7> list;
					sprᡟ.ᜀ(list, this);
					num = 0;
					continue;
				}
				case 3:
				{
					sprᡟ sprᡟ;
					if (sprᡟ == null)
					{
						return;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0059;
					default:
						if (false)
						{
						}
						num = 1;
						continue;
					}
					break;
				}
				case 4:
				{
					List<spr\u21A7> list = A_0.\u1713();
					sprᡟ sprᡟ = base.DataHolder;
					goto IL_0059;
				}
				}
				if (A_0 != null)
				{
					num = 4;
					continue;
				}
				return;
				IL_0059:
				num = 3;
			}
			IL_0041:
			if (true)
			{
			}
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x000321EC File Offset: 0x000311EC
		internal void \u171A()
		{
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_005C;
				case 1:
					if (this.Version == ExcelVersion.Version2010)
					{
						num = 3;
						continue;
					}
					goto IL_0081;
				case 2:
					if (true)
					{
					}
					num = 1;
					continue;
				case 3:
					goto IL_0041;
				}
				if (this.Version != ExcelVersion.Version2007)
				{
					num = 2;
					continue;
				}
				IL_0041:
				sprវ sprវ = this.m_book.DataHolder;
				this.ᜀ(sprវ);
				num = 0;
			}
			IL_005C:
			IL_0081:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_005C;
			default:
				if (false)
				{
				}
				return;
			}
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x00032298 File Offset: 0x00031298
		internal new sprᱧ ᜃ(int A_0, bool A_1)
		{
			base.ParseData();
			if (this.ᜏ != null)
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
					return this.ᜏ.Table.ᜀ(A_0, base.AppImplementation.ᜅ(), A_1, this.m_book.Version);
				}
			}
			return null;
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x00032310 File Offset: 0x00031310
		internal spr\u2502 ᜋ(int A_0)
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
			base.ParseData();
			return this.ᜃ(A_0 - 1, false);
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x00032360 File Offset: 0x00031360
		public override void UpdateExtendedFormatIndex(Dictionary<int, int> dictFormats)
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
			base.ParseData();
			base.UpdateExtendedFormatIndex(dictFormats);
			this.ᜏ.UpdateExtendedFormatIndex(dictFormats);
			this.ᜀ(this.ᜐ, dictFormats);
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x000323C4 File Offset: 0x000313C4
		public void UpdateExtendedFormatIndex(int maxCount)
		{
			int num = 1;
			switch (0)
			{
			default:
				for (;;)
				{
					base.ParseData();
					int num2 = 5;
					for (;;)
					{
						int num3;
						switch (num2)
						{
						case 0:
							goto IL_00DE;
						case 1:
						{
							spr\u216E spr_u216E;
							int defaultXFIndex;
							spr_u216E.ᜃ((ushort)defaultXFIndex);
							num2 = 3;
							continue;
						}
						case 2:
							goto IL_00DE;
						case 3:
							IL_007E:
							goto IL_0110;
						case 4:
						{
							spr\u216E spr_u216E;
							if (spr_u216E != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_0110;
						}
						case 5:
						{
							if (maxCount <= 0)
							{
								num2 = 8;
								continue;
							}
							this.ᜏ.UpdateExtendedFormatIndex(maxCount);
							int defaultXFIndex = this.m_book.DefaultXFIndex;
							num3 = 0;
							int num4 = this.ᜐ.Length;
							num2 = 0;
							continue;
						}
						case 6:
						{
							spr\u216E spr_u216E;
							if ((int)spr_u216E.ᜌ() >= maxCount)
							{
								num2 = 1;
								continue;
							}
							goto IL_0110;
						}
						case 7:
							return;
						case 8:
							goto IL_0068;
						case 9:
						{
							int num4;
							if (num3 >= num4)
							{
								num2 = 7;
								continue;
							}
							if (true)
							{
							}
							spr\u216E spr_u216E = this.ᜐ[num3];
							num2 = 4;
							continue;
						}
						case 10:
							num2 = 6;
							continue;
						}
						break;
						IL_00DE:
						num2 = 9;
						continue;
						IL_0110:
						num3++;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_007E;
						default:
							if (false)
							{
							}
							num2 = 2;
							break;
						}
					}
				}
				IL_0068:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("娶堸䌺縼倾㑀ⵂㅄ", num));
			}
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x00032540 File Offset: 0x00031540
		protected internal RangeRichTextString CreateLabelSSTRTFString(long cellIndex)
		{
			RangeRichTextString rangeRichTextString;
			for (;;)
			{
				rangeRichTextString = null;
				IXLSRange range = this.ᜏ.GetRange(cellIndex);
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0082;
					case 1:
						return rangeRichTextString;
					case 2:
						return rangeRichTextString;
					case 3:
						if (true)
						{
						}
						if (range != null)
						{
							num = 0;
							continue;
						}
						rangeRichTextString = new RangeRichTextString(base.ReservedHandle, this, cellIndex);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0082;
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
					IL_0082:
					rangeRichTextString = (RangeRichTextString)range.RichText;
					num = 2;
				}
			}
			return rangeRichTextString;
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x000325EC File Offset: 0x000315EC
		protected internal CellRange[] Find(XlsRange range, byte findValue, bool bIsError, bool bIsFindFirst)
		{
			int num = 11;
			if (range != null)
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
					base.ParseData();
					List<long> list = this.ᜏ.Find(range, findValue, bIsError, bIsFindFirst);
					return this.ᜀ(list);
				}
				}
			}
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("㍀≂⭄⁆ⱈ", num));
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x00032668 File Offset: 0x00031668
		protected internal CellRange[] Find(IXLSRange range, double findValue, FindType flags, bool bIsFindFirst)
		{
			int num = 0;
			if (true)
			{
			}
			if (range != null)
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
					base.ParseData();
					List<long> list = this.ᜏ.Find(range, findValue, flags, bIsFindFirst);
					return this.ᜀ(list);
				}
				}
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䐵夷吹嬻嬽", num));
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x000326E4 File Offset: 0x000316E4
		protected internal CellRange[] Find(XlsRange range, string findValue, FindType flags, bool bIsFindFirst)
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
			return this.ᜀ(range, findValue, flags, ExcelFindOptions.None, bIsFindFirst);
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x0003272C File Offset: 0x0003172C
		internal new CellRange[] ᜀ(IXLSRange A_0, string A_1, FindType A_2, ExcelFindOptions A_3, bool A_4)
		{
			int num = 1;
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0044;
				case 1:
					goto IL_005E;
				case 2:
					if (A_1.Length == 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_00B1;
				case 3:
					if (A_1 != null)
					{
						num2 = 5;
						continue;
					}
					goto IL_00AF;
				case 4:
					if (true)
					{
					}
					break;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B1;
					default:
						if (false)
						{
						}
						num2 = 2;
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
					num2 = 3;
				}
			}
			IL_0044:
			throw new ArgumentNullException(RecordTableEnumerator.b("䔶堸唺娼娾", num));
			IL_005E:
			IL_00AF:
			return null;
			IL_00B1:
			base.ParseData();
			List<long> list = this.ᜏ.ᜀ(A_0, A_1, A_2, A_3, A_4);
			return this.ᜀ(list);
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x0003280C File Offset: 0x0003180C
		internal new void ᜀ(IXLSRange A_0, IXLSRange A_1, CopyRangeOptions A_2, bool A_3)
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
			this.ᜀ(A_0, A_1, A_2, A_3, null);
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x00032854 File Offset: 0x00031854
		internal new void ᜀ(IXLSRange A_0, IXLSRange A_1, CopyRangeOptions A_2, bool A_3, sprᯣ A_4)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					base.ParseData();
					int num = 6;
					for (;;)
					{
						XlsRange xlsRange;
						Rectangle rectangle;
						Rectangle rectangle2;
						XlsWorksheet xlsWorksheet;
						XlsWorksheet xlsWorksheet2;
						sprủ sprủ;
						switch (num)
						{
						case 0:
						{
							int num2;
							if (num2 > xlsRange.FirstRow)
							{
								num = 18;
								continue;
							}
							goto IL_00F8;
						}
						case 1:
							if ((A_2 & CopyRangeOptions.CopyErrorIndicators) != CopyRangeOptions.None)
							{
								num = 31;
								continue;
							}
							goto IL_04AA;
						case 2:
							if ((A_2 & CopyRangeOptions.UpdateMerges) != CopyRangeOptions.None)
							{
								num = 30;
								continue;
							}
							goto IL_0415;
						case 3:
							goto IL_038C;
						case 4:
							goto IL_011E;
						case 5:
							goto IL_0415;
						case 6:
							if (A_0 == A_1)
							{
								if (true)
								{
								}
								num = 21;
								continue;
							}
							num = 13;
							continue;
						case 7:
							if (A_4 != null)
							{
								num = 19;
								continue;
							}
							goto IL_011E;
						case 8:
							if ((A_2 & CopyRangeOptions.CopyShapes) != CopyRangeOptions.None)
							{
								num = 33;
								continue;
							}
							goto IL_05AF;
						case 9:
							goto IL_00F8;
						case 10:
						{
							int num3;
							if (num3 > xlsRange.FirstColumn)
							{
								num = 29;
								continue;
							}
							goto IL_04E8;
						}
						case 11:
						{
							int num4;
							int num5;
							this.m_book.UpdateFormula(num4, rectangle, num5, rectangle2);
							num = 22;
							continue;
						}
						case 12:
							if ((A_2 & CopyRangeOptions.CopyConditionalFormats) == CopyRangeOptions.CopyConditionalFormats)
							{
								num = 27;
								continue;
							}
							goto IL_00D4;
						case 13:
							if (this.CanMove(ref A_0, A_1))
							{
								num = 17;
								continue;
							}
							goto IL_03B1;
						case 14:
							goto IL_04AA;
						case 15:
							xlsWorksheet.ᜂ(rectangle.Y + 1, rectangle.X + 1, rectangle.Height + 1, rectangle.Width + 1, rectangle2.Y + 1, rectangle2.X + 1, xlsWorksheet2, true);
							num = 3;
							continue;
						case 16:
							goto IL_03B7;
						case 17:
							xlsWorksheet2 = (XlsWorksheet)A_0.Worksheet;
							xlsWorksheet = (XlsWorksheet)A_1.Worksheet;
							num = 7;
							continue;
						case 18:
						{
							int num2;
							sprᜑ.ᜀ(xlsWorksheet2, num2);
							num = 9;
							continue;
						}
						case 19:
							A_4.ᜀ();
							num = 4;
							continue;
						case 20:
							goto IL_04E8;
						case 21:
							return;
						case 22:
							goto IL_0482;
						case 23:
							if (sprủ != null)
							{
								num = 24;
								continue;
							}
							goto IL_03B7;
						case 24:
							sprủ.ᜉ();
							num = 16;
							continue;
						case 25:
							IL_02F2:
							goto IL_00D4;
						case 26:
							if ((A_2 & CopyRangeOptions.CopyDataValidations) == CopyRangeOptions.CopyDataValidations)
							{
								num = 15;
								continue;
							}
							goto IL_038C;
						case 27:
							xlsWorksheet.ᜁ(rectangle.Y + 1, rectangle.X + 1, rectangle.Height + 1, rectangle.Width + 1, rectangle2.Y + 1, rectangle2.X + 1, xlsWorksheet2, true);
							num = 25;
							continue;
						case 28:
						{
							bool flag;
							if (flag)
							{
								num = 11;
								continue;
							}
							goto IL_0482;
						}
						case 29:
						{
							int num3;
							sprᜑ.ᜁ(xlsWorksheet2, num3);
							num = 20;
							continue;
						}
						case 30:
							XlsWorksheet.ᜀ(A_0, A_1, true);
							num = 5;
							continue;
						case 31:
							xlsWorksheet.ᜀ(rectangle.Y + 1, rectangle.X + 1, rectangle.Height + 1, rectangle.Width + 1, rectangle2.Y + 1, rectangle2.X + 1, xlsWorksheet2, true);
							num = 14;
							continue;
						case 32:
							goto IL_0355;
						case 33:
							rectangle.X++;
							rectangle.Y++;
							rectangle2.X++;
							rectangle2.Y++;
							((spr\u22F9)base.Shapes).ᜀ(xlsWorksheet2, rectangle, rectangle2, false);
							num = 32;
							continue;
						}
						break;
						IL_00D4:
						num = 28;
						continue;
						IL_011E:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02F2;
						default:
						{
							if (false)
							{
							}
							int num4 = this.m_book.AddSheetReference(xlsWorksheet);
							int num5 = this.m_book.AddSheetReference(xlsWorksheet2);
							this.m_book.AddSheetReference(xlsWorksheet);
							rectangle = Rectangle.FromLTRB(A_1.Column - 1, A_1.Row - 1, A_1.LastColumn - 1, A_1.LastRow - 1);
							rectangle2 = Rectangle.FromLTRB(A_0.Column - 1, A_0.Row - 1, A_0.LastColumn - 1, A_0.LastRow - 1);
							int row = A_0.Row;
							int row2 = A_1.Row;
							int column = A_0.Column;
							int column2 = A_1.Column;
							bool flag = (A_2 & CopyRangeOptions.UpdateFormulas) != CopyRangeOptions.None;
							xlsRange = (XlsRange)A_0;
							int num2 = 0;
							int num3 = 0;
							sprủ = this.ᜀ(A_1, A_0, ref num2, ref num3, xlsWorksheet.ᜏ);
							num = 2;
							continue;
						}
						}
						IL_00F8:
						num = 1;
						continue;
						IL_038C:
						num = 8;
						continue;
						IL_03B7:
						sprᜑ.ᜀ(xlsWorksheet2, xlsRange.FirstRow);
						sprᜑ.ᜁ(xlsWorksheet2, xlsRange.FirstColumn);
						num = 10;
						continue;
						IL_0415:
						xlsWorksheet.ᜀ(rectangle);
						xlsWorksheet2.CellRecords.ClearRange(rectangle2);
						this.ᜀ(sprủ, xlsWorksheet2.ᜏ.Table, A_3);
						num = 23;
						continue;
						IL_0482:
						num = 26;
						continue;
						IL_04AA:
						num = 12;
						continue;
						IL_04E8:
						num = 0;
					}
				}
				return;
				IL_0355:
				goto IL_05AF;
				IL_03B1:
				throw new sprṁ();
				IL_05AF:
				this.ᜃ((XlsRange)A_1, (XlsRange)A_0);
				return;
			}
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x00032E24 File Offset: 0x00031E24
		protected internal IXLSRange CopyRange(IXLSRange destination, IXLSRange source)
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
			return this.ᜁ(destination, source, CopyRangeOptions.UpdateMerges);
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x00032E68 File Offset: 0x00031E68
		internal IXLSRange ᜁ(IXLSRange A_0, IXLSRange A_1, CopyRangeOptions A_2)
		{
			int num = 11;
			switch (0)
			{
			default:
			{
				int num2 = 24;
				for (;;)
				{
					IL_0022:
					int num4;
					int num5;
					int num7;
					int num8;
					int column;
					int num9;
					int num10;
					int num13;
					int num14;
					switch (num2)
					{
					case 0:
					{
						int num3;
						if (num3 >= num4)
						{
							num2 = 7;
							continue;
						}
						int num6;
						XlsRange xlsRange = (XlsRange)A_0[num5, num6, num5 + num7 - 1, num6 + num8 - 1];
						num2 = 21;
						continue;
					}
					case 1:
						num2 = 18;
						continue;
					case 2:
						goto IL_0207;
					case 3:
						goto IL_0153;
					case 4:
						goto IL_022A;
					case 5:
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
								base.ParseData();
								num2 = 6;
								goto IL_0022;
							}
						}
						num2 = 19;
						continue;
					case 6:
					{
						if (A_1.Worksheet != this)
						{
							num2 = 3;
							continue;
						}
						XlsRange xlsRange2 = (XlsRange)A_1;
						XlsRange xlsRange = (XlsRange)A_0;
						num5 = A_0.Row;
						column = A_0.Column;
						num2 = 9;
						continue;
					}
					case 7:
						num9++;
						num5 += num7;
						num2 = 4;
						continue;
					case 8:
						return A_0;
					case 9:
					{
						XlsRange xlsRange;
						if (xlsRange.IsSingleCell)
						{
							num2 = 20;
							continue;
						}
						goto IL_034F;
					}
					case 10:
						goto IL_00A0;
					case 11:
						if (num10 % num7 == 0)
						{
							num2 = 1;
							continue;
						}
						goto IL_033B;
					case 12:
					{
						XlsRange xlsRange2;
						int num11 = num5 + xlsRange2.LastRow - xlsRange2.Row;
						int num12 = column + xlsRange2.LastColumn - xlsRange2.Column;
						XlsRange xlsRange = (XlsRange)xlsRange[num5, column, num11, num12];
						A_0 = xlsRange;
						num2 = 15;
						continue;
					}
					case 13:
						goto IL_033B;
					case 14:
						goto IL_0207;
					case 15:
						goto IL_034F;
					case 16:
					{
						XlsRange xlsRange2;
						if (!xlsRange2.IsSingleCell)
						{
							num2 = 12;
							continue;
						}
						goto IL_034F;
					}
					case 17:
					{
						if (num9 >= num13)
						{
							num2 = 8;
							continue;
						}
						int num3 = 0;
						int num6 = column;
						num2 = 14;
						continue;
					}
					case 18:
						if (num14 % num8 == 0)
						{
							num2 = 22;
							continue;
						}
						goto IL_033B;
					case 19:
						goto IL_02E9;
					case 20:
						num2 = 16;
						continue;
					case 21:
					{
						if (true)
						{
						}
						XlsRange xlsRange;
						if (!xlsRange.AreFormulaArraysNotSeparated)
						{
							num2 = 25;
							continue;
						}
						XlsRange xlsRange2;
						this.ᜀ(xlsRange2, xlsRange, A_2);
						int num3;
						num3++;
						int num6;
						num6 += num8;
						num2 = 2;
						continue;
					}
					case 22:
						num13 = num10 / num7;
						num4 = num14 / num8;
						num2 = 13;
						continue;
					case 23:
						goto IL_022A;
					case 25:
						goto IL_00E9;
					}
					if (A_0 == null)
					{
						num2 = 10;
						continue;
					}
					num2 = 5;
					continue;
					IL_0207:
					num2 = 0;
					continue;
					IL_022A:
					num2 = 17;
					continue;
					IL_033B:
					num9 = 0;
					num2 = 23;
					continue;
					IL_034F:
					num10 = A_0.LastRow - num5 + 1;
					num14 = A_0.LastColumn - column + 1;
					num7 = A_1.LastRow - A_1.Row + 1;
					num8 = A_1.LastColumn - A_1.Column + 1;
					num13 = 1;
					num4 = 1;
					num2 = 11;
				}
				IL_00A0:
				throw new ArgumentNullException(RecordTableEnumerator.b("╀♂㙄㍆⁈╊ⱌ㭎㡐㱒㭔", num));
				IL_00E9:
				throw new sprṁ();
				IL_0153:
				XlsWorksheet xlsWorksheet = (XlsWorksheet)A_1.Worksheet;
				return xlsWorksheet.CopyRange(A_0, A_1);
				IL_02E9:
				throw new ArgumentNullException(RecordTableEnumerator.b("㉀ⱂい㕆⩈⹊", num));
			}
			}
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x0003322C File Offset: 0x0003222C
		private new void ᜂ(int A_0, int A_1, int A_2, int A_3, int A_4, int A_5, XlsWorksheet A_6, bool A_7)
		{
			int num = 8;
			switch (0)
			{
			default:
			{
				int num2 = 6;
				for (;;)
				{
					XlsDataValidationTable dvtable;
					bool flag;
					bool flag2;
					bool flag3;
					bool flag4;
					switch (num2)
					{
					case 0:
						if (this.ᜟ != null)
						{
							num2 = 13;
							continue;
						}
						num2 = 3;
						continue;
					case 1:
						if (dvtable.Count == 0)
						{
							num2 = 9;
							continue;
						}
						return;
					case 2:
						dvtable = A_6.DVTable;
						num2 = 20;
						continue;
					case 3:
						flag = true;
						goto IL_026D;
					case 4:
						num2 = 8;
						continue;
					case 5:
						num2 = 27;
						continue;
					case 7:
						goto IL_00CC;
					case 8:
						if (A_5 != 2147483647)
						{
							num2 = 23;
							continue;
						}
						return;
					case 9:
						A_6.ᜟ = null;
						num2 = 14;
						continue;
					case 10:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0359;
						default:
							if (false)
							{
							}
							if (this.ᜟ.Count == 0)
							{
								num2 = 31;
								continue;
							}
							goto IL_028F;
						}
						break;
					case 11:
						return;
					case 12:
						num2 = 19;
						continue;
					case 13:
						num2 = 24;
						continue;
					case 14:
						return;
					case 15:
						if (flag2)
						{
							num2 = 2;
							continue;
						}
						goto IL_00CC;
					case 16:
						flag3 = dvtable.Count == 0;
						goto IL_021E;
					case 17:
						if (A_0 != -1)
						{
							num2 = 12;
							continue;
						}
						return;
					case 18:
						goto IL_0359;
					case 19:
						if (A_4 == -1)
						{
							num2 = 29;
							continue;
						}
						dvtable = A_6.ᜟ;
						num2 = 0;
						continue;
					case 20:
						goto IL_00CC;
					case 21:
					{
						Rectangle rectangle = new Rectangle(A_5 - 1, A_4 - 1, A_3, A_2);
						dvtable.Remove(new Rectangle[] { rectangle });
						if (true)
						{
						}
						num2 = 7;
						continue;
					}
					case 22:
						flag3 = true;
						goto IL_021E;
					case 23:
						num2 = 17;
						continue;
					case 24:
						flag = this.ᜟ.Count == 0;
						goto IL_026D;
					case 25:
						goto IL_00C7;
					case 26:
						if (flag4)
						{
							num2 = 5;
							continue;
						}
						goto IL_02D2;
					case 27:
						if (flag2)
						{
							num2 = 11;
							continue;
						}
						goto IL_02D2;
					case 28:
						goto IL_028F;
					case 29:
						goto IL_032A;
					case 30:
						num2 = 16;
						continue;
					case 31:
						this.ᜟ = null;
						num2 = 28;
						continue;
					case 32:
						if (dvtable != null)
						{
							num2 = 30;
							continue;
						}
						num2 = 22;
						continue;
					case 33:
						if (flag4)
						{
							num2 = 21;
							continue;
						}
						num2 = 15;
						continue;
					}
					if (A_6 == null)
					{
						num2 = 25;
						continue;
					}
					A_6.ParseData();
					base.ParseData();
					num2 = 18;
					continue;
					IL_00CC:
					this.ᜟ.ᜀ(dvtable, A_0, A_1, A_4, A_5, A_2, A_3, A_7);
					num2 = 10;
					continue;
					IL_021E:
					flag2 = flag3;
					num2 = 26;
					continue;
					IL_026D:
					flag4 = flag;
					num2 = 32;
					continue;
					IL_028F:
					num2 = 1;
					continue;
					IL_02D2:
					num2 = 33;
					continue;
					IL_0359:
					if (A_1 == 2147483647)
					{
						return;
					}
					num2 = 4;
				}
				IL_00C7:
				throw new ArgumentNullException(RecordTableEnumerator.b("娽┿ㅁぃᕅ⁇⽉⥋㩍", num));
				IL_032A:
				return;
			}
			}
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x00033610 File Offset: 0x00032610
		internal new void ᜀ(XlsRange A_0, XlsRange A_1, CopyRangeOptions A_2)
		{
			int num = 12;
			switch (0)
			{
			default:
			{
				int num2 = 10;
				for (;;)
				{
					IL_0022:
					sprủ sprủ;
					int row;
					int column;
					int num3;
					int num4;
					int row2;
					int column2;
					XlsWorksheet xlsWorksheet;
					Rectangle rectangle;
					switch (num2)
					{
					case 0:
						goto IL_038F;
					case 1:
						if (sprủ != null)
						{
							num2 = 4;
							continue;
						}
						return;
					case 2:
						goto IL_0276;
					case 3:
						goto IL_0271;
					case 4:
						if (true)
						{
						}
						sprủ.ᜉ();
						num2 = 3;
						continue;
					case 5:
						if ((A_2 & CopyRangeOptions.CopyDataValidations) != CopyRangeOptions.None)
						{
							num2 = 8;
							continue;
						}
						goto IL_01C0;
					case 6:
						if ((A_2 & CopyRangeOptions.CopyErrorIndicators) == CopyRangeOptions.CopyErrorIndicators)
						{
							num2 = 27;
							continue;
						}
						goto IL_00D0;
					case 7:
						goto IL_00F8;
					case 8:
						this.ᜂ(row, column, num3, num4, row2, column2, xlsWorksheet, false);
						num2 = 23;
						continue;
					case 9:
						this.ᜁ(row, column, num3, num4, row2, column2, xlsWorksheet, false);
						num2 = 15;
						continue;
					case 11:
					{
						Dictionary<spr\u225F, object> dictionary;
						xlsWorksheet.ᜀ(dictionary.Keys, true);
						num2 = 7;
						continue;
					}
					case 12:
						goto IL_033C;
					case 13:
						this.ᜀ(A_1, A_0);
						num2 = 2;
						continue;
					case 14:
					{
						Dictionary<spr\u225F, object> dictionary;
						if (dictionary != null)
						{
							num2 = 24;
							continue;
						}
						goto IL_00F8;
					}
					case 15:
						goto IL_0165;
					case 16:
					{
						Dictionary<spr\u225F, object> dictionary;
						if (dictionary.Count > 0)
						{
							num2 = 11;
							continue;
						}
						goto IL_00F8;
					}
					case 17:
						if ((A_2 & CopyRangeOptions.UpdateMerges) != CopyRangeOptions.None)
						{
							num2 = 13;
							continue;
						}
						goto IL_0276;
					case 18:
						if (A_1 == null)
						{
							num2 = 12;
							continue;
						}
						num2 = 21;
						continue;
					case 19:
						if ((A_2 & CopyRangeOptions.CopyShapes) != CopyRangeOptions.None)
						{
							num2 = 22;
							continue;
						}
						goto IL_038F;
					case 20:
						goto IL_00CB;
					case 21:
					{
						if (!A_1.AreFormulaArraysNotSeparated)
						{
							num2 = 25;
							continue;
						}
						base.ParseData();
						num3 = A_0.LastRow - A_0.Row + 1;
						num4 = A_0.LastColumn - A_0.Column + 1;
						sprủ = this.ᜏ.ᜀ(A_1, A_0, out rectangle);
						Dictionary<spr\u225F, object> dictionary = A_1.FormulaArrays;
						xlsWorksheet = (XlsWorksheet)A_1.Worksheet;
						num2 = 17;
						continue;
					}
					case 22:
					{
						Rectangle rectangle2 = new Rectangle(column, row, num4 - 1, num3 - 1);
						Rectangle rectangle3 = rectangle2;
						rectangle3.X = column2;
						rectangle3.Y = row2;
						spr\u22F9 spr_u22F = (spr\u22F9)base.Shapes;
						spr_u22F.ᜀ(xlsWorksheet, rectangle2, rectangle3, true);
						num2 = 0;
						continue;
					}
					case 23:
						goto IL_01C0;
					case 24:
						num2 = 16;
						continue;
					case 25:
						goto IL_0160;
					case 26:
						if ((A_2 & CopyRangeOptions.CopyConditionalFormats) == CopyRangeOptions.CopyConditionalFormats)
						{
							num2 = 9;
							continue;
						}
						goto IL_0165;
					case 27:
						this.ᜀ(row, column, num3, num4, row2, column2, xlsWorksheet, false);
						num2 = 28;
						continue;
					case 28:
						goto IL_00D0;
					}
					while (A_0 == null)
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
							num2 = 20;
							goto IL_0022;
						}
					}
					num2 = 18;
					continue;
					IL_00D0:
					num2 = 26;
					continue;
					IL_00F8:
					column2 = A_1.Column;
					row2 = A_1.Row;
					row = A_0.Row;
					column = A_0.Column;
					num2 = 19;
					continue;
					IL_0165:
					num2 = 5;
					continue;
					IL_01C0:
					this.ᜀ(row, column, num3, num4, row2, column2, xlsWorksheet, sprủ, rectangle, A_2);
					num2 = 1;
					continue;
					IL_0276:
					num2 = 14;
					continue;
					IL_038F:
					A_1.ClearContents();
					num2 = 6;
				}
				IL_00CB:
				throw new ArgumentNullException(RecordTableEnumerator.b("ㅁ⭃㍅㩇⥉⥋", num));
				IL_0160:
				throw new sprṁ(RecordTableEnumerator.b("Ł╃⡅潇㹉汋ⵍ㽏≑ⵓ癕ⱗ㕙籛㩝՟ᅡ\u1063ཥ٧୩ᡫݭὯᱱ味ѵ\u1977ᑹ᭻᭽깿", num));
				IL_0271:
				return;
				IL_033C:
				throw new ArgumentNullException(RecordTableEnumerator.b("♁⅃㕅㱇⍉≋⽍\u244f㭑㭓㡕", num));
			}
			}
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x00033A48 File Offset: 0x00032A48
		private void ᜁ(int A_0, int A_1, int A_2, int A_3, int A_4, int A_5, XlsWorksheet A_6, bool A_7)
		{
			int num = 16;
			switch (0)
			{
			default:
			{
				int num2 = 22;
				for (;;)
				{
					int num3;
					int index;
					XlsConditionalFormats xlsConditionalFormats2;
					Rectangle rectangle;
					Rectangle rectangle2;
					switch (num2)
					{
					case 0:
						if (A_0 != -1)
						{
							num2 = 10;
							continue;
						}
						return;
					case 1:
						goto IL_024E;
					case 2:
						goto IL_034E;
					case 3:
						goto IL_00A8;
					case 4:
						num2 = 8;
						continue;
					case 5:
					{
						int num4;
						if (num3 >= num4)
						{
							num2 = 23;
							continue;
						}
						XlsConditionalFormats xlsConditionalFormats = this.ᜪ[num3];
						int num5 = A_5 - A_1;
						int num6 = A_4 - A_0;
						index = A_6.Index;
						XlsWorksheetConditionalFormats conditionalFormats;
						xlsConditionalFormats2 = xlsConditionalFormats.ᜀ(A_0, A_1, A_2, A_3, A_7, num6, num5, conditionalFormats);
						num2 = 13;
						continue;
					}
					case 6:
					{
						XlsWorksheetConditionalFormats conditionalFormats;
						conditionalFormats.Add(xlsConditionalFormats2);
						num2 = 24;
						continue;
					}
					case 7:
					{
						XlsConditionalFormats xlsConditionalFormats;
						this.ᜪ.ᜀ(xlsConditionalFormats);
						num3--;
						int num4;
						num4--;
						num2 = 1;
						continue;
					}
					case 8:
						if (xlsConditionalFormats2[0].FormatType == ConditionalFormatType.Formula)
						{
							num2 = 2;
							continue;
						}
						goto IL_00AD;
					case 9:
						num2 = 0;
						continue;
					case 10:
						num2 = 20;
						continue;
					case 11:
						goto IL_024C;
					case 12:
						if (xlsConditionalFormats2 != null)
						{
							num2 = 4;
							continue;
						}
						goto IL_00AD;
					case 13:
						if (!A_7)
						{
							num2 = 14;
							continue;
						}
						goto IL_00AD;
					case 14:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_034E;
						default:
						{
							if (false)
							{
							}
							rectangle = new Rectangle(A_1 - 1, A_0 - 1, A_3, A_2);
							rectangle2 = new Rectangle(A_1 - 1, A_0 - 1, 0, 0);
							int num5;
							int num6;
							rectangle2.Offset(num5, num6);
							num2 = 12;
							continue;
						}
						}
						break;
					case 15:
						if (xlsConditionalFormats2 != null)
						{
							num2 = 6;
							continue;
						}
						goto IL_0197;
					case 16:
					{
						XlsConditionalFormats xlsConditionalFormats;
						if (xlsConditionalFormats.IsEmpty)
						{
							num2 = 7;
							continue;
						}
						goto IL_024E;
					}
					case 17:
						if (A_5 != 2147483647)
						{
							num2 = 9;
							continue;
						}
						return;
					case 18:
						num2 = 17;
						continue;
					case 19:
						goto IL_0272;
					case 20:
					{
						if (A_4 == -1)
						{
							num2 = 11;
							continue;
						}
						XlsWorksheetConditionalFormats conditionalFormats = A_6.ConditionalFormats;
						num3 = 0;
						int num4 = this.ᜪ.Count;
						num2 = 19;
						continue;
					}
					case 21:
						goto IL_00AD;
					case 23:
						return;
					case 24:
						goto IL_0197;
					case 25:
						goto IL_0272;
					case 26:
						if (A_1 != 2147483647)
						{
							num2 = 18;
							continue;
						}
						return;
					}
					if (A_6 == null)
					{
						num2 = 3;
						continue;
					}
					A_6.\u171A();
					this.\u171A();
					num2 = 26;
					continue;
					IL_00AD:
					num2 = 16;
					continue;
					IL_0197:
					num3++;
					num2 = 25;
					continue;
					IL_024E:
					num2 = 15;
					continue;
					IL_0272:
					if (true)
					{
					}
					num2 = 5;
					continue;
					IL_034E:
					xlsConditionalFormats2.ᜀ(index, index, rectangle, index, rectangle2);
					num2 = 21;
				}
				IL_00A8:
				throw new ArgumentNullException(RecordTableEnumerator.b("≅ⵇ㥉㡋ᵍ㡏㝑ㅓ≕", num));
				IL_024C:
				return;
			}
			}
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x00033DC8 File Offset: 0x00032DC8
		private new void ᜀ(int A_0, int A_1, int A_2, int A_3, int A_4, int A_5, XlsWorksheet A_6, bool A_7)
		{
			int num = 2;
			switch (0)
			{
			default:
			{
				int num2 = 1;
				for (;;)
				{
					int num3;
					int num4;
					spr\u1F7E spr_u1F7E;
					spr\u1F7E spr_u1F7E2;
					List<Rectangle> list;
					switch (num2)
					{
					case 0:
						if (num3 >= A_2)
						{
							num2 = 16;
							continue;
						}
						num4 = 0;
						num2 = 11;
						continue;
					case 2:
					{
						if (num4 >= A_3)
						{
							num2 = 20;
							continue;
						}
						Rectangle rectangle = new Rectangle(A_1 + num4 - 1, A_0 + num3 - 1, 0, 0);
						Rectangle[] array = new Rectangle[] { rectangle };
						spr_u1F7E = this.ᜮ.ᜀ(array);
						num2 = 13;
						continue;
					}
					case 3:
						goto IL_008D;
					case 4:
						goto IL_00F6;
					case 5:
						goto IL_0138;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0138;
						default:
							if (false)
							{
							}
							num2 = 9;
							continue;
						}
						break;
					case 7:
						goto IL_014A;
					case 8:
						if (true)
						{
						}
						spr_u1F7E2.ᜃ(list);
						num2 = 5;
						continue;
					case 9:
						if (A_7)
						{
							num2 = 17;
							continue;
						}
						goto IL_016E;
					case 10:
						goto IL_016E;
					case 11:
						goto IL_00F6;
					case 12:
						if (spr_u1F7E2 != null)
						{
							num2 = 15;
							continue;
						}
						goto IL_0092;
					case 13:
						if (spr_u1F7E != null)
						{
							num2 = 6;
							continue;
						}
						goto IL_0138;
					case 14:
						if (spr_u1F7E2.ᜁ() != spr_u1F7E.ᜁ())
						{
							num2 = 8;
							continue;
						}
						goto IL_0092;
					case 15:
						num2 = 14;
						continue;
					case 16:
						return;
					case 17:
					{
						Rectangle[] array;
						spr_u1F7E.ᜀ(array);
						num2 = 10;
						continue;
					}
					case 18:
						goto IL_014A;
					case 19:
						goto IL_0138;
					case 20:
						num3++;
						num2 = 18;
						continue;
					}
					if (A_6 == null)
					{
						num2 = 3;
						continue;
					}
					num3 = 0;
					num2 = 7;
					continue;
					IL_0092:
					spr_u1F7E.ᜃ(list);
					spr\u2622 spr_u;
					spr_u.ᜀ(spr_u1F7E);
					num2 = 19;
					continue;
					IL_00F6:
					num2 = 2;
					continue;
					IL_0138:
					num4++;
					num2 = 4;
					continue;
					IL_014A:
					num2 = 0;
					continue;
					IL_016E:
					spr_u1F7E = new spr\u1F7E(spr_u1F7E.ᜁ());
					list = new List<Rectangle>();
					Rectangle rectangle2 = new Rectangle(A_5 + num4 - 1, A_4 + num3 - 1, 0, 0);
					list.Add(rectangle2);
					spr_u = A_6.ᜮ;
					spr_u1F7E2 = spr_u.ᜀ(new Rectangle[] { rectangle2 });
					num2 = 12;
				}
				IL_008D:
				throw new ArgumentNullException(RecordTableEnumerator.b("尷弹伻䨽ጿ⩁⅃⍅㱇", num));
			}
			}
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x000340C4 File Offset: 0x000330C4
		internal new void ᜀ(spr\u23A5 A_0, string A_1, IDictionary A_2, long A_3, XlsWorkbook A_4, Dictionary<int, int> A_5, CopyRangeOptions A_6)
		{
			if (true)
			{
			}
			for (;;)
			{
				base.ParseData();
				this.ᜏ.ᜀ(A_0, A_1, A_2, A_3, A_4, A_5, A_6);
				A_0.ᜄ();
				A_0.ᜅ();
				XlsRange range = this.ᜏ.GetRange(A_3);
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						if (range == null)
						{
							return;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0091;
						default:
							if (false)
							{
							}
							num = 2;
							continue;
						}
						break;
					case 2:
						goto IL_0091;
					}
					break;
					IL_0091:
					range.\u171B();
					num = 0;
				}
			}
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x00034178 File Offset: 0x00033178
		internal new void ᜀ(int A_0, int A_1, int A_2, int A_3, int A_4, int A_5, XlsWorksheet A_6, sprủ A_7, Rectangle A_8, CopyRangeOptions A_9)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					base.ParseData();
					Dictionary<int, int> dictionary = null;
					Dictionary<int, int> dictionary2 = null;
					bool flag = (A_9 & CopyRangeOptions.CopyStyles) != CopyRangeOptions.None;
					int num = 15;
					for (;;)
					{
						Dictionary<long, long> dictionary3;
						int num4;
						int num6;
						spr\u225F spr_u225F;
						int num8;
						int num9;
						int num11;
						spr\u23A5 spr_u23A;
						spr\u23A5 spr_u23A2;
						int num12;
						sprᱧ sprᱧ2;
						XlsCellRecordCollection cellRecords;
						int num15;
						switch (num)
						{
						case 0:
						{
							long num2;
							if (dictionary3.ContainsKey(num2))
							{
								num = 25;
								continue;
							}
							int num3 = num4 - 1;
							int num5 = num6 - 1;
							long num7 = sprṔ.ᜀ(num5, num3);
							dictionary3[num2] = num7;
							spr_u225F.ᜃ(Math.Max(spr_u225F.ᜈ(), A_1 - 1) + num8);
							spr_u225F.ᜂ(Math.Max(spr_u225F.ᜉ(), A_0 - 1) + num9);
							spr_u225F.ᜁ(Math.Min(spr_u225F.ᜀ(), A_1 + A_3 - 2));
							spr\u225F spr_u225F2 = spr_u225F;
							spr_u225F2.ᜁ(spr_u225F2.ᜀ() + num8);
							spr_u225F.ᜀ(Math.Min(spr_u225F.ᜍ(), A_0 + A_2 - 2));
							spr\u225F spr_u225F3 = spr_u225F;
							spr_u225F3.ᜀ(spr_u225F3.ᜍ() + num9);
							num = 27;
							continue;
						}
						case 1:
							goto IL_01E5;
						case 2:
							goto IL_0464;
						case 3:
							goto IL_02CE;
						case 4:
							return;
						case 5:
						{
							sprᱧ sprᱧ;
							int num10;
							spr_u23A = sprᱧ.ᜆ(num10 - 1, num11);
							goto IL_03F9;
						}
						case 6:
							if (spr_u23A2.get_TypeCode() == TBIFFRecord.Formula)
							{
								num = 12;
								continue;
							}
							goto IL_01E5;
						case 7:
							spr_u23A = null;
							goto IL_03F9;
						case 8:
							goto IL_00D2;
						case 9:
						{
							if (num12 >= A_3)
							{
								num = 23;
								continue;
							}
							num6 = A_5 + num12;
							int num10 = A_1 + num12;
							long num13 = sprṔ.ᜀ(num6, num4);
							int num14;
							sprủ sprủ = this.ᜀ(num14, num10, A_8, A_7, this.ᜏ.Table);
							sprᱧ sprᱧ = sprủ.ᜄ().ᜁ(num14 - 1);
							num = 18;
							continue;
						}
						case 10:
							goto IL_04E5;
						case 11:
							num = 7;
							continue;
						case 12:
						{
							sprủ sprủ;
							spr_u225F = sprủ.ᜀ(spr_u23A2);
							num = 24;
							continue;
						}
						case 13:
							goto IL_01E5;
						case 14:
							goto IL_02FC;
						case 15:
							if (flag)
							{
								num = 29;
								continue;
							}
							goto IL_04E5;
						case 16:
						{
							int num3;
							int num5;
							sprᱧ2.ᜀ(num6 - 1, num3, num5, base.ReservedHandle.\u171D());
							num = 13;
							continue;
						}
						case 17:
							if (sprᱧ2 != null)
							{
								num = 16;
								continue;
							}
							goto IL_01E5;
						case 18:
						{
							sprᱧ sprᱧ;
							if (sprᱧ == null)
							{
								num = 11;
								continue;
							}
							num = 5;
							continue;
						}
						case 19:
						{
							sprᱧ sprᱧ;
							int num10;
							string text = sprᱧ.ᜌ(num10 - 1);
							long num13;
							A_6.ᜀ(spr_u23A2, text, dictionary2, num13, this.m_book, dictionary, A_9);
							num = 6;
							continue;
						}
						case 20:
						{
							if (spr_u23A2 != null)
							{
								num = 19;
								continue;
							}
							long num13;
							cellRecords.Remove(num13);
							num = 1;
							continue;
						}
						case 21:
							goto IL_00D2;
						case 22:
							goto IL_02FC;
						case 23:
							if (true)
							{
							}
							num15++;
							num = 14;
							continue;
						case 24:
							if (spr_u225F != null)
							{
								num = 26;
								continue;
							}
							goto IL_01E5;
						case 25:
						{
							long num2;
							long num16 = dictionary3[num2];
							int num3 = sprṔ.ᜁ(num16);
							int num5 = sprṔ.ᜀ(num16);
							num = 8;
							continue;
						}
						case 26:
						{
							long num2 = sprṔ.ᜀ(spr_u225F.ᜈ(), spr_u225F.ᜉ());
							int num3 = 0;
							int num5 = 0;
							num = 0;
							continue;
						}
						case 27:
							if ((A_9 & CopyRangeOptions.UpdateFormulas) != CopyRangeOptions.None)
							{
								num = 30;
								continue;
							}
							goto IL_0464;
						case 28:
						{
							if (num15 >= A_2)
							{
								num = 4;
								continue;
							}
							num4 = A_4 + num15;
							int num14 = A_0 + num15;
							num12 = 0;
							num = 31;
							continue;
						}
						case 29:
							dictionary2 = this.ᜀ(A_0, A_1, A_2, A_3, A_6, out dictionary);
							num = 10;
							continue;
						case 30:
							this.ᜀ(spr_u225F, A_6, num9, num8);
							num = 2;
							continue;
						case 31:
							goto IL_02CE;
						}
						break;
						IL_00D2:
						sprủ sprủ2;
						sprᱧ2 = sprủ2.ᜄ().ᜁ(num4 - 1);
						num = 17;
						continue;
						IL_01E5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00D2;
						}
						if (false)
						{
						}
						num12++;
						num = 3;
						continue;
						IL_02CE:
						num = 9;
						continue;
						IL_02FC:
						num = 28;
						continue;
						IL_03F9:
						spr_u23A2 = spr_u23A;
						num = 20;
						continue;
						IL_0464:
						sprᱧ sprᱧ3 = sprủ2.ᜄ().ᜁ(num4 - 1);
						sprᱧ3.ᜀ(num6 - 1, spr_u225F, base.ReservedHandle.\u171D());
						num = 21;
						continue;
						IL_04E5:
						cellRecords = A_6.CellRecords;
						num8 = A_5 - A_1;
						num9 = A_4 - A_0;
						dictionary3 = new Dictionary<long, long>();
						sprủ2 = A_6.CellRecords.Table;
						num11 = base.ReservedHandle.\u171D();
						num15 = 0;
						num = 22;
					}
				}
				return;
			}
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x000346D4 File Offset: 0x000336D4
		internal new void ᜀ(ICollection<spr\u225F> A_0, bool A_1)
		{
			int num = 11;
			int num2 = 1;
			for (;;)
			{
				IEnumerator<spr\u225F> enumerator;
				switch (num2)
				{
				case 0:
					try
					{
						num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								num2 = 2;
								continue;
							case 2:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									continue;
								default:
									goto IL_00B9;
								}
								break;
							case 4:
							{
								if (!enumerator.MoveNext())
								{
									num2 = 0;
									continue;
								}
								spr\u225F spr_u225F = enumerator.Current;
								this.ᜀ(spr_u225F, A_1);
								num2 = 3;
								continue;
							}
							}
							IL_0081:
							num2 = 4;
							continue;
							goto IL_0081;
						}
						IL_00B9:
						if (false)
						{
						}
						return;
					}
					finally
					{
						num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								enumerator.Dispose();
								num2 = 1;
								continue;
							case 1:
								goto IL_00F8;
							}
							if (enumerator == null)
							{
								break;
							}
							num2 = 0;
						}
						IL_00F8:;
					}
					goto IL_00FB;
				case 2:
					goto IL_003D;
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				IL_00FB:
				if (true)
				{
				}
				base.ParseData();
				enumerator = A_0.GetEnumerator();
				num2 = 0;
			}
			IL_003D:
			throw new ArgumentNullException(RecordTableEnumerator.b("≀ⱂ⥄ᕆⱈ♊≌㥎㑐", num));
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x00034828 File Offset: 0x00033828
		internal new void ᜀ(spr\u225F A_0, bool A_1)
		{
			int num = 0;
			switch (0)
			{
			default:
				for (;;)
				{
					base.ParseData();
					if (true)
					{
					}
					int num2 = 8;
					for (;;)
					{
						int num3;
						int num4;
						int num6;
						int num7;
						int num8;
						switch (num2)
						{
						case 0:
							goto IL_0098;
						case 1:
							goto IL_0093;
						case 2:
						{
							if (num3 > num4)
							{
								num2 = 12;
								continue;
							}
							int num5 = num6;
							num2 = 7;
							continue;
						}
						case 3:
							goto IL_016B;
						case 4:
							num3++;
							num2 = 3;
							continue;
						case 5:
							goto IL_018D;
						case 6:
							if (A_1)
							{
								num2 = 11;
								continue;
							}
							goto IL_018D;
						case 7:
							goto IL_0098;
						case 8:
							if (A_0 != null)
							{
								num7 = A_0.ᜉ() + 1;
								num6 = A_0.ᜈ() + 1;
								num4 = A_0.ᜍ() + 1;
								num8 = A_0.ᜀ() + 1;
								num2 = 6;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_019E;
							default:
								if (false)
								{
								}
								num2 = 1;
								continue;
							}
							break;
						case 9:
						{
							int num5;
							if (num5 > num8)
							{
								num2 = 4;
								continue;
							}
							this.ᜏ.ᜁ(num3, num5, null);
							num5++;
							num2 = 0;
							continue;
						}
						case 10:
							goto IL_016B;
						case 11:
							goto IL_019E;
						case 12:
							return;
						}
						break;
						IL_0098:
						num2 = 9;
						continue;
						IL_016B:
						num2 = 2;
						continue;
						IL_018D:
						num3 = num7;
						num2 = 10;
						continue;
						IL_019E:
						this.AllocatedRange[num7, num6, num4, num8].Text = "";
						num2 = 5;
					}
				}
				IL_0093:
				throw new ArgumentNullException(RecordTableEnumerator.b("䐵崷夹医䰽\u243f", num));
			}
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x000349FC File Offset: 0x000339FC
		internal new Ptg[] ᜀ(Ptg[] A_0, int A_1, int A_2)
		{
			int num = 3;
			switch (0)
			{
			default:
			{
				int num2 = 0;
				for (;;)
				{
					Ptg[] array;
					bool flag;
					int num3;
					bool flag2;
					int num4;
					switch (num2)
					{
					case 1:
						goto IL_0135;
					case 2:
						if (true)
						{
						}
						if (A_1 == 0)
						{
							num2 = 13;
							continue;
						}
						num2 = 6;
						continue;
					case 3:
						return array;
					case 4:
						if (flag)
						{
							goto IL_0096;
						}
						array[num3] = (Ptg)A_0[num3].Clone();
						num2 = 9;
						continue;
					case 5:
						goto IL_006D;
					case 6:
						flag2 = true;
						goto IL_0184;
					case 7:
						goto IL_0135;
					case 8:
						array[num3] = A_0[num3].Offset(A_1, A_2, this.m_book);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0096;
						default:
							if (false)
							{
							}
							num2 = 10;
							continue;
						}
						break;
					case 9:
						goto IL_00D2;
					case 10:
						goto IL_00D2;
					case 11:
						if (num3 >= num4)
						{
							num2 = 3;
							continue;
						}
						num2 = 4;
						continue;
					case 12:
						flag2 = A_2 != 0;
						goto IL_0184;
					case 13:
						num2 = 12;
						continue;
					}
					if (A_0 == null)
					{
						num2 = 5;
						continue;
					}
					base.ParseData();
					num2 = 2;
					continue;
					IL_0096:
					num2 = 8;
					continue;
					IL_00D2:
					num3++;
					num2 = 1;
					continue;
					IL_0135:
					num2 = 11;
					continue;
					IL_0184:
					flag = flag2;
					array = new Ptg[A_0.Length];
					num3 = 0;
					num4 = A_0.Length;
					num2 = 7;
				}
				IL_006D:
				throw new ArgumentNullException(RecordTableEnumerator.b("堸䤺似社⹀ㅂ⡄㉆╈⩊", num));
			}
			}
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x00034BAC File Offset: 0x00033BAC
		public override void UpdateFormula(int currentIndex, int srcIndex, Rectangle srcRect, int destIndex, Rectangle destRect)
		{
			for (;;)
			{
				IL_0030:
				base.ParseData();
				this.ᜏ.UpdateFormula(currentIndex, srcIndex, srcRect, destIndex, destRect);
				base.UpdateFormula(currentIndex, srcIndex, srcRect, destIndex, destRect);
				int num = 2;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0030;
					default:
						if (false)
						{
						}
						switch (num)
						{
						case 0:
							this.ᜪ.ᜀ(currentIndex, srcIndex, srcRect, destIndex, destRect);
							num = 1;
							continue;
						case 1:
							goto IL_0096;
						case 2:
							if (this.ᜪ != null)
							{
								num = 0;
								continue;
							}
							goto IL_0098;
						}
						goto IL_0030;
					}
				}
			}
			IL_0096:
			IL_0098:
			if (true)
			{
			}
		}

		/// <summary>
		/// Autofits the column width.
		/// </summary>
		/// <param name="rowIndex">Row index</param>
		// Token: 0x06000612 RID: 1554 RVA: 0x00034C5C File Offset: 0x00033C5C
		public void AutoFitRow(int rowIndex)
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
			int column = this.AllocatedRange.Column;
			int lastColumn = this.AllocatedRange.LastColumn;
			this.AutofitRow(rowIndex, column, lastColumn, true);
		}

		/// <summary>
		/// Autofits the column width.
		/// </summary>
		/// <param name="colIndex">Column index.</param>
		// Token: 0x06000613 RID: 1555 RVA: 0x00034CBC File Offset: 0x00033CBC
		public void AutoFitColumn(int columnIndex)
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
			this.AutofitColumn(columnIndex, this.AllocatedRange.Row, this.AllocatedRange.LastRow);
		}

		/// <summary>
		/// Autofits column.
		/// </summary>
		/// <param name="columnIndex">Column index.</param>
		/// <param name="firstRow">One-based index of the first row to be used for autofit operation.</param>
		/// <param name="lastRow">One-based index of the last row to be used for autofit operation.</param>
		// Token: 0x06000614 RID: 1556 RVA: 0x00034D14 File Offset: 0x00033D14
		public void AutofitColumn(int columnIndex, int firstRow, int lastRow)
		{
			int num = 11;
			switch (0)
			{
			default:
			{
				int num2 = 19;
				double num3;
				for (;;)
				{
					int num5;
					switch (num2)
					{
					case 0:
						num3 = 255.0;
						num2 = 8;
						continue;
					case 1:
					{
						SizeF sizeF;
						SizeF sizeF2;
						if (sizeF.Width < sizeF2.Width)
						{
							num2 = 18;
							continue;
						}
						goto IL_0155;
					}
					case 2:
						if (firstRow != 0)
						{
							num2 = 21;
							continue;
						}
						return;
					case 3:
					{
						long num4;
						RichTextString richTextString;
						bool flag;
						SizeF sizeF2 = this.ᜀ(num4, false, richTextString, false, out flag);
						num2 = 1;
						continue;
					}
					case 4:
						num2 = 5;
						continue;
					case 5:
					{
						if (firstRow > lastRow)
						{
							num2 = 13;
							continue;
						}
						SizeF sizeF = new SizeF(0f, 0f);
						RichTextString richTextString = new RichTextString(base.AppImplementation, this, false, true);
						bool flag = false;
						num5 = firstRow;
						num2 = 7;
						continue;
					}
					case 6:
					{
						long num4;
						if (this.ᜏ.Contains(num4))
						{
							num2 = 3;
							continue;
						}
						goto IL_0155;
					}
					case 7:
						goto IL_00A2;
					case 8:
						goto IL_013C;
					case 9:
						if (num3 == 0.0)
						{
							num2 = 24;
							continue;
						}
						goto IL_0330;
					case 10:
						if (num3 > 255.0)
						{
							if (true)
							{
							}
							num2 = 0;
							continue;
						}
						num2 = 9;
						continue;
					case 11:
						goto IL_00A2;
					case 12:
						if (lastRow != 0)
						{
							num2 = 4;
							continue;
						}
						return;
					case 13:
						goto IL_02D9;
					case 14:
						if (columnIndex > this.m_book.MaxColumnCount)
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_02D9;
							}
							if (false)
							{
							}
							num2 = 22;
							continue;
						}
						base.ParseData();
						num2 = 2;
						continue;
					case 15:
						goto IL_0155;
					case 16:
					{
						if (num5 > lastRow)
						{
							num2 = 17;
							continue;
						}
						long num4 = sprṔ.ᜀ(columnIndex, num5);
						num2 = 6;
						continue;
					}
					case 17:
					{
						SizeF sizeF;
						num3 = Math.Ceiling(this.PixelsToColumnWidth((double)((int)Math.Ceiling((double)sizeF.Width))));
						num2 = 10;
						continue;
					}
					case 18:
					{
						SizeF sizeF;
						SizeF sizeF2;
						sizeF.Width = sizeF2.Width;
						num2 = 15;
						continue;
					}
					case 20:
						num2 = 14;
						continue;
					case 21:
						num2 = 12;
						continue;
					case 22:
						goto IL_02B8;
					case 23:
						goto IL_0189;
					case 24:
						num3 = (double)spr\u17FF.ᜍ.Width;
						num2 = 23;
						continue;
					}
					if (columnIndex >= 1)
					{
						num2 = 20;
						continue;
					}
					goto IL_0141;
					IL_00A2:
					num2 = 16;
					continue;
					IL_0155:
					num5++;
					num2 = 11;
				}
				IL_013C:
				goto IL_0330;
				IL_0141:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("≀ⱂ⥄ๆ❈⽊⡌㝎", num));
				IL_0189:
				goto IL_0330;
				IL_02B8:
				goto IL_0141;
				IL_02D9:
				return;
				IL_0330:
				this.SetColumnWidth(columnIndex, num3);
				return;
			}
			}
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x0003505C File Offset: 0x0003405C
		internal new void ᜀ(XlsWorksheet A_0, Dictionary<string, string> A_1, Dictionary<string, string> A_2, Dictionary<int, int> A_3, WorksheetCopyType A_4)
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
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
			Dictionary<int, int> dictionary3 = new Dictionary<int, int>();
			this.CopyFrom(A_0, A_1, A_2, A_3, A_4, dictionary, dictionary2, dictionary3);
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x000350BC File Offset: 0x000340BC
		internal new void ᜀ(XlsWorksheet A_0, Dictionary<string, string> A_1, Dictionary<string, string> A_2, Dictionary<int, int> A_3, WorksheetCopyType A_4, Dictionary<int, int> A_5, Dictionary<int, int> A_6)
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
			this.CopyFrom(A_0, A_1, A_2, A_3, A_4, A_5, A_6, new Dictionary<int, int>(0));
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x00035110 File Offset: 0x00034110
		public void CopyFrom(XlsWorksheet worksheet, Dictionary<string, string> hashStyleNames, Dictionary<string, string> hashWorksheetNames, Dictionary<int, int> dicFontIndexes, WorksheetCopyType flags, Dictionary<int, int> hashExtFormatIndexes, Dictionary<int, int> hashNameIndexes, Dictionary<int, int> hashExternSheets)
		{
			for (;;)
			{
				base.ParseData();
				int num = 7;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.CopyColumnWidth(worksheet, hashExtFormatIndexes);
						flags &= ~WorksheetCopyType.CopyColumnHeight;
						num = 11;
						continue;
					case 1:
						goto IL_01D5;
					case 2:
						this.CopyRowHeight(worksheet, hashExtFormatIndexes);
						flags &= ~WorksheetCopyType.CopyRowHeight;
						num = 1;
						continue;
					case 3:
						goto IL_0406;
					case 4:
						this.m_iFirstRow = worksheet.m_iFirstRow;
						this.m_iLastRow = worksheet.m_iLastRow;
						this.m_iFirstColumn = worksheet.m_iFirstColumn;
						this.Zoom = worksheet.Zoom;
						this.m_iLastColumn = worksheet.m_iLastColumn;
						this.ᜏ.CopyCells(worksheet.ᜏ, hashStyleNames, hashWorksheetNames, hashExtFormatIndexes, hashNameIndexes, dicFontIndexes, hashExternSheets);
						this.ᜀ(worksheet.ᜮ);
						this.ᜀ(worksheet.ᜢ);
						num = 21;
						continue;
					case 5:
						if ((flags & WorksheetCopyType.CopyPageSetup) != WorksheetCopyType.None)
						{
							num = 12;
							continue;
						}
						goto IL_011B;
					case 6:
						goto IL_0160;
					case 7:
						if ((flags & WorksheetCopyType.ClearBefore) != WorksheetCopyType.None)
						{
							if (true)
							{
							}
							num = 17;
							continue;
						}
						goto IL_03E1;
					case 8:
						goto IL_03E1;
					case 9:
						this.CopyMerges(worksheet);
						num = 16;
						continue;
					case 10:
						this.CopyDataValidations(worksheet);
						num = 3;
						continue;
					case 11:
						goto IL_02C5;
					case 12:
						this.CopyPageSetup(worksheet);
						num = 34;
						continue;
					case 13:
						if ((flags & WorksheetCopyType.CopyAutoFilters) != WorksheetCopyType.None)
						{
							num = 14;
							continue;
						}
						goto IL_0160;
					case 14:
						this.CopyAutoFilters(worksheet);
						num = 6;
						continue;
					case 15:
						this.CopyConditionalFormats(worksheet);
						num = 33;
						continue;
					case 16:
						goto IL_01AD;
					case 17:
						this.ClearAll();
						flags &= ~WorksheetCopyType.ClearBefore;
						num = 8;
						continue;
					case 18:
						if ((flags & WorksheetCopyType.CopyNames) != WorksheetCopyType.None)
						{
							num = 30;
							continue;
						}
						goto IL_0309;
					case 19:
						if ((flags & WorksheetCopyType.CopyDataValidations) != WorksheetCopyType.None)
						{
							num = 10;
							continue;
						}
						goto IL_0406;
					case 20:
						if ((flags & WorksheetCopyType.CopyColumnHeight) != WorksheetCopyType.None)
						{
							num = 0;
							continue;
						}
						goto IL_02C5;
					case 21:
						goto IL_0383;
					case 22:
						if ((flags & WorksheetCopyType.CopyCells) != WorksheetCopyType.None)
						{
							num = 4;
							continue;
						}
						goto IL_0383;
					case 23:
						return;
					case 24:
						goto IL_0309;
					case 25:
						goto IL_0188;
					case 26:
						if ((flags & WorksheetCopyType.CopyRowHeight) != WorksheetCopyType.None)
						{
							num = 2;
							continue;
						}
						goto IL_01D5;
					case 27:
						if ((flags & WorksheetCopyType.CopyMerges) != WorksheetCopyType.None)
						{
							num = 9;
							continue;
						}
						goto IL_01AD;
					case 28:
						if ((flags & WorksheetCopyType.CopyConditionlFormats) != WorksheetCopyType.None)
						{
							num = 15;
							continue;
						}
						goto IL_03BC;
					case 29:
						this.ᜁ(worksheet, hashWorksheetNames);
						num = 23;
						continue;
					case 30:
						this.CopyNames(worksheet, hashWorksheetNames, hashNameIndexes, hashExternSheets);
						flags &= ~WorksheetCopyType.CopyNames;
						num = 24;
						continue;
					case 31:
						if ((flags & WorksheetCopyType.CopyTables) != WorksheetCopyType.None)
						{
							num = 35;
							continue;
						}
						goto IL_0188;
					case 32:
						if ((flags & WorksheetCopyType.CopyPivotTables) != WorksheetCopyType.None)
						{
							num = 29;
							continue;
						}
						return;
					case 33:
						goto IL_03BC;
					case 34:
						goto IL_011B;
					case 35:
						this.ᜀ(worksheet, hashWorksheetNames);
						num = 25;
						continue;
					}
					break;
					IL_011B:
					num = 31;
					continue;
					IL_0160:
					num = 19;
					continue;
					IL_0309:
					base.ᜀ(worksheet, hashStyleNames, hashWorksheetNames, dicFontIndexes, flags, hashExtFormatIndexes);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0160;
					default:
						if (false)
						{
						}
						num = 22;
						continue;
					}
					IL_0188:
					num = 32;
					continue;
					IL_01AD:
					num = 28;
					continue;
					IL_01D5:
					num = 18;
					continue;
					IL_02C5:
					num = 26;
					continue;
					IL_0383:
					num = 27;
					continue;
					IL_03BC:
					num = 13;
					continue;
					IL_03E1:
					num = 20;
					continue;
					IL_0406:
					num = 5;
				}
			}
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00035558 File Offset: 0x00034558
		private void ᜁ(XlsWorksheet A_0, Dictionary<string, string> A_1)
		{
			int num = 16;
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
					return;
				case 2:
					if (A_0.ᜡ != null)
					{
						num2 = 5;
						continue;
					}
					return;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						if (A_0.ᜡ.Count == 0)
						{
							num2 = 1;
							continue;
						}
						goto IL_00BD;
					}
					break;
				case 4:
					goto IL_004E;
				case 5:
					num2 = 3;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 4;
				}
				else
				{
					num2 = 2;
				}
			}
			IL_004E:
			throw new ArgumentNullException(RecordTableEnumerator.b("ㅅ❇㡉❋㵍㡏㝑ㅓ≕", num));
			IL_00BD:
			this.ᜡ = A_0.ᜡ.Clone(this, A_1);
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x00035638 File Offset: 0x00034638
		private new void ᜀ(XlsWorksheet A_0, Dictionary<string, string> A_1)
		{
			int num = 10;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					num2 = 5;
					continue;
				case 2:
					return;
				case 3:
					if (A_0.\u1732 != null)
					{
						num2 = 1;
						continue;
					}
					return;
				case 4:
					goto IL_0046;
				case 5:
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
						if (A_0.\u1732.Count == 0)
						{
							num2 = 2;
							continue;
						}
						goto IL_00BD;
					}
					break;
				}
				if (A_0 == null)
				{
					num2 = 4;
				}
				else
				{
					num2 = 3;
				}
			}
			IL_0046:
			throw new ArgumentNullException(RecordTableEnumerator.b("㜿ⵁ㙃ⵅ㭇≉⥋⭍\u244f", num));
			IL_00BD:
			this.\u1732 = A_0.\u1732.ᜀ(this, A_1);
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x00035718 File Offset: 0x00034718
		private new void ᜀ(spr\u2622 A_0)
		{
			int num = 9;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					this.ᜮ = (spr\u2622)A_0.Clone(this);
					goto IL_004C;
				case 1:
					if (A_0.Count > 0)
					{
						num2 = 0;
						continue;
					}
					return;
				case 3:
					goto IL_0054;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004C;
					default:
						goto IL_009F;
					}
					break;
				}
				if (A_0 == null)
				{
					num2 = 4;
					continue;
				}
				if (true)
				{
				}
				base.ParseData();
				num2 = 1;
				continue;
				IL_004C:
				num2 = 3;
			}
			IL_0054:
			return;
			IL_009F:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䰾⹀㙂㝄⑆ⱈ\u0e4a㽌㵎㹐⅒♔", num));
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x000357E0 File Offset: 0x000347E0
		private new void ᜀ(XlsHyperLinksCollection A_0)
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
			base.ParseData();
			this.ᜢ = (HyperLinksCollection)spr\u1CD3.ᜀ(A_0, this);
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x00035834 File Offset: 0x00034834
		protected internal bool CanMove(ref IXLSRange destination, IXLSRange source)
		{
			int num = 12;
			switch (0)
			{
			default:
			{
				int num2 = 4;
				for (;;)
				{
					bool flag;
					XlsRange xlsRange;
					Dictionary<spr\u225F, object> dictionary;
					switch (num2)
					{
					case 0:
						goto IL_0138;
					case 1:
						goto IL_0078;
					case 2:
						goto IL_0122;
					case 3:
						num2 = 6;
						continue;
					case 5:
						if (flag)
						{
							num2 = 3;
							continue;
						}
						goto IL_01DB;
					case 6:
					{
						XlsRange xlsRange2;
						if (xlsRange.Worksheet != xlsRange2.Worksheet)
						{
							num2 = 11;
							continue;
						}
						goto IL_0122;
					}
					case 7:
					{
						if (source == null)
						{
							num2 = 9;
							continue;
						}
						base.ParseData();
						xlsRange = (XlsRange)destination;
						XlsRange xlsRange2 = (XlsRange)source;
						int num3 = xlsRange.FirstRow + xlsRange2.LastRow - xlsRange2.FirstRow;
						int num4 = xlsRange.FirstColumn + xlsRange2.LastColumn - xlsRange2.FirstColumn;
						destination = (xlsRange = (XlsRange)xlsRange.InnerWorksheet.AllocatedRange[xlsRange.Row, xlsRange.Column, num3, num4]);
						num2 = 10;
						continue;
					}
					case 8:
						goto IL_01C2;
					case 9:
						goto IL_00BF;
					case 10:
					{
						XlsRange xlsRange2;
						if (xlsRange == xlsRange2)
						{
							num2 = 8;
							continue;
						}
						dictionary = new Dictionary<spr\u225F, object>();
						flag = xlsRange2.ᜀ(dictionary);
						num2 = 5;
						continue;
					}
					case 11:
						dictionary.Clear();
						num2 = 2;
						continue;
					}
					if (true)
					{
					}
					if (destination == null)
					{
						num2 = 1;
						continue;
					}
					num2 = 7;
					continue;
					IL_0122:
					flag = xlsRange.ᜀ(dictionary);
					num2 = 0;
				}
				IL_0078:
				throw new ArgumentNullException(RecordTableEnumerator.b("♁⅃㕅㱇⍉≋⽍\u244f㭑㭓㡕", num));
				IL_00BF:
				throw new ArgumentNullException(RecordTableEnumerator.b("ㅁ⭃㍅㩇⥉⥋", num));
				IL_0138:
				goto IL_01DB;
				IL_01C2:
				return true;
				IL_01DB:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return true;
				default:
				{
					if (false)
					{
					}
					bool flag;
					return flag;
				}
				}
				break;
			}
			}
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x00035A3C File Offset: 0x00034A3C
		internal bool ᜆ(int A_0, int A_1, InsertOptionsType A_2)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					base.ParseData();
					int num = 15;
					for (;;)
					{
						int num4;
						switch (num)
						{
						case 0:
							return false;
						case 1:
						{
							int num2;
							int num3;
							if (num2 < num3)
							{
								num = 13;
								continue;
							}
							num = 12;
							continue;
						}
						case 2:
							goto IL_00D6;
						case 3:
							if (this.m_iLastRow <= A_0)
							{
								num = 6;
								continue;
							}
							num = 16;
							continue;
						case 4:
							if (this.m_iFirstRow > this.m_iLastRow)
							{
								num = 11;
								continue;
							}
							return true;
						case 5:
							goto IL_00D6;
						case 6:
							return true;
						case 7:
							if (num4 > 0)
							{
								num = 23;
								continue;
							}
							return true;
						case 8:
							goto IL_0267;
						case 9:
							goto IL_028B;
						case 10:
						{
							XlsRange xlsRange;
							if (!xlsRange.AreFormulaArraysNotSeparated)
							{
								num = 0;
								continue;
							}
							goto IL_02C4;
						}
						case 11:
							this.m_iLastRow = (this.m_iFirstRow = -1);
							this.m_iLastColumn = (this.m_iFirstColumn = int.MaxValue);
							num = 14;
							continue;
						case 12:
						{
							int num2;
							if (!this.ᜆ(num2))
							{
								num = 17;
								continue;
							}
							this.m_iLastRow--;
							num2--;
							num = 5;
							continue;
						}
						case 13:
							num = 4;
							continue;
						case 14:
							goto IL_0216;
						case 15:
							if (A_0 >= 1)
							{
								num = 24;
								continue;
							}
							return false;
						case 16:
							if (A_0 >= this.m_iFirstRow)
							{
								num = 20;
								continue;
							}
							goto IL_02C4;
						case 17:
							return false;
						case 18:
						{
							XlsRange xlsRange = (XlsRange)this.AllocatedRange[A_0, this.m_iFirstColumn, this.m_iLastRow, this.m_iLastColumn];
							num = 10;
							continue;
						}
						case 19:
							if (this.m_iLastColumn <= this.m_book.MaxColumnCount)
							{
								num = 18;
								continue;
							}
							goto IL_02C4;
						case 20:
							num = 19;
							continue;
						case 21:
							if (A_1 <= 0)
							{
								num = 9;
								continue;
							}
							num = 3;
							continue;
						case 22:
							if (A_0 > this.m_book.MaxRowCount)
							{
								num = 8;
								continue;
							}
							num = 21;
							continue;
						case 23:
						{
							int num3 = Math.Max(this.m_iLastRow - num4, this.m_iFirstRow);
							int num2 = this.m_iLastRow;
							num = 2;
							continue;
						}
						case 24:
							num = 22;
							continue;
						}
						break;
						IL_00D6:
						num = 1;
						continue;
						IL_02C4:
						num4 = this.m_iLastRow + A_1 - this.m_book.MaxRowCount;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return false;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num = 7;
							break;
						}
					}
				}
				return false;
				IL_0216:
				return true;
				IL_0267:
				return false;
				IL_028B:
				return false;
			}
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x00035D68 File Offset: 0x00034D68
		internal new bool ᜅ(int A_0, int A_1, InsertOptionsType A_2)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					base.ParseData();
					int num = 4;
					for (;;)
					{
						int num4;
						switch (num)
						{
						case 0:
							return false;
						case 1:
							goto IL_0263;
						case 2:
							if (true)
							{
							}
							num = 12;
							continue;
						case 3:
						{
							XlsRange xlsRange;
							if (!xlsRange.AreFormulaArraysNotSeparated)
							{
								num = 7;
								continue;
							}
							goto IL_009C;
						}
						case 4:
							if (A_0 >= 1)
							{
								num = 14;
								continue;
							}
							return false;
						case 5:
							if (this.m_iLastColumn >= A_0)
							{
								num = 11;
								continue;
							}
							return true;
						case 6:
							goto IL_00FD;
						case 7:
							return false;
						case 8:
							this.m_iLastRow = (this.m_iFirstRow = -1);
							this.m_iLastColumn = (this.m_iFirstColumn = int.MaxValue);
							num = 13;
							continue;
						case 9:
						{
							XlsRange xlsRange = (XlsRange)this.AllocatedRange[this.m_iFirstRow, A_0, this.m_iLastRow, this.m_iLastColumn];
							num = 3;
							continue;
						}
						case 10:
							goto IL_0102;
						case 11:
							num = 22;
							continue;
						case 12:
							if (this.m_iFirstColumn > this.m_iLastColumn)
							{
								num = 8;
								continue;
							}
							return true;
						case 13:
							goto IL_018C;
						case 14:
							num = 1;
							continue;
						case 15:
						{
							int num2;
							if (!this.ᜅ(num2))
							{
								num = 0;
								continue;
							}
							this.m_iLastColumn--;
							num2--;
							num = 10;
							continue;
						}
						case 16:
							goto IL_0280;
						case 17:
						{
							int num3 = Math.Max(this.m_iLastColumn - num4, this.m_iFirstColumn);
							int num2 = this.m_iLastColumn;
							num = 20;
							continue;
						}
						case 18:
						{
							int num2;
							int num3;
							if (num2 < num3)
							{
								num = 2;
								continue;
							}
							num = 15;
							continue;
						}
						case 19:
							if (num4 > 0)
							{
								num = 17;
								continue;
							}
							return true;
						case 20:
							goto IL_0102;
						case 21:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0263;
							default:
								if (false)
								{
								}
								if (A_0 >= this.m_iFirstColumn)
								{
									num = 9;
									continue;
								}
								goto IL_009C;
							}
							break;
						case 22:
							if (this.m_iFirstColumn == 2147483647)
							{
								num = 6;
								continue;
							}
							num = 21;
							continue;
						}
						break;
						IL_009C:
						num4 = this.m_iLastColumn + A_1 - this.m_book.MaxColumnCount;
						num = 19;
						continue;
						IL_0102:
						num = 18;
						continue;
						IL_0263:
						if (A_0 > this.m_book.MaxColumnCount)
						{
							num = 16;
						}
						else
						{
							num = 5;
						}
					}
				}
				IL_00FD:
				return true;
				IL_018C:
				return true;
				IL_0280:
				return false;
			}
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x00036078 File Offset: 0x00035078
		protected internal IXLSRange GetRangeByString(string rangeValue)
		{
			switch (0)
			{
			default:
			{
				int num = 23;
				List<IXLSRange> list;
				IXLSRanges ixlsranges;
				for (;;)
				{
					FormulaUtil formulaUtil;
					Stack<object> stack;
					Ptg[] array;
					int num2;
					int num3;
					List<IXLSRange> list3;
					switch (num)
					{
					case 0:
						try
						{
							this.\u1713();
							string text = this.FormulaEngine.ᜀ.ឥ(rangeValue);
							IXLSRange ixlsrange = this[text.Substring(text.LastIndexOf('!') + 1)];
							this.ᜑ();
							return ixlsrange;
						}
						catch (Exception)
						{
							return null;
						}
						goto IL_00FD;
					case 1:
						goto IL_00FD;
					case 2:
						goto IL_0282;
					case 3:
						num = 17;
						continue;
					case 4:
						formulaUtil = new FormulaUtil(base.AppImplementation, this.m_book, NumberFormatInfo.InvariantInfo, ',', ';');
						goto IL_01ED;
					case 5:
					{
						list = (List<IXLSRange>)stack.Pop();
						List<IXLSRange> list2 = (List<IXLSRange>)stack.Peek();
						list2.AddRange(list);
						list.Clear();
						num = 6;
						continue;
					}
					case 6:
						goto IL_00FD;
					case 7:
						num = 27;
						continue;
					case 8:
						num = 24;
						continue;
					case 9:
						num = 21;
						continue;
					case 10:
						goto IL_0422;
					case 11:
						return ixlsranges;
					case 12:
						if (array[num2].TokenCode == FormulaToken.tCellRangeList)
						{
							num = 5;
							continue;
						}
						goto IL_00FD;
					case 13:
						if (array[num2] is sprỜ)
						{
							num = 8;
							continue;
						}
						num = 12;
						continue;
					case 14:
						if (num2 >= num3)
						{
							num = 7;
							continue;
						}
						num = 13;
						continue;
					case 15:
						list3 = new List<IXLSRange>();
						goto IL_0331;
					case 16:
						list3 = list;
						goto IL_0331;
					case 17:
						formulaUtil = this.m_book.FormulaUtil;
						goto IL_01ED;
					case 18:
						goto IL_0399;
					case 19:
						num = 15;
						continue;
					case 20:
					{
						int count;
						if (count == 1)
						{
							num = 10;
							continue;
						}
						ixlsranges = (list[0].Worksheet as XlsWorksheet).ᜮ();
						int num4 = 0;
						num = 25;
						continue;
					}
					case 21:
						if (rangeValue.Length == 0)
						{
							num = 2;
							continue;
						}
						goto IL_0168;
					case 22:
						if (!this.m_book.Loading)
						{
							num = 3;
							continue;
						}
						num = 4;
						continue;
					case 24:
						if (list == null)
						{
							num = 19;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0168;
						default:
							if (false)
							{
							}
							num = 16;
							continue;
						}
						break;
					case 25:
						goto IL_0192;
					case 26:
						goto IL_0399;
					case 27:
					{
						if (stack.Count != 1)
						{
							if (true)
							{
							}
							num = 0;
							continue;
						}
						list = (List<IXLSRange>)stack.Pop();
						int count = list.Count;
						num = 20;
						continue;
					}
					case 28:
					{
						int count;
						int num4;
						if (num4 >= count)
						{
							num = 11;
							continue;
						}
						(ixlsranges as XlsRangesCollection).Add(list[num4]);
						num4++;
						num = 29;
						continue;
					}
					case 29:
						goto IL_0192;
					}
					if (rangeValue != null)
					{
						num = 9;
						continue;
					}
					goto IL_03BF;
					IL_00FD:
					num2++;
					num = 18;
					continue;
					IL_0168:
					num = 22;
					continue;
					IL_0192:
					num = 28;
					continue;
					IL_01ED:
					FormulaUtil formulaUtil2 = formulaUtil;
					array = formulaUtil2.ᜃ(rangeValue);
					stack = new Stack<object>();
					list = new List<IXLSRange>();
					num2 = 0;
					num3 = array.Length;
					num = 26;
					continue;
					IL_0331:
					List<IXLSRange> list4 = list3;
					IXLSRange ixlsrange2 = ((sprỜ)array[num2]).ᜀ(base.Workbook, this);
					list4.Add(ixlsrange2);
					stack.Push(list4);
					list = null;
					num = 1;
					continue;
					IL_0399:
					num = 14;
				}
				return ixlsranges;
				IL_0282:
				IL_03BF:
				return null;
				IL_0422:
				return list[0];
			}
			}
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x000364C0 File Offset: 0x000354C0
		protected internal void UpdateNamedRangeIndexes(int[] arrNewIndex)
		{
			int num = 7;
			int num2 = 1;
			for (;;)
			{
				spr\u1D9B spr_u1D9B;
				switch (num2)
				{
				case 0:
					return;
				case 2:
					if (this.ᜟ != null)
					{
						num2 = 5;
						continue;
					}
					goto IL_0049;
				case 3:
					spr_u1D9B.ᜀ(arrNewIndex);
					num2 = 0;
					continue;
				case 4:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007C;
					default:
						goto IL_009C;
					}
					break;
				case 5:
					this.ᜟ.UpdateNamedRangeIndexes(arrNewIndex);
					num2 = 7;
					continue;
				case 6:
					if (spr_u1D9B != null)
					{
						num2 = 3;
						continue;
					}
					return;
				case 7:
					goto IL_007C;
				}
				if (arrNewIndex == null)
				{
					num2 = 4;
					continue;
				}
				base.ParseData();
				this.ᜏ.UpdateNameIndexes(this.m_book, arrNewIndex);
				num2 = 2;
				continue;
				IL_0049:
				spr_u1D9B = base.InnerShapes;
				num2 = 6;
				continue;
				IL_007C:
				goto IL_0049;
			}
			IL_009C:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("尼䴾㍀\u0d42⁄うH╊⥌⩎⥐", num));
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x000365E0 File Offset: 0x000355E0
		protected internal void UpdateNamedRangeIndexes(IDictionary<int, int> dicNewIndex)
		{
			int num = 13;
			int num2 = 1;
			for (;;)
			{
				spr\u1D9B spr_u1D9B;
				switch (num2)
				{
				case 0:
					if (this.ᜟ != null)
					{
						num2 = 8;
						continue;
					}
					goto IL_00CD;
				case 2:
					goto IL_0050;
				case 3:
					goto IL_0068;
				case 4:
					return;
				case 5:
					if (this.ᜏ != null)
					{
						num2 = 10;
						continue;
					}
					goto IL_0068;
				case 6:
					spr_u1D9B.ᜀ(dicNewIndex);
					num2 = 4;
					continue;
				case 7:
					goto IL_00CD;
				case 8:
					this.ᜟ.UpdateNamedRangeIndexes(dicNewIndex);
					num2 = 7;
					continue;
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0050;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						if (spr_u1D9B != null)
						{
							num2 = 6;
							continue;
						}
						return;
					}
					break;
				case 10:
					this.ᜏ.UpdateNameIndexes(this.m_book, dicNewIndex);
					num2 = 3;
					continue;
				}
				if (dicNewIndex == null)
				{
					num2 = 2;
					continue;
				}
				base.ParseData();
				num2 = 5;
				continue;
				IL_0068:
				num2 = 0;
				continue;
				IL_00CD:
				spr_u1D9B = base.InnerShapes;
				num2 = 9;
			}
			IL_0050:
			throw new ArgumentNullException(RecordTableEnumerator.b("❂ⱄ⑆\u0748⹊㩌\u064e㽐㝒ご⽖", num));
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x0003672C File Offset: 0x0003572C
		protected internal int GetStringIndex(long cellIndex)
		{
			spr\u1C7C spr_u1C7C;
			for (;;)
			{
				IL_0038:
				base.ParseData();
				for (;;)
				{
					IL_003E:
					int num = 3;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_003E;
						default:
							if (false)
							{
							}
							switch (num)
							{
							case 0:
								if (true)
								{
								}
								base.ParentWorkbook.InnerSST.Parse();
								num = 2;
								continue;
							case 1:
								if (spr_u1C7C == null)
								{
									num = 4;
									continue;
								}
								goto IL_00B6;
							case 2:
								goto IL_0062;
							case 3:
								if (base.ParentWorkbook != null)
								{
									num = 0;
									continue;
								}
								goto IL_0062;
							case 4:
								return -1;
							}
							goto IL_0038;
							IL_0062:
							spr_u1C7C = this.ᜏ.ᜄ(cellIndex) as spr\u1C7C;
							num = 1;
							break;
						}
					}
				}
			}
			return -1;
			IL_00B6:
			return spr_u1C7C.ᜁ();
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x000367F8 File Offset: 0x000357F8
		internal new spr\u223A ᜂ(long A_0)
		{
			spr\u1C7C spr_u1C7C;
			for (;;)
			{
				spr_u1C7C = this.ᜏ.ᜄ(A_0) as spr\u1C7C;
				if (spr_u1C7C == null)
				{
					break;
				}
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0041;
				}
			}
			return null;
			IL_0041:
			if (false)
			{
			}
			int num = spr_u1C7C.ᜁ();
			return this.m_book.InnerSST[num];
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x00036864 File Offset: 0x00035864
		public object GetTextObject(long cellIndex)
		{
			spr\u1C7C spr_u1C7C;
			for (;;)
			{
				base.ParseData();
				spr_u1C7C = this.ᜏ.ᜄ(cellIndex) as spr\u1C7C;
				if (spr_u1C7C == null)
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				goto Block_1;
			}
			return null;
			Block_1:
			if (true)
			{
			}
			if (false)
			{
			}
			int num = spr_u1C7C.ᜁ();
			return this.m_book.InnerSST[num];
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x000368D8 File Offset: 0x000358D8
		internal new spr\u192F ᜃ(long A_0)
		{
			spr\u23A5 spr_u23A;
			for (;;)
			{
				base.ParseData();
				spr_u23A = this.ᜏ.ᜄ(A_0);
				if (spr_u23A == null)
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0042;
				}
			}
			if (true)
			{
			}
			return null;
			IL_0042:
			if (false)
			{
			}
			int num = (int)spr_u23A.ᜆ();
			return this.m_book.InnerExtFormats.ᜁ(num);
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x00036948 File Offset: 0x00035948
		protected internal void SetLabelSSTIndex(long cellIndex, int iSSTIndex)
		{
			int num = 15;
			int num2;
			int num3;
			spr\u23A5 spr_u23A;
			for (;;)
			{
				base.ParseData();
				num2 = sprṔ.ᜁ(cellIndex);
				num3 = sprṔ.ᜀ(cellIndex);
				spr_u23A = this.ᜏ.ᜄ(num2, num3);
				int num4 = 2;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						goto IL_01A9;
					case 1:
						goto IL_018C;
					case 2:
						if (iSSTIndex == -1)
						{
							num4 = 4;
							continue;
						}
						num4 = 8;
						continue;
					case 3:
						if (spr_u23A.get_TypeCode() != TBIFFRecord.LabelSST)
						{
							num4 = 10;
							continue;
						}
						goto IL_01F7;
					case 4:
						if (true)
						{
						}
						num4 = 5;
						continue;
					case 5:
						if (spr_u23A != null)
						{
							num4 = 11;
							continue;
						}
						goto IL_01A9;
					case 6:
						goto IL_00DE;
					case 7:
						if (spr_u23A != null)
						{
							num4 = 12;
							continue;
						}
						goto IL_016C;
					case 8:
						if (iSSTIndex >= 0)
						{
							num4 = 15;
							continue;
						}
						goto IL_0158;
					case 9:
						goto IL_018A;
					case 10:
						goto IL_016C;
					case 11:
						IL_014C:
						num4 = 14;
						continue;
					case 12:
						num4 = 3;
						continue;
					case 13:
						if (iSSTIndex >= this.m_book.InnerSST.Count)
						{
							num4 = 6;
							continue;
						}
						num4 = 7;
						continue;
					case 14:
						if (spr_u23A.get_TypeCode() != TBIFFRecord.Blank)
						{
							num4 = 0;
							continue;
						}
						goto IL_018C;
					case 15:
						num4 = 13;
						continue;
					}
					break;
					IL_018C:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_014C;
					default:
						goto IL_01A2;
					}
					IL_016C:
					spr_u23A = (spr\u23A5)this.ᜀ(TBIFFRecord.LabelSST, num2, num3);
					num4 = 9;
					continue;
					IL_01A9:
					this.ᜏ.ᜁ(num2, num3, (spr\u23A5)this.ᜀ(TBIFFRecord.Blank, num2, num3));
					num4 = 1;
				}
			}
			IL_00DE:
			IL_0158:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ⱄᑆᩈὊьⅎ㕐㙒ⵔ", num));
			IL_018A:
			goto IL_01F7;
			IL_01A2:
			if (false)
			{
			}
			return;
			IL_01F7:
			((spr\u1C7C)spr_u23A).ᜀ(iSSTIndex);
			this.ᜏ.ᜁ(num2, num3, spr_u23A);
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x00036B68 File Offset: 0x00035B68
		protected internal void UpdateStringIndexes(List<int> arrNewIndexes)
		{
			int num = 16;
			if (arrNewIndexes != null)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					base.ParseData();
					this.ᜏ.UpdateStringIndexes(arrNewIndexes);
					return;
				}
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("❅㩇㡉ɋ⭍❏᭑㩓㉕㵗≙㥛ⵝ", num));
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x00036BD8 File Offset: 0x00035BD8
		public void RemoveMergedCells(IXLSRange range)
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				int num2 = 4;
				for (;;)
				{
					int num3;
					int lastRow;
					int column;
					int num4;
					int lastColumn;
					int row;
					switch (num2)
					{
					case 0:
						if (num3 > lastRow)
						{
							goto IL_0143;
						}
						num4 = column;
						num2 = 3;
						continue;
					case 1:
						goto IL_0076;
					case 2:
						goto IL_0092;
					case 3:
						goto IL_0076;
					case 5:
						if (num4 != column)
						{
							num2 = 2;
							continue;
						}
						goto IL_011B;
					case 6:
						if (num4 > lastColumn)
						{
							num2 = 12;
							continue;
						}
						num2 = 13;
						continue;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0143;
						default:
							if (false)
							{
							}
							num2 = 5;
							continue;
						}
						break;
					case 8:
						goto IL_0132;
					case 9:
						goto IL_0071;
					case 10:
						goto IL_011B;
					case 11:
						goto IL_0132;
					case 12:
						num3++;
						num2 = 8;
						continue;
					case 13:
						if (num3 == row)
						{
							num2 = 7;
							continue;
						}
						goto IL_0092;
					case 14:
						return;
					}
					if (range == null)
					{
						num2 = 9;
						continue;
					}
					base.ParseData();
					row = range.Row;
					column = range.Column;
					lastRow = range.LastRow;
					lastColumn = range.LastColumn;
					num3 = row;
					num2 = 11;
					continue;
					IL_0076:
					num2 = 6;
					continue;
					IL_0092:
					long num5 = sprṔ.ᜀ(num4, num3);
					this.ᜏ.Remove(num5);
					num2 = 10;
					continue;
					IL_011B:
					num4++;
					num2 = 1;
					continue;
					IL_0132:
					num2 = 0;
					continue;
					IL_0143:
					num2 = 14;
				}
				IL_0071:
				if (true)
				{
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("㈿⍁⩃ⅅⵇ", num));
			}
			}
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x00036DB8 File Offset: 0x00035DB8
		public void SetActiveCell(IXLSRange range)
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
			this.SetActiveCell(range, true);
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x00036DFC File Offset: 0x00035DFC
		public void SetActiveCell(IXLSRange range, bool updateApplication)
		{
			int num = 13;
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
						goto IL_005B;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_008A;
						default:
							goto IL_0082;
						}
						break;
					case 3:
						base.ParseData();
						num2 = 2;
						continue;
					case 4:
						if (updateApplication)
						{
							num2 = 3;
							continue;
						}
						goto IL_00B5;
					}
					if (range == null)
					{
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					IL_008A:
					num2 = 4;
				}
				IL_005B:
				throw new ArgumentNullException(RecordTableEnumerator.b("ㅂ⑄⥆⹈⹊", num));
				IL_0082:
				if (false)
				{
				}
				IL_00B5:
				base.AppImplementation.ᜂ(range);
				this.ᜁ();
				spr\u21A4 spr_u21A = this.ᜄ();
				int num3 = range.Column - 1;
				int num4 = range.Row - 1;
				spr_u21A.ᜀ((ushort)num3);
				spr_u21A.ᜂ((ushort)num4);
				spr\u21A4.ᜀ ᜀ = new spr\u21A4.ᜀ((ushort)num4, (ushort)num4, (byte)num3, (byte)num3);
				spr_u21A.ᜀ(0, ᜀ);
				return;
			}
			}
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x00036F10 File Offset: 0x00035F10
		private new void ᜀ(IXLSRange A_0)
		{
			int num = 2;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 0:
					num = 12;
					continue;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_015D;
					default:
						if (false)
						{
						}
						goto IL_00BC;
					}
					break;
				case 3:
					num2 = 2;
					goto IL_015D;
				case 4:
				{
					IXLSRange splitCell;
					if (A_0.Row < splitCell.Row)
					{
						num = 0;
						continue;
					}
					num = 6;
					continue;
				}
				case 5:
					goto IL_00BC;
				case 6:
				{
					IXLSRange splitCell;
					if (A_0.Column >= splitCell.Column)
					{
						num = 7;
						continue;
					}
					num2 = 1;
					num = 5;
					continue;
				}
				case 7:
					num2 = 3;
					num = 9;
					continue;
				case 8:
				{
					if (true)
					{
					}
					IXLSRange splitCell = this.SplitCell;
					num = 4;
					continue;
				}
				case 9:
					goto IL_00BC;
				case 10:
					goto IL_00BC;
				case 11:
					return;
				case 12:
				{
					IXLSRange splitCell;
					if (A_0.Column >= splitCell.Column)
					{
						num = 3;
						continue;
					}
					num2 = 0;
					num = 1;
					continue;
				}
				}
				if (base.WindowTwo.ᜁ())
				{
					num = 8;
					continue;
				}
				break;
				IL_00BC:
				this.\u1717.ᜀ((ushort)num2);
				num = 11;
				continue;
				IL_015D:
				num = 10;
			}
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x0003708C File Offset: 0x0003608C
		private new spr\u21A4 ᜄ()
		{
			switch (0)
			{
			default:
			{
				spr\u21A4 spr_u21A;
				for (;;)
				{
					spr_u21A = null;
					int num = 1;
					for (;;)
					{
						int num2;
						int num3;
						int num4;
						int count;
						switch (num)
						{
						case 0:
							if (true)
							{
							}
							if (spr_u21A == null)
							{
								num = 3;
								continue;
							}
							return spr_u21A;
						case 1:
							if (this.\u1717 == null)
							{
								num = 15;
								continue;
							}
							num = 13;
							continue;
						case 2:
							num2 = 0;
							goto IL_019C;
						case 3:
							num = 10;
							continue;
						case 4:
							goto IL_014C;
						case 5:
						{
							spr\u21A4 spr_u21A2;
							spr_u21A = spr_u21A2;
							num = 8;
							continue;
						}
						case 6:
							goto IL_012B;
						case 7:
							goto IL_0078;
						case 8:
							goto IL_0078;
						case 9:
							return spr_u21A;
						case 10:
							if (this.\u1716.Count == 1)
							{
								num = 4;
								continue;
							}
							return spr_u21A;
						case 11:
						{
							spr\u21A4 spr_u21A2;
							if ((int)spr_u21A2.ᜀ() == num3)
							{
								num = 5;
								continue;
							}
							num4++;
							num = 6;
							continue;
						}
						case 12:
						{
							if (num4 >= count)
							{
								num = 7;
								continue;
							}
							spr\u21A4 spr_u21A2 = this.\u1716[num4];
							num = 11;
							continue;
						}
						case 13:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_014C;
							default:
								if (false)
								{
								}
								num2 = (int)this.\u1717.ᜆ();
								goto IL_019C;
							}
							break;
						case 14:
							goto IL_012B;
						case 15:
							num = 2;
							continue;
						}
						break;
						IL_0078:
						num = 0;
						continue;
						IL_012B:
						num = 12;
						continue;
						IL_014C:
						spr_u21A = this.\u1716[0];
						num = 9;
						continue;
						IL_019C:
						num3 = num2;
						num4 = 0;
						count = this.\u1716.Count;
						num = 14;
					}
				}
				return spr_u21A;
			}
			}
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x0003726C File Offset: 0x0003626C
		internal IXLSRange ᜬ()
		{
			int num;
			int num2;
			for (;;)
			{
				base.ParseData();
				spr\u21A4 spr_u21A = this.ᜄ();
				num = 0;
				num2 = 0;
				int num3 = 2;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_005C;
					case 1:
						num = (int)spr_u21A.ᜂ();
						num2 = (int)spr_u21A.ᜁ();
						num3 = 0;
						continue;
					case 2:
						if (spr_u21A != null)
						{
							goto IL_0030;
						}
						goto IL_005C;
					}
					break;
					IL_0030:
					num3 = 1;
					continue;
					IL_005C:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0030;
					default:
						goto IL_007A;
					}
				}
			}
			IL_007A:
			if (false)
			{
			}
			return this[num + 1, num2 + 1];
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x00037308 File Offset: 0x00036308
		internal new bool ᜂ(spr᱒ A_0)
		{
			int num = 7;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_0.ᜑ() != null)
					{
						num = 4;
						continue;
					}
					return false;
				case 1:
					goto IL_00F6;
				case 2:
					if (A_0.ᜑ().Length != 0)
					{
						Ptg ptg = A_0.ᜑ()[0];
						num = 5;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0093;
					default:
						if (false)
						{
						}
						num = 1;
						continue;
					}
					break;
				case 3:
					num = 0;
					continue;
				case 4:
					goto IL_0093;
				case 5:
				{
					Ptg ptg;
					if (ptg.TokenCode == FormulaToken.tExp)
					{
						num = 6;
						continue;
					}
					return false;
				}
				case 6:
					goto IL_006A;
				}
				if (true)
				{
				}
				if (A_0 != null)
				{
					num = 3;
					continue;
				}
				return false;
				IL_0093:
				num = 2;
			}
			IL_006A:
			return this.CellRecords.ᜁ(A_0.\u1714() + 1, A_0.\u1713() + 1) != null;
			IL_00F6:
			return false;
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x00037414 File Offset: 0x00036414
		public bool IsArrayFormula(long cellIndex)
		{
			if (true)
			{
			}
			base.ParseData();
			spr᱒ spr᱒ = this.ᜏ.ᜄ(cellIndex) as spr᱒;
			if (spr᱒ == null)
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
					return false;
				}
			}
			return this.ᜂ(spr᱒);
		}

		/// <summary>
		/// Indicates whether cell contains array-entered formula.
		/// </summary>
		/// <param name="cellIndex">cell index.</param>
		/// <returns></returns>
		// Token: 0x06000630 RID: 1584 RVA: 0x00037478 File Offset: 0x00036478
		public bool HasArrayFormula(long cellIndex)
		{
			base.ParseData();
			spr᱒ spr᱒ = this.ᜏ.ᜄ(cellIndex) as spr᱒;
			if (spr᱒ == null)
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
					return false;
				}
			}
			return this.ᜂ(spr᱒);
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x000374DC File Offset: 0x000364DC
		protected internal double InnerGetRowHeight(int rowIndex, bool bRaiseEvents)
		{
			int num = 14;
			int num2 = 3;
			sprᱧ sprᱧ;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (!sprᱧ.ᜅ())
					{
						num2 = 2;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006F;
					default:
						goto IL_00C0;
					}
					break;
				case 1:
					if (rowIndex > this.m_book.MaxRowCount)
					{
						num2 = 4;
						continue;
					}
					sprᱧ = sprᜑ.ᜀ(this, rowIndex - 1, false);
					num2 = 5;
					continue;
				case 2:
					goto IL_0124;
				case 4:
					goto IL_00A8;
				case 5:
					goto IL_006F;
				case 6:
					num2 = 1;
					continue;
				case 7:
					num2 = 0;
					continue;
				}
				if (rowIndex >= 1)
				{
					num2 = 6;
					continue;
				}
				break;
				IL_006F:
				if (sprᱧ == null)
				{
					goto IL_0129;
				}
				if (true)
				{
				}
				num2 = 7;
			}
			IL_00A8:
			goto IL_00D0;
			IL_00C0:
			if (false)
			{
			}
			return 0.0;
			IL_00D0:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㙃⥅㽇\u0349≋⩍㕏⩑瑓㕕㥗㑙筛⩝䁟aţ䙥ѧཀྵὫᵭ偯ٱᱳ፵ᙷ婹䵻幽\ue17f\uec81\ue083ꚅ\ue487\ueb89ﺋ\ue98d\uf58f\ue091뒓", num) + this.m_book.MaxRowCount.ToString());
			IL_0124:
			return (double)sprᱧ.\u1718() / 20.0;
			IL_0129:
			return this.DefaultRowHeight;
		}

		/// <summary>
		/// Creates copy of the current object.
		/// </summary>
		/// <param name="parent">Parent object for the new object.</param>
		/// <returns>Copy of the current object.</returns>
		// Token: 0x06000632 RID: 1586 RVA: 0x00037618 File Offset: 0x00036618
		internal override object Clone(object parent, bool cloneShapes)
		{
			int num = 14;
			int num2 = 3;
			XlsWorksheet xlsWorksheet;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					xlsWorksheet.ᜫ = (spr\u256D)this.ᜫ.CloneAll();
					num2 = 2;
					continue;
				case 1:
					goto IL_0047;
				case 2:
					goto IL_0049;
				case 4:
					goto IL_0064;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0064;
					default:
						goto IL_00E5;
					}
					break;
				case 6:
					if (this.ᜫ != null)
					{
						num2 = 0;
						continue;
					}
					goto IL_0049;
				case 7:
					if (this.\u171C != null)
					{
						num2 = 4;
						continue;
					}
					goto IL_019C;
				}
				if (parent == null)
				{
					num2 = 1;
					continue;
				}
				base.ParseData();
				xlsWorksheet = (XlsWorksheet)base.Clone(parent, cloneShapes);
				xlsWorksheet.ᜎ = null;
				xlsWorksheet.ᜬ = null;
				xlsWorksheet.\u1717 = (spr\u2408)spr\u1CD3.ᜀ(this.\u1717);
				xlsWorksheet.ᜣ = spr\u1CD3.ᜀ(this.ᜣ);
				xlsWorksheet.ᜩ = spr\u1CD3.ᜀ(this.ᜩ);
				xlsWorksheet.\u171B = spr\u1CD3.ᜀ(this.\u171B);
				xlsWorksheet.\u1716 = spr\u1CD3.ᜀ<spr\u21A4>(this.\u1716);
				num2 = 6;
				continue;
				IL_0049:
				num2 = 7;
				continue;
				IL_0064:
				if (true)
				{
				}
				xlsWorksheet.\u171C = spr\u1CD3.ᜀ<int, spr\u2114>(this.\u171C);
				xlsWorksheet.\u171D = spr\u1CD3.ᜀ<long, spr\u2114>(this.\u171D);
				num2 = 5;
			}
			IL_0047:
			throw new ArgumentNullException(RecordTableEnumerator.b("㑃❅㩇⽉≋㩍", num));
			IL_00E5:
			if (false)
			{
			}
			IL_019C:
			xlsWorksheet.ᜐ = spr\u1CD3.ᜀ(this.ᜐ);
			xlsWorksheet.ᜟ = (XlsDataValidationTable)spr\u1CD3.ᜀ(this.ᜟ, xlsWorksheet);
			xlsWorksheet.\u1718 = new spr\u25EF((spr\u2158)base.ReservedHandle, this);
			xlsWorksheet.\u1712 = this.\u1712.Clone(xlsWorksheet);
			xlsWorksheet.\u1714 = (spr\u1FBC)spr\u1CD3.ᜀ(this.\u1714, xlsWorksheet);
			xlsWorksheet.ᜠ = this.ᜠ.Clone(xlsWorksheet);
			xlsWorksheet.ᜡ = (PivotTablesCollection)spr\u1CD3.ᜀ(this.ᜡ, xlsWorksheet);
			xlsWorksheet.ᜢ = (HyperLinksCollection)spr\u1CD3.ᜀ(this.ᜢ, xlsWorksheet);
			xlsWorksheet.ᜪ = (WorksheetConditionalFormats)spr\u1CD3.ᜀ(this.ᜪ, xlsWorksheet);
			xlsWorksheet.ᜏ = this.ᜏ.Clone(xlsWorksheet);
			xlsWorksheet.m_book.InnerWorksheets.InnerAdd(xlsWorksheet);
			return xlsWorksheet;
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x000378A4 File Offset: 0x000368A4
		internal void ᜭ()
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
			base.ParseData();
			this.ᜏ.ReAddAllStrings();
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x000378F0 File Offset: 0x000368F0
		internal new bool? ᜀ(ICombinedRange A_0)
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
			return this.ᜰ.ᜀ(A_0);
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x00037938 File Offset: 0x00036938
		public override void MarkUsedReferences(bool[] usedItems)
		{
			for (;;)
			{
				this.ᜏ.ᜀ(usedItems);
				if (true)
				{
				}
				int num = 5;
				for (;;)
				{
					int num2;
					int count;
					IChartShapes charts;
					switch (num)
					{
					case 0:
						if (num2 >= count)
						{
							num = 2;
							continue;
						}
						(charts[num2] as XlsChart).MarkUsedReferences(usedItems);
						num2++;
						num = 6;
						continue;
					case 1:
						if (this.ᜪ != null)
						{
							num = 3;
							continue;
						}
						goto IL_0118;
					case 2:
						return;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						}
						if (false)
						{
						}
						this.ᜪ.ᜀ(usedItems);
						num = 9;
						continue;
					case 4:
						this.ᜟ.MarkUsedReferences(usedItems);
						num = 8;
						continue;
					case 5:
						if (this.ᜟ != null)
						{
							num = 4;
							continue;
						}
						goto IL_00CF;
					case 6:
						goto IL_00B3;
					case 7:
						goto IL_00B3;
					case 8:
						goto IL_00CF;
					case 9:
						goto IL_0118;
					}
					break;
					IL_00B3:
					num = 0;
					continue;
					IL_00CF:
					num = 1;
					continue;
					IL_0118:
					charts = base.Charts;
					num2 = 0;
					count = charts.Count;
					num = 7;
				}
			}
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x00037A80 File Offset: 0x00036A80
		public override void UpdateReferenceIndexes(int[] arrUpdatedIndexes)
		{
			for (;;)
			{
				this.ᜏ.ᜀ(arrUpdatedIndexes);
				int num = 9;
				for (;;)
				{
					int num2;
					int count;
					IChartShapes charts;
					switch (num)
					{
					case 0:
						goto IL_011B;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						}
						if (false)
						{
						}
						this.ᜪ.ᜀ(arrUpdatedIndexes);
						num = 0;
						continue;
					case 2:
						return;
					case 3:
						this.ᜟ.UpdateReferenceIndexes(arrUpdatedIndexes);
						num = 5;
						continue;
					case 4:
						if (this.ᜪ != null)
						{
							num = 1;
							continue;
						}
						goto IL_011B;
					case 5:
						goto IL_00D2;
					case 6:
						if (true)
						{
						}
						if (num2 >= count)
						{
							num = 2;
							continue;
						}
						(charts[num2] as XlsChart).UpdateReferenceIndexes(arrUpdatedIndexes);
						num2++;
						num = 8;
						continue;
					case 7:
						goto IL_00AE;
					case 8:
						goto IL_00AE;
					case 9:
						if (this.ᜟ != null)
						{
							num = 3;
							continue;
						}
						goto IL_00D2;
					}
					break;
					IL_00AE:
					num = 6;
					continue;
					IL_00D2:
					num = 4;
					continue;
					IL_011B:
					charts = base.Charts;
					num2 = 0;
					count = charts.Count;
					num = 7;
				}
			}
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x00037BC8 File Offset: 0x00036BC8
		protected void CreateEmptyPane()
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
			this.\u1717 = (spr\u2408)spr\u175E.ᜀ(TBIFFRecord.Pane);
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x00037C18 File Offset: 0x00036C18
		protected void CopyCell(IXLSRange destCell, IXLSRange sourceCell)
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
			this.ᜀ(destCell, sourceCell, CopyRangeOptions.None);
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x00037C5C File Offset: 0x00036C5C
		internal new void ᜀ(IXLSRange A_0, IXLSRange A_1, CopyRangeOptions A_2)
		{
			int num = 1;
			XlsRange xlsRange;
			XlsRange xlsRange2;
			for (;;)
			{
				IL_0009:
				switch (0)
				{
				default:
				{
					int num2 = 1;
					for (;;)
					{
						int num3;
						int num4;
						spr᱒ spr᱒;
						spr᱒ spr᱒2;
						switch (num2)
						{
						case 0:
							if (A_1 == null)
							{
								num2 = 3;
								continue;
							}
							xlsRange = (XlsRange)A_0;
							xlsRange2 = (XlsRange)A_1;
							num2 = 23;
							continue;
						case 2:
							if (xlsRange2.Record != null)
							{
								num2 = 14;
								continue;
							}
							goto IL_01FC;
						case 3:
							goto IL_0130;
						case 4:
							if (!xlsRange2.IsSingleCell)
							{
								num2 = 7;
								continue;
							}
							xlsRange.ExtendedFormatIndex = xlsRange2.ExtendedFormatIndex;
							num2 = 2;
							continue;
						case 5:
							if (true)
							{
							}
							num3 = A_0.Column - A_1.Column;
							goto IL_0147;
						case 6:
							num2 = 4;
							continue;
						case 7:
							goto IL_01E5;
						case 8:
							num2 = 9;
							continue;
						case 9:
							num3 = 0;
							goto IL_0147;
						case 10:
							goto IL_0214;
						case 11:
							if (xlsRange2.Record is spr᱒)
							{
								num2 = 18;
								continue;
							}
							goto IL_01FC;
						case 12:
							return;
						case 13:
							num2 = 22;
							continue;
						case 14:
							num2 = 11;
							continue;
						case 15:
						{
							bool flag;
							if (!flag)
							{
								num2 = 13;
								continue;
							}
							num2 = 17;
							continue;
						}
						case 16:
						{
							bool flag;
							if (!flag)
							{
								num2 = 8;
								continue;
							}
							num2 = 5;
							continue;
						}
						case 17:
							num4 = A_0.Row - A_1.Row;
							goto IL_02B3;
						case 18:
							num2 = 20;
							continue;
						case 19:
							goto IL_0098;
						case 20:
							if (!A_1.HasFormulaArray)
							{
								spr᱒ = (spr᱒)xlsRange2.Record;
								spr᱒2 = (spr᱒)spr᱒.ᜆ();
								spr᱒2.ᜇ((int)((ushort)(A_0.Row - 1)));
								spr᱒2.ᜆ((int)((ushort)(A_0.Column - 1)));
								bool flag = (A_2 & CopyRangeOptions.UpdateFormulas) != CopyRangeOptions.None;
								num2 = 15;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0009;
							default:
								if (false)
								{
								}
								num2 = 12;
								continue;
							}
							break;
						case 21:
							goto IL_0172;
						case 22:
							num4 = 0;
							goto IL_02B3;
						case 23:
							if (xlsRange.IsSingleCell)
							{
								num2 = 6;
								continue;
							}
							goto IL_0272;
						}
						if (A_0 == null)
						{
							num2 = 19;
							continue;
						}
						num2 = 0;
						continue;
						IL_0147:
						int num5 = num3;
						int num6;
						spr᱒2.ᜁ(this.ᜀ(spr᱒.ᜑ(), num6, num5));
						xlsRange.ᜁ(spr᱒2);
						num2 = 21;
						continue;
						IL_01FC:
						A_0.Value = A_1.Value;
						num2 = 10;
						continue;
						IL_02B3:
						num6 = num4;
						num2 = 16;
					}
					break;
				}
				}
			}
			IL_0098:
			throw new ArgumentNullException(RecordTableEnumerator.b("匶尸䠺䤼簾⑀⽂⥄", num));
			IL_0130:
			throw new ArgumentNullException(RecordTableEnumerator.b("䐶嘸为似尾⑀B⁄⭆╈", num));
			IL_0172:
			goto IL_033E;
			IL_01E5:
			goto IL_0272;
			IL_0214:
			goto IL_033E;
			IL_0272:
			throw new ArgumentException(RecordTableEnumerator.b("琶嘸䬺䐼Ἶ㍀♂≄⹆♈╊浌⭎㹐獒㭔㡖ⵘ筚ぜ㹞ᕠb\u0d64䥦", num));
			IL_033E:
			this.ᜀ(xlsRange2, xlsRange);
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x00037FB0 File Offset: 0x00036FB0
		private new void ᜃ(XlsRange A_0, XlsRange A_1)
		{
			int num = 4;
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
					{
						int num3;
						int count;
						if (num3 >= count)
						{
							goto IL_0108;
						}
						IXLSRange range = A_0.Hyperlinks[num3].Range;
						int num4;
						int num5;
						((XlsHyperLink)A_0.Hyperlinks[num3]).Range = this[range.Row + num4, range.Column + num5];
						num3++;
						num2 = 2;
						continue;
					}
					case 2:
						goto IL_00F8;
					case 3:
						goto IL_00F8;
					case 4:
					{
						if (A_1 == null)
						{
							num2 = 8;
							continue;
						}
						int num4 = this.ᜁ(A_0, A_1);
						int num5 = this.ᜂ(A_0, A_1);
						num2 = 7;
						continue;
					}
					case 5:
						goto IL_0083;
					case 6:
						goto IL_0114;
					case 7:
						if (A_0.Hyperlinks != null)
						{
							num2 = 9;
							continue;
						}
						goto IL_0197;
					case 8:
						goto IL_00F3;
					case 9:
					{
						int num3 = 0;
						int count = A_0.Hyperlinks.Count;
						num2 = 3;
						continue;
					}
					}
					if (A_0 != null)
					{
						num2 = 4;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0108;
					default:
						if (false)
						{
						}
						num2 = 5;
						continue;
					}
					IL_00F8:
					num2 = 1;
					continue;
					IL_0108:
					num2 = 6;
				}
				IL_0083:
				throw new ArgumentNullException(RecordTableEnumerator.b("䤹医䬽㈿⅁⅃", num));
				IL_00F3:
				throw new ArgumentNullException(RecordTableEnumerator.b("帹夻䴽㐿", num));
				IL_0114:
				IL_0197:
				if (true)
				{
				}
				return;
			}
			}
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x0003815C File Offset: 0x0003715C
		private new int ᜂ(XlsRange A_0, XlsRange A_1)
		{
			int num;
			for (;;)
			{
				num = 0;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return num;
					case 1:
						if (true)
						{
						}
						num = A_1.Column - A_0.Column;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					case 2:
						if (A_0.Row != A_1.Row)
						{
							num2 = 1;
							continue;
						}
						return num;
					}
					break;
				}
			}
			return num;
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x000381E8 File Offset: 0x000371E8
		private int ᜁ(XlsRange A_0, XlsRange A_1)
		{
			int num;
			for (;;)
			{
				num = 0;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return num;
					case 1:
						if (true)
						{
						}
						num = A_1.Row - A_0.Row;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					case 2:
						if (A_0.Row != A_1.Row)
						{
							num2 = 1;
							continue;
						}
						return num;
					}
					break;
				}
			}
			return num;
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x00038274 File Offset: 0x00037274
		private new void ᜀ(XlsRange A_0, XlsRange A_1)
		{
			int num = 10;
			int num2 = 10;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_0.Comment != null)
					{
						goto IL_010F;
					}
					return;
				case 1:
					if (A_0.IsSingleCell)
					{
						num2 = 4;
						continue;
					}
					goto IL_0078;
				case 2:
					return;
				case 3:
					if (!A_1.IsSingleCell)
					{
						num2 = 8;
						continue;
					}
					num2 = 0;
					continue;
				case 4:
					num2 = 3;
					continue;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_010F;
					default:
						goto IL_0070;
					}
					break;
				case 6:
					A_1.AddComment(A_0.Comment);
					num2 = 2;
					continue;
				case 7:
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
				case 8:
					goto IL_00AA;
				case 9:
					goto IL_00CD;
				}
				if (A_0 == null)
				{
					num2 = 5;
					continue;
				}
				num2 = 7;
				continue;
				IL_010F:
				num2 = 6;
			}
			IL_0070:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("㌿ⵁㅃ㑅⭇⽉", num));
			IL_0078:
			throw new ArgumentException(RecordTableEnumerator.b("\u033fⵁ㑃㽅桇㡉⥋⥍㥏㵑㩓癕㱗㕙籛そཟᙡ䑣\u0b65१ṩཫ٭", num));
			IL_00AA:
			goto IL_0078;
			IL_00CD:
			throw new ArgumentNullException(RecordTableEnumerator.b("\u243f❁㝃㉅", num));
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x000383D8 File Offset: 0x000373D8
		private void ᜁ(bool A_0)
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
			this.ᜁ(A_0, 1);
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x0003841C File Offset: 0x0003741C
		private void ᜁ(bool A_0, int A_1)
		{
			int num = 2;
			if (true)
			{
			}
			int num2 = 8;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_008C;
				case 1:
					goto IL_00C5;
				case 2:
				{
					int num3;
					if (num3 < 0)
					{
						num2 = 5;
						continue;
					}
					this.ᜏ.RemoveRow(num3);
					int num4;
					num4++;
					num3--;
					num2 = 4;
					continue;
				}
				case 3:
				{
					int num4;
					if (num4 >= A_1)
					{
						num2 = 10;
						continue;
					}
					num2 = 2;
					continue;
				}
				case 4:
					goto IL_00C5;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C5;
					default:
					{
						if (false)
						{
						}
						int num4;
						A_1 = num4;
						num2 = 0;
						continue;
					}
					}
					break;
				case 6:
					goto IL_0063;
				case 7:
					return;
				case 9:
				{
					if (A_1 == 0)
					{
						num2 = 7;
						continue;
					}
					base.ParseData();
					int num5 = this.ᜏ.Table.ᜇ() + 1;
					int num4 = 0;
					int num3 = num5;
					num2 = 1;
					continue;
				}
				case 10:
					goto IL_00DF;
				}
				if (A_1 < 0)
				{
					num2 = 6;
					continue;
				}
				num2 = 9;
				continue;
				IL_00C5:
				num2 = 3;
			}
			IL_0063:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("嬷唹䤻倽㐿", num));
			IL_008C:
			IL_00DF:
			this.m_iLastRow = this.ᜏ.Table.ᜇ() + 1;
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x00038584 File Offset: 0x00037584
		private new void ᜀ(bool A_0)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					base.ParseData();
					int iLastColumn = this.m_iLastColumn;
					this.m_iLastColumn = iLastColumn - 1;
					this.ᜏ.RemoveLastColumn(iLastColumn);
					int num = 5;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_010F;
						case 1:
						{
							Rectangle rectangle = Rectangle.FromLTRB(iLastColumn, 0, this.m_book.MaxColumnCount - 1, this.m_book.MaxRowCount - 1);
							Rectangle rectangle2 = Rectangle.FromLTRB(iLastColumn - 1, 0, this.m_book.MaxColumnCount - 1, this.m_book.MaxRowCount - 1);
							int num2 = this.m_book.AddSheetReference(this);
							this.m_book.UpdateFormula(num2, rectangle, num2, rectangle2);
							num = 2;
							continue;
						}
						case 2:
							return;
						case 3:
							if (A_0)
							{
								num = 1;
								continue;
							}
							return;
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
								this.m_iLastColumn = (this.m_iFirstColumn = int.MaxValue);
								if (true)
								{
								}
								num = 0;
								continue;
							}
							break;
						case 5:
							if (this.m_iFirstColumn > this.m_iLastColumn)
							{
								num = 4;
								continue;
							}
							goto IL_010F;
						}
						break;
						IL_010F:
						num = 3;
					}
				}
				return;
			}
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x000386EC File Offset: 0x000376EC
		private new void ᜀ(bool A_0, int A_1)
		{
			if (true)
			{
			}
			switch (0)
			{
			default:
				for (;;)
				{
					IL_004F:
					base.ParseData();
					int iLastColumn = this.m_iLastColumn;
					this.m_iLastColumn = iLastColumn - 1;
					int num = 0;
					int num2;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0187:
						num2 = 5;
						break;
					default:
						if (false)
						{
						}
						num2 = 10;
						break;
					}
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (A_0)
							{
								num2 = 7;
								continue;
							}
							return;
						case 1:
							if (this.m_iFirstColumn > this.m_iLastColumn)
							{
								num2 = 9;
								continue;
							}
							goto IL_01CB;
						case 2:
							if (this.m_iLastColumn < 0)
							{
								num2 = 4;
								continue;
							}
							this.ᜏ.RemoveLastColumn(this.m_iLastColumn + 1);
							num++;
							this.m_iLastColumn--;
							num2 = 8;
							continue;
						case 3:
							num2 = 2;
							continue;
						case 4:
							goto IL_00B5;
						case 5:
							return;
						case 6:
							if (num < A_1)
							{
								num2 = 3;
								continue;
							}
							goto IL_00B5;
						case 7:
							goto IL_01E6;
						case 8:
							goto IL_00FD;
						case 9:
							this.m_iLastColumn = (this.m_iFirstColumn = int.MaxValue);
							num2 = 11;
							continue;
						case 10:
							goto IL_00FD;
						case 11:
							goto IL_01CB;
						}
						goto IL_004F;
						IL_00B5:
						this.m_iLastColumn = this.ᜏ.LastColumn + 1;
						num2 = 1;
						continue;
						IL_00FD:
						num2 = 6;
						continue;
						IL_01CB:
						num2 = 0;
					}
					IL_01E6:
					Rectangle rectangle = Rectangle.FromLTRB(iLastColumn + A_1 - 1, 0, this.m_book.MaxColumnCount - 1, this.m_book.MaxRowCount - 1);
					Rectangle rectangle2 = Rectangle.FromLTRB(iLastColumn - 1, 0, this.m_book.MaxColumnCount - 1, this.m_book.MaxRowCount - 1);
					int num3 = this.m_book.AddSheetReference(this);
					this.m_book.UpdateFormula(num3, rectangle, num3, rectangle2);
					goto IL_0187;
				}
				return;
			}
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x0003890C File Offset: 0x0003790C
		private new void ᜀ(Rectangle A_0)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					base.ParseData();
					int num = 11;
					for (;;)
					{
						int num7;
						switch (num)
						{
						case 0:
							goto IL_00ED;
						case 1:
							goto IL_015C;
						case 2:
							goto IL_00ED;
						case 3:
							return;
						case 4:
							goto IL_0082;
						case 5:
						{
							int num2 = A_0.Top + 1;
							int num3 = A_0.Left + 1;
							int num4 = A_0.Bottom + 1;
							int num5 = A_0.Right + 1;
							int num6 = num2;
							num = 0;
							continue;
						}
						case 6:
						{
							int num4;
							int num6;
							if (num6 > num4)
							{
								num = 3;
								continue;
							}
							int num3;
							num7 = num3;
							num = 4;
							continue;
						}
						case 7:
						{
							XlsRange range;
							if (range != null)
							{
								num = 1;
								continue;
							}
							goto IL_00AC;
						}
						case 8:
						{
							if (true)
							{
							}
							int num5;
							if (num7 > num5)
							{
								num = 10;
								continue;
							}
							int num6;
							long num8 = sprṔ.ᜀ(num7, num6);
							XlsRange range = this.ᜏ.GetRange(num8);
							num = 7;
							continue;
						}
						case 9:
							goto IL_00AC;
						case 10:
						{
							int num6;
							num6++;
							num = 2;
							continue;
						}
						case 11:
							if (this.ᜏ.UseCache)
							{
								num = 5;
								continue;
							}
							return;
						case 12:
							goto IL_0082;
						}
						break;
						IL_0082:
						num = 8;
						continue;
						IL_00AC:
						num7++;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
						{
							IL_015C:
							XlsRange range;
							range.PartialClear();
							num = 9;
							continue;
						}
						default:
							if (false)
							{
							}
							num = 12;
							continue;
						}
						IL_00ED:
						num = 6;
					}
				}
				return;
			}
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x00038AC8 File Offset: 0x00037AC8
		private new sprủ ᜀ(IXLSRange A_0, IXLSRange A_1, ref int A_2, ref int A_3, XlsCellRecordCollection A_4)
		{
			int num = 19;
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						goto IL_008C;
					}
					break;
				case 1:
					goto IL_0060;
				case 2:
					if (A_4 == null)
					{
						num2 = 1;
						continue;
					}
					goto IL_00DF;
				case 3:
					if (A_1 == null)
					{
						num2 = 4;
						continue;
					}
					num2 = 2;
					continue;
				case 4:
					goto IL_00D3;
				}
				if (A_0 == null)
				{
					if (true)
					{
					}
					num2 = 0;
				}
				else
				{
					num2 = 3;
				}
			}
			IL_0060:
			throw new ArgumentNullException(RecordTableEnumerator.b("㵈⩊⽌⍎㑐R㩔≖⭘㡚㡜", num));
			IL_008C:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("㩈⑊㡌㵎㉐㙒", num));
			IL_00D3:
			throw new ArgumentNullException(RecordTableEnumerator.b("ⵈ⹊㹌㭎㡐㵒㑔⍖じ㑚㍜", num));
			IL_00DF:
			XlsWorksheet xlsWorksheet = (XlsWorksheet)A_1.Parent;
			XlsWorksheet xlsWorksheet2 = (XlsWorksheet)A_0.Worksheet;
			int num3 = A_1.Row - A_0.Row;
			int num4 = A_1.Column - A_0.Column;
			int lastColumn = A_0.LastColumn;
			int column = A_0.Column;
			return A_4.ᜀ((XlsRange)A_0, num3, num4, ref A_2, ref A_3);
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x00038C08 File Offset: 0x00037C08
		private new void ᜀ(sprủ A_0, sprủ A_1, bool A_2)
		{
			int num = 5;
			int num2;
			int num3;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00EC:
				A_1.ᜄ(num2);
				num3 = 25;
				break;
			default:
				if (false)
				{
				}
				switch (0)
				{
				default:
					num3 = 24;
					break;
				}
				break;
			}
			for (;;)
			{
				switch (num3)
				{
				case 0:
				{
					sprᱧ sprᱧ;
					sprᱧ sprᱧ2;
					sprᱧ.ᜀ(sprᱧ2);
					num3 = 17;
					continue;
				}
				case 1:
				{
					sprᱧ sprᱧ;
					if (sprᱧ != null)
					{
						num3 = 15;
						continue;
					}
					goto IL_019D;
				}
				case 2:
					goto IL_02C9;
				case 3:
				{
					sprᱧ sprᱧ = new sprᱧ(num2, base.AppImplementation.ᜅ(), A_1.ᜈ().DefaultXFIndex);
					A_1.ᜀ(num2, sprᱧ);
					num3 = 5;
					continue;
				}
				case 4:
					goto IL_01CD;
				case 5:
					goto IL_00CC;
				case 6:
				{
					sprᱧ sprᱧ2;
					if (sprᱧ2.ᜈ() > 0)
					{
						num3 = 18;
						continue;
					}
					goto IL_019D;
				}
				case 7:
					goto IL_019D;
				case 8:
					if (true)
					{
					}
					num3 = 21;
					continue;
				case 9:
				{
					sprᱧ sprᱧ;
					if (sprᱧ.ᜈ() == 0)
					{
						num3 = 8;
						continue;
					}
					goto IL_019D;
				}
				case 10:
					return;
				case 11:
					num3 = 1;
					continue;
				case 12:
					goto IL_021A;
				case 13:
					goto IL_00C7;
				case 14:
					if (A_1 == null)
					{
						num3 = 2;
						continue;
					}
					num3 = 16;
					continue;
				case 15:
					num3 = 9;
					continue;
				case 16:
				{
					if (A_0.ᜁ() < 0)
					{
						num3 = 10;
						continue;
					}
					num2 = A_0.ᜁ();
					int num4 = A_0.ᜇ();
					num3 = 12;
					continue;
				}
				case 17:
					goto IL_012D;
				case 18:
				{
					sprᱧ sprᱧ2;
					sprᜑ.ᜁ(this, sprᱧ2.\u171C() + 1);
					sprᜑ.ᜁ(this, sprᱧ2.\u171E() + 1);
					sprᱧ sprᱧ;
					sprᱧ.ᜀ(sprᱧ2, base.ReservedHandle.\u171D(), A_1.ᜈ().HeapHandle);
					num3 = 7;
					continue;
				}
				case 19:
					return;
				case 20:
				{
					sprᱧ sprᱧ;
					if (sprᱧ == null)
					{
						num3 = 3;
						continue;
					}
					goto IL_00CC;
				}
				case 21:
					if (A_2)
					{
						num3 = 4;
						continue;
					}
					goto IL_019D;
				case 22:
					goto IL_021A;
				case 23:
					if (A_2)
					{
						num3 = 0;
						continue;
					}
					goto IL_012D;
				case 25:
					goto IL_019D;
				case 26:
				{
					int num4;
					if (num2 > num4)
					{
						num3 = 19;
						continue;
					}
					sprᱧ sprᱧ2 = A_0.ᜄ().ᜁ(num2);
					sprᱧ sprᱧ = A_1.ᜄ().ᜁ(num2);
					num3 = 27;
					continue;
				}
				case 27:
				{
					sprᱧ sprᱧ2;
					if (sprᱧ2 == null)
					{
						num3 = 11;
						continue;
					}
					sprᱧ sprᱧ = A_1.ᜄ().ᜁ(num2);
					sprᜑ.ᜀ(this, num2 + 1);
					num3 = 20;
					continue;
				}
				}
				if (A_0 == null)
				{
					num3 = 13;
					continue;
				}
				num3 = 14;
				continue;
				IL_00CC:
				num3 = 23;
				continue;
				IL_012D:
				num3 = 6;
				continue;
				IL_019D:
				num2++;
				num3 = 22;
				continue;
				IL_021A:
				num3 = 26;
			}
			IL_00C7:
			throw new ArgumentNullException(RecordTableEnumerator.b("䠺刼䨾㍀⁂⁄", num));
			IL_01CD:
			goto IL_00EC;
			IL_02C9:
			throw new ArgumentNullException(RecordTableEnumerator.b("强堼䰾㕀⩂⭄♆㵈≊≌ⅎ", num));
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x00038F90 File Offset: 0x00037F90
		private new static void ᜀ(IDictionary A_0, Rectangle A_1)
		{
			int num = 15;
			switch (0)
			{
			default:
			{
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						int num3;
						int num4;
						if (num3 > num4)
						{
							num2 = 5;
							continue;
						}
						int num6;
						long num5 = sprṔ.ᜀ(num3, num6);
						A_0.Remove(num5);
						num3++;
						num2 = 9;
						continue;
					}
					case 1:
						goto IL_0114;
					case 3:
						goto IL_0114;
					case 4:
						goto IL_008B;
					case 5:
					{
						int num6;
						num6++;
						num2 = 1;
						continue;
					}
					case 6:
						return;
					case 7:
						goto IL_0090;
					case 8:
					{
						int num6;
						int num7;
						if (num6 > num7)
						{
							num2 = 6;
							continue;
						}
						int num8;
						int num3 = num8;
						num2 = 7;
						continue;
					}
					case 9:
						goto IL_0090;
					}
					if (true)
					{
					}
					if (A_0 != null)
					{
						int num9 = A_1.Top + 1;
						int num8 = A_1.Left + 1;
						int num7 = A_1.Bottom + 1;
						int num4 = A_1.Right + 1;
						int num6 = num9;
						num2 = 3;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0133;
					default:
						if (false)
						{
						}
						num2 = 4;
						continue;
					}
					IL_0090:
					num2 = 0;
					continue;
					IL_0114:
					num2 = 8;
				}
				IL_008B:
				IL_0133:
				throw new ArgumentNullException(RecordTableEnumerator.b("⅄⹆⩈㽊\u244c⁎㽐㉒❔⹖", num));
			}
			}
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x0003910C File Offset: 0x0003810C
		internal new void ᜀ(ICombinedRange A_0, bool? A_1)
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
			this.ᜰ.ᜀ(A_0, A_1);
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x00039154 File Offset: 0x00038154
		private new void ᜀ(spr\u225F A_0, IWorksheet A_1, int A_2, int A_3)
		{
			int num = 2;
			for (;;)
			{
				if (true)
				{
				}
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_0046;
					case 2:
						if (A_1 == null)
						{
							num2 = 3;
							continue;
						}
						goto IL_0085;
					case 3:
						goto IL_006F;
					}
					if (A_0 == null)
					{
						num2 = 1;
					}
					else
					{
						num2 = 2;
					}
				}
				IL_0085:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_009B;
				}
			}
			IL_0046:
			throw new ArgumentNullException(RecordTableEnumerator.b("夷䠹主弽㤿", num));
			IL_006F:
			throw new ArgumentNullException(RecordTableEnumerator.b("尷弹伻䨽ጿ⩁⅃⍅㱇", num));
			IL_009B:
			if (false)
			{
			}
			XlsWorkbook xlsWorkbook = (XlsWorkbook)A_1.Workbook;
			A_0.ᜀ(xlsWorkbook.FormulaUtil.ᜀ(A_0.ᜅ(), A_2, A_3));
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x00039228 File Offset: 0x00038228
		private new sprủ ᜀ(int A_0, int A_1, Rectangle A_2, sprủ A_3, sprủ A_4)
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
				if (!UtilityMethods.ᜀ(A_2, A_1, A_0))
				{
					if (true)
					{
					}
					return A_4;
				}
				break;
			}
			return A_3;
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x00039274 File Offset: 0x00038274
		private new Dictionary<int, int> ᜀ(int A_0, int A_1, int A_2, int A_3, XlsWorksheet A_4, out Dictionary<int, int> A_5)
		{
			int num = 9;
			switch (0)
			{
			default:
			{
				int num2 = 1;
				IList<spr\u192F> list;
				for (;;)
				{
					int num5;
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00C5;
						default:
						{
							if (false)
							{
							}
							int num3;
							int num4;
							if (num3 >= num4)
							{
								num2 = 5;
								continue;
							}
							num5 = A_1;
							int num6 = A_1 + A_3;
							num2 = 9;
							continue;
						}
						}
						break;
					case 2:
					{
						spr\u23A5 spr_u23A;
						if (spr_u23A != null)
						{
							num2 = 13;
							continue;
						}
						goto IL_0077;
					}
					case 3:
						goto IL_0077;
					case 4:
						goto IL_0128;
					case 5:
						goto IL_018C;
					case 6:
						goto IL_00FD;
					case 7:
					{
						int num6;
						if (num5 >= num6)
						{
							num2 = 14;
							continue;
						}
						int num3;
						long num7 = sprṔ.ᜀ(num5, num3);
						spr\u23A5 spr_u23A = this.ᜏ.ᜄ(num7);
						num2 = 2;
						continue;
					}
					case 8:
						goto IL_0072;
					case 9:
						goto IL_0128;
					case 10:
						goto IL_014B;
					case 11:
						goto IL_014B;
					case 12:
					{
						if (this.m_book == A_4.Workbook)
						{
							num2 = 6;
							continue;
						}
						base.ParseData();
						A_5 = new Dictionary<int, int>();
						Dictionary<int, object> dictionary = new Dictionary<int, object>();
						list = new List<spr\u192F>();
						sprᢖ sprᢖ = this.m_book.InnerExtFormats;
						int num3 = A_0;
						int num4 = A_0 + A_2;
						num2 = 10;
						continue;
					}
					case 13:
					{
						spr\u23A5 spr_u23A;
						int num8 = (int)spr_u23A.ᜆ();
						Dictionary<int, object> dictionary;
						sprᢖ sprᢖ;
						sprᢖ.ᜀ(dictionary, list, num8);
						num2 = 3;
						continue;
					}
					case 14:
					{
						int num3;
						num3++;
						num2 = 11;
						continue;
					}
					}
					if (A_4 == null)
					{
						num2 = 8;
						continue;
					}
					goto IL_00C5;
					IL_0077:
					num5++;
					num2 = 4;
					continue;
					IL_00C5:
					A_5 = null;
					num2 = 12;
					continue;
					IL_0128:
					num2 = 7;
					continue;
					IL_014B:
					num2 = 0;
				}
				IL_0072:
				throw new ArgumentNullException(RecordTableEnumerator.b("嬾⑀あㅄᑆⅈ⹊⡌㭎", num));
				IL_00FD:
				return null;
				IL_018C:
				XlsWorkbook parentWorkbook = A_4.ParentWorkbook;
				sprᢖ sprᢖ2 = parentWorkbook.InnerExtFormats;
				return sprᢖ2.ᜀ(list, out A_5);
			}
			}
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x000394A8 File Offset: 0x000384A8
		private new void ᜀ(long A_0)
		{
			for (;;)
			{
				if (true)
				{
				}
				base.ParseData();
				this.ᜏ.Remove(A_0);
				XlsRange range = this.ᜏ.GetRange(A_0);
				int num = 2;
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
							break;
						default:
							if (false)
							{
							}
							range.ClearContents();
							num = 0;
							continue;
						}
						break;
					case 2:
						if (range != null)
						{
							num = 1;
							continue;
						}
						return;
					}
					break;
				}
			}
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x00039540 File Offset: 0x00038540
		private new void ᜀ(spr\u225F A_0)
		{
			switch (0)
			{
			default:
			{
				int num;
				int num2;
				int num3;
				int num4;
				for (;;)
				{
					base.ParseData();
					Ptg ptg = FormulaUtil.ᜀ(FormulaToken.tExp, new object[]
					{
						A_0.ᜉ(),
						(ushort)A_0.ᜈ()
					});
					num = A_0.ᜍ();
					num2 = A_0.ᜀ();
					num3 = A_0.ᜉ();
					num4 = A_0.ᜈ();
					int num5 = num3;
					int num6 = 1;
					for (;;)
					{
						switch (num6)
						{
						case 0:
						{
							if (num5 > num)
							{
								num6 = 5;
								continue;
							}
							int num7 = num4;
							num6 = 2;
							continue;
						}
						case 1:
							goto IL_0117;
						case 2:
							goto IL_0112;
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0112;
							default:
								if (true)
								{
								}
								if (false)
								{
								}
								goto IL_0117;
							}
							break;
						case 4:
						{
							int num7;
							if (num7 > num2)
							{
								num6 = 7;
								continue;
							}
							long num8 = sprṔ.ᜀ(num7 + 1, num5 + 1);
							spr᱒ spr᱒ = (spr᱒)spr\u175E.ᜀ(TBIFFRecord.Formula);
							spr᱒.ᜇ(num5);
							spr᱒.ᜆ(num7);
							spr᱒.ᜁ(new Ptg[] { (Ptg)ptg.Clone() });
							this.ᜏ.ᜁ(num8, spr᱒);
							XlsRange xlsRange = (XlsRange)this.AllocatedRange[num5 + 1, num7 + 1];
							xlsRange.\u171B();
							num7++;
							num6 = 6;
							continue;
						}
						case 5:
							goto IL_0137;
						case 6:
							goto IL_00E0;
						case 7:
							num5++;
							num6 = 3;
							continue;
						}
						break;
						IL_00E0:
						num6 = 4;
						continue;
						IL_0112:
						goto IL_00E0;
						IL_0117:
						num6 = 0;
					}
				}
				IL_0137:
				this.UpdateFirstLast(num3 + 1, num4 + 1);
				this.UpdateFirstLast(num + 1, num2 + 1);
				return;
			}
			}
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x00039738 File Offset: 0x00038738
		private new spr\u225F ᜀ(spr\u225F A_0, IXLSRange A_1, IXLSRange A_2, int A_3, int A_4, bool A_5)
		{
			int num = 14;
			switch (0)
			{
			default:
			{
				spr\u225F spr_u225F;
				int num4;
				for (;;)
				{
					IL_0017:
					int num2 = 10;
					for (;;)
					{
						int num3;
						switch (num2)
						{
						case 0:
							if (A_1 == null)
							{
								num2 = 16;
								continue;
							}
							num2 = 18;
							continue;
						case 1:
							if (!A_5)
							{
								num2 = 5;
								continue;
							}
							num2 = 6;
							continue;
						case 2:
							num2 = 17;
							continue;
						case 3:
							goto IL_032D;
						case 4:
						{
							Rectangle rectangle;
							if (rectangle.Left < 0)
							{
								num2 = 7;
								continue;
							}
							num2 = 15;
							continue;
						}
						case 5:
							num2 = 11;
							continue;
						case 6:
							num3 = spr_u225F.ᜉ() - A_0.ᜉ();
							goto IL_0342;
						case 7:
							goto IL_0286;
						case 8:
						{
							Rectangle rectangle;
							if (rectangle.IsEmpty)
							{
								num2 = 12;
								continue;
							}
							rectangle.Offset(A_1.Row - A_2.Row, A_1.Column - A_2.Column);
							num2 = 4;
							continue;
						}
						case 9:
							goto IL_031F;
						case 11:
							num3 = 0;
							goto IL_0342;
						case 12:
							goto IL_0132;
						case 13:
							goto IL_0088;
						case 14:
							if (!A_5)
							{
								num2 = 2;
								continue;
							}
							num2 = 3;
							continue;
						case 15:
						{
							Rectangle rectangle;
							if (rectangle.Top < 0)
							{
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0017;
								}
								if (false)
								{
								}
								num2 = 9;
								continue;
							}
							if (true)
							{
							}
							spr_u225F = (spr\u225F)spr\u175E.ᜀ(TBIFFRecord.Array);
							spr_u225F.ᜂ(A_3 + A_1.Row - A_2.Row - 1);
							spr_u225F.ᜃ(A_4 + A_1.Column - A_2.Column - 1);
							spr_u225F.ᜀ(spr_u225F.ᜉ() - rectangle.Left + rectangle.Right);
							spr_u225F.ᜁ(spr_u225F.ᜈ() - rectangle.Top + rectangle.Bottom);
							spr_u225F.ᜀ(true);
							spr_u225F.ᜁ(true);
							num2 = 1;
							continue;
						}
						case 16:
							goto IL_02A6;
						case 17:
							goto IL_021D;
						case 18:
						{
							if (A_2 == null)
							{
								num2 = 19;
								continue;
							}
							base.ParseData();
							Rectangle rectangle2 = Rectangle.FromLTRB(A_0.ᜉ(), A_0.ᜈ(), A_0.ᜍ(), A_0.ᜀ());
							Rectangle rectangle3 = Rectangle.FromLTRB(A_2.Row - 1, A_2.Column - 1, A_2.LastRow - 1, A_2.LastColumn - 1);
							Rectangle rectangle = Rectangle.Intersect(rectangle2, rectangle3);
							num2 = 8;
							continue;
						}
						case 19:
							goto IL_0241;
						}
						if (A_0 == null)
						{
							num2 = 13;
							continue;
						}
						num2 = 0;
						continue;
						IL_0342:
						num4 = num3;
						num2 = 14;
					}
				}
				IL_0088:
				throw new ArgumentNullException(RecordTableEnumerator.b("╃㑅㩇⭉㕋ᵍ㽏❑♓㕕㵗", num));
				IL_0132:
				throw new ArgumentNullException(RecordTableEnumerator.b("\u0d43⡅㱇⽉㹋㵍㕏ㅑ⁓㽕㝗㑙籛㝝\u135f䉡ţ\u0b65ᡧṩᕫ", num));
				IL_021D:
				int num5 = 0;
				goto IL_0365;
				IL_0241:
				throw new ArgumentNullException(RecordTableEnumerator.b("㝃⥅㵇㡉⽋⭍", num));
				IL_0286:
				throw new ArgumentOutOfRangeException();
				IL_02A6:
				throw new ArgumentNullException(RecordTableEnumerator.b("⁃⍅㭇㹉╋⁍ㅏ♑㵓㥕㙗", num));
				IL_031F:
				throw new ArgumentOutOfRangeException();
				IL_032D:
				num5 = spr_u225F.ᜈ() - A_0.ᜈ();
				IL_0365:
				int num6 = num5;
				spr_u225F.ᜀ(this.ᜀ(A_0.ᜅ(), num4, num6));
				return spr_u225F;
			}
			}
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x00039AC4 File Offset: 0x00038AC4
		protected void CheckRangesSizes(IXLSRange destination, IXLSRange source)
		{
			int num = 3;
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
						continue;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				case 1:
					if (destination.LastColumn - destination.Column != source.LastColumn - source.Column)
					{
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					return;
				case 3:
					goto IL_00B6;
				}
				if (destination.LastRow - destination.Row != source.LastRow - source.Row)
				{
					break;
				}
				num2 = 0;
			}
			IL_004F:
			throw new ArgumentException(RecordTableEnumerator.b("欸娺匼堾⑀あ敄⍆♈歊⍌⁎═獒㡔㙖ⵘ㡚㕜煞", num));
			IL_00B6:
			goto IL_004F;
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x00039B94 File Offset: 0x00038B94
		private new void ᜀ(IXLSRange A_0, IXLSRange A_1)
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
			XlsWorksheet.ᜀ(A_0, A_1, false);
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x00039BD8 File Offset: 0x00038BD8
		private new static void ᜀ(IXLSRange A_0, IXLSRange A_1, bool A_2)
		{
			switch (0)
			{
			default:
			{
				XlsRange xlsRange;
				XlsRange xlsRange2;
				spr\u1FBC spr_u1FBC;
				for (;;)
				{
					xlsRange = (XlsRange)A_1;
					xlsRange2 = (XlsRange)A_0;
					spr_u1FBC = xlsRange.InnerWorksheet.MergeCells;
					spr\u1FBC spr_u1FBC2 = xlsRange2.InnerWorksheet.MergeCells;
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								if (false)
								{
								}
								if (spr_u1FBC != null)
								{
									num = 3;
									continue;
								}
								return;
							}
							break;
						case 1:
							goto IL_010B;
						case 2:
							goto IL_0136;
						case 3:
							num = 4;
							continue;
						case 4:
						{
							if (spr_u1FBC == spr_u1FBC2)
							{
								num = 2;
								continue;
							}
							int num2 = A_0.Row - A_1.Row;
							int num3 = A_0.Column - A_1.Column;
							List<spr\u25A6.ᜀ> list = spr_u1FBC.ᜀ(xlsRange, A_2);
							Rectangle rectangle = Rectangle.FromLTRB(A_0.Column - 1, A_0.Row - 1, A_0.LastColumn - 1, A_0.LastRow - 1);
							spr_u1FBC2.ᜀ(rectangle);
							spr_u1FBC2.ᜀ(list, num2, num3);
							num = 1;
							continue;
						}
						}
						break;
					}
				}
				IL_010B:
				return;
				IL_0136:
				spr_u1FBC.ᜀ(xlsRange2, xlsRange, A_2);
				return;
			}
			}
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x00039D20 File Offset: 0x00038D20
		internal spr\u2114 ᜌ(int A_0)
		{
			int num = 17;
			int num2 = 0;
			spr\u2114 spr_u;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					goto IL_0064;
				case 2:
					if (this.\u171C != null)
					{
						num2 = 4;
						continue;
					}
					return spr_u;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						goto IL_009E;
					}
					break;
				case 4:
					this.\u171C.TryGetValue(A_0, out spr_u);
					num2 = 1;
					continue;
				}
				if (A_0 < 0)
				{
					if (true)
					{
					}
					num2 = 3;
				}
				else
				{
					base.ParseData();
					spr_u = null;
					num2 = 2;
				}
			}
			IL_0064:
			return spr_u;
			IL_009E:
			if (false)
			{
			}
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⹆❈⽊⡌㝎煐潒畔杖", num));
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x00039DE8 File Offset: 0x00038DE8
		internal new void ᜀ(spr\u2114 A_0)
		{
			switch (0)
			{
			default:
			{
				int num;
				long num3;
				for (;;)
				{
					base.ParseData();
					num = (int)A_0.ᜄ();
					bool flag = this.\u171C == null;
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (flag)
							{
								goto IL_0089;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_007F;
							default:
								if (false)
								{
								}
								num2 = 4;
								continue;
							}
							break;
						case 1:
							if (this.\u171C.ContainsKey(num))
							{
								num2 = 3;
								continue;
							}
							goto IL_0089;
						case 2:
							this.\u171C = new SortedList<int, spr\u2114>();
							this.\u171D = new SortedList<long, spr\u2114>();
							num2 = 6;
							continue;
						case 3:
						{
							spr\u2114 spr_u = this.\u171C[num];
							num3 = sprṔ.ᜀ((int)spr_u.ᜁ(), (int)spr_u.ᜀ());
							this.\u171D.Remove(num3);
							num2 = 5;
							continue;
						}
						case 4:
							goto IL_007F;
						case 5:
							goto IL_00E1;
						case 6:
							goto IL_0137;
						case 7:
							if (flag)
							{
								num2 = 2;
								continue;
							}
							goto IL_0139;
						}
						break;
						IL_007F:
						if (true)
						{
						}
						num2 = 1;
						continue;
						IL_0089:
						num2 = 7;
					}
				}
				IL_00E1:
				IL_0137:
				IL_0139:
				this.\u171C[num] = A_0;
				num3 = sprṔ.ᜀ((int)A_0.ᜁ(), (int)A_0.ᜀ());
				this.\u171D[num3] = A_0;
				return;
			}
			}
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x00039F5C File Offset: 0x00038F5C
		public void AutofitRow(int rowIndex, int firstColumn, int lastColumn, bool bRaiseEvents)
		{
			int num = 17;
			switch (0)
			{
			default:
			{
				bool flag;
				double num4;
				for (;;)
				{
					base.ParseData();
					RichTextString richTextString = new RichTextString(base.AppImplementation, this, false, true);
					int num2 = 5;
					for (;;)
					{
						SizeF sizeF2;
						int num5;
						switch (num2)
						{
						case 0:
							goto IL_015F;
						case 1:
							goto IL_0161;
						case 2:
							goto IL_019D;
						case 3:
						{
							long num3;
							SizeF sizeF = this.ᜀ(num3, true, richTextString, false, out flag);
							num2 = 8;
							continue;
						}
						case 4:
							if (true)
							{
							}
							if (num4 > 409.5)
							{
								num2 = 11;
								continue;
							}
							goto IL_031F;
						case 5:
							if (firstColumn != 0)
							{
								num2 = 6;
								continue;
							}
							return;
						case 6:
							num2 = 12;
							continue;
						case 7:
							goto IL_0293;
						case 8:
						{
							SizeF sizeF;
							if (sizeF2.Height < sizeF.Height)
							{
								num2 = 10;
								continue;
							}
							goto IL_0293;
						}
						case 9:
							num2 = 14;
							continue;
						case 10:
						{
							SizeF sizeF;
							sizeF2.Height = sizeF.Height;
							num2 = 7;
							continue;
						}
						case 11:
							num4 = 409.5;
							num2 = 2;
							continue;
						case 12:
							if (lastColumn != 0)
							{
								num2 = 9;
								continue;
							}
							return;
						case 13:
							sizeF2.Height = (this.m_book.Styles[RecordTableEnumerator.b("\u0946♈㥊⁌⹎㵐", num)].Font as FontWrapper).Wrapped.MeasureString('0'.ToString()).Height;
							num2 = 19;
							continue;
						case 14:
							if (firstColumn > lastColumn)
							{
								num2 = 0;
								continue;
							}
							sizeF2 = new SizeF(0f, 0f);
							(this.m_book.Styles[RecordTableEnumerator.b("\u0946♈㥊⁌⹎㵐", num)].Font as FontWrapper).Wrapped;
							flag = false;
							num5 = firstColumn;
							num2 = 1;
							continue;
						case 15:
						{
							if (num5 > lastColumn)
							{
								num2 = 20;
								continue;
							}
							long num3 = sprṔ.ᜀ(num5, rowIndex);
							num2 = 18;
							continue;
						}
						case 16:
							if (sizeF2.Height == 0f)
							{
								num2 = 13;
								continue;
							}
							goto IL_00FE;
						case 17:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_028E;
							default:
								if (false)
								{
								}
								goto IL_0161;
							}
							break;
						case 18:
						{
							long num3;
							if (this.ᜏ.Contains(num3))
							{
								num2 = 3;
								continue;
							}
							goto IL_0293;
						}
						case 19:
							goto IL_028E;
						case 20:
							num2 = 16;
							continue;
						}
						break;
						IL_00FE:
						num4 = spr\u17FF.ᜀ((double)sizeF2.Height, MeasureUnits.Point);
						num2 = 4;
						continue;
						IL_028E:
						goto IL_00FE;
						IL_0161:
						num2 = 15;
						continue;
						IL_0293:
						num5++;
						num2 = 17;
					}
				}
				return;
				IL_015F:
				return;
				IL_019D:
				IL_031F:
				(this.AllocatedRange[rowIndex, firstColumn] as XlsRange).SetRowHeight(num4, flag);
				return;
			}
			}
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x0003A2A4 File Offset: 0x000392A4
		internal new void ᜀ(int A_0, double A_1, bool A_2, MeasureUnits A_3, bool A_4)
		{
			sprᱧ sprᱧ;
			for (;;)
			{
				A_1 = base.ReservedHandle.ᜀ(A_1, A_3, MeasureUnits.Point);
				sprᱧ = sprᜑ.ᜀ(this, A_0 - 1, true);
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						ushort num2;
						if (sprᱧ.\u1718() != num2)
						{
							num = 1;
							continue;
						}
						goto IL_0065;
					}
					case 1:
					{
						ushort num2;
						sprᱧ.ᜃ(num2);
						sprᱧ.ᜊ(A_2);
						sprᜑ.ᜀ(this, A_0);
						base.SetChanged();
						num = 7;
						continue;
					}
					case 2:
					{
						if (A_1 == 0.0)
						{
							num = 5;
							continue;
						}
						ushort num2 = (ushort)Math.Round(A_1 * 20.0);
						num = 0;
						continue;
					}
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00D7;
						default:
							if (false)
							{
							}
							if (A_4)
							{
								num = 4;
								continue;
							}
							return;
						}
						break;
					case 4:
						goto IL_00D7;
					case 5:
						goto IL_0063;
					case 6:
						return;
					case 7:
						goto IL_0065;
					}
					break;
					IL_0065:
					num = 3;
					continue;
					IL_00D7:
					this.RaiseRowHeightChangedEvent(A_0, A_1);
					if (true)
					{
					}
					num = 6;
				}
			}
			IL_0063:
			sprᱧ.ᜅ(true);
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x0003A3E0 File Offset: 0x000393E0
		private bool ᜆ(int A_0)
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
			return this.ᜁ(A_0, true);
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x0003A424 File Offset: 0x00039424
		private bool ᜁ(int A_0, bool A_1)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					base.ParseData();
					int num = 5;
					for (;;)
					{
						bool flag;
						spr\u23A5 spr_u23A;
						int num3;
						switch (num)
						{
						case 0:
						{
							flag = true;
							long num2;
							spr_u23A = this.ᜏ.ᜄ(num2);
							num = 1;
							continue;
						}
						case 1:
							if (A_1)
							{
								num = 13;
								continue;
							}
							goto IL_0094;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_016B;
							default:
								if (false)
								{
								}
								num = 15;
								continue;
							}
							break;
						case 3:
						{
							long num2;
							if (this.ᜏ.Contains(num2))
							{
								num = 0;
								continue;
							}
							goto IL_010A;
						}
						case 4:
							goto IL_0094;
						case 5:
							if (A_0 >= this.m_iFirstRow)
							{
								num = 17;
								continue;
							}
							return true;
						case 6:
							goto IL_0226;
						case 7:
						{
							if (A_0 > this.m_iLastRow)
							{
								num = 6;
								continue;
							}
							int defaultXFIndex = this.m_book.DefaultXFIndex;
							num3 = this.m_iFirstColumn;
							num = 9;
							continue;
						}
						case 8:
							if (flag)
							{
								num = 19;
								continue;
							}
							goto IL_010A;
						case 9:
							goto IL_0139;
						case 10:
							goto IL_0126;
						case 11:
							return true;
						case 12:
							goto IL_016B;
						case 13:
							num = 12;
							continue;
						case 14:
						{
							int defaultXFIndex;
							int num4;
							if (num4 != defaultXFIndex)
							{
								num = 2;
								continue;
							}
							goto IL_0126;
						}
						case 15:
						{
							int num4;
							if (num4 == 0)
							{
								num = 10;
								continue;
							}
							goto IL_0094;
						}
						case 16:
							goto IL_0139;
						case 17:
							num = 7;
							continue;
						case 18:
						{
							if (num3 > this.m_iLastColumn)
							{
								num = 11;
								continue;
							}
							long num2 = sprṔ.ᜀ(num3, A_0);
							num = 3;
							continue;
						}
						case 19:
							return false;
						case 20:
						{
							int num4 = (int)spr_u23A.ᜆ();
							num = 14;
							continue;
						}
						}
						break;
						IL_0094:
						num = 8;
						continue;
						IL_016B:
						if (spr_u23A.get_TypeCode() == TBIFFRecord.Blank)
						{
							num = 20;
							continue;
						}
						goto IL_0094;
						IL_010A:
						if (true)
						{
						}
						num3++;
						num = 16;
						continue;
						IL_0126:
						flag = false;
						num = 4;
						continue;
						IL_0139:
						num = 18;
					}
				}
				return false;
				IL_0226:
				return true;
			}
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x0003A690 File Offset: 0x00039690
		private new bool ᜅ(int A_0)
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
			return this.ᜀ(A_0, true);
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x0003A6D4 File Offset: 0x000396D4
		private new bool ᜀ(int A_0, bool A_1)
		{
			int num = 9;
			switch (0)
			{
			default:
				for (;;)
				{
					base.ParseData();
					int num2 = 22;
					for (;;)
					{
						spr\u23A5 spr_u23A;
						bool flag;
						int num3;
						long num5;
						switch (num2)
						{
						case 0:
							num2 = 18;
							continue;
						case 1:
							goto IL_0167;
						case 2:
							if (A_0 >= this.m_iFirstColumn)
							{
								num2 = 9;
								continue;
							}
							return true;
						case 3:
							if (spr_u23A.get_TypeCode() == TBIFFRecord.Blank)
							{
								num2 = 12;
								continue;
							}
							goto IL_0206;
						case 4:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0198;
							default:
								if (false)
								{
								}
								if (flag)
								{
									num2 = 16;
									continue;
								}
								goto IL_01F1;
							}
							break;
						case 5:
							goto IL_00B5;
						case 6:
							goto IL_0206;
						case 7:
							num2 = 3;
							continue;
						case 8:
							goto IL_0198;
						case 9:
							num2 = 10;
							continue;
						case 10:
						{
							if (A_0 > this.m_iLastColumn)
							{
								num2 = 11;
								continue;
							}
							int defaultXFIndex = this.m_book.DefaultXFIndex;
							num3 = this.m_iFirstRow;
							num2 = 19;
							continue;
						}
						case 11:
							goto IL_011A;
						case 12:
						{
							int num4 = (int)spr_u23A.ᜆ();
							num2 = 21;
							continue;
						}
						case 13:
							num2 = 24;
							continue;
						case 14:
							goto IL_028F;
						case 15:
							if (num3 > this.m_iLastRow)
							{
								if (true)
								{
								}
								num2 = 20;
								continue;
							}
							num5 = sprṔ.ᜀ(A_0, num3);
							num2 = 17;
							continue;
						case 16:
							return false;
						case 17:
							if (this.ᜏ.Contains(num5))
							{
								num2 = 8;
								continue;
							}
							goto IL_01F1;
						case 18:
						{
							int num4;
							if (num4 == 0)
							{
								num2 = 5;
								continue;
							}
							goto IL_0206;
						}
						case 19:
							goto IL_0167;
						case 20:
							return true;
						case 21:
						{
							int defaultXFIndex;
							int num4;
							if (num4 != defaultXFIndex)
							{
								num2 = 0;
								continue;
							}
							goto IL_00B5;
						}
						case 22:
							if (A_0 >= 1)
							{
								num2 = 13;
								continue;
							}
							goto IL_0121;
						case 23:
							if (A_1)
							{
								num2 = 7;
								continue;
							}
							goto IL_0206;
						case 24:
							if (A_0 > this.m_book.MaxColumnCount)
							{
								num2 = 14;
								continue;
							}
							num2 = 2;
							continue;
						}
						break;
						IL_00B5:
						flag = false;
						num2 = 6;
						continue;
						IL_0167:
						num2 = 15;
						continue;
						IL_0198:
						flag = true;
						spr_u23A = this.ᜏ.ᜄ(num5);
						num2 = 23;
						continue;
						IL_01F1:
						num3++;
						num2 = 1;
						continue;
						IL_0206:
						num2 = 4;
					}
				}
				IL_011A:
				return true;
				IL_0121:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("簾⹀⽂い⩆❈Ɋ⍌⭎㑐⭒", num), RecordTableEnumerator.b("椾\u2040⽂い≆楈⡊ⱌⅎ㽐㱒⅔睖㭘㹚絜㍞Ѡ\u1062ᙤ䝦塨䭪౬Ůᕰ卲ቴնᱸ\u1a7aॼ\u1a7e\uf380ꎂ\uf184\uef86\ue888\ue58a권\ue28e\uf090\ueb92떔\uf496\uf698\uf79a\ue89c\uf29e쾠莢첤즦춨캪햬膮", num));
				IL_028F:
				goto IL_0121;
			}
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x0003A9DC File Offset: 0x000399DC
		private new int ᜀ(IXLSRange A_0, string A_1, string A_2, int A_3)
		{
			int num = 6;
			switch (0)
			{
			default:
			{
				int num2 = 16;
				int length;
				int length2;
				int num3;
				string text;
				for (;;)
				{
					int num5;
					switch (num2)
					{
					case 0:
						goto IL_02AE;
					case 1:
						goto IL_0158;
					case 2:
						goto IL_0244;
					case 3:
					{
						if (A_2 == null)
						{
							num2 = 0;
							continue;
						}
						length = A_1.Length;
						length2 = A_2.Length;
						bool flag = true;
						num3 = A_3;
						num2 = 18;
						continue;
					}
					case 4:
						if (text.IndexOf('\n') >= 0)
						{
							num2 = 10;
							continue;
						}
						goto IL_03FD;
					case 5:
					{
						char c;
						if (c == '"')
						{
							num2 = 12;
							continue;
						}
						goto IL_0399;
					}
					case 6:
						goto IL_017B;
					case 7:
						num2 = 15;
						continue;
					case 8:
						goto IL_0158;
					case 9:
					{
						int num4;
						if (num4 != -1)
						{
							num2 = 28;
							continue;
						}
						num3++;
						num2 = 29;
						continue;
					}
					case 10:
						A_0.IsWrapText = true;
						num2 = 2;
						continue;
					case 11:
						if (A_1 == null)
						{
							num2 = 19;
							continue;
						}
						num2 = 3;
						continue;
					case 12:
						num2 = 26;
						continue;
					case 13:
						if (num5 > 1)
						{
							num2 = 7;
							continue;
						}
						goto IL_017B;
					case 14:
					{
						if (num3 >= length)
						{
							num2 = 30;
							continue;
						}
						char c = A_1[num3];
						num2 = 5;
						continue;
					}
					case 15:
						if (text[0] == '"')
						{
							num2 = 25;
							continue;
						}
						goto IL_017B;
					case 17:
					{
						bool flag;
						if (flag)
						{
							num2 = 32;
							continue;
						}
						goto IL_034F;
					}
					case 18:
						goto IL_0158;
					case 19:
						goto IL_03F8;
					case 20:
					{
						bool flag = false;
						num2 = 27;
						continue;
					}
					case 21:
					{
						int num4 = A_1.IndexOf('"', num3 + 1);
						num2 = 9;
						continue;
					}
					case 22:
						if (string.CompareOrdinal(A_1, num3, A_2, 0, length2) == 0)
						{
							num2 = 20;
							continue;
						}
						num3++;
						num2 = 1;
						continue;
					case 23:
						goto IL_00C2;
					case 24:
						text = text.Substring(1, num5 - 2);
						num2 = 6;
						continue;
					case 25:
						num2 = 31;
						continue;
					case 26:
						if (num3 + 1 >= length)
						{
							goto IL_0399;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00FA;
						default:
							if (false)
							{
							}
							num2 = 21;
							continue;
						}
						break;
					case 27:
						goto IL_00FA;
					case 28:
					{
						int num4;
						num3 = num4 + 1;
						num2 = 8;
						continue;
					}
					case 29:
						goto IL_0158;
					case 30:
						goto IL_034F;
					case 31:
						if (text[num5 - 1] == '"')
						{
							num2 = 24;
							continue;
						}
						goto IL_017B;
					case 32:
						num2 = 14;
						continue;
					}
					if (A_0 == null)
					{
						num2 = 23;
						continue;
					}
					num2 = 11;
					continue;
					IL_0158:
					num2 = 17;
					continue;
					IL_00FA:
					goto IL_0158;
					IL_017B:
					text = text.Replace(RecordTableEnumerator.b("ḻ᰽", num), RecordTableEnumerator.b("ḻ", num));
					num2 = 4;
					continue;
					IL_034F:
					num5 = num3 - A_3;
					text = A_1.Substring(A_3, num5);
					num2 = 13;
					continue;
					IL_0399:
					num2 = 22;
				}
				IL_00C2:
				throw new ArgumentNullException(RecordTableEnumerator.b("主弽⸿╁⅃", num));
				IL_0244:
				goto IL_03FD;
				IL_02AE:
				if (true)
				{
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("伻嬽〿⍁㙃❅㱇╉㹋", num));
				IL_03F8:
				throw new ArgumentNullException(RecordTableEnumerator.b("伻䨽㈿၁⭃ㅅᭇ㹉㹋❍㹏㕑", num));
				IL_03FD:
				A_0.Value = text;
				A_0.Text = text;
				return Math.Min(length, num3 + length2 - 1);
			}
			}
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x0003AE04 File Offset: 0x00039E04
		internal new SizeF ᜀ(IXLSRange A_0, bool A_1, bool A_2)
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
			long num = sprṔ.ᜀ(A_0.Column, A_0.Row);
			return this.ᜀ(num, A_1, A_2);
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x0003AE5C File Offset: 0x00039E5C
		internal new SizeF ᜀ(long A_0, bool A_1, bool A_2)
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
			RichTextString richTextString = new RichTextString(base.AppImplementation, this, false, true);
			bool flag = false;
			return this.ᜀ(A_0, A_1, richTextString, A_2, out flag);
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x0003AEB4 File Offset: 0x00039EB4
		private new SizeF ᜀ(long A_0, bool A_1, RichTextString A_2, bool A_3, out bool A_4)
		{
			int num = 1;
			switch (0)
			{
			default:
			{
				bool flag;
				SizeF sizeF;
				spr\u192F spr_u192F;
				for (;;)
				{
					base.ParseData();
					this.ᜏ.FillRTFString(A_0, A_1, A_2);
					int num2 = sprṔ.ᜁ(A_0);
					int num3 = sprṔ.ᜀ(A_0);
					flag = false;
					string text = A_2.Text;
					int num4 = 31;
					for (;;)
					{
						int num5;
						IXLSRange range;
						switch (num4)
						{
						case 0:
							sizeF.Height = this.ᜀ(sizeF, num5, true);
							num4 = 40;
							continue;
						case 1:
						{
							spr\u25A6.ᜀ ᜀ;
							if (ᜀ.ᜇ() < num2 - 1)
							{
								num4 = 36;
								continue;
							}
							goto IL_02DC;
						}
						case 2:
							goto IL_0256;
						case 3:
							num4 = 14;
							continue;
						case 4:
							if (this.\u1714 != null)
							{
								num4 = 32;
								continue;
							}
							goto IL_03DC;
						case 5:
							goto IL_02DC;
						case 6:
							num4 = 18;
							continue;
						case 7:
							num4 = 19;
							continue;
						case 8:
							if (text.Length == 0)
							{
								num4 = 26;
								continue;
							}
							num4 = 4;
							continue;
						case 9:
							if (range != null)
							{
								num4 = 3;
								continue;
							}
							goto IL_024A;
						case 10:
						{
							spr\u25A6.ᜀ ᜀ;
							if (ᜀ.ᜂ() > num2 - 1)
							{
								num4 = 25;
								continue;
							}
							goto IL_02DC;
						}
						case 11:
							num4 = 33;
							continue;
						case 12:
						{
							spr\u25A6.ᜀ ᜀ;
							if (ᜀ != null)
							{
								num4 = 21;
								continue;
							}
							goto IL_03DC;
						}
						case 13:
							sizeF = this.ᜀ(sizeF, spr_u192F, this.ᜏ, A_0);
							num4 = 17;
							continue;
						case 14:
							if (range.Row == num2)
							{
								num4 = 16;
								continue;
							}
							goto IL_024A;
						case 15:
							num4 = 27;
							continue;
						case 16:
							num4 = 20;
							continue;
						case 17:
							goto IL_024A;
						case 18:
							if (spr_u192F.\u1733())
							{
								num4 = 22;
								continue;
							}
							goto IL_050D;
						case 19:
							if (num3 <= range.LastColumn)
							{
								num4 = 13;
								continue;
							}
							goto IL_024A;
						case 20:
							if (num3 >= range.Column)
							{
								num4 = 7;
								continue;
							}
							goto IL_024A;
						case 21:
							num4 = 35;
							continue;
						case 22:
							sizeF = this.ᜀ(this, A_2);
							num4 = 43;
							continue;
						case 23:
							if (!A_1)
							{
								if (true)
								{
								}
								num4 = 11;
								continue;
							}
							goto IL_03DC;
						case 24:
							if (!A_3)
							{
								num4 = 38;
								continue;
							}
							goto IL_021C;
						case 25:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0326;
							default:
								if (false)
								{
								}
								num4 = 1;
								continue;
							}
							break;
						case 26:
							goto IL_0312;
						case 27:
						{
							spr\u25A6.ᜀ ᜀ;
							if (ᜀ.ᜃ() >= num3 - 1)
							{
								num4 = 5;
								continue;
							}
							goto IL_03DC;
						}
						case 28:
							goto IL_021C;
						case 29:
							num4 = 8;
							continue;
						case 30:
							if (A_1)
							{
								num4 = 34;
								continue;
							}
							sizeF = this.ᜀ(sizeF, spr_u192F);
							num4 = 24;
							continue;
						case 31:
							if (text != null)
							{
								num4 = 29;
								continue;
							}
							goto IL_04F9;
						case 32:
						{
							Rectangle rectangle = Rectangle.FromLTRB(num3 - 1, num2 - 1, num3 - 1, num2 - 1);
							spr\u25A6.ᜀ ᜀ = this.\u1714.ᜂ(rectangle);
							num4 = 12;
							continue;
						}
						case 33:
						{
							spr\u25A6.ᜀ ᜀ;
							if (ᜀ.ᜅ() > num3 - 1)
							{
								num4 = 15;
								continue;
							}
							goto IL_02DC;
						}
						case 34:
							num4 = 39;
							continue;
						case 35:
							if (A_1)
							{
								goto IL_0326;
							}
							goto IL_0337;
						case 36:
							goto IL_0337;
						case 37:
							goto IL_03DC;
						case 38:
							sizeF.Width = this.ᜀ(sizeF, num5, false);
							num4 = 28;
							continue;
						case 39:
							if (!flag)
							{
								num4 = 6;
								continue;
							}
							goto IL_050D;
						case 40:
							goto IL_024A;
						case 41:
							num4 = 10;
							continue;
						case 42:
							if (!A_3)
							{
								num4 = 0;
								continue;
							}
							goto IL_024A;
						case 43:
							goto IL_050D;
						}
						break;
						IL_021C:
						range = this.ᜠ.Range;
						num4 = 9;
						continue;
						IL_024A:
						num4 = 2;
						continue;
						IL_02DC:
						flag = true;
						num4 = 37;
						continue;
						IL_0326:
						num4 = 41;
						continue;
						IL_0337:
						num4 = 23;
						continue;
						IL_03DC:
						(this.m_book.Styles[RecordTableEnumerator.b("礶嘸䤺值帾ⵀ", num)].Font as FontWrapper).Wrapped;
						spr_u192F = this.ᜃ(A_0);
						num5 = spr_u192F.\u171B();
						sizeF = A_2.StringSize;
						spr_u192F.ᜋ();
						num4 = 30;
						continue;
						IL_050D:
						num4 = 42;
					}
				}
				IL_0256:
				A_4 = flag && spr_u192F.\u1733();
				return sizeF;
				IL_0312:
				IL_04F9:
				A_4 = false;
				return new SizeF(0f, 0f);
			}
			}
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x0003B428 File Offset: 0x0003A428
		private new Size ᜀ(IWorksheet A_0, IRichTextString A_1)
		{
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
						goto IL_0024;
					}
					break;
				}
			}
			IL_0024:
			if (false)
			{
			}
			Size empty;
			for (;;)
			{
				if (true)
				{
				}
				RichTextString richTextString = A_1 as RichTextString;
				string[] array = richTextString.Text.Split(new char[] { '\n' });
				int num = 0;
				empty = Size.Empty;
				int columnWidthPixels = A_0.GetColumnWidthPixels(1);
				string[] array2 = array;
				int num2 = 0;
				int num3 = 2;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_009D;
					case 1:
					{
						if (num2 >= array2.Length)
						{
							num3 = 3;
							continue;
						}
						string text = array2[num2];
						RichTextString richTextString2 = richTextString.Clone(richTextString.Parent) as RichTextString;
						string text2 = text.TrimEnd(new char[] { '\r' });
						richTextString2.ᜁ(num, text2.Length);
						Size size = this.ᜀ(text, columnWidthPixels, richTextString2);
						empty.Height += size.Height;
						empty.Width = Math.Max(size.Width, empty.Width);
						num += text.Length + 1;
						num2++;
						num3 = 0;
						continue;
					}
					case 2:
						goto IL_009D;
					case 3:
						return empty;
					}
					break;
					IL_009D:
					num3 = 1;
				}
			}
			return empty;
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x0003B59C File Offset: 0x0003A59C
		private new Size ᜀ(string A_0, int A_1, RichTextString A_2)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_007C:
				num = 0;
				break;
			default:
				if (false)
				{
				}
				goto IL_0030;
			}
			int num2;
			for (;;)
			{
				IL_001E:
				switch (num)
				{
				case 0:
					goto IL_0084;
				case 1:
					goto IL_0062;
				case 2:
					if (num2 > A_1)
					{
						if (true)
						{
						}
						num = 1;
						continue;
					}
					goto IL_0086;
				}
				goto IL_0030;
			}
			IL_0062:
			SizeF sizeF = this.ᜀ(A_2, A_1);
			goto IL_007C;
			IL_0084:
			IL_0086:
			Size empty;
			empty.Height += (int)sizeF.Height;
			empty.Width = Math.Max((int)sizeF.Width, empty.Width);
			return empty;
			IL_0030:
			empty = Size.Empty;
			sizeF = A_2.StringSize;
			num2 = (int)sizeF.Width;
			num = 2;
			goto IL_001E;
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x0003B664 File Offset: 0x0003A664
		private new Size ᜀ(RichTextString A_0, int A_1)
		{
			switch (0)
			{
			default:
			{
				Size empty;
				for (;;)
				{
					RichTextString richTextString = (RichTextString)A_0.Clone(A_0.Parent);
					int num = 0;
					int num2 = 0;
					int length = A_0.Text.Length;
					empty = Size.Empty;
					int num3 = 14;
					for (;;)
					{
						SizeF sizeF2;
						switch (num3)
						{
						case 0:
						{
							RichTextString richTextString2;
							A_0 = richTextString2;
							int num4;
							num = num4;
							num3 = 5;
							continue;
						}
						case 1:
							goto IL_019A;
						case 2:
							goto IL_0111;
						case 3:
						{
							SizeF sizeF;
							if (sizeF.Width < (float)A_1)
							{
								num3 = 7;
								continue;
							}
							goto IL_01BE;
						}
						case 4:
							goto IL_0111;
						case 5:
							goto IL_020B;
						case 6:
						{
							SizeF sizeF;
							if (sizeF.Width > (float)A_1)
							{
								num3 = 0;
								continue;
							}
							goto IL_020B;
						}
						case 7:
							num3 = 15;
							continue;
						case 8:
							goto IL_01E6;
						case 9:
							goto IL_01BE;
						case 10:
						{
							if (num2 >= length)
							{
								num3 = 16;
								continue;
							}
							A_0 = this.ᜀ(richTextString, num, ref num);
							RichTextString richTextString2 = null;
							int num4 = -1;
							SizeF sizeF = A_0.StringSize;
							num3 = 12;
							continue;
						}
						case 11:
							if (A_0 != null)
							{
								num3 = 13;
								continue;
							}
							num = num2;
							sizeF2 = this.ᜀ(richTextString, num2, ref num, A_1);
							num3 = 4;
							continue;
						case 12:
							goto IL_01E6;
						case 13:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								return empty;
							default:
								if (false)
								{
								}
								sizeF2 = A_0.StringSize;
								num3 = 2;
								continue;
							}
							break;
						case 14:
							goto IL_019A;
						case 15:
						{
							if (true)
							{
							}
							if (num >= richTextString.Text.Length)
							{
								num3 = 9;
								continue;
							}
							RichTextString richTextString2 = A_0;
							int num4 = num;
							A_0 = this.ᜀ(richTextString, num2, ref num);
							SizeF sizeF = A_0.StringSize;
							num3 = 8;
							continue;
						}
						case 16:
							return empty;
						}
						break;
						IL_0111:
						empty.Width = Math.Max((int)sizeF2.Width, empty.Width);
						empty.Height += (int)sizeF2.Height;
						num2 = num;
						num3 = 1;
						continue;
						IL_019A:
						num3 = 10;
						continue;
						IL_01BE:
						num3 = 6;
						continue;
						IL_01E6:
						num3 = 3;
						continue;
						IL_020B:
						num3 = 11;
					}
				}
				return empty;
			}
			}
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x0003B8D8 File Offset: 0x0003A8D8
		private new SizeF ᜀ(RichTextString A_0, int A_1, ref int A_2, int A_3)
		{
			switch (0)
			{
			default:
			{
				Size size;
				for (;;)
				{
					int length = A_0.Text.Length;
					size = Size.Empty;
					Size size2 = Size.Empty;
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_013D;
						case 1:
							goto IL_012D;
						case 2:
							goto IL_0068;
						case 3:
						{
							if (size.Width >= A_3)
							{
								num = 1;
								continue;
							}
							RichTextString richTextString = (RichTextString)A_0.Clone(A_0.Parent);
							richTextString.ᜁ(A_1, A_2 - A_1 + 1);
							size2 = size;
							size = richTextString.StringSize.ToSize();
							num = 6;
							continue;
						}
						case 4:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_013D;
							default:
								if (false)
								{
								}
								goto IL_0068;
							}
							break;
						case 5:
							if (A_2 < length)
							{
								num = 7;
								continue;
							}
							goto IL_0147;
						case 6:
							if (size.Width > A_3)
							{
								num = 8;
								continue;
							}
							A_2++;
							num = 4;
							continue;
						case 7:
							num = 3;
							continue;
						case 8:
							size = size2;
							num = 0;
							continue;
						}
						break;
						IL_0068:
						num = 5;
					}
				}
				IL_012D:
				goto IL_0147;
				IL_013D:
				if (true)
				{
				}
				IL_0147:
				return size;
			}
			}
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x0003BA34 File Offset: 0x0003AA34
		private new RichTextString ᜀ(RichTextString A_0, int A_1, ref int A_2)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0098:
				num = 0;
				break;
			default:
				if (false)
				{
				}
				goto IL_0038;
			}
			int num2;
			for (;;)
			{
				IL_001E:
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					goto IL_00A3;
				case 1:
					if (num2 < 0)
					{
						num = 2;
						continue;
					}
					goto IL_00A5;
				case 2:
					goto IL_007E;
				}
				goto IL_0038;
			}
			IL_007E:
			RichTextString richTextString;
			num2 = richTextString.Text.Length - 1;
			goto IL_0098;
			IL_00A3:
			IL_00A5:
			richTextString.ᜁ(A_1, num2 - A_1 + 1);
			A_2 = num2 + 1;
			return richTextString;
			IL_0038:
			richTextString = (RichTextString)A_0.Clone(A_0.Parent);
			num2 = richTextString.Text.IndexOfAny(new char[] { '-', ' ' }, A_2);
			num = 1;
			goto IL_001E;
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x0003BAF8 File Offset: 0x0003AAF8
		private new SizeF ᜀ(SizeF A_0, spr\u192F A_1)
		{
			int num = 11;
			int num2 = 9;
			for (;;)
			{
				bool flag;
				bool flag2;
				switch (num2)
				{
				case 0:
					if (A_1.\u171B() != 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_013B;
				case 1:
					num2 = 8;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num2 = 5;
						continue;
					}
					break;
				case 3:
					if (flag)
					{
						num2 = 6;
						continue;
					}
					goto IL_013B;
				case 4:
					goto IL_00A3;
				case 5:
					if (A_1.\u171A() == 0)
					{
						num2 = 4;
						continue;
					}
					goto IL_013B;
				case 6:
					num2 = 0;
					continue;
				case 7:
					goto IL_005E;
				case 8:
					flag2 = A_1.ᜋ() != HorizontalAlignType.Right;
					goto IL_00E0;
				case 10:
					flag2 = false;
					goto IL_00E0;
				case 11:
					if (A_1.ᜋ() != HorizontalAlignType.Left)
					{
						num2 = 1;
						continue;
					}
					num2 = 10;
					continue;
				}
				IL_0053:
				if (A_1 == null)
				{
					num2 = 7;
					continue;
				}
				num2 = 11;
				continue;
				goto IL_0053;
				IL_00E0:
				flag = flag2;
				num2 = 3;
			}
			IL_005E:
			throw new ArgumentNullException(RecordTableEnumerator.b("❀ⱂ㝄⩆⡈㽊", num));
			IL_00A3:
			if (true)
			{
			}
			return A_0;
			IL_013B:
			A_0.Width += (float)(A_1.\u171A() * 12);
			return A_0;
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x0003BC5C File Offset: 0x0003AC5C
		private new float ᜀ(SizeF A_0, int A_1, bool A_2)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 3;
					continue;
				case 2:
					goto IL_0156;
				case 3:
					if (A_1 == 180)
					{
						num = 2;
						continue;
					}
					num = 15;
					continue;
				case 4:
					goto IL_00B3;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A3;
					default:
						if (false)
						{
						}
						A_1 -= 90;
						num = 4;
						continue;
					}
					break;
				case 6:
					goto IL_013E;
				case 7:
					A_1 = 90 - A_1;
					num = 8;
					continue;
				case 8:
					goto IL_00F2;
				case 9:
					if (A_1 != 90)
					{
						num = 0;
						continue;
					}
					goto IL_0156;
				case 10:
					if (true)
					{
					}
					num = 13;
					continue;
				case 11:
					if (!A_2)
					{
						num = 12;
						continue;
					}
					goto IL_00D9;
				case 12:
					goto IL_0172;
				case 13:
					if (!A_2)
					{
						num = 6;
						continue;
					}
					goto IL_00AB;
				case 14:
					if (A_2)
					{
						num = 7;
						continue;
					}
					goto IL_0197;
				case 15:
					if (A_1 > 90)
					{
						num = 5;
						continue;
					}
					goto IL_00B3;
				}
				if (A_1 == 0)
				{
					num = 10;
					continue;
				}
				num = 9;
				continue;
				IL_00B3:
				num = 14;
				continue;
				IL_0156:
				num = 11;
			}
			IL_00A3:
			return A_0.Height;
			IL_00AB:
			return A_0.Height;
			IL_00D9:
			return A_0.Width;
			IL_00F2:
			goto IL_0197;
			IL_013E:
			return A_0.Width;
			IL_0172:
			goto IL_00A3;
			IL_0197:
			float num2 = (float)Math.Sin((double)(0.017453292f * (float)A_1)) * A_0.Height;
			float num3 = (float)Math.Cos((double)(0.017453292f * (float)A_1)) * A_0.Width;
			return num3 + num2;
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x0003BE34 File Offset: 0x0003AE34
		private new XlsFont ᜀ(spr\u23A5 A_0, out int A_1)
		{
			int num = 5;
			sprᢖ sprᢖ;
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
				sprᢖ = this.m_book.InnerExtFormats;
				if (sprᢖ.Count <= (int)A_0.ᜆ())
				{
					throw new ArgumentException(RecordTableEnumerator.b("堺堼匾ⵀՂ⩄㕆⑈⩊㥌", num));
				}
				break;
			}
			spr\u192F spr_u192F = sprᢖ.ᜁ((int)A_0.ᜆ());
			A_1 = spr_u192F.\u171B();
			return (XlsFont)this.m_book.InnerFonts[spr_u192F.\u173B()];
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x0003BED8 File Offset: 0x0003AED8
		protected override void CopyOptions(XlsWorksheetBase sourceSheet)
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
			base.CopyOptions(sourceSheet);
			XlsWorksheet xlsWorksheet = (XlsWorksheet)sourceSheet;
			this.RowColumnHeadersVisible = xlsWorksheet.RowColumnHeadersVisible;
			this.IsStringsPreserved = xlsWorksheet.IsStringsPreserved;
			this.GridLinesVisible = xlsWorksheet.GridLinesVisible;
			this.\u1717 = (spr\u2408)spr\u1CD3.ᜀ(xlsWorksheet.\u1717);
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x0003BF5C File Offset: 0x0003AF5C
		protected override void OnRealIndexChanged(int iOldIndex)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0065:
				num = 1;
				break;
			case 1:
				goto IL_0020;
			default:
				goto IL_0020;
			}
			for (;;)
			{
				IL_0030:
				switch (num)
				{
				case 0:
					goto IL_0052;
				case 1:
					goto IL_006D;
				}
				if (this.\u1718 == null)
				{
					return;
				}
				num = 0;
			}
			IL_0052:
			this.\u1718.ᜀ(base.RealIndex);
			goto IL_0065;
			IL_006D:
			if (true)
			{
			}
			return;
			IL_0020:
			if (false)
			{
			}
			num = 2;
			goto IL_0030;
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x0003BFE0 File Offset: 0x0003AFE0
		private void ᜁ(int A_0, int A_1, bool A_2)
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

		// Token: 0x06000667 RID: 1639 RVA: 0x0003C01C File Offset: 0x0003B01C
		private new SizeF ᜀ(SizeF A_0, spr\u192F A_1, XlsCellRecordCollection A_2, long A_3)
		{
			int num = 5;
			int num2 = 22;
			HorizontalAlignType horizontalAlignType;
			int num3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0201;
				case 1:
					if (horizontalAlignType == HorizontalAlignType.Center)
					{
						num2 = 8;
						continue;
					}
					goto IL_0289;
				case 2:
					num2 = 9;
					continue;
				case 3:
					goto IL_0163;
				case 4:
					if (horizontalAlignType != HorizontalAlignType.Left)
					{
						num2 = 6;
						continue;
					}
					goto IL_0125;
				case 5:
					if (horizontalAlignType != HorizontalAlignType.Fill)
					{
						num2 = 2;
						continue;
					}
					return A_0;
				case 6:
					num2 = 1;
					continue;
				case 7:
					num2 = 5;
					continue;
				case 8:
					goto IL_0125;
				case 9:
					if (horizontalAlignType == HorizontalAlignType.Right)
					{
						num2 = 24;
						continue;
					}
					num2 = 21;
					continue;
				case 10:
					A_0.Width += 16f;
					num2 = 13;
					continue;
				case 11:
					num2 = 17;
					continue;
				case 12:
					goto IL_00B4;
				case 13:
					goto IL_0152;
				case 14:
					if (num3 < 90)
					{
						num2 = 10;
						continue;
					}
					goto IL_0152;
				case 15:
					if (A_2 == null)
					{
						num2 = 0;
						continue;
					}
					horizontalAlignType = A_1.ᜋ();
					num3 = A_1.\u171B();
					goto IL_0106;
				case 16:
					if (horizontalAlignType != HorizontalAlignType.CenterAcrossSelection)
					{
						num2 = 7;
						continue;
					}
					return A_0;
				case 17:
					if (horizontalAlignType == HorizontalAlignType.Distributed)
					{
						num2 = 3;
						continue;
					}
					num2 = 4;
					continue;
				case 18:
					return A_0;
				case 19:
					num2 = 14;
					continue;
				case 20:
					if (num3 > 0)
					{
						num2 = 19;
						continue;
					}
					goto IL_0152;
				case 21:
					if (horizontalAlignType != HorizontalAlignType.Justify)
					{
						num2 = 11;
						continue;
					}
					goto IL_0163;
				case 23:
					goto IL_0130;
				case 24:
					goto IL_01E3;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0106:
					num2 = 16;
					continue;
				default:
					if (false)
					{
					}
					if (A_1 == null)
					{
						num2 = 12;
						continue;
					}
					num2 = 15;
					continue;
				}
				IL_0125:
				num2 = 23;
				continue;
				IL_0152:
				num2 = 18;
				continue;
				IL_0163:
				num2 = 20;
			}
			IL_00B4:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("崺刼䴾ⱀ≂ㅄ", num));
			IL_0130:
			A_0.Width += (float)((horizontalAlignType == HorizontalAlignType.Left) ? 16 : 32);
			return A_0;
			IL_01E3:
			return A_0;
			IL_0201:
			throw new ArgumentNullException(RecordTableEnumerator.b("堺刼匾", num));
			IL_0289:
			return this.ᜀ(A_0, num3, A_2, A_3);
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x0003C2C0 File Offset: 0x0003B2C0
		private new SizeF ᜀ(SizeF A_0, int A_1, XlsCellRecordCollection A_2, long A_3)
		{
			int num = 16;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0073;
				case 1:
					goto IL_00F1;
				case 3:
					num2 = 17;
					continue;
				case 4:
					num2 = 8;
					continue;
				case 5:
					if (!this.ᜏ.ContainFormulaBoolOrError(A_3))
					{
						num2 = 10;
						continue;
					}
					goto IL_0220;
				case 6:
					if (A_1 >= 180)
					{
						num2 = 1;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return A_0;
					default:
						if (false)
						{
						}
						num2 = 16;
						continue;
					}
					break;
				case 7:
					if (this.ᜏ.ContainBoolOrError(A_3))
					{
						num2 = 12;
						continue;
					}
					num2 = 11;
					continue;
				case 8:
					if (A_1 == 0)
					{
						num2 = 18;
						continue;
					}
					return A_0;
				case 9:
					goto IL_00D3;
				case 10:
					num2 = 7;
					continue;
				case 11:
					if (A_1 > 0)
					{
						num2 = 3;
						continue;
					}
					goto IL_00D3;
				case 12:
					goto IL_011B;
				case 13:
					if (!this.ᜏ.ContainNumber(A_3))
					{
						num2 = 4;
						continue;
					}
					return A_0;
				case 14:
					num2 = 13;
					continue;
				case 15:
					goto IL_019B;
				case 16:
					if (!this.ᜏ.ContainFormulaNumber(A_3))
					{
						num2 = 14;
						continue;
					}
					return A_0;
				case 17:
					if (A_1 >= 90)
					{
						num2 = 9;
						continue;
					}
					goto IL_0168;
				case 18:
					A_0.Width += 16f;
					num2 = 15;
					continue;
				}
				if (A_2 == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 5;
				continue;
				IL_00D3:
				num2 = 6;
			}
			IL_0073:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("╅❇♉", num));
			IL_00F1:
			goto IL_0168;
			IL_011B:
			goto IL_0220;
			IL_0168:
			A_0.Width += 16f;
			return A_0;
			IL_019B:
			return A_0;
			IL_0220:
			A_0.Width += 32f;
			return A_0;
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x0003C504 File Offset: 0x0003B504
		private new void ᜃ()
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
			this.ᜬ = new spr\u24F1((spr\u2158)base.ReservedHandle, this);
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x0003C558 File Offset: 0x0003B558
		private new IStyle ᜀ(IDictionary A_0, int A_1)
		{
			int num = 8;
			int num2 = 5;
			spr\u2502 spr_u;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00CA;
				case 1:
					goto IL_003C;
				case 2:
					goto IL_0046;
				case 3:
					if (spr_u != null)
					{
						num2 = 0;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_003C;
					default:
						if (false)
						{
						}
						num2 = 4;
						continue;
					}
					break;
				case 4:
					num2 = 2;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 1;
				}
				else
				{
					spr_u = (spr\u2502)A_0[A_1];
					num2 = 3;
				}
			}
			IL_003C:
			throw new ArgumentNullException(RecordTableEnumerator.b("娽⤿⅁\u0b43㍅㱇♉╋⁍㕏⅑", num));
			IL_0046:
			if (true)
			{
			}
			int num3 = this.m_book.DefaultXFIndex;
			goto IL_00D2;
			IL_00CA:
			num3 = (int)spr_u.ᜃ();
			IL_00D2:
			int num4 = num3;
			return new AddtionalFormatWrapper(this.m_book, num4);
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x0003C644 File Offset: 0x0003B644
		private new int ᜀ(int A_0, int A_1, IStyle A_2, IDictionary A_3, XlsWorksheet.ᜀ A_4, bool A_5)
		{
			int num;
			for (;;)
			{
				IL_0028:
				base.ParseData();
				num = this.ᜀ(A_2);
				int num2 = A_0;
				for (;;)
				{
					IL_0038:
					int num3 = 1;
					for (;;)
					{
						spr\u2502 spr_u;
						switch (num3)
						{
						case 0:
							if (true)
							{
							}
							if (!A_3.Contains(num2))
							{
								num3 = 2;
								continue;
							}
							num3 = 3;
							continue;
						case 1:
							goto IL_0042;
						case 2:
							num3 = 5;
							continue;
						case 3:
							spr_u = (spr\u2502)A_3[num2];
							goto IL_00E4;
						case 4:
							return num;
						case 5:
							spr_u = A_4(num2);
							goto IL_00E4;
						case 6:
							goto IL_0042;
						case 7:
							if (num2 <= A_1)
							{
								num3 = 0;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0038;
							default:
								if (false)
								{
								}
								num3 = 4;
								continue;
							}
							break;
						}
						goto IL_0028;
						IL_0042:
						num3 = 7;
						continue;
						IL_00E4:
						spr\u2502 spr_u2 = spr_u;
						spr_u2.ᜁ((ushort)num);
						this.ᜀ(num2, (ushort)num);
						num2++;
						num3 = 6;
					}
				}
			}
			return num;
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x0003C75C File Offset: 0x0003B75C
		private new int ᜀ(int A_0, int A_1, IStyle A_2, IList A_3, XlsWorksheet.ᜀ A_4, bool A_5)
		{
			int num;
			for (;;)
			{
				IL_0028:
				base.ParseData();
				num = this.ᜀ(A_2);
				int num2 = A_0;
				for (;;)
				{
					IL_0038:
					int num3 = 7;
					for (;;)
					{
						spr\u2502 spr_u;
						switch (num3)
						{
						case 0:
							if (A_3[num2] == null)
							{
								num3 = 1;
								continue;
							}
							num3 = 2;
							continue;
						case 1:
							num3 = 3;
							continue;
						case 2:
							spr_u = (spr\u2502)A_3[num2];
							goto IL_00CF;
						case 3:
							spr_u = A_4(num2);
							goto IL_00CF;
						case 4:
							if (num2 <= A_1)
							{
								num3 = 0;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0038;
							default:
								if (false)
								{
								}
								num3 = 6;
								continue;
							}
							break;
						case 5:
							if (true)
							{
							}
							goto IL_0042;
						case 6:
							return num;
						case 7:
							goto IL_0042;
						}
						goto IL_0028;
						IL_0042:
						num3 = 4;
						continue;
						IL_00CF:
						spr\u2502 spr_u2 = spr_u;
						spr_u2.ᜁ((ushort)num);
						num2++;
						num3 = 5;
					}
				}
			}
			return num;
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x0003C860 File Offset: 0x0003B860
		private new int ᜀ(IStyle A_0)
		{
			int num = 4;
			int num2 = 2;
			int extendedFormatIndex;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_009F;
				case 1:
					if (extendedFormatIndex == -2147483648)
					{
						num2 = 0;
						continue;
					}
					goto IL_00B5;
				case 3:
					goto IL_0046;
				}
				if (true)
				{
				}
				if (A_0 == null)
				{
					num2 = 3;
				}
				else
				{
					extendedFormatIndex = ((IExtendIndex)A_0).ExtendedFormatIndex;
					num2 = 1;
				}
			}
			for (;;)
			{
				IL_009F:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_005E;
				}
			}
			IL_005E:
			if (false)
			{
			}
			throw new ArgumentException(RecordTableEnumerator.b("帹夻堽ℿ㝁⡃㉅ᭇ㹉㕋≍㕏", num));
			IL_0046:
			throw new ArgumentNullException(RecordTableEnumerator.b("帹夻堽ℿ㝁⡃㉅ᭇ㹉㕋≍㕏", num));
			IL_00B5:
			spr\u192F spr_u192F = this.m_book.InnerExtFormats.ᜁ(extendedFormatIndex);
			spr_u192F = spr_u192F.ᜭ();
			return spr_u192F.ᜠ();
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x0003C944 File Offset: 0x0003B944
		private new spr\u2502 ᜄ(int A_0)
		{
			int num = 9;
			for (;;)
			{
				IL_0021:
				base.ParseData();
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0057:
					num2 = 3;
					break;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					num2 = 1;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00B1;
					case 1:
						goto IL_0053;
					case 2:
						if (A_0 > this.m_book.MaxColumnCount)
						{
							num2 = 0;
							continue;
						}
						goto IL_00B3;
					case 3:
						num2 = 2;
						continue;
					}
					goto IL_0021;
				}
				IL_0053:
				if (A_0 >= 1)
				{
					goto IL_0057;
				}
				break;
			}
			IL_0061:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("嘾ɀⱂ⥄㉆⑈╊ьⅎ㕐㙒ⵔ", num), RecordTableEnumerator.b("簾⹀⽂い⩆❈歊\u244cⅎ㕐㙒ⵔ睖じ⡚絜ぞᑠᝢ䕤ࡦཨ䭪Ὤ\u0e6eὰᑲ\u1074奶", num));
			IL_00B1:
			goto IL_0061;
			IL_00B3:
			spr\u216E spr_u216E = spr\u175E.ᜀ(TBIFFRecord.ColumnInfo) as spr\u216E;
			spr_u216E.ᜄ((ushort)(A_0 - 1));
			spr_u216E.ᜀ((ushort)(A_0 - 1));
			spr_u216E.ᜃ((ushort)this.m_book.DefaultXFIndex);
			sprᜑ.ᜁ(this, A_0);
			this.ᜐ[A_0] = spr_u216E;
			return spr_u216E;
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x0003CA48 File Offset: 0x0003BA48
		private new void ᜃ(int A_0, int A_1, InsertOptionsType A_2, bool A_3)
		{
			switch (0)
			{
			default:
			{
				int num = 5;
				for (;;)
				{
					int num2;
					int num3;
					int num4;
					int num5;
					int num6;
					int num7;
					int num8;
					int num9;
					switch (num)
					{
					case 0:
						num2 = A_0 + A_1;
						goto IL_00B4;
					case 1:
						num = 18;
						continue;
					case 2:
						if (A_3)
						{
							num = 4;
							continue;
						}
						num = 12;
						continue;
					case 3:
						goto IL_0221;
					case 4:
						num = 6;
						continue;
					case 6:
						if (A_2 != InsertOptionsType.FormatAsBefore)
						{
							num = 1;
							continue;
						}
						num = 10;
						continue;
					case 7:
						goto IL_010C;
					case 8:
						if (num3 >= num4)
						{
							num = 14;
							continue;
						}
						this.ᜁ(this.m_iFirstRow, num5, this.m_iLastRow, 1, this.m_iFirstRow, num3, this, false);
						num3++;
						num = 7;
						continue;
					case 9:
						goto IL_010C;
					case 10:
						num6 = A_0 - 1;
						goto IL_01FE;
					case 11:
						goto IL_0221;
					case 12:
						if (A_2 != InsertOptionsType.FormatAsBefore)
						{
							num = 19;
							continue;
						}
						num = 15;
						continue;
					case 13:
						return;
					case 14:
						return;
					case 15:
						num2 = A_0 - 1;
						goto IL_00B4;
					case 16:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00BD;
						default:
							goto IL_01EF;
						}
						break;
					case 17:
						if (num7 >= num8)
						{
							num = 13;
							continue;
						}
						this.ᜁ(num9, this.m_iFirstColumn, 1, this.m_iLastColumn, num7, this.m_iFirstColumn, this, false);
						num7++;
						num = 3;
						continue;
					case 18:
						num6 = A_0 + A_1;
						goto IL_01FE;
					case 19:
						num = 0;
						continue;
					}
					if (A_2 == InsertOptionsType.FormatDefault)
					{
						num = 16;
						continue;
					}
					num = 2;
					continue;
					IL_00BD:
					num = 9;
					continue;
					IL_00B4:
					num5 = num2;
					num3 = A_0;
					num4 = A_0 + A_1;
					goto IL_00BD;
					IL_010C:
					num = 8;
					continue;
					IL_01FE:
					num9 = num6;
					int iLastColumn = this.m_iLastColumn;
					int iFirstColumn = this.m_iFirstColumn;
					num7 = A_0;
					num8 = A_0 + A_1;
					num = 11;
					continue;
					IL_0221:
					num = 17;
				}
				return;
				IL_01EF:
				if (true)
				{
				}
				if (false)
				{
				}
				return;
			}
			}
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x0003CC9C File Offset: 0x0003BC9C
		private new void ᜂ(int A_0, int A_1, InsertOptionsType A_2, bool A_3)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int num = this.ᜂ(A_0, A_1, A_2);
					int num2 = 10;
					for (;;)
					{
						sprᱧ sprᱧ;
						int num6;
						long num5;
						spr\u216E spr_u216E;
						long num7;
						spr\u171D spr_u171D;
						spr\u23A5 spr_u23A;
						long num10;
						switch (num2)
						{
						case 0:
							goto IL_040A;
						case 1:
							goto IL_040A;
						case 2:
						{
							int num3;
							int num4;
							if (num3 >= num4)
							{
								num2 = 38;
								continue;
							}
							num2 = 4;
							continue;
						}
						case 3:
							goto IL_0483;
						case 4:
							if (!A_3)
							{
								num2 = 9;
								continue;
							}
							num2 = 31;
							continue;
						case 5:
							sprᱧ = sprᜑ.ᜀ(this, num - 1, false);
							num2 = 20;
							continue;
						case 6:
							num5 = sprṔ.ᜀ(num, num6);
							goto IL_0281;
						case 7:
							goto IL_03D3;
						case 8:
							num2 = 11;
							continue;
						case 9:
							num2 = 12;
							continue;
						case 10:
							if (!A_3)
							{
								num2 = 22;
								continue;
							}
							num2 = 26;
							continue;
						case 11:
							if (A_3)
							{
								num2 = 5;
								continue;
							}
							spr_u216E = this.ᜐ[num];
							num2 = 28;
							continue;
						case 12:
						{
							int num3;
							num7 = sprṔ.ᜀ(num3, num6);
							goto IL_0349;
						}
						case 13:
							return;
						case 14:
						{
							int num8;
							if (num8 > 0)
							{
								num2 = 35;
								continue;
							}
							goto IL_042C;
						}
						case 15:
						{
							int num8 = -1;
							int num9 = -1;
							num2 = 41;
							continue;
						}
						case 16:
						{
							int num3;
							spr_u171D.ᜆ((A_3 ? num6 : num3) - 1);
							spr_u171D.ᜁ(spr_u23A.ᜆ());
							this.ᜏ.ᜁ(num10, spr_u171D);
							num3++;
							num2 = 7;
							continue;
						}
						case 17:
							goto IL_0483;
						case 18:
						{
							int num3;
							spr_u171D.ᜇ((A_3 ? num3 : num6) - 1);
							num2 = 16;
							continue;
						}
						case 19:
							if (spr_u23A != null)
							{
								num2 = 34;
								continue;
							}
							goto IL_03F6;
						case 20:
							goto IL_01FA;
						case 21:
							num5 = sprṔ.ᜀ(num6, num);
							goto IL_0281;
						case 22:
						{
							int num8 = this.m_iFirstRow;
							int num9 = this.m_iLastRow;
							num2 = 25;
							continue;
						}
						case 23:
							goto IL_0185;
						case 24:
							if ((int)spr_u23A.ᜆ() != this.m_book.DefaultXFIndex)
							{
								num2 = 27;
								continue;
							}
							goto IL_03F6;
						case 25:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_02B1;
							default:
								if (false)
								{
								}
								goto IL_0185;
							}
							break;
						case 26:
						{
							if (this.m_iFirstColumn == 2147483647)
							{
								num2 = 15;
								continue;
							}
							int num8 = this.m_iFirstColumn;
							int num9 = this.m_iLastColumn;
							num2 = 23;
							continue;
						}
						case 27:
						{
							int num3 = A_0;
							int num4 = A_0 + A_1;
							num2 = 39;
							continue;
						}
						case 28:
							goto IL_01FA;
						case 29:
							goto IL_042C;
						case 30:
							num2 = 6;
							continue;
						case 31:
						{
							int num3;
							num7 = sprṔ.ᜀ(num6, num3);
							goto IL_0349;
						}
						case 32:
							if (true)
							{
							}
							if (!A_3)
							{
								num2 = 30;
								continue;
							}
							num2 = 21;
							continue;
						case 33:
							if (A_3)
							{
								num2 = 40;
								continue;
							}
							return;
						case 34:
							goto IL_02B1;
						case 35:
						{
							int num8;
							num6 = num8;
							num2 = 1;
							continue;
						}
						case 36:
						{
							int num9;
							if (num6 > num9)
							{
								num2 = 29;
								continue;
							}
							num2 = 32;
							continue;
						}
						case 37:
						{
							int num11;
							int num12;
							if (num11 >= num12)
							{
								num2 = 13;
								continue;
							}
							this.ᜀ(sprᱧ, spr_u216E, A_3, num, num11, A_2);
							num11++;
							num2 = 17;
							continue;
						}
						case 38:
							goto IL_03F6;
						case 39:
							goto IL_03D3;
						case 40:
						{
							int num11 = A_0;
							int num12 = A_0 + A_1;
							num2 = 3;
							continue;
						}
						case 41:
							goto IL_0185;
						case 42:
							if (num != -1)
							{
								num2 = 8;
								continue;
							}
							goto IL_042C;
						}
						break;
						IL_0185:
						sprᱧ = null;
						spr_u216E = null;
						num2 = 42;
						continue;
						IL_01FA:
						num2 = 14;
						continue;
						IL_0281:
						num10 = num5;
						spr_u23A = this.ᜏ.ᜄ(num10);
						num2 = 19;
						continue;
						IL_02B1:
						num2 = 24;
						continue;
						IL_0349:
						num10 = num7;
						spr_u171D = (spr\u171D)spr\u175E.ᜀ(TBIFFRecord.Blank);
						num2 = 18;
						continue;
						IL_03D3:
						num2 = 2;
						continue;
						IL_03F6:
						num6++;
						num2 = 0;
						continue;
						IL_040A:
						num2 = 36;
						continue;
						IL_042C:
						num2 = 33;
						continue;
						IL_0483:
						num2 = 37;
					}
				}
				return;
			}
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x0003D14C File Offset: 0x0003C14C
		private new void ᜀ(sprᱧ A_0, spr\u216E A_1, bool A_2, int A_3, int A_4, InsertOptionsType A_5)
		{
			switch (0)
			{
			default:
			{
				int num = 4;
				sprᱧ sprᱧ;
				spr\u216E spr_u216E3;
				sprᱧ sprᱧ2;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						spr\u216E spr_u216E2;
						spr\u216E spr_u216E = spr_u216E2;
						ushort num2;
						spr_u216E2.ᜀ(num2 = (ushort)(A_4 - 1));
						spr_u216E.ᜄ(num2);
						num = 15;
						continue;
					}
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0132;
						default:
						{
							if (false)
							{
							}
							if (A_2)
							{
								num = 5;
								continue;
							}
							if (true)
							{
							}
							spr\u216E spr_u216E2 = (spr\u216E)spr\u1CD3.ᜀ(A_1);
							this.ᜐ[A_4] = spr_u216E2;
							num = 19;
							continue;
						}
						}
						break;
					case 2:
						num = 1;
						continue;
					case 3:
						if (A_0 == null)
						{
							num = 6;
							continue;
						}
						goto IL_0134;
					case 5:
						sprᱧ = sprᜑ.ᜀ(this, A_4 - 1, A_0 != null);
						num = 3;
						continue;
					case 6:
						num = 14;
						continue;
					case 7:
						goto IL_024A;
					case 8:
						goto IL_0152;
					case 9:
						goto IL_01DF;
					case 10:
						if (A_2)
						{
							num = 20;
							continue;
						}
						spr_u216E3 = this.ᜐ[A_4];
						num = 17;
						continue;
					case 11:
						if (A_3 != -1)
						{
							num = 2;
							continue;
						}
						return;
					case 12:
						if (sprᱧ2 != null)
						{
							num = 13;
							continue;
						}
						return;
					case 13:
						goto IL_0132;
					case 14:
						if (sprᱧ != null)
						{
							num = 7;
							continue;
						}
						goto IL_0134;
					case 15:
						goto IL_0176;
					case 16:
						if (A_0 != null)
						{
							num = 8;
							continue;
						}
						return;
					case 17:
						if (spr_u216E3 != null)
						{
							num = 9;
							continue;
						}
						return;
					case 18:
						num = 10;
						continue;
					case 19:
					{
						spr\u216E spr_u216E2;
						if (spr_u216E2 != null)
						{
							num = 0;
							continue;
						}
						return;
					}
					case 20:
						sprᱧ2 = sprᜑ.ᜀ(this, A_4 - 1, false);
						num = 12;
						continue;
					}
					if (A_5 == InsertOptionsType.FormatDefault)
					{
						num = 18;
						continue;
					}
					num = 11;
					continue;
					IL_0134:
					num = 16;
				}
				IL_0132:
				sprᱧ2.ᜢ();
				sprᱧ2.ᜃ((ushort)base.AppImplementation.ᜅ());
				sprᱧ2.ᜀ((ushort)this.m_book.DefaultXFIndex);
				return;
				IL_0152:
				sprᱧ.ᜀ(A_0);
				return;
				IL_0176:
				return;
				IL_01DF:
				spr\u216E spr_u216E4 = spr_u216E3;
				ushort num3;
				spr_u216E3.ᜀ(num3 = (ushort)(A_4 - 1));
				spr_u216E4.ᜄ(num3);
				spr_u216E3.ᜃ((ushort)this.m_book.DefaultXFIndex);
				spr_u216E3.ᜍ();
				return;
				IL_024A:
				sprᱧ.ᜃ((ushort)base.AppImplementation.ᜅ());
				sprᱧ.ᜢ();
				return;
			}
			}
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x0003D41C File Offset: 0x0003C41C
		private new int ᜂ(int A_0, int A_1, InsertOptionsType A_2)
		{
			for (;;)
			{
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
							goto IL_0096;
						default:
							goto IL_0071;
						}
						break;
					case 1:
						switch (A_2)
						{
						case InsertOptionsType.FormatAsBefore:
							A_0--;
							num = 2;
							continue;
						case InsertOptionsType.FormatAsAfter:
							A_0 += A_1;
							num = 0;
							continue;
						case InsertOptionsType.FormatDefault:
							goto IL_0098;
						default:
							if (true)
							{
							}
							num = 4;
							continue;
						}
						break;
					case 2:
						return A_0;
					case 3:
						return A_0;
					case 4:
						num = 5;
						continue;
					case 5:
						goto IL_0096;
					}
					break;
					IL_0098:
					A_0 = -1;
					num = 3;
					continue;
					IL_0096:
					goto IL_0098;
				}
			}
			IL_0071:
			if (false)
			{
			}
			return A_0;
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x0003D4DC File Offset: 0x0003C4DC
		private new CellFormatType ᜀ(int A_0, int A_1, bool A_2)
		{
			switch (0)
			{
			default:
			{
				int num = 3;
				int num3;
				for (;;)
				{
					spr\u23A5 spr_u23A;
					int num2;
					spr\u216E spr_u216E;
					switch (num)
					{
					case 0:
						num = 7;
						continue;
					case 1:
						goto IL_00C4;
					case 2:
						if (spr_u23A == null)
						{
							num = 0;
							continue;
						}
						num = 6;
						continue;
					case 4:
						goto IL_0113;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00DB;
						default:
							goto IL_00AF;
						}
						break;
					case 6:
						num2 = (int)spr_u23A.ᜆ();
						goto IL_00B7;
					case 7:
						num2 = this.m_book.DefaultXFIndex;
						goto IL_00B7;
					case 8:
						spr_u216E = this.ᜐ[A_1];
						num = 9;
						continue;
					case 9:
						goto IL_00DB;
					}
					if (true)
					{
					}
					if (A_2)
					{
						num = 8;
						continue;
					}
					spr_u23A = this.ᜏ.ᜄ(A_0, A_1);
					num = 2;
					continue;
					IL_00B7:
					num3 = num2;
					num = 1;
					continue;
					IL_00DB:
					if (spr_u216E == null)
					{
						num = 5;
					}
					else
					{
						num3 = (int)spr_u216E.ᜌ();
						num = 4;
					}
				}
				IL_00AF:
				if (false)
				{
				}
				return CellFormatType.General;
				IL_00C4:
				IL_0113:
				spr\u192F spr_u192F = this.m_book.InnerExtFormats.ᜁ(num3);
				int num4 = spr_u192F.ᝊ();
				sprᤅ sprᤅ = this.m_book.InnerFormats.ᜁ(num4);
				return sprᤅ.ᜀ(1.0);
			}
			}
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x0003D648 File Offset: 0x0003C648
		private new CellExportType ᜀ(CellFormatType A_0, int A_1, int A_2, int A_3, ExportDataTableOptions A_4)
		{
			switch (0)
			{
			default:
			{
				CellExportType cellExportType;
				for (;;)
				{
					base.ParseData();
					spr\u23A5 spr_u23A = this.ᜏ.ᜄ(A_1, A_2);
					cellExportType = CellExportType.Text;
					int num = A_1 + A_3;
					bool flag = (A_4 & ExportDataTableOptions.DefaultStyleColumnTypes) != ExportDataTableOptions.None;
					int num2 = 42;
					for (;;)
					{
						CellExportType cellExportType2;
						CellExportType cellExportType3;
						CellExportType cellExportType4;
						switch (num2)
						{
						case 0:
							if (spr_u23A != null)
							{
								num2 = 15;
								continue;
							}
							goto IL_027C;
						case 1:
							num2 = 47;
							continue;
						case 2:
							num2 = 45;
							continue;
						case 3:
							num2 = 36;
							continue;
						case 4:
							if (A_0 != CellFormatType.DateTime)
							{
								num2 = 2;
								continue;
							}
							num2 = 16;
							continue;
						case 5:
							num2 = 39;
							continue;
						case 6:
							goto IL_04C0;
						case 7:
							goto IL_027C;
						case 8:
							cellExportType2 = CellExportType.Error;
							goto IL_046E;
						case 9:
							if (spr_u23A != null)
							{
								num2 = 30;
								continue;
							}
							goto IL_04C0;
						case 10:
							goto IL_04A1;
						case 11:
						{
							spr\u249B spr_u249B;
							if (!spr_u249B.ᜂ())
							{
								num2 = 22;
								continue;
							}
							num2 = 8;
							continue;
						}
						case 12:
						{
							TBIFFRecord typeCode;
							switch (typeCode)
							{
							case TBIFFRecord.Number:
								goto IL_044A;
							case TBIFFRecord.Label:
								goto IL_04A1;
							case TBIFFRecord.BoolErr:
								num2 = 37;
								continue;
							default:
								num2 = 18;
								continue;
							}
							break;
						}
						case 13:
							num2 = 10;
							continue;
						case 14:
							IL_0330:
							if (spr_u23A.get_TypeCode() != TBIFFRecord.Blank)
							{
								num2 = 7;
								continue;
							}
							goto IL_02F5;
						case 15:
							num2 = 14;
							continue;
						case 16:
							cellExportType3 = CellExportType.DateTime;
							goto IL_04B1;
						case 17:
							cellExportType4 = CellExportType.DateTime;
							goto IL_02E3;
						case 18:
							if (true)
							{
							}
							num2 = 29;
							continue;
						case 19:
							if (A_0 != CellFormatType.DateTime)
							{
								num2 = 1;
								continue;
							}
							num2 = 17;
							continue;
						case 20:
							goto IL_04C0;
						case 21:
							num2 = 27;
							continue;
						case 22:
							num2 = 24;
							continue;
						case 23:
							goto IL_04C0;
						case 24:
							cellExportType2 = CellExportType.Bool;
							goto IL_046E;
						case 25:
							num2 = 38;
							continue;
						case 26:
						{
							spr\u249B spr_u249B = (spr\u249B)spr_u23A;
							num2 = 11;
							continue;
						}
						case 27:
						{
							TBIFFRecord typeCode;
							if (typeCode != TBIFFRecord.LabelSST)
							{
								num2 = 13;
								continue;
							}
							cellExportType = CellExportType.Text;
							num2 = 20;
							continue;
						}
						case 28:
							num2 = 19;
							continue;
						case 29:
						{
							TBIFFRecord typeCode;
							if (typeCode != TBIFFRecord.RK)
							{
								num2 = 3;
								continue;
							}
							goto IL_044A;
						}
						case 30:
						{
							TBIFFRecord typeCode = spr_u23A.get_TypeCode();
							num2 = 43;
							continue;
						}
						case 31:
							num2 = 44;
							continue;
						case 32:
							goto IL_04C0;
						case 33:
							goto IL_04C0;
						case 34:
							num2 = 0;
							continue;
						case 35:
						{
							bool flag2;
							if (flag2)
							{
								num2 = 25;
								continue;
							}
							cellExportType = CellExportType.Formula;
							num2 = 6;
							continue;
						}
						case 36:
							goto IL_04A1;
						case 37:
							if (A_0 != CellFormatType.Text)
							{
								num2 = 26;
								continue;
							}
							goto IL_04C0;
						case 38:
							if (A_0 != CellFormatType.Text)
							{
								num2 = 28;
								continue;
							}
							goto IL_04C0;
						case 39:
						{
							TBIFFRecord typeCode;
							if (typeCode != TBIFFRecord.Formula)
							{
								num2 = 21;
								continue;
							}
							bool flag2 = (A_4 & ExportDataTableOptions.ComputedFormulaValues) != ExportDataTableOptions.None;
							num2 = 35;
							continue;
						}
						case 40:
							if (A_1 <= num)
							{
								num2 = 31;
								continue;
							}
							goto IL_027C;
						case 41:
							goto IL_047D;
						case 42:
							goto IL_047D;
						case 43:
						{
							TBIFFRecord typeCode;
							if (typeCode <= TBIFFRecord.LabelSST)
							{
								num2 = 5;
								continue;
							}
							num2 = 12;
							continue;
						}
						case 44:
							if (spr_u23A != null)
							{
								num2 = 34;
								continue;
							}
							goto IL_02F5;
						case 45:
							cellExportType3 = CellExportType.Number;
							goto IL_04B1;
						case 46:
							goto IL_04C0;
						case 47:
							cellExportType4 = CellExportType.Number;
							goto IL_02E3;
						}
						break;
						IL_027C:
						num2 = 9;
						continue;
						IL_02E3:
						cellExportType = cellExportType4;
						num2 = 33;
						continue;
						IL_02F5:
						A_1++;
						A_0 = this.ᜀ(A_1, A_2, flag);
						spr_u23A = this.ᜏ.ᜄ(A_1, A_2);
						num2 = 41;
						continue;
						IL_04C0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0330;
						default:
							goto IL_04D6;
						}
						IL_044A:
						num2 = 4;
						continue;
						IL_046E:
						cellExportType = cellExportType2;
						num2 = 46;
						continue;
						IL_047D:
						num2 = 40;
						continue;
						IL_04A1:
						cellExportType = CellExportType.Text;
						num2 = 32;
						continue;
						IL_04B1:
						cellExportType = cellExportType3;
						num2 = 23;
					}
				}
				IL_04D6:
				if (false)
				{
				}
				return cellExportType;
			}
			}
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x0003DB34 File Offset: 0x0003CB34
		private new Type ᜀ(CellExportType A_0, bool A_1)
		{
			int num = 1;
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
						case CellExportType.Bool:
							goto IL_0063;
						case CellExportType.Number:
							goto IL_00C8;
						case CellExportType.Text:
						case CellExportType.Error:
						case CellExportType.Formula:
							goto IL_00B0;
						case CellExportType.DateTime:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00BB;
							default:
								if (false)
								{
								}
								num2 = 1;
								continue;
							}
							break;
						case CellExportType.TimeSpan:
							goto IL_00DE;
						default:
							if (true)
							{
							}
							num2 = 4;
							continue;
						}
						break;
					case 1:
						if (!A_1)
						{
							num2 = 2;
							continue;
						}
						goto IL_006E;
					case 2:
						goto IL_00AE;
					case 3:
						goto IL_00C6;
					case 4:
						goto IL_00BB;
					}
					break;
					IL_00BB:
					num2 = 3;
				}
			}
			IL_0063:
			return typeof(bool);
			IL_006E:
			return typeof(double);
			IL_00AE:
			return typeof(DateTime);
			IL_00B0:
			return typeof(string);
			IL_00C6:
			goto IL_00DE;
			IL_00C8:
			return typeof(double);
			IL_00DE:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("戶圸债匼倾㙀ⵂ敄㍆え㭊⡌", num));
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x0003DC3C File Offset: 0x0003CC3C
		private new object ᜀ(int A_0, int A_1, CellExportType A_2, bool A_3, bool A_4)
		{
			switch (0)
			{
			default:
			{
				object obj;
				for (;;)
				{
					base.ParseData();
					spr\u23A5 spr_u23A = this.ᜏ.ᜄ(A_0, A_1);
					int num = 17;
					for (;;)
					{
						bool flag;
						double num3;
						double num4;
						double num5;
						switch (num)
						{
						case 0:
						{
							spr\u249B spr_u249B;
							flag = spr_u249B.ᜄ() != 0;
							goto IL_03C0;
						}
						case 1:
						{
							spr\u249B spr_u249B;
							if (spr_u249B.ᜂ())
							{
								num = 8;
								continue;
							}
							num = 0;
							continue;
						}
						case 2:
						{
							spr᱒ spr᱒;
							byte b = spr᱒.ᜏ();
							obj = this.ᜀ(b, A_0);
							num = 16;
							continue;
						}
						case 3:
							if (A_3)
							{
								num = 53;
								continue;
							}
							goto IL_0500;
						case 4:
							if (A_2 != CellExportType.Text)
							{
								num = 5;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_057E;
							default:
								if (false)
								{
								}
								num = 35;
								continue;
							}
							break;
						case 5:
							switch (A_2)
							{
							case CellExportType.Bool:
							{
								spr\u249B spr_u249B = spr_u23A as spr\u249B;
								num = 41;
								continue;
							}
							case CellExportType.Number:
							{
								spr\u2230 spr_u = spr_u23A as spr\u2230;
								num = 58;
								continue;
							}
							case CellExportType.Text:
							case CellExportType.TimeSpan:
								goto IL_04E6;
							case CellExportType.DateTime:
							{
								spr\u2230 spr_u = spr_u23A as spr\u2230;
								num = 47;
								continue;
							}
							case CellExportType.Error:
								obj = this.GetError(A_0, A_1);
								num = 46;
								continue;
							default:
								num = 52;
								continue;
							}
							break;
						case 6:
							if (A_3)
							{
								num = 14;
								continue;
							}
							goto IL_0618;
						case 7:
						{
							spr᱒ spr᱒;
							if (spr᱒.ᜄ())
							{
								num = 2;
								continue;
							}
							goto IL_0500;
						}
						case 8:
							goto IL_0360;
						case 9:
						{
							string formulaStringValue;
							obj = formulaStringValue;
							num = 27;
							continue;
						}
						case 10:
						{
							if (((spr᱒)spr_u23A).ᜋ())
							{
								num = 57;
								continue;
							}
							double num2;
							obj = num2;
							num = 24;
							continue;
						}
						case 11:
							flag = false;
							goto IL_03C0;
						case 12:
							goto IL_0554;
						case 13:
							goto IL_0223;
						case 14:
							num = 37;
							continue;
						case 15:
							goto IL_0239;
						case 16:
							goto IL_041E;
						case 17:
							if (spr_u23A != null)
							{
								num = 51;
								continue;
							}
							goto IL_036F;
						case 18:
							if (true)
							{
							}
							num = 21;
							continue;
						case 19:
							goto IL_03BB;
						case 20:
						{
							double num2;
							DateTime dateTime = UtilityMethods.ᜀ(num2);
							num = 25;
							continue;
						}
						case 21:
						{
							if (spr_u23A.get_TypeCode() != TBIFFRecord.Formula)
							{
								num = 13;
								continue;
							}
							double num2 = ((spr᱒)spr_u23A).ᜌ();
							string formulaStringValue = this.GetFormulaStringValue(A_0, A_1);
							spr\u192F spr_u192F = this.m_book.InnerExtFormats.ᜁ((int)spr_u23A.ᜆ());
							sprᤅ sprᤅ = spr_u192F.ᝁ() as sprᤅ;
							num = 49;
							continue;
						}
						case 22:
							num3 = double.NaN;
							goto IL_06A5;
						case 23:
							goto IL_04FB;
						case 24:
							goto IL_029D;
						case 25:
						{
							if (!A_4)
							{
								num = 42;
								continue;
							}
							DateTime dateTime;
							obj = dateTime.ToOADate();
							num = 60;
							continue;
						}
						case 26:
						{
							double num2;
							sprᤅ sprᤅ;
							if (sprᤅ.ᜀ(num2) == CellFormatType.DateTime)
							{
								num = 28;
								continue;
							}
							num = 10;
							continue;
						}
						case 27:
							goto IL_01B3;
						case 28:
							num = 30;
							continue;
						case 29:
						{
							spr᱒ spr᱒ = spr_u23A as spr᱒;
							num = 6;
							continue;
						}
						case 30:
						{
							double num2;
							if (!double.IsNaN(num2))
							{
								num = 20;
								continue;
							}
							obj = this.GetFormulaBoolValue(A_0, A_1);
							num = 54;
							continue;
						}
						case 31:
							num = 22;
							continue;
						case 32:
							if (A_4)
							{
								num = 62;
								continue;
							}
							obj = UtilityMethods.ᜀ(num4);
							num = 38;
							continue;
						case 33:
							num = 1;
							continue;
						case 34:
						{
							if (spr_u23A.get_TypeCode() == TBIFFRecord.Blank)
							{
								num = 12;
								continue;
							}
							spr᱒ spr᱒ = null;
							num = 61;
							continue;
						}
						case 35:
							num = 40;
							continue;
						case 36:
							num5 = double.NaN;
							goto IL_0266;
						case 37:
						{
							spr᱒ spr᱒;
							if (spr᱒.ᜇ())
							{
								num = 39;
								continue;
							}
							goto IL_0618;
						}
						case 38:
							goto IL_021E;
						case 39:
							goto IL_057C;
						case 40:
							if (A_3)
							{
								num = 18;
								continue;
							}
							goto IL_0223;
						case 41:
						{
							spr\u249B spr_u249B;
							if (spr_u249B != null)
							{
								num = 33;
								continue;
							}
							goto IL_0360;
						}
						case 42:
						{
							DateTime dateTime;
							obj = dateTime;
							num = 59;
							continue;
						}
						case 43:
							return obj;
						case 44:
							goto IL_03D2;
						case 45:
						{
							spr\u2230 spr_u;
							num5 = spr_u.ᜀ();
							goto IL_0266;
						}
						case 46:
							return obj;
						case 47:
						{
							spr\u2230 spr_u;
							if (spr_u == null)
							{
								num = 56;
								continue;
							}
							num = 45;
							continue;
						}
						case 48:
							goto IL_04E6;
						case 49:
						{
							string formulaStringValue;
							if (formulaStringValue != null)
							{
								num = 9;
								continue;
							}
							num = 3;
							continue;
						}
						case 50:
						{
							spr\u2230 spr_u;
							num3 = spr_u.ᜀ();
							goto IL_06A5;
						}
						case 51:
							num = 34;
							continue;
						case 52:
							num = 48;
							continue;
						case 53:
							num = 7;
							continue;
						case 54:
							goto IL_0200;
						case 55:
							goto IL_0462;
						case 56:
							num = 36;
							continue;
						case 57:
							obj = this.GetFormulaBoolValue(A_0, A_1);
							num = 19;
							continue;
						case 58:
						{
							spr\u2230 spr_u;
							if (spr_u == null)
							{
								num = 31;
								continue;
							}
							num = 50;
							continue;
						}
						case 59:
							return obj;
						case 60:
							return obj;
						case 61:
							if (spr_u23A.get_TypeCode() == TBIFFRecord.Formula)
							{
								num = 29;
								continue;
							}
							goto IL_0618;
						case 62:
							obj = num4;
							num = 55;
							continue;
						}
						break;
						IL_0223:
						obj = this.ᜀ(spr_u23A, A_4);
						num = 15;
						continue;
						IL_0266:
						num4 = num5;
						num = 32;
						continue;
						IL_0360:
						num = 11;
						continue;
						IL_03C0:
						obj = flag;
						num = 44;
						continue;
						IL_04E6:
						obj = this.GetText(A_0, A_1);
						num = 23;
						continue;
						IL_0500:
						num = 26;
						continue;
						IL_0618:
						obj = null;
						num = 4;
						continue;
						IL_06A5:
						obj = num3;
						num = 43;
					}
				}
				IL_01B3:
				IL_0200:
				IL_021E:
				IL_0239:
				IL_029D:
				return obj;
				IL_036F:
				return DBNull.Value;
				IL_03BB:
				IL_03D2:
				IL_041E:
				IL_0462:
				IL_04FB:
				return obj;
				IL_0554:
				goto IL_036F;
				IL_057C:
				IL_057E:
				return DBNull.Value;
			}
			}
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x0003E358 File Offset: 0x0003D358
		internal new string ᜀ(spr\u23A5 A_0, bool A_1)
		{
			int num = 11;
			switch (0)
			{
			default:
			{
				int num2 = 7;
				object obj2;
				for (;;)
				{
					object obj;
					sprᤅ sprᤅ;
					double num3;
					TBIFFRecord typeCode;
					object obj3;
					object obj4;
					switch (num2)
					{
					case 0:
						goto IL_019F;
					case 1:
						goto IL_051B;
					case 2:
					{
						spr\u223A spr_u223A;
						obj = spr_u223A.ᜏ();
						goto IL_0181;
					}
					case 3:
						if (sprᤅ.ᜇ() == CellFormatType.DateTime)
						{
							num2 = 29;
							continue;
						}
						obj2 = num3;
						num2 = 24;
						continue;
					case 4:
						num2 = 5;
						continue;
					case 5:
					{
						if (typeCode != TBIFFRecord.LabelSST)
						{
							num2 = 11;
							continue;
						}
						spr\u1C7C spr_u1C7C = (spr\u1C7C)A_0;
						object sstcontentByIndex = this.m_book.InnerSST.GetSSTContentByIndex(spr_u1C7C.ᜁ());
						spr\u223A spr_u223A = sstcontentByIndex as spr\u223A;
						if (true)
						{
						}
						num2 = 36;
						continue;
					}
					case 6:
						num2 = 0;
						continue;
					case 8:
						switch (typeCode)
						{
						case TBIFFRecord.Blank:
							obj2 = string.Empty;
							num2 = 30;
							continue;
						case (TBIFFRecord)514:
						case (TBIFFRecord)518:
							goto IL_01EF;
						case TBIFFRecord.Number:
							goto IL_0373;
						case TBIFFRecord.Label:
						{
							spr\u2170 spr_u = (spr\u2170)A_0;
							obj2 = spr_u.ᜁ();
							num2 = 34;
							continue;
						}
						case TBIFFRecord.BoolErr:
						{
							spr\u249B spr_u249B = (spr\u249B)A_0;
							int num4 = (int)spr_u249B.ᜄ();
							num2 = 27;
							continue;
						}
						case TBIFFRecord.String:
						{
							spr\u21DF spr_u21DF = (spr\u21DF)A_0;
							obj2 = spr_u21DF.ᜁ();
							num2 = 31;
							continue;
						}
						default:
							num2 = 14;
							continue;
						}
						break;
					case 9:
					{
						Ptg[] array;
						if (this.ᜀ(array))
						{
							num2 = 38;
							continue;
						}
						obj2 = this.ᜀ(A_0.ᜄ(), A_0.ᜅ(), array, false, this.m_book.FormulaUtil, false);
						num2 = 23;
						continue;
					}
					case 10:
					{
						int num4;
						obj3 = FormulaUtil.ErrorCodeToName[num4];
						goto IL_03DF;
					}
					case 11:
						num2 = 26;
						continue;
					case 12:
						goto IL_017C;
					case 13:
					{
						spr\u249B spr_u249B;
						bool flag = spr_u249B.ᜄ() != 0;
						num2 = 15;
						continue;
					}
					case 14:
						num2 = 18;
						continue;
					case 15:
					{
						bool flag;
						obj3 = flag.ToString().ToUpper();
						goto IL_03DF;
					}
					case 16:
						num2 = 37;
						continue;
					case 17:
						num2 = 25;
						continue;
					case 18:
						if (typeCode != TBIFFRecord.RK)
						{
							num2 = 6;
							continue;
						}
						goto IL_0373;
					case 19:
					{
						if (!A_1)
						{
							goto IL_0274;
						}
						DateTime dateTime = DateTime.FromOADate(num3);
						num2 = 32;
						continue;
					}
					case 20:
						num2 = 35;
						continue;
					case 21:
						goto IL_03EC;
					case 22:
						goto IL_018E;
					case 23:
						goto IL_0509;
					case 24:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0274;
						default:
							goto IL_0368;
						}
						break;
					case 25:
					{
						if (typeCode != TBIFFRecord.Formula)
						{
							num2 = 4;
							continue;
						}
						spr᱒ spr᱒ = (spr᱒)A_0;
						Ptg[] array = spr᱒.ᜑ();
						num2 = 9;
						continue;
					}
					case 26:
						goto IL_0110;
					case 27:
					{
						spr\u249B spr_u249B;
						if (!spr_u249B.ᜂ())
						{
							num2 = 13;
							continue;
						}
						num2 = 10;
						continue;
					}
					case 28:
						goto IL_00DA;
					case 29:
						num2 = 19;
						continue;
					case 30:
						goto IL_030E;
					case 31:
						goto IL_02A1;
					case 32:
					{
						DateTime dateTime;
						obj4 = dateTime.ToOADate();
						goto IL_050E;
					}
					case 33:
						if (typeCode <= TBIFFRecord.LabelSST)
						{
							num2 = 17;
							continue;
						}
						num2 = 8;
						continue;
					case 34:
						goto IL_0480;
					case 35:
						obj4 = UtilityMethods.ᜀ(num3);
						goto IL_050E;
					case 36:
					{
						spr\u223A spr_u223A;
						if (spr_u223A == null)
						{
							num2 = 16;
							continue;
						}
						num2 = 2;
						continue;
					}
					case 37:
					{
						object sstcontentByIndex;
						obj = sstcontentByIndex;
						goto IL_0181;
					}
					case 38:
					{
						spr᱒ spr᱒;
						obj2 = this.ᜀ(spr᱒);
						num2 = 12;
						continue;
					}
					}
					if (A_0 == null)
					{
						num2 = 28;
						continue;
					}
					typeCode = A_0.get_TypeCode();
					num2 = 33;
					continue;
					IL_0181:
					obj2 = obj;
					num2 = 22;
					continue;
					IL_0274:
					num2 = 20;
					continue;
					IL_0373:
					num3 = ((spr\u2230)A_0).ᜀ();
					int num5 = (int)A_0.ᜆ();
					int num6 = this.m_book.InnerExtFormats.ᜁ(num5).ᝊ();
					sprᤅ = this.m_book.InnerFormats.ᜁ(num6);
					num2 = 3;
					continue;
					IL_03DF:
					obj2 = obj3;
					num2 = 21;
					continue;
					IL_050E:
					obj2 = obj4;
					num2 = 1;
				}
				IL_00DA:
				return string.Empty;
				IL_0110:
				goto IL_01EF;
				IL_017C:
				IL_018E:
				goto IL_051D;
				IL_019F:
				IL_01EF:
				throw new ArgumentException(RecordTableEnumerator.b("ɀ≂⭄⥆♈㽊浌㵎㑐げ㩔ざ㝘㉚❜㩞䅠bd୦ը䭪ᥬ᙮Űᙲ孴", num));
				IL_02A1:
				IL_030E:
				goto IL_051D;
				IL_0368:
				if (false)
				{
				}
				IL_03EC:
				IL_0480:
				IL_0509:
				IL_051B:
				IL_051D:
				return obj2.ToString();
			}
			}
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x0003E888 File Offset: 0x0003D888
		private new void ᜀ(ICollection A_0, IDictionary A_1)
		{
			switch (0)
			{
			default:
			{
				IEnumerator enumerator = A_0.GetEnumerator();
				try
				{
					int num = 5;
					for (;;)
					{
						spr\u2502 spr_u;
						switch (num)
						{
						case 0:
						{
							int num2 = (int)A_1[num2];
							spr_u.ᜁ((ushort)num2);
							num = 4;
							continue;
						}
						case 1:
							goto IL_0117;
						case 2:
							num = 1;
							continue;
						case 3:
							if (spr_u != null)
							{
								num = 7;
								continue;
							}
							break;
						case 4:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0059;
							default:
								if (false)
								{
								}
								break;
							}
							break;
						case 6:
						{
							int num2;
							if (A_1.Contains(num2))
							{
								num = 0;
								continue;
							}
							break;
						}
						case 7:
						{
							int num2 = (int)spr_u.ᜃ();
							num = 6;
							continue;
						}
						case 8:
							if (!enumerator.MoveNext())
							{
								num = 2;
								continue;
							}
							goto IL_0059;
						}
						goto IL_0057;
						IL_0059:
						spr_u = (spr\u2502)enumerator.Current;
						num = 3;
						continue;
						IL_007C:
						num = 8;
						continue;
						IL_0057:
						goto IL_007C;
					}
					IL_0117:;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						int num = 1;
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
								goto IL_0165;
							case 2:
								goto IL_015B;
							}
							break;
						}
					}
					IL_015B:
					if (true)
					{
					}
					IL_0165:;
				}
				return;
			}
			}
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x0003EA0C File Offset: 0x0003DA0C
		private new CellRange[] ᜀ(List<long> A_0)
		{
			switch (0)
			{
			default:
			{
				if (true)
				{
				}
				int num = 1;
				CellRange[] array;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00DC;
					case 2:
						goto IL_00D0;
					case 3:
					{
						int num2;
						int count;
						if (num2 >= count)
						{
							num = 4;
							continue;
						}
						long num3 = A_0[num2];
						int num4 = sprṔ.ᜁ(num3);
						int num5 = sprṔ.ᜀ(num3);
						array[num2] = this[num4, num5] as CellRange;
						num2++;
						num = 0;
						continue;
					}
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0111;
						}
						break;
					case 5:
					{
						if (A_0.Count == 0)
						{
							num = 2;
							continue;
						}
						int count = A_0.Count;
						array = new CellRange[count];
						int num2 = 0;
						num = 6;
						continue;
					}
					case 6:
						goto IL_00DC;
					case 7:
						num = 5;
						continue;
					}
					if (A_0 != null)
					{
						num = 7;
						continue;
					}
					break;
					IL_00DC:
					num = 3;
				}
				IL_00D0:
				goto IL_0119;
				IL_0111:
				if (false)
				{
				}
				return array;
				IL_0119:
				return null;
			}
			}
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x0003EB38 File Offset: 0x0003DB38
		private new IXLSRange ᜀ(BiffRecordRaw A_0, double A_1, bool A_2, bool A_3)
		{
			int num = 13;
			switch (0)
			{
			default:
			{
				int num2 = 13;
				spr\u23A5 spr_u23A;
				for (;;)
				{
					double num3;
					switch (num2)
					{
					case 0:
						if (A_0 is sprỔ)
						{
							num2 = 7;
							continue;
						}
						goto IL_019E;
					case 1:
						goto IL_019E;
					case 2:
					{
						spr\u19FF spr_u19FF = (spr\u19FF)A_0;
						num3 = spr_u19FF.ᜅ();
						num2 = 14;
						continue;
					}
					case 3:
						goto IL_0104;
					case 4:
						if (A_0 is spr\u19FF)
						{
							num2 = 2;
							continue;
						}
						goto IL_014D;
					case 5:
						if (A_0 is spr᱒)
						{
							num2 = 6;
							continue;
						}
						goto IL_00F8;
					case 6:
					{
						spr᱒ spr᱒ = (spr᱒)A_0;
						num3 = spr᱒.ᜌ();
						num2 = 11;
						continue;
					}
					case 7:
					{
						sprỔ sprỔ = (sprỔ)A_0;
						num3 = sprỔ.ᜀ();
						num2 = 1;
						continue;
					}
					case 8:
						goto IL_0079;
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0104;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num2 = 5;
							continue;
						}
						break;
					case 10:
						goto IL_0117;
					case 11:
						goto IL_00F8;
					case 12:
						num2 = 4;
						continue;
					case 14:
						goto IL_014D;
					case 15:
						if (A_2)
						{
							num2 = 12;
							continue;
						}
						goto IL_019E;
					case 16:
						if (A_3)
						{
							num2 = 9;
							continue;
						}
						goto IL_00F8;
					}
					if (A_0 == null)
					{
						num2 = 8;
						continue;
					}
					num3 = double.MinValue;
					spr_u23A = (spr\u23A5)A_0;
					num2 = 15;
					continue;
					IL_00F8:
					num2 = 3;
					continue;
					IL_0104:
					if (num3 != A_1)
					{
						num2 = 10;
						continue;
					}
					goto IL_01FD;
					IL_014D:
					num2 = 0;
					continue;
					IL_019E:
					num2 = 16;
				}
				IL_0079:
				throw new ArgumentNullException(RecordTableEnumerator.b("ㅂ⁄⑆♈㥊⥌", num));
				IL_0117:
				return null;
				IL_01FD:
				return this.AllocatedRange[spr_u23A.ᜄ() + 1, spr_u23A.ᜅ() + 1];
			}
			}
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x0003ED60 File Offset: 0x0003DD60
		private new IXLSRange ᜀ(spr\u249B A_0, byte A_1, bool A_2)
		{
			int num = 14;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_2 == A_0.ᜂ())
					{
						num2 = 3;
						continue;
					}
					goto IL_00D2;
				case 1:
					goto IL_005F;
				case 3:
					num2 = 4;
					continue;
				case 4:
					if (A_0.ᜄ() == A_1)
					{
						num2 = 1;
						continue;
					}
					goto IL_00D2;
				case 5:
					goto IL_0044;
				}
				if (A_0 == null)
				{
					if (true)
					{
					}
					num2 = 5;
				}
				else
				{
					num2 = 0;
				}
			}
			for (;;)
			{
				IL_005F:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_00B0;
				}
			}
			IL_00B0:
			if (false)
			{
			}
			return this.AllocatedRange[A_0.\u1714() + 1, A_0.\u1713() + 1];
			IL_0044:
			throw new ArgumentNullException(RecordTableEnumerator.b("♃⥅❇♉\u094b㱍≏㵑♓", num));
			IL_00D2:
			return null;
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x0003EE40 File Offset: 0x0003DE40
		protected internal IXLSRange InnerGetCell(int column, int row)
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
			return this.InnerGetCell(column, row, this.ᜅ(row, column));
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x0003EE8C File Offset: 0x0003DE8C
		protected internal IXLSRange InnerGetCell(int column, int row, int iXFIndex)
		{
			IXLSRange ixlsrange;
			for (;;)
			{
				base.ParseData();
				ixlsrange = this.ᜏ.GetRange(row, column);
				int num = 4;
				for (;;)
				{
					XlsRange xlsRange;
					switch (num)
					{
					case 0:
					{
						BiffRecordRaw biffRecordRaw = this.ᜏ.ᜄ(row, column) as BiffRecordRaw;
						num = 8;
						continue;
					}
					case 1:
						return ixlsrange;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0123;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							xlsRange = base.AppImplementation.ᜀ(this, column, row, column, row);
							num = 6;
							continue;
						}
						break;
					case 3:
						xlsRange.ExtendedFormatIndex = (ushort)iXFIndex;
						num = 5;
						continue;
					case 4:
						if (ixlsrange == null)
						{
							num = 0;
							continue;
						}
						return ixlsrange;
					case 5:
						goto IL_0058;
					case 6:
						if ((int)xlsRange.ExtendedFormatIndex != iXFIndex)
						{
							goto IL_0123;
						}
						goto IL_0058;
					case 7:
						return ixlsrange;
					case 8:
					{
						BiffRecordRaw biffRecordRaw;
						if (biffRecordRaw == null)
						{
							num = 2;
							continue;
						}
						ixlsrange = this.ᜀ(biffRecordRaw);
						num = 1;
						continue;
					}
					}
					break;
					IL_0058:
					this.ᜏ.SetRange(row, column, xlsRange);
					ixlsrange = xlsRange;
					num = 7;
					continue;
					IL_0123:
					num = 3;
				}
			}
			return ixlsrange;
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x0003EFD0 File Offset: 0x0003DFD0
		private new IXLSRange ᜀ(BiffRecordRaw A_0)
		{
			int num = 6;
			while (A_0 != null)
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
					base.ParseData();
					XlsRange xlsRange = base.AppImplementation.ᜀ(this, A_0, false);
					long cellIndex = xlsRange.CellIndex;
					this.ᜏ.SetRange(cellIndex, xlsRange);
					return xlsRange;
				}
				}
			}
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("主嬽⌿ⵁ㙃≅", num));
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x0003F058 File Offset: 0x0003E058
		public void SetFirstColumn(int columnIndex)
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
			this.AccessColumn(columnIndex);
		}

		/// <summary>
		/// Updates last column index.
		/// </summary>
		/// <param name="columnIndex">Column index.</param>
		// Token: 0x06000680 RID: 1664 RVA: 0x0003F09C File Offset: 0x0003E09C
		public void SetLastColumn(int columnIndex)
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
			this.AccessColumn(columnIndex);
		}

		/// <summary>
		/// Updates first row index.
		/// </summary>
		/// <param name="rowIndex">Row index.</param>
		// Token: 0x06000681 RID: 1665 RVA: 0x0003F0E0 File Offset: 0x0003E0E0
		public void SetFirstRow(int rowIndex)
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
			this.AccessRow(rowIndex);
		}

		/// <summary>
		/// Updates last row index.
		/// </summary>
		/// <param name="rowIndex">Row index.</param>
		// Token: 0x06000682 RID: 1666 RVA: 0x0003F124 File Offset: 0x0003E124
		public void SetLastRow(int rowIndex)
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
			this.AccessRow(rowIndex);
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x0003F168 File Offset: 0x0003E168
		protected internal void AccessColumn(int iColumnIndex)
		{
			for (;;)
			{
				base.ParseData();
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 5;
						continue;
					case 1:
						return;
					case 2:
						if (true)
						{
						}
						if (this.m_iFirstColumn <= iColumnIndex)
						{
							num = 9;
							continue;
						}
						goto IL_0102;
					case 3:
						if (this.m_iLastColumn >= iColumnIndex)
						{
							goto IL_00BB;
						}
						goto IL_00ED;
					case 4:
						goto IL_00A7;
					case 5:
						if (this.m_iLastColumn == 2147483647)
						{
							num = 6;
							continue;
						}
						return;
					case 6:
						goto IL_00ED;
					case 7:
						goto IL_0102;
					case 8:
						if (this.m_iFirstColumn == 2147483647)
						{
							num = 7;
							continue;
						}
						goto IL_00A7;
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00BB;
						default:
							if (false)
							{
							}
							num = 8;
							continue;
						}
						break;
					}
					break;
					IL_00A7:
					num = 3;
					continue;
					IL_00BB:
					num = 0;
					continue;
					IL_00ED:
					this.m_iLastColumn = (int)((ushort)iColumnIndex);
					num = 1;
					continue;
					IL_0102:
					this.m_iFirstColumn = (int)((ushort)iColumnIndex);
					num = 4;
				}
			}
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x0003F28C File Offset: 0x0003E28C
		protected internal void AccessRow(int iRowIndex)
		{
			for (;;)
			{
				base.ParseData();
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.m_iLastRow >= iRowIndex)
						{
							goto IL_00AF;
						}
						goto IL_00E5;
					case 1:
						goto IL_00E5;
					case 2:
						goto IL_00F9;
					case 3:
						if (this.m_iFirstRow <= iRowIndex)
						{
							num = 5;
							continue;
						}
						goto IL_00F9;
					case 4:
						if (this.m_iLastRow < 0)
						{
							num = 1;
							continue;
						}
						return;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00AF;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num = 8;
							continue;
						}
						break;
					case 6:
						num = 4;
						continue;
					case 7:
						goto IL_009B;
					case 8:
						if (this.m_iFirstRow < 0)
						{
							num = 2;
							continue;
						}
						goto IL_009B;
					case 9:
						return;
					}
					break;
					IL_009B:
					num = 0;
					continue;
					IL_00AF:
					num = 6;
					continue;
					IL_00E5:
					this.m_iLastRow = iRowIndex;
					num = 9;
					continue;
					IL_00F9:
					this.m_iFirstRow = iRowIndex;
					num = 7;
				}
			}
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x0003F3A8 File Offset: 0x0003E3A8
		protected void UpdateFirstLast(int iRowIndex, int iColumnIndex)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
			{
				IL_003A:
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.m_iFirstRow = ((this.m_iFirstRow > iRowIndex || this.m_iFirstRow < 0) ? iRowIndex : this.m_iFirstRow);
						if (true)
						{
						}
						num = 2;
						continue;
					case 1:
						this.m_iFirstColumn = ((this.m_iFirstColumn > iColumnIndex || this.m_iFirstColumn == int.MaxValue) ? ((int)((ushort)iColumnIndex)) : this.m_iFirstColumn);
						num = 3;
						continue;
					case 2:
						goto IL_00F1;
					case 3:
						this.m_iLastColumn = ((this.m_iLastColumn < iColumnIndex || this.m_iLastColumn == int.MaxValue) ? ((int)((ushort)iColumnIndex)) : this.m_iLastColumn);
						num = 0;
						continue;
					}
					goto IL_0034;
				}
				IL_00F1:
				this.m_iLastRow = ((this.m_iLastRow < iRowIndex || this.m_iLastRow < 0) ? iRowIndex : this.m_iLastRow);
				return;
			}
			default:
				if (false)
				{
				}
				break;
			}
			IL_0034:
			base.ParseData();
			goto IL_003A;
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x0003F4D0 File Offset: 0x0003E4D0
		protected internal void InnerSetCell(int column, int row, XlsRange range)
		{
			int num = 15;
			while (!range.IsSingleCell)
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
					throw new ArgumentException(RecordTableEnumerator.b("ᅄ⽆ⱈ歊⁌⩎═㭒㩔㍖祘㡚㱜ㅞ䅠\u0d62\u0a64፦䥨ᡪᡬὮŰᱲݴͶᱸὺ嵼\u197e\uee80\uf182ꖄ\uea86ﲈ\ue78a歷\ue68e\ue190ﾒ\uf094랖滛ﺚ\uf19c\uf39e튠趢", num));
				}
			}
			base.ParseData();
			this.ᜏ.SetRange(row, column, range);
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x0003F548 File Offset: 0x0003E548
		internal new void ᜀ(long A_0, BiffRecordRaw A_1)
		{
			int num = 4;
			while (A_1 == null)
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
					throw new ArgumentNullException(RecordTableEnumerator.b("䠹夻崽⼿ぁ⁃", num));
				}
			}
			base.ParseData();
			spr\u23A5 spr_u23A = (spr\u23A5)A_1;
			sprᜑ.ᜁ(this, spr_u23A.ᜅ() + 1);
			sprᜑ.ᜀ(this, spr_u23A.ᜄ() + 1);
			this.ᜏ.ᜁ(A_0, spr_u23A);
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x0003F5DC File Offset: 0x0003E5DC
		internal new void ᜀ(int A_0, int A_1, BiffRecordRaw A_2)
		{
			int num = 6;
			while (A_2 == null)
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
					throw new ArgumentNullException(RecordTableEnumerator.b("主嬽⌿ⵁ㙃≅", num));
				}
			}
			base.ParseData();
			this.ᜏ.ᜁ(A_1, A_0, A_2 as spr\u23A5);
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x0003F654 File Offset: 0x0003E654
		protected internal void InnerGetDimensions(out int left, out int top, out int right, out int bottom)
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
			base.ParseData();
			left = this.m_iFirstColumn;
			right = this.m_iLastColumn;
			top = this.m_iFirstRow;
			bottom = this.m_iLastRow;
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x0003F6B8 File Offset: 0x0003E6B8
		protected internal void InnerGetColumnDimensions(int column, out int top, out int bottom)
		{
			switch (0)
			{
			default:
			{
				int num;
				int num2;
				for (;;)
				{
					base.ParseData();
					num = -1;
					num2 = -1;
					int num3 = this.FirstRow;
					int lastRow = this.LastRow;
					int num4 = 1;
					for (;;)
					{
						switch (num4)
						{
						case 0:
							if (num < num3)
							{
								num4 = 5;
								continue;
							}
							goto IL_0082;
						case 1:
							goto IL_00CB;
						case 2:
							goto IL_013A;
						case 3:
							goto IL_0082;
						case 4:
						{
							long num5;
							if (this.ᜏ.Contains(num5))
							{
								num4 = 10;
								continue;
							}
							goto IL_013A;
						}
						case 5:
							num = num3;
							num4 = 3;
							continue;
						case 6:
							goto IL_00CB;
						case 7:
							if (num2 == -1)
							{
								num4 = 8;
								continue;
							}
							goto IL_013A;
						case 8:
							num2 = num3;
							if (true)
							{
							}
							num4 = 2;
							continue;
						case 9:
						{
							if (num3 > lastRow)
							{
								num4 = 11;
								continue;
							}
							long num5 = sprṔ.ᜀ(column, num3);
							goto IL_010E;
						}
						case 10:
							num4 = 0;
							continue;
						case 11:
							goto IL_0103;
						}
						break;
						IL_0082:
						num4 = 7;
						continue;
						IL_00CB:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_010E:
							num4 = 4;
							continue;
						default:
							if (false)
							{
							}
							num4 = 9;
							continue;
						}
						IL_013A:
						num3++;
						num4 = 6;
					}
				}
				IL_0103:
				top = num2;
				bottom = num;
				return;
			}
			}
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x0003F830 File Offset: 0x0003E830
		internal new void ᜀ(Dictionary<int, int> A_0, spr\u202C A_1)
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
			base.ParseData();
			this.ᜏ.ᜀ(A_0, A_1);
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x0003F880 File Offset: 0x0003E880
		private void ᜁ(int A_0, int A_1, InsertOptionsType A_2)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					base.ParseData();
					spr\u216E spr_u216E = null;
					int num = this.m_book.MaxColumnCount;
					int num2 = 6;
					for (;;)
					{
						int num7;
						switch (num2)
						{
						case 0:
						{
							spr\u216E spr_u216E2 = spr_u216E;
							ushort num3;
							spr_u216E.ᜀ(num3 = (ushort)(num - 1));
							spr_u216E2.ᜄ(num3);
							num2 = 2;
							continue;
						}
						case 1:
							goto IL_0191;
						case 2:
							goto IL_00D0;
						case 3:
							goto IL_0244;
						case 4:
							if (spr_u216E != null)
							{
								num2 = 18;
								continue;
							}
							return;
						case 5:
							goto IL_008F;
						case 6:
							goto IL_0244;
						case 7:
							spr_u216E = this.ᜐ[A_0 - 1];
							num2 = 5;
							continue;
						case 8:
							spr_u216E = null;
							num2 = 15;
							continue;
						case 9:
							goto IL_0191;
						case 10:
							return;
						case 11:
						{
							int num4;
							int num5;
							if (num4 >= num5)
							{
								num2 = 10;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_018C;
							default:
							{
								if (false)
								{
								}
								spr_u216E = (spr\u216E)spr_u216E.Clone();
								spr\u216E spr_u216E3 = spr_u216E;
								ushort num6;
								spr_u216E.ᜀ(num6 = (ushort)(num4 - 1));
								spr_u216E3.ᜄ(num6);
								this.ᜐ[num4] = spr_u216E;
								num4++;
								num2 = 1;
								continue;
							}
							}
							break;
						}
						case 12:
							if (A_2 == InsertOptionsType.FormatAsAfter)
							{
								num2 = 13;
								continue;
							}
							goto IL_008F;
						case 13:
							spr_u216E = this.ᜐ[A_0 + A_1];
							num2 = 16;
							continue;
						case 14:
							if (num <= A_0 + A_1 - 1)
							{
								num2 = 8;
								continue;
							}
							num7 = num - A_1;
							spr_u216E = this.ᜐ[num7];
							num2 = 17;
							continue;
						case 15:
							if (A_2 == InsertOptionsType.FormatAsBefore)
							{
								num2 = 7;
								continue;
							}
							num2 = 12;
							continue;
						case 16:
							goto IL_018C;
						case 17:
							if (true)
							{
							}
							if (spr_u216E != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_00D0;
						case 18:
						{
							int num4 = A_0;
							int num5 = A_0 + A_1;
							num2 = 9;
							continue;
						}
						}
						break;
						IL_008F:
						num2 = 4;
						continue;
						IL_00D0:
						this.ᜐ[num] = spr_u216E;
						this.ᜐ[num7] = null;
						num--;
						num2 = 3;
						continue;
						IL_0191:
						num2 = 11;
						continue;
						IL_0244:
						num2 = 14;
						continue;
						IL_018C:
						goto IL_008F;
					}
				}
				return;
			}
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x0003FAF8 File Offset: 0x0003EAF8
		private new void ᜀ(int A_0, int A_1, InsertOptionsType A_2)
		{
			for (;;)
			{
				IL_0000:
				switch (0)
				{
				default:
					for (;;)
					{
						base.ParseData();
						spr\u216E spr_u216E = null;
						int num = A_0;
						int num2 = 3;
						for (;;)
						{
							switch (num2)
							{
							case 0:
							{
								if (num > this.m_book.MaxColumnCount - A_1)
								{
									num2 = 7;
									continue;
								}
								int num3 = num + A_1;
								spr_u216E = this.ᜐ[num3];
								if (true)
								{
								}
								num2 = 9;
								continue;
							}
							case 1:
								return;
							case 2:
								goto IL_009E;
							case 3:
								goto IL_0141;
							case 4:
								goto IL_0141;
							case 5:
							{
								spr\u216E spr_u216E2 = spr_u216E;
								int maxColumnCount;
								ushort num4;
								spr_u216E.ᜀ(num4 = (ushort)(maxColumnCount - 1));
								spr_u216E2.ᜄ(num4);
								num2 = 1;
								continue;
							}
							case 6:
								if (spr_u216E != null)
								{
									num2 = 5;
									continue;
								}
								return;
							case 7:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0000;
								default:
								{
									if (false)
									{
									}
									int maxColumnCount = this.m_book.MaxColumnCount;
									spr_u216E = (spr\u216E)spr\u1CD3.ᜀ(this.ᜐ[maxColumnCount - 1]);
									this.ᜐ[maxColumnCount] = spr_u216E;
									num2 = 6;
									continue;
								}
								}
								break;
							case 8:
							{
								spr\u216E spr_u216E3 = spr_u216E;
								ushort num5;
								spr_u216E.ᜀ(num5 = (ushort)(num - 1));
								spr_u216E3.ᜄ(num5);
								num2 = 2;
								continue;
							}
							case 9:
								if (spr_u216E != null)
								{
									num2 = 8;
									continue;
								}
								goto IL_009E;
							}
							break;
							IL_009E:
							this.ᜐ[num] = spr_u216E;
							num++;
							num2 = 4;
							continue;
							IL_0141:
							num2 = 0;
						}
					}
					break;
				}
			}
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x0003FC94 File Offset: 0x0003EC94
		private new void ᜀ(ref int A_0, ref int A_1, ref int A_2, ref int A_3)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_01FE:
				A_2--;
				num = 9;
				break;
			default:
				if (false)
				{
				}
				num = 19;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_3 < A_1)
					{
						num = 16;
						continue;
					}
					num = 14;
					continue;
				case 1:
					num = 10;
					continue;
				case 2:
					num = 8;
					continue;
				case 3:
					if (this.ᜂ(A_1))
					{
						num = 20;
						continue;
					}
					goto IL_01B9;
				case 4:
					if (A_2 < A_0)
					{
						num = 2;
						continue;
					}
					num = 22;
					continue;
				case 5:
					goto IL_01FE;
				case 6:
					if (A_0 > A_2)
					{
						num = 23;
						continue;
					}
					num = 11;
					continue;
				case 7:
					goto IL_00F6;
				case 8:
					goto IL_00AF;
				case 9:
					goto IL_0165;
				case 10:
					goto IL_01B9;
				case 11:
					if (this.ᜃ(A_0))
					{
						num = 24;
						continue;
					}
					goto IL_0165;
				case 12:
					goto IL_00AF;
				case 13:
					goto IL_0165;
				case 14:
					if (!this.ᜂ(A_3))
					{
						num = 17;
						continue;
					}
					A_3--;
					num = 21;
					continue;
				case 15:
					num = 7;
					continue;
				case 16:
					goto IL_01D6;
				case 17:
					return;
				case 18:
					if (A_1 > A_3)
					{
						num = 1;
						continue;
					}
					num = 3;
					continue;
				case 20:
					A_1++;
					num = 12;
					continue;
				case 21:
					goto IL_01B9;
				case 22:
					if (this.ᜃ(A_2))
					{
						num = 5;
						continue;
					}
					goto IL_00AF;
				case 23:
					num = 13;
					continue;
				case 24:
					A_0++;
					num = 25;
					continue;
				case 25:
					goto IL_00F6;
				}
				if (!this.ᜯ)
				{
					num = 15;
					continue;
				}
				goto IL_0262;
				IL_00AF:
				num = 18;
				continue;
				IL_00F6:
				num = 6;
				continue;
				IL_0165:
				num = 4;
				continue;
				IL_01B9:
				num = 0;
			}
			return;
			IL_01D6:
			IL_0262:
			if (true)
			{
			}
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x0003FF0C File Offset: 0x0003EF0C
		private new bool ᜃ(int A_0)
		{
			bool flag;
			for (;;)
			{
				flag = true;
				int num = this.m_iFirstColumn;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (num > this.m_iLastColumn)
						{
							num2 = 4;
							continue;
						}
						num2 = 5;
						continue;
					case 1:
						if (true)
						{
						}
						goto IL_0095;
					case 2:
						flag = false;
						num2 = 6;
						continue;
					case 3:
						goto IL_0095;
					case 4:
						return flag;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							if (this.GetCellType(A_0, num, false) != XlsWorksheet.TRangeValueType.Blank)
							{
								num2 = 2;
								continue;
							}
							num++;
							num2 = 1;
							continue;
						}
						break;
					case 6:
						return flag;
					}
					break;
					IL_0095:
					num2 = 0;
				}
			}
			return flag;
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x0003FFDC File Offset: 0x0003EFDC
		private new bool ᜂ(int A_0)
		{
			bool flag;
			for (;;)
			{
				if (true)
				{
				}
				flag = true;
				int num = this.m_iFirstRow;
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
							continue;
						default:
							if (false)
							{
							}
							if (this.GetCellType(num, A_0, false) != XlsWorksheet.TRangeValueType.Blank)
							{
								num2 = 2;
								continue;
							}
							num++;
							num2 = 3;
							continue;
						}
						break;
					case 1:
						goto IL_0095;
					case 2:
						flag = false;
						num2 = 6;
						continue;
					case 3:
						goto IL_0095;
					case 4:
						if (num > this.m_iLastRow)
						{
							num2 = 5;
							continue;
						}
						num2 = 0;
						continue;
					case 5:
						return flag;
					case 6:
						return flag;
					}
					break;
					IL_0095:
					num2 = 4;
				}
			}
			return flag;
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x000400AC File Offset: 0x0003F0AC
		private new void ᜀ(int A_0, int A_1, int A_2, int A_3)
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					this.ᜎ.Dispose();
					num = 6;
					continue;
				case 2:
					num = 4;
					continue;
				case 3:
					if (this.ᜎ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0167;
				case 4:
					if (this.ᜎ.LastColumn != A_3)
					{
						goto IL_0101;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00F4;
					default:
						if (false)
						{
						}
						num = 8;
						continue;
					}
					break;
				case 5:
					if (this.ᜎ.FirstRow == A_0)
					{
						num = 2;
						continue;
					}
					goto IL_0101;
				case 6:
					goto IL_00D6;
				case 7:
					if (this.ᜎ.FirstColumn == A_1)
					{
						goto IL_00F4;
					}
					goto IL_0101;
				case 8:
					num = 9;
					continue;
				case 9:
					if (this.ᜎ.LastRow == A_2)
					{
						num = 10;
						continue;
					}
					goto IL_0101;
				case 10:
					goto IL_0098;
				case 11:
					num = 7;
					continue;
				case 12:
					num = 5;
					continue;
				}
				if (this.ᜎ != null)
				{
					if (true)
					{
					}
					num = 11;
					continue;
				}
				goto IL_0101;
				IL_00F4:
				num = 12;
				continue;
				IL_0101:
				num = 3;
			}
			IL_0098:
			this.ᜎ.ResetCells();
			return;
			IL_00D6:
			IL_0167:
			this.ᜎ = base.AppImplementation.ᜀ(this, A_1, A_0, A_3, A_2);
		}

		/// <summary>
		/// Copies worksheet into the clipboard.
		/// </summary>
		// Token: 0x06000692 RID: 1682 RVA: 0x00040238 File Offset: 0x0003F238
		public void CopyToClipboard()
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
			base.ParseData();
			this.m_book.CopyToClipboard(this);
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x00040288 File Offset: 0x0003F288
		public void ReparseFormula()
		{
			switch (0)
			{
			default:
				for (;;)
				{
					XlsRange xlsRange = (XlsRange)this.AllocatedRange;
					List<CellRange> list = xlsRange.CellsList;
					int i = 0;
					int count = list.Count;
					int num = 3;
					for (;;)
					{
						IL_0010:
						switch (num)
						{
						case 0:
							goto IL_0056;
						case 1:
							return;
						case 2:
							while (i < count)
							{
								XlsRange xlsRange2 = list[i];
								xlsRange2.ReparseFormulaString();
								i++;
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
									goto IL_0010;
								}
							}
							num = 1;
							continue;
						case 3:
							if (true)
							{
							}
							goto IL_0056;
						}
						break;
						IL_0056:
						num = 2;
					}
				}
				return;
			}
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x0004034C File Offset: 0x0003F34C
		internal new bool ᜀ(XlsRange A_0)
		{
			switch (0)
			{
			default:
			{
				bool flag;
				for (;;)
				{
					IL_0047:
					flag = false;
					int num = A_0.Column - 1;
					int num2 = A_0.LastColumn - 1;
					int num3 = A_0.Row - 1;
					int lastRow = A_0.LastRow;
					for (;;)
					{
						int num4 = 8;
						for (;;)
						{
							switch (num4)
							{
							case 0:
								goto IL_0167;
							case 1:
							{
								int num5;
								if (num5 <= num2)
								{
									num4 = 3;
									continue;
								}
								goto IL_0167;
							}
							case 2:
							{
								sprᱧ sprᱧ;
								if (sprᱧ != null)
								{
									num4 = 6;
									continue;
								}
								goto IL_0167;
							}
							case 3:
							{
								flag = true;
								int num5;
								sprᱧ sprᱧ;
								sprᱧ.ᜁ(num5 + 1, num2, base.AppImplementation.ᜨ());
								num4 = 4;
								continue;
							}
							case 4:
								goto IL_0167;
							case 5:
							{
								if (!flag)
								{
									num4 = 9;
									continue;
								}
								sprᱧ sprᱧ;
								sprᱧ.ᜁ(num, num2, base.AppImplementation.ᜨ());
								num4 = 0;
								continue;
							}
							case 6:
								num4 = 5;
								continue;
							case 7:
								goto IL_00F0;
							case 8:
								goto IL_00F0;
							case 9:
							{
								sprᱧ sprᱧ;
								int num5 = sprᱧ.ᜉ(num, num2);
								num4 = 1;
								continue;
							}
							case 10:
							{
								if (num3 >= lastRow)
								{
									num4 = 11;
									continue;
								}
								sprᱧ sprᱧ = this.ᜏ.Table.ᜄ().ᜁ(num3);
								num4 = 2;
								continue;
							}
							case 11:
								goto IL_010D;
							}
							goto IL_0047;
							IL_00F0:
							num4 = 10;
							continue;
							IL_0167:
							num3++;
							if (true)
							{
							}
							num4 = 7;
						}
						IL_010D:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0123;
						}
					}
				}
				IL_0123:
				if (false)
				{
				}
				return flag;
			}
			}
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x0004050C File Offset: 0x0003F50C
		protected override SheetProtectionType PrepareProtectionOptions(SheetProtectionType options)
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
			return options &= ~SheetProtectionType.Content;
		}

		/// <summary>
		/// Gets the height of a specified row. 
		/// </summary>
		/// <param name="row">Row index.</param>
		/// <returns>Height of row</returns>
		// Token: 0x06000696 RID: 1686 RVA: 0x00040554 File Offset: 0x0003F554
		public double GetRowHeight(int row)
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
			return this.InnerGetRowHeight(row, true);
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x00040598 File Offset: 0x0003F598
		internal new void ᜀ(sprἛ A_0, IDecryptor A_1)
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
			base.ᜀ(A_0, ExcelParseOptions.Default, false, null, A_1);
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x000405E0 File Offset: 0x0003F5E0
		protected override void PrepareVariables(ExcelParseOptions options, bool bSkipParsing)
		{
			for (;;)
			{
				if (true)
				{
				}
				base.PrepareVariables(options, bSkipParsing);
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜩ != null)
						{
							num = 5;
							continue;
						}
						goto IL_009B;
					case 1:
						goto IL_005F;
					case 2:
						goto IL_005D;
					case 3:
						this.\u171B.Clear();
						num = 1;
						continue;
					case 4:
						if (this.\u171B != null)
						{
							num = 3;
							continue;
						}
						goto IL_005F;
					case 5:
						this.ᜩ.Clear();
						num = 2;
						continue;
					}
					break;
					IL_005F:
					num = 0;
				}
			}
			IL_005D:
			IL_009B:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_005D;
			default:
				if (false)
				{
				}
				this.ᜧ = -1;
				this.ᜦ = -1;
				this.ᜤ = -1;
				this.ᜥ = -1;
				return;
			}
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x000406C0 File Offset: 0x0003F6C0
		internal override void ParseRecord(BiffRecordRaw raw, bool bIgnoreStyles, Dictionary<int, int> hashNewXFormatIndexes)
		{
			switch (0)
			{
			default:
			{
				int num = 1;
				sprᱎ sprᱎ;
				for (;;)
				{
					TBIFFRecord typeCode;
					spr\u23A5 spr_u23A;
					switch (num)
					{
					case 0:
						goto IL_02F2;
					case 2:
						goto IL_0B5B;
					case 3:
						goto IL_029E;
					case 4:
						goto IL_0AB1;
					case 5:
						num = 92;
						continue;
					case 6:
						num = 77;
						continue;
					case 7:
						return;
					case 8:
						if (bIgnoreStyles)
						{
							num = 46;
							continue;
						}
						goto IL_07C3;
					case 9:
						num = 32;
						continue;
					case 10:
						goto IL_061D;
					case 11:
						num = 99;
						continue;
					case 12:
						if (UtilityMethods.ᜀ(XlsWorksheet.ᜍ, raw.TypeCode) >= 0)
						{
							num = 69;
							continue;
						}
						goto IL_068E;
					case 13:
						switch (typeCode)
						{
						case (TBIFFRecord)2161:
						case (TBIFFRecord)2162:
							goto IL_0B86;
						default:
							num = 9;
							continue;
						}
						break;
					case 14:
						num = 60;
						continue;
					case 15:
						if (sprᱎ.ᜁ() != 8)
						{
							num = 0;
							continue;
						}
						return;
					case 16:
						num = 43;
						continue;
					case 17:
						if (!this.KeepRecord)
						{
							if (true)
							{
							}
							num = 98;
							continue;
						}
						goto IL_05F9;
					case 18:
						goto IL_05F9;
					case 19:
						num = 13;
						continue;
					case 20:
						if (!this.KeepRecord)
						{
							num = 67;
							continue;
						}
						goto IL_07F4;
					case 21:
						num = 81;
						continue;
					case 22:
						if (typeCode != TBIFFRecord.Sort)
						{
							num = 56;
							continue;
						}
						goto IL_073C;
					case 23:
						this.KeepRecord = true;
						this.ᜎ.Add(raw);
						num = 28;
						continue;
					case 24:
						goto IL_07C3;
					case 25:
						if (!base.IsSkipParsing)
						{
							num = 41;
							continue;
						}
						return;
					case 26:
						return;
					case 27:
						num = 57;
						continue;
					case 28:
						goto IL_027A;
					case 29:
						if (typeCode != TBIFFRecord.HLink)
						{
							num = 66;
							continue;
						}
						num = 30;
						continue;
					case 30:
						if (!this.KeepRecord)
						{
							num = 34;
							continue;
						}
						goto IL_045C;
					case 31:
						if (typeCode != TBIFFRecord.DCON)
						{
							num = 6;
							continue;
						}
						goto IL_05AA;
					case 32:
						switch (typeCode)
						{
						case (TBIFFRecord)2167:
							goto IL_0B86;
						case TBIFFRecord.Feature12:
							goto IL_08F7;
						default:
							num = 42;
							continue;
						}
						break;
					case 33:
						if (typeCode != TBIFFRecord.MergeCells)
						{
							num = 40;
							continue;
						}
						goto IL_077A;
					case 34:
						this.KeepRecord = true;
						this.ᜎ.Add(raw);
						num = 62;
						continue;
					case 35:
						if (typeCode != TBIFFRecord.RangeProtection)
						{
							num = 19;
							continue;
						}
						goto IL_03E8;
					case 36:
						num = 33;
						continue;
					case 37:
						if (this.ᜤ < 0)
						{
							num = 82;
							continue;
						}
						return;
					case 38:
						goto IL_0826;
					case 39:
						goto IL_07F4;
					case 40:
						return;
					case 41:
						num = 12;
						continue;
					case 42:
						return;
					case 43:
						if (typeCode != TBIFFRecord.CustomProperty)
						{
							num = 11;
							continue;
						}
						num = 17;
						continue;
					case 44:
					{
						spr᱒ spr᱒ = (spr᱒)raw;
						this.ᜁ(spr᱒);
						num = 55;
						continue;
					}
					case 45:
						if (!this.KeepRecord)
						{
							num = 4;
							continue;
						}
						goto IL_03F5;
					case 46:
						spr_u23A.ᜀ((ushort)this.ᜀ((int)spr_u23A.ᜆ(), hashNewXFormatIndexes));
						num = 24;
						continue;
					case 47:
						num = 63;
						continue;
					case 48:
						if (this.ᜨ < 0)
						{
							num = 10;
							continue;
						}
						return;
					case 49:
						if (typeCode <= TBIFFRecord.MergeCells)
						{
							num = 50;
							continue;
						}
						num = 80;
						continue;
					case 50:
						num = 87;
						continue;
					case 51:
						return;
					case 52:
						if (typeCode != TBIFFRecord.Row)
						{
							num = 5;
							continue;
						}
						goto IL_07B5;
					case 53:
						return;
					case 54:
						switch (typeCode)
						{
						case TBIFFRecord.Note:
							goto IL_0320;
						case TBIFFRecord.Selection:
							goto IL_0448;
						default:
							num = 76;
							continue;
						}
						break;
					case 55:
						goto IL_0507;
					case 56:
						num = 95;
						continue;
					case 57:
						if (typeCode <= TBIFFRecord.Pane)
						{
							num = 74;
							continue;
						}
						num = 31;
						continue;
					case 58:
						this.\u1733 = new List<BiffRecordRaw>();
						num = 72;
						continue;
					case 59:
						if (spr_u23A != null)
						{
							num = 71;
							continue;
						}
						goto IL_07C3;
					case 60:
						if (raw.TypeCode == TBIFFRecord.Formula)
						{
							num = 44;
							continue;
						}
						goto IL_0507;
					case 61:
						if (typeCode != TBIFFRecord.Pane)
						{
							num = 51;
							continue;
						}
						goto IL_06DE;
					case 62:
						goto IL_045C;
					case 63:
						if (typeCode <= TBIFFRecord.DVal)
						{
							num = 97;
							continue;
						}
						num = 29;
						continue;
					case 64:
						num = 22;
						continue;
					case 65:
						if (typeCode != TBIFFRecord.Qsi)
						{
							num = 96;
							continue;
						}
						goto IL_08F7;
					case 66:
						num = 52;
						continue;
					case 67:
						this.KeepRecord = true;
						this.ᜎ.Add(raw);
						num = 39;
						continue;
					case 68:
						return;
					case 69:
						this.AutoFilterRecords.Add(raw);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0AB1;
						default:
							if (false)
							{
							}
							num = 88;
							continue;
						}
						break;
					case 70:
						return;
					case 71:
						num = 8;
						continue;
					case 72:
						goto IL_0B43;
					case 73:
						if (this.ᜧ < 0)
						{
							num = 38;
							continue;
						}
						return;
					case 74:
						num = 54;
						continue;
					case 75:
						goto IL_0480;
					case 76:
						num = 61;
						continue;
					case 77:
						if (typeCode != TBIFFRecord.DefaultColWidth)
						{
							num = 21;
							continue;
						}
						sprᱎ = (sprᱎ)raw;
						num = 15;
						continue;
					case 78:
						if (this.ᜦ < 0)
						{
							num = 3;
							continue;
						}
						return;
					case 79:
						goto IL_03F5;
					case 80:
						if (typeCode <= TBIFFRecord.Index)
						{
							num = 47;
							continue;
						}
						num = 84;
						continue;
					case 81:
						if (typeCode != TBIFFRecord.ColumnInfo)
						{
							num = 70;
							continue;
						}
						goto IL_01FC;
					case 82:
						goto IL_0419;
					case 83:
						if (!this.KeepRecord)
						{
							num = 23;
							continue;
						}
						goto IL_027A;
					case 84:
						if (typeCode <= TBIFFRecord.Qsif)
						{
							num = 16;
							continue;
						}
						num = 35;
						continue;
					case 85:
						if (typeCode != TBIFFRecord.ExternalSourceInfo)
						{
							num = 36;
							continue;
						}
						goto IL_08F7;
					case 86:
						if (this.\u1733 == null)
						{
							num = 58;
							continue;
						}
						goto IL_0B43;
					case 87:
						if (typeCode <= TBIFFRecord.ColumnInfo)
						{
							num = 27;
							continue;
						}
						num = 91;
						continue;
					case 88:
						goto IL_068E;
					case 89:
						if (typeCode != TBIFFRecord.PivotString)
						{
							num = 93;
							continue;
						}
						goto IL_08F7;
					case 90:
						switch (typeCode)
						{
						case TBIFFRecord.CondFMT:
							num = 83;
							continue;
						case TBIFFRecord.CF:
							return;
						case TBIFFRecord.DVal:
							num = 20;
							continue;
						default:
							num = 7;
							continue;
						}
						break;
					case 91:
						if (typeCode <= TBIFFRecord.PivotViewDefinition)
						{
							num = 64;
							continue;
						}
						num = 89;
						continue;
					case 92:
						if (typeCode != TBIFFRecord.Index)
						{
							num = 26;
							continue;
						}
						goto IL_09A8;
					case 93:
						num = 85;
						continue;
					case 94:
						if (this.ᜥ < 0)
						{
							num = 75;
							continue;
						}
						return;
					case 95:
						if (typeCode != TBIFFRecord.PivotViewDefinition)
						{
							num = 68;
							continue;
						}
						num = 45;
						continue;
					case 96:
						num = 90;
						continue;
					case 97:
						num = 65;
						continue;
					case 98:
						this.KeepRecord = true;
						this.ᜎ.Add(raw);
						num = 18;
						continue;
					case 99:
						switch (typeCode)
						{
						case TBIFFRecord.QsiSXTag:
						case TBIFFRecord.DBQueryExt:
						case TBIFFRecord.Qsir:
						case TBIFFRecord.Qsif:
							goto IL_08F7;
						case (TBIFFRecord)2052:
						case (TBIFFRecord)2053:
							return;
						default:
							num = 53;
							continue;
						}
						break;
					}
					if (this.m_book.HasDuplicatedNames)
					{
						num = 14;
						continue;
					}
					goto IL_0507;
					IL_027A:
					num = 78;
					continue;
					IL_03F5:
					num = 37;
					continue;
					IL_045C:
					num = 94;
					continue;
					IL_0507:
					num = 25;
					continue;
					IL_05F9:
					num = 48;
					continue;
					IL_068E:
					spr_u23A = raw as spr\u23A5;
					num = 59;
					continue;
					IL_07C3:
					typeCode = raw.TypeCode;
					num = 49;
					continue;
					IL_07F4:
					spr\u22CB spr_u22CB = (spr\u22CB)raw;
					spr_u22CB.ᜁ(false);
					num = 73;
					continue;
					IL_0AB1:
					this.KeepRecord = true;
					this.ᜎ.Add(raw);
					num = 79;
					continue;
					IL_0B43:
					this.\u1733.Add(raw);
					num = 2;
					continue;
					IL_0B86:
					num = 86;
				}
				IL_01FC:
				this.ᜀ((spr\u216E)raw, bIgnoreStyles);
				return;
				IL_029E:
				this.ᜦ = this.ᜎ.Count - 1;
				return;
				IL_02F2:
				this.\u1713 = this.m_book.WidthToFileWidth((double)sprᱎ.ᜁ());
				return;
				IL_0320:
				this.ᜀ(raw as spr\u2114);
				return;
				IL_03E8:
				this.ᜀ((spr\u1A5D)raw);
				return;
				IL_0419:
				this.ᜤ = this.ᜎ.Count - 1;
				return;
				IL_0448:
				this.\u1716.Add((spr\u21A4)raw);
				return;
				IL_0480:
				this.ᜥ = this.ᜎ.Count - 1;
				return;
				IL_05AA:
				this.DConRecords.Add(raw);
				return;
				IL_061D:
				this.ᜨ = this.ᜎ.Count - 1;
				return;
				IL_06DE:
				this.\u1717 = (spr\u2408)raw;
				return;
				IL_073C:
				this.SortRecords.Add(raw);
				return;
				IL_077A:
				this.MergeCells.ᜀ((spr\u25A6)raw);
				return;
				IL_07B5:
				this.ᜀ((spr\u20BA)raw, bIgnoreStyles);
				return;
				IL_0826:
				this.ᜧ = this.ᜎ.Count - 1;
				return;
				IL_08F7:
				this.PreserveExternalConnection.Add(raw);
				return;
				IL_09A8:
				this.ᜭ = (spr\u218B)raw;
				return;
				IL_0B5B:
				return;
			}
			}
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x00041278 File Offset: 0x00040278
		private new void ᜀ(spr\u1A5D A_0)
		{
			int num = 15;
			int num2 = 0;
			for (;;)
			{
				spr\u1F7E spr_u1F7E;
				switch (num2)
				{
				case 1:
					goto IL_0043;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_003B;
					default:
						if (false)
						{
						}
						this.ᜮ = new spr\u2622(base.AppImplementation, this);
						if (true)
						{
						}
						num2 = 5;
						continue;
					}
					break;
				case 3:
					if (this.ᜮ == null)
					{
						num2 = 2;
						continue;
					}
					goto IL_00E9;
				case 4:
					if (spr_u1F7E == null)
					{
						num2 = 6;
						continue;
					}
					num2 = 3;
					continue;
				case 5:
					goto IL_00C2;
				case 6:
					return;
				}
				goto IL_0035;
				IL_003B:
				num2 = 1;
				continue;
				IL_0035:
				if (A_0 == null)
				{
					goto IL_003B;
				}
				spr_u1F7E = A_0.ᜂ();
				num2 = 4;
			}
			IL_0043:
			throw new ArgumentNullException(RecordTableEnumerator.b("㝄≆⩈⑊㽌⭎", num));
			IL_00C2:
			IL_00E9:
			this.ᜮ.ᜀ(A_0.ᜂ());
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x00041380 File Offset: 0x00040380
		private void ᜁ(spr᱒ A_0)
		{
			int num = 8;
			switch (0)
			{
			default:
			{
				int num2 = 5;
				for (;;)
				{
					int num5;
					int num6;
					Ptg[] array;
					switch (num2)
					{
					case 0:
					{
						Ptg ptg;
						spr\u1B76 spr_u1B = (spr\u1B76)ptg;
						int num3 = (int)spr_u1B.ᜃ();
						int num4 = (int)spr_u1B.ᜂ();
						num2 = 10;
						continue;
					}
					case 1:
						goto IL_0064;
					case 2:
						goto IL_0127;
					case 3:
					{
						if (num5 >= num6)
						{
							num2 = 4;
							continue;
						}
						Ptg ptg = array[num5];
						if (true)
						{
						}
						num2 = 8;
						continue;
					}
					case 4:
						return;
					case 6:
						goto IL_0127;
					case 7:
						goto IL_0159;
					case 8:
					{
						Ptg ptg;
						if (FormulaUtil.ᜀ(FormulaUtil.\u171C, ptg.TokenCode) != -1)
						{
							num2 = 0;
							continue;
						}
						goto IL_0159;
					}
					case 9:
					{
						int num3;
						XlsExternWorkbook xlsExternWorkbook = this.m_book.ExternWorkbooks[num3];
						spr\u1B76 spr_u1B;
						int num4;
						spr_u1B.ᜀ((ushort)(xlsExternWorkbook.GetNewIndex(num4 - 1) + 1));
						num2 = 7;
						continue;
					}
					case 10:
					{
						int num3;
						if (!this.m_book.IsLocalReference(num3))
						{
							num2 = 9;
							continue;
						}
						goto IL_0159;
					}
					}
					if (A_0 == null)
					{
						num2 = 1;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0159;
					}
					if (false)
					{
					}
					array = A_0.ᜑ();
					num5 = 0;
					num6 = array.Length;
					num2 = 2;
					continue;
					IL_0127:
					num2 = 3;
					continue;
					IL_0159:
					num5++;
					num2 = 6;
				}
				IL_0064:
				throw new ArgumentNullException(RecordTableEnumerator.b("堽⼿ぁ⥃㍅⑇⭉", num));
			}
			}
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x00041534 File Offset: 0x00040534
		private new int ᜀ(int A_0, Dictionary<int, int> A_1)
		{
			int num = 19;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				if (A_1 != null)
				{
					if (true)
					{
					}
					sprỶ sprỶ = this.m_book.InnerExtFormatRecords[A_0];
					int num2 = (int)sprỶ.ᜂ();
					return A_1[num2];
				}
				break;
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("ⅈ⩊㹌❎ὐ㙒≔བ\u1f58㑚⽜㉞`ᝢⱤ०൨\u0e6aᕬ੮ɰ", num));
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x000415B4 File Offset: 0x000405B4
		internal new void ᜀ(TextReader A_0, string A_1, int A_2, int A_3, bool A_4)
		{
			int num = 14;
			switch (0)
			{
			default:
			{
				int num2 = 10;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						bool flag;
						if (flag)
						{
							num2 = 11;
							continue;
						}
						goto IL_0210;
					}
					case 1:
						goto IL_0279;
					case 2:
						goto IL_0210;
					case 3:
					{
						string text;
						if (text.Length > 0)
						{
							num2 = 13;
							continue;
						}
						goto IL_012D;
					}
					case 4:
						goto IL_012D;
					case 5:
					{
						if (A_1 == null)
						{
							num2 = 17;
							continue;
						}
						int length = A_1.Length;
						num2 = 7;
						continue;
					}
					case 6:
						goto IL_01DD;
					case 7:
					{
						int length;
						if (length == 0)
						{
							num2 = 6;
							continue;
						}
						int num3 = A_2;
						StringBuilder stringBuilder = new StringBuilder();
						int num4 = A_3;
						num2 = 1;
						continue;
					}
					case 8:
					{
						int num3;
						num3++;
						int num4 = A_3;
						num2 = 9;
						continue;
					}
					case 9:
						goto IL_014E;
					case 11:
					{
						string text = text.Remove(text.Length - 1);
						num2 = 2;
						continue;
					}
					case 12:
						goto IL_014E;
					case 13:
					{
						string text;
						int num3;
						int num4;
						this.ᜀ(this.AllocatedRange[num3, num4], text, A_1, 0);
						num2 = 4;
						continue;
					}
					case 14:
						goto IL_0084;
					case 15:
					{
						if (A_0.Peek() < 0)
						{
							num2 = 18;
							continue;
						}
						StringBuilder stringBuilder;
						string text = XlsWorksheet.ᜀ(A_0, A_1, stringBuilder, A_4);
						bool flag = text.EndsWith(RecordTableEnumerator.b("乃", num));
						num2 = 0;
						continue;
					}
					case 16:
					{
						bool flag;
						if (flag)
						{
							num2 = 8;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0279;
						default:
						{
							if (false)
							{
							}
							int num4;
							num4++;
							num2 = 12;
							continue;
						}
						}
						break;
					}
					case 17:
						goto IL_0123;
					case 18:
						return;
					}
					if (A_0 == null)
					{
						num2 = 14;
						continue;
					}
					num2 = 5;
					continue;
					IL_012D:
					num2 = 16;
					continue;
					IL_014E:
					num2 = 15;
					continue;
					IL_0279:
					goto IL_014E;
					IL_0210:
					num2 = 3;
				}
				IL_0084:
				throw new ArgumentNullException(RecordTableEnumerator.b("㝃㉅㩇⽉ⵋ⍍я㵑\u0653㍕㥗㹙", num));
				IL_0123:
				if (true)
				{
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("㝃⍅㡇⭉㹋⽍\u244f㵑♓", num));
				IL_01DD:
				throw new ArgumentException(RecordTableEnumerator.b("㝃⍅㡇⭉㹋⽍\u244f㵑♓", num));
			}
			}
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x00041840 File Offset: 0x00040840
		private new static string ᜀ(TextReader A_0, string A_1, StringBuilder A_2, bool A_3)
		{
			for (;;)
			{
				A_2.Length = 0;
				int num = 12;
				for (;;)
				{
					int num2;
					switch (num)
					{
					case 0:
					{
						char c;
						if (c != '\r')
						{
							goto IL_0096;
						}
						goto IL_00FE;
					}
					case 1:
						goto IL_00FE;
					case 2:
					{
						char c;
						A_2.Append(c);
						XlsWorksheet.ᜀ(A_0, c, A_2, A_1, A_3);
						num = 1;
						continue;
					}
					case 3:
						num = 10;
						continue;
					case 4:
					{
						char c;
						if (c == '"')
						{
							num = 2;
							continue;
						}
						num = 0;
						continue;
					}
					case 5:
					{
						char c;
						A_2.Append(c);
						num = 11;
						continue;
					}
					case 6:
						if (num2 >= 0)
						{
							num = 8;
							continue;
						}
						goto IL_0155;
					case 7:
						goto IL_00FC;
					case 8:
					{
						if (true)
						{
						}
						char c = (char)num2;
						num = 4;
						continue;
					}
					case 9:
						if (XlsWorksheet.ᜀ(A_2, A_1))
						{
							num = 7;
							continue;
						}
						goto IL_00FE;
					case 10:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0096;
						default:
						{
							if (false)
							{
							}
							char c;
							if (c == '\n')
							{
								num = 5;
								continue;
							}
							A_2.Append(c);
							num = 9;
							continue;
						}
						}
						break;
					case 11:
						goto IL_0134;
					case 12:
						goto IL_00FE;
					}
					break;
					IL_0096:
					num = 3;
					continue;
					IL_00FE:
					num2 = A_0.Read();
					num = 6;
				}
			}
			IL_00FC:
			IL_0134:
			IL_0155:
			return A_2.ToString();
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x000419A8 File Offset: 0x000409A8
		private new static bool ᜀ(StringBuilder A_0, string A_1)
		{
			int num = 1;
			switch (0)
			{
			default:
			{
				int num2 = 2;
				bool flag;
				for (;;)
				{
					int length;
					int length2;
					switch (num2)
					{
					case 0:
					{
						flag = true;
						int num3 = length - 1;
						int num4 = length2 - 1;
						num2 = 5;
						continue;
					}
					case 1:
						goto IL_00E1;
					case 3:
						if (length >= length2)
						{
							num2 = 0;
							continue;
						}
						return flag;
					case 4:
						flag = false;
						num2 = 9;
						continue;
					case 5:
						goto IL_00E1;
					case 6:
					{
						int num4;
						if (num4 < 0)
						{
							num2 = 8;
							continue;
						}
						num2 = 10;
						continue;
					}
					case 7:
						goto IL_0066;
					case 8:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							goto IL_011C;
						}
						break;
					case 9:
						goto IL_0080;
					case 10:
					{
						int num3;
						int num4;
						if (A_0[num3] != A_1[num4])
						{
							num2 = 4;
							continue;
						}
						num3--;
						num4--;
						num2 = 1;
						continue;
					}
					}
					if (string.IsNullOrEmpty(A_1))
					{
						num2 = 7;
						continue;
					}
					length = A_0.Length;
					length2 = A_1.Length;
					flag = false;
					num2 = 3;
					continue;
					IL_00E1:
					num2 = 6;
				}
				IL_0066:
				throw new ArgumentException(RecordTableEnumerator.b("䐶尸䬺尼䴾\u2040㝂⩄㕆", num));
				IL_0080:
				return flag;
				IL_011C:
				if (false)
				{
				}
				return flag;
			}
			}
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x00041B24 File Offset: 0x00040B24
		private new static void ᜀ(TextReader A_0, char A_1, StringBuilder A_2, string A_3, bool A_4)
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
				if (!A_4)
				{
					XlsWorksheet.ᜀ(A_0, A_1, A_2, A_3);
					return;
				}
				break;
			}
			XlsWorksheet.ᜀ(A_0, A_1, A_2);
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x00041B78 File Offset: 0x00040B78
		private new static void ᜀ(TextReader A_0, char A_1, StringBuilder A_2, string A_3)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					bool flag = true;
					int num = 14;
					for (;;)
					{
						char c2;
						int num2;
						switch (num)
						{
						case 0:
							num = 5;
							continue;
						case 1:
						{
							char c;
							if (c == '\n')
							{
								num = 4;
								continue;
							}
							goto IL_0131;
						}
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0151;
							default:
							{
								if (false)
								{
								}
								char c = (char)A_0.Peek();
								num = 12;
								continue;
							}
							}
							break;
						case 3:
							goto IL_0131;
						case 4:
							goto IL_0076;
						case 5:
						{
							if (true)
							{
							}
							char c;
							if (c != '\r')
							{
								num = 6;
								continue;
							}
							goto IL_0076;
						}
						case 6:
							goto IL_0151;
						case 7:
							num = 11;
							continue;
						case 8:
							if (flag)
							{
								num = 7;
								continue;
							}
							return;
						case 9:
							goto IL_0131;
						case 10:
							if (c2 == A_1)
							{
								num = 2;
								continue;
							}
							A_2.Append(c2);
							num = 3;
							continue;
						case 11:
							if (num2 <= 0)
							{
								num = 13;
								continue;
							}
							goto IL_00DD;
						case 12:
						{
							char c;
							if (c != Convert.ToChar(A_3))
							{
								num = 0;
								continue;
							}
							goto IL_0076;
						}
						case 13:
							return;
						case 14:
							goto IL_00DD;
						}
						break;
						IL_0076:
						flag = false;
						A_2.Append(c2);
						num = 9;
						continue;
						IL_00DD:
						num2 = A_0.Read();
						c2 = (char)num2;
						num = 10;
						continue;
						IL_0131:
						num = 8;
						continue;
						IL_0151:
						num = 1;
					}
				}
				return;
			}
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x00041D24 File Offset: 0x00040D24
		private new static void ᜀ(TextReader A_0, char A_1, StringBuilder A_2)
		{
			for (;;)
			{
				for (;;)
				{
					int num = A_0.Read();
					char c = (char)num;
					A_2.Append(c);
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (c != A_1)
							{
								num2 = 3;
								continue;
							}
							return;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_004A;
							default:
								if (true)
								{
								}
								if (false)
								{
								}
								if (num <= 0)
								{
									num2 = 2;
									continue;
								}
								break;
							}
							break;
						case 2:
							return;
						case 3:
							goto IL_004A;
						}
						break;
						IL_004A:
						num2 = 1;
					}
				}
			}
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x00041DB8 File Offset: 0x00040DB8
		private new static int ᜀ(string A_0, char A_1)
		{
			int num;
			for (;;)
			{
				if (true)
				{
				}
				num = 0;
				int num2 = A_0.Length - 1;
				int num3 = 1;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						num++;
						num3 = 5;
						continue;
					case 1:
						goto IL_00A5;
					case 2:
						if (A_0[num2] == A_1)
						{
							num3 = 0;
							continue;
						}
						goto IL_0041;
					case 3:
						if (num2 < 0)
						{
							num3 = 6;
							continue;
						}
						num3 = 2;
						continue;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0041;
						default:
							if (false)
							{
							}
							goto IL_00A5;
						}
						break;
					case 5:
						goto IL_0041;
					case 6:
						return num;
					}
					break;
					IL_0041:
					num2--;
					num3 = 4;
					continue;
					IL_00A5:
					num3 = 3;
				}
			}
			return num;
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x00041E88 File Offset: 0x00040E88
		protected internal override void ParseData(Dictionary<int, int> dictUpdatedSSTIndexes)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (!base.IsSkipParsing)
					{
						num = 4;
						continue;
					}
					goto IL_0278;
				case 2:
					num = 11;
					continue;
				case 3:
					if (this.ᜨ >= 0)
					{
						num = 18;
						continue;
					}
					goto IL_0278;
				case 4:
					goto IL_0225;
				case 5:
					if (this.ᜦ >= 0)
					{
						num = 2;
						continue;
					}
					goto IL_01DB;
				case 6:
					if (this.ᜧ >= 0)
					{
						num = 7;
						continue;
					}
					goto IL_01B4;
				case 7:
					num = 8;
					continue;
				case 8:
				{
					bool flag;
					if (!flag)
					{
						num = 15;
						continue;
					}
					goto IL_01B4;
				}
				case 9:
					num = 0;
					continue;
				case 10:
					goto IL_01DB;
				case 11:
				{
					bool flag;
					if (!flag)
					{
						num = 16;
						continue;
					}
					goto IL_01DB;
				}
				case 12:
					if (this.ᜠ == null)
					{
						num = 9;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0225;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						this.AttachEvents();
						this.ᜠ.ᜁ(this, dictUpdatedSSTIndexes);
						num = 19;
						continue;
					}
					break;
				case 13:
					goto IL_00FB;
				case 14:
				{
					if (base.IsParsing)
					{
						num = 20;
						continue;
					}
					base.IsParsing = true;
					bool flag = false;
					num = 12;
					continue;
				}
				case 15:
					this.ExtractDataValidation(this.ᜧ);
					num = 21;
					continue;
				case 16:
					this.ExtractConditionalFormats(this.ᜦ);
					num = 10;
					continue;
				case 17:
					num = 14;
					continue;
				case 18:
					this.ExtractCustomProperties(this.ᜨ);
					num = 13;
					continue;
				case 19:
					goto IL_0164;
				case 20:
					goto IL_0220;
				case 21:
					goto IL_01B4;
				}
				if (!base.IsParsed)
				{
					num = 17;
					continue;
				}
				return;
				IL_01B4:
				num = 3;
				continue;
				IL_01DB:
				num = 6;
				continue;
				IL_0225:
				int num2 = this.ExtractCalculationOptions();
				this.ᜂ();
				this.ExtractPageSetup(num2);
				this.ExtractPivotTables(this.ᜤ);
				this.ExtractHyperLinks(this.ᜥ);
				num = 5;
			}
			IL_00FB:
			IL_0164:
			goto IL_0278;
			IL_0220:
			return;
			IL_0278:
			base.IsSaved = true;
			base.IsParsed = true;
			base.IsParsing = false;
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x00042124 File Offset: 0x00041124
		private new void ᜂ()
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
			this.ᜏ.ReplaceSharedFormula();
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x0004216C File Offset: 0x0004116C
		internal new void ᜀ(spr\u216E A_0, bool A_1)
		{
			int num = 15;
			int num2 = 7;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					if (A_1)
					{
						num2 = 8;
						continue;
					}
					goto IL_0143;
				case 1:
					goto IL_0143;
				case 2:
					goto IL_005F;
				case 3:
					goto IL_00F6;
				case 4:
					if ((int)A_0.ᜀ() == this.m_book.MaxColumnCount)
					{
						num2 = 12;
						continue;
					}
					goto IL_012E;
				case 5:
					goto IL_00F6;
				case 6:
					if (A_0.ᜈ() != A_0.ᜀ())
					{
						if (true)
						{
						}
						num2 = 11;
						continue;
					}
					goto IL_01E5;
				case 8:
					A_0.ᜃ((ushort)this.m_book.DefaultXFIndex);
					num2 = 1;
					continue;
				case 9:
					goto IL_012E;
				case 10:
				{
					if (num3 > (int)A_0.ᜀ())
					{
						num2 = 13;
						continue;
					}
					int num4 = num3 + 1;
					spr\u216E spr_u216E = (spr\u216E)A_0.Clone();
					spr_u216E.ᜄ((ushort)num3);
					spr_u216E.ᜀ((ushort)num3);
					this.ᜐ[num4] = spr_u216E;
					num3++;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00F6;
					default:
						if (false)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				}
				case 11:
					num2 = 4;
					continue;
				case 12:
					this.\u173C = A_0.Clone() as spr\u216E;
					num2 = 9;
					continue;
				case 13:
					return;
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 0;
				continue;
				IL_00F6:
				num2 = 10;
				continue;
				IL_012E:
				num3 = (int)A_0.ᜈ();
				num2 = 5;
				continue;
				IL_0143:
				A_0.ᜅ((ushort)this.ᜈ((int)A_0.ᜉ()));
				A_0.ᜌ();
				num2 = 6;
			}
			IL_005F:
			throw new ArgumentNullException(RecordTableEnumerator.b("♄⡆╈㹊⁌ⅎᡐ㵒㍔㡖", num));
			IL_01E5:
			this.ᜐ[(int)(A_0.ᜈ() + 1)] = A_0;
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x00042370 File Offset: 0x00041370
		internal new void ᜀ(spr\u20BA A_0, bool A_1)
		{
			int num = 5;
			switch (0)
			{
			default:
			{
				sprᱧ sprᱧ;
				for (;;)
				{
					IL_0017:
					int num2 = 7;
					for (;;)
					{
						int num3;
						int num4;
						switch (num2)
						{
						case 0:
							goto IL_0294;
						case 1:
							goto IL_01BC;
						case 2:
							if (A_1)
							{
								num2 = 4;
								continue;
							}
							goto IL_01D9;
						case 3:
							if (this.FirstColumn == 2147483647)
							{
								num2 = 16;
								continue;
							}
							goto IL_0145;
						case 4:
							A_0.ᜃ((ushort)this.m_book.DefaultXFIndex);
							A_0.ᜅ(false);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0017;
							default:
								if (false)
								{
								}
								num2 = 14;
								continue;
							}
							break;
						case 5:
							goto IL_009A;
						case 6:
							goto IL_02C2;
						case 8:
						{
							spr\u192F spr_u192F = (spr\u192F)spr_u192F.\u1758();
							spr_u192F.ᜄ(num3);
							spr_u192F.ᜑ().ᜀ(sprỶ.TXFType.XF_STYLE);
							spr_u192F = this.m_book.InnerExtFormats.ᜁ(spr_u192F);
							sprᱧ.ᜀ((ushort)spr_u192F.ᜠ());
							num2 = 1;
							continue;
						}
						case 9:
							goto IL_02F0;
						case 10:
						{
							if (num3 > this.m_book.InnerExtFormats.Count)
							{
								num2 = 0;
								continue;
							}
							spr\u192F spr_u192F = this.m_book.InnerExtFormats.ᜁ(num3);
							num2 = 19;
							continue;
						}
						case 11:
							this.FirstRow = num4;
							num2 = 6;
							continue;
						case 12:
							if (base.LastColumn == 2147483647)
							{
								num2 = 13;
								continue;
							}
							goto IL_0262;
						case 13:
							base.LastColumn = 1;
							num2 = 21;
							continue;
						case 14:
							goto IL_01D9;
						case 15:
							if (true)
							{
							}
							this.LastRow = num4;
							num2 = 9;
							continue;
						case 16:
							this.FirstColumn = 1;
							num2 = 20;
							continue;
						case 17:
							if (num4 > this.LastRow)
							{
								num2 = 15;
								continue;
							}
							goto IL_02F0;
						case 18:
							if (num4 < this.FirstRow)
							{
								num2 = 11;
								continue;
							}
							goto IL_02C2;
						case 19:
						{
							spr\u192F spr_u192F;
							if (!spr_u192F.ᝇ())
							{
								num2 = 8;
								continue;
							}
							return;
						}
						case 20:
							goto IL_0145;
						case 21:
							goto IL_0262;
						}
						if (A_0 == null)
						{
							num2 = 5;
							continue;
						}
						num2 = 2;
						continue;
						IL_0145:
						num2 = 12;
						continue;
						IL_01D9:
						sprᱧ = sprᜑ.ᜀ(this, (int)A_0.ᜇ(), true);
						sprᱧ.ᜀ(A_0, base.AppImplementation.ᜈ());
						num4 = (int)(A_0.ᜇ() + 1);
						num2 = 18;
						continue;
						IL_0262:
						num3 = (int)sprᱧ.ᜇ();
						num2 = 10;
						continue;
						IL_02C2:
						num2 = 17;
						continue;
						IL_02F0:
						num2 = 3;
					}
				}
				IL_009A:
				throw new ArgumentNullException(RecordTableEnumerator.b("䤺刼䠾", num));
				IL_01BC:
				return;
				IL_0294:
				sprᱧ.ᜀ((ushort)this.m_book.DefaultXFIndex);
				return;
			}
			}
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x0004269C File Offset: 0x0004169C
		protected void ExtractHyperLinks(int iLinkIndex)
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
				if (iLinkIndex >= 0)
				{
					if (true)
					{
					}
					this.InnerHyperLinks.Clear();
					this.InnerHyperLinks.Parse(this.ᜎ, iLinkIndex);
					return;
				}
				break;
			}
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x000426FC File Offset: 0x000416FC
		protected int ExtractCalculationOptions()
		{
			int num;
			for (;;)
			{
				num = 0;
				int count = this.ᜎ.Count;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (true)
						{
						}
						if (num >= count)
						{
							num2 = 5;
							continue;
						}
						BiffRecordRaw biffRecordRaw = this.ᜎ[num];
						num2 = 1;
						continue;
					}
					case 1:
					{
						BiffRecordRaw biffRecordRaw;
						if (Array.IndexOf<TBIFFRecord>(sprỆ.ᜀ, biffRecordRaw.TypeCode) != -1)
						{
							num2 = 2;
							continue;
						}
						num++;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00BC;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					}
					case 2:
						goto IL_00BC;
					case 3:
						goto IL_00BE;
					case 4:
						goto IL_00BE;
					case 5:
						return 0;
					}
					break;
					IL_00BE:
					num2 = 0;
				}
			}
			IL_00BC:
			return this.m_book.InnerCalculation.ᜀ(this.ᜎ, num);
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x000427EC File Offset: 0x000417EC
		protected void ExtractPageSetup(int iStartIndex)
		{
			int num = 7;
			switch (0)
			{
			default:
			{
				int num2 = 3;
				int num3;
				for (;;)
				{
					int count;
					switch (num2)
					{
					case 0:
					{
						TBIFFRecord typeCode;
						if (typeCode != TBIFFRecord.PrintHeaders)
						{
							num2 = 8;
							continue;
						}
						goto IL_0063;
					}
					case 1:
						return;
					case 2:
						goto IL_00C4;
					case 4:
						goto IL_00C4;
					case 5:
						goto IL_005E;
					case 6:
						goto IL_009C;
					case 7:
					{
						TBIFFRecord typeCode;
						if (typeCode == TBIFFRecord.DefaultRowHeight)
						{
							num2 = 6;
							continue;
						}
						num3++;
						num2 = 4;
						continue;
					}
					case 8:
						num2 = 7;
						continue;
					case 9:
						if (num3 >= count)
						{
							num2 = 1;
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
							BiffRecordRaw biffRecordRaw = this.ᜎ[num3];
							TBIFFRecord typeCode = biffRecordRaw.TypeCode;
							num2 = 0;
							continue;
						}
						}
						break;
					}
					if (iStartIndex < 0)
					{
						num2 = 5;
						continue;
					}
					num3 = iStartIndex;
					count = this.ᜎ.Count;
					num2 = 2;
					continue;
					IL_00C4:
					if (true)
					{
					}
					num2 = 9;
				}
				IL_005E:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("丼䬾\u2040ㅂㅄๆ❈⽊⡌㝎", num));
				IL_0063:
				this.\u1712 = new PageSetup((spr\u2158)base.ReservedHandle, this, this.ᜎ, num3);
				return;
				IL_009C:
				goto IL_0063;
			}
			}
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x00042960 File Offset: 0x00041960
		protected void ExtractConditionalFormats(int iCondFmtPos)
		{
			int num = 0;
			switch (0)
			{
			default:
			{
				int num2 = 3;
				for (;;)
				{
					BiffRecordRaw biffRecordRaw;
					switch (num2)
					{
					case 0:
					{
						spr\u21C4 spr_u21C;
						List<spr\u206F> list;
						this.ᜀ(spr_u21C, list);
						num2 = 13;
						continue;
					}
					case 1:
						goto IL_01B7;
					case 2:
						if (true)
						{
						}
						goto IL_00B8;
					case 4:
					{
						spr\u21C4 spr_u21C;
						List<spr\u206F> list;
						this.ᜀ(spr_u21C, list);
						list.Clear();
						num2 = 2;
						continue;
					}
					case 5:
					{
						spr\u21C4 spr_u21C;
						if (spr_u21C != null)
						{
							num2 = 4;
							continue;
						}
						goto IL_00B8;
					}
					case 6:
					{
						bool flag = false;
						num2 = 14;
						continue;
					}
					case 7:
					{
						spr\u21C4 spr_u21C;
						if (spr_u21C != null)
						{
							num2 = 0;
							continue;
						}
						return;
					}
					case 8:
						goto IL_00A2;
					case 9:
						num2 = 7;
						continue;
					case 10:
						goto IL_01B7;
					case 11:
					{
						TBIFFRecord typeCode;
						switch (typeCode)
						{
						case TBIFFRecord.CondFMT:
							num2 = 5;
							continue;
						case TBIFFRecord.CF:
						{
							List<spr\u206F> list;
							list.Add((spr\u206F)biffRecordRaw);
							num2 = 15;
							continue;
						}
						default:
							num2 = 12;
							continue;
						}
						break;
					}
					case 12:
						num2 = 6;
						continue;
					case 13:
						return;
					case 14:
						goto IL_00A2;
					case 15:
						goto IL_00A2;
					case 16:
						goto IL_009D;
					case 17:
					{
						bool flag;
						if (!flag)
						{
							num2 = 9;
							continue;
						}
						biffRecordRaw = this.ᜎ[iCondFmtPos];
						TBIFFRecord typeCode = biffRecordRaw.TypeCode;
						num2 = 11;
						continue;
					}
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
					{
						IL_00B8:
						spr\u21C4 spr_u21C = (spr\u21C4)biffRecordRaw;
						num2 = 8;
						continue;
					}
					default:
					{
						if (false)
						{
						}
						if (iCondFmtPos < 0)
						{
							num2 = 16;
							continue;
						}
						bool flag = true;
						spr\u21C4 spr_u21C = null;
						List<spr\u206F> list = new List<spr\u206F>();
						num2 = 1;
						continue;
					}
					}
					IL_00A2:
					iCondFmtPos++;
					num2 = 10;
					continue;
					IL_01B7:
					num2 = 17;
				}
				IL_009D:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("張笷唹刻娽ؿ⽁ぃᙅ❇㥉", num));
			}
			}
		}

		// Token: 0x060006AC RID: 1708 RVA: 0x00042B9C File Offset: 0x00041B9C
		protected void ExtractDataValidation(int iDValPos)
		{
			int num = 0;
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
				if (iDValPos >= 0)
				{
					this.ᜟ = new XlsDataValidationTable(base.ReservedHandle, this, this.ᜎ, ref iDValPos);
					return;
				}
				break;
			}
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("張簷氹崻刽ဿⵁ㝃", num));
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x00042C14 File Offset: 0x00041C14
		protected void ExtractCustomProperties(int iCustomPropertyPos)
		{
			int num = 11;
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
				if (iCustomPropertyPos >= 0)
				{
					this.ᜫ = new spr\u256D(this.ᜎ, iCustomPropertyPos);
					return;
				}
				break;
			}
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⡀Bい㑆㵈⑊⁌\u1f4e⍐㱒╔㉖⭘⽚\u245cཞ\u0e60\u1062", num));
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x00042C84 File Offset: 0x00041C84
		private new void ᜀ(spr\u21C4 A_0, IList A_1)
		{
			int num = 16;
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
						break;
					default:
						if (false)
						{
						}
						if (A_1 != null)
						{
							goto IL_00A1;
						}
						break;
					}
					num2 = 1;
					continue;
				case 1:
					goto IL_0083;
				case 3:
					goto IL_0034;
				}
				if (A_0 == null)
				{
					num2 = 3;
				}
				else
				{
					num2 = 0;
				}
			}
			IL_0034:
			throw new ArgumentNullException(RecordTableEnumerator.b("⁅❇㡉⅋⽍\u244f", num));
			IL_0083:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("⩅㭇㹉ཋ⅍㹏㙑㵓≕ㅗ㕙㉛ⵝ", num));
			IL_00A1:
			XlsConditionalFormats xlsConditionalFormats = base.AppImplementation.ᜀ(this, A_0, A_1);
			this.ᜪ.Add(xlsConditionalFormats);
		}

		/// <summary>
		/// Gets the width of the specified column 
		/// </summary>
		/// <param name="columnIndex">Column index</param>
		/// <returns>Width of column</returns>
		// Token: 0x060006AF RID: 1711 RVA: 0x00042D50 File Offset: 0x00041D50
		public double GetColumnWidth(int columnIndex)
		{
			int num = 0;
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
						goto IL_005D;
					default:
						if (false)
						{
						}
						if (columnIndex > this.m_book.MaxColumnCount)
						{
							num2 = 2;
							continue;
						}
						goto IL_009C;
					}
					break;
				case 2:
					goto IL_009A;
				case 3:
					goto IL_005D;
				}
				if (columnIndex >= 1)
				{
					if (true)
					{
					}
					num2 = 3;
					continue;
				}
				break;
				IL_005D:
				num2 = 0;
			}
			IL_0049:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("唵圷嘹䤻匽⸿\u0b41⩃≅ⵇ㉉汋ⵍㅏ㱑瑓㡕㝗⹙籛㱝՟䉡ࡣ\u0365᭧ᥩ䱫\u1a6dᡯ\u1771\u1a73噵䥷", num));
			IL_009A:
			goto IL_0049;
			IL_009C:
			return this.ᜉ(columnIndex);
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x00042E04 File Offset: 0x00041E04
		internal double ᜉ(int A_0)
		{
			int num = 2;
			int num2 = 1;
			for (;;)
			{
				if (true)
				{
				}
				spr\u216E spr_u216E;
				double num3;
				double num4;
				switch (num2)
				{
				case 0:
					goto IL_0055;
				case 2:
					num2 = 3;
					continue;
				case 3:
					num3 = (double)spr_u216E.ᜉ() / 256.0;
					goto IL_00DF;
				case 4:
					return num4;
				case 5:
					if (spr_u216E != null)
					{
						num2 = 9;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0101;
					default:
						if (false)
						{
						}
						num2 = 6;
						continue;
					}
					break;
				case 6:
					num4 = this.DefaultColumnWidth;
					num2 = 7;
					continue;
				case 7:
					return num4;
				case 8:
					num3 = 0.0;
					goto IL_00DF;
				case 9:
					if (!spr_u216E.ᜆ())
					{
						num2 = 2;
						continue;
					}
					goto IL_0101;
				}
				if (A_0 < 1)
				{
					num2 = 0;
					continue;
				}
				base.ParseData();
				spr_u216E = this.ᜐ[A_0];
				num2 = 5;
				continue;
				IL_00DF:
				num4 = num3;
				num2 = 4;
				continue;
				IL_0101:
				num2 = 8;
			}
			IL_0055:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("儷礹医刽㔿⽁⩃晅⭇⭉≋楍\u244f牑㙓㍕硗㙙㥛ⵝ\u135f䉡\u1063\u0e65൧ѩ䱫彭", num));
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x00042F40 File Offset: 0x00041F40
		public int ColumnWidthToPixels(double widthInChars)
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
			double num = this.m_book.WidthToFileWidth(widthInChars);
			return (int)this.m_book.FileWidthToPixels(num);
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x00042F98 File Offset: 0x00041F98
		public double PixelsToColumnWidth(double pixels)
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
			return this.m_book.PixelsToWidth(pixels);
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x00042FE0 File Offset: 0x00041FE0
		internal int ᜈ(int A_0)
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
			double num = this.m_book.FileWidthToPixels((double)A_0 / 256.0);
			return (int)(this.m_book.PixelsToWidth(num) * 256.0);
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x0004304C File Offset: 0x0004204C
		internal int ᜊ(int A_0)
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
			return (int)(this.m_book.WidthToFileWidth((double)A_0 / 256.0) * 256.0);
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x000430AC File Offset: 0x000420AC
		private new void ᜀ(object A_0, NameIndexChangedEventArgs A_1)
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
			throw new NotImplementedException();
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x000430EC File Offset: 0x000420EC
		internal void ᜪ()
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
			this.ᜍ(0);
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x00043130 File Offset: 0x00042130
		internal void ᜍ(int A_0)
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
			throw new NotImplementedException();
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x00043170 File Offset: 0x00042170
		public void ParseAutoFilters()
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜠ.ᜀ(this.\u171B);
					num = 4;
					continue;
				case 2:
					if (this.\u171B.Count > 0)
					{
						goto IL_008D;
					}
					goto IL_009A;
				case 3:
					num = 2;
					continue;
				case 4:
					goto IL_0075;
				}
				if (this.\u171B == null)
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num = 3;
					continue;
				}
				IL_008D:
				num = 0;
			}
			IL_0075:
			IL_009A:
			if (true)
			{
			}
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x00043220 File Offset: 0x00042220
		protected void ExtractPivotTables(int iStartIndex)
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
					break;
				case 1:
					return;
				case 2:
					if (this.ᜡ == null)
					{
						num = 3;
						continue;
					}
					goto IL_009F;
				case 3:
					this.ᜡ = new PivotTablesCollection((spr\u2158)base.ReservedHandle, this);
					num = 4;
					continue;
				case 4:
					goto IL_007F;
				}
				if (iStartIndex < 0)
				{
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
						break;
					}
				}
				else
				{
					num = 2;
				}
			}
			return;
			IL_007F:
			IL_009F:
			this.ᜡ.Parse(this.ᜎ, iStartIndex);
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x000432E0 File Offset: 0x000422E0
		internal spr\u23A5 ᜁ(long A_0)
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
			return this.ᜏ.ᜄ(A_0);
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x00043328 File Offset: 0x00042328
		[CLSCompliant(false)]
		internal new spr\u23A5 ᜃ(int A_0, int A_1)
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
			return this.ᜏ.ᜄ(A_0, A_1);
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x00043370 File Offset: 0x00042370
		[CLSCompliant(false)]
		internal override int ParseNextRecord(sprἛ reader, int iBOFCounter, ExcelParseOptions options, bool bSkipStyles, Dictionary<int, int> hashNewXFormatIndexes, IDecryptor decryptor)
		{
			for (;;)
			{
				IL_007C:
				TBIFFRecord tbiffrecord = reader.ᜉ();
				for (;;)
				{
					IL_0083:
					int num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							TBIFFRecord tbiffrecord2;
							if (tbiffrecord2 <= TBIFFRecord.Row)
							{
								num = 5;
								continue;
							}
							num = 17;
							continue;
						}
						case 1:
							num = 20;
							continue;
						case 2:
							num = 24;
							continue;
						case 3:
							if (true)
							{
							}
							if (iBOFCounter == 1)
							{
								num = 7;
								continue;
							}
							goto IL_030D;
						case 4:
							num = 19;
							continue;
						case 5:
							num = 26;
							continue;
						case 6:
						{
							TBIFFRecord tbiffrecord2;
							if (tbiffrecord2 != TBIFFRecord.Formula)
							{
								num = 1;
								continue;
							}
							goto IL_00C9;
						}
						case 7:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0083;
							default:
							{
								if (false)
								{
								}
								TBIFFRecord tbiffrecord2 = tbiffrecord;
								num = 21;
								continue;
							}
							}
							break;
						case 8:
						{
							TBIFFRecord tbiffrecord2;
							if (tbiffrecord2 == TBIFFRecord.RK)
							{
								num = 13;
								continue;
							}
							goto IL_0220;
						}
						case 9:
							if (base.ReservedHandle.\u171C())
							{
								num = 14;
								continue;
							}
							goto IL_0137;
						case 10:
							if (decryptor == null)
							{
								num = 16;
								continue;
							}
							goto IL_0137;
						case 11:
							return iBOFCounter;
						case 12:
							num = 8;
							continue;
						case 13:
							goto IL_00C9;
						case 14:
							num = 10;
							continue;
						case 15:
							num = 28;
							continue;
						case 16:
							num = 22;
							continue;
						case 17:
						{
							TBIFFRecord tbiffrecord2;
							if (tbiffrecord2 != TBIFFRecord.Array)
							{
								num = 12;
								continue;
							}
							goto IL_00C9;
						}
						case 18:
						{
							TBIFFRecord tbiffrecord2;
							if (tbiffrecord2 != TBIFFRecord.RString)
							{
								num = 4;
								continue;
							}
							goto IL_00C9;
						}
						case 19:
							goto IL_01E8;
						case 20:
						{
							TBIFFRecord tbiffrecord2;
							switch (tbiffrecord2)
							{
							case TBIFFRecord.MulRK:
							case TBIFFRecord.MulBlank:
								goto IL_00C9;
							default:
								num = 27;
								continue;
							}
							break;
						}
						case 21:
						{
							TBIFFRecord tbiffrecord2;
							if (tbiffrecord2 <= TBIFFRecord.RString)
							{
								num = 25;
								continue;
							}
							num = 0;
							continue;
						}
						case 22:
							if (!this.ᜏ.ᜀ(this.ᜭ, reader, bSkipStyles, hashNewXFormatIndexes))
							{
								num = 23;
								continue;
							}
							return iBOFCounter;
						case 23:
							goto IL_0137;
						case 24:
							goto IL_02E2;
						case 25:
							num = 6;
							continue;
						case 26:
						{
							TBIFFRecord tbiffrecord2;
							if (tbiffrecord2 != TBIFFRecord.LabelSST)
							{
								num = 15;
								continue;
							}
							goto IL_00C9;
						}
						case 27:
							num = 18;
							continue;
						case 28:
						{
							TBIFFRecord tbiffrecord2;
							switch (tbiffrecord2)
							{
							case TBIFFRecord.Blank:
							case TBIFFRecord.Number:
							case TBIFFRecord.Label:
							case TBIFFRecord.BoolErr:
							case TBIFFRecord.String:
							case TBIFFRecord.Row:
								goto IL_00C9;
							case (TBIFFRecord)514:
							case (TBIFFRecord)518:
								goto IL_0220;
							default:
								num = 2;
								continue;
							}
							break;
						}
						}
						goto IL_007C;
						IL_00C9:
						num = 9;
						continue;
						IL_0137:
						this.ᜏ.ᜀ(reader, bSkipStyles, hashNewXFormatIndexes, decryptor);
						num = 11;
					}
				}
			}
			return iBOFCounter;
			IL_01E8:
			IL_0220:
			return base.ParseNextRecord(reader, iBOFCounter, options, bSkipStyles, hashNewXFormatIndexes, decryptor);
			IL_02E2:
			goto IL_0220;
			IL_030D:
			return base.ParseNextRecord(reader, iBOFCounter, options, bSkipStyles, hashNewXFormatIndexes, decryptor);
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x0004369C File Offset: 0x0004269C
		[CLSCompliant(false)]
		internal override void ParseDimensions(spr\u203C dimensions)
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
			base.ParseDimensions(dimensions);
			this.ᜏ.Table.ᜁ(this.m_iLastRow);
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x000436F4 File Offset: 0x000426F4
		internal new void ᜂ(IXLSRange A_0)
		{
			int num = 5;
			int num2 = 1;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					goto IL_00A1;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006F;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 2:
					if (A_0.Column != A_0.LastColumn)
					{
						num2 = 0;
						continue;
					}
					goto IL_00A3;
				case 3:
					num2 = 2;
					continue;
				}
				if (A_0.Row != A_0.LastRow)
				{
					break;
				}
				num2 = 3;
			}
			IL_006F:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("䤺尼儾♀♂", num));
			IL_00A1:
			goto IL_006F;
			IL_00A3:
			this.SplitCell = A_0;
			this.PaneFirstVisible = A_0;
			this.ᜁ();
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x000437B8 File Offset: 0x000427B8
		private void ᜁ()
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, object> dictionary;
				for (;;)
				{
					int selectionCount = this.SelectionCount;
					dictionary = new Dictionary<int, object>();
					int num = this.\u1716.Count - 1;
					int num2 = 4;
					for (;;)
					{
						int num5;
						switch (num2)
						{
						case 0:
						{
							int num3 = 0;
							int num4 = this.\u1716.Count;
							num2 = 7;
							continue;
						}
						case 1:
						{
							int num4;
							if (num4 >= selectionCount)
							{
								num2 = 2;
								continue;
							}
							if (true)
							{
							}
							spr\u21A4 spr_u21A = (spr\u21A4)spr\u175E.ᜀ(TBIFFRecord.Selection);
							int num3;
							byte b;
							spr_u21A.ᜀ(b = (byte)this.ᜀ(num3, dictionary));
							num3 = (int)b;
							this.\u1716.Add(spr_u21A);
							num4++;
							num2 = 10;
							continue;
						}
						case 2:
							num5 = this.\u1716.Count - selectionCount;
							num2 = 6;
							continue;
						case 3:
							goto IL_00DC;
						case 4:
							goto IL_00DC;
						case 5:
							goto IL_00FD;
						case 6:
							if (num5 > 0)
							{
								num2 = 5;
								continue;
							}
							goto IL_01B6;
						case 7:
							goto IL_0073;
						case 8:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00FD;
							default:
								goto IL_012D;
							}
							break;
						case 9:
							if (num < 0)
							{
								num2 = 0;
								continue;
							}
							dictionary[(int)this.\u1716[num].ᜀ()] = null;
							num--;
							num2 = 3;
							continue;
						case 10:
							goto IL_0073;
						}
						break;
						IL_0073:
						num2 = 1;
						continue;
						IL_00DC:
						num2 = 9;
						continue;
						IL_00FD:
						this.\u1716.RemoveRange(selectionCount, num5);
						num2 = 8;
					}
				}
				IL_012D:
				if (false)
				{
				}
				IL_01B6:
				this.ᜀ(dictionary);
				return;
			}
			}
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x00043984 File Offset: 0x00042984
		private new void ᜀ(Dictionary<int, object> A_0)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int num = 0;
					int num2 = 0;
					int num3 = 24;
					for (;;)
					{
						int num4;
						int count;
						Dictionary<int, object> dictionary;
						List<int> list;
						int num5;
						int count2;
						switch (num3)
						{
						case 0:
							goto IL_00D6;
						case 1:
							if (num != 0)
							{
								num3 = 22;
								continue;
							}
							num3 = 15;
							continue;
						case 2:
							if (num4 < count)
							{
								num3 = 10;
								continue;
							}
							goto IL_0138;
						case 3:
							return;
						case 4:
							goto IL_015D;
						case 5:
							if (!dictionary.ContainsKey((int)this.\u1717.ᜆ()))
							{
								num3 = 23;
								continue;
							}
							return;
						case 6:
							if (this.\u1717 != null)
							{
								num3 = 17;
								continue;
							}
							return;
						case 7:
							this.ᜀ(dictionary, list, A_0, 0);
							this.ᜀ(dictionary, list, A_0, 1);
							this.ᜀ(dictionary, list, A_0, 2);
							this.ᜀ(dictionary, list, A_0, 3);
							num3 = 18;
							continue;
						case 8:
						{
							spr\u21A4 spr_u21A;
							spr_u21A.ᜀ((byte)list[num5]);
							num5++;
							num3 = 27;
							continue;
						}
						case 9:
							goto IL_00D6;
						case 10:
							num3 = 16;
							continue;
						case 11:
						{
							int num6;
							if (!dictionary.ContainsKey(num6))
							{
								num3 = 8;
								continue;
							}
							goto IL_00B7;
						}
						case 12:
							num = this.\u1717.ᜃ();
							num2 = this.\u1717.ᜄ();
							num3 = 4;
							continue;
						case 13:
							goto IL_0340;
						case 14:
							this.ᜀ(dictionary, list, A_0, 3);
							this.ᜀ(dictionary, list, A_0, 2);
							num3 = 25;
							continue;
						case 15:
							if (num2 != 0)
							{
								num3 = 14;
								continue;
							}
							this.ᜀ(dictionary, list, A_0, 3);
							num3 = 9;
							continue;
						case 16:
						{
							if (num5 >= count2)
							{
								goto IL_023D;
							}
							spr\u21A4 spr_u21A = this.\u1716[num4];
							int num6 = (int)spr_u21A.ᜀ();
							num3 = 11;
							continue;
						}
						case 17:
							num3 = 5;
							continue;
						case 18:
							goto IL_00D6;
						case 19:
							goto IL_0138;
						case 20:
							if (true)
							{
							}
							goto IL_0340;
						case 21:
							num3 = 26;
							continue;
						case 22:
							this.ᜀ(dictionary, list, A_0, 3);
							this.ᜀ(dictionary, list, A_0, 1);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_023D;
							default:
								if (false)
								{
								}
								num3 = 0;
								continue;
							}
							break;
						case 23:
							this.\u1717.ᜀ(3);
							num3 = 3;
							continue;
						case 24:
							if (this.\u1717 != null)
							{
								num3 = 12;
								continue;
							}
							goto IL_015D;
						case 25:
							goto IL_00D6;
						case 26:
							if (num2 != 0)
							{
								num3 = 7;
								continue;
							}
							goto IL_0208;
						case 27:
							goto IL_00B7;
						case 28:
							if (num != 0)
							{
								num3 = 21;
								continue;
							}
							goto IL_0208;
						}
						break;
						IL_00B7:
						num4++;
						num3 = 20;
						continue;
						IL_00D6:
						num4 = 0;
						num5 = 0;
						count = this.\u1716.Count;
						count2 = list.Count;
						num3 = 13;
						continue;
						IL_0138:
						num3 = 6;
						continue;
						IL_015D:
						list = new List<int>();
						dictionary = new Dictionary<int, object>();
						num3 = 28;
						continue;
						IL_0208:
						num3 = 1;
						continue;
						IL_023D:
						num3 = 19;
						continue;
						IL_0340:
						num3 = 2;
					}
				}
				return;
			}
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x00043D3C File Offset: 0x00042D3C
		private new void ᜀ(Dictionary<int, object> A_0, List<int> A_1, Dictionary<int, object> A_2, int A_3)
		{
			for (;;)
			{
				A_0.Add(A_3, null);
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						A_1.Add(A_3);
						num = 0;
						continue;
					case 2:
						if (A_2.ContainsKey(A_3))
						{
							return;
						}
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
							num = 1;
							continue;
						}
						break;
					}
					break;
				}
			}
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x00043DC4 File Offset: 0x00042DC4
		private new int ᜀ(int A_0, Dictionary<int, object> A_1)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0059;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 2:
					goto IL_0061;
				case 3:
					if (!A_1.ContainsKey(A_0))
					{
						goto IL_0059;
					}
					if (true)
					{
					}
					A_0++;
					num = 0;
					continue;
				}
				IL_0048:
				num = 3;
				continue;
				goto IL_0048;
				IL_0059:
				num = 2;
			}
			IL_0061:
			A_1[A_0] = null;
			return A_0;
		}

		/// <summary>
		/// Clears data the worksheet.
		/// </summary>
		// Token: 0x060006C3 RID: 1731 RVA: 0x00043E54 File Offset: 0x00042E54
		public void Clear()
		{
			for (;;)
			{
				base.ParseData();
				base.ClearAll(WorksheetCopyType.CopyAll);
				this.ClearData();
				int num = 7;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_007C;
					case 1:
						if (this.ᜢ != null)
						{
							num = 4;
							continue;
						}
						goto IL_007C;
					case 2:
						this.\u1714.ᜃ();
						num = 5;
						continue;
					case 3:
						if (this.\u1714 != null)
						{
							num = 2;
							continue;
						}
						return;
					case 4:
						this.ᜢ.Clear();
						num = 0;
						continue;
					case 5:
						return;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							this.ᜏ.Clear();
							break;
						}
						num = 8;
						continue;
					case 7:
						if (this.ᜏ != null)
						{
							num = 6;
							continue;
						}
						goto IL_010B;
					case 8:
						goto IL_010B;
					}
					break;
					IL_007C:
					this.m_iFirstColumn = int.MaxValue;
					this.m_iLastColumn = int.MaxValue;
					this.m_iFirstRow = -1;
					this.m_iLastRow = -1;
					num = 3;
					continue;
					IL_010B:
					if (true)
					{
					}
					this.ᜪ.Clear();
					this.ᜎ = null;
					this.ᜐ = new spr\u216E[this.m_book.MaxColumnCount + 2];
					num = 1;
				}
			}
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x00043FD0 File Offset: 0x00042FD0
		internal void ᜧ()
		{
			for (;;)
			{
				base.ParseData();
				base.ClearAll(WorksheetCopyType.CopyAll);
				this.ClearData();
				int num = 9;
				for (;;)
				{
					IEnumerator<INamedRange> enumerator;
					switch (num)
					{
					case 0:
						if (this.ᜠ != null)
						{
							num = 3;
							continue;
						}
						goto IL_015F;
					case 1:
						this.ᜏ.Clear();
						num = 16;
						continue;
					case 2:
						goto IL_02B4;
					case 3:
						this.ᜠ.ᜄ();
						num = 15;
						continue;
					case 4:
						goto IL_00CE;
					case 5:
						if (this.ᜢ != null)
						{
							num = 14;
							continue;
						}
						goto IL_02B4;
					case 6:
						if (this.\u1714 != null)
						{
							num = 12;
							continue;
						}
						goto IL_032D;
					case 7:
						if (this.ᝃ != null)
						{
							num = 10;
							continue;
						}
						goto IL_0097;
					case 8:
						if (this.ᜟ != null)
						{
							num = 17;
							continue;
						}
						return;
					case 9:
						if (this.ᜏ != null)
						{
							num = 1;
							continue;
						}
						goto IL_00F4;
					case 10:
						this.ᝃ.Clear();
						num = 21;
						continue;
					case 11:
						return;
					case 12:
						this.\u1714.ᜃ();
						num = 13;
						continue;
					case 13:
						goto IL_032D;
					case 14:
						this.ᜢ.Clear();
						num = 2;
						continue;
					case 15:
						goto IL_015F;
					case 16:
						if (true)
						{
						}
						goto IL_00F4;
					case 17:
						this.ᜟ.Clear();
						num = 11;
						continue;
					case 18:
						if (this.ᜐ != null)
						{
							num = 19;
							continue;
						}
						goto IL_00CE;
					case 19:
						this.ᜐ = null;
						num = 4;
						continue;
					case 20:
						try
						{
							num = 3;
							for (;;)
							{
								switch (num)
								{
								case 0:
									num = 4;
									continue;
								case 1:
									goto IL_026B;
								case 2:
								{
									if (!enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									XlsName xlsName = (XlsName)enumerator.Current;
									xlsName.Record.ClearData();
									num = 1;
									continue;
								}
								case 4:
									goto IL_0275;
								}
								goto IL_0214;
								IL_0232:
								num = 2;
								continue;
								IL_0214:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									IL_026B:
									goto IL_0232;
								default:
									if (false)
									{
									}
									goto IL_0232;
								}
							}
							IL_0275:
							goto IL_01CA;
						}
						finally
						{
							num = 0;
							for (;;)
							{
								switch (num)
								{
								case 1:
									enumerator.Dispose();
									num = 2;
									continue;
								case 2:
									goto IL_02B1;
								}
								if (enumerator == null)
								{
									break;
								}
								num = 1;
							}
							IL_02B1:;
						}
						goto IL_02B4;
						IL_01CA:
						num = 8;
						continue;
					case 21:
						goto IL_0097;
					}
					break;
					IL_0097:
					enumerator = this.\u1718.GetEnumerator();
					num = 20;
					continue;
					IL_00CE:
					num = 5;
					continue;
					IL_00F4:
					this.ᜪ.Clear();
					this.ᜎ = null;
					num = 18;
					continue;
					IL_015F:
					this.m_iFirstColumn = int.MaxValue;
					this.m_iLastColumn = int.MaxValue;
					this.m_iFirstRow = -1;
					this.m_iLastRow = -1;
					num = 6;
					continue;
					IL_02B4:
					num = 0;
					continue;
					IL_032D:
					num = 7;
				}
			}
		}

		/// <summary>
		/// Clears contents of a range. 
		/// </summary>
		// Token: 0x060006C5 RID: 1733 RVA: 0x00044340 File Offset: 0x00043340
		public void ClearData()
		{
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
					base.ParseData();
					break;
				}
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜏ != null)
						{
							num = 1;
							continue;
						}
						return;
					case 1:
						this.ᜏ.ClearData();
						if (true)
						{
						}
						num = 2;
						continue;
					case 2:
						return;
					}
					break;
				}
			}
		}

		/// <summary>
		/// Indicates whether cell has been initialized.
		/// </summary>
		/// <param name="row">Row index.</param>
		/// <param name="column">Column index.</param>
		/// <returns></returns>
		// Token: 0x060006C6 RID: 1734 RVA: 0x000443C4 File Offset: 0x000433C4
		public bool CheckExistence(int row, int column)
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
			base.ParseData();
			long num = sprṔ.ᜀ(column, row);
			return this.ᜏ.Contains(num);
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x0004441C File Offset: 0x0004341C
		internal IXLSRanges ᜮ()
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
			return base.AppImplementation.ᜈ(this);
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x00044464 File Offset: 0x00043464
		public void CreateNamedRanges(string namedRange, string referRange, bool vertical)
		{
			int num = 16;
			switch (0)
			{
			default:
				for (;;)
				{
					IXLSRanges ixlsranges = (this as XlsWorksheet).ᜮ();
					int num2 = 0;
					for (;;)
					{
						INameRanges names;
						int num4;
						int num5;
						switch (num2)
						{
						case 0:
						{
							if (!vertical)
							{
								num2 = 4;
								continue;
							}
							int num3 = ((IWorksheet)this)[referRange].Column;
							num2 = 11;
							continue;
						}
						case 1:
							try
							{
								IEnumerator enumerator = ((IWorksheet)this)[namedRange].GetEnumerator();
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
											IXLSRange ixlsrange = (IXLSRange)enumerator.Current;
											INamedRange namedRange2 = names.Add(ixlsrange.Text);
											namedRange2.RefersToRange = ixlsranges[num4];
											num4++;
											num2 = 1;
											continue;
										}
										case 3:
											goto IL_01E9;
										case 4:
											num2 = 3;
											continue;
										}
										IL_01C0:
										num2 = 0;
										continue;
										goto IL_01C0;
									}
									IL_01E9:;
								}
								finally
								{
									for (;;)
									{
										IDisposable disposable = enumerator as IDisposable;
										num2 = 2;
										for (;;)
										{
											switch (num2)
											{
											case 0:
												goto IL_0231;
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
												goto IL_0233;
											}
											break;
										}
									}
									IL_0231:
									IL_0233:;
								}
								return;
							}
							catch (Exception)
							{
								throw new sprṁ(RecordTableEnumerator.b("ࡅ⥇❉⥋⩍ɏ㍑㩓ㅕ㵗穙㵛そџ䉡cݥᱧ୩䱫൭Ὧݱ\u1a73ɵ塷\u1779ᕻൽ\ued7f\ue381\uf083\ue585\ue087", num));
							}
							goto IL_024E;
						case 2:
							goto IL_0269;
						case 3:
							goto IL_02AB;
						case 4:
							goto IL_024E;
						case 5:
							goto IL_007B;
						case 6:
							if (num5 >= ((IWorksheet)this)[referRange].LastRow + 1)
							{
								num2 = 10;
								continue;
							}
							(ixlsranges as XlsRangesCollection).Add(((IWorksheet)this)[num5, ((IWorksheet)this)[referRange].Column, num5, ((IWorksheet)this)[referRange].LastColumn]);
							num5++;
							num2 = 8;
							continue;
						case 7:
							goto IL_007B;
						case 8:
							goto IL_02AB;
						case 9:
						{
							int num3;
							if (num3 >= ((IWorksheet)this)[referRange].LastColumn + 1)
							{
								num2 = 5;
								continue;
							}
							if (true)
							{
							}
							(ixlsranges as XlsRangesCollection).Add(((IWorksheet)this)[((IWorksheet)this)[referRange].Row, num3, ((IWorksheet)this)[referRange].LastRow, num3]);
							num3++;
							num2 = 2;
							continue;
						}
						case 10:
							goto IL_029A;
						case 11:
							goto IL_0269;
						}
						break;
						IL_007B:
						num4 = 0;
						names = (this as XlsWorksheet).Names;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_029A:
							num2 = 7;
							continue;
						}
						if (false)
						{
						}
						num2 = 1;
						continue;
						IL_024E:
						num5 = ((IWorksheet)this)[referRange].Row;
						num2 = 3;
						continue;
						IL_0269:
						num2 = 9;
						continue;
						IL_02AB:
						num2 = 6;
					}
				}
				return;
			}
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x00044784 File Offset: 0x00043784
		protected internal IMarkersDesigner CreateTemplateMarkersProcessor()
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
			return base.AppImplementation.ᜇ(this);
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x000447CC File Offset: 0x000437CC
		protected internal void ShowColumn(int columnIndex, bool visible)
		{
			int num = 0;
			spr\u216E spr_u216E;
			for (;;)
			{
				base.ParseData();
				int num2 = 9;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						this.SetColumnWidth(columnIndex, this.DefaultColumnWidth);
						num2 = 7;
						continue;
					case 1:
						num2 = 5;
						continue;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00FB;
						default:
							if (false)
							{
							}
							if (visible)
							{
								num2 = 1;
								continue;
							}
							goto IL_01A7;
						}
						break;
					case 3:
						num2 = 10;
						continue;
					case 4:
						if (true)
						{
						}
						spr_u216E = (spr\u216E)spr\u175E.ᜀ(TBIFFRecord.ColumnInfo);
						spr_u216E.ᜄ((ushort)(columnIndex - 1));
						spr_u216E.ᜀ((ushort)(columnIndex - 1));
						spr_u216E.ᜃ((ushort)this.m_book.DefaultXFIndex);
						this.ᜐ[columnIndex] = spr_u216E;
						num2 = 8;
						continue;
					case 5:
						if (spr_u216E.ᜉ() == 0)
						{
							num2 = 0;
							continue;
						}
						goto IL_01A7;
					case 6:
						if (spr_u216E == null)
						{
							num2 = 4;
							continue;
						}
						num2 = 2;
						continue;
					case 7:
						goto IL_0135;
					case 8:
						goto IL_00EC;
					case 9:
						if (columnIndex >= 0)
						{
							num2 = 3;
							continue;
						}
						goto IL_00FB;
					case 10:
						if (columnIndex > this.m_book.MaxColumnCount)
						{
							num2 = 11;
							continue;
						}
						spr_u216E = this.ᜐ[columnIndex];
						num2 = 6;
						continue;
					case 11:
						goto IL_015B;
					}
					break;
				}
			}
			IL_00EC:
			goto IL_01A7;
			IL_00FB:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("唵圷嘹䤻匽⸿\u0b41⩃≅ⵇ㉉", num), RecordTableEnumerator.b("怵夷嘹䤻嬽怿⅁╃⡅♇╉㡋湍㉏㝑瑓㩕㵗⥙⽛繝ᑟ\u0a61գࡥ䡧婩䱫\u0f6dṯᙱ味ᅵ\u0a77όᵻ\u0a7d\ue57f\uf081ꒃ\uf285\ue087\ueb89\ue28b꺍ꊏꞑꆓ", num));
			IL_0135:
			goto IL_01A7;
			IL_015B:
			goto IL_00FB;
			IL_01A7:
			spr_u216E.ᜄ(!visible);
			this.ᜀ();
		}

		/// <summary>
		/// Shows a column.
		/// </summary>
		/// <param name="columnIndex">Column index.</param>
		// Token: 0x060006CB RID: 1739 RVA: 0x00044990 File Offset: 0x00043990
		public void ShowColumn(int columnIndex)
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
			this.ShowColumn(columnIndex, true);
		}

		/// <summary>
		/// Hides a column.
		/// </summary>
		/// <param name="columnIndex">Column index.</param>
		// Token: 0x060006CC RID: 1740 RVA: 0x000449D4 File Offset: 0x000439D4
		public void HideColumn(int columnIndex)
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
			this.ShowColumn(columnIndex, false);
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x00044A18 File Offset: 0x00043A18
		internal new void ᜂ(int A_0, bool A_1)
		{
			int num = 7;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					goto IL_009A;
				case 2:
					if (A_0 > this.m_book.MaxRowCount)
					{
						num2 = 1;
						continue;
					}
					goto IL_009C;
				case 3:
					num2 = 2;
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
					if (A_0 < 1)
					{
						goto IL_0065;
					}
					num2 = 3;
					break;
				}
			}
			IL_0065:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("似倾㙀\u0a42⭄⍆ⱈ㍊", num));
			IL_009A:
			goto IL_0065;
			IL_009C:
			sprᱧ sprᱧ = sprᜑ.ᜀ(this, A_0 - 1, true);
			sprᱧ.ᜅ(!A_1);
			this.ᜀ();
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x00044ADC File Offset: 0x00043ADC
		public void ShowRow(int rowIndex)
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
			this.ᜂ(rowIndex, true);
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x00044B20 File Offset: 0x00043B20
		public void HideRow(int rowIndex)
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
			this.ᜂ(rowIndex, false);
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x00044B64 File Offset: 0x00043B64
		private new void ᜀ()
		{
			int num = 2;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 0:
					return;
				case 1:
					((XlsShape)base.Shapes[num2]).\u1718();
					num = 7;
					continue;
				case 3:
					if (num2 >= base.Shapes.Count)
					{
						num = 0;
						continue;
					}
					num = 8;
					continue;
				case 4:
					goto IL_0084;
				case 5:
					return;
				case 6:
					goto IL_0057;
				case 7:
					goto IL_004B;
				case 8:
					if (!((XlsShape)base.Shapes[num2]).IsSizeWithCell)
					{
						num = 1;
						continue;
					}
					goto IL_004B;
				}
				if (base.Shapes.Count == 0)
				{
					num = 5;
					continue;
				}
				num2 = 0;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0057;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num = 4;
					continue;
				}
				IL_004B:
				num2++;
				num = 6;
				continue;
				IL_0084:
				num = 3;
				continue;
				IL_0057:
				goto IL_0084;
			}
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x00044C80 File Offset: 0x00043C80
		internal new void ᜀ(IXLSRange A_0, bool A_1)
		{
			int num = 15;
			switch (0)
			{
			default:
				for (;;)
				{
					bool flag = false;
					bool flag2 = false;
					int num2 = 32;
					for (;;)
					{
						int num4;
						int num6;
						int lastRow;
						switch (num2)
						{
						case 0:
							num2 = 1;
							continue;
						case 1:
						{
							spr\u216E spr_u216E;
							if (spr_u216E.ᜉ() == 0)
							{
								num2 = 28;
								continue;
							}
							goto IL_017C;
						}
						case 2:
							goto IL_0323;
						case 3:
							if (A_1)
							{
								num2 = 0;
								continue;
							}
							goto IL_017C;
						case 4:
							goto IL_017C;
						case 5:
							goto IL_0156;
						case 6:
						{
							int num3;
							int lastColumn;
							if (num3 > lastColumn)
							{
								num2 = 27;
								continue;
							}
							spr\u216E spr_u216E = this.ᜐ[num3];
							num2 = 21;
							continue;
						}
						case 7:
							goto IL_0217;
						case 8:
						{
							spr\u216E spr_u216E = (spr\u216E)spr\u175E.ᜀ(TBIFFRecord.ColumnInfo);
							int num3;
							spr_u216E.ᜄ((ushort)(num3 - 1));
							int lastColumn;
							spr_u216E.ᜀ((ushort)(lastColumn - 1));
							spr_u216E.ᜃ((ushort)this.m_book.DefaultXFIndex);
							this.ᜐ[num3] = spr_u216E;
							num2 = 4;
							continue;
						}
						case 9:
						{
							num4 = A_0.Row;
							int num5 = this.AllocatedRange.LastRow;
							flag2 = true;
							num2 = 2;
							continue;
						}
						case 10:
							num2 = 24;
							continue;
						case 11:
						{
							if (num6 > lastRow)
							{
								num2 = 23;
								continue;
							}
							sprᱧ sprᱧ = sprᜑ.ᜀ(this, num6 - 1, true);
							num2 = 17;
							continue;
						}
						case 12:
							goto IL_0192;
						case 13:
							num2 = 20;
							continue;
						case 14:
							goto IL_017C;
						case 15:
						{
							if (A_0.Column > this.m_book.MaxColumnCount)
							{
								num2 = 7;
								continue;
							}
							int num3 = A_0.Column;
							int lastColumn = A_0.LastColumn;
							num2 = 12;
							continue;
						}
						case 16:
						{
							flag = true;
							num4 = 1;
							int num5 = A_0.Row - 1;
							num2 = 19;
							continue;
						}
						case 17:
						{
							sprᱧ sprᱧ;
							sprᱧ.ᜅ(flag2 ? A_1 : (!A_1));
							base.ParseData();
							num6++;
							num2 = 5;
							continue;
						}
						case 18:
							if (A_0.Column < 0)
							{
								goto IL_049D;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0339;
							default:
								if (false)
								{
								}
								num2 = 29;
								continue;
							}
							break;
						case 19:
						{
							int num5;
							if (num5 < this.AllocatedRange.LastRow)
							{
								num2 = 9;
								continue;
							}
							goto IL_0323;
						}
						case 20:
							if (A_0.LastRow == this.m_book.MaxRowCount)
							{
								num2 = 10;
								continue;
							}
							goto IL_0481;
						case 21:
						{
							spr\u216E spr_u216E;
							if (spr_u216E == null)
							{
								num2 = 8;
								continue;
							}
							num2 = 3;
							continue;
						}
						case 22:
						{
							if (A_0.Row > this.m_book.MaxRowCount)
							{
								num2 = 25;
								continue;
							}
							num4 = A_0.Row;
							int num5 = A_0.LastRow;
							num2 = 34;
							continue;
						}
						case 23:
							num2 = 18;
							continue;
						case 24:
							if (!A_1)
							{
								num2 = 16;
								continue;
							}
							goto IL_0481;
						case 25:
							goto IL_03CD;
						case 26:
							goto IL_0192;
						case 27:
							goto IL_01B3;
						case 28:
						{
							int num3;
							this.SetColumnWidth(num3, this.DefaultColumnWidth);
							num2 = 14;
							continue;
						}
						case 29:
							if (true)
							{
							}
							num2 = 15;
							continue;
						case 30:
							goto IL_0339;
						case 31:
							goto IL_0156;
						case 32:
							if (A_0.Row >= 1)
							{
								num2 = 35;
								continue;
							}
							goto IL_04E5;
						case 33:
						{
							spr\u216E spr_u216E;
							spr_u216E.ᜄ(flag ? A_1 : (!A_1));
							int num3;
							num3++;
							num2 = 26;
							continue;
						}
						case 34:
							if (A_0.LastRow - A_0.Row > this.m_book.MaxRowCount - (A_0.LastRow - A_0.Row))
							{
								num2 = 13;
								continue;
							}
							goto IL_0481;
						case 35:
							num2 = 22;
							continue;
						}
						break;
						IL_0156:
						num2 = 11;
						continue;
						IL_017C:
						num2 = 33;
						continue;
						IL_0192:
						num2 = 6;
						continue;
						IL_0323:
						this.IsZeroHeight = true;
						A_1 = true;
						num2 = 30;
						continue;
						IL_0481:
						num6 = num4;
						lastRow = A_0.LastRow;
						num2 = 31;
						continue;
						IL_0339:
						goto IL_0481;
					}
				}
				IL_01B3:
				this.ᜀ();
				return;
				IL_0217:
				goto IL_049D;
				IL_03CD:
				goto IL_04E5;
				IL_049D:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ل⡆╈㹊⁌ⅎ", num), RecordTableEnumerator.b("ፄ♆╈㹊⡌潎㉐㉒㭔㥖㙘⽚絜㵞Ѡ䍢।ɦ\u1a68ᡪ䵬\u1b6eᥰቲ᭴坶䥸孺ᱼᅾ\ue580ꎂ\ue284\uf586\uec88\uea8a歷\uea8e\ue390뎒\ue194ﾖ\uf898\uf59a붜궞钠隢", num));
				IL_04E5:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ᝄ⡆㹈", num));
			}
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x0004518C File Offset: 0x0004418C
		internal new void ᜀ(RangesCollection A_0, bool A_1)
		{
			int num = 0;
			for (;;)
			{
				IEnumerator enumerator;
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
					case 1:
						try
						{
							num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									num = 1;
									continue;
								case 1:
									goto IL_00C0;
								case 3:
								{
									if (!enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									IXLSRange ixlsrange = (IXLSRange)enumerator.Current;
									this.ᜀ(ixlsrange, A_1);
									num = 4;
									continue;
								}
								}
								IL_009E:
								num = 3;
								continue;
								goto IL_009E;
							}
							IL_00C0:
							return;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator as IDisposable;
								num = 1;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_0100;
									case 1:
										if (disposable != null)
										{
											num = 2;
											continue;
										}
										goto IL_0102;
									case 2:
										disposable.Dispose();
										num = 0;
										continue;
									}
									break;
								}
							}
							IL_0100:
							IL_0102:;
						}
						goto IL_0103;
					case 2:
						return;
					}
					break;
				}
				if (A_0.Count == 0)
				{
					num = 2;
					continue;
				}
				IL_0103:
				enumerator = A_0.GetEnumerator();
				if (true)
				{
				}
				num = 1;
			}
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x000452CC File Offset: 0x000442CC
		internal new void ᜀ(IXLSRange[] A_0, bool A_1)
		{
			switch (0)
			{
			default:
			{
				int num = 3;
				RangesCollection rangesCollection;
				for (;;)
				{
					if (true)
					{
					}
					switch (num)
					{
					case 0:
						goto IL_00D3;
					case 1:
						goto IL_00B5;
					case 2:
						goto IL_00B5;
					case 4:
						return;
					case 5:
					{
						int num2;
						if (num2 >= A_0.Length)
						{
							num = 0;
							continue;
						}
						IXLSRange ixlsrange = A_0[num2];
						rangesCollection.Add(ixlsrange);
						num2++;
						num = 1;
						continue;
					}
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						if (A_0.Length != 0)
						{
							rangesCollection = new RangesCollection((spr\u2158)base.ReservedHandle, this);
							int num2 = 0;
							num = 2;
							continue;
						}
						break;
					}
					num = 4;
					continue;
					IL_00B5:
					num = 5;
				}
				return;
				IL_00D3:
				this.ᜀ(rangesCollection, A_1);
				return;
			}
			}
		}

		/// <summary>
		/// Indicates whether column is visible.
		/// </summary>
		/// <param name="columnIndex">Column index.</param>
		/// <returns>true - visible, otherwise false.</returns>
		// Token: 0x060006D4 RID: 1748 RVA: 0x000453B8 File Offset: 0x000443B8
		public bool IsColumnVisible(int columnIndex)
		{
			int num = 1;
			int num2 = 0;
			spr\u216E spr_u216E;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00CF;
					default:
						if (false)
						{
						}
						if (spr_u216E == null)
						{
							num2 = 3;
							continue;
						}
						goto IL_00DE;
					}
					break;
				case 2:
					if (columnIndex > this.m_book.MaxColumnCount)
					{
						goto IL_00CF;
					}
					base.ParseData();
					spr_u216E = this.ᜐ[columnIndex];
					num2 = 1;
					continue;
				case 3:
					return true;
				case 4:
					goto IL_00DA;
				case 5:
					num2 = 2;
					continue;
				}
				if (true)
				{
				}
				if (columnIndex >= 1)
				{
					num2 = 5;
					continue;
				}
				goto IL_0091;
				IL_00CF:
				num2 = 4;
			}
			return true;
			IL_0091:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("吶嘸场䠼刾⽀\u0a42⭄⍆ⱈ㍊", num), RecordTableEnumerator.b("愶堸场䠼娾慀⁂⑄⥆❈⑊㥌潎㍐㙒畔㭖㱘⡚⹜罞ᕠ\u0b62Ѥ०䥨孪䵬\u0e6eὰ\u1772啴ၶ\u0b78Ṻᱼ\u0b7e\ue480\uf182ꖄ\uf386\ue188\uea8a\ue38c꾎ꎐꚒꂔ", num));
			IL_00DA:
			goto IL_0091;
			IL_00DE:
			return !spr_u216E.ᜆ();
		}

		/// <summary>
		/// Indicates whether row is visible.
		/// </summary>
		/// <param name="rowIndex">Row index.</param>
		/// <returns>true - visible, otherwise false.</returns>
		// Token: 0x060006D5 RID: 1749 RVA: 0x000454AC File Offset: 0x000444AC
		public bool IsRowVisible(int rowIndex)
		{
			int num = 11;
			int num2 = 2;
			sprᱧ sprᱧ;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 4;
					continue;
				case 1:
					return true;
				case 3:
					goto IL_00BD;
				case 4:
					if (rowIndex > this.m_book.MaxRowCount)
					{
						goto IL_00B2;
					}
					sprᱧ = sprᜑ.ᜀ(this, rowIndex - 1, false);
					num2 = 5;
					continue;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B2;
					default:
						if (false)
						{
						}
						if (sprᱧ == null)
						{
							num2 = 1;
							continue;
						}
						goto IL_00C9;
					}
					break;
				}
				if (rowIndex >= 1)
				{
					num2 = 0;
					continue;
				}
				goto IL_0085;
				IL_00B2:
				num2 = 3;
			}
			return true;
			IL_0085:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㍀ⱂ㉄ๆ❈⽊⡌㝎", num));
			IL_00BD:
			if (true)
			{
			}
			goto IL_0085;
			IL_00C9:
			return !sprᱧ.ᜅ();
		}

		/// <summary>
		/// Inserts a new row into the worksheet. 
		/// </summary>
		/// <param name="rowIndex">Index at which new row should be inserted</param>
		// Token: 0x060006D6 RID: 1750 RVA: 0x0004558C File Offset: 0x0004458C
		public void InsertRow(int rowIndex)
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
			this.ᜄ(rowIndex, 1, InsertOptionsType.FormatDefault);
		}

		/// <summary>
		/// Inserts multiple rows into the worksheet. 
		/// </summary>
		/// <param name="rowIndex">Index at which new row should be inserted</param>
		/// <param name="rowCount">Number of rows to be inserted. </param>
		// Token: 0x060006D7 RID: 1751 RVA: 0x000455D0 File Offset: 0x000445D0
		public void InsertRow(int rowIndex, int rowCount)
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
			this.ᜄ(rowIndex, rowCount, InsertOptionsType.FormatDefault);
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x00045614 File Offset: 0x00044614
		internal new void ᜄ(int A_0, int A_1, InsertOptionsType A_2)
		{
			int num = 0;
			switch (0)
			{
			default:
				for (;;)
				{
					base.ParseData();
					int num2 = 25;
					for (;;)
					{
						bool flag;
						bool flag2;
						switch (num2)
						{
						case 0:
							num2 = 9;
							continue;
						case 1:
							if (this.ᜆ(A_0, A_1, A_2))
							{
								num2 = 0;
								continue;
							}
							goto IL_025E;
						case 2:
						{
							IXLSRange ixlsrange = this.AllocatedRange[A_0, this.m_iFirstColumn, this.m_iLastRow, this.m_iLastColumn];
							CopyRangeOptions copyRangeOptions = CopyRangeOptions.UpdateFormulas | CopyRangeOptions.CopyConditionalFormats;
							IXLSRange ixlsrange2 = this.AllocatedRange[A_0 + A_1, this.m_iFirstColumn, this.m_iLastRow + A_1, this.m_iLastColumn];
							this.ᜀ(ixlsrange2, ixlsrange, copyRangeOptions, true);
							num2 = 6;
							continue;
						}
						case 3:
							if (this.m_iFirstColumn < this.m_book.MaxColumnCount)
							{
								num2 = 2;
								continue;
							}
							this.m_iLastRow += A_1;
							this.ᜏ.Table.ᜌ(A_0 - 1, A_1);
							num2 = 21;
							continue;
						case 4:
							if (this.\u1714 != null)
							{
								num2 = 15;
								continue;
							}
							goto IL_0202;
						case 5:
							goto IL_0202;
						case 6:
							goto IL_0272;
						case 7:
							if (!flag)
							{
								num2 = 10;
								continue;
							}
							goto IL_038F;
						case 8:
							goto IL_02B5;
						case 9:
							if (!base.InnerShapes.ᜀ(A_0, A_1, true, this.m_book.MaxRowCount))
							{
								num2 = 16;
								continue;
							}
							num2 = 4;
							continue;
						case 10:
							this.m_iLastRow = A_0;
							goto IL_011C;
						case 11:
							if (A_0 > this.m_book.MaxRowCount)
							{
								num2 = 18;
								continue;
							}
							num2 = 1;
							continue;
						case 12:
							goto IL_038F;
						case 13:
							goto IL_0192;
						case 14:
							num2 = 11;
							continue;
						case 15:
							this.\u1714.ᜁ(A_0, A_1);
							num2 = 5;
							continue;
						case 16:
							goto IL_0163;
						case 17:
							this.ᜂ(A_0, A_1, A_2, true);
							num2 = 8;
							continue;
						case 18:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_011C;
							default:
								goto IL_031B;
							}
							break;
						case 19:
							if (flag)
							{
								num2 = 24;
								continue;
							}
							num2 = 20;
							continue;
						case 20:
							if (A_2 != InsertOptionsType.FormatDefault)
							{
								num2 = 17;
								continue;
							}
							goto IL_03C2;
						case 21:
							goto IL_0272;
						case 22:
							if (!flag2)
							{
								num2 = 23;
								continue;
							}
							goto IL_0272;
						case 23:
							num2 = 7;
							continue;
						case 24:
							this.ᜂ(A_0, A_1, A_2, true);
							this.ᜃ(A_0, A_1, A_2, true);
							this.ᜁ(A_0, A_1, A_2, true);
							num2 = 13;
							continue;
						case 25:
							if (A_0 >= 1)
							{
								num2 = 14;
								continue;
							}
							goto IL_0197;
						}
						break;
						IL_011C:
						num2 = 12;
						continue;
						IL_0202:
						this.m_book.InnerNamesColection.ᜁ(A_0, A_1, base.Name);
						flag = A_0 <= this.m_iLastRow;
						flag2 = A_0 + A_1 >= this.m_book.MaxRowCount;
						num2 = 22;
						continue;
						IL_0272:
						num2 = 19;
						continue;
						IL_038F:
						num2 = 3;
					}
				}
				IL_0163:
				goto IL_025E;
				IL_0192:
				goto IL_03C2;
				IL_0197:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("䐵圷䴹画倽\u243f❁㱃", num));
				IL_025E:
				throw new ArgumentException(RecordTableEnumerator.b("电夷吹刻儽㐿扁ⵃ⡅㭇⽉㹋㩍灏⁑㭓⅕", num));
				IL_02B5:
				goto IL_03C2;
				IL_031B:
				if (false)
				{
				}
				goto IL_0197;
				IL_03C2:
				if (true)
				{
				}
				base.InnerShapes.ᜀ(A_0, A_1, true, false);
				this.m_book.ᜀ(this, A_0, A_1, true, false);
				return;
			}
		}

		/// <summary>
		/// Inserts a new column into the worksheet. 
		/// </summary>
		/// <param name="columnIndex">Column index</param>
		// Token: 0x060006D9 RID: 1753 RVA: 0x00045A0C File Offset: 0x00044A0C
		public void InsertColumn(int columnIndex)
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
			this.ᜃ(columnIndex, 1, InsertOptionsType.FormatDefault);
		}

		/// <summary>
		///  Inserts specified number column into the worksheet. 
		/// </summary>
		/// <param name="columnIndex">Column index</param>
		/// <param name="columnCount">Number of columns to insert.</param>
		// Token: 0x060006DA RID: 1754 RVA: 0x00045A50 File Offset: 0x00044A50
		public void InsertColumn(int columnIndex, int columnCount)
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
			this.ᜃ(columnIndex, columnCount, InsertOptionsType.FormatDefault);
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x00045A94 File Offset: 0x00044A94
		internal new void ᜃ(int A_0, int A_1, InsertOptionsType A_2)
		{
			int num = 4;
			for (;;)
			{
				base.ParseData();
				int num2 = 12;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						num2 = 10;
						continue;
					case 1:
						if (A_1 >= 1)
						{
							num2 = 20;
							continue;
						}
						goto IL_0203;
					case 2:
						if (this.ᜅ(A_0, A_1, A_2))
						{
							num2 = 0;
							continue;
						}
						goto IL_02E6;
					case 3:
						goto IL_0122;
					case 4:
						num2 = 23;
						continue;
					case 5:
						if (this.\u1714 != null)
						{
							num2 = 14;
							continue;
						}
						goto IL_0162;
					case 6:
						if (A_1 <= this.m_book.MaxColumnCount)
						{
							num3 = this.m_iFirstColumn;
							num2 = 5;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02BA;
						default:
							if (false)
							{
							}
							num2 = 9;
							continue;
						}
						break;
					case 7:
						num2 = 18;
						continue;
					case 8:
						goto IL_01A1;
					case 9:
						goto IL_033D;
					case 10:
						if (!base.InnerShapes.ᜀ(A_0, A_1, false, this.m_book.MaxColumnCount))
						{
							num2 = 3;
							continue;
						}
						num2 = 1;
						continue;
					case 11:
						goto IL_0162;
					case 12:
						if (A_0 >= 1)
						{
							num2 = 13;
							continue;
						}
						goto IL_0146;
					case 13:
						goto IL_02BA;
					case 14:
						this.\u1714.ᜀ(A_0, A_1);
						num2 = 11;
						continue;
					case 15:
						if (A_0 > this.m_book.MaxColumnCount)
						{
							num2 = 16;
							continue;
						}
						num2 = 2;
						continue;
					case 16:
						goto IL_02E1;
					case 17:
						goto IL_01FE;
					case 18:
						if (A_0 >= num3)
						{
							num2 = 19;
							continue;
						}
						goto IL_01A1;
					case 19:
						num3 = A_0;
						num2 = 8;
						continue;
					case 20:
						num2 = 6;
						continue;
					case 21:
						num2 = 22;
						continue;
					case 22:
						if (this.m_iFirstRow > 0)
						{
							num2 = 4;
							continue;
						}
						goto IL_035F;
					case 23:
						if (this.m_iFirstRow <= this.m_book.MaxRowCount)
						{
							num2 = 7;
							continue;
						}
						goto IL_035F;
					case 24:
						if (A_0 <= this.m_iLastColumn)
						{
							num2 = 21;
							continue;
						}
						goto IL_035F;
					}
					break;
					IL_0162:
					this.m_book.InnerNamesColection.ᜀ(A_0, A_1, base.Name);
					num2 = 24;
					continue;
					IL_01A1:
					IXLSRange ixlsrange = this.AllocatedRange[this.m_iFirstRow, num3, this.m_iLastRow, this.m_iLastColumn];
					CopyRangeOptions copyRangeOptions = CopyRangeOptions.UpdateFormulas | CopyRangeOptions.CopyConditionalFormats;
					this.ᜀ(this.AllocatedRange[this.m_iFirstRow, num3 + A_1], ixlsrange, copyRangeOptions, false);
					this.ᜁ(A_0, A_1, A_2);
					this.ᜂ(A_0, A_1, A_2, false);
					num2 = 17;
					continue;
					IL_02BA:
					num2 = 15;
				}
			}
			IL_0122:
			goto IL_02E6;
			IL_0146:
			if (true)
			{
			}
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("匹缻儽ⰿ㝁⥃⡅Ň⑉⡋⭍⡏", num));
			IL_01FE:
			goto IL_035F;
			IL_0203:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("夹医刽㔿⽁⩃Յ❇㽉≋㩍", num), RecordTableEnumerator.b("氹崻刽㔿❁摃╅⥇⑉≋⅍\u244f牑㙓㍕硗㙙㥛ⵝ\u135f䉡啣䙥१ѩ\u086b乭ᝯqᅳ\u1775౷ό\u0e7b幽\uf47f\uea81\ue583\ue885ꢇ\ue789\ued8b\uf68d낏\uf191ﮓ歹\ued97\uf799\uf29b뺝즟첡삣쎥킧", num));
			IL_02E1:
			goto IL_0146;
			IL_02E6:
			throw new ArgumentException(RecordTableEnumerator.b("礹崻倽朿㙁摃⽅♇㥉⥋㱍\u244f牑㝓㥕㑗⽙ㅛそ", num));
			IL_033D:
			goto IL_0203;
			IL_035F:
			this.ᜂ(A_0, A_1, A_2, false);
			this.ᜃ(A_0, A_1, A_2, false);
			this.m_book.ᜀ(this, A_0, A_1, false, false);
			this.ᜁ(A_0, A_1, A_2, false);
			base.InnerShapes.ᜀ(A_0, A_1, false, false);
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x00045E40 File Offset: 0x00044E40
		private void ᜁ(int A_0, int A_1, InsertOptionsType A_2, bool A_3)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00A6;
				case 1:
					goto IL_00F2;
				case 3:
				{
					int num2 = this.m_book.MaxRowCount - A_0 + 1;
					int num3 = this.m_book.MaxColumnCount - this.m_iFirstColumn + 1;
					this.ᜂ(A_0, this.m_iFirstColumn, num2, num3, A_0 + A_1, this.m_iFirstColumn, this, true);
					num = 1;
					continue;
				}
				}
				if (A_3)
				{
					num = 3;
				}
				else
				{
					int num2 = this.m_book.MaxRowCount - this.m_iFirstRow + 1;
					int num3 = this.m_book.MaxColumnCount - A_0 + 1;
					this.ᜂ(this.m_iFirstRow, A_0, num2, num3, this.m_iFirstRow, A_0 + A_1, this, true);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A6;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num = 0;
						break;
					}
				}
			}
			IL_00A6:
			IL_00F2:
			this.ᜀ(A_0, A_1, A_2, A_3);
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x00045F4C File Offset: 0x00044F4C
		private new void ᜀ(int A_0, int A_1, InsertOptionsType A_2, bool A_3)
		{
			switch (0)
			{
			default:
			{
				int num = 13;
				for (;;)
				{
					int num4;
					int num5;
					int num6;
					int num7;
					int num8;
					int num9;
					int num10;
					switch (num)
					{
					case 0:
						if (A_2 == InsertOptionsType.FormatDefault)
						{
							num = 7;
							continue;
						}
						if (true)
						{
						}
						num = 16;
						continue;
					case 1:
					{
						int num2 = A_0 - 1;
						int num3 = 1;
						num = 6;
						continue;
					}
					case 2:
						goto IL_01A7;
					case 3:
						goto IL_01A7;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00F7;
						default:
							if (false)
							{
							}
							goto IL_00B4;
						}
						break;
					case 5:
						goto IL_00B4;
					case 6:
						goto IL_01A7;
					case 7:
						goto IL_0229;
					case 8:
						goto IL_014B;
					case 9:
						goto IL_01A7;
					case 10:
						num = 0;
						continue;
					case 11:
					{
						if (A_3)
						{
							num = 1;
							continue;
						}
						int num2 = 1;
						int num3 = A_0 - 1;
						num = 3;
						continue;
					}
					case 12:
					{
						int num2 = A_0 + A_1;
						int num3 = 1;
						num = 9;
						continue;
					}
					case 14:
						num4 = 1;
						num5 = 0;
						num6 = A_0;
						num7 = 1;
						num8 = 1;
						num9 = this.m_book.MaxColumnCount;
						num = 4;
						continue;
					case 15:
					{
						if (num10 >= A_1)
						{
							num = 18;
							continue;
						}
						int num2;
						int num3;
						this.ᜂ(num2, num3, num8, num9, num6, num7, this, false);
						num10++;
						num6 += num4;
						num7 += num5;
						goto IL_00F7;
					}
					case 16:
					{
						if (A_3)
						{
							num = 12;
							continue;
						}
						int num2 = 1;
						int num3 = A_0 + A_1;
						num = 2;
						continue;
					}
					case 17:
						goto IL_014B;
					case 18:
						return;
					case 19:
						if (A_2 != InsertOptionsType.FormatAsBefore)
						{
							num = 10;
							continue;
						}
						goto IL_0229;
					}
					if (A_3)
					{
						num = 14;
						continue;
					}
					num4 = 0;
					num5 = 1;
					num6 = 1;
					num7 = A_0;
					num8 = this.m_book.MaxRowCount;
					num9 = 1;
					num = 5;
					continue;
					IL_00B4:
					num = 19;
					continue;
					IL_00F7:
					num = 8;
					continue;
					IL_014B:
					num = 15;
					continue;
					IL_01A7:
					num10 = 0;
					num = 17;
					continue;
					IL_0229:
					num = 11;
				}
				return;
			}
			}
		}

		/// <summary>
		/// Delete a row.
		/// </summary>
		/// <param name="index">Row index to remove</param>
		// Token: 0x060006DE RID: 1758 RVA: 0x000461A8 File Offset: 0x000451A8
		public void DeleteRow(int index)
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
			this.DeleteRow(index, 1);
		}

		/// <summary>
		/// Removes specified row.
		/// </summary>
		/// <param name="index">One-based row index to remove</param>
		/// <param name="count">Number of rows to delete.</param>
		// Token: 0x060006DF RID: 1759 RVA: 0x000461EC File Offset: 0x000451EC
		public void DeleteRow(int index, int count)
		{
			int num = 13;
			switch (0)
			{
			default:
				for (;;)
				{
					base.ParseData();
					int num2 = 11;
					for (;;)
					{
						int num4;
						int num3;
						int num5;
						int num7;
						int num8;
						int num9;
						int num10;
						switch (num2)
						{
						case 0:
							num3 = num4;
							goto IL_0147;
						case 1:
							num2 = 17;
							continue;
						case 2:
							if (this.\u1714 != null)
							{
								num2 = 12;
								continue;
							}
							goto IL_01FF;
						case 3:
							if (num5 > 0)
							{
								num2 = 10;
								continue;
							}
							return;
						case 4:
						{
							int num6;
							if (num6 > 0)
							{
								num2 = 24;
								continue;
							}
							goto IL_01FF;
						}
						case 5:
							num7 = num4;
							goto IL_033F;
						case 6:
							goto IL_01FF;
						case 7:
							goto IL_00A6;
						case 8:
							return;
						case 9:
							if (true)
							{
							}
							num2 = 20;
							continue;
						case 10:
							this.ᜁ(true, num5);
							num2 = 8;
							continue;
						case 11:
							if (count < 0)
							{
								num2 = 7;
								continue;
							}
							num2 = 13;
							continue;
						case 12:
							this.\u1714.ᜃ(index, count);
							num2 = 6;
							continue;
						case 13:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_031C;
							default:
								if (false)
								{
								}
								if (index >= 1)
								{
									num2 = 18;
									continue;
								}
								goto IL_02BB;
							}
							break;
						case 14:
						{
							if (index > this.m_book.MaxRowCount - count + 1)
							{
								num2 = 19;
								continue;
							}
							sprủ sprủ = this.ᜏ.Table;
							int num6 = sprủ.ᜁ() + 1;
							num8 = sprủ.ᜇ() + 1;
							num4 = this.m_iFirstColumn;
							num2 = 16;
							continue;
						}
						case 15:
						{
							int num6 = index + 1;
							IXLSRange ixlsrange = this.AllocatedRange[num6, num9, num8, num10];
							IXLSRange ixlsrange2 = this.AllocatedRange[index, num9];
							CopyRangeOptions copyRangeOptions = CopyRangeOptions.UpdateFormulas | CopyRangeOptions.CopyConditionalFormats;
							new spr\u24D0(this, index, count);
							this.ᜀ(ixlsrange2, ixlsrange, copyRangeOptions, true);
							num2 = 23;
							continue;
						}
						case 16:
							if (num4 <= 0)
							{
								num2 = 1;
								continue;
							}
							num2 = 0;
							continue;
						case 17:
							num3 = 1;
							goto IL_0147;
						case 18:
							num2 = 14;
							continue;
						case 19:
							goto IL_00EA;
						case 20:
							num7 = 1;
							goto IL_033F;
						case 21:
						{
							int num6;
							if (num6 <= num8)
							{
								num2 = 15;
								continue;
							}
							goto IL_00EF;
						}
						case 22:
							if (num4 <= 0)
							{
								num2 = 9;
								continue;
							}
							num2 = 5;
							continue;
						case 23:
							goto IL_031C;
						case 24:
						{
							XlsRange xlsRange = (XlsRange)this.AllocatedRange[index, num9, index + count - 1, num10];
							int num6 = index + count;
							Rectangle rectangle = Rectangle.FromLTRB(this.FirstColumn - 1, index - 1, base.LastColumn - 1, index + count - 2);
							this.ᜪ.Remove(new Rectangle[] { rectangle });
							num2 = 21;
							continue;
						}
						}
						break;
						IL_00EF:
						num2 = 2;
						continue;
						IL_031C:
						goto IL_00EF;
						IL_0147:
						num9 = num3;
						num4 = this.m_iLastColumn;
						num2 = 22;
						continue;
						IL_01FF:
						this.m_book.InnerNamesColection.ᜀ(index, base.Name, count);
						this.m_book.ᜀ(this, index, count, true, true);
						base.InnerShapes.ᜀ(index, count, true, true);
						num5 = Math.Min(num8 - index + 1, count);
						num2 = 3;
						continue;
						IL_033F:
						num10 = num7;
						num2 = 4;
					}
				}
				IL_00A6:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⁂⩄㉆❈㽊", num));
				IL_00EA:
				IL_02BB:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ㅂ⩄う楈≊⍌⭎㑐⭒", num));
			}
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x000465CC File Offset: 0x000455CC
		private new void ᜂ(int A_0, int A_1)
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
			sprᱧ sprᱧ = sprᜑ.ᜀ(this, A_0, true);
			sprᱧ sprᱧ2 = sprᜑ.ᜀ(this, A_1, true);
			sprᱧ.ᜀ(sprᱧ2);
		}

		/// <summary>
		/// Deletes a column.
		/// </summary>
		/// <param name="columnIndex">Column index to remove..</param>
		// Token: 0x060006E1 RID: 1761 RVA: 0x00046620 File Offset: 0x00045620
		public void DeleteColumn(int index)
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
			this.DeleteColumn(index, 1);
		}

		/// <summary>
		/// Removes specified column.
		/// </summary>
		/// <param name="index">One-based column index to remove.</param>
		/// <param name="count">Number of columns to remove.</param>
		// Token: 0x060006E2 RID: 1762 RVA: 0x00046664 File Offset: 0x00045664
		public void DeleteColumn(int index, int count)
		{
			int num = 10;
			switch (0)
			{
			default:
				for (;;)
				{
					base.ParseData();
					int num2 = 21;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (this.ᜟ != null)
							{
								num2 = 22;
								continue;
							}
							goto IL_014D;
						case 1:
							if (count < 0)
							{
								num2 = 19;
								continue;
							}
							num2 = 16;
							continue;
						case 2:
							goto IL_014D;
						case 3:
						{
							XlsRange xlsRange;
							if (!xlsRange.AreFormulaArraysNotSeparated)
							{
								num2 = 7;
								continue;
							}
							Rectangle rectangle = Rectangle.FromLTRB(index - 1, this.FirstRow - 1, index + count - 2, this.LastRow - 1);
							Rectangle[] array = new Rectangle[] { rectangle };
							this.ᜪ.Remove(array);
							num2 = 0;
							continue;
						}
						case 4:
							return;
						case 5:
						{
							if (count == 0)
							{
								num2 = 4;
								continue;
							}
							int iFirstRow = this.m_iFirstRow;
							int iLastRow = this.m_iLastRow;
							int num3 = this.m_iFirstColumn;
							int iLastColumn = this.m_iLastColumn;
							num2 = 15;
							continue;
						}
						case 6:
							goto IL_03B4;
						case 7:
							goto IL_021A;
						case 8:
						{
							int iLastColumn;
							count = Math.Min(count, iLastColumn - index + 1);
							this.ᜀ(true, count);
							num2 = 18;
							continue;
						}
						case 9:
							if (index > this.m_book.MaxColumnCount)
							{
								num2 = 24;
								continue;
							}
							num2 = 1;
							continue;
						case 10:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_016E;
							default:
								if (false)
								{
								}
								count = this.m_book.MaxColumnCount - index;
								num2 = 6;
								continue;
							}
							break;
						case 11:
						{
							int num3 = index + count;
							num2 = 12;
							continue;
						}
						case 12:
						{
							int num3;
							int iLastColumn;
							if (num3 <= iLastColumn)
							{
								num2 = 25;
								continue;
							}
							goto IL_00FD;
						}
						case 13:
						{
							int iFirstRow;
							int iLastRow;
							XlsRange xlsRange = (XlsRange)this.AllocatedRange[iFirstRow, index, iLastRow, index + count - 1];
							num2 = 3;
							continue;
						}
						case 14:
							goto IL_016E;
						case 15:
						{
							int iFirstRow;
							if (iFirstRow > 0)
							{
								num2 = 13;
								continue;
							}
							goto IL_016E;
						}
						case 16:
							if (index + count > this.m_book.MaxColumnCount)
							{
								num2 = 10;
								continue;
							}
							goto IL_03B4;
						case 17:
							num2 = 9;
							continue;
						case 18:
							goto IL_02AF;
						case 19:
							goto IL_014B;
						case 20:
							if (true)
							{
							}
							this.\u1714.ᜄ(index, count);
							num2 = 14;
							continue;
						case 21:
							if (index >= 1)
							{
								num2 = 17;
								continue;
							}
							goto IL_0300;
						case 22:
						{
							Rectangle[] array;
							this.ᜟ.Remove(array);
							num2 = 2;
							continue;
						}
						case 23:
							if (this.AllocatedRange.LastColumn >= index)
							{
								num2 = 8;
								continue;
							}
							return;
						case 24:
							goto IL_02DE;
						case 25:
						{
							int iFirstRow;
							int iLastRow;
							int num3;
							int iLastColumn;
							IXLSRange ixlsrange = this.AllocatedRange[iFirstRow, num3, iLastRow, iLastColumn];
							IXLSRange ixlsrange2 = this.AllocatedRange[iFirstRow, index];
							CopyRangeOptions copyRangeOptions = CopyRangeOptions.UpdateFormulas | CopyRangeOptions.CopyConditionalFormats | CopyRangeOptions.CopyDataValidations;
							this.ᜀ(ixlsrange2, ixlsrange, copyRangeOptions, false);
							num2 = 27;
							continue;
						}
						case 26:
						{
							int iLastColumn;
							if (index < iLastColumn)
							{
								num2 = 11;
								continue;
							}
							goto IL_00FD;
						}
						case 27:
							goto IL_00FD;
						case 28:
							if (this.\u1714 != null)
							{
								num2 = 20;
								continue;
							}
							goto IL_016E;
						}
						break;
						IL_00FD:
						num2 = 28;
						continue;
						IL_014D:
						num2 = 26;
						continue;
						IL_016E:
						this.m_book.InnerNamesColection.ᜁ(index, base.Name, count);
						this.m_book.ᜀ(this, index, count, false, true);
						this.ᜀ(index, count, InsertOptionsType.FormatDefault);
						base.InnerShapes.ᜀ(index, count, false, true);
						num2 = 23;
						continue;
						IL_03B4:
						num2 = 5;
					}
				}
				IL_014B:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⌿ⵁㅃ⡅㱇", num));
				IL_021A:
				throw new sprṁ();
				IL_02AF:
				return;
				IL_02DE:
				IL_0300:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⌿ⵁ⡃㍅╇⑉汋❍㹏㙑ㅓ⹕", num));
			}
		}

		/// <summary>
		/// Gets the width of the specified column, in units of pixel. 
		/// </summary>
		/// <param name="columnIndex">Column index.</param>
		/// <returns>Width of column</returns>
		// Token: 0x060006E3 RID: 1763 RVA: 0x00046AB8 File Offset: 0x00045AB8
		public int GetColumnWidthPixels(int columnIndex)
		{
			int num = 0;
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
						goto IL_0037;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						if (columnIndex > this.m_book.MaxColumnCount)
						{
							num2 = 2;
							continue;
						}
						goto IL_009C;
					}
					break;
				case 2:
					goto IL_009A;
				case 3:
					num2 = 0;
					continue;
				}
				if (columnIndex < 1)
				{
					break;
				}
				num2 = 3;
			}
			IL_0037:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("唵圷嘹䤻匽⸿\u0b41⩃≅ⵇ㉉", num));
			IL_009A:
			goto IL_0037;
			IL_009C:
			double num3 = this.ᜉ(columnIndex);
			return this.ColumnWidthToPixels(num3);
		}

		/// <summary>
		/// Gets the height of a specified row in unit of pixel. 
		/// </summary>
		/// <param name="rowIndex">Row index.</param>
		/// <returns>Height of row</returns>
		// Token: 0x060006E4 RID: 1764 RVA: 0x00046B70 File Offset: 0x00045B70
		public int GetRowHeightPixels(int rowIndex)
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
			double rowHeight = this.GetRowHeight(rowIndex);
			return (int)spr\u17FF.ᜁ((double)((float)rowHeight), MeasureUnits.Point);
		}

		/// <summary>
		/// Imports an array of objects into a worksheet. 
		/// </summary>
		/// <param name="objects">Object array.</param>
		/// <param name="firstRow">The row number of the first cell to import in.</param>
		/// <param name="firstColumn">The column number of the first cell to import in.</param>
		/// <param name="isVertical">Specifies to import data vertically or horizontally.</param>
		/// <returns></returns>
		// Token: 0x060006E5 RID: 1765 RVA: 0x00046BC0 File Offset: 0x00045BC0
		public int InsertArray<T>(T[] objects, int firstRow, int firstColumn, bool isVertical)
		{
			int num = 10;
			if (true)
			{
			}
			switch (0)
			{
			default:
			{
				int num2 = 0;
				for (;;)
				{
					int num3;
					int num4;
					IXLSRange ixlsrange;
					switch (num2)
					{
					case 1:
						if (!isVertical)
						{
							num2 = 21;
							continue;
						}
						ixlsrange = this.InnerGetCell(firstColumn, firstRow + num3, num4);
						num2 = 25;
						continue;
					case 2:
						if (firstColumn > this.m_book.MaxColumnCount)
						{
							num2 = 15;
							continue;
						}
						base.ParseData();
						num3 = 0;
						num2 = 8;
						continue;
					case 3:
						goto IL_019F;
					case 4:
						goto IL_00DA;
					case 5:
						if (objects[num3].GetType() == typeof(string))
						{
							num2 = 10;
							continue;
						}
						goto IL_0473;
					case 6:
					{
						int num5;
						if (num5 > 0)
						{
							num2 = 27;
							continue;
						}
						goto IL_04BF;
					}
					case 7:
						num2 = 13;
						continue;
					case 8:
					{
						if (isVertical)
						{
							num2 = 17;
							continue;
						}
						int num5 = Math.Min(firstColumn + objects.Length - 1, this.m_book.MaxColumnCount) - firstColumn + 1;
						num2 = 32;
						continue;
					}
					case 9:
						goto IL_04BF;
					case 10:
						num2 = 23;
						continue;
					case 11:
						goto IL_024C;
					case 12:
						this.IsStringsPreserved = true;
						num2 = 30;
						continue;
					case 13:
						if (firstRow > this.m_book.MaxRowCount)
						{
							num2 = 3;
							continue;
						}
						num2 = 28;
						continue;
					case 14:
						num2 = 2;
						continue;
					case 15:
						goto IL_013D;
					case 16:
						return num3;
					case 17:
					{
						int num5 = Math.Min(firstRow + objects.Length - 1, this.m_book.MaxRowCount) - firstRow + 1;
						num2 = 22;
						continue;
					}
					case 18:
						if (objects[num3].GetType() == typeof(string))
						{
							num2 = 36;
							continue;
						}
						goto IL_00FC;
					case 19:
						goto IL_03E6;
					case 20:
						goto IL_024C;
					case 21:
						ixlsrange = this.InnerGetCell(firstColumn + num3, firstRow, num4);
						num2 = 31;
						continue;
					case 22:
						goto IL_03B9;
					case 23:
						if (!this.ᜀ(objects[num3]))
						{
							num2 = 12;
							continue;
						}
						goto IL_0473;
					case 24:
						goto IL_01C8;
					case 25:
						goto IL_0316;
					case 26:
					{
						int num5;
						if (num3 >= num5)
						{
							num2 = 16;
							continue;
						}
						num2 = 1;
						continue;
					}
					case 27:
						ixlsrange = this.InnerGetCell(firstColumn, firstRow);
						num2 = 18;
						continue;
					case 28:
						goto IL_02BD;
					case 29:
						goto IL_03E6;
					case 30:
						goto IL_01C8;
					case 31:
						goto IL_0316;
					case 32:
						goto IL_03B9;
					case 33:
						if (!this.ᜀ(objects[num3]))
						{
							num2 = 34;
							continue;
						}
						goto IL_00FC;
					case 34:
						this.IsStringsPreserved = true;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02BD;
						default:
							if (false)
							{
							}
							num2 = 29;
							continue;
						}
						break;
					case 35:
						if (firstRow >= 1)
						{
							num2 = 7;
							continue;
						}
						goto IL_02D5;
					case 36:
						num2 = 33;
						continue;
					}
					if (objects == null)
					{
						num2 = 4;
						continue;
					}
					num2 = 35;
					continue;
					IL_00FC:
					this.IsStringsPreserved = false;
					num2 = 19;
					continue;
					IL_01C8:
					ixlsrange.Value2 = objects[num3];
					num3++;
					num2 = 11;
					continue;
					IL_024C:
					num2 = 26;
					continue;
					IL_02BD:
					if (firstColumn >= 1)
					{
						num2 = 14;
						continue;
					}
					goto IL_0220;
					IL_0316:
					num2 = 5;
					continue;
					IL_03B9:
					num4 = this.m_book.DefaultXFIndex;
					num2 = 6;
					continue;
					IL_03E6:
					ixlsrange.Value2 = objects[num3];
					XlsRange xlsRange = (XlsRange)ixlsrange;
					num4 = (int)xlsRange.ExtendedFormatIndex;
					num2 = 9;
					continue;
					IL_0473:
					this.IsStringsPreserved = false;
					num2 = 24;
					continue;
					IL_04BF:
					num3 = 1;
					num2 = 20;
				}
				IL_00DA:
				throw new ArgumentNullException(RecordTableEnumerator.b("⼿⁁⹃⍅⭇㹉㽋", num));
				IL_013D:
				goto IL_0220;
				IL_019F:
				goto IL_02D5;
				IL_0220:
				throw new ArgumentNullException(RecordTableEnumerator.b("☿⭁㙃㕅㱇\u0949⍋≍╏㽑㩓", num));
				IL_02D5:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("☿⭁㙃㕅㱇ᡉ⍋㥍", num));
			}
			}
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x000470A0 File Offset: 0x000460A0
		private new bool ᜀ(object A_0)
		{
			int num = 7;
			if (A_0.ToString().StartsWith(RecordTableEnumerator.b("<", num)))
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
			return false;
		}

		/// <summary>
		/// Imports an array of objects into a worksheet.
		/// </summary>
		/// <param name="arrObject">Array to import.</param>
		/// <param name="firstRow">
		/// The row number of the first cell to import in
		/// </param>
		/// <param name="firstColumn">
		/// The column number of the first cell to import in.
		/// </param>
		/// <param name="isVertical">
		/// TRUE if array should be imported vertically; FALSE - horizontally.
		/// </param>
		/// <returns>Number of imported elements.</returns>
		// Token: 0x060006E7 RID: 1767 RVA: 0x00047104 File Offset: 0x00046104
		public int InsertArray(object[] arrObject, int firstRow, int firstColumn, bool isVertical)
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
			return this.InsertArray<object>(arrObject, firstRow, firstColumn, isVertical);
		}

		/// <summary>
		/// Imports an array of strings into a worksheet. 
		/// </summary>
		/// <param name="stringArray">String array.</param>
		/// <param name="firstRow">The row number of the first cell to import in.</param>
		/// <param name="firstColumn">The column number of the first cell to import in.</param>
		/// <param name="isVertical">Specifies to import data vertically or horizontally.</param>
		/// <returns></returns>
		// Token: 0x060006E8 RID: 1768 RVA: 0x0004714C File Offset: 0x0004614C
		public int InsertArray(string[] stringArray, int firstRow, int firstColumn, bool isVertical)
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
			return this.InsertArray<string>(stringArray, firstRow, firstColumn, isVertical);
		}

		/// <summary>
		/// Imports an array of integer into a worksheet. 
		/// </summary>
		/// <param name="intArray">Integer array.</param>
		/// <param name="firstRow">The row number of the first cell to import in.</param>
		/// <param name="firstColumn">The column number of the first cell to import in.</param>
		/// <param name="isVertical">Specifies to import data vertically or horizontally.</param>
		/// <returns></returns>
		// Token: 0x060006E9 RID: 1769 RVA: 0x00047194 File Offset: 0x00046194
		public int InsertArray(int[] intArray, int firstRow, int firstColumn, bool isVertical)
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
			return this.InsertArray<int>(intArray, firstRow, firstColumn, isVertical);
		}

		/// <summary>
		/// Imports an array of doubles into a worksheet. 
		/// </summary>
		/// <param name="doubleArray">Double array</param>
		/// <param name="firstRow">The row number of the first cell to import in.</param>
		/// <param name="firstColumn">The column number of the first cell to import in.</param>
		/// <param name="isVertical">Specifies to import data vertically or horizontally.</param>
		/// <returns></returns>
		// Token: 0x060006EA RID: 1770 RVA: 0x000471DC File Offset: 0x000461DC
		public int InsertArray(double[] doubleArray, int firstRow, int firstColumn, bool isVertical)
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
			return this.InsertArray<double>(doubleArray, firstRow, firstColumn, isVertical);
		}

		/// <summary>
		/// Imports an array of datetimes into worksheet.
		/// </summary>
		/// <param name="dateTimeArray">Datetime array.</param>
		/// <param name="firstRow">The row number of the first cell to import in.</param>
		/// <param name="firstColumn">The column number of the first cell to import in.</param>
		/// <param name="isVertical">Specifies to import data vertically or horizontally.</param>
		/// <returns></returns>
		// Token: 0x060006EB RID: 1771 RVA: 0x00047224 File Offset: 0x00046224
		public int InsertArray(DateTime[] dateTimeArray, int firstRow, int firstColumn, bool isVertical)
		{
			int num = 18;
			switch (0)
			{
			default:
			{
				int num2 = 15;
				for (;;)
				{
					int num4;
					IXLSRange ixlsrange;
					int num5;
					switch (num2)
					{
					case 0:
					{
						int num3;
						if (num3 > 0)
						{
							num2 = 12;
							continue;
						}
						goto IL_0198;
					}
					case 1:
						return num4;
					case 2:
						goto IL_0198;
					case 3:
						goto IL_01CF;
					case 4:
						ixlsrange = this.InnerGetCell(firstColumn, firstRow);
						num2 = 21;
						continue;
					case 5:
						goto IL_01AB;
					case 6:
						goto IL_01A6;
					case 7:
					{
						if (isVertical)
						{
							num2 = 26;
							continue;
						}
						int num3 = Math.Min(firstColumn + dateTimeArray.Length - 1, this.m_book.MaxColumnCount) - firstColumn + 1;
						num2 = 28;
						continue;
					}
					case 8:
						num2 = 18;
						continue;
					case 9:
						if (!isVertical)
						{
							if (true)
							{
							}
							num2 = 4;
							continue;
						}
						ixlsrange = this.InnerGetCell(firstColumn, firstRow);
						num2 = 14;
						continue;
					case 10:
						goto IL_01AB;
					case 11:
						goto IL_0222;
					case 12:
						num2 = 9;
						continue;
					case 13:
						num2 = 17;
						continue;
					case 14:
						goto IL_00B4;
					case 16:
						goto IL_00AF;
					case 17:
						if (firstRow > this.m_book.MaxRowCount)
						{
							num2 = 25;
							continue;
						}
						num2 = 22;
						continue;
					case 18:
						if (firstColumn > this.m_book.MaxColumnCount)
						{
							num2 = 11;
							continue;
						}
						base.ParseData();
						this.IsStringsPreserved = false;
						num4 = 0;
						num2 = 7;
						continue;
					case 19:
					{
						int num3;
						if (num4 >= num3)
						{
							num2 = 1;
							continue;
						}
						num2 = 27;
						continue;
					}
					case 20:
						ixlsrange = this.InnerGetCell(firstColumn + num4, firstRow, num5);
						num2 = 10;
						continue;
					case 21:
						goto IL_00B4;
					case 22:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01A6;
						default:
							if (false)
							{
							}
							if (firstColumn >= 1)
							{
								num2 = 8;
								continue;
							}
							goto IL_02C0;
						}
						break;
					case 23:
						if (firstRow >= 1)
						{
							num2 = 13;
							continue;
						}
						goto IL_02AC;
					case 24:
						goto IL_0244;
					case 25:
						goto IL_0193;
					case 26:
					{
						int num3 = Math.Min(firstRow + dateTimeArray.Length - 1, this.m_book.MaxRowCount) - firstRow + 1;
						num2 = 3;
						continue;
					}
					case 27:
						if (!isVertical)
						{
							num2 = 20;
							continue;
						}
						ixlsrange = this.InnerGetCell(firstColumn, firstRow + num4, num5);
						num2 = 5;
						continue;
					case 28:
						goto IL_01CF;
					}
					if (dateTimeArray == null)
					{
						num2 = 16;
						continue;
					}
					num2 = 23;
					continue;
					IL_00B4:
					ixlsrange.DateTimeValue = dateTimeArray[num4];
					XlsRange xlsRange = (XlsRange)ixlsrange;
					num5 = (int)xlsRange.ExtendedFormatIndex;
					num2 = 2;
					continue;
					IL_0198:
					num4 = 1;
					num2 = 6;
					continue;
					IL_01AB:
					ixlsrange.DateTimeValue = dateTimeArray[num4];
					num4++;
					num2 = 24;
					continue;
					IL_01CF:
					num5 = this.m_book.DefaultXFIndex;
					num2 = 0;
					continue;
					IL_0244:
					num2 = 19;
					continue;
					IL_01A6:
					goto IL_0244;
				}
				IL_00AF:
				throw new ArgumentNullException(RecordTableEnumerator.b("ⱇ⭉㡋⭍я㭑㥓㍕ᥗ⡙⹛㽝ᥟ", num));
				IL_0193:
				goto IL_02AC;
				IL_0222:
				goto IL_02C0;
				IL_02AC:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⹇⍉㹋㵍\u244fQ㭓⅕", num));
				IL_02C0:
				throw new ArgumentNullException(RecordTableEnumerator.b("⹇⍉㹋㵍\u244fᅑ㭓㩕ⵗ㝙㉛", num));
			}
			}
		}

		/// <summary>
		/// Imports an array of objects into a worksheet.
		/// </summary>
		/// <param name="objectArray">Object array.</param>
		/// <param name="firstRow">The row number of the first cell to import in.</param>
		/// <param name="firstColumn">The column number of the first cell to import in.</param>
		/// <returns></returns>
		// Token: 0x060006EC RID: 1772 RVA: 0x000475E8 File Offset: 0x000465E8
		public int InsertArray(object[,] objectArray, int firstRow, int firstColumn)
		{
			int num = 5;
			switch (0)
			{
			default:
			{
				int num2 = 8;
				for (;;)
				{
					int[] array;
					int num5;
					int num6;
					int num7;
					IXLSRange ixlsrange;
					switch (num2)
					{
					case 0:
						this.IsStringsPreserved = true;
						num2 = 9;
						continue;
					case 1:
						goto IL_00F3;
					case 2:
						goto IL_021F;
					case 3:
						goto IL_0186;
					case 4:
					{
						if (firstColumn > this.m_book.MaxColumnCount)
						{
							num2 = 31;
							continue;
						}
						base.ParseData();
						int num3 = Math.Min(firstRow + objectArray.GetLength(0) - 1, this.m_book.MaxRowCount) - firstRow + 1;
						int num4 = Math.Min(firstColumn + objectArray.GetLength(1) - 1, this.m_book.MaxColumnCount) - firstColumn + 1;
						array = new int[num4];
						num2 = 22;
						continue;
					}
					case 5:
						goto IL_01F8;
					case 6:
						this.IsStringsPreserved = true;
						num2 = 5;
						continue;
					case 7:
						if (firstRow >= 1)
						{
							num2 = 12;
							continue;
						}
						goto IL_015E;
					case 9:
						goto IL_01AB;
					case 10:
						if (!this.ᜀ(objectArray[num5, num6]))
						{
							num2 = 6;
							continue;
						}
						goto IL_0146;
					case 11:
						num2 = 15;
						continue;
					case 12:
						goto IL_043A;
					case 13:
					{
						int num4;
						if (num7 >= num4)
						{
							num2 = 28;
							continue;
						}
						if (true)
						{
						}
						ixlsrange = this.InnerGetCell(num7 + firstColumn, firstRow);
						num2 = 29;
						continue;
					}
					case 14:
						if (objectArray[num5, num6].GetType() == typeof(string))
						{
							num2 = 24;
							continue;
						}
						goto IL_0146;
					case 15:
						if (!this.ᜀ(objectArray[0, num7]))
						{
							num2 = 0;
							continue;
						}
						goto IL_047F;
					case 16:
						num7 = 0;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_043A;
						default:
							if (false)
							{
							}
							num2 = 35;
							continue;
						}
						break;
					case 17:
						goto IL_021F;
					case 18:
						goto IL_01F8;
					case 19:
						goto IL_0186;
					case 20:
					{
						int num3;
						if (num5 >= num3)
						{
							num2 = 36;
							continue;
						}
						num6 = 0;
						num2 = 3;
						continue;
					}
					case 21:
						num2 = 27;
						continue;
					case 22:
					{
						int num4;
						if (num4 > 0)
						{
							num2 = 21;
							continue;
						}
						return 0;
					}
					case 23:
						goto IL_0463;
					case 24:
						num2 = 10;
						continue;
					case 25:
						num2 = 4;
						continue;
					case 26:
						num5++;
						num2 = 2;
						continue;
					case 27:
					{
						int num3;
						if (num3 > 0)
						{
							num2 = 16;
							continue;
						}
						return 0;
					}
					case 28:
						num2 = 37;
						continue;
					case 29:
						if (objectArray[0, num7].GetType() == typeof(string))
						{
							num2 = 11;
							continue;
						}
						goto IL_047F;
					case 30:
						goto IL_00DA;
					case 31:
						goto IL_0141;
					case 32:
						goto IL_01AB;
					case 33:
						if (firstColumn >= 1)
						{
							num2 = 25;
							continue;
						}
						goto IL_01E4;
					case 34:
					{
						int num4;
						if (num6 >= num4)
						{
							num2 = 26;
							continue;
						}
						ixlsrange = this.InnerGetCell(firstColumn + num6, num5 + firstRow, array[num6]);
						num2 = 14;
						continue;
					}
					case 35:
						goto IL_00F3;
					case 36:
						return num5;
					case 37:
						num5 = 1;
						num2 = 17;
						continue;
					case 38:
						if (firstRow > this.m_book.MaxRowCount)
						{
							num2 = 23;
							continue;
						}
						num2 = 33;
						continue;
					}
					if (objectArray == null)
					{
						num2 = 30;
						continue;
					}
					num2 = 7;
					continue;
					IL_00F3:
					num2 = 13;
					continue;
					IL_0146:
					this.IsStringsPreserved = false;
					num2 = 18;
					continue;
					IL_0186:
					num2 = 34;
					continue;
					IL_01AB:
					ixlsrange.Value2 = objectArray[0, num7];
					XlsRange xlsRange = (XlsRange)ixlsrange;
					array[num7] = (int)xlsRange.ExtendedFormatIndex;
					num7++;
					num2 = 1;
					continue;
					IL_01F8:
					ixlsrange.Value2 = objectArray[num5, num6];
					num6++;
					num2 = 19;
					continue;
					IL_021F:
					num2 = 20;
					continue;
					IL_043A:
					num2 = 38;
					continue;
					IL_047F:
					this.IsStringsPreserved = false;
					num2 = 32;
				}
				IL_00DA:
				throw new ArgumentNullException(RecordTableEnumerator.b("娺似䴾เ⅂⽄≆⩈㽊", num));
				IL_0141:
				goto IL_01E4;
				IL_015E:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("崺吼䴾㉀㝂ᝄ⡆㹈", num));
				IL_01E4:
				throw new ArgumentNullException(RecordTableEnumerator.b("崺吼䴾㉀㝂ل⡆╈㹊⁌ⅎ", num));
				IL_0463:
				goto IL_015E;
			}
			}
		}

		/// <summary>
		/// Imports an arraylist of data into a worksheet. 
		/// </summary>
		/// <param name="arrayList">Data arraylist.</param>
		/// <param name="firstRow">The row number of the first cell to import in.</param>
		/// <param name="firstColumn">The column number of the first cell to import in.</param>
		/// <param name="isVertical">Specifies to import data vertically or horizontally.</param>
		/// <returns></returns>
		// Token: 0x060006ED RID: 1773 RVA: 0x00047B00 File Offset: 0x00046B00
		public int InsertArrayList(ArrayList arrayList, int firstRow, int firstColumn, bool isVertical)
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
			return this.InsertArray(arrayList.ToArray(), firstRow, firstColumn, isVertical);
		}

		/// <summary>
		/// Imports data from a DataTable into worksheet
		/// </summary>
		/// <param name="dataTable">DataTable</param>
		/// <param name="columnHeaders">Indicates whether to import field names.</param>
		/// <param name="firstRow">The row number of the first cell to import in.</param>
		/// <param name="firstColumn">The column number of the first cell to import in.</param>
		/// <returns></returns>
		// Token: 0x060006EE RID: 1774 RVA: 0x00047B4C File Offset: 0x00046B4C
		public int InsertDataTable(DataTable dataTable, bool columnHeaders, int firstRow, int firstColumn)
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
			return this.InsertDataTable(dataTable, columnHeaders, firstRow, firstColumn, -1, -1);
		}

		/// <summary>
		/// Imports data from a DataTable into worksheet.
		/// </summary>
		/// <param name="dataTable">DataTable</param>
		/// <param name="columnHeaders">Indicates whether to import field names.</param>
		/// <param name="firstRow">The row number of the first cell to import in.</param>
		/// <param name="firstColumn">The column number of the first cell to import in.</param>
		/// <param name="transTypes">Indicates if preserve types when insert data into worksheet </param>
		/// <returns></returns>
		// Token: 0x060006EF RID: 1775 RVA: 0x00047B94 File Offset: 0x00046B94
		public int InsertDataTable(DataTable dataTable, bool columnHeaders, int firstRow, int firstColumn, bool transTypes)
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
			return this.InsertDataTable(dataTable, columnHeaders, firstRow, firstColumn, -1, -1, transTypes);
		}

		/// <summary>
		/// Imports data from a DataTable into worksheet.
		/// </summary>
		/// <param name="dataTable">DataTable</param>
		/// <param name="columnHeaders">Indicates whether to import field names.</param>
		/// <param name="firstRow">The row number of the first cell to import in.</param>
		/// <param name="firstColumn">The column number of the first cell to import in.</param>
		/// <param name="maxRows">Maximum number of rows to import</param>
		/// <param name="maxColumns">Maximum number of columns to import</param>
		/// <returns></returns>
		// Token: 0x060006F0 RID: 1776 RVA: 0x00047BD4 File Offset: 0x00046BD4
		public int InsertDataTable(DataTable dataTable, bool columnHeaders, int firstRow, int firstColumn, int maxRows, int maxColumns)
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
			return this.InsertDataTable(dataTable, columnHeaders, firstRow, firstColumn, maxRows, maxColumns, null, false);
		}

		/// <summary>
		/// Imports data from a DataTable into worksheet.
		/// </summary>
		/// <param name="dataTable">Datatable</param>
		/// <param name="columnHeaders">Indicates whether to import field names.</param>
		/// <param name="firstRow">The row number of the first cell to import in.</param>
		/// <param name="firstColumn">The column number of the first cell to import in.</param>
		/// <param name="maxRows">Maximum number of rows to import</param>
		/// <param name="maxColumns">Maximum number of columns to import</param>
		/// <param name="transTypes">Indicates if preserve types when insert data into worksheet </param>
		/// <returns></returns>
		// Token: 0x060006F1 RID: 1777 RVA: 0x00047C20 File Offset: 0x00046C20
		public int InsertDataTable(DataTable dataTable, bool columnHeaders, int firstRow, int firstColumn, int maxRows, int maxColumns, bool transTypes)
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
			return this.InsertDataTable(dataTable, columnHeaders, firstRow, firstColumn, maxRows, maxColumns, null, transTypes);
		}

		/// <summary>
		/// Imports data from a DataTable into worksheet
		/// </summary>
		/// <param name="dataTable">DataTable</param>
		/// <param name="columnHeaders">Indicates whether to import field names.</param>
		/// <param name="firstRow">The row number of the first cell to import in.</param>
		/// <param name="firstColumn">The column number of the first cell to import in.</param>
		/// <param name="maxRows">Maximum number of rows to import</param>
		/// <param name="maxColumns">Maximum number of columns to import</param>
		/// <param name="columnsArray">Array of columns to import.</param>
		/// <param name="transTypes">Indicates if preserve types when insert data into worksheet.</param>
		/// <returns></returns>
		// Token: 0x060006F2 RID: 1778 RVA: 0x00047C70 File Offset: 0x00046C70
		public int InsertDataTable(DataTable dataTable, bool columnHeaders, int firstRow, int firstColumn, int maxRows, int maxColumns, DataColumn[] columnsArray, bool transTypes)
		{
			int num = 8;
			int num2 = 12;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					if (maxColumns > num3)
					{
						num2 = 24;
						continue;
					}
					goto IL_042E;
				case 1:
					firstRow++;
					num2 = 14;
					continue;
				case 2:
					num2 = 33;
					continue;
				case 3:
					this.ᜁ(maxRows);
					if (true)
					{
					}
					num2 = 6;
					continue;
				case 4:
					goto IL_0261;
				case 5:
					goto IL_041B;
				case 6:
					goto IL_00CE;
				case 7:
					if (this.\u173D)
					{
						num2 = 3;
						continue;
					}
					goto IL_00CE;
				case 8:
					if (firstRow > this.m_book.MaxRowCount)
					{
						num2 = 9;
						continue;
					}
					num2 = 27;
					continue;
				case 9:
					goto IL_0189;
				case 10:
					if (columnsArray.Length == 0)
					{
						num2 = 4;
						continue;
					}
					goto IL_0364;
				case 11:
					goto IL_013A;
				case 13:
					num2 = 8;
					continue;
				case 14:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00DF;
					default:
						if (false)
						{
						}
						goto IL_03F9;
					}
					break;
				case 15:
					if (firstRow >= 1)
					{
						num2 = 13;
						continue;
					}
					goto IL_02C8;
				case 16:
					if (maxRows >= 0)
					{
						num2 = 29;
						continue;
					}
					goto IL_041B;
				case 17:
					goto IL_025C;
				case 18:
					goto IL_01D4;
				case 19:
					goto IL_013F;
				case 20:
					if (columnHeaders)
					{
						goto IL_00DF;
					}
					goto IL_03F9;
				case 21:
					goto IL_00C9;
				case 22:
					if (!transTypes)
					{
						num2 = 31;
						continue;
					}
					this.ᜀ(dataTable, firstRow, firstColumn, maxRows, maxColumns, columnsArray);
					num2 = 17;
					continue;
				case 23:
					if (maxRows > num3)
					{
						num2 = 5;
						continue;
					}
					goto IL_01D4;
				case 24:
					goto IL_0390;
				case 25:
				{
					int num4 = 0;
					num2 = 19;
					continue;
				}
				case 26:
				{
					int num4;
					if (num4 >= maxColumns)
					{
						num2 = 1;
						continue;
					}
					this.AllocatedRange[firstRow, firstColumn + num4].Text = columnsArray[num4].Caption;
					num4++;
					num2 = 30;
					continue;
				}
				case 27:
					if (firstColumn >= 1)
					{
						num2 = 2;
						continue;
					}
					goto IL_01FC;
				case 28:
					if (maxColumns >= 0)
					{
						num2 = 34;
						continue;
					}
					goto IL_0390;
				case 29:
					num2 = 23;
					continue;
				case 30:
					goto IL_013F;
				case 31:
					this.ᜀ(dataTable, firstRow, firstColumn, maxRows, maxColumns, columnsArray, this.\u173D);
					num2 = 38;
					continue;
				case 32:
					goto IL_0364;
				case 33:
				{
					if (firstColumn > this.m_book.MaxColumnCount)
					{
						num2 = 11;
						continue;
					}
					base.ParseData();
					int num4 = 0;
					num2 = 36;
					continue;
				}
				case 34:
					num2 = 0;
					continue;
				case 35:
					goto IL_042E;
				case 36:
					if (columnsArray != null)
					{
						num2 = 37;
						continue;
					}
					goto IL_0261;
				case 37:
					num2 = 10;
					continue;
				case 38:
					goto IL_01CF;
				}
				if (dataTable == null)
				{
					num2 = 21;
					continue;
				}
				num2 = 15;
				continue;
				IL_00CE:
				num2 = 20;
				continue;
				IL_00DF:
				num2 = 25;
				continue;
				IL_013F:
				num2 = 26;
				continue;
				IL_01D4:
				num3 = columnsArray.Length;
				num2 = 28;
				continue;
				IL_0261:
				columnsArray = new DataColumn[dataTable.Columns.Count];
				dataTable.Columns.CopyTo(columnsArray, 0);
				num2 = 32;
				continue;
				IL_0364:
				num3 = dataTable.Rows.Count;
				num2 = 16;
				continue;
				IL_0390:
				maxColumns = num3;
				num2 = 35;
				continue;
				IL_03F9:
				num2 = 22;
				continue;
				IL_041B:
				maxRows = num3;
				num2 = 18;
				continue;
				IL_042E:
				maxColumns = Math.Min(maxColumns, this.m_book.MaxColumnCount - firstColumn + 1);
				maxRows = Math.Min(maxRows, this.m_book.MaxRowCount - firstRow);
				num2 = 7;
			}
			IL_00C9:
			throw new ArgumentNullException(RecordTableEnumerator.b("娽ℿ㙁╃ቅ⥇⡉⁋⭍", num));
			IL_013A:
			goto IL_01FC;
			IL_0189:
			goto IL_02C8;
			IL_01CF:
			goto IL_0483;
			IL_01FC:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("堽⤿ぁ㝃㉅\u0b47╉⁋㭍㵏㱑", num));
			IL_025C:
			goto IL_0483;
			IL_02C8:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("堽⤿ぁ㝃㉅ᩇ╉㭋", num));
			IL_0483:
			this.m_book.MaxImportRows = 0;
			return maxRows;
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x00048110 File Offset: 0x00047110
		private void ᜁ(int A_0)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					this.m_book.MaxImportRows = A_0;
					int num = 5;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (A_0.ToString().Length < 6)
							{
								num = 13;
								continue;
							}
							num = 8;
							continue;
						case 1:
							goto IL_0183;
						case 2:
							return;
						case 3:
							if (true)
							{
							}
							num = 16;
							continue;
						case 4:
						{
							int num2;
							int num3;
							if (num2 >= num3)
							{
								num = 12;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0090;
							default:
								if (false)
								{
								}
								this.m_book.MaxImportRows /= 10;
								num2++;
								num = 1;
								continue;
							}
							break;
						}
						case 5:
							if (A_0 != this.m_book.MaxRowCount - 1)
							{
								num = 10;
								continue;
							}
							goto IL_0128;
						case 6:
							goto IL_0230;
						case 7:
							if (this.m_book.MaxImportRows > 200000)
							{
								num = 15;
								continue;
							}
							return;
						case 8:
							if (A_0.ToString().Length > 6)
							{
								num = 17;
								continue;
							}
							goto IL_0128;
						case 9:
							goto IL_0230;
						case 10:
							goto IL_0090;
						case 11:
						{
							int num4;
							int num5;
							if (num4 >= num5)
							{
								num = 3;
								continue;
							}
							this.m_book.MaxImportRows *= 10;
							num4++;
							num = 9;
							continue;
						}
						case 12:
							goto IL_0128;
						case 13:
						{
							int num5 = 6 - A_0.ToString().Length;
							int num4 = 0;
							num = 6;
							continue;
						}
						case 14:
							goto IL_0183;
						case 15:
							this.m_book.MaxImportRows = 200000;
							num = 2;
							continue;
						case 16:
							goto IL_0128;
						case 17:
						{
							int num3 = A_0.ToString().Length - 6;
							int num2 = 0;
							num = 14;
							continue;
						}
						}
						break;
						IL_0090:
						num = 0;
						continue;
						IL_0128:
						num = 7;
						continue;
						IL_0183:
						num = 4;
						continue;
						IL_0230:
						num = 11;
					}
				}
				return;
			}
		}

		/// <summary>
		/// Imports data column.
		/// </summary>
		/// <param name="dataColumn">Data column to import.</param>
		/// <param name="columnHeaders">Indicates whether to import field names.</param>
		/// <param name="firstRow">Index of the first row.</param>
		/// <param name="firstColumn">Index of the first column</param>
		/// <returns></returns>
		// Token: 0x060006F4 RID: 1780 RVA: 0x00048370 File Offset: 0x00047370
		public int InsertDataColumn(DataColumn dataColumn, bool columnHeaders, int firstRow, int firstColumn)
		{
			int num = 0;
			if (dataColumn == null)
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
					throw new ArgumentNullException(RecordTableEnumerator.b("刵夷丹崻紽⼿⹁ㅃ⭅♇", num));
				}
			}
			return this.InsertDataColumns(new DataColumn[] { dataColumn }, columnHeaders, firstRow, firstColumn);
		}

		/// <summary>
		/// Imports array of data columns.
		/// </summary>
		/// <param name="dataColumns">Data columns to import.</param>
		/// <param name="columnHeaders">Indicates whether to import field names.</param>
		/// <param name="firstRow">Index to the first row.</param>
		/// <param name="firstColumn">Index to the first column.</param>
		/// <returns></returns>
		// Token: 0x060006F5 RID: 1781 RVA: 0x000483E4 File Offset: 0x000473E4
		public int InsertDataColumns(DataColumn[] dataColumns, bool columnHeaders, int firstRow, int firstColumn)
		{
			int num = 16;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_008D;
				case 2:
					goto IL_003C;
				case 3:
					if (dataColumns.Length == 0)
					{
						num2 = 0;
						continue;
					}
					goto IL_00A3;
				}
				if (true)
				{
				}
				if (dataColumns == null)
				{
					num2 = 2;
				}
				else
				{
					num2 = 3;
				}
			}
			IL_003C:
			goto IL_008F;
			IL_008D:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_008F:
				throw new ArgumentNullException(RecordTableEnumerator.b("≅⥇㹉ⵋ\u0d4d㽏㹑⅓㭕㙗⥙", num));
			default:
				if (false)
				{
				}
				throw new ArgumentException(RecordTableEnumerator.b("≅⥇㹉ⵋ\u0d4d㽏㹑⅓㭕㙗⥙籛㵝şౡ䑣ࡥݧṩ䱫౭ᕯ剱ᅳ᭵ࡷ\u0e79ջ", num));
			}
			IL_00A3:
			return this.InsertDataTable(dataColumns[0].Table, columnHeaders, firstRow, firstColumn, -1, -1, dataColumns, false);
		}

		/// <summary>
		/// Imports data from a DataView into worksheet.
		/// </summary>
		/// <param name="dataView">Data view object</param>
		/// <param name="columnHeaders">Indicates whether to import field names.</param>
		/// <param name="firstRow">The row number of the first cell to import in.</param>
		/// <param name="firstColumn">The column number of the first cell to import in.</param>
		/// <returns></returns>
		// Token: 0x060006F6 RID: 1782 RVA: 0x000484AC File Offset: 0x000474AC
		public int InsertDataView(DataView dataView, bool columnHeaders, int firstRow, int firstColumn)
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
			return this.InsertDataView(dataView, columnHeaders, firstRow, firstColumn, false);
		}

		/// <summary>
		/// Imports data from a DataView into worksheet.
		/// </summary>
		/// <param name="dataView">Dataview object.</param>
		/// <param name="columnHeaders">Indicates whether to import field names.</param>
		/// <param name="firstRow">The row number of the first cell to import in.</param>
		/// <param name="firstColumn">The column number of the first cell to import in.</param>
		/// <param name="transTypes">Indicates if preserve types when insert data into worksheet.</param>
		/// <returns></returns>
		// Token: 0x060006F7 RID: 1783 RVA: 0x000484F4 File Offset: 0x000474F4
		public int InsertDataView(DataView dataView, bool columnHeaders, int firstRow, int firstColumn, bool transTypes)
		{
			int num = 17;
			if (dataView == null)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					throw new ArgumentNullException(RecordTableEnumerator.b("⍆⡈㽊ⱌ᥎㡐㙒≔", num));
				}
			}
			return this.InsertDataView(dataView, columnHeaders, firstRow, firstColumn, dataView.Count, dataView.Table.Columns.Count, transTypes);
		}

		/// <summary>
		/// Imports data from a DataView into worksheet.
		/// </summary>
		/// <param name="dataView">Dataview object.</param>
		/// <param name="columnHeaders">Indicates whether to import field names.</param>
		/// <param name="firstRow">The row number of the first cell to import in.</param>
		/// <param name="firstColumn">The column number of the first cell to import in.</param>
		/// <param name="maxRows">Maximum number of rows to import.</param>
		/// <param name="maxColumns">Maximum number of columns to import.</param>
		/// <returns></returns>
		// Token: 0x060006F8 RID: 1784 RVA: 0x00048574 File Offset: 0x00047574
		public int InsertDataView(DataView dataView, bool columnHeaders, int firstRow, int firstColumn, int maxRows, int maxColumns)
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
			return this.InsertDataView(dataView, columnHeaders, firstRow, firstColumn, maxRows, maxColumns, false);
		}

		/// <summary>
		/// Imports data from a DataView into worksheet.
		/// </summary>
		/// <param name="dataView">Dataview object.</param>
		/// <param name="columnHeaders">Indicates whether to import field names.</param>
		/// <param name="firstRow">The row number of the first cell to import in.</param>
		/// <param name="firstColumn">The column number of the first cell to import in.</param>
		/// <param name="maxRows">Maximum number of rows to import.</param>
		/// <param name="maxColumns">Maximum number of columns to import.</param>
		/// <param name="transTypes">Indicates if preserve types when insert data into worksheet.</param>
		/// <returns></returns>
		// Token: 0x060006F9 RID: 1785 RVA: 0x000485B4 File Offset: 0x000475B4
		public int InsertDataView(DataView dataView, bool columnHeaders, int firstRow, int firstColumn, int maxRows, int maxColumns, bool transTypes)
		{
			int num = 15;
			int num2 = 12;
			for (;;)
			{
				DataColumnCollection columns;
				int num4;
				switch (num2)
				{
				case 0:
					if (firstColumn >= 1)
					{
						num2 = 13;
						continue;
					}
					goto IL_02B5;
				case 1:
					if (maxRows >= 0)
					{
						num2 = 20;
						continue;
					}
					goto IL_0362;
				case 2:
					goto IL_0197;
				case 3:
				{
					int num3;
					if (num3 >= maxColumns)
					{
						num2 = 8;
						continue;
					}
					this.AllocatedRange[firstRow, firstColumn + num3].Value2 = columns[num3].Caption;
					num3++;
					num2 = 18;
					continue;
				}
				case 4:
					if (columnHeaders)
					{
						num2 = 17;
						continue;
					}
					goto IL_01FD;
				case 5:
					this.ᜁ(dataView, firstRow, firstColumn, maxRows, maxColumns);
					num2 = 16;
					continue;
				case 6:
					if (firstRow > this.m_book.MaxRowCount)
					{
						num2 = 24;
						continue;
					}
					num2 = 0;
					continue;
				case 7:
					if (firstRow >= 1)
					{
						num2 = 23;
						continue;
					}
					goto IL_02A1;
				case 8:
					firstRow++;
					num2 = 30;
					continue;
				case 9:
					goto IL_0362;
				case 10:
					goto IL_024D;
				case 11:
					if (maxColumns > num4)
					{
						num2 = 19;
						continue;
					}
					goto IL_0328;
				case 13:
					goto IL_01D3;
				case 14:
					num2 = 11;
					continue;
				case 15:
				{
					if (firstColumn > this.m_book.MaxColumnCount)
					{
						num2 = 21;
						continue;
					}
					base.ParseData();
					int num3 = 0;
					columns = dataView.Table.Columns;
					num4 = dataView.Count;
					num2 = 1;
					continue;
				}
				case 16:
					goto IL_0192;
				case 17:
				{
					int num3 = 0;
					num2 = 22;
					continue;
				}
				case 18:
					goto IL_0305;
				case 19:
					goto IL_0397;
				case 20:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01D3;
					default:
						if (false)
						{
						}
						num2 = 29;
						continue;
					}
					break;
				case 21:
					goto IL_01F8;
				case 22:
					goto IL_0305;
				case 23:
					num2 = 6;
					continue;
				case 24:
					goto IL_013F;
				case 25:
					goto IL_0328;
				case 26:
					goto IL_00A9;
				case 27:
					if (!transTypes)
					{
						num2 = 5;
						continue;
					}
					this.ᜀ(dataView, firstRow, firstColumn, maxRows, maxColumns);
					num2 = 10;
					continue;
				case 28:
					if (maxColumns >= 0)
					{
						if (true)
						{
						}
						num2 = 14;
						continue;
					}
					goto IL_0397;
				case 29:
					if (maxRows > num4)
					{
						num2 = 9;
						continue;
					}
					goto IL_0197;
				case 30:
					goto IL_01FD;
				}
				if (dataView == null)
				{
					num2 = 26;
					continue;
				}
				num2 = 7;
				continue;
				IL_0197:
				num4 = columns.Count;
				num2 = 28;
				continue;
				IL_01D3:
				num2 = 15;
				continue;
				IL_01FD:
				maxRows = Math.Min(maxRows, this.m_book.MaxRowCount - firstRow + 1);
				num2 = 27;
				continue;
				IL_0305:
				num2 = 3;
				continue;
				IL_0328:
				maxColumns = Math.Min(maxColumns, this.m_book.MaxColumnCount - firstColumn + 1);
				num2 = 4;
				continue;
				IL_0362:
				maxRows = num4;
				num2 = 2;
				continue;
				IL_0397:
				maxColumns = num4;
				num2 = 25;
			}
			IL_00A9:
			throw new ArgumentNullException(RecordTableEnumerator.b("⅄♆㵈⩊ᭌ♎㑐\u2452", num));
			IL_013F:
			goto IL_02A1;
			IL_0192:
			return maxRows;
			IL_01F8:
			goto IL_02B5;
			IL_024D:
			return maxRows;
			IL_02A1:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⍄⹆㭈㡊㥌ᵎ㹐\u2452", num));
			IL_02B5:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⍄⹆㭈㡊㥌\u0c4e㹐㽒\u2054㩖㝘", num));
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x0004896C File Offset: 0x0004796C
		internal new DataTable ᜀ(int A_0, int A_1, int A_2, int A_3, ExportDataTableOptions A_4)
		{
			int num = 5;
			switch (0)
			{
			default:
			{
				int num2 = 14;
				for (;;)
				{
					DataTable dataTable;
					int num3;
					DataRow dataRow;
					int num4;
					CellExportType[] array;
					CellExportType cellExportType;
					bool flag3;
					bool flag5;
					CellExportType[] array2;
					int num5;
					DataColumn dataColumn;
					Type type;
					int num6;
					int num7;
					switch (num2)
					{
					case 0:
						goto IL_010C;
					case 1:
						return dataTable;
					case 2:
						if (num3 >= A_3)
						{
							num2 = 6;
							continue;
						}
						num2 = 18;
						continue;
					case 3:
					{
						bool flag;
						A_2 = Math.Min(A_2 + (flag ? 1 : 0), this.m_book.MaxRowCount - A_0 + (flag ? 2 : 1));
						num2 = 7;
						continue;
					}
					case 4:
						num2 = 13;
						continue;
					case 5:
						goto IL_0397;
					case 6:
						dataTable.Rows.Add(dataRow);
						num4++;
						num2 = 38;
						continue;
					case 7:
					{
						bool flag2;
						if (!flag2)
						{
							num2 = 4;
							continue;
						}
						num2 = 11;
						continue;
					}
					case 8:
						cellExportType = array[num3];
						goto IL_0486;
					case 9:
					{
						if (A_1 > this.m_book.MaxColumnCount)
						{
							num2 = 23;
							continue;
						}
						base.ParseData();
						bool flag = (A_4 & ExportDataTableOptions.ColumnNames) != ExportDataTableOptions.None;
						flag3 = (A_4 & ExportDataTableOptions.ComputedFormulaValues) != ExportDataTableOptions.None;
						bool flag2 = (A_4 & ExportDataTableOptions.DetectColumnTypes) != ExportDataTableOptions.None;
						bool flag4 = (A_4 & ExportDataTableOptions.DefaultStyleColumnTypes) != ExportDataTableOptions.None;
						flag5 = (A_4 & ExportDataTableOptions.PreserveOleDate) != ExportDataTableOptions.None;
						dataTable = new DataTable(base.Name);
						A_3 = Math.Min(A_3, this.m_book.MaxColumnCount - A_1 + 1);
						num2 = 3;
						continue;
					}
					case 10:
					{
						bool flag;
						if (!flag)
						{
							num2 = 12;
							continue;
						}
						num2 = 40;
						continue;
					}
					case 11:
						array2 = new CellExportType[A_3];
						goto IL_025A;
					case 12:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_04FB;
						default:
							if (false)
							{
							}
							num2 = 28;
							continue;
						}
						break;
					case 13:
						array2 = null;
						goto IL_025A;
					case 15:
						goto IL_04FD;
					case 16:
						if (num5 >= A_3)
						{
							num2 = 20;
							continue;
						}
						dataColumn = new DataColumn();
						type = typeof(string);
						num2 = 30;
						continue;
					case 17:
						goto IL_0347;
					case 18:
						if (array == null)
						{
							num2 = 41;
							continue;
						}
						num2 = 8;
						continue;
					case 19:
						goto IL_04B8;
					case 20:
						A_0 = num6;
						num2 = 29;
						continue;
					case 21:
					{
						bool flag;
						if (flag)
						{
							num2 = 36;
							continue;
						}
						goto IL_0397;
					}
					case 22:
					{
						bool flag4;
						CellFormatType cellFormatType = this.ᜀ(num6, A_1 + num5, flag4);
						CellExportType cellExportType2 = this.ᜀ(cellFormatType, A_0, A_1 + num5, A_2, A_4);
						type = this.ᜀ(cellExportType2, flag5);
						array[num5] = cellExportType2;
						num2 = 17;
						continue;
					}
					case 23:
						goto IL_0166;
					case 24:
						num2 = 9;
						continue;
					case 25:
						if (A_0 > this.m_book.MaxRowCount)
						{
							num2 = 0;
							continue;
						}
						num2 = 39;
						continue;
					case 26:
						goto IL_0410;
					case 27:
						goto IL_03B9;
					case 28:
						num7 = A_0;
						goto IL_02B5;
					case 29:
					{
						bool flag;
						if (flag)
						{
							num2 = 33;
							continue;
						}
						goto IL_0410;
					}
					case 30:
					{
						bool flag2;
						if (flag2)
						{
							num2 = 22;
							continue;
						}
						goto IL_0347;
					}
					case 31:
						if (num4 >= A_2)
						{
							num2 = 1;
							continue;
						}
						dataRow = dataTable.NewRow();
						num3 = 0;
						num2 = 35;
						continue;
					case 32:
						goto IL_03B9;
					case 33:
						A_2--;
						num2 = 26;
						continue;
					case 34:
						cellExportType = CellExportType.Text;
						goto IL_0486;
					case 35:
						goto IL_04B8;
					case 36:
						dataColumn.ColumnName = this.AllocatedRange[A_0, A_1 + num5].Value;
						num2 = 5;
						continue;
					case 37:
						num2 = 25;
						continue;
					case 38:
						goto IL_04FB;
					case 39:
						if (A_1 >= 1)
						{
							num2 = 24;
							continue;
						}
						goto IL_0168;
					case 40:
						num7 = A_0 + 1;
						goto IL_02B5;
					case 41:
						if (true)
						{
						}
						num2 = 34;
						continue;
					}
					if (A_0 >= 1)
					{
						num2 = 37;
						continue;
					}
					break;
					IL_025A:
					array = array2;
					num2 = 10;
					continue;
					IL_02B5:
					num6 = num7;
					num5 = 0;
					num2 = 32;
					continue;
					IL_0347:
					dataColumn.DataType = type;
					num2 = 21;
					continue;
					IL_0397:
					dataTable.Columns.Add(dataColumn);
					num5++;
					num2 = 27;
					continue;
					IL_03B9:
					num2 = 16;
					continue;
					IL_0410:
					num4 = 0;
					num2 = 15;
					continue;
					IL_0486:
					CellExportType cellExportType3 = cellExportType;
					dataRow[num3] = this.ᜀ(A_0 + num4, A_1 + num3, cellExportType3, flag3, flag5);
					num3++;
					num2 = 19;
					continue;
					IL_04B8:
					num2 = 2;
					continue;
					IL_04FD:
					num2 = 31;
					continue;
					IL_04FB:
					goto IL_04FD;
				}
				IL_010C:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("崺吼䴾㉀㝂ᝄ⡆㹈", num));
				IL_0166:
				IL_0168:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("崺吼䴾㉀㝂ل⡆╈㹊⁌ⅎ", num));
			}
			}
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x00048E9C File Offset: 0x00047E9C
		internal new DataTable ᜀ(IXLSRange A_0, ExportDataTableOptions A_1)
		{
			int num = 4;
			switch (0)
			{
			default:
			{
				int column;
				int row;
				int num4;
				for (;;)
				{
					IL_0017:
					int num2 = 8;
					for (;;)
					{
						int num3;
						bool flag;
						switch (num2)
						{
						case 0:
							if (column == 0)
							{
								num2 = 2;
								continue;
							}
							goto IL_0134;
						case 1:
							goto IL_005D;
						case 2:
							goto IL_00B9;
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0017;
							default:
								if (false)
								{
								}
								num3 = 0;
								goto IL_0102;
							}
							break;
						case 4:
							num3 = 1;
							goto IL_0102;
						case 5:
							if (row != 0)
							{
								num2 = 6;
								continue;
							}
							goto IL_008F;
						case 6:
							num2 = 0;
							continue;
						case 7:
							if (!flag)
							{
								num2 = 9;
								continue;
							}
							if (true)
							{
							}
							num2 = 3;
							continue;
						case 9:
							num2 = 4;
							continue;
						}
						if (A_0 == null)
						{
							num2 = 1;
							continue;
						}
						flag = (A_1 & ExportDataTableOptions.ColumnNames) != ExportDataTableOptions.None;
						num2 = 7;
						continue;
						IL_0102:
						num4 = num3;
						row = A_0.Row;
						column = A_0.Column;
						num2 = 5;
					}
				}
				IL_005D:
				throw new ArgumentNullException(RecordTableEnumerator.b("䠹崻倽✿❁", num));
				IL_008F:
				return null;
				IL_00B9:
				goto IL_008F;
				IL_0134:
				return this.ᜀ(row, column, A_0.LastRow - row + num4, A_0.LastColumn - column + 1, A_1);
			}
			}
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x00048FFC File Offset: 0x00047FFC
		public DataTable ExportDataTable()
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
			return this.ᜀ(this.AllocatedRange, ExportDataTableOptions.ColumnNames);
		}

		/// <summary>
		/// Removes panes from a worksheet.
		/// </summary>
		// Token: 0x060006FD RID: 1789 RVA: 0x00049044 File Offset: 0x00048044
		public void RemovePanes()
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
			base.ParseData();
			base.WindowTwo.ᜊ(false);
			base.WindowTwo.ᜈ(false);
			this.\u1717 = null;
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x000490A4 File Offset: 0x000480A4
		protected internal IXLSRange IntersectRanges(IXLSRange range1, IXLSRange range2)
		{
			int num = 11;
			int num2 = 1;
			Rectangle rectangle3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00A4;
				case 2:
					goto IL_0082;
				case 3:
				{
					if (range1.Parent != range2.Parent)
					{
						num2 = 2;
						continue;
					}
					Rectangle rectangle = Rectangle.FromLTRB(range1.Column, range1.Row, range1.LastColumn, range1.LastRow);
					Rectangle rectangle2 = Rectangle.FromLTRB(range2.Column, range2.Row, range2.LastColumn, range2.LastRow);
					rectangle3 = Rectangle.Intersect(rectangle, rectangle2);
					num2 = 6;
					continue;
				}
				case 4:
					goto IL_0126;
				case 5:
					goto IL_0060;
				case 6:
					if (rectangle3 == Rectangle.Empty)
					{
						num2 = 4;
						continue;
					}
					goto IL_0147;
				case 7:
					if (range1 == null)
					{
						num2 = 0;
						continue;
					}
					num2 = 3;
					continue;
				}
				if (range1 == null)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0062;
					default:
						if (false)
						{
						}
						num2 = 5;
						break;
					}
				}
				else
				{
					num2 = 7;
				}
			}
			IL_0060:
			throw new ArgumentNullException(RecordTableEnumerator.b("㍀≂⭄⁆ⱈ穊", num));
			IL_0062:
			return null;
			IL_0082:
			goto IL_0062;
			IL_00A4:
			throw new ArgumentNullException(RecordTableEnumerator.b("㍀≂⭄⁆ⱈ祊", num));
			IL_0126:
			if (true)
			{
			}
			return null;
			IL_0147:
			return range1[rectangle3.Top, rectangle3.Left, rectangle3.Bottom, rectangle3.Right];
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x0004921C File Offset: 0x0004821C
		protected internal IXLSRange MergeRanges(IXLSRange range1, IXLSRange range2)
		{
			int num = 0;
			switch (0)
			{
			default:
			{
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00BE;
					case 1:
						if (range2.Column <= range1.LastColumn + 1)
						{
							num2 = 13;
							continue;
						}
						goto IL_042D;
					case 2:
					{
						if (range1.Parent != range2.Parent)
						{
							num2 = 12;
							continue;
						}
						int num3 = range1.LastColumn - range1.Column + 1;
						int num4 = range2.LastColumn - range2.Column + 1;
						int num5 = range1.LastRow - range1.Row + 1;
						int num6 = range2.LastRow - range2.Row + 1;
						num2 = 28;
						continue;
					}
					case 3:
					{
						IXLSRange ixlsrange = range1;
						range1 = range2;
						range2 = ixlsrange;
						num2 = 23;
						continue;
					}
					case 5:
					{
						int num3;
						int num4;
						if (num3 == num4)
						{
							num2 = 9;
							continue;
						}
						goto IL_00C3;
					}
					case 6:
						if (range2.Row <= range1.LastRow + 1)
						{
							num2 = 8;
							continue;
						}
						goto IL_00C3;
					case 7:
						goto IL_032A;
					case 8:
						goto IL_0405;
					case 9:
						num2 = 18;
						continue;
					case 10:
						if (range2.Column >= range1.Column)
						{
							goto IL_0265;
						}
						goto IL_042D;
					case 11:
						if (true)
						{
						}
						num2 = 27;
						continue;
					case 12:
						goto IL_0301;
					case 13:
						goto IL_01B4;
					case 14:
						if (range2.Column < range1.Column)
						{
							num2 = 3;
							continue;
						}
						goto IL_0248;
					case 15:
						num2 = 1;
						continue;
					case 16:
						goto IL_0428;
					case 17:
					{
						int num5;
						int num6;
						if (num5 == num6)
						{
							num2 = 20;
							continue;
						}
						goto IL_042D;
					}
					case 18:
						if (range1.Column == range2.Column)
						{
							num2 = 29;
							continue;
						}
						goto IL_00C3;
					case 19:
						goto IL_00E7;
					case 20:
						num2 = 30;
						continue;
					case 21:
						if (range2.Row < range1.Row)
						{
							goto IL_00C3;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0265;
						default:
							if (false)
							{
							}
							num2 = 26;
							continue;
						}
						break;
					case 22:
						num2 = 14;
						continue;
					case 23:
						goto IL_0248;
					case 24:
						if (range2 == null)
						{
							num2 = 16;
							continue;
						}
						num2 = 2;
						continue;
					case 25:
						if (range2.Row < range1.Row)
						{
							num2 = 31;
							continue;
						}
						goto IL_00E7;
					case 26:
						num2 = 6;
						continue;
					case 27:
					{
						int num5;
						int num6;
						if (num5 != num6)
						{
							num2 = 7;
							continue;
						}
						goto IL_02A0;
					}
					case 28:
					{
						int num3;
						int num4;
						if (num3 != num4)
						{
							num2 = 11;
							continue;
						}
						goto IL_02A0;
					}
					case 29:
						num2 = 25;
						continue;
					case 30:
						if (range1.Row == range2.Row)
						{
							num2 = 22;
							continue;
						}
						goto IL_042D;
					case 31:
					{
						IXLSRange ixlsrange = range1;
						range1 = range2;
						range2 = ixlsrange;
						num2 = 19;
						continue;
					}
					}
					if (range1 == null)
					{
						num2 = 0;
						continue;
					}
					num2 = 24;
					continue;
					IL_00C3:
					num2 = 17;
					continue;
					IL_00E7:
					num2 = 21;
					continue;
					IL_0248:
					num2 = 10;
					continue;
					IL_0265:
					num2 = 15;
					continue;
					IL_02A0:
					num2 = 5;
				}
				IL_00BE:
				throw new ArgumentNullException(RecordTableEnumerator.b("䐵夷吹嬻嬽焿", num));
				IL_01B4:
				return range1[range1.Row, range1.Column, range1.LastRow, Math.Max(range1.LastColumn, range2.LastColumn)];
				IL_0301:
				return null;
				IL_032A:
				return null;
				IL_0405:
				return range1[range1.Row, range1.Column, Math.Max(range1.LastRow, range2.LastRow), range1.LastColumn];
				IL_0428:
				throw new ArgumentNullException(RecordTableEnumerator.b("䐵夷吹嬻嬽爿", num));
				IL_042D:
				return null;
			}
			}
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x00049658 File Offset: 0x00048658
		private new List<CellRange> ᜀ(string A_0)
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
			base.ParseData();
			Dictionary<int, object> stringIndexes = this.m_book.InnerSST.GetStringIndexes(A_0);
			List<CellRange> list = new List<CellRange>();
			list.AddRange(this.ᜀ(this.ᜏ.Find(stringIndexes)));
			return list;
		}

		/// <summary>
		/// Replaces cells' values with new data.
		/// </summary>
		/// <param name="oldValue">String value to replace.</param>
		/// <param name="newValue">New value for the range with specified string.</param>
		// Token: 0x06000701 RID: 1793 RVA: 0x000496CC File Offset: 0x000486CC
		public void Replace(string oldValue, string newValue)
		{
			if (true)
			{
			}
			switch (0)
			{
			default:
				for (;;)
				{
					IL_003F:
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0079:
						num = 3;
						break;
					case 1:
						goto IL_005F;
					default:
						goto IL_005F;
					}
					List<CellRange> list;
					for (;;)
					{
						IL_0018:
						int num2;
						int num3;
						int num4;
						switch (num)
						{
						case 0:
							num2 = list.Count;
							goto IL_0103;
						case 1:
							goto IL_00C2;
						case 2:
						{
							if (num3 >= num4)
							{
								num = 7;
								continue;
							}
							IXLSRange ixlsrange = list[num3];
							string text = ixlsrange.Text.ToLower();
							oldValue = oldValue.ToLower();
							ixlsrange.Text = text.Replace(oldValue, newValue);
							num3++;
							num = 6;
							continue;
						}
						case 3:
							num = 5;
							continue;
						case 4:
							if (list == null)
							{
								goto IL_0079;
							}
							num = 0;
							continue;
						case 5:
							num2 = 0;
							goto IL_0103;
						case 6:
							goto IL_00C2;
						case 7:
							return;
						}
						goto IL_003F;
						IL_00C2:
						num = 2;
						continue;
						IL_0103:
						num4 = num2;
						num3 = 0;
						num = 1;
					}
					IL_005F:
					if (false)
					{
					}
					list = this.ᜀ(oldValue);
					num = 4;
					goto IL_0018;
				}
				return;
			}
		}

		/// <summary>
		/// Replaces cells' values with new data.
		/// </summary>
		/// <param name="oldValue">String value to replace.</param>
		/// <param name="newValue">New value for the range with specified string.</param>
		// Token: 0x06000702 RID: 1794 RVA: 0x000497F0 File Offset: 0x000487F0
		public void Replace(string oldValue, DateTime newValue)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int num;
					List<CellRange> list;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0071:
						num = 5;
						break;
					default:
						if (false)
						{
						}
						list = this.ᜀ(oldValue);
						num = 7;
						break;
					}
					for (;;)
					{
						int num2;
						int num3;
						int num4;
						switch (num)
						{
						case 0:
							num2 = list.Count;
							goto IL_00E6;
						case 1:
							goto IL_00A5;
						case 2:
							num2 = 0;
							goto IL_00E6;
						case 3:
							goto IL_00A5;
						case 4:
						{
							if (num3 >= num4)
							{
								num = 6;
								continue;
							}
							IXLSRange ixlsrange = list[num3];
							ixlsrange.DateTimeValue = newValue;
							num3++;
							if (true)
							{
							}
							num = 3;
							continue;
						}
						case 5:
							num = 2;
							continue;
						case 6:
							return;
						case 7:
							if (list == null)
							{
								goto IL_0071;
							}
							num = 0;
							continue;
						}
						break;
						IL_00A5:
						num = 4;
						continue;
						IL_00E6:
						num4 = num2;
						num3 = 0;
						num = 1;
					}
				}
				return;
			}
		}

		/// <summary>
		/// Replaces cells' values with new data.
		/// </summary>
		/// <param name="oldValue">String value to replace.</param>
		/// <param name="newValue">New value for the range with specified string.</param>
		// Token: 0x06000703 RID: 1795 RVA: 0x000498F4 File Offset: 0x000488F4
		public void Replace(string oldValue, double newValue)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					IL_0037:
					if (true)
					{
					}
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0079:
						num = 6;
						break;
					case 1:
						goto IL_005F;
					default:
						goto IL_005F;
					}
					List<CellRange> list;
					for (;;)
					{
						IL_0010:
						int num2;
						int num3;
						int num4;
						switch (num)
						{
						case 0:
							num2 = 0;
							goto IL_00E6;
						case 1:
						{
							if (num3 >= num4)
							{
								num = 7;
								continue;
							}
							IXLSRange ixlsrange = list[num3];
							ixlsrange.NumberValue = newValue;
							num3++;
							num = 2;
							continue;
						}
						case 2:
							goto IL_00A5;
						case 3:
							goto IL_00A5;
						case 4:
							if (list == null)
							{
								goto IL_0079;
							}
							num = 5;
							continue;
						case 5:
							num2 = list.Count;
							goto IL_00E6;
						case 6:
							num = 0;
							continue;
						case 7:
							return;
						}
						goto IL_0037;
						IL_00A5:
						num = 1;
						continue;
						IL_00E6:
						num4 = num2;
						num3 = 0;
						num = 3;
					}
					IL_005F:
					if (false)
					{
					}
					list = this.ᜀ(oldValue);
					num = 4;
					goto IL_0010;
				}
				return;
			}
		}

		/// <summary>
		/// Replaces cells' values with new data.
		/// </summary>
		/// <param name="oldValue">String value to replace.</param>
		/// <param name="newValues">Array of new values.</param>
		/// <param name="isVertical">
		/// Indicates whether array should be inserted vertically.
		/// </param>
		// Token: 0x06000704 RID: 1796 RVA: 0x000499F8 File Offset: 0x000489F8
		public void Replace(string oldValue, string[] newValues, bool isVertical)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int num;
					List<CellRange> list;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0071:
						num = 1;
						break;
					default:
						if (false)
						{
						}
						list = this.ᜀ(oldValue);
						num = 4;
						break;
					}
					for (;;)
					{
						int num2;
						int num3;
						int num4;
						switch (num)
						{
						case 0:
							goto IL_009F;
						case 1:
							if (true)
							{
							}
							num = 2;
							continue;
						case 2:
							num2 = 0;
							goto IL_00E8;
						case 3:
							num2 = list.Count;
							goto IL_00E8;
						case 4:
							if (list == null)
							{
								goto IL_0071;
							}
							num = 3;
							continue;
						case 5:
							return;
						case 6:
						{
							if (num3 >= num4)
							{
								num = 5;
								continue;
							}
							XlsRange xlsRange = list[num3];
							xlsRange.Replace(oldValue, newValues, isVertical);
							num3++;
							num = 0;
							continue;
						}
						case 7:
							goto IL_009F;
						}
						break;
						IL_009F:
						num = 6;
						continue;
						IL_00E8:
						num4 = num2;
						num3 = 0;
						num = 7;
					}
				}
				return;
			}
		}

		/// <summary>
		/// Replaces cells' values with new data.
		/// </summary>
		/// <param name="oldValue">String value to replace.</param>
		/// <param name="newValues">Array of new values.</param>
		/// <param name="isVertical">
		/// Indicates whether array should be inserted vertically.
		/// </param>
		// Token: 0x06000705 RID: 1797 RVA: 0x00049B00 File Offset: 0x00048B00
		public void Replace(string oldValue, int[] newValues, bool isVertical)
		{
			if (true)
			{
			}
			switch (0)
			{
			default:
				for (;;)
				{
					IL_003F:
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0079:
						num = 6;
						break;
					case 1:
						goto IL_005F;
					default:
						goto IL_005F;
					}
					List<CellRange> list;
					for (;;)
					{
						IL_0018:
						int num2;
						int num3;
						int num4;
						switch (num)
						{
						case 0:
						{
							if (num2 >= num3)
							{
								num = 5;
								continue;
							}
							XlsRange xlsRange = list[num2];
							xlsRange.Replace(oldValue, newValues, isVertical);
							num2++;
							num = 2;
							continue;
						}
						case 1:
							goto IL_00A7;
						case 2:
							goto IL_00A7;
						case 3:
							num4 = list.Count;
							goto IL_00E8;
						case 4:
							if (list == null)
							{
								goto IL_0079;
							}
							num = 3;
							continue;
						case 5:
							return;
						case 6:
							num = 7;
							continue;
						case 7:
							num4 = 0;
							goto IL_00E8;
						}
						goto IL_003F;
						IL_00A7:
						num = 0;
						continue;
						IL_00E8:
						num3 = num4;
						num2 = 0;
						num = 1;
					}
					IL_005F:
					if (false)
					{
					}
					list = this.ᜀ(oldValue);
					num = 4;
					goto IL_0018;
				}
				return;
			}
		}

		/// <summary>
		/// Replaces cells' values with new data.
		/// </summary>
		/// <param name="oldValue">String value to replace.</param>
		/// <param name="newValues">Array of new values.</param>
		/// <param name="isVertical">
		/// Indicates whether array should be inserted vertically.
		/// </param>
		// Token: 0x06000706 RID: 1798 RVA: 0x00049C08 File Offset: 0x00048C08
		public void Replace(string oldValue, double[] newValues, bool isVertical)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int num;
					List<CellRange> list;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0071:
						num = 1;
						break;
					default:
						if (false)
						{
						}
						list = this.ᜀ(oldValue);
						num = 3;
						break;
					}
					for (;;)
					{
						int num2;
						int num3;
						int num4;
						switch (num)
						{
						case 0:
							goto IL_009F;
						case 1:
							num = 6;
							continue;
						case 2:
							goto IL_009F;
						case 3:
							if (list == null)
							{
								goto IL_0071;
							}
							num = 5;
							continue;
						case 4:
							return;
						case 5:
							if (true)
							{
							}
							num2 = list.Count;
							goto IL_00E8;
						case 6:
							num2 = 0;
							goto IL_00E8;
						case 7:
						{
							if (num3 >= num4)
							{
								num = 4;
								continue;
							}
							XlsRange xlsRange = list[num3];
							xlsRange.Replace(oldValue, newValues, isVertical);
							num3++;
							num = 0;
							continue;
						}
						}
						break;
						IL_009F:
						num = 7;
						continue;
						IL_00E8:
						num4 = num2;
						num3 = 0;
						num = 2;
					}
				}
				return;
			}
		}

		/// <summary>
		/// Replaces cells' values with new data.
		/// </summary>
		/// <param name="oldValue">String value to replace.</param>
		/// <param name="newValues">Data table with new data.</param>
		/// <param name="columnHeaders">Indicates whether to import field names.</param>
		// Token: 0x06000707 RID: 1799 RVA: 0x00049D10 File Offset: 0x00048D10
		public void Replace(string oldValue, DataTable newValues, bool columnHeaders)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int num;
					List<CellRange> list;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0071:
						num = 4;
						break;
					default:
						if (false)
						{
						}
						list = this.ᜀ(oldValue);
						num = 0;
						break;
					}
					for (;;)
					{
						int num2;
						int num3;
						int num4;
						switch (num)
						{
						case 0:
							if (list == null)
							{
								goto IL_0071;
							}
							num = 1;
							continue;
						case 1:
							if (true)
							{
							}
							num2 = list.Count;
							goto IL_00E8;
						case 2:
							goto IL_009F;
						case 3:
							return;
						case 4:
							num = 6;
							continue;
						case 5:
						{
							if (num3 >= num4)
							{
								num = 3;
								continue;
							}
							XlsRange xlsRange = list[num3];
							xlsRange.Replace(oldValue, newValues, columnHeaders);
							num3++;
							num = 2;
							continue;
						}
						case 6:
							num2 = 0;
							goto IL_00E8;
						case 7:
							goto IL_009F;
						}
						break;
						IL_009F:
						num = 5;
						continue;
						IL_00E8:
						num4 = num2;
						num3 = 0;
						num = 7;
					}
				}
				return;
			}
		}

		/// <summary>
		///  Replaces cells' values with new data.
		/// </summary>
		/// <param name="oldValue">String value to replace.</param>
		/// <param name="column">Data table with new data.</param>
		/// <param name="columnHeaders">Indicates whether to import field names.</param>
		// Token: 0x06000708 RID: 1800 RVA: 0x00049E18 File Offset: 0x00048E18
		public void Replace(string oldValue, DataColumn column, bool columnHeaders)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int num;
					List<CellRange> list;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0071:
						num = 2;
						break;
					default:
						if (false)
						{
						}
						list = this.ᜀ(oldValue);
						num = 1;
						break;
					}
					for (;;)
					{
						int num2;
						int num3;
						int num4;
						switch (num)
						{
						case 0:
							goto IL_009F;
						case 1:
							if (list == null)
							{
								goto IL_0071;
							}
							num = 3;
							continue;
						case 2:
							if (true)
							{
							}
							num = 7;
							continue;
						case 3:
							num2 = list.Count;
							goto IL_00E8;
						case 4:
							return;
						case 5:
						{
							if (num3 >= num4)
							{
								num = 4;
								continue;
							}
							XlsRange xlsRange = list[num3];
							xlsRange.Replace(oldValue, column, columnHeaders);
							num3++;
							num = 6;
							continue;
						}
						case 6:
							goto IL_009F;
						case 7:
							num2 = 0;
							goto IL_00E8;
						}
						break;
						IL_009F:
						num = 5;
						continue;
						IL_00E8:
						num4 = num2;
						num3 = 0;
						num = 0;
					}
				}
				return;
			}
		}

		/// <summary>
		/// Removes worksheet from parernt worksheets collection.
		/// </summary>
		// Token: 0x06000709 RID: 1801 RVA: 0x00049F20 File Offset: 0x00048F20
		public void Remove()
		{
			for (;;)
			{
				base.ParseData();
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜟ != null)
						{
							num = 8;
							continue;
						}
						goto IL_00D1;
					case 1:
						if (this.ᜡ != null)
						{
							num = 3;
							continue;
						}
						goto IL_00F4;
					case 2:
						goto IL_0059;
					case 3:
						this.ᜡ.Clear();
						this.m_book.ᜬ();
						num = 4;
						continue;
					case 4:
						goto IL_00F4;
					case 5:
						if (this.ᜪ != null)
						{
							num = 6;
							continue;
						}
						goto IL_0059;
					case 6:
						this.ᜪ.Clear();
						num = 2;
						continue;
					case 7:
						goto IL_00D1;
					case 8:
						if (true)
						{
						}
						this.ᜟ.Clear();
						num = 7;
						continue;
					}
					break;
					IL_0059:
					num = 1;
					continue;
					IL_00D1:
					num = 5;
					continue;
					IL_00F4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_010A;
					}
				}
			}
			IL_010A:
			if (false)
			{
			}
			this.m_book.InnerWorksheets.InnerRemove(base.Index);
			this.\u1718.ᜂ();
			this.Dispose();
		}

		/// <summary>
		/// Moves worksheet into new position.
		/// </summary>
		/// <param name="destIndex">Destination index.</param>
		// Token: 0x0600070A RID: 1802 RVA: 0x0004A064 File Offset: 0x00049064
		public void MoveWorksheet(int destIndex)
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
			int realIndex = base.RealIndex;
			int num = this.ᜀ(destIndex);
			this.m_book.Objects.Move(realIndex, destIndex);
			XlsWorksheetsCollection innerWorksheets = this.m_book.InnerWorksheets;
			innerWorksheets.Move(base.Index, num);
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x0004A0DC File Offset: 0x000490DC
		private new int ᜀ(int A_0)
		{
			switch (0)
			{
			default:
			{
				IWorksheet worksheet;
				for (;;)
				{
					int num = A_0;
					int objectCount = this.m_book.ObjectCount;
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (num >= objectCount)
							{
								num2 = 2;
								continue;
							}
							worksheet = this.m_book.Objects[num] as IWorksheet;
							num2 = 1;
							continue;
						case 1:
							if (worksheet != null)
							{
								num2 = 5;
								continue;
							}
							num++;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_007B;
							default:
								if (false)
								{
								}
								num2 = 4;
								continue;
							}
							break;
						case 2:
							goto IL_00DC;
						case 3:
							goto IL_00C0;
						case 4:
							if (true)
							{
							}
							goto IL_00C0;
						case 5:
							goto IL_00BE;
						}
						break;
						IL_00C0:
						num2 = 0;
					}
				}
				IL_007B:
				return worksheet.Index;
				IL_00BE:
				goto IL_007B;
				IL_00DC:
				IWorksheets worksheets = this.m_book.Worksheets;
				return worksheets.Count - 1;
			}
			}
		}

		/// <summary>
		/// Set solumn width
		/// </summary>
		/// <param name="columnIndex">Column index.</param>
		/// <param name="width">Width to set.</param>
		// Token: 0x0600070C RID: 1804 RVA: 0x0004A1DC File Offset: 0x000491DC
		public void SetColumnWidth(int columnIndex, double width)
		{
			int num = 17;
			int num2 = 3;
			for (;;)
			{
				spr\u216E spr_u216E;
				switch (num2)
				{
				case 0:
					goto IL_017C;
				case 1:
					return;
				case 2:
				{
					if (columnIndex > this.m_book.MaxColumnCount)
					{
						num2 = 12;
						continue;
					}
					double columnWidth = this.GetColumnWidth(columnIndex);
					num2 = 11;
					continue;
				}
				case 4:
					if (width == 0.0)
					{
						num2 = 10;
						continue;
					}
					spr_u216E.ᜅ((ushort)(width * 256.0));
					sprᜑ.ᜁ(this, columnIndex);
					this.RaiseColumnWidthChangedEvent(columnIndex, width);
					num2 = 5;
					continue;
				case 5:
					goto IL_01A3;
				case 6:
				{
					spr_u216E = (spr\u216E)spr\u175E.ᜀ(TBIFFRecord.ColumnInfo);
					spr\u216E spr_u216E2 = spr_u216E;
					ushort num3;
					spr_u216E.ᜀ(num3 = (ushort)(columnIndex - 1));
					spr_u216E2.ᜄ(num3);
					spr_u216E.ᜃ((ushort)this.m_book.DefaultXFIndex);
					spr_u216E.ᜅ((ushort)(base.AppImplementation.\u1713() * 256.0));
					this.ᜐ[columnIndex] = spr_u216E;
					num2 = 0;
					continue;
				}
				case 7:
					num2 = 2;
					continue;
				case 8:
					goto IL_01A3;
				case 9:
					goto IL_020A;
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_020A;
					default:
						if (false)
						{
						}
						spr_u216E.ᜄ(true);
						num2 = 8;
						continue;
					}
					break;
				case 11:
				{
					double columnWidth;
					if (columnWidth != width)
					{
						num2 = 9;
						continue;
					}
					return;
				}
				case 12:
					goto IL_017A;
				case 13:
					if (spr_u216E == null)
					{
						num2 = 6;
						continue;
					}
					goto IL_017C;
				}
				if (columnIndex >= 1)
				{
					num2 = 7;
					continue;
				}
				break;
				IL_017C:
				num2 = 4;
				continue;
				IL_01A3:
				base.SetChanged();
				num2 = 1;
				continue;
				IL_020A:
				spr_u216E = this.ᜐ[columnIndex];
				if (true)
				{
				}
				num2 = 13;
			}
			IL_0106:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ц♈❊㡌≎㽐", num), RecordTableEnumerator.b("ц♈❊㡌≎㽐獒㱔㥖㵘㹚╜罞በ\u0b62\u0a64ቦըཪ䵬൮ᑰ卲\u1774ቶ൸౺\u187c\u1a7e\uef80ꎂ뒄Ꞇ\ue888\ue58a\ue98c꾎놐ꆒꂔꆖ릘떚", num));
			IL_017A:
			goto IL_0106;
		}

		/// <summary>
		/// Sets column width in pixels.
		/// </summary>
		/// <param name="iColumn">One-based column index.</param>
		/// <param name="value">Width in pixels to set.</param>
		// Token: 0x0600070D RID: 1805 RVA: 0x0004A3F8 File Offset: 0x000493F8
		public void SetColumnWidthInPixels(int iColumn, int value)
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
			base.ParseData();
			double num = this.PixelsToColumnWidth((double)value);
			this.SetColumnWidth(iColumn, num);
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x0004A44C File Offset: 0x0004944C
		protected internal void InnerSetRowHeight(int rowIndex, double height)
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
			this.ᜀ(rowIndex, height, true, MeasureUnits.Point, true);
		}

		/// <summary>
		/// Sets row height in pixels.
		/// </summary>
		/// <param name="rowIndex">One-based row index to set height.</param>
		/// <param name="value">Value in pixels to set.</param>
		// Token: 0x0600070F RID: 1807 RVA: 0x0004A494 File Offset: 0x00049494
		protected internal void SetRowHeightInPixels(int rowIndex, double value)
		{
			int num = 12;
			if (true)
			{
			}
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00D3;
					default:
						if (false)
						{
						}
						if (value < 0.0)
						{
							num2 = 2;
							continue;
						}
						goto IL_00E7;
					}
					break;
				case 1:
					num2 = 5;
					continue;
				case 2:
					goto IL_007F;
				case 4:
					goto IL_00D1;
				case 5:
					if (rowIndex > this.m_book.MaxRowCount)
					{
						num2 = 4;
						continue;
					}
					num2 = 0;
					continue;
				}
				if (rowIndex < 1)
				{
					goto IL_008B;
				}
				num2 = 1;
			}
			IL_007F:
			goto IL_00D3;
			IL_008B:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ぁ⭃ㅅŇ⑉⡋⭍⡏", num), RecordTableEnumerator.b("ᑁ╃⩅㵇⽉汋ⵍㅏ㱑㩓㥕ⱗ穙㹛㭝䁟\u0e61ţᕥ᭧䩩嵫乭ᅯᱱ\u1073噵ίࡹ\u197bώ\uf47f\ue781\uf683ꚅﲇ\ue289\ued8b\ue08d낏ﾑ\uf593\uee95뢗\ue899\uf39b\ue99d肟쮡쪣슥춧튩芫", num));
			IL_00D1:
			goto IL_008B;
			IL_00D3:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㑁╃⩅㵇⽉", num));
			IL_00E7:
			this.ᜀ(rowIndex, value, true, MeasureUnits.Pixel, true);
		}

		/// <summary>
		/// Sets the width of the specified columns. 
		/// </summary>
		/// <param name="columnIndex">Column index</param>
		/// <param name="count">count</param>
		/// <param name="value">Value</param>
		// Token: 0x06000710 RID: 1808 RVA: 0x0004A594 File Offset: 0x00049594
		public void SetColumnWidthInPixels(int columnIndex, int count, int value)
		{
			for (;;)
			{
				base.ParseData();
				double num = this.PixelsToColumnWidth((double)value);
				int num2 = 0;
				int num3 = 1;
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
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0033;
						default:
							if (false)
							{
							}
							this.SetColumnWidth(columnIndex++, num);
							num2++;
							num3 = 3;
							continue;
						}
						break;
					case 1:
						goto IL_0033;
					case 2:
						goto IL_0051;
					case 3:
						goto IL_0033;
					}
					break;
					IL_0033:
					num3 = 0;
				}
			}
			IL_0051:
			if (true)
			{
			}
		}

		/// <summary>
		/// Sets the height of the specified row. 
		/// </summary>
		/// <param name="rowIndex">Row index.</param>
		/// <param name="height">Height.</param>
		// Token: 0x06000711 RID: 1809 RVA: 0x0004A638 File Offset: 0x00049638
		public void SetRowHeight(int rowIndex, double height)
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
			this.InnerSetRowHeight(rowIndex, height);
		}

		/// <summary>
		/// Sets the height of the specified row. 
		/// </summary>
		/// <param name="rowIndex">Row index.</param>
		/// <param name="height">Height.</param>
		// Token: 0x06000712 RID: 1810 RVA: 0x0004A67C File Offset: 0x0004967C
		public void SetRowHeightPixels(int rowIndex, double height)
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
			this.SetRowHeightInPixels(rowIndex, height);
		}

		/// <summary>
		/// Set Row height from Start Row index to End Row index
		/// </summary>
		/// <param name="rowIndex">Row index</param>
		/// <param name="Count">count</param>
		/// <param name="value">Value</param>
		// Token: 0x06000713 RID: 1811 RVA: 0x0004A6C0 File Offset: 0x000496C0
		public void SetRowHeightInPixels(int rowIndex, int count, double value)
		{
			int num = 7;
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00A2;
				case 1:
					goto IL_012A;
				case 2:
					if (count > this.m_book.MaxRowCount)
					{
						goto IL_017E;
					}
					num2 = 6;
					continue;
				case 3:
					num2 = 2;
					continue;
				case 4:
					goto IL_0189;
				case 6:
				{
					if (value < 0.0)
					{
						num2 = 0;
						continue;
					}
					int num3 = 0;
					num2 = 10;
					continue;
				}
				case 7:
					num2 = 9;
					continue;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_017E;
					default:
						if (false)
						{
						}
						goto IL_0143;
					}
					break;
				case 9:
					if (rowIndex > this.m_book.MaxRowCount)
					{
						num2 = 1;
						continue;
					}
					num2 = 13;
					continue;
				case 10:
					goto IL_0143;
				case 11:
				{
					int num3;
					if (num3 >= count)
					{
						num2 = 12;
						continue;
					}
					this.ᜀ(rowIndex++, value, true, MeasureUnits.Pixel, true);
					num3++;
					num2 = 8;
					continue;
				}
				case 12:
					return;
				case 13:
					if (count >= rowIndex)
					{
						num2 = 3;
						continue;
					}
					goto IL_01A7;
				}
				if (true)
				{
				}
				if (rowIndex >= 1)
				{
					num2 = 7;
					continue;
				}
				goto IL_00A7;
				IL_0143:
				num2 = 11;
				continue;
				IL_017E:
				num2 = 4;
			}
			IL_00A2:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("䬼帾ⵀ㙂⁄", num));
			IL_00A7:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("漼倾㙀捂\u0c44⥆ⵈ⹊㕌", num), RecordTableEnumerator.b("䬼帾ⵀ㙂⁄杆⩈⩊⍌ⅎ㹐❒畔㕖㱘筚ㅜ㩞በ\u1062䕤፦Ũ੪\u036c佮䁰卲ᑴ\u1976ᵸ孺\u1a7cൾ\ue480\ue282\uf184\ue286ﮈꮊ歷\ue78e\uf090ﶒ떔殺\uf898\ue39a붜\ued9e캠풢薤캦잨쾪좬\ud7ae", num));
			IL_012A:
			goto IL_00A7;
			IL_0189:
			IL_01A7:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("砼儾╀捂ᝄ⡆㹈歊ьⅎ㕐㙒ⵔ", num), RecordTableEnumerator.b("欼帾ⵀ㙂⁄杆⩈⩊⍌ⅎ㹐❒畔㕖㱘筚ㅜ㩞በ\u1062䕤፦Ũ੪\u036c佮≰ݲᑴն൸孺\u0f7cၾ\uf680ꎂ\uec84\ue986\ued88\uee8a\uf58c꾎\uf090ﶒ\uf194랖ﺘ\ue99a\uf89cﺞ햠욢\ud7a4螦\udda8쎪첬솮醰\udeb2풴쾶馸즺튼좾\ue1c0ꫂꯄꏆ곈돊", num));
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x0004A898 File Offset: 0x00049898
		protected internal IXLSRange FindOne(string findValue, FindType flags)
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
			return this.ᜀ(findValue, flags, ExcelFindOptions.None);
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x0004A8DC File Offset: 0x000498DC
		internal IXLSRange ᜁ(string A_0, FindType A_1)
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
			return this.ᜁ(A_0, A_1, false);
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x0004A920 File Offset: 0x00049920
		internal IXLSRange ᜁ(string A_0, FindType A_1, bool A_2)
		{
			for (;;)
			{
				this.m_book.IsStartsOrEndsWith = new bool?(true);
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
					num = 3;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 1;
						continue;
					case 1:
						goto IL_007F;
					case 2:
						goto IL_0074;
					case 3:
						if (!A_2)
						{
							num = 0;
							continue;
						}
						if (true)
						{
						}
						num = 2;
						continue;
					}
					break;
				}
			}
			IL_0074:
			ExcelFindOptions excelFindOptions = ExcelFindOptions.None;
			goto IL_0082;
			IL_007F:
			excelFindOptions = ExcelFindOptions.MatchCase;
			IL_0082:
			ExcelFindOptions excelFindOptions2 = excelFindOptions;
			return this.ᜀ(A_0, A_1, excelFindOptions2);
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x0004A9BC File Offset: 0x000499BC
		internal new IXLSRange ᜀ(string A_0, FindType A_1)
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
			return this.ᜀ(A_0, A_1, false);
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x0004AA00 File Offset: 0x00049A00
		internal new IXLSRange ᜀ(string A_0, FindType A_1, bool A_2)
		{
			if (true)
			{
			}
			for (;;)
			{
				this.m_book.IsStartsOrEndsWith = new bool?(false);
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
					num = 3;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0074;
					case 1:
						num = 2;
						continue;
					case 2:
						goto IL_007F;
					case 3:
						if (!A_2)
						{
							num = 1;
							continue;
						}
						num = 0;
						continue;
					}
					break;
				}
			}
			IL_0074:
			ExcelFindOptions excelFindOptions = ExcelFindOptions.None;
			goto IL_0082;
			IL_007F:
			excelFindOptions = ExcelFindOptions.MatchCase;
			IL_0082:
			ExcelFindOptions excelFindOptions2 = excelFindOptions;
			return this.ᜀ(A_0, A_1, excelFindOptions2);
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x0004AA9C File Offset: 0x00049A9C
		internal new IXLSRange ᜀ(string A_0, FindType A_1, ExcelFindOptions A_2)
		{
			IXLSRange[] array = this.ᜀ(this.AllocatedRange, A_0, A_1, A_2, true);
			if (array != null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0016;
				}
				if (false)
				{
				}
				return array[0];
			}
			IL_0016:
			if (true)
			{
			}
			return null;
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x0004AAF4 File Offset: 0x00049AF4
		protected internal IXLSRange FindOne(double findValue, FindType flags)
		{
			IXLSRange[] array = this.Find(this.AllocatedRange, findValue, flags, true);
			if (array != null)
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
					return array[0];
				}
			}
			return null;
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x0004AB4C File Offset: 0x00049B4C
		protected internal IXLSRange FindOne(bool findValue)
		{
			int num = 0;
			IXLSRange[] array;
			for (;;)
			{
				switch (num)
				{
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						if (array == null)
						{
							num = 2;
							continue;
						}
						goto IL_0081;
					}
					break;
				case 2:
					goto IL_007C;
				}
				IL_001C:
				array = this.Find(this.AllocatedRange as XlsRange, findValue ? 1 : 0, false, true);
				num = 1;
				continue;
				goto IL_001C;
			}
			IL_007C:
			if (true)
			{
			}
			return null;
			IL_0081:
			return array[0];
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x0004ABE0 File Offset: 0x00049BE0
		protected internal IXLSRange FindOne(DateTime findValue)
		{
			double num = UtilityMethods.ᜀ(findValue);
			IXLSRange[] array = this.Find(this.AllocatedRange, num, FindType.Number, true);
			if (array != null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0025;
				}
				if (false)
				{
				}
				return array[0];
			}
			if (true)
			{
			}
			IL_0025:
			return null;
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x0004AC40 File Offset: 0x00049C40
		protected internal IXLSRange FindOne(TimeSpan findValue)
		{
			double num = (double)findValue.Days + (double)(findValue.Hours * 360000 + findValue.Minutes * 6000 + findValue.Seconds * 100 + findValue.Milliseconds) / 8640000.0;
			IXLSRange[] array = this.Find(this.AllocatedRange, num, FindType.Number, true);
			if (array != null)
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
					return array[0];
				}
			}
			return null;
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x0004ACDC File Offset: 0x00049CDC
		protected internal CellRange[] FindAll(string findValue, FindType flags)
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
			return this.ᜁ(findValue, flags, ExcelFindOptions.None);
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x0004AD20 File Offset: 0x00049D20
		internal CellRange[] ᜁ(string A_0, FindType A_1, ExcelFindOptions A_2)
		{
			int num = 2;
			List<CellRange> list;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00CF;
				case 1:
					goto IL_00BB;
				case 3:
				{
					CellRange[] array;
					if (array != null)
					{
						goto IL_0084;
					}
					goto IL_00D1;
				}
				case 4:
					num = 5;
					continue;
				case 5:
				{
					if (A_0.Length == 0)
					{
						num = 1;
						continue;
					}
					CellRange[] array = this.ᜀ(this.AllocatedRange as XlsRange, A_0, A_1, A_2, false);
					list = new List<CellRange>();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0084;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num = 3;
						continue;
					}
					break;
				}
				case 6:
				{
					CellRange[] array;
					list.AddRange(array);
					num = 0;
					continue;
				}
				}
				if (A_0 != null)
				{
					num = 4;
					continue;
				}
				break;
				IL_0084:
				num = 6;
			}
			IL_0091:
			return null;
			IL_00BB:
			goto IL_0091;
			IL_00CF:
			IL_00D1:
			return list.ToArray();
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x0004AE04 File Offset: 0x00049E04
		protected internal CellRange[] FindAll(double findValue, FindType flags)
		{
			int num = 6;
			switch (0)
			{
			default:
			{
				List<CellRange> list;
				for (;;)
				{
					bool flag = (flags & FindType.FormulaValue) == FindType.FormulaValue;
					bool flag2 = (flags & FindType.Number) == FindType.Number;
					int num2 = 3;
					for (;;)
					{
						CellRange[] array;
						switch (num2)
						{
						case 0:
							goto IL_00F2;
						case 1:
							num2 = 4;
							continue;
						case 2:
							if (array != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_0109;
						case 3:
							if (!flag)
							{
								num2 = 1;
								continue;
							}
							goto IL_0065;
						case 4:
							if (flag2)
							{
								goto IL_0065;
							}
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
								num2 = 0;
								continue;
							}
							break;
						case 5:
							goto IL_0107;
						case 6:
							list.AddRange(array);
							num2 = 5;
							continue;
						}
						break;
						IL_0065:
						array = this.Find(this.AllocatedRange, findValue, flags, false);
						list = new List<CellRange>();
						num2 = 2;
					}
				}
				IL_00F2:
				throw new ArgumentException(RecordTableEnumerator.b("氻弽㈿⍁⥃⍅㱇⽉㹋湍㥏⅑瑓㡕㝗⹙籛⡝ş\u0e61\u0d63ɥ䙧", num));
				IL_0107:
				IL_0109:
				return list.ToArray();
			}
			}
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x0004AF20 File Offset: 0x00049F20
		protected internal List<CellRange> FindAll(bool findValue)
		{
			int num = 0;
			List<CellRange> list;
			for (;;)
			{
				CellRange[] array;
				switch (num)
				{
				case 1:
					goto IL_0034;
				case 2:
					if (array != null)
					{
						num = 1;
						continue;
					}
					goto IL_007E;
				case 3:
					if (true)
					{
					}
					goto IL_007E;
				}
				array = this.Find(this.AllocatedRange as XlsRange, findValue ? 1 : 0, false, false);
				list = new List<CellRange>();
				num = 2;
				continue;
				IL_0034:
				list.AddRange(array);
				num = 3;
				continue;
				IL_007E:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0034;
				default:
					goto IL_0094;
				}
			}
			IL_0094:
			if (false)
			{
			}
			return list;
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x0004AFC8 File Offset: 0x00049FC8
		protected internal CellRange[] FindAll(DateTime findValue)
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
			double num = UtilityMethods.ᜀ(findValue);
			return this.FindAll(num, FindType.Number | FindType.FormulaValue);
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x0004B014 File Offset: 0x0004A014
		protected internal CellRange[] FindAll(TimeSpan findValue)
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
			double totalDays = findValue.TotalDays;
			return this.FindAll(totalDays, FindType.Number | FindType.FormulaValue);
		}

		/// <summary>
		/// Save worksheet to file.
		/// </summary>
		/// <param name="fileName">File name.</param>
		/// <param name="separator">Seperator.</param>
		// Token: 0x06000724 RID: 1828 RVA: 0x0004B060 File Offset: 0x0004A060
		public void SaveToFile(string fileName, string separator)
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
			this.SaveToFile(fileName, separator, Encoding.Unicode);
		}

		/// <summary>
		/// Save worksheet to file..
		/// </summary>
		/// <param name="fileName">File name.</param>
		/// <param name="separator">Seperator.</param>
		/// <param name="encoding">Encoding to use.</param>
		// Token: 0x06000725 RID: 1829 RVA: 0x0004B0A8 File Offset: 0x0004A0A8
		public void SaveToFile(string fileName, string separator, Encoding encoding)
		{
			int num = 14;
			switch (0)
			{
			default:
			{
				int num2 = 2;
				for (;;)
				{
					string directoryName;
					FileStream fileStream;
					string fullPath;
					switch (num2)
					{
					case 0:
						if (directoryName.Length > 0)
						{
							num2 = 13;
							continue;
						}
						goto IL_00DC;
					case 1:
						if (directoryName != null)
						{
							num2 = 12;
							continue;
						}
						goto IL_00DC;
					case 3:
					{
						FileAttributes attributes;
						if ((attributes & FileAttributes.ReadOnly) != (FileAttributes)0)
						{
							num2 = 18;
							continue;
						}
						goto IL_0294;
					}
					case 4:
						if (separator != null)
						{
							num2 = 9;
							continue;
						}
						goto IL_00C8;
					case 5:
						goto IL_00DC;
					case 6:
						try
						{
							this.SaveToStream(fileStream, separator, encoding);
							fileStream.Close();
							return;
						}
						finally
						{
							num2 = 2;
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
										((IDisposable)fileStream).Dispose();
										num2 = 1;
										continue;
									}
									break;
								case 1:
									goto IL_01FC;
								}
								IL_01C3:
								if (fileStream != null)
								{
									num2 = 0;
									continue;
								}
								break;
								goto IL_01C3;
							}
							IL_01FC:;
						}
						goto IL_01FF;
					case 7:
						goto IL_01FF;
					case 8:
						if (separator == string.Empty)
						{
							num2 = 17;
							continue;
						}
						num2 = 14;
						continue;
					case 9:
						num2 = 8;
						continue;
					case 10:
						goto IL_008D;
					case 11:
						if (!Directory.Exists(directoryName))
						{
							num2 = 7;
							continue;
						}
						goto IL_00DC;
					case 12:
						num2 = 0;
						continue;
					case 13:
						num2 = 11;
						continue;
					case 14:
						if (fileName.Length == 0)
						{
							num2 = 15;
							continue;
						}
						fullPath = Path.GetFullPath(fileName);
						directoryName = Path.GetDirectoryName(fullPath);
						num2 = 19;
						continue;
					case 15:
						goto IL_025F;
					case 16:
					{
						FileAttributes attributes = File.GetAttributes(fullPath);
						num2 = 3;
						continue;
					}
					case 17:
						goto IL_018C;
					case 18:
						goto IL_015F;
					case 19:
						if (File.Exists(fullPath))
						{
							num2 = 16;
							continue;
						}
						goto IL_0294;
					}
					if (true)
					{
					}
					if (fileName == null)
					{
						num2 = 10;
						continue;
					}
					num2 = 4;
					continue;
					IL_00DC:
					fileStream = new FileStream(fullPath, FileMode.Create);
					num2 = 6;
					continue;
					IL_01FF:
					Directory.CreateDirectory(directoryName);
					num2 = 5;
					continue;
					IL_0294:
					num2 = 1;
				}
				IL_008D:
				throw new ArgumentNullException(RecordTableEnumerator.b("Ƀ⽅⑇⽉≋⽍㵏㝑", num));
				IL_00C8:
				throw new ArgumentNullException(RecordTableEnumerator.b("㝃⍅㡇⭉㹋⽍\u244f㵑♓", num));
				IL_015F:
				throw new IOException(RecordTableEnumerator.b("Ƀ⽅⑇⽉汋❍⍏牑♓㍕㥗㹙㍛そ\u0c5f᭡䡣䙥୧୩ɫ乭ṯᵱs噵\u1a77ό屻ൽ\ue17f\uf481\ue183\ue285ꚇ", num));
				IL_018C:
				goto IL_00C8;
				IL_025F:
				throw new ArgumentException(RecordTableEnumerator.b("Ƀ⽅⑇⽉汋Mㅏ㽑ㅓ癕㭗㭙㉛そཟᙡ䑣ѥ൧䩩५\u036doٱ൳塵", num));
			}
			}
		}

		/// <summary>
		/// Save worksheet to stream.
		/// </summary>
		/// <param name="stream">Stream object.</param>
		/// <param name="separator">Seperator.</param>
		// Token: 0x06000726 RID: 1830 RVA: 0x0004B388 File Offset: 0x0004A388
		public void SaveToStream(Stream stream, string separator)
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
			this.SaveToStream(stream, separator, Encoding.Unicode);
		}

		/// <summary>
		/// Save worksheet to stream.
		/// </summary>
		/// <param name="stream">Stream to save.</param>
		/// <param name="separator">Current seperator.</param>
		/// <param name="encoding">Encoding to use.</param>
		// Token: 0x06000727 RID: 1831 RVA: 0x0004B3D0 File Offset: 0x0004A3D0
		public void SaveToStream(Stream stream, string separator, Encoding encoding)
		{
			int num = 10;
			StreamWriter streamWriter;
			for (;;)
			{
				IL_0009:
				switch (0)
				{
				default:
				{
					int num2 = 10;
					for (;;)
					{
						int num3;
						int num5;
						switch (num2)
						{
						case 0:
							if (true)
							{
							}
							if (separator != null)
							{
								num2 = 16;
								continue;
							}
							goto IL_01C6;
						case 1:
							goto IL_0090;
						case 2:
							goto IL_017B;
						case 3:
							goto IL_0152;
						case 4:
						{
							if (num3 > this.m_iLastColumn)
							{
								num2 = 12;
								continue;
							}
							long num4 = sprṔ.ᜀ(num3, num5);
							XlsWorksheet.TRangeValueType trangeValueType = this.ᜏ.ᜃ(num5, num3);
							string text = string.Empty;
							num2 = 15;
							continue;
						}
						case 5:
						{
							long num4;
							string text = this.ᜏ.GetValue(num4, num5, num3, this.Range);
							streamWriter.Write(text);
							num2 = 3;
							continue;
						}
						case 6:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0009;
							default:
								if (false)
								{
								}
								goto IL_017B;
							}
							break;
						case 7:
							if (num5 > this.m_iLastRow)
							{
								num2 = 8;
								continue;
							}
							num2 = 11;
							continue;
						case 8:
							goto IL_019F;
						case 9:
							goto IL_0101;
						case 11:
							if (!this.ᜁ(num5, false))
							{
								num2 = 19;
								continue;
							}
							goto IL_01DA;
						case 12:
							goto IL_01DA;
						case 13:
							goto IL_0211;
						case 14:
							if (num3 != this.m_iLastColumn)
							{
								num2 = 17;
								continue;
							}
							goto IL_0211;
						case 15:
						{
							XlsWorksheet.TRangeValueType trangeValueType;
							if (trangeValueType != XlsWorksheet.TRangeValueType.Blank)
							{
								num2 = 5;
								continue;
							}
							goto IL_0152;
						}
						case 16:
							num2 = 21;
							continue;
						case 17:
							streamWriter.Write(separator);
							num2 = 13;
							continue;
						case 18:
							goto IL_0101;
						case 19:
							num3 = this.m_iFirstColumn;
							num2 = 18;
							continue;
						case 20:
							goto IL_00FC;
						case 21:
							if (separator.Length == 0)
							{
								num2 = 20;
								continue;
							}
							base.ParseData();
							streamWriter = new StreamWriter(stream, encoding);
							num5 = this.m_iFirstRow;
							num2 = 2;
							continue;
						}
						if (stream == null)
						{
							num2 = 1;
							continue;
						}
						num2 = 0;
						continue;
						IL_0101:
						num2 = 4;
						continue;
						IL_0152:
						num2 = 14;
						continue;
						IL_017B:
						num2 = 7;
						continue;
						IL_01DA:
						streamWriter.WriteLine();
						num5++;
						num2 = 6;
						continue;
						IL_0211:
						num3++;
						num2 = 9;
					}
					break;
				}
				}
			}
			IL_0090:
			throw new ArgumentException(RecordTableEnumerator.b("㌿㙁㙃⍅⥇❉", num));
			IL_00FC:
			goto IL_01C6;
			IL_019F:
			streamWriter.Flush();
			stream.Flush();
			return;
			IL_01C6:
			throw new ArgumentException(RecordTableEnumerator.b("㌿❁㑃⍅㩇⭉㡋⅍≏", num));
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x0004B6B8 File Offset: 0x0004A6B8
		public void SaveToHtml(string fileName, HTMLOptions saveOption)
		{
			int num = 5;
			switch (0)
			{
			default:
			{
				int num2 = 13;
				for (;;)
				{
					string fullPath;
					FileStream fileStream;
					string text;
					switch (num2)
					{
					case 0:
						if (File.Exists(fullPath))
						{
							num2 = 18;
							continue;
						}
						goto IL_025C;
					case 1:
						num2 = 5;
						continue;
					case 2:
						if (base.HasPictures)
						{
							num2 = 12;
							continue;
						}
						goto IL_00D1;
					case 3:
						try
						{
							sprᯟ sprᯟ = new sprᯟ();
							sprᯟ.ᜀ(fileStream, this, text, saveOption);
							fileStream.Close();
							return;
						}
						finally
						{
							num2 = 0;
							for (;;)
							{
								IL_01AD:
								switch (num2)
								{
								case 1:
									((IDisposable)fileStream).Dispose();
									num2 = 2;
									continue;
								case 2:
									goto IL_01FB;
								}
								while (fileStream != null)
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
										num2 = 1;
										goto IL_01AD;
									}
								}
								break;
							}
							IL_01FB:;
						}
						goto IL_01FE;
					case 4:
						if (Directory.Exists(text))
						{
							num2 = 8;
							continue;
						}
						Directory.CreateDirectory(text);
						num2 = 11;
						continue;
					case 5:
						if (saveOption.ImagePath.Equals(string.Empty))
						{
							num2 = 14;
							continue;
						}
						goto IL_00D1;
					case 6:
						if (saveOption.ImagePath != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_009B;
					case 7:
						goto IL_010B;
					case 8:
						Directory.Delete(text, true);
						Directory.CreateDirectory(text);
						num2 = 10;
						continue;
					case 9:
						if (fileName.Length == 0)
						{
							num2 = 7;
							continue;
						}
						fullPath = Path.GetFullPath(fileName);
						num2 = 0;
						continue;
					case 10:
						goto IL_01FE;
					case 11:
						goto IL_01FE;
					case 12:
						num2 = 6;
						continue;
					case 14:
						goto IL_009B;
					case 15:
						goto IL_00D1;
					case 16:
						goto IL_0081;
					case 17:
						goto IL_025C;
					case 18:
						File.Delete(fullPath);
						num2 = 17;
						continue;
					}
					if (fileName == null)
					{
						num2 = 16;
						continue;
					}
					num2 = 9;
					continue;
					IL_009B:
					num2 = 4;
					continue;
					IL_00D1:
					fileStream = new FileStream(fileName, FileMode.CreateNew);
					num2 = 3;
					continue;
					IL_01FE:
					string name = new DirectoryInfo(text).Name;
					saveOption.ImagePath = name;
					if (true)
					{
					}
					num2 = 15;
					continue;
					IL_025C:
					string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fullPath);
					text = Path.Combine(Path.GetDirectoryName(fullPath), string.Format(RecordTableEnumerator.b("䀺\u0d3c䈾Ṁ╂ⱄ⭆ⱈ㡊", num), fileNameWithoutExtension));
					num2 = 2;
				}
				IL_0081:
				throw new ArgumentNullException(RecordTableEnumerator.b("紺吼匾⑀ⵂ⑄⩆ⱈ", num));
				IL_010B:
				throw new ArgumentException(RecordTableEnumerator.b("紺吼匾⑀\u0d42⑄⩆ⱈ歊⹌⹎㽐㵒㩔⍖祘㥚㡜罞Ѡ\u0e62ᕤ፦\u1068䕪", num));
			}
			}
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x0004B9B4 File Offset: 0x0004A9B4
		public void SaveToHtml(Stream stream, HTMLOptions saveOption)
		{
			int num = 8;
			sprᯟ sprᯟ;
			string text;
			for (;;)
			{
				sprᯟ = new sprᯟ();
				text = null;
				int num2 = 3;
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
							if (true)
							{
							}
							if (saveOption.ImagePath == null)
							{
								goto IL_00EC;
							}
							break;
						}
						num2 = 5;
						continue;
					case 1:
						if (saveOption.ImagePath != null)
						{
							num2 = 4;
							continue;
						}
						goto IL_0054;
					case 2:
						num2 = 1;
						continue;
					case 3:
						if (!Directory.Exists(saveOption.ImagePath))
						{
							num2 = 2;
							continue;
						}
						goto IL_0054;
					case 4:
						goto IL_00D1;
					case 5:
						text = Path.GetFullPath(saveOption.ImagePath);
						num2 = 6;
						continue;
					case 6:
						goto IL_00EA;
					}
					break;
					IL_0054:
					num2 = 0;
				}
			}
			IL_00D1:
			throw new ArgumentException(RecordTableEnumerator.b("眽ⴿ⍁⍃⍅桇ᩉⵋ㩍㡏牑こ㥕㵗⥙㉛祝ᑟ䉡ţṥŧᥩᡫ", num));
			IL_00EA:
			IL_00EC:
			sprᯟ.ᜀ(stream, this, text, saveOption);
			stream.Close();
		}

		/// <summary>
		/// Save to HTML file.
		/// </summary>
		/// <param name="filename">File name</param>
		// Token: 0x0600072A RID: 1834 RVA: 0x0004BAC0 File Offset: 0x0004AAC0
		public void SaveToHtml(string filename)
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
			this.SaveToHtml(filename, HTMLOptions.Default);
		}

		/// <summary>
		/// Save to HTML stream.
		/// </summary>
		/// <param name="stream">Stream object</param>
		// Token: 0x0600072B RID: 1835 RVA: 0x0004BB08 File Offset: 0x0004AB08
		public void SaveToHtml(Stream stream)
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
			this.SaveToHtml(stream, HTMLOptions.Default);
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x0004BB50 File Offset: 0x0004AB50
		public void SetDefaultColumnStyle(int columnIndex, IStyle defaultStyle)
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
			this.ᜀ(columnIndex, columnIndex, defaultStyle, this.ᜐ, new XlsWorksheet.ᜀ(this.ᜄ), false);
			sprᜑ.ᜀ(this, columnIndex);
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x0004BBB0 File Offset: 0x0004ABB0
		public void SetDefaultColumnStyle(int firstColumnIndex, int lastColumnIndex, IStyle defaultStyle)
		{
			for (;;)
			{
				base.ParseData();
				ushort num = (ushort)this.ᜀ(defaultStyle);
				int num2 = firstColumnIndex;
				int num3 = 3;
				for (;;)
				{
					spr\u2502 spr_u;
					switch (num3)
					{
					case 0:
						spr_u = this.ᜄ(num2);
						goto IL_006E;
					case 1:
						goto IL_0049;
					case 2:
						if (true)
						{
						}
						if (spr_u == null)
						{
							num3 = 0;
							continue;
						}
						goto IL_0049;
					case 3:
						goto IL_00A4;
					case 4:
						if (num2 > lastColumnIndex)
						{
							num3 = 5;
							continue;
						}
						spr_u = this.ᜐ[num2];
						num3 = 2;
						continue;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_006E;
						default:
							goto IL_00D4;
						}
						break;
					case 6:
						goto IL_00A4;
					}
					break;
					IL_0049:
					spr_u.ᜁ(num);
					this.ᜀ(num2, num);
					num2++;
					num3 = 6;
					continue;
					IL_006E:
					num3 = 1;
					continue;
					IL_00A4:
					num3 = 4;
				}
			}
			IL_00D4:
			if (false)
			{
			}
			sprᜑ.ᜁ(this, firstColumnIndex);
			sprᜑ.ᜁ(this, lastColumnIndex);
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x0004BCA8 File Offset: 0x0004ACA8
		public void SetDefaultRowStyle(int rowIndex, IStyle defaultStyle)
		{
			switch (0)
			{
			default:
			{
				ushort num;
				sprᱧ sprᱧ;
				for (;;)
				{
					num = (ushort)this.ᜀ(defaultStyle);
					sprᜑ.ᜀ(this, rowIndex);
					rowIndex--;
					sprᱧ = sprᜑ.ᜀ(this, rowIndex, true);
					int num2 = 3;
					for (;;)
					{
						int num3;
						CellRange[] cells;
						switch (num2)
						{
						case 0:
							goto IL_0079;
						case 1:
							goto IL_009D;
						case 2:
							if (true)
							{
							}
							if (num3 >= cells.Length)
							{
								num2 = 1;
								continue;
							}
							goto IL_009F;
						case 3:
							if (this.Rows.Length > 0)
							{
								num2 = 5;
								continue;
							}
							goto IL_0111;
						case 4:
							goto IL_0079;
						case 5:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_009F;
							default:
								if (false)
								{
								}
								cells = this.Rows[rowIndex].Cells;
								num3 = 0;
								num2 = 0;
								continue;
							}
							break;
						}
						break;
						IL_0079:
						num2 = 2;
						continue;
						IL_009F:
						IXLSRange ixlsrange = cells[num3];
						sprᱧ.ᜁ(rowIndex, ixlsrange.Column - 1, (int)num, base.AppImplementation.ᜨ());
						num3++;
						num2 = 4;
					}
				}
				IL_009D:
				IL_0111:
				sprᱧ.ᜀ(num);
				return;
			}
			}
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x0004BDD0 File Offset: 0x0004ADD0
		public void SetDefaultRowStyle(int firstRowIndex, int lastRowIndex, IStyle defaultStyle)
		{
			for (;;)
			{
				IL_0000:
				switch (0)
				{
				default:
					for (;;)
					{
						ushort num = (ushort)this.ᜀ(defaultStyle);
						sprᜑ.ᜀ(this, firstRowIndex);
						sprᜑ.ᜀ(this, lastRowIndex);
						firstRowIndex--;
						lastRowIndex--;
						int num2 = firstRowIndex;
						int num3 = 4;
						for (;;)
						{
							sprᱧ sprᱧ;
							switch (num3)
							{
							case 0:
								if (num2 > lastRowIndex)
								{
									num3 = 7;
									continue;
								}
								sprᱧ = sprᜑ.ᜀ(this, num2, true);
								num3 = 1;
								continue;
							case 1:
								if (this.Rows.Length > 0)
								{
									num3 = 6;
									continue;
								}
								goto IL_0070;
							case 2:
								goto IL_0070;
							case 3:
								goto IL_0151;
							case 4:
								goto IL_0113;
							case 5:
								goto IL_0113;
							case 6:
							{
								CellRange[] cells = this.Rows[num2].Cells;
								int num4 = 0;
								num3 = 8;
								continue;
							}
							case 7:
								return;
							case 8:
								goto IL_0151;
							case 9:
							{
								CellRange[] cells;
								int num4;
								if (num4 >= cells.Length)
								{
									num3 = 2;
									continue;
								}
								if (true)
								{
								}
								IXLSRange ixlsrange = cells[num4];
								sprᱧ.ᜁ(num2, ixlsrange.Column - 1, (int)num, base.AppImplementation.ᜨ());
								num4++;
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0000;
								default:
									if (false)
									{
									}
									num3 = 3;
									continue;
								}
								break;
							}
							}
							break;
							IL_0070:
							sprᱧ.ᜀ(num);
							num2++;
							num3 = 5;
							continue;
							IL_0113:
							num3 = 0;
							continue;
							IL_0151:
							num3 = 9;
						}
					}
					break;
				}
			}
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x0004BF60 File Offset: 0x0004AF60
		private new void ᜀ(int A_0, ushort A_1)
		{
			for (;;)
			{
				int num = this.CellRecords.FirstRow - 1;
				int num2 = 7;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						spr\u23A5 spr_u23A;
						if (spr_u23A != null)
						{
							num2 = 9;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0149;
						default:
							if (false)
							{
							}
							spr_u23A = this.ᜏ.ᜁ(num + 1, A_0, TBIFFRecord.Blank);
							spr_u23A.ᜀ(A_1);
							this.ᜏ.ᜀ(spr_u23A, false);
							num2 = 4;
							continue;
						}
						break;
					}
					case 1:
						num2 = 3;
						continue;
					case 2:
					{
						if (num > this.CellRecords.LastRow)
						{
							num2 = 11;
							continue;
						}
						sprᱧ sprᱧ = sprᜑ.ᜀ(this, num, false);
						num2 = 5;
						continue;
					}
					case 3:
					{
						sprᱧ sprᱧ;
						if (sprᱧ.ᜇ() != 0)
						{
							if (true)
							{
							}
							num2 = 6;
							continue;
						}
						goto IL_0145;
					}
					case 4:
						goto IL_0145;
					case 5:
					{
						sprᱧ sprᱧ;
						if (sprᱧ != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_0145;
					}
					case 6:
					{
						spr\u23A5 spr_u23A = this.ᜏ.ᜄ(num + 1, A_0);
						num2 = 0;
						continue;
					}
					case 7:
						goto IL_00FB;
					case 8:
						goto IL_00FB;
					case 9:
					{
						spr\u23A5 spr_u23A;
						spr_u23A.ᜀ(A_1);
						this.ᜏ.ᜀ(spr_u23A, false);
						num2 = 10;
						continue;
					}
					case 10:
						goto IL_0145;
					case 11:
						return;
					}
					break;
					IL_00FB:
					num2 = 2;
					continue;
					IL_0149:
					num2 = 8;
					continue;
					IL_0145:
					num++;
					goto IL_0149;
				}
			}
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x0004C0F4 File Offset: 0x0004B0F4
		public IStyle GetDefaultColumnStyle(int columnIndex)
		{
			int num = 12;
			spr\u2502 spr_u;
			for (;;)
			{
				base.ParseData();
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00E0:
					num2 = 7;
					break;
				default:
					if (false)
					{
					}
					num2 = 6;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0074;
					case 1:
						if (spr_u == null)
						{
							num2 = 3;
							continue;
						}
						goto IL_00E0;
					case 2:
						goto IL_00D6;
					case 3:
						num2 = 0;
						continue;
					case 4:
						if (columnIndex > this.m_book.MaxColumnCount)
						{
							num2 = 2;
							continue;
						}
						spr_u = this.ᜐ[columnIndex];
						num2 = 1;
						continue;
					case 5:
						num2 = 4;
						continue;
					case 6:
						if (columnIndex >= 1)
						{
							num2 = 5;
							continue;
						}
						goto IL_00F3;
					case 7:
						goto IL_00EB;
					}
					break;
				}
			}
			IL_0074:
			int num3 = this.m_book.DefaultXFIndex;
			goto IL_012A;
			IL_00D6:
			if (true)
			{
			}
			goto IL_00F3;
			IL_00EB:
			num3 = (int)spr_u.ᜃ();
			goto IL_012A;
			IL_00F3:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⭁\u0743⥅⑇㽉⅋⁍᥏㱑こ㍕⁗", num), RecordTableEnumerator.b("ᑁ╃⩅㵇⽉汋ⵍㅏ㱑㩓㥕ⱗ穙㹛㭝䁟\u0e61ţᕥ᭧䩩ᡫ٭ᅯᱱ味䝵塷᭹ቻ\u1a7dꁿ\ue581\uf683\ue385\ue987ﺉ\ue98bﲍ낏\ue691ﲓ\uf795\uf697몙", num) + this.m_book.MaxColumnCount);
			IL_012A:
			int num4 = num3;
			return new AddtionalFormatWrapper(this.m_book, num4);
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x0004C238 File Offset: 0x0004B238
		public IStyle GetDefaultRowStyle(int rowIndex)
		{
			int num = 0;
			int num2 = 2;
			sprᱧ sprᱧ;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0052;
				case 1:
					num2 = 8;
					continue;
				case 3:
					goto IL_00EF;
				case 4:
					num2 = 5;
					continue;
				case 5:
					if (!this.m_book.IsFormatted((int)sprᱧ.ᜇ()))
					{
						num2 = 0;
						continue;
					}
					num2 = 3;
					continue;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						if (sprᱧ != null)
						{
							num2 = 4;
							continue;
						}
						goto IL_0052;
					}
					break;
				case 7:
					goto IL_005A;
				case 8:
					if (true)
					{
					}
					if (rowIndex > this.m_book.MaxRowCount)
					{
						num2 = 9;
						continue;
					}
					sprᱧ = sprᜑ.ᜀ(this, rowIndex - 1, false);
					num2 = 6;
					continue;
				case 9:
					goto IL_00E2;
				}
				IL_0041:
				if (rowIndex >= 1)
				{
					num2 = 1;
					continue;
				}
				goto IL_00F7;
				goto IL_0041;
				IL_0052:
				num2 = 7;
			}
			IL_005A:
			int num3 = this.m_book.DefaultXFIndex;
			goto IL_015C;
			IL_00E2:
			goto IL_00F7;
			IL_00EF:
			num3 = (int)sprᱧ.ᜇ();
			goto IL_015C;
			IL_00F7:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("䐵圷䴹画倽\u243f❁㱃", num), RecordTableEnumerator.b("怵夷嘹䤻嬽怿ㅁⱃ⥅㵇♉⡋湍㉏㝑瑓㑕㵗⹙⭛㭝՟ౡ䑣坥䡧୩ɫ੭偯", num) + this.m_book.MaxRowCount);
			IL_015C:
			int num4 = num3;
			return new AddtionalFormatWrapper(this.m_book, num4);
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x0004C3B0 File Offset: 0x0004B3B0
		protected internal void FreeRange(IXLSRange range)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					for (;;)
					{
						int num = range.Row;
						int lastRow = range.LastRow;
						if (true)
						{
						}
						int num2 = 5;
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
								{
									if (false)
									{
									}
									int num3;
									int lastColumn;
									if (num3 > lastColumn)
									{
										num2 = 1;
										continue;
									}
									this.FreeRange(num, num3);
									num3++;
									num2 = 3;
									continue;
								}
								}
								break;
							case 1:
								num++;
								num2 = 2;
								continue;
							case 2:
								goto IL_00C4;
							case 3:
								goto IL_0067;
							case 4:
								return;
							case 5:
								goto IL_00C4;
							case 6:
							{
								if (num > lastRow)
								{
									num2 = 4;
									continue;
								}
								int num3 = range.Column;
								int lastColumn = range.LastColumn;
								num2 = 7;
								continue;
							}
							case 7:
								goto IL_0067;
							}
							break;
							IL_0067:
							num2 = 0;
							continue;
							IL_00C4:
							num2 = 6;
						}
					}
				}
				return;
			}
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x0004C4BC File Offset: 0x0004B4BC
		protected internal void FreeRange(int rowIndex, int columnIndex)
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
			base.ParseData();
			this.CellRecords.FreeRange(rowIndex, columnIndex);
		}

		/// <summary>
		/// Save worksheet to image.
		/// </summary>
		/// <param name="firstRow"></param>
		/// <param name="firstColumn"></param>
		/// <param name="lastRow"></param>
		/// <param name="lastColumn"></param>
		/// <returns></returns>
		// Token: 0x06000735 RID: 1845 RVA: 0x0004C50C File Offset: 0x0004B50C
		public Image SaveToImage(int firstRow, int firstColumn, int lastRow, int lastColumn)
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
			return this.SaveToImage(null, firstRow, firstColumn, lastRow, base.LastColumn, ImageType.Bitmap);
		}

		/// <summary>
		/// Save worksheet to image.
		/// </summary>
		/// <param name="fileName">file Name</param>
		/// <param name="firstRow"></param>
		/// <param name="firstColumn"></param>
		/// <param name="lastRow"></param>
		/// <param name="lastColumn"></param>
		/// <returns></returns>
		// Token: 0x06000736 RID: 1846 RVA: 0x0004C558 File Offset: 0x0004B558
		public void SaveToImage(string fileName, int firstRow, int firstColumn, int lastRow, int lastColumn)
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
			Image image = this.SaveToImage(null, firstRow, firstColumn, lastRow, base.LastColumn, ImageType.Bitmap);
			image.Save(fileName);
		}

		/// <summary>
		/// Save worksheet to image.
		/// </summary>
		/// <param name="fileName">file Name</param>
		/// <returns></returns>
		// Token: 0x06000737 RID: 1847 RVA: 0x0004C5B0 File Offset: 0x0004B5B0
		public void SaveToImage(string fileName)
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
			Image image = this.SaveToImage(null, this.AllocatedRange.Row, this.AllocatedRange.Column, this.AllocatedRange.LastRow, this.AllocatedRange.LastColumn, ImageType.Bitmap);
			image.Save(fileName);
		}

		/// <summary>
		/// Save worksheet into image.
		/// </summary>
		/// <param name="outputStream">Output stream. It is ignored if null.</param>
		/// <param name="firstRow">One-based index of the first row to convert.</param>
		/// <param name="firstColumn">One-based index of the first column to convert.</param>
		/// <param name="lastRow">One-based index of the last row to convert.</param>
		/// <param name="lastColumn">One-based index of the last column to convert.</param>
		/// <param name="imageType">Type of the image to create.</param>
		/// <returns>Created image.</returns>
		// Token: 0x06000738 RID: 1848 RVA: 0x0004C627 File Offset: 0x0004B627
		public Image SaveToImage(Stream stream, int firstRow, int firstColumn, int lastRow, int lastColumn, ImageType imageType)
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
			return this.SaveToImage(stream, firstRow, firstColumn, lastRow, lastColumn, imageType, EmfType.EmfOnly);
		}

		/// <summary>
		/// Converts range into image.
		/// </summary>
		/// <param name="outputStream">Output stream. It is ignored if null.</param>
		/// <param name="firstRow">One-based index of the first row to convert.</param>
		/// <param name="firstColumn">One-based index of the first column to convert.</param>
		/// <param name="lastRow">One-based index of the last row to convert.</param>
		/// <param name="lastColumn">One-based index of the last column to convert.</param>
		/// <param name="emfType">Metafile EmfType.</param>
		/// <returns>Created image.</returns>
		// Token: 0x06000739 RID: 1849 RVA: 0x0004C667 File Offset: 0x0004B667
		public Image SaveToImage(Stream stream, int firstRow, int firstColumn, int lastRow, int lastColumn, EmfType emfType)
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
			return this.SaveToImage(stream, firstRow, firstColumn, lastRow, lastColumn, ImageType.Metafile, emfType);
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x0004C6A8 File Offset: 0x0004B6A8
		public Image SaveToImage(Stream stream, int firstRow, int firstColumn, int lastRow, int lastColumn, ImageType imageType, EmfType emfType)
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
			sprᣀ sprᣀ = new sprᣀ();
			return sprᣀ.ᜀ(this, firstRow, firstColumn, lastRow, lastColumn, imageType, stream, emfType);
		}

		/// <summary>
		/// Gets top left cell of the worksheet.
		/// </summary>
		/// <returns></returns>
		// Token: 0x17000232 RID: 562
		// (get) Token: 0x0600073B RID: 1851 RVA: 0x0004C6FC File Offset: 0x0004B6FC
		// (set) Token: 0x0600073C RID: 1852 RVA: 0x0004C7AC File Offset: 0x0004B7AC
		public CellRange TopLeftCell
		{
			get
			{
				int num = 3;
				int num2;
				int num3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_005E;
					case 1:
						goto IL_0076;
					case 2:
						goto IL_0092;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_005E;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					}
					if (true)
					{
					}
					if (this.IsFreezePanes)
					{
						num = 0;
						continue;
					}
					num2 = base.TopVisibleRow;
					num3 = base.LeftVisibleColumn;
					num = 1;
					continue;
					IL_005E:
					num2 = this.FirstVisibleRow + 1;
					num3 = this.FirstVisibleColumn + 1;
					num = 2;
				}
				IL_0076:
				IL_0092:
				return this[num2, num3] as CellRange;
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
					num = 4;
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
						if (value.Column > this.PaneFirstVisible.Column)
						{
							num = 2;
							continue;
						}
						return;
					case 1:
						if (value.Row > this.PaneFirstVisible.Row)
						{
							num = 5;
							continue;
						}
						return;
					case 2:
						goto IL_00B2;
					case 3:
						return;
					case 5:
						num = 0;
						continue;
					case 6:
						num = 1;
						continue;
					}
					if (this.IsFreezePanes)
					{
						num = 6;
					}
					else
					{
						base.TopVisibleRow = value.Row;
						base.LeftVisibleColumn = value.Column;
						num = 3;
					}
				}
				IL_00B2:
				this.FirstVisibleRow = value.Row - 1;
				this.FirstVisibleColumn = value.Column - 1;
			}
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x0004C8C0 File Offset: 0x0004B8C0
		private new void ᜀ(DataTable A_0, int A_1, int A_2, int A_3, int A_4, DataColumn[] A_5, bool A_6)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					spr\u24F1 spr_u24F = new spr\u24F1((spr\u2158)base.ReservedHandle, this);
					int num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							int num2 = 0;
							num = 9;
							continue;
						}
						case 1:
							goto IL_01D8;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_020D;
							default:
								if (false)
								{
								}
								goto IL_0189;
							}
							break;
						case 3:
						{
							if (A_6)
							{
								num = 0;
								continue;
							}
							int num3 = 0;
							num = 17;
							continue;
						}
						case 4:
						{
							int num2;
							num2++;
							num = 2;
							continue;
						}
						case 5:
						{
							int num3;
							if (num3 >= A_3)
							{
								num = 13;
								continue;
							}
							DataRow dataRow = A_0.Rows[num3];
							int num4 = 0;
							num = 1;
							continue;
						}
						case 6:
						{
							int num5;
							if (num5 >= A_4)
							{
								num = 4;
								continue;
							}
							DataColumn dataColumn = A_5[num5];
							int num2;
							spr_u24F.ᜀ(A_1 + num2, A_2 + num5);
							DataRow dataRow2;
							this.ᜀ(A_1 + num2, A_2 + num5, dataRow2[dataColumn].ToString());
							num5++;
							num = 15;
							continue;
						}
						case 7:
							goto IL_0166;
						case 8:
							goto IL_01D8;
						case 9:
							goto IL_0189;
						case 10:
							return;
						case 11:
						{
							int num2;
							if (num2 >= A_3)
							{
								num = 10;
								continue;
							}
							DataRow dataRow2 = A_0.Rows[num2];
							int num5 = 0;
							num = 12;
							continue;
						}
						case 12:
							if (true)
							{
							}
							goto IL_01AB;
						case 13:
							return;
						case 14:
						{
							int num3;
							num3++;
							num = 7;
							continue;
						}
						case 15:
							goto IL_01AB;
						case 16:
						{
							int num4;
							if (num4 >= A_4)
							{
								num = 14;
								continue;
							}
							DataColumn dataColumn = A_5[num4];
							int num3;
							spr_u24F.ᜀ(A_1 + num3, A_2 + num4);
							DataRow dataRow;
							spr_u24F.Value2 = dataRow[dataColumn];
							num4++;
							num = 8;
							continue;
						}
						case 17:
							goto IL_020D;
						}
						break;
						IL_0166:
						num = 5;
						continue;
						IL_020D:
						goto IL_0166;
						IL_0189:
						num = 11;
						continue;
						IL_01AB:
						num = 6;
						continue;
						IL_01D8:
						num = 16;
					}
				}
				return;
			}
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x0004CB24 File Offset: 0x0004BB24
		private new void ᜀ(DataTable A_0, int A_1, int A_2, int A_3, int A_4, DataColumn[] A_5)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					spr\u24F1 spr_u24F = new spr\u24F1((spr\u2158)base.ReservedHandle, this);
					List<XlsWorksheet.RangeProperty> list = new List<XlsWorksheet.RangeProperty>();
					int num = 0;
					int num2 = A_5.Length;
					int num3 = 12;
					for (;;)
					{
						object obj;
						int num5;
						switch (num3)
						{
						case 0:
						{
							if (obj == DBNull.Value)
							{
								num3 = 15;
								continue;
							}
							XlsWorksheet.RangeProperty rangeProperty2;
							XlsWorksheet.RangeProperty rangeProperty = rangeProperty2;
							num3 = 11;
							continue;
						}
						case 1:
							list.Add(XlsWorksheet.RangeProperty.Text);
							num3 = 26;
							continue;
						case 2:
						{
							DataColumn dataColumn;
							if (dataColumn.DataType == typeof(TimeSpan))
							{
								num3 = 30;
								continue;
							}
							list.Add(XlsWorksheet.RangeProperty.Value2);
							num3 = 23;
							continue;
						}
						case 3:
							goto IL_0305;
						case 4:
							goto IL_0131;
						case 5:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_031A;
							default:
							{
								if (false)
								{
								}
								if (true)
								{
								}
								int num4 = 0;
								num3 = 7;
								continue;
							}
							}
							break;
						case 6:
						{
							int num4;
							num4++;
							num3 = 17;
							continue;
						}
						case 7:
							goto IL_0238;
						case 8:
						{
							DataColumn dataColumn;
							if (dataColumn.DataType == typeof(string))
							{
								num3 = 1;
								continue;
							}
							num3 = 19;
							continue;
						}
						case 9:
						{
							if (num >= num2)
							{
								num3 = 5;
								continue;
							}
							DataColumn dataColumn = A_5[num];
							num3 = 8;
							continue;
						}
						case 10:
						{
							int num4;
							if (num4 >= A_3)
							{
								num3 = 31;
								continue;
							}
							DataRow dataRow = A_0.Rows[num4];
							num5 = 0;
							num3 = 21;
							continue;
						}
						case 11:
						{
							XlsWorksheet.RangeProperty rangeProperty;
							switch (rangeProperty)
							{
							case XlsWorksheet.RangeProperty.Text:
								spr_u24F.Text = (string)obj;
								num3 = 13;
								continue;
							case XlsWorksheet.RangeProperty.DateTime:
								spr_u24F.DateTimeValue = (DateTime)obj;
								num3 = 25;
								continue;
							case XlsWorksheet.RangeProperty.TimeSpan:
								spr_u24F.TimeSpanValue = (TimeSpan)obj;
								num3 = 4;
								continue;
							default:
								num3 = 29;
								continue;
							}
							break;
						}
						case 12:
							goto IL_025E;
						case 13:
							goto IL_0131;
						case 14:
							goto IL_0131;
						case 15:
							spr_u24F.Text = "";
							num3 = 14;
							continue;
						case 16:
							goto IL_0305;
						case 17:
							goto IL_0238;
						case 18:
							list.Add(XlsWorksheet.RangeProperty.DateTime);
							num3 = 3;
							continue;
						case 19:
						{
							DataColumn dataColumn;
							if (dataColumn.DataType == typeof(DateTime))
							{
								num3 = 18;
								continue;
							}
							num3 = 2;
							continue;
						}
						case 20:
							goto IL_031A;
						case 21:
							goto IL_0212;
						case 22:
						{
							if (num5 >= A_4)
							{
								num3 = 6;
								continue;
							}
							DataColumn dataColumn = A_5[num5];
							XlsWorksheet.RangeProperty rangeProperty2 = list[num5];
							int num4;
							spr_u24F.ᜀ(A_1 + num4, A_2 + num5);
							DataRow dataRow;
							obj = dataRow[dataColumn];
							num3 = 0;
							continue;
						}
						case 23:
							goto IL_0305;
						case 24:
							goto IL_0131;
						case 25:
							goto IL_0131;
						case 26:
							goto IL_0305;
						case 27:
							goto IL_0212;
						case 28:
							goto IL_025E;
						case 29:
							num3 = 20;
							continue;
						case 30:
							list.Add(XlsWorksheet.RangeProperty.TimeSpan);
							num3 = 16;
							continue;
						case 31:
							return;
						}
						break;
						IL_0131:
						num5++;
						num3 = 27;
						continue;
						IL_0212:
						num3 = 22;
						continue;
						IL_0238:
						num3 = 10;
						continue;
						IL_025E:
						num3 = 9;
						continue;
						IL_0305:
						num++;
						num3 = 28;
						continue;
						IL_031A:
						spr_u24F.Value2 = obj;
						num3 = 24;
					}
				}
				return;
			}
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x0004CF20 File Offset: 0x0004BF20
		private void ᜁ(DataView A_0, int A_1, int A_2, int A_3, int A_4)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int num = 0;
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00A0;
						case 1:
							if (num >= A_3)
							{
								num2 = 7;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_006A;
							default:
							{
								if (false)
								{
								}
								DataRowView dataRowView = A_0[num];
								int num3 = 0;
								num2 = 2;
								continue;
							}
							}
							break;
						case 2:
							goto IL_0053;
						case 3:
							goto IL_0053;
						case 4:
							goto IL_00A0;
						case 5:
						{
							int num3;
							if (num3 >= A_4)
							{
								num2 = 6;
								continue;
							}
							if (true)
							{
							}
							IXLSRange ixlsrange = this.InnerGetCell(A_2 + num3, A_1 + num);
							DataRowView dataRowView;
							ixlsrange.Value2 = dataRowView[num3];
							num3++;
							num2 = 3;
							continue;
						}
						case 6:
							goto IL_006A;
						case 7:
							return;
						}
						break;
						IL_0053:
						num2 = 5;
						continue;
						IL_006A:
						num++;
						num2 = 4;
						continue;
						IL_00A0:
						num2 = 1;
					}
				}
				return;
			}
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x0004D030 File Offset: 0x0004C030
		private new void ᜀ(DataView A_0, int A_1, int A_2, int A_3, int A_4)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					Dictionary<int, XlsWorksheet.RangeProperty> dictionary = new Dictionary<int, XlsWorksheet.RangeProperty>(A_4);
					int num = 0;
					int num2 = 1;
					for (;;)
					{
						int num3;
						switch (num2)
						{
						case 0:
						{
							object obj;
							if (!(obj is DBNull))
							{
								num2 = 15;
								continue;
							}
							goto IL_007B;
						}
						case 1:
							goto IL_014C;
						case 2:
							goto IL_007B;
						case 3:
						{
							object obj;
							if (obj != null)
							{
								num2 = 8;
								continue;
							}
							goto IL_007B;
						}
						case 4:
							goto IL_007B;
						case 5:
						{
							XlsWorksheet.RangeProperty rangeProperty;
							switch (rangeProperty)
							{
							case XlsWorksheet.RangeProperty.Text:
							{
								object obj;
								IXLSRange ixlsrange;
								ixlsrange.Text = (string)obj;
								num2 = 2;
								continue;
							}
							case XlsWorksheet.RangeProperty.DateTime:
							{
								object obj;
								IXLSRange ixlsrange;
								ixlsrange.DateTimeValue = (DateTime)obj;
								num2 = 16;
								continue;
							}
							case XlsWorksheet.RangeProperty.TimeSpan:
							{
								object obj;
								IXLSRange ixlsrange;
								ixlsrange.TimeSpanValue = (TimeSpan)obj;
								num2 = 4;
								continue;
							}
							}
							goto IL_01CF;
						}
						case 6:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01CF;
							default:
							{
								if (false)
								{
								}
								object obj;
								IXLSRange ixlsrange;
								ixlsrange.Value2 = obj;
								num2 = 18;
								continue;
							}
							}
							break;
						case 7:
						{
							if (num3 >= A_4)
							{
								num2 = 10;
								continue;
							}
							DataRowView dataRowView;
							object obj = dataRowView[num3];
							num2 = 3;
							continue;
						}
						case 8:
							num2 = 0;
							continue;
						case 9:
							goto IL_01DD;
						case 10:
							num++;
							num2 = 12;
							continue;
						case 11:
							goto IL_016C;
						case 12:
							goto IL_014C;
						case 13:
						{
							if (num >= A_3)
							{
								num2 = 11;
								continue;
							}
							DataRowView dataRowView = A_0[num];
							num3 = 0;
							num2 = 9;
							continue;
						}
						case 14:
							num2 = 6;
							continue;
						case 15:
						{
							object obj;
							XlsWorksheet.RangeProperty rangeProperty2 = this.ᜀ(obj, num3, dictionary);
							IXLSRange ixlsrange = this.InnerGetCell(A_2 + num3, A_1 + num);
							XlsWorksheet.RangeProperty rangeProperty = rangeProperty2;
							num2 = 5;
							continue;
						}
						case 16:
							goto IL_007B;
						case 17:
							goto IL_01DD;
						case 18:
							goto IL_007B;
						}
						break;
						IL_007B:
						num3++;
						num2 = 17;
						continue;
						IL_014C:
						num2 = 13;
						continue;
						IL_01CF:
						num2 = 14;
						continue;
						IL_01DD:
						num2 = 7;
					}
				}
				IL_016C:
				if (true)
				{
				}
				return;
			}
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x0004D294 File Offset: 0x0004C294
		private new XlsWorksheet.RangeProperty ᜀ(object A_0, int A_1, Dictionary<int, XlsWorksheet.RangeProperty> A_2)
		{
			int num = 18;
			int num2 = 13;
			XlsWorksheet.RangeProperty rangeProperty;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_2.ContainsKey(A_1))
					{
						goto IL_0165;
					}
					rangeProperty = XlsWorksheet.RangeProperty.Value2;
					num2 = 7;
					continue;
				case 1:
					goto IL_0172;
				case 2:
					goto IL_0172;
				case 3:
					goto IL_00C4;
				case 4:
					goto IL_0060;
				case 5:
					if (A_0 is DateTime)
					{
						num2 = 14;
						continue;
					}
					num2 = 6;
					continue;
				case 6:
					if (A_0 is TimeSpan)
					{
						num2 = 9;
						continue;
					}
					goto IL_0172;
				case 7:
					if (A_0 is string)
					{
						num2 = 8;
						continue;
					}
					num2 = 5;
					continue;
				case 8:
					rangeProperty = XlsWorksheet.RangeProperty.Text;
					num2 = 12;
					continue;
				case 9:
					rangeProperty = XlsWorksheet.RangeProperty.TimeSpan;
					num2 = 2;
					continue;
				case 10:
					goto IL_0170;
				case 11:
					if (A_2 == null)
					{
						num2 = 3;
						continue;
					}
					if (true)
					{
					}
					num2 = 0;
					continue;
				case 12:
					goto IL_0172;
				case 14:
					rangeProperty = XlsWorksheet.RangeProperty.DateTime;
					num2 = 1;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 11;
				continue;
				IL_0165:
				num2 = 10;
				continue;
				IL_0172:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0165;
				default:
					goto IL_0188;
				}
			}
			IL_0060:
			throw new ArgumentNullException(RecordTableEnumerator.b("㹇⭉⁋㭍㕏", num));
			IL_00C4:
			throw new ArgumentNullException(RecordTableEnumerator.b("⁇⭉㽋♍ፏ㵑㡓⍕㕗㑙\u085b❝\u105fݡᝣ", num));
			IL_0170:
			return A_2[A_1];
			IL_0188:
			if (false)
			{
			}
			A_2.Add(A_1, rangeProperty);
			return rangeProperty;
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x0004D438 File Offset: 0x0004C438
		public override void SerializeDataToList(RecordArrayList records)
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
			this.ᜀ(records, false);
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000743 RID: 1859 RVA: 0x0004D47C File Offset: 0x0004C47C
		protected override bool ContainsProtection
		{
			get
			{
				while (!base.ContainsProtection)
				{
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						return this.ᜮ.Count > 0;
					}
				}
				return true;
			}
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x0004D4D4 File Offset: 0x0004C4D4
		private void ᜁ(RecordArrayList A_0)
		{
			int num = 9;
			switch (0)
			{
			default:
			{
				int num2 = 17;
				for (;;)
				{
					int num3;
					spr\u1A5D spr_u1A5D;
					int num5;
					switch (num2)
					{
					case 0:
						return;
					case 1:
					{
						num3 = 0;
						int num4 = this.ᜮ.Count;
						num2 = 13;
						continue;
					}
					case 2:
						if (spr_u1A5D.GetStoreSize(ExcelVersion.Version97to2003) > 8224)
						{
							num2 = 9;
							continue;
						}
						goto IL_0223;
					case 3:
						goto IL_0190;
					case 4:
					{
						int count;
						if (num5 >= count)
						{
							num2 = 14;
							continue;
						}
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0113;
						default:
						{
							if (false)
							{
							}
							spr_u1A5D = (spr\u1A5D)spr\u175E.ᜀ(TBIFFRecord.RangeProtection);
							spr\u1F7E spr_u1F7E = this.ᜮ[num5];
							spr_u1F7E.ᜄ();
							spr_u1A5D.ᜀ(spr_u1F7E.ᜁ());
							spr_u1A5D.ᜀ(spr_u1F7E);
							num2 = 2;
							continue;
						}
						}
						break;
					}
					case 5:
						if (this.m_book.IsLoaded)
						{
							num2 = 25;
							continue;
						}
						goto IL_027A;
					case 6:
						goto IL_0240;
					case 7:
						goto IL_028E;
					case 8:
					{
						spr\u1F7E spr_u1F7E2;
						this.ᜮ.Remove(spr_u1F7E2);
						num3--;
						int num4;
						num4--;
						num2 = 6;
						continue;
					}
					case 9:
						num2 = 5;
						continue;
					case 10:
					{
						if (this.ᜮ.Count == 0)
						{
							num2 = 3;
							continue;
						}
						spr\u22A0 spr_u22A = base.SheetProtection;
						num2 = 18;
						continue;
					}
					case 11:
						if (this.ᜮ != null)
						{
							num2 = 21;
							continue;
						}
						return;
					case 12:
					{
						spr\u22A0 spr_u22A;
						if ((spr_u22A.ᜁ() | 1024) != 0)
						{
							num2 = 1;
							continue;
						}
						goto IL_03CE;
					}
					case 13:
						goto IL_0100;
					case 14:
						return;
					case 15:
						num2 = 12;
						continue;
					case 16:
						goto IL_0223;
					case 18:
					{
						spr\u22A0 spr_u22A;
						if (spr_u22A != null)
						{
							num2 = 20;
							continue;
						}
						goto IL_03CE;
					}
					case 19:
					{
						spr\u22A0 spr_u22A;
						if (spr_u22A.ᜀ())
						{
							num2 = 15;
							continue;
						}
						goto IL_03CE;
					}
					case 20:
						num2 = 19;
						continue;
					case 21:
						num2 = 10;
						continue;
					case 22:
					{
						if (this.ᜮ.Count == 0)
						{
							num2 = 0;
							continue;
						}
						spr\u22A0 spr_u22A = (spr\u22A0)spr\u175E.ᜀ(TBIFFRecord.SheetProtection);
						spr_u22A.ᜀ(3);
						A_0.Add(spr_u22A.Clone());
						num5 = 0;
						int count = this.ᜮ.Count;
						num2 = 24;
						continue;
					}
					case 23:
						goto IL_0100;
					case 24:
						goto IL_028E;
					case 25:
					{
						spr\u1F7E spr_u1F7E;
						spr_u1F7E.ᜀ(1024);
						num2 = 16;
						continue;
					}
					case 26:
						goto IL_00B6;
					case 27:
					{
						int num4;
						if (num3 >= num4)
						{
							goto IL_0113;
						}
						spr\u1F7E spr_u1F7E2 = this.ᜮ[num3];
						num2 = 29;
						continue;
					}
					case 28:
						goto IL_03CE;
					case 29:
					{
						spr\u1F7E spr_u1F7E2;
						if ((spr_u1F7E2.ᜁ() & IgnoreErrorType.UnlockedFormulaCells) != IgnoreErrorType.None)
						{
							num2 = 8;
							continue;
						}
						goto IL_0240;
					}
					}
					if (A_0 == null)
					{
						num2 = 26;
						continue;
					}
					num2 = 11;
					continue;
					IL_0100:
					num2 = 27;
					continue;
					IL_0113:
					num2 = 28;
					continue;
					IL_0223:
					A_0.ᜀ(spr_u1A5D);
					num5++;
					num2 = 7;
					continue;
					IL_0240:
					num3++;
					num2 = 23;
					continue;
					IL_028E:
					num2 = 4;
					continue;
					IL_03CE:
					num2 = 22;
				}
				IL_00B6:
				throw new ArgumentNullException(RecordTableEnumerator.b("䴾⑀⁂⩄㕆ⵈ㡊", num));
				IL_0190:
				return;
				IL_027A:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("款⹀ⱂ敄⩆⡈╊㑌潎⍐㙒㉔㹖㙘㕚⹜罞ᙠ\u0a62ᅤས䥨\u0e6aὬᵮṰŲ啴Ṷ\u1778ὺᑼ᱾\ue080\uf782\uea84\uf586愈ꖊ권\udf8e\ufd90\uf692\uf494\ue496ﲘ뮚\uef9c爵얠횢욤슦覨\udfaa얬쪮\udcb0鎲ힴ튶\udfb8풺쾼\udabe\ue1c0냂꓄뇆ꃈꗊ\uaacc\ue1ce", num));
			}
			}
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x0004D8DC File Offset: 0x0004C8DC
		private new void ᜀ(RecordArrayList A_0)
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
			throw new NotImplementedException();
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x0004D91C File Offset: 0x0004C91C
		internal void ᜆ(RecordArrayList A_0)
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
			this.ᜀ(A_0, true);
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x0004D960 File Offset: 0x0004C960
		internal new void ᜅ(RecordArrayList A_0)
		{
			int num = 9;
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					int num3;
					if (num3 < 255)
					{
						num2 = 1;
						continue;
					}
					return;
				}
				case 1:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0100;
					default:
					{
						if (false)
						{
						}
						spr\u216E spr_u216E = (spr\u216E)spr\u175E.ᜀ(TBIFFRecord.ColumnInfo);
						int num3;
						spr_u216E.ᜄ((ushort)(num3 + 1));
						spr_u216E.ᜀ(255);
						spr_u216E.ᜅ((ushort)this.ᜊ((int)(this.DefaultColumnWidth * 256.0)));
						spr_u216E.ᜃ((ushort)this.m_book.DefaultXFIndex);
						A_0.ᜀ(spr_u216E);
						num2 = 3;
						continue;
					}
					}
					break;
				case 2:
					goto IL_0045;
				case 3:
					goto IL_00CB;
				}
				if (A_0 == null)
				{
					num2 = 2;
				}
				else
				{
					int num3 = this.ᜃ(A_0);
					num2 = 0;
				}
			}
			IL_0045:
			goto IL_0100;
			IL_00CB:
			return;
			IL_0100:
			throw new ArgumentNullException(RecordTableEnumerator.b("䴾⑀⁂⩄㕆ⵈ㡊", num));
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x0004DA84 File Offset: 0x0004CA84
		internal new int ᜃ(RecordArrayList A_0)
		{
			switch (0)
			{
			default:
			{
				int num2;
				for (;;)
				{
					int num = 1;
					num2 = 1;
					spr\u216E spr_u216E = null;
					spr\u216E spr_u216E2 = null;
					int num3 = 5;
					for (;;)
					{
						spr\u216E spr_u216E3;
						switch (num3)
						{
						case 0:
							if (num2 <= 256)
							{
								num3 = 8;
								continue;
							}
							goto IL_02CD;
						case 1:
							if (spr_u216E2 == null)
							{
								num3 = 9;
								continue;
							}
							goto IL_0095;
						case 2:
							if (spr_u216E == null)
							{
								num3 = 22;
								continue;
							}
							goto IL_00FF;
						case 3:
							goto IL_02CD;
						case 4:
							if (spr_u216E != null)
							{
								num3 = 20;
								continue;
							}
							goto IL_02F0;
						case 5:
							goto IL_017D;
						case 6:
							goto IL_01F5;
						case 7:
							goto IL_00FF;
						case 8:
							num3 = 24;
							continue;
						case 9:
							num2--;
							spr_u216E2 = this.ᜐ[num2];
							num3 = 25;
							continue;
						case 10:
							goto IL_01CD;
						case 11:
							if (num > 256)
							{
								num3 = 7;
								continue;
							}
							spr_u216E = this.ᜐ[num];
							num3 = 2;
							continue;
						case 12:
							goto IL_01F5;
						case 13:
							spr_u216E3 = (spr\u216E)spr_u216E.Clone();
							num3 = 12;
							continue;
						case 14:
							if (num > 256)
							{
								num3 = 17;
								continue;
							}
							goto IL_01CD;
						case 15:
							goto IL_024B;
						case 16:
							if (spr_u216E.ᜀ(spr_u216E2) != 0)
							{
								goto IL_0270;
							}
							goto IL_01A5;
						case 17:
							goto IL_01A0;
						case 18:
							goto IL_01A5;
						case 19:
							spr_u216E2 = null;
							num3 = 18;
							continue;
						case 20:
							num2 = num;
							num3 = 15;
							continue;
						case 21:
							if (num == num2)
							{
								num3 = 13;
								continue;
							}
							spr_u216E3 = (spr\u216E)spr_u216E.Clone();
							spr_u216E3.ᜀ(spr_u216E2.ᜀ());
							num3 = 6;
							continue;
						case 22:
							num++;
							num3 = 10;
							continue;
						case 23:
							goto IL_017D;
						case 24:
							if (spr_u216E2 == null)
							{
								num3 = 3;
								continue;
							}
							goto IL_024B;
						case 25:
							goto IL_0095;
						}
						break;
						IL_0095:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_0270:
							num3 = 19;
							continue;
						default:
							if (false)
							{
							}
							num3 = 21;
							continue;
						}
						IL_00FF:
						num3 = 4;
						continue;
						IL_017D:
						num3 = 14;
						continue;
						IL_01A5:
						num3 = 0;
						continue;
						IL_01CD:
						num3 = 11;
						continue;
						IL_01F5:
						spr_u216E3.ᜅ((ushort)this.ᜊ((int)spr_u216E3.ᜉ()));
						A_0.ᜀ(spr_u216E3);
						num = num2 + 1;
						if (true)
						{
						}
						num3 = 23;
						continue;
						IL_024B:
						num2++;
						spr_u216E2 = this.ᜐ[num2];
						num3 = 16;
						continue;
						IL_02CD:
						num3 = 1;
					}
				}
				IL_01A0:
				IL_02F0:
				return num2 - 1;
			}
			}
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x0004DD84 File Offset: 0x0004CD84
		internal new void ᜄ(RecordArrayList A_0)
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
			this.ᜪ.SerializeDataToList(A_0);
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x0004DDCC File Offset: 0x0004CDCC
		internal new void ᜂ(RecordArrayList A_0)
		{
			int num = 2;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0085;
				case 2:
					return;
				case 3:
				{
					if (this.ᜟ == null)
					{
						num2 = 2;
						continue;
					}
					int num3 = 0;
					int count = this.ᜟ.Count;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_009E;
					default:
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					break;
				}
				case 4:
					if (true)
					{
					}
					goto IL_0085;
				case 5:
					return;
				case 6:
					goto IL_0044;
				case 7:
				{
					int num3;
					int count;
					if (num3 >= count)
					{
						num2 = 5;
						continue;
					}
					XlsDataValidationCollection xlsDataValidationCollection = this.ᜟ[num3];
					xlsDataValidationCollection.SerializeDataToList(A_0);
					num3++;
					num2 = 4;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 6;
					continue;
				}
				goto IL_009E;
				IL_0085:
				num2 = 7;
				continue;
				IL_009E:
				num2 = 3;
			}
			IL_0044:
			throw new ArgumentNullException(RecordTableEnumerator.b("䨷弹弻儽㈿♁㝃", num));
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x0004DED8 File Offset: 0x0004CED8
		private bool ᜁ(sprᡣ A_0, sprᡣ A_1)
		{
			int num = 26;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 4;
					continue;
				case 1:
					num = 2;
					continue;
				case 2:
					if (A_0.ᜍ() == A_1.ᜍ())
					{
						num = 3;
						continue;
					}
					return false;
				case 3:
					num = 21;
					continue;
				case 4:
					if (Ptg.CompareArrays(A_0.\u1713(), A_1.\u1713()))
					{
						num = 13;
						continue;
					}
					return false;
				case 5:
					num = 10;
					continue;
				case 6:
					num = 7;
					continue;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0212;
					default:
						if (false)
						{
						}
						if (A_0.ᜄ() == A_1.ᜄ())
						{
							num = 18;
							continue;
						}
						return false;
					}
					break;
				case 8:
					if (A_0.ᜎ() == A_1.ᜎ())
					{
						num = 1;
						continue;
					}
					return false;
				case 9:
					if (A_0.\u1712() == A_1.\u1712())
					{
						num = 6;
						continue;
					}
					return false;
				case 10:
					if (A_0.ᜁ() == A_1.ᜁ())
					{
						num = 27;
						continue;
					}
					return false;
				case 11:
					goto IL_0091;
				case 12:
					num = 25;
					continue;
				case 13:
					goto IL_0261;
				case 14:
					if (A_0.ᜈ() == A_1.ᜈ())
					{
						num = 12;
						continue;
					}
					return false;
				case 15:
					if (A_0.ᜐ() == A_1.ᜐ())
					{
						num = 22;
						continue;
					}
					return false;
				case 16:
					num = 14;
					continue;
				case 17:
					if (true)
					{
					}
					num = 23;
					continue;
				case 18:
					num = 15;
					continue;
				case 19:
					if (A_0.ᜇ() == A_1.ᜇ())
					{
						num = 24;
						continue;
					}
					return false;
				case 20:
					if (A_0.ᜊ() == A_1.ᜊ())
					{
						num = 0;
						continue;
					}
					return false;
				case 21:
					goto IL_0212;
				case 22:
					num = 20;
					continue;
				case 23:
					if (A_0.ᜃ() == A_1.ᜃ())
					{
						num = 5;
						continue;
					}
					return false;
				case 24:
					num = 9;
					continue;
				case 25:
					if (A_0.ᜋ() == A_1.ᜋ())
					{
						num = 17;
						continue;
					}
					return false;
				case 27:
					num = 19;
					continue;
				}
				if (A_0 == null)
				{
					num = 11;
					continue;
				}
				num = 8;
				continue;
				IL_0212:
				if (!(A_0.ᜀ() == A_1.ᜀ()))
				{
					return false;
				}
				num = 16;
			}
			IL_0091:
			return A_1 == null;
			IL_0261:
			return Ptg.CompareArrays(A_0.\u1714(), A_1.\u1714());
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x0004E210 File Offset: 0x0004D210
		private new void ᜀ(sprᡣ A_0, sprᡣ A_1)
		{
			int num = 17;
			int num2 = 0;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 1:
					goto IL_0081;
				case 2:
					goto IL_0058;
				case 3:
					if (A_1 == null)
					{
						num2 = 1;
						continue;
					}
					goto IL_00A1;
				}
				IL_0031:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0031;
				default:
					if (false)
					{
					}
					if (A_0 == null)
					{
						num2 = 2;
					}
					else
					{
						num2 = 3;
					}
					break;
				}
			}
			IL_0058:
			throw new ArgumentNullException(RecordTableEnumerator.b("⑆㱈㥊\u094c㥎", num));
			IL_0081:
			throw new ArgumentNullException(RecordTableEnumerator.b("⍆㽈Ὂ≌\u0e4e㕐㝒", num));
			IL_00A1:
			A_0.ᜀ(A_1.ᜑ());
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x0004E2CC File Offset: 0x0004D2CC
		public override void SerializeMsoDrawings(RecordArrayList records)
		{
			int num = 3;
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					try
					{
						num2 = 0;
						for (;;)
						{
							switch (num2)
							{
							case 1:
								num2 = 4;
								continue;
							case 2:
							{
								IEnumerator<spr\u2114> enumerator;
								if (!enumerator.MoveNext())
								{
									num2 = 1;
									continue;
								}
								spr\u2114 spr_u = enumerator.Current;
								records.ᜀ(spr_u);
								num2 = 3;
								continue;
							}
							case 4:
								goto IL_00C5;
							}
							IL_008A:
							num2 = 2;
							continue;
							goto IL_008A;
						}
						IL_00C5:
						return;
					}
					finally
					{
						num2 = 2;
						for (;;)
						{
							IEnumerator<spr\u2114> enumerator;
							switch (num2)
							{
							case 0:
								enumerator.Dispose();
								num2 = 1;
								continue;
							case 1:
								goto IL_0101;
							}
							if (enumerator == null)
							{
								break;
							}
							num2 = 0;
						}
						IL_0101:;
					}
					goto IL_0104;
				case 1:
					goto IL_0104;
				case 2:
					if (this.\u171D != null)
					{
						if (true)
						{
						}
						num2 = 6;
						continue;
					}
					return;
				case 3:
					goto IL_005F;
				case 4:
					if ((base.ReservedHandle.\u1712() & SkipExtRecordsType.Drawings) != SkipExtRecordsType.Drawings)
					{
						num2 = 1;
						continue;
					}
					return;
				case 6:
				{
					IEnumerator<spr\u2114> enumerator = this.\u171D.Values.GetEnumerator();
					num2 = 0;
					continue;
				}
				}
				if (records == null)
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
						num2 = 3;
						continue;
					}
				}
				else
				{
					base.SerializeMsoDrawings(records);
				}
				num2 = 4;
				continue;
				IL_0104:
				num2 = 2;
			}
			IL_005F:
			throw new ArgumentNullException(RecordTableEnumerator.b("䬸帺帼倾㍀❂㙄", num));
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x0004E488 File Offset: 0x0004D488
		[CLSCompliant(false)]
		private new void ᜀ(RecordArrayList A_0, bool A_1)
		{
			int num = 0;
			switch (0)
			{
			default:
			{
				int num2 = 33;
				for (;;)
				{
					spr\u203C spr_u203C;
					switch (num2)
					{
					case 0:
						goto IL_028D;
					case 1:
						goto IL_05C7;
					case 2:
						this.ᜡ.ᜀ(A_0);
						num2 = 65;
						continue;
					case 3:
						base.WindowTwo.ᜂ((ushort)this.ZoomScalePageBreakView);
						num2 = 13;
						continue;
					case 4:
						if (A_0 == null)
						{
							num2 = 19;
							continue;
						}
						num2 = 46;
						continue;
					case 5:
						if (this.ᜫ != null)
						{
							num2 = 39;
							continue;
						}
						goto IL_03B3;
					case 6:
						goto IL_017E;
					case 7:
						goto IL_07CB;
					case 8:
						A_0.AddRange(this.\u1733);
						num2 = 58;
						continue;
					case 9:
					{
						spr\u218B spr_u218B;
						List<spr\u2466> list;
						spr_u218B.ᜀ(list);
						num2 = 56;
						continue;
					}
					case 10:
						goto IL_0897;
					case 11:
						if (this.VerticalSplit == 0)
						{
							num2 = 35;
							continue;
						}
						goto IL_0737;
					case 12:
						goto IL_07E6;
					case 13:
						goto IL_06A3;
					case 14:
						A_0.AddList(this.ᜩ);
						num2 = 1;
						continue;
					case 15:
					{
						spr\u218B spr_u218B;
						spr_u218B.ᜁ((this.m_iLastRow == this.m_iFirstRow && this.m_iFirstRow == -1) ? 0 : (this.m_iFirstRow - 1));
						num2 = 60;
						continue;
					}
					case 16:
						goto IL_083E;
					case 17:
						goto IL_07CB;
					case 18:
						if (this.\u1733 != null)
						{
							num2 = 8;
							continue;
						}
						goto IL_08FD;
					case 19:
						goto IL_0199;
					case 20:
						if (this.VerticalSplit == 0)
						{
							num2 = 22;
							continue;
						}
						num2 = 57;
						continue;
					case 21:
						if (this.ᜡ != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_0603;
					case 22:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_07E6;
						default:
							if (false)
							{
							}
							this.\u1717.ᜀ(2);
							num2 = 17;
							continue;
						}
						break;
					case 23:
					{
						int num4;
						int num3 = num4 % 32;
						int num5 = num4 / 32;
						num2 = 41;
						continue;
					}
					case 24:
						if (this.\u1717 != null)
						{
							num2 = 68;
							continue;
						}
						goto IL_07E6;
					case 25:
						if (this.HorizontalSplit == 0)
						{
							num2 = 44;
							continue;
						}
						goto IL_0737;
					case 26:
					{
						if (!base.IsParsed)
						{
							num2 = 64;
							continue;
						}
						this.\u171E.ᜀ(sprḯ.TType.TYPE_WORKSHEET);
						A_0.ᜀ(this.\u171E);
						spr\u218B spr_u218B = null;
						int num4 = this.m_iLastRow - this.m_iFirstRow + 1;
						int num5 = 0;
						num2 = 36;
						continue;
					}
					case 27:
						goto IL_07CB;
					case 28:
						goto IL_01CF;
					case 29:
						if (this.ViewMode == ViewMode.Preview)
						{
							num2 = 3;
							continue;
						}
						goto IL_06A3;
					case 30:
					{
						int num5;
						num5++;
						num2 = 0;
						continue;
					}
					case 31:
						if (this.ᜣ != null)
						{
							num2 = 67;
							continue;
						}
						goto IL_042F;
					case 32:
						this.\u171C.Clear();
						this.\u171D.Clear();
						num2 = 38;
						continue;
					case 34:
						base.WindowTwo.ᜁ((ushort)this.ZoomScaleNormal);
						num2 = 49;
						continue;
					case 35:
						num2 = 25;
						continue;
					case 36:
					{
						int num4;
						if (num4 > 0)
						{
							num2 = 23;
							continue;
						}
						goto IL_028D;
					}
					case 37:
						spr_u203C.ᜁ((this.m_iLastRow == this.m_iFirstRow && this.m_iFirstRow == -1) ? 0 : (this.m_iFirstRow - 1));
						num2 = 69;
						continue;
					case 38:
						return;
					case 39:
						this.ᜫ.ᜀ(A_0);
						num2 = 53;
						continue;
					case 40:
						this.\u171C.Clear();
						this.\u171D.Clear();
						num2 = 6;
						continue;
					case 41:
					{
						int num3;
						if (num3 != 0)
						{
							num2 = 30;
							continue;
						}
						goto IL_028D;
					}
					case 42:
						if (!A_1)
						{
							num2 = 66;
							continue;
						}
						goto IL_0359;
					case 43:
						if (!A_1)
						{
							num2 = 9;
							continue;
						}
						goto IL_0584;
					case 44:
						this.\u1717.ᜀ(3);
						num2 = 7;
						continue;
					case 45:
						goto IL_0359;
					case 46:
						if (!base.IsSupported)
						{
							num2 = 28;
							continue;
						}
						num2 = 26;
						continue;
					case 47:
						if (this.ᜩ != null)
						{
							num2 = 14;
							continue;
						}
						goto IL_05C7;
					case 48:
						goto IL_042F;
					case 49:
						goto IL_0660;
					case 50:
						if (this.ViewMode == ViewMode.Normal)
						{
							num2 = 34;
							continue;
						}
						goto IL_0660;
					case 51:
						if (this.ᜢ != null)
						{
							num2 = 62;
							continue;
						}
						goto IL_0897;
					case 52:
						this.\u1714.ᜀ(A_0);
						num2 = 16;
						continue;
					case 53:
						goto IL_03B3;
					case 54:
						if (this.\u1714 != null)
						{
							num2 = 52;
							continue;
						}
						goto IL_083E;
					case 55:
						spr_u203C.ᜀ((this.m_iLastColumn == this.m_iFirstColumn && this.m_iFirstColumn == int.MaxValue) ? 0 : ((ushort)this.m_iLastColumn));
						num2 = 37;
						continue;
					case 56:
						goto IL_0584;
					case 57:
						if (this.HorizontalSplit == 0)
						{
							num2 = 63;
							continue;
						}
						goto IL_07CB;
					case 58:
						goto IL_08FD;
					case 59:
						spr_u203C.ᜀ((this.m_iLastRow == this.m_iFirstRow && this.m_iFirstRow == -1) ? 0 : this.m_iLastRow);
						num2 = 55;
						continue;
					case 60:
					{
						spr\u218B spr_u218B;
						spr_u218B.ᜀ((this.m_iLastRow == this.m_iFirstRow && this.m_iFirstRow == -1) ? 0 : this.m_iLastRow);
						A_0.ᜀ(spr_u218B);
						if (true)
						{
						}
						num2 = 45;
						continue;
					}
					case 61:
						if (this.\u171C != null)
						{
							num2 = 32;
							continue;
						}
						return;
					case 62:
						this.ᜢ.ᜀ(A_0);
						num2 = 10;
						continue;
					case 63:
						this.\u1717.ᜀ(1);
						num2 = 27;
						continue;
					case 64:
						goto IL_01FE;
					case 65:
						goto IL_0603;
					case 66:
					{
						spr\u218B spr_u218B = (spr\u218B)spr\u175E.ᜀ(TBIFFRecord.Index);
						int num5;
						spr_u218B.ᜀ(new int[num5]);
						num2 = 15;
						continue;
					}
					case 67:
						A_0.AddList(this.ᜣ);
						num2 = 48;
						continue;
					case 68:
						num2 = 11;
						continue;
					case 69:
					{
						spr_u203C.ᜁ((ushort)((this.m_iLastColumn == this.m_iFirstColumn && this.m_iFirstColumn == int.MaxValue) ? 0 : (this.m_iFirstColumn - 1)));
						A_0.ᜀ(spr_u203C);
						List<spr\u2466> list = new List<spr\u2466>();
						int num5 = this.ᜏ.ᜀ(A_0, list);
						num2 = 43;
						continue;
					}
					}
					if (this.\u171C != null)
					{
						num2 = 40;
						continue;
					}
					IL_017E:
					num2 = 4;
					continue;
					IL_028D:
					num2 = 42;
					continue;
					IL_0359:
					this.m_book.InnerCalculation.ᜀ(A_0);
					A_0.ᜀ(this.\u1712);
					num2 = 5;
					continue;
					IL_03B3:
					this.SerializeProtection(A_0, false);
					sprᱎ sprᱎ = (sprᱎ)spr\u175E.ᜀ(TBIFFRecord.DefaultColWidth);
					sprᱎ.ᜀ((ushort)this.\u1713);
					A_0.ᜀ(sprᱎ);
					this.ᜅ(A_0);
					this.ᜠ.SerializeDataToList(A_0);
					num2 = 31;
					continue;
					IL_042F:
					spr_u203C = (spr\u203C)spr\u175E.ᜀ(TBIFFRecord.Dimensions);
					num2 = 59;
					continue;
					IL_0584:
					this.SerializeMsoDrawings(A_0);
					num2 = 47;
					continue;
					IL_05C7:
					num2 = 21;
					continue;
					IL_0603:
					this.SerializeHeaderFooterPictures(A_0);
					base.WindowTwo.ᜅ(this.ViewMode == ViewMode.Preview);
					num2 = 50;
					continue;
					IL_0660:
					num2 = 29;
					continue;
					IL_06A3:
					this.SerializeWindowTwo(A_0);
					base.ᜐ(A_0);
					num2 = 24;
					continue;
					IL_0737:
					num2 = 20;
					continue;
					IL_07CB:
					A_0.ᜀ(this.\u1717);
					num2 = 12;
					continue;
					IL_07E6:
					this.ᜁ();
					A_0.AddList(this.\u1716);
					num2 = 54;
					continue;
					IL_083E:
					A_0.AddList(this.PreserveExternalConnection);
					A_0.ᜀ(spr\u175E.ᜀ(TBIFFRecord.UnkMarker));
					num2 = 51;
					continue;
					IL_0897:
					this.ᜄ(A_0);
					this.ᜂ(A_0);
					this.SerializeMacrosSupport(A_0);
					base.ᜑ(A_0);
					base.ᜏ(A_0);
					this.ᜁ(A_0);
					num2 = 18;
					continue;
					IL_08FD:
					A_0.ᜀ(spr\u175E.ᜀ(TBIFFRecord.EOF));
					num2 = 61;
				}
				IL_0199:
				throw new ArgumentNullException(RecordTableEnumerator.b("䐵崷夹医䰽\u243fㅁ", num));
				IL_01CF:
				A_0.AddList(this.ᜎ);
				return;
				IL_01FE:
				this.ᜀ(A_0);
				return;
			}
			}
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x0004EDE8 File Offset: 0x0004DDE8
		protected void RaiseColumnWidthChangedEvent(int iColumn, double dNewValue)
		{
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					goto IL_0080;
				case 2:
				{
					if (true)
					{
					}
					XlsEventArgs e = new XlsEventArgs(iColumn, dNewValue, RecordTableEnumerator.b("电圷嘹䤻匽⸿ᕁⵃ≅㱇≉", num));
					this.ᝇ(this, e);
					goto IL_006C;
				}
				}
				if (this.ᝇ != null)
				{
					num2 = 2;
					continue;
				}
				goto IL_0080;
				IL_006C:
				num2 = 1;
				continue;
				IL_0080:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006C;
				default:
					goto IL_0096;
				}
			}
			IL_0096:
			if (false)
			{
			}
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x0004EE94 File Offset: 0x0004DE94
		protected void RaiseRowHeightChangedEvent(int iRow, double dNewValue)
		{
			int num = 11;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_006E;
				case 1:
				{
					XlsEventArgs e = new XlsEventArgs(iRow, dNewValue, RecordTableEnumerator.b("ፀⱂ㉄ཆⱈ≊⩌❎═", num));
					this.ᝈ(this, e);
					goto IL_0064;
				}
				}
				if (this.ᝈ != null)
				{
					num2 = 1;
					continue;
				}
				goto IL_006E;
				IL_0064:
				num2 = 0;
				continue;
				IL_006E:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0064;
				default:
					goto IL_008E;
				}
			}
			IL_008E:
			if (true)
			{
			}
			if (false)
			{
			}
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x0004EF40 File Offset: 0x0004DF40
		private new void ᜀ(object A_0, EventArgs A_1)
		{
			int num = 3;
			for (;;)
			{
				sprᱧ sprᱧ;
				int num2;
				switch (num)
				{
				case 0:
					goto IL_0052;
				case 1:
					goto IL_00B2;
				case 2:
					if (sprᱧ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0052;
				case 4:
					num = 5;
					continue;
				case 5:
					goto IL_0068;
				case 6:
					return;
				case 7:
					goto IL_00B2;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0068;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						this.AutoFitRow(num2);
						num = 0;
						continue;
					}
					break;
				case 9:
					num2 = this.m_iFirstRow;
					num = 1;
					continue;
				case 10:
					if (num2 > this.m_iLastRow)
					{
						num = 6;
						continue;
					}
					sprᱧ = sprᜑ.ᜀ(this, num2, false);
					num = 2;
					continue;
				}
				if (this.m_iFirstRow > 0)
				{
					num = 9;
					continue;
				}
				break;
				IL_0052:
				num2++;
				num = 7;
				continue;
				IL_0068:
				if (!sprᱧ.\u1713())
				{
					num = 8;
					continue;
				}
				goto IL_0052;
				IL_00B2:
				num = 10;
			}
		}

		/// <summary>
		/// Sets value in the specified cell.
		/// </summary>
		/// <param name="rowIndex">Row index</param>
		/// <param name="columnIndex">Column index.</param>
		/// <param name="stringValue">Value to set.</param>
		// Token: 0x06000752 RID: 1874 RVA: 0x0004F06C File Offset: 0x0004E06C
		public void SetCellValue(int rowIndex, int columnIndex, string stringValue)
		{
			int num = 0;
			int num2 = 9;
			double num3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_010C;
				case 1:
					if (stringValue[0] == '=')
					{
						num2 = 4;
						continue;
					}
					num2 = 5;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_00CF;
					}
					break;
				case 3:
					goto IL_004C;
				case 4:
					goto IL_013C;
				case 5:
					if (stringValue[0] == '#')
					{
						num2 = 0;
						continue;
					}
					num2 = 6;
					continue;
				case 6:
					if (double.TryParse(stringValue, out num3))
					{
						num2 = 2;
						continue;
					}
					goto IL_0152;
				case 7:
					goto IL_0087;
				case 8:
					if (stringValue.Length == 0)
					{
						num2 = 7;
						continue;
					}
					num2 = 1;
					continue;
				}
				if (stringValue == null)
				{
					num2 = 3;
				}
				else
				{
					num2 = 8;
				}
			}
			IL_004C:
			throw new ArgumentNullException(RecordTableEnumerator.b("䀵夷嘹䤻嬽", num));
			IL_0087:
			this.ᜁ(rowIndex, columnIndex);
			return;
			IL_00CF:
			if (false)
			{
			}
			this.SetNumber(rowIndex, columnIndex, num3);
			return;
			IL_010C:
			this.SetError(rowIndex, columnIndex, stringValue, true);
			return;
			IL_013C:
			if (true)
			{
			}
			this.SetFormula(rowIndex, columnIndex, stringValue.Substring(1));
			return;
			IL_0152:
			this.ᜀ(rowIndex, columnIndex, stringValue);
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x0004F1D4 File Offset: 0x0004E1D4
		public void SetValue(int rowIndex, int columnIndex, string stringValue)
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
			this.SetCellValue(rowIndex, columnIndex, stringValue);
		}

		/// <summary>
		/// Sets value in the specified cell.
		/// </summary>
		/// <param name="rowIndex">Row index.</param>
		/// <param name="columnIndex">Column index.</param>
		/// <param name="boolValue">Value to set.</param>
		// Token: 0x06000754 RID: 1876 RVA: 0x0004F218 File Offset: 0x0004E218
		public void SetCellValue(int rowIndex, int columnIndex, bool boolValue)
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
			spr\u249B spr_u249B = (spr\u249B)this.ᜀ(TBIFFRecord.BoolErr, rowIndex, columnIndex);
			spr_u249B.ᜀ(false);
			spr_u249B.ᜀ(boolValue ? 1 : 0);
			this.ᜀ(columnIndex, rowIndex, spr_u249B);
		}

		/// <summary>
		/// Sets value in the specified cell.
		/// </summary>
		/// <param name="iRow">One-based row index  of the cell to set value.</param>
		/// <param name="iColumn">One-based column index of the cell to set value.</param>
		/// <param name="value">Value to set.</param>
		// Token: 0x06000755 RID: 1877 RVA: 0x0004F288 File Offset: 0x0004E288
		public void SetNumber(int iRow, int iColumn, double value)
		{
			int num = this.ᜀ(iRow, iColumn);
			sprỔ sprỔ = this.ᜁ(iRow, iColumn, value, num);
			if (sprỔ == null)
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
					this.ᜀ(iRow, iColumn, value, num);
					return;
				}
			}
			if (true)
			{
			}
			this.ᜀ(iColumn, iRow, sprỔ);
		}

		/// <summary>
		/// Sets value in the specified cell.
		/// </summary>
		/// <param name="iRow">One-based row index  of the cell to set value.</param>
		/// <param name="iColumn">One-based column index of the cell to set value.</param>
		/// <param name="value">Value to set.</param>
		// Token: 0x06000756 RID: 1878 RVA: 0x0004F2F0 File Offset: 0x0004E2F0
		public void SetBoolean(int iRow, int iColumn, bool value)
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
			int num = this.ᜀ(iRow, iColumn);
			spr\u249B spr_u249B = (spr\u249B)this.ᜀ(TBIFFRecord.BoolErr, iRow, iColumn, num);
			spr_u249B.ᜀ(false);
			spr_u249B.ᜀ(value ? 1 : 0);
			this.ᜀ(iColumn, iRow, spr_u249B);
		}

		/// <summary>
		/// Sets text in the specified cell.
		/// </summary>
		/// <param name="iRow">One-based row index  of the cell to set value.</param>
		/// <param name="iColumn">One-based column index of the cell to set value.</param>
		/// <param name="value">Text to set.</param>
		// Token: 0x06000757 RID: 1879 RVA: 0x0004F36C File Offset: 0x0004E36C
		public void SetText(int iRow, int iColumn, string value)
		{
			int num = 2;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					goto IL_0088;
				case 2:
					if (value.Length != 0)
					{
						goto IL_008A;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008A;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				case 3:
					num2 = 2;
					continue;
				}
				if (value == null)
				{
					break;
				}
				num2 = 3;
			}
			IL_0036:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("氷弹䐻䨽怿㑁╃⩅㵇⽉汋ⵍㅏ㱑㩓㥕ⱗ穙㹛㭝䁟ౡᅣ\u0a65ѧ䩩\u036bᱭ偯\u1771ᥳٵ౷\u0379", num));
			IL_0088:
			goto IL_0036;
			IL_008A:
			if (true)
			{
			}
			this.ᜀ(iRow, iColumn, value);
		}

		/// <summary>
		/// Sets formula in the specified cell.
		/// </summary>
		/// <param name="iRow">One-based row index  of the cell to set value.</param>
		/// <param name="iColumn">One-based column index of the cell to set value.</param>
		/// <param name="value">Formula to set.</param>
		// Token: 0x06000758 RID: 1880 RVA: 0x0004F414 File Offset: 0x0004E414
		public void SetFormula(int iRow, int iColumn, string value)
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
			this.SetFormula(iRow, iColumn, value, false);
		}

		/// <summary>
		/// Sets formula in the specified cell.
		/// </summary>
		/// <param name="iRow">One-based row index  of the cell to set value.</param>
		/// <param name="iColumn">One-based column index of the cell to set value.</param>
		/// <param name="value">Formula to set.</param>
		/// <param name="bIsR1C1">Indicates is formula in R1C1 notation.</param>
		// Token: 0x06000759 RID: 1881 RVA: 0x0004F45C File Offset: 0x0004E45C
		public void SetFormula(int iRow, int iColumn, string value, bool bIsR1C1)
		{
			int num = 2;
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_007F;
				case 1:
					if (true)
					{
					}
					goto IL_0081;
				case 2:
					if (value[0] == '=')
					{
						num2 = 0;
						continue;
					}
					goto IL_00BA;
				case 3:
					num2 = 2;
					continue;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0081;
					default:
						if (false)
						{
						}
						if (value.Length != 0)
						{
							num2 = 3;
							continue;
						}
						goto IL_0050;
					}
					break;
				}
				if (value != null)
				{
					num2 = 1;
					continue;
				}
				break;
				IL_0081:
				num2 = 5;
			}
			IL_0050:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("氷弹䐻䨽怿㑁╃⩅㵇⽉汋ⵍㅏ㱑㩓㥕ⱗ穙㹛㭝䁟ౡᅣ\u0a65ѧ䩩\u036bᱭ偯\u1771ᥳٵ౷\u0379剻幽왿\ueb81\uf683\uf585ﲇꪉﾋ\uf78dﶏ\uf091ﮓ歹뢗\uf599瀞뺝욟춡횣쮥\udda7용춫躭펯펱\udab3\ud8b5ힷ캹鲻\udcbdꖿ\ue2c1\ue3c3\ufbc5\uefc7", num));
			IL_007F:
			goto IL_0050;
			IL_00BA:
			this.ᜀ(iRow, iColumn, value, bIsR1C1);
		}

		/// <summary>
		/// Sets error in the specified cell.
		/// </summary>
		/// <param name="iRow">One-based row index  of the cell to set value.</param>
		/// <param name="iColumn">One-based column index of the cell to set value.</param>
		/// <param name="value">Error to set.</param>
		// Token: 0x0600075A RID: 1882 RVA: 0x0004F530 File Offset: 0x0004E530
		public void SetError(int iRow, int iColumn, string value)
		{
			int num = 4;
			int num2 = 0;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 1:
					if (value[0] != '#')
					{
						num2 = 2;
						continue;
					}
					goto IL_00BA;
				case 2:
					goto IL_007F;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0081;
					default:
						if (false)
						{
						}
						if (value.Length != 0)
						{
							num2 = 4;
							continue;
						}
						goto IL_0050;
					}
					break;
				case 4:
					num2 = 1;
					continue;
				case 5:
					goto IL_0081;
				}
				if (value != null)
				{
					num2 = 5;
					continue;
				}
				break;
				IL_0081:
				num2 = 3;
			}
			IL_0050:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("渹夻䘽㐿扁㉃❅⑇㽉⥋湍㍏㍑㩓㡕㝗⹙籛㱝՟䉡\u0a63፥ѧ٩䱫ŭɯ剱ᅳ᭵ࡷ\u0e79ջ偽ꁿ쒁\ued83\uf485ﮇﺉ겋ﶍ\ue98fﾑ\uf693秊\uf497몙\uf19b\ueb9d펟횡蒣쒥춧誩讫趭鞯", num));
			IL_007F:
			goto IL_0050;
			IL_00BA:
			this.SetError(iRow, iColumn, value, false);
		}

		/// <summary>
		/// Sets blank in specified cell.
		/// </summary>
		/// <param name="iRow">One-based row index  of the cell to set value.</param>
		/// <param name="iColumn">One-based column index of the cell to set value.</param>
		// Token: 0x0600075B RID: 1883 RVA: 0x0004F604 File Offset: 0x0004E604
		public void SetBlank(int iRow, int iColumn)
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
			this.ᜁ(iRow, iColumn);
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x0004F648 File Offset: 0x0004E648
		private void ᜁ(int A_0, int A_1)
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
			int num = this.ᜀ(A_0, A_1);
			BiffRecordRaw biffRecordRaw = this.ᜀ(TBIFFRecord.Blank, A_0, A_1, num);
			this.ᜀ(A_1, A_0, biffRecordRaw);
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x0004F6A4 File Offset: 0x0004E6A4
		private new void ᜀ(int A_0, int A_1, double A_2, int A_3)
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
			spr\u19FF spr_u19FF = (spr\u19FF)this.ᜀ(TBIFFRecord.Number, A_0, A_1, A_3);
			spr_u19FF.ᜀ(A_2);
			this.ᜀ(A_1, A_0, spr_u19FF);
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x0004F704 File Offset: 0x0004E704
		private void ᜁ(int A_0, int A_1, double A_2)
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
			sprỔ sprỔ = (sprỔ)this.ᜀ(TBIFFRecord.RK, A_0, A_1);
			sprỔ.ᜁ(A_2);
			this.ᜀ(A_1, A_0, sprỔ);
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x0004F764 File Offset: 0x0004E764
		private new void ᜀ(int A_0, int A_1, string A_2, bool A_3)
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
			int num = this.ᜀ(A_0, A_1);
			spr᱒ spr᱒ = (spr᱒)this.ᜀ(TBIFFRecord.Formula, A_0, A_1, num);
			spr᱒.ᜁ(this.m_book.FormulaUtil.ᜀ(A_2, this, null, A_0 - 1, A_1 - 1, A_3));
			this.ᜀ(A_1, A_0, spr᱒);
		}

		/// <summary>
		/// Sets formula number value.
		/// </summary>
		/// <param name="iRow">One based row index.</param>
		/// <param name="iColumn">One based column index.</param>
		/// <param name="value">Represents formula number value for set.</param>
		// Token: 0x06000760 RID: 1888 RVA: 0x0004F7E4 File Offset: 0x0004E7E4
		public void SetFormulaNumberValue(int iRow, int iColumn, double value)
		{
			int num = 13;
			XlsWorksheet.TRangeValueType cellType = this.GetCellType(iRow, iColumn, false);
			if ((cellType & XlsWorksheet.TRangeValueType.Formula) == XlsWorksheet.TRangeValueType.Formula)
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
					this.ᜀ(iRow, iColumn, value);
					return;
				}
			}
			throw new ArgumentException(RecordTableEnumerator.b("B⑄⥆❈⑊㥌潎≐㙒⅔\u2456祘㵚㉜ⵞౠᙢ।٦䥨ᵪ౬\u036eѰᙲ啴Ṷ\u1778孺Ṽ\u1a7e\ued80\uef82ꖄ\uf386\ue188\uea8a歷꾎\uf590ﲒ\uf094\ue496\uf798벚\ue99c뾞슠첢쮤펦좨슪쎬辮ힰ\udcb2잴\udab6첸ힺ\udcbc", num));
		}

		/// <summary>
		/// Sets formula error value.
		/// </summary>
		/// <param name="iRow">One based row index.</param>
		/// <param name="iColumn">One based column index.</param>
		/// <param name="value">Represents formula error value for set.</param>
		// Token: 0x06000761 RID: 1889 RVA: 0x0004F858 File Offset: 0x0004E858
		public void SetFormulaErrorValue(int iRow, int iColumn, string value)
		{
			int num = 0;
			int num2 = 4;
			for (;;)
			{
				IL_0025:
				switch (num2)
				{
				case 0:
				{
					XlsWorksheet.TRangeValueType cellType;
					if ((cellType & XlsWorksheet.TRangeValueType.Formula) != XlsWorksheet.TRangeValueType.Formula)
					{
						num2 = 2;
						continue;
					}
					goto IL_00F2;
				}
				case 1:
				{
					while (!FormulaUtil.ErrorNameToCode.ContainsKey(value))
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
							num2 = 3;
							goto IL_0025;
						}
					}
					XlsWorksheet.TRangeValueType cellType = this.GetCellType(iRow, iColumn, false);
					num2 = 0;
					continue;
				}
				case 2:
					goto IL_0073;
				case 3:
					goto IL_00F0;
				case 4:
					if (true)
					{
					}
					break;
				case 5:
					goto IL_004E;
				}
				if (value == null)
				{
					num2 = 5;
				}
				else
				{
					num2 = 1;
				}
			}
			IL_004E:
			throw new ArgumentNullException(RecordTableEnumerator.b("䀵夷嘹䤻嬽", num));
			IL_0073:
			throw new ArgumentException(RecordTableEnumerator.b("电夷吹刻儽㐿扁㝃⍅㱇㥉汋⡍㽏⁑㥓⍕㑗㭙籛⡝ş\u0e61ᅣ\u0365䡧\u0369ɫ乭፯\u1771ᡳ\u1a75塷\u0e79ᑻώ\uf47fꊁ\ue083\ue985\ued87黎\ue28bꦍ\ue48f늑\uf793秊\uf697\uee99ﶛ\uf79d캟芡슣즥\udaa7잩\ud9ab슭톯", num));
			IL_00F0:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("怵夷嘹䤻嬽怿♁⭃⍅㭇橉≋⅍\u244f牑≓㝕㑗㍙㡛繝՟ၡᙣ॥\u1a67䩩Ὣ\u1a6dɯ\u1b71\u1a73ᅵ噷", num));
			IL_00F2:
			byte b = (byte)FormulaUtil.ErrorNameToCode[value];
			double num3 = spr᱒.ᜀ(b, true);
			this.ᜀ(iRow, iColumn, num3);
		}

		/// <summary>
		/// Sets formula bool value.
		/// </summary>
		/// <param name="iRow">One based row index.</param>
		/// <param name="iColumn">One based column index.</param>
		/// <param name="value">Represents formula bool value for set.</param>
		// Token: 0x06000762 RID: 1890 RVA: 0x0004F978 File Offset: 0x0004E978
		public void SetFormulaBoolValue(int iRow, int iColumn, bool value)
		{
			int num = 16;
			for (;;)
			{
				if (true)
				{
				}
				XlsWorksheet.TRangeValueType cellType = this.GetCellType(iRow, iColumn, false);
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_005B;
					case 1:
						if ((cellType & XlsWorksheet.TRangeValueType.Formula) != XlsWorksheet.TRangeValueType.Formula)
						{
							num2 = 0;
							continue;
						}
						num2 = 5;
						continue;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0073;
						default:
							if (false)
							{
							}
							num2 = 4;
							continue;
						}
						break;
					case 3:
						goto IL_00B8;
					case 4:
						goto IL_0065;
					case 5:
						if (!value)
						{
							goto IL_0073;
						}
						num2 = 3;
						continue;
					}
					break;
					IL_0073:
					num2 = 2;
				}
			}
			IL_005B:
			throw new ArgumentException(RecordTableEnumerator.b("Յ⥇⑉≋⅍\u244f牑❓㍕ⱗ⥙籛㡝ཟၡ\u0963፥ѧ୩䱫ᡭᅯṱų፵塷፹ቻ幽\ue37f\ue781\ue883\uea85ꢇﺉ\ue48b\uef8d\ue48f늑\uf093秊ﶗ\ue999\uf29b릝풟芡잣즥욧\udea9춫잭\udeaf銱튳\ud9b5쪷ힹ즻튽ꆿ", num));
			IL_0065:
			byte b = 0;
			goto IL_00BB;
			IL_00B8:
			b = 1;
			IL_00BB:
			byte b2 = b;
			double num3 = spr᱒.ᜀ(b2, false);
			this.ᜀ(iRow, iColumn, num3);
		}

		/// <summary>
		/// Sets formula string value.
		/// </summary>
		/// <param name="iRow">One based row index.</param>
		/// <param name="iColumn">One based column index.</param>
		/// <param name="value">Represents formula string value for set.</param>
		// Token: 0x06000763 RID: 1891 RVA: 0x0004FA54 File Offset: 0x0004EA54
		public void SetFormulaStringValue(int iRow, int iColumn, string value)
		{
			int num = 8;
			XlsWorksheet.TRangeValueType cellType = this.GetCellType(iRow, iColumn, false);
			if ((cellType & XlsWorksheet.TRangeValueType.Formula) != XlsWorksheet.TRangeValueType.Formula)
			{
				if (true)
				{
				}
			}
			else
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
					spr\u21DF spr_u21DF = (spr\u21DF)this.RecordExtractor.ᜀ(519);
					spr_u21DF.ᜀ(value);
					double num2 = spr᱒.ᜍ;
					this.ᜀ(iRow, iColumn, num2, spr_u21DF);
					return;
				}
				}
			}
			throw new ArgumentException(RecordTableEnumerator.b("紽ℿⱁ⩃⥅㱇橉㽋⭍\u244f⅑瑓さ㝗⡙ㅛ⭝\u0c5f\u0361䑣ၥ१٩ᥫ୭偯\u1b71\u1a73噵᭷όၻችꁿ\uf681\uec83\ue785ﲇꪉ\ue88b\ue18d\uf58f\ue191望놕\uec97몙ﾛ\uf19d캟횡얣쾥욧誩쪫솭슯\udfb1솳\udab5\ud9b7", num));
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="iRow"></param>
		/// <param name="iColumn"></param>
		/// <param name="value"></param>
		/// <param name="isSetText"></param>
		// Token: 0x06000764 RID: 1892 RVA: 0x0004FAEC File Offset: 0x0004EAEC
		public void SetError(int iRow, int iColumn, string value, bool isSetText)
		{
			int num = 7;
			int num2 = 3;
			int num3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0084;
				case 1:
					goto IL_00A5;
				case 2:
					num2 = 0;
					continue;
				}
				if (FormulaUtil.ErrorNameToCode.TryGetValue(value, out num3))
				{
					goto IL_00A7;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num2 = 2;
					continue;
				}
				IL_0084:
				if (true)
				{
				}
				if (!isSetText)
				{
					break;
				}
				num2 = 1;
			}
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("縼帾⽀ⵂ⩄㍆楈㭊ⱌ㵎≐㙒畔㉖⭘⥚㉜ⵞ䅠b\u0a64\u0366౨䕪", num));
			IL_00A5:
			this.ᜀ(iRow, iColumn, value);
			return;
			IL_00A7:
			int num4 = this.ᜀ(iRow, iColumn);
			spr\u249B spr_u249B = (spr\u249B)this.ᜀ(TBIFFRecord.BoolErr, iRow, iColumn, num4);
			spr_u249B.ᜀ(true);
			spr_u249B.ᜀ((byte)num3);
			this.ᜀ(iColumn, iRow, spr_u249B);
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x0004FBD8 File Offset: 0x0004EBD8
		private new void ᜀ(int A_0, int A_1, string A_2)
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
			int num = this.ᜀ(A_0, A_1);
			int num2 = this.m_book.InnerSST.AddIncrease(A_2);
			spr\u1C7C spr_u1C7C = (spr\u1C7C)this.ᜀ(TBIFFRecord.LabelSST, A_0, A_1, num);
			spr_u1C7C.ᜀ(num2);
			this.ᜀ(A_1, A_0, spr_u1C7C);
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x0004FC54 File Offset: 0x0004EC54
		private new int ᜀ(int A_0, int A_1)
		{
			switch (0)
			{
			default:
			{
				int num;
				for (;;)
				{
					IL_0057:
					base.ParseData();
					spr\u23A5 spr_u23A = this.ᜏ.ᜄ(A_0, A_1);
					num = this.m_book.DefaultXFIndex;
					int num2 = 13;
					for (;;)
					{
						spr\u216E spr_u216E;
						spr\u1C7C spr_u1C7C;
						switch (num2)
						{
						case 0:
							if (spr_u216E != null)
							{
								num2 = 9;
								continue;
							}
							goto IL_00FC;
						case 1:
							goto IL_00FC;
						case 2:
							num2 = 11;
							continue;
						case 3:
							if (num != 0)
							{
								num2 = 2;
								continue;
							}
							goto IL_013A;
						case 4:
						{
							int num3 = spr_u1C7C.ᜁ();
							this.m_book.InnerSST.RemoveDecrease(num3);
							num2 = 15;
							continue;
						}
						case 5:
						{
							sprᱧ sprᱧ;
							if (sprᱧ != null)
							{
								num2 = 14;
								continue;
							}
							goto IL_01A8;
						}
						case 6:
							goto IL_00FC;
						case 7:
							goto IL_013A;
						case 8:
							num = (int)spr_u23A.ᜆ();
							num2 = 6;
							continue;
						case 9:
							num = (int)spr_u216E.ᜌ();
							num2 = 1;
							continue;
						case 10:
							if (spr_u1C7C != null)
							{
								num2 = 4;
								continue;
							}
							return num;
						case 11:
							if (num == this.m_book.DefaultXFIndex)
							{
								num2 = 7;
								continue;
							}
							goto IL_00FC;
						case 12:
							if (true)
							{
							}
							goto IL_01A8;
						case 13:
						{
							if (spr_u23A != null)
							{
								num2 = 8;
								continue;
							}
							sprᱧ sprᱧ = sprᜑ.ᜀ(this, A_0 - 1, false);
							num2 = 5;
							continue;
						}
						case 14:
						{
							sprᱧ sprᱧ;
							num = (int)sprᱧ.ᜇ();
							num2 = 12;
							continue;
						}
						case 15:
							return num;
						}
						break;
						IL_00FC:
						spr_u1C7C = spr_u23A as spr\u1C7C;
						num2 = 10;
						continue;
						IL_013A:
						spr_u216E = this.ᜐ[A_1];
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0057;
						default:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						IL_01A8:
						num2 = 3;
					}
				}
				return num;
			}
			}
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x0004FE54 File Offset: 0x0004EE54
		internal new int ᜅ(int A_0, int A_1)
		{
			switch (0)
			{
			default:
			{
				int num;
				for (;;)
				{
					base.ParseData();
					num = this.ᜏ.GetExtendedFormatIndex(A_0, A_1);
					int num2 = 14;
					for (;;)
					{
						sprᱧ sprᱧ;
						int num3;
						int num4;
						spr\u216E spr_u216E;
						switch (num2)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00D8;
							default:
								if (false)
								{
								}
								num = (int)sprᱧ.ᜇ();
								num2 = 5;
								continue;
							}
							break;
						case 1:
							num2 = 2;
							continue;
						case 2:
							if (num3 != this.m_book.DefaultXFIndex)
							{
								num2 = 0;
								continue;
							}
							goto IL_017F;
						case 3:
							num4 = 0;
							goto IL_0126;
						case 4:
							if (sprᱧ != null)
							{
								num2 = 11;
								continue;
							}
							goto IL_0103;
						case 5:
							goto IL_0149;
						case 6:
							num4 = (int)sprᱧ.ᜇ();
							goto IL_0126;
						case 7:
							if (num3 != 0)
							{
								num2 = 1;
								continue;
							}
							goto IL_017F;
						case 8:
							goto IL_0149;
						case 9:
							if (spr_u216E != null)
							{
								num2 = 13;
								continue;
							}
							goto IL_0149;
						case 10:
							if (!this.m_book.IsFormatted((int)sprᱧ.ᜇ()))
							{
								num2 = 16;
								continue;
							}
							num2 = 6;
							continue;
						case 11:
							if (true)
							{
							}
							num2 = 10;
							continue;
						case 12:
							return num;
						case 13:
							num = (int)spr_u216E.ᜌ();
							num2 = 8;
							continue;
						case 14:
							if (num < 0)
							{
								num2 = 17;
								continue;
							}
							goto IL_0149;
						case 15:
							if (num >= 0)
							{
								num2 = 12;
								continue;
							}
							goto IL_01FF;
						case 16:
							goto IL_0103;
						case 17:
							goto IL_00D8;
						}
						break;
						IL_00D8:
						sprᱧ = sprᜑ.ᜀ(this, A_0 - 1, false);
						num2 = 4;
						continue;
						IL_0103:
						num2 = 3;
						continue;
						IL_0126:
						num3 = num4;
						num2 = 7;
						continue;
						IL_0149:
						num2 = 15;
						continue;
						IL_017F:
						spr_u216E = this.ᜐ[A_1];
						num2 = 9;
					}
				}
				return num;
				IL_01FF:
				return this.m_book.DefaultXFIndex;
			}
			}
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x0005006C File Offset: 0x0004F06C
		[CLSCompliant(false)]
		internal new sprỔ ᜂ(int A_0, int A_1, double A_2)
		{
			int num;
			for (;;)
			{
				base.ParseData();
				num = sprỔ.ᜀ(A_2);
				if (num != 2147483647)
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0051;
				}
			}
			if (true)
			{
			}
			sprỔ sprỔ = (sprỔ)this.ᜀ(TBIFFRecord.RK, A_0, A_1);
			sprỔ.ᜅ(num);
			return sprỔ;
			IL_0051:
			if (false)
			{
			}
			return null;
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x000500DC File Offset: 0x0004F0DC
		[CLSCompliant(false)]
		internal sprỔ ᜁ(int A_0, int A_1, double A_2, int A_3)
		{
			int num;
			for (;;)
			{
				base.ParseData();
				num = sprỔ.ᜀ(A_2);
				if (num != 2147483647)
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_004B;
				}
			}
			sprỔ sprỔ = (sprỔ)this.ᜀ(TBIFFRecord.RK, A_0, A_1, A_3);
			sprỔ.ᜅ(num);
			return sprỔ;
			IL_004B:
			if (true)
			{
			}
			if (false)
			{
			}
			return null;
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x00050150 File Offset: 0x0004F150
		internal new BiffRecordRaw ᜀ(TBIFFRecord A_0, int A_1, int A_2)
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
			return this.ᜀ(A_0, A_1, A_2, this.ᜅ(A_1, A_2));
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x0005019C File Offset: 0x0004F19C
		private new BiffRecordRaw ᜀ(TBIFFRecord A_0, int A_1, int A_2, int A_3)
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
			spr\u23A5 spr_u23A = this.RecordExtractor.ᜀ((int)A_0) as spr\u23A5;
			spr_u23A.ᜃ(A_1 - 1);
			spr_u23A.ᜄ(A_2 - 1);
			spr_u23A.ᜀ((ushort)A_3);
			return spr_u23A as BiffRecordRaw;
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x0005020C File Offset: 0x0004F20C
		private new void ᜀ(int A_0, int A_1, double A_2)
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
			this.ᜀ(A_0, A_1, A_2, null);
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x00050254 File Offset: 0x0004F254
		private new void ᜀ(int A_0, int A_1, double A_2, spr\u21DF A_3)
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
			base.ParseData();
			this.ᜏ.Table.ᜀ(A_0, A_1, A_2, A_3);
		}

		/// <summary>
		/// Groups columns. 
		/// </summary>
		/// <param name="firstColumn">The first column index to be grouped.</param>
		/// <param name="lastColumn">The last column index to be grouped.</param>
		/// <param name="isCollapsed">Indicates whether group should be collapsed.</param>
		/// <returns></returns>
		// Token: 0x0600076E RID: 1902 RVA: 0x000502AC File Offset: 0x0004F2AC
		public CellRange GroupByColumns(int firstColumn, int lastColumn, bool isCollapsed)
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
			base.CheckDisposed();
			return ((XlsRange)this.AllocatedRange[1, firstColumn, 1, lastColumn]).Group(GroupByType.ByColumns, isCollapsed) as CellRange;
		}

		/// <summary>
		/// Groups rows. 
		/// </summary>
		/// <param name="firstRow">The first row index to be grouped.</param>
		/// <param name="lastRow">The last row index to be grouped.</param>
		/// <param name="isCollapsed">Indicates whether group should be collapsed.</param>
		/// <returns></returns>
		// Token: 0x0600076F RID: 1903 RVA: 0x00050310 File Offset: 0x0004F310
		public CellRange GroupByRows(int firstRow, int lastRow, bool isCollapsed)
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
			base.CheckDisposed();
			return ((XlsRange)this.AllocatedRange[firstRow, 1, lastRow, 1]).Group(GroupByType.ByRows, isCollapsed) as CellRange;
		}

		/// <summary>
		/// Ungroups columns. 
		/// </summary>
		/// <param name="firstColumn">The first column index to be grouped.</param>
		/// <param name="lastColumn">The last column index to be grouped.</param>
		/// <returns></returns>
		// Token: 0x06000770 RID: 1904 RVA: 0x00050374 File Offset: 0x0004F374
		public CellRange UngroupByColumns(int firstColumn, int lastColumn)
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
			return ((XlsRange)this.AllocatedRange[1, firstColumn, 1, lastColumn]).Ungroup(GroupByType.ByColumns) as CellRange;
		}

		/// <summary>
		/// Ungroups rows. 
		/// </summary>
		/// <param name="firstRow">The first row index to be grouped.</param>
		/// <param name="lastRow">The last row index to be grouped.</param>
		/// <returns></returns>
		// Token: 0x06000771 RID: 1905 RVA: 0x000503D0 File Offset: 0x0004F3D0
		public CellRange UngroupByRows(int firstRow, int lastRow)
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
			return ((XlsRange)this.AllocatedRange[firstRow, 1, lastRow, 1]).Ungroup(GroupByType.ByRows) as CellRange;
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x0005042C File Offset: 0x0004F42C
		public string GetFormula(int row, int column, bool bR1C1)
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
			return this.GetFormula(row, column, bR1C1, false);
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x00050474 File Offset: 0x0004F474
		public string GetFormula(int row, int column, bool bR1C1, bool isForSerialization)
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
			return this.ᜀ(row, column, bR1C1, this.m_book.FormulaUtil, isForSerialization);
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x000504C8 File Offset: 0x0004F4C8
		internal new string ᜀ(int A_0, int A_1, bool A_2, FormulaUtil A_3, bool A_4)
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
			base.ParseData();
			Ptg[] array = this.ᜏ.Table.ᜅ(A_0, A_1);
			A_0--;
			A_1--;
			return this.ᜀ(A_0, A_1, array, A_2, A_3, A_4);
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x00050534 File Offset: 0x0004F534
		private new string ᜀ(int A_0, int A_1, Ptg[] A_2, bool A_3, FormulaUtil A_4, bool A_5)
		{
			int num = 3;
			while (A_2 != null)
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
					return RecordTableEnumerator.b("и", num) + A_4.ᜀ(A_2, A_0, A_1, A_3, null, false, A_5, this);
				}
			}
			if (true)
			{
			}
			return null;
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x000505A4 File Offset: 0x0004F5A4
		private new string ᜀ(spr᱒ A_0)
		{
			spr\u225F spr_u225F;
			for (;;)
			{
				spr_u225F = this.CellRecords.ᜁ(A_0.\u1714() + 1, A_0.\u1713() + 1);
				if (spr_u225F == null)
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0039;
				}
			}
			return null;
			IL_0039:
			if (true)
			{
			}
			if (false)
			{
			}
			return this.m_book.FormulaUtil.ᜀ(spr_u225F.ᜅ(), spr_u225F.ᜉ(), spr_u225F.ᜈ(), false, null, false, false, this);
		}

		/// <summary>
		/// Returns string value corresponding to the cell.
		/// </summary>
		/// <param name="iCellIndex">Cell index to get value from.</param>
		/// <returns>String contained by the cell.</returns>
		// Token: 0x06000777 RID: 1911 RVA: 0x0005062C File Offset: 0x0004F62C
		public string GetStringValue(long cellIndex)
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
			base.ParseData();
			return this.GetText(sprṔ.ᜁ(cellIndex), sprṔ.ᜀ(cellIndex));
		}

		/// <summary>
		/// Returns string value corresponding to the cell.
		/// </summary>
		/// <param name="row">One-based row index of the cell to get value from.</param>
		/// <param name="column">One-based column index of the cell to get value from.</param>
		/// <returns>String contained by the cell.</returns>
		// Token: 0x06000778 RID: 1912 RVA: 0x00050680 File Offset: 0x0004F680
		public string GetText(int row, int column)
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
			base.ParseData();
			return this.ᜏ.Table.ᜁ(row, column, this.m_book.InnerSST);
		}

		/// <summary>
		/// Returns formula string value corresponding to the cell.
		/// </summary>
		/// <param name="row">One-based row index of the cell to get value from.</param>
		/// <param name="column">One-based column index of the cell to get value from.</param>
		/// <returns>String contained by the cell.</returns>
		// Token: 0x06000779 RID: 1913 RVA: 0x000506E0 File Offset: 0x0004F6E0
		public string GetFormulaStringValue(int row, int column)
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
			base.ParseData();
			return this.ᜏ.Table.ᜀ(row, column, this.m_book.InnerSST);
		}

		/// <summary>
		/// Returns number value corresponding to the cell.
		/// </summary>
		/// <param name="row">One-based row index of the cell to get value from.</param>
		/// <param name="column">One-based column index of the cell to get value from.</param>
		/// <returns>Number contained by the cell.</returns>
		// Token: 0x0600077A RID: 1914 RVA: 0x00050740 File Offset: 0x0004F740
		public double GetNumber(int row, int column)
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
			base.ParseData();
			return this.ᜏ.Table.ᜍ(row, column);
		}

		/// <summary>
		/// Returns formula number value corresponding to the cell.
		/// </summary>
		/// <param name="row">One-based row index of the cell to get value from.</param>
		/// <param name="column">One-based column index of the cell to get value from.</param>
		/// <returns>Number contained by the cell.</returns>
		// Token: 0x0600077B RID: 1915 RVA: 0x00050794 File Offset: 0x0004F794
		public double GetFormulaNumberValue(int row, int column)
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
			base.ParseData();
			return this.ᜏ.Table.ᜆ(row, column);
		}

		/// <summary>
		/// Gets error value from cell.
		/// </summary>
		/// <param name="row">Row index.</param>
		/// <param name="column">Column index.</param>
		/// <returns>Returns error value or null.</returns>
		// Token: 0x0600077C RID: 1916 RVA: 0x000507E8 File Offset: 0x0004F7E8
		public string GetError(int row, int column)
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
			base.ParseData();
			return this.ᜏ.Table.ᜂ(row, column);
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x0005083C File Offset: 0x0004F83C
		internal new string ᜀ(byte A_0, int A_1)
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
			return this.ᜏ.Table.ᜀ(A_0, A_1);
		}

		/// <summary>
		/// Gets formula error value from cell.
		/// </summary>
		/// <param name="row">Row index.</param>
		/// <param name="column">Column index.</param>
		/// <returns>Returns error value or null.</returns>
		// Token: 0x0600077E RID: 1918 RVA: 0x0005088C File Offset: 0x0004F88C
		public string GetFormulaErrorValue(int row, int column)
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
			base.ParseData();
			return this.ᜏ.Table.ᜁ(row, column);
		}

		/// <summary>
		/// Gets bool value from cell.
		/// </summary>
		/// <param name="row">Represents row index.</param>
		/// <param name="column">Represents column index.</param>
		/// <returns>Returns found bool value. If cannot found returns false.</returns>
		// Token: 0x0600077F RID: 1919 RVA: 0x000508E0 File Offset: 0x0004F8E0
		public bool GetBoolean(int row, int column)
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
			base.ParseData();
			int num = this.ᜏ.Table.ᜇ(row, column);
			return num > 0;
		}

		/// <summary>
		/// Gets formula bool value from cell.
		/// </summary>
		/// <param name="row">Represents row index.</param>
		/// <param name="column">Represents column index.</param>
		/// <returns>Returns found bool value. If cannot found returns false.</returns>
		// Token: 0x06000780 RID: 1920 RVA: 0x00050938 File Offset: 0x0004F938
		public bool GetFormulaBoolValue(int row, int column)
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
			base.ParseData();
			int num = this.ᜏ.Table.ᜃ(row, column);
			return num > 0;
		}

		/// <summary>
		/// Indicates is has array formula.
		/// </summary>
		/// <param name="row">Represents row index.</param>
		/// <param name="column">Represents column index.</param>
		/// <returns>Indicates is contain array formula record.</returns>
		// Token: 0x06000781 RID: 1921 RVA: 0x00050990 File Offset: 0x0004F990
		public bool HasArrayFormulaRecord(int row, int column)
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
			base.ParseData();
			Ptg[] array = this.ᜏ.Table.ᜅ(row, column);
			return this.ᜀ(array);
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x000509EC File Offset: 0x0004F9EC
		internal new bool ᜀ(Ptg[] A_0)
		{
			int num = 3;
			Ptg ptg;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return false;
				case 1:
					num = 5;
					continue;
				case 2:
					goto IL_0095;
				case 4:
					if (ptg.TokenCode != FormulaToken.tExp)
					{
						num = 0;
						continue;
					}
					goto IL_0099;
				case 5:
					if (A_0.Length != 1)
					{
						num = 2;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						ptg = A_0[0];
						num = 4;
						continue;
					}
					break;
				}
				if (A_0 == null)
				{
					return false;
				}
				num = 1;
			}
			return false;
			IL_0095:
			return false;
			IL_0099:
			if (true)
			{
			}
			spr\u252B spr_u252B = ptg as spr\u252B;
			return this.ᜏ.Table.ᜄ(spr_u252B.ᜇ(), spr_u252B.ᜆ());
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x00050AC0 File Offset: 0x0004FAC0
		internal new bool ᜄ(int A_0, int A_1)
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
			base.ParseData();
			return this.ᜏ.Table.ᜈ(A_0, A_1);
		}

		/// <summary>
		/// Gets cell type from current column.
		/// </summary>
		/// <param name="row">Indicates row.</param>
		/// <param name="column">Indicates column.</param>
		/// <param name="bNeedFormulaSubType">Indicates is need to indified formula sub type.</param>
		/// <returns>Returns cell type.</returns>
		// Token: 0x06000784 RID: 1924 RVA: 0x00050B14 File Offset: 0x0004FB14
		public XlsWorksheet.TRangeValueType GetCellType(int row, int column, bool bNeedFormulaSubType)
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
			base.ParseData();
			return this.ᜏ.Table.ᜀ(row, column, bNeedFormulaSubType);
		}

		/// <summary>
		/// Indicates is formula in cell is formula to external workbook.
		/// </summary>
		/// <param name="row">Represents row index.</param>
		/// <param name="column">Represents column index.</param>
		/// <returns>If contain extern formula returns true; otherwise false.</returns>
		// Token: 0x06000785 RID: 1925 RVA: 0x00050B68 File Offset: 0x0004FB68
		public bool IsExternalFormula(int row, int column)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					IL_0063:
					base.ParseData();
					Ptg[] array = this.ᜏ.Table.ᜅ(row, column);
					int num = 7;
					for (;;)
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
							int num3;
							switch (num)
							{
							case 0:
							{
								spr\u2086 spr_u;
								if (spr_u != null)
								{
									num = 4;
									continue;
								}
								goto IL_0099;
							}
							case 1:
							{
								int num2;
								if (this.m_book.IsExternalReference(num2))
								{
									goto IL_00CE;
								}
								goto IL_0099;
							}
							case 2:
								return false;
							case 3:
								return true;
							case 4:
							{
								spr\u2086 spr_u;
								int num2 = (int)spr_u.ᜁ();
								num = 1;
								continue;
							}
							case 5:
							{
								int num4;
								if (num3 >= num4)
								{
									num = 2;
									continue;
								}
								spr\u2086 spr_u = array[num3] as spr\u2086;
								num = 0;
								continue;
							}
							case 6:
								goto IL_00F0;
							case 7:
								if (array != null)
								{
									num = 8;
									continue;
								}
								return false;
							case 8:
							{
								num3 = 0;
								int num4 = array.Length;
								num = 9;
								continue;
							}
							case 9:
								goto IL_00F0;
							}
							goto IL_0063;
							IL_0099:
							num3++;
							num = 6;
							continue;
							IL_00F0:
							num = 5;
							continue;
						}
						}
						IL_00CE:
						num = 3;
					}
				}
				return true;
			}
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x00050CBC File Offset: 0x0004FCBC
		internal new void ᜀ(object A_0, object A_1, IXLSRange A_2)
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
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						goto IL_007C;
					}
					break;
				case 1:
				{
					CellValueChangedEventArgs e = new CellValueChangedEventArgs();
					e.OldValue = A_0;
					e.NewValue = A_1;
					e.Range = A_2;
					this.ᜇ(this, e);
					num = 0;
					continue;
				}
				}
				if (this.ᜇ == null)
				{
					return;
				}
				num = 1;
			}
			IL_007C:
			if (false)
			{
			}
		}

		// Token: 0x040000E9 RID: 233
		internal new const char ᜀ = '0';

		// Token: 0x040000EA RID: 234
		private new const float ᜁ = 0.017453292f;

		// Token: 0x040000EB RID: 235
		private new const int ᜂ = 255;

		// Token: 0x040000EC RID: 236
		private new const double ᜃ = 8.0;

		// Token: 0x040000ED RID: 237
		private new const int ᜄ = 100;

		// Token: 0x040000EE RID: 238
		private new const int ᜅ = 16;

		// Token: 0x040000EF RID: 239
		private const int ᜆ = 12;

		// Token: 0x040000F0 RID: 240
		private XlsRange.CellValueChangedEventHandler ᜇ;

		// Token: 0x040000F1 RID: 241
		private FormulaEngine ᜈ;

		// Token: 0x040000F2 RID: 242
		private bool ᜉ;

		// Token: 0x040000F3 RID: 243
		internal int ᜊ = 9;

		// Token: 0x040000F4 RID: 244
		private XlsWorksheet.ErrorFunctionEventHandler ᜋ;

		// Token: 0x040000F5 RID: 245
		private ValueChangedEventHandler ᜌ;

		// Token: 0x040000F6 RID: 246
		private static readonly TBIFFRecord[] ᜍ;

		// Token: 0x040000F7 RID: 247
		private new XlsRange ᜎ;

		// Token: 0x040000F8 RID: 248
		private new XlsCellRecordCollection ᜏ;

		// Token: 0x040000F9 RID: 249
		private new spr\u216E[] ᜐ;

		// Token: 0x040000FA RID: 250
		private new bool ᜑ;

		// Token: 0x040000FB RID: 251
		private XlsPageSetup \u1712;

		// Token: 0x040000FC RID: 252
		private double \u1713 = 8.43;

		// Token: 0x040000FD RID: 253
		internal spr\u1FBC \u1714;

		// Token: 0x040000FE RID: 254
		private WorksheetVisibility \u1715;

		// Token: 0x040000FF RID: 255
		private List<spr\u21A4> \u1716;

		// Token: 0x04000100 RID: 256
		private spr\u2408 \u1717;

		// Token: 0x04000101 RID: 257
		private sprᤗ \u1718;

		// Token: 0x04000102 RID: 258
		private ExcelSheetType \u1719;

		// Token: 0x04000103 RID: 259
		private bool \u171A;

		// Token: 0x04000104 RID: 260
		private List<BiffRecordRaw> \u171B;

		// Token: 0x04000105 RID: 261
		private SortedList<int, spr\u2114> \u171C;

		// Token: 0x04000106 RID: 262
		private SortedList<long, spr\u2114> \u171D;

		// Token: 0x04000107 RID: 263
		private new XlsName.NameIndexChangedEventHandler \u171E;

		// Token: 0x04000108 RID: 264
		private XlsDataValidationTable ᜟ;

		// Token: 0x04000109 RID: 265
		private new XlsAutoFiltersCollection ᜠ;

		// Token: 0x0400010A RID: 266
		private PivotTablesCollection ᜡ;

		// Token: 0x0400010B RID: 267
		private XlsHyperLinksCollection ᜢ;

		// Token: 0x0400010C RID: 268
		private List<BiffRecordRaw> ᜣ;

		// Token: 0x0400010D RID: 269
		private int ᜤ = -1;

		// Token: 0x0400010E RID: 270
		private int ᜥ = -1;

		// Token: 0x0400010F RID: 271
		private int ᜦ = -1;

		// Token: 0x04000110 RID: 272
		private int ᜧ = -1;

		// Token: 0x04000111 RID: 273
		private int ᜨ = -1;

		// Token: 0x04000112 RID: 274
		private List<BiffRecordRaw> ᜩ;

		// Token: 0x04000113 RID: 275
		private XlsWorksheetConditionalFormats ᜪ;

		// Token: 0x04000114 RID: 276
		private spr\u256D ᜫ;

		// Token: 0x04000115 RID: 277
		private IMigrantRange ᜬ;

		// Token: 0x04000116 RID: 278
		private spr\u218B ᜭ;

		// Token: 0x04000117 RID: 279
		private spr\u2622 ᜮ;

		// Token: 0x04000118 RID: 280
		private bool ᜯ = true;

		// Token: 0x04000119 RID: 281
		private spr\u19EA ᜰ = new spr\u19EA();

		// Token: 0x0400011A RID: 282
		private sprᱥ ᜱ;

		// Token: 0x0400011B RID: 283
		private ListObjectCollection \u1732;

		// Token: 0x0400011C RID: 284
		private List<BiffRecordRaw> \u1733;

		// Token: 0x0400011D RID: 285
		private bool \u1734;

		// Token: 0x0400011E RID: 286
		private bool \u1735;

		// Token: 0x0400011F RID: 287
		private int \u1736;

		// Token: 0x04000120 RID: 288
		private bool \u1737;

		// Token: 0x04000121 RID: 289
		private bool \u1738;

		// Token: 0x04000122 RID: 290
		private new byte \u1739;

		// Token: 0x04000123 RID: 291
		private byte \u173A;

		// Token: 0x04000124 RID: 292
		private bool \u173B = true;

		// Token: 0x04000125 RID: 293
		private spr\u216E \u173C;

		// Token: 0x04000126 RID: 294
		private bool \u173D;

		// Token: 0x04000127 RID: 295
		internal List<Stream> \u173E;

		// Token: 0x04000128 RID: 296
		private int \u173F;

		// Token: 0x04000129 RID: 297
		private int ᝀ;

		// Token: 0x0400012A RID: 298
		private int ᝁ;

		// Token: 0x0400012B RID: 299
		private sprᜭ ᝂ;

		// Token: 0x0400012C RID: 300
		private SparklineGroupCollection ᝃ;

		// Token: 0x0400012D RID: 301
		private Dictionary<string, string> ᝄ;

		// Token: 0x0400012E RID: 302
		private List<BiffRecordRaw> ᝅ;

		// Token: 0x0400012F RID: 303
		private List<Stream> ᝆ;

		// Token: 0x04000130 RID: 304
		private XlsEventHandler ᝇ;

		// Token: 0x04000131 RID: 305
		private XlsEventHandler ᝈ;

		// Token: 0x020005F5 RID: 1525
		private enum RangeProperty
		{
			// Token: 0x04002C2E RID: 11310
			Value2,
			// Token: 0x04002C2F RID: 11311
			Text,
			// Token: 0x04002C30 RID: 11312
			DateTime,
			// Token: 0x04002C31 RID: 11313
			TimeSpan
		}

		// Token: 0x020005F6 RID: 1526
		[Flags]
		public enum TRangeValueType
		{
			// Token: 0x04002C33 RID: 11315
			Blank = 0,
			// Token: 0x04002C34 RID: 11316
			Error = 1,
			// Token: 0x04002C35 RID: 11317
			Boolean = 2,
			// Token: 0x04002C36 RID: 11318
			Number = 4,
			// Token: 0x04002C37 RID: 11319
			Formula = 8,
			// Token: 0x04002C38 RID: 11320
			String = 16
		}

		// Token: 0x020005F7 RID: 1527
		// (Invoke) Token: 0x06005A02 RID: 23042
		private new delegate spr\u2502 ᜀ(int A_0);

		// Token: 0x020005F8 RID: 1528
		// (Invoke) Token: 0x06005A06 RID: 23046
		public delegate void ErrorFunctionEventHandler(object sender, XlsWorksheet.ErrorFunctionEventArgs e);

		// Token: 0x020005F9 RID: 1529
		public class ErrorFunctionEventArgs : EventArgs
		{
			// Token: 0x17000E00 RID: 3584
			// (get) Token: 0x06005A09 RID: 23049 RVA: 0x00386714 File Offset: 0x00385714
			// (set) Token: 0x06005A0A RID: 23050 RVA: 0x00386758 File Offset: 0x00385758
			public string FunctionName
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
					return this.ᜀ;
				}
				internal set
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
					this.ᜀ = value;
				}
			}

			// Token: 0x17000E01 RID: 3585
			// (get) Token: 0x06005A0B RID: 23051 RVA: 0x0038679C File Offset: 0x0038579C
			// (set) Token: 0x06005A0C RID: 23052 RVA: 0x003867E0 File Offset: 0x003857E0
			public string CellRange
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
				internal set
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
					this.ᜁ = value;
				}
			}

			// Token: 0x04002C39 RID: 11321
			private bool \u2609\u008C\u00AC\u009D;

			// Token: 0x04002C3A RID: 11322
			private int[] \u2609\u0092\u00AD\u0095;

			// Token: 0x04002C3B RID: 11323
			private long \u25D8\u0086\u0091\u00A1;

			// Token: 0x04002C3C RID: 11324
			private float \u2609\u009E\u00AC\u0092;

			// Token: 0x04002C3D RID: 11325
			private string ᜀ;

			// Token: 0x04002C3E RID: 11326
			private int[] \u25D8\u008D\u00A7\u00A7;

			// Token: 0x04002C3F RID: 11327
			private string ᜁ;
		}
	}
}
