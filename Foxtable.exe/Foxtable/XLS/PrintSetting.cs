using System;
using System.Drawing.Printing;
using C1.C1Excel;

namespace Foxtable.XLS
{
	/// <summary>
	/// 打印设置
	/// </summary>
	// Token: 0x020004F6 RID: 1270
	public class PrintSetting
	{
		// Token: 0x06005325 RID: 21285 RVA: 0x00255EFC File Offset: 0x002540FC
		public PrintSetting(XLPrintSettings A_0)
		{
			this.OoO._0_O. = A_0;
		}

		/// <summary>
		/// 逻辑型，设为True将用黑白模式打印
		/// </summary>
		// Token: 0x17001218 RID: 4632
		// (get) Token: 0x06005326 RID: 21286 RVA: 0x00255F0B File Offset: 0x0025410B
		// (set) Token: 0x06005327 RID: 21287 RVA: 0x00255F18 File Offset: 0x00254118
		public bool BlackAndWhite
		{
			get
			{
				return this.OoO._0_O..BlackAndWhite;
			}
			set
			{
				this.OoO._0_O..BlackAndWhite = value;
			}
		}

		/// <summary>
		/// 逻辑型，表格是否在水平方向页面居中
		/// </summary>
		// Token: 0x17001219 RID: 4633
		// (get) Token: 0x06005328 RID: 21288 RVA: 0x00255F26 File Offset: 0x00254126
		// (set) Token: 0x06005329 RID: 21289 RVA: 0x00255F33 File Offset: 0x00254133
		public bool CenterHorizontal
		{
			get
			{
				return this.OoO._0_O..CenterHorizontal;
			}
			set
			{
				this.OoO._0_O..CenterHorizontal = value;
			}
		}

		/// <summary>
		/// 逻辑型，表格是否在垂直方向页面居中
		/// </summary>
		// Token: 0x1700121A RID: 4634
		// (get) Token: 0x0600532A RID: 21290 RVA: 0x00255F41 File Offset: 0x00254141
		// (set) Token: 0x0600532B RID: 21291 RVA: 0x00255F4E File Offset: 0x0025414E
		public bool CenterVertical
		{
			get
			{
				return this.OoO._0_O..CenterVertical;
			}
			set
			{
				this.OoO._0_O..CenterVertical = value;
			}
		}

		/// <summary>
		/// 是否打印网格线
		/// </summary>
		// Token: 0x1700121B RID: 4635
		// (get) Token: 0x0600532C RID: 21292 RVA: 0x00255F5C File Offset: 0x0025415C
		// (set) Token: 0x0600532D RID: 21293 RVA: 0x00255F69 File Offset: 0x00254169
		public bool PrintGridlines
		{
			get
			{
				return this.OoO._0_O..PrintGridlines;
			}
			set
			{
				this.OoO._0_O..PrintGridlines = value;
			}
		}

		/// <summary>
		/// 是否打印列标题
		/// </summary>
		// Token: 0x1700121C RID: 4636
		// (get) Token: 0x0600532E RID: 21294 RVA: 0x00255F77 File Offset: 0x00254177
		// (set) Token: 0x0600532F RID: 21295 RVA: 0x00255F84 File Offset: 0x00254184
		public bool PrintHeaders
		{
			get
			{
				return this.OoO._0_O..PrintHeaders;
			}
			set
			{
				this.OoO._0_O..PrintHeaders = value;
			}
		}

		/// <summary>
		/// 整数型，打印起始页号
		/// </summary>
		// Token: 0x1700121D RID: 4637
		// (get) Token: 0x06005330 RID: 21296 RVA: 0x00255F92 File Offset: 0x00254192
		// (set) Token: 0x06005331 RID: 21297 RVA: 0x00255F9F File Offset: 0x0025419F
		public int StartPage
		{
			get
			{
				return this.OoO._0_O..StartPage;
			}
			set
			{
				this.OoO._0_O..StartPage = value;
			}
		}

		// Token: 0x1700121E RID: 4638
		// (get) Token: 0x06005332 RID: 21298 RVA: 0x00255FAD File Offset: 0x002541AD
		// (set) Token: 0x06005333 RID: 21299 RVA: 0x00255FBA File Offset: 0x002541BA
		public bool PrintPagesInRows
		{
			get
			{
				return this.OoO._0_O..PrintPagesInRows;
			}
			set
			{
				this.OoO._0_O..PrintPagesInRows = value;
			}
		}

		/// <summary>
		/// 字符型，设置页眉
		/// </summary>
		// Token: 0x1700121F RID: 4639
		// (get) Token: 0x06005334 RID: 21300 RVA: 0x00255FC8 File Offset: 0x002541C8
		// (set) Token: 0x06005335 RID: 21301 RVA: 0x00255FD5 File Offset: 0x002541D5
		[o_00__("1315")]
		public string Header
		{
			get
			{
				return this.OoO._0_O..Header;
			}
			set
			{
				this.OoO._0_O..Header = value;
			}
		}

		/// <summary>
		/// 字符型，设置页脚
		/// </summary>
		// Token: 0x17001220 RID: 4640
		// (get) Token: 0x06005336 RID: 21302 RVA: 0x00255FE3 File Offset: 0x002541E3
		// (set) Token: 0x06005337 RID: 21303 RVA: 0x00255FF0 File Offset: 0x002541F0
		[o_00__("1315")]
		public string Footer
		{
			get
			{
				return this.OoO._0_O..Footer;
			}
			set
			{
				this.OoO._0_O..Footer = value;
			}
		}

		// Token: 0x17001221 RID: 4641
		// (get) Token: 0x06005338 RID: 21304 RVA: 0x00255FFE File Offset: 0x002541FE
		// (set) Token: 0x06005339 RID: 21305 RVA: 0x00256015 File Offset: 0x00254215
		public double MarginFooter
		{
			get
			{
				return this.OoO._0_O..MarginFooter * 25.4;
			}
			set
			{
				this.OoO._0_O..MarginFooter = value / 25.4;
			}
		}

		// Token: 0x17001222 RID: 4642
		// (get) Token: 0x0600533A RID: 21306 RVA: 0x0025602D File Offset: 0x0025422D
		// (set) Token: 0x0600533B RID: 21307 RVA: 0x00256044 File Offset: 0x00254244
		public double MarginHeader
		{
			get
			{
				return this.OoO._0_O..MarginHeader * 25.4;
			}
			set
			{
				this.OoO._0_O..MarginHeader = value / 25.4;
			}
		}

		/// <summary>
		///  逻辑型，是否横向打印
		/// </summary>
		// Token: 0x17001223 RID: 4643
		// (get) Token: 0x0600533C RID: 21308 RVA: 0x0025605C File Offset: 0x0025425C
		// (set) Token: 0x0600533D RID: 21309 RVA: 0x00256069 File Offset: 0x00254269
		[o_00__("1312")]
		public bool Landscape
		{
			get
			{
				return this.OoO._0_O..Landscape;
			}
			set
			{
				this.OoO._0_O..Landscape = value;
			}
		}

		/// <summary>
		/// 纸张类型
		/// </summary>
		// Token: 0x17001224 RID: 4644
		// (get) Token: 0x0600533E RID: 21310 RVA: 0x00256077 File Offset: 0x00254277
		// (set) Token: 0x0600533F RID: 21311 RVA: 0x00256084 File Offset: 0x00254284
		[o_00__("1312")]
		public int PaperKind
		{
			get
			{
				return (int)this.OoO._0_O..PaperKind;
			}
			set
			{
				if (Enum.IsDefined(typeof(PaperKind), value))
				{
					this.OoO._0_O..PaperKind = (PaperKind)value;
				}
			}
		}

		/// <summary>
		/// 下边距，单位为毫米
		/// </summary>
		// Token: 0x17001225 RID: 4645
		// (get) Token: 0x06005340 RID: 21312 RVA: 0x002560A9 File Offset: 0x002542A9
		// (set) Token: 0x06005341 RID: 21313 RVA: 0x002560C0 File Offset: 0x002542C0
		[o_00__("1312")]
		public double MarginBottom
		{
			get
			{
				return this.OoO._0_O..MarginBottom * 25.4;
			}
			set
			{
				this.OoO._0_O..MarginBottom = value / 25.4;
			}
		}

		/// <summary>
		/// 左边距，单位为毫米
		/// </summary>
		// Token: 0x17001226 RID: 4646
		// (get) Token: 0x06005342 RID: 21314 RVA: 0x002560D8 File Offset: 0x002542D8
		// (set) Token: 0x06005343 RID: 21315 RVA: 0x002560EF File Offset: 0x002542EF
		[o_00__("1312")]
		public double MarginLeft
		{
			get
			{
				return this.OoO._0_O..MarginLeft * 25.4;
			}
			set
			{
				this.OoO._0_O..MarginLeft = value / 25.4;
			}
		}

		/// <summary>
		/// 右边距，单位为毫米
		/// </summary>
		// Token: 0x17001227 RID: 4647
		// (get) Token: 0x06005344 RID: 21316 RVA: 0x00256107 File Offset: 0x00254307
		// (set) Token: 0x06005345 RID: 21317 RVA: 0x0025611E File Offset: 0x0025431E
		[o_00__("1312")]
		public double MarginRight
		{
			get
			{
				return this.OoO._0_O..MarginRight * 25.4;
			}
			set
			{
				this.OoO._0_O..MarginRight = value / 25.4;
			}
		}

		/// <summary>
		/// 上边距，单位为毫米
		/// </summary>
		// Token: 0x17001228 RID: 4648
		// (get) Token: 0x06005346 RID: 21318 RVA: 0x00256136 File Offset: 0x00254336
		// (set) Token: 0x06005347 RID: 21319 RVA: 0x0025614D File Offset: 0x0025434D
		[o_00__("1312")]
		public double MarginTop
		{
			get
			{
				return this.OoO._0_O..MarginTop * 25.4;
			}
			set
			{
				this.OoO._0_O..MarginTop = value / 25.4;
			}
		}

		/// <summary>
		/// 逻辑型，设为False按照比例缩放
		/// </summary>
		// Token: 0x17001229 RID: 4649
		// (get) Token: 0x06005348 RID: 21320 RVA: 0x00256165 File Offset: 0x00254365
		// (set) Token: 0x06005349 RID: 21321 RVA: 0x00256172 File Offset: 0x00254372
		[o_00__("1313")]
		public bool AutoScale
		{
			get
			{
				return this.OoO._0_O..AutoScale;
			}
			set
			{
				this.OoO._0_O..AutoScale = value;
			}
		}

		/// <summary>
		/// 整数型，指定缩放百分比，例如50表示缩小一半，100表示不缩放，200表示放大一半
		/// </summary>
		// Token: 0x1700122A RID: 4650
		// (get) Token: 0x0600534A RID: 21322 RVA: 0x00256180 File Offset: 0x00254380
		// (set) Token: 0x0600534B RID: 21323 RVA: 0x0025618D File Offset: 0x0025438D
		[o_00__("1313")]
		public int ScalingFactor
		{
			get
			{
				return this.OoO._0_O..ScalingFactor;
			}
			set
			{
				this.OoO._0_O..ScalingFactor = value;
			}
		}

		/// <summary>
		/// 指定水平方向打印的页数
		/// </summary>
		// Token: 0x1700122B RID: 4651
		// (get) Token: 0x0600534C RID: 21324 RVA: 0x0025619B File Offset: 0x0025439B
		// (set) Token: 0x0600534D RID: 21325 RVA: 0x002561A8 File Offset: 0x002543A8
		[o_00__("1313")]
		public int FitPagesAcross
		{
			get
			{
				return this.OoO._0_O..FitPagesAcross;
			}
			set
			{
				this.OoO._0_O..FitPagesAcross = value;
			}
		}

		/// <summary>
		/// 指定垂直方向打印的页数
		/// </summary>
		// Token: 0x1700122C RID: 4652
		// (get) Token: 0x0600534E RID: 21326 RVA: 0x002561B6 File Offset: 0x002543B6
		// (set) Token: 0x0600534F RID: 21327 RVA: 0x002561C3 File Offset: 0x002543C3
		[o_00__("1313")]
		public int FitPagesDown
		{
			get
			{
				return this.OoO._0_O..FitPagesDown;
			}
			set
			{
				this.OoO._0_O..FitPagesDown = value;
			}
		}

		// Token: 0x04002296 RID: 8854
		private XLPrintSettings <<EMPTY_NAME>>;
	}
}
