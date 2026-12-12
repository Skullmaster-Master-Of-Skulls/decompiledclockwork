using System;
using System.Configuration;
using System.Web.Hosting;

namespace System.Web.Configuration
{
	// Token: 0x02000739 RID: 1849
	internal class ProtocolsConfigurationEntry
	{
		// Token: 0x06005932 RID: 22834 RVA: 0x00137126 File Offset: 0x00135326
		internal ProtocolsConfigurationEntry(string id, string processHandlerType, string appDomainHandlerType, bool validate, string configFileName, int configFileLine)
		{
			this._id = id;
			this._processHandlerTypeName = processHandlerType;
			this._appDomainHandlerTypeName = appDomainHandlerType;
			this._configFileName = configFileName;
			this._configFileLine = configFileLine;
			if (validate)
			{
				this.ValidateTypes();
			}
		}

		// Token: 0x06005933 RID: 22835 RVA: 0x00137160 File Offset: 0x00135360
		private void ValidateTypes()
		{
			if (this._typesValidated)
			{
				return;
			}
			Type type;
			try
			{
				type = Type.GetType(this._processHandlerTypeName, true);
			}
			catch (Exception ex)
			{
				throw new ConfigurationErrorsException(ex.Message, ex, this._configFileName, this._configFileLine);
			}
			HandlerBase.CheckAssignableType(this._configFileName, this._configFileLine, typeof(ProcessProtocolHandler), type);
			Type type2;
			try
			{
				type2 = Type.GetType(this._appDomainHandlerTypeName, true);
			}
			catch (Exception ex2)
			{
				throw new ConfigurationErrorsException(ex2.Message, ex2, this._configFileName, this._configFileLine);
			}
			HandlerBase.CheckAssignableType(this._configFileName, this._configFileLine, typeof(AppDomainProtocolHandler), type2);
			this._processHandlerType = type;
			this._appDomainHandlerType = type2;
			this._typesValidated = true;
		}

		// Token: 0x04002F4D RID: 12109
		private string _id;

		// Token: 0x04002F4E RID: 12110
		private string _processHandlerTypeName;

		// Token: 0x04002F4F RID: 12111
		private Type _processHandlerType;

		// Token: 0x04002F50 RID: 12112
		private string _appDomainHandlerTypeName;

		// Token: 0x04002F51 RID: 12113
		private Type _appDomainHandlerType;

		// Token: 0x04002F52 RID: 12114
		private bool _typesValidated;

		// Token: 0x04002F53 RID: 12115
		private string _configFileName;

		// Token: 0x04002F54 RID: 12116
		private int _configFileLine;
	}
}
