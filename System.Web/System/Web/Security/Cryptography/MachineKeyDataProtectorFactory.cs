using System;
using System.Security.Cryptography;
using System.Web.Configuration;

namespace System.Web.Security.Cryptography
{
	// Token: 0x02000601 RID: 1537
	internal sealed class MachineKeyDataProtectorFactory : IDataProtectorFactory
	{
		// Token: 0x06004D97 RID: 19863 RVA: 0x0010D3E8 File Offset: 0x0010B5E8
		public MachineKeyDataProtectorFactory(MachineKeySection machineKeySection)
		{
			this._machineKeySection = machineKeySection;
		}

		// Token: 0x06004D98 RID: 19864 RVA: 0x0010D3F7 File Offset: 0x0010B5F7
		public DataProtector GetDataProtector(Purpose purpose)
		{
			if (this._dataProtectorFactory == null)
			{
				this._dataProtectorFactory = this.GetDataProtectorFactory();
			}
			return this._dataProtectorFactory(purpose);
		}

		// Token: 0x06004D99 RID: 19865 RVA: 0x0010D41C File Offset: 0x0010B61C
		private Func<Purpose, DataProtector> GetDataProtectorFactory()
		{
			string applicationName = this._machineKeySection.ApplicationName;
			string dataProtectorTypeName = this._machineKeySection.DataProtectorType;
			Func<Purpose, DataProtector> func = delegate(Purpose purpose)
			{
				DataProtector dataProtector2;
				using (new ApplicationImpersonationContext())
				{
					dataProtector2 = DataProtector.Create(dataProtectorTypeName, applicationName, purpose.PrimaryPurpose, purpose.SpecificPurposes);
				}
				return dataProtector2;
			};
			Exception ex = null;
			try
			{
				DataProtector dataProtector = func(MachineKeyDataProtectorFactory._creationTestingPurpose);
				if (dataProtector != null)
				{
					IDisposable disposable = dataProtector as IDisposable;
					if (disposable != null)
					{
						disposable.Dispose();
					}
					return func;
				}
			}
			catch (Exception ex2)
			{
				ex = ex2;
			}
			throw ConfigUtil.MakeConfigurationErrorsException(SR.GetString("MachineKeyDataProtectorFactory_FactoryCreationFailed"), ex, this._machineKeySection.ElementInformation.Properties["dataProtectorType"]);
		}

		// Token: 0x0400295F RID: 10591
		private static readonly Purpose _creationTestingPurpose = new Purpose("test-1", new string[] { "test-2", "test-3" });

		// Token: 0x04002960 RID: 10592
		private Func<Purpose, DataProtector> _dataProtectorFactory;

		// Token: 0x04002961 RID: 10593
		private readonly MachineKeySection _machineKeySection;
	}
}
