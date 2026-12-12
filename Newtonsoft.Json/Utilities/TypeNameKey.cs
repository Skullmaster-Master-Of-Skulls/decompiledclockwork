using System;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200005E RID: 94
	internal struct TypeNameKey : IEquatable<TypeNameKey>
	{
		// Token: 0x06000597 RID: 1431 RVA: 0x000187A5 File Offset: 0x000169A5
		public TypeNameKey(string assemblyName, string typeName)
		{
			this.AssemblyName = assemblyName;
			this.TypeName = typeName;
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x000187B5 File Offset: 0x000169B5
		public override int GetHashCode()
		{
			string assemblyName = this.AssemblyName;
			int num = ((assemblyName != null) ? assemblyName.GetHashCode() : 0);
			string typeName = this.TypeName;
			return num ^ ((typeName != null) ? typeName.GetHashCode() : 0);
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x000187DC File Offset: 0x000169DC
		public override bool Equals(object obj)
		{
			return obj is TypeNameKey && this.Equals((TypeNameKey)obj);
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x000187F4 File Offset: 0x000169F4
		public bool Equals(TypeNameKey other)
		{
			return this.AssemblyName == other.AssemblyName && this.TypeName == other.TypeName;
		}

		// Token: 0x040001F1 RID: 497
		internal readonly string AssemblyName;

		// Token: 0x040001F2 RID: 498
		internal readonly string TypeName;
	}
}
