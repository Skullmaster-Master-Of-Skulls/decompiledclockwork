using System;

namespace System.Web.Services.Configuration
{
	// Token: 0x0200001C RID: 28
	internal class TypeAndName
	{
		// Token: 0x06000090 RID: 144 RVA: 0x00003321 File Offset: 0x00001521
		public TypeAndName(string name)
		{
			this.type = Type.GetType(name, true, true);
			this.name = name;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0000333E File Offset: 0x0000153E
		public TypeAndName(Type type)
		{
			this.type = type;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0000334D File Offset: 0x0000154D
		public override int GetHashCode()
		{
			return this.type.GetHashCode();
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000335A File Offset: 0x0000155A
		public override bool Equals(object comparand)
		{
			return this.type.Equals(((TypeAndName)comparand).type);
		}

		// Token: 0x0400020B RID: 523
		public readonly Type type;

		// Token: 0x0400020C RID: 524
		public readonly string name;
	}
}
