using System;

namespace System.Configuration
{
	/// <summary>Encapsulates the context information that is associated with a <see cref="T:System.Configuration.ConfigurationElement" /> object. This class cannot be inherited.</summary>
	// Token: 0x0200004D RID: 77
	public sealed class ContextInformation
	{
		// Token: 0x06000334 RID: 820 RVA: 0x00012956 File Offset: 0x00010B56
		internal ContextInformation(BaseConfigurationRecord configRecord)
		{
			this._hostingContextEvaluated = false;
			this._hostingContext = null;
			this._configRecord = configRecord;
		}

		/// <summary>Gets the context of the environment where the configuration property is being evaluated.</summary>
		/// <returns>An object specifying the environment where the configuration property is being evaluated.</returns>
		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000335 RID: 821 RVA: 0x00012973 File Offset: 0x00010B73
		public object HostingContext
		{
			get
			{
				if (!this._hostingContextEvaluated)
				{
					this._hostingContext = this._configRecord.ConfigContext;
					this._hostingContextEvaluated = true;
				}
				return this._hostingContext;
			}
		}

		/// <summary>Gets a value specifying whether the configuration property is being evaluated at the machine configuration level.</summary>
		/// <returns>
		///   <see langword="true" /> if the configuration property is being evaluated at the machine configuration level; otherwise, <see langword="false" />.</returns>
		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000336 RID: 822 RVA: 0x0001299B File Offset: 0x00010B9B
		public bool IsMachineLevel
		{
			get
			{
				return this._configRecord.IsMachineConfig;
			}
		}

		/// <summary>Provides an object containing configuration-section information based on the specified section name.</summary>
		/// <param name="sectionName">The name of the configuration section.</param>
		/// <returns>An object containing the specified section within the configuration.</returns>
		// Token: 0x06000337 RID: 823 RVA: 0x000129A8 File Offset: 0x00010BA8
		public object GetSection(string sectionName)
		{
			return this._configRecord.GetSection(sectionName);
		}

		// Token: 0x04000240 RID: 576
		private bool _hostingContextEvaluated;

		// Token: 0x04000241 RID: 577
		private object _hostingContext;

		// Token: 0x04000242 RID: 578
		private BaseConfigurationRecord _configRecord;
	}
}
