using System;
using System.Text;

namespace System.Xml.Schema
{
	// Token: 0x020001E9 RID: 489
	internal class KeySequence
	{
		// Token: 0x06002077 RID: 8311 RVA: 0x000B2346 File Offset: 0x000B0546
		internal KeySequence(int dim, int line, int col)
		{
			this.dim = dim;
			this.ks = new TypedObject[dim];
			this.posline = line;
			this.poscol = col;
		}

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x06002078 RID: 8312 RVA: 0x000B2376 File Offset: 0x000B0576
		public int PosLine
		{
			get
			{
				return this.posline;
			}
		}

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x06002079 RID: 8313 RVA: 0x000B237E File Offset: 0x000B057E
		public int PosCol
		{
			get
			{
				return this.poscol;
			}
		}

		// Token: 0x0600207A RID: 8314 RVA: 0x000B2388 File Offset: 0x000B0588
		public KeySequence(TypedObject[] ks)
		{
			this.ks = ks;
			this.dim = ks.Length;
			this.posline = (this.poscol = 0);
		}

		// Token: 0x170006B5 RID: 1717
		public object this[int index]
		{
			get
			{
				return this.ks[index];
			}
			set
			{
				this.ks[index] = (TypedObject)value;
			}
		}

		// Token: 0x0600207D RID: 8317 RVA: 0x000B23EC File Offset: 0x000B05EC
		internal bool IsQualified()
		{
			for (int i = 0; i < this.ks.Length; i++)
			{
				if (this.ks[i] == null || this.ks[i].Value == null)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600207E RID: 8318 RVA: 0x000B2428 File Offset: 0x000B0628
		public override int GetHashCode()
		{
			if (this.hashcode != -1)
			{
				return this.hashcode;
			}
			this.hashcode = 0;
			for (int i = 0; i < this.ks.Length; i++)
			{
				this.ks[i].SetDecimal();
				if (this.ks[i].IsDecimal)
				{
					for (int j = 0; j < this.ks[i].Dim; j++)
					{
						this.hashcode += this.ks[i].Dvalue[j].GetHashCode();
					}
				}
				else
				{
					Array array = this.ks[i].Value as Array;
					if (array != null)
					{
						XmlAtomicValue[] array2 = array as XmlAtomicValue[];
						if (array2 != null)
						{
							for (int k = 0; k < array2.Length; k++)
							{
								this.hashcode += ((XmlAtomicValue)array2.GetValue(k)).TypedValue.GetHashCode();
							}
						}
						else
						{
							for (int l = 0; l < ((Array)this.ks[i].Value).Length; l++)
							{
								this.hashcode += ((Array)this.ks[i].Value).GetValue(l).GetHashCode();
							}
						}
					}
					else
					{
						this.hashcode += this.ks[i].Value.GetHashCode();
					}
				}
			}
			return this.hashcode;
		}

		// Token: 0x0600207F RID: 8319 RVA: 0x000B2598 File Offset: 0x000B0798
		public override bool Equals(object other)
		{
			KeySequence keySequence = (KeySequence)other;
			for (int i = 0; i < this.ks.Length; i++)
			{
				if (!this.ks[i].Equals(keySequence.ks[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002080 RID: 8320 RVA: 0x000B25DC File Offset: 0x000B07DC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this.ks[0].ToString());
			for (int i = 1; i < this.ks.Length; i++)
			{
				stringBuilder.Append(" ");
				stringBuilder.Append(this.ks[i].ToString());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04000DAA RID: 3498
		private TypedObject[] ks;

		// Token: 0x04000DAB RID: 3499
		private int dim;

		// Token: 0x04000DAC RID: 3500
		private int hashcode = -1;

		// Token: 0x04000DAD RID: 3501
		private int posline;

		// Token: 0x04000DAE RID: 3502
		private int poscol;
	}
}
