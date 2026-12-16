using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using C1.Win.C1Chart;

namespace Foxtable.WinForm
{
	// Token: 0x02000502 RID: 1282
	[ComVisible(true)]
	public class ChartAxis
	{
		// Token: 0x0600531E RID: 21278 RVA: 0x0021DB7B File Offset: 0x0021BD7B
		public ChartAxis(Axis A_0)
		{
			this.o0o0_.___Ooo. = A_0;
		}

		// Token: 0x17001360 RID: 4960
		// (get) Token: 0x0600531F RID: 21279 RVA: 0x0021DB8A File Offset: 0x0021BD8A
		// (set) Token: 0x06005320 RID: 21280 RVA: 0x0021DB97 File Offset: 0x0021BD97
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool AutoMax
		{
			get
			{
				return this.o0o0_.___Ooo..AutoMax;
			}
			set
			{
				this.o0o0_.___Ooo..AutoMax = value;
			}
		}

		// Token: 0x17001361 RID: 4961
		// (get) Token: 0x06005321 RID: 21281 RVA: 0x0021DBA5 File Offset: 0x0021BDA5
		// (set) Token: 0x06005322 RID: 21282 RVA: 0x0021DBB2 File Offset: 0x0021BDB2
		[o_00__("1016")]
		public double Max
		{
			get
			{
				return this.o0o0_.___Ooo..Max;
			}
			set
			{
				this.AutoMax = false;
				this.o0o0_.___Ooo..Max = value;
			}
		}

		// Token: 0x17001362 RID: 4962
		// (get) Token: 0x06005323 RID: 21283 RVA: 0x0021DBC7 File Offset: 0x0021BDC7
		// (set) Token: 0x06005324 RID: 21284 RVA: 0x0021DBD9 File Offset: 0x0021BDD9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public DateTime MaxDate
		{
			get
			{
				return DateTime.FromOADate(this.o0o0_.___Ooo..Max);
			}
			set
			{
				this.AutoMax = false;
				this.o0o0_.___Ooo..Max = value.ToOADate();
			}
		}

		// Token: 0x17001363 RID: 4963
		// (get) Token: 0x06005325 RID: 21285 RVA: 0x0021DBF4 File Offset: 0x0021BDF4
		// (set) Token: 0x06005326 RID: 21286 RVA: 0x0021DC01 File Offset: 0x0021BE01
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool AutoMin
		{
			get
			{
				return this.o0o0_.___Ooo..AutoMin;
			}
			set
			{
				this.o0o0_.___Ooo..AutoMin = value;
			}
		}

		// Token: 0x17001364 RID: 4964
		// (get) Token: 0x06005327 RID: 21287 RVA: 0x0021DC0F File Offset: 0x0021BE0F
		// (set) Token: 0x06005328 RID: 21288 RVA: 0x0021DC1C File Offset: 0x0021BE1C
		[o_00__("1016")]
		public double Min
		{
			get
			{
				return this.o0o0_.___Ooo..Min;
			}
			set
			{
				this.AutoMin = false;
				this.o0o0_.___Ooo..Min = value;
			}
		}

		// Token: 0x17001365 RID: 4965
		// (get) Token: 0x06005329 RID: 21289 RVA: 0x0021DC31 File Offset: 0x0021BE31
		// (set) Token: 0x0600532A RID: 21290 RVA: 0x0021DC43 File Offset: 0x0021BE43
		[EditorBrowsable(EditorBrowsableState.Never)]
		public DateTime MinDate
		{
			get
			{
				return DateTime.FromOADate(this.o0o0_.___Ooo..Min);
			}
			set
			{
				this.AutoMin = false;
				this.o0o0_.___Ooo..Min = value.ToOADate();
			}
		}

		// Token: 0x17001366 RID: 4966
		// (get) Token: 0x0600532B RID: 21291 RVA: 0x0021DC5E File Offset: 0x0021BE5E
		// (set) Token: 0x0600532C RID: 21292 RVA: 0x0021DC6B File Offset: 0x0021BE6B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool AutoOrigin
		{
			get
			{
				return this.o0o0_.___Ooo..AutoOrigin;
			}
			set
			{
				this.o0o0_.___Ooo..AutoOrigin = value;
			}
		}

		// Token: 0x17001367 RID: 4967
		// (get) Token: 0x0600532D RID: 21293 RVA: 0x0021DC79 File Offset: 0x0021BE79
		// (set) Token: 0x0600532E RID: 21294 RVA: 0x0021DC86 File Offset: 0x0021BE86
		[EditorBrowsable(EditorBrowsableState.Never)]
		public double Origin
		{
			get
			{
				return this.o0o0_.___Ooo..Origin;
			}
			set
			{
				this.o0o0_.___Ooo..Origin = value;
			}
		}

		// Token: 0x17001368 RID: 4968
		// (get) Token: 0x0600532F RID: 21295 RVA: 0x0021DC94 File Offset: 0x0021BE94
		// (set) Token: 0x06005330 RID: 21296 RVA: 0x0021DCA1 File Offset: 0x0021BEA1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool AutoMajor
		{
			get
			{
				return this.o0o0_.___Ooo..AutoMajor;
			}
			set
			{
				this.o0o0_.___Ooo..AutoMajor = value;
			}
		}

		// Token: 0x17001369 RID: 4969
		// (get) Token: 0x06005331 RID: 21297 RVA: 0x0021DCAF File Offset: 0x0021BEAF
		// (set) Token: 0x06005332 RID: 21298 RVA: 0x0021DCBC File Offset: 0x0021BEBC
		[o_00__("1018")]
		public double Major
		{
			get
			{
				return this.o0o0_.___Ooo..UnitMajor;
			}
			set
			{
				this.o0o0_.___Ooo..UnitMajor = value;
			}
		}

		// Token: 0x1700136A RID: 4970
		// (get) Token: 0x06005333 RID: 21299 RVA: 0x0021DCCA File Offset: 0x0021BECA
		// (set) Token: 0x06005334 RID: 21300 RVA: 0x0021DCDA File Offset: 0x0021BEDA
		public bool MajorTick
		{
			get
			{
				return this.o0o0_.___Ooo..TickMajor > TickMarksEnum.None;
			}
			set
			{
				if (value)
				{
					this.o0o0_.___Ooo..TickMajor = TickMarksEnum.Outside;
					return;
				}
				this.o0o0_.___Ooo..TickMajor = TickMarksEnum.None;
			}
		}

		// Token: 0x1700136B RID: 4971
		// (get) Token: 0x06005335 RID: 21301 RVA: 0x0021DCF8 File Offset: 0x0021BEF8
		// (set) Token: 0x06005336 RID: 21302 RVA: 0x0021DD0A File Offset: 0x0021BF0A
		public bool GridMajorVisible
		{
			get
			{
				return this.o0o0_.___Ooo..GridMajor.Visible;
			}
			set
			{
				this.o0o0_.___Ooo..GridMajor.Visible = value;
			}
		}

		// Token: 0x1700136C RID: 4972
		// (get) Token: 0x06005337 RID: 21303 RVA: 0x0021DD1D File Offset: 0x0021BF1D
		// (set) Token: 0x06005338 RID: 21304 RVA: 0x0021DD2F File Offset: 0x0021BF2F
		[o_00__("6003")]
		public Color GridMajorColor
		{
			get
			{
				return this.o0o0_.___Ooo..GridMajor.Color;
			}
			set
			{
				this.o0o0_.___Ooo..GridMajor.Color = value;
			}
		}

		// Token: 0x1700136D RID: 4973
		// (get) Token: 0x06005339 RID: 21305 RVA: 0x0021DD42 File Offset: 0x0021BF42
		// (set) Token: 0x0600533A RID: 21306 RVA: 0x0021DD4F File Offset: 0x0021BF4F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool AutoMinor
		{
			get
			{
				return this.o0o0_.___Ooo..AutoMinor;
			}
			set
			{
				this.o0o0_.___Ooo..AutoMinor = value;
			}
		}

		// Token: 0x1700136E RID: 4974
		// (get) Token: 0x0600533B RID: 21307 RVA: 0x0021DD5D File Offset: 0x0021BF5D
		// (set) Token: 0x0600533C RID: 21308 RVA: 0x0021DD6A File Offset: 0x0021BF6A
		public double Minor
		{
			get
			{
				return this.o0o0_.___Ooo..UnitMinor;
			}
			set
			{
				this.o0o0_.___Ooo..UnitMinor = value;
			}
		}

		// Token: 0x1700136F RID: 4975
		// (get) Token: 0x0600533D RID: 21309 RVA: 0x0021DD78 File Offset: 0x0021BF78
		// (set) Token: 0x0600533E RID: 21310 RVA: 0x0021DD88 File Offset: 0x0021BF88
		public bool MinorTick
		{
			get
			{
				return this.o0o0_.___Ooo..TickMinor > TickMarksEnum.None;
			}
			set
			{
				if (value)
				{
					this.o0o0_.___Ooo..TickMinor = TickMarksEnum.Outside;
					return;
				}
				this.o0o0_.___Ooo..TickMinor = TickMarksEnum.None;
			}
		}

		// Token: 0x17001370 RID: 4976
		// (get) Token: 0x0600533F RID: 21311 RVA: 0x0021DDA6 File Offset: 0x0021BFA6
		// (set) Token: 0x06005340 RID: 21312 RVA: 0x0021DDB8 File Offset: 0x0021BFB8
		public bool GridMinorVisible
		{
			get
			{
				return this.o0o0_.___Ooo..GridMinor.Visible;
			}
			set
			{
				this.o0o0_.___Ooo..GridMinor.Visible = value;
			}
		}

		// Token: 0x17001371 RID: 4977
		// (get) Token: 0x06005341 RID: 21313 RVA: 0x0021DDCB File Offset: 0x0021BFCB
		// (set) Token: 0x06005342 RID: 21314 RVA: 0x0021DDDD File Offset: 0x0021BFDD
		public Color GridMinorColor
		{
			get
			{
				return this.o0o0_.___Ooo..GridMinor.Color;
			}
			set
			{
				this.o0o0_.___Ooo..GridMinor.Color = value;
			}
		}

		// Token: 0x17001372 RID: 4978
		// (get) Token: 0x06005343 RID: 21315 RVA: 0x0021DDF0 File Offset: 0x0021BFF0
		// (set) Token: 0x06005344 RID: 21316 RVA: 0x0021DDFD File Offset: 0x0021BFFD
		[o_00__("1025")]
		public bool Reversed
		{
			get
			{
				return this.o0o0_.___Ooo..Reversed;
			}
			set
			{
				this.o0o0_.___Ooo..Reversed = value;
			}
		}

		// Token: 0x17001373 RID: 4979
		// (get) Token: 0x06005345 RID: 21317 RVA: 0x0021DE0B File Offset: 0x0021C00B
		// (set) Token: 0x06005346 RID: 21318 RVA: 0x0021DE18 File Offset: 0x0021C018
		[o_00__("1024")]
		public CompassEnum Compass
		{
			get
			{
				return (CompassEnum)this.o0o0_.___Ooo..Compass;
			}
			set
			{
				this.o0o0_.___Ooo..Compass = (CompassEnum)value;
			}
		}

		// Token: 0x17001374 RID: 4980
		// (get) Token: 0x06005347 RID: 21319 RVA: 0x0021DE26 File Offset: 0x0021C026
		// (set) Token: 0x06005348 RID: 21320 RVA: 0x0021DE36 File Offset: 0x0021C036
		[o_00__("1029")]
		public bool AnnoWithLabels
		{
			get
			{
				return this.o0o0_.___Ooo..AnnoMethod == AnnotationMethodEnum.ValueLabels;
			}
			set
			{
				if (value)
				{
					this.o0o0_.___Ooo..AnnoMethod = AnnotationMethodEnum.ValueLabels;
					return;
				}
				this.o0o0_.___Ooo..AnnoMethod = AnnotationMethodEnum.Values;
			}
		}

		// Token: 0x17001375 RID: 4981
		// (get) Token: 0x06005349 RID: 21321 RVA: 0x0021DE54 File Offset: 0x0021C054
		// (set) Token: 0x0600534A RID: 21322 RVA: 0x0021DE61 File Offset: 0x0021C061
		[o_00__("1030")]
		public int AnnoRotation
		{
			get
			{
				return this.o0o0_.___Ooo..AnnotationRotation;
			}
			set
			{
				this.o0o0_.___Ooo..AnnotationRotation = value;
			}
		}

		// Token: 0x17001376 RID: 4982
		// (get) Token: 0x0600534B RID: 21323 RVA: 0x0021DE6F File Offset: 0x0021C06F
		// (set) Token: 0x0600534C RID: 21324 RVA: 0x0021DE7C File Offset: 0x0021C07C
		[o_00__("1031")]
		public string AnnoFormatString
		{
			get
			{
				return this.o0o0_.___Ooo..AnnoFormatString;
			}
			set
			{
				this.o0o0_.___Ooo..AnnoFormatString = value;
			}
		}

		// Token: 0x0600534D RID: 21325 RVA: 0x0021DE8A File Offset: 0x0021C08A
		[o_00__("1032")]
		public void SetValueLabel(object Value, string Label)
		{
			this.o0o0_.___Ooo..ValueLabels.Add(RuntimeHelpers.GetObjectValue(Value), Label);
		}

		// Token: 0x0600534E RID: 21326 RVA: 0x0021DEA4 File Offset: 0x0021C0A4
		public void ClearValueLabel()
		{
			this.o0o0_.___Ooo..ValueLabels.Clear();
		}

		// Token: 0x17001377 RID: 4983
		// (get) Token: 0x0600534F RID: 21327 RVA: 0x0021DEB6 File Offset: 0x0021C0B6
		// (set) Token: 0x06005350 RID: 21328 RVA: 0x0021DEC3 File Offset: 0x0021C0C3
		[o_00__("6006")]
		public StringAlignment Aligment
		{
			get
			{
				return this.o0o0_.___Ooo..Alignment;
			}
			set
			{
				this.o0o0_.___Ooo..Alignment = value;
			}
		}

		// Token: 0x17001378 RID: 4984
		// (get) Token: 0x06005351 RID: 21329 RVA: 0x0021DED1 File Offset: 0x0021C0D1
		// (set) Token: 0x06005352 RID: 21330 RVA: 0x0021DEDE File Offset: 0x0021C0DE
		public string Text
		{
			get
			{
				return this.o0o0_.___Ooo..Text;
			}
			set
			{
				this.o0o0_.___Ooo..Text = value;
			}
		}

		// Token: 0x17001379 RID: 4985
		// (get) Token: 0x06005353 RID: 21331 RVA: 0x0021DEEC File Offset: 0x0021C0EC
		// (set) Token: 0x06005354 RID: 21332 RVA: 0x0021DEF9 File Offset: 0x0021C0F9
		public Font Font
		{
			get
			{
				return this.o0o0_.___Ooo..Font;
			}
			set
			{
				this.o0o0_.___Ooo..Font = value;
			}
		}

		// Token: 0x1700137A RID: 4986
		// (get) Token: 0x06005355 RID: 21333 RVA: 0x0021DF08 File Offset: 0x0021C108
		// (set) Token: 0x06005356 RID: 21334 RVA: 0x0021DF2A File Offset: 0x0021C12A
		public bool DateType
		{
			get
			{
				return this.o0o0_.___Ooo..AnnoFormat == FormatEnum.DateManual;
			}
			set
			{
				if (value)
				{
					this.o0o0_.___Ooo..AnnoFormat = FormatEnum.DateManual;
					return;
				}
				this.o0o0_.___Ooo..AnnoFormat = FormatEnum.NumericManual;
			}
		}

		// Token: 0x1700137B RID: 4987
		// (get) Token: 0x06005357 RID: 21335 RVA: 0x0021DF48 File Offset: 0x0021C148
		// (set) Token: 0x06005358 RID: 21336 RVA: 0x0021DF55 File Offset: 0x0021C155
		public Color ForeColor
		{
			get
			{
				return this.o0o0_.___Ooo..ForeColor;
			}
			set
			{
				this.o0o0_.___Ooo..ForeColor = value;
			}
		}

		// Token: 0x040021D2 RID: 8658
		private Axis <<EMPTY_NAME>>;
	}
}
