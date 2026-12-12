using System;
using System.Drawing;
using System.Text;

namespace Telerik.Charting
{
	/// <summary>
	/// Helper class for a text wrapping feature. Represents the text to wrap
	/// </summary>
	// Token: 0x0200171B RID: 5915
	internal class ChartText
	{
		/// <summary>
		/// Word separator
		/// </summary>
		// Token: 0x170045FE RID: 17918
		// (get) Token: 0x0600E5CD RID: 58829 RVA: 0x00330678 File Offset: 0x0032E878
		internal ChartWord Space
		{
			get
			{
				return this.space;
			}
		}

		/// <summary>
		/// Height of text
		/// </summary>
		// Token: 0x170045FF RID: 17919
		// (get) Token: 0x0600E5CE RID: 58830 RVA: 0x00330680 File Offset: 0x0032E880
		internal float Height
		{
			get
			{
				ChartString first = this.strings.First;
				if (first != null)
				{
					return first.Height * (float)this.strings.Count;
				}
				return 0f;
			}
		}

		/// <summary>
		/// Width of text
		/// </summary>
		// Token: 0x17004600 RID: 17920
		// (get) Token: 0x0600E5CF RID: 58831 RVA: 0x003306B5 File Offset: 0x0032E8B5
		internal float Width
		{
			get
			{
				return this.GetStringWithMaxWidth().Width;
			}
		}

		/// <summary>
		/// Used to make decision for breaking text into lines
		/// </summary>
		// Token: 0x17004601 RID: 17921
		// (get) Token: 0x0600E5D0 RID: 58832 RVA: 0x003306C2 File Offset: 0x0032E8C2
		internal float Factor
		{
			get
			{
				if (this.Height == 0f)
				{
					return 0f;
				}
				return this.Width / this.Height;
			}
		}

		/// <summary>
		/// Create new instance of the class.
		/// </summary>
		// Token: 0x0600E5D1 RID: 58833 RVA: 0x003306E4 File Offset: 0x0032E8E4
		private ChartText()
		{
			this.space = new ChartWord(" ", 0f);
			this.strings = new ChartStringCollection(this);
		}

		/// <summary>
		/// Create new instance of the class.
		/// </summary>
		/// <param name="text">Text</param>
		/// <param name="font">Font of text</param>
		/// <param name="graphics">Graphics object for measuring string</param>
		// Token: 0x0600E5D2 RID: 58834 RVA: 0x00330710 File Offset: 0x0032E910
		internal ChartText(string text, Font font, ChartGraphics graphics)
			: this()
		{
			text = ChartText.DropLineBreaks(text);
			ChartString chartString = new ChartString(graphics.MeasureString(text, font).Height);
			this.strings.Add(chartString);
			string[] array = text.Split(new char[] { ' ' });
			foreach (string text2 in array)
			{
				SizeF sizeF = graphics.MeasureString(text2, font);
				chartString.Words.Add(new ChartWord(text2, sizeF.Width));
			}
			this.space = new ChartWord(" ", graphics.MeasureString(" ", font).Width);
			chartString.WidthCalculate();
			this.text = text;
			this.font = font;
			this.graphics = graphics;
		}

		/// <summary>
		/// Breaks text into lines
		/// </summary>
		/// <param name="factor">Used to make decision for breaking</param>
		/// <param name="context">Determines which of parameters(height, width) is fixed</param>
		// Token: 0x0600E5D3 RID: 58835 RVA: 0x003307E4 File Offset: 0x0032E9E4
		internal void Distibute(float factor, WrapContext context)
		{
			switch (context.Type)
			{
			case WrapType.FixedWidth:
			case WrapType.FixedBoth:
				this.text = this.FixedWidthDistibution(context.ContainerWidth);
				return;
			case WrapType.FixedHeight:
			{
				this.text = string.Empty;
				ChartString first = this.strings.First;
				if (first != null)
				{
					this.FixedHeightDistibution(factor, (int)Math.Round((double)(context.ContainerHeight / first.Height)));
				}
				else
				{
					this.FixedHeightDistibution(factor, 1);
				}
				this.text = this.ToString();
				return;
			}
			default:
				this.Distibute(factor, context.ContainerWidth);
				return;
			}
		}

		/// <summary>
		/// Breaks text into lines
		/// </summary>
		/// <param name="factor">Used to make decision for breaking</param>
		/// <param name="needWidth">Fixed width of text</param>
		// Token: 0x0600E5D4 RID: 58836 RVA: 0x0033087C File Offset: 0x0032EA7C
		internal void Distibute(float factor, float needWidth)
		{
			float num = float.MaxValue;
			if (needWidth > 0f)
			{
				float num2 = (float)Math.Ceiling((double)(this.Width / needWidth));
				float num3 = num2 * this.Height;
				num = needWidth / num3;
			}
			if (factor < num)
			{
				this.Distibute(factor);
				return;
			}
			this.text = this.FixedWidthDistibution(needWidth);
		}

		/// <summary>
		///  Breaks text into lines
		/// </summary>
		/// <param name="factor">Used to make decision for breaking</param>
		// Token: 0x0600E5D5 RID: 58837 RVA: 0x003308CD File Offset: 0x0032EACD
		internal void Distibute(float factor)
		{
			this.text = string.Empty;
			this.FixedProportionDistibution(factor);
			this.text = this.ToString();
		}

		/// <summary>
		/// String representation
		/// </summary>
		/// <returns>String representation</returns>
		// Token: 0x0600E5D6 RID: 58838 RVA: 0x003308F0 File Offset: 0x0032EAF0
		public override string ToString()
		{
			if (!string.IsNullOrEmpty(this.text))
			{
				return this.text;
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < this.strings.Count - 1; i++)
			{
				ChartString chartString = this.strings[i];
				string text = chartString.ToString();
				if (!string.IsNullOrEmpty(text))
				{
					stringBuilder.AppendLine(chartString.ToString());
				}
			}
			stringBuilder.Append(this.strings[this.strings.Count - 1].ToString());
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Breaks text into lines with fixed proportions
		/// </summary>
		/// <param name="factor">Factor(Height-Width proportion) to make decision</param>
		// Token: 0x0600E5D7 RID: 58839 RVA: 0x00330984 File Offset: 0x0032EB84
		private void FixedProportionDistibution(float factor)
		{
			ChartText chartText = this.Clone();
			for (float num = this.Factor; num > factor; num = this.Factor)
			{
				if (num < chartText.Factor)
				{
					chartText = this.Clone();
				}
				ChartString stringWithMaxWidth = this.GetStringWithMaxWidth();
				if (stringWithMaxWidth == null)
				{
					return;
				}
				stringWithMaxWidth.MoveLastWordToNextString();
			}
			if (Math.Abs(this.Factor - factor) > Math.Abs(chartText.Factor - factor))
			{
				this.strings = chartText.strings;
				this.strings.Parent = this;
			}
		}

		/// <summary>
		/// Breaks text into lines with fixed Height
		/// </summary>
		/// <param name="factor">Factor(Height-Width proportion) to make decision</param>
		/// <param name="maxStringsCount">Max Strings Count</param>
		// Token: 0x0600E5D8 RID: 58840 RVA: 0x00330A04 File Offset: 0x0032EC04
		private void FixedHeightDistibution(float factor, int maxStringsCount)
		{
			ChartText chartText = this.Clone();
			float num = this.Factor;
			bool flag = true;
			while (num > factor)
			{
				if (num < chartText.Factor)
				{
					chartText = this.Clone();
				}
				this.Clone();
				ChartString stringWithMaxWidth = this.GetStringWithMaxWidth();
				if (stringWithMaxWidth == null)
				{
					return;
				}
				stringWithMaxWidth.MoveLastWordToNextString();
				if (this.strings.Count > maxStringsCount)
				{
					this.strings = chartText.strings;
					this.strings.Parent = this;
					flag = false;
					break;
				}
				num = this.Factor;
			}
			if (Math.Abs(this.Factor - factor) > Math.Abs(chartText.Factor - factor) && flag)
			{
				this.strings = chartText.strings;
				this.strings.Parent = this;
			}
		}

		/// <summary>
		/// Breaks text into lines with fixed width
		/// </summary>
		/// <param name="width">Fixed width</param>
		/// <returns></returns>
		// Token: 0x0600E5D9 RID: 58841 RVA: 0x00330AB8 File Offset: 0x0032ECB8
		private string FixedWidthDistibution(float width)
		{
			string[] array = this.text.Split(new char[] { ' ' });
			string text = "";
			string text2 = "";
			foreach (string text3 in array)
			{
				if (this.graphics.MeasureString(text3, this.font).Width > width)
				{
					if (!string.IsNullOrEmpty(text))
					{
						text += "\n";
						text2 = "";
					}
					char[] array3 = text3.ToCharArray();
					foreach (char c in array3)
					{
						text = this.AddString(text, c.ToString(), text2, width);
						text2 = "";
					}
					text2 = " ";
				}
				else
				{
					text = this.AddString(text, text3, text2, width);
					text2 = " ";
				}
			}
			return text;
		}

		/// <summary>
		/// Add new string to text of fixed width
		/// </summary>
		/// <param name="baseString">Inner text</param>
		/// <param name="str">String should be added</param>
		/// <param name="space">Separator between text and new string</param>
		/// <param name="width">Fixed width</param>
		/// <returns></returns>
		// Token: 0x0600E5DA RID: 58842 RVA: 0x00330BA0 File Offset: 0x0032EDA0
		private string AddString(string baseString, string str, string space, float width)
		{
			StringBuilder stringBuilder = new StringBuilder(baseString);
			stringBuilder.Append(space);
			stringBuilder.Append(str);
			string text = stringBuilder.ToString();
			stringBuilder = new StringBuilder(baseString);
			if (this.graphics.MeasureString(text, this.font).Width > width)
			{
				stringBuilder.Append("\n");
				stringBuilder.Append(str);
				baseString = stringBuilder.ToString();
			}
			else
			{
				stringBuilder.Append(space);
				stringBuilder.Append(str);
				baseString = stringBuilder.ToString();
			}
			return baseString;
		}

		/// <summary>
		/// Gets the longest string 
		/// </summary>
		/// <returns>The longest string </returns>
		// Token: 0x0600E5DB RID: 58843 RVA: 0x00330C28 File Offset: 0x0032EE28
		private ChartString GetStringWithMaxWidth()
		{
			if (this.strings.Count <= 0)
			{
				return null;
			}
			ChartString chartString = this.strings[0];
			float num = chartString.Width;
			for (int i = 1; i < this.strings.Count; i++)
			{
				float width = this.strings[i].Width;
				if (num < width)
				{
					num = width;
					chartString = this.strings[i];
				}
			}
			return chartString;
		}

		/// <summary>
		/// Clone this object
		/// </summary>
		/// <returns>New instance of ChartText class with the same fields as this object</returns>
		// Token: 0x0600E5DC RID: 58844 RVA: 0x00330C98 File Offset: 0x0032EE98
		private ChartText Clone()
		{
			ChartText chartText = (ChartText)base.MemberwiseClone();
			chartText.strings = this.strings.Clone();
			chartText.strings.Parent = chartText;
			return chartText;
		}

		/// <summary>
		/// Concat lines to one text
		/// </summary>
		/// <param name="text">Inner text</param>
		/// <returns>Text without new lines delimiters</returns>
		// Token: 0x0600E5DD RID: 58845 RVA: 0x00330CD0 File Offset: 0x0032EED0
		private static string DropLineBreaks(string text)
		{
			text.Trim();
			string[] array = text.Split(new char[] { '\n', '\r' });
			StringBuilder stringBuilder = new StringBuilder();
			string text2 = " ";
			for (int i = 0; i < array.Length - 1; i++)
			{
				if (array[i].Length > 0)
				{
					stringBuilder.Append(array[i]);
					stringBuilder.Append(text2);
				}
			}
			if (array[array.Length - 1].Length > 0)
			{
				stringBuilder.Append(array[array.Length - 1]);
			}
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Word separator
		/// </summary>
		// Token: 0x04004219 RID: 16921
		private ChartWord space;

		/// <summary>
		/// Text divided into strings
		/// </summary>
		// Token: 0x0400421A RID: 16922
		private ChartStringCollection strings;

		/// <summary>
		/// Inner text
		/// </summary>
		// Token: 0x0400421B RID: 16923
		private string text;

		/// <summary>
		/// Font of text
		/// </summary>
		// Token: 0x0400421C RID: 16924
		private Font font;

		/// <summary>
		/// Used for measuring text
		/// </summary>
		// Token: 0x0400421D RID: 16925
		private ChartGraphics graphics;
	}
}
