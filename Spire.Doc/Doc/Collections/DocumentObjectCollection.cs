using System;
using System.Collections;
using System.Collections.Generic;
using Spire.CompoundFile.Doc;
using Spire.Doc.Documents;
using Spire.Doc.Documents.XML;
using Spire.Doc.Fields;
using Spire.Doc.Interface;

namespace Spire.Doc.Collections
{
	/// <summary>
	/// Represents a collection of DLS entities.
	/// </summary>
	// Token: 0x020000ED RID: 237
	public abstract class DocumentObjectCollection : DocumentSerializableCollection, IDocumentObjectCollection
	{
		/// <summary>
		/// Gets the <see cref="T:Spire.Doc.DocumentObject" /> at the specified index.
		/// </summary>
		/// <value></value>
		/// <returns></returns>
		// Token: 0x17000163 RID: 355
		public DocumentObject this[int index]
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
				return base.InnerList[index] as DocumentObject;
			}
		}

		/// <summary>
		/// Gets the first item.
		/// </summary>
		/// <value>The first item.</value>
		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060003F6 RID: 1014 RVA: 0x0002B5E4 File Offset: 0x0002A5E4
		public DocumentObject FirstItem
		{
			get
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
					if (base.Count <= 0)
					{
						return null;
					}
					break;
				}
				return this[0];
			}
		}

		/// <summary>
		/// Gets the last item.
		/// </summary>
		/// <value>The last item.</value>
		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060003F7 RID: 1015 RVA: 0x0002B634 File Offset: 0x0002A634
		public DocumentObject LastItem
		{
			get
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
					if (base.Count <= 0)
					{
						if (true)
						{
						}
						return null;
					}
					break;
				}
				return this[base.Count - 1];
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x0002B68C File Offset: 0x0002A68C
		internal bool Joined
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
				return base.OwnerBase != null;
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060003F9 RID: 1017 RVA: 0x0002B6D4 File Offset: 0x0002A6D4
		internal DocumentObject Owner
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
				return (DocumentObject)base.OwnerBase;
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060003FA RID: 1018
		protected abstract Type[] TypesOfElement { get; }

		// Token: 0x060003FB RID: 1019 RVA: 0x0002B71C File Offset: 0x0002A71C
		internal DocumentObjectCollection(Document A_0)
			: this(A_0, null)
		{
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x0002B734 File Offset: 0x0002A734
		internal DocumentObjectCollection(Document A_0, DocumentObject A_1)
			: base(A_0, A_1)
		{
		}

		/// <summary>
		/// Adds the specified entity.
		/// </summary>
		/// <param name="entity">the document object.</param>
		/// <returns></returns>
		// Token: 0x060003FD RID: 1021 RVA: 0x0002B754 File Offset: 0x0002A754
		public int Add(IDocumentObject entity)
		{
			int num = 16;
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
				if (entity == null)
				{
					throw new ArgumentNullException(ClipboardData.b("፵ᙷ\u0e79ᕻ\u0a7d勵", num));
				}
				break;
			}
			int num2 = base.Count;
			this.OnInsert(num2, (DocumentObject)entity);
			num2 = base.Count;
			num2 = this.ᜅ(num2, (DocumentObject)entity);
			base.InnerList.Add(entity);
			this.OnInsertComplete(num2, (DocumentObject)entity);
			this.ᜃ(num2, (DocumentObject)entity);
			return num2;
		}

		/// <summary>
		/// Removes all items
		/// </summary>
		// Token: 0x060003FE RID: 1022 RVA: 0x0002B804 File Offset: 0x0002A804
		public void Clear()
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
			this.OnClear();
			base.InnerList.Clear();
		}

		/// <summary>
		/// Determines whether a entity is in the collection.
		/// </summary>
		/// <param name="entity">the document object.</param>
		/// <returns></returns>
		// Token: 0x060003FF RID: 1023 RVA: 0x0002B850 File Offset: 0x0002A850
		public bool Contains(IDocumentObject entity)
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
			return base.InnerList.Contains(entity);
		}

		/// <summary>
		/// Returns the zero-based index of the specified entity.
		/// </summary>
		/// <param name="entity">the document object.</param>
		/// <returns></returns>
		// Token: 0x06000400 RID: 1024 RVA: 0x0002B898 File Offset: 0x0002A898
		public int IndexOf(IDocumentObject entity)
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
			return base.InnerList.IndexOf(entity);
		}

		/// <summary>
		/// Inserts a entity into the collection at the specified index.
		/// </summary>
		/// <param name="index">The index.</param>
		/// <param name="entity">the document object.</param>
		// Token: 0x06000401 RID: 1025 RVA: 0x0002B8E0 File Offset: 0x0002A8E0
		public void Insert(int index, IDocumentObject entity)
		{
			int num = 11;
			int num2 = 9;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (!this.m_doc.ᜇ)
					{
						num2 = 2;
						continue;
					}
					return;
				case 1:
					return;
				case 2:
					num2 = 10;
					continue;
				case 3:
					if (!this.m_doc.ᜇ)
					{
						num2 = 7;
						continue;
					}
					goto IL_0063;
				case 4:
					goto IL_0063;
				case 5:
					if (entity is FormField)
					{
						goto IL_017E;
					}
					goto IL_0063;
				case 6:
					index = this.ᜂ(index, (DocumentObject)entity);
					num2 = 4;
					continue;
				case 7:
					num2 = 5;
					continue;
				case 8:
					goto IL_0054;
				case 10:
					if (entity is FormField)
					{
						if (true)
						{
						}
						num2 = 11;
						continue;
					}
					return;
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_017E;
					default:
						if (false)
						{
						}
						this.ᜁ(index, (DocumentObject)entity);
						num2 = 1;
						continue;
					}
					break;
				}
				if (entity == null)
				{
					num2 = 8;
					continue;
				}
				this.OnInsert(index, (DocumentObject)entity);
				num2 = 3;
				continue;
				IL_0063:
				base.InnerList.Insert(index, entity);
				this.OnInsertComplete(index, (DocumentObject)entity);
				num2 = 0;
				continue;
				IL_017E:
				num2 = 6;
			}
			IL_0054:
			throw new ArgumentNullException(ClipboardData.b("ᑰᵲŴṶ൸ɺ", num));
		}

		/// <summary>
		/// Removes the document object from the collection.
		/// </summary>
		/// <param name="entity">the document object.</param>
		// Token: 0x06000402 RID: 1026 RVA: 0x0002BA7C File Offset: 0x0002AA7C
		public void Remove(IDocumentObject entity)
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
			this.ᜀ(entity);
			this.OnRemove(this.IndexOf(entity));
			base.InnerList.Remove(entity);
		}

		/// <summary>
		/// Removes the document object at the specified index from the collection.
		/// </summary>
		/// <param name="index">The index.</param>
		// Token: 0x06000403 RID: 1027 RVA: 0x0002BAD8 File Offset: 0x0002AAD8
		public void RemoveAt(int index)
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
			this.ᜀ(base.InnerList[index] as IDocumentObject);
			this.OnRemove(index);
			base.InnerList.RemoveAt(index);
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x0002BB40 File Offset: 0x0002AB40
		private void ᜀ(IDocumentObject A_0)
		{
			switch (0)
			{
			default:
			{
				int num = 1;
				for (;;)
				{
					Bookmark bookmark;
					switch (num)
					{
					case 0:
						if (bookmark.BookmarkStart != null)
						{
							num = 13;
							continue;
						}
						goto IL_00CD;
					case 2:
						if (bookmark != null)
						{
							num = 11;
							continue;
						}
						return;
					case 3:
					{
						IEnumerator enumerator = (A_0 as Table).Rows.GetEnumerator();
						num = 6;
						continue;
					}
					case 4:
						if (true)
						{
						}
						if (A_0 is BookmarkStart)
						{
							num = 5;
							continue;
						}
						return;
					case 5:
						bookmark = base.Document.Bookmarks.FindByName((A_0 as BookmarkStart).Name);
						num = 2;
						continue;
					case 6:
						goto IL_04E2;
					case 7:
						goto IL_0434;
					case 8:
						bookmark.BookmarkEnd.ᜃ = true;
						num = 15;
						continue;
					case 9:
						try
						{
							num = 7;
							for (;;)
							{
								Bookmark bookmark2;
								switch (num)
								{
								case 0:
								{
									ParagraphBase paragraphBase;
									IEnumerator enumerator2 = (paragraphBase as TextBox).Body.Items.GetEnumerator();
									num = 2;
									continue;
								}
								case 1:
								{
									ParagraphBase paragraphBase;
									if (paragraphBase is BookmarkStart)
									{
										num = 12;
										continue;
									}
									num = 10;
									continue;
								}
								case 2:
									try
									{
										num = 4;
										for (;;)
										{
											switch (num)
											{
											case 0:
												num = 1;
												continue;
											case 1:
												goto IL_021B;
											case 2:
											{
												IEnumerator enumerator2;
												if (!enumerator2.MoveNext())
												{
													num = 0;
													continue;
												}
												BodyRegion bodyRegion = (BodyRegion)enumerator2.Current;
												this.ᜀ(bodyRegion);
												num = 3;
												continue;
											}
											}
											IL_01F5:
											num = 2;
											continue;
											goto IL_01F5;
										}
										IL_021B:
										break;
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
													goto IL_0266;
												case 1:
													disposable.Dispose();
													num = 0;
													continue;
												case 2:
													if (disposable != null)
													{
														num = 1;
														continue;
													}
													goto IL_0268;
												}
												break;
											}
										}
										IL_0266:
										IL_0268:;
									}
									goto IL_0269;
								case 3:
									bookmark2.BookmarkStart.ᜃ = true;
									num = 6;
									continue;
								case 4:
								{
									IEnumerator enumerator3;
									if (!enumerator3.MoveNext())
									{
										num = 5;
										continue;
									}
									ParagraphBase paragraphBase = (ParagraphBase)enumerator3.Current;
									num = 1;
									continue;
								}
								case 5:
									num = 11;
									continue;
								case 6:
									goto IL_0286;
								case 9:
									goto IL_034D;
								case 10:
								{
									ParagraphBase paragraphBase;
									if (paragraphBase is TextBox)
									{
										num = 0;
										continue;
									}
									break;
								}
								case 11:
									goto IL_03A5;
								case 12:
								{
									ParagraphBase paragraphBase;
									bookmark2 = base.Document.Bookmarks.FindByName((paragraphBase as BookmarkStart).Name);
									num = 17;
									continue;
								}
								case 13:
									goto IL_0269;
								case 14:
									if (bookmark2.BookmarkStart != null)
									{
										num = 3;
										continue;
									}
									goto IL_0286;
								case 15:
									if (bookmark2.BookmarkEnd != null)
									{
										num = 13;
										continue;
									}
									goto IL_034D;
								case 16:
									num = 14;
									continue;
								case 17:
									if (bookmark2 != null)
									{
										num = 16;
										continue;
									}
									break;
								}
								goto IL_0150;
								IL_0269:
								bookmark2.BookmarkEnd.ᜃ = true;
								num = 9;
								continue;
								IL_0286:
								num = 15;
								continue;
								IL_0327:
								num = 4;
								continue;
								IL_0150:
								goto IL_0327;
								IL_034D:
								base.Document.Bookmarks.InnerList.Remove(bookmark2);
								num = 8;
							}
							IL_03A5:
							return;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator3;
								IDisposable disposable2 = enumerator3 as IDisposable;
								num = 2;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_03F0;
									case 1:
										disposable2.Dispose();
										num = 0;
										continue;
									case 2:
										if (disposable2 != null)
										{
											num = 1;
											continue;
										}
										goto IL_03F2;
									}
									break;
								}
							}
							IL_03F0:
							IL_03F2:;
						}
						goto IL_03F3;
					case 10:
						goto IL_00CD;
					case 11:
						num = 0;
						continue;
					case 12:
						if (A_0 is Table)
						{
							num = 3;
							continue;
						}
						num = 4;
						continue;
					case 13:
						goto IL_03F3;
					case 14:
					{
						IEnumerator enumerator3 = (A_0 as Paragraph).Items.GetEnumerator();
						num = 9;
						continue;
					}
					case 15:
						goto IL_0411;
					case 16:
						if (bookmark.BookmarkEnd != null)
						{
							num = 8;
							continue;
						}
						goto IL_0411;
					}
					if (A_0 is Paragraph)
					{
						num = 14;
						continue;
					}
					num = 12;
					continue;
					IL_00CD:
					num = 16;
					continue;
					IL_03F3:
					bookmark.BookmarkStart.ᜃ = true;
					num = 10;
					continue;
					IL_0411:
					base.Document.Bookmarks.InnerList.Remove(bookmark);
					num = 7;
				}
				IL_0434:
				return;
				IL_04E2:
				try
				{
					num = 4;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0731;
						case 1:
						{
							IEnumerator enumerator;
							if (!enumerator.MoveNext())
							{
								num = 2;
								continue;
							}
							TableRow tableRow = (TableRow)enumerator.Current;
							IEnumerator enumerator4 = tableRow.Cells.GetEnumerator();
							num = 3;
							continue;
						}
						case 2:
							num = 0;
							continue;
						case 3:
							try
							{
								num = 2;
								for (;;)
								{
									switch (num)
									{
									case 0:
										try
										{
											num = 0;
											for (;;)
											{
												switch (num)
												{
												case 1:
												{
													IEnumerator enumerator5;
													if (!enumerator5.MoveNext())
													{
														num = 2;
														continue;
													}
													BodyRegion bodyRegion2 = (BodyRegion)enumerator5.Current;
													this.ᜀ(bodyRegion2);
													num = 3;
													continue;
												}
												case 2:
													num = 4;
													continue;
												case 4:
													goto IL_05F1;
												}
												IL_05AA:
												num = 1;
												continue;
												goto IL_05AA;
											}
											IL_05F1:;
										}
										finally
										{
											for (;;)
											{
												IEnumerator enumerator5;
												IDisposable disposable3 = enumerator5 as IDisposable;
												num = 0;
												for (;;)
												{
													switch (num)
													{
													case 0:
														if (disposable3 != null)
														{
															num = 2;
															continue;
														}
														goto IL_063B;
													case 1:
														goto IL_0639;
													case 2:
														disposable3.Dispose();
														num = 1;
														continue;
													}
													break;
												}
											}
											IL_0639:
											IL_063B:;
										}
										break;
									case 1:
									{
										IEnumerator enumerator4;
										if (!enumerator4.MoveNext())
										{
											num = 4;
											continue;
										}
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_065D;
										default:
										{
											if (false)
											{
											}
											TableCell tableCell = (TableCell)enumerator4.Current;
											IEnumerator enumerator5 = tableCell.Items.GetEnumerator();
											num = 0;
											continue;
										}
										}
										break;
									}
									case 3:
										goto IL_06B4;
									case 4:
										goto IL_065D;
									}
									IL_063C:
									num = 1;
									continue;
									goto IL_063C;
									IL_065D:
									num = 3;
								}
								IL_06B4:;
							}
							finally
							{
								for (;;)
								{
									IEnumerator enumerator4;
									IDisposable disposable4 = enumerator4 as IDisposable;
									num = 1;
									for (;;)
									{
										switch (num)
										{
										case 0:
											goto IL_06FC;
										case 1:
											if (disposable4 != null)
											{
												num = 2;
												continue;
											}
											goto IL_06FE;
										case 2:
											disposable4.Dispose();
											num = 0;
											continue;
										}
										break;
									}
								}
								IL_06FC:
								IL_06FE:;
							}
							break;
						}
						IL_06FF:
						num = 1;
						continue;
						goto IL_06FF;
					}
					IL_0731:;
				}
				finally
				{
					for (;;)
					{
						IEnumerator enumerator;
						IDisposable disposable5 = enumerator as IDisposable;
						num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (disposable5 != null)
								{
									num = 2;
									continue;
								}
								goto IL_077E;
							case 1:
								goto IL_077C;
							case 2:
								disposable5.Dispose();
								num = 1;
								continue;
							}
							break;
						}
					}
					IL_077C:
					IL_077E:;
				}
				return;
			}
			}
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x0002C348 File Offset: 0x0002B348
		internal DocumentObject ᜁ(DocumentObject A_0)
		{
			int num;
			for (;;)
			{
				num = this.IndexOf(A_0);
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
							goto IL_003E;
						default:
							if (false)
							{
							}
							num2 = 2;
							continue;
						}
						break;
					case 1:
						if (true)
						{
						}
						if (num >= 0)
						{
							num2 = 0;
							continue;
						}
						goto IL_003E;
					case 2:
						if (num > base.Count - 2)
						{
							num2 = 3;
							continue;
						}
						goto IL_0083;
					case 3:
						goto IL_0081;
					}
					break;
				}
			}
			IL_003E:
			return null;
			IL_0081:
			goto IL_003E;
			IL_0083:
			return this[num + 1];
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x0002C3E4 File Offset: 0x0002B3E4
		internal DocumentObject ᜂ(DocumentObject A_0)
		{
			int num;
			for (;;)
			{
				num = this.IndexOf(A_0);
				int num2 = 2;
				for (;;)
				{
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
							goto IL_003E;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					case 1:
						if (num > base.Count - 1)
						{
							num2 = 3;
							continue;
						}
						goto IL_0083;
					case 2:
						if (num >= 1)
						{
							num2 = 0;
							continue;
						}
						goto IL_003E;
					case 3:
						goto IL_0081;
					}
					break;
				}
			}
			IL_003E:
			return null;
			IL_0081:
			goto IL_003E;
			IL_0083:
			return this[num - 1];
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x0002C480 File Offset: 0x0002B480
		internal int ᜀ(int A_0, DocumentObjectType A_1, bool A_2)
		{
			for (;;)
			{
				IL_0000:
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						if (A_0 < 0)
						{
							num = 6;
							continue;
						}
						DocumentObject documentObject = base.InnerList[A_0] as DocumentObject;
						num = 4;
						continue;
					}
					case 1:
						return A_0;
					case 2:
						num = 0;
						continue;
					case 3:
						if (A_0 <= base.InnerList.Count - 1)
						{
							num = 2;
							continue;
						}
						return -1;
					case 4:
					{
						DocumentObject documentObject;
						if (documentObject.DocumentObjectType == A_1)
						{
							num = 1;
							continue;
						}
						goto IL_0000;
					}
					case 5:
						if (true)
						{
						}
						break;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0043;
						default:
							goto IL_008F;
						}
						break;
					}
					goto IL_0034;
					IL_0043:
					num = 3;
					continue;
					IL_0034:
					A_0 += (A_2 ? 1 : (-1));
					goto IL_0043;
				}
			}
			IL_008F:
			if (false)
			{
			}
			return -1;
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x0002C568 File Offset: 0x0002B568
		internal void ᜀ(DocumentObjectType A_0)
		{
			for (;;)
			{
				int num = 0;
				int num2 = 3;
				for (;;)
				{
					DocumentObject documentObject;
					switch (num2)
					{
					case 0:
						if (num >= base.Count)
						{
							num2 = 6;
							continue;
						}
						documentObject = this[num];
						num2 = 1;
						continue;
					case 1:
						goto IL_009E;
					case 2:
						documentObject.ᜀ(null);
						base.InnerList.RemoveAt(num);
						num--;
						num2 = 4;
						continue;
					case 3:
						goto IL_00B4;
					case 4:
						goto IL_0033;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_009E;
						default:
							if (false)
							{
							}
							goto IL_00B4;
						}
						break;
					case 6:
						return;
					}
					break;
					IL_0033:
					num++;
					num2 = 5;
					continue;
					IL_00B4:
					if (true)
					{
					}
					num2 = 0;
					continue;
					IL_009E:
					if (documentObject.DocumentObjectType != A_0)
					{
						goto IL_0033;
					}
					num2 = 2;
				}
			}
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x0002C654 File Offset: 0x0002B654
		internal void ᜀ(DocumentObjectCollection A_0)
		{
			for (;;)
			{
				int num = 0;
				int count = base.Count;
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
							goto IL_003F;
						default:
							goto IL_005D;
						}
						break;
					case 1:
						goto IL_002B;
					case 2:
						if (num >= count)
						{
							goto IL_003F;
						}
						A_0.Add(this[num].Clone());
						num++;
						num2 = 1;
						continue;
					case 3:
						goto IL_002B;
					}
					break;
					IL_002B:
					if (true)
					{
					}
					num2 = 2;
					continue;
					IL_003F:
					num2 = 0;
				}
			}
			IL_005D:
			if (false)
			{
			}
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x0002C6F4 File Offset: 0x0002B6F4
		protected virtual void OnClear()
		{
			for (;;)
			{
				int num = 0;
				int count = base.Count;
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
							goto IL_0037;
						default:
							goto IL_0055;
						}
						break;
					case 1:
						if (num >= count)
						{
							goto IL_0037;
						}
						this[num].ᜀ(null);
						num++;
						num2 = 3;
						continue;
					case 2:
						goto IL_002B;
					case 3:
						goto IL_002B;
					}
					break;
					IL_002B:
					num2 = 1;
					continue;
					IL_0037:
					num2 = 0;
				}
			}
			IL_0055:
			if (false)
			{
			}
			if (true)
			{
			}
			this.ᜀ.ᜀ(DocumentObjectCollection.ChangeItemsType.Clear, null);
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x0002C798 File Offset: 0x0002B798
		protected virtual void OnInsert(int index, DocumentObject entity)
		{
			int num = 10;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.Joined)
					{
						num2 = 9;
						continue;
					}
					goto IL_01C6;
				case 1:
					goto IL_0165;
				case 3:
					goto IL_0081;
				case 4:
				{
					Document document;
					if (base.Document != document)
					{
						num2 = 8;
						continue;
					}
					goto IL_006B;
				}
				case 5:
					goto IL_014E;
				case 6:
				{
					bool flag;
					if (!flag)
					{
						num2 = 3;
						continue;
					}
					goto IL_014E;
				}
				case 7:
					goto IL_0066;
				case 8:
					num2 = 11;
					continue;
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0081;
					default:
					{
						if (false)
						{
						}
						bool flag = entity.Owner == null;
						this.Owner.DeepDetached;
						Document document = entity.Document;
						num2 = 4;
						continue;
					}
					}
					break;
				case 10:
					goto IL_0180;
				case 11:
				{
					bool flag;
					if (!flag)
					{
						num2 = 10;
						continue;
					}
					entity.CloneRelationsTo(base.Document, this.Owner);
					num2 = 12;
					continue;
				}
				case 12:
					goto IL_006B;
				}
				if (!this.ᜀ(entity))
				{
					if (true)
					{
					}
					num2 = 7;
					continue;
				}
				num2 = 0;
				continue;
				IL_006B:
				num2 = 6;
				continue;
				IL_0081:
				entity.RemoveSelf();
				num2 = 5;
				continue;
				IL_014E:
				entity.ᜀ(this.Owner);
				num2 = 1;
			}
			IL_0066:
			string text = string.Format(ClipboardData.b("㍯፱\u1a73ᡵ\u1777\u0e79屻\u177d\uee7f\uf181\ue183\uf485ﲇꪉ\ued8b\ue08d낏\ufd91\uf693ﲕﶗ蓮\ue89b뺝쾟쒡蒣튥톧\udaa9즫躭쮯花즳隵톷풹좻톽\ue0bf뛁곃ꏅ\ue8c7뇉\ufdcb돍", num), entity.DocumentObjectType, this.Owner.DocumentObjectType);
			throw new ArgumentException(text);
			IL_0165:
			goto IL_01C6;
			IL_0180:
			throw new InvalidOperationException(ClipboardData.b("⥯ᵱų噵᭷᭹ቻ幽\uee7f\ued81\uf083ꚅ\ue987\uee89\ue88b꺍ﺏ\ufd91뒓\uf595\uf497\uf599\uf29b\uf09d얟욡蒣쎥욧\udea9얫\udaad즯銱튳쒵ힷힹ鲻톽뒿\uaac1ꇃ듅\ue8c7껉ꏋ귍ꗏ뿑뇓룕곗", num));
			IL_01C6:
			this.ᜀ.ᜀ(DocumentObjectCollection.ChangeItemsType.Add, entity);
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x0002C978 File Offset: 0x0002B978
		protected virtual void OnInsertComplete(int index, DocumentObject entity)
		{
			int num = 6;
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
						goto IL_0059;
					default:
						if (false)
						{
						}
						num = 7;
						continue;
					}
					break;
				case 2:
					num = 8;
					continue;
				case 3:
					num = 5;
					continue;
				case 4:
					if (entity is Section)
					{
						num = 1;
						continue;
					}
					return;
				case 5:
					goto IL_0059;
				case 7:
					if (entity.Document != null)
					{
						num = 3;
						continue;
					}
					return;
				case 8:
					if (true)
					{
					}
					if (!this.Owner.DeepDetached)
					{
						num = 10;
						continue;
					}
					return;
				case 9:
					(entity as Section).ᜄ();
					num = 0;
					continue;
				case 10:
					entity.CloneCommit();
					num = 4;
					continue;
				}
				if (this.Joined)
				{
					num = 2;
					continue;
				}
				break;
				IL_0059:
				if (entity.Document.ᜇ)
				{
					break;
				}
				num = 9;
			}
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x0002CAB0 File Offset: 0x0002BAB0
		protected virtual void OnRemove(int index)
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
			DocumentObject documentObject = this[index];
			documentObject.ᜀ(null);
			this.ᜀ.ᜀ(DocumentObjectCollection.ChangeItemsType.Remove, documentObject);
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x0002CB08 File Offset: 0x0002BB08
		private bool ᜀ(DocumentObject A_0)
		{
			bool flag;
			for (;;)
			{
				A_0.GetType();
				flag = this.TypesOfElement[0].IsInstanceOfType(A_0);
				int num = 4;
				for (;;)
				{
					if (true)
					{
					}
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
							break;
						}
						num = 2;
						continue;
					case 1:
						flag = this.TypesOfElement[2].IsInstanceOfType(A_0);
						num = 5;
						continue;
					case 2:
						if (this.TypesOfElement.Length > 1)
						{
							num = 7;
							continue;
						}
						goto IL_0081;
					case 3:
						goto IL_0081;
					case 4:
						if (!flag)
						{
							num = 0;
							continue;
						}
						goto IL_0081;
					case 5:
						return flag;
					case 6:
						if (!flag)
						{
							num = 1;
							continue;
						}
						return flag;
					case 7:
						flag = this.TypesOfElement[1].IsInstanceOfType(A_0);
						num = 3;
						continue;
					}
					break;
					IL_0081:
					num = 6;
				}
			}
			return flag;
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x0002CC10 File Offset: 0x0002BC10
		private int ᜅ(int A_0, DocumentObject A_1)
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if ((A_1 as Field).End != null)
					{
						num = 10;
						continue;
					}
					return A_0;
				case 1:
					num = 8;
					continue;
				case 2:
					if (A_1 is FormField)
					{
						num = 9;
						continue;
					}
					if (true)
					{
					}
					num = 5;
					continue;
				case 4:
					return A_0;
				case 5:
					if (A_1 is Field)
					{
						num = 11;
						continue;
					}
					return A_0;
				case 6:
					num = 2;
					continue;
				case 7:
					return A_0;
				case 8:
					if (!this.m_doc.ᜇ)
					{
						num = 6;
						continue;
					}
					return A_0;
				case 9:
					goto IL_0101;
				case 10:
					base.Document.ClonedFields.Push(A_1 as Field);
					num = 4;
					continue;
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0101;
					default:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					break;
				}
				if (this.m_doc != null)
				{
					num = 1;
					continue;
				}
				break;
				IL_0101:
				A_0 = this.ᜂ(A_0, A_1);
				num = 7;
			}
			return A_0;
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x0002CD6C File Offset: 0x0002BD6C
		private void ᜄ(int A_0, DocumentObject A_1)
		{
			int num = 11;
			Field field;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_009A;
				case 1:
					goto IL_010A;
				case 2:
					num = 8;
					continue;
				case 3:
					num = 5;
					continue;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_017E;
					default:
						if (false)
						{
						}
						if (base.Document.ClonedFields.Count > 0)
						{
							num = 9;
							continue;
						}
						return;
					}
					break;
				case 5:
					if (A_1 is FormField)
					{
						num = 1;
						continue;
					}
					num = 10;
					continue;
				case 6:
					if ((A_1 as FieldMark).Type == FieldMarkType.FieldSeparator)
					{
						num = 0;
						continue;
					}
					field = base.Document.ClonedFields.Pop();
					field.End = A_1 as FieldMark;
					num = 12;
					continue;
				case 7:
					num = 4;
					continue;
				case 8:
					if (!this.m_doc.ᜇ)
					{
						num = 3;
						continue;
					}
					return;
				case 9:
					field = base.Document.ClonedFields.Peek();
					num = 6;
					continue;
				case 10:
					if (A_1 is FieldMark)
					{
						goto IL_017E;
					}
					return;
				case 12:
					return;
				}
				if (this.m_doc != null)
				{
					num = 2;
					continue;
				}
				return;
				IL_017E:
				num = 7;
			}
			IL_009A:
			field.Separator = A_1 as FieldMark;
			return;
			IL_010A:
			if (true)
			{
			}
			this.ᜁ(A_0, A_1);
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x0002CF18 File Offset: 0x0002BF18
		private void ᜃ(int A_0, DocumentObject A_1)
		{
			int num = 7;
			Field field;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					num = 10;
					continue;
				case 2:
					field = base.Document.ClonedFields.Peek();
					num = 9;
					continue;
				case 3:
					if (!this.m_doc.ᜇ)
					{
						num = 6;
						continue;
					}
					return;
				case 4:
					if (A_1 is FormField)
					{
						num = 11;
						continue;
					}
					num = 8;
					continue;
				case 5:
					goto IL_009A;
				case 6:
					num = 4;
					continue;
				case 8:
					if (true)
					{
					}
					if (A_1 is FieldMark)
					{
						goto IL_0186;
					}
					return;
				case 9:
					if ((A_1 as FieldMark).Type == FieldMarkType.FieldSeparator)
					{
						num = 5;
						continue;
					}
					field = base.Document.ClonedFields.Pop();
					field.End = A_1 as FieldMark;
					num = 0;
					continue;
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0186;
					default:
						if (false)
						{
						}
						if (base.Document.ClonedFields.Count > 0)
						{
							num = 2;
							continue;
						}
						return;
					}
					break;
				case 11:
					goto IL_010A;
				case 12:
					num = 3;
					continue;
				}
				if (this.m_doc != null)
				{
					num = 12;
					continue;
				}
				return;
				IL_0186:
				num = 1;
			}
			IL_009A:
			field.Separator = A_1 as FieldMark;
			return;
			IL_010A:
			this.ᜀ(A_0, A_1);
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x0002D0C4 File Offset: 0x0002C0C4
		private int ᜂ(int A_0, DocumentObject A_1)
		{
			int num = 6;
			switch (0)
			{
			default:
				for (;;)
				{
					FormFieldType formFieldType = (A_1 as FormField).FormFieldType;
					int num2;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_038A:
						num2 = 22;
						break;
					default:
						if (false)
						{
						}
						num2 = 14;
						break;
					}
					for (;;)
					{
						CheckBoxFormField checkBoxFormField;
						TextFormField textFormField;
						DropDownFormField dropDownFormField;
						switch (num2)
						{
						case 0:
							num2 = 1;
							continue;
						case 1:
							goto IL_03A7;
						case 2:
							goto IL_00D5;
						case 3:
							num2 = 18;
							continue;
						case 4:
							if (checkBoxFormField.Name != null)
							{
								num2 = 9;
								continue;
							}
							goto IL_02D8;
						case 5:
							num2 = 17;
							continue;
						case 6:
							goto IL_0141;
						case 7:
							goto IL_01AF;
						case 8:
							goto IL_0341;
						case 9:
							num2 = 21;
							continue;
						case 10:
							goto IL_02D8;
						case 11:
							if (textFormField.Name != null)
							{
								goto IL_038A;
							}
							goto IL_00D5;
						case 12:
							if (dropDownFormField.Name != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_0141;
						case 13:
							goto IL_02A1;
						case 14:
							switch (formFieldType)
							{
							case FormFieldType.TextInput:
								textFormField = A_1 as TextFormField;
								num2 = 11;
								continue;
							case FormFieldType.CheckBox:
								checkBoxFormField = A_1 as CheckBoxFormField;
								num2 = 4;
								continue;
							case FormFieldType.DropDown:
								dropDownFormField = A_1 as DropDownFormField;
								num2 = 12;
								continue;
							default:
								num2 = 0;
								continue;
							}
							break;
						case 15:
							if (textFormField.Name == string.Empty)
							{
								num2 = 2;
								continue;
							}
							goto IL_0341;
						case 16:
							goto IL_0280;
						case 17:
							if (dropDownFormField.Name == string.Empty)
							{
								num2 = 6;
								continue;
							}
							goto IL_03DB;
						case 18:
							if (textFormField.DefaultText == string.Empty)
							{
								num2 = 16;
								continue;
							}
							goto IL_03DB;
						case 19:
							goto IL_033C;
						case 20:
							if (textFormField.DefaultText != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_0280;
						case 21:
							if (checkBoxFormField.Name == string.Empty)
							{
								num2 = 10;
								continue;
							}
							goto IL_03DB;
						case 22:
							num2 = 15;
							continue;
						}
						break;
						IL_00D5:
						string text = ClipboardData.b("㡫୭\u086fٱ⭳", num) + Guid.NewGuid().ToString().Replace(ClipboardData.b("䅫", num), ClipboardData.b("㍫", num));
						textFormField.Name = text.Substring(0, 20);
						num2 = 8;
						continue;
						IL_0141:
						string text2 = ClipboardData.b("⡫ᱭὯɱ⭳", num) + Guid.NewGuid().ToString().Replace(ClipboardData.b("䅫", num), ClipboardData.b("㍫", num));
						dropDownFormField.Name = text2.Substring(0, 20);
						num2 = 7;
						continue;
						IL_0280:
						textFormField.DefaultText = ClipboardData.b("湋汍牏灑癓", num);
						num2 = 13;
						continue;
						IL_02D8:
						string text3 = ClipboardData.b("⽫٭ᕯᅱέ⥵", num) + Guid.NewGuid().ToString().Replace(ClipboardData.b("䅫", num), ClipboardData.b("㍫", num));
						checkBoxFormField.Name = text3.Substring(0, 20);
						num2 = 19;
						continue;
						IL_0341:
						num2 = 20;
					}
				}
				IL_01AF:
				if (true)
				{
				}
				IL_02A1:
				IL_033C:
				IL_03A7:
				IL_03DB:
				(this.Owner as Paragraph).ᜂ((A_1 as FormField).Name);
				(this.Owner as Paragraph).Items.Insert(A_0, new BookmarkStart(base.Document, (A_1 as FormField).Name));
				A_0++;
				return A_0;
			}
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x0002D4FC File Offset: 0x0002C4FC
		private void ᜁ(int A_0, DocumentObject A_1)
		{
			if (A_1 is TextFormField)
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
					(this.Owner as Paragraph).Items.Insert(++A_0, new FieldMark(this.m_doc, FieldMarkType.FieldSeparator));
					(this.Owner as Paragraph).Items.Insert(++A_0, new FieldMark(this.m_doc, FieldMarkType.FieldEnd));
					(this.Owner as Paragraph).Items.Insert(++A_0, new BookmarkEnd(base.Document, (A_1 as FormField).Name));
					return;
				}
			}
			(this.Owner as Paragraph).Items.Insert(++A_0, new FieldMark(this.m_doc, FieldMarkType.FieldEnd));
			(this.Owner as Paragraph).Items.Insert(++A_0, new BookmarkEnd(base.Document, (A_1 as FormField).Name));
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x0002D61C File Offset: 0x0002C61C
		private void ᜀ(int A_0, DocumentObject A_1)
		{
			if (A_1 is TextFormField)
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
					(this.Owner as Paragraph).Items.Add(new FieldMark(this.m_doc, FieldMarkType.FieldSeparator));
					(this.Owner as Paragraph).Items.Add(new FieldMark(this.m_doc, FieldMarkType.FieldEnd));
					(this.Owner as Paragraph).Items.Add(new BookmarkEnd(base.Document, (A_1 as FormField).Name));
					return;
				}
			}
			(this.Owner as Paragraph).Items.Add(new FieldMark(this.m_doc, FieldMarkType.FieldEnd));
			(this.Owner as Paragraph).Items.Add(new BookmarkEnd(base.Document, (A_1 as FormField).Name));
		}

		// Token: 0x04000D00 RID: 3328
		internal new DocumentObjectCollection.ᜀ ᜀ = new DocumentObjectCollection.ᜀ();

		/// <summary>
		/// Specifies Item DocumentObject type.
		/// </summary>
		// Token: 0x02000531 RID: 1329
		public enum ChangeItemsType
		{
			// Token: 0x04003663 RID: 13923
			Add,
			// Token: 0x04003664 RID: 13924
			Remove,
			// Token: 0x04003665 RID: 13925
			Clear
		}

		/// <summary>
		/// Eventhandler for DocumentObjectCollection class.
		/// </summary>
		/// <param name="type">DocumentObject type.</param>
		/// <param name="entity">The DocumentObject.</param>
		// Token: 0x02000532 RID: 1330
		// (Invoke) Token: 0x06004576 RID: 17782
		public delegate void ChangeItems(DocumentObjectCollection.ChangeItemsType type, DocumentObject entity);

		// Token: 0x02000533 RID: 1331
		internal new class ᜀ : IEnumerable
		{
			// Token: 0x06004579 RID: 17785 RVA: 0x00408DD4 File Offset: 0x00407DD4
			public void ᜁ(DocumentObjectCollection.ChangeItems A_0)
			{
				int num = 14;
				if (!this.ᜀ.Contains(A_0))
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
						this.ᜀ.Add(A_0);
						return;
					}
				}
				if (true)
				{
				}
				throw new ArgumentException(ClipboardData.b("ᱳ\u1775ᙷṹၻ᭽\uf27fꊁ\ue583\uea85慎\uef89\ued8b\uea8d\ue98f늑\uf193\uee95\uf197\ue999\ue89b\ued9d", num));
			}

			// Token: 0x0600457A RID: 17786 RVA: 0x00408E48 File Offset: 0x00407E48
			public void ᜀ(DocumentObjectCollection.ChangeItems A_0)
			{
				int num = 16;
				if (this.ᜀ.Contains(A_0))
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
						this.ᜀ.Remove(A_0);
						return;
					}
				}
				if (true)
				{
				}
				throw new ArgumentException(ClipboardData.b("ṵ\u1977ᑹ\u187bች\ue57f\uf081ꒃ\ue885\ue787ﺉ겋\ueb8d\ue88fﮑ\ue793\ue295\ueb97", num));
			}

			// Token: 0x0600457B RID: 17787 RVA: 0x00408EC0 File Offset: 0x00407EC0
			public IEnumerator ᜀ()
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
				return this.ᜀ.GetEnumerator();
			}

			// Token: 0x0600457C RID: 17788 RVA: 0x00408F0C File Offset: 0x00407F0C
			public void ᜀ(DocumentObjectCollection.ChangeItemsType A_0, DocumentObject A_1)
			{
				using (List<DocumentObjectCollection.ChangeItems>.Enumerator enumerator = this.ᜀ.GetEnumerator())
				{
					int num = 4;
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
							{
								if (!enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								DocumentObjectCollection.ChangeItems changeItems = enumerator.Current;
								changeItems.DynamicInvoke(new object[] { A_0, A_1 });
								num = 3;
								continue;
							}
							case 1:
								goto IL_00A4;
							case 2:
								num = 1;
								continue;
							}
							break;
						}
						IL_007E:
						num = 0;
						continue;
						IL_004E:
						goto IL_007E;
						goto IL_004E;
					}
					IL_00A4:;
				}
				if (true)
				{
				}
			}

			// Token: 0x04003666 RID: 13926
			private List<DocumentObjectCollection.ChangeItems> ᜀ = new List<DocumentObjectCollection.ChangeItems>();
		}
	}
}
