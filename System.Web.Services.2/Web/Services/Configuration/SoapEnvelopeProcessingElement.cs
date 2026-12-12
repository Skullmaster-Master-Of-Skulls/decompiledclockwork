using System;
using System.ComponentModel;
using System.Configuration;

namespace System.Web.Services.Configuration
{
	/// <summary>Configures a timeout that helps mitigate denial of service attacks by terminating any request that takes longer than the <see cref="P:System.Web.Services.Configuration.SoapEnvelopeProcessingElement.ReadTimeout" /> property value. </summary>
	// Token: 0x02000017 RID: 23
	public sealed class SoapEnvelopeProcessingElement : ConfigurationElement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Configuration.SoapEnvelopeProcessingElement" /> class. </summary>
		// Token: 0x06000065 RID: 101 RVA: 0x00002D58 File Offset: 0x00000F58
		public SoapEnvelopeProcessingElement()
		{
			this.properties.Add(this.readTimeout);
			this.properties.Add(this.strict);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Configuration.SoapEnvelopeProcessingElement" /> class using the provided <see cref="T:System.Int32" /> value. </summary>
		/// <param name="readTimeout">The value of the timeout period.</param>
		// Token: 0x06000066 RID: 102 RVA: 0x00002DE3 File Offset: 0x00000FE3
		public SoapEnvelopeProcessingElement(int readTimeout)
			: this()
		{
			this.ReadTimeout = readTimeout;
		}

		/// <summary>Gets or sets the timeout period used to determine whether to terminate requests to mitigate against denial of service attacks.</summary>
		/// <param name="readTimeout">The time to wait before terminating requests to <see cref="M:System.Xml.XmlReader.Read" /> and <see cref="M:System.Xml.XmlReader.MoveToContent" />.</param>
		/// <param name="strict">Whether to throw an exception if the serializer encounters elements or attributes that were not in the original schema. For details, see the <see cref="P:System.Web.Services.Configuration.SoapEnvelopeProcessingElement.IsStrict" /> property.</param>
		// Token: 0x06000067 RID: 103 RVA: 0x00002DF2 File Offset: 0x00000FF2
		public SoapEnvelopeProcessingElement(int readTimeout, bool strict)
			: this()
		{
			this.ReadTimeout = readTimeout;
			this.IsStrict = strict;
		}

		/// <summary>Gets or sets the timeout period used to determine whether to terminate requests to mitigate against denial of service attacks.</summary>
		/// <returns>The time to wait before terminating requests to <see cref="M:System.Xml.XmlReader.Read" /> and <see cref="M:System.Xml.XmlReader.MoveToContent" />.</returns>
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00002E08 File Offset: 0x00001008
		// (set) Token: 0x06000069 RID: 105 RVA: 0x00002E1B File Offset: 0x0000101B
		[ConfigurationProperty("readTimeout", DefaultValue = 2147483647)]
		[TypeConverter(typeof(InfiniteIntConverter))]
		public int ReadTimeout
		{
			get
			{
				return (int)base[this.readTimeout];
			}
			set
			{
				base[this.readTimeout] = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether to throw an exception if the serializer encounters unexpected elements or attributes.</summary>
		/// <returns>
		///     <see langword="true" /> if the Web services serializer tries to detect unexpected elements or attributes; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00002E2F File Offset: 0x0000102F
		// (set) Token: 0x0600006B RID: 107 RVA: 0x00002E42 File Offset: 0x00001042
		[ConfigurationProperty("strict", DefaultValue = false)]
		public bool IsStrict
		{
			get
			{
				return (bool)base[this.strict];
			}
			set
			{
				base[this.strict] = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00002E56 File Offset: 0x00001056
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x04000202 RID: 514
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04000203 RID: 515
		private readonly ConfigurationProperty readTimeout = new ConfigurationProperty("readTimeout", typeof(int), int.MaxValue, new InfiniteIntConverter(), null, ConfigurationPropertyOptions.None);

		// Token: 0x04000204 RID: 516
		private readonly ConfigurationProperty strict = new ConfigurationProperty("strict", typeof(bool), false);
	}
}
