using System;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000037 RID: 55
	public class Lunar
	{
		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00004C28 File Offset: 0x00002E28
		public int Year
		{
			get
			{
				return this._Year;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000076 RID: 118 RVA: 0x00004C30 File Offset: 0x00002E30
		public int Month
		{
			get
			{
				return this._Month;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000077 RID: 119 RVA: 0x00004C38 File Offset: 0x00002E38
		public int Day
		{
			get
			{
				return this._Day;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00004C40 File Offset: 0x00002E40
		public DateTime SolarDate
		{
			get
			{
				return this._Date;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00004C48 File Offset: 0x00002E48
		public string LunarDate
		{
			get
			{
				string result;
				if (this.IsLeapYear && this.LeapMonth <= this.Month)
				{
					result = string.Concat(new string[]
					{
						Conversions.ToString(this.Year),
						"-",
						Conversions.ToString(this.Month - 1),
						"-",
						Conversions.ToString(this.Day)
					});
				}
				else
				{
					result = string.Concat(new string[]
					{
						Conversions.ToString(this.Year),
						"-",
						Conversions.ToString(this.Month),
						"-",
						Conversions.ToString(this.Day)
					});
				}
				return result;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600007A RID: 122 RVA: 0x00004CFC File Offset: 0x00002EFC
		public int LeapMonth
		{
			get
			{
				return new ChineseLunisolarCalendar().GetLeapMonth(this.Year);
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600007B RID: 123 RVA: 0x00004D0E File Offset: 0x00002F0E
		public bool IsLeapMonth
		{
			get
			{
				return new ChineseLunisolarCalendar().IsLeapMonth(this.Year, this.Month);
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00004D26 File Offset: 0x00002F26
		public bool IsLeapYear
		{
			get
			{
				return new ChineseLunisolarCalendar().IsLeapYear(this.Year);
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00004D38 File Offset: 0x00002F38
		public Lunar(DateTime date)
		{
			this._Date = date;
			ChineseLunisolarCalendar chineseLunisolarCalendar = new ChineseLunisolarCalendar();
			if (DateTime.Compare(date, chineseLunisolarCalendar.MaxSupportedDateTime) > 0 || DateTime.Compare(date, chineseLunisolarCalendar.MinSupportedDateTime) < 0)
			{
				MessageBox.Show("");
				throw new Exception("参数日期时间不在支持的范围内,支持范围：" + chineseLunisolarCalendar.MinSupportedDateTime.ToShortDateString() + "到" + chineseLunisolarCalendar.MaxSupportedDateTime.ToShortDateString());
			}
			this._Year = chineseLunisolarCalendar.GetYear(date);
			this._Month = chineseLunisolarCalendar.GetMonth(date);
			this._Day = chineseLunisolarCalendar.GetDayOfMonth(date);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00004DDC File Offset: 0x00002FDC
		public Lunar(int Y, int M, int D, bool Leap)
		{
			ChineseLunisolarCalendar chineseLunisolarCalendar = new ChineseLunisolarCalendar();
			if (chineseLunisolarCalendar.IsLeapYear(Y))
			{
				int leapMonth = chineseLunisolarCalendar.GetLeapMonth(Y);
				if (M == leapMonth - 1 && Leap)
				{
					M++;
				}
				else if (M >= leapMonth)
				{
					M++;
				}
			}
			this._Date = chineseLunisolarCalendar.ToDateTime(Y, M, D, 0, 0, 0, 0, 0);
			this._Year = Y;
			this._Month = M;
			this._Day = D;
		}

		// Token: 0x04000164 RID: 356
		private int _Year;

		// Token: 0x04000165 RID: 357
		private int _Month;

		// Token: 0x04000166 RID: 358
		private int _Day;

		// Token: 0x04000167 RID: 359
		private DateTime _Date;
	}
}
