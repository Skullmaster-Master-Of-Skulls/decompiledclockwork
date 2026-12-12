using System;
using System.Reflection;
using System.Runtime.Serialization;
using System.Web.Compilation;
using System.Web.Handlers;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x02000253 RID: 595
	[Serializable]
	internal class ScriptKey
	{
		// Token: 0x06001B8D RID: 7053 RVA: 0x00056F05 File Offset: 0x00055105
		internal ScriptKey(Type type, string key)
			: this(type, key, false, false)
		{
		}

		// Token: 0x06001B8E RID: 7054 RVA: 0x00056F11 File Offset: 0x00055111
		internal ScriptKey(Type type, string key, bool isInclude, bool isResource)
		{
			this._type = type;
			if (key == null)
			{
				key = string.Empty;
			}
			this._key = key;
			this._isInclude = isInclude;
			this._isResource = isResource;
		}

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x06001B8F RID: 7055 RVA: 0x00056F40 File Offset: 0x00055140
		public Assembly Assembly
		{
			get
			{
				if (!(this._type == null))
				{
					return AssemblyResourceLoader.GetAssemblyFromType(this._type);
				}
				return null;
			}
		}

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x06001B90 RID: 7056 RVA: 0x00056F5D File Offset: 0x0005515D
		public bool IsResource
		{
			get
			{
				return this._isResource;
			}
		}

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x06001B91 RID: 7057 RVA: 0x00056F65 File Offset: 0x00055165
		public string Key
		{
			get
			{
				return this._key;
			}
		}

		// Token: 0x06001B92 RID: 7058 RVA: 0x00056F6D File Offset: 0x0005516D
		public override int GetHashCode()
		{
			return HashCodeCombiner.CombineHashCodes(this._type.GetHashCode(), this._key.GetHashCode(), this._isInclude.GetHashCode());
		}

		// Token: 0x06001B93 RID: 7059 RVA: 0x00056F98 File Offset: 0x00055198
		public override bool Equals(object o)
		{
			ScriptKey scriptKey = (ScriptKey)o;
			return scriptKey._type == this._type && scriptKey._key == this._key && scriptKey._isInclude == this._isInclude;
		}

		// Token: 0x06001B94 RID: 7060 RVA: 0x00056FE2 File Offset: 0x000551E2
		[OnSerializing]
		private void OnSerializingMethod(StreamingContext context)
		{
			this._typeNameForSerialization = Util.GetAssemblyQualifiedTypeName(this._type);
		}

		// Token: 0x06001B95 RID: 7061 RVA: 0x00056FF5 File Offset: 0x000551F5
		[OnDeserialized]
		private void OnDeserializedMethod(StreamingContext context)
		{
			this._type = BuildManager.GetType(this._typeNameForSerialization, true, false);
		}

		// Token: 0x040018BB RID: 6331
		[NonSerialized]
		private Type _type;

		// Token: 0x040018BC RID: 6332
		private string _typeNameForSerialization;

		// Token: 0x040018BD RID: 6333
		private string _key;

		// Token: 0x040018BE RID: 6334
		private bool _isInclude;

		// Token: 0x040018BF RID: 6335
		private bool _isResource;
	}
}
