using System;
using iTextSharp.text.error_messages;

namespace iTextSharp.text.pdf
{
	// Token: 0x0200016C RID: 364
	public sealed class BidiOrder
	{
		/// Initialize using an array of direction types.  Types range from TYPE_MIN to TYPE_MAX inclusive
		/// and represent the direction codes of the characters in the text.
		///
		/// @param types the types array
		// Token: 0x06000DB7 RID: 3511 RVA: 0x0004ABC7 File Offset: 0x00049BC7
		public BidiOrder(sbyte[] types)
		{
			BidiOrder.ValidateTypes(types);
			this.initialTypes = (sbyte[])types.Clone();
			this.RunAlgorithm();
		}

		/// Initialize using an array of direction types and an externally supplied paragraph embedding level.
		/// The embedding level may be -1, 0, or 1.  -1 means to apply the default algorithm (rules P2 and P3),
		/// 0 is for LTR paragraphs, and 1 is for RTL paragraphs.
		///
		/// @param types the types array
		/// @param paragraphEmbeddingLevel the externally supplied paragraph embedding level.
		// Token: 0x06000DB8 RID: 3512 RVA: 0x0004ABF3 File Offset: 0x00049BF3
		public BidiOrder(sbyte[] types, sbyte paragraphEmbeddingLevel)
		{
			BidiOrder.ValidateTypes(types);
			BidiOrder.ValidateParagraphEmbeddingLevel(paragraphEmbeddingLevel);
			this.initialTypes = (sbyte[])types.Clone();
			this.paragraphEmbeddingLevel = paragraphEmbeddingLevel;
			this.RunAlgorithm();
		}

		// Token: 0x06000DB9 RID: 3513 RVA: 0x0004AC2C File Offset: 0x00049C2C
		public BidiOrder(char[] text, int offset, int length, sbyte paragraphEmbeddingLevel)
		{
			this.initialTypes = new sbyte[length];
			for (int i = 0; i < length; i++)
			{
				this.initialTypes[i] = BidiOrder.rtypes[(int)text[offset + i]];
			}
			BidiOrder.ValidateParagraphEmbeddingLevel(paragraphEmbeddingLevel);
			this.paragraphEmbeddingLevel = paragraphEmbeddingLevel;
			this.RunAlgorithm();
		}

		// Token: 0x06000DBA RID: 3514 RVA: 0x0004AC86 File Offset: 0x00049C86
		public static sbyte GetDirection(char c)
		{
			return BidiOrder.rtypes[(int)c];
		}

		/// The algorithm.
		/// Does not include line-based processing (Rules L1, L2).
		/// These are applied later in the line-based phase of the algorithm.
		// Token: 0x06000DBB RID: 3515 RVA: 0x0004AC90 File Offset: 0x00049C90
		private void RunAlgorithm()
		{
			this.textLength = this.initialTypes.Length;
			this.resultTypes = (sbyte[])this.initialTypes.Clone();
			if (this.paragraphEmbeddingLevel == -1)
			{
				this.DetermineParagraphEmbeddingLevel();
			}
			this.resultLevels = new sbyte[this.textLength];
			this.SetLevels(0, this.textLength, this.paragraphEmbeddingLevel);
			this.DetermineExplicitEmbeddingLevels();
			this.textLength = this.RemoveExplicitCodes();
			sbyte b = this.paragraphEmbeddingLevel;
			int num;
			for (int i = 0; i < this.textLength; i = num)
			{
				sbyte b2 = this.resultLevels[i];
				sbyte b3 = BidiOrder.TypeForLevel((int)Math.Max(b, b2));
				num = i + 1;
				while (num < this.textLength && this.resultLevels[num] == b2)
				{
					num++;
				}
				sbyte b4 = ((num < this.textLength) ? this.resultLevels[num] : this.paragraphEmbeddingLevel);
				sbyte b5 = BidiOrder.TypeForLevel((int)Math.Max(b4, b2));
				this.ResolveWeakTypes(i, num, b2, b3, b5);
				this.ResolveNeutralTypes(i, num, b2, b3, b5);
				this.ResolveImplicitLevels(i, num, b2, b3, b5);
				b = b2;
			}
			this.textLength = this.ReinsertExplicitCodes(this.textLength);
		}

		// Token: 0x06000DBC RID: 3516 RVA: 0x0004ADC4 File Offset: 0x00049DC4
		private void DetermineParagraphEmbeddingLevel()
		{
			sbyte b = -1;
			for (int i = 0; i < this.textLength; i++)
			{
				sbyte b2 = this.resultTypes[i];
				if (b2 == 0 || b2 == 4 || b2 == 3)
				{
					b = b2;
					break;
				}
			}
			if (b == -1)
			{
				this.paragraphEmbeddingLevel = 0;
				return;
			}
			if (b == 0)
			{
				this.paragraphEmbeddingLevel = 0;
				return;
			}
			this.paragraphEmbeddingLevel = 1;
		}

		// Token: 0x06000DBD RID: 3517 RVA: 0x0004AE1C File Offset: 0x00049E1C
		private void DetermineExplicitEmbeddingLevels()
		{
			this.embeddings = BidiOrder.ProcessEmbeddings(this.resultTypes, this.paragraphEmbeddingLevel);
			for (int i = 0; i < this.textLength; i++)
			{
				sbyte b = this.embeddings[i];
				if (((int)b & 128) != 0)
				{
					b &= sbyte.MaxValue;
					this.resultTypes[i] = BidiOrder.TypeForLevel((int)b);
				}
				this.resultLevels[i] = b;
			}
		}

		/// Rules X9.
		/// Remove explicit codes so that they may be ignored during the remainder
		/// of the main portion of the algorithm.  The length of the resulting text
		/// is returned.
		/// @return the length of the data excluding explicit codes and BN.
		// Token: 0x06000DBE RID: 3518 RVA: 0x0004AE80 File Offset: 0x00049E80
		private int RemoveExplicitCodes()
		{
			int num = 0;
			for (int i = 0; i < this.textLength; i++)
			{
				sbyte b = this.initialTypes[i];
				if (b != 1 && b != 5 && b != 2 && b != 6 && b != 7 && b != 14)
				{
					this.embeddings[num] = this.embeddings[i];
					this.resultTypes[num] = this.resultTypes[i];
					this.resultLevels[num] = this.resultLevels[i];
					num++;
				}
			}
			return num;
		}

		/// Reinsert levels information for explicit codes.
		/// This is for ease of relating the level information
		/// to the original input data.  Note that the levels
		/// assigned to these codes are arbitrary, they're
		/// chosen so as to avoid breaking level runs.
		/// @param textLength the length of the data after compression
		/// @return the length of the data (original length of
		/// types array supplied to constructor)
		// Token: 0x06000DBF RID: 3519 RVA: 0x0004AEF8 File Offset: 0x00049EF8
		private int ReinsertExplicitCodes(int textLength)
		{
			int num = this.initialTypes.Length;
			while (--num >= 0)
			{
				sbyte b = this.initialTypes[num];
				if (b == 1 || b == 5 || b == 2 || b == 6 || b == 7 || b == 14)
				{
					this.embeddings[num] = 0;
					this.resultTypes[num] = b;
					this.resultLevels[num] = -1;
				}
				else
				{
					textLength--;
					this.embeddings[num] = this.embeddings[textLength];
					this.resultTypes[num] = this.resultTypes[textLength];
					this.resultLevels[num] = this.resultLevels[textLength];
				}
			}
			if (this.resultLevels[0] == -1)
			{
				this.resultLevels[0] = this.paragraphEmbeddingLevel;
			}
			for (int i = 1; i < this.initialTypes.Length; i++)
			{
				if (this.resultLevels[i] == -1)
				{
					this.resultLevels[i] = this.resultLevels[i - 1];
				}
			}
			return this.initialTypes.Length;
		}

		/// 2) determining explicit levels
		/// Rules X1 - X8
		///
		/// The interaction of these rules makes handling them a bit complex.
		/// This examines resultTypes but does not modify it.  It returns embedding and
		/// override information in the result array.  The low 7 bits are the level, the high
		/// bit is set if the level is an override, and clear if it is an embedding.
		// Token: 0x06000DC0 RID: 3520 RVA: 0x0004AFE0 File Offset: 0x00049FE0
		private static sbyte[] ProcessEmbeddings(sbyte[] resultTypes, sbyte paragraphEmbeddingLevel)
		{
			int num = 62;
			int num2 = resultTypes.Length;
			sbyte[] array = new sbyte[num2];
			sbyte[] array2 = new sbyte[num];
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			sbyte b = paragraphEmbeddingLevel;
			sbyte b2 = paragraphEmbeddingLevel;
			for (int i = 0; i < num2; i++)
			{
				array[i] = b2;
				sbyte b3 = resultTypes[i];
				sbyte b4 = b3;
				switch (b4)
				{
				case 1:
				case 2:
				case 5:
				case 6:
					if (num5 == 0)
					{
						sbyte b5;
						if (b3 == 5 || b3 == 6)
						{
							b5 = (b + 1) | 1;
						}
						else
						{
							b5 = (b + 2) & -2;
						}
						if ((int)b5 < num)
						{
							array2[num3] = b2;
							num3++;
							b = b5;
							if (b3 == 2 || b3 == 6)
							{
								b2 = (sbyte)((byte)b5 | 128);
							}
							else
							{
								b2 = b5;
							}
							array[i] = b2;
							break;
						}
						if (b == 60)
						{
							num4++;
							break;
						}
					}
					num5++;
					break;
				case 3:
				case 4:
					break;
				case 7:
					if (num5 > 0)
					{
						num5--;
					}
					else if (num4 > 0 && b != 61)
					{
						num4--;
					}
					else if (num3 > 0)
					{
						num3--;
						b2 = array2[num3];
						b = b2 & sbyte.MaxValue;
					}
					break;
				default:
					if (b4 == 15)
					{
						num3 = 0;
						num5 = 0;
						num4 = 0;
						b = paragraphEmbeddingLevel;
						b2 = paragraphEmbeddingLevel;
						array[i] = paragraphEmbeddingLevel;
					}
					break;
				}
			}
			return array;
		}

		/// 3) resolving weak types
		/// Rules W1-W7.
		///
		/// Note that some weak types (EN, AN) remain after this processing is complete.
		// Token: 0x06000DC1 RID: 3521 RVA: 0x0004B12C File Offset: 0x0004A12C
		private void ResolveWeakTypes(int start, int limit, sbyte level, sbyte sor, sbyte eor)
		{
			sbyte b = sor;
			for (int i = start; i < limit; i++)
			{
				sbyte b2 = this.resultTypes[i];
				if (b2 == 13)
				{
					this.resultTypes[i] = b;
				}
				else
				{
					b = b2;
				}
			}
			for (int j = start; j < limit; j++)
			{
				if (this.resultTypes[j] == 8)
				{
					int k = j - 1;
					while (k >= start)
					{
						sbyte b3 = this.resultTypes[k];
						if (b3 == 0 || b3 == 3 || b3 == 4)
						{
							if (b3 == 4)
							{
								this.resultTypes[j] = 11;
								break;
							}
							break;
						}
						else
						{
							k--;
						}
					}
				}
			}
			for (int l = start; l < limit; l++)
			{
				if (this.resultTypes[l] == 4)
				{
					this.resultTypes[l] = 3;
				}
			}
			for (int m = start + 1; m < limit - 1; m++)
			{
				if (this.resultTypes[m] == 9 || this.resultTypes[m] == 12)
				{
					sbyte b4 = this.resultTypes[m - 1];
					sbyte b5 = this.resultTypes[m + 1];
					if (b4 == 8 && b5 == 8)
					{
						this.resultTypes[m] = 8;
					}
					else if (this.resultTypes[m] == 12 && b4 == 11 && b5 == 11)
					{
						this.resultTypes[m] = 11;
					}
				}
			}
			for (int n = start; n < limit; n++)
			{
				if (this.resultTypes[n] == 10)
				{
					int num = n;
					int num2 = this.FindRunLimit(num, limit, new sbyte[] { 10 });
					sbyte b6 = ((num == start) ? sor : this.resultTypes[num - 1]);
					if (b6 != 8)
					{
						b6 = ((num2 == limit) ? eor : this.resultTypes[num2]);
					}
					if (b6 == 8)
					{
						this.SetTypes(num, num2, 8);
					}
					n = num2;
				}
			}
			for (int num3 = start; num3 < limit; num3++)
			{
				sbyte b7 = this.resultTypes[num3];
				if (b7 == 9 || b7 == 10 || b7 == 12)
				{
					this.resultTypes[num3] = 18;
				}
			}
			for (int num4 = start; num4 < limit; num4++)
			{
				if (this.resultTypes[num4] == 8)
				{
					sbyte b8 = sor;
					for (int num5 = num4 - 1; num5 >= start; num5--)
					{
						sbyte b9 = this.resultTypes[num5];
						if (b9 == 0 || b9 == 3)
						{
							b8 = b9;
							break;
						}
					}
					if (b8 == 0)
					{
						this.resultTypes[num4] = 0;
					}
				}
			}
		}

		/// 6) resolving neutral types
		/// Rules N1-N2.
		// Token: 0x06000DC2 RID: 3522 RVA: 0x0004B374 File Offset: 0x0004A374
		private void ResolveNeutralTypes(int start, int limit, sbyte level, sbyte sor, sbyte eor)
		{
			for (int i = start; i < limit; i++)
			{
				sbyte b = this.resultTypes[i];
				if (b == 17 || b == 18 || b == 15 || b == 16)
				{
					int num = i;
					int num2 = this.FindRunLimit(num, limit, new sbyte[] { 15, 16, 17, 18 });
					sbyte b2;
					if (num == start)
					{
						b2 = sor;
					}
					else
					{
						b2 = this.resultTypes[num - 1];
						if (b2 != 0 && b2 != 3)
						{
							if (b2 == 11)
							{
								b2 = 3;
							}
							else if (b2 == 8)
							{
								b2 = 3;
							}
						}
					}
					sbyte b3;
					if (num2 == limit)
					{
						b3 = eor;
					}
					else
					{
						b3 = this.resultTypes[num2];
						if (b3 != 0 && b3 != 3)
						{
							if (b3 == 11)
							{
								b3 = 3;
							}
							else if (b3 == 8)
							{
								b3 = 3;
							}
						}
					}
					sbyte b4;
					if (b2 == b3)
					{
						b4 = b2;
					}
					else
					{
						b4 = BidiOrder.TypeForLevel((int)level);
					}
					this.SetTypes(num, num2, b4);
					i = num2;
				}
			}
		}

		/// 7) resolving implicit embedding levels
		/// Rules I1, I2.
		// Token: 0x06000DC3 RID: 3523 RVA: 0x0004B454 File Offset: 0x0004A454
		private void ResolveImplicitLevels(int start, int limit, sbyte level, sbyte sor, sbyte eor)
		{
			if ((level & 1) == 0)
			{
				for (int i = start; i < limit; i++)
				{
					sbyte b = this.resultTypes[i];
					if (b != 0)
					{
						if (b == 3)
						{
							sbyte[] array = this.resultLevels;
							int num = i;
							array[num] += 1;
						}
						else
						{
							sbyte[] array2 = this.resultLevels;
							int num2 = i;
							array2[num2] += 2;
						}
					}
				}
				return;
			}
			for (int j = start; j < limit; j++)
			{
				sbyte b2 = this.resultTypes[j];
				if (b2 != 3)
				{
					sbyte[] array3 = this.resultLevels;
					int num3 = j;
					array3[num3] += 1;
				}
			}
		}

		// Token: 0x06000DC4 RID: 3524 RVA: 0x0004B4EC File Offset: 0x0004A4EC
		public byte[] GetLevels()
		{
			return this.GetLevels(new int[] { this.textLength });
		}

		// Token: 0x06000DC5 RID: 3525 RVA: 0x0004B510 File Offset: 0x0004A510
		public byte[] GetLevels(int[] linebreaks)
		{
			BidiOrder.ValidateLineBreaks(linebreaks, this.textLength);
			byte[] array = new byte[this.resultLevels.Length];
			for (int i = 0; i < this.resultLevels.Length; i++)
			{
				array[i] = (byte)this.resultLevels[i];
			}
			for (int j = 0; j < array.Length; j++)
			{
				sbyte b = this.initialTypes[j];
				if (b == 15 || b == 16)
				{
					array[j] = (byte)this.paragraphEmbeddingLevel;
					int num = j - 1;
					while (num >= 0 && BidiOrder.IsWhitespace(this.initialTypes[num]))
					{
						array[num] = (byte)this.paragraphEmbeddingLevel;
						num--;
					}
				}
			}
			int num2 = 0;
			foreach (int num3 in linebreaks)
			{
				int num4 = num3 - 1;
				while (num4 >= num2 && BidiOrder.IsWhitespace(this.initialTypes[num4]))
				{
					array[num4] = (byte)this.paragraphEmbeddingLevel;
					num4--;
				}
				num2 = num3;
			}
			return array;
		}

		/// Return multiline reordering array for a given level array.
		/// Reordering does not occur across a line break.
		// Token: 0x06000DC6 RID: 3526 RVA: 0x0004B600 File Offset: 0x0004A600
		private static int[] ComputeMultilineReordering(sbyte[] levels, int[] linebreaks)
		{
			int[] array = new int[levels.Length];
			int num = 0;
			foreach (int num2 in linebreaks)
			{
				sbyte[] array2 = new sbyte[num2 - num];
				Array.Copy(levels, num, array2, 0, array2.Length);
				int[] array3 = BidiOrder.ComputeReordering(array2);
				for (int j = 0; j < array3.Length; j++)
				{
					array[num + j] = array3[j] + num;
				}
				num = num2;
			}
			return array;
		}

		/// Return reordering array for a given level array.  This reorders a single line.
		/// The reordering is a visual to logical map.  For example,
		/// the leftmost char is string.CharAt(order[0]).
		/// Rule L2.
		// Token: 0x06000DC7 RID: 3527 RVA: 0x0004B670 File Offset: 0x0004A670
		private static int[] ComputeReordering(sbyte[] levels)
		{
			int num = levels.Length;
			int[] array = new int[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = i;
			}
			sbyte b = 0;
			sbyte b2 = 63;
			for (int j = 0; j < num; j++)
			{
				sbyte b3 = levels[j];
				if (b3 > b)
				{
					b = b3;
				}
				if ((b3 & 1) != 0 && b3 < b2)
				{
					b2 = b3;
				}
			}
			for (int k = (int)b; k >= (int)b2; k--)
			{
				for (int l = 0; l < num; l++)
				{
					if ((int)levels[l] >= k)
					{
						int num2 = l;
						int num3 = l + 1;
						while (num3 < num && (int)levels[num3] >= k)
						{
							num3++;
						}
						int m = num2;
						int num4 = num3 - 1;
						while (m < num4)
						{
							int num5 = array[m];
							array[m] = array[num4];
							array[num4] = num5;
							m++;
							num4--;
						}
						l = num3;
					}
				}
			}
			return array;
		}

		/// Return the base level of the paragraph.
		// Token: 0x06000DC8 RID: 3528 RVA: 0x0004B74B File Offset: 0x0004A74B
		public sbyte GetBaseLevel()
		{
			return this.paragraphEmbeddingLevel;
		}

		/// Return true if the type is considered a whitespace type for the line break rules.
		// Token: 0x06000DC9 RID: 3529 RVA: 0x0004B754 File Offset: 0x0004A754
		private static bool IsWhitespace(sbyte biditype)
		{
			switch (biditype)
			{
			case 1:
			case 2:
			case 5:
			case 6:
			case 7:
				break;
			case 3:
			case 4:
				return false;
			default:
				if (biditype != 14 && biditype != 17)
				{
					return false;
				}
				break;
			}
			return true;
		}

		/// Return the strong type (L or R) corresponding to the level.
		// Token: 0x06000DCA RID: 3530 RVA: 0x0004B794 File Offset: 0x0004A794
		private static sbyte TypeForLevel(int level)
		{
			if ((level & 1) != 0)
			{
				return 3;
			}
			return 0;
		}

		/// Return the limit of the run starting at index that includes only resultTypes in validSet.
		/// This checks the value at index, and will return index if that value is not in validSet.
		// Token: 0x06000DCB RID: 3531 RVA: 0x0004B7A0 File Offset: 0x0004A7A0
		private int FindRunLimit(int index, int limit, sbyte[] validSet)
		{
			index--;
			IL_0026:
			while (++index < limit)
			{
				sbyte b = this.resultTypes[index];
				for (int i = 0; i < validSet.Length; i++)
				{
					if (b == validSet[i])
					{
						goto IL_0026;
					}
				}
				return index;
			}
			return limit;
		}

		/// Return the start of the run including index that includes only resultTypes in validSet.
		/// This assumes the value at index is valid, and does not check it.
		// Token: 0x06000DCC RID: 3532 RVA: 0x0004B7E0 File Offset: 0x0004A7E0
		private int FindRunStart(int index, sbyte[] validSet)
		{
			IL_0023:
			while (--index >= 0)
			{
				sbyte b = this.resultTypes[index];
				for (int i = 0; i < validSet.Length; i++)
				{
					if (b == validSet[i])
					{
						goto IL_0023;
					}
				}
				return index + 1;
			}
			return 0;
		}

		/// Set resultTypes from start up to (but not including) limit to newType.
		// Token: 0x06000DCD RID: 3533 RVA: 0x0004B81C File Offset: 0x0004A81C
		private void SetTypes(int start, int limit, sbyte newType)
		{
			for (int i = start; i < limit; i++)
			{
				this.resultTypes[i] = newType;
			}
		}

		/// Set resultLevels from start up to (but not including) limit to newLevel.
		// Token: 0x06000DCE RID: 3534 RVA: 0x0004B840 File Offset: 0x0004A840
		private void SetLevels(int start, int limit, sbyte newLevel)
		{
			for (int i = start; i < limit; i++)
			{
				this.resultLevels[i] = newLevel;
			}
		}

		/// Throw exception if type array is invalid.
		// Token: 0x06000DCF RID: 3535 RVA: 0x0004B864 File Offset: 0x0004A864
		private static void ValidateTypes(sbyte[] types)
		{
			if (types == null)
			{
				throw new ArgumentException(MessageLocalization.GetComposedMessage("types.is.null"));
			}
			for (int i = 0; i < types.Length; i++)
			{
				if (types[i] < 0 || types[i] > 18)
				{
					throw new ArgumentException(MessageLocalization.GetComposedMessage("illegal.type.value.at.1.2", i, types[i]));
				}
			}
			for (int j = 0; j < types.Length - 1; j++)
			{
				if (types[j] == 15)
				{
					throw new ArgumentException(MessageLocalization.GetComposedMessage("b.type.before.end.of.paragraph.at.index.1", j));
				}
			}
		}

		/// Throw exception if paragraph embedding level is invalid. Special allowance for -1 so that
		/// default processing can still be performed when using this API.
		// Token: 0x06000DD0 RID: 3536 RVA: 0x0004B8EA File Offset: 0x0004A8EA
		private static void ValidateParagraphEmbeddingLevel(sbyte paragraphEmbeddingLevel)
		{
			if (paragraphEmbeddingLevel != -1 && paragraphEmbeddingLevel != 0 && paragraphEmbeddingLevel != 1)
			{
				throw new ArgumentException(MessageLocalization.GetComposedMessage("illegal.paragraph.embedding.level.1", paragraphEmbeddingLevel));
			}
		}

		/// Throw exception if line breaks array is invalid.
		// Token: 0x06000DD1 RID: 3537 RVA: 0x0004B910 File Offset: 0x0004A910
		private static void ValidateLineBreaks(int[] linebreaks, int textLength)
		{
			int num = 0;
			for (int i = 0; i < linebreaks.Length; i++)
			{
				int num2 = linebreaks[i];
				if (num2 <= num)
				{
					throw new ArgumentException(MessageLocalization.GetComposedMessage("bad.linebreak.1.at.index.2", num2, i));
				}
				num = num2;
			}
			if (num != textLength)
			{
				throw new ArgumentException(MessageLocalization.GetComposedMessage("last.linebreak.must.be.at.1", textLength));
			}
		}

		// Token: 0x06000DD2 RID: 3538 RVA: 0x0004C6EC File Offset: 0x0004B6EC
		static BidiOrder()
		{
			for (int i = 0; i < BidiOrder.baseTypes.Length; i++)
			{
				int j = (int)BidiOrder.baseTypes[i];
				int num = (int)BidiOrder.baseTypes[++i];
				sbyte b = (sbyte)BidiOrder.baseTypes[++i];
				while (j <= num)
				{
					BidiOrder.rtypes[j++] = b;
				}
			}
		}

		/// Left-to-right
		// Token: 0x04000A0C RID: 2572
		public const sbyte L = 0;

		/// Left-to-Right Embedding 
		// Token: 0x04000A0D RID: 2573
		public const sbyte LRE = 1;

		/// Left-to-Right Override 
		// Token: 0x04000A0E RID: 2574
		public const sbyte LRO = 2;

		/// Right-to-Left 
		// Token: 0x04000A0F RID: 2575
		public const sbyte R = 3;

		/// Right-to-Left Arabic 
		// Token: 0x04000A10 RID: 2576
		public const sbyte AL = 4;

		/// Right-to-Left Embedding 
		// Token: 0x04000A11 RID: 2577
		public const sbyte RLE = 5;

		/// Right-to-Left Override 
		// Token: 0x04000A12 RID: 2578
		public const sbyte RLO = 6;

		/// Pop Directional Format 
		// Token: 0x04000A13 RID: 2579
		public const sbyte PDF = 7;

		/// European Number 
		// Token: 0x04000A14 RID: 2580
		public const sbyte EN = 8;

		/// European Number Separator 
		// Token: 0x04000A15 RID: 2581
		public const sbyte ES = 9;

		/// European Number Terminator 
		// Token: 0x04000A16 RID: 2582
		public const sbyte ET = 10;

		/// Arabic Number 
		// Token: 0x04000A17 RID: 2583
		public const sbyte AN = 11;

		/// Common Number Separator 
		// Token: 0x04000A18 RID: 2584
		public const sbyte CS = 12;

		/// Non-Spacing Mark 
		// Token: 0x04000A19 RID: 2585
		public const sbyte NSM = 13;

		/// Boundary Neutral 
		// Token: 0x04000A1A RID: 2586
		public const sbyte BN = 14;

		/// Paragraph Separator 
		// Token: 0x04000A1B RID: 2587
		public const sbyte B = 15;

		/// Segment Separator 
		// Token: 0x04000A1C RID: 2588
		public const sbyte S = 16;

		/// Whitespace 
		// Token: 0x04000A1D RID: 2589
		public const sbyte WS = 17;

		/// Other Neutrals 
		// Token: 0x04000A1E RID: 2590
		public const sbyte ON = 18;

		/// Minimum bidi type value. 
		// Token: 0x04000A1F RID: 2591
		public const sbyte TYPE_MIN = 0;

		/// Maximum bidi type value. 
		// Token: 0x04000A20 RID: 2592
		public const sbyte TYPE_MAX = 18;

		// Token: 0x04000A21 RID: 2593
		private sbyte[] initialTypes;

		// Token: 0x04000A22 RID: 2594
		private sbyte[] embeddings;

		// Token: 0x04000A23 RID: 2595
		private sbyte paragraphEmbeddingLevel = -1;

		// Token: 0x04000A24 RID: 2596
		private int textLength;

		// Token: 0x04000A25 RID: 2597
		private sbyte[] resultTypes;

		// Token: 0x04000A26 RID: 2598
		private sbyte[] resultLevels;

		// Token: 0x04000A27 RID: 2599
		private static sbyte[] rtypes = new sbyte[65536];

		// Token: 0x04000A28 RID: 2600
		private static char[] baseTypes = new char[]
		{
			'\0', '\b', '\u000e', '\t', '\t', '\u0010', '\n', '\n', '\u000f', '\v',
			'\v', '\u0010', '\f', '\f', '\u0011', '\r', '\r', '\u000f', '\u000e', '\u001b',
			'\u000e', '\u001c', '\u001e', '\u000f', '\u001f', '\u001f', '\u0010', ' ', ' ', '\u0011',
			'!', '"', '\u0012', '#', '%', '\n', '&', '*', '\u0012', '+',
			'+', '\n', ',', ',', '\f', '-', '-', '\n', '.', '.',
			'\f', '/', '/', '\t', '0', '9', '\b', ':', ':', '\f',
			';', '@', '\u0012', 'A', 'Z', '\0', '[', '`', '\u0012', 'a',
			'z', '\0', '{', '~', '\u0012', '\u007f', '\u0084', '\u000e', '\u0085', '\u0085',
			'\u000f', '\u0086', '\u009f', '\u000e', '\u00a0', '\u00a0', '\f', '¡', '¡', '\u0012',
			'¢', '¥', '\n', '¦', '©', '\u0012', 'ª', 'ª', '\0', '«',
			'\u00af', '\u0012', '°', '±', '\n', '²', '³', '\b', '\u00b4', '\u00b4',
			'\u0012', 'µ', 'µ', '\0', '¶', '\u00b8', '\u0012', '¹', '¹', '\b',
			'º', 'º', '\0', '»', '¿', '\u0012', 'À', 'Ö', '\0', '×',
			'×', '\u0012', 'Ø', 'ö', '\0', '÷', '÷', '\u0012', 'ø', 'ʸ',
			'\0', 'ʹ', 'ʺ', '\u0012', 'ʻ', 'ˁ', '\0', '\u02c2', 'ˏ', '\u0012',
			'ː', 'ˑ', '\0', '\u02d2', '\u02df', '\u0012', 'ˠ', 'ˤ', '\0', '\u02e5',
			'\u02ed', '\u0012', 'ˮ', 'ˮ', '\0', '\u02ef', '\u02ff', '\u0012', '\u0300', '\u0357',
			'\r', '\u0358', '\u035c', '\0', '\u035d', '\u036f', '\r', 'Ͱ', 'ͳ', '\0',
			'ʹ', '\u0375', '\u0012', 'Ͷ', 'ͽ', '\0', ';', ';', '\u0012', 'Ϳ',
			'\u0383', '\0', '\u0384', '\u0385', '\u0012', 'Ά', 'Ά', '\0', '·', '·',
			'\u0012', 'Έ', 'ϵ', '\0', '϶', '϶', '\u0012', 'Ϸ', '҂', '\0',
			'\u0483', '\u0486', '\r', '\u0487', '\u0487', '\0', '\u0488', '\u0489', '\r', 'Ҋ',
			'։', '\0', '֊', '֊', '\u0012', '\u058b', '\u0590', '\0', '\u0591', '\u05a1',
			'\r', '\u05a2', '\u05a2', '\0', '\u05a3', '\u05b9', '\r', '\u05ba', '\u05ba', '\0',
			'\u05bb', '\u05bd', '\r', '־', '־', '\u0003', '\u05bf', '\u05bf', '\r', '׀',
			'׀', '\u0003', '\u05c1', '\u05c2', '\r', '׃', '׃', '\u0003', '\u05c4', '\u05c4',
			'\r', '\u05c5', '\u05cf', '\0', 'א', 'ת', '\u0003', '\u05eb', 'ׯ', '\0',
			'װ', '״', '\u0003', '\u05f5', '\u05ff', '\0', '\u0600', '\u0603', '\u0004', '\u0604',
			'؋', '\0', '،', '،', '\f', '؍', '؍', '\u0004', '؎', '؏',
			'\u0012', '\u0610', '\u0615', '\r', '\u0616', '\u061a', '\0', '؛', '؛', '\u0004',
			'\u061c', '؞', '\0', '؟', '؟', '\u0004', 'ؠ', 'ؠ', '\0', 'ء',
			'غ', '\u0004', 'ػ', 'ؿ', '\0', 'ـ', 'ي', '\u0004', '\u064b', '\u0658',
			'\r', '\u0659', '\u065f', '\0', '٠', '٩', '\v', '٪', '٪', '\n',
			'٫', '٬', '\v', '٭', 'ٯ', '\u0004', '\u0670', '\u0670', '\r', 'ٱ',
			'ە', '\u0004', '\u06d6', '\u06dc', '\r', '\u06dd', '\u06dd', '\u0004', '۞', '\u06e4',
			'\r', 'ۥ', 'ۦ', '\u0004', '\u06e7', '\u06e8', '\r', '۩', '۩', '\u0012',
			'\u06ea', '\u06ed', '\r', 'ۮ', 'ۯ', '\u0004', '۰', '۹', '\b', 'ۺ',
			'܍', '\u0004', '\u070e', '\u070e', '\0', '\u070f', '\u070f', '\u000e', 'ܐ', 'ܐ',
			'\u0004', '\u0711', '\u0711', '\r', 'ܒ', 'ܯ', '\u0004', '\u0730', '\u074a', '\r',
			'\u074b', '\u074c', '\0', 'ݍ', 'ݏ', '\u0004', 'ݐ', 'ݿ', '\0', 'ހ',
			'ޥ', '\u0004', '\u07a6', '\u07b0', '\r', 'ޱ', 'ޱ', '\u0004', '\u07b2', '\u0900',
			'\0', '\u0901', '\u0902', '\r', '\u0903', '\u093b', '\0', '\u093c', '\u093c', '\r',
			'ऽ', '\u0940', '\0', '\u0941', '\u0948', '\r', '\u0949', '\u094c', '\0', '\u094d',
			'\u094d', '\r', '\u094e', 'ॐ', '\0', '\u0951', '\u0954', '\r', '\u0955', 'ॡ',
			'\0', '\u0962', '\u0963', '\r', '।', 'ঀ', '\0', '\u0981', '\u0981', '\r',
			'\u0982', '\u09bb', '\0', '\u09bc', '\u09bc', '\r', 'ঽ', '\u09c0', '\0', '\u09c1',
			'\u09c4', '\r', '\u09c5', '\u09cc', '\0', '\u09cd', '\u09cd', '\r', 'ৎ', 'ৡ',
			'\0', '\u09e2', '\u09e3', '\r', '\u09e4', 'ৱ', '\0', '৲', '৳', '\n',
			'৴', '\u0a00', '\0', '\u0a01', '\u0a02', '\r', '\u0a03', '\u0a3b', '\0', '\u0a3c',
			'\u0a3c', '\r', '\u0a3d', '\u0a40', '\0', '\u0a41', '\u0a42', '\r', '\u0a43', '\u0a46',
			'\0', '\u0a47', '\u0a48', '\r', '\u0a49', '\u0a4a', '\0', '\u0a4b', '\u0a4d', '\r',
			'\u0a4e', '੯', '\0', '\u0a70', '\u0a71', '\r', 'ੲ', '\u0a80', '\0', '\u0a81',
			'\u0a82', '\r', '\u0a83', '\u0abb', '\0', '\u0abc', '\u0abc', '\r', 'ઽ', '\u0ac0',
			'\0', '\u0ac1', '\u0ac5', '\r', '\u0ac6', '\u0ac6', '\0', '\u0ac7', '\u0ac8', '\r',
			'\u0ac9', '\u0acc', '\0', '\u0acd', '\u0acd', '\r', '\u0ace', 'ૡ', '\0', '\u0ae2',
			'\u0ae3', '\r', '\u0ae4', '૰', '\0', '૱', '૱', '\n', '\u0af2', '\u0b00',
			'\0', '\u0b01', '\u0b01', '\r', '\u0b02', '\u0b3b', '\0', '\u0b3c', '\u0b3c', '\r',
			'ଽ', '\u0b3e', '\0', '\u0b3f', '\u0b3f', '\r', '\u0b40', '\u0b40', '\0', '\u0b41',
			'\u0b43', '\r', '\u0b44', '\u0b4c', '\0', '\u0b4d', '\u0b4d', '\r', '\u0b4e', '\u0b55',
			'\0', '\u0b56', '\u0b56', '\r', '\u0b57', '\u0b81', '\0', '\u0b82', '\u0b82', '\r',
			'ஃ', '\u0bbf', '\0', '\u0bc0', '\u0bc0', '\r', '\u0bc1', '\u0bcc', '\0', '\u0bcd',
			'\u0bcd', '\r', '\u0bce', '௲', '\0', '௳', '௸', '\u0012', '௹', '௹',
			'\n', '௺', '௺', '\u0012', '\u0bfb', 'ఽ', '\0', '\u0c3e', '\u0c40', '\r',
			'\u0c41', '\u0c45', '\0', '\u0c46', '\u0c48', '\r', '\u0c49', '\u0c49', '\0', '\u0c4a',
			'\u0c4d', '\r', '\u0c4e', '\u0c54', '\0', '\u0c55', '\u0c56', '\r', '\u0c57', '\u0cbb',
			'\0', '\u0cbc', '\u0cbc', '\r', 'ಽ', '\u0ccb', '\0', '\u0ccc', '\u0ccd', '\r',
			'\u0cce', '\u0d40', '\0', '\u0d41', '\u0d43', '\r', '\u0d44', '\u0d4c', '\0', '\u0d4d',
			'\u0d4d', '\r', 'ൎ', '\u0dc9', '\0', '\u0dca', '\u0dca', '\r', '\u0dcb', '\u0dd1',
			'\0', '\u0dd2', '\u0dd4', '\r', '\u0dd5', '\u0dd5', '\0', '\u0dd6', '\u0dd6', '\r',
			'\u0dd7', 'ะ', '\0', '\u0e31', '\u0e31', '\r', 'า', 'ำ', '\0', '\u0e34',
			'\u0e3a', '\r', '\u0e3b', '\u0e3e', '\0', '฿', '฿', '\n', 'เ', 'ๆ',
			'\0', '\u0e47', '\u0e4e', '\r', '๏', 'ະ', '\0', '\u0eb1', '\u0eb1', '\r',
			'າ', 'ຳ', '\0', '\u0eb4', '\u0eb9', '\r', '\u0eba', '\u0eba', '\0', '\u0ebb',
			'\u0ebc', '\r', 'ຽ', '\u0ec7', '\0', '\u0ec8', '\u0ecd', '\r', '\u0ece', '༗',
			'\0', '\u0f18', '\u0f19', '\r', '༚', '༴', '\0', '\u0f35', '\u0f35', '\r',
			'༶', '༶', '\0', '\u0f37', '\u0f37', '\r', '༸', '༸', '\0', '\u0f39',
			'\u0f39', '\r', '༺', '༽', '\u0012', '\u0f3e', '\u0f70', '\0', '\u0f71', '\u0f7e',
			'\r', '\u0f7f', '\u0f7f', '\0', '\u0f80', '\u0f84', '\r', '྅', '྅', '\0',
			'\u0f86', '\u0f87', '\r', 'ྈ', '\u0f8f', '\0', '\u0f90', '\u0f97', '\r', '\u0f98',
			'\u0f98', '\0', '\u0f99', '\u0fbc', '\r', '\u0fbd', '࿅', '\0', '\u0fc6', '\u0fc6',
			'\r', '࿇', '\u102c', '\0', '\u102d', '\u1030', '\r', '\u1031', '\u1031', '\0',
			'\u1032', '\u1032', '\r', '\u1033', '\u1035', '\0', '\u1036', '\u1037', '\r', '\u1038',
			'\u1038', '\0', '\u1039', '\u1039', '\r', '\u103a', '\u1057', '\0', '\u1058', '\u1059',
			'\r', 'ၚ', 'ᙿ', '\0', '\u1680', '\u1680', '\u0011', 'ᚁ', 'ᚚ', '\0',
			'᚛', '᚜', '\u0012', '\u169d', 'ᜑ', '\0', '\u1712', '\u1714', '\r', '\u1715',
			'ᜱ', '\0', '\u1732', '\u1734', '\r', '᜵', 'ᝑ', '\0', '\u1752', '\u1753',
			'\r', '\u1754', '\u1771', '\0', '\u1772', '\u1773', '\r', '\u1774', '\u17b6', '\0',
			'\u17b7', '\u17bd', '\r', '\u17be', '\u17c5', '\0', '\u17c6', '\u17c6', '\r', '\u17c7',
			'\u17c8', '\0', '\u17c9', '\u17d3', '\r', '។', '៚', '\0', '៛', '៛',
			'\n', 'ៜ', 'ៜ', '\0', '\u17dd', '\u17dd', '\r', '\u17de', '\u17ef', '\0',
			'៰', '៹', '\u0012', '\u17fa', '\u17ff', '\0', '᠀', '᠊', '\u0012', '\u180b',
			'\u180d', '\r', '\u180e', '\u180e', '\u0011', '\u180f', 'ᢨ', '\0', '\u18a9', '\u18a9',
			'\r', 'ᢪ', '\u191f', '\0', '\u1920', '\u1922', '\r', '\u1923', '\u1926', '\0',
			'\u1927', '\u192b', '\r', '\u192c', '\u1931', '\0', '\u1932', '\u1932', '\r', '\u1933',
			'\u1938', '\0', '\u1939', '\u193b', '\r', '\u193c', '\u193f', '\0', '᥀', '᥀',
			'\u0012', '\u1941', '\u1943', '\0', '᥄', '᥅', '\u0012', '᥆', '᧟', '\0',
			'᧠', '᧿', '\u0012', 'ᨀ', 'ᾼ', '\0', '\u1fbd', '\u1fbd', '\u0012', 'ι',
			'ι', '\0', '\u1fbf', '\u1fc1', '\u0012', 'ῂ', 'ῌ', '\0', '\u1fcd', '\u1fcf',
			'\u0012', 'ῐ', '\u1fdc', '\0', '\u1fdd', '\u1fdf', '\u0012', 'ῠ', 'Ῥ', '\0',
			'\u1fed', '\u1fef', '\u0012', '\u1ff0', 'ῼ', '\0', '\u1ffd', '\u1ffe', '\u0012', '\u1fff',
			'\u1fff', '\0', '\u2000', '\u200a', '\u0011', '\u200b', '\u200d', '\u000e', '\u200e', '\u200e',
			'\0', '\u200f', '\u200f', '\u0003', '‐', '‧', '\u0012', '\u2028', '\u2028', '\u0011',
			'\u2029', '\u2029', '\u000f', '\u202a', '\u202a', '\u0001', '\u202b', '\u202b', '\u0005', '\u202c',
			'\u202c', '\a', '\u202d', '\u202d', '\u0002', '\u202e', '\u202e', '\u0006', '\u202f', '\u202f',
			'\u0011', '‰', '‴', '\n', '‵', '\u2054', '\u0012', '⁕', '⁖', '\0',
			'⁗', '⁗', '\u0012', '⁘', '⁞', '\0', '\u205f', '\u205f', '\u0011', '\u2060',
			'\u2063', '\u000e', '\u2064', '\u2069', '\0', '\u206a', '\u206f', '\u000e', '⁰', '⁰',
			'\b', 'ⁱ', '\u2073', '\0', '⁴', '⁹', '\b', '⁺', '⁻', '\n',
			'⁼', '⁾', '\u0012', 'ⁿ', 'ⁿ', '\0', '₀', '₉', '\b', '₊',
			'₋', '\n', '₌', '₎', '\u0012', '\u208f', '\u209f', '\0', '₠', '₱',
			'\n', '₲', '\u20cf', '\0', '\u20d0', '\u20ea', '\r', '\u20eb', '\u20ff', '\0',
			'℀', '℁', '\u0012', 'ℂ', 'ℂ', '\0', '℃', '℆', '\u0012', 'ℇ',
			'ℇ', '\0', '℈', '℉', '\u0012', 'ℊ', 'ℓ', '\0', '℔', '℔',
			'\u0012', 'ℕ', 'ℕ', '\0', '№', '℘', '\u0012', 'ℙ', 'ℝ', '\0',
			'℞', '℣', '\u0012', 'ℤ', 'ℤ', '\0', '℥', '℥', '\u0012', 'Ω',
			'Ω', '\0', '℧', '℧', '\u0012', 'ℨ', 'ℨ', '\0', '℩', '℩',
			'\u0012', 'K', 'ℭ', '\0', '℮', '℮', '\n', 'ℯ', 'ℱ', '\0',
			'Ⅎ', 'Ⅎ', '\u0012', 'ℳ', 'ℹ', '\0', '℺', '℻', '\u0012', 'ℼ',
			'ℿ', '\0', '⅀', '⅄', '\u0012', 'ⅅ', 'ⅉ', '\0', '⅊', '⅋',
			'\u0012', '⅌', '⅒', '\0', '⅓', '⅟', '\u0012', 'Ⅰ', '\u218f', '\0',
			'←', '∑', '\u0012', '−', '∓', '\n', '∔', '⌵', '\u0012', '⌶',
			'⍺', '\0', '⍻', '⎔', '\u0012', '⎕', '⎕', '\0', '⎖', '⏐',
			'\u0012', '⏑', '⏿', '\0', '␀', '␦', '\u0012', '␧', '\u243f', '\0',
			'⑀', '⑊', '\u0012', '\u244b', '\u245f', '\0', '①', '⒛', '\b', '⒜',
			'ⓩ', '\0', '⓪', '⓪', '\b', '⓫', '☗', '\u0012', '☘', '☘',
			'\0', '☙', '♽', '\u0012', '♾', '♿', '\0', '⚀', '⚑', '\u0012',
			'⚒', '⚟', '\0', '⚠', '⚡', '\u0012', '⚢', '✀', '\0', '✁',
			'✄', '\u0012', '✅', '✅', '\0', '✆', '✉', '\u0012', '✊', '✋',
			'\0', '✌', '✧', '\u0012', '✨', '✨', '\0', '✩', '❋', '\u0012',
			'❌', '❌', '\0', '❍', '❍', '\u0012', '❎', '❎', '\0', '❏',
			'❒', '\u0012', '❓', '❕', '\0', '❖', '❖', '\u0012', '❗', '❗',
			'\0', '❘', '❞', '\u0012', '❟', '❠', '\0', '❡', '➔', '\u0012',
			'➕', '➗', '\0', '➘', '➯', '\u0012', '➰', '➰', '\0', '➱',
			'➾', '\u0012', '➿', '⟏', '\0', '⟐', '⟫', '\u0012', '⟬', '⟯',
			'\0', '⟰', '⬍', '\u0012', '⬎', '\u2e7f', '\0', '⺀', '⺙', '\u0012',
			'\u2e9a', '\u2e9a', '\0', '⺛', '⻳', '\u0012', '\u2ef4', '\u2eff', '\0', '⼀',
			'⿕', '\u0012', '\u2fd6', '\u2fef', '\0', '⿰', '⿻', '\u0012', '⿼', '⿿',
			'\0', '\u3000', '\u3000', '\u0011', '、', '〄', '\u0012', '々', '〇', '\0',
			'〈', '〠', '\u0012', '〡', '〩', '\0', '\u302a', '\u302f', '\r', '〰',
			'〰', '\u0012', '〱', '〵', '\0', '〶', '〷', '\u0012', '〸', '〼',
			'\0', '〽', '〿', '\u0012', '\u3040', '\u3098', '\0', '\u3099', '\u309a', '\r',
			'\u309b', '\u309c', '\u0012', 'ゝ', 'ゟ', '\0', '゠', '゠', '\u0012', 'ァ',
			'ヺ', '\0', '・', '・', '\u0012', 'ー', '㈜', '\0', '㈝', '㈞',
			'\u0012', '\u321f', '㉏', '\0', '㉐', '㉟', '\u0012', '㉠', '㉻', '\0',
			'㉼', '㉽', '\u0012', '㉾', '㊰', '\0', '㊱', '㊿', '\u0012', '㋀',
			'㋋', '\0', '㋌', '㋏', '\u0012', '㋐', '㍶', '\0', '㍷', '㍺',
			'\u0012', '㍻', '㏝', '\0', '㏞', '㏟', '\u0012', '㏠', '㏾', '\0',
			'㏿', '㏿', '\u0012', '㐀', '䶿', '\0', '䷀', '䷿', '\u0012', '一',
			'\ua48f', '\0', '꒐', '꓆', '\u0012', '\ua4c7', '\ufb1c', '\0', 'יִ', 'יִ',
			'\u0003', '\ufb1e', '\ufb1e', '\r', 'ײַ', 'ﬨ', '\u0003', '﬩', '﬩', '\n',
			'שׁ', 'זּ', '\u0003', '\ufb37', '\ufb37', '\0', 'טּ', 'לּ', '\u0003', '\ufb3d',
			'\ufb3d', '\0', 'מּ', 'מּ', '\u0003', '\ufb3f', '\ufb3f', '\0', 'נּ', 'סּ',
			'\u0003', '\ufb42', '\ufb42', '\0', 'ףּ', 'פּ', '\u0003', '\ufb45', '\ufb45', '\0',
			'צּ', 'ﭏ', '\u0003', 'ﭐ', 'ﮱ', '\u0004', '\ufbb2', '\ufbd2', '\0', 'ﯓ',
			'ﴽ', '\u0004', '﴾', '﴿', '\u0012', '﵀', '﵏', '\0', 'ﵐ', 'ﶏ',
			'\u0004', '\ufd90', '\ufd91', '\0', 'ﶒ', 'ﷇ', '\u0004', '\ufdc8', '\ufdef', '\0',
			'ﷰ', '﷼', '\u0004', '﷽', '﷽', '\u0012', '﷾', '﷿', '\0', '\ufe00',
			'\ufe0f', '\r', '︐', '\ufe1f', '\0', '\ufe20', '\ufe23', '\r', '\ufe24', '\ufe2f',
			'\0', '︰', '\ufe4f', '\u0012', '﹐', '﹐', '\f', '﹑', '﹑', '\u0012',
			'﹒', '﹒', '\f', '\ufe53', '\ufe53', '\0', '﹔', '﹔', '\u0012', '﹕',
			'﹕', '\f', '﹖', '﹞', '\u0012', '﹟', '﹟', '\n', '﹠', '﹡',
			'\u0012', '﹢', '﹣', '\n', '﹤', '﹦', '\u0012', '\ufe67', '\ufe67', '\0',
			'﹨', '﹨', '\u0012', '﹩', '﹪', '\n', '﹫', '﹫', '\u0012', '\ufe6c',
			'\ufe6f', '\0', 'ﹰ', 'ﹴ', '\u0004', '\ufe75', '\ufe75', '\0', 'ﹶ', 'ﻼ',
			'\u0004', '\ufefd', '\ufefe', '\0', '\ufeff', '\ufeff', '\u000e', '\uff00', '\uff00', '\0',
			'！', '＂', '\u0012', '＃', '％', '\n', '＆', '＊', '\u0012', '＋',
			'＋', '\n', '，', '，', '\f', '－', '－', '\n', '．', '．',
			'\f', '／', '／', '\t', '０', '９', '\b', '：', '：', '\f',
			'；', '＠', '\u0012', 'Ａ', 'Ｚ', '\0', '［', '\uff40', '\u0012', 'ａ',
			'ｚ', '\0', '｛', '･', '\u0012', 'ｦ', '\uffdf', '\0', '￠', '￡',
			'\n', '￢', '￤', '\u0012', '￥', '￦', '\n', '\uffe7', '\uffe7', '\0',
			'￨', '￮', '\u0012', '\uffef', '\ufff8', '\0', '\ufff9', '\ufffb', '\u000e', '￼',
			'\ufffd', '\u0012', '\ufffe', char.MaxValue, '\0'
		};
	}
}
