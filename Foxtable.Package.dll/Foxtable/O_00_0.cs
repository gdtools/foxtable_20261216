using System;
using System.Drawing;
using System.Windows.Forms;
using Neodynamic.WinControls.BarcodeProfessional;

namespace Foxtable
{
	// Token: 0x02000392 RID: 914
	internal class O_00_0 : BarcodeProfessional
	{
		// Token: 0x06003A9D RID: 15005 RVA: 0x001971BC File Offset: 0x001953BC
		public O_00_0()
		{
			base.BarcodeUnit = BarcodeUnit.Millimeter;
			base.BorderStyle = Border3DStyle.Adjust;
			base.BorderWidth = 0.0;
			base.Symbology = Symbology.Code39;
			base.Code = "123456";
			base.Width = 1;
			base.Height = 1;
			base.QuietZoneWidth = 2.0;
			base.QRCodeByteEncodingName = "gb2312";
			Margin barcodePadding = base.BarcodePadding;
			barcodePadding.Left = 0.5;
			barcodePadding.Right = 0.5;
			barcodePadding.Bottom = 0.5;
			barcodePadding.Top = 0.5;
			base.BarWidth = 0.2642;
			base.BarHeight = 5.08;
			base.BearerBarWidth = 1.27;
			base.AztecCodeModuleSize = 1.0592;
			base.DataMatrixModuleSize = 1.0592;
			base.EanUpcSupplementSeparation = 3.81;
			base.EanUpcSupplementTopMargin = 3.81;
			base.GuardBarHeight = 6.35;
			base.PharmacodeBarsSpacing = 1.0592;
			base.PharmacodeThickBarWidth = 1.5875;
			base.PharmacodeThinBarWidth = 0.5283;
			base.PlanetHeightShortBar = 5.0;
			base.PlanetHeightTallBar = 10.0;
			base.Postal4StateBarsSpacing = 0.795;
			base.Postal4StateTrackerBarHeight = 2.032;
			base.Postal4StateTrackerBarWidth = 0.5283;
			base.PostnetHeightShortBar = 5.0;
			base.PostnetHeightTallBar = 10.0;
			base.QRCodeModuleSize = 1.0592;
			base.TextForeColor = Color.Black;
			this.ForeColor = Color.Black;
		}

		// Token: 0x06003A9E RID: 15006 RVA: 0x001973A0 File Offset: 0x001955A0
		static O_00_0()
		{
			BarcodeProfessional.LicenseOwner = "Zhanjiang Huixun Software Co., Ltd-Ultimate Edition-Developer License";
			BarcodeProfessional.LicenseKey = "8C232EXH778ME8FD9E5KSRXUXFRVE74VZB5QU2TLU8WBZGAX3W8Q";
		}
	}
}
