using System;
using System.Configuration;
using System.Threading;
using System.Web;
using Microsoft.Web.Services3.Configuration;

namespace Microsoft.Web.Services3.Diagnostics.Configuration
{
	// Token: 0x02000079 RID: 121
	public class DiagnosticsConfiguration : ConfigurationElement
	{
		// Token: 0x0600040F RID: 1039 RVA: 0x00010818 File Offset: 0x0000F818
		public DiagnosticsConfiguration()
		{
			this._properties.Add(this._trace);
			this._properties.Add(this._detailedErrors);
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000410 RID: 1040 RVA: 0x00010895 File Offset: 0x0000F895
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x000108A0 File Offset: 0x0000F8A0
		public bool SendDetailedErrors
		{
			get
			{
				bool flag = false;
				EnabledAttributeElement enabledAttributeElement = base[this._detailedErrors] as EnabledAttributeElement;
				if (enabledAttributeElement.ElementInformation.IsPresent)
				{
					flag = enabledAttributeElement.Enabled;
				}
				else if (HttpContext.Current != null && !HttpContext.Current.IsCustomErrorEnabled)
				{
					flag = true;
				}
				return flag;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x000108ED File Offset: 0x0000F8ED
		public ReaderWriterLock InputLock
		{
			get
			{
				return DiagnosticsConfiguration._inputLock;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x000108F4 File Offset: 0x0000F8F4
		public ReaderWriterLock OutputLock
		{
			get
			{
				return DiagnosticsConfiguration._outputLock;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x000108FB File Offset: 0x0000F8FB
		public bool TraceEnabled
		{
			get
			{
				return ((TraceConfiguration)base[this._trace]).Enabled;
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x00010913 File Offset: 0x0000F913
		public string InputFileName
		{
			get
			{
				return ((TraceConfiguration)base[this._trace]).InputFileName;
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x0001092B File Offset: 0x0000F92B
		public string OutputFileName
		{
			get
			{
				return ((TraceConfiguration)base[this._trace]).OutputFileName;
			}
		}

		// Token: 0x04000421 RID: 1057
		private ConfigurationProperty _trace = new ConfigurationProperty("trace", typeof(TraceConfiguration), null, ConfigurationPropertyOptions.None);

		// Token: 0x04000422 RID: 1058
		private ConfigurationProperty _detailedErrors = new ConfigurationProperty("detailedErrors", typeof(EnabledAttributeElement), new EnabledAttributeElement(false), ConfigurationPropertyOptions.None);

		// Token: 0x04000423 RID: 1059
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04000424 RID: 1060
		private static ReaderWriterLock _inputLock = new ReaderWriterLock();

		// Token: 0x04000425 RID: 1061
		private static ReaderWriterLock _outputLock = new ReaderWriterLock();
	}
}
