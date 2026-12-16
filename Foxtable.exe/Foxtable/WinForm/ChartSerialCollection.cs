using System;
using System.Drawing;
using System.Runtime.InteropServices;
using C1.Win.C1Chart;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x02000517 RID: 1303
	[ComVisible(true)]
	public class ChartSerialCollection
	{
		// Token: 0x0600564E RID: 22094 RVA: 0x0025AEDF File Offset: 0x002590DF
		public ChartSerialCollection(ChartDataSeriesCollection A_0, C1Chart A_1)
		{
			this.O0_.o. = A_0;
			this.O0_.o. = A_1;
		}

		// Token: 0x17001388 RID: 5000
		public ChartSeries this[int Index]
		{
			get
			{
				return new ChartSeries(this.O0_.o.[Index]);
			}
		}

		// Token: 0x06005650 RID: 22096 RVA: 0x0025AF08 File Offset: 0x00259108
		public ChartSeries Add()
		{
			ChartDataSeries chartDataSeries = this.O0_.o..AddNewSeries();
			chartDataSeries.Histogram.IntervalCreationMethod = IntervalMethodEnum.SemiAutomatic;
			chartDataSeries.DataLabel.Compass = LabelCompassEnum.Auto;
			chartDataSeries.DataLabel.Visible = true;
			return new ChartSeries(chartDataSeries);
		}

		// Token: 0x06005651 RID: 22097 RVA: 0x0025AF4C File Offset: 0x0025914C
		public void Clear()
		{
			this.O0_.o..RemoveAll();
		}

		// Token: 0x06005652 RID: 22098 RVA: 0x0025AF59 File Offset: 0x00259159
		public void Remove(ChartSeries Series)
		{
			this.O0_.o..Remove(Series.BaseSeries);
		}

		// Token: 0x06005653 RID: 22099 RVA: 0x0025AF6C File Offset: 0x0025916C
		public void RemoveAt(int Index)
		{
			this.O0_.o..RemoveAt(Index);
		}

		// Token: 0x17001389 RID: 5001
		// (get) Token: 0x06005654 RID: 22100 RVA: 0x0025AF7A File Offset: 0x0025917A
		public int Count
		{
			get
			{
				return this.O0_.o..Count;
			}
		}

		// Token: 0x06005655 RID: 22101 RVA: 0x0025AF88 File Offset: 0x00259188
		public void AddGanttSeries(string taskName, DateTime startTime, DateTime endTime)
		{
			ChartDataSeries chartDataSeries = this.O0_.o..AddNewSeries();
			chartDataSeries.Label = taskName;
			chartDataSeries.Y.CopyDataIn(new DateTime[]
			{
				startTime
			});
			chartDataSeries.Y1.CopyDataIn(new DateTime[]
			{
				endTime
			});
		}

		// Token: 0x06005656 RID: 22102 RVA: 0x0025AFDC File Offset: 0x002591DC
		public void AddGanttSeries(string taskName, DateTime[] startTimes, DateTime[] endTimes)
		{
			ChartDataSeries chartDataSeries = this.O0_.o..AddNewSeries();
			chartDataSeries.Label = taskName;
			chartDataSeries.Y.CopyDataIn(startTimes);
			chartDataSeries.Y1.CopyDataIn(endTimes);
		}

		// Token: 0x06005657 RID: 22103 RVA: 0x0025B00C File Offset: 0x0025920C
		public void AddGanttLabels(string FormatString)
		{
			ChartLabels chartLabels = this.O0_.o..ChartLabels;
			chartLabels.DefaultLabelStyle.BackColor = Color.Transparent;
			chartLabels.DefaultLabelStyle.GradientStyle = GradientStyleEnum.None;
			chartLabels.DefaultLabelStyle.ForeColor = Color.Azure;
			chartLabels.DefaultLabelStyle.HorizontalAlignment = AlignHorzEnum.Far;
			LabelsCollection labelsCollection = chartLabels.LabelsCollection;
			labelsCollection.Clear();
			int count = this.O0_.o..Count;
			int num = this.O0_.o..Count - 1;
			for (int i = 0; i <= num; i++)
			{
				ChartDataSeries chartDataSeries = this.O0_.o.[i];
				int num2 = chartDataSeries.Length - 1;
				for (int j = 0; j <= num2; j++)
				{
					Label label = labelsCollection.AddNewLabel();
					DateTime dateTime = Conversions.ToDate(chartDataSeries.Y[j]);
					DateTime dateTime2 = Conversions.ToDate(chartDataSeries.Y1[j]);
					label.Text = dateTime.ToString(FormatString) + "-" + dateTime2.ToString(FormatString);
					label.AttachMethod = AttachMethodEnum.DataIndex;
					label.AttachMethodData.GroupIndex = 0;
					label.AttachMethodData.SeriesIndex = i;
					label.AttachMethodData.PointIndex = j;
					label.Compass = LabelCompassEnum.West;
					label.Offset = 0;
					label.Visible = true;
				}
			}
		}

		// Token: 0x040022C6 RID: 8902
		private ChartDataSeriesCollection <<EMPTY_NAME>>;

		// Token: 0x040022C7 RID: 8903
		private C1Chart <<EMPTY_NAME>>;
	}
}
