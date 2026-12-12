using System;

namespace Telerik.Web.UI.Captcha
{
	/// <summary>
	/// Interface defining NoiseGenerator
	/// </summary>
	// Token: 0x020000F7 RID: 247
	internal interface INoiseGenerator
	{
		/// <summary>
		/// Returns the generated noise data as a Byte Array
		/// </summary>
		/// <param name="numberOfSamples">Defines the length of the generated noise.</param>
		/// <param name="bitsPerSample">Defines bit rate of the generated noise.</param>
		/// <param name="loudness">Defines the strength of the generated noise.</param>
		/// <returns></returns>
		// Token: 0x06000A7E RID: 2686
		byte[] GetNoiseData(int numberOfSamples, int bitsPerSample, byte loudness);
	}
}
