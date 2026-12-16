using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using C1.Win.C1Chart;

namespace Foxtable.WinForm
{
	// Token: 0x02000515 RID: 1301
	[ComVisible(true)]
	public class ChartAxis
	{
		// Token: 0x06005608 RID: 22024 RVA: 0x0025AA33 File Offset: 0x00258C33
		public ChartAxis(Axis A_0)
		{
			this.o0o0_.___Ooo. = A_0;
		}

		// Token: 0x17001365 RID: 4965
		// (get) Token: 0x06005609 RID: 22025 RVA: 0x0025AA42 File Offset: 0x00258C42
		// (set) Token: 0x0600560A RID: 22026 RVA: 0x0025AA4F File Offset: 0x00258C4F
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

		// Token: 0x17001366 RID: 4966
		// (get) Token: 0x0600560B RID: 22027 RVA: 0x0025AA5D File Offset: 0x00258C5D
		// (set) Token: 0x0600560C RID: 22028 RVA: 0x0025AA6A File Offset: 0x00258C6A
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

		// Token: 0x17001367 RID: 4967
		// (get) Token: 0x0600560D RID: 22029 RVA: 0x0025AA7F File Offset: 0x00258C7F
		// (set) Token: 0x0600560E RID: 22030 RVA: 0x0025AA91 File Offset: 0x00258C91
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

		// Token: 0x17001368 RID: 4968
		// (get) Token: 0x0600560F RID: 22031 RVA: 0x0025AAAC File Offset: 0x00258CAC
		// (set) Token: 0x06005610 RID: 22032 RVA: 0x0025AAB9 File Offset: 0x00258CB9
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

		// Token: 0x17001369 RID: 4969
		// (get) Token: 0x06005611 RID: 22033 RVA: 0x0025AAC7 File Offset: 0x00258CC7
		// (set) Token: 0x06005612 RID: 22034 RVA: 0x0025AAD4 File Offset: 0x00258CD4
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

		// Token: 0x1700136A RID: 4970
		// (get) Token: 0x06005613 RID: 22035 RVA: 0x0025AAE9 File Offset: 0x00258CE9
		// (set) Token: 0x06005614 RID: 22036 RVA: 0x0025AAFB File Offset: 0x00258CFB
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

		// Token: 0x1700136B RID: 4971
		// (get) Token: 0x06005615 RID: 22037 RVA: 0x0025AB16 File Offset: 0x00258D16
		// (set) Token: 0x06005616 RID: 22038 RVA: 0x0025AB23 File Offset: 0x00258D23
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

		// Token: 0x1700136C RID: 4972
		// (get) Token: 0x06005617 RID: 22039 RVA: 0x0025AB31 File Offset: 0x00258D31
		// (set) Token: 0x06005618 RID: 22040 RVA: 0x0025AB3E File Offset: 0x00258D3E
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

		// Token: 0x1700136D RID: 4973
		// (get) Token: 0x06005619 RID: 22041 RVA: 0x0025AB4C File Offset: 0x00258D4C
		// (set) Token: 0x0600561A RID: 22042 RVA: 0x0025AB59 File Offset: 0x00258D59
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

		// Token: 0x1700136E RID: 4974
		// (get) Token: 0x0600561B RID: 22043 RVA: 0x0025AB67 File Offset: 0x00258D67
		// (set) Token: 0x0600561C RID: 22044 RVA: 0x0025AB74 File Offset: 0x00258D74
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

		// Token: 0x1700136F RID: 4975
		// (get) Token: 0x0600561D RID: 22045 RVA: 0x0025AB82 File Offset: 0x00258D82
		// (set) Token: 0x0600561E RID: 22046 RVA: 0x0025AB92 File Offset: 0x00258D92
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

		// Token: 0x17001370 RID: 4976
		// (get) Token: 0x0600561F RID: 22047 RVA: 0x0025ABB0 File Offset: 0x00258DB0
		// (set) Token: 0x06005620 RID: 22048 RVA: 0x0025ABC2 File Offset: 0x00258DC2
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

		// Token: 0x17001371 RID: 4977
		// (get) Token: 0x06005621 RID: 22049 RVA: 0x0025ABD5 File Offset: 0x00258DD5
		// (set) Token: 0x06005622 RID: 22050 RVA: 0x0025ABE7 File Offset: 0x00258DE7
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

		// Token: 0x17001372 RID: 4978
		// (get) Token: 0x06005623 RID: 22051 RVA: 0x0025ABFA File Offset: 0x00258DFA
		// (set) Token: 0x06005624 RID: 22052 RVA: 0x0025AC07 File Offset: 0x00258E07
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

		// Token: 0x17001373 RID: 4979
		// (get) Token: 0x06005625 RID: 22053 RVA: 0x0025AC15 File Offset: 0x00258E15
		// (set) Token: 0x06005626 RID: 22054 RVA: 0x0025AC22 File Offset: 0x00258E22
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

		// Token: 0x17001374 RID: 4980
		// (get) Token: 0x06005627 RID: 22055 RVA: 0x0025AC30 File Offset: 0x00258E30
		// (set) Token: 0x06005628 RID: 22056 RVA: 0x0025AC40 File Offset: 0x00258E40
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

		// Token: 0x17001375 RID: 4981
		// (get) Token: 0x06005629 RID: 22057 RVA: 0x0025AC5E File Offset: 0x00258E5E
		// (set) Token: 0x0600562A RID: 22058 RVA: 0x0025AC70 File Offset: 0x00258E70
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

		// Token: 0x17001376 RID: 4982
		// (get) Token: 0x0600562B RID: 22059 RVA: 0x0025AC83 File Offset: 0x00258E83
		// (set) Token: 0x0600562C RID: 22060 RVA: 0x0025AC95 File Offset: 0x00258E95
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

		// Token: 0x17001377 RID: 4983
		// (get) Token: 0x0600562D RID: 22061 RVA: 0x0025ACA8 File Offset: 0x00258EA8
		// (set) Token: 0x0600562E RID: 22062 RVA: 0x0025ACB5 File Offset: 0x00258EB5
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

		// Token: 0x17001378 RID: 4984
		// (get) Token: 0x0600562F RID: 22063 RVA: 0x0025ACC3 File Offset: 0x00258EC3
		// (set) Token: 0x06005630 RID: 22064 RVA: 0x0025ACD0 File Offset: 0x00258ED0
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

		// Token: 0x17001379 RID: 4985
		// (get) Token: 0x06005631 RID: 22065 RVA: 0x0025ACDE File Offset: 0x00258EDE
		// (set) Token: 0x06005632 RID: 22066 RVA: 0x0025ACEE File Offset: 0x00258EEE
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

		// Token: 0x1700137A RID: 4986
		// (get) Token: 0x06005633 RID: 22067 RVA: 0x0025AD0C File Offset: 0x00258F0C
		// (set) Token: 0x06005634 RID: 22068 RVA: 0x0025AD19 File Offset: 0x00258F19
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

		// Token: 0x1700137B RID: 4987
		// (get) Token: 0x06005635 RID: 22069 RVA: 0x0025AD27 File Offset: 0x00258F27
		// (set) Token: 0x06005636 RID: 22070 RVA: 0x0025AD34 File Offset: 0x00258F34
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

		// Token: 0x06005637 RID: 22071 RVA: 0x0025AD42 File Offset: 0x00258F42
		[o_00__("1032")]
		public void SetValueLabel(object Value, string Label)
		{
			this.o0o0_.___Ooo..ValueLabels.Add(RuntimeHelpers.GetObjectValue(Value), Label);
		}

		// Token: 0x06005638 RID: 22072 RVA: 0x0025AD5C File Offset: 0x00258F5C
		public void ClearValueLabel()
		{
			this.o0o0_.___Ooo..ValueLabels.Clear();
		}

		// Token: 0x1700137C RID: 4988
		// (get) Token: 0x06005639 RID: 22073 RVA: 0x0025AD6E File Offset: 0x00258F6E
		// (set) Token: 0x0600563A RID: 22074 RVA: 0x0025AD7B File Offset: 0x00258F7B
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

		// Token: 0x1700137D RID: 4989
		// (get) Token: 0x0600563B RID: 22075 RVA: 0x0025AD89 File Offset: 0x00258F89
		// (set) Token: 0x0600563C RID: 22076 RVA: 0x0025AD96 File Offset: 0x00258F96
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

		// Token: 0x1700137E RID: 4990
		// (get) Token: 0x0600563D RID: 22077 RVA: 0x0025ADA4 File Offset: 0x00258FA4
		// (set) Token: 0x0600563E RID: 22078 RVA: 0x0025ADB1 File Offset: 0x00258FB1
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

		// Token: 0x1700137F RID: 4991
		// (get) Token: 0x0600563F RID: 22079 RVA: 0x0025ADC0 File Offset: 0x00258FC0
		// (set) Token: 0x06005640 RID: 22080 RVA: 0x0025ADE2 File Offset: 0x00258FE2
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

		// Token: 0x17001380 RID: 4992
		// (get) Token: 0x06005641 RID: 22081 RVA: 0x0025AE00 File Offset: 0x00259000
		// (set) Token: 0x06005642 RID: 22082 RVA: 0x0025AE0D File Offset: 0x0025900D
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

		// Token: 0x040022C4 RID: 8900
		private Axis <<EMPTY_NAME>>;
	}
}
