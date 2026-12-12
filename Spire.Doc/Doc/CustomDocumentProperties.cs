using System;
using System.Collections.Generic;
using System.Xml;
using Spire.CompoundFile.Doc;
using Spire.Doc.Documents.XML;
using Spire.Doc.Interface;

namespace Spire.Doc
{
	// Token: 0x020000D4 RID: 212
	public class CustomDocumentProperties : DocumentSerializable
	{
		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000238 RID: 568 RVA: 0x000181E0 File Offset: 0x000171E0
		public Dictionary<string, DocumentProperty> CustomHash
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
		}

		/// <summary>
		/// Gets or sets property by specified name.
		/// </summary>
		// Token: 0x170000CD RID: 205
		public DocumentProperty this[string name]
		{
			get
			{
				if (this.ᜄ.ContainsKey(name))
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
						return this.ᜄ[name];
					}
				}
				return null;
			}
		}

		/// <summary>
		/// Gets or sets property by specified index.
		/// </summary>
		// Token: 0x170000CE RID: 206
		public DocumentProperty this[int index]
		{
			get
			{
				switch (0)
				{
				default:
				{
					int num = 0;
					Dictionary<string, DocumentProperty>.KeyCollection.Enumerator enumerator = this.ᜄ.Keys.GetEnumerator();
					DocumentProperty documentProperty;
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
									goto IL_0075;
								}
								string text = enumerator.Current;
								num2 = 5;
								continue;
							}
							case 3:
								goto IL_00E4;
							case 4:
							{
								string text;
								documentProperty = this.ᜄ[text];
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0075;
								default:
									if (false)
									{
									}
									num2 = 3;
									continue;
								}
								break;
							}
							case 5:
								if (num == index)
								{
									num2 = 4;
									continue;
								}
								num++;
								num2 = 1;
								continue;
							case 6:
								goto IL_00F2;
							case 7:
								num2 = 6;
								continue;
							}
							IL_0063:
							num2 = 0;
							continue;
							goto IL_0063;
							IL_0075:
							num2 = 7;
						}
						IL_00E4:
						return documentProperty;
						IL_00F2:
						goto IL_002D;
					}
					finally
					{
						if (true)
						{
						}
						((IDisposable)enumerator).Dispose();
					}
					return documentProperty;
					IL_002D:
					return null;
				}
				}
			}
		}

		/// <summary>
		/// Gets count of the properties.
		/// </summary>
		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600023B RID: 571 RVA: 0x000183AC File Offset: 0x000173AC
		public int Count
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
				return this.ᜄ.Count;
			}
		}

		// Token: 0x0600023C RID: 572 RVA: 0x000183F4 File Offset: 0x000173F4
		internal CustomDocumentProperties()
			: this(0)
		{
		}

		// Token: 0x0600023D RID: 573 RVA: 0x00018408 File Offset: 0x00017408
		internal CustomDocumentProperties(int A_0)
			: base(null, null)
		{
			this.ᜄ = new Dictionary<string, DocumentProperty>(A_0);
		}

		/// <summary>
		/// Adds the specified name.
		/// </summary>
		/// <param name="name">The name.</param>
		/// <param name="value">The value.</param>
		/// <returns></returns>
		// Token: 0x0600023E RID: 574 RVA: 0x0001842C File Offset: 0x0001742C
		public DocumentProperty Add(string name, object value)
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
			DocumentProperty documentProperty = new DocumentProperty(name, value, DocumentProperty.ᜀ(value));
			this.ᜄ.Add(name, documentProperty);
			return documentProperty;
		}

		/// <summary>
		/// Remove property specified by name.
		/// </summary>
		/// <param name="name">The name.</param>
		// Token: 0x0600023F RID: 575 RVA: 0x00018484 File Offset: 0x00017484
		public void Remove(string name)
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
			this.CustomHash.Remove(name);
		}

		/// <summary>
		/// Clones this instance.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000240 RID: 576 RVA: 0x000184CC File Offset: 0x000174CC
		public CustomDocumentProperties Clone()
		{
			switch (0)
			{
			default:
			{
				CustomDocumentProperties customDocumentProperties = new CustomDocumentProperties(this.ᜄ.Count);
				Dictionary<string, DocumentProperty>.KeyCollection.Enumerator enumerator = this.ᜄ.Keys.GetEnumerator();
				try
				{
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_00A8:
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
						case 2:
							goto IL_00CE;
						case 3:
						{
							if (!enumerator.MoveNext())
							{
								num = 4;
								continue;
							}
							string text = enumerator.Current;
							DocumentProperty documentProperty = this.ᜄ[text];
							customDocumentProperties.ᜄ.Add(text, documentProperty.Clone());
							num = 1;
							continue;
						}
						case 4:
							num = 2;
							continue;
						}
						break;
					}
					goto IL_00A8;
					IL_00CE:;
				}
				finally
				{
					if (true)
					{
					}
					((IDisposable)enumerator).Dispose();
				}
				return customDocumentProperties;
			}
			}
		}

		// Token: 0x06000241 RID: 577 RVA: 0x000185DC File Offset: 0x000175DC
		protected override void WriteXmlContent(IXDLSContentWriter writer)
		{
			int num = 11;
			switch (0)
			{
			default:
				for (;;)
				{
					base.WriteXmlContent(writer);
					IXDLSAttributeWriter ixdlsattributeWriter = writer as IXDLSAttributeWriter;
					XmlWriter xmlWriter = (writer as sprṑ).ᜀ();
					int num2 = 4;
					for (;;)
					{
						Dictionary<string, DocumentProperty>.KeyCollection.Enumerator enumerator;
						switch (num2)
						{
						case 0:
							num2 = 1;
							continue;
						case 1:
							if (true)
							{
							}
							if (this.ᜄ.Count > 0)
							{
								num2 = 2;
								continue;
							}
							return;
						case 2:
							goto IL_0426;
						case 3:
							goto IL_007A;
							try
							{
								for (;;)
								{
									IL_007A:
									num2 = 22;
									for (;;)
									{
										switch (num2)
										{
										case 0:
										{
											PropertyType propertyType;
											if (propertyType != PropertyType.Int)
											{
												num2 = 4;
												continue;
											}
											xmlWriter.WriteAttributeString(ClipboardData.b("╰ੲմቶ", num), ClipboardData.b("ᡰᵲŴ", num));
											DocumentProperty documentProperty;
											ixdlsattributeWriter.WriteValue(ClipboardData.b("❰ቲᥴɶᱸ", num), documentProperty.Integer);
											num2 = 20;
											continue;
										}
										case 1:
											num2 = 14;
											continue;
										case 2:
											goto IL_017A;
										case 3:
											goto IL_017A;
										case 4:
											num2 = 16;
											continue;
										case 5:
											num2 = 10;
											continue;
										case 6:
											num2 = 12;
											continue;
										case 8:
										{
											PropertyType propertyType;
											if (propertyType <= PropertyType.Bool)
											{
												num2 = 18;
												continue;
											}
											num2 = 0;
											continue;
										}
										case 9:
											goto IL_017A;
										case 10:
										{
											PropertyType propertyType;
											if (propertyType != PropertyType.Bool)
											{
												num2 = 6;
												continue;
											}
											xmlWriter.WriteAttributeString(ClipboardData.b("╰ੲմቶ", num), ClipboardData.b("፰ᱲ\u1a74᭶", num));
											DocumentProperty documentProperty;
											ixdlsattributeWriter.WriteValue(ClipboardData.b("❰ቲᥴɶᱸ", num), documentProperty.Boolean);
											num2 = 9;
											continue;
										}
										case 11:
											num2 = 19;
											continue;
										case 12:
											goto IL_017A;
										case 13:
										{
											PropertyType propertyType;
											if (propertyType != PropertyType.Double)
											{
												num2 = 5;
												continue;
											}
											xmlWriter.WriteAttributeString(ClipboardData.b("╰ੲմቶ", num), ClipboardData.b("ᕰᱲtᕶᕸṺ", num));
											DocumentProperty documentProperty;
											ixdlsattributeWriter.WriteValue(ClipboardData.b("❰ቲᥴɶᱸ", num), documentProperty.Double);
											switch ((1 == 1) ? 1 : 0)
											{
											case 0:
											case 2:
												goto IL_007A;
											default:
												if (false)
												{
												}
												num2 = 21;
												continue;
											}
											break;
										}
										case 14:
											goto IL_017A;
										case 15:
										{
											PropertyType propertyType;
											if (propertyType != PropertyType.DateTime)
											{
												num2 = 1;
												continue;
											}
											xmlWriter.WriteAttributeString(ClipboardData.b("╰ੲմቶ", num), ClipboardData.b("㕰ቲŴቶ\u2d78ቺၼ\u1a7e", num));
											DocumentProperty documentProperty;
											ixdlsattributeWriter.WriteValue(ClipboardData.b("❰ቲᥴɶᱸ", num), documentProperty.DateTime);
											num2 = 3;
											continue;
										}
										case 16:
										{
											PropertyType propertyType;
											if (propertyType != PropertyType.String)
											{
												num2 = 17;
												continue;
											}
											xmlWriter.WriteAttributeString(ClipboardData.b("╰ੲմቶ", num), ClipboardData.b("ɰݲݴṶ\u1778ᱺ", num));
											DocumentProperty documentProperty;
											ixdlsattributeWriter.WriteValue(ClipboardData.b("❰ቲᥴɶᱸ", num), documentProperty.ToString());
											num2 = 2;
											continue;
										}
										case 17:
											num2 = 15;
											continue;
										case 18:
											num2 = 13;
											continue;
										case 19:
											goto IL_0416;
										case 20:
											goto IL_017A;
										case 21:
											goto IL_017A;
										case 23:
										{
											if (!enumerator.MoveNext())
											{
												num2 = 11;
												continue;
											}
											string text = enumerator.Current;
											DocumentProperty documentProperty = this.ᜄ[text];
											xmlWriter.WriteStartElement(ClipboardData.b("ŰŲ\u1a74ݶᱸॺॼپ", num));
											xmlWriter.WriteAttributeString(ClipboardData.b("㽰ቲᡴቶ", num), text);
											PropertyType propertyType = documentProperty.PropertyType;
											num2 = 8;
											continue;
										}
										}
										goto IL_00EC;
										IL_017A:
										xmlWriter.WriteEndElement();
										num2 = 7;
										continue;
										IL_023C:
										num2 = 23;
										continue;
										IL_00EC:
										goto IL_023C;
									}
								}
								IL_0416:
								return;
							}
							finally
							{
								((IDisposable)enumerator).Dispose();
							}
							goto IL_0426;
						case 4:
							if (this.ᜄ != null)
							{
								num2 = 0;
								continue;
							}
							return;
						}
						break;
						IL_0426:
						enumerator = this.ᜄ.Keys.GetEnumerator();
						num2 = 3;
					}
				}
				return;
			}
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00018A84 File Offset: 0x00017A84
		protected override bool ReadXmlContent(IXDLSContentReader reader)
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
			bool flag = base.ReadXmlContent(reader);
			this.ᜀ(reader as XDLSReader);
			return flag;
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00018AD4 File Offset: 0x00017AD4
		private void ᜀ(XDLSReader A_0)
		{
			int num = 12;
			switch (0)
			{
			default:
			{
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_03E7:
					num2 = 16;
					break;
				default:
					if (false)
					{
					}
					num2 = 8;
					break;
				}
				object obj;
				for (;;)
				{
					XmlReader innerReader;
					string text4;
					switch (num2)
					{
					case 0:
						num2 = 7;
						continue;
					case 1:
						goto IL_0139;
					case 2:
						if (!A_0.InnerReader.IsEmptyElement)
						{
							num2 = 27;
							continue;
						}
						goto IL_030C;
					case 3:
						spr᧓.ᝉ = new Dictionary<string, int>(7)
						{
							{
								ClipboardData.b("\u1071\u1b73\u1975ᑷ", num),
								0
							},
							{
								ClipboardData.b("űsѵᅷᑹ᭻", num),
								1
							},
							{
								ClipboardData.b("㙱ᕳɵᵷ\u2e79ᕻ\u137d\ue57f", num),
								2
							},
							{
								ClipboardData.b("\u1b71\u1a73ɵ", num),
								3
							},
							{
								ClipboardData.b("ᙱ\u1b73\u0375\u1a77ᙹ\u197b", num),
								4
							},
							{
								ClipboardData.b("፱ٳѵ\u1977\u0379", num),
								5
							},
							{
								ClipboardData.b("ᅱᡳήࡷ", num),
								6
							}
						};
						num2 = 17;
						continue;
					case 4:
						goto IL_0139;
					case 5:
						num2 = 23;
						continue;
					case 6:
						goto IL_030C;
					case 7:
						goto IL_030C;
					case 9:
						if (innerReader.LocalName == ClipboardData.b("ɱٳ\u1975ࡷό\u0e7b\u0a7d勵", num))
						{
							num2 = 22;
							continue;
						}
						return;
					case 10:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 19;
							continue;
						}
						A_0.InnerReader.Read();
						num2 = 1;
						continue;
					case 11:
						goto IL_032F;
					case 12:
						goto IL_00C7;
					case 13:
					{
						string text;
						int num3;
						if (spr᧓.ᝉ.TryGetValue(text, out num3))
						{
							num2 = 25;
							continue;
						}
						goto IL_030C;
					}
					case 14:
						goto IL_030C;
					case 15:
						goto IL_030C;
					case 16:
						goto IL_030C;
					case 17:
						goto IL_0359;
					case 18:
						goto IL_030C;
					case 19:
						obj = A_0.ReadChildBinaryElement();
						num2 = 24;
						continue;
					case 20:
					{
						string text;
						string text2;
						if ((text = text2) != null)
						{
							num2 = 5;
							continue;
						}
						goto IL_030C;
					}
					case 21:
					{
						int num3;
						switch (num3)
						{
						case 0:
							goto IL_03CD;
						case 1:
							obj = A_0.ReadString(ClipboardData.b("⑱ᕳ\u1a75൷ό", num));
							num2 = 26;
							continue;
						case 2:
							obj = A_0.ReadDateTime(ClipboardData.b("⑱ᕳ\u1a75൷ό", num));
							num2 = 15;
							continue;
						case 3:
							obj = A_0.ReadInt(ClipboardData.b("⑱ᕳ\u1a75൷ό", num));
							num2 = 6;
							continue;
						case 4:
							obj = A_0.ReadDouble(ClipboardData.b("⑱ᕳ\u1a75൷ό", num));
							num2 = 18;
							continue;
						case 5:
							num2 = 2;
							continue;
						case 6:
						{
							string text3 = A_0.ReadString(ClipboardData.b("⑱ᕳ\u1a75൷ό", num));
							sprᱵ sprᱵ = new sprᱵ();
							sprᱵ.ᜀ(text3);
							obj = sprᱵ;
							num2 = 14;
							continue;
						}
						default:
							num2 = 0;
							continue;
						}
						break;
					}
					case 22:
					{
						string text2 = A_0.ReadString(ClipboardData.b("♱൳ٵᵷ", num));
						text4 = A_0.ReadString(ClipboardData.b("㱱ᕳ᭵ᵷ", num));
						obj = null;
						if (true)
						{
						}
						num2 = 20;
						continue;
					}
					case 23:
						if (spr᧓.ᝉ == null)
						{
							num2 = 3;
							continue;
						}
						goto IL_0359;
					case 24:
						goto IL_030C;
					case 25:
						num2 = 21;
						continue;
					case 26:
						goto IL_030C;
					case 27:
						A_0.InnerReader.ReadStartElement();
						num2 = 4;
						continue;
					}
					if (A_0 == null)
					{
						num2 = 12;
						continue;
					}
					innerReader = A_0.InnerReader;
					num2 = 9;
					continue;
					IL_0139:
					num2 = 10;
					continue;
					IL_030C:
					DocumentProperty documentProperty = new DocumentProperty(text4, obj);
					this.ᜄ.Add(text4, documentProperty);
					num2 = 11;
					continue;
					IL_0359:
					num2 = 13;
				}
				IL_00C7:
				throw new ArgumentNullException(ClipboardData.b("qᅳ\u1775ᱷό\u0e7b", num));
				IL_032F:
				return;
				IL_03CD:
				obj = A_0.ReadBoolean(ClipboardData.b("⑱ᕳ\u1a75൷ό", num));
				goto IL_03E7;
			}
			}
		}

		// Token: 0x04000C49 RID: 3145
		internal new const string ᜀ = "property";

		// Token: 0x04000C4A RID: 3146
		internal const string ᜁ = "name";

		// Token: 0x04000C4B RID: 3147
		private float \u2593\u007F\u0087\u00AB;

		// Token: 0x04000C4C RID: 3148
		internal const string ᜂ = "pid";

		// Token: 0x04000C4D RID: 3149
		internal const string ᜃ = "fmtid";

		// Token: 0x04000C4E RID: 3150
		private float[] \u2593\u009C\u008B\u007F;

		// Token: 0x04000C4F RID: 3151
		private float \u25D9\u009E\u0098\u00A0;

		// Token: 0x04000C50 RID: 3152
		internal Dictionary<string, DocumentProperty> ᜄ;
	}
}
