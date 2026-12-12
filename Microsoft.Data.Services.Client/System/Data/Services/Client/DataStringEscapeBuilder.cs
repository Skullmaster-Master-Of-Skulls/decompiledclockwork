using System;
using System.Text;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Take a URI string and escape the data portion of it
	/// </summary>
	// Token: 0x0200001C RID: 28
	internal class DataStringEscapeBuilder
	{
		/// <summary>
		/// constructor
		/// </summary>
		/// <param name="dataString">The string to be escaped.</param>
		// Token: 0x0600009F RID: 159 RVA: 0x0000427C File Offset: 0x0000247C
		private DataStringEscapeBuilder(string dataString)
		{
			this.input = dataString;
		}

		/// <summary>
		/// Escape a URI string's data string portion
		/// </summary>
		/// <param name="input">The input string</param>
		/// <returns>The escaped string</returns>
		// Token: 0x060000A0 RID: 160 RVA: 0x00004298 File Offset: 0x00002498
		internal static string EscapeDataString(string input)
		{
			DataStringEscapeBuilder dataStringEscapeBuilder = new DataStringEscapeBuilder(input);
			return dataStringEscapeBuilder.Build();
		}

		/// <summary>
		/// Build a new escaped string
		/// </summary>
		/// <returns>The escaped string</returns>
		// Token: 0x060000A1 RID: 161 RVA: 0x000042B4 File Offset: 0x000024B4
		private string Build()
		{
			this.index = 0;
			while (this.index < this.input.Length)
			{
				char c = this.input[this.index];
				if (c == '\'' || c == '"')
				{
					this.ReadQuotedString(c);
				}
				else if ("+".IndexOf(c) >= 0)
				{
					this.output.Append(Uri.EscapeDataString(c.ToString()));
				}
				else
				{
					this.output.Append(c);
				}
				this.index++;
			}
			return this.output.ToString();
		}

		/// <summary>
		/// Read quoted string
		/// </summary>
		/// <param name="quoteStart">The character that started the quote</param>
		// Token: 0x060000A2 RID: 162 RVA: 0x00004350 File Offset: 0x00002550
		private void ReadQuotedString(char quoteStart)
		{
			if (this.quotedDataBuilder == null)
			{
				this.quotedDataBuilder = new StringBuilder();
			}
			this.output.Append(quoteStart);
			while (++this.index < this.input.Length)
			{
				if (this.input[this.index] == quoteStart)
				{
					this.output.Append(Uri.EscapeDataString(this.quotedDataBuilder.ToString()));
					this.output.Append(quoteStart);
					this.quotedDataBuilder.Clear();
					break;
				}
				this.quotedDataBuilder.Append(this.input[this.index]);
			}
			if (this.quotedDataBuilder.Length > 0)
			{
				this.output.Append(Uri.EscapeDataString(this.quotedDataBuilder.ToString()));
				this.quotedDataBuilder.Clear();
			}
		}

		/// <summary>
		/// Sensitive characters that we should always skip
		/// This should be the set of Http control characters intersecting with 
		/// the set of characters OData literal format allows outside of strings
		/// (In V3: only +, as used in double literals ex. 3E+8)
		/// </summary>
		// Token: 0x0400017C RID: 380
		private const string SensitiveCharacters = "+";

		/// <summary>
		/// input string
		/// </summary>
		// Token: 0x0400017D RID: 381
		private readonly string input;

		/// <summary>
		/// output string
		/// </summary>
		// Token: 0x0400017E RID: 382
		private readonly StringBuilder output = new StringBuilder();

		/// <summary>
		/// the current index
		/// </summary>
		// Token: 0x0400017F RID: 383
		private int index;

		/// <summary>
		/// current quoted data string
		/// </summary>
		// Token: 0x04000180 RID: 384
		private StringBuilder quotedDataBuilder;
	}
}
