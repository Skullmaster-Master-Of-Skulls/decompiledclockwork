using System;

namespace System.Xml.Serialization
{
	/// <summary>Applied to a Web service client proxy, enables you to specify an assembly that contains custom-made serializers. </summary>
	// Token: 0x020001B7 RID: 439
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface, AllowMultiple = false)]
	public sealed class XmlSerializerAssemblyAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlSerializerAssemblyAttribute" /> class. </summary>
		// Token: 0x06001E6F RID: 7791 RVA: 0x000A78B9 File Offset: 0x000A5AB9
		public XmlSerializerAssemblyAttribute()
			: this(null, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlSerializerAssemblyAttribute" /> class with the specified assembly name.</summary>
		/// <param name="assemblyName">The simple, unencrypted name of the assembly. </param>
		// Token: 0x06001E70 RID: 7792 RVA: 0x000A78C3 File Offset: 0x000A5AC3
		public XmlSerializerAssemblyAttribute(string assemblyName)
			: this(assemblyName, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlSerializerAssemblyAttribute" /> class with the specified assembly name and location of the assembly.</summary>
		/// <param name="assemblyName">The simple, unencrypted name of the assembly. </param>
		/// <param name="codeBase">A string that is the URL location of the assembly.</param>
		// Token: 0x06001E71 RID: 7793 RVA: 0x000A78CD File Offset: 0x000A5ACD
		public XmlSerializerAssemblyAttribute(string assemblyName, string codeBase)
		{
			this.assemblyName = assemblyName;
			this.codeBase = codeBase;
		}

		/// <summary>Gets or sets the location of the assembly that contains the serializers.</summary>
		/// <returns>A location, such as a path or URI, that points to the assembly.</returns>
		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x06001E72 RID: 7794 RVA: 0x000A78E3 File Offset: 0x000A5AE3
		// (set) Token: 0x06001E73 RID: 7795 RVA: 0x000A78EB File Offset: 0x000A5AEB
		public string CodeBase
		{
			get
			{
				return this.codeBase;
			}
			set
			{
				this.codeBase = value;
			}
		}

		/// <summary>Gets or sets the name of the assembly that contains serializers for a specific set of types.</summary>
		/// <returns>The simple, unencrypted name of the assembly. </returns>
		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x06001E74 RID: 7796 RVA: 0x000A78F4 File Offset: 0x000A5AF4
		// (set) Token: 0x06001E75 RID: 7797 RVA: 0x000A78FC File Offset: 0x000A5AFC
		public string AssemblyName
		{
			get
			{
				return this.assemblyName;
			}
			set
			{
				this.assemblyName = value;
			}
		}

		// Token: 0x04000CD9 RID: 3289
		private string assemblyName;

		// Token: 0x04000CDA RID: 3290
		private string codeBase;
	}
}
