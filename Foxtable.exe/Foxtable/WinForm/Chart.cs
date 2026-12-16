using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using C1.Win.C1Chart;
using Foxtable.My;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x020003BA RID: 954
	[ComVisible(true)]
	public class Chart : Control
	{
		// Token: 0x17000CE6 RID: 3302
		// (get) Token: 0x06003DCD RID: 15821 RVA: 0x001BF95D File Offset: 0x001BDB5D
		// (set) Token: 0x06003DCE RID: 15822 RVA: 0x001BF965 File Offset: 0x001BDB65
		protected virtual C1Chart C1Chart { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x06003DCF RID: 15823 RVA: 0x001BF970 File Offset: 0x001BDB70
		internal void <<EMPTY_NAME>>()
		{
			this.C1Chart.ToolTip.Enabled = true;
			this.C1Chart.ChartArea.AxisX.AnnoFormat = FormatEnum.NumericManual;
			this.C1Chart.ChartArea.AxisY.AnnoFormat = FormatEnum.NumericManual;
			this.C1Chart.ChartArea.AxisY2.AnnoFormat = FormatEnum.NumericManual;
			this.C1Chart.ChartArea.Style.BackColor = Color.White;
			this.C1Chart.Style.Border.Color = SystemColors.ControlDark;
			this.C1Chart.Style.Border.Thickness = 1;
			this.C1Chart.Style.Border.BorderStyle = BorderStyleEnum.Solid;
			this.C1Chart.ChartArea.Style.Border.BorderStyle = BorderStyleEnum.Solid;
			this.C1Chart.ChartArea.Style.Border.Rounding.All = 10;
			this.C1Chart.ChartArea.Style.Border.Thickness = 1;
			this.C1Chart.ChartArea.Style.Border.Color = SystemColors.ControlDarkDark;
			this.C1Chart.Header.Visible = false;
			this.C1Chart.Footer.Visible = false;
			this.C1Chart.ChartArea.AxisX.GridMajor.Visible = true;
			this.C1Chart.ChartArea.AxisX.ForeColor = SystemColors.ControlDarkDark;
			this.C1Chart.ChartArea.AxisY.GridMajor.Visible = true;
			this.C1Chart.ChartArea.AxisY.ForeColor = SystemColors.ControlDarkDark;
			this.C1Chart.ChartArea.AxisY2.GridMajor.Visible = true;
			this.C1Chart.ChartArea.AxisY2.ForeColor = SystemColors.ControlDarkDark;
			this.C1Chart.ColorGeneration = ColorGeneration.Median;
			this.C1Chart.UseAntiAliasedGraphics = true;
			this.C1Chart.UseDoubleBuffer = true;
			this.C1Chart.ChartGroups[0].Radar.Filled = true;
			this.C1Chart.ChartGroups[1].Radar.Filled = true;
		}

		// Token: 0x06003DD0 RID: 15824 RVA: 0x001BFBC4 File Offset: 0x001BDDC4
		public Chart(C1Chart A_0) : base(A_0, ControlTypeEnum.Chart)
		{
			this.C1Chart = A_0;
			this.OO0__O.o0. = new ChartAxis(this.C1Chart.ChartArea.AxisX);
			this.o0O0oo0OO0.O. = new ChartAxis(this.C1Chart.ChartArea.AxisY);
			this.Oo_00.0_. = new ChartAxis(this.C1Chart.ChartArea.AxisY2);
			this.o0o0_.___Ooo. = new ChartSerialCollection(this.C1Chart.ChartGroups[0].ChartData.SeriesList, this.C1Chart);
			this.o0_O_.o. = new ChartSerialCollection(this.C1Chart.ChartGroups[1].ChartData.SeriesList, this.C1Chart);
		}

		// Token: 0x17000CE7 RID: 3303
		// (get) Token: 0x06003DD1 RID: 15825 RVA: 0x001BFC8A File Offset: 0x001BDE8A
		// (set) Token: 0x06003DD2 RID: 15826 RVA: 0x001BFC94 File Offset: 0x001BDE94
		[o_00__("0967")]
		public string DataSource
		{
			get
			{
				return this.OO0__O.o0.;
			}
			set
			{
				if (Operators.CompareString(value, "", true) == 0)
				{
					this.OO0__O.o0. = "";
					this.C1Chart.DataSource = "";
					return;
				}
				if (O00O0_oo_.o0._OO.().Tables.Contains(value))
				{
					DataView dataSource = new DataView(O00O0_oo_.o0._OO.().Tables[value], this.DataFilter, "", DataViewRowState.CurrentRows);
					this.C1Chart.DataSource = dataSource;
				}
			}
		}

		// Token: 0x17000CE8 RID: 3304
		// (get) Token: 0x06003DD3 RID: 15827 RVA: 0x001BFD0C File Offset: 0x001BDF0C
		// (set) Token: 0x06003DD4 RID: 15828 RVA: 0x001BFD6C File Offset: 0x001BDF6C
		[o_00__("0967")]
		public DataTable DataTable
		{
			get
			{
				DataTable result;
				if (this.OO0__O.o0. != null)
				{
					result = this.OO0__O.o0.;
				}
				else if (Operators.CompareString(this.DataSource, "", true) > 0)
				{
					if (OO_00oOO.DataTables.Contains(this.DataSource))
					{
						result = OO_00oOO.DataTables[this.DataSource];
					}
					else
					{
						result = null;
					}
				}
				else
				{
					result = null;
				}
				return result;
			}
			set
			{
				this.OO0__O.o0. = value;
				DataView dataSource = new DataView(value.BaseTable, this.DataFilter, "", DataViewRowState.CurrentRows);
				this.C1Chart.DataSource = dataSource;
			}
		}

		// Token: 0x17000CE9 RID: 3305
		// (get) Token: 0x06003DD5 RID: 15829 RVA: 0x001BFDA5 File Offset: 0x001BDFA5
		// (set) Token: 0x06003DD6 RID: 15830 RVA: 0x001BFDAD File Offset: 0x001BDFAD
		[o_00__("0967")]
		public string DataFilter
		{
			get
			{
				return this.o0O0oo0OO0.O.;
			}
			set
			{
				this.o0O0oo0OO0.O. = value;
				if (this.C1Chart.DataSource != null)
				{
					((DataView)this.C1Chart.DataSource).RowFilter = value;
				}
			}
		}

		// Token: 0x17000CEA RID: 3306
		// (get) Token: 0x06003DD7 RID: 15831 RVA: 0x001BFDD9 File Offset: 0x001BDFD9
		// (set) Token: 0x06003DD8 RID: 15832 RVA: 0x001BFDF1 File Offset: 0x001BDFF1
		public bool VisualEffect
		{
			get
			{
				return this.C1Chart.VisualEffects[0].Enabled;
			}
			set
			{
				this.C1Chart.VisualEffects[0].Enabled = value;
			}
		}

		// Token: 0x17000CEB RID: 3307
		// (get) Token: 0x06003DD9 RID: 15833 RVA: 0x001BFE0A File Offset: 0x001BE00A
		public ChartAxis AxisX
		{
			get
			{
				return this.OO0__O.o0.;
			}
		}

		// Token: 0x17000CEC RID: 3308
		// (get) Token: 0x06003DDA RID: 15834 RVA: 0x001BFE12 File Offset: 0x001BE012
		public ChartAxis AxisY
		{
			get
			{
				return this.o0O0oo0OO0.O.;
			}
		}

		// Token: 0x17000CED RID: 3309
		// (get) Token: 0x06003DDB RID: 15835 RVA: 0x001BFE1A File Offset: 0x001BE01A
		public ChartAxis AxisY2
		{
			get
			{
				return this.Oo_00.0_.;
			}
		}

		// Token: 0x17000CEE RID: 3310
		// (get) Token: 0x06003DDC RID: 15836 RVA: 0x001BFE22 File Offset: 0x001BE022
		// (set) Token: 0x06003DDD RID: 15837 RVA: 0x001BFE34 File Offset: 0x001BE034
		[o_00__("0987")]
		public bool InVerted
		{
			get
			{
				return this.C1Chart.ChartArea.Inverted;
			}
			set
			{
				this.C1Chart.ChartArea.Inverted = value;
			}
		}

		// Token: 0x17000CEF RID: 3311
		// (get) Token: 0x06003DDE RID: 15838 RVA: 0x001BFE47 File Offset: 0x001BE047
		[o_00__("0999")]
		public ChartSerialCollection SeriesList
		{
			get
			{
				return this.o0o0_.___Ooo.;
			}
		}

		// Token: 0x17000CF0 RID: 3312
		// (get) Token: 0x06003DDF RID: 15839 RVA: 0x001BFE4F File Offset: 0x001BE04F
		[o_00__("1005")]
		public ChartSerialCollection SeriesList2
		{
			get
			{
				return this.o0_O_.o.;
			}
		}

		// Token: 0x17000CF1 RID: 3313
		// (get) Token: 0x06003DE0 RID: 15840 RVA: 0x001BFE57 File Offset: 0x001BE057
		// (set) Token: 0x06003DE1 RID: 15841 RVA: 0x001BFE6F File Offset: 0x001BE06F
		[o_00__("0988")]
		public bool Stacked
		{
			get
			{
				return this.C1Chart.ChartGroups[0].Stacked;
			}
			set
			{
				this.C1Chart.ChartGroups[0].Stacked = value;
			}
		}

		// Token: 0x17000CF2 RID: 3314
		// (get) Token: 0x06003DE2 RID: 15842 RVA: 0x001BFE88 File Offset: 0x001BE088
		// (set) Token: 0x06003DE3 RID: 15843 RVA: 0x001BFEA0 File Offset: 0x001BE0A0
		[o_00__("0988")]
		public bool Is100Percent
		{
			get
			{
				return this.C1Chart.ChartGroups[0].Is100Percent;
			}
			set
			{
				this.C1Chart.ChartGroups[0].Is100Percent = value;
			}
		}

		// Token: 0x17000CF3 RID: 3315
		// (get) Token: 0x06003DE4 RID: 15844 RVA: 0x001BFEB9 File Offset: 0x001BE0B9
		// (set) Token: 0x06003DE5 RID: 15845 RVA: 0x001BFED6 File Offset: 0x001BE0D6
		[o_00__("0988")]
		public bool BarLines
		{
			get
			{
				return this.C1Chart.ChartGroups[0].Bar.BarLines;
			}
			set
			{
				this.C1Chart.ChartGroups[0].Bar.BarLines = value;
			}
		}

		// Token: 0x17000CF4 RID: 3316
		// (get) Token: 0x06003DE6 RID: 15846 RVA: 0x001BFEF4 File Offset: 0x001BE0F4
		// (set) Token: 0x06003DE7 RID: 15847 RVA: 0x001BFF11 File Offset: 0x001BE111
		[o_00__("1004")]
		public bool BarLines2
		{
			get
			{
				return this.C1Chart.ChartGroups[1].Bar.BarLines;
			}
			set
			{
				this.C1Chart.ChartGroups[1].Bar.BarLines = value;
			}
		}

		// Token: 0x17000CF5 RID: 3317
		// (get) Token: 0x06003DE8 RID: 15848 RVA: 0x001BFF2F File Offset: 0x001BE12F
		// (set) Token: 0x06003DE9 RID: 15849 RVA: 0x001BFF47 File Offset: 0x001BE147
		[o_00__("1004")]
		public bool Stacked2
		{
			get
			{
				return this.C1Chart.ChartGroups[1].Stacked;
			}
			set
			{
				this.C1Chart.ChartGroups[1].Stacked = value;
			}
		}

		// Token: 0x17000CF6 RID: 3318
		// (get) Token: 0x06003DEA RID: 15850 RVA: 0x001BFF60 File Offset: 0x001BE160
		// (set) Token: 0x06003DEB RID: 15851 RVA: 0x001BFF78 File Offset: 0x001BE178
		[o_00__("1004")]
		public bool Is100Percent2
		{
			get
			{
				return this.C1Chart.ChartGroups[1].Is100Percent;
			}
			set
			{
				this.C1Chart.ChartGroups[1].Is100Percent = value;
			}
		}

		// Token: 0x17000CF7 RID: 3319
		// (get) Token: 0x06003DEC RID: 15852 RVA: 0x001BFF91 File Offset: 0x001BE191
		// (set) Token: 0x06003DED RID: 15853 RVA: 0x001BFFAE File Offset: 0x001BE1AE
		[o_00__("6008")]
		public int PieInnerRadius
		{
			get
			{
				return this.C1Chart.ChartGroups[0].Pie.InnerRadius;
			}
			set
			{
				this.C1Chart.ChartGroups[0].Pie.InnerRadius = value;
			}
		}

		// Token: 0x17000CF8 RID: 3320
		// (get) Token: 0x06003DEE RID: 15854 RVA: 0x001BFFCC File Offset: 0x001BE1CC
		// (set) Token: 0x06003DEF RID: 15855 RVA: 0x001BFFE9 File Offset: 0x001BE1E9
		[o_00__("6009")]
		public int PieInnerRadius2
		{
			get
			{
				return this.C1Chart.ChartGroups[1].Pie.InnerRadius;
			}
			set
			{
				this.C1Chart.ChartGroups[1].Pie.InnerRadius = value;
			}
		}

		// Token: 0x17000CF9 RID: 3321
		// (get) Token: 0x06003DF0 RID: 15856 RVA: 0x001C0007 File Offset: 0x001BE207
		// (set) Token: 0x06003DF1 RID: 15857 RVA: 0x001C001F File Offset: 0x001BE21F
		[o_00__("0990.htm")]
		public ChartTypeEnum ChartType
		{
			get
			{
				return (ChartTypeEnum)this.C1Chart.ChartGroups[0].ChartType;
			}
			set
			{
				this.C1Chart.ChartGroups[0].ChartType = (Chart2DTypeEnum)value;
			}
		}

		// Token: 0x17000CFA RID: 3322
		// (get) Token: 0x06003DF2 RID: 15858 RVA: 0x001C0038 File Offset: 0x001BE238
		// (set) Token: 0x06003DF3 RID: 15859 RVA: 0x001C0050 File Offset: 0x001BE250
		[o_00__("01003")]
		public ChartTypeEnum ChartType2
		{
			get
			{
				return (ChartTypeEnum)this.C1Chart.ChartGroups[1].ChartType;
			}
			set
			{
				this.C1Chart.ChartGroups[1].ChartType = (Chart2DTypeEnum)value;
			}
		}

		// Token: 0x17000CFB RID: 3323
		// (get) Token: 0x06003DF4 RID: 15860 RVA: 0x001C0069 File Offset: 0x001BE269
		// (set) Token: 0x06003DF5 RID: 15861 RVA: 0x001C0086 File Offset: 0x001BE286
		[o_00__("01003")]
		public int BarClusterWidth
		{
			get
			{
				return this.C1Chart.ChartGroups[0].Bar.ClusterWidth;
			}
			set
			{
				this.C1Chart.ChartGroups[0].Bar.ClusterWidth = value;
			}
		}

		// Token: 0x17000CFC RID: 3324
		// (get) Token: 0x06003DF6 RID: 15862 RVA: 0x001C00A4 File Offset: 0x001BE2A4
		// (set) Token: 0x06003DF7 RID: 15863 RVA: 0x001C00C1 File Offset: 0x001BE2C1
		[o_00__("1006")]
		public int BarClusterWidth2
		{
			get
			{
				return this.C1Chart.ChartGroups[1].Bar.ClusterWidth;
			}
			set
			{
				this.C1Chart.ChartGroups[1].Bar.ClusterWidth = value;
			}
		}

		// Token: 0x17000CFD RID: 3325
		// (get) Token: 0x06003DF8 RID: 15864 RVA: 0x001C00DF File Offset: 0x001BE2DF
		// (set) Token: 0x06003DF9 RID: 15865 RVA: 0x001C00F1 File Offset: 0x001BE2F1
		[o_00__("0991")]
		public bool LegendVisible
		{
			get
			{
				return this.C1Chart.Legend.Visible;
			}
			set
			{
				this.C1Chart.Legend.Visible = value;
			}
		}

		// Token: 0x17000CFE RID: 3326
		// (get) Token: 0x06003DFA RID: 15866 RVA: 0x001C0104 File Offset: 0x001BE304
		// (set) Token: 0x06003DFB RID: 15867 RVA: 0x001C0116 File Offset: 0x001BE316
		[o_00__("0992")]
		public CompassEnum LegendCompass
		{
			get
			{
				return (CompassEnum)this.C1Chart.Legend.Compass;
			}
			set
			{
				this.C1Chart.Legend.Compass = (CompassEnum)value;
			}
		}

		// Token: 0x17000CFF RID: 3327
		// (get) Token: 0x06003DFC RID: 15868 RVA: 0x001C0129 File Offset: 0x001BE329
		// (set) Token: 0x06003DFD RID: 15869 RVA: 0x001C013B File Offset: 0x001BE33B
		public string LegendText
		{
			get
			{
				return this.C1Chart.Legend.Text;
			}
			set
			{
				this.C1Chart.Legend.Text = value;
			}
		}

		// Token: 0x17000D00 RID: 3328
		// (get) Token: 0x06003DFE RID: 15870 RVA: 0x001C014E File Offset: 0x001BE34E
		// (set) Token: 0x06003DFF RID: 15871 RVA: 0x001C0165 File Offset: 0x001BE365
		public Font LegendFont
		{
			get
			{
				return this.C1Chart.Legend.Style.Font;
			}
			set
			{
				this.C1Chart.Legend.Style.Font = value;
			}
		}

		// Token: 0x17000D01 RID: 3329
		// (get) Token: 0x06003E00 RID: 15872 RVA: 0x001C017D File Offset: 0x001BE37D
		// (set) Token: 0x06003E01 RID: 15873 RVA: 0x001C018F File Offset: 0x001BE38F
		public string HeaderText
		{
			get
			{
				return this.C1Chart.Header.Text;
			}
			set
			{
				this.C1Chart.Header.Text = value;
				this.C1Chart.Header.Visible = (Operators.CompareString(value, "", true) > 0);
			}
		}

		// Token: 0x17000D02 RID: 3330
		// (get) Token: 0x06003E02 RID: 15874 RVA: 0x001C01C1 File Offset: 0x001BE3C1
		// (set) Token: 0x06003E03 RID: 15875 RVA: 0x001C01D8 File Offset: 0x001BE3D8
		public Font HeaderFont
		{
			get
			{
				return this.C1Chart.Header.Style.Font;
			}
			set
			{
				this.C1Chart.Header.Style.Font = value;
			}
		}

		// Token: 0x17000D03 RID: 3331
		// (get) Token: 0x06003E04 RID: 15876 RVA: 0x001C01F0 File Offset: 0x001BE3F0
		// (set) Token: 0x06003E05 RID: 15877 RVA: 0x001C0202 File Offset: 0x001BE402
		public string FooterText
		{
			get
			{
				return this.C1Chart.Footer.Text;
			}
			set
			{
				this.C1Chart.Footer.Text = value;
				this.C1Chart.Footer.Visible = (Operators.CompareString(value, "", true) > 0);
			}
		}

		// Token: 0x17000D04 RID: 3332
		// (get) Token: 0x06003E06 RID: 15878 RVA: 0x001C0234 File Offset: 0x001BE434
		// (set) Token: 0x06003E07 RID: 15879 RVA: 0x001C024B File Offset: 0x001BE44B
		public Font FooterFont
		{
			get
			{
				return this.C1Chart.Footer.Style.Font;
			}
			set
			{
				this.C1Chart.Footer.Style.Font = value;
			}
		}

		// Token: 0x06003E08 RID: 15880 RVA: 0x001C0264 File Offset: 0x001BE464
		[o_00__("1008")]
		public void Print(bool ScaleToPage, bool ShowPrintDialog)
		{
			PrintScaleEnum scaling;
			if (ScaleToPage)
			{
				scaling = PrintScaleEnum.ScaleToMax;
			}
			this.C1Chart.PrintDialogUsage = ShowPrintDialog;
			this.C1Chart.PrintChart(scaling);
		}

		// Token: 0x06003E09 RID: 15881 RVA: 0x001C028E File Offset: 0x001BE48E
		[o_00__("1009")]
		public void PageSetup()
		{
			this.C1Chart.PageSetup();
		}

		// Token: 0x06003E0A RID: 15882 RVA: 0x001C029B File Offset: 0x001BE49B
		[o_00__("1010")]
		public void SaveImage(string FileName)
		{
			this.SaveImage(FileName, O00O0_oo_.O_._0o_Oo0.(FileName));
		}

		// Token: 0x06003E0B RID: 15883 RVA: 0x001C02AC File Offset: 0x001BE4AC
		[o_00__("1010")]
		public void SaveImage(string FileName, ImageFormat ImageFormat)
		{
			if (!c.oo0o__o00O._.().FileSystem.DirectoryExists(c.oo0o__o00O._.().FileSystem.GetParentPath(FileName)))
			{
				c.oo0o__o00O._.().FileSystem.CreateDirectory(c.oo0o__o00O._.().FileSystem.GetParentPath(FileName));
			}
			this.C1Chart.SaveImage(FileName, ImageFormat);
		}

		// Token: 0x06003E0C RID: 15884 RVA: 0x001C0306 File Offset: 0x001BE506
		public void SaveImage(Stream stream, ImageFormat ImageFormat)
		{
			this.C1Chart.SaveImage(stream, ImageFormat);
		}

		// Token: 0x06003E0D RID: 15885 RVA: 0x001C0315 File Offset: 0x001BE515
		public void SaveImage(Stream stream, ImageFormat ImageFormat, Size sz)
		{
			this.C1Chart.SaveImage(stream, ImageFormat, sz);
		}

		// Token: 0x06003E0E RID: 15886 RVA: 0x001C0325 File Offset: 0x001BE525
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Image GetImage(ImageFormat ImageFormat)
		{
			this.C1Chart.Style.Border.BorderStyle = BorderStyleEnum.None;
			Image image = this.C1Chart.GetImage(ImageFormat);
			this.C1Chart.Style.Border.BorderStyle = BorderStyleEnum.Solid;
			return image;
		}

		// Token: 0x06003E0F RID: 15887 RVA: 0x001C035F File Offset: 0x001BE55F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Image GetImage()
		{
			return this.GetImage(ImageFormat.Bmp);
		}

		// Token: 0x17000D05 RID: 3333
		// (get) Token: 0x06003E10 RID: 15888 RVA: 0x001C036C File Offset: 0x001BE56C
		public Image Image
		{
			get
			{
				return this.GetImage(ImageFormat.Wmf);
			}
		}

		// Token: 0x06003E11 RID: 15889 RVA: 0x001C0379 File Offset: 0x001BE579
		public void CopyImage()
		{
			c.oo0o__o00O._.().Clipboard.SetImage(this.GetImage(ImageFormat.Bmp));
		}

		// Token: 0x06003E12 RID: 15890 RVA: 0x001C0398 File Offset: 0x001BE598
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool CoordToDataIndex(int CoodX, int CoodY, ref int SeriesIndex, ref int PointIndex)
		{
			int num;
			bool flag = this.C1Chart.ChartGroups[0].CoordToDataIndex(CoodX, CoodY, CoordinateFocusEnum.XandYCoord, ref SeriesIndex, ref PointIndex, ref num);
			return ((double)num <= Math.Ceiling((double)this.C1Chart.ChartGroups[0].ChartData.SeriesList[SeriesIndex].SymbolStyle.Size / 2.0) || num <= 2) && flag;
		}

		// Token: 0x06003E13 RID: 15891 RVA: 0x001C0410 File Offset: 0x001BE610
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool CoordToDataIndex2(int CoodX, int CoodY, ref int SeriesIndex, ref int PointIndex)
		{
			int num;
			bool flag = this.C1Chart.ChartGroups[1].CoordToDataIndex(CoodX, CoodY, CoordinateFocusEnum.XandYCoord, ref SeriesIndex, ref PointIndex, ref num);
			return ((double)num <= Math.Ceiling((double)this.C1Chart.ChartGroups[1].ChartData.SeriesList[SeriesIndex].SymbolStyle.Size / 2.0) || num <= 2) && flag;
		}

		// Token: 0x17000D06 RID: 3334
		// (get) Token: 0x06003E14 RID: 15892 RVA: 0x001C0487 File Offset: 0x001BE687
		// (set) Token: 0x06003E15 RID: 15893 RVA: 0x001C04A6 File Offset: 0x001BE6A6
		[o_00__("1242")]
		public double PrintWidth
		{
			get
			{
				return (double)((float)this.C1Chart.Width / SysInfo.ScreenDpiX) * 25.4;
			}
			set
			{
				this.C1Chart.Width = (int)Math.Round(value / 25.4 * (double)SysInfo.ScreenDpiX);
			}
		}

		// Token: 0x17000D07 RID: 3335
		// (get) Token: 0x06003E16 RID: 15894 RVA: 0x001C04CB File Offset: 0x001BE6CB
		// (set) Token: 0x06003E17 RID: 15895 RVA: 0x001C04EA File Offset: 0x001BE6EA
		[o_00__("1242")]
		public double PrintHeight
		{
			get
			{
				return (double)((float)this.C1Chart.Height / SysInfo.ScreenDpiY) * 25.4;
			}
			set
			{
				this.C1Chart.Height = (int)Math.Round(value / 25.4 * (double)SysInfo.ScreenDpiY);
			}
		}

		// Token: 0x17000D08 RID: 3336
		// (get) Token: 0x06003E18 RID: 15896 RVA: 0x001C050F File Offset: 0x001BE70F
		// (set) Token: 0x06003E19 RID: 15897 RVA: 0x001C0530 File Offset: 0x001BE730
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string ColorName
		{
			get
			{
				return Enum.GetName(typeof(ColorGeneration), this.C1Chart.ColorGeneration);
			}
			set
			{
				ColorGeneration colorGeneration;
				if (Enum.TryParse<ColorGeneration>(value, out colorGeneration))
				{
					this.C1Chart.ColorGeneration = colorGeneration;
				}
			}
		}

		// Token: 0x17000D09 RID: 3337
		// (get) Token: 0x06003E1A RID: 15898 RVA: 0x001C0553 File Offset: 0x001BE753
		[o_00__("6002")]
		public Style ChartAreaStyle
		{
			get
			{
				return this.C1Chart.ChartArea.Style;
			}
		}

		// Token: 0x17000D0A RID: 3338
		// (get) Token: 0x06003E1B RID: 15899 RVA: 0x001C0565 File Offset: 0x001BE765
		[o_00__("6002")]
		public PlotArea PlotAreaStyle
		{
			get
			{
				return this.C1Chart.ChartArea.PlotArea;
			}
		}

		// Token: 0x17000D0B RID: 3339
		// (get) Token: 0x06003E1C RID: 15900 RVA: 0x001C0577 File Offset: 0x001BE777
		[o_00__("6002")]
		public Style Style
		{
			get
			{
				return this.C1Chart.Style;
			}
		}

		// Token: 0x17000D0C RID: 3340
		// (get) Token: 0x06003E1D RID: 15901 RVA: 0x001C0584 File Offset: 0x001BE784
		// (set) Token: 0x06003E1E RID: 15902 RVA: 0x001C059C File Offset: 0x001BE79C
		[o_00__("6007")]
		public bool ShowOutLine
		{
			get
			{
				return this.C1Chart.ChartGroups[0].ShowOutline;
			}
			set
			{
				this.C1Chart.ChartGroups[0].ShowOutline = value;
			}
		}

		// Token: 0x17000D0D RID: 3341
		// (get) Token: 0x06003E1F RID: 15903 RVA: 0x001C05B5 File Offset: 0x001BE7B5
		// (set) Token: 0x06003E20 RID: 15904 RVA: 0x001C05CD File Offset: 0x001BE7CD
		[o_00__("6007")]
		public bool ShowOutLine2
		{
			get
			{
				return this.C1Chart.ChartGroups[1].ShowOutline;
			}
			set
			{
				this.C1Chart.ChartGroups[1].ShowOutline = value;
			}
		}

		// Token: 0x17000D0E RID: 3342
		// (get) Token: 0x06003E21 RID: 15905 RVA: 0x001C05E6 File Offset: 0x001BE7E6
		// (set) Token: 0x06003E22 RID: 15906 RVA: 0x001C05FE File Offset: 0x001BE7FE
		[o_00__("6007")]
		public Color OutLineColor
		{
			get
			{
				return this.C1Chart.ChartGroups[0].OutlineColor;
			}
			set
			{
				this.C1Chart.ChartGroups[0].OutlineColor = value;
			}
		}

		// Token: 0x17000D0F RID: 3343
		// (get) Token: 0x06003E23 RID: 15907 RVA: 0x001C0617 File Offset: 0x001BE817
		// (set) Token: 0x06003E24 RID: 15908 RVA: 0x001C062F File Offset: 0x001BE82F
		[o_00__("6007")]
		public Color OutLineColor2
		{
			get
			{
				return this.C1Chart.ChartGroups[1].OutlineColor;
			}
			set
			{
				this.C1Chart.ChartGroups[1].OutlineColor = value;
			}
		}

		// Token: 0x17000D10 RID: 3344
		// (get) Token: 0x06003E25 RID: 15909 RVA: 0x001C0648 File Offset: 0x001BE848
		public Style LegendStyle
		{
			get
			{
				return this.C1Chart.Legend.Style;
			}
		}

		// Token: 0x17000D11 RID: 3345
		// (get) Token: 0x06003E26 RID: 15910 RVA: 0x001C065A File Offset: 0x001BE85A
		public Style HeaderStyle
		{
			get
			{
				return this.C1Chart.Header.Style;
			}
		}

		// Token: 0x17000D12 RID: 3346
		// (get) Token: 0x06003E27 RID: 15911 RVA: 0x001C066C File Offset: 0x001BE86C
		public Style FooterStyle
		{
			get
			{
				return this.C1Chart.Footer.Style;
			}
		}

		// Token: 0x17000D13 RID: 3347
		// (get) Token: 0x06003E28 RID: 15912 RVA: 0x001C067E File Offset: 0x001BE87E
		// (set) Token: 0x06003E29 RID: 15913 RVA: 0x001C068B File Offset: 0x001BE88B
		public ColorGeneration ColorGeneration
		{
			get
			{
				return this.C1Chart.ColorGeneration;
			}
			set
			{
				this.C1Chart.ColorGeneration = value;
			}
		}

		// Token: 0x17000D14 RID: 3348
		// (get) Token: 0x06003E2A RID: 15914 RVA: 0x001C0699 File Offset: 0x001BE899
		[EditorBrowsable(EditorBrowsableState.Never)]
		public PointStylesCollection PointStyles1
		{
			get
			{
				return this.C1Chart.ChartGroups[0].ChartData.PointStylesList;
			}
		}

		// Token: 0x17000D15 RID: 3349
		// (get) Token: 0x06003E2B RID: 15915 RVA: 0x001C06B6 File Offset: 0x001BE8B6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public PointStylesCollection PointStyles2
		{
			get
			{
				return this.C1Chart.ChartGroups[0].ChartData.PointStylesList;
			}
		}

		// Token: 0x17000D16 RID: 3350
		// (set) Token: 0x06003E2C RID: 15916 RVA: 0x001C06D4 File Offset: 0x001BE8D4
		public bool Transparent
		{
			set
			{
				if (value)
				{
					this.Style.Border.BorderStyle = BorderStyleEnum.None;
					this.ChartAreaStyle.Border.BorderStyle = BorderStyleEnum.None;
					this.Style.BackColor = Color.Transparent;
					this.ChartAreaStyle.BackColor = Color.Transparent;
					this.PlotAreaStyle.BackColor = Color.Transparent;
				}
			}
		}

		// Token: 0x04001951 RID: 6481
		[CompilerGenerated]
		[AccessedThroughProperty("C1Chart")]
		private C1Chart <<EMPTY_NAME>>;

		// Token: 0x04001952 RID: 6482
		private ChartAxis <<EMPTY_NAME>>;

		// Token: 0x04001953 RID: 6483
		private ChartAxis <<EMPTY_NAME>>;

		// Token: 0x04001954 RID: 6484
		private ChartAxis <<EMPTY_NAME>>;

		// Token: 0x04001955 RID: 6485
		private ChartSerialCollection <<EMPTY_NAME>>;

		// Token: 0x04001956 RID: 6486
		private ChartSerialCollection <<EMPTY_NAME>>;

		// Token: 0x04001957 RID: 6487
		private string <<EMPTY_NAME>>;

		// Token: 0x04001958 RID: 6488
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x04001959 RID: 6489
		private string <<EMPTY_NAME>>;
	}
}
