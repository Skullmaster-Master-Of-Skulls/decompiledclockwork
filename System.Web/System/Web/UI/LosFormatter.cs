using System;
using System.IO;
using System.Text;

namespace System.Web.UI
{
	/// <summary>Serializes the view state for a Web Forms page. This class cannot be inherited.</summary>
	// Token: 0x020002C1 RID: 705
	public sealed class LosFormatter
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.LosFormatter" /> class using default values.</summary>
		// Token: 0x06001FE5 RID: 8165 RVA: 0x00065648 File Offset: 0x00063848
		public LosFormatter()
			: this(false, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.LosFormatter" /> class using the specified enable flag and machine authentication code (MAC) key modifier.</summary>
		/// <param name="enableMac">
		///       <see langword="true" /> to enable view-state MAC; otherwise, <see langword="false" />. </param>
		/// <param name="macKeyModifier">The modifier for the MAC key. </param>
		// Token: 0x06001FE6 RID: 8166 RVA: 0x00065652 File Offset: 0x00063852
		public LosFormatter(bool enableMac, string macKeyModifier)
			: this(enableMac, LosFormatter.GetBytes(macKeyModifier))
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.LosFormatter" /> class using the specified enable flag and machine authentication code (MAC) key modifier.</summary>
		/// <param name="enableMac">
		///       <see langword="true" /> to enable view-state MAC; otherwise, <see langword="false" />.</param>
		/// <param name="macKeyModifier">The modifier for the MAC key.</param>
		// Token: 0x06001FE7 RID: 8167 RVA: 0x00065661 File Offset: 0x00063861
		public LosFormatter(bool enableMac, byte[] macKeyModifier)
		{
			this._enableMac = enableMac;
			if (enableMac)
			{
				this._formatter = new ObjectStateFormatter(macKeyModifier);
				return;
			}
			this._formatter = new ObjectStateFormatter();
		}

		// Token: 0x06001FE8 RID: 8168 RVA: 0x0006568B File Offset: 0x0006388B
		private static byte[] GetBytes(string s)
		{
			if (s != null && s.Length != 0)
			{
				return Encoding.Unicode.GetBytes(s);
			}
			return null;
		}

		/// <summary>Transforms the view-state value contained in a <see cref="T:System.IO.Stream" /> object to a limited object serialization (LOS)-formatted object.</summary>
		/// <param name="stream">A <see cref="T:System.IO.Stream" /> that contains the view-state value to transform. </param>
		/// <returns>A LOS-formatted object.</returns>
		// Token: 0x06001FE9 RID: 8169 RVA: 0x000656A8 File Offset: 0x000638A8
		public object Deserialize(Stream stream)
		{
			TextReader textReader = new StreamReader(stream);
			return this.Deserialize(textReader);
		}

		/// <summary>Transforms the view-state value contained in a <see cref="T:System.IO.TextReader" /> object to a limited object serialization (LOS)-formatted object.</summary>
		/// <param name="input">A <see cref="T:System.IO.TextReader" /> that contains the view-state value to transform. </param>
		/// <returns>A LOS-formatted object.</returns>
		// Token: 0x06001FEA RID: 8170 RVA: 0x000656C8 File Offset: 0x000638C8
		public object Deserialize(TextReader input)
		{
			char[] array = new char[128];
			int num = 0;
			int num2 = 24;
			int num3;
			do
			{
				num3 = input.Read(array, num, num2);
				num += num3;
				if (num > array.Length - num2)
				{
					char[] array2 = new char[array.Length * 2];
					Array.Copy(array, array2, array.Length);
					array = array2;
				}
			}
			while (num3 == num2);
			return this.Deserialize(new string(array, 0, num));
		}

		/// <summary>Transforms the specified view-state value to a limited object serialization (LOS)-formatted object.</summary>
		/// <param name="input">The view-state value to transform. </param>
		/// <returns>A LOS-formatted object.</returns>
		/// <exception cref="T:System.Web.HttpException">The view state is invalid. </exception>
		// Token: 0x06001FEB RID: 8171 RVA: 0x00065729 File Offset: 0x00063929
		public object Deserialize(string input)
		{
			return this._formatter.Deserialize(input);
		}

		/// <summary>Transforms a limited object serialization (LOS)-formatted object into a view-state value and places the results into a <see cref="T:System.IO.Stream" /> object.</summary>
		/// <param name="stream">The <see cref="T:System.IO.Stream" /> to receive the transformed value. </param>
		/// <param name="value">The LOS-formatted object to transform into a view-state value. </param>
		// Token: 0x06001FEC RID: 8172 RVA: 0x00065738 File Offset: 0x00063938
		public void Serialize(Stream stream, object value)
		{
			TextWriter textWriter = new StreamWriter(stream);
			this.SerializeInternal(textWriter, value);
			textWriter.Flush();
		}

		/// <summary>Transforms a limited object serialization (LOS)-formatted object into a view-state value and places the results into a <see cref="T:System.IO.TextWriter" /> object.</summary>
		/// <param name="output">The <see cref="T:System.IO.TextWriter" /> to receive the transformed value. </param>
		/// <param name="value">The LOS-formatted object to transform into a view-state value. </param>
		// Token: 0x06001FED RID: 8173 RVA: 0x0006575A File Offset: 0x0006395A
		public void Serialize(TextWriter output, object value)
		{
			this.SerializeInternal(output, value);
		}

		// Token: 0x06001FEE RID: 8174 RVA: 0x00065764 File Offset: 0x00063964
		private void SerializeInternal(TextWriter output, object value)
		{
			string text = this._formatter.Serialize(value);
			output.Write(text);
		}

		// Token: 0x04001ABA RID: 6842
		private const int InitialBufferSize = 24;

		// Token: 0x04001ABB RID: 6843
		private ObjectStateFormatter _formatter;

		// Token: 0x04001ABC RID: 6844
		private bool _enableMac;
	}
}
