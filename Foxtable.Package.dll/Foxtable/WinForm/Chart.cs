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
	// Token: 0x020003AA RID: 938
	[ComVisible(true)]
	public class Chart : Control
	{
		// Token: 0x17000CE1 RID: 3297
		// (get) Token: 0x06003B5F RID: 15199 RVA: 0x00199F89 File Offset: 0x00198189
		// (set) Token: 0x06003B60 RID: 15200 RVA: 0x00199F91 File Offset: 0x00198191
		protected virtual C1Chart C1Chart { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x06003B61 RID: 15201 RVA: 0x00199F9C File Offset: 0x0019819C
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

		// Token: 0x06003B62 RID: 15202 RVA: 0x0019A1F0 File Offset: 0x001983F0
		public Chart(C1Chart A_0) : base(A_0, ControlTypeEnum.Chart)
		{
			this.C1Chart = A_0;
			this.OO0__O.o0. = new ChartAxis(this.C1Chart.ChartArea.AxisX);
			this.o0O0oo0OO0.O. = new ChartAxis(this.C1Chart.ChartArea.AxisY);
			this.Oo_00.0_. = new ChartAxis(this.C1Chart.ChartArea.AxisY2);
			this.o0o0_.___Ooo. = new ChartSerialCollection(this.C1Chart.ChartGroups[0].ChartData.SeriesList, this.C1Chart);
			this.o0_O_.o. = new ChartSerialCollection(this.C1Chart.ChartGroups[1].ChartData.SeriesList, this.C1Chart);
		}

		// Token: 0x17000CE2 RID: 3298
		// (get) Token: 0x06003B63 RID: 15203 RVA: 0x0019A2B6 File Offset: 0x001984B6
		// (set) Token: 0x06003B64 RID: 15204 RVA: 0x0019A2C0 File Offset: 0x001984C0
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

		// Token: 0x17000CE3 RID: 3299
		// (get) Token: 0x06003B65 RID: 15205 RVA: 0x0019A338 File Offset: 0x00198538
		// (set) Token: 0x06003B66 RID: 15206 RVA: 0x0019A398 File Offset: 0x00198598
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

		// Token: 0x17000CE4 RID: 3300
		// (get) Token: 0x06003B67 RID: 15207 RVA: 0x0019A3D1 File Offset: 0x001985D1
		// (set) Token: 0x06003B68 RID: 15208 RVA: 0x0019A3D9 File Offset: 0x001985D9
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

		// Token: 0x17000CE5 RID: 3301
		// (get) Token: 0x06003B69 RID: 15209 RVA: 0x0019A405 File Offset: 0x00198605
		// (set) Token: 0x06003B6A RID: 15210 RVA: 0x0019A41D File Offset: 0x0019861D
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

		// Token: 0x17000CE6 RID: 3302
		// (get) Token: 0x06003B6B RID: 15211 RVA: 0x0019A436 File Offset: 0x00198636
		public ChartAxis AxisX
		{
			get
			{
				return this.OO0__O.o0.;
			}
		}

		// Token: 0x17000CE7 RID: 3303
		// (get) Token: 0x06003B6C RID: 15212 RVA: 0x0019A43E File Offset: 0x0019863E
		public ChartAxis AxisY
		{
			get
			{
				return this.o0O0oo0OO0.O.;
			}
		}

		// Token: 0x17000CE8 RID: 3304
		// (get) Token: 0x06003B6D RID: 15213 RVA: 0x0019A446 File Offset: 0x00198646
		public ChartAxis AxisY2
		{
			get
			{
				return this.Oo_00.0_.;
			}
		}

		// Token: 0x17000CE9 RID: 3305
		// (get) Token: 0x06003B6E RID: 15214 RVA: 0x0019A44E File Offset: 0x0019864E
		// (set) Token: 0x06003B6F RID: 15215 RVA: 0x0019A460 File Offset: 0x00198660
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

		// Token: 0x17000CEA RID: 3306
		// (get) Token: 0x06003B70 RID: 15216 RVA: 0x0019A473 File Offset: 0x00198673
		[o_00__("0999")]
		public ChartSerialCollection SeriesList
		{
			get
			{
				return this.o0o0_.___Ooo.;
			}
		}

		// Token: 0x17000CEB RID: 3307
		// (get) Token: 0x06003B71 RID: 15217 RVA: 0x0019A47B File Offset: 0x0019867B
		[o_00__("1005")]
		public ChartSerialCollection SeriesList2
		{
			get
			{
				return this.o0_O_.o.;
			}
		}

		// Token: 0x17000CEC RID: 3308
		// (get) Token: 0x06003B72 RID: 15218 RVA: 0x0019A483 File Offset: 0x00198683
		// (set) Token: 0x06003B73 RID: 15219 RVA: 0x0019A49B File Offset: 0x0019869B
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

		// Token: 0x17000CED RID: 3309
		// (get) Token: 0x06003B74 RID: 15220 RVA: 0x0019A4B4 File Offset: 0x001986B4
		// (set) Token: 0x06003B75 RID: 15221 RVA: 0x0019A4CC File Offset: 0x001986CC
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

		// Token: 0x17000CEE RID: 3310
		// (get) Token: 0x06003B76 RID: 15222 RVA: 0x0019A4E5 File Offset: 0x001986E5
		// (set) Token: 0x06003B77 RID: 15223 RVA: 0x0019A502 File Offset: 0x00198702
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

		// Token: 0x17000CEF RID: 3311
		// (get) Token: 0x06003B78 RID: 15224 RVA: 0x0019A520 File Offset: 0x00198720
		// (set) Token: 0x06003B79 RID: 15225 RVA: 0x0019A53D File Offset: 0x0019873D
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

		// Token: 0x17000CF0 RID: 3312
		// (get) Token: 0x06003B7A RID: 15226 RVA: 0x0019A55B File Offset: 0x0019875B
		// (set) Token: 0x06003B7B RID: 15227 RVA: 0x0019A573 File Offset: 0x00198773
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

		// Token: 0x17000CF1 RID: 3313
		// (get) Token: 0x06003B7C RID: 15228 RVA: 0x0019A58C File Offset: 0x0019878C
		// (set) Token: 0x06003B7D RID: 15229 RVA: 0x0019A5A4 File Offset: 0x001987A4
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

		// Token: 0x17000CF2 RID: 3314
		// (get) Token: 0x06003B7E RID: 15230 RVA: 0x0019A5BD File Offset: 0x001987BD
		// (set) Token: 0x06003B7F RID: 15231 RVA: 0x0019A5DA File Offset: 0x001987DA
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

		// Token: 0x17000CF3 RID: 3315
		// (get) Token: 0x06003B80 RID: 15232 RVA: 0x0019A5F8 File Offset: 0x001987F8
		// (set) Token: 0x06003B81 RID: 15233 RVA: 0x0019A615 File Offset: 0x00198815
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

		// Token: 0x17000CF4 RID: 3316
		// (get) Token: 0x06003B82 RID: 15234 RVA: 0x0019A633 File Offset: 0x00198833
		// (set) Token: 0x06003B83 RID: 15235 RVA: 0x0019A64B File Offset: 0x0019884B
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

		// Token: 0x17000CF5 RID: 3317
		// (get) Token: 0x06003B84 RID: 15236 RVA: 0x0019A664 File Offset: 0x00198864
		// (set) Token: 0x06003B85 RID: 15237 RVA: 0x0019A67C File Offset: 0x0019887C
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

		// Token: 0x17000CF6 RID: 3318
		// (get) Token: 0x06003B86 RID: 15238 RVA: 0x0019A695 File Offset: 0x00198895
		// (set) Token: 0x06003B87 RID: 15239 RVA: 0x0019A6B2 File Offset: 0x001988B2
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

		// Token: 0x17000CF7 RID: 3319
		// (get) Token: 0x06003B88 RID: 15240 RVA: 0x0019A6D0 File Offset: 0x001988D0
		// (set) Token: 0x06003B89 RID: 15241 RVA: 0x0019A6ED File Offset: 0x001988ED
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

		// Token: 0x17000CF8 RID: 3320
		// (get) Token: 0x06003B8A RID: 15242 RVA: 0x0019A70B File Offset: 0x0019890B
		// (set) Token: 0x06003B8B RID: 15243 RVA: 0x0019A71D File Offset: 0x0019891D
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

		// Token: 0x17000CF9 RID: 3321
		// (get) Token: 0x06003B8C RID: 15244 RVA: 0x0019A730 File Offset: 0x00198930
		// (set) Token: 0x06003B8D RID: 15245 RVA: 0x0019A742 File Offset: 0x00198942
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

		// Token: 0x17000CFA RID: 3322
		// (get) Token: 0x06003B8E RID: 15246 RVA: 0x0019A755 File Offset: 0x00198955
		// (set) Token: 0x06003B8F RID: 15247 RVA: 0x0019A767 File Offset: 0x00198967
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

		// Token: 0x17000CFB RID: 3323
		// (get) Token: 0x06003B90 RID: 15248 RVA: 0x0019A77A File Offset: 0x0019897A
		// (set) Token: 0x06003B91 RID: 15249 RVA: 0x0019A791 File Offset: 0x00198991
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

		// Token: 0x17000CFC RID: 3324
		// (get) Token: 0x06003B92 RID: 15250 RVA: 0x0019A7A9 File Offset: 0x001989A9
		// (set) Token: 0x06003B93 RID: 15251 RVA: 0x0019A7BB File Offset: 0x001989BB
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

		// Token: 0x17000CFD RID: 3325
		// (get) Token: 0x06003B94 RID: 15252 RVA: 0x0019A7ED File Offset: 0x001989ED
		// (set) Token: 0x06003B95 RID: 15253 RVA: 0x0019A804 File Offset: 0x00198A04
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

		// Token: 0x17000CFE RID: 3326
		// (get) Token: 0x06003B96 RID: 15254 RVA: 0x0019A81C File Offset: 0x00198A1C
		// (set) Token: 0x06003B97 RID: 15255 RVA: 0x0019A82E File Offset: 0x00198A2E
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

		// Token: 0x17000CFF RID: 3327
		// (get) Token: 0x06003B98 RID: 15256 RVA: 0x0019A860 File Offset: 0x00198A60
		// (set) Token: 0x06003B99 RID: 15257 RVA: 0x0019A877 File Offset: 0x00198A77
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

		// Token: 0x06003B9A RID: 15258 RVA: 0x0019A890 File Offset: 0x00198A90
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

		// Token: 0x06003B9B RID: 15259 RVA: 0x0019A8BA File Offset: 0x00198ABA
		[o_00__("1009")]
		public void PageSetup()
		{
			this.C1Chart.PageSetup();
		}

		// Token: 0x06003B9C RID: 15260 RVA: 0x0019A8C7 File Offset: 0x00198AC7
		[o_00__("1010")]
		public void SaveImage(string FileName)
		{
			this.SaveImage(FileName, O00O0_oo_.O_._0o_Oo0.(FileName));
		}

		// Token: 0x06003B9D RID: 15261 RVA: 0x0019A8D8 File Offset: 0x00198AD8
		[o_00__("1010")]
		public void SaveImage(string FileName, ImageFormat ImageFormat)
		{
			if (!c.oo0o__o00O._.().FileSystem.DirectoryExists(c.oo0o__o00O._.().FileSystem.GetParentPath(FileName)))
			{
				c.oo0o__o00O._.().FileSystem.CreateDirectory(c.oo0o__o00O._.().FileSystem.GetParentPath(FileName));
			}
			this.C1Chart.SaveImage(FileName, ImageFormat);
		}

		// Token: 0x06003B9E RID: 15262 RVA: 0x0019A932 File Offset: 0x00198B32
		public void SaveImage(Stream stream, ImageFormat ImageFormat)
		{
			this.C1Chart.SaveImage(stream, ImageFormat);
		}

		// Token: 0x06003B9F RID: 15263 RVA: 0x0019A941 File Offset: 0x00198B41
		public void SaveImage(Stream stream, ImageFormat ImageFormat, Size sz)
		{
			this.C1Chart.SaveImage(stream, ImageFormat, sz);
		}

		// Token: 0x06003BA0 RID: 15264 RVA: 0x0019A951 File Offset: 0x00198B51
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Image GetImage(ImageFormat ImageFormat)
		{
			this.C1Chart.Style.Border.BorderStyle = BorderStyleEnum.None;
			Image image = this.C1Chart.GetImage(ImageFormat);
			this.C1Chart.Style.Border.BorderStyle = BorderStyleEnum.Solid;
			return image;
		}

		// Token: 0x06003BA1 RID: 15265 RVA: 0x0019A98B File Offset: 0x00198B8B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Image GetImage()
		{
			return this.GetImage(ImageFormat.Bmp);
		}

		// Token: 0x17000D00 RID: 3328
		// (get) Token: 0x06003BA2 RID: 15266 RVA: 0x0019A998 File Offset: 0x00198B98
		public Image Image
		{
			get
			{
				return this.GetImage(ImageFormat.Wmf);
			}
		}

		// Token: 0x06003BA3 RID: 15267 RVA: 0x0019A9A5 File Offset: 0x00198BA5
		public void CopyImage()
		{
			c.oo0o__o00O._.().Clipboard.SetImage(this.GetImage(ImageFormat.Bmp));
		}

		// Token: 0x06003BA4 RID: 15268 RVA: 0x0019A9C4 File Offset: 0x00198BC4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool CoordToDataIndex(int CoodX, int CoodY, ref int SeriesIndex, ref int PointIndex)
		{
			int num;
			bool flag = this.C1Chart.ChartGroups[0].CoordToDataIndex(CoodX, CoodY, CoordinateFocusEnum.XandYCoord, ref SeriesIndex, ref PointIndex, ref num);
			return ((double)num <= Math.Ceiling((double)this.C1Chart.ChartGroups[0].ChartData.SeriesList[SeriesIndex].SymbolStyle.Size / 2.0) || num <= 2) && flag;
		}

		// Token: 0x06003BA5 RID: 15269 RVA: 0x0019AA3C File Offset: 0x00198C3C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool CoordToDataIndex2(int CoodX, int CoodY, ref int SeriesIndex, ref int PointIndex)
		{
			int num;
			bool flag = this.C1Chart.ChartGroups[1].CoordToDataIndex(CoodX, CoodY, CoordinateFocusEnum.XandYCoord, ref SeriesIndex, ref PointIndex, ref num);
			return ((double)num <= Math.Ceiling((double)this.C1Chart.ChartGroups[1].ChartData.SeriesList[SeriesIndex].SymbolStyle.Size / 2.0) || num <= 2) && flag;
		}

		// Token: 0x17000D01 RID: 3329
		// (get) Token: 0x06003BA6 RID: 15270 RVA: 0x0019AAB3 File Offset: 0x00198CB3
		// (set) Token: 0x06003BA7 RID: 15271 RVA: 0x0019AAD2 File Offset: 0x00198CD2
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

		// Token: 0x17000D02 RID: 3330
		// (get) Token: 0x06003BA8 RID: 15272 RVA: 0x0019AAF7 File Offset: 0x00198CF7
		// (set) Token: 0x06003BA9 RID: 15273 RVA: 0x0019AB16 File Offset: 0x00198D16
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

		// Token: 0x17000D03 RID: 3331
		// (get) Token: 0x06003BAA RID: 15274 RVA: 0x0019AB3B File Offset: 0x00198D3B
		// (set) Token: 0x06003BAB RID: 15275 RVA: 0x0019AB5C File Offset: 0x00198D5C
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

		// Token: 0x17000D04 RID: 3332
		// (get) Token: 0x06003BAC RID: 15276 RVA: 0x0019AB7F File Offset: 0x00198D7F
		[o_00__("6002")]
		public Style ChartAreaStyle
		{
			get
			{
				return this.C1Chart.ChartArea.Style;
			}
		}

		// Token: 0x17000D05 RID: 3333
		// (get) Token: 0x06003BAD RID: 15277 RVA: 0x0019AB91 File Offset: 0x00198D91
		[o_00__("6002")]
		public PlotArea PlotAreaStyle
		{
			get
			{
				return this.C1Chart.ChartArea.PlotArea;
			}
		}

		// Token: 0x17000D06 RID: 3334
		// (get) Token: 0x06003BAE RID: 15278 RVA: 0x0019ABA3 File Offset: 0x00198DA3
		[o_00__("6002")]
		public Style Style
		{
			get
			{
				return this.C1Chart.Style;
			}
		}

		// Token: 0x17000D07 RID: 3335
		// (get) Token: 0x06003BAF RID: 15279 RVA: 0x0019ABB0 File Offset: 0x00198DB0
		// (set) Token: 0x06003BB0 RID: 15280 RVA: 0x0019ABC8 File Offset: 0x00198DC8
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

		// Token: 0x17000D08 RID: 3336
		// (get) Token: 0x06003BB1 RID: 15281 RVA: 0x0019ABE1 File Offset: 0x00198DE1
		// (set) Token: 0x06003BB2 RID: 15282 RVA: 0x0019ABF9 File Offset: 0x00198DF9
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

		// Token: 0x17000D09 RID: 3337
		// (get) Token: 0x06003BB3 RID: 15283 RVA: 0x0019AC12 File Offset: 0x00198E12
		// (set) Token: 0x06003BB4 RID: 15284 RVA: 0x0019AC2A File Offset: 0x00198E2A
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

		// Token: 0x17000D0A RID: 3338
		// (get) Token: 0x06003BB5 RID: 15285 RVA: 0x0019AC43 File Offset: 0x00198E43
		// (set) Token: 0x06003BB6 RID: 15286 RVA: 0x0019AC5B File Offset: 0x00198E5B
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

		// Token: 0x17000D0B RID: 3339
		// (get) Token: 0x06003BB7 RID: 15287 RVA: 0x0019AC74 File Offset: 0x00198E74
		public Style LegendStyle
		{
			get
			{
				return this.C1Chart.Legend.Style;
			}
		}

		// Token: 0x17000D0C RID: 3340
		// (get) Token: 0x06003BB8 RID: 15288 RVA: 0x0019AC86 File Offset: 0x00198E86
		public Style HeaderStyle
		{
			get
			{
				return this.C1Chart.Header.Style;
			}
		}

		// Token: 0x17000D0D RID: 3341
		// (get) Token: 0x06003BB9 RID: 15289 RVA: 0x0019AC98 File Offset: 0x00198E98
		public Style FooterStyle
		{
			get
			{
				return this.C1Chart.Footer.Style;
			}
		}

		// Token: 0x17000D0E RID: 3342
		// (get) Token: 0x06003BBA RID: 15290 RVA: 0x0019ACAA File Offset: 0x00198EAA
		// (set) Token: 0x06003BBB RID: 15291 RVA: 0x0019ACB7 File Offset: 0x00198EB7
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

		// Token: 0x17000D0F RID: 3343
		// (get) Token: 0x06003BBC RID: 15292 RVA: 0x0019ACC5 File Offset: 0x00198EC5
		[EditorBrowsable(EditorBrowsableState.Never)]
		public PointStylesCollection PointStyles1
		{
			get
			{
				return this.C1Chart.ChartGroups[0].ChartData.PointStylesList;
			}
		}

		// Token: 0x17000D10 RID: 3344
		// (get) Token: 0x06003BBD RID: 15293 RVA: 0x0019ACE2 File Offset: 0x00198EE2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public PointStylesCollection PointStyles2
		{
			get
			{
				return this.C1Chart.ChartGroups[0].ChartData.PointStylesList;
			}
		}

		// Token: 0x17000D11 RID: 3345
		// (set) Token: 0x06003BBE RID: 15294 RVA: 0x0019AD00 File Offset: 0x00198F00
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

		// Token: 0x04001877 RID: 6263
		[AccessedThroughProperty("C1Chart")]
		[CompilerGenerated]
		private C1Chart <<EMPTY_NAME>>;

		// Token: 0x04001878 RID: 6264
		private ChartAxis <<EMPTY_NAME>>;

		// Token: 0x04001879 RID: 6265
		private ChartAxis <<EMPTY_NAME>>;

		// Token: 0x0400187A RID: 6266
		private ChartAxis <<EMPTY_NAME>>;

		// Token: 0x0400187B RID: 6267
		private ChartSerialCollection <<EMPTY_NAME>>;

		// Token: 0x0400187C RID: 6268
		private ChartSerialCollection <<EMPTY_NAME>>;

		// Token: 0x0400187D RID: 6269
		private string <<EMPTY_NAME>>;

		// Token: 0x0400187E RID: 6270
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x0400187F RID: 6271
		private string <<EMPTY_NAME>>;
	}
}
