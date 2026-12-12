using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using Spire.CompoundFile.Doc;
using Spire.Doc.Interface;

namespace Spire.Doc.Documents.XML
{
	// Token: 0x02000548 RID: 1352
	public class XDLSHolder
	{
		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x0600467B RID: 18043 RVA: 0x0040FCD0 File Offset: 0x0040ECD0
		// (set) Token: 0x0600467C RID: 18044 RVA: 0x0040FD14 File Offset: 0x0040ED14
		public int ID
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
				this.ᜀ = value;
			}
		}

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x0600467D RID: 18045 RVA: 0x0040FD58 File Offset: 0x0040ED58
		// (set) Token: 0x0600467E RID: 18046 RVA: 0x0040FD9C File Offset: 0x0040ED9C
		public bool Cleared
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
				return this.ᜃ;
			}
			set
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_007D;
						}
						if (false)
						{
						}
						break;
					case 1:
						num = 3;
						continue;
					case 2:
						goto IL_006C;
					case 3:
						goto IL_007D;
					case 4:
						goto IL_0090;
					}
					if (value != this.ᜃ)
					{
						num = 1;
						continue;
					}
					break;
					IL_007D:
					if (value)
					{
						if (true)
						{
						}
						num = 4;
					}
					else
					{
						this.ᜃ = false;
						num = 2;
					}
				}
				IL_006C:
				return;
				IL_0090:
				this.ᜀ();
			}
		}

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x0600467F RID: 18047 RVA: 0x0040FE3C File Offset: 0x0040EE3C
		// (set) Token: 0x06004680 RID: 18048 RVA: 0x0040FE80 File Offset: 0x0040EE80
		public bool EnableID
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
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜄ = value;
			}
		}

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x06004681 RID: 18049 RVA: 0x0040FEC4 File Offset: 0x0040EEC4
		// (set) Token: 0x06004682 RID: 18050 RVA: 0x0040FF08 File Offset: 0x0040EF08
		public bool SkipMe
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
				return this.ᜅ;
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
				this.ᜅ = value;
			}
		}

		// Token: 0x06004684 RID: 18052 RVA: 0x0040FF70 File Offset: 0x0040EF70
		public void AddElement(string tagName, object value)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0067:
				num = 2;
				break;
			case 1:
				goto IL_0020;
			default:
				goto IL_0020;
			}
			for (;;)
			{
				IL_0038:
				switch (num)
				{
				case 0:
					goto IL_005A;
				case 2:
					goto IL_006F;
				}
				if (this.ᜁ != null)
				{
					goto IL_0071;
				}
				num = 0;
			}
			IL_005A:
			this.ᜁ = new Dictionary<string, object>();
			goto IL_0067;
			IL_006F:
			IL_0071:
			this.ᜁ[tagName] = value;
			return;
			IL_0020:
			if (false)
			{
			}
			if (true)
			{
			}
			num = 1;
			goto IL_0038;
		}

		// Token: 0x06004685 RID: 18053 RVA: 0x0040FFFC File Offset: 0x0040EFFC
		public void AddRefElement(string tagName, object value)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_005F:
				if (true)
				{
				}
				num = 0;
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
					goto IL_006F;
				case 1:
					goto IL_0052;
				}
				if (this.ᜂ != null)
				{
					goto IL_0071;
				}
				num = 1;
			}
			IL_0052:
			this.ᜂ = new Dictionary<string, object>();
			goto IL_005F;
			IL_006F:
			IL_0071:
			this.ᜂ[tagName] = value;
			return;
			IL_0020:
			if (false)
			{
			}
			num = 2;
			goto IL_0030;
		}

		// Token: 0x06004686 RID: 18054 RVA: 0x00410088 File Offset: 0x0040F088
		public void WriteHolder(IXDLSContentWriter writer)
		{
			switch (0)
			{
			default:
			{
				if (true)
				{
				}
				int num = 1;
				Dictionary<string, object>.KeyCollection.Enumerator enumerator;
				for (;;)
				{
					Dictionary<string, object>.KeyCollection.Enumerator enumerator2;
					switch (num)
					{
					case 0:
						goto IL_0126;
					case 2:
						enumerator = this.ᜂ.Keys.GetEnumerator();
						num = 5;
						continue;
					case 3:
						try
						{
							num = 3;
							for (;;)
							{
								switch (num)
								{
								case 0:
								{
									if (!enumerator2.MoveNext())
									{
										num = 1;
										continue;
									}
									string text = enumerator2.Current;
									writer.WriteChildElement(text, this.ᜁ[text]);
									num = 2;
									continue;
								}
								case 1:
									num = 4;
									continue;
								case 4:
									goto IL_0113;
								}
								IL_00C7:
								num = 0;
								continue;
								goto IL_00C7;
							}
							IL_0113:
							goto IL_0080;
						}
						finally
						{
							((IDisposable)enumerator2).Dispose();
						}
						goto IL_0126;
					case 4:
						if (this.ᜂ != null)
						{
							num = 2;
							continue;
						}
						return;
					case 5:
						goto IL_007B;
					}
					if (this.ᜁ != null)
					{
						num = 0;
						continue;
					}
					IL_0080:
					num = 4;
					continue;
					IL_0126:
					enumerator2 = this.ᜁ.Keys.GetEnumerator();
					num = 3;
				}
				IL_007B:
				try
				{
					num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							IDocumentSerializable documentSerializable;
							if (documentSerializable != null)
							{
								num = 6;
								continue;
							}
							break;
						}
						case 1:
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
							goto IL_0211;
						case 5:
						{
							if (!enumerator.MoveNext())
							{
								num = 1;
								continue;
							}
							string text2 = enumerator.Current;
							IDocumentSerializable documentSerializable = this.ᜂ[text2] as IDocumentSerializable;
							num = 0;
							continue;
						}
						case 6:
						{
							IDocumentSerializable documentSerializable;
							string text2;
							writer.WriteChildRefElement(text2, documentSerializable.XDLSHolder.ID);
							num = 4;
							continue;
						}
						}
						IL_0178:
						num = 5;
						continue;
						goto IL_0178;
					}
					IL_0211:;
				}
				finally
				{
					((IDisposable)enumerator).Dispose();
				}
				return;
			}
			}
		}

		// Token: 0x06004687 RID: 18055 RVA: 0x004102D4 File Offset: 0x0040F2D4
		public bool ReadHolder(IXDLSContentReader reader)
		{
			int num = 11;
			switch (0)
			{
			default:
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
					int num2 = 17;
					object obj;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num2 = 4;
							continue;
						case 1:
						{
							string tagName = reader.TagName;
							num2 = 2;
							continue;
						}
						case 2:
							if (this.ᜁ != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_00EA;
						case 3:
						{
							string tagName;
							obj = this.ᜁ[tagName];
							num2 = 5;
							continue;
						}
						case 4:
						{
							string tagName;
							if (this.ᜁ.ContainsKey(tagName))
							{
								num2 = 3;
								continue;
							}
							goto IL_00EA;
						}
						case 5:
							if (obj != null)
							{
								num2 = 13;
								continue;
							}
							goto IL_00EA;
						case 6:
						{
							IXDLSFactory ixdlsfactory;
							obj = ixdlsfactory.Create(reader);
							string tagName;
							this.ᜁ[tagName] = obj;
							num2 = 7;
							continue;
						}
						case 7:
							goto IL_01F0;
						case 8:
						{
							IXDLSFactory ixdlsfactory;
							if (ixdlsfactory != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_0246;
						}
						case 9:
							num2 = 11;
							continue;
						case 10:
							goto IL_0244;
						case 11:
						{
							string tagName;
							if (this.ᜂ.ContainsKey(tagName))
							{
								num2 = 18;
								continue;
							}
							return false;
						}
						case 12:
							this.ᜂ[reader.TagName] = -1;
							num2 = 10;
							continue;
						case 13:
						{
							IXDLSFactory ixdlsfactory = obj as IXDLSFactory;
							num2 = 8;
							continue;
						}
						case 14:
						{
							string attributeValue;
							if (attributeValue == null)
							{
								num2 = 12;
								continue;
							}
							this.ᜂ[reader.TagName] = XmlConvert.ToInt32(attributeValue);
							num2 = 16;
							continue;
						}
						case 15:
							if (this.ᜂ != null)
							{
								if (true)
								{
								}
								num2 = 9;
								continue;
							}
							return false;
						case 16:
							return false;
						case 18:
						{
							string attributeValue = reader.GetAttributeValue(ClipboardData.b("Ͱᙲ፴", num));
							num2 = 14;
							continue;
						}
						}
						if (reader.NodeType == XmlNodeType.Element)
						{
							num2 = 1;
							continue;
						}
						return false;
						IL_00EA:
						num2 = 15;
					}
					IL_01F0:
					goto IL_0246;
					IL_0244:
					break;
					IL_0246:
					return reader.ReadChildElement(obj);
				}
				}
				return false;
			}
		}

		// Token: 0x06004688 RID: 18056 RVA: 0x00410558 File Offset: 0x0040F558
		public void AfterDeserialization(IDocumentSerializable owner)
		{
			switch (0)
			{
			default:
			{
				int num = 3;
				Dictionary<string, object>.KeyCollection.Enumerator enumerator3;
				for (;;)
				{
					Dictionary<string, object>.KeyCollection.Enumerator enumerator2;
					switch (num)
					{
					case 0:
						if (this.ᜂ != null)
						{
							num = 2;
							continue;
						}
						goto IL_03FB;
					case 1:
						try
						{
							num = 4;
							for (;;)
							{
								IDocumentSerializable documentSerializable;
								switch (num)
								{
								case 0:
									goto IL_01DF;
								case 1:
								{
									if (documentSerializable != null)
									{
										num = 0;
										continue;
									}
									string text;
									IXDLSSerializableCollection ixdlsserializableCollection = this.ᜁ[text] as IXDLSSerializableCollection;
									num = 2;
									continue;
								}
								case 2:
								{
									IXDLSSerializableCollection ixdlsserializableCollection;
									if (ixdlsserializableCollection != null)
									{
										num = 9;
										continue;
									}
									break;
								}
								case 5:
									try
									{
										num = 6;
										for (;;)
										{
											switch (num)
											{
											case 0:
											{
												IDocumentSerializable documentSerializable2;
												if (documentSerializable2 != null)
												{
													num = 2;
													continue;
												}
												break;
											}
											case 1:
												goto IL_0175;
											case 2:
											{
												IDocumentSerializable documentSerializable2;
												documentSerializable2.XDLSHolder.AfterDeserialization(documentSerializable2);
												num = 4;
												continue;
											}
											case 3:
											{
												IEnumerator enumerator;
												if (!enumerator.MoveNext())
												{
													num = 5;
													continue;
												}
												IDocumentSerializable documentSerializable2 = (IDocumentSerializable)enumerator.Current;
												num = 0;
												continue;
											}
											case 5:
												num = 1;
												continue;
											}
											IL_014C:
											num = 3;
											continue;
											goto IL_014C;
										}
										IL_0175:
										break;
									}
									finally
									{
										for (;;)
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
														goto IL_01DC;
													case 1:
														disposable.Dispose();
														num = 0;
														continue;
													case 2:
														if (disposable == null)
														{
															goto IL_01DE;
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
															num = 1;
															continue;
														}
														break;
													}
													break;
												}
											}
										}
										IL_01DC:
										IL_01DE:;
									}
									goto IL_01DF;
								case 6:
								{
									if (!enumerator2.MoveNext())
									{
										num = 7;
										continue;
									}
									string text = enumerator2.Current;
									documentSerializable = this.ᜁ[text] as IDocumentSerializable;
									num = 1;
									continue;
								}
								case 7:
									num = 8;
									continue;
								case 8:
									goto IL_02B0;
								case 9:
								{
									IXDLSSerializableCollection ixdlsserializableCollection;
									IEnumerator enumerator = ixdlsserializableCollection.GetEnumerator();
									num = 5;
									continue;
								}
								}
								goto IL_00DC;
								IL_01DF:
								documentSerializable.XDLSHolder.AfterDeserialization(documentSerializable);
								num = 3;
								continue;
								IL_01F9:
								num = 6;
								continue;
								IL_00DC:
								goto IL_01F9;
							}
							IL_02B0:
							goto IL_0083;
						}
						finally
						{
							((IDisposable)enumerator2).Dispose();
						}
						goto IL_02C3;
					case 2:
						enumerator3 = this.ᜂ.Keys.GetEnumerator();
						num = 4;
						continue;
					case 4:
						goto IL_007E;
					case 5:
						goto IL_02C3;
					}
					if (this.ᜁ != null)
					{
						if (true)
						{
						}
						num = 5;
						continue;
					}
					IL_0083:
					num = 0;
					continue;
					IL_02C3:
					enumerator2 = this.ᜁ.Keys.GetEnumerator();
					num = 1;
				}
				IL_007E:
				try
				{
					num = 5;
					for (;;)
					{
						string text2;
						int num2;
						switch (num)
						{
						case 0:
							goto IL_038C;
						case 1:
							if (!enumerator3.MoveNext())
							{
								num = 9;
								continue;
							}
							text2 = enumerator3.Current;
							num2 = -1;
							num = 7;
							continue;
						case 2:
							goto IL_03EB;
						case 3:
							if (this.ᜂ[text2] is int)
							{
								num = 8;
								continue;
							}
							goto IL_038C;
						case 6:
							num = 3;
							continue;
						case 7:
							if (this.ᜂ[text2] != null)
							{
								num = 6;
								continue;
							}
							goto IL_038C;
						case 8:
							num2 = (int)this.ᜂ[text2];
							num = 0;
							continue;
						case 9:
							num = 2;
							continue;
						}
						IL_0322:
						num = 1;
						continue;
						goto IL_0322;
						IL_038C:
						owner.RestoreReference(text2, num2);
						num = 4;
					}
					IL_03EB:;
				}
				finally
				{
					((IDisposable)enumerator3).Dispose();
				}
				IL_03FB:
				this.ᜀ();
				return;
			}
			}
		}

		// Token: 0x06004689 RID: 18057 RVA: 0x004109B4 File Offset: 0x0040F9B4
		public void BeforeSerialization()
		{
			switch (0)
			{
			default:
			{
				int num = 2;
				for (;;)
				{
					Dictionary<string, object>.KeyCollection.Enumerator enumerator;
					switch (num)
					{
					case 0:
						try
						{
							num = 8;
							for (;;)
							{
								switch (num)
								{
								case 0:
								{
									if (!enumerator.MoveNext())
									{
										num = 3;
										continue;
									}
									string text = enumerator.Current;
									IDocumentSerializable documentSerializable = this.ᜁ[text] as IDocumentSerializable;
									num = 7;
									continue;
								}
								case 1:
								{
									IDocumentSerializable documentSerializable;
									documentSerializable.XDLSHolder.Cleared = true;
									documentSerializable.XDLSHolder.BeforeSerialization();
									num = 5;
									continue;
								}
								case 2:
								{
									int num2 = 0;
									IXDLSSerializableCollection ixdlsserializableCollection;
									IEnumerator enumerator2 = ixdlsserializableCollection.GetEnumerator();
									num = 6;
									continue;
								}
								case 3:
									num = 4;
									continue;
								case 4:
									goto IL_0295;
								case 6:
									try
									{
										num = 0;
										for (;;)
										{
											IEnumerator enumerator2;
											IDocumentSerializable documentSerializable2;
											switch (num)
											{
											case 1:
												num = 3;
												continue;
											case 2:
											{
												documentSerializable2.XDLSHolder.Cleared = true;
												int num2;
												documentSerializable2.XDLSHolder.ID = num2;
												documentSerializable2.XDLSHolder.BeforeSerialization();
												num2++;
												num = 4;
												continue;
											}
											case 3:
												goto IL_01A9;
											case 5:
												if (!enumerator2.MoveNext())
												{
													num = 1;
													continue;
												}
												goto IL_011D;
											case 6:
												if (documentSerializable2 != null)
												{
													switch ((1 == 1) ? 1 : 0)
													{
													case 0:
													case 2:
														goto IL_011D;
													default:
														if (false)
														{
														}
														num = 2;
														continue;
													}
												}
												break;
											}
											IL_00FD:
											num = 5;
											continue;
											goto IL_00FD;
											IL_011D:
											documentSerializable2 = (IDocumentSerializable)enumerator2.Current;
											num = 6;
										}
										IL_01A9:;
									}
									finally
									{
										for (;;)
										{
											IEnumerator enumerator2;
											IDisposable disposable = enumerator2 as IDisposable;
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
													goto IL_01F1;
												case 2:
													if (disposable != null)
													{
														num = 0;
														continue;
													}
													goto IL_01F3;
												}
												break;
											}
										}
										IL_01F1:
										IL_01F3:;
									}
									break;
								case 7:
								{
									IDocumentSerializable documentSerializable;
									if (documentSerializable != null)
									{
										num = 1;
										continue;
									}
									string text;
									IXDLSSerializableCollection ixdlsserializableCollection = this.ᜁ[text] as IXDLSSerializableCollection;
									num = 9;
									continue;
								}
								case 9:
								{
									IXDLSSerializableCollection ixdlsserializableCollection;
									if (ixdlsserializableCollection != null)
									{
										num = 2;
										continue;
									}
									break;
								}
								}
								IL_01F4:
								num = 0;
								continue;
								goto IL_01F4;
							}
							IL_0295:
							return;
						}
						finally
						{
							((IDisposable)enumerator).Dispose();
						}
						goto IL_02A5;
					case 1:
						goto IL_02A5;
					}
					if (true)
					{
					}
					if (this.ᜁ != null)
					{
						num = 1;
						continue;
					}
					break;
					IL_02A5:
					enumerator = this.ᜁ.Keys.GetEnumerator();
					num = 0;
				}
				return;
			}
			}
		}

		// Token: 0x0600468A RID: 18058 RVA: 0x00410CC0 File Offset: 0x0040FCC0
		private void ᜀ()
		{
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜁ.Clear();
					num = 5;
					continue;
				case 1:
					this.ᜂ.Clear();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008D;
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
				case 2:
					if (this.ᜂ != null)
					{
						goto IL_008D;
					}
					goto IL_00B2;
				case 3:
					goto IL_007B;
				case 5:
					goto IL_007D;
				}
				if (this.ᜁ != null)
				{
					num = 0;
					continue;
				}
				IL_007D:
				num = 2;
				continue;
				IL_008D:
				num = 1;
			}
			IL_007B:
			IL_00B2:
			this.ᜃ = true;
		}

		// Token: 0x040036A9 RID: 13993
		private int ᜀ = -1;

		// Token: 0x040036AA RID: 13994
		private Dictionary<string, object> ᜁ;

		// Token: 0x040036AB RID: 13995
		private byte \u2609\u009B\u009D\u0092;

		// Token: 0x040036AC RID: 13996
		private long[] \u2609\u00A7\u00B0\u0097;

		// Token: 0x040036AD RID: 13997
		private Dictionary<string, object> ᜂ;

		// Token: 0x040036AE RID: 13998
		private bool ᜃ = true;

		// Token: 0x040036AF RID: 13999
		private int \u2593\u00B0\u00AF\u00AE;

		// Token: 0x040036B0 RID: 14000
		private bool ᜄ;

		// Token: 0x040036B1 RID: 14001
		private bool ᜅ;
	}
}
