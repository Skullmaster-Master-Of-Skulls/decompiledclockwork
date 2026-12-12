using System;

namespace TechnoPro.Common.DynamicCompiler.CompilerArgs.Reports
{
	// Token: 0x02000012 RID: 18
	public class ReportVariable
	{
		// Token: 0x06000084 RID: 132 RVA: 0x00003C76 File Offset: 0x00001E76
		public ReportVariable()
		{
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00003C80 File Offset: 0x00001E80
		public ReportVariable(string name, object value)
		{
			this.Name = name;
			this.Value = value;
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00003C9A File Offset: 0x00001E9A
		// (set) Token: 0x06000087 RID: 135 RVA: 0x00003CA2 File Offset: 0x00001EA2
		public string Name { get; set; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00003CAB File Offset: 0x00001EAB
		// (set) Token: 0x06000089 RID: 137 RVA: 0x00003CB3 File Offset: 0x00001EB3
		public object Value { get; set; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00003CBC File Offset: 0x00001EBC
		public string ValueString
		{
			get
			{
				return (this.Value == null) ? "" : this.Value.ToString();
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600008B RID: 139 RVA: 0x00003CE8 File Offset: 0x00001EE8
		public bool ValueBool
		{
			get
			{
				bool flag = this.Value == null;
				bool flag2;
				if (flag)
				{
					flag2 = false;
				}
				else
				{
					bool flag3 = this.Value is bool;
					if (flag3)
					{
						flag2 = (bool)this.Value;
					}
					else
					{
						bool flag4 = this.Value is int;
						if (flag4)
						{
							flag2 = (int)this.Value == 1;
						}
						else
						{
							bool flag5;
							flag2 = bool.TryParse(this.Value.ToString(), out flag5) && flag5;
						}
					}
				}
				return flag2;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00003D64 File Offset: 0x00001F64
		public int ValueInt
		{
			get
			{
				bool flag = this.Value == null;
				int num;
				if (flag)
				{
					num = 0;
				}
				else
				{
					bool flag2 = this.Value is int;
					if (flag2)
					{
						num = (int)this.Value;
					}
					else
					{
						int num2;
						num = (int.TryParse(this.Value.ToString(), out num2) ? num2 : 0);
					}
				}
				return num;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600008D RID: 141 RVA: 0x00003DC0 File Offset: 0x00001FC0
		public DateTime? ValueDateTime
		{
			get
			{
				bool flag = this.Value == null;
				DateTime? dateTime;
				if (flag)
				{
					dateTime = null;
				}
				else
				{
					bool flag2 = this.Value is DateTime;
					if (flag2)
					{
						dateTime = new DateTime?((DateTime)this.Value);
					}
					else
					{
						DateTime dateTime2;
						bool flag3 = DateTime.TryParse(this.Value.ToString(), out dateTime2);
						if (flag3)
						{
							dateTime = new DateTime?(dateTime2);
						}
						else
						{
							dateTime = null;
						}
					}
				}
				return dateTime;
			}
		}
	}
}
