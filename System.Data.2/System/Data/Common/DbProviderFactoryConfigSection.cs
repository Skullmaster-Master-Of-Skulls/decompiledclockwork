using System;

namespace System.Data.Common
{
	// Token: 0x020002F8 RID: 760
	internal class DbProviderFactoryConfigSection
	{
		// Token: 0x06003077 RID: 12407 RVA: 0x0012EA4C File Offset: 0x0012DE4C
		public DbProviderFactoryConfigSection(Type FactoryType, string FactoryName, string FactoryDescription)
		{
			try
			{
				this.factType = FactoryType;
				this.name = FactoryName;
				this.invariantName = this.factType.Namespace.ToString();
				this.description = FactoryDescription;
				this.assemblyQualifiedName = this.factType.AssemblyQualifiedName.ToString();
			}
			catch
			{
				this.factType = null;
				this.name = string.Empty;
				this.invariantName = string.Empty;
				this.description = string.Empty;
				this.assemblyQualifiedName = string.Empty;
			}
		}

		// Token: 0x06003078 RID: 12408 RVA: 0x0012EAF4 File Offset: 0x0012DEF4
		public DbProviderFactoryConfigSection(string FactoryName, string FactoryInvariantName, string FactoryDescription, string FactoryAssemblyQualifiedName)
		{
			this.factType = null;
			this.name = FactoryName;
			this.invariantName = FactoryInvariantName;
			this.description = FactoryDescription;
			this.assemblyQualifiedName = FactoryAssemblyQualifiedName;
		}

		// Token: 0x06003079 RID: 12409 RVA: 0x0012EB2C File Offset: 0x0012DF2C
		public bool IsNull()
		{
			return this.factType == null && this.invariantName == string.Empty;
		}

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x0600307A RID: 12410 RVA: 0x0012EB5C File Offset: 0x0012DF5C
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x0600307B RID: 12411 RVA: 0x0012EB70 File Offset: 0x0012DF70
		public string InvariantName
		{
			get
			{
				return this.invariantName;
			}
		}

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x0600307C RID: 12412 RVA: 0x0012EB84 File Offset: 0x0012DF84
		public string Description
		{
			get
			{
				return this.description;
			}
		}

		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x0600307D RID: 12413 RVA: 0x0012EB98 File Offset: 0x0012DF98
		public string AssemblyQualifiedName
		{
			get
			{
				return this.assemblyQualifiedName;
			}
		}

		// Token: 0x04001D3B RID: 7483
		private Type factType;

		// Token: 0x04001D3C RID: 7484
		private string name;

		// Token: 0x04001D3D RID: 7485
		private string invariantName;

		// Token: 0x04001D3E RID: 7486
		private string description;

		// Token: 0x04001D3F RID: 7487
		private string assemblyQualifiedName;
	}
}
