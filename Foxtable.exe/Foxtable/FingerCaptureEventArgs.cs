using System;
using System.ComponentModel;
using System.Drawing;
using DPFP;
using DPFP.Capture;

namespace Foxtable
{
	// Token: 0x02000251 RID: 593
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class FingerCaptureEventArgs
	{
		// Token: 0x06001C5F RID: 7263 RVA: 0x000C5060 File Offset: 0x000C3260
		public FingerCaptureEventArgs(string A_0, Sample A_1)
		{
			this.o_____.Ooo_. = A_0;
			this.o_____.Ooo_. = A_1;
		}

		/// <summary>
		/// 字符型，返回捕获的指纹特征，用于和指纹模板进行比对
		/// </summary>
		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x06001C60 RID: 7264 RVA: 0x000C5076 File Offset: 0x000C3276
		public string Features
		{
			get
			{
				return this.o_____.Ooo_.;
			}
		}

		/// <summary>
		/// Image类型，返回捕获的指纹图片
		/// </summary>
		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x06001C61 RID: 7265 RVA: 0x000C5080 File Offset: 0x000C3280
		public Image Image
		{
			get
			{
				SampleConversion sampleConversion = new SampleConversion();
				Bitmap result = null;
				sampleConversion.ConvertToPicture(this.o_____.Ooo_., ref result);
				return result;
			}
		}

		/// <summary>
		/// 将捕获的指纹图片保存为一个文件
		/// </summary>
		/// <param name="fileName"></param>
		// Token: 0x06001C62 RID: 7266 RVA: 0x000C50A3 File Offset: 0x000C32A3
		public void SaveToFile(string fileName)
		{
			this.Image.Save(fileName, O00O0_oo_.O_._0o_Oo0.(fileName));
		}

		// Token: 0x04000C02 RID: 3074
		private string <<EMPTY_NAME>>;

		// Token: 0x04000C03 RID: 3075
		private Sample <<EMPTY_NAME>>;
	}
}
