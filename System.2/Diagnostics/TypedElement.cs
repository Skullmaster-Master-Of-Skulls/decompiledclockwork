using System;
using System.Configuration;

namespace System.Diagnostics
{
	// Token: 0x020004B8 RID: 1208
	internal class TypedElement : ConfigurationElement
	{
		// Token: 0x06002D19 RID: 11545 RVA: 0x000CB2B0 File Offset: 0x000C94B0
		public TypedElement(Type baseType)
		{
			this._properties = new ConfigurationPropertyCollection();
			this._properties.Add(TypedElement._propTypeName);
			this._properties.Add(TypedElement._propInitData);
			this._baseType = baseType;
		}

		// Token: 0x17000AEB RID: 2795
		// (get) Token: 0x06002D1A RID: 11546 RVA: 0x000CB2EA File Offset: 0x000C94EA
		// (set) Token: 0x06002D1B RID: 11547 RVA: 0x000CB2FC File Offset: 0x000C94FC
		[ConfigurationProperty("initializeData", DefaultValue = "")]
		public string InitData
		{
			get
			{
				return (string)base[TypedElement._propInitData];
			}
			set
			{
				base[TypedElement._propInitData] = value;
			}
		}

		// Token: 0x17000AEC RID: 2796
		// (get) Token: 0x06002D1C RID: 11548 RVA: 0x000CB30A File Offset: 0x000C950A
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x17000AED RID: 2797
		// (get) Token: 0x06002D1D RID: 11549 RVA: 0x000CB312 File Offset: 0x000C9512
		// (set) Token: 0x06002D1E RID: 11550 RVA: 0x000CB324 File Offset: 0x000C9524
		[ConfigurationProperty("type", IsRequired = true, DefaultValue = "")]
		public virtual string TypeName
		{
			get
			{
				return (string)base[TypedElement._propTypeName];
			}
			set
			{
				base[TypedElement._propTypeName] = value;
			}
		}

		// Token: 0x06002D1F RID: 11551 RVA: 0x000CB332 File Offset: 0x000C9532
		protected object BaseGetRuntimeObject()
		{
			if (this._runtimeObject == null)
			{
				this._runtimeObject = TraceUtils.GetRuntimeObject(this.TypeName, this._baseType, this.InitData);
			}
			return this._runtimeObject;
		}

		// Token: 0x040026EF RID: 9967
		protected static readonly ConfigurationProperty _propTypeName = new ConfigurationProperty("type", typeof(string), string.Empty, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsTypeStringTransformationRequired);

		// Token: 0x040026F0 RID: 9968
		protected static readonly ConfigurationProperty _propInitData = new ConfigurationProperty("initializeData", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x040026F1 RID: 9969
		protected ConfigurationPropertyCollection _properties;

		// Token: 0x040026F2 RID: 9970
		protected object _runtimeObject;

		// Token: 0x040026F3 RID: 9971
		private Type _baseType;
	}
}
