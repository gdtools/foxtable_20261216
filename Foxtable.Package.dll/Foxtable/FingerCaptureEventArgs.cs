using System;
using System.ComponentModel;
using System.Drawing;
using DPFP;
using DPFP.Capture;

namespace Foxtable
{
	// Token: 0x02000244 RID: 580
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class FingerCaptureEventArgs
	{
		// Token: 0x06001B10 RID: 6928 RVA: 0x000ACC38 File Offset: 0x000AAE38
		public FingerCaptureEventArgs(string A_0, Sample A_1)
		{
			this.o_____.Ooo_. = A_0;
			this.o_____.Ooo_. = A_1;
		}

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x06001B11 RID: 6929 RVA: 0x000ACC4E File Offset: 0x000AAE4E
		public string Features
		{
			get
			{
				return this.o_____.Ooo_.;
			}
		}

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x06001B12 RID: 6930 RVA: 0x000ACC58 File Offset: 0x000AAE58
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

		// Token: 0x06001B13 RID: 6931 RVA: 0x000ACC7B File Offset: 0x000AAE7B
		public void SaveToFile(string fileName)
		{
			this.Image.Save(fileName, O00O0_oo_.O_._0o_Oo0.(fileName));
		}

		// Token: 0x04000B75 RID: 2933
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B76 RID: 2934
		private Sample <<EMPTY_NAME>>;
	}
}
