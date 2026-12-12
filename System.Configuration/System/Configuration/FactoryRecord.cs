using System;
using System.Collections.Generic;
using System.Configuration.Internal;
using System.Diagnostics;

namespace System.Configuration
{
	// Token: 0x0200005F RID: 95
	[DebuggerDisplay("FactoryRecord {ConfigKey}")]
	internal class FactoryRecord : IConfigErrorInfo
	{
		// Token: 0x060003A1 RID: 929 RVA: 0x000138C8 File Offset: 0x00011AC8
		private FactoryRecord(string configKey, string group, string name, object factory, string factoryTypeName, SimpleBitVector32 flags, ConfigurationAllowDefinition allowDefinition, ConfigurationAllowExeDefinition allowExeDefinition, OverrideModeSetting overrideModeDefault, string filename, int lineNumber, ICollection<ConfigurationException> errors)
		{
			this._configKey = configKey;
			this._group = group;
			this._name = name;
			this._factory = factory;
			this._factoryTypeName = factoryTypeName;
			this._flags = flags;
			this._allowDefinition = allowDefinition;
			this._allowExeDefinition = allowExeDefinition;
			this._overrideModeDefault = overrideModeDefault;
			this._filename = filename;
			this._lineNumber = lineNumber;
			this.AddErrors(errors);
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00013938 File Offset: 0x00011B38
		internal FactoryRecord(string configKey, string group, string name, string factoryTypeName, string filename, int lineNumber)
		{
			this._configKey = configKey;
			this._group = group;
			this._name = name;
			this._factoryTypeName = factoryTypeName;
			this.IsGroup = true;
			this._filename = filename;
			this._lineNumber = lineNumber;
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x00013974 File Offset: 0x00011B74
		internal FactoryRecord(string configKey, string group, string name, string factoryTypeName, bool allowLocation, ConfigurationAllowDefinition allowDefinition, ConfigurationAllowExeDefinition allowExeDefinition, OverrideModeSetting overrideModeDefault, bool restartOnExternalChanges, bool requirePermission, bool isFromTrustedConfigRecord, bool isUndeclared, string filename, int lineNumber)
		{
			this._configKey = configKey;
			this._group = group;
			this._name = name;
			this._factoryTypeName = factoryTypeName;
			this._allowDefinition = allowDefinition;
			this._allowExeDefinition = allowExeDefinition;
			this._overrideModeDefault = overrideModeDefault;
			this.AllowLocation = allowLocation;
			this.RestartOnExternalChanges = restartOnExternalChanges;
			this.RequirePermission = requirePermission;
			this.IsFromTrustedConfigRecord = isFromTrustedConfigRecord;
			this.IsUndeclared = isUndeclared;
			this._filename = filename;
			this._lineNumber = lineNumber;
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x000139F4 File Offset: 0x00011BF4
		internal FactoryRecord CloneSection(string filename, int lineNumber)
		{
			return new FactoryRecord(this._configKey, this._group, this._name, this._factory, this._factoryTypeName, this._flags, this._allowDefinition, this._allowExeDefinition, this._overrideModeDefault, filename, lineNumber, this.Errors);
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00013A44 File Offset: 0x00011C44
		internal FactoryRecord CloneSectionGroup(string factoryTypeName, string filename, int lineNumber)
		{
			if (this._factoryTypeName != null)
			{
				factoryTypeName = this._factoryTypeName;
			}
			return new FactoryRecord(this._configKey, this._group, this._name, this._factory, factoryTypeName, this._flags, this._allowDefinition, this._allowExeDefinition, this._overrideModeDefault, filename, lineNumber, this.Errors);
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060003A6 RID: 934 RVA: 0x00013A9F File Offset: 0x00011C9F
		internal string ConfigKey
		{
			get
			{
				return this._configKey;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060003A7 RID: 935 RVA: 0x00013AA7 File Offset: 0x00011CA7
		internal string Group
		{
			get
			{
				return this._group;
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x00013AAF File Offset: 0x00011CAF
		internal string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x00013AB7 File Offset: 0x00011CB7
		// (set) Token: 0x060003AA RID: 938 RVA: 0x00013ABF File Offset: 0x00011CBF
		internal object Factory
		{
			get
			{
				return this._factory;
			}
			set
			{
				this._factory = value;
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060003AB RID: 939 RVA: 0x00013AC8 File Offset: 0x00011CC8
		// (set) Token: 0x060003AC RID: 940 RVA: 0x00013AD0 File Offset: 0x00011CD0
		internal string FactoryTypeName
		{
			get
			{
				return this._factoryTypeName;
			}
			set
			{
				this._factoryTypeName = value;
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060003AD RID: 941 RVA: 0x00013AD9 File Offset: 0x00011CD9
		// (set) Token: 0x060003AE RID: 942 RVA: 0x00013AE1 File Offset: 0x00011CE1
		internal ConfigurationAllowDefinition AllowDefinition
		{
			get
			{
				return this._allowDefinition;
			}
			set
			{
				this._allowDefinition = value;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060003AF RID: 943 RVA: 0x00013AEA File Offset: 0x00011CEA
		// (set) Token: 0x060003B0 RID: 944 RVA: 0x00013AF2 File Offset: 0x00011CF2
		internal ConfigurationAllowExeDefinition AllowExeDefinition
		{
			get
			{
				return this._allowExeDefinition;
			}
			set
			{
				this._allowExeDefinition = value;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060003B1 RID: 945 RVA: 0x00013AFB File Offset: 0x00011CFB
		internal OverrideModeSetting OverrideModeDefault
		{
			get
			{
				return this._overrideModeDefault;
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060003B2 RID: 946 RVA: 0x00013B03 File Offset: 0x00011D03
		// (set) Token: 0x060003B3 RID: 947 RVA: 0x00013B11 File Offset: 0x00011D11
		internal bool AllowLocation
		{
			get
			{
				return this._flags[1];
			}
			set
			{
				this._flags[1] = value;
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060003B4 RID: 948 RVA: 0x00013B20 File Offset: 0x00011D20
		// (set) Token: 0x060003B5 RID: 949 RVA: 0x00013B2E File Offset: 0x00011D2E
		internal bool RestartOnExternalChanges
		{
			get
			{
				return this._flags[2];
			}
			set
			{
				this._flags[2] = value;
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060003B6 RID: 950 RVA: 0x00013B3D File Offset: 0x00011D3D
		// (set) Token: 0x060003B7 RID: 951 RVA: 0x00013B4B File Offset: 0x00011D4B
		internal bool RequirePermission
		{
			get
			{
				return this._flags[4];
			}
			set
			{
				this._flags[4] = value;
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060003B8 RID: 952 RVA: 0x00013B5A File Offset: 0x00011D5A
		// (set) Token: 0x060003B9 RID: 953 RVA: 0x00013B68 File Offset: 0x00011D68
		internal bool IsGroup
		{
			get
			{
				return this._flags[8];
			}
			set
			{
				this._flags[8] = value;
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060003BA RID: 954 RVA: 0x00013B77 File Offset: 0x00011D77
		// (set) Token: 0x060003BB RID: 955 RVA: 0x00013B86 File Offset: 0x00011D86
		internal bool IsFromTrustedConfigRecord
		{
			get
			{
				return this._flags[16];
			}
			set
			{
				this._flags[16] = value;
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060003BC RID: 956 RVA: 0x00013B96 File Offset: 0x00011D96
		// (set) Token: 0x060003BD RID: 957 RVA: 0x00013BA5 File Offset: 0x00011DA5
		internal bool IsUndeclared
		{
			get
			{
				return this._flags[64];
			}
			set
			{
				this._flags[64] = value;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060003BE RID: 958 RVA: 0x00013BB5 File Offset: 0x00011DB5
		// (set) Token: 0x060003BF RID: 959 RVA: 0x00013BC4 File Offset: 0x00011DC4
		internal bool IsFactoryTrustedWithoutAptca
		{
			get
			{
				return this._flags[32];
			}
			set
			{
				this._flags[32] = value;
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x00013BD4 File Offset: 0x00011DD4
		// (set) Token: 0x060003C1 RID: 961 RVA: 0x00013BDC File Offset: 0x00011DDC
		public string Filename
		{
			get
			{
				return this._filename;
			}
			set
			{
				this._filename = value;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060003C2 RID: 962 RVA: 0x00013BE5 File Offset: 0x00011DE5
		// (set) Token: 0x060003C3 RID: 963 RVA: 0x00013BED File Offset: 0x00011DED
		public int LineNumber
		{
			get
			{
				return this._lineNumber;
			}
			set
			{
				this._lineNumber = value;
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060003C4 RID: 964 RVA: 0x00013BF6 File Offset: 0x00011DF6
		internal bool HasFile
		{
			get
			{
				return this._lineNumber >= 0;
			}
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x00013C04 File Offset: 0x00011E04
		internal bool IsEquivalentType(IInternalConfigHost host, string typeName)
		{
			try
			{
				if (this._factoryTypeName == typeName)
				{
					return true;
				}
				Type type;
				Type type2;
				if (host != null)
				{
					type = TypeUtil.GetTypeWithReflectionPermission(host, typeName, false);
					type2 = TypeUtil.GetTypeWithReflectionPermission(host, this._factoryTypeName, false);
				}
				else
				{
					type = TypeUtil.GetTypeWithReflectionPermission(typeName, false);
					type2 = TypeUtil.GetTypeWithReflectionPermission(this._factoryTypeName, false);
				}
				return type != null && type == type2;
			}
			catch
			{
			}
			return false;
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x00013C80 File Offset: 0x00011E80
		internal bool IsEquivalentSectionGroupFactory(IInternalConfigHost host, string typeName)
		{
			return typeName == null || this._factoryTypeName == null || this.IsEquivalentType(host, typeName);
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x00013C97 File Offset: 0x00011E97
		internal bool IsEquivalentSectionFactory(IInternalConfigHost host, string typeName, bool allowLocation, ConfigurationAllowDefinition allowDefinition, ConfigurationAllowExeDefinition allowExeDefinition, bool restartOnExternalChanges, bool requirePermission)
		{
			return allowLocation == this.AllowLocation && allowDefinition == this.AllowDefinition && allowExeDefinition == this.AllowExeDefinition && restartOnExternalChanges == this.RestartOnExternalChanges && requirePermission == this.RequirePermission && this.IsEquivalentType(host, typeName);
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060003C8 RID: 968 RVA: 0x00013CD4 File Offset: 0x00011ED4
		internal List<ConfigurationException> Errors
		{
			get
			{
				return this._errors;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x00013CDC File Offset: 0x00011EDC
		internal bool HasErrors
		{
			get
			{
				return ErrorsHelper.GetHasErrors(this._errors);
			}
		}

		// Token: 0x060003CA RID: 970 RVA: 0x00013CE9 File Offset: 0x00011EE9
		internal void AddErrors(ICollection<ConfigurationException> coll)
		{
			ErrorsHelper.AddErrors(ref this._errors, coll);
		}

		// Token: 0x060003CB RID: 971 RVA: 0x00013CF7 File Offset: 0x00011EF7
		internal void ThrowOnErrors()
		{
			ErrorsHelper.ThrowOnErrors(this._errors);
		}

		// Token: 0x060003CC RID: 972 RVA: 0x00013D04 File Offset: 0x00011F04
		internal bool IsIgnorable()
		{
			if (this._factory != null)
			{
				return this._factory is IgnoreSectionHandler;
			}
			return this._factoryTypeName != null && this._factoryTypeName.Contains("System.Configuration.IgnoreSection");
		}

		// Token: 0x04000269 RID: 617
		private const int Flag_AllowLocation = 1;

		// Token: 0x0400026A RID: 618
		private const int Flag_RestartOnExternalChanges = 2;

		// Token: 0x0400026B RID: 619
		private const int Flag_RequirePermission = 4;

		// Token: 0x0400026C RID: 620
		private const int Flag_IsGroup = 8;

		// Token: 0x0400026D RID: 621
		private const int Flag_IsFromTrustedConfigRecord = 16;

		// Token: 0x0400026E RID: 622
		private const int Flag_IsFactoryTrustedWithoutAptca = 32;

		// Token: 0x0400026F RID: 623
		private const int Flag_IsUndeclared = 64;

		// Token: 0x04000270 RID: 624
		private string _configKey;

		// Token: 0x04000271 RID: 625
		private string _group;

		// Token: 0x04000272 RID: 626
		private string _name;

		// Token: 0x04000273 RID: 627
		private SimpleBitVector32 _flags;

		// Token: 0x04000274 RID: 628
		private string _factoryTypeName;

		// Token: 0x04000275 RID: 629
		private ConfigurationAllowDefinition _allowDefinition;

		// Token: 0x04000276 RID: 630
		private ConfigurationAllowExeDefinition _allowExeDefinition;

		// Token: 0x04000277 RID: 631
		private OverrideModeSetting _overrideModeDefault;

		// Token: 0x04000278 RID: 632
		private string _filename;

		// Token: 0x04000279 RID: 633
		private int _lineNumber;

		// Token: 0x0400027A RID: 634
		private object _factory;

		// Token: 0x0400027B RID: 635
		private List<ConfigurationException> _errors;
	}
}
