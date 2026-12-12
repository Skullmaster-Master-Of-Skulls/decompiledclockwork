using System;
using Spire.Xls.Core.Spreadsheet.Collections;

namespace Spire.Xls.Core.Spreadsheet
{
	// Token: 0x0200012D RID: 301
	public class XlsAutoFilterCondition : IAutoFilterCondition
	{
		// Token: 0x06000EBB RID: 3771 RVA: 0x000997CC File Offset: 0x000987CC
		internal XlsAutoFilterCondition(XlsAutoFiltersCollection A_0)
		{
			this.ᜆ = A_0;
		}

		/// <summary>
		/// Data type.
		/// </summary>
		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06000EBC RID: 3772 RVA: 0x000997E8 File Offset: 0x000987E8
		// (set) Token: 0x06000EBD RID: 3773 RVA: 0x0009982C File Offset: 0x0009882C
		public FilterDataType DataType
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
				for (;;)
				{
					this.ᜀ = value;
					int num = 0;
					int count = this.ᜆ.Count;
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (true)
							{
							}
							goto IL_006C;
						case 1:
							if (this.ᜆ[num].SecondCondition.DataType == FilterDataType.MatchAllBlanks)
							{
								num2 = 7;
								continue;
							}
							goto IL_0190;
						case 2:
							if (num >= count)
							{
								num2 = 13;
								continue;
							}
							num2 = 12;
							continue;
						case 3:
							goto IL_0129;
						case 4:
							goto IL_0190;
						case 5:
							if (this.ᜆ[num].FirstCondition.DataType == FilterDataType.MatchAllNonBlanks)
							{
								goto IL_006C;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00B1;
							default:
								if (false)
								{
								}
								num2 = 11;
								continue;
							}
							break;
						case 6:
							goto IL_0129;
						case 7:
							goto IL_01E3;
						case 8:
							goto IL_00B1;
						case 9:
							if (this.ᜆ[num].SecondCondition.DataType == FilterDataType.MatchAllNonBlanks)
							{
								num2 = 0;
								continue;
							}
							goto IL_017F;
						case 10:
							num2 = 1;
							continue;
						case 11:
							num2 = 9;
							continue;
						case 12:
							if (this.ᜆ[num].FirstCondition.DataType != FilterDataType.MatchAllBlanks)
							{
								num2 = 10;
								continue;
							}
							goto IL_01E3;
						case 13:
							return;
						}
						break;
						IL_006C:
						this.ᜇ = (XlsAutoFilter)this.ᜆ[num];
						this.ᜇ.ᜀ();
						this.ᜇ.ᜀ(FilterConditionType.NotEqual, this.ᜀ, string.Empty, num);
						num2 = 8;
						continue;
						IL_0129:
						num2 = 2;
						continue;
						IL_017F:
						num++;
						num2 = 6;
						continue;
						IL_00B1:
						goto IL_017F;
						IL_0190:
						num2 = 5;
						continue;
						IL_01E3:
						this.ᜇ = (XlsAutoFilter)this.ᜆ[num];
						this.ᜇ.ᜀ();
						this.ᜇ.ᜀ(FilterConditionType.Equal, this.ᜀ, string.Empty, num);
						num2 = 4;
					}
				}
			}
		}

		/// <summary>
		/// Comparison operator.
		/// </summary>
		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06000EBE RID: 3774 RVA: 0x00099A68 File Offset: 0x00098A68
		// (set) Token: 0x06000EBF RID: 3775 RVA: 0x00099AAC File Offset: 0x00098AAC
		public FilterConditionType ConditionOperator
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
				this.ᜁ = value;
			}
		}

		/// <summary>
		/// String value.
		/// </summary>
		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06000EC0 RID: 3776 RVA: 0x00099AF0 File Offset: 0x00098AF0
		// (set) Token: 0x06000EC1 RID: 3777 RVA: 0x00099B34 File Offset: 0x00098B34
		public string String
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
				return this.ᜂ;
			}
			set
			{
				for (;;)
				{
					this.ᜂ = value;
					int num = 0;
					int count = this.ᜆ.Count;
					int num2 = 13;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							this.ᜇ = (XlsAutoFilter)this.ᜆ[num];
							this.ᜇ.ᜀ();
							object obj;
							this.ᜇ.ᜀ(FilterConditionType.Equal, this.ᜆ[num].FirstCondition.DataType, obj, num);
							num2 = 7;
							continue;
						}
						case 1:
							if (this.ᜆ[num].FirstCondition.String == this.ᜂ)
							{
								num2 = 8;
								continue;
							}
							goto IL_01D9;
						case 2:
							goto IL_0212;
						case 3:
							if (this.ᜆ[num].SecondCondition.DataType == this.ᜀ)
							{
								num2 = 0;
								continue;
							}
							goto IL_01C5;
						case 4:
							goto IL_0138;
						case 5:
						{
							if (num >= count)
							{
								num2 = 9;
								continue;
							}
							object obj = this.ᜂ;
							num2 = 1;
							continue;
						}
						case 6:
							if (this.ᜆ[num].FirstCondition.DataType == this.ᜀ)
							{
								num2 = 12;
								continue;
							}
							goto IL_01D9;
						case 7:
							goto IL_01C5;
						case 8:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0212;
							default:
								if (false)
								{
								}
								if (true)
								{
								}
								num2 = 6;
								continue;
							}
							break;
						case 9:
							return;
						case 10:
							goto IL_01D9;
						case 11:
							if (this.ᜆ[num].SecondCondition.String == this.ᜂ)
							{
								num2 = 2;
								continue;
							}
							goto IL_01C5;
						case 12:
						{
							this.ᜇ = (XlsAutoFilter)this.ᜆ[num];
							this.ᜇ.ᜀ();
							object obj;
							this.ᜇ.ᜀ(FilterConditionType.Equal, this.ᜆ[num].FirstCondition.DataType, obj, num);
							num2 = 10;
							continue;
						}
						case 13:
							goto IL_0138;
						}
						break;
						IL_0138:
						num2 = 5;
						continue;
						IL_01C5:
						num++;
						num2 = 4;
						continue;
						IL_01D9:
						num2 = 11;
						continue;
						IL_0212:
						num2 = 3;
					}
				}
			}
		}

		/// <summary>
		/// Boolean value.
		/// </summary>
		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06000EC2 RID: 3778 RVA: 0x00099DB0 File Offset: 0x00098DB0
		// (set) Token: 0x06000EC3 RID: 3779 RVA: 0x00099DF4 File Offset: 0x00098DF4
		public bool Boolean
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
				return this.ᜃ;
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
				this.ᜃ = value;
			}
		}

		/// <summary>
		/// Error code.
		/// </summary>
		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x06000EC4 RID: 3780 RVA: 0x00099E38 File Offset: 0x00098E38
		// (set) Token: 0x06000EC5 RID: 3781 RVA: 0x00099E7C File Offset: 0x00098E7C
		public byte ErrorCode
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
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜄ = value;
			}
		}

		/// <summary>
		/// Floating-point value.
		/// </summary>
		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x06000EC6 RID: 3782 RVA: 0x00099EC0 File Offset: 0x00098EC0
		// (set) Token: 0x06000EC7 RID: 3783 RVA: 0x00099F04 File Offset: 0x00098F04
		public double Double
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
				return this.ᜅ;
			}
			set
			{
				for (;;)
				{
					this.ᜅ = value;
					object obj = this.ᜅ;
					int num = 0;
					int count = this.ᜆ.Count;
					int num2 = 11;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (this.ᜆ[num].FirstCondition.Double == this.ᜅ)
							{
								num2 = 14;
								continue;
							}
							goto IL_02D2;
						case 1:
							goto IL_02DD;
						case 2:
							if (num >= count)
							{
								num2 = 9;
								continue;
							}
							num2 = 0;
							continue;
						case 3:
							if (this.ᜆ[num].FirstCondition.ConditionOperator == this.ᜁ)
							{
								num2 = 6;
								continue;
							}
							goto IL_02D2;
						case 4:
							if (this.ᜆ[num].SecondCondition.DataType == this.ᜀ)
							{
								num2 = 7;
								continue;
							}
							goto IL_0163;
						case 5:
							this.ᜇ = (XlsAutoFilter)this.ᜆ[num];
							this.ᜇ.ᜀ();
							this.ᜇ.ᜀ(this.ᜆ[num].SecondCondition.ConditionOperator, this.ᜆ[num].SecondCondition.DataType, obj, num);
							num2 = 17;
							continue;
						case 6:
							this.ᜇ = (XlsAutoFilter)this.ᜆ[num];
							this.ᜇ.ᜀ();
							this.ᜇ.ᜀ(this.ᜆ[num].FirstCondition.ConditionOperator, this.ᜆ[num].FirstCondition.DataType, obj, num);
							num2 = 15;
							continue;
						case 7:
							num2 = 8;
							continue;
						case 8:
							if (this.ᜆ[num].SecondCondition.ConditionOperator == this.ᜁ)
							{
								num2 = 5;
								continue;
							}
							goto IL_0163;
						case 9:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_02DD;
							default:
								goto IL_021C;
							}
							break;
						case 10:
							goto IL_01E9;
						case 11:
							goto IL_01E9;
						case 12:
							if (this.ᜆ[num].FirstCondition.DataType == this.ᜀ)
							{
								if (true)
								{
								}
								num2 = 16;
								continue;
							}
							goto IL_02D2;
						case 13:
							num2 = 4;
							continue;
						case 14:
							num2 = 12;
							continue;
						case 15:
							goto IL_02D2;
						case 16:
							num2 = 3;
							continue;
						case 17:
							goto IL_0163;
						}
						break;
						IL_0163:
						num++;
						num2 = 10;
						continue;
						IL_02DD:
						if (this.ᜆ[num].SecondCondition.Double == this.ᜅ)
						{
							num2 = 13;
							continue;
						}
						goto IL_0163;
						IL_01E9:
						num2 = 2;
						continue;
						IL_02D2:
						num2 = 1;
					}
				}
				IL_021C:
				if (false)
				{
				}
			}
		}

		// Token: 0x06000EC8 RID: 3784 RVA: 0x0009A220 File Offset: 0x00099220
		internal void ᜁ(sprᱠ.ᜀ A_0)
		{
			int num = 10;
			for (;;)
			{
				sprᱠ.ᜀ.DOPERDataType doperdataType = A_0.ᜅ();
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0145;
					case 1:
						switch (doperdataType)
						{
						case sprᱠ.ᜀ.DOPERDataType.FilterNotUsed:
							this.ᜀ = FilterDataType.NotUsed;
							num2 = 14;
							continue;
						case (sprᱠ.ᜀ.DOPERDataType)1:
						case (sprᱠ.ᜀ.DOPERDataType)3:
						case (sprᱠ.ᜀ.DOPERDataType)5:
						case (sprᱠ.ᜀ.DOPERDataType)7:
							goto IL_014A;
						case sprᱠ.ᜀ.DOPERDataType.RKNumber:
							this.ᜀ = FilterDataType.FloatingPoint;
							this.ᜅ = sprỔ.ᜃ(A_0.ᜁ());
							num2 = 0;
							continue;
						case sprᱠ.ᜀ.DOPERDataType.Number:
							this.ᜀ = FilterDataType.FloatingPoint;
							this.ᜅ = A_0.ᜃ();
							num2 = 7;
							continue;
						case sprᱠ.ᜀ.DOPERDataType.String:
							this.ᜀ = FilterDataType.String;
							this.ᜂ = A_0.ᜊ();
							num2 = 4;
							continue;
						case sprᱠ.ᜀ.DOPERDataType.BoolOrError:
							num2 = 5;
							continue;
						default:
							num2 = 13;
							continue;
						}
						break;
					case 2:
						switch (doperdataType)
						{
						case sprᱠ.ᜀ.DOPERDataType.MatchBlanks:
							this.ᜀ = FilterDataType.MatchAllBlanks;
							num2 = 9;
							continue;
						case (sprᱠ.ᜀ.DOPERDataType)13:
							goto IL_014A;
						case sprᱠ.ᜀ.DOPERDataType.MatchNonBlanks:
							this.ᜀ = FilterDataType.MatchAllNonBlanks;
							num2 = 3;
							continue;
						default:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0216;
							default:
								if (false)
								{
								}
								num2 = 10;
								continue;
							}
							break;
						}
						break;
					case 3:
						goto IL_010D;
					case 4:
						goto IL_00B4;
					case 5:
						goto IL_0216;
					case 6:
						goto IL_017C;
					case 7:
						goto IL_00D7;
					case 8:
						goto IL_0209;
					case 9:
						goto IL_01E9;
					case 10:
						num2 = 11;
						continue;
					case 11:
						goto IL_011D;
					case 12:
						this.ᜀ = FilterDataType.Boolean;
						this.ᜃ = A_0.ᜂ();
						num2 = 6;
						continue;
					case 13:
						num2 = 2;
						continue;
					case 14:
						goto IL_00F6;
					}
					break;
					IL_0216:
					if (A_0.ᜋ())
					{
						num2 = 12;
					}
					else
					{
						this.ᜀ = FilterDataType.ErrorCode;
						this.ᜄ = A_0.ᜉ();
						num2 = 8;
					}
				}
			}
			IL_00B4:
			goto IL_022E;
			IL_00D7:
			if (true)
			{
			}
			IL_00F6:
			IL_010D:
			goto IL_022E;
			IL_011D:
			goto IL_014A;
			IL_0145:
			goto IL_022E;
			IL_014A:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⌿ⵁ⩃≅ⅇ㹉╋⅍㹏籑ၓ㝕ⱗ㭙\u085b❝\u105fݡ", num));
			IL_017C:
			IL_01E9:
			IL_0209:
			IL_022E:
			this.ᜁ = (FilterConditionType)A_0.ᜆ();
		}

		// Token: 0x06000EC9 RID: 3785 RVA: 0x0009A468 File Offset: 0x00099468
		internal void ᜀ(sprᱠ.ᜀ A_0)
		{
			int num = 8;
			for (;;)
			{
				FilterDataType filterDataType = this.ᜀ;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00AF;
					case 1:
						goto IL_00C6;
					case 2:
						goto IL_010E;
					case 3:
						goto IL_0188;
					case 4:
						switch (filterDataType)
						{
						case FilterDataType.NotUsed:
							A_0.ᜀ(sprᱠ.ᜀ.DOPERDataType.FilterNotUsed);
							num2 = 1;
							continue;
						case FilterDataType.FloatingPoint:
							if (true)
							{
							}
							A_0.ᜀ(sprᱠ.ᜀ.DOPERDataType.Number);
							A_0.ᜀ(this.ᜅ);
							num2 = 0;
							continue;
						case FilterDataType.String:
							A_0.ᜀ(sprᱠ.ᜀ.DOPERDataType.String);
							A_0.ᜀ(this.ᜂ);
							num2 = 2;
							continue;
						case FilterDataType.Boolean:
							A_0.ᜀ(sprᱠ.ᜀ.DOPERDataType.BoolOrError);
							A_0.ᜀ(this.ᜃ);
							num2 = 3;
							continue;
						case FilterDataType.ErrorCode:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								A_0.ᜀ(sprᱠ.ᜀ.DOPERDataType.BoolOrError);
								A_0.ᜁ(this.ᜄ);
								num2 = 7;
								continue;
							}
							break;
						case FilterDataType.MatchAllBlanks:
							A_0.ᜀ(sprᱠ.ᜀ.DOPERDataType.MatchBlanks);
							break;
						case FilterDataType.MatchAllNonBlanks:
							A_0.ᜀ(sprᱠ.ᜀ.DOPERDataType.MatchNonBlanks);
							num2 = 9;
							continue;
						default:
							num2 = 5;
							continue;
						}
						num2 = 6;
						continue;
					case 5:
						num2 = 8;
						continue;
					case 6:
						goto IL_0084;
					case 7:
						goto IL_0168;
					case 8:
						goto IL_00EE;
					case 9:
						goto IL_00DE;
					}
					break;
				}
			}
			IL_0084:
			IL_00AF:
			IL_00C6:
			IL_00DE:
			goto IL_018A;
			IL_00EE:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("匽Ἷ♁╃㉅⥇ṉ㕋㹍㕏", num));
			IL_010E:
			IL_0168:
			IL_0188:
			IL_018A:
			A_0.ᜀ((sprᱠ.ᜀ.DOPERComparisonSign)this.ᜁ);
		}

		/// <summary>
		/// Clones current instance.
		/// </summary>
		/// <param name="parent">Parent object.</param>
		/// <returns>Cloned object.</returns>
		// Token: 0x06000ECA RID: 3786 RVA: 0x0009A60C File Offset: 0x0009960C
		public XlsAutoFilterCondition Clone(object parent)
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
			return (XlsAutoFilterCondition)base.MemberwiseClone();
		}

		// Token: 0x04000BC0 RID: 3008
		private FilterDataType ᜀ;

		// Token: 0x04000BC1 RID: 3009
		private FilterConditionType ᜁ;

		// Token: 0x04000BC2 RID: 3010
		private byte \u25D8\u009E\u00A6\u0096;

		// Token: 0x04000BC3 RID: 3011
		private string ᜂ;

		// Token: 0x04000BC4 RID: 3012
		private bool ᜃ;

		// Token: 0x04000BC5 RID: 3013
		private byte ᜄ;

		// Token: 0x04000BC6 RID: 3014
		private double ᜅ;

		// Token: 0x04000BC7 RID: 3015
		private XlsAutoFiltersCollection ᜆ;

		// Token: 0x04000BC8 RID: 3016
		private XlsAutoFilter ᜇ;
	}
}
