using System;
using System.IO;
using System.Reflection;
using System.Text;

namespace System.Web.Services.Protocols
{
	/// <summary>Provides URL encoding functionality for writers of out-going request parameters for Web service clients implemented using HTTP but without SOAP.</summary>
	// Token: 0x02000120 RID: 288
	public abstract class UrlEncodedParameterWriter : MimeParameterWriter
	{
		/// <summary>Gets or sets the encoding used to write parameters to the HTTP request.</summary>
		/// <returns>The encoding used to write parameters to the HTTP request.</returns>
		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x060009D0 RID: 2512 RVA: 0x00044228 File Offset: 0x00042428
		// (set) Token: 0x060009D1 RID: 2513 RVA: 0x00044230 File Offset: 0x00042430
		public override Encoding RequestEncoding
		{
			get
			{
				return this.encoding;
			}
			set
			{
				this.encoding = value;
			}
		}

		/// <summary>Returns an initializer for the specified method.</summary>
		/// <param name="methodInfo">A <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" /> that specifies the Web method for which the initializer is obtained.</param>
		/// <returns>An <see cref="T:System.Object" /> that contains the initializer for the specified method.</returns>
		// Token: 0x060009D2 RID: 2514 RVA: 0x00044239 File Offset: 0x00042439
		public override object GetInitializer(LogicalMethodInfo methodInfo)
		{
			if (!ValueCollectionParameterReader.IsSupported(methodInfo))
			{
				return null;
			}
			return methodInfo.InParameters;
		}

		/// <summary>Initializes an instance.</summary>
		/// <param name="initializer">A <see cref="T:System.Reflection.ParameterInfo" /> array obtained through the <see cref="P:System.Web.Services.Protocols.LogicalMethodInfo.InParameters" /> property of the <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" /> class.</param>
		// Token: 0x060009D3 RID: 2515 RVA: 0x0004424B File Offset: 0x0004244B
		public override void Initialize(object initializer)
		{
			this.paramInfos = (ParameterInfo[])initializer;
		}

		/// <summary>Encodes all the parameter values for a Web method and writes them to the specified writer.</summary>
		/// <param name="writer">A <see cref="T:System.IO.TextWriter" /> object that does the writing to the HTTP request.</param>
		/// <param name="values">The Web method parameter values.</param>
		// Token: 0x060009D4 RID: 2516 RVA: 0x0004425C File Offset: 0x0004245C
		protected void Encode(TextWriter writer, object[] values)
		{
			this.numberEncoded = 0;
			for (int i = 0; i < this.paramInfos.Length; i++)
			{
				ParameterInfo parameterInfo = this.paramInfos[i];
				if (parameterInfo.ParameterType.IsArray)
				{
					Array array = (Array)values[i];
					for (int j = 0; j < array.Length; j++)
					{
						this.Encode(writer, parameterInfo.Name, array.GetValue(j));
					}
				}
				else
				{
					this.Encode(writer, parameterInfo.Name, values[i]);
				}
			}
		}

		/// <summary>Encodes a specified parameter value and writes it to the specified writer.</summary>
		/// <param name="writer">A <see cref="T:System.IO.TextWriter" /> object that does the writing to the HTTP request.</param>
		/// <param name="name">The name of the parameter that will be encoded.</param>
		/// <param name="value">The value of the parameter that will be encoded.</param>
		// Token: 0x060009D5 RID: 2517 RVA: 0x000442DC File Offset: 0x000424DC
		protected void Encode(TextWriter writer, string name, object value)
		{
			if (this.numberEncoded > 0)
			{
				writer.Write('&');
			}
			writer.Write(this.UrlEncode(name));
			writer.Write('=');
			writer.Write(this.UrlEncode(ScalarFormatter.ToString(value)));
			this.numberEncoded++;
		}

		// Token: 0x060009D6 RID: 2518 RVA: 0x0004432F File Offset: 0x0004252F
		private string UrlEncode(string value)
		{
			if (this.encoding != null)
			{
				return UrlEncoder.UrlEscapeString(value, this.encoding);
			}
			return UrlEncoder.UrlEscapeStringUnicode(value);
		}

		// Token: 0x040005EC RID: 1516
		private ParameterInfo[] paramInfos;

		// Token: 0x040005ED RID: 1517
		private int numberEncoded;

		// Token: 0x040005EE RID: 1518
		private Encoding encoding;
	}
}
