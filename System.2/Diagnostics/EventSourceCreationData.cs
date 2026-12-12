using System;

namespace System.Diagnostics
{
	/// <summary>Represents the configuration settings used to create an event log source on the local computer or a remote computer.</summary>
	// Token: 0x020004D4 RID: 1236
	public class EventSourceCreationData
	{
		// Token: 0x06002E8D RID: 11917 RVA: 0x000D1BD6 File Offset: 0x000CFDD6
		private EventSourceCreationData()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.EventSourceCreationData" /> class with a specified event source and event log name.</summary>
		/// <param name="source">The name to register with the event log as a source of entries.</param>
		/// <param name="logName">The name of the log to which entries from the source are written.</param>
		// Token: 0x06002E8E RID: 11918 RVA: 0x000D1BF4 File Offset: 0x000CFDF4
		public EventSourceCreationData(string source, string logName)
		{
			this._source = source;
			this._logName = logName;
		}

		// Token: 0x06002E8F RID: 11919 RVA: 0x000D1C20 File Offset: 0x000CFE20
		internal EventSourceCreationData(string source, string logName, string machineName)
		{
			this._source = source;
			this._logName = logName;
			this._machineName = machineName;
		}

		// Token: 0x06002E90 RID: 11920 RVA: 0x000D1C54 File Offset: 0x000CFE54
		private EventSourceCreationData(string source, string logName, string machineName, string messageResourceFile, string parameterResourceFile, string categoryResourceFile, short categoryCount)
		{
			this._source = source;
			this._logName = logName;
			this._machineName = machineName;
			this._messageResourceFile = messageResourceFile;
			this._parameterResourceFile = parameterResourceFile;
			this._categoryResourceFile = categoryResourceFile;
			this.CategoryCount = (int)categoryCount;
		}

		/// <summary>Gets or sets the name of the event log to which the source writes entries.</summary>
		/// <returns>The name of the event log. This can be Application, System, or a custom log name. The default value is "Application."</returns>
		// Token: 0x17000B3D RID: 2877
		// (get) Token: 0x06002E91 RID: 11921 RVA: 0x000D1CB2 File Offset: 0x000CFEB2
		// (set) Token: 0x06002E92 RID: 11922 RVA: 0x000D1CBA File Offset: 0x000CFEBA
		public string LogName
		{
			get
			{
				return this._logName;
			}
			set
			{
				this._logName = value;
			}
		}

		/// <summary>Gets or sets the name of the computer on which to register the event source.</summary>
		/// <returns>The name of the system on which to register the event source. The default is the local computer (".").</returns>
		/// <exception cref="T:System.ArgumentException">The computer name is invalid.</exception>
		// Token: 0x17000B3E RID: 2878
		// (get) Token: 0x06002E93 RID: 11923 RVA: 0x000D1CC3 File Offset: 0x000CFEC3
		// (set) Token: 0x06002E94 RID: 11924 RVA: 0x000D1CCB File Offset: 0x000CFECB
		public string MachineName
		{
			get
			{
				return this._machineName;
			}
			set
			{
				this._machineName = value;
			}
		}

		/// <summary>Gets or sets the name to register with the event log as an event source.</summary>
		/// <returns>The name to register with the event log as a source of entries. The default is an empty string ("").</returns>
		// Token: 0x17000B3F RID: 2879
		// (get) Token: 0x06002E95 RID: 11925 RVA: 0x000D1CD4 File Offset: 0x000CFED4
		// (set) Token: 0x06002E96 RID: 11926 RVA: 0x000D1CDC File Offset: 0x000CFEDC
		public string Source
		{
			get
			{
				return this._source;
			}
			set
			{
				this._source = value;
			}
		}

		/// <summary>Gets or sets the path of the message resource file that contains message formatting strings for the source.</summary>
		/// <returns>The path of the message resource file. The default is an empty string ("").</returns>
		// Token: 0x17000B40 RID: 2880
		// (get) Token: 0x06002E97 RID: 11927 RVA: 0x000D1CE5 File Offset: 0x000CFEE5
		// (set) Token: 0x06002E98 RID: 11928 RVA: 0x000D1CED File Offset: 0x000CFEED
		public string MessageResourceFile
		{
			get
			{
				return this._messageResourceFile;
			}
			set
			{
				this._messageResourceFile = value;
			}
		}

		/// <summary>Gets or sets the path of the resource file that contains message parameter strings for the source.</summary>
		/// <returns>The path of the parameter resource file. The default is an empty string ("").</returns>
		// Token: 0x17000B41 RID: 2881
		// (get) Token: 0x06002E99 RID: 11929 RVA: 0x000D1CF6 File Offset: 0x000CFEF6
		// (set) Token: 0x06002E9A RID: 11930 RVA: 0x000D1CFE File Offset: 0x000CFEFE
		public string ParameterResourceFile
		{
			get
			{
				return this._parameterResourceFile;
			}
			set
			{
				this._parameterResourceFile = value;
			}
		}

		/// <summary>Gets or sets the path of the resource file that contains category strings for the source.</summary>
		/// <returns>The path of the category resource file. The default is an empty string ("").</returns>
		// Token: 0x17000B42 RID: 2882
		// (get) Token: 0x06002E9B RID: 11931 RVA: 0x000D1D07 File Offset: 0x000CFF07
		// (set) Token: 0x06002E9C RID: 11932 RVA: 0x000D1D0F File Offset: 0x000CFF0F
		public string CategoryResourceFile
		{
			get
			{
				return this._categoryResourceFile;
			}
			set
			{
				this._categoryResourceFile = value;
			}
		}

		/// <summary>Gets or sets the number of categories in the category resource file.</summary>
		/// <returns>The number of categories in the category resource file. The default value is zero.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The property is set to a negative value or to a value larger than <see cref="F:System.UInt16.MaxValue" />.</exception>
		// Token: 0x17000B43 RID: 2883
		// (get) Token: 0x06002E9D RID: 11933 RVA: 0x000D1D18 File Offset: 0x000CFF18
		// (set) Token: 0x06002E9E RID: 11934 RVA: 0x000D1D20 File Offset: 0x000CFF20
		public int CategoryCount
		{
			get
			{
				return this._categoryCount;
			}
			set
			{
				if (value > 65535 || value < 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._categoryCount = value;
			}
		}

		// Token: 0x04002766 RID: 10086
		private string _logName = "Application";

		// Token: 0x04002767 RID: 10087
		private string _machineName = ".";

		// Token: 0x04002768 RID: 10088
		private string _source;

		// Token: 0x04002769 RID: 10089
		private string _messageResourceFile;

		// Token: 0x0400276A RID: 10090
		private string _parameterResourceFile;

		// Token: 0x0400276B RID: 10091
		private string _categoryResourceFile;

		// Token: 0x0400276C RID: 10092
		private int _categoryCount;
	}
}
