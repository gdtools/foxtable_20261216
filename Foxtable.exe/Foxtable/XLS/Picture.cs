using System;
using System.Drawing;
using C1.C1Excel;

namespace Foxtable.XLS
{
	// Token: 0x020004F5 RID: 1269
	public class Picture
	{
		// Token: 0x06005322 RID: 21282 RVA: 0x00255E80 File Offset: 0x00254080
		public Picture(Image A_0, int A_1, int A_2, int A_3, int A_4)
		{
			A_1 = C1XLBook.PixelsToTwips((double)A_1);
			A_2 = C1XLBook.PixelsToTwips((double)A_2);
			A_3 = C1XLBook.PixelsToTwips((double)A_3);
			A_4 = C1XLBook.PixelsToTwips((double)A_4);
			this.OoO._0_O. = new XLPictureShape(A_0, A_1, A_2, A_3, A_4);
		}

		// Token: 0x06005323 RID: 21283 RVA: 0x00255EC0 File Offset: 0x002540C0
		public Picture(Image A_0)
		{
			this.OoO._0_O. = new XLPictureShape(A_0);
		}

		// Token: 0x06005324 RID: 21284 RVA: 0x00255ED4 File Offset: 0x002540D4
		public Picture(Image A_0, int A_1, int A_2)
		{
			A_1 = C1XLBook.PixelsToTwips((double)A_1);
			A_2 = C1XLBook.PixelsToTwips((double)A_2);
			this.OoO._0_O. = new XLPictureShape(A_0, A_1, A_2);
		}

		// Token: 0x04002295 RID: 8853
		internal XLPictureShape <<EMPTY_NAME>>;
	}
}
